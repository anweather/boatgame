// The clouds a mountain higher than their floor has of its own, and the lid it holds on the fair heaps of its waters (MountainCloud.cs, CloudLid.cs). Compiled in only as SKY_MOUNTAIN,
// which is on
// only while such a mountain stands near enough to be seen: the belt that hangs on its slopes and pours over to the lee, the banner from its top and the heaps' tops held down.
// With CLOUDS_BEFORE_LAND the march stops at what stands solid along the look (CloudsBefore.shader) and tells where along it the cloud began and ended.
#ifndef BOAT_MOUNTAIN_CLOUD
#define BOAT_MOUNTAIN_CLOUD

float4 _MountainAt, _MountainForm, _MountainWind, _MountainBelt, _MountainLid, _MountainGroundAt;
TEXTURE2D(_MountainGround); SAMPLER(sampler_MountainGround);

static const float MountainRags = 260.0, MountainBulk = 330.0, MountainNearStep = 1.5, MountainNearGrows = 0.1;
static const float BeltSoftFoot = 90.0, BeltSoftRoof = 130.0, BeltLies = 230.0, BeltPours = 520.0, BeltSlope = 1.4, BeltShades = 1.5, NearThickTill = 90.0, NearThickFrom = 25.0;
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

float BeltAt(float3 p, float2 off, float r, bool fine, float3 drift)
{
    float lee = dot(off / max(r, 1.0), _MountainWind.xy), toLee = smoothstep(-0.1, 0.9, lee);
    float big = BroadNoise(p + drift * 0.4, 2600.0), mid = BroadNoise(p + drift + 311.0, 900.0);
    float wide = lerp(520.0, 950.0, saturate(0.5 - 0.5 * lee)) * (0.4 + 1.2 * big);
    float over = _MountainGroundAt.w > 0.0 ? max(p.y - MountainGroundOf(p.xz), 0.0) / BeltSlope : 1.0e4;
    float away = (min(r - MountainRound(p.y), over) - MountainBulk) / wide, out_ = saturate(away);
    float roof = min(_MountainBelt.x + 260.0 * (big - 0.42) + 190.0 * (mid - 0.42), _MountainBelt.x + 60.0) - lerp(BeltLies, BeltPours, toLee) * out_ * out_;
    float foot = _CloudBase - 40.0 - (MountainRags - 60.0) * saturate((mid - 0.35) * 2.2) * (1.0 - out_);
    float up = saturate((roof - p.y) / BeltSoftRoof) * saturate((p.y - foot) / BeltSoftFoot);
    float belt = saturate((1.0 - away) * 1.7) * up;
    [branch] if (belt <= 0.0) return 0.0;
    float torn = fine ? SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, (p + drift) / 420.0, 0).r : 0.62;
    return saturate(belt * (1.9 + 0.5 * saturate(1.0 - away)) - (1.0 - mid) * 0.8 - (1.0 - torn) * 0.4 - 0.25 * toLee * out_);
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
    float r = length(off), belt = 0.0, banner = 0.0;
    float3 drift = float3(_CloudWind.x, 0.0, _CloudWind.z);
    [branch] if (_MountainAt.z > 0.0 && p.y < _MountainBelt.x + 60.0) belt = BeltAt(p, off, r, dist >= 0.0, drift) * _MountainAt.z;
    [branch] if (_MountainWind.z > 0.0 && p.y > _MountainForm.x - 450.0) banner = BannerAt(p, off, drift);
    float close = dist >= 0.0 ? 1.0 - smoothstep(NearThickFrom, NearThickTill, dist) : 0.0;
    return max(belt * (dist < 0.0 ? BeltShades : lerp(1.0, _MountainBelt.w, close * belt)), banner);
}

float MountainLocal(float3 p)
{
    return 0.08 + 0.87 * saturate((p.y - _CloudBase + MountainRags) / (_MountainBelt.x - _CloudBase + MountainRags));
}

float NearStep(float t, float step)
{
    return min(step, MountainNearStep + MountainNearGrows * t);
}

#ifdef CLOUDS_BEFORE_LAND
static float LandStop = 1.0e9, CloudBegins = -1.0, CloudEnds = 0.0;
#endif

#endif
