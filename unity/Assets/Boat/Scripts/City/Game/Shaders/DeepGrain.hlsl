// The fine shapes on what the city under the sea is made of (brief 361): a soft noise and small round cups like coral's, each with its slope worked out beside it, so that a bump asks for
// no second look and fades as a dot of the screen grows over it.
#ifndef BOAT_DEEP_GRAIN
#define BOAT_DEEP_GRAIN

float3 DeepRolled(float3 p)
{
    float3 q = frac(p * float3(0.1031, 0.1030, 0.0973));
    q += dot(q, q.yxz + 33.33);
    return frac((q.xxy + q.yxx) * q.zyx);
}

float DeepRolledOne(float3 p)
{
    p = frac(p * 0.1031);
    p += dot(p, p.zyx + 31.32);
    return frac((p.x + p.y) * p.z);
}

float4 DeepNoise(float3 p)
{
    float3 i = floor(p), f = frac(p), u = f * f * (3.0 - 2.0 * f), du = 6.0 * f * (1.0 - f);
    float a = DeepRolledOne(i), b = DeepRolledOne(i + float3(1, 0, 0)), c = DeepRolledOne(i + float3(0, 1, 0)), d = DeepRolledOne(i + float3(1, 1, 0));
    float e = DeepRolledOne(i + float3(0, 0, 1)), g = DeepRolledOne(i + float3(1, 0, 1)), h = DeepRolledOne(i + float3(0, 1, 1)), k = DeepRolledOne(i + float3(1, 1, 1));
    float k1 = b - a, k2 = c - a, k3 = e - a, k4 = a - b - c + d, k5 = a - c - e + h, k6 = a - b - e + g, k7 = -a + b + c - d + e - g - h + k;
    float v = a + k1 * u.x + k2 * u.y + k3 * u.z + k4 * u.x * u.y + k5 * u.y * u.z + k6 * u.z * u.x + k7 * u.x * u.y * u.z;
    float3 s = du * float3(k1 + k4 * u.y + k6 * u.z + k7 * u.y * u.z, k2 + k5 * u.z + k4 * u.x + k7 * u.z * u.x, k3 + k6 * u.x + k5 * u.y + k7 * u.x * u.y);
    return float4(s, v);
}

float4 DeepCups(float3 p)
{
    float3 corner = floor(p - 0.5);
    float least = 9.0;
    float3 toward = float3(0.0, 1.0, 0.0);
    [unroll] for (int k = 0; k < 8; k++)
    {
        float3 at = corner + float3(k & 1, (k >> 1) & 1, (k >> 2) & 1), off = p - (at + 0.15 + 0.7 * DeepRolled(at));
        float d = dot(off, off);
        if (d < least)
        {
            least = d;
            toward = off;
        }
    }
    float far = sqrt(least), high = saturate(1.0 - far * 1.25);
    return float4(high > 0.0 ? -1.25 * toward / max(far, 1e-3) : 0.0, high);
}

float DeepFades(float footprint, float scale)
{
    return saturate(1.7 - footprint * scale * 2.2);
}

float3 DeepLeant(float3 n, float3 slope)
{
    return normalize(n - slope + n * dot(slope, n));
}

#endif
