// The storms about as every shader reads them (StormsAfar.cs), how tall each stands, and how much of the sun one hides from a place: the sun's ray followed up through the heights the
// storm's body fills, its nearest pass to the middle set against how wide it is. The storm's body (StormAfar.hlsl, StormBody.hlsl), the clouds' shadows past what the march casts
// (CloudPass.shader) and the sea before a storm (../../Sea/Shaders/SeaStorm.hlsl) all read it.
#ifndef BOAT_STORM_SHADE
#define BOAT_STORM_SHADE

static const int StormsAfarMost = 6;
float4 _StormAfar[6];
float4 _StormAfarLife[6];
float4 _StormAfarWay;

static const float AfarShowerHigh = 0.4, AfarYoungHigh = 0.45, AfarShowerWide = 1900.0, AfarTowerWide = 3000.0;
static const float ShadeWhole = 0.94, ShadeGone = 1.03, ShadeLowestSun = 0.05, ShadeSummit = 0.92;

float StormTall(int k)
{
    return (_StormAfarWay.z - _CloudBase) * lerp(AfarShowerHigh, 1.0, smoothstep(AfarShowerWide, AfarTowerWide, _StormAfar[k].z)) * lerp(AfarYoungHigh, 1.0, _StormAfarLife[k].x);
}

float StormHidesSun(int k, float2 xz, float3 sun)
{
    float2 lean = sun.xz / max(sun.y, ShadeLowestSun), off = _StormAfar[k].xy - xz - lean * _CloudBase, run = lean * (StormTall(k) * ShadeSummit);
    float pass_ = saturate(dot(off, run) / max(dot(run, run), 1.0));
    return _StormAfar[k].w * (1.0 - smoothstep(ShadeWhole, ShadeGone, length(off - run * pass_) / _StormAfar[k].z));
}

#endif
