// The forest island's trees (B150, ForestShapes, ForestStand): moved in the wind (B165, Sway.hlsl), drawn many at a time from a buffer of their places (_Trees), coloured in their vertices (grey bark, dark leaves, amber resin that glints, its gloss in alpha), lit by the sun through the canopy's shadows and by the sky (less under the crowns, a little darker near the ground), each tree a little lighter or darker from its place, and thinned by the air (Air.hlsl) as the island's ground is.
Shader "Boat/Forest Tree"
{
    Properties
    {
        _FootLight ("The sky's light at a foot", Float) = 0.35
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "CloudShadow.hlsl"
        #include "Air.hlsl"
        #include "Sway.hlsl"

        StructuredBuffer<float4x4> _Trees;
        float _FootLight;

        float3 TreePoint(float3 p, uint id)
        {
            return mul(_Trees[id], float4(p, 1.0)).xyz;
        }

        float3 SwayedTreePoint(float3 p, float4 sway, uint id)
        {
            float3 foot = TreePoint(float3(0, 0, 0), id);
            float tall = length(float3(_Trees[id]._m01, _Trees[id]._m11, _Trees[id]._m21));
            float2 way = SwayWay();
            float3 moved = SwayMoved(float3(0, 0, 0), float4(sway.x * tall, sway.yzw), float4(0, 0, 0, 0), float3(way.x, 0, way.y), float3(0, 1, 0), GrassGust(foot.xz), SwayTreePhase(foot.xz));
            return TreePoint(p, id) + moved;
        }

        float3 TreeNormal(float3 n, uint id)
        {
            return normalize(mul((float3x3)_Trees[id], n));
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
                        #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                float4 sway : TEXCOORD3;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                half4 color : COLOR;
                float under : TEXCOORD2;
            };

            Varyings Vert(Attributes input, uint id : SV_InstanceID)
            {
                Varyings o;
                o.positionWS = SwayedTreePoint(input.positionOS.xyz, input.sway, id);
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.normalWS = TreeNormal(input.normalOS, id);
                float3 root = TreePoint(float3(0, 0, 0), id);
                float tone = frac(sin(dot(root.xz, float2(12.9898, 78.233))) * 43758.5453);
                o.color = half4(input.color.rgb * (0.8 + 0.4 * tone), input.color.a);
                o.under = saturate(input.positionOS.y / 18.0);
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 p = input.positionWS;
                float3 n = normalize(input.normalWS) * (front ? 1.0 : -1.0);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                float sunHere = CloudShadow(p.xz);
                float3 view = normalize(_WorldSpaceCameraPos - p);
                half3 sun = light.color * light.shadowAttenuation * sunHere;
                half3 lit = sun * saturate(dot(n, light.direction)) + SampleSH(n) * lerp(_FootLight, 1.0, input.under);
                half3 glint = sun * pow(saturate(dot(n, normalize(light.direction + view))), 40.0) * input.color.a * 1.5;
                return half4(AiredBy(input.color.rgb * lit + glint, length(p - _WorldSpaceCameraPos)), 1.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
                        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 sway : TEXCOORD3;
            };

            float4 Vert(Attributes input, uint id : SV_InstanceID) : SV_POSITION
            {
                float3 positionWS = SwayedTreePoint(input.positionOS.xyz, input.sway, id);
                float3 normalWS = TreeNormal(input.normalOS, id);
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection));
                #if UNITY_REVERSED_Z
                positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return positionCS;
            }

            half4 Frag() : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 sway : TEXCOORD3;
            };

            float4 Vert(Attributes input, uint id : SV_InstanceID) : SV_POSITION
            {
                return TransformWorldToHClip(WorldBent(SwayedTreePoint(input.positionOS.xyz, input.sway, id)));
            }

            half4 Frag() : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            
            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 sway : TEXCOORD3;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings Vert(Attributes input, uint id : SV_InstanceID)
            {
                Varyings o;
                o.positionCS = TransformWorldToHClip(WorldBent(SwayedTreePoint(input.positionOS.xyz, input.sway, id)));
                o.normalWS = TreeNormal(input.normalOS, id);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
    Fallback "Boat/Far Island"
}
