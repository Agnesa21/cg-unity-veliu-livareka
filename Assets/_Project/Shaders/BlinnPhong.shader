// Custom lighting shader (URP, HLSL) - our own lighting model:
//   Diffuse  = Lambert:      albedo * max(0, N.L)
//   Specular = Blinn-Phong:  max(0, N.H) ^ shininess, where H = normalize(L + V)
// Supports a normal map, the main (directional) light with shadows,
// and additional point/spot lights.
Shader "Museum/BlinnPhong"
{
    Properties
    {
        _BaseMap ("Albedo", 2D) = "white" {}
        _BaseColor ("Color", Color) = (1, 1, 1, 1)
        [Normal] _NormalMap ("Normal Map", 2D) = "bump" {}
        _NormalStrength ("Normal Strength", Range(0, 2)) = 1
        _SpecularColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Shininess ("Shininess", Range(2, 256)) = 64
        _AmbientStrength ("Ambient Strength", Range(0, 1)) = 0.4
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // Shader variants so URP can pass us shadows and extra lights
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap);   SAMPLER(sampler_BaseMap);
            TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4  _BaseColor;
                half   _NormalStrength;
                half4  _SpecularColor;
                half   _Shininess;
                half   _AmbientStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;    // needed for normal mapping
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS   : TEXCOORD2;
                float4 tangentWS  : TEXCOORD3;  // w = sign used to build the bitangent
            };

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
                VertexNormalInputs   nrm = GetVertexNormalInputs(IN.normalOS, IN.tangentOS);
                OUT.positionCS = pos.positionCS;
                OUT.positionWS = pos.positionWS;
                OUT.normalWS   = nrm.normalWS;
                OUT.tangentWS  = float4(nrm.tangentWS, IN.tangentOS.w * GetOddNegativeScale());
                OUT.uv         = TRANSFORM_TEX(IN.uv, _BaseMap);   // applies tiling and offset
                return OUT;
            }

            // Our lighting model for ONE light
            half3 LambertBlinnPhong (Light light, float3 N, float3 V, half3 albedo)
            {
                float3 L = normalize(light.direction);   // direction TO the light
                float3 H = normalize(L + V);             // half vector between light and view

                float NdotL = saturate(dot(N, L));                        // Lambert diffuse term
                float spec  = pow(saturate(dot(N, H)), _Shininess);       // Blinn-Phong specular term
                spec *= step(0.0001, NdotL);                              // no highlight on the dark side

                half3 lightColor = light.color * light.distanceAttenuation * light.shadowAttenuation;
                return lightColor * (albedo * NdotL + _SpecularColor.rgb * spec);
            }

            half4 frag (Varyings IN) : SV_Target
            {
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv).rgb * _BaseColor.rgb;

                // --- Normal mapping: tangent-space normal from the texture -> world space ---
                half3 normalTS   = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, IN.uv), _NormalStrength);
                float3 bitangent = IN.tangentWS.w * cross(IN.normalWS, IN.tangentWS.xyz);
                float3 N = normalize(TransformTangentToWorld(normalTS, half3x3(IN.tangentWS.xyz, bitangent, IN.normalWS)));
                float3 V = GetWorldSpaceNormalizeViewDir(IN.positionWS);

                // --- Ambient light from the skybox (spherical harmonics) ---
                half3 color = SampleSH(N) * albedo * _AmbientStrength;

                // --- Main (directional) light, with its shadow ---
                float4 shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
                color += LambertBlinnPhong(GetMainLight(shadowCoord), N, V, albedo);

                // --- Additional lights (point and spot lights) ---
                InputData inputData = (InputData)0;          // URP's light loop needs these two values
                inputData.positionWS = IN.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(IN.positionCS);

                uint lightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(lightCount)
                    Light light = GetAdditionalLight(lightIndex, IN.positionWS, half4(1, 1, 1, 1));
                    color += LambertBlinnPhong(light, N, V, albedo);
                LIGHT_LOOP_END

                return half4(color, 1);
            }
            ENDHLSL
        }

        // Reuse URP's ready-made passes so the object casts shadows and writes depth
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
