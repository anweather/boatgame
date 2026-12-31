// The forest island's trees and the islands' plants (B150, ForestShapes, ForestStand, PlantStand): moved in the wind (B165, Sway.hlsl), drawn many at a time from a buffer of their places (_Trees), coloured in their vertices (grey bark, dark leaves, amber resin that glints, its gloss in alpha), lit by the sun through the canopy's shadows and by the sky (less under the crowns, a little darker near the ground), each tree a little lighter or darker from its place and a plant's hue turned within its kind's own range (_Tint, F60), a leaf's pale underside where it is seen from behind or flicked over by a strong wind (_Undersides, the underside colour in uv2), and thinned by the air (Air.hlsl) as the island's ground is; each place's dither band in its bottom row (StandIn.hlsl, TreeLevels), so a tree crossing a line cross-fades between its two levels and one fading out thins away. A face drawn carrying the kit's room layer (the starting village's thatch) is lit as its room is where it lies in one (KitIndoors.hlsl).
Shader "Boat/Forest Tree"
{
    Properties
    {
        _FootLight ("The sky's light at a foot", Float) = 0.35
        _Tint ("A place's hue turn from, to (degrees), brightness from, to", Vector) = (0, 0, 0.8, 1.2)
        _Undersides ("Leaves show their own undersides", Float) = 0
        _LeafFlash ("The wind's share of flicked leaves, and its phase", Vector) = (0, 0, 0, 0)
        _Barked ("Its stem is a trunk, furrowed as bark", Float) = 0
        _LitAlike ("Lit alike from both sides, as leaves are", Float) = 0
        _Porous ("A low sun comes through it", Float) = 1
        _LeafCrown ("Its crown's middle and half width", Vector) = (0, 0, 0, 1)
        _LeafLets ("How much its leaves let through, their wax, half the crown's height, the sun its own clumps let by, 1 more at any size", Vector) = (0, 0, 1, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #define _MAIN_LIGHT_SHADOWS_CASCADE 1
        #define _SHADOWS_SOFT 1
        #define AIR_LOOKS
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #define GREAT_SHADOW 1
        #include "../../Air/Shaders/GreatShadow.hlsl"
        #define PEAK_CLOUD
        #include "../../Air/Shaders/Air.hlsl"
        #include "Sway.hlsl"
        #include "PlantsTogether.hlsl"
        #include "StandIn.hlsl"
        #include "../../Light/Shaders/KitIndoors.hlsl"
        #include "../../Light/Shaders/LowSun.hlsl"
        #include "../../Light/Shaders/LeafLight.hlsl"

        StructuredBuffer<float4x4> _Trees;
        float _FootLight;
        float4 _Tint;
        float _Undersides;
        float4 _LeafFlash;
        float _Porous;
        float _LitAlike;

        half3 HueTurned(half3 c, float degrees)
        {
            float a = radians(degrees);
            float3 k = float3(0.57735, 0.57735, 0.57735);
            float ca = cos(a);
            return c * ca + cross(k, c) * sin(a) + k * dot(k, c) * (1.0 - ca);
        }

        float3 TreePoint(float3 p, uint id)
        {
            return mul(_Trees[id], float4(p, 1.0)).xyz;
        }

        float3 SwayedTreePoint(float3 p, float4 sway, uint id)
        {
            float3 foot = TreePoint(float3(0, 0, 0), id);
            if (StandInGone(StandInBand(_Trees[id]))) return foot;
            float tall = length(float3(_Trees[id]._m01, _Trees[id]._m11, _Trees[id]._m21));
            float2 way = SwayWay();
            float3 moved = SwayMoved(float3(0, 0, 0), float4(sway.x * tall, sway.yzw), float4(0, 0, 0, 0), float3(way.x, 0, way.y), float3(0, 1, 0), GrassGust(foot.xz), SwayTreePhase(foot.xz));
            return TreePoint(p, id) + moved;
        }

        float LeafSkyFrom(float share, float leafy)
        {
            return LeafLit() && leafy > 0.0 ? LeafSkyShare(share) : share;
        }

        float LeafWide(uint id)
        {
            return _LeafCrown.w * length(float3(_Trees[id]._m00, _Trees[id]._m10, _Trees[id]._m20));
        }

        float LeafCrownAt(float3 positionWS, uint id)
        {
            float4x4 m = _Trees[id];
            float3 size = float3(_LeafCrown.w * length(float3(m._m00, m._m10, m._m20)), _LeafLets.z * length(float3(m._m01, m._m11, m._m21)), 0.0).xyx;
            return pow(LeafCrown((positionWS - TreePoint(_LeafCrown.xyz, id)) / size, _MainLightPosition.xyz / size), lerp(LeafBushDense, 1.0, LeafStands(size.x)));
        }

        float BarkHash(float2 p)
        {
            p = frac(p * float2(0.1031, 0.1030));
            p += dot(p, p.yx + 33.33);
            return frac((p.x + p.y) * p.y);
        }

        float BarkNoise(float2 p)
        {
            float2 i = floor(p), f = frac(p), u = f * f * (3.0 - 2.0 * f);
            return lerp(lerp(BarkHash(i), BarkHash(i + float2(1, 0)), u.x), lerp(BarkHash(i + float2(0, 1)), BarkHash(i + float2(1, 1)), u.x), u.y);
        }

        half3 BarkFurrows(float3 fromFoot, float3 n)
        {
            float across = abs(n.x) > abs(n.z) ? fromFoot.z : fromFoot.x, seen = saturate(1.5 - 60.0 * fwidth(across));
            float2 at = float2(across + 0.05 * BarkNoise(fromFoot.yy * 3.0 + across), fromFoot.y) + 50.0;
            float furrow = BarkNoise(at * float2(62.0, 6.5)), plate = BarkNoise(at * float2(24.0, 9.0)), broad = BarkNoise(at * float2(4.0, 1.7));
            half3 worn = lerp(half3(0.82, 0.74, 0.62), half3(1.18, 1.16, 1.1), broad);
            return worn * (1.0 - seen * (0.36 * smoothstep(0.55, 0.15, furrow) + 0.2 * smoothstep(0.5, 0.2, plate)));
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
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma multi_compile_local_fragment _ STAND_IN_FADES
            #pragma multi_compile_local _ PLANTS_TOGETHER
            #include "../../Light/Shaders/FireLight.hlsl"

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
                float3 leaf : TEXCOORD6;
                float4 bark : TEXCOORD7;
                #if defined(PLANTS_TOGETHER)
                nointerpolation float2 lets : TEXCOORD8;
                #endif
            };

            Varyings Vert(Attributes input, uint instance : SV_InstanceID)
            {
                uint id = PlantAt(instance);
                Varyings o;
                o.positionWS = SwayedTreePoint(input.positionOS.xyz, input.sway, id);
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.normalWS = TreeNormal(input.normalOS, id);
                float3 root = TreePoint(float3(0, 0, 0), id);
                float tone = frac(sin(dot(root.xz, float2(12.9898, 78.233))) * 43758.5453);
                float hue = frac(sin(dot(root.xz, float2(39.3467, 11.135))) * 24634.6345);
                float turn = lerp(_Tint.x, _Tint.y, hue);
                float bright = lerp(_Tint.z, _Tint.w, tone);
                o.color = half4(max(HueTurned(input.color.rgb, turn), 0.0) * bright, input.color.a);
                half3 back = _Undersides > 0.5 ? input.underOS.rgb : input.color.rgb;
                o.underside = max(HueTurned(back, turn), 0.0) * bright;
                float windy = _LeafFlash.x;
                float flick = sin(_LeafFlash.y * 1.7 + input.sway.z * 5.0 + 9.0 * input.sway.y + root.x * 0.37 + root.z * 0.21);
                o.flash = _Undersides * windy * saturate((flick - 1.0 + 0.9 * windy) * 3.0) * step(0.001, input.sway.y);
                o.under = saturate((TreePoint(input.positionOS.xyz, id).y - root.y) / 18.0);
                o.band = StandInBand(_Trees[id]);
                float3 fromFoot = o.positionWS - root;
                o.bark = float4(fromFoot, max(_Undersides, _Barked) * step(input.sway.y, 0.0));
                bool leafy = LeafLit() && _LeafLets.x > 0.0 && input.sway.y > 0.0;
                o.leaf = leafy ? float3(1.0, LeafCrownAt(o.positionWS, id), LeafOwnShade(_LeafLets.w, LeafWide(id))) : float3(0.0, 1.0, 0.0);
                #if defined(PLANTS_TOGETHER)
                o.lets = _LeafLets.xy;
                #endif
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                #if defined(PLANTS_TOGETHER)
                _LeafLets.xy = input.lets;
                #endif
                StandInClip(input.positionCS.xy, input.band);
                float3 p = input.positionWS;
                float3 n = normalize(input.normalWS) * (front || _LitAlike > 0.5 ? 1.0 : -1.0);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                float sunHere = CloudShadow(p.xz) * GreatShadow(p);
                float3 view = normalize(_WorldSpaceCameraPos - p);
                half3 sun = light.color * light.shadowAttenuation * sunHere;
                half roomSky;
                half3 roomLit;
                bool inRoom = KitIndoors(p, n, roomSky, roomLit);
                half3 lit = sun * saturate(dot(n, light.direction)) + SampleSH(n) * (LeafSkyFrom(lerp(_FootLight, 1.0, input.under), input.leaf.x) * (inRoom ? roomSky : half(1.0))) + roomLit + FireLightOn(p, n, 0.5, _EffectTime);
                half3 glint = sun * pow(saturate(dot(n, normalize(light.direction + view))), 40.0) * input.color.a * 1.5;
                float back = dot(normalize(input.normalWS), view) < 0.0 ? 1.0 : input.flash;
                half3 albedo = lerp(input.color.rgb, input.underside, back);
                [branch] if (input.bark.w > 0.99) albedo *= BarkFurrows(input.bark.xyz, n);
                half3 through = half3(0.0, 0.0, 0.0);
                [branch] if (LeafLit() && input.leaf.x > 0.0 && LeafSeen(view, light.direction))
                {
                    float3 toEye = LeafToEye(normalize(input.normalWS), view);
                    half3 sunIn = light.color * (max(light.shadowAttenuation, input.leaf.z) * sunHere);
                    through = LeafThrough(input.color.rgb, sunIn, SampleSH(-toEye), toEye, view, light.direction, _LeafLets.x * input.leaf.x, input.leaf.y)
                        + LeafGleam(sunIn * input.leaf.y, toEye, view, light.direction, _LeafLets.y * input.leaf.x);
                }
                return half4(Aired(albedo * lit + glint + through, p), 1.0);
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
            #pragma multi_compile_local_fragment _ STAND_IN_FADES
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
                float3 positionWS : TEXCOORD1;
                nointerpolation float thinned : TEXCOORD2;
                float4 fromFoot : TEXCOORD3;
            };

            Varyings Vert(Attributes input, uint instance : SV_InstanceID)
            {
                uint id = PlantAt(instance);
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
                o.positionWS = positionWS;
                float3 foot = TreePoint(float3(0, 0, 0), id);
                o.thinned = _Porous * LowSunThinned(foot);
                o.fromFoot = float4(TreePoint(input.positionOS.xyz, id) - foot, LeafLit() && _LeafLets.w > 0.0 && _LeafLets.w < 1.0 && input.sway.y > 0.0 ? LeafStands(LeafWide(id)) : 0.0);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                StandInClip(input.positionCS.xy, input.band);
                LowSunThin(input.positionWS, _LightDirection, input.thinned);
                [branch] if (LeafLit() && input.fromFoot.w > 0.5) clip(LeafGap(input.fromFoot.xyz, _LightDirection, distance(input.positionWS, _WorldSpaceCameraPos)));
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
            #pragma multi_compile_local_fragment _ STAND_IN_FADES
            #pragma multi_compile_local_vertex _ PLANTS_TOGETHER
            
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

            Varyings Vert(Attributes input, uint instance : SV_InstanceID)
            {
                uint id = PlantAt(instance);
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
            #pragma multi_compile_local_fragment _ STAND_IN_FADES
            #pragma multi_compile_local_vertex _ PLANTS_TOGETHER
            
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

            Varyings Vert(Attributes input, uint instance : SV_InstanceID)
            {
                uint id = PlantAt(instance);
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
