// The clouds a mountain higher than their floor has of its own, and the lid it holds on the fair heaps of its waters (MountainCloud.cs, CloudLid.cs). Compiled in only as SKY_MOUNTAIN,
// which is on only while such a mountain stands near enough to be seen: the belt that lies on its slopes, a flat sheet many times wider than it is thick, torn away to the lee; a cap or a
// banner on its top in a wind and the heaps' tops held down. With CLOUDS_BEFORE_LAND the march stops at what stands solid along the look (CloudsBefore.shader) and tells where along it the
// cloud began and ended.
#ifndef BOAT_MOUNTAIN_CLOUD
#define BOAT_MOUNTAIN_CLOUD

float4 _MountainAt, _MountainForm, _MountainWind, _MountainBelt, _MountainLid, _MountainGroundAt, _MountainDay;
TEXTURE2D(_MountainGround); SAMPLER(sampler_MountainGround);

static const float MountainRags = 260.0, MountainNearStep = 1.5, MountainNearGrows = 0.1;
static const float BeltSoftFoot = 60.0, BeltSoftRoof = 160.0, BeltLee = 3300.0, BeltWeather = 1100.0, BeltBeside = 1100.0, BeltThins = 170.0, BeltPours = 170.0, BeltHeaped = 90.0;
static const float BeltHeaps = 100.0, BeltStrands = 0.038, BeltUnlike = 420.0, BeltBetween = 0.0, BeltShades = 1.5, NearThickTill = 90.0, NearThickFrom = 25.0;
static const float BannerFoot = 170.0, BannerLong = 3000.0, BannerWide = 55.0, BannerSpreads = 0.16;

static const float LandBeyondAll = 500.0, SolidDrawnWithin = 0.94;

static float LidHere = 0.0;

float LidShare(float2 xz)
{
    return _MountainWind.w * (1.0 - smoothstep(_MountainLid.x, _MountainLid.y, distance(xz, _MountainAt.xy)));
}

float Lidded(float top)
{
    return lerp(top, _MountainLid.z * (1.0 - exp(-top / _MountainLid.z)), LidHere);
}

bool MountainHolds(float3 p)
{
    float2 off = p.xz - _MountainAt.xy;
    return p.y < _MountainForm.w && dot(off, off) < _MountainAt.w * _MountainAt.w;
}

bool CloudsSeenBeneath()
{
    return _CloudSea > 0.0 && _WorldSpaceCameraPos.y > _CloudBase - MountainRags;
}

float MountainRound(float y)
{
    return _MountainForm.y * (1.0 - pow(saturate(y / _MountainForm.x), _MountainForm.z));
}

float MountainGroundOf(float2 xz)
{
    float2 uv = (xz - _MountainGroundAt.xy) * _MountainGroundAt.z;
    return all(abs(uv - 0.5) < 0.5) ? SAMPLE_TEXTURE2D_LOD(_MountainGround, sampler_MountainGround, uv, 0).r : -1.0e4;
}

float BroadNoise(float3 q, float across)
{
    return sqrt(SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / across, 0).r);
}

float BeltAt(float3 p, float2 off, bool fine, float3 drift)
{
    float big = BroadNoise(p + drift * 0.4, 3400.0) - 0.42, mid = BroadNoise(p + drift + 311.0, 1100.0) - 0.42;
    float along = dot(off, _MountainWind.xy), across = off.x * _MountainWind.y - off.y * _MountainWind.x;
    float flank = MountainRound(_CloudBase + 200.0), lee = max(along, 0.0) / (flank + BeltLee * _MountainDay.x);
    float beside = across / (flank + BeltBeside * _MountainDay.x * (1.0 - 0.35 * saturate(lee)));
    float2 lies = float2(along > 0.0 ? lee : along / (flank + BeltWeather * _MountainDay.x), beside);
    float out_ = dot(lies, lies), sheet = saturate((1.0 - out_ + 1.1 * big + (0.4 + 1.3 * lee) * mid) * 1.8);
    [branch] if (sheet <= 0.0) return 0.0;
    float pours = BeltPours * smoothstep(0.1, 0.55, lee) * (1.0 - smoothstep(0.55, 1.0, lee)), heaped = BeltHeaped * smoothstep(0.35, -0.6, along / flank);
    float roof = _MountainBelt.x - 40.0 + heaped + 90.0 * mid + 50.0 * big - BeltThins * saturate(out_) - pours, foot = _CloudBase - 30.0 - pours;
    float up = saturate((roof - p.y) / BeltSoftRoof) * saturate((p.y - foot) / BeltSoftFoot);
    [branch] if (up <= 0.0) return 0.0;
    float strand = lerp(BeltBetween, 1.35, smoothstep(-0.45, 0.35, sin((p.y + BeltUnlike * (big + 0.12 * mid)) * BeltStrands + 1.6 * lies.y)));
    float torn = 0.62;
    [branch] if (fine)
    {
        float streak = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, (p + drift) / float3(1300.0, 420.0, 1300.0), 0).r;
        torn = 0.5 * streak + 0.5 * SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, (p + drift) / float3(360.0, 210.0, 360.0), 0).r;
    }
    float frays = lerp(0.35, 1.0, saturate((p.y - foot) / 200.0 + out_ - 0.35));
    return saturate((sheet * up * strand * 1.8 - frays * ((0.42 - mid) * (0.8 + 0.7 * lee) + (1.0 - torn) * (1.1 + 0.5 * lee))) * 0.6);
}

float CapAt(float3 p, float2 off, float3 drift)
{
    float along = dot(off, _MountainWind.xy), across = off.x * _MountainWind.y - off.y * _MountainWind.x;
    float2 lies = float2(along / (along > 0.0 ? 1500.0 : 430.0), across / 460.0);
    float out_ = dot(lies, lies), middle = _MountainForm.x - 70.0 - 210.0 * out_;
    [branch] if (out_ >= 1.0 || abs(p.y - middle) > 150.0) return 0.0;
    float streak = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, float3(along / 1700.0 - drift.x / 2600.0, p.y / 240.0, across / 420.0), 0).r;
    float veil = (1.0 - out_) * saturate(1.0 - abs(p.y - middle) / 150.0);
    return saturate(veil * 1.5 - (1.0 - streak) * 0.9 - 0.25 * saturate(along / 1500.0)) * 0.3 * _MountainBelt.z;
}

float BannerAt(float3 p, float2 off, float3 drift)
{
    float2 wind = _MountainWind.xy;
    float along = dot(off, wind) - 40.0, across = off.x * wind.y - off.y * wind.x, run = saturate(along / BannerLong);
    float wide = BannerWide + BannerSpreads * max(along, 0.0), lift = _MountainForm.x - BannerFoot + 70.0 + 0.05 * along + 60.0 * sin(along / 640.0);
    float2 round = float2(across / wide, (p.y - lift) / (wide * 0.62));
    float body = saturate(1.1 - dot(round, round)) * saturate(along / 90.0);
    [branch] if (body <= 0.0) return 0.0;
    float streak = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, float3(along / 1500.0 - _CloudWind.x / 900.0, across / 330.0, p.y / 260.0), 0).r;
    return saturate(body - (0.8 * (1.0 - streak) + (0.25 + run) * (1.0 - BroadNoise(p + drift, 700.0)) * 1.5) * saturate(along / 90.0)) * (1.0 - run * run) * 0.3 * _MountainWind.z;
}

float MountainThick(float3 p, float dist)
{
    [branch] if (!MountainHolds(p)) return 0.0;
    float2 off = p.xz - _MountainAt.xy;
    float belt = 0.0, over = 0.0;
    float3 drift = float3(_CloudWind.x, 0.0, _CloudWind.z);
    [branch] if (_MountainAt.z > 0.0 && p.y < _MountainBelt.x + BeltHeaps && p.y > _CloudBase - MountainRags) belt = BeltAt(p, off, dist >= 0.0, drift) * _MountainAt.z;
    [branch] if (_MountainWind.z > 0.0 && p.y > _MountainForm.x - 450.0) over = BannerAt(p, off, drift);
    [branch] if (_MountainBelt.z > 0.0 && p.y > _MountainForm.x - 300.0) over = max(over, CapAt(p, off, drift));
    float close = dist >= 0.0 ? 1.0 - smoothstep(NearThickFrom, NearThickTill, dist) : 0.0;
    return max(belt * (dist < 0.0 ? BeltShades : lerp(1.0, _MountainBelt.w, close * belt)), over);
}

float MountainLocal(float3 p)
{
    return 0.08 + 0.87 * saturate((p.y - _CloudBase + MountainRags) / (_MountainBelt.x - _CloudBase + MountainRags));
}

static const float WithinFoot = 70.0, WithinRoof = 110.0, WithinSees = 38.0, WithinGone = 85.0, WithinBroad = 260.0, WithinAhead = 45.0, WithinDrifts = 1.0;
static const float WithinDim = 0.15, WithinBright = 0.6, WithinLives = 0.6, WithinGrows = 0.5, WithinUpward = 0.22, WithinGlowFrom = 0.3, WithinGlowTo = 0.95, WithinGlow = 0.22, WithinDisc = 0.7;
static const float3 WithinTint = float3(0.9, 0.985, 1.22);

static float WithinBelt = 0.0;

float EyeWithinBelt()
{
    float3 eye = _WorldSpaceCameraPos;
    float2 off = eye.xz - _MountainAt.xy;
    float lies = smoothstep(_CloudBase - 40.0, _CloudBase - 40.0 + WithinFoot, eye.y) * (1.0 - smoothstep(_MountainBelt.x - WithinRoof, _MountainBelt.x + 20.0, eye.y));
    return dot(off, off) < _MountainAt.w * _MountainAt.w ? lies * saturate(_MountainAt.z * 1.5) : 0.0;
}

float3 LitWithin(float3 p, float3 d, float3 sun, float3 sunAtIt)
{
    float up = saturate((_WorldSpaceCameraPos.y - _CloudBase) / max(_MountainBelt.x - 40.0 - _CloudBase, 1.0)), strong = dot(sunAtIt, float3(0.2126, 0.7152, 0.0722)) * _CloudLight;
    float lives = 1.0 + WithinLives * (BroadNoise(p + d * WithinAhead + float3(_CloudWind.x, 0.0, _CloudWind.z) * WithinDrifts, WithinBroad) - 0.42);
    float toSun = saturate(dot(d, sun)), glow = smoothstep(WithinGlowFrom, WithinGlowTo, up);
    float3 grey = strong * lerp(WithinDim, WithinBright, up * up * (3.0 - 2.0 * up)) * (1.0 + WithinGrows * up) * (1.0 + WithinUpward * d.y) * lives * WithinTint;
    float3 seen = sunAtIt * _CloudLight * glow * (WithinGlow * pow(toSun, 9.0) + WithinDisc * glow * glow * smoothstep(0.9992, 0.9998, toSun));
    return grey + seen;
}

float NearStep(float t, float step)
{
    return min(step, MountainNearStep + MountainNearGrows * t);
}

#ifdef CLOUDS_BEFORE_LAND
static float LandStop = 1.0e9, CloudBegins = -1.0, CloudEnds = 0.0;
#endif

#endif
