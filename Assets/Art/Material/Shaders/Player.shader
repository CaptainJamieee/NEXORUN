Shader "Player"
{
    Properties
    {
        _BaseMap ("Base Texture", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1,1,1,1)
        _ShadeColor ("Shade Color", Color) = (0.2,0.2,0.2,1)
        _Threshold ("Shade Threshold", Range(0,1)) = 0.5
        _OutlineColor ("Outline Color", Color) = (0,0,0,1)
        _OutlineThickness ("Outline Thickness", Range(0,0.05)) = 0.02

        _Speed ("Scroll Speed", Range(0,2)) = 0.5
        _Scale ("Rainbow Scale", Range(0,3.0)) = 1.0

        _Cull ("_Cull", Float) = 2 // 0 = off, 1 = culls front, 2 = culls back
        _AlphaToMask ("_AlphaToMask", Float) = 0
        _Cutoff("Alpha Cutoff", Range(0.0, 1.0)) = 0.5

        [Toggle(_RAINBOW_OUTLINE)] _RainbowOutline ("Rainbow Outline", Integer) = 0
        [Toggle(_HIDE_OUTLINE)] _Outline ("Hide Outline", Integer) = 0

        _NoiseScale("Noise Scale", Float) = 150
        _NoiseStrength("Noise Strength", Range(0.0, 1.0)) = 0.5
        _CutoffHeight("Cutoff Height", Float) = 0.0
        [HDR] _EdgeColor("Edge Color", Color) = (1.0, 1.0, 1.0, 1.0)
        _EdgeThickness("Edge Thickness", Range(0.0, 0.2)) = 0.02
        _CycleSpeed("Cycle Speed", Range(0.0, 2.0)) = 1.0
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
            Cull [_Cull]
            AlphaToMask [_AlphaToMask]

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "./NoiseFunctions.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseColor;
                float4 _ShadeColor;
                float _Threshold;
                float4 _OutlineColor;
                float _OutlineThickness;
                float _Cutoff;

                float _Speed;
                float _Scale;

                float _NoiseScale;
                float _NoiseStrength;
                float _CutoffHeight;
                float3 _EdgeColor;
                float _EdgeThickness;
                float _CycleSpeed;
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
                float3 normalWS     : TEXCOORD0;
                float2 uv           : TEXCOORD1;
                float4 positionOS : TEXCOORD2;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            v2f vert (appdata v)
            {
                v2f o = (v2f)0;
                
                o.positionOS = v.positionOS;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.uv = v.uv;

                return o;
            }

            float3 Rainbow(float t)
            {
                float3 phase = float3(0.0, 0.666667, 0.333333);

                return saturate(
                    abs(frac(t + phase) * 6.0 - 3.0) - 1.0
                );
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
                
                
                // Alpha clipping
                clip(color.a - _Cutoff);
       
                float noise = (
                    perlinNoise(
                        i.uv,
                        _NoiseScale,
                        _Time.y * _CycleSpeed
                    ) - 0.5
                ) * _NoiseStrength;

                float height = i.positionOS.y + noise;

                float distance = height - _CutoffHeight;

                // Reverse clipping direction
                clip(-distance);

                // Edge
                float edge = 1.0 - step(
                    _EdgeThickness,
                    abs(distance)
                );

                float4 edgeColor = (float4)0;

                color.rgb = lerp(
                    color.rgb,
                    _EdgeColor.rgb,
                    edge
                );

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
            #include "./NoiseFunctions.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _BaseColor;
                float4 _ShadeColor;
                float _Threshold;
                float4 _OutlineColor;
                float _OutlineThickness;

                float _Speed;
                float _Scale;

                float _NoiseScale;
                float _NoiseStrength;
                float _CutoffHeight;
                float3 _EdgeColor;
                float _EdgeThickness;
                float _CycleSpeed;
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
            };

            v2f vert (appdata v)
            {
                v2f o = (v2f)0;
                float3 normal = normalize(TransformObjectToWorldNormal(v.normalOS));
                float3 pos = TransformObjectToWorld(v.positionOS.xyz);

                pos += normal * _OutlineThickness;
                o.positionCS = TransformWorldToHClip(pos);
                o.positionOS = v.positionOS.xyz;
                o.uv = v.uv;
                return o;
            }

            float3 Rainbow(float t)
            {
                float3 phase = float3(0.0, 0.666667, 0.333333);

                return saturate(
                    abs(frac(t + phase) * 6.0 - 3.0) - 1.0
                );
            }

            float4 frag(v2f i) : SV_Target
            {   
#ifdef _HIDE_OUTLINE
                clip(-1);
                return 0;
#endif

                float4 final = (float4)0;

#ifdef _RAINBOW_OUTLINE
                float t = i.positionOS.y * _Scale
                        - _Time.y * _Speed;

                float3 color = Rainbow(t);

                final = float4(color + float3(0.1,0.1,0.1), 1.0);
#else
                final = _OutlineColor;
#endif          

                float noise = (
                    perlinNoise(
                        i.uv,
                        _NoiseScale,
                        _Time.y * _CycleSpeed
                    ) - 0.5
                ) * _NoiseStrength;                

                // Height-based clipping
                float height = i.positionOS.y + noise;

                float distance = height - _CutoffHeight;

                // Reverse clipping direction
                clip(-distance);

                // Edge
                float edge = 1.0 - step(
                    _EdgeThickness,
                    abs(distance)
                );

                final.rgb = lerp(
                    final.rgb,
                    _EdgeColor.rgb,
                    edge
                );

                return final;
            }
            ENDHLSL
        }
    }
}