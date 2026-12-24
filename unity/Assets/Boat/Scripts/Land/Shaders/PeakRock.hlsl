// The beds and joints of the rock the city above the clouds hangs on (_ROCK_PEAK of BrokenCliff.shader, over the worn gorge's painting): three
// sizes of flat beds, each broken in blocks of its own tone, dark in the shadow under it and here and there at an upright joint, leaning a little
// each its own way so the sun tells them apart. Where one walks (PeakFloor) the bed lies bare: slabs of one stone, each a little its own tone,
// broken off straight, dust in the joints, and worn too smooth for the lumps of a wall. The walking page's painting (page/gorge.js, Beds), whose rock it is. A bed too fine for the eye
// is left out before it is asked for.
#ifndef BOAT_PEAK_ROCK
#define BOAT_PEAK_ROCK

float BedHash(float2 p)
{
    float3 q = frac(p.xyx * float3(0.1031, 0.103, 0.0973));
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

float BedNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(BedHash(i), BedHash(i + float2(1, 0)), f.x), lerp(BedHash(i + float2(0, 1)), BedHash(i + float2(1, 1)), f.x), f.y);
}

float LaidIn(float3 p, float across, float each, float wide, float salt, float seen, inout float3 n)
{
    [branch] if (seen <= 0.0) return 1.0;
    float bent = 1.3 * each * (BedNoise(float2(across / (each * 6.0) + salt, p.y / (each * 5.0))) - 0.5) + 0.25 * each * BedNoise(float2(across / (each * 0.9), salt));
    float q = (p.y + 0.09 * p.x + bent) / each, whole = floor(q), cut = 0.3 + 0.4 * BedHash(float2(whole, salt + 1.0)), upper = step(cut, q - whole);
    float bed = whole * 2.0 + upper, f = upper > 0.5 ? (q - whole - cut) / (1.0 - cut) : (q - whole) / cut, own = BedHash(float2(bed, salt));
    float runs = smoothstep(0.32, 0.62, BedNoise(float2(across / (each * 3.4) + bed * 7.7, bed + salt)) * 0.75 + 0.3 * own);
    float c = across / (wide * (0.5 + 1.3 * own)) + own * 9.0 + 0.16 * BedNoise(float2(p.y / (each * 0.3), bed)), block = floor(c), g = c - block;
    float tone = BedHash(float2(block + bed * 17.0, salt + 3.0)), ragged = BedNoise(float2(across / (each * 0.3), p.y / (each * 0.3) + salt));
    float under = saturate(1.0 - f / max(0.2 * ragged, 1e-3)) * runs;
    float beside = saturate(1.0 - min(g, 1.0 - g) / max(0.05 * ragged, 1e-3)) * smoothstep(0.55, 0.8, tone) * smoothstep(0.35, 0.6, ragged);
    n = normalize(n + float3(0.0, seen * runs * (0.8 * smoothstep(0.75, 1.0, f) - 0.6 * smoothstep(0.26, 0.0, f)), 0.0) + float3(-n.z, 0.0, n.x) * ((tone - 0.5) * 0.36 * seen));
    return lerp(1.0, (0.86 + 0.26 * lerp(own, tone, 0.4)) * (1.0 - 0.42 * under) * (1.0 - 0.3 * beside), seen);
}

float PeakBeds(float3 p, float far, float kind, inout float3 n)
{
    float3 w = n;
    float steep = 1.0 - smoothstep(0.5, 0.85, abs(w.y));
    [branch] if (steep <= 0.0 || kind > 0.1) return 1.0;
    float across = abs(w.z) > abs(w.x) ? p.x : p.z;
    float much = LaidIn(p, across, 5.3, 9.0, 1.0, steep * smoothstep(1600.0, 500.0, far), n);
    much *= LaidIn(p, across, 1.55, 3.1, 5.0, steep * smoothstep(420.0, 90.0, far), n);
    return much * LaidIn(p, across, 0.42, 1.1, 9.0, steep * 0.6 * smoothstep(70.0, 16.0, far), n);
}

#endif
