Shader "Twist"
{
    Properties
    {
        _BaseTexture ("Base Texture", 2D) = "white" {}
        _Displacement ("Displacement", Range(0, 1)) = 0.3915658
        _Speed ("Speed", Range(0,5)) = 1
        _VPan ("V Pan", Range(0, 1)) = 0.2364805
        _UPan ("U Pan", Range(0, 1)) = 0.4964393
        _node_29 ("node_29", Range(0, 20)) = 18.04512
        _node_33 ("node_33", Float) = 5

        _TessellationAmount ("Tessellation Amount", Range(1, 64)) = 1
        _TessellationFadeStart ("Tessellation Fade Start", Float) = 25
        _TessellationFadeEnd ("Tessellation Fade End", Float) = 50

        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Source Blend Mode", Integer) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Destination Blend Mode", Integer) = 6
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        HLSLINCLUDE

        #pragma target 5.0

        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseTexture_ST;
            float _Displacement;
            float _Speed;
            float _UPan;
            float _VPan;
            float _TessellationAmount;
            float _TessellationFadeStart;
            float _TessellationFadeEnd;
        CBUFFER_END

        TEXTURE2D(_BaseTexture);
        SAMPLER(sampler_BaseTexture);

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS   : NORMAL;
            float4 tangentOS  : TANGENT;
            float2 uv          : TEXCOORD0;
        };

        struct TessControlPoint
        {
            float4 positionOS : INTERNALTESSPOS;
            float3 normalOS   : NORMAL;
            float4 tangentOS  : TANGENT;
            float2 uv          : TEXCOORD0;
            float3 positionWS : TEXCOORD1;
        };

        struct TessFactors
        {
            float edge[3] : SV_TessFactor;
            float inside  : SV_InsideTessFactor;
        };

        TessControlPoint TessVertex(Attributes input)
        {
            TessControlPoint output;
            output.positionOS = input.positionOS;
            output.normalOS = input.normalOS;
            output.tangentOS = input.tangentOS;
            output.uv = input.uv;
            output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
            return output;
        }

        TessFactors PatchConstant(InputPatch<TessControlPoint, 3> patch)
        {
            TessFactors factors;

            float3 edge0 = (patch[1].positionWS + patch[2].positionWS) * 0.5;
            float3 edge1 = (patch[0].positionWS + patch[2].positionWS) * 0.5;
            float3 edge2 = (patch[0].positionWS + patch[1].positionWS) * 0.5;

            float fadeStart = _TessellationFadeStart;
            float fadeEnd = max(_TessellationFadeEnd, fadeStart + 0.001);

            float fade0 = 1.0 - smoothstep(fadeStart, fadeEnd, distance(edge0, _WorldSpaceCameraPos));
            float fade1 = 1.0 - smoothstep(fadeStart, fadeEnd, distance(edge1, _WorldSpaceCameraPos));
            float fade2 = 1.0 - smoothstep(fadeStart, fadeEnd, distance(edge2, _WorldSpaceCameraPos));

            factors.edge[0] = lerp(1.0, max(_TessellationAmount, 1.0), fade0);
            factors.edge[1] = lerp(1.0, max(_TessellationAmount, 1.0), fade1);
            factors.edge[2] = lerp(1.0, max(_TessellationAmount, 1.0), fade2);
            factors.inside = (factors.edge[0] + factors.edge[1] + factors.edge[2]) / 3.0;

            return factors;
        }

        [domain("tri")]
        [partitioning("fractional_odd")]
        [outputtopology("triangle_cw")]
        [outputcontrolpoints(3)]
        [patchconstantfunc("PatchConstant")]
        TessControlPoint TessHull(InputPatch<TessControlPoint, 3> patch, uint id : SV_OutputControlPointID)
        {
            return patch[id];
        }

        // Preserves the original shader's unusual reflection-based displacement.
        // This is intentionally not replaced with conventional height-map displacement.
        float3 ApplyTwistDisplacement(float3 positionOS, float3 normalOS, float2 uv)
        {   
            float time = _Time.y * _Speed;

            float2 animatedUV = float2(
                fmod(uv.y, 1.0) + (time * _VPan) + uv.x,
                (time * _UPan) + uv.y
            );

            float3 sampledColor = SAMPLE_TEXTURE2D_LOD(
                _BaseTexture,
                sampler_BaseTexture,
                TRANSFORM_TEX(animatedUV, _BaseTexture),
                0
            ).rgb;

            float3 normal = normalize(normalOS);
            float3 reflectedSample = reflect(sampledColor, normal);
            float displacementAmount = dot(reflectedSample, float3(0.3, 0.59, 0.11)) * _Displacement;
            float3 displacementVector = displacementAmount * normal;

            positionOS += reflect(reflect(displacementVector, normal), displacementVector);
            return positionOS;
        }

        ENDHLSL

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            Blend [_SrcBlend] [_DstBlend]
            ZWrite Off
            Cull Back

            HLSLPROGRAM

            #pragma vertex ForwardVertex
            #pragma hull TessHull
            #pragma domain ForwardDomain
            #pragma fragment ForwardFragment

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct ForwardVaryings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv           : TEXCOORD0;
                float3 positionWS  : TEXCOORD1;
                float3 normalWS    : TEXCOORD2;
                half fogFactor     : TEXCOORD3;
            };

            TessControlPoint ForwardVertex(Attributes input)
            {
                return TessVertex(input);
            }

            [domain("tri")]
            ForwardVaryings ForwardDomain(
                TessFactors factors,
                const OutputPatch<TessControlPoint, 3> patch,
                float3 barycentricCoordinates : SV_DomainLocation)
            {
                ForwardVaryings output;

                float3 positionOS =
                    patch[0].positionOS.xyz * barycentricCoordinates.x +
                    patch[1].positionOS.xyz * barycentricCoordinates.y +
                    patch[2].positionOS.xyz * barycentricCoordinates.z;

                float3 normalOS = normalize(
                    patch[0].normalOS * barycentricCoordinates.x +
                    patch[1].normalOS * barycentricCoordinates.y +
                    patch[2].normalOS * barycentricCoordinates.z
                );

                float2 uv =
                    patch[0].uv * barycentricCoordinates.x +
                    patch[1].uv * barycentricCoordinates.y +
                    patch[2].uv * barycentricCoordinates.z;

                positionOS = ApplyTwistDisplacement(positionOS, normalOS, uv);

                output.positionWS = TransformObjectToWorld(positionOS);
                output.positionHCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = TransformObjectToWorldNormal(normalOS);
                output.uv = uv;
                output.fogFactor = ComputeFogFactor(output.positionHCS.z);

                return output;
            }

            half4 ForwardFragment(ForwardVaryings input) : SV_Target
            {
                half3 normalWS = normalize(input.normalWS);
                float2 textureUV = TRANSFORM_TEX(input.uv, _BaseTexture);
                half3 baseColor = SAMPLE_TEXTURE2D(_BaseTexture, sampler_BaseTexture, textureUV).rgb;

                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                Light mainLight = GetMainLight(shadowCoord);

                half3 lighting = SampleSH(normalWS);
                half mainNdotL = saturate(dot(normalWS, mainLight.direction));
                lighting += mainLight.color * (mainNdotL * mainLight.distanceAttenuation * mainLight.shadowAttenuation);

                #if defined(_ADDITIONAL_LIGHTS)
                    uint additionalLightCount = GetAdditionalLightsCount();
                    for (uint lightIndex = 0u; lightIndex < additionalLightCount; ++lightIndex)
                    {
                        Light light = GetAdditionalLight(lightIndex, input.positionWS);
                        half NdotL = saturate(dot(normalWS, light.direction));
                        lighting += light.color * (NdotL * light.distanceAttenuation * light.shadowAttenuation);
                    }
                #endif

                half3 emissive = baseColor * baseColor;
                half3 finalColor = (lighting * baseColor) + emissive;
                finalColor = MixFog(finalColor, input.fogFactor);

                return half4(finalColor, 1.0);
            }

            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Off

            HLSLPROGRAM

            #pragma vertex ShadowVertex
            #pragma hull TessHull
            #pragma domain ShadowDomain
            #pragma fragment ShadowFragment

            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct ShadowVaryings
            {
                float4 positionHCS : SV_POSITION;
            };

            TessControlPoint ShadowVertex(Attributes input)
            {
                return TessVertex(input);
            }

            [domain("tri")]
            ShadowVaryings ShadowDomain(
                TessFactors factors,
                const OutputPatch<TessControlPoint, 3> patch,
                float3 barycentricCoordinates : SV_DomainLocation)
            {
                ShadowVaryings output;

                float3 positionOS =
                    patch[0].positionOS.xyz * barycentricCoordinates.x +
                    patch[1].positionOS.xyz * barycentricCoordinates.y +
                    patch[2].positionOS.xyz * barycentricCoordinates.z;

                float3 normalOS = normalize(
                    patch[0].normalOS * barycentricCoordinates.x +
                    patch[1].normalOS * barycentricCoordinates.y +
                    patch[2].normalOS * barycentricCoordinates.z
                );

                float2 uv =
                    patch[0].uv * barycentricCoordinates.x +
                    patch[1].uv * barycentricCoordinates.y +
                    patch[2].uv * barycentricCoordinates.z;

                positionOS = ApplyTwistDisplacement(positionOS, normalOS, uv);

                float3 positionWS = TransformObjectToWorld(positionOS);
                float3 normalWS = TransformObjectToWorldNormal(normalOS);

                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    float3 lightDirectionWS = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDirectionWS = _LightDirection;
                #endif

                positionWS = ApplyShadowBias(positionWS, normalWS, lightDirectionWS);
                output.positionHCS = TransformWorldToHClip(positionWS);

                #if UNITY_REVERSED_Z
                    output.positionHCS.z = min(output.positionHCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    output.positionHCS.z = max(output.positionHCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif

                return output;
            }

            half4 ShadowFragment(ShadowVaryings input) : SV_Target
            {
                return 0;
            }

            ENDHLSL
        }
    }

    FallBack Off
}
