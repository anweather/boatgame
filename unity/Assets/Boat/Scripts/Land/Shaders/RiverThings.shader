// A river's stones and drift wood (#1756, RiverThings.cs), told apart by a number at each corner: stones rolled smooth, flecked, dark and glossy where
// the water has wet them, pale where they dry, mossed on the top of the great ones in the steps, with lichen where no flood comes; wood grey and split
// along its grain, barked in places, black where it is wet and green above. Lit by the sun with its shadows and by the sky.
Shader "Boat/River Things"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }
        Cull Back

        HLSLINCLUDE
        #define _MAIN_LIGHT_SHADOWS_CASCADE 1
        #define _SHADOWS_SOFT 1
        #define AIR_LOOKS
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #define PEAK_CLOUD
        #include "../../Air/Shaders/Air.hlsl"

        struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float4 tint : TEXCOORD0; float4 more : TEXCOORD1; };
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma multi_compile_local_fragment _ _RIVER_SPRAYED _RIVER_HOLLOWED

            struct Varyings { float4 positionCS : SV_POSITION; float3 normal : NORMAL; float4 tint : TEXCOORD0; float4 more : TEXCOORD1; float3 world : TEXCOORD2; float3 place : TEXCOORD3; };

            float Hash(float3 p) { p = frac(p * float3(0.1031, 0.1030, 0.0973)); p += dot(p, p.yzx + 33.33); return frac((p.x + p.y) * p.z); }

            float Noise(float3 p)
            {
                float3 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float4 low = float4(Hash(i), Hash(i + float3(1, 0, 0)), Hash(i + float3(0, 1, 0)), Hash(i + float3(1, 1, 0)));
                float4 high = float4(Hash(i + float3(0, 0, 1)), Hash(i + float3(1, 0, 1)), Hash(i + float3(0, 1, 1)), Hash(i + float3(1, 1, 1)));
                float4 mid = lerp(low, high, f.z);
                float2 across = lerp(mid.xz, mid.yw, f.x);
                return lerp(across.x, across.y, f.y);
            }

            float Level(float x, float y, float z)
            {
                float i = floor(x), f = x - i;
                return lerp(Hash(float3(i, y, z)), Hash(float3(i + 1.0, y, z)), f * f * (3.0 - 2.0 * f));
            }

            float Flat(float2 p, float z)
            {
                float2 i = floor(p), f = p - i;
                f = f * f * (3.0 - 2.0 * f);
                float2 low = float2(Hash(float3(i, z)), Hash(float3(i + float2(1, 0), z))), high = float2(Hash(float3(i + float2(0, 1), z)), Hash(float3(i + 1.0, z)));
                float2 across = lerp(low, high, f.y);
                return lerp(across.x, across.y, f.x);
            }

            float Seen(float3 p, float share)
            {
                float v = 0.5;
                [branch] if (share > 0.002) v = lerp(0.5, Noise(p), share);
                return v;
            }

            float3 Hash3(float3 p) { p = frac(p * float3(0.1031, 0.1030, 0.0973)); p += dot(p, p.yzx + 33.33); return frac((p.xxy + p.yzz) * p.zyx); }

            float3 Rough3(float3 p)
            {
                float3 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float3 low = lerp(lerp(Hash3(i), Hash3(i + float3(1, 0, 0)), f.x), lerp(Hash3(i + float3(0, 1, 0)), Hash3(i + float3(1, 1, 0)), f.x), f.y);
                float3 high = lerp(lerp(Hash3(i + float3(0, 0, 1)), Hash3(i + float3(1, 0, 1)), f.x), lerp(Hash3(i + float3(0, 1, 1)), Hash3(i + 1.0), f.x), f.y);
                return lerp(low, high, f.z) - 0.5;
            }

            float3 Roughened(float3 n, float3 p, float by)
            {
                [branch] if (by > 0.002) n = normalize(n + Rough3(p) * by);
                return n;
            }

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.world = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(WorldBent(o.world));
                o.normal = v.normalOS;
                o.tint = v.tint;
                o.more = v.more;
                o.place = v.positionOS.xyz;
                return o;
            }

            float2 Cobbles(float2 q, float share)
            {
                float2 base = floor(q - 0.5);
                float on = 0.0, own = 0.0;
                for (int k = 0; k < 4; k++)
                {
                    float2 c = base + float2(k % 2, k / 2);
                    float3 said = Hash3(float3(c, 1.7));
                    float a = said.x, b = said.y;
                    float2 d = q - c - 0.5 - 0.5 * (float2(a, b) - 0.5);
                    float here = said.z < share ? smoothstep(0.5, 0.36, length(d * float2(0.95, 1.4)) / (0.62 + 0.55 * b)) : 0.0;
                    own = here > on ? a : own;
                    on = max(on, here);
                }
                return float2(on, own);
            }

            half3 Bank(float along, float under, float slump, float over, float3 p, float3 n, float middling, float fine, float lip)
            {
                float wavy = under + 0.11 * (Level(along * 0.42, 3.0, 1.0) - 0.5) + 0.05 * (Flat(float2(along * 1.9, under * 2.0), 7.0) - 0.5);
                float broad = Noise(p * 1.9), grit = Seen(p * 31.0, middling), clod = Seen(p * 9.0, middling), crumb = Seen(p * 88.0, fine);
                half3 mould = half3(0.062, 0.045, 0.03), loam = half3(0.125, 0.084, 0.05), sand = half3(0.27, 0.205, 0.125);
                half3 old = half3(0.15, 0.125, 0.095), clay = half3(0.15, 0.135, 0.115);
                half3 c = lerp(mould, loam, smoothstep(0.13, 0.3, wavy + 0.1 * (clod - 0.5)));
                c = lerp(c, old, smoothstep(0.52, 0.58, wavy));
                float laminae = 0.5 + 0.5 * sin(wavy * 74.0 + 5.0 * broad);
                c = lerp(c, sand * (0.82 + 0.3 * laminae * middling) * (0.85 + 0.3 * broad), smoothstep(0.74, 0.79, wavy));
                c = lerp(c, old, smoothstep(1.02, 1.08, wavy));
                c = lerp(c, clay * (0.85 + 0.2 * laminae), smoothstep(1.52, 1.62, wavy));
                float stony = max(smoothstep(0.52, 0.58, wavy) * smoothstep(0.78, 0.73, wavy), smoothstep(1.03, 1.12, wavy) * smoothstep(1.6, 1.5, wavy)), few = 0.12;
                float2 s = Cobbles(float2(along, under) * float2(9.5, 11.0), lerp(few, 0.86, stony));
                float2 t = 0.0;
                [branch] if (middling > 0.002) t = Cobbles(float2(along, under) * float2(24.0, 27.0) + 40.0, lerp(few, 0.7, stony));
                half3 pebble = lerp(half3(0.12, 0.11, 0.095), half3(0.25, 0.215, 0.165), t.y), cobble = lerp(half3(0.105, 0.1, 0.09), half3(0.23, 0.2, 0.155), s.y);
                c *= (0.62 + 0.45 * grit + 0.32 * clod) * (0.8 + 0.4 * crumb);
                c = lerp(c, pebble * (0.75 + 0.4 * grit), t.x * middling);
                c = lerp(c, cobble * (0.75 + 0.4 * grit), s.x * saturate(middling * 2.0));
                float threads = smoothstep(0.6, 0.1, wavy) * middling;
                [branch] if (threads > 0.0) threads *= smoothstep(0.75, 0.9, Flat(float2(along * 34.0 + 3.0 * clod, under * 2.6), 2.0));
                c = lerp(c, half3(0.2, 0.15, 0.1), 0.7 * threads);
                float hem = 0.06 + 0.1 * (Level(along * 13.0, 1.0, 4.0) - 0.3);
                float turf = saturate(lip * smoothstep(0.02, -0.02, under - hem) + smoothstep(0.62, 0.8, n.y + 0.18 * (clod - 0.5)) * smoothstep(0.08, 0.2, over));
                half3 green = lerp(half3(0.05, 0.085, 0.017), half3(0.15, 0.19, 0.045), 0.6 * grit + 0.4 * broad);
                c = lerp(c, green * (0.7 + 0.5 * crumb), turf);
                float damp = smoothstep(0.42, 0.05, over + 0.22 * (broad - 0.5));
                return c * lerp(1.0, 0.5, damp * (1.0 - 0.5 * turf));
            }

            half3 Brook(half3 turf, float over, float sandy, float3 p, float3 n, float middling, float fine)
            {
                float broad = Noise(p * 1.7), grit = Seen(p * 29.0, middling), clod = Seen(p * 8.0, middling), crumb = Seen(p * 80.0, fine);
                half3 earth = lerp(half3(0.05, 0.037, 0.024), half3(0.1, 0.072, 0.045), clod) * (0.7 + 0.5 * grit), rock = half3(0.125, 0.112, 0.09);
                float2 s = Cobbles(p.xz * 6.5, 0.82), t = Cobbles(p.xz * 17.0 + 40.0, 0.75);
                half3 cobble = rock * lerp(0.6, 1.35, s.y), pebble = rock * lerp(0.6, 1.4, t.y);
                float bed = smoothstep(0.07, -0.03, over + 0.1 * (broad - 0.5));
                half3 c = lerp(earth, pebble * (0.7 + 0.5 * grit), t.x * middling * lerp(0.15, 0.85, bed));
                c = lerp(c, cobble * (0.7 + 0.4 * grit), s.x * saturate(middling * 2.0) * bed);
                c = lerp(c, rock * 0.8, bed * (1.0 - saturate(middling * 2.0)) * 0.6);
                float moss = smoothstep(0.38, 0.62, 0.55 * broad + 0.3 * clod + 0.9 * saturate(over * 2.4) - 0.1) * smoothstep(0.015, 0.09, over);
                c = lerp(c, turf * lerp(0.45, 1.15, 0.6 * grit + 0.4 * broad) * (0.75 + 0.5 * crumb), 0.9 * moss);
                c = lerp(c, half3(0.56, 0.42, 0.225) * (0.85 + 0.2 * grit + 0.1 * crumb), sandy);
                float wet = lerp(smoothstep(0.16, 0.0, over + 0.08 * (broad - 0.5)), smoothstep(0.055, 0.0, over + 0.03 * (broad - 0.5)), sandy);
                return c * lerp(1.0, lerp(0.5, 0.62, sandy), wet);
            }

            float Hairline(float x, float wide) { return smoothstep(wide, 0.0, abs(frac(x) - 0.5)); }

            half3 Broken(half3 stone, float tone, float3 p, float3 n, float broad, float grit, float middling, float fine, float far, inout float3 bump)
            {
                float3 lies = float3(0.17, 0.955, -0.11), one = float3(0.62, 0.5, 0.35), two = float3(-0.55, 0.42, 0.6);
                p = float3(0.8 * p.x + 0.6 * p.z, p.y, 0.8 * p.z - 0.6 * p.x);
                float wide = Noise(p * 0.55 + 5.0), patchy = Noise(p * 1.15 + 17.0);
                float rough = Noise(p * float3(4.1, 7.0, 4.1) + 3.0), pit = Seen(p * 61.0, fine), upright = 1.0 - smoothstep(0.6, 0.9, abs(n.y));
                float bed = dot(p, lies) * 1.35 + 0.5 * wide + 0.11 * rough + 3.0 * tone, own = Hash(float3(floor(bed), 3.0, 8.0));
                float thin = bed * 5.3 + 0.7 * patchy, parted = Hairline(bed, 0.045) * smoothstep(0.35, 0.6, patchy);
                float leaved = Hairline(thin, 0.13) * smoothstep(0.42, 0.7, Noise(p * float3(1.3, 3.0, 1.3) + 31.0)) * middling;
                float left = Hairline(dot(p, one) * 0.62 + 0.35 * patchy + 0.5 * own, 0.018) * smoothstep(0.5, 0.62, Noise(p * 0.8 + 41.0));
                float right = Hairline(dot(p, two) * 0.5 + 0.35 * wide, 0.016) * smoothstep(0.5, 0.62, Noise(p * 0.7 + 61.0)), aslant = max(left, right);
                half3 c = stone * (0.9 + 0.75 * tone) * (0.78 + 0.34 * broad + 0.34 * (grit - 0.3)) * (0.88 + 0.26 * own) * lerp(1.0, 0.72 + 0.56 * pit, 0.7);
                c = lerp(c, half3(0.21, 0.135, 0.075) * (0.7 + 0.5 * grit), 0.32 * smoothstep(0.55, 0.8, wide) * smoothstep(0.4, 0.7, broad));
                float runs = Noise(p * float3(1.5, 0.16, 1.5) + 0.6 * rough + 5.0);
                c *= 1.0 - 0.45 * smoothstep(0.52, 0.76, runs) * upright;
                float crust = smoothstep(0.5, 0.72, 0.55 * Noise(p * 1.7 + 23.0) + 0.45 * Seen(p * 8.3 + 2.0, middling)) * (1.0 - 0.6 * smoothstep(0.52, 0.76, runs));
                c = lerp(c, half3(0.245, 0.24, 0.205) * (0.7 + 0.6 * grit), 0.42 * crust);
                bump = float3(0.8 * lies.x - 0.6 * lies.z, lies.y, 0.6 * lies.x + 0.8 * lies.z) * ((frac(bed) - 0.5) * 0.3 * far + (frac(thin) - 0.5) * 0.3 * leaved) * upright;
                return c * (1.0 - upright * far * max(0.62 * parted, 0.4 * leaved)) * (1.0 - 0.68 * aslant * far);
            }

            float3 Bedded(float3 p, float3 n, float tone, float middling, float far)
            {
                float drift = Noise(p * float3(0.55, 0.2, 0.55)), rough = Noise(p * float3(1.9, 0.7, 1.9) + 3.0), broken = Noise(p * float3(1.3, 2.6, 1.3) + 11.0);
                float wavy = p.y * (0.9 + 0.2 * drift) + 0.5 * (drift - 0.5) + 0.2 * (rough - 0.5) + 3.7 * tone;
                float bed = wavy * 1.7 + 0.8 * Level(wavy * 0.9, 4.0, 1.0), thinly = wavy * 7.3 + 1.6 * Level(wavy * 2.3, 9.0, 1.0);
                float layer = Hash(float3(floor(bed), 2.0, 5.0)), upright = 1.0 - smoothstep(0.45, 0.8, abs(n.y));
                float parted = Hairline(bed, 0.05) * smoothstep(0.38, 0.55, broken);
                float leaved = Hairline(thinly, 0.16) * smoothstep(0.5, 0.68, Noise(p * float3(1.7, 5.0, 1.7) + 31.0)) * middling;
                float across = (p.x + p.z * 0.7) * 1.15 + 2.7 * layer + 0.5 * broken;
                float joint = Hairline(across, 0.03) * smoothstep(0.5, 0.62, Noise(p * 0.9 + 21.0));
                return float3(max(max(parted * 0.7, leaved * 0.45), joint * 0.6) * upright * far, layer, rough);
            }

            #ifdef _RIVER_HOLLOWED
            float _RiverClock;
            #include "GreatRock.hlsl"
            #define RIVER_FACETS(kind) ((kind) > GreatRockFrom ? 0.08 + 0.42 * smoothstep(5.0, 14.0, length(off)) : 0.72)
            #else
            #define RIVER_FACETS(kind) 0.72
            #endif

            half4 Frag(Varyings i) : SV_Target
            {
                float3 n = normalize(i.normal), p = i.place, off = i.world - _WorldSpaceCameraPos, view = off / max(length(off), 1e-3);
                float footprint = length(fwidth(p)), fine = saturate(1.4 - footprint * 60.0), middling = saturate(1.4 - footprint * 9.0);
                [branch] if (i.tint.w > 0.1 && i.tint.w < 0.5)
                {
                    float3 flat_ = cross(ddy(p), ddx(p));
                    flat_ *= dot(flat_, view) > 0.0 ? -1.0 : 1.0;
                    n = normalize(lerp(n, flat_ / max(length(flat_), 1e-6), i.tint.w < 0.35 ? RIVER_FACETS(i.tint.w) : 0.0));
                }
                #ifdef _RIVER_HOLLOWED
                [branch] if (i.tint.w > GreatRockFrom && i.tint.w < GreatRockTo)
                {
                    GreatStone stone = GreatRock(i.tint, i.more, p, n, middling, fine);
                    half3 stood = GreatLit(stone, n, view, i.world, GetMainLight(TransformWorldToShadowCoord(i.world)), CloudShadow(i.world.xz));
                    return half4(Aired(stood, i.world), 1.0);
                }
                #endif
                float over = i.more.x, broad = Noise(p * 2.7), grit = Seen(p * 23.0, middling);
                float wet = 1.0 - smoothstep(0.03, 0.12, over + 0.09 * (broad - 0.5) + 0.03 * (grit - 0.5));
                half3 c;
                float gloss = 0.0;
                float3 bump = 0.0;
                if (i.tint.w > 3.5)
                {
                    c = Brook(i.tint.rgb, over, i.more.w, p, n, middling, fine);
                    n = Roughened(n, p * 17.0, 0.5 * middling);
                    gloss = 0.55 * smoothstep(0.1, 0.0, over);
                }
                else if (i.tint.w > 2.5)
                {
                    c = i.tint.rgb * (0.86 + 0.28 * grit);
                    gloss = i.more.y;
                }
                else if (i.tint.w > 1.5)
                {
                    c = Bank(i.tint.x, i.tint.y, i.tint.z, over, p, n, middling, fine, i.more.z);
                    n = Roughened(n, p * 13.0, 0.7 * middling);
                    gloss = 0.35 * smoothstep(0.12, 0.0, over);
                }
                else if (i.tint.w < 0.5)
                {
                    float fleck = Seen(p * 95.0, fine), vein = smoothstep(0.06, 0.0, abs(Noise(p * 1.9 + i.more.w * 40.0) - 0.5)) * step(0.6, i.more.y);
                    float great = saturate((i.more.z - 0.55) * 2.5);
                    c = i.tint.rgb * (0.68 + 0.34 * broad + 0.24 * (grit - 0.5)) * lerp(1.0, 0.72 + 0.56 * fleck, 0.55);
                    c = lerp(c, half3(0.5, 0.48, 0.44), 0.45 * vein * middling);
                    float dry = 1.0 - wet, moss = smoothstep(0.5, 0.78, broad * 0.5 + 0.35 * n.y + 0.25 * grit) * great * smoothstep(0.12, 0.45, over) * smoothstep(0.15, 0.6, n.y);
                    c = lerp(c, lerp(half3(0.05, 0.085, 0.018), half3(0.11, 0.15, 0.03), grit), 0.9 * moss);
                    float lichen = smoothstep(0.66, 0.72, Noise(p * 6.1 + 9.0)) * smoothstep(0.35, 0.8, over) * (1.0 - moss);
                    c = lerp(c, half3(0.42, 0.43, 0.36), 0.5 * lichen * middling);
                    [branch] if (i.tint.w > 0.1 && i.more.z > 1.35)
                    {
                        [branch] if (i.tint.w > 0.35) c = lerp(c, Broken(i.tint.rgb, i.more.y * 2.5, p, n, broad, grit, middling, fine, saturate(1.6 - footprint * 7.0), bump), 1.0 - 0.8 * moss);
                        else
                        {
                            float3 beds = Bedded(p, n, i.more.y, middling, saturate(1.6 - footprint * 5.0));
                            c *= (0.92 + 0.3 * beds.y + 0.4 * (beds.z - 0.5)) * (1.0 - beds.x);
                        }
                    }
                    float spray = i.tint.w > 0.1 ? saturate(i.more.z - 1.4) : 0.0;
                    float cushion = smoothstep(0.62, 0.36, Noise(p * float3(3.3, 1.7, 3.3) + 4.0) * 0.7 + 0.3 * grit - 0.16 * n.y) * smoothstep(0.1, 0.6, spray);
                    [branch] if (i.tint.w > 0.35 && i.tint.w < 0.5)
                    {
                        float3 q = float3(0.8 * p.x + 0.6 * p.z + 0.25 * p.y, p.y + 0.3 * p.x, 0.8 * p.z - 0.6 * p.x);
                        float hung = 0.4 * Noise(q * float3(1.1, 0.45, 1.1) + 4.0) + 0.24 * Noise(q * float3(3.7, 1.7, 3.7) + 9.0) + 0.12 * grit + 0.05;
                        hung += 0.14 * Seen(q * float3(9.1, 5.3, 9.1), middling);
                        cushion = max(smoothstep(0.55, 0.38, hung - 0.12 * n.y + 0.1 * (1.0 - spray)) * smoothstep(0.05, 0.7, spray), smoothstep(0.75, 0.95, n.y) * smoothstep(0.62, 0.42, hung));
                    }
                    c = lerp(c, lerp(half3(0.03, 0.062, 0.012), half3(0.1, 0.17, 0.028), grit * grit + 0.3 * broad), 0.92 * cushion);
                    wet = max(wet, saturate(spray * 1.7 - 0.55 + 0.4 * (broad - 0.5)) * (1.0 - 0.75 * cushion));
                    c *= lerp(1.0, lerp(half3(0.42, 0.42, 0.40), half3(0.46, 0.45, 0.33), smoothstep(0.0, -0.3, over)), wet);
                    n = Roughened(n, p * 23.0, 0.3 * middling * dry);
                    [branch] if (i.tint.w > 0.35 && i.tint.w < 0.5) n = Roughened(normalize(n + bump), p * 6.5, 0.6 * saturate(1.6 - footprint * 7.0));
                    gloss = (i.tint.w > 0.35 ? 0.2 : 0.5) * wet * smoothstep(-0.02, 0.01, over);
                    #if defined(_RIVER_SPRAYED) || defined(_RIVER_HOLLOWED)
                    float soak = smoothstep(0.1, 0.6, saturate(-i.more.w) + 0.35 * (broad - 0.5) + 0.2 * (grit - 0.5)) * step(0.1, i.tint.w);
                    c *= lerp(1.0, 0.42, soak * (1.0 - 0.8 * wet));
                    gloss = max(gloss, 0.7 * soak);
                    #endif
                }
                else
                {
                    float3 g = float3(i.tint.x * 26.0, i.tint.y * 1.9, i.tint.z * 31.0);
                    float grain = lerp(0.5, Noise(g) * 0.6 + Noise(g * float3(2.3, 2.9, 1.0) + 7.0) * 0.4, middling);
                    float split = smoothstep(0.66, 0.8, Noise(float3(i.tint.x * 13.0, i.tint.y * 0.8, i.tint.z * 17.0)));
                    float barked = smoothstep(0.5, 0.58, Noise(float3(i.tint.x * 2.2, i.tint.y * 0.55, i.tint.z * 9.0) + 3.0)) * step(0.09, i.more.w);
                    half3 bare = lerp(half3(0.25, 0.225, 0.19), half3(0.36, 0.335, 0.29), i.tint.z) * (0.6 + 0.75 * grain) * (1.0 - 0.6 * split * middling);
                    half3 bark = half3(0.105, 0.08, 0.055) * (0.5 + 1.0 * Noise(float3(i.tint.x * 15.0, i.tint.y * 4.0, 1.0)));
                    c = lerp(bare, bark, barked);
                    if (i.more.z > 1.5) c = half3(0.36, 0.27, 0.17) * (0.7 + 0.4 * grit);
                    float moss = smoothstep(0.52, 0.72, broad * 0.6 + 0.3 * n.y + 0.2 * grit) * smoothstep(0.2, 0.7, n.y) * smoothstep(0.05, 0.3, over) * step(0.14, i.more.w);
                    c = lerp(c, lerp(half3(0.045, 0.08, 0.018), half3(0.1, 0.14, 0.03), grit), 0.85 * moss);
                    c *= lerp(1.0, 0.4, wet);
                    gloss = 0.25 * wet * smoothstep(-0.02, 0.01, over);
                }
                Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
                float sun = saturate(dot(n, light.direction)) * light.shadowAttenuation * CloudShadow(i.world.xz);
                float open = saturate(0.62 + 0.38 * n.y);
                half3 lit = c * (light.color * sun + SampleSH(n) * open);
                #ifdef _RIVER_HOLLOWED
                lit += c * FireLightOn(i.world, n, 0.25, _RiverClock);
                #endif
                float3 half_ = normalize(light.direction - view);
                lit += gloss * (light.color * (pow(saturate(dot(n, half_)), 60.0) * light.shadowAttenuation * 0.9) + SampleSH(reflect(view, n)) *
                    (0.04 + 0.5 * pow(1.0 - saturate(dot(-view, n)), 5.0)));
                return half4(Aired(lit, i.world), 1.0);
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

            float4 Vert(Attributes v) : SV_POSITION
            {
                float3 p = TransformObjectToWorld(v.positionOS.xyz), n = v.normalOS;
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 toLight = normalize(_LightPosition - p);
                #else
                float3 toLight = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, toLight)));
            }

            half4 Frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
