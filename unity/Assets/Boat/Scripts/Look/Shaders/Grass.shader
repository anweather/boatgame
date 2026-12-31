// The shells of grass near the view (B98, B130, GrassPlan.cs, drawn by Islands): thin copies of a patch of the ground
// stacked just above it, each cut into blade tips scattered on three unrelated lattices (and every noise) counted round today's home middle on the grown home island (_GrownLook.zw, as the
// land's shader, C174), in tufts and thin patches,
// coloured from the ground's layers, leaning and swaying with the wind over the grass (GrassWind.hlsl), thinning out
// with distance and none where the land has no grass, nor where the island keeps its ground clear (C66, _GrassOff: a
// great city's buildings' floors, IslandPlan.built; C149: the home village's trodden ground, its edge ragged in tufts and the blades shorter toward it, _GrassOffRagged; its ways and rings edged blade by blade by the path kit, as the hill path is).
// On the forest island (B149, GroundPalette) short and sparse, in the moss's colours.
// On a generated island (F42) in its ground's toned look at each point, grained as the ground is (MadeTurf).
// None where the valley isle's ground burnt or water stands on it, darker where it is wet (I26b, ValleyCells.hlsl).
// Lit by the fires near it, flickering (X32, FireLight.hlsl), and orange by the valley's burning cells a few metres off (X43).
// The mat of lying grass under the blades (F63) only where the ground is a lawn (dense cover, green ground, not dry or earthy: lawn); on sand, dry ground and thin cover the gaps between blades are the ground, and where a lawn thins out toward them the mat frays to nothing between the blades before they end (GrassMatFrays), so no smooth dark blot of it lies on the sand and the grass ends in single tufts.
// At a worn path (the path kit, C172) each blade decided whole at its root: whether it grows by the verge, how tall its tuft is and how thin it is (thinner toward the edge, so a short blade at the edge never fills its cell to a square), and, within 8 m of the eye (GrassFourCellsWithin), looked for in the four cells nearest, so a blade leaning or seen low past its own cell is drawn whole and no tuft is cut square where the verge stops; farther off, where a cell is a pixel or less, in its own cell only (B421: four everywhere cost fog-night about a tenth of its frame).
// Its yellowed stems few, pale and gathered in clumps (a slow noise over the lawn), never spread evenly as specks.
// A shell higher than the tallest blade its tuft can grow, or where none grows, is left before any blade is looked for (#1647).
// The cheap questions first: the tuft's height, the kept ground, the shares, the floor, and only then the blades, each left out by its place before its path is read (brief 561).
// Its sky light cut by how much of the sky each place sees where its island's map is set (experiment #1536, SkyOpen.hlsl, -sky-openness).
// With -ground-underfoot (#1709, Underfoot.hlsl, GROUND_UNDERFOOT) it gives way to the litter under a crown, stands wider where it grows and on green slopes too, and lays no mat: the ground under it has its own blades.
// By a stream inland it gives way to the gravel in ragged tufts (#1819, -gravel-streams, StreamBanks.hlsl, GRAVEL_STREAMS, on the grass of an island that has them alone).
Shader "Boat/Grass"
{
    Properties
    {
        _Grass ("Grass and scrub", Color) = (0.2, 0.33, 0.12, 1)
        _Lush ("Lush grass", Color) = (0.09, 0.22, 0.07, 1)
        _Dry ("Dry grass", Color) = (0.52, 0.5, 0.27, 1)
        _Earth ("Bare earth", Color) = (0.43, 0.34, 0.23, 1)
        _PalmShade ("Palm shade", 2D) = "black" {}
        _PathNear ("How near the worn paths (the path kit)", 2D) = "white" {}
        _PathNearRect ("Its place", Vector) = (0, 0, 0, 0)
        _PalmShadeRect ("Palm shade's place", Vector) = (0, 0, 0, 0)
        _GroundLayers ("Ground's layers", 2D) = "black" {}
        _GroundLayersRect ("Ground's layers' place", Vector) = (0, 0, 0, 0)
        _GrassShell ("Shell's height", Float) = 0.5
        _GrassSlab ("Shell's depth", Float) = 0.125
        _GrassLook ("How tall and thick, by island", Vector) = (1, 1, 0, 0)
        _GrownLook ("The grown island: the noise round today's middle", Vector) = (0, 0, 0, 0)
        _FloorStrewn ("Under a crown: needles, broad leaves, moss, roots", Vector) = (0, 0.7, 0.3, 0.6)
        _GrassOff ("Ground kept clear of grass", 2D) = "black" {}
        _GrassOffRect ("Kept ground's place", Vector) = (0, 0, 0, 0)
        _GrassOffRagged ("How ragged the kept ground's edge is", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "AlphaTest" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #define AIR_LOOKS
            #define _MAIN_LIGHT_SHADOWS_CASCADE 1
            #pragma multi_compile _ GROUND_UNDERFOOT
            #pragma multi_compile_local_fragment _ GRAVEL_STREAMS
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #define PEAK_CLOUD
            #include "../../Air/Shaders/Air.hlsl"
            #include "../../Air/Shaders/CloudShadow.hlsl"
            #define GREAT_SHADOW 1
            #include "../../Air/Shaders/GreatShadow.hlsl"
            #include "Tread.hlsl"
            #include "GroundLayers.hlsl"
            #include "GrassWind.hlsl"
            #include "../../Paths/Shaders/PathKit.hlsl"
            #include "../../Paths/Shaders/TroddenGround.hlsl"
            #include "Underfoot.hlsl"
            #include "StreamBanks.hlsl"
            #include "../../Faces/Shaders/ValleyCells.hlsl"
            #include "../../Light/Shaders/FireLight.hlsl"
            #include "../../Light/Shaders/GroundShade.hlsl"
            #include "../../Light/Shaders/LowSun.hlsl"
            #include "../../Light/Shaders/SkyOpen.hlsl"
            #include "../../Light/Shaders/LeafLight.hlsl"
            static const float NearFireLights = 1.8, BladeLets = 0.8;

            TEXTURE2D(_PalmShade);
            TEXTURE2D(_GrassOff);

            CBUFFER_START(UnityPerMaterial)
            half4 _Grass, _Lush, _Dry, _Earth;
            float4 _PalmShadeRect, _GroundLayersRect;
            float _GrassShell, _GrassSlab;
            float4 _GrassLook;
            float4 _GrownLook;
            float4 _GrassOffRect;
            float _GrassOffRagged;
            float4 _PathNearRect;
            float4 _FloorStrewn;
            CBUFFER_END

            static const float WoodLets = 0.07, MeadowWide = 1.2, SlopesHold = 0.85;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                float4 made : TEXCOORD1;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 local : TEXCOORD1;
                half3 turf : TEXCOORD2;
                half3 ambient : TEXCOORD3;
                float4 grow : TEXCOORD4;
                float slab : TEXCOORD6;
                float lawn : TEXCOORD5;
                float3 normalWS : TEXCOORD7;
                half cloud : TEXCOORD8;
                #if defined(GROUND_UNDERFOOT)
                float wood : TEXCOORD9;
                #endif
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 ground = TransformObjectToWorld(input.positionOS.xyz);
                float3 n = normalize(TransformObjectToWorldNormal(input.normalOS));
                float2 q = input.positionOS.xz;
                float2 asToday = q - _GrownLook.zw;
                float rough = GroundRough(asToday);
                float bare = GroundBare(input.color.g, n.y, rough, input.positionOS.y);
                half2 palmShade = SAMPLE_TEXTURE2D_LOD(_PalmShade, sampler_LinearClamp, (q - _PalmShadeRect.xy) * _PalmShadeRect.zw, 0).rg;
                GroundLayer layer = GroundLayersAt(q, asToday, _GroundLayersRect, n.y, palmShade.g);
                float clump = GrassClump(asToday);
                float bank = smoothstep(2.0, 3.5, PathAt(q, _PathNearRect).from);
                #if defined(GROUND_UNDERFOOT)
                float mostSide = max(input.made.r, input.made.b);
                layer.earth *= 1.0 - SlopesHold * saturate(input.made.a - 1.0) * smoothstep(0.02, 0.16, (input.made.g - mostSide) / max(input.made.g, 0.01));
                #endif
                float cover = (1.0 - bare * bank) * (1.0 - layer.earth * bank) * (1.0 - input.color.r) * input.color.a;
                float far = distance(ground, _WorldSpaceCameraPos);
                float fade = 1.0 - smoothstep(_GrassSway.z, _GrassSway.w, far);
                GrassWindHere wind = GrassWindAt(q, ground.xz);
                float h = _GrassShell;
                float grown = (0.75 + 0.25 * layer.lush) * (1.0 - 0.33 * layer.dry) * lerp(0.3, 1.0, smoothstep(0.15, 0.85, cover)) * saturate(0.62 + 0.55 * clump);
                PathHere trodBy = PathAt(q, _PathNearRect);
                float walked = trodBy.mapped * smoothstep(2.6, 0.2, trodBy.from - trodBy.halfWide);
                float drift = GroundNoise(asToday * 0.31 + 2.9) * 0.6 + GroundNoise(asToday * 0.77 + 8.1) * 0.4;
                grown *= lerp(lerp(0.55, 1.45, smoothstep(0.25, 0.75, drift)), 2.3, input.color.b) * lerp(1.0, 0.6, walked);
                float tall = _GrassSway.y * grown * _GrassLook.x;
                float sway = sin(_GrassSway.x + dot(ground.xz, wind.way) * 0.9 + rough * 6.0) * (0.15 + 0.35 * saturate(wind.speed / 8.0));
                float lay = (0.12 + 1.1 * wind.bend + 0.25 * sway) * tall * (0.5 + 0.9 * grown) * h * h * lerp(2.2, 1.0, smoothstep(0.2, 0.9, cover));
                float3 p = ground + n * (tall * h * (1.0 - (0.25 + 0.3 * grown) * wind.bend)) + float3(wind.way.x, 0.0, wind.way.y) * lay;
                o.positionWS = p;
                o.positionCS = TransformWorldToHClip(WorldBent(p));
                o.local = q;
                half3 turf = GroundTurf(layer, _Grass.rgb, _Lush.rgb, _Dry.rgb, _Earth.rgb, rough);
                turf = lerp(turf, MadeTurf(input.made.rgb, layer, rough), saturate(input.made.a - 1.0));
                o.turf = GrassBent(turf, wind.bend * h) * (1.0 - palmShade.r);
                Light light = GetMainLight();
                o.ambient = SampleSH(half3(0, 1, 0)) * (1.0 - palmShade.g);
                SkyOpened(o.ambient, q);
                float green = GroundGreen(input.positionOS.y, lerp(1.0, n.y, bank), rough, GroundNoise(asToday * 0.06)) - 0.25;
                green = lerp(green, 0.75, _GrassLook.z * saturate(input.made.a - 1.0));
                o.cloud = CloudShadow(ground.xz);
                o.grow = float4(cover * fade * smoothstep(0.1, 0.45, clump + 0.25 * cover) * saturate((clump - 1.0 + _GrassLook.y) * 4.0 + step(1.0, _GrassLook.y)), h, (saturate(dot(normalize(n + half3(0, 1.5, 0)), light.direction)) + h * LowSunUpright(light.direction)) * o.cloud, green);
                #if defined(GROUND_UNDERFOOT)
                o.wood = FloorCovered(FloorCrown(_PalmShade, q, _PalmShadeRect, palmShade.g), _FloorStrewn);
                #endif
                o.normalWS = n;
                o.lawn = GrassLawn(cover, green, layer);
                o.slab = tall * _GrassSlab * (1.0 - (0.25 + 0.3 * grown) * wind.bend);
                return o;
            }

            float GrassVergeTuft(float3 verge)
            {
                return 1.0 + 0.3 * smoothstep(0.05, 0.3, verge.x) * (1.0 - smoothstep(0.6, 1.4, verge.x));
            }

            static const float GrassVergeTuftMost = 1.3001, GrassVergeEnds = 1.4;

            static const float GrassJitters = 0.55, GrassLeans = 0.6, GrassWidest = 0.59, GrassAtTip = 0.04, GrassFlat = 4.5, GrassJustPast = 1e-3;

            struct GrassTip
            {
                float inside, s, top;
            };

            void GrassTipAt(float2 cell, float2 reach, float2 id, float2 across, float scale, float salt, float h, float slab, float2 heights,
                float thinner, float grown, float tufted, bool nearPath, inout GrassTip best)
            {
                float s = GroundHash(id + 71.3);
                float r = GroundHash(id);
                if (s > grown || h - slab > (0.3 + 0.7 * r) * tufted * GrassVergeTuftMost) return;
                float2 jitter = float2(GroundHash(id + 13.1), GroundHash(id + 29.7)) - 0.5;
                float2 lean = GrassLeans * (float2(GroundHash(id + 43.9), GroundHash(id + 57.3)) - 0.5);
                float turn = GroundHash(id + 5.7) * 6.2832;
                float c = cos(turn), sn = sin(turn);
                float2x2 onBlade = float2x2(c, sn, -sn * GrassFlat, c * GrassFlat);
                float2 past = abs(mul(onBlade, cell + 0.5 * reach - (id - salt) - 0.5 - jitter * GrassJitters)) - 0.5 * abs(mul(onBlade, reach));
                float2 reaches = max(GrassWidest * thinner, GrassAtTip * thinner + abs(mul(onBlade, lean))) + GrassJustPast;
                if (past.x > reaches.x || past.y > reaches.y) return;
                float grow = grown, tuft = tufted, thin = thinner;
                if (nearPath)
                {
                    float2x2 fromCell = float2x2(across.x, -across.y, across.y, across.x) / scale;
                    float2 root = mul(fromCell, id - 2.0 * salt + 0.5 + jitter * 0.55);
                    float2 rootHere = root + _GrownLook.zw;
                    PathHere rootPath = PathAt(rootHere, _PathNearRect);
                    float3 verge = float3(GrassVergeEnds, 1.0, 1.0);
                    [branch] if (rootPath.from < 1.3 * rootPath.halfWide + 0.3 + GrassVergeEnds) verge = PathVergeAt(rootHere, rootPath);
                    grow *= max(verge.z, PathGrownOver(rootPath, rootHere) * 0.8);
                    tuft *= GrassVergeTuft(verge);
                    thin *= lerp(0.6, 1.0, saturate(verge.x / 0.8));
                }
                float top = (0.3 + 0.7 * r) * tuft;
                if (s > grow || h - slab > top) return;
                float from = clamp(heights.x, 0.0, top) / top, falls = min(heights.y / top, from);
                float2 a = cell - (id - salt) - 0.5 - jitter * 0.55 - lean * from, b = reach + lean * falls;
                a = float2(a.x * c + a.y * sn, (a.y * c - a.x * sn) * 4.5);
                b = float2(b.x * c + b.y * sn, (b.y * c - b.x * sn) * 4.5);
                float along = saturate(-dot(a, b) / max(dot(b, b), 1e-6));
                float inside = (0.55 * (1.0 - from + falls * along) + 0.04) * thin - length(a + b * along);
                if (inside > best.inside)
                {
                    best.inside = inside;
                    best.s = s;
                    best.top = top;
                }
            }

            static const float GrassFourCellsWithin = 8.0;

            void GrassTipIn(float2 q, float2 down, float2 across, float scale, float salt, float h, float slab, float2 heights,
                float thinner, float grown, float tufted, bool nearPath, bool fourCells, inout GrassTip best)
            {
                float2x2 toCell = float2x2(across.x, across.y, -across.y, across.x) * scale;
                float2 cell = mul(toCell, q) + salt;
                float2 reach = mul(toCell, down);
                float2 middle = cell + 0.5 * reach;
                [branch] if (!fourCells)
                {
                    GrassTipAt(cell, reach, floor(middle) + salt, across, scale, salt, h, slab, heights, thinner, grown, tufted, nearPath, best);
                    return;
                }
                float2 corner = floor(middle - 0.5), within = 0.5 * abs(reach) + 0.5 * GrassJitters + max(GrassWidest * thinner, 0.5 * GrassLeans + GrassAtTip * thinner) + GrassJustPast;
                [unroll] for (int k = 0; k < 4; k++)
                {
                    float2 at = corner + float2(k & 1, k >> 1);
                    [branch] if (all(abs(middle - at - 0.5) <= within))
                        GrassTipAt(cell, reach, at + salt, across, scale, salt, h, slab, heights, thinner, grown, tufted, nearPath, best);
                }
            }

            static const float GrassMarched = 0.3, GrassMatFrays = 0.45, GrassMatWhole = 0.9;
            bool NothingRound(float inside)
            {
                float here = inside < 0.0 ? 0.0 : 1.0;
                return here + abs(ddx_fine(here)) + abs(ddy_fine(here)) < 0.5;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float grows = min(input.grow.x, input.grow.w) - 1e-6;
                clip(grows);
                [branch] if (NothingRound(grows)) return half4(0.0, 0.0, 0.0, 1.0);
                float2 q = input.local;
                float2 asToday = q - _GrownLook.zw;
                float h = input.grow.y, slab = _GrassSlab;
                PathHere pathHere = PathAt(q, _PathNearRect);
                bool nearPath = pathHere.mapped > 0.5 && pathHere.from < 1.3 * pathHere.halfWide + 1.9;
                float tussock = GrassTussock(asToday);
                float tuft = (0.55 + 0.45 * smoothstep(0.15, 0.7, GroundNoise(asToday * 1.37 + 3.1))) * lerp(0.6, 1.0, tussock);
                float reached = tuft * (nearPath ? GrassVergeTuftMost : 1.0) - (h - slab);
                clip(reached);
                [branch] if (NothingRound(reached)) return half4(0.0, 0.0, 0.0, 1.0);
                float off = 0.0, tufted = 0.0;
                [branch] if (_GrassOffRect.z > 0.0) off = SAMPLE_TEXTURE2D_LOD(_GrassOff, sampler_LinearClamp, (q - _GrassOffRect.xy) * _GrassOffRect.zw, 0).r;
                #if defined(GRAVEL_STREAMS)
                StreamHere stream = StreamAt(q, 0.03);
                [branch] if (_GrassOffRagged > 0.0 || stream.inland > 0.0)
                #else
                [branch] if (_GrassOffRagged > 0.0)
                #endif
                    tufted = (GroundNoise(asToday * 5.3 + 3.7) - 0.5) * 0.5 + (GroundNoise(asToday * 13.7 + 1.3) - 0.5) * 0.25 + (GroundNoise(asToday * 2.1 + 7.7) - 0.5) * 0.3;
                clip(0.5 - off + tufted * _GrassOffRagged);
                #if defined(GRAVEL_STREAMS)
                clip(0.4 - StreamGravelShare(stream, 0.0) * step(1e-4, stream.inland) + tufted * 0.5 * step(stream.within, -0.35));
                #endif
                float2 trodden = TreadAt(input.positionWS.xz);
                [branch] if (trodden.x > 0.0) clip(1.02 - trodden.x * (0.8 + 0.4 * GroundNoise(asToday * 45.0)) - h);
                float clump = 1.0, sprout = 1.0;
                [branch] if (input.lawn < 1.0)
                {
                    clump = smoothstep(0.44, 0.56, GroundNoise(asToday * 0.85 + 11.0) * 0.65 + GroundNoise(asToday * 2.7 + 1.3) * 0.35);
                    sprout = smoothstep(0.46, 0.66, GroundNoise(asToday * 3.3 + 5.0) * 0.6 + GroundNoise(asToday * 7.9 + 2.0) * 0.4);
                }
                float grow = min(input.grow.x * (0.62 + 0.38 * tuft) * lerp(lerp(0.2, 0.85, input.lawn), 1.0, tussock), input.grow.w * 1.333) * lerp(lerp(0.3, 1.0, clump), 1.0, input.lawn) * lerp(1.0, 0.55, smoothstep(0.1, 0.6, off) * _GrassOffRagged);
                grow = lerp(min(grow * 4.0, 0.8) * sprout, grow, input.lawn);
                clip(grow > 0.0 ? 1.0 : -1.0);
                [branch] if (NothingRound(grow > 0.0 ? 1.0 : -1.0)) return half4(0.0, 0.0, 0.0, 1.0);
                #if defined(GROUND_UNDERFOOT)
                grow *= FloorLetsGrass(q, input.lawn, input.wood, WoodLets);
                clip(grow > 0.0 ? 1.0 : -1.0);
                [branch] if (NothingRound(grow > 0.0 ? 1.0 : -1.0)) return half4(0.0, 0.0, 0.0, 1.0);
                #endif
                float3 view = input.positionWS - _WorldSpaceCameraPos;
                float drop = input.slab;
                float into = -dot(view, normalize(input.normalWS));
                float2 down = into > 1e-4 ? view.xz * (drop / into) : float2(0.0, 0.0);
                float downLength = length(down);
                float marched = min(1.0, GrassMarched / max(downLength, 1e-5));
                int steps = input.lawn < 0.5 ? clamp((int)ceil(downLength * marched / 0.09), 1, 4) : 1;
                down *= min(marched, steps * 0.09 / max(downLength, 1e-5)) / steps;
                bool fourCells = (nearPath || input.lawn < 0.5) && dot(view, view) < GrassFourCellsWithin * GrassFourCellsWithin;
                GrassTip best;
                best.inside = -1.0;
                best.s = 0.0;
                best.top = 1.0;
                float covered = min(1.0, length(down) / max(downLength, 1e-5)), thinner = lerp(0.36, 1.0, input.lawn);
                #if defined(GROUND_UNDERFOOT)
                thinner *= MeadowWide;
                #endif
                [loop] for (int k = 0; k < steps && best.inside < 0.0; k++)
                {
                    float2 on = asToday + down * k;
                    GrassTipIn(on, down, float2(1.0, 0.0), 17.0, 0.0, h, slab, float2(h - slab * covered * k, slab * covered), thinner, grow, tuft, nearPath, fourCells, best);
                    GrassTipIn(on, down, float2(0.8191, 0.5736), 13.3, 37.7, h, slab, float2(h - slab * covered * k, slab * covered), thinner, grow, tuft, nearPath, fourCells, best);
                    GrassTipIn(on, down, float2(-0.2588, 0.9659), 21.7, 91.3, h, slab, float2(h - slab * covered * k, slab * covered), thinner, grow, tuft, nearPath, fourCells, best);
                }
                #if defined(GROUND_UNDERFOOT)
                const bool mat = false;
                float matShare = 0.0, blades = best.inside;
                #else
                bool mat = best.inside < 0.0 && h <= slab + 1e-3;
                float3 verge = PathVergeAt(q, pathHere);
                float matShare = smoothstep(0.1, 0.45, grow * verge.z) * input.lawn;
                [branch] if (mat && matShare < GrassMatWhole)
                    matShare -= (1.0 - smoothstep(GrassMatFrays, GrassMatWhole, matShare)) * (0.12 + 0.75 * (GroundNoise(asToday * 15.0 + 6.1) * 0.55 + GroundNoise(asToday * 38.0 + 2.7) * 0.45));
                float blades = mat ? min(matShare, 1.0 - PathEarth(verge)) - 0.02 : best.inside;
                #endif
                clip(blades);
                [branch] if (NothingRound(blades)) return half4(0.0, 0.0, 0.0, 1.0);
                float3 p = input.positionWS;
                half4 cellsHere = ValleyCellsAt(p.xz);
                float ragged = 0.5;
                [branch] if (any(cellsHere > 0.0) || ValleyCellsNoise(p.xz * 0.35) > 0.53) ragged = ValleyCellsRagged(p.xz);
                clip(0.3 - max(max(cellsHere.b, cellsHere.r * 0.5) + (ragged - 0.5) * 0.45, cellsHere.g - 0.45));
                float charred = smoothstep(0.08, 0.35, cellsHere.r + (ragged - 0.5) * 0.3);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 blade = input.turf * (0.85 + 0.3 * best.s) * lerp(half3(1, 1, 1), half3(0.92, 1.04, 0.95), frac(best.s * 3.7)) * lerp(0.42, 1.32, saturate(h / best.top));
                blade = lerp(blade, blade * half3(1.35, 1.2, 0.8), step(0.72, frac(best.s * 13.7)) * saturate(h / best.top));
                blade = lerp(blade, blade * half3(1.12, 1.06, 0.82), step(0.8, frac(best.s * 7.3)) * smoothstep(0.6, 0.85, GroundNoise(asToday * 0.45 + 11.3)) * saturate(h / best.top));
                blade *= lerp(half3(1.75, 1.5, 1.0), half3(1.0, 1.0, 1.0), input.lawn);
                half3 c = mat ? lerp(input.turf * 0.8, GrassThatch(input.turf, asToday), saturate(matShare * 3.0)) : blade;
                c *= 1.0 - 0.5 * saturate(cellsHere.g * 2.0);
                clip(lerp(1.0, 0.3, smoothstep(0.3, 0.7, cellsHere.r)) - saturate(h / best.top) * charred);
                c = lerp(c, half3(0.018, 0.014, 0.01), charred);
                half3 lit = light.color * (input.grow.z * GreatShadow(p) * light.shadowAttenuation * lerp(0.8, 1.2, GroundNoise(asToday * 0.45 + 2.2))) + input.ambient * GroundShadeAt(input.positionCS) + FireLightOn(p, float3(0.0, 1.0, 0.0), 0.8, _EffectTime) * saturate(0.4 + h / best.top) * (1.0 - 0.9 * charred) + half3(1.0, 0.36, 0.08) * (ValleyCellsFireNear(p.xz) * NearFireLights * saturate(0.3 + h / best.top) * (1.0 - charred)) + TreadLight(trodden.y, h / best.top) / max(c, 0.02);
                half3 through = half3(0.0, 0.0, 0.0);
                [branch] if (LeafLit() && !mat && LeafSeen(-view, light.direction))
                {
                    float up = saturate(h / best.top);
                    float3 toEye = -normalize(view);
                    through = LeafThrough(c, light.color * (light.shadowAttenuation * input.cloud * GreatShadow(p)), SampleSH(-toEye), toEye, toEye, light.direction, BladeLets * up * up, 1.0);
                }
                return half4(Aired(c * lit + through, input.positionWS), 1.0);
            }
            ENDHLSL
        }
    }
}
