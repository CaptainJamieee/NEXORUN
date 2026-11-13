Shader "Afterimage"
{
    Properties
    {
        _BaseMap ("Base Texture", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _ShadeColor ("Shade Color", Color) = (0.2,0.2,0.2,1)
        _Threshold ("Shade Threshold", Range(0,1)) = 0.5
        _OutlineColor ("Outline Color", Color) = (0,0,0,1)
        _OutlineThickness ("Outline Thickness", Range(0,0.05)) = 0.02
        _Alpha("Alpha", Range(0,1)) = 1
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
            Tags 
            { 
                "LightMode" = "UniversalForward" 
            }

            Name "Surface"
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "./Dither.cginc"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseColor;
                float4 _ShadeColor;
                float _Threshold;
                float4 _OutlineColor;
                float _OutlineThickness;
                float _Alpha;
            CBUFFER_END

            struct appdata
            {
                float4 positionOS   : POSITION;
                float3 normalOS     : NORMAL;
                float2 uv           : TEXCOORD0;
            };

            struct v2f
            {
                float4 positionCS  : SV_POSITION;
                float4 positionSS : TEXCOORD2;
                float3 normalWS     : TEXCOORD0;
                float2 uv           : TEXCOORD1;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            v2f vert (appdata v)
            {
                v2f o = (v2f)0;
                
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.positionSS = ComputeScreenPos(o.positionCS);
                o.uv = v.uv;

                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                // Lighting
                float3 normal = normalize(i.normalWS);

                Light mainLight = GetMainLight();

                float3 lightDir = normalize(mainLight.direction);

                float NdotL = saturate(dot(normal, lightDir));

                float shadeStep = step(_Threshold, NdotL);

                // Base texture and toon color
                float4 tex = SAMPLE_TEXTURE2D(
                    _BaseMap,
                    sampler_BaseMap,
                    i.uv
                );

                float4 color = lerp(
                    _ShadeColor,
                    _BaseColor,
                    shadeStep
                ) * tex;

                ditherClip(i.positionSS.xy / i.positionSS.w, _Alpha);
                
                return color;
            }
            ENDHLSL
        }

        // Outline Pass
        Pass
        {
            Name "Outline"
            Cull Front
            ZWrite On
            ColorMask RGB

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #pragma shader_feature_local _ _RAINBOW_OUTLINE
            #pragma shader_feature_local _ _RAINBOW_EDGE
            #pragma shader_feature_local _ _HIDE_OUTLINE

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "./Dither.cginc"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseColor;
                float4 _ShadeColor;
                float _Threshold;
                float4 _OutlineColor;
                float _OutlineThickness;
                float _Alpha;
            CBUFFER_END

            struct appdata
            {
                float4 positionOS   : POSITION;
                float3 normalOS     : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 positionCS  : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionOS : TEXCOORD1;
                float4 positionSS : TEXCOORD2;
            };

            v2f vert (appdata v)
            {
                v2f o = (v2f)0;
                float3 normal = normalize(TransformObjectToWorldNormal(v.normalOS));
                float3 pos = TransformObjectToWorld(v.positionOS.xyz);

                pos += normal * _OutlineThickness;
                o.positionCS = TransformWorldToHClip(pos);
                o.positionSS = ComputeScreenPos(o.positionCS);
                o.positionOS = v.positionOS.xyz;
                o.uv = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {   
                ditherClip(i.positionSS.xy / i.positionSS.w, _Alpha);

                return _OutlineColor;
            }
            ENDHLSL
        }
    }
}