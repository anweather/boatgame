// The forest island's trees and the islands' plants (B150, ForestShapes, ForestStand, PlantStand): moved in the wind (B165, Sway.hlsl), drawn many at a time from a buffer of their places (_Trees), coloured in their vertices (grey bark, dark leaves, amber resin that glints, its gloss in alpha), lit by the sun through the canopy's shadows and by the sky (less under the crowns, a little darker near the ground), each tree a little lighter or darker from its place and a plant's hue turned within its kind's own range (_Tint, F60; with _GreenFromGround both, and a greying, from the place's bottom row, PlantGreen, #1123), a leaf's pale underside where it is seen from behind or flicked over by a strong wind (_Undersides, the underside colour in uv2), and thinned by the air (Air.hlsl) as the island's ground is; each place's dither band in its bottom row (StandIn.hlsl, TreeLevels), so a tree crossing a line cross-fades between its two levels and one fading out thins away. A face drawn carrying the kit's room layer (the starting village's thatch) is lit as its room is where it lies in one (KitIndoors.hlsl).
Shader "Boat/Forest Tree"
{
    Properties
    {
        _FootLight ("The sky's light at a foot", Float) = 0.35
        _Tint ("A place's hue turn from, to (degrees), brightness from, to", Vector) = (0, 0, 0.8, 1.2)
        _GreenFromGround ("Hue, brightness and greying read from the place: its hue steps, 0 off", Float) = 0
        _Undersides ("Leaves show their own undersides", Float) = 0
        _LeafFlash ("The wind's share of flicked leaves, and its phase", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Air/Shaders/Air.hlsl"
        #include "Sway.hlsl"
        #include "StandIn.hlsl"
        #include "../../World/Shaders/KitIndoors.hlsl"

        StructuredBuffer<float4x4> _Trees;
        float _FootLight;
        float4 _Tint;
        float _Undersides;
        float _GreenFromGround;
        float4 _LeafFlash;

        half3 HueTurned(half3 c, float degrees)
        {
            float a = radians(degrees);
            float3 k = float3(0.57735, 0.57735, 0.57735);
            float ca = cos(a);
            return c * ca + cross(k, c) * sin(a) + k * dot(k, c) * (1.0 - ca);
        }

        half3 Greyed(half3 c, float share)
        {
            return lerp(c, dot(c, half3(0.2126, 0.7152, 0.0722)).xxx, share);
        }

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
            #include "../../World/Shaders/FireLight.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                float4 underOS : TEXCOORD2;
                float4 sway : TEXCOORD3;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                half4 color : COLOR;
                float under : TEXCOORD2;
                nointerpolation float2 band : TEXCOORD3;
                half3 underside : TEXCOORD4;
                float flash : TEXCOORD5;
            };

            Varyings Vert(Attributes input, uint id : SV_InstanceID)
            {
                Varyings o;
                o.positionWS = SwayedTreePoint(input.positionOS.xyz, input.sway, id);
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.normalWS = TreeNormal(input.normalOS, id);
                float3 root = TreePoint(float3(0, 0, 0), id);
                float tone = frac(sin(dot(root.xz, float2(12.9898, 78.233))) * 43758.5453);
                float hue = frac(sin(dot(root.xz, float2(39.3467, 11.135))) * 24634.6345);
                float grey = 0.0;
                if (_GreenFromGround > 0.5)
                {
                    float held = _Trees[id]._m32;
                    hue = floor(held) / _GreenFromGround;
                    grey = frac(held);
                    tone = _Trees[id]._m33;
                }
                float turn = lerp(_Tint.x, _Tint.y, hue);
                float bright = lerp(_Tint.z, _Tint.w, tone);
                o.color = half4(max(HueTurned(input.color.rgb, turn), 0.0) * bright, input.color.a);
                half3 back = _Undersides > 0.5 ? input.underOS.rgb : input.color.rgb;
                o.underside = max(HueTurned(back, turn), 0.0) * bright;
                if (_GreenFromGround > 0.5)
                {
                    o.color.rgb = Greyed(o.color.rgb, grey);
                    o.underside = Greyed(o.underside, grey);
                }
                float windy = _LeafFlash.x;
                float flick = sin(_LeafFlash.y * 1.7 + input.sway.z * 5.0 + 9.0 * input.sway.y + root.x * 0.37 + root.z * 0.21);
                o.flash = _Undersides * windy * saturate((flick - 1.0 + 0.9 * windy) * 3.0) * step(0.001, input.sway.y);
                o.under = saturate(input.positionOS.y / 18.0);
                o.band = StandInBand(_Trees[id]);
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                StandInClip(input.positionCS.xy, input.band);
                float3 p = input.positionWS;
                float3 n = normalize(input.normalWS) * (front ? 1.0 : -1.0);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                float sunHere = CloudShadow(p.xz);
                float3 view = normalize(_WorldSpaceCameraPos - p);
                half3 sun = light.color * light.shadowAttenuation * sunHere;
                half roomSky;
                half3 roomLit;
                bool inRoom = KitIndoors(p, n, roomSky, roomLit);
                half3 lit = sun * saturate(dot(n, light.direction)) + SampleSH(n) * (lerp(_FootLight, 1.0, input.under) * (inRoom ? roomSky : half(1.0))) + roomLit + FireLightOn(p, n, 0.5, _EffectTime);
                half3 glint = sun * pow(saturate(dot(n, normalize(light.direction + view))), 40.0) * input.color.a * 1.5;
                float back = dot(normalize(input.normalWS), view) < 0.0 ? 1.0 : input.flash;
                half3 albedo = lerp(input.color.rgb, input.underside, back);
                return half4(Aired(albedo * lit + glint, p), 1.0);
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
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma fragment Frag
                        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 sway : TEXCOORD3;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                nointerpolation float2 band : TEXCOORD0;
            };

            Varyings Vert(Attributes input, uint id : SV_InstanceID)
            {
                Varyings o;
                float3 positionWS = SwayedTreePoint(input.positionOS.xyz, input.sway, id);
                float3 normalWS = TreeNormal(input.normalOS, id);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - positionWS);
                #else
                float3 toLight = _LightDirection;
                #endif
                float4 positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, toLight)));
                o.positionCS = positionCS;
                o.band = StandInBand(_Trees[id]);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                StandInClip(input.positionCS.xy, input.band);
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

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                nointerpolation float2 band : TEXCOORD0;
            };

            Varyings Vert(Attributes input, uint id : SV_InstanceID)
            {
                Varyings o;
                o.positionCS = TransformWorldToHClip(WorldBent(SwayedTreePoint(input.positionOS.xyz, input.sway, id)));
                o.band = StandInBand(_Trees[id]);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                StandInClip(input.positionCS.xy, input.band);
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
                nointerpolation float2 band : TEXCOORD1;
            };

            Varyings Vert(Attributes input, uint id : SV_InstanceID)
            {
                Varyings o;
                o.positionCS = TransformWorldToHClip(WorldBent(SwayedTreePoint(input.positionOS.xyz, input.sway, id)));
                o.normalWS = TreeNormal(input.normalOS, id);
                o.band = StandInBand(_Trees[id]);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                StandInClip(input.positionCS.xy, input.band);
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
    Fallback "Boat/Far Island"
}
