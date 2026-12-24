// Dry sand running over the beach in a wind (RunningSand.cs, #1731), compiled in only where SAND_RUNS is: snakes of blown sand about 0.2 m wide and a metre
// apart, worked out from the place, the wind there with the game's own gusts (at the ground's corners, as the grass takes it) and how far the wind has carried
// each layer (_SandCarried, wrapped); nothing is kept. A snake is where a long noise crosses its middle, its width measured in metres by the noise's own slope;
// it ends where that line would turn across the wind. The slow layer bends what the quick one carries, so that a snake writhes and is no painted cloth pulled by.
// More of them, wider, with each gust; in a hard wind a second set runs between them within a low sheet. They are seen a hand above the ground they cross,
// thicker the flatter one looks through them, bright against a low sun, and throw their shade beside them.
#ifndef BOAT_RUNNING_SAND
#define BOAT_RUNNING_SAND

static const float SandFrom = 7.0, SandWhole = 15.0, SandHardFrom = 12.0, SandHardest = 22.0, SandReach = 70.0, SandFades = 45.0, SandWraps = 512.0;
static const float SandHigh = 0.05, SandCastLeast = 1.1, SandShadeTo = 30.0, SandApart = 1.1, SandBetween = 0.74;

float4 _SandCarried;
float4 _SandShelterRect;
TEXTURE2D(_SandShelter);

struct SandBlown
{
    float cover;
    float shade;
    float under;
};

float SandHash(float2 cell, float cells)
{
    return Hash(float2(cell.x - cells * floor(cell.x / cells), cell.y));
}

float3 SandRise(float along, float size, float across)
{
    float cells = SandWraps / size;
    float2 p = float2(along / size, across), i = floor(p), f = p - i, u = f * f * (3.0 - 2.0 * f), du = 6.0 * f * (1.0 - f);
    float a = SandHash(i, cells), b = SandHash(i + float2(1, 0), cells), c = SandHash(i + float2(0, 1), cells), d = SandHash(i + float2(1, 1), cells);
    float k = a - b - c + d;
    return float3(a + (b - a) * u.x + (c - a) * u.y + k * u.x * u.y, du * (float2(b - a, c - a) + k * u.yx) * float2(1.0 / size, 1.0));
}

float SandNoise(float along, float size, float across)
{
    return SandRise(along, size, across).x;
}

float SandLine(float along, float size, float across, float apart, float salt, float halfWide, float pixel)
{
    float3 n = SandRise(along, size, across / apart + salt);
    float2 slope = abs(n.yz) / float2(1.0, apart);
    float wide = sqrt(halfWide * halfWide + pixel * pixel), away = abs(n.x - 0.5) / max(slope.y, 0.32 / apart) / wide;
    float runs = smoothstep(0.55, 0.1, slope.x / max(slope.y, 0.22));
    return runs * (exp(-1.6 * away * away) + 0.28 * exp(-0.5 * away)) * halfWide / wide;
}

float SandShareAt(float wind)
{
    return saturate((wind - SandFrom) / (SandWhole - SandFrom));
}

SandBlown SandBlownAt(float2 q, float wind, float2 way, float3 n, float3 view, float3 toSun, float away, float pixel)
{
    SandBlown s = (SandBlown)0;
    float near = 1.0 - smoothstep(SandFades, SandReach, away), rises = dot(-n.xz / max(n.y, 0.3), way);
    float share = SandShareAt(wind * (1.0 + 0.5 * clamp(rises, -0.4, 0.25)));
    [branch] if (share <= 0.0 || near <= 0.0) return s;
    float2 side = float2(-way.y, way.x), seen = q + view.xz / max(view.y, 0.12) * SandHigh, at = float2(dot(seen, way), dot(seen, side));
    float slow = at.x - _SandCarried.x, quick = at.x - _SandCarried.y, fast = at.x - _SandCarried.z;
    float bent = at.y + 1.15 * (SandNoise(slow, 8.0, at.y * 0.19 + 3.0) - 0.5) + 0.24 * (SandNoise(slow, 2.0, at.y * 0.7 + 17.0) - 0.5);
    float many = 0.5 * SandNoise(quick, 16.0, at.y * 0.22 + 41.0) + 0.5 * SandNoise(quick, 4.0, bent * 0.8 + 29.0);
    float here = saturate((many - lerp(0.62, 0.0, share)) / 0.34), half_ = (0.08 + 0.07 * share) * (0.5 + 1.1 * here), between = smoothstep(0.15, 0.7, share);
    float snakes = SandLine(quick, 8.0, bent, SandApart, 7.0, half_, pixel);
    [branch] if (between > 0.0) snakes += between * 0.8 * SandLine(quick, 4.0, bent, SandBetween, 71.0, half_ * 0.85, pixel);
    float grain = SandNoise(fast, 0.5, bent * 23.0) * 0.5 + SandNoise(fast, 0.0625, bent * 97.0) * 0.5;
    float streaked = lerp(1.0, 0.25 + 1.5 * grain, saturate(1.3 - 60.0 * pixel)), through = min(1.0 / max(dot(n, view), 0.06), 9.0);
    float hard = saturate((wind - SandHardFrom) / (SandHardest - SandHardFrom));
    float sheet = hard * (0.3 + 0.7 * SandNoise(fast, 4.0, at.y * 0.5 + 53.0)) * (0.35 + 0.14 * through);
    s.cover = near * (1.0 - exp(-streaked * (here * snakes * (1.0 + 0.3 * through) + sheet)));
    s.under = near * share;
    [branch] if (away < SandShadeTo)
    {
        float along = length(toSun.xz), cast = max(along / max(toSun.y, 0.09), SandCastLeast) * SandHigh / max(along, 1e-3);
        float2 off = float2(dot(toSun.xz, way), dot(toSun.xz, side)) * cast;
        s.shade = near * here * SandLine(quick + off.x, 8.0, bent + off.y, SandApart, 7.0, half_ * 1.15, pixel) * smoothstep(SandShadeTo, 0.6 * SandShadeTo, away);
    }
    return s;
}

half3 SandPale(half3 sand)
{
    return sand * 0.85 + dot(sand, half3(0.3, 0.59, 0.11)) * half3(0.42, 0.42, 0.42);
}

float SandGlows(float3 view, float3 toSun)
{
    float against = saturate(-dot(view, toSun));
    return max(0.6 + 1.1 * against * against * against * against - saturate(toSun.y), 0.06);
}

float2 SandShelterAt(float2 world)
{
    [branch] if (_SandShelterRect.z <= 0.0) return 0.0;
    float2 uv = (world - _SandShelterRect.xy) * _SandShelterRect.z;
    [branch] if (any(uv <= 0.0) || any(uv >= 1.0)) return 0.0;
    return SAMPLE_TEXTURE2D_LOD(_SandShelter, sampler_LinearClamp, uv, 0).rg;
}

#endif
