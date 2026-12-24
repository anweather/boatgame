// The mountain's own clouds (brief 312), put into a copy of the sky's shaders by patched.mjs and never into the game's: the belt that hangs on its slopes, the banner from its top toward the lee, and the lid that presses the fair heaps of its waters down under the town. _PeakAt: its middle east and north, 1 when it stands, how thick the belt is; _PeakWind: the way the wind blows, how much banner, how much lid.
#ifndef BOAT_PEAK
#define BOAT_PEAK

float4 _PeakAt, _PeakWind;

static const float PeakSummit = 2590.0, PeakShore = 2520.0, PeakBeltFoot = 1500.0, PeakBeltTop = 2090.0, PeakWaters = 5200.0, PeakBulk = 330.0;
static const float PeakLidHigh = 0.056, PeakLidWhole = 22000.0, PeakLidGone = 55000.0;
static const float PeakBannerFoot = 2430.0, PeakBannerLong = 3000.0;

bool PeakNear(float2 xz)
{
    float2 off = xz - _PeakAt.xy;
    return _PeakAt.z > 0.0 && dot(off, off) < PeakWaters * PeakWaters;
}

float PeakTops(float2 xz)
{
    return PeakNear(xz) ? 3200.0 : 0.0;
}

float PeakLidded(float2 xz, float top)
{
    if (_PeakAt.z <= 0.0 || _PeakWind.w <= 0.0) return top;
    float held = PeakLidHigh * (1.0 - exp(-top / PeakLidHigh));
    return lerp(top, held, _PeakWind.w * (1.0 - smoothstep(PeakLidWhole, PeakLidGone, distance(xz, _PeakAt.xy))));
}

float PeakRound(float y)
{
    return PeakShore * (1.0 - pow(saturate(y / PeakSummit), 0.71));
}

float PeakNoise(float3 q, float across)
{
    return sqrt(SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / across, 0).r);
}

float PeakCloud(float3 p)
{
    if (!PeakNear(p.xz) || p.y > 3200.0) return 0.0;
    float2 off = p.xz - _PeakAt.xy, wind = _PeakWind.xy;
    float r = length(off), lee = dot(off / max(r, 1.0), wind);
    float3 drift = float3(_CloudWind.x, 0.0, _CloudWind.z);
    float belt = 0.0;
    [branch] if (_PeakAt.w > 0.0 && p.y < PeakBeltTop + 430.0)
    {
        float big = PeakNoise(p + drift * 0.4, 2600.0), mid = PeakNoise(p + drift + 311.0, 900.0), fine = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, (p + drift) / 420.0, 0).r;
        float wide = lerp(900.0, 1700.0, saturate(0.5 - 0.5 * lee)) * (0.4 + 1.2 * big);
        float out_ = (r - PeakRound(p.y) - PeakBulk) / wide;
        float roof = min(PeakBeltTop + 260.0 * (big - 0.42) + 190.0 * (mid - 0.42), 2150.0) - 230.0 * saturate(out_) * saturate(out_);
        float up = saturate((roof - p.y) / 130.0) * saturate((p.y - PeakBeltFoot + 40.0) / 90.0);
        belt = saturate((1.0 - out_) * 1.7) * up;
        belt = saturate(belt * (1.9 + 0.5 * saturate(1.0 - out_)) - (1.0 - mid) * 0.8 - (1.0 - fine) * 0.4) * _PeakAt.w;
    }
    float banner = 0.0;
    [branch] if (_PeakWind.z > 0.0 && p.y > 2150.0)
    {
        float along = dot(off, wind) - 40.0, across = off.x * wind.y - off.y * wind.x, run = saturate(along / PeakBannerLong);
        float wide = 55.0 + 0.16 * max(along, 0.0), lift = PeakBannerFoot + 70.0 + 0.05 * along + 60.0 * sin(along / 640.0);
        float2 round = float2(across / wide, (p.y - lift) / (wide * 0.62));
        float streak = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, float3(along / 1500.0 - _CloudWind.x / 900.0, across / 330.0, p.y / 260.0), 0).r, torn = PeakNoise(p + drift, 700.0);
        banner = saturate(1.1 - dot(round, round) - 0.8 * (1.0 - streak) - (0.25 + run) * (1.0 - torn) * 1.5) * saturate(along / 90.0) * (1.0 - run * run) * 0.3 * _PeakWind.z;
    }
    return max(belt, banner);
}

#endif
