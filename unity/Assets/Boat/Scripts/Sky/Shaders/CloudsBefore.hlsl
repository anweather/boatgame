// The clouds between the eye and what stands solid (CloudsBefore.shader): how far that is at a pixel, the look's own march stopped there, and the two sums that keep a coarse picture
// from showing at an edge.
// A place keeps beside its cloud how far its look went (x), where along it the cloud began (y) and ended (z), and how far off the cloud is seen (w), all in kilometres. CloudUpTo takes
// from it the cloud up to
// another distance along nearly the same look by the law the light itself follows (as much is lost in each metre of an even cloud), so a hand, a mast or a ridge before the rock a
// place was marched to gets its own cloud
// and not the rock's, in the picture and in what is kept from frame to frame. Nothing here is read, compiled into another pass or drawn while no mountain stands (CloudsBeforeLand.cs).
#ifndef BOAT_CLOUDS_BEFORE
#define BOAT_CLOUDS_BEFORE

TEXTURE2D(_CameraDepthTexture); SAMPLER(sampler_CameraDepthTexture);
float4 _CloudSolidSize;

static const float OpaqueFrom = 0.01, StopsAlike = 0.12, StopsAlikeLeast = 0.0015, StopsAlikeMost = 0.12, FurtherMost = 2.0;
static const float GroundSteps = 40.0, GroundReach = 3200.0, GroundBarelyMissed = 600.0, FarStopsApart = 0.25;
static const int GroundHalvings = 5;

float RawSolid(float2 uv)
{
    return SAMPLE_TEXTURE2D_LOD(_CameraDepthTexture, sampler_CameraDepthTexture, uv, 0).r;
}

bool SolidIs(float raw)
{
#if UNITY_REVERSED_Z
    return raw > 1.0e-9;
#else
    return raw < 1.0;
#endif
}

float KmTo(float raw, float3 d)
{
    return 0.001 / ((_ZBufferParams.z * raw + _ZBufferParams.w) * max(dot(d, _CloudViewForward), 0.05));
}

float2 SolidPixel(float2 uv)
{
    return (floor(saturate(uv) * _CloudSolidSize.xy - 1.0e-3) + 0.5) * _CloudSolidSize.zw;
}

float GroundMetKm(float3 d)
{
    [branch] if (_MountainGroundAt.w <= 0.0) return 0.0;
    float2 from = _WorldSpaceCameraPos.xz - _MountainAt.xy;
    float flat = max(dot(d.xz, d.xz), 1e-6), b = dot(from, d.xz) / flat, h = b * b - (dot(from, from) - GroundReach * GroundReach) / flat;
    [branch] if (h <= 0.0) return 0.0;
    float start = max(-b - sqrt(h), 0.0), end = -b + sqrt(h);
    [branch] if (end <= start) return 0.0;
    float3 o = float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0);
    float ds = (end - start) / GroundSteps, over = start, under = -1.0, nearest = GroundBarelyMissed, passes = 0.0;
    [loop] for (float k = 1.0; k <= GroundSteps; k += 1.0)
    {
        float t = start + ds * k;
        float3 p = AlongRay(o, d, _WorldSpaceCameraPos, t);
        float clear = p.y - MountainGroundOf(p.xz);
        if (clear < 0.0)
        {
            under = t;
            break;
        }
        passes = clear < nearest ? t : passes;
        nearest = min(nearest, clear);
        over = t;
    }
    [branch] if (under < 0.0) return passes * 0.001;
    [loop] for (int j = 0; j < GroundHalvings; j++)
    {
        float t = 0.5 * (over + under);
        float3 p = AlongRay(o, d, _WorldSpaceCameraPos, t);
        bool in_ = p.y < MountainGroundOf(p.xz);
        under = in_ ? t : under;
        over = in_ ? over : t;
    }
    return under * 0.001;
}

float StopOf(float km, float3 d, float farKm)
{
    km = km > _Air.z * 0.001 * SolidDrawnWithin ? farKm > 0.0 ? farKm : LandBeyondAll : km;
    float start, end;
    bool meets = CloudLayerAlong(float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0), d, start, end);
    return meets && km * 1000.0 >= end && (CloudsSeenBeneath() || !UnderTheHorizon(d)) ? LandBeyondAll : km;
}

float StopAt(float2 place, float2 uv, float3 d)
{
    float2 off = 0.25 * _CloudTexel.xy;
    float4 raw = float4(RawSolid(SolidPixel(uv - off)), RawSolid(SolidPixel(uv + float2(off.x, -off.y))), RawSolid(SolidPixel(uv + float2(-off.x, off.y))), RawSolid(SolidPixel(uv + off)));
    bool nearest = frac((place.x + place.y) * 0.5) > 0.25;
    float met = 0.0;
    [unroll] for (int k = 0; k < 4; k++)
    {
        float km = SolidIs(raw[k]) ? KmTo(raw[k], d) : 0.0;
        met = km <= 0.0 ? met : met <= 0.0 ? km : nearest ? min(met, km) : max(met, km);
    }
    return met;
}

float4 CloudUpTo(float4 cloud, float4 met, float km)
{
    float left = max(cloud.a, OpaqueFrom), within = (km - met.y) / max(met.z - met.y, 1.0e-4);
    bool toTheStop = met.z > met.x * 0.97;
    float share = km > met.x && toTheStop ? clamp(within, 1.0, FurtherMost) : saturate(within);
    float through = pow(left, share);
    return share == 1.0 || met.z <= 0.0 ? cloud : float4(cloud.rgb * (1.0 - through) / max(1.0 - cloud.a, 1.0e-3), through);
}

float StopsAgree(float a, float b)
{
    float apart = abs(a - b) / clamp(StopsAlike * min(a, b), StopsAlikeLeast, StopsAlikeMost);
    return 1.0 / (1.0 + apart * apart);
}

#endif
