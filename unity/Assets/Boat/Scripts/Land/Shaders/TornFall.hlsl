// A river's fall torn (-torn-falls, 597, 612; its shape is LandPlan/Rivers/TornFall's, one sheet that knows how much water hangs at each place), for RiverWater.shader with _RIVER_TORN: glass bent over the lip, then ropes with gaps where the rock shows, their threads moving with the drops themselves, so the pattern stretches as they quicken, and swaying as they fall; white and scattered below a ledge; loose drops in the gaps and past the sides; lit by the sky and the sun, lit through with the sun behind it; and soft puffs of mist turned to the eye where it strikes. How much of a dot is covered is asked first, and a gap asks for no light. What is too small for a dot is not worked out, so from afar only the ropes of the shape itself are left.
#ifndef BOAT_TORN_FALL
#define BOAT_TORN_FALL

static const float TornWhole = 24.0, TornPlain = 37.0, TornLeast = 0.012;

float TornNoise(float2 p)
{
    float2 i = floor(p), f = p - i;
    f = f * f * (3.0 - 2.0 * f);
    float2 x = float2(i.x, i.x + 1.0) * 0.7548777, y = float2(i.y, i.y + 1.0) * 0.5698403;
    float4 h = frac(x.xyxy + y.xxyy);
    h *= h + 33.33;
    h = frac(h * (h + h));
    float2 across = lerp(h.xz, h.yw, f.x);
    return lerp(across.x, across.y, f.y);
}

float TornNear(float3 p) { return smoothstep(TornPlain, TornWhole, distance(p, _WorldSpaceCameraPos)); }

float3 TornPuff(float3 centre, float4 run, float4 way, out float age)
{
    age = frac(_RiverClock * (0.2 + 0.08 * run.z) + run.z * 7.3);
    float size = way.w * (0.65 + 0.85 * age) * TornNear(centre);
    centre += float3(way.x, 0.0, way.y) * (0.7 * age) + float3(0.0, way.w * (0.25 + 0.7 * age), 0.0);
    return centre + UNITY_MATRIX_V[0].xyz * (run.x * size * 1.3) + UNITY_MATRIX_V[1].xyz * (run.y * size);
}

half4 TornMist(Varyings i, half3 sky, half3 sunlight)
{
    float2 q = i.run.xy;
    float age = i.more.w, round_ = saturate(1.0 - dot(q, q));
    [branch] if (round_ <= 0.0) return 0.0;
    float clump = TornNoise(q * 1.7 + i.run.z * 53.0 + float2(0.0, -_RiverClock * 0.4));
    float a = round_ * round_ * (0.35 + 0.9 * clump) * saturate(4.0 * age * (1.0 - age)) * lerp(0.24, 0.52, i.froth.x);
    return half4((1.35 * sky + sunlight * 0.22) * a, a);
}

half4 TornWater(Varyings i)
{
    half3 sky = i.sky.rgb;
    Light light = GetMainLight();
    [branch] if (i.run.w > 1.0) return TornMist(i, sky, light.color);
    float hangs = i.run.x, x = i.more.x, down = i.more.y, edge = i.more.z, struck = i.more.w, power = i.froth.x, let = _RiverClock - i.run.y;
    float broad = fwidth(x), late = fwidth(i.run.y);
    float fine = saturate(1.3 - max(broad * 12.0, late * 8.0)) * i.sky.w, finest = saturate(1.3 - max(broad * 32.0, late * 19.0)) * i.sky.w;
    [branch] if (edge < -0.06 - 0.24 * fine) return 0.0;
    float fallen = smoothstep(0.05, lerp(0.7, 1.4, power), down), low = saturate(down * 0.22);
    float sways = TornNoise(float2(x * 1.9, let * 2.4)) - 0.5;
    x += sways * (0.12 + 0.3 * low);
    float threads = 0.0, beads = 0.0, drops = 0.0;
    [branch] if (fine > 0.0) threads = (TornNoise(float2(x * 8.3, let * 4.2)) - 0.5) * fine;
    [branch] if (fine > 0.0) beads = (TornNoise(float2(x * 25.0 + threads * 2.5, let * 9.0)) - 0.5) * fine;
    [branch] if (finest > 0.0) drops = (TornNoise(float2(x * 63.0 + beads * 2.0, let * 21.0)) - 0.5) * finest;
    float lands = smoothstep(0.55, 0.0, i.run.z + 0.5 * threads);
    float field = hangs * 0.86 + 0.28 * lands + fallen * (sways * 0.45 + threads * 0.75 + beads * (0.55 + 0.35 * low) + drops * 0.6) - 0.12 * struck;
    float gap = lerp(-0.6, lerp(0.5, 0.42, power), fallen), body = smoothstep(gap, gap + lerp(0.6, 0.42, fallen), field);
    float torn = edge + 0.18 * lands + fallen * (threads * 0.35 + beads * 0.3), sides = smoothstep(-0.06, 0.16, torn);
    float loose = smoothstep(0.2, 0.32, drops + 0.3 * threads) * smoothstep(0.1, 0.7, down) * (1.0 - body * sides) * smoothstep(-0.3, -0.05, edge) * 0.8;
    float white = saturate(fallen * (0.12 + 1.05 * smoothstep(gap + 0.04, gap + 0.5, field)) + 0.4 * struck * body + 0.3 * lands * body);
    float veil = lerp(0.36, 0.08 + 0.12 * low + 0.22 * struck, fallen), over = saturate(i.run.y * 3.0 + 1.1) * smoothstep(-0.06, 0.34, i.run.z + 0.7 * threads + 0.5 * beads - 0.05);
    float a = saturate(sides * max(veil, body * lerp(0.42, 0.94, white)) + loose) * over;
    [branch] if (a < TornLeast) return 0.0;
    float3 sun = normalize(_SunDirection.xyz), view = normalize(i.world - _WorldSpaceCameraPos);
    half3 sunlight = light.color * GetMainLight(TransformWorldToShadowCoord(i.world)).shadowAttenuation;
    float3 n = normalize(float3(i.place.z, 0.9 * (1.0 - fallen) + 0.15, i.place.w) + float3(i.place.w, 0.0, -i.place.z) * (threads * 1.4 - i.froth.y * 0.8));
    float faces = dot(n, view);
    n = faces > 0.0 ? -n : n;
    float through = pow(saturate(dot(view, sun)), 5.0);
    half3 c = half3(0.86, 0.9, 0.91) * (sky * (0.68 + 0.7 * threads + 0.6 * beads + 0.5 * drops + 0.12 * hangs) + sunlight * (0.24 + 0.4 * saturate(dot(n, sun)) + 0.35 * threads + 0.45 * beads + 0.4 * drops));
    [branch] if (white < 0.97)
    {
        float3 thrown = reflect(view, n);
        float bright = 1.0 - abs(faces), fresnel = 0.04 + 0.7 * bright * bright * bright * bright;
        half3 glass = half3(0.05, 0.09, 0.08) * (sky + sunlight * 0.5) + SampleSH(thrown) * fresnel + sunlight * (pow(saturate(dot(thrown, sun)), 60.0) * 0.6);
        c = lerp(glass, c, saturate(white + loose));
    }
    c += sunlight * (through * (0.9 - 0.45 * body));
    return half4(c * a, a);
}

#endif
