// A river's fall torn (-cliff-feet, 597; its shapes are LandPlan/Rivers/TornFall's), for RiverWater.shader with _RIVER_TORN: glass bent over the lip,
// then threads that open gaps where the rock shows, each thread moving with the drops themselves, so the pattern stretches as they quicken; white and
// scattered below a ledge; drops loose in the gaps low down; lit by the sky and the sun, lit through with the sun behind it; and soft puffs of mist
// turned to the eye, rising from where it strikes. A great fall keeps its body longer than a thin one.
#ifndef BOAT_TORN_FALL
#define BOAT_TORN_FALL

float3 TornPuff(float3 centre, float4 run, float4 way, out float age)
{
    age = frac(_RiverClock * (0.24 + 0.1 * run.z) + run.z * 7.3);
    float size = way.w * (0.55 + 0.95 * age);
    centre += float3(way.x, 0.0, way.y) * (0.9 * age) + float3(0.0, way.w * (0.3 + 1.1 * age), 0.0);
    return centre + (UNITY_MATRIX_V[0].xyz * run.x + UNITY_MATRIX_V[1].xyz * run.y) * size;
}

half4 TornMist(Varyings i, half3 sky, half3 sunlight, float through)
{
    float2 q = i.run.xy;
    float age = i.more.w, round_ = saturate(1.0 - dot(q, q));
    float clump = Noise(q * 1.4 + i.run.z * 53.0 + float2(0.0, -_RiverClock * 0.5)) * 0.6 + Noise(q * 3.7 + i.run.z * 91.0) * 0.4;
    float a = round_ * round_ * saturate(0.1 + 1.2 * clump) * sin(age * 3.14159) * 0.22 * i.froth.x;
    return half4((1.05 * sky + sunlight * (0.4 + 0.8 * through)) * a, a);
}

half4 TornWater(Varyings i, float3 view, float3 sun, half3 sky, half3 sunlight)
{
    float through = pow(saturate(dot(view, sun)), 5.0);
    [branch] if (i.run.w > 1.5) return TornMist(i, sky, sunlight, through);
    float x = i.more.x, down = i.more.y, edge = i.more.z, struck = i.more.w, power = i.froth.x, rope = i.run.w, let = _RiverClock - i.run.y, own = i.run.z * 19.0;
    float broad = fwidth(x), late = fwidth(i.run.y);
    float seen = saturate(1.3 - max(broad * 4.5, late * 4.0)), fine = saturate(1.3 - max(broad * 13.0, late * 11.0)), finest = saturate(1.3 - max(broad * 30.0, late * 38.0));
    bool strand = rope > 0.5;
    [branch] if (strand) x += 0.14 * down * (Noise(float2(x * 1.9 + own, let * 1.6)) - 0.5);
    float ropes = Noise(float2(x * 2.1 + own, let * 0.8)) * 0.36 + lerp(0.5, Noise(float2(x * 6.3 + own, let * 2.3 + 7.0)), seen) * 0.34;
    float threads = 0.5;
    [branch] if (!strand && fine > 0.01) threads = lerp(0.5, Noise(float2(x * 17.0, let * 6.1)), fine);
    ropes += 0.2 * threads;
    float drops = 0.5;
    [branch] if (finest > 0.01) drops = lerp(0.5, Noise(float2(x * 41.0, let * 34.0 + own)), finest);
    float beads = lerp(0.5, Noise(float2(x * 23.0 + own, let * 15.0)), fine);
    ropes += 0.1 * drops;
    float fallen = smoothstep(0.06, lerp(0.8, 1.7, power), down), low = saturate(down / 5.0);
    float gap = lerp(-0.3, lerp(0.5, 0.4, power) + 0.07 * low, fallen) + 0.05 * struck - 0.1 * rope + fallen * (0.3 + 0.5 * low) * (0.5 - 0.6 * beads - 0.4 * drops) + 0.04 * low;
    float body = smoothstep(gap, gap + lerp(0.62, 0.2, fallen), ropes + 0.1 * fallen * (drops - 0.5));
    float sides = smoothstep(0.0, lerp(0.16, 0.5, max(rope, 0.6 * fallen)), edge + (ropes - 0.5) * 0.9 * fallen);
    float loose = smoothstep(0.7, 0.86, drops) * low * (1.0 - body) * finest;
    float white = saturate(fallen * (0.1 + 1.1 * smoothstep(gap + 0.02, gap + 0.32, ropes)) + 0.5 * struck * body);
    float veil = lerp(0.36, 0.1 + 0.16 * low + 0.25 * struck, fallen);
    float a = sides * saturate(max(veil, body * lerp(0.4, 0.93, white)) + 0.7 * loose);
    float3 n = normalize(float3(i.place.z, 0.9 * (1.0 - fallen) + 0.15, i.place.w) + float3(-i.place.w, 0.0, i.place.z) * ((ropes - 0.5) * 2.2));
    if (dot(n, view) > 0.0) n = -n;
    float fresnel = 0.04 + 0.7 * pow(1.0 - saturate(dot(-view, n)), 4.0);
    half3 glass = half3(0.05, 0.09, 0.08) * (sky + sunlight * 0.5) + SampleSH(reflect(view, n)) * fresnel + sunlight * (pow(saturate(dot(reflect(view, n), sun)), 60.0) * 1.4);
    half3 foam = half3(0.86, 0.9, 0.91) * (sky * (0.62 + 0.34 * ropes) + sunlight * (0.24 + 0.42 * saturate(dot(n, sun)) + 0.2 * drops));
    half3 c = lerp(glass, foam, saturate(white + loose)) + sunlight * (through * (0.9 - 0.45 * body));
    return half4(c * a, a);
}

#endif
