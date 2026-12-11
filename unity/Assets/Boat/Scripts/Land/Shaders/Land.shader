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
// An island's near and far ground and rocks cross-fade by the LoD dither at their line (F51, SmallLevels, LOD_FADE_CROSSFADE).
// The valley isle's cells drawn on it (I26b, ValleyCells.hlsl): burning ground aglow, scorched charred, wet darker and glossy.
// The home village's own ground (C149, VillageGroundMap): trodden earth where its plan clears it (r), worn bare and darker down its ways and in rings at its doors and seats (g), damp at every foot (b, lusher where it is grass), shaded under and close round what is built (a: C150's baked contact shade at every wall foot, post and stilt, under a raised floor and the eaves, with the roofs' drip lines), each edge broken by noise finer than its map; the trodden earth mottled from dark packed earth to pale loose sand with darker duff and small stones, its gaps well inside it loose sand and never lush, not the island's ground; each way drawn from its own map (_VillageWays: how far its middle is, its wear, its half width), its edge ragged and soft over a third of its half width, darker packed where the feet go and looser and paler at its sides, grass tufts creeping in, and a grass strip down the middle of the less worn; across trodden earth a way is only its darker packed line where the feet go.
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
        _PathNear ("How near the hill path", 2D) = "white" {}
        _PathNearRect ("Its place", Vector) = (0, 0, 0, 0)
        _PathNearLook ("Its reach and the worn half-width", Vector) = (4, 0.85, 0, 0)
        _PalmShadeRect ("Palm shade's place", Vector) = (0, 0, 0, 0)
        _GroundLayers ("Ground's layers", 2D) = "black" {}
        _GroundLayersRect ("Ground's layers' place", Vector) = (0, 0, 0, 0)
        _Wet ("How wet the ground is", Float) = 0
        _Litter ("Leaf litter under a canopy", Color) = (0.4, 0.32, 0.22, 1)
        _LitterShare ("How much of the floor under a canopy is litter", Float) = 0
        _Columns ("Basalt columns in the cliffs", Float) = 0
        _MadeLook ("A generated island's own ground looks", Float) = 0
        _VillageGround ("The village's own ground", 2D) = "black" {}
        _VillageGroundRect ("The village's ground's place", Vector) = (0, 0, 0, 0)
        _VillageWays ("The village's ways", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Sea/Shaders/Underwater.hlsl"
        #include "../../Look/Shaders/GroundLayers.hlsl"
        #include "../../Look/Shaders/GrassWind.hlsl"
        #include "../../Air/Shaders/Air.hlsl"
        #include "SandPatch.hlsl"
        #include "../../World/Shaders/ValleyCells.hlsl"

        float _SeaLevel, _SeaUnder;
        TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
        TEXTURE2D(_SeaSmall1);
        TEXTURE2D(_WetSandTex);
        TEXTURE2D(_PalmShade);
        TEXTURE2D(_VillageGround);
        TEXTURE2D(_VillageWays);
        TEXTURE2D(_PathNear);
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
        half4 _Sand, _Grass, _Lush, _Dry, _Earth, _Rock, _Reef, _Worn, _Litter;
        float4 _PalmShadeRect, _GroundLayersRect, _VillageGroundRect, _PathNearRect, _PathNearLook;
        float _Wet, _Columns, _MadeLook, _LitterShare;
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
            return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), u.x), lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), u.x), u.y);
        }

        struct SandShape
        {
            float steepen;
            float washLine;
        };

        SandShape SandShapeAt(float2 q, float above, float weedAt)
        {
            SandShape s;
            s.steepen = 0.0;
            s.washLine = 0.0;
            float aboveStep = fwidth(above);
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

        half3 SandGrain(half3 color, float2 q)
        {
            float2 fine = q * 260.0;
            float seen = saturate(1.0 - length(fwidth(fine)) * 0.8);
            [branch] if (seen <= 0.0) return color;
            float g = Hash(floor(fine));
            float kind = frac(g * 61.7);
            color *= 1.0 + (g - 0.5) * 0.42 * seen;
            color = lerp(color, half3(0.92, 0.89, 0.82), step(0.94, kind) * 0.35 * seen);
            return lerp(color, color * half3(0.35, 0.32, 0.3), step(kind, 0.05) * 0.5 * seen);
        }

        half3 MadeOver(half3 under, float4 over, float2 q)
        {
            float sandEdge = over.w - 8.0 + (Noise(q * 0.31 + 23.0) - 0.5) * 0.24 + (Noise(q * 1.3 + 5.0) - 0.5) * 0.06;
            float sandSoft = max(fwidth(sandEdge) * 0.75, 0.015);
            half3 ground = lerp(under, _Sand.rgb, smoothstep(-sandSoft, sandSoft, sandEdge));
            float wayEdge = over.z - 8.0 - length(over.xy) + (Noise(q * 0.9 + 37.0) - 0.5) * 0.25;
            float waySoft = max(fwidth(wayEdge) * 0.75, 0.06);
            return lerp(ground, _Worn.rgb, smoothstep(-waySoft, waySoft, wayEdge));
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
            #pragma multi_compile _ _SAND_PATCH
            #pragma multi_compile_local _ _SAND_OVERLAY
            #pragma multi_compile _ LOD_FADE_CROSSFADE

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                float4 made : TEXCOORD1;
                float4 over : TEXCOORD2;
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
                o.over = input.over * _MadeLook;
                o.bend = GrassWindAt(o.local, o.positionWS.xz).bend;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(input.positionCS);
                #endif
                float3 p = input.positionWS;
                float3 n = normalize(input.normalWS);
                float3 faceN = normalize(cross(ddy(input.fromEye), ddx(input.fromEye)));
                faceN *= sign(dot(faceN, n) + 1e-4);
                n = normalize(lerp(n, faceN, 1.0 - smoothstep(0.35, 0.6, abs(faceN.y))));
                SandCut(p);
                #if defined(_SAND_OVERLAY)
                SandOverlayCut(p.xz);
                n = SandOverlayNormal(n, p.xz);
                #endif
                float2 q = input.local;
                float rough = GroundRough(q);
                float patchy = Noise(q * 0.06);

                half3 color = _Sand.rgb * (0.86 + 0.24 * rough);
                float softSand = 0.0;
                #if defined(_SAND_OVERLAY)
                softSand = SandPatchAt(p.xz).r;
                #endif
                SandShape sandShape = SandShapeAt(q, p.y - softSand - _SeaLevel, 0.75 + 0.25 * patchy);
                float softFade = saturate(1.0 - abs(softSand) / 0.02);
                sandShape.steepen *= softFade;
                sandShape.washLine *= softFade;
                color = SandGrain(color, q);
                float sandBright = dot(_Sand.rgb, half3(0.3, 0.59, 0.11));
                color = lerp(color, color * 0.86 + half3(0.05, 0.047, 0.042) * saturate(1.0 - 4.0 * sandBright), 0.65 * sandShape.washLine);
                float kept;
                float2 wetWarp = float2(Noise(q * 0.9) - 0.5, Noise(q * 0.9 + 41.0) - 0.5) * 0.6
                    + float2(Noise(q * 3.1 + 7.0) - 0.5, Noise(q * 3.1 + 19.0) - 0.5) * 0.3
                    + float2(Noise(q * 11.0 + 3.0) - 0.5, Noise(q * 11.0 + 29.0) - 0.5) * 0.08;
                float since = WetSandSince(p.xz + wetWarp, kept);
                float driesBy = _WetSandLook.x * lerp(0.55, 1.35, Noise(q * 0.21 + 13.0));
                float wetDark = lerp(0.7, 1.0, Noise(q * 0.35 + 57.0));
                float wet = lerp(1.0 - smoothstep(0.1, 0.7, p.y), pow(saturate(1.0 - max(since, 0.0) / driesBy), 1.5) * wetDark, kept);
                float shine = kept * exp(-max(since, 0.0) / max(_WetSandLook.y, 0.01)) * smoothstep(_SeaLevel - 0.3, _SeaLevel + 0.1, p.y);
                float wetting = step(0.5, _WetSandRect.w);
                color *= lerp(half3(1.0, 1.0, 1.0), lerp(half3(0.72, 0.72, 0.72), half3(0.6, 0.56, 0.5), wetting), wet);
                color *= lerp(half3(1.0, 1.0, 1.0), half3(1.07, 1.04, 0.95), smoothstep(0.8, 3.0, p.y - _SeaLevel) * (1.0 - wet) * wetting);
                color = lerp(color, color * half3(0.72, 0.68, 0.6), smoothstep(0.18, 0.02, abs(p.y - 0.75 - 0.25 * patchy)) * 0.5);
                float upright = min(n.y, abs(faceN.y));
                float green = GroundGreen(p.y, upright, rough, patchy);
                half2 palmShade = SAMPLE_TEXTURE2D_LOD(_PalmShade, sampler_LinearClamp, (q - _PalmShadeRect.xy) * _PalmShadeRect.zw, 0).rg;
                GroundLayer layer = GroundLayersAt(q, _GroundLayersRect, n.y, palmShade.g);
                half3 turf = GroundTurf(layer, _Grass.rgb, _Lush.rgb, _Dry.rgb, _Earth.rgb, rough);
                turf = lerp(turf, _Lush.rgb * half3(0.8, 0.85, 0.8), smoothstep(0.58, 0.72, Noise(q * 0.16)) * 0.55 * (1.0 - layer.dry) * (1.0 - layer.earth));
                turf = GrassBent(turf, input.bend);
                half3 grained = MadeTurf(input.made.rgb, layer, rough);
                input.made.rgb = lerp(input.made.rgb, lerp(grained, GrassBent(grained, input.bend), 0.25), saturate(input.made.a - 1.0));
                color = lerp(color, turf, green);
                float litter = _LitterShare * (1.0 - layer.dry);
                half3 leaves = _Litter.rgb * (0.8 + 0.4 * rough) * lerp(half3(0.85, 0.9, 1.0), half3(1.1, 1.0, 0.85), Noise(q * 1.7));
                color = lerp(color, leaves, litter * green);
                float bare = GroundBare(input.color.g, upright, rough, p.y);
                color = lerp(color, _Rock.rgb * (0.7 + 0.6 * rough), bare);
                float2 jointed = q * 0.55 + float2(0.5 * fmod(floor(q.y * 0.55), 2.0), 0.0);
                float2 inCell = frac(jointed);
                float joint = smoothstep(0.09, 0.0, min(min(inCell.x, 1.0 - inCell.x), min(inCell.y, 1.0 - inCell.y)));
                float face = _Columns * bare * (1.0 - smoothstep(0.3, 0.6, upright));
                color = lerp(color, color * (0.55 + 1.0 * Hash(floor(jointed))) * (1.0 - 0.8 * joint), face);
                float water = (1.0 - input.color.a) * _MadeLook;
                half3 madeGround = MadeOver(input.made.rgb, input.over, q) * (0.84 + 0.32 * rough) * lerp(0.92, 1.08, patchy) * lerp(1.0, 0.75, wet);
                color = lerp(color, madeGround, saturate(input.made.a) * (1.0 - water));
                color = lerp(color, input.made.rgb * lerp(0.9, 1.05, Noise(q * 0.5)), water);
                float worn = input.color.b * smoothstep(0.15, 0.55, input.color.b + (Noise(q * 2.3) - 0.5) * 0.5);
                float fromPath = SAMPLE_TEXTURE2D_LOD(_PathNear, sampler_LinearClamp, (q - _PathNearRect.xy) * _PathNearRect.zw, 0).r * _PathNearLook.x;
                float3 verge = PathVerge(q, fromPath, _PathNearLook.y);
                float mapped = step(fromPath, _PathNearLook.x - 0.1);
                worn = lerp(worn, PathEarth(verge), mapped);
                half3 trodden = _Worn.rgb * (0.78 + 0.34 * rough) * lerp(half3(1, 1, 1), half3(0.86, 0.9, 0.95), smoothstep(0.6, 0.8, Noise(q * 0.9)));
                float tread = (1.0 - smoothstep(0.25, 0.7, fromPath / _PathNearLook.y)) * mapped;
                float grit = GroundNoise(q * 7.0) * 0.6 + GroundNoise(q * 19.0) * 0.4;
                half3 dust = dot(_Worn.rgb, half3(0.3, 0.59, 0.11)) * half3(1.3, 1.2, 1.02);
                trodden = lerp(trodden, lerp(_Worn.rgb * (0.7 + 0.35 * grit), lerp(_Worn.rgb * 1.15, dust, 0.4) * (0.97 + 0.06 * grit), tread), mapped);
                trodden *= lerp(1.0, 0.62, smoothstep(-0.1, -0.01, verge.x) * (1.0 - verge.y) * mapped);
                trodden *= lerp(1.0, 0.68, smoothstep(0.62, 0.82, GroundNoise(q * 0.5 + 4.4)) * (1.0 - 0.5 * tread) * mapped);
                float2 crackAt = q * 3.5;
                float2 crackCell = floor(crackAt);
                float first = 9.0, second = 9.0;
                for (int cy = -1; cy <= 1; cy++)
                    for (int cx = -1; cx <= 1; cx++)
                    {
                        float2 cell = crackCell + float2(cx, cy);
                        float2 seed = cell + float2(GroundHash(cell + 1.7), GroundHash(cell + 8.3));
                        float d = length(crackAt - seed);
                        second = d < first ? first : min(second, d);
                        first = min(first, d);
                    }
                float crack = (1.0 - smoothstep(0.0, 0.015 + fwidth(crackAt.x) * 1.5, second - first)) * smoothstep(0.62, 0.75, GroundNoise(q * 0.4 + 9.1)) * smoothstep(0.35, 0.65, GroundNoise(q * 6.0 + 4.2));
                float rut = (1.0 - smoothstep(0.03, 0.09, abs(fromPath - 0.32 - (GroundNoise(q * 0.5 + 2.2) - 0.5) * 0.15))) * smoothstep(0.45, 0.65, GroundNoise(q * 0.25 + 7.7));
                trodden *= 1.0 - (0.2 * crack * tread + 0.22 * rut) * mapped;
                color = lerp(color, trodden, worn);
                half4 village = SAMPLE_TEXTURE2D_LOD(_VillageGround, sampler_LinearClamp, (q - _VillageGroundRect.xy) * _VillageGroundRect.zw, 0);
                [branch] if (any(village > 0.004))
                {
                    float broken = (Noise(q * 1.3 + 5.0) - 0.5) * 0.42 + (Noise(q * 4.1 + 17.0) - 0.5) * 0.24 + (Noise(q * 13.0 + 31.0) - 0.5) * 0.1;
                    float trod = smoothstep(0.3, 0.7, village.r + broken);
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
                    color = lerp(lerp(color, gaps, smoothstep(0.55, 0.9, village.r)), earth, trod);
                    half4 way = SAMPLE_TEXTURE2D_LOD(_VillageWays, sampler_LinearClamp, (q - _VillageGroundRect.xy) * _VillageGroundRect.zw, 0);
                    float onWay = 0.0;
                    [branch] if (way.a > 0.5 && way.r < 0.99)
                    {
                        float halfWide = max(way.b * 2.0, 0.1), wear = way.g;
                        float wobble = (Noise(q * 0.7 + 91.0) - 0.5) * 0.3 + (Noise(q * 3.2 + 57.0) - 0.5) * 0.2 + (Noise(q * 11.0 + 5.0) - 0.5) * 0.1;
                        float rel = (way.r * 2.0 + wobble) / halfWide;
                        onWay = 1.0 - smoothstep(0.62, 1.12, rel + (Noise(q * 17.0 + 3.0) - 0.5) * 0.3);
                        float feet = 1.0 - smoothstep(0.05, 0.8, rel);
                        half3 path = lerp(loose * (0.9 + 0.18 * m2), packed * lerp(0.95, 0.8, wear) * (0.88 + 0.24 * m3), feet * (0.35 + 0.65 * wear));
                        path *= 0.9 + 0.2 * rough;
                        float strip = (1.0 - smoothstep(0.5, 0.8, wear)) * (1.0 - smoothstep(0.14, 0.32, rel + (Noise(q * 4.0 + 21.0) - 0.5) * 0.25));
                        float creep = smoothstep(0.5, 1.0, rel) * (1.0 - 0.7 * wear) + (1.0 - wear) * 0.2;
                        float clumps = Noise(q * 8.5 + 63.0) * 0.6 + Noise(q * 21.0 + 29.0) * 0.4;
                        float tufts = smoothstep(1.0 - creep * 0.6, 1.06 - creep * 0.6, clumps);
                        path = lerp(sandy * lerp(1.0, 0.95, feet), path, onGrass);
                        path = lerp(path, lerp(turf, packed, 0.3) * (0.8 + 0.3 * m3), saturate(max(strip * (0.55 + 0.35 * Noise(q * 9.0 + 2.0)), tufts * 0.8)) * onGrass * (1.0 - trod));
                        path = lerp(path, lerp(earth, packed * lerp(0.95, 0.8, wear) * (0.88 + 0.24 * m3), feet * (0.35 + 0.65 * wear)), trod);
                        color = lerp(color, path, onWay);
                    }
                    float bareWorn = smoothstep(0.2, 0.75, village.g + broken * 0.7) * trod * (1.0 - onWay);
                    color = lerp(color, color * half3(0.86, 0.83, 0.8), bareWorn * 0.7);
                    float dampHere = village.b * (0.75 + 0.5 * Noise(q * 3.3 + 11.0));
                    float lushHere = dampHere * smoothstep(0.45, 0.85, green) * (1.0 - trod) * (1.0 - smoothstep(0.5, 0.85, village.r));
                    color = lerp(color, _Lush.rgb * (0.75 + 0.35 * rough), saturate(lushHere * 0.65));
                    color *= lerp(1.0, 0.82, saturate(dampHere * (0.3 + 0.5 * trod)));
                    float shade = village.a * (0.8 + 0.2 * Noise(q * 9.0 + 23.0));
                    color *= lerp(1.0, 0.5, shade);
                    worn = max(worn, trod);
                }
                float coral = input.color.r * smoothstep(0.5, -0.2, p.y);
                color = lerp(color, _Reef.rgb * (0.55 + 0.9 * Noise(q * 0.9)) * lerp(half3(1, 1, 1), half3(1.1, 0.8, 0.75), Noise(q * 0.23)), coral);

                color *= 1.0 - palmShade.r;
                float hollow = GroundLayerMap(q, _GroundLayersRect).r;
                float flat = smoothstep(0.93, 0.985, n.y);
                float puddle = _Wet * flat * smoothstep(0.62, 0.8, hollow + (Noise(q * 0.35) - 0.5) * 0.35) * smoothstep(1.2, 2.0, p.y) * (1.0 - worn);
                float damp = _Wet * saturate(green + bare + palmShade.g * 2.0) * (1.0 - 0.8 * litter);
                color *= lerp(1.0, 0.72, damp);
                color = lerp(color, color * 0.35, puddle);

                half3 cellGlow = half3(0.0, 0.0, 0.0);
                float cellSheen = 0.0;
                half4 cellsHere = ValleyCellsAt(p.xz);
                [branch] if (any(cellsHere > 0.0))
                {
                    ValleyGround onCells = ValleyCellsOnGround(cellsHere, color, p.xz, _Time.y);
                    color = onCells.color;
                    cellGlow = onCells.glow;
                    cellSheen = onCells.sheen;
                }

                float sandy = (1.0 - green) * (1.0 - bare) * (1.0 - worn) * (1.0 - coral) * (1.0 - water);
                n = normalize(lerp(n, float3(0.0, 1.0, 0.0), water));
                n = normalize(lerp(n, SandNormal(n, sandShape.steepen), sandy * smoothstep(0.5, 0.75, n.y)));
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                float sunHere = CloudShadow(p.xz);
                float deep = _SeaLevel - p.y;
                if (_SeaUnder > 0.5 && deep > 0.0)
                {
                    float squeeze = SAMPLE_TEXTURE2D(_SeaSmall0, sampler_SeaSmall0, p.xz / 37.0).a + SAMPLE_TEXTURE2D(_SeaSmall1, sampler_SeaSmall0, p.xz / 7.3).a;
                    float gathered = clamp(1.0 + squeeze * 0.4 * saturate(deep / 0.7) * exp(-deep / 6.0), 0.75, 1.6);
                    sunHere *= gathered * gathered * 1.2;
                }
                half3 lit = light.color * (saturate(dot(n, light.direction)) * light.shadowAttenuation * sunHere) + SampleSH(n) * (1.0 - palmShade.g);
                float3 view = normalize(_WorldSpaceCameraPos - p);
                float sheen = max(max(shine * sandy, water * 1.2), max(_Wet * bare * 0.45 + damp * 0.12, puddle * 1.4));
                half3 glint = light.color * (pow(saturate(dot(n, normalize(light.direction + view))), 90.0) * light.shadowAttenuation * sunHere * 0.6) + SampleSH(reflect(-view, n)) * (0.04 + 0.5 * pow(1.0 - saturate(dot(n, view)), 5.0));
                if (_SeaUnder > 0.5)
                {
                    float3 toward = normalize(p - _WorldSpaceCameraPos);
                    return half4(lerp(UnderWater(toward, _Time.y), color * lit, AirSeen(length(p - _WorldSpaceCameraPos))), 1.0);
                }
                return half4(Aired(DulledFar(color * lit + glint * max(sheen, cellSheen) + cellGlow, p, _MadeLook), p), 1.0);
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
            #pragma multi_compile _ _SAND_PATCH
            #pragma multi_compile_local _ _SAND_OVERLAY
            #pragma multi_compile _ LOD_FADE_CROSSFADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;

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
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _LightDirection));
                #if UNITY_REVERSED_Z
                positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                Shadowed o;
                o.positionCS = positionCS;
                o.positionWS = positionWS;
                return o;
            }

            half4 Frag(Shadowed input) : SV_Target
            {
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
            #pragma multi_compile _ _SAND_PATCH
            #pragma multi_compile_local _ _SAND_OVERLAY
            #pragma multi_compile _ LOD_FADE_CROSSFADE

            struct Deep
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            Deep Vert(float4 positionOS : POSITION)
            {
                Deep o;
                #if defined(_SAND_OVERLAY)
                float3 normalWS;
                o.positionWS = SandOverlayWorld(positionOS.xyz, normalWS);
                #else
                o.positionWS = TransformObjectToWorld(positionOS.xyz);
                #endif
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                return o;
            }

            half4 Frag(Deep input) : SV_Target
            {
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
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _SAND_PATCH
            #pragma multi_compile_local _ _SAND_OVERLAY
            #pragma multi_compile _ LOD_FADE_CROSSFADE

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            Varyings Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                Varyings o;
                #if defined(_SAND_OVERLAY)
                o.positionWS = SandOverlayWorld(positionOS.xyz, o.normalWS);
                #else
                o.positionWS = TransformObjectToWorld(positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(normalOS);
                #endif
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(input.positionCS);
                #endif
                SandCut(input.positionWS);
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
