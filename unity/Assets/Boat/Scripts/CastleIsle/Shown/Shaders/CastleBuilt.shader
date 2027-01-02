// All that is built on the castle island (#1823), drawn by its own sums (CastleStuffs.hlsl) in the game's light: the sun with its shadows and the clouds', the sky's own light by how
// open a place is, the lamps, the haze. A corner carries its colour, how open it is, its place on its own face in metres and its stuff by number. Paper windows and lanterns glow by
// _CastleNight.
Shader "Boat/Castle Built"
{
    Properties
    {
        _CastleNight("How much the lamps are lit", Range(0.0, 1.0)) = 0.0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Back

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../../Air/Shaders/CloudShadow.hlsl"
        #include "../../../Air/Shaders/GreatShadow.hlsl"
        #define AIR_LOOKS
        #include "../../../Air/Shaders/Air.hlsl"

        CBUFFER_START(UnityPerMaterial)
        float _CastleNight;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 4.5
            #pragma multi_compile_fragment _ LOW_HAZE
            #define _MAIN_LIGHT_SHADOWS_CASCADE 1
            #define _SHADOWS_SOFT 1
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma shader_feature_local_fragment _ DAM_STONE
            #include "CastleStuffs.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 colour : COLOR;
                float3 laid : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 place : TEXCOORD2;
                float2 laid : TEXCOORD3;
                half4 colour : TEXCOORD4;
                nointerpolation float stuff : TEXCOORD5;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = BentClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.place = input.positionOS.xyz;
                o.laid = input.laid.xy;
                o.stuff = input.laid.z;
                o.colour = half4(pow(abs(input.colour.rgb), 2.2), input.colour.a);
                return o;
            }

            half3 Lamps(float3 p, float3 n, float4 positionCS)
            {
                half3 sum = half3(0.0, 0.0, 0.0);
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData = (InputData)0;
                inputData.positionWS = p;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(positionCS);
                uint pixelLightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(pixelLightCount)
                    Light lamp = GetAdditionalLight(lightIndex, p);
                    sum += lamp.color * (lamp.distanceAttenuation * saturate(dot(n, lamp.direction) * 0.75 + 0.25));
                LIGHT_LOOP_END
                #endif
                return sum;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 p = input.positionWS, toEye = _WorldSpaceCameraPos - p, n = normalize(input.normalWS), c = input.colour.rgb, gives = 0.0;
                float far = length(toEye), shine = 0.0, open = input.colour.a;
                float3 view = toEye / max(far, 1e-3);
                CastleStuffed((int)(input.stuff + 0.5), input.laid, far, c, n, shine, gives, open, input.place);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 sun = light.color * (light.shadowAttenuation * CloudShadow(p.xz) * GreatShadow(p));
                float high = saturate(light.direction.y);
                half3 lit = c * (sun * saturate(dot(n, light.direction)) + (SampleSH(n) + light.color * (0.07 * high * saturate(0.5 - 0.5 * n.y))) * open + Lamps(p, n, input.positionCS));
                lit += c * half3(0.19, 0.175, 0.15) * (dot(light.color, half3(0.3333, 0.3333, 0.3333)) * high * smoothstep(0.25, 0.55, 1.0 - open));
                if (shine > 0.0)
                {
                    float3 back = reflect(-view, n);
                    float edge = pow(1.0 - saturate(dot(view, n)), 4.0);
                    half3 mirror = SampleSH(float3(back.x, abs(back.y), back.z)) * open;
                    lit += (shine > 1.0 ? c * mirror * 1.3 : mirror * (0.03 + 0.3 * edge)) * min(shine, 1.0);
                    lit += sun * (pow(saturate(dot(back, light.direction)), 40.0) * shine * 0.35) * (shine > 1.0 ? c : half3(0.4, 0.4, 0.4));
                }
                return half4(Aired(lit + gives, p), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            float4 Vert(float4 at : POSITION, float3 n : NORMAL) : SV_POSITION
            {
                float3 p = TransformObjectToWorld(at.xyz);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - p);
                #else
                float3 toLight = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, TransformObjectToWorldNormal(n), toLight)));
            }

            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Vert(float4 at : POSITION) : SV_POSITION { return BentClip(TransformObjectToWorld(at.xyz)); }

            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings Vert(float4 at : POSITION, float3 n : NORMAL)
            {
                Varyings o;
                o.positionCS = BentClip(TransformObjectToWorld(at.xyz));
                o.normalWS = TransformObjectToWorldNormal(n);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target { return half4(normalize(input.normalWS), 0.0); }
            ENDHLSL
        }
    }
}
