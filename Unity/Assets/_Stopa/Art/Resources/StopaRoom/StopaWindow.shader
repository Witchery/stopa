Shader "Stopa/PhotographicWindow"
{
    Properties
    {
        _Panorama("Photographic panorama", 2D) = "black" {}
        _Exposure("Exposure", Range(0, 2)) = 0.72
        _Rotation("Horizontal offset", Range(0, 1)) = 0.18
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Panorama);
            SAMPLER(sampler_Panorama);
            CBUFFER_START(UnityPerMaterial)
                float _Exposure;
                float _Rotation;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 ray = normalize(input.positionWS - GetCameraPositionWS());
                float2 uv = float2(
                    frac(atan2(ray.x, ray.z) * 0.159154943 + _Rotation),
                    asin(clamp(ray.y, -1.0, 1.0)) * 0.318309886 + 0.5
                );
                half3 outdoor = SAMPLE_TEXTURE2D(_Panorama, sampler_Panorama, uv).rgb * _Exposure;
                outdoor = outdoor / (1.0 + outdoor);
                return half4(outdoor, 1);
            }
            ENDHLSL
        }
    }
}
