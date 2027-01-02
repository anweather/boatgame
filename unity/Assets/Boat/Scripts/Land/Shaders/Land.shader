// The ground (SeaBed.cs): the sea's bed, the reef and the island, coloured by what it is. Sand at the
// shore and under the water (darker where it is wet), grass and scrub above the beach where the ground
// is gentle, bare rock where it is steep, and coral brown on the reef and the coral heads (the mesh's
// colour says where: r reef, g rock, b the hill path's worn earth). Lit by the sun and the sky, with shadows.
// Palms shade it (B92, PalmPlan): the island's palm shade map darkens the earth round each trunk's foot (r)
// and keeps the sky's light off the ground under each crown (g).
// The grass in layers (B93, GroundLayers.hlsl): lush, dry and bare earth from the island's layer map.
// The grass's colour moves with the wind (B98, GrassWind.hlsl): bands of the blades' pale side running downwind.
// Each island its own colours (B149, GroundPalette): the forest island's black sand, moss, fern and dark basalt come
// in a property block, with how wet it is (_Wet): darker damp ground, glossy rock and puddles in the flat hollows;
// its cliffs jointed into basalt columns (_Columns).
// A generated island's ground in its biome's looks (I08, _MadeLook on its ground's block): the mesh's second set of
// coordinates holds the look's colour (a: on land), and a river or a lake (the colour's a at 0) is drawn as still water.
// Its green looks toned to the home island's and grained by its layers (F42, a over 1: MadeLooks.Toned, MadeTurf).
// Its steep ground in a look that is not turf grained as rock, streaked down the face and banded (F39, CliffGrain), so a pale cliff such as the downs' chalk is not drawn flat white.
// Its loose rocks as RockClose.hlsl has them (667), crusted with lichen by how much each face carries (F62, the mesh's fourth uv from IslandRocks: most on the upper and weather faces of
// rocks on the heights and the weather shore), in the library's lichen colours.
// An island's near and far ground and rocks cross-fade by the LoD dither at their line (F51, SmallLevels, LOD_FADE_CROSSFADE).
// The valley isle's cells drawn on it (I26b, ValleyCells.hlsl): burning ground aglow, scorched charred, wet darker and glossy.
// Lit by the fires near it, flickering (X32, FireLight.hlsl), and shadowed by what stands round a big fire where its Unity light casts shadows (X42).
// The home village's own ground (C149, VillageGroundMap): trodden earth where its plan clears it (r), worn bare and darker down its ways and in rings at its doors and seats (g), damp at
// every foot (b, lusher where it is grass), shaded under and close round what is built (a: C150's baked contact shade at every wall foot, post and stilt, under a raised floor and the
// eaves, with the roofs' drip lines), each edge broken by noise finer than its map; the trodden earth mottled from dark packed earth to pale loose sand with darker duff and small stones,
// its gaps well inside it loose sand and never lush, not the island's ground; its ways and the trodden rings at its doors and seats are worn paths and trodden areas the path kit draws
// (C172), its earth on the lawn the kit's alone, by the ground kind, with none of the village's own trodden earth or damp over it; on the village's own trodden ground the village's earth.
// Its sky light cut by how much of the sky each place sees where its island's map is set (experiment #1536, SkyOpen.hlsl, -sky-openness): at a cliff's foot, in a gully.
// Under a town's great caps it is shaded as the town is and lit by its lamps (CanopyLight.hlsl, all nothing until a town is shown).
// Near the eye what lies on it, with ravelled edges where one ground gives over to the next (#1709, -ground-underfoot, Underfoot.hlsl), compiled in only for the pieces near the eye by their
// own material (LAND_UNDERFOOT, UnderfootStep.cs).
// A stream inland as pale gravel with clear shallow water over it (#1819, -gravel-streams, StreamBanks.hlsl, StreamWater.hlsl), compiled in only for the pieces a stream runs through
// (GRAVEL_STREAMS): there the vertices' blue stain is taken back to turf and the stream drawn from its own finer map.
// On an island whose cliffs are pale beds (-city-rock) steep bare ground is painted as those cliffs are (LAND_FACED, RockFaced.hlsl),
// compiled in only for that island's own copy of the material (FaceShown.cs).
// A steep green slope from some way off is scrub (HillScrub): bushes lit from the sun's side and dark between them, for no tree stands there and it was one smooth green face.
// A hillside keeps the island's own green where it was brown earth, and is grey rock where it is steepest, streaked down its fall, with grass on its ledges (HillWorn).
Shader "Boat/Land"
{
    Properties
    {
        _Sand ("Sand", Color) = (0.78, 0.71, 0.54, 1)
        _Grass ("Grass and scrub", Color) = (0.2, 0.33, 0.12, 1)
        _Lush ("Lush grass", Color) = (0.09, 0.22, 0.07, 1)
        _Dry ("Dry grass", Color) = (0.52, 0.5, 0.27, 1)
        _Earth ("Bare earth", Color) = (0.43, 0.34, 0.23, 1)
        _Rock ("Rock", Color) = (0.3, 0.27, 0.24, 1)
        _Reef ("Reef", Color) = (0.42, 0.33, 0.24, 1)
        _Worn ("Worn earth", Color) = (0.47, 0.39, 0.29, 1)
        _PalmShade ("Palm shade", 2D) = "black" {}
        _PathNear ("How near the worn paths (the path kit)", 2D) = "white" {}
        _PathNearRect ("Its place", Vector) = (0, 0, 0, 0)
        _PathKinds ("The paths' earth by ground", 2D) = "white" {}
        _PathFarLook ("Where the far line begins and ends, its width over the half width, its softness", Vector) = (45, 90, 0.16, 0.12)
        [HideInInspector] _PathStonesHere ("Drawing the path kit's stones: no path earth over them", Float) = 0
        _PalmShadeRect ("Palm shade's place", Vector) = (0, 0, 0, 0)
        _GroundLayers ("Ground's layers", 2D) = "black" {}
        _GroundLayersRect ("Ground's layers' place", Vector) = (0, 0, 0, 0)
        _Wet ("How wet the ground is", Float) = 0
        _Litter ("Leaf litter under a canopy", Color) = (0.4, 0.32, 0.22, 1)
        _LitterShare ("How much of the floor under a canopy is litter", Float) = 0
        _LitterUnder ("Litter only where a crown shades it", Float) = 0
        _GrownLook ("The grown island: grass up steeper, no sand high up, the noise round today's middle", Vector) = (0, 0, 0, 0)
        _Columns ("Basalt columns in the cliffs", Float) = 0
        _WaysWorn ("Ways rutted, grassy between, sand blown over", Float) = 0
        _Lichen ("Lichen on rock", Color) = (0.37, 0.42, 0.31, 1)
        _LichenPale ("Pale lichen on rock", Color) = (0.63, 0.66, 0.51, 1)
        _LichenBright ("Orange lichen on rock", Color) = (0.75, 0.35, 0.05, 1)
        _MadeLook ("A generated island's own ground looks", Float) = 0
        _VillageGround ("The village's own ground", 2D) = "black" {}
        _VillageGroundRect ("The village's ground's place", Vector) = (0, 0, 0, 0)
        _FloorStrewn ("Under a crown: needles, broad leaves, moss, roots", Vector) = (0, 0.7, 0.3, 0.6)
        _FloorOpen ("In the open: stones, mud, shell and coral, dust", Vector) = (0.25, 0, 0, 0.2)
        _FloorLitter ("The litter", Color) = (0.36, 0.26, 0.15, 1)
        _FloorPale ("The litter newly fallen", Color) = (0.58, 0.46, 0.28, 1)
        _FloorGreen ("The moss", Color) = (0.24, 0.34, 0.1, 1)
        _FloorEarth ("The earth under it", Color) = (0.29, 0.22, 0.15, 1)
        _TroddenMap ("The trodden ground", 2D) = "black" {}
        _TroddenRect ("The trodden ground's place, none drawn while nought", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "AlphaTest+20" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #define _MAIN_LIGHT_SHADOWS_CASCADE 1
        #define _SHADOWS_SOFT 1
        #define AIR_LOOKS
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #define GREAT_SHADOW 1
        #include "../../Air/Shaders/GreatShadow.hlsl"
        #include "../../Sea/Shaders/Underwater.hlsl"
        #include "../../Look/Shaders/GroundLayers.hlsl"
        #include "../../Look/Shaders/GrassWind.hlsl"
        #include "../../Paths/Shaders/PathKit.hlsl"
        #include "../../Paths/Shaders/TroddenGround.hlsl"
        float4 _TroddenWet;
        #include "../../Look/Shaders/Underfoot.hlsl"
        #include "../../Look/Shaders/StoneFeet.hlsl"
        #include "../../Look/Shaders/StreamBanks.hlsl"
        #include "WaterLeft.hlsl"
        #define PEAK_CLOUD
        #include "../../Air/Shaders/Air.hlsl"
        #include "SandPatch.hlsl"
        #include "../../Faces/Shaders/ValleyCells.hlsl"
        #include "../../Light/Shaders/FireLight.hlsl"
        #include "../../Light/Shaders/CanopyLight.hlsl"
        #include "../../Light/Shaders/LowSun.hlsl"
        #include "../../Light/Shaders/LeafLight.hlsl"
        #include "../../Look/Shaders/StandInShade.hlsl"

        float _SeaLevel, _SeaUnder, _SeaHs, _SeaMurk;
        TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
        TEXTURE2D(_SeaSmall1);
        #include "../../Sea/Shaders/UnderClear.hlsl"
        TEXTURE2D(_WetSandTex);
        TEXTURE2D(_WetSandCells);
        TEXTURE2D(_PalmShade);
        TEXTURE2D(_VillageGround);
        float4 _WetSandRect, _WetSandLook;

        float WetSandAt(float2 texelAt, float2 size)
        {
            return SAMPLE_TEXTURE2D_LOD(_WetSandTex, sampler_LinearClamp, texelAt / size, 0).r;
        }

        float WetSandSmooth(float2 uv)
        {
            float w, h;
            _WetSandTex.GetDimensions(w, h);
            float2 size = float2(w, h);
            float2 st = uv * size - 0.5;
            float2 i = floor(st), f = st - i;
            float2 f2 = f * f, f3 = f2 * f;
            float2 w0 = (1.0 - 3.0 * f + 3.0 * f2 - f3) / 6.0;
            float2 w1 = (4.0 - 6.0 * f2 + 3.0 * f3) / 6.0;
            float2 w2 = (1.0 + 3.0 * f + 3.0 * f2 - 3.0 * f3) / 6.0;
            float2 w3 = f3 / 6.0;
            float2 g0 = w0 + w1, g1 = w2 + w3;
            float2 h0 = i - 0.5 + w1 / g0, h1 = i + 1.5 + w3 / g1;
            return g0.y * (g0.x * WetSandAt(h0, size) + g1.x * WetSandAt(float2(h1.x, h0.y), size))
                + g1.y * (g0.x * WetSandAt(float2(h0.x, h1.y), size) + g1.x * WetSandAt(h1, size));
        }

        static const float WetWarpMost = 0.5, WetKeptWhole = 0.43;

        bool WetSandNear(float2 xz)
        {
            if (_WetSandRect.w < 0.5) return false;
            float2 uv = (xz - _WetSandRect.xy) * _WetSandRect.z;
            return max(abs(uv.x - 0.5), abs(uv.y - 0.5)) < 0.5 + WetWarpMost * _WetSandRect.z;
        }

        bool WetSandLongDry(float2 xz)
        {
            float2 uv = (xz - _WetSandRect.xy) * _WetSandRect.z;
            return max(abs(uv.x - 0.5), abs(uv.y - 0.5)) < WetKeptWhole && SAMPLE_TEXTURE2D_LOD(_WetSandCells, sampler_PointClamp, uv, 0).r <= 0.0;
        }

        float WetSandSince(float2 xz, out float kept)
        {
            kept = 0.0;
            if (_WetSandRect.w < 0.5) return -1.0;
            float2 uv = (xz - _WetSandRect.xy) * _WetSandRect.z;
            float edge = max(abs(uv.x - 0.5), abs(uv.y - 0.5));
            if (edge >= 0.5) return -1.0;
            float since = SAMPLE_TEXTURE2D_LOD(_WetSandTex, sampler_LinearClamp, uv, 0).r;
            kept = since >= 0.0 ? smoothstep(0.5, 0.44, edge) : 0.0;
            return since >= 0.0 ? max(WetSandSmooth(uv), 0.0) : since;
        }

        CBUFFER_START(UnityPerMaterial)
        half4 _Sand, _Grass, _Lush, _Dry, _Earth, _Rock, _Reef, _Worn, _Litter, _Lichen, _LichenPale, _LichenBright;
        float4 _PalmShadeRect, _GroundLayersRect, _VillageGroundRect, _PathNearRect, _PathFarLook, _TroddenRect;
        float _Wet, _Columns, _MadeLook, _LitterShare, _PathStonesHere, _WaysWorn, _LitterUnder;
        float4 _GrownLook;
        float4 _FloorStrewn, _FloorOpen;
        half4 _FloorLitter, _FloorPale, _FloorGreen, _FloorEarth;
        CBUFFER_END

        float Hash(float2 p)
        {
            p = frac(p * float2(0.1031, 0.1030));
            p += dot(p, p.yx + 33.33);
            return frac((p.x + p.y) * p.y);
        }

        float Noise(float2 p)
        {
            float2 i = floor(p), f = frac(p);
            float2 u = f * f * (3.0 - 2.0 * f);
            float4 c = frac(float4(i, i + 1.0) * float2(0.1031, 0.1030).xyxy), x = c.xzxz, y = c.yyww, both = x + y, d = 2.0 * x * y + 33.33 * both;
            float4 h = frac((both + 2.0 * d) * (y + d));
            h.xy = lerp(h.xz, h.yw, u.x);
            return lerp(h.x, h.y, u.y);
        }

        #include "StreamWater.hlsl"
        #include "RockClose.hlsl"

        struct SandShape
        {
            float steepen;
            float washLine;
        };

        SandShape SandShapeAt(float2 q, float above, float aboveStep, float weedAt)
        {
            SandShape s;
            s.steepen = 0.0;
            s.washLine = 0.0;
            [branch] if (above > 1.9 || above < -1.9) return s;
            float beachHeight = above + (Noise(q * 0.45 + 71.0) - 0.5) * 0.07;
            float rise = sqrt(max(beachHeight + 0.6, 0.0));
            float u = 14.0 * rise;
            float width = lerp(0.07, 0.3, saturate(beachHeight / 1.1));
            float f = frac(u) - 0.5;
            float r = saturate(1.0 - abs(f) / width);
            float held = smoothstep(0.3, 0.62, Noise(q * 0.35 + floor(u) * 13.1)) * smoothstep(1.7, 1.1, beachHeight) * smoothstep(-0.9, -0.45, beachHeight);
            held *= saturate((0.45 - aboveStep * 7.0 / max(rise, 0.05)) / 0.25);
            s.washLine = r * r * (3.0 - 2.0 * r) * held;
            float lineSlope = -sign(f) * 6.0 * r * (1.0 - r) / width * 7.0 / max(rise, 0.05);
            float bermT = saturate((above - weedAt + 0.16) / 0.2);
            s.steepen = 0.012 * lineSlope * held + 1.2 * bermT * (1.0 - bermT);
            [branch] if (above < 0.32 && above > -1.8)
            {
                float ripplePhase = (beachHeight + (Noise(q * 3.7 + 11.0) - 0.5) * 0.012) / 0.009;
                float rippleHeld = smoothstep(0.32, 0.08, above) * smoothstep(-1.8, -0.7, above) * smoothstep(0.28, 0.62, Noise(q * 2.2 + 3.0)) * saturate((0.5 - aboveStep / 0.009) / 0.25);
                s.steepen += 1.3962634 * cos(6.2831853 * ripplePhase) * rippleHeld;
            }
            return s;
        }

        float3 SandNormal(float3 n, float steepen)
        {
            float2 slope = n.xz / max(n.y, 0.3) * (1.0 + steepen);
            return normalize(float3(slope.x, 1.0, slope.y));
        }

        half CliffGrain(float2 q, float y)
        {
            float streaks = 0.5 * Noise(float2((q.x - q.y) * 0.45, y * 0.05)) + 0.5 * Noise(float2((q.x + q.y) * 0.45, y * 0.05 + 17.0));
            float fine = Noise(float2((q.x - q.y) * 1.7, y * 0.3 + 3.0));
            float bands = smoothstep(0.62, 0.86, Noise(float2((q.x + q.y) * 0.03, y * 0.7 + 5.0)));
            return (0.5 + 0.38 * streaks + 0.12 * fine) * (1.0 - 0.4 * bands);
        }

        half3 WayWorn(half3 under, float4 over, float sandy, float2 q)
        {
            float across = length(over.xy) / max(over.z - 8.0, 0.5) + (Noise(q * 0.45 + 61.0) - 0.5) * 0.22;
            float rut = smoothstep(0.3, 0.12, abs(across - 0.52));
            float grown = saturate(smoothstep(0.34, 0.1, across) + smoothstep(0.72, 0.95, across)) * smoothstep(0.3, 0.55, Noise(q * 1.7 + 13.0) * 0.6 + Noise(q * 5.3 + 3.0) * 0.4);
            half3 earth = lerp(_Worn.rgb * lerp(1.06, 0.84, rut), under, grown * 0.8);
            half3 sand = _Sand.rgb * lerp(1.0, 0.86, rut * (0.6 + 0.4 * Noise(q * 0.8 + 29.0)));
            return lerp(earth, sand, sandy);
        }

        static const float ReefWhole = 0.95, MudFrom = -0.35, RubbleFrom = 0.5;
        static float floorRavel = 0.0, floorSand = -1.0;
        static const float ScrubGentle = 0.93, ScrubSteep = 0.8, ScrubFrom = 45.0, ScrubWhole = 120.0, ScrubDark = 0.64, ScrubBright = 1.22;

        half3 HillScrub(half3 ground, float2 q, float upright, float share)
        {
            float broad = Noise(q * 0.13 + 71.0), bush = Noise(q * 0.34 + 13.0), small = Noise(q * 0.9 + 37.0), high = broad * 0.35 + bush * 0.4 + small * 0.25;
            float beside = broad * 0.35 + Noise((q + _MainLightPosition.xz * 1.6) * 0.34 + 13.0) * 0.4 + small * 0.25;
            float grown = smoothstep(0.4, 0.56, high);
            half3 leaves = ground * (lerp(ScrubDark, 1.0, grown) + (ScrubBright - 1.0) * clamp((high - beside) * 5.0, -1.0, 1.0));
            return lerp(ground, leaves, share);
        }

        static const float HillFrom = 0.93, HillSteep = 0.84, HillRockFrom = 0.62, HillRockWhole = 0.47, HillGreens = 0.88, HillGrey = 0.62, HillRockDark = 0.15, HillRockPale = 0.6;

        half3 HillWorn(half3 ground, float2 q, float y, float3 n, float upright, float share)
        {
            float grassy = saturate((_Grass.g - max(_Grass.r, _Grass.b)) / max(_Grass.g, 0.01) * 8.0);
            [branch] if (grassy <= 0.0) return ground;
            float broad = Noise(q * 0.09 + 53.0), middle = Noise(q * 0.31 + 19.0), fine = Noise(q * 1.1 + 7.0), held = upright + (middle - 0.5) * 0.16 + (broad - 0.5) * 0.12;
            float brown = smoothstep(-0.02, 0.1, (ground.r - ground.g) / max(ground.r, 0.01));
            half3 turf = lerp(_Grass.rgb, _Lush.rgb, middle) * (0.58 + 0.42 * fine + 0.3 * broad);
            half3 c = lerp(ground, turf, HillGreens * grassy * brown * smoothstep(HillFrom, HillSteep, upright));
            float rock = smoothstep(HillRockFrom, HillRockWhole, held);
            [branch] if (rock > 0.0)
            {
                float2 level = float2(-n.z, n.x) / max(length(n.xz), 0.05);
                float bent = y + (middle - 0.5) * 5.0 + (fine - 0.5) * 1.6, along = dot(q, level) + (broad - 0.5) * 6.0 + (fine - 0.5) * 0.8;
                float run = Noise(float2(along * 0.55 + 31.0, y * 0.07)), ledge = Noise(float2(along * 0.13 + 3.0, bent * 0.42)), split = Noise(float2(along * 1.9 + 11.0, y * 0.22 + 5.0));
                float dull = clamp(dot(_Rock.rgb, half3(0.3, 0.59, 0.11)), HillRockDark, HillRockPale);
                half3 stone = lerp(_Rock.rgb * dull / max(dot(_Rock.rgb, half3(0.3, 0.59, 0.11)), 0.004), dull * half3(1.05, 1.0, 0.92),
                    HillGrey) * (0.55 + 0.6 * run + 0.35 * ledge) * (1.0 - 0.35 * smoothstep(0.62, 0.8, split));
                stone = lerp(stone, turf, 0.6 * grassy * smoothstep(0.55, 0.78, ledge * 0.7 + fine * 0.3));
                c = lerp(c, stone, rock);
            }
            return lerp(ground, c, share * grassy);
        }

        half3 MadeOver(half3 under, float4 over, float2 q)
        {
            float sandEdge = over.w - 8.0, sandStep = fwidth(sandEdge);
            [branch] if (abs(sandEdge) < 0.45 + 0.8 * sandStep) sandEdge += (Noise(q * 0.31 + 23.0) - 0.5) * 0.24 + (Noise(q * 1.3 + 5.0) - 0.5) * 0.06;
            float sandSoft = max(fwidth(sandEdge) * 0.75, 0.015);
            half3 ground = lerp(under, _Sand.rgb, floorSand >= 0.0 ? floorSand : smoothstep(-sandSoft, sandSoft, sandEdge));
            float wayEdge = over.z - 8.0 - length(over.xy), wayStep = fwidth(wayEdge);
            [branch] if (abs(wayEdge) < 1.0 + 0.8 * wayStep) wayEdge += (Noise(q * 0.9 + 37.0) - 0.5) * 0.25 - floorRavel * 0.45;
            float waySoft = max(fwidth(wayEdge) * 0.75, 0.06);
            half3 way = _Worn.rgb;
            [branch] if (_WaysWorn > 0.0 && wayEdge > -waySoft) way = lerp(way, WayWorn(under, over, smoothstep(-0.25, 0.2, sandEdge), q), _WaysWorn);
            return lerp(ground, way, smoothstep(-waySoft, waySoft, wayEdge));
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
            #pragma multi_compile _ SAND_RUNS
            #pragma multi_compile_local _ LAND_UNDERFOOT LAND_LEFT ROCK_WORN
            #pragma multi_compile_local_fragment _ GRAVEL_STREAMS
            #pragma multi_compile_local_fragment _ LAND_FACED
            #if defined(LAND_UNDERFOOT) || defined(LAND_LEFT)
            #define GROUND_UNDERFOOT
            #endif
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SAND_PATCH
            #pragma multi_compile_local _ _SAND_OVERLAY
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #include "../../Light/Shaders/GroundShade.hlsl"
            #include "../../Light/Shaders/SkyOpen.hlsl"
            #include "BeachSand.hlsl"
            #if defined(LAND_FACED)
            #include "RockFaced.hlsl"
            #endif
            #ifdef SAND_RUNS
            #include "RunningSand.hlsl"
            #endif

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 color : COLOR;
                float4 made : TEXCOORD1;
                float4 over : TEXCOORD2;
                float4 lichen : TEXCOORD3;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 fromEye : TEXCOORD2;
                half4 color : COLOR;
                float bend : TEXCOORD4;
                float4 made : TEXCOORD5;
                float4 over : TEXCOORD6;
                float2 local : TEXCOORD3;
                float4 lichen : TEXCOORD7;
                #if defined(ROCK_WORN)
                nointerpolation float2 turns : TEXCOORD9;
                #endif
                #ifdef SAND_RUNS
                float blows : TEXCOORD8;
                #endif
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                #if defined(_SAND_OVERLAY)
                o.positionWS = SandOverlayWorld(input.positionOS.xyz, o.normalWS);
                o.local = o.positionWS.xz - _SandIslandOrigin.xz;
                #else
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.local = input.positionOS.xz;
                #endif
                o.fromEye = o.positionWS - _WorldSpaceCameraPos;
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.color = input.color;
                o.made = input.made * _MadeLook;
                #if defined(ROCK_WORN)
                o.turns = float2(input.made.a, input.color.a);
                #endif
                o.over = input.over * (input.lichen.z > 0.5 ? 1.0 : _MadeLook);
                o.lichen = any(input.lichen != input.over) ? input.lichen : 0.0;
                GrassWindHere wind = GrassWindAt(o.local, o.positionWS.xz);
                o.bend = wind.bend;
                #ifdef SAND_RUNS
                o.blows = wind.speed;
                #endif
                return o;
            }

            static const float MeadowLets = 0.5, BedTo = 0.15, BedUpright = 0.65;
            static const float SeaTakesLeast = 0.0225, SeaTookAll = 5.5, SeaBends = 1.78, SeaStirsTo = 6.0, SeaStirsFrom = 2.01;

            bool LostInTheSea(float3 p, float3 fromEye)
            {
                float deep = _SeaLevel - p.y;
                if (_SeaUnder > 0.5 || deep < SeaStirsTo || _BeachLook.x <= 0.0 || _SeaWind.z > SeaStirsFrom) return false;
                float away = length(fromEye), through = away * max(deep - _SeaHs, 0.0) / (max(_WorldSpaceCameraPos.y - _SeaLevel, 0.0) + deep);
                float down = sqrt(1.0 - (1.0 - fromEye.y * fromEye.y / (away * away)) / SeaBends) / max(_MainLightPosition.y, 0.2);
                return through * (1.0 + down) * _SeaMurk * SeaTakesLeast > SeaTookAll;
            }

            Light SunOnTheGround(float3 p)
            {
                float4 at = TransformWorldToShadowCoord(p);
                #if defined(MAIN_LIGHT_CALCULATE_SHADOWS) && !defined(_MAIN_LIGHT_SHADOWS_SCREEN)
                Light light = GetMainLight();
                [branch] if (at.z > 0.0 && at.z < 1.0) light.shadowAttenuation = MainLightRealtimeShadow(at);
                return light;
                #else
                return GetMainLight(at);
                #endif
            }

            float4 _FarTreeShade;
            static const float FarCrownHigh = 6.0;

            half4 Frag(Varyings input) : SV_Target
            {
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(input.positionCS);
                #endif
                float3 p = input.positionWS;
                float3 n = normalize(input.normalWS);
                float3 faceN = normalize(cross(ddy(input.fromEye), ddx(input.fromEye)));
                faceN *= sign(dot(faceN, n) + 1e-4);
                #if defined(ROCK_WORN)
                const float stone = 1.0;
                float2 wornCode = input.turns;
                input.made.a = fmod(wornCode.x, 2.0) * _MadeLook;
                input.color.a = fmod(wornCode.y, 2.0);
                #else
                float stone = step(0.5, input.lichen.z);
                #endif
                bool loose = stone > 0.5;
                float2 rockKnows = input.color.rb;
                input.color.rb = loose ? 0.0 : input.color.rb;
                n = normalize(lerp(n, faceN, (1.0 - smoothstep(0.35, 0.6, abs(faceN.y))) * (1.0 - stone)));
                SandCut(p);
                #if defined(_SAND_OVERLAY)
                SandOverlayCut(p.xz);
                n = SandOverlayNormal(n, p.xz);
                #endif
                [branch] if (LostInTheSea(p, input.fromEye)) return half4(_Sand.rgb * (SampleSH(n) + _MainLightColor.rgb * (saturate(dot(n, _MainLightPosition.xyz)) * CloudShadow(p.xz))), 1.0);
                float2 qm = input.local;
                float2 q = qm - _GrownLook.zw;
                #if defined(GRAVEL_STREAMS)
                float streamPixel = max(length(ddx(qm)), length(ddy(qm))) * 0.7;
                StreamHere stream = (StreamHere)0;
                [branch] if (stone < 0.5) stream = StreamAt(qm, streamPixel);
                float streamShare = StreamGravelShare(stream, streamPixel) * step(1e-4, stream.inland);
                [branch] if (stream.inland > 0.0)
                {
                    float back = stream.begun;
                    input.made = lerp(input.made, StreamTurfed(stream.dots), back);
                    input.color.a = lerp(input.color.a, 1.0, back);
                }
                #endif
                #if defined(LAND_LEFT)
                LeftHere leftHere = (LeftHere)0;
                [branch] if (stone < 0.5) leftHere = LeftAt(qm, max(length(ddx(input.fromEye)), length(ddy(input.fromEye))) * 0.7);
                [branch] if (leftHere.said > 0.5) LeftUnder(leftHere, input.made, input.over);
                #endif
                half4 village = half4(0.0, 0.0, 0.0, 0.0);
                float2 villageAt = (qm - _VillageGroundRect.xy) * _VillageGroundRect.zw;
                [branch] if (stone < 0.5 && _VillageGroundRect.z > 0.0 && all(abs(villageAt - 0.5) < 0.5)) village = SAMPLE_TEXTURE2D_LOD(_VillageGround, sampler_LinearClamp, villageAt, 0);
                #if defined(ROCK_WORN)
                PathHere pathHere = (PathHere)0;
                #else
                PathHere pathHere = PathAt(qm, _PathNearRect);
                #endif
                float upright = min(n.y, abs(faceN.y)), leastUpright = upright, rough = 0.5, patchy = 0.5;
                #if defined(GROUND_UNDERFOOT)
                leastUpright = min(upright, saturate(input.normalWS.y / max(length(input.normalWS), 1e-3) - 0.1));
                #endif
                bool bedOnly = _BeachLook.x >= 1.0 && p.y < BedTo && leastUpright > BedUpright;
                [branch] if (!bedOnly && !loose)
                {
                    rough = GroundRough(q);
                    patchy = Noise(q * 0.06);
                }
                #if defined(GROUND_UNDERFOOT)
                float floorPixel = max(length(ddx(input.fromEye)), length(ddy(input.fromEye))) * 0.7;
                FloorSums floorSums = (FloorSums)0;
                float floorAway = length(input.fromEye);
                float2 floorAt = qm;
                float3 floorSide = float3(1.0, 0.0, 0.0), floorUp = float3(0.0, 0.0, 1.0);
                half4 feet = half4(0.0, 0.0, 0.0, 0.0);
                [branch] if (floorAway < FloorTo && stone < 0.5 && _PathStonesHere < 0.5) feet = StoneFeetAt(qm);
                bool floorStrewn = (_FloorOpen.y > 0.0 && p.y - _SeaLevel > MudFrom) || (_FloorOpen.z > 0.0 && p.y - _SeaLevel > RubbleFrom);
                bool bareSandHere = _MadeLook <= 0.0 && !floorStrewn && _TroddenWet.x <= 0.0 && input.color.b <= 0.0 && pathHere.mapped <= 0.0 && !any(village > 0.004)
                    && GroundGreen(p.y, 1.0, rough, patchy) <= 0.0 && GroundBare(input.color.g, leastUpright, rough, p.y) <= 0.0;
                #if defined(GRAVEL_STREAMS)
                bareSandHere = bareSandHere || streamShare > 0.995;
                #endif
                [branch] if (floorAway < FloorTo && stone < 0.5 && _PathStonesHere < 0.5 && !bareSandHere)
                {
                    float turns = Noise(qm * 2.1 + 5.0) * 0.1;
                    [branch] if (n.y < 0.6 + turns)
                    {
                        bool eastward = abs(n.x) > abs(n.z) + turns - 0.05;
                        floorAt = eastward ? float2(qm.y, p.y + 40.0) : float2(qm.x + 70.0, p.y);
                        floorSide = eastward ? float3(0.0, 0.0, 1.0) : float3(1.0, 0.0, 0.0);
                        floorUp = float3(0.0, 1.0, 0.0);
                    }
                    floorSums = FloorSummed(floorAt, floorPixel, floorAway);
                    floorRavel = (floorSums.high - 0.5) * floorSums.fade;
                }
                [branch] if (feet.a > 0.0) feet *= FloorNear(floorAway);
                #endif

                float softSand = 0.0;
                #if defined(_SAND_OVERLAY)
                softSand = SandPatchAt(p.xz).r;
                #endif
                float2 beachAcross = ddx(q), beachDown = ddy(q), qStep = abs(beachAcross) + abs(beachDown);
                float overSea = p.y - _SeaLevel, sandAbove = p.y - softSand - _SeaLevel, sandAboveStep = fwidth(sandAbove);
                float deep = -overSea;
                bool under = _SeaUnder > 0.5, clearWater = false;
                [branch] if (under)
                {
                    under = UnderHere(p);
                    clearWater = under && _UnderClear.x > 0.0;
                }

                #if defined(GROUND_UNDERFOOT)
                upright = lerp(upright, saturate(input.normalWS.y / max(length(input.normalWS), 1e-3) + floorRavel * 0.2), floorSums.fade);
                #endif
                float steeper = _GrownLook.x * smoothstep(6.0, 12.0, p.y);
                float green = loose ? 0.0 : GroundGreen(p.y, upright + steeper, rough, patchy);
                #if defined(GROUND_UNDERFOOT)
                float madeSand = 0.0;
                [branch] if (floorSums.fade > 0.0)
                {
                    [branch] if (_MadeLook > 0.5)
                    {
                        madeSand = smoothstep(-0.9, 0.35, input.over.w - 8.0 + (Noise(q * 0.31 + 23.0) - 0.5) * 0.24);
                        [branch] if (madeSand > 0.002 && madeSand < 0.998) madeSand = 1.0 - FloorEdge(floorAt, 1.0 - madeSand, floorSums);
                        floorSand = lerp(step(8.0, input.over.w), madeSand, floorSums.fade);
                    }
                    else if (green > 0.002 && green < 0.998) green = FloorEdge(floorAt, green, floorSums);
                }
                #endif
                float bare = loose ? 1.0 : GroundBare(input.color.g, upright + steeper, rough, p.y);
                float highUp = _GrownLook.y * smoothstep(4.0, 9.0, p.y);
                float water = (1.0 - input.color.a) * _MadeLook * (1.0 - stone);
                #if defined(LAND_LEFT)
                water = lerp(water, leftHere.water, leftHere.said);
                #endif
                float coral = input.color.r * smoothstep(0.5, -0.2, p.y);
                half2 palmShade = SAMPLE_TEXTURE2D_LOD(_PalmShade, sampler_LinearClamp, (qm - _PalmShadeRect.xy) * _PalmShadeRect.zw, 0).rg;
                bool treads = false;
                half4 troddenMap = half4(0.0, 0.0, 0.0, 0.0);
                [branch] if (_TroddenRect.z > 0.0 && _PathStonesHere < 0.5 && stone < 0.5)
                {
                    troddenMap = TroddenMapAt(qm, _TroddenRect);
                    treads = max(troddenMap.r, max(troddenMap.b, troddenMap.a)) > 0.02;
                }
                bool walkedOn = input.color.b > 0.0 || pathHere.mapped > 0.0 || any(village > 0.004) || treads;
                bool onlySand = green + bare + highUp + water <= 0.0 && stone <= 0.5 && input.lichen.x <= 0.004 && !walkedOn;
                bool beachHere = (_BeachLook.x > 0.0 || clearWater) && overSea < 6.0 && (clearWater || !under);
                bool allBeach = beachHere && onlySand && (clearWater || _BeachLook.x >= 1.0);
                #if defined(GROUND_UNDERFOOT)
                bool floorOnSand = lerp(1.0 - green, madeSand, saturate(input.made.a)) < 1.0 || floorStrewn;
                allBeach = allBeach && !(floorSums.fade > 0.0 && floorOnSand);
                #endif

                [branch] if (bedOnly && !allBeach && !loose)
                {
                    rough = GroundRough(q);
                    patchy = Noise(q * 0.06);
                }

                bool streamAlone = false;
                #if defined(GRAVEL_STREAMS)
                streamAlone = streamShare > 0.995 && !walkedOn && stream.within > -0.15 && _Wet <= 0.0;
                #endif
                float kept = 0.0;
                float since = -1.0;
                bool bedAlone = allBeach && overSea < 0.0, wetNear = !bedAlone && !loose && WetSandNear(p.xz), longDry = false;
                [branch] if (wetNear) longDry = WetSandLongDry(p.xz);
                [branch] if (wetNear && !longDry && !streamAlone)
                {
                    float2 wetWarp = float2(Noise(q * 0.9) - 0.5, Noise(q * 0.9 + 41.0) - 0.5) * 0.6
                        + float2(Noise(q * 3.1 + 7.0) - 0.5, Noise(q * 3.1 + 19.0) - 0.5) * 0.3
                        + float2(Noise(q * 11.0 + 3.0) - 0.5, Noise(q * 11.0 + 29.0) - 0.5) * 0.08;
                    since = WetSandSince(p.xz + wetWarp, kept);
                }
                float wet = longDry ? 0.0 : 1.0 - smoothstep(0.1, 0.7, p.y), shine = 0.0;
                [branch] if (kept > 0.0)
                {
                    float driesBy = _WetSandLook.x * lerp(0.55, 1.35, Noise(q * 0.21 + 13.0));
                    float wetDark = lerp(0.7, 1.0, Noise(q * 0.35 + 57.0));
                    wet = lerp(wet, pow(saturate(1.0 - max(since, 0.0) / driesBy), 1.5) * wetDark, kept);
                    shine = kept * exp(-max(since, 0.0) / max(_WetSandLook.y, 0.01)) * smoothstep(_SeaLevel - 0.3, _SeaLevel + 0.1, p.y);
                }

                bool turfed = input.made.a > 1.0 && !loose;
                #if defined(GRAVEL_STREAMS)
                [branch] if (streamShare > 0.995)
                {
                    turfed = false;
                    green = 0.0;
                    input.made.a = 1.0;
                }
                #endif
                GroundLayer layer = (GroundLayer)0;
                float litter = 0.0;
                [branch] if (green > 0.0 || turfed || _Wet > 0.0 && !loose)
                {
                    layer = GroundLayersAt(qm, q, _GroundLayersRect, n.y + steeper, palmShade.g);
                    litter = _LitterShare * (1.0 - layer.dry) * lerp(1.0, smoothstep(0.06, 0.3, palmShade.g + (Noise(q * 0.8) - 0.5) * 0.12), _LitterUnder);
                    half3 grained = MadeTurf(input.made.rgb, layer, rough);
                    input.made.rgb = lerp(input.made.rgb, lerp(grained, GrassBent(grained, input.bend), 0.25), saturate(input.made.a - 1.0));
                }

                half3 color = _Sand.rgb;
                SandShape sandShape = (SandShape)0;
                [branch] if (!allBeach && !streamAlone && !loose && green < 1.0)
                {
                    color = _Sand.rgb * (0.86 + 0.24 * rough);
                    sandShape = SandShapeAt(q, sandAbove, sandAboveStep, 0.75 + 0.25 * patchy);
                    float softFade = saturate(1.0 - abs(softSand) / 0.02);
                    sandShape.steepen *= softFade;
                    sandShape.washLine *= softFade;
                    float2 grainLean = 0.0;
                    BeachStep grainStep;
                    grainStep.x = beachAcross;
                    grainStep.y = beachDown;
                    color = SandGrained(color, q, grainStep, max(qStep.x, qStep.y), 1.0, grainLean);
                    float sandBright = dot(_Sand.rgb, half3(0.3, 0.59, 0.11));
                    color = lerp(color, color * 0.86 + half3(0.05, 0.047, 0.042) * saturate(1.0 - 4.0 * sandBright), 0.65 * sandShape.washLine);
                    float wetting = step(0.5, _WetSandRect.w);
                    color *= lerp(half3(1.0, 1.0, 1.0), lerp(half3(0.72, 0.72, 0.72), half3(0.6, 0.56, 0.5), wetting), wet);
                    color *= lerp(half3(1.0, 1.0, 1.0), half3(1.07, 1.04, 0.95), smoothstep(0.8, 3.0, overSea) * (1.0 - wet) * wetting);
                    color = lerp(color, color * half3(0.72, 0.68, 0.6), smoothstep(0.18, 0.02, abs(p.y - 0.75 - 0.25 * patchy)) * 0.5);
                    color = lerp(color, _Earth.rgb * (0.8 + 0.3 * rough), highUp);
                }
                [branch] if (green > 0.0)
                {
                    half3 turf = GroundTurf(layer, _Grass.rgb, _Lush.rgb, _Dry.rgb, _Earth.rgb, rough);
                    turf = lerp(turf, _Lush.rgb * half3(0.8, 0.85, 0.8), smoothstep(0.58, 0.72, Noise(q * 0.16)) * 0.55 * (1.0 - layer.dry) * (1.0 - layer.earth));
                    turf = GrassBent(turf, input.bend);
                    color = lerp(color, turf, green);
                    half3 leaves = _Litter.rgb * (0.8 + 0.4 * rough) * lerp(half3(0.85, 0.9, 1.0), half3(1.1, 1.0, 0.85), Noise(q * 1.7));
                    color = lerp(color, leaves, litter * green);
                }
                color = lerp(color, _Rock.rgb * (0.7 + 0.6 * rough), bare);
                float face = _Columns * bare * (1.0 - smoothstep(0.3, 0.6, upright));
                [branch] if (face > 0.0)
                {
                    float2 jointed = q * 0.55 + float2(0.5 * fmod(floor(q.y * 0.55), 2.0), 0.0);
                    float2 inCell = frac(jointed);
                    float joint = smoothstep(0.09, 0.0, min(min(inCell.x, 1.0 - inCell.x), min(inCell.y, 1.0 - inCell.y)));
                    color = lerp(color, color * (0.55 + 1.0 * Hash(floor(jointed))) * (1.0 - 0.8 * joint), face);
                }
                #if defined(LAND_FACED)
                float faced = FacedShare(upright) * (1.0 - stone) * (1.0 - water) * saturate(input.made.a) * (1.0 - saturate(input.made.a - 1.0));
                #endif
                [branch] if (_MadeLook > 0.0 && !streamAlone && !loose)
                {
                    half3 madeGround = MadeOver(input.made.rgb, input.over, q) * (0.84 + 0.32 * rough) * lerp(0.92, 1.08, patchy) * lerp(1.0, 0.75, wet);
                    #if defined(LAND_FACED)
                    [branch] if (faced > 0.0)
                    {
                        BrokenRock face = FacedRock(float3(qm.x, overSea, qm.y), n, max(length(ddx(input.fromEye)), length(ddy(input.fromEye))));
                        madeGround = lerp(madeGround, face.colour, faced);
                        n = normalize(n - faced * (face.bump - n * dot(face.bump, n)));
                    }
                    #else
                    madeGround *= lerp(1.0, CliffGrain(q, p.y), (1.0 - stone) * (1.0 - smoothstep(0.6, 0.8, upright)) * (1.0 - saturate(input.made.a - 1.0)));
                    #endif
                    color = lerp(color, madeGround, saturate(input.made.a) * (1.0 - water));
                    color = lerp(color, input.made.rgb * lerp(0.9, 1.05, Noise(q * 0.5)), water);
                }
                [branch] if (green > 0.0 || turfed)
                {
                    float scrub = max(green, saturate(input.made.a - 1.0)) * (1.0 - stone) * (1.0 - water) * smoothstep(ScrubGentle, ScrubSteep, upright)
                        * smoothstep(ScrubFrom, ScrubWhole, distance(p, _WorldSpaceCameraPos));
                    [branch] if (scrub > 0.01) color = HillScrub(color, q, upright, scrub);
                }
                float hillside = (1.0 - stone) * (1.0 - water) * smoothstep(1.6, 3.2, p.y) * step(upright, HillFrom);
                [branch] if (hillside > 0.0 && !allBeach && !streamAlone) color = HillWorn(color, q, p.y, n, upright, hillside);
                float rockWet = 0.0, rockBare = 1.0;
                [branch] if (loose)
                {
                    half3 beneath = StoneFootSoil(_Sand.rgb, _Earth.rgb, _Worn.rgb, _Grass.rgb, p.y);
                    float rockPixel = max(length(ddx(input.fromEye)), length(ddy(input.fromEye))) * 0.7;
                    LooseRock rockHere = RockClose(lerp(_Rock.rgb, input.made.rgb, saturate(input.made.a)), float3(qm.x, p.y, qm.y), n, faceN,
                        input.lichen, rockKnows, input.color.a, beneath, overSea, rockPixel
                        #if defined(ROCK_WORN)
                        , input.over, wornCode, input.color.g, input.fromEye
                        #endif
                        );
                    color = rockHere.color;
                    n = rockHere.n;
                    rockWet = rockHere.wet;
                    rockBare = 1.0 - rockHere.banked;
                }
                else if (input.lichen.x > 0.004)
                {
                    float rockPixel = max(length(ddx(input.fromEye)), length(ddy(input.fromEye))) * 0.7;
                    float3 rockAt = float3(qm.x, p.y, qm.y);
                    color = RockCrusted(color, rockAt, input.lichen.xy, RockGritAt(rockAt, rockPixel), rockPixel);
                }
                float worn = 0.0;
                [branch] if (input.color.b > 0.0) worn = input.color.b * smoothstep(0.15, 0.55, input.color.b + (Noise(q * 2.3) - 0.5) * 0.5);
                float3 verge = float3(PathRange, 1.0, 1.0);
                [branch] if (pathHere.mapped > 0.0) verge = PathVergeAt(qm, pathHere);
                float pathEarth = PathEarthFar(pathHere, verge, distance(p, _WorldSpaceCameraPos), _PathFarLook) * pathHere.mapped * (1.0 - _PathStonesHere);
                worn = lerp(worn, PathEarthFar(pathHere, verge, distance(p, _WorldSpaceCameraPos), _PathFarLook), pathHere.mapped * (1.0 - _PathStonesHere));
                #if defined(GROUND_UNDERFOOT)
                worn = lerp(worn, 1.0 - smoothstep(-0.03, 0.03, verge.x - 0.15 + floorRavel * 0.5), pathHere.mapped * floorSums.fade);
                float walkedOver = 0.0;
                #endif
                worn *= 1.0 - stone;
                #if defined(GRAVEL_STREAMS)
                worn *= 1.0 - stream.water;
                #endif
                #if defined(LAND_LEFT)
                worn *= 1.0 - water;
                #endif
                float ownPath = 0.0;
                [branch] if (worn > 0.0)
                {
                    ownPath = max(PathOnASlope(pathHere, upright), PathFaint(pathHere));
                    worn *= PathSlopeSeen(ownPath, distance(p, _WorldSpaceCameraPos));
                    [branch] if (ownPath > 0.01) worn *= PathThinsOut(pathHere, qm);
                }
                float crackFine = fwidth(qm.x * 3.5);
                half3 unwalked = color;
                float3 vergeLined = float3(verge.x, lerp(verge.y, 1.0, _TroddenWet.w * (1.0 - smoothstep(0.25, 0.7, green))), verge.z);
                [branch] if (worn > 0.0)
                {
                    half3 trodden = _Worn.rgb * (0.78 + 0.34 * rough) * lerp(half3(1, 1, 1), half3(0.86, 0.9, 0.95), smoothstep(0.6, 0.8, Noise(q * 0.9)));
                    [branch] if (pathHere.mapped > 0.0) trodden = PathEarthColour(qm, pathHere, vergeLined, trodden, _Worn.rgb, crackFine);
                    trodden = lerp(trodden, trodden * half3(0.62, 0.5, 0.4), (1.0 - smoothstep(0.72, 0.9, upright)) * (1.0 - pathHere.mapped));
                    trodden = lerp(trodden, sqrt(max(trodden * unwalked, 0.0)), PathOwnGround * _MadeLook * pathHere.mapped);
                    [branch] if (ownPath > 0.01) trodden = PathCutIn(trodden, unwalked, qm, _PathNearRect, pathHere, n.xz, ownPath);
                    color = lerp(color, trodden, worn);
                }
                [branch] if (any(village > 0.004))
                {
                    float broken = (Noise(q * 1.3 + 5.0) - 0.5) * 0.42 + (Noise(q * 4.1 + 17.0) - 0.5) * 0.24 + (Noise(q * 13.0 + 31.0) - 0.5) * 0.1;
                    float kitOnly = pathEarth * (1.0 - smoothstep(0.3, 0.7, village.r));
                    float trod = smoothstep(0.3, 0.7, village.r + broken) * (1.0 - kitOnly);
                    float onGrass = smoothstep(0.15, 0.55, green);
                    float m1 = Noise(q * 0.45 + 3.0), m2 = Noise(q * 1.7 + 41.0), m3 = Noise(q * 6.5 + 77.0);
                    half3 packed = _Worn.rgb * half3(0.82, 0.77, 0.71);
                    half3 loose = _Sand.rgb * half3(0.95, 0.91, 0.84);
                    half3 duff = lerp(_Worn.rgb, _Earth.rgb, 0.5) * 0.82;
                    float mottle = saturate(0.5 + (m1 - 0.5) * 1.2 + (m2 - 0.5) * 0.8 + (m3 - 0.5) * 0.4);
                    half3 earth = lerp(packed, loose, 0.25 + 0.5 * smoothstep(0.2, 0.8, mottle));
                    earth = lerp(earth, duff, smoothstep(0.55, 0.8, Noise(q * 0.9 + 13.0)) * 0.4);
                    float2 speckCell = floor(q * 7.0);
                    float2 speckAt = frac(q * 7.0) - 0.5 - (float2(Hash(speckCell + 3.1), Hash(speckCell + 7.3)) - 0.5) * 0.4;
                    float speck = step(0.9, Hash(speckCell)) * (1.0 - smoothstep(0.12, 0.24, length(speckAt)));
                    earth *= 1.0 - 0.3 * speck * smoothstep(0.3, 0.7, m2);
                    earth *= 0.86 + 0.28 * rough;
                    half3 sandy = _Sand.rgb * half3(0.9, 0.87, 0.82) * (0.92 + 0.12 * rough) * lerp(0.94, 1.04, m2);
                    earth = lerp(sandy, earth, onGrass);
                    half3 gaps = lerp(sandy, loose * (0.9 + 0.18 * m2), onGrass);
                    color = lerp(lerp(color, gaps, smoothstep(0.55, 0.9, village.r) * (1.0 - kitOnly)), earth, trod);
                    float bareWorn = smoothstep(0.2, 0.75, village.g + broken * 0.7) * trod;
                    color = lerp(color, color * half3(0.86, 0.83, 0.8), bareWorn * 0.7);
                    float dampHere = village.b * (0.75 + 0.5 * Noise(q * 3.3 + 11.0)) * (1.0 - kitOnly);
                    float lushHere = dampHere * smoothstep(0.45, 0.85, green) * (1.0 - trod) * (1.0 - smoothstep(0.5, 0.85, village.r));
                    color = lerp(color, _Lush.rgb * (0.75 + 0.35 * rough), saturate(lushHere * 0.65));
                    color *= lerp(1.0, 0.82, saturate(dampHere * (0.3 + 0.5 * trod)));
                    float shade = village.a * (0.8 + 0.2 * Noise(q * 9.0 + 23.0));
                    color *= lerp(1.0, 0.5, shade);
                    worn = max(worn, trod);
                }
                float troddenShine = 0.0, troddenPool = 0.0;
                float2 troddenSlope = float2(0.0, 0.0);
                float troddenPixel = max(length(ddx(qm)), length(ddy(qm))) * 0.7;
                [branch] if (treads)
                {
                    half3 bareEarth = lerp(_Worn.rgb, _Sand.rgb, 0.22) * 1.12, bareStone = lerp(_Rock.rgb, _Sand.rgb, 0.42);
                    half3 beneath = lerp(color, unwalked, smoothstep(0.02, 0.12, troddenMap.r));
                    TroddenHere walked = TroddenAt(qm, troddenMap, beneath, bareEarth, _Sand.rgb * 0.92, bareStone, _TroddenWet.xyz, troddenPixel, n.y);
                    color = walked.color * lerp(1.0, 1.0 - 0.5 * village.a, 0.6);
                    worn = max(worn, walked.over);
                    #if defined(GROUND_UNDERFOOT)
                    walkedOver = walked.over;
                    #endif
                    troddenSlope = walked.slope;
                    troddenPool = walked.pool;
                    troddenShine = max(walked.pool * 1.4, saturate(walked.gloss - 0.2) * 0.5);
                }
                #if defined(GROUND_UNDERFOOT)
                float2 floorLean = float2(0.0, 0.0);
                float floorSandy = 0.0, floorGloss = 0.0;
                [branch] if (floorSums.fade > 0.0 && water < 0.5 && coral < 0.5)
                {
                    FloorGiven given;
                    given.strewn = _FloorStrewn;
                    given.open = _FloorOpen;
                    given.litter = _FloorLitter.rgb;
                    given.pale = _FloorPale.rgb;
                    given.green = _FloorGreen.rgb;
                    given.earth = _FloorEarth.rgb;
                    given.rock = lerp(_Rock.rgb, _Sand.rgb, 0.3);
                    given.crown = FloorCrown(_PalmShade, qm, _PalmShadeRect, palmShade.g);
                    given.trunk = palmShade.r;
                    given.strewn.w *= step(FeetCrown * feet.b, given.crown);
                    given.crown = max(given.crown, FeetCrown * feet.b);
                    float made = saturate(input.made.a), sandHere = lerp(1.0 - green, madeSand, made);
                    float path = saturate(worn - walkedOver), grown = (1.0 - worn) * (1.0 - bare * (1.0 - made)) * (1.0 - sandHere);
                    #if defined(LAND_FACED)
                    grown *= 1.0 - faced;
                    #endif
                    #if defined(LAND_LEFT)
                    grown *= 1.0 - water;
                    #endif
                    float mostSide = max(color.r, color.b), leafy = smoothstep(0.02, 0.16, (color.g - mostSide) / max(color.g, 0.01));
                    float mud = (1.0 - worn) * sandHere * _FloorOpen.y * smoothstep(MudFrom, 0.05, p.y - _SeaLevel),
                        rubble = (1.0 - worn) * sandHere * _FloorOpen.z * smoothstep(RubbleFrom, 1.4, p.y - _SeaLevel);
                    half3 before = color;
                    [branch] if (grown > 0.01)
                    {
                        FloorHere f;
                        [branch] if (_FloorOpen.z > ReefWhole) f = FloorReef(floorAt, before, _Sand.rgb, floorSums, given);
                        else f = FloorGrown(floorAt, before, leafy, floorSums, given);
                        float share = grown * floorSums.fade;
                        color = lerp(color, f.color, share);
                        floorLean += f.lean * share;
                        floorGloss += f.gloss * share;
                        floorSandy = share;
                    }
                    [branch] if (path > 0.01)
                    {
                        float side = pathHere.mapped > 0.5 ? pathHere.from / pathHere.halfWide : 0.6;
                        FloorHere f = FloorTrodden(qm, before, side, floorSums, given);
                        float share = path * floorSums.fade;
                        color = lerp(color, f.color, share);
                        floorLean += f.lean * share;
                        floorGloss += f.gloss * share;
                    }
                    [branch] if (mud > 0.01)
                    {
                        FloorHere f = FloorMud(qm, lerp(_Sand.rgb, input.made.rgb, made), p.y - _SeaLevel, floorSums, given);
                        float share = mud * floorSums.fade;
                        color = lerp(color, f.color, share);
                        floorLean += f.lean * share;
                        floorGloss += f.gloss * share;
                        floorSandy = max(floorSandy, share);
                    }
                    [branch] if (rubble > 0.01)
                    {
                        FloorHere f = FloorRubble(qm, _Sand.rgb, floorSums, given);
                        float share = rubble * floorSums.fade;
                        color = lerp(color, f.color, share);
                        floorLean += f.lean * share;
                        floorSandy = max(floorSandy, share);
                    }
                    #if defined(LAND_LEFT)
                    float2 lies = input.over.z < 0.5 ? max(input.over.xy, 0.0) : float2(0.0, 0.0);
                    [branch] if (max(lies.x, lies.y) > 0.01)
                    {
                        FloorHere f = FloorLeft(floorAt, qm, input.made.rgb, lies, floorSums);
                        float share = saturate(lies.x + lies.y) * (1.0 - worn) * (1.0 - water) * floorSums.fade;
                        color = lerp(color, f.color, share);
                        floorLean = lerp(floorLean, f.lean, share);
                        floorGloss = lerp(floorGloss, f.gloss, share);
                        floorSandy = max(floorSandy, share);
                    }
                    #endif
                    FloorRained(floorSums, _TroddenWet, n.y, leafy * (1.0 - path),
                        floorSums.fade * saturate(grown + path + rubble + (1.0 - worn) * sandHere * smoothstep(1.2, 2.2, p.y - _SeaLevel)), color, floorLean, floorGloss);
                }
                #endif
                #if defined(GROUND_UNDERFOOT)
                float feetOnSand = 1.0;
                [branch] if (feet.a > 0.0)
                {
                    float feetHigh = floorSums.high, feetGrit = floorSums.grit.x, feetWide = floorSums.broad.x, feetClod = floorSums.clump.x;
                    [branch] if (floorSums.fade <= 0.0)
                    {
                        feetHigh = TroddenNoise(qm * 3.7 + 29.0).x;
                        feetGrit = feetWide = feetClod = 0.5;
                    }
                    float feetSand = saturate(1.0 - green) * (1.0 - saturate(input.made.a - 1.0)) * step(p.y, 4.0);
                    StoneFootOn(feet * (1.0 - worn), StoneFootSoil(_Sand.rgb, _Earth.rgb, _Worn.rgb, _Grass.rgb, p.y),
                        feetHigh, feetGrit, feetClod, feetWide, feetSand, _TroddenWet.x, color, floorGloss);
                    feetOnSand = StoneFootOnSand(feet, feetHigh);
                }
                #endif
                [branch] if (coral > 0.0 && !allBeach) color = lerp(color, _Reef.rgb * (0.55 + 0.9 * Noise(q * 0.9)) * lerp(half3(1, 1, 1), half3(1.1, 0.8, 0.75), Noise(q * 0.23)), coral);

                #if defined(GRAVEL_STREAMS)
                StreamFlow streamFlow = (StreamFlow)0;
                float2 streamLean = float2(0.0, 0.0);
                float streamCover = streamShare * (1.0 - worn);
                [branch] if (streamCover > 0.004)
                {
                    [branch] if (stream.water > 0.0) streamFlow = StreamFlows(stream, qm, streamPixel, _EffectTime);
                    half3 bed = StreamBed(qm + streamFlow.lean * streamFlow.deep * 0.4, stream, streamFlow.quick, streamPixel, streamLean);
                    float turfs = StreamTufts(qm, stream, streamPixel);
                    streamCover *= 1.0 - turfs;
                    color = lerp(color, bed, streamCover);
                    #if defined(GROUND_UNDERFOOT)
                    floorLean = lerp(floorLean, float2(0.0, 0.0), streamCover);
                    floorGloss = lerp(floorGloss, 0.0, streamCover);
                    floorSandy = max(floorSandy, streamCover);
                    #endif
                }
                #endif
                color *= 1.0 - palmShade.r;
                float puddle = 0.0, damp = 0.0;
                [branch] if (_Wet > 0.0)
                {
                    float hollow = GroundLayerMap(qm, _GroundLayersRect).r;
                    float flat = smoothstep(0.93, 0.985, n.y);
                    puddle = _Wet * flat * rockBare * smoothstep(0.62, 0.8, hollow + (Noise(q * 0.35) - 0.5) * 0.35) * smoothstep(1.2, 2.0, p.y) * (1.0 - worn);
                    damp = _Wet * saturate(green + bare + palmShade.g * 2.0) * (1.0 - 0.8 * litter);
                    color *= lerp(1.0, 0.72, damp);
                    color = lerp(color, color * 0.35, puddle);
                }

                half3 cellGlow = half3(0.0, 0.0, 0.0);
                float cellSheen = 0.0;
                half4 cellsHere = ValleyCellsAt(p.xz);
                float cellPixel = max(fwidth(input.fromEye.x), fwidth(input.fromEye.z));
                float leadStep = fwidth(ValleyCellsLead(cellsHere));
                [branch] if (any(cellsHere > 0.0))
                {
                    ValleyGround onCells = ValleyCellsOnGround(cellsHere, color, p.xz, _EffectTime, cellPixel, leadStep);
                    color = onCells.color;
                    cellGlow = onCells.glow;
                    cellSheen = onCells.sheen;
                }

                float sandy = (1.0 - green) * (1.0 - bare) * (1.0 - highUp) * (1.0 - worn) * (1.0 - coral) * (1.0 - water);
                #if defined(GRAVEL_STREAMS)
                sandy *= 1.0 - streamCover;
                n = normalize(lerp(n, float3(0.0, 1.0, 0.0), stream.water));
                n = normalize(n + float3(streamLean.x, 0.0, streamLean.y) * streamCover);
                #endif
                float3 n0 = n;
                n = normalize(lerp(n, float3(0.0, 1.0, 0.0), water));
                n = normalize(lerp(n, SandNormal(n, sandShape.steepen), sandy * smoothstep(0.5, 0.75, n.y)));
                n = normalize(lerp(n + float3(troddenSlope.x, 0.0, troddenSlope.y), float3(0.0, 1.0, 0.0), troddenPool));
                #if defined(GROUND_UNDERFOOT)
                n = normalize(n + floorSide * floorLean.x + floorUp * floorLean.y);
                troddenShine = max(troddenShine, floorGloss);
                #endif
                Light light = SunOnTheGround(p);
                float sunHere = CloudShadow(p.xz) * GreatShadow(p);
                float farShade = _FarTreeShade.y * smoothstep(StandInShadeFrom, StandInShadeWhole, length(input.fromEye));
                [branch] if (farShade > 0.0)
                {
                    float2 crownAt = qm + light.direction.xz / max(light.direction.y, 0.22) * FarCrownHigh;
                    sunHere *= 1.0 - farShade * smoothstep(0.03, 0.24, SAMPLE_TEXTURE2D_LOD(_PalmShade, sampler_LinearClamp, (crownAt - _PalmShadeRect.xy) * _PalmShadeRect.zw, 0).g);
                }
                half3 meadow = half3(0.0, 0.0, 0.0);
                float away = length(input.fromEye), grassy = max(green, saturate(input.made.a - 1.0)) * (1.0 - bare) * (1.0 - worn) * (1.0 - water) * (1.0 - layer.earth) * (1.0 - litter);
                #if defined(GRAVEL_STREAMS)
                grassy *= 1.0 - streamCover;
                #endif
                [branch] if (LeafLit() && grassy > 0.0 && away > _GrassSway.z && LeafSeen(-input.fromEye, light.direction))
                {
                    float3 toEye = -input.fromEye / max(away, 1e-3);
                    half meadowLets = MeadowLets * grassy * smoothstep(_GrassSway.z, _GrassSway.w, away);
                    half3 meadowSun = light.color * (light.shadowAttenuation * sunHere);
                    meadow = LeafThrough(color, meadowSun, SampleSH(-toEye), toEye, toEye, light.direction, meadowLets, 1.0);
                }
                if (under && !clearWater && deep > 0.0)
                {
                    float squeeze = SAMPLE_TEXTURE2D(_SeaSmall0, sampler_SeaSmall0, p.xz / 37.0).a + SAMPLE_TEXTURE2D(_SeaSmall1, sampler_SeaSmall0, p.xz / 7.3).a;
                    float gathered = clamp(1.0 + squeeze * 0.4 * saturate(deep / 0.7) * exp(-deep / 6.0), 0.75, 1.6);
                    sunHere *= gathered * gathered * 1.2;
                }
                float beachStill = 0.0;
                #ifdef SAND_RUNS
                half3 sandAir = half3(0.0, 0.0, 0.0);
                float2 blowsTo = normalize(_SeaWind.xy + 1e-5);
                float blownPixel = fwidth(dot(qm, float2(-blowsTo.y, blowsTo.x)));
                #endif
                float beachShare = saturate(sandy + coral) * (clearWater ? 1.0 : saturate(_BeachLook.x));
                #if defined(GROUND_UNDERFOOT)
                beachShare *= 1.0 - floorSandy;
                #endif
                [branch] if (beachHere && beachShare > 0.0)
                {
                    half3 bareSand = _Sand.rgb;
                    [branch] if (_MadeLook > 0.0) bareSand = lerp(bareSand, MadeOver(input.made.rgb, input.over, q), saturate(input.made.a));
                    float beachPixel = max(qStep.x, qStep.y), above = overSea;
                    float3 toSun = light.direction;
                    BeachStep beachStep;
                    beachStep.x = beachAcross;
                    beachStep.y = beachDown;
                    BeachGround beach = BeachAt(bareSand, q, beachStep, above, n0, coral, wet, shine * saturate(since * 4.0), softSand, beachPixel, toSun, _EffectTime);
                    color = lerp(color, beach.color * (1.0 - palmShade.r), beachShare);
                    float3 beachN = normalize(float3(n0.xz / max(n0.y, 0.3) - beach.rise, 1.0).xzy);
                    n = normalize(lerp(n, beachN, beachShare));
                    shine = lerp(shine, beach.film, beachShare);
                    beachStill = beachShare;
                    #ifdef SAND_RUNS
                    [branch] if (beach.dry > 0.0)
                    {
                        float3 eyeward = -input.fromEye;
                        float awayEye = length(eyeward);
                        float2 sheltered = SandShelterAt(p.xz);
                        SandBlown blown = SandBlownAt(qm, input.blows * (1.0 - sheltered.x), blowsTo, n0, eyeward / awayEye, toSun, awayEye, blownPixel);
                        float bare_ = beach.dry * beachShare * (1.0 - palmShade.r);
                        half3 pale = SandPale(bareSand);
                        color = lerp(color, pale * 0.96, saturate(sheltered.y * bare_));
                        color *= 1.0 - (0.55 * min(blown.shade, 1.0) * (1.0 - blown.cover) + 0.12 * blown.under) * bare_;
                        float over = blown.cover * bare_;
                        color = lerp(color, pale, over * 0.8);
                        n = normalize(lerp(n, n0, over * 0.7));
                        sandAir = pale * (over * SandGlows(eyeward / awayEye, toSun));
                    }
                    #endif
                    [branch] if (above < 0.0 && above > -NetsGone && !clearWater) sunHere *= lerp(1.0, BeachGathered(q, -above, toSun.xz / max(toSun.y, 0.25), _EffectTime), beachShare);
                }
                #if defined(GROUND_UNDERFOOT)
                color *= lerp(1.0, feetOnSand, beachStill);
                float feetHeap = feet.r * FeetBankHigh - feet.g * FeetHollowDeep;
                float2 feetRises = float2(ddx(feetHeap), ddy(feetHeap));
                [branch] if (feet.a > 0.0)
                {
                    float2 feetLeans = StoneFootLean(feetRises, beachAcross, beachDown) * ((1.0 - worn) * lerp(1.0, FeetOnSand, sandy));
                    n = normalize(n + float3(feetLeans.x, 0.0, feetLeans.y));
                }
                #endif
                half3 lit = light.color * ((saturate(dot(n, light.direction)) + LowSunGrazing(n, light.direction)) * light.shadowAttenuation * sunHere) + SampleSH(n)
                    * ((1.0 - palmShade.g) * GroundShadeAt(input.positionCS));
                SkyClosedOff(lit, SampleSH(n) * ((1.0 - palmShade.g) * GroundShadeAt(input.positionCS)), input.local);
                lit += FireLightShadowedOn(p, n, 0.25, _EffectTime, GetNormalizedScreenSpaceUV(input.positionCS));
                [branch] if (CanopiesHere()) lit += CanopyLamps(p, n, 0.0) - SampleSH(n) * (GroundShadeAt(input.positionCS) * (1.0 - CanopyOpen(p, n)));
                #ifdef SAND_RUNS
                half3 sandLit = sandAir * light.color * (light.shadowAttenuation * sunHere);
                #endif
                float3 view = normalize(_WorldSpaceCameraPos - p);
                float sheen = max(max(shine * max(sandy, beachStill), water * 1.2), max((_Wet * bare * 0.45 + damp * 0.12) * rockBare * (loose ? RockDull : 1.0), puddle * 1.4));
                sheen = max(max(sheen, troddenShine), max(cellSheen, 0.35 * rockWet));
                half3 glint = half3(0.0, 0.0, 0.0);
                [branch] if (sheen > 0.0 && beachStill < 1.0) glint = light.color * (pow(saturate(dot(n, normalize(light.direction + view))), 90.0) * light.shadowAttenuation * sunHere * 0.6)
                    + SampleSH(reflect(-view, n)) * (0.04 + 0.5 * pow(1.0 - saturate(dot(n, view)), 5.0));
                [branch] if (sheen > 0.0 && beachStill > 0.0) glint = lerp(glint, BeachMirror(n, view, light.direction, light.color * (light.shadowAttenuation * sunHere), SampleSH(n)), beachStill);
                if (under)
                {
                    [branch] if (clearWater) return half4(UnderSeen(UnderLitThing(lerp(color, dot(color, half3(0.3, 0.59, 0.11)) * half3(1.12, 1.08, 1.0), 0.55 * sandy), p, n,
                        light.shadowAttenuation, max(qStep.x, qStep.y)), p), 1.0);
                    float3 toward = normalize(p - _WorldSpaceCameraPos);
                    return half4(lerp(UnderWater(toward, _EffectTime), color * lit, AirSeenAt(p)), 1.0);
                }
                #ifdef SAND_RUNS
                meadow += sandLit;
                #endif
                half3 laid = color * lit + meadow + glint * sheen + cellGlow;
                #if defined(GRAVEL_STREAMS)
                [branch] if (stream.water > 0.0 && streamCover > 0.004) laid = lerp(laid, StreamOver(laid, stream, streamFlow, -view, light.direction, light.color * (light.shadowAttenuation * sunHere), SampleSH(half3(0.0, 1.0,
                    0.0)) * (1.0 - palmShade.g)), stream.water * streamCover);
                #endif
                [branch] if (_MadeLook > 0.0) laid = DulledFar(laid, p, _MadeLook);
                return half4(Aired(laid, p), 1.0);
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
            #pragma multi_compile_fragment _ _SAND_PATCH
            #pragma multi_compile_local _ _SAND_OVERLAY
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Shadowed
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Shadowed Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                #if defined(_SAND_OVERLAY)
                float3 normalWS;
                float3 positionWS = SandOverlayWorld(positionOS.xyz, normalWS);
                #else
                float3 positionWS = TransformObjectToWorld(positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(normalOS);
                #endif
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - positionWS);
                #else
                float3 toLight = _LightDirection;
                #endif
                float4 positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, toLight)));
                Shadowed o;
                o.positionCS = positionCS;
                o.positionWS = positionWS;
                return o;
            }

            half4 Frag(Shadowed input) : SV_Target
            {
                LowSunThin(input.positionWS, _LightDirection, LowSunThinned(input.positionWS));
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(input.positionCS);
                #endif
                SandCut(input.positionWS);
                #if defined(_SAND_OVERLAY)
                SandOverlayCut(input.positionWS.xz);
                #endif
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
            #pragma multi_compile_fragment _ _SAND_PATCH
            #pragma multi_compile_local _ _SAND_OVERLAY
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE
            #pragma multi_compile_local _ ROCK_WORN

            struct Deep
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                #if defined(ROCK_WORN)
                float4 edges : TEXCOORD1;
                float3 local : TEXCOORD2;
                float3 fromEye : TEXCOORD3;
                nointerpolation float3 kind : TEXCOORD4;
                #endif
            };

            Deep Vert(float4 positionOS : POSITION
                #if defined(ROCK_WORN)
                , float4 colour : COLOR, float4 look : TEXCOORD1, float4 edges : TEXCOORD2, float4 lichen : TEXCOORD3
                #endif
                )
            {
                Deep o;
                #if defined(_SAND_OVERLAY)
                float3 normalWS;
                o.positionWS = SandOverlayWorld(positionOS.xyz, normalWS);
                #else
                o.positionWS = TransformObjectToWorld(positionOS.xyz);
                #endif
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                #if defined(ROCK_WORN)
                o.edges = edges;
                o.kind = float3(lichen.z, look.w, colour.a);
                o.local = positionOS.xyz;
                o.fromEye = o.positionWS - _WorldSpaceCameraPos;
                #endif
                return o;
            }

            half4 Frag(Deep input) : SV_Target
            {
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(input.positionCS);
                #endif
                SandCut(input.positionWS);
                #if defined(ROCK_WORN)
                WornCut(input.edges, input.kind.yz, input.kind.x, input.local, input.fromEye);
                #endif
                #if defined(_SAND_OVERLAY)
                SandOverlayCut(input.positionWS.xz);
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
            #pragma multi_compile_fragment _ _SAND_PATCH
            #pragma multi_compile_local _ _SAND_OVERLAY
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE
            #pragma multi_compile_local _ ROCK_WORN

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                #if defined(ROCK_WORN)
                float4 edges : TEXCOORD2;
                float3 local : TEXCOORD3;
                float3 fromEye : TEXCOORD4;
                nointerpolation float3 kind : TEXCOORD5;
                #endif
            };

            Varyings Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL
                #if defined(ROCK_WORN)
                , float4 colour : COLOR, float4 look : TEXCOORD1, float4 edges : TEXCOORD2, float4 lichen : TEXCOORD3
                #endif
                )
            {
                Varyings o;
                #if defined(_SAND_OVERLAY)
                o.positionWS = SandOverlayWorld(positionOS.xyz, o.normalWS);
                #else
                o.positionWS = TransformObjectToWorld(positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(normalOS);
                #endif
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                #if defined(ROCK_WORN)
                o.edges = edges;
                o.kind = float3(lichen.z, look.w, colour.a);
                o.local = positionOS.xyz;
                o.fromEye = o.positionWS - _WorldSpaceCameraPos;
                #endif
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(input.positionCS);
                #endif
                SandCut(input.positionWS);
                #if defined(ROCK_WORN)
                WornCut(input.edges, input.kind.yz, input.kind.x, input.local, input.fromEye);
                #endif
                float3 n = normalize(input.normalWS);
                #if defined(_SAND_OVERLAY)
                SandOverlayCut(input.positionWS.xz);
                n = SandOverlayNormal(n, input.positionWS.xz);
                #endif
                return half4(n, 0.0);
            }
            ENDHLSL
        }
    }
    Fallback "Boat/Forest Tree"
}
