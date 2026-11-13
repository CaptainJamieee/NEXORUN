Shader "Obstacle"
{
    Properties 
    {
        [HDR] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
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
            Cull Back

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

            struct Attributes
            {
                float4 positionOS : POSITION; 
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {   
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 positionOS : TEXCOORD1;
            };

            Varyings vert(Attributes IN) 
            {
                Varyings OUT = (Varyings)0;

                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.positionOS = IN.positionOS;
                OUT.uv = IN.uv;

                return OUT;
            }

            sampler2D _OutlineSource;

            float4 frag(Varyings IN) : SV_TARGET
            {
                return _BaseColor;
            }

            ENDHLSL
        }
    }
}