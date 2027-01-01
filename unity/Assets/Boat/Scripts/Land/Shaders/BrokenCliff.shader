// An island's cliffs in broken rock (#1660, BrokenCliffsStep): the Evening Door's painting of broken rock (BrokenRock.hlsl) in this island's own
// colours, each corner carrying how lately it broke, its tone, its bed and how open it lies; lit by the sun with shadows, the sky, the clouds' shade
// and the fires near it, wet at the sea's edge, under the sea and through the air as the island's ground is. Both sides of a face are drawn: a
// pinhole at a seam shows the dark inside of the rock. While a chunk changes its fineness (RockFade) the old skin and the new each keep their own share
// of the screen's dots (_RockBand). The rock under the city above the clouds (_ROCK_PEAK) is the worn gorge's with beds and joints laid over it
// (PeakRock.hlsl), lit by its town's lamps (CanopyLight.hlsl). The stone of the islands of pools (_ROCK_POOLS) is PoolRock.hlsl's. A loose stone laid
// many at a draw is painted by its place in the island (_RockPlace, w 1).
Shader "Boat/Broken Cliff"
{
    Properties
    {
        _RockOld ("Old stone, as light", Vector) = (0.215, 0.18, 0.14, 1)
        _RockDark ("Weather's dark runs, as light", Vector) = (0.07, 0.061, 0.052, 1)
        _RockFresh ("A fresh break, as light", Vector) = (0.4, 0.352, 0.285, 1)
        _RockSoft ("A soft bed, as light", Vector) = (0.235, 0.125, 0.075, 1)
        _RockTurf ("Turf on the ledges, as light", Vector) = (0.09, 0.115, 0.035, 1)
        [HideInInspector] _RockLawn ("", Vector) = (0, 0, 0, 0)
        [HideInInspector] _RockLaid ("", Vector) = (0, 0, 0, 0)
        [HideInInspector] _RockBedded ("", Vector) = (0, 0, 0, 0)
        [HideInInspector] _RockParted ("", Vector) = (0, 0, 0, 0)
        [HideInInspector] _RockLined ("", Vector) = (0, 0, 0, 0)
        [HideInInspector] _RockWatered ("", Vector) = (0, 0, 0, 0)
        [HideInInspector] _RockFlowsLow ("", Vector) = (0, 0, 0, 0)
        [HideInInspector] _RockFlowsHigh ("", Vector) = (0, 0, 0, 0)
        [HideInInspector] _RockFlowsWay ("", Vector) = (0, 0, 0, 0)
        [HideInInspector] _RockFlowsWorn ("", Vector) = (0, 0, 0, 0)
        [HideInInspector] _GorgeOld ("", Vector) = (0, 0, 0, 0)
        [HideInInspector] _GorgeDark ("", Vector) = (0, 0, 0, 0)
        [HideInInspector] _RockBand ("", Vector) = (0, 1, 0, 0)
        [HideInInspector] _RockEdged ("", Vector) = (34, 20, 0, 0)
        [HideInInspector] _RockPlace ("", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #define _MAIN_LIGHT_SHADOWS_CASCADE 1
        #define _SHADOWS_SOFT 1
        #define AIR_LOOKS
        #ifdef _ROCK_MASSES_WORN
        #define _ROCK_MASSES 1
        #define ROCK_WORN
        #endif
        #ifdef _ROCK_GMASSES_WORN
        #define _ROCK_GMASSES 1
        #define ROCK_WORN
        #endif
        #ifdef _ROCK_STEM
        #define _ROCK_PEAK 1
        #endif
        #ifdef _ROCK_GMASSES
        #define _ROCK_GORGE 1
        #define _ROCK_MASSES 1
        #endif
        #if defined(_ROCK_FLOWS) || defined(_ROCK_MASSES)
        #define _ROCK_LAYERS 1
        #endif
        #if defined(_ROCK_FEET) || defined(_ROCK_FEET_LAYERS)
        #define _CLIFF_FEET 1
        #endif
        #ifdef _ROCK_FEET_LAYERS
        #define _ROCK_LAYERS 1
        #endif
        #ifdef _ROCK_GORGE_LAYERS
        #define _ROCK_GORGE 1
        #define _ROCK_LAYERS 1
        #endif
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Light/Shaders/LowSun.hlsl"
        #include "../../Sea/Shaders/Underwater.hlsl"
        #define PEAK_CLOUD
        #include "../../Air/Shaders/Air.hlsl"
        #include "../../Light/Shaders/FireLight.hlsl"
        #include "../../Look/Shaders/StandIn.hlsl"
        #ifdef _ROCK_PEAK
        #define _ROCK_GORGE
        #include "../../Light/Shaders/CanopyLight.hlsl"
        #include "PeakRock.hlsl"
        #endif
        #include "BrokenRock.hlsl"
        #ifdef ROCK_WORN
        #include "WornRock.hlsl"
        #endif
        #ifdef _CLIFF_FEET
        #include "CliffFeet.hlsl"
        #endif
        #ifdef _ROCK_POOLS
        #include "PoolRock.hlsl"
        #endif

        #ifdef _HEAP_GRIT
        #include "HeapGrit.hlsl"
        #endif

        CBUFFER_START(UnityPerMaterial)
        float4 _RockOld, _RockDark, _RockFresh, _RockSoft, _RockTurf, _RockLawn, _RockLaid, _RockBedded, _RockParted, _RockLined, _RockWatered;
        float4 _RockFlowsLow, _RockFlowsHigh, _RockFlowsWay, _RockFlowsWorn, _GorgeOld, _GorgeDark, _RockBand, _RockPlace, _RockEdged;
        CBUFFER_END

        float _SeaLevel, _SeaUnder;
        TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
        #include "../../Sea/Shaders/UnderClear.hlsl"

        static const float InsideDark = 0.25, OpenLeast = 0.16, OpenMost = 1.05, UpSky = 0.3, LevelSky = 0.78, FromBelow = 0.14, GorgeLeast = 0.52, GorgeMost = 1.25;
        static const float PoolLeast = 0.35, PoolMost = 1.2, PoolBounce = 0.3;

        float3 WayOf(float4 way)
        {
            return normalize(way.xyz * 2.0 - 1.0);
        }

        float3 PlaceOf(float3 positionOS, float3 positionWS)
        {
            return _RockPlace.w > 0.5 ? positionWS - _RockPlace.xyz : positionOS;
        }

        BrokenStone StoneHere()
        {
            BrokenStone s;
            s.old = _RockOld.rgb;
            s.dark = _RockDark.rgb;
            s.pale = _RockFresh.rgb;
            s.rust = _RockSoft.rgb;
            s.turfDeep = _RockTurf.rgb * 0.75;
            s.turfPale = _RockTurf.rgb * 1.3;
            s.lee = 1.0 - _RockTurf.w;
            return s;
        }

        #ifdef _ROCK_GORGE
        BrokenStone GorgeStone()
        {
            BrokenStone s = StoneHere();
            s.old = _GorgeOld.rgb;
            s.dark = _GorgeDark.rgb;
            return s;
        }
        #endif

        #ifdef _ROCK_LAYERS
        RockPage PageHere()
        {
            RockPage page;
            page.laid = _RockLaid;
            page.bedded = _RockBedded;
            page.parted = _RockParted;
            page.lined = _RockLined;
            page.watered = _RockWatered;
            #if defined(_ROCK_FLOWS) || defined(_ROCK_MASSES)
            page.low = _RockFlowsLow;
            page.high = _RockFlowsHigh;
            page.way = _RockFlowsWay;
            page.worn = _RockFlowsWorn;
            #endif
            return page;
        }
        #endif
        #ifdef _CLIFF_FEET
        BrokenStone StoneFallen(float tone)
        {
            BrokenStone s = StoneHere();
            #ifdef _ROCK_LAYERS
            if (_RockParted.x > 2.5 && _RockLined.y > 0.5)
            {
                half3 kind = lerp(half3(1.2, 0.96, 0.81), half3(1.07, 1.0, 0.89), tone);
                s.old = dot(s.old, 0.333) * kind;
                s.pale = lerp(s.old, dot(s.pale, 0.333) * kind, 0.45);
            }
            #endif
            return s;
        }
        #endif

        #ifdef _HEAP_GRIT
        BrokenRock GritHere(float3 at, float3 n, float fresh, float lies, float footprint)
        {
            BrokenStone s = StoneHere();
            half3 plain = lerp(dot(s.old, 0.333), s.old, 0.55), cool = plain, warm = plain * half3(1.15, 1.0, 0.84);
            #ifdef _ROCK_MASSES
            [branch] if (_RockLined.y > 1.5)
            {
                cool = dot(s.old, 0.333) * FacedWeathered;
                warm = dot(s.old, 0.333) * FacedWarm;
            }
            #endif
            return HeapGritOf(s, cool, warm, at, n, fresh, lies, footprint);
        }
        #endif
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
            #pragma multi_compile _ DARK_PLACES
            #pragma target 4.5
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
#pragma multi_compile_local _ _ROCK_COLUMNS _ROCK_LAYERS _ROCK_GORGE _ROCK_GORGE_LAYERS _ROCK_PEAK _ROCK_STEM _ROCK_FLOWS _ROCK_CALM _ROCK_FEET _ROCK_FEET_LAYERS _ROCK_POOLS _ROCK_MASSES _ROCK_GMASSES _ROCK_MASSES_WORN _ROCK_GMASSES_WORN
            #pragma multi_compile_fragment _ _ROCK_PLAIN
            #pragma multi_compile_local_fragment _ _HEAP_GRIT
            #pragma shader_feature_local _ROCK_PAVED
            #pragma shader_feature_local_fragment _ROCK_PAVED_DEEP
            #ifdef _ROCK_PAVED
            #include "PavedRock.hlsl"
            #endif
            #ifdef _ROCK_STEM
            #include "SeaThrown.hlsl"
            #endif
            #include "../../Light/Shaders/GroundShade.hlsl"
            #define DARK_HAND_SHADOW FireLightShadow
            #include "../../Dark/Shaders/DarkPlaces.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                half4 look : COLOR;
                float4 way : TEXCOORD0;
                #ifdef DARK_PLACES
                DARK_CORNER
                #endif
                #ifdef ROCK_WORN
                WORN_CORNER
                #endif
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 local : TEXCOORD2;
                nointerpolation half3 kind : TEXCOORD3;
                half open : TEXCOORD4;
                #ifdef _CLIFF_FEET
                half share : TEXCOORD5;
                #endif
                #ifdef _ROCK_GORGE
                nointerpolation half plain : TEXCOORD6;
                half2 damp : TEXCOORD5;
                half3 shares : TEXCOORD7;
                #endif
                #ifdef DARK_PLACES
                half4 darkLight : TEXCOORD8;
                half4 darkFrom : TEXCOORD9;
                #endif
                #ifdef _ROCK_PAVED
                float edge : TEXCOORD10;
                #endif
                #ifdef ROCK_WORN
                float3 fromEye : TEXCOORD18;
                WORN_CARRIED(TEXCOORD11, TEXCOORD12, TEXCOORD13, TEXCOORD14, TEXCOORD15, TEXCOORD16, TEXCOORD17)
                #endif
            };

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(WayOf(input.way));
                o.local = PlaceOf(input.positionOS.xyz, o.positionWS);
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.kind = input.look.rgb;
                o.open = input.look.a;
                #ifdef ROCK_WORN
                o.fromEye = o.positionWS - _WorldSpaceCameraPos;
                WORN_CARRY(o, input, o.fromEye)
                #endif
                #ifdef _CLIFF_FEET
                o.share = input.way.w;
                #endif
                #ifdef _ROCK_PAVED
                o.edge = (input.way.w * 2.0 - 1.0) * PavedReach;
                #endif
                #ifdef _ROCK_GORGE
                bool soil = input.look.b > 0.1 && input.look.b < 0.3;
                o.damp = half2(input.look.r, soil ? 0.5 : input.look.g);
                o.shares = half3(soil ? input.look.g : 0.0, input.look.b > 0.3 && input.look.b < 0.7 ? 1.0 : 0.0, input.look.b > 0.7 ? 1.0 : 0.0);
                o.plain = input.way.w < 0.5 ? 1.0 : 0.0;
                #endif
                #ifdef DARK_PLACES
                DarkLaid(input.darkFirst, input.darkSecond, input.darkWay, input.darkThrown, _MainLightColor.rgb, o.darkLight, o.darkFrom);
                #endif
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                StandInClip(input.positionCS.xy, _RockBand.xy);
                float3 p = input.positionWS;
                float3 n = normalize(input.normalWS);
                #ifdef ROCK_WORN
                WornAt worn = WORN_CUT(input, _RockEdged.xy, input.local, input.open, front);
                float3 deeper = input.fromEye * (worn.into / length(input.fromEye));
                bool turned = !front && worn.near > 0.5;
                float3 wornN = turned ? worn.n : normalize(n + worn.n);
                n = turned ? wornN : n;
                front = front || turned;
                #endif
                #ifdef _ROCK_PEAK
                float beds = PeakBeds(input.local, distance(p, _WorldSpaceCameraPos), input.kind.b, n);
                #endif
                #ifdef _ROCK_POOLS
                float inside = front || input.kind.b > 0.7 ? 1.0 : InsideDark;
                #else
                float inside = front ? 1.0 : InsideDark;
                #endif
                float footprint = max(length(ddx(input.local)), length(ddy(input.local)));
                #ifdef ROCK_WORN
                input.local += deeper;
                #endif
                float lies = input.open * input.open;
                float bed = input.kind.b;
                float4 look = float4(input.kind.r, input.kind.g, bed > 0.375 && bed < 0.75 ? 1.0 : 0.0, bed > 0.75 ? 1.0 : bed > 0.125 && bed < 0.375 ? 0.5 : 0.0);
                float3 at = float3(input.local.x, p.y - _SeaLevel, input.local.z);
                #ifdef ROCK_WORN
                at.y += deeper.y;
                #endif
                #ifdef DARK_PLACES
                RockGrows = input.darkFrom.w < -0.5 ? 1.0 : smoothstep(0.12, 0.4, input.darkLight.a);
                #endif
                #ifdef _CLIFF_FEET
                bool heap = bed > 0.75, block = bed > 0.03 && bed < 0.125;
                BrokenRock rock = (BrokenRock)0;
                #ifdef _ROCK_LAYERS
                [branch] if (!heap && !block) rock = LayeredRockOf(StoneHere(), PageHere(), at, n, look, lies, footprint);
                else [branch] if (block || n.y < FeetSteepUnder)
                #else
                [branch] if (!heap || n.y < FeetSteepUnder)
                #endif
                {
                    FeetBlockHere = block ? 1.0 : 0.0;
                    BrokenStone stone = StoneHere();
                    if (heap || block) stone = StoneFallen(look.y);
                    rock = BrokenRockOf(stone, at, n, heap ? float4(look.xyz, 0.0) : look, lies, footprint);
                }
                [branch] if (heap) rock = FeetGroundOf(rock, StoneFallen(0.5), _RockLawn.rgb, at, n, input.share, input.kind.r, lies, footprint);
                [branch] if (block) rock = FeetBlockOf(rock, _RockLawn.rgb, at, n, look, lies, footprint);
                #elif defined(_ROCK_POOLS)
                BrokenRock rock = PoolRockOf(StoneHere(), input.local, n, input.kind.r, input.kind.g, floor(input.kind.b * 3.99), input.open, footprint);
                #elif defined(_ROCK_COLUMNS)
                BrokenRock rock = StandingRockOf(StoneHere(), input.local, at, n, look, lies, footprint);
                #elif defined(_ROCK_GORGE)
                BrokenRock rock;
                [branch] if (input.plain > 0.5)
                {
                    #if defined(_ROCK_MASSES)
                    rock = MassedRockOf(StoneHere(), PageHere(), at, n, look, lies, footprint);
                    #elif defined(_ROCK_LAYERS)
                    rock = LayeredRockOf(StoneHere(), PageHere(), at, n, look, lies, footprint);
                    #else
                    rock = BrokenRockOf(StoneHere(), at, n, look, lies, footprint);
                    #endif
                }
                else rock = GorgeRockOf(GorgeStone(), input.local, at, n, input.damp.r, input.damp.g, input.shares, lies, footprint);
                #elif defined(_HEAP_GRIT)
                BrokenRock rock;
                [branch] if (bed > 0.8 && bed < 0.95) rock = GritHere(at, n, look.x, lies, footprint);
                #if defined(_ROCK_MASSES)
                else rock = MassedRockOf(StoneHere(), PageHere(), at, n, look, lies, footprint);
                #elif defined(_ROCK_LAYERS)
                else rock = LayeredRockOf(StoneHere(), PageHere(), at, n, look, lies, footprint);
                #else
                else rock = BrokenRockOf(StoneHere(), at, n, look, lies, footprint);
                #endif
                #elif defined(_ROCK_MASSES)
                BrokenRock rock = MassedRockOf(StoneHere(), PageHere(), at, n, look, lies, footprint);
                #elif defined(_ROCK_LAYERS)
                BrokenRock rock = LayeredRockOf(StoneHere(), PageHere(), at, n, look, lies, footprint);
                #elif defined(_ROCK_PAVED)
                BrokenRock rock = (BrokenRock)0;
                float laid = 0.0;
                float2 slope = PavedSlope(at, input.edge), run = 0.0;
                #ifdef _ROCK_PAVED_DEEP
                run = PavedRun(p, n);
                #endif
                [branch] if (input.edge > PavedTo) rock = PavedRockOf(StoneHere(), at, lies, footprint, input.edge, slope, run, laid);
                [branch] if (laid < 1.0)
                {
                    BrokenRock bare = BrokenRockOf(StoneHere(), at, n, look, lies, footprint);
                    rock.colour = lerp(bare.colour, rock.colour, laid);
                    rock.bump = lerp(bare.bump, rock.bump, laid);
                    rock.wet = lerp(bare.wet, rock.wet, laid);
                }
                #else
                BrokenRock rock = BrokenRockOf(StoneHere(), at, n, look, lies, footprint);
                #endif
                #ifdef _ROCK_PEAK
                PeakFloor(input.local, normalize(input.normalWS), input.kind.b, footprint, _RockOld.rgb, rock);
                #endif
                #ifdef ROCK_WORN
                n = wornN;
                rock.colour *= 1.0 + (0.3 * worn.turned + 0.12 * worn.bitten) * (1.0 - rock.wet);
                #endif
                float3 bent = normalize(n - (rock.bump - n * dot(rock.bump, n)));
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                float sunHere = CloudShadow(p.xz) * light.shadowAttenuation;
                #ifdef _ROCK_GORGE
                float open = saturate(LevelSky + UpSky * n.y) * lerp(input.plain > 0.5 ? OpenLeast : GorgeLeast, input.plain > 0.5 ? OpenMost : GorgeMost, lies);
                open = lerp(open, max(open, 0.85), input.plain > 0.5 ? 0.0 : input.shares.z);
                #elif defined(_ROCK_POOLS)
                float open = saturate(LevelSky + UpSky * n.y) * lerp(PoolLeast, PoolMost, input.open);
                #else
                float open = saturate(LevelSky + UpSky * n.y) * lerp(OpenLeast, OpenMost, lies);
                #endif
                #ifdef DARK_PLACES
                DarkHere dark = DarkOf(input.darkLight, input.darkFrom, p, n, bent, light.color, 0.0);
                sunHere *= dark.sun;
                open = lerp(min(open, dark.sky), open, smoothstep(0.5, 0.95, dark.sky));
                #endif
                float facing = (saturate(dot(bent, light.direction)) + LowSunGrazing(bent, light.direction)) * saturate(dot(n, light.direction) * 6.0 + 0.3);
                float under = saturate(0.3 - n.y * 0.7) * saturate(light.direction.y) * lerp(0.4, 1.0, lies);
                half3 fromBelow = light.color * (FromBelow * under * CloudShadow(p.xz));
                #ifdef _ROCK_POOLS
                fromBelow = light.color * half3(1.0, 0.93, 0.82) * (PoolBounce * saturate(0.65 - n.y * 0.7) * saturate(light.direction.y) * lerp(0.3, 1.0, input.open) * CloudShadow(p.xz));
                #endif
                half3 lit = light.color * (facing * sunHere) + SampleSH(bent) * (open * GroundShadeAt(input.positionCS)) + fromBelow;
                lit += FireLightShadowedOn(p, bent, 0.25, _EffectTime, GetNormalizedScreenSpaceUV(input.positionCS));
                #ifdef _ROCK_PEAK
                rock.colour *= beds;
                [branch] if (CanopiesHere()) lit += CanopyLamps(p, bent, 0.0);
                #endif
                #ifdef DARK_PLACES
                lit += dark.lamps + HandLampsOn(p, bent, GetNormalizedScreenSpaceUV(input.positionCS)) - fromBelow * (1.0 - dark.sun);
                #endif
                #ifdef _ROCK_STEM
                float3 over = float3(p.x, p.y - _SeaLevel, p.z);
                float thrown = ThrownNets(over, n, light.direction, _EffectTime, footprint) * ThrownIn(lies);
                [branch] if (thrown > 0.0)
                {
                    float3 from = ThrownFrom(over, light.direction) + float3(0.0, _SeaLevel, 0.0);
                    lit += light.color * half3(0.8, 1.0, 0.92) * (thrown * CloudShadow(from.xz) * MainLightRealtimeShadow(TransformWorldToShadowCoord(from)));
                }
                lit += ThrownSky(over, n, _EffectTime, footprint, SampleSH(half3(0.0, 1.0, 0.0))) * ThrownIn(lies);
                #endif
                float3 view = normalize(_WorldSpaceCameraPos - p);
                float glance = 0.03 + 0.3 * pow(1.0 - saturate(dot(bent, view)), 5.0);
                float gleam = pow(saturate(dot(bent, normalize(light.direction + view))), 40.0) * sunHere * 0.35;
                #ifdef _ROCK_GORGE
                float3 smooth = normalize(lerp(n, bent, 0.3));
                glance = 0.03 + 0.2 * pow(1.0 - saturate(dot(smooth, view)), 5.0);
                half3 glint = light.color * gleam + SampleSH(reflect(-view, smooth)) * (glance * open);
                #else
                half3 glint = light.color * gleam + SampleSH(reflect(-view, bent)) * (glance * open);
                #endif
                #ifdef _ROCK_POOLS
                glint += light.color * (PoolFlash(bent, light.direction, view) * sunHere);
                #endif
                half3 colour = (rock.colour * lit + glint * rock.wet) * inside;
                bool drowned = _SeaUnder > 0.5;
                [branch] if (drowned && _UnderClear.x > 0.0)
                {
                    drowned = UnderHere(p);
                    [branch] if (drowned) return half4(UnderSeen(UnderLitThing(rock.colour * inside, p, bent, sunHere, footprint), p), 1.0);
                }
                if (drowned)
                {
                    float3 toward = normalize(p - _WorldSpaceCameraPos);
                    return half4(lerp(UnderWater(toward, _EffectTime), colour, AirSeenAt(p)), 1.0);
                }
                #ifdef DARK_PLACES
                return half4(DarkAired(colour, Aired(colour, p), p, dark.sky), 1.0);
                #else
                colour = DulledFar(colour, p, 0.0);
                #ifdef _ROCK_COLUMNS
                float3 toward = p - _WorldSpaceCameraPos;
                float away = length(toward);
                return half4(lerp(HazeToward(toward), colour, AirSeen(away) * ColumnUnsprayed(at.y, away)), 1.0);
                #else
                return half4(Aired(colour, p), 1.0);
                #endif
                #endif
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
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #pragma fragment Frag
            #pragma multi_compile_local_fragment _ STAND_IN_FADES
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 way : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 Vert(Attributes input, out float3 positionWS : TEXCOORD0) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(input);
                positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(WayOf(input.way));
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - positionWS);
                #else
                float3 toLight = _LightDirection;
                #endif
                float4 positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, toLight)));
                return positionCS;
            }

            half4 Frag(float4 positionCS : SV_POSITION, float3 positionWS : TEXCOORD0) : SV_Target
            {
                StandInClip(positionCS.xy, _RockBand.xy);
                LowSunThin(positionWS, _LightDirection, LowSunThinned(positionWS));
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
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ _ROCK_MASSES_WORN _ROCK_GMASSES_WORN

            struct Attributes
            {
                float4 positionOS : POSITION;
                #ifdef ROCK_WORN
                half4 look : COLOR;
                WORN_CORNER
                #endif
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                #ifdef ROCK_WORN
                float3 local : TEXCOORD0;
                half open : TEXCOORD9;
                float3 fromEye : TEXCOORD1;
                WORN_CARRIED(TEXCOORD2, TEXCOORD3, TEXCOORD4, TEXCOORD5, TEXCOORD6, TEXCOORD7, TEXCOORD8)
                #endif
            };

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings o;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(positionWS));
                #ifdef ROCK_WORN
                o.local = input.positionOS.xyz;
                o.open = input.look.a;
                o.fromEye = positionWS - _WorldSpaceCameraPos;
                WORN_CARRY(o, input, o.fromEye)
                #endif
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                StandInClip(input.positionCS.xy, _RockBand.xy);
                #ifdef ROCK_WORN
                WORN_CUT(input, _RockEdged.xy, input.local, input.open, front);
                #endif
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
            #pragma multi_compile_instancing
            #pragma multi_compile_local _ _ROCK_MASSES_WORN _ROCK_GMASSES_WORN

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 way : TEXCOORD0;
                #ifdef ROCK_WORN
                half4 look : COLOR;
                WORN_CORNER
                #endif
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                #ifdef ROCK_WORN
                float3 local : TEXCOORD1;
                half open : TEXCOORD10;
                float3 fromEye : TEXCOORD2;
                WORN_CARRIED(TEXCOORD3, TEXCOORD4, TEXCOORD5, TEXCOORD6, TEXCOORD7, TEXCOORD8, TEXCOORD9)
                #endif
            };

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings o;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(positionWS));
                o.normalWS = TransformObjectToWorldNormal(WayOf(input.way));
                #ifdef ROCK_WORN
                o.local = input.positionOS.xyz;
                o.open = input.look.a;
                o.fromEye = positionWS - _WorldSpaceCameraPos;
                WORN_CARRY(o, input, o.fromEye)
                #endif
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                StandInClip(input.positionCS.xy, _RockBand.xy);
                float3 n = normalize(input.normalWS);
                #ifdef ROCK_WORN
                WornAt worn = WORN_CUT(input, _RockEdged.xy, input.local, input.open, front);
                n = !front && worn.near > 0.5 ? worn.n : normalize(n + worn.n);
                #endif
                return half4(n, 0.0);
            }
            ENDHLSL
        }
    }
}
