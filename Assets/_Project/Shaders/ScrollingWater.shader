// Water shader (URP, HLSL) with ANIMATED UVs:
// the same noise texture is sampled twice with UVs that move in different
// directions over time (_Time), which makes the surface look like moving water.
Shader "Museum/ScrollingWater"
{
    Properties
    {
        _BaseMap ("Noise Texture (procedural)", 2D) = "gray" {}
        _DeepColor ("Deep Color", Color) = (0.02, 0.18, 0.35, 0.9)
        _ShallowColor ("Shallow Color", Color) = (0.15, 0.6, 0.8, 0.8)
        _ScrollA ("Scroll Speed A (xy)", Vector) = (0.04, 0.02, 0, 0)
        _ScrollB ("Scroll Speed B (xy)", Vector) = (-0.03, 0.035, 0, 0)
        _SparkleThreshold ("Sparkle Threshold", Range(0.5, 1)) = 0.72
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            Name "Water"
            Tags { "LightMode"="UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha   // normal transparency
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4  _DeepColor;
                half4  _ShallowColor;
                float4 _ScrollA;
                float4 _ScrollB;
                half   _SparkleThreshold;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings   { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float3 normalWS : TEXCOORD1; };

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.normalWS   = TransformObjectToWorldNormal(IN.normalOS);
                OUT.uv         = TRANSFORM_TEX(IN.uv, _BaseMap);   // tiling + offset from the material
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                // Animated UVs: offset the coordinates by time * speed
                float2 uvA = IN.uv + _Time.y * _ScrollA.xy;
                float2 uvB = IN.uv * 1.7 + _Time.y * _ScrollB.xy;   // second layer, different size and direction

                half noise = (SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uvA).r +
                              SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uvB).r) * 0.5;

                half4 water = lerp(_DeepColor, _ShallowColor, noise);

                // Simple diffuse lighting from the main light so the water is not flat
                Light mainLight = GetMainLight();
                half NdotL = saturate(dot(normalize(IN.normalWS), mainLight.direction));
                water.rgb *= mainLight.color * (0.5 + 0.5 * NdotL);

                // Little bright sparkles where the two layers overlap strongly
                water.rgb += smoothstep(_SparkleThreshold, 1.0, noise) * 0.6;
                return water;
            }
            ENDHLSL
        }
    }
}
