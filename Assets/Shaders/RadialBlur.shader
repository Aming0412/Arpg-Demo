Shader "FirstARPG/RadialBlur"
{
    Properties
    {
        _BlurStrength ("Blur Strength", Range(0, 1)) = 0
        _BlurCenter ("Blur Center", Vector) = (0.5, 0.5, 0, 0)
        _SampleCount ("Sample Count", Range(2, 32)) = 12
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
        }

        Pass
        {
            Name "RadialBlur"
            ZTest Always
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _BlurStrength;
                float2 _BlurCenter;
                int _SampleCount;
            CBUFFER_END

            // 使用 Clamp 采样，避免 UV 超出屏幕时 Repeat 造成边缘重影
            float2 ClampScreenUV(float2 uv)
            {
                return clamp(uv, 0.0, 1.0);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                half4 source = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

                if (_BlurStrength <= 0.001)
                    return source;

                float2 dir = uv - _BlurCenter;
                float dist = length(dir);
                if (dist <= 0.0001)
                    return source;

                float2 blurDir = dir / dist;
                int samples = clamp(_SampleCount, 2, 32);
                float stepSize = _BlurStrength * dist / (float)(samples - 1);

                half4 color = 0;
                half weight = 0;
                for (int i = 0; i < samples; i++)
                {
                    float offset = (float)i - (float)(samples - 1) * 0.5;
                    float2 sampleUV = ClampScreenUV(uv + blurDir * offset * stepSize);
                    color += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, sampleUV);
                    weight += 1.0;
                }

                return color / weight;
            }
            ENDHLSL
        }
    }
}
