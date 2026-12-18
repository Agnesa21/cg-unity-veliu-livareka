// Hologram shader (URP, HLSL)
// - Fresnel rim light: edges facing away from the camera glow brighter
// - Transparent + emissive (additive blending, values above 1 make bloom glow)
// - Moving scanlines using _Time
Shader "Museum/Hologram"
{
    Properties
    {
        _BaseColor ("Base Color (alpha = see-through)", Color) = (0.1, 0.6, 1.0, 0.15)
        _RimColor ("Rim Color", Color) = (0.3, 0.9, 1.0, 1.0)
        _RimPower ("Rim Power", Range(0.5, 8)) = 3
        _EmissionStrength ("Emission Strength", Range(0, 10)) = 2
        _ScanlineDensity ("Scanline Density", Float) = 30
        _ScanlineSpeed ("Scanline Speed", Float) = 0.5
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            Name "Hologram"
            Tags { "LightMode"="UniversalForward" }

            Blend SrcAlpha One      // additive: the colour is ADDED to what is behind -> glowing look
            ZWrite Off              // transparent objects do not write to the depth buffer
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _RimColor;
                half  _RimPower;
                half  _EmissionStrength;
                float _ScanlineDensity;
                float _ScanlineSpeed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;   // vertex position in object space
                float3 normalOS   : NORMAL;     // vertex normal in object space
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;  // clip space (after Model-View-Projection)
                float3 normalWS   : TEXCOORD0;    // normal in world space
                float3 positionWS : TEXCOORD1;    // position in world space
            };

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz); // applies the M, V and P matrices
                OUT.positionCS = pos.positionCS;
                OUT.positionWS = pos.positionWS;
                OUT.normalWS   = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);                          // surface normal
                float3 V = GetWorldSpaceNormalizeViewDir(IN.positionWS);    // direction to the camera

                // Fresnel: dot(N,V) is 1 when the surface faces the camera, 0 at the edges.
                // 1 - dot makes the edges bright; the power makes the rim thinner.
                float fresnel = pow(1.0 - saturate(dot(N, V)), _RimPower);

                // Scanlines: a sine wave along world height that moves over time
                float scan = 0.5 + 0.5 * sin(IN.positionWS.y * _ScanlineDensity - _Time.y * _ScanlineSpeed * 6.2831);

                half3 color = (_BaseColor.rgb + _RimColor.rgb * fresnel) * _EmissionStrength;
                half alpha  = saturate(_BaseColor.a + fresnel) * lerp(0.5, 1.0, scan);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
