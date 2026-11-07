Shader "Obstacle"
{
    Properties 
    {
        [HDR] _BaseColor("Base Color", Color) = (1, 1, 1, 1)

        _NoiseScale("Noise Scale", Float) = 150
        _NoiseStrength("Noise Strength", Range(0.0, 10.0)) = 0.5
        _CycleSpeed("Cycle Speed", Range(0.0, 10.0)) = 1.0
    }
    SubShader 
    {
        Tags 
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }

        Pass
        {   
            Cull Front

            Tags
            {
                "LightMode" = "UniversalForward"
            }

            HLSLPROGRAM
            #pragma vertex vert;
            #pragma fragment frag;
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "./NoiseFunctions.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;

                float _NoiseScale;
                float _NoiseStrength;
                float _CycleSpeed;
            CBUFFER_END

            struct appdata
            {
                float4 positionOS : POSITION; 
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {   
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 positionOS : TEXCOORD1;
            };

            v2f vert(appdata v) 
            {
                v2f o = (v2f)0;

                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.positionOS = v.positionOS;
                o.uv = v.uv;

                return o;
            }

            float4 frag(v2f i) : SV_TARGET
            {
                float noise = (
                    perlinNoise(
                        i.uv,
                        _NoiseScale,
                        _Time.y * _CycleSpeed
                    ) - 0.5
                ) * _NoiseStrength;

                float height = i.positionOS.y + noise;
                        
                clip(noise);

                return _BaseColor;
            }
            

            ENDHLSL
        }
    }
}