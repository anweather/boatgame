// The forest island's cliffs (C185, CliffRockStep): the cut rock painted by its bed (dark columnar basalt, browner hackly entablature, grey sheeted lava, rusty scoria, red bole, ochre tuff), the colonnade's columns jointed where the model's own joints stand and crossed by their breaks, darker in the hollows the field says are closed to the sky, wet and mossed below the seeps, and by the fall dark and shining, its floor wet gravel with puddles, bright moss in patches where light reaches, the waterline's black band with weed below it and lichen above, the fallen blocks weathered paler, the platform's stones, and turf on the top in the island's own colours; lit by the sun with shadows, the sky and the clouds, under the sea and through the air as the ground is.
Shader "Boat/Cliff Rock"
{
    Properties
    {
        _Lush ("Lush grass", Color) = (0.05, 0.15, 0.04, 1)
        _Grass ("Grass", Color) = (0.15, 0.25, 0.07, 1)
        _Earth ("Bare earth", Color) = (0.2, 0.15, 0.1, 1)
        _Sand ("Sand", Color) = (0.12, 0.12, 0.13, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #define _MAIN_LIGHT_SHADOWS_CASCADE 1
        #define _SHADOWS_SOFT 1
        #define AIR_LOOKS
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Air/Shaders/GreatShadow.hlsl"
        #include "../../Light/Shaders/LowSun.hlsl"
        #include "../../Sea/Shaders/NearCorner.hlsl"
        #include "../../Sea/Shaders/Underwater.hlsl"
        #define PEAK_CLOUD
        #include "../../Air/Shaders/Air.hlsl"

        CBUFFER_START(UnityPerMaterial)
        half4 _Lush, _Grass, _Earth, _Sand;
        CBUFFER_END

        float _SeaLevel, _SeaUnder;
        TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
        #include "../../Sea/Shaders/UnderClear.hlsl"
        float4 _CliffBeds[128];
        float4 _CliffShift[256];
        float4 _CliffDip, _CliffCentre, _CliffJointsSize;
        TEXTURE2D(_CliffJoints);

        static const float EndSize = 1.1, FineBump = 9.0, Speckle = 24.0, Grit = 61.0, JointDark = 0.6, FlatFaces = 0.75, RockLift = 1.75, Wrap = 0.15, Bounce = 0.14, ShadeLeast = 0.22;

        float CliffHash(float2 p)
        {
            p = frac(p * float2(0.1031, 0.1030));
            p += dot(p, p.yx + 33.33);
            return frac((p.x + p.y) * p.y);
        }

        float CliffNoise(float2 p)
        {
            float2 i = floor(p), f = frac(p);
            float2 u = f * f * (3.0 - 2.0 * f);
            return lerp(lerp(CliffHash(i), CliffHash(i + float2(1, 0)), u.x), lerp(CliffHash(i + float2(0, 1)), CliffHash(i + float2(1, 1)), u.x), u.y);
        }

        float Planar(float3 p, float3 w, float scale)
        {
            return CliffNoise(p.yz * scale) * w.x + CliffNoise(p.xz * scale + 17.0) * w.y + CliffNoise(p.xy * scale + 31.0) * w.z;
        }

        float Seen(float3 p, float scale)
        {
            float px = length(fwidth(p));
            return saturate(1.6 - px * scale * 2.5);
        }

        float Octave(float3 p, float3 w, float scale)
        {
            float k = Seen(p, scale);
            return lerp(0.5, Planar(p, w, scale), k);
        }

        float Fbm(float3 p, float3 w)
        {
            return Planar(p, w, 0.13) * 0.45 + Octave(p, w, 0.6) * 0.3 + Octave(p, w, 2.7) * 0.17 + Octave(p, w, 11.0) * 0.08;
        }

        int BedAt(float level)
        {
            int count = (int)_CliffCentre.z;
            int lo = 0, hi = count - 1;
            [loop] for (int it = 0; it < 8 && lo < hi; it++)
            {
                int mid = (lo + hi + 1) / 2;
                if (_CliffBeds[mid].x <= level) lo = mid;
                else hi = mid - 1;
            }
            return lo;
        }

        float ShiftAt(float s, float y, float4 bed, float2 phase)
        {
            float rise = y - bed.x;
            float lean = 0.12 * sin(s / 31.0 + phase.x) + 0.07 * sin(s / 9.7 + phase.y);
            float curve = 0.01 * sin(s / 17.0 + phase.y);
            float shift = lean * rise + curve * rise * rise;
            if ((int)bed.z == 1) shift += 0.25 * sin(rise * 1.3 + s * 0.8 + phase.x) + 0.12 * sin(rise * 2.6 - s * 1.1 + phase.y);
            return shift;
        }

        float3 Boulders(float3 q)
        {
            float2 base = floor(q.xz);
            float best = 9.0, second = 9.0;
            float2 cell = base;
            [unroll] for (int j = -1; j <= 1; j++)
                [unroll] for (int i = -1; i <= 1; i++)
                {
                    float2 g = base + float2(i, j);
                    float2 at = g + float2(CliffHash(g), CliffHash(g + 13.7)) * 0.8 + 0.1;
                    float d = length(q.xz - at);
                    if (d < best) { second = best; best = d; cell = g; }
                    else if (d < second) second = d;
                }
            return float3(cell, second - best);
        }

        float3 Stones(float2 q, out float2 off)
        {
            float2 base = floor(q);
            float best = 9.0, second = 9.0;
            float2 cell = base;
            off = 0.0;
            [unroll] for (int j = -1; j <= 1; j++)
                [unroll] for (int i = -1; i <= 1; i++)
                {
                    float2 g = base + float2(i, j);
                    float2 at = g + float2(CliffHash(g), CliffHash(g + 13.7)) * 0.8 + 0.1;
                    float d = length(q - at);
                    if (d < best) { second = best; best = d; cell = g; off = q - at; }
                    else if (d < second) second = d;
                }
            return float3(cell, second - best);
        }

        struct Rocked
        {
            half3 colour;
            float3 n;
            float gloss;
        };

        Rocked RockAt(float3 p, float3 n, float4 paint, float2 along)
        {
            Rocked r;
            float3 w = abs(n);
            w /= w.x + w.y + w.z;
            float2 local = p.xz - (_CliffCentre.xy - NearCorner(_CliffCentre.xy));
            float level = p.y - dot(_CliffDip.xy, local - _CliffDip.zw);
            int b = BedAt(level);
            float4 bed = _CliffBeds[b];
            int kind = (int)bed.z;
            int part = (int)floor(paint.a * 4.0);
            float open = paint.r, wet = paint.g, green = paint.b;
            float face = along.y;
            float s = along.x;
            float grain = Fbm(p, w);
            float fine = Octave(p, w, 6.0);
            float upright = 1.0 - saturate(abs(n.y));

            half3 basalt = half3(0.075, 0.075, 0.08);
            half3 c = basalt;
            if (kind == 1) c = half3(0.1, 0.092, 0.085);
            else if (kind == 2) c = half3(0.13, 0.125, 0.12);
            else if (kind == 3) c = lerp(half3(0.12, 0.075, 0.06), half3(0.08, 0.06, 0.05), CliffNoise(p.xz * 1.7 + p.y));
            else if (kind == 4) c = half3(0.16, 0.08, 0.055);
            else if (kind == 5) c = half3(0.15, 0.12, 0.09);
            c *= RockLift;

            float joint = 0.0, jointShade = 0.0, columnTint = 1.0, cross = 0.0, facet = 0.0, across = 0.5;
            if (kind <= 2 && part == 0)
            {
                float2 phase = _CliffShift[(int)face * 128 + b].xy;
                float foot = s - ShiftAt(s, p.y, bed, phase);
                foot = s - ShiftAt(foot, p.y, bed, phase);
                float texel = face < 0.5 ? _CliffJointsSize.z : _CliffJointsSize.w;
                float x = (foot + 6.0) / texel;
                int row = (int)face * (int)_CliffCentre.z + b;
                float xc = clamp(floor(x), 0.0, _CliffJointsSize.x - 1.0);
                float2 j = LOAD_TEXTURE2D(_CliffJoints, int2((int)xc, row)).xy;
                float left = j.x + (foot - (-6.0 + (xc + 0.5) * texel));
                float edge = min(left, j.y - left);
                float start = foot - left;
                float h = CliffHash(float2(start * 7.31, b * 3.7 + face * 11.0));
                float wide = (kind == 2 ? 0.06 : 0.035) + fwidth(foot) * 0.8;
                joint = (1.0 - smoothstep(wide * 0.4, wide, edge)) * upright;
                columnTint = lerp(0.45, 1.5, h);
                jointShade = (1.0 - smoothstep(wide, wide * 5.0, edge)) * upright;
                facet = (h - 0.5) * (kind == 2 ? 0.7 : 1.6);
                across = saturate(left / max(j.y, 0.05));
                if (kind == 0)
                {
                    float rowHigh = lerp(0.45, 1.3, CliffHash(float2(h * 91.0, 3.0))) * max(bed.w, 0.6);
                    float t = frac((p.y - bed.x + h * 7.0) / rowHigh);
                    float edgeY = min(t, 1.0 - t) * rowHigh;
                    float some = step(0.35, CliffHash(float2(floor((p.y - bed.x + h * 7.0) / rowHigh), h * 53.0)));
                    cross = (1.0 - smoothstep(0.012, 0.03 + fwidth(p.y), edgeY)) * some * upright;
                }
            }

            half3 weathered = lerp(half3(0.13, 0.125, 0.12), half3(0.16, 0.15, 0.13), CliffNoise(p.xz * 0.08 + p.y * 0.05));
            float weather = saturate(open * 0.8 - 0.25 + (grain - 0.5) * 0.5) * (kind <= 2 ? 0.3 : 0.15);
            float stain = CliffNoise(float2(s * 0.9 + face * 17.0, p.y * 0.04)) * 0.6 + CliffNoise(float2(s * 3.1, p.y * 0.12)) * 0.4;
            c = lerp(c * columnTint, weathered, weather);
            c *= 0.7 + 0.6 * grain;
            c *= 1.0 - JointDark * jointShade;
            c *= 0.7 + 0.6 * Octave(p, w, Speckle);
            c *= 0.85 + 0.3 * Octave(p + 3.7, w, Grit) * (part == 2 ? 0.3 : 1.0);
            c *= lerp(0.9, 0.7, kind >= 3 ? 1.0 : 0.0) + lerp(0.2, 0.6, kind >= 3 ? 1.0 : 0.0) * fine;
            c *= lerp(1.0, 0.62, smoothstep(0.45, 0.75, stain) * upright);
            c *= 1.0 - 0.75 * joint;
            c *= 1.0 - 0.45 * cross;
            float contact = 1.0 - smoothstep(0.0, 0.18, min(level - bed.x, bed.y - level));
            c *= 1.0 - 0.3 * contact * upright;

            float above = p.y - _SeaLevel;
            float lichenAt = CliffNoise(p.xz * 0.9 + p.y * 0.7) * 0.6 + CliffNoise(float2(s, p.y) * 3.1) * 0.4;
            float lichenZone = smoothstep(4.0, 7.0, above) * saturate(open * 1.4 - 0.2) * (1.0 - wet);
            half3 lichen = lerp(half3(0.36, 0.37, 0.32), half3(0.46, 0.32, 0.12), step(0.82, CliffNoise(p.xz * 0.3 + p.y * 0.21)));
            c = lerp(c, lichen, smoothstep(0.66, 0.74, lichenAt) * lichenZone * 0.35);

            float band = 3.2 + 1.2 * CliffNoise(float2(s * 0.15, 0.0)) + 0.6 * (CliffNoise(float2(s * 1.3, p.y)) - 0.5);
            float black = (1.0 - smoothstep(band - 0.25, band + 0.25, above)) * smoothstep(-0.6, 0.4, above);
            c = lerp(c, half3(0.03, 0.032, 0.03) * (0.8 + 0.4 * fine), black * 0.9);
            float weed = 1.0 - smoothstep(0.0, 0.7, above + (fine - 0.5) * 0.4);
            c = lerp(c, lerp(half3(0.05, 0.06, 0.025), half3(0.11, 0.08, 0.03), CliffNoise(p.xz * 2.1)), weed * 0.9);

            float3 stoneTilt = 0.0;
            float below = saturate(-n.y * 2.2 - 0.3);
            float roofWet = 0.0;
            if (below > 0.0 && part != 1)
            {
                float endSize = EndSize * lerp(0.6, 1.3, CliffNoise(p.xz * 0.11 + 3.0)) * (kind <= 2 ? 1.0 : 1.6);
                float2 endOff;
                float3 end = Stones(p.xz / endSize, endOff);
                float endTone = CliffHash(end.xy + 2.9);
                float seenEnd = Seen(p, 1.0 / endSize);
                float rim = smoothstep(0.14, 0.0, end.z) * seenEnd;
                float sunk = step(0.72, CliffHash(end.xy + 6.1)) * seenEnd;
                c = lerp(c, c * lerp(0.55, 1.35, endTone) * (1.0 - 0.75 * rim) * (1.0 - 0.35 * sunk), below);
                stoneTilt = float3(endOff.x, 0.0, endOff.y) * (1.5 - 2.5 * sunk) * seenEnd * below;
                float drip = smoothstep(0.55, 0.8, CliffNoise(p.xz * 0.35 + 11.0)) * (rim * 0.7 + 0.3 * smoothstep(0.6, 0.9, CliffHash(end.xy + 9.9)));
                roofWet = drip * below;
            }
            if (part == 2)
            {
                float size = lerp(0.35, 1.8, CliffNoise(p.xz * 0.13) * 0.7 + CliffNoise(p.xz * 0.6) * 0.3);
                float2 stoneOff;
                float3 cellAt = Stones(p.xz / size, stoneOff);
                float seenStone = Seen(p, 1.0 / size);
                float tone = CliffHash(cellAt.xy + 5.1);
                half3 stones = lerp(half3(0.045, 0.045, 0.05), half3(0.14, 0.135, 0.125), tone * tone);
                float crevice = smoothstep(0.16, 0.0, cellAt.z) * seenStone;
                stones *= 1.0 - 0.75 * crevice;
                stones *= 0.92 + 0.16 * fine;
                stones *= lerp(0.55, 1.15, smoothstep(0.0, 0.45, cellAt.z));
                stoneTilt = float3(stoneOff.x, 0.0, stoneOff.y) * 2.2 * seenStone;
                c = lerp(c, stones, 0.9 * (1.0 - weed * 0.6));
            }
            else if (part == 3)
            {
                half3 block = lerp(half3(0.15, 0.145, 0.14), half3(0.1, 0.1, 0.1), grain);
                block = lerp(block, lichen, smoothstep(0.66, 0.74, lichenAt) * saturate(n.y) * smoothstep(1.0, 3.0, above) * 0.7);
                c = lerp(block * (0.85 + 0.3 * fine), c, max(black, weed) * 0.8);
            }

            float streak = CliffNoise(float2(s * 1.7 + face * 31.0, p.y * 0.08)) * 0.7 + CliffNoise(float2(s * 5.3, p.y * 0.3)) * 0.3;
            float wetHere = saturate(max(wet * (0.5 + streak), roofWet));
            float runs = smoothstep(0.62, 0.85, CliffNoise(float2(s * 4.3 + face * 13.0, p.y * 0.05)) * 0.7 + CliffNoise(float2(s * 11.0, p.y * 0.4)) * 0.3) * upright * saturate(1.0 - open * 1.6) * 0.8;
            wetHere = max(wetHere, runs);
            float byFall = step(0.5, face);
            c *= lerp(1.0, lerp(0.55, 0.42, byFall), wetHere);
            float floorWet = byFall * wet * smoothstep(0.45, 0.8, n.y) * (part == 1 ? 0.0 : 1.0);
            float puddle = 0.0;
            if (floorWet > 0.0)
            {
                float3 grit = Boulders(p / 0.09);
                half3 gravel = lerp(half3(0.025, 0.026, 0.028), half3(0.07, 0.068, 0.065), CliffHash(grit.xy + 3.3)) * (1.0 - 0.35 * smoothstep(0.08, 0.0, grit.z) * Seen(p, 11.0)) * (0.7 + 0.6 * CliffNoise(p.xz * 1.3));
                puddle = smoothstep(0.55, 0.68, CliffNoise(p.xz * 0.7) * 0.7 + CliffNoise(p.xz * 2.3) * 0.3) * floorWet;
                c = lerp(c, gravel * lerp(1.0, 0.6, puddle), floorWet);
                stoneTilt = float3(CliffHash(grit.xy + 1.3) - 0.5, 0.0, CliffHash(grit.xy + 7.7) - 0.5) * 0.5 * floorWet * (1.0 - puddle) * Seen(p, 11.0);
                wetHere = max(wetHere, floorWet);
            }
            float mossy = saturate(green * (0.6 + 0.8 * CliffNoise(p.xz * 0.7 + p.y * 0.4)) - 0.15);
            mossy = lerp(mossy, smoothstep(0.35, 0.6, green * (CliffNoise(p.xz * 0.45 + p.y * 0.3) * 0.6 + CliffNoise(float2(s * 2.1, p.y * 0.9)) * 0.4 + 0.25)), byFall);
            half3 moss = lerp(_Lush.rgb * half3(0.9, 1.0, 0.8), _Grass.rgb, CliffNoise(p.xz * 0.35 + p.y * 0.2));
            moss *= 0.75 + 0.5 * fine;
            if (part == 1)
            {
                half3 turf = lerp(_Grass.rgb, _Lush.rgb, CliffNoise(p.xz * 0.21));
                turf = lerp(turf, _Earth.rgb, smoothstep(0.55, 0.85, CliffNoise(p.xz * 0.6 + 9.0)) * 0.5);
                turf *= 0.8 + 0.4 * fine;
                c = lerp(c, turf, saturate(green * 1.2));
            }
            else
            {
                float ledge = smoothstep(0.2, 0.55, n.y) * smoothstep(3.0, 6.0, above) * smoothstep(0.3, 0.55, CliffNoise(p.xz * 0.5 + p.y * 0.3) * 0.7 + CliffNoise(p.xz * 0.07 + p.y * 0.05) * 0.5 + green);
                ledge *= 1.0 - floorWet;
                c = lerp(c, moss, max(mossy, ledge * 0.9));
                mossy = max(mossy, ledge);
            }

            float splash = (1.0 - smoothstep(band - 0.4, band + 0.4, above)) * smoothstep(-0.8, 0.2, above);
            c = lerp(c, c * 0.35 + half3(0.012, 0.013, 0.012), splash * (part == 1 ? 0.0 : 0.75));
            wetHere = max(wetHere, splash * (part == 1 ? 0.0 : part == 2 ? 0.25 : 0.85));

            float3 bump = float3(Planar(p, w, 3.3) - 0.5, Planar(p + 7.0, w, 3.3) - 0.5, Planar(p + 13.0, w, 3.3) - 0.5) * Seen(p, 3.3);
            bump += float3(Planar(p, w, FineBump) - 0.5, Planar(p + 5.0, w, FineBump) - 0.5, Planar(p + 11.0, w, FineBump) - 0.5) * Seen(p, FineBump) * 1.2;
            float3 turned = n;
            if (facet != 0.0)
            {
                float a = facet + (step(0.5, across) - 0.5) * 0.5 * abs(facet);
                float ca = cos(a), sa = sin(a);
                turned = normalize(float3(n.x * ca - n.z * sa, n.y, n.x * sa + n.z * ca));
            }
            turned = normalize(turned + stoneTilt);
            r.n = normalize(turned + bump * (0.25 + 0.25 * (1.0 - joint)) * (1.0 - mossy * 0.5) * (1.0 - puddle) * (part == 2 ? 0.35 : 1.0));
            r.colour = c;
            r.gloss = saturate(wetHere * 0.9 + (1.0 - smoothstep(0.0, 1.5, above)) * 0.5 + puddle) * (1.0 - mossy * (1.0 - 0.6 * byFall));
            return r;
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
            #pragma multi_compile_fragment _ GREAT_SHADOW
            #pragma target 4.5
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 color : COLOR;
                float2 along : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 paint : TEXCOORD2;
                float2 along : TEXCOORD3;
                float3 near : TEXCOORD4;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                o.positionCS = TransformWorldToHClip(WorldBent(o.positionWS));
                o.paint = input.color;
                o.along = input.along;
                o.near = NearPlace(UNITY_MATRIX_M, input.positionOS.xyz, _CliffCentre.xy);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(input.positionCS);
                #endif
                float3 p = input.positionWS;
                float3 n = normalize(input.normalWS);
                float3 flat = normalize(cross(ddy(input.near), ddx(input.near)));
                flat *= sign(dot(flat, n) + 1e-4);
                float faceted = (1.0 - saturate(abs(n.y) * 2.5)) * step(input.paint.a, 0.25) * FlatFaces;
                n = normalize(lerp(n, flat, faceted));
                Rocked r = RockAt(input.near, n, input.paint, input.along);
                float open = input.paint.r;
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                float sunHere = CloudShadow(p.xz) * GreatShadow(p);
                float hollow = lerp(0.6, 1.0, smoothstep(0.1, 0.7, open));
                float facing = saturate((dot(r.n, light.direction) + Wrap) / (1.0 + Wrap)) * saturate(dot(n, light.direction) * 4.0 + 0.6);
                half3 fromBelow = light.color * (Bounce * saturate(0.3 - r.n.y * 0.7) * saturate(light.direction.y) * sunHere);
                half3 lit = light.color * (facing * light.shadowAttenuation * sunHere * hollow) + SampleSH(r.n) * lerp(ShadeLeast, 1.0, open) + fromBelow;
                float3 view = normalize(_WorldSpaceCameraPos - p);
                half3 glint = light.color * (pow(saturate(dot(r.n, normalize(light.direction + view))), 60.0) * light.shadowAttenuation * sunHere * 0.5) + SampleSH(reflect(-view, r.n)) * (0.04 + 0.4 * pow(1.0 - saturate(dot(r.n, view)), 5.0)) * max(open, 0.5 * r.gloss);
                half3 colour = r.colour * lit + glint * r.gloss;
                bool under = _SeaUnder > 0.5;
                [branch] if (under && _UnderClear.x > 0.0)
                {
                    under = UnderHere(p);
                    [branch] if (under) return half4(UnderSeen(UnderLitThing(r.colour, p, r.n, light.shadowAttenuation * hollow, fwidth(p.x) + fwidth(p.z)), p), 1.0);
                }
                if (under)
                {
                    float3 toward = normalize(p - _WorldSpaceCameraPos);
                    return half4(lerp(UnderWater(toward, _EffectTime), colour, AirSeenAt(p)), 1.0);
                }
                return half4(Aired(DulledFar(colour, p, 0.0), p), 1.0);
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
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            float4 Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL, out float3 positionWS : TEXCOORD0) : SV_POSITION
            {
                positionWS = TransformObjectToWorld(positionOS.xyz);
                float3 normalWS = TransformObjectToWorldNormal(normalOS);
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
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(positionCS);
                #endif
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
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE

            float4 Vert(float4 positionOS : POSITION) : SV_POSITION
            {
                return TransformWorldToHClip(WorldBent(TransformObjectToWorld(positionOS.xyz)));
            }

            half4 Frag(float4 positionCS : SV_POSITION) : SV_Target
            {
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(positionCS);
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
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
            };

            Varyings Vert(float4 positionOS : POSITION, float3 normalOS : NORMAL)
            {
                Varyings o;
                o.positionCS = TransformWorldToHClip(WorldBent(TransformObjectToWorld(positionOS.xyz)));
                o.normalWS = TransformObjectToWorldNormal(normalOS);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                #ifdef LOD_FADE_CROSSFADE
                LODFadeCrossFade(input.positionCS);
                #endif
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }
}
