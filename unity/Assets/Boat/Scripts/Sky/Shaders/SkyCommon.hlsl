// The sky's shared code (Sky.shader, the skybox; CloudPass.shader, the clouds traced at low resolution
// and kept from frame to frame): the air (Atmosphere.cs, after Hillaire 2020), the cloud density (two
// maps: the seeded cloud map and the regional weather round the camera), the march toward the sun, rain
// and cirrus. See Sky.shader for what each part draws.
#ifndef BOAT_SKY_COMMON
#define BOAT_SKY_COMMON

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "SkyLooks.hlsl"
#include "SkyParts.hlsl"

TEXTURE3D(_CloudShape); SAMPLER(sampler_CloudShape);
TEXTURE3D(_CloudDetail); SAMPLER(sampler_CloudDetail);
TEXTURE2D(_CloudRegion); SAMPLER(sampler_CloudRegion);
TEXTURE2D(_CloudFoot); SAMPLER(sampler_CloudFoot);
TEXTURE2D(_CloudRegion2); SAMPLER(sampler_CloudRegion2);
float _SunDim;
float _StormMurk;
float4 _FlashPlace;

static const float FlashReach = 1500.0;
static const float FlashBelow = 300.0;
static const float FlashAbove = 3000.0;
static const float FlashGain = 3.0;
static const float FlashThrough = 0.05;
static const float FlashFarthest = 5500.0;
static const float RainFlash = 0.35;

float3 FlashSource(float3 p)
{
    return float3(_FlashPlace.x, clamp(p.y, _FlashPlace.y - FlashBelow, _FlashPlace.y + FlashAbove), _FlashPlace.z);
}

float3 FlashGlow(float3 p)
{
    if (_FlashColor.r <= 0.0) return 0.0;
    return _FlashColor.rgb * exp(-length(p - FlashSource(p)) / FlashReach);
}
TEXTURE2D(_AtmoTransmittance); SAMPLER(sampler_AtmoTransmittance);
TEXTURE2D(_AtmoMulti); SAMPLER(sampler_AtmoMulti);
float _SkyExposure;
float _CloudStepScale, _CloudStepsMost;

float4 _CloudLand4[4];
float4 _CloudRegionRect;
float4 _CloudRegionEye;
float2 _CloudWindDir;
float4 _CloudWind;
float4 _CloudBy;
float4 _RainFall;
float _CloudBase, _CloudTop, _CloudCoverage, _CloudDensity, _CloudLight, _CirrusCover;

#ifdef SKY_STORM_ALOFT
#define SeaOfCloudSeen() true
#else
bool SeaOfCloudSeen()
{
    return _CloudSea > 0.0 && _WorldSpaceCameraPos.y > _CloudBase;
}
#endif
float4 _SunsetBlue;
TEXTURE2D(_CloudCeilings); SAMPLER(sampler_CloudCeilings);
float _SeaLevel;
float3 _SunDirection, _SunColor;
float _SunDisc;
float4 _SkyHere;
float4 _MoonDir;
float3 _HorizonColor, _AmbientTop, _AmbientBottom;

static const float SunFadesFrom = -0.09, MoonTakesOver = -0.17, MoonComesFrom = -0.13, MoonIsUp = -0.03;

float LightStands(float3 sun)
{
    if (_SunDisc < 0.5 || _DuskSteady < 0.5) return sun.y;
    return lerp(sun.y, _MoonDir.y, smoothstep(SunFadesFrom, MoonTakesOver, sun.y) * smoothstep(MoonComesFrom, MoonIsUp, _MoonDir.y));
}

#include "../../Air/Shaders/Air.hlsl"
#include "StarField.hlsl"
#include "Afterglow.hlsl"
#define Earth WorldShell()

float SeaDip()
{
    return HorizonDip(EyeOver(_SeaLevel));
}

bool UnderTheHorizon(float3 d)
{
    return d.y < -SeaDip();
}

float3 OverTheHorizon(float3 d)
{
    float dip = SeaDip();
    float up = dip > 0.0 ? d.y + dip * saturate(1.0 - d.y / (2.0 * dip)) : d.y;
    return normalize(float3(d.x, max(up, 0.0), d.z));
}

float3 JustOverTheLine(float way, float rise)
{
    return normalize(float3(cos(way), rise - SeaDip(), sin(way)));
}
static const float LowSunBody = 0.35;
static const float SunWayFarthest = 60000.0, SunSetsWide = 0.0285;
static const float MarchEnds = 0.01;
static const int MarchTurns = 220, TurnsSpared = 14;
static const int EmptyBeforeStriding = 4;
static const float EmptyStride = 3.0;
static const float EmptyStrideMost = 250.0;
static const float TiredSteps = 6.0, LooksFromAbove = 2.5, LooksNearBase = 1.2, LooksRiseFrom = 0.3;

float Rescale(float v, float lo, float hi, float a, float b) { return a + (v - lo) / max(hi - lo, 1e-4) * (b - a); }

float Exit(float3 o, float3 d, float r)
{
    float b = dot(o, d);
    float c = dot(o, o) - r * r;
    return -b + sqrt(max(b * b - c, 0.0));
}

float Enter(float3 o, float3 d, float r)
{
    float b = dot(o, d);
    float c = dot(o, o) - r * r;
    float h = b * b - c;
    if (h < 0.0) return -1.0;
    return -b - sqrt(h);
}

#ifdef SKY_MOUNTAIN
#include "MountainCloud.hlsl"
#endif

bool CloudLayerAlong(float3 o, float3 d, out float start, out float end)
{
#ifdef SKY_MOUNTAIN
    float base = Earth + _CloudBase - MountainRags, top = Earth + _CloudTop, high = length(o);
#else
    float base = Earth + _CloudBase, top = Earth + _CloudTop, high = length(o);
#endif
    if (high < base)
    {
        start = Exit(o, d, base);
        end = Exit(o, d, top);
        return true;
    }
    float down = Enter(o, d, base);
    if (high < top)
    {
        start = 0.0;
        end = down > 0.0 ? down : Exit(o, d, top);
        return true;
    }
    start = Enter(o, d, top);
    end = down > 0.0 ? down : Exit(o, d, top);
    return start > 0.0;
}

float Phase(float mu, float g)
{
    float g2 = g * g;
    return (1.0 - g2) / pow(max(1.0 + g2 - 2.0 * g * mu, 1e-4), 1.5);
}

float2 Smooth(float2 uv, float n)
{
    float2 t = uv * n - 0.5, i = floor(t), f = t - i;
    return (i + f * f * (3.0 - 2.0 * f) + 0.5) / n;
}

static const float RegionBeyondFade = 0.25, RegionReach = 0.5, RegionReachRoundEye = 0.5352;
static const float RegionWhole = 7.0, SheetsNearMip = 2.0;

float4 RegionMean(float2 uv)
{
    return SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, saturate(uv), RegionWhole) * float4(1.0, 0.0, 0.0, 1.0);
}

float4 Region2Mean(float2 uv)
{
    return SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, saturate(uv), RegionWhole) * float4(1.0, 1.0, 0.0, 1.0);
}

float RegionBeyond(float2 uv)
{
    bool round = _CloudRegionEye.z > 0.5;
    float2 past = abs(uv - (round ? _CloudRegionEye.xy : 0.5)) - (round ? RegionReachRoundEye : RegionReach);
    return saturate(max(past.x, past.y) / RegionBeyondFade);
}

float4 Region2(float2 xz)
{
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    float beyond = RegionBeyond(uv);
    float4 here = SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, uv, 0);
    [branch] if (beyond > 0.0) here = lerp(here, Region2Mean(uv), beyond);
    return here;
}

float4 Region2Soft(float2 xz, float mip = 0.0)
{
    float n = 128.0 * exp2(-mip);
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    float beyond = RegionBeyond(uv);
    float4 mean = 0.0;
    [branch] if (beyond > 0.0) mean = Region2Mean(uv);
    if (beyond >= 1.0) return mean;
    float2 t = uv * n - 0.5;
    float2 i = floor(t), f = t - i, f2 = f * f, f3 = f2 * f;
    float2 w0 = (1.0 - 3.0 * f + 3.0 * f2 - f3) / 6.0, w1 = (4.0 - 6.0 * f2 + 3.0 * f3) / 6.0;
    float2 w2 = (1.0 + 3.0 * f + 3.0 * f2 - 3.0 * f3) / 6.0, w3 = f3 / 6.0;
    float2 g0 = w0 + w1, g1 = w2 + w3;
    float2 h0 = (i - 0.5 + w1 / g0) / n, h1 = (i + 1.5 + w3 / g1) / n;
    float4 near = (SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, float2(h0.x, h0.y), mip) * g0.x
          + SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, float2(h1.x, h0.y), mip) * g1.x) * g0.y
         + (SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, float2(h0.x, h1.y), mip) * g0.x
          + SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, float2(h1.x, h1.y), mip) * g1.x) * g1.y;
    return lerp(near, mean, beyond);
}

bool SheetsNear(float2 xz, float2 which)
{
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    return RegionBeyond(uv) > 0.0 || dot(SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, uv, SheetsNearMip).rg, which) > 0.0;
}

float4 RegionNear(float2 xz);

float4 Region(float2 xz)
{
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    float beyond = RegionBeyond(uv);
    float4 here = 0.0;
    [branch] if (beyond < 1.0) here = RegionNear(xz);
    [branch] if (beyond > 0.0) here = lerp(here, RegionMean(uv), beyond);
    return here;
}

float4 RegionNear(float2 xz)
{
    const float n = 128.0;
    float2 t = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z * n - 0.5;
    float2 i = floor(t), f = t - i, f2 = f * f, f3 = f2 * f;
    float2 w0 = (1.0 - 3.0 * f + 3.0 * f2 - f3) / 6.0, w1 = (4.0 - 6.0 * f2 + 3.0 * f3) / 6.0;
    float2 w2 = (1.0 + 3.0 * f + 3.0 * f2 - 3.0 * f3) / 6.0, w3 = f3 / 6.0;
    float2 g0 = w0 + w1, g1 = w2 + w3;
    float2 h0 = (i - 0.5 + w1 / g0) / n, h1 = (i + 1.5 + w3 / g1) / n;
    return (SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, float2(h0.x, h0.y), 0) * g0.x
          + SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, float2(h1.x, h0.y), 0) * g1.x) * g0.y
         + (SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, float2(h0.x, h1.y), 0) * g0.x
          + SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, float2(h1.x, h1.y), 0) * g1.x) * g1.y;
}

static const float AtmoGround = 6360.0, AtmoTop = 6460.0;
static const float3 RayleighScattering = float3(0.005802, 0.013558, 0.0331);
static const float3 OzoneAbsorption = float3(0.00065, 0.001881, 0.000085);

void Air(float h, out float3 rayleigh, out float mie, out float3 extinction)
{
    float r = exp(-h / 8.0), m = exp(-h / 1.2);
    float ozone = max(0.0, 1.0 - abs(h - 25.0) / 15.0);
    rayleigh = RayleighScattering * r;
    mie = 0.003996 * m;
    extinction = rayleigh + 0.00444 * m + OzoneAbsorption * ozone;
}

float ToSphere(float r, float mu, float radius)
{
    float b = r * mu, c = r * r - radius * radius;
    float disc = b * b - c;
    return disc < 0.0 ? -1.0 : -b + sqrt(disc);
}

float ToGround(float r, float mu)
{
    float b = r * mu, c = r * r - AtmoGround * AtmoGround;
    float disc = b * b - c;
    return (mu >= 0.0 || disc < 0.0) ? -1.0 : -b - sqrt(disc);
}

float3 AirTransmittance(float r, float mu)
{
    if (ToGround(r, mu) > 0.0) return 0.0;
    float H = sqrt(AtmoTop * AtmoTop - AtmoGround * AtmoGround);
    float rho = sqrt(max(0.0, r * r - AtmoGround * AtmoGround));
    float d = max(0.0, ToSphere(r, mu, AtmoTop));
    float dmin = AtmoTop - r, dmax = rho + H;
    float2 uv = float2(saturate((d - dmin) / max(dmax - dmin, 1e-4)), saturate(rho / H));
    return SAMPLE_TEXTURE2D_LOD(_AtmoTransmittance, sampler_AtmoTransmittance, uv, 0).rgb;
}

float3 AirMulti(float r, float muS)
{
    float2 uv = float2(saturate(muS * 0.5 + 0.5), saturate((r - AtmoGround) / (AtmoTop - AtmoGround)));
    return SAMPLE_TEXTURE2D_LOD(_AtmoMulti, sampler_AtmoMulti, uv, 0).rgb;
}

float3 AirSkyAt(float r, float3 view, float3 sun, out float3 through)
{
    float mu = view.y;
    float tg = ToGround(r, mu), tt = ToSphere(r, mu, AtmoTop);
    float len = tg > 0.0 ? tg : tt;
    through = 1.0;
    if (len <= 0.0) return 0.0;
    float nu = dot(view, sun);
    float phaseR = 3.0 / (16.0 * PI) * (1.0 + nu * nu);
    const float g = 0.8;
    float phaseM = 3.0 / (8.0 * PI) * (1.0 - g * g) * (1.0 + nu * nu) / ((2.0 + g * g) * pow(max(1.0 + g * g - 2.0 * g * nu, 1e-4), 1.5));
    float3 T = 1.0, L = 0.0;
    float last = 0.0;
    const int steps = 24;
    for (int s = 0; s < steps; s++)
    {
        float f = (s + 1.0) / steps, t = len * f * f, dt = t - last;
        float tm = last + dt * 0.5;
        last = t;
        float3 p = float3(0.0, r, 0.0) + view * tm;
        float pr = length(p);
        float3 ray, ext;
        float mie;
        Air(pr - AtmoGround, ray, mie, ext);
        float muS = dot(p / pr, sun);
        float3 single = (ray * phaseR + mie * phaseM) * AirTransmittance(pr, muS);
        float3 multiple = (ray + mie) * AirMulti(pr, muS);
        float3 step = exp(-ext * dt);
        L += T * (single + multiple) * (1.0 - step) / max(ext, 1e-6);
        T *= step;
    }
    through = tg > 0.0 ? 0.0 : T;
    return L;
}

TEXTURE2D(_SkyTable); SAMPLER(sampler_SkyTable);

float SkyTableAround(float3 view, float3 sun)
{
    float2 v = view.xz, s = sun.xz;
    float lv = length(v), ls = length(s);
    return lv < 1e-5 || ls < 1e-5 ? 1.0 : dot(v / lv, s / ls);
}

float2 SkyTablePlace(float3 view, float3 sun)
{
    float zenith = acos(saturate(view.y));
    return float2(sqrt(saturate(0.5 - 0.5 * SkyTableAround(view, sun))), 1.0 - sqrt(saturate(1.0 - zenith / (PI * 0.5))));
}

float3 SkyTableView(float2 uv, float3 sun)
{
    float k = 1.0 - uv.y;
    float zenith = PI * 0.5 * (1.0 - k * k);
    float around = acos(clamp(1.0 - 2.0 * uv.x * uv.x, -1.0, 1.0));
    float ls = length(sun.xz);
    float2 flat = ls > 1e-5 ? sun.xz / ls : float2(1.0, 0.0);
    float2 side = float2(flat.y, -flat.x);
    float2 across = flat * cos(around) + side * sin(around);
    return float3(across.x * sin(zenith), cos(zenith), across.y * sin(zenith));
}

float3 AirSkyFromTable(float3 view, float3 sun, out float3 through)
{
    through = AirTransmittance(AtmoGround + max(_WorldSpaceCameraPos.y * 0.001, 0.001), view.y);
    return SAMPLE_TEXTURE2D_LOD(_SkyTable, sampler_SkyTable, SkyTablePlace(view, sun), 0).rgb;
}

#include "SunSinking.hlsl"

#include "OpenSkies.hlsl"

static const float3 HazeNeutral = float3(0.8, 0.86, 0.93);
static const float HazeNeutralShare = 0.9, HazeNeutralTo = 0.16;

static float3 AirUnheld = 0.0;

float3 Atmosphere(float3 d, float3 sun)
{
    float3 through;
    float3 air = OverTheHorizon(d);
    float3 unheld = AirSkyFromTable(air, sun, through) * _SkyExposure * SkyTinted(air, sun);
    float3 col = UnderWhite(SkyDeepened(unheld));
    [branch] if (_CloudFluff > 0.0) col = lerp(col, dot(col, Lum) * HazeNeutral, HazeNeutralShare * saturate(_CloudFluff) * smoothstep(0.15, 0.45, sun.y)
        * (1.0 - smoothstep(0.0, HazeNeutralTo, air.y)));
    float low = 1.0 - saturate(sun.y / SunLowFrom);
    float nu = saturate(dot(air, sun));
    col *= lerp(1.0, LowSunWarmth, low * nu * nu * nu * nu);
    float lowHere = _CloudFluff > 0.0 ? LowSunHere(sun) : 0.0, opened = 0.0;
    [branch] if (lowHere > 0.0) opened = OpenHere(air.y);
    col *= 1.0 + OpenLow * opened * lowHere;
    [branch] if (_Afterglow.x > 0.0) col = lerp(col, GlowSky(air, sun) * (1.0 + OpenGlow * opened), GlowSkyShare());
    AirUnheld = unheld;
    return col;
}

static const float SunLastSeen = 0.012;

float3 SunThroughAir(float r, float sunUp)
{
    if (_DuskSteady < 0.5) return AirTransmittance(r, sunUp);
    float dip = -sqrt(max(1.0 - AtmoGround * AtmoGround / (r * r), 0.0)), over = sunUp - dip;
    return AirTransmittance(r, max(sunUp, dip + SunLastSeen)) * smoothstep(-SunSetsWide, SunSetsWide, over);
}

float3 SunAt(float y, float3 sun)
{
    return _SunColor * SunThroughAir(AtmoGround + y * 0.001, sun.y) * (y < 4000.0 ? _SunDim * lerp(1.0, _SunDim, 0.85) : 1.0);
}

float Noise2(float2 xz, float slice)
{
    float2 uv = Smooth(xz, 64.0);
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(uv.x, slice, uv.y), 0).r;
}

static float SkyPixelSpread = 0.0;
static const float SheetTexelsAPixel = 2.5;

float SheetLod(float height, float3 d, float texelMetres)
{
    float across = abs(height - _WorldSpaceCameraPos.y) * SkyPixelSpread / max(d.y * d.y, 1e-6);
    return max(0.0, log2(max(across / texelMetres, 1e-6)) + SheetTexelsAPixel);
}

static const float MidLayerTexel = 62.5;

float MarchLod(float3 p, float dist, float texelMetres)
{
    if (dist <= 0.0) return 0.0;
    float across = dist * dist * SkyPixelSpread / max(abs(p.y - _WorldSpaceCameraPos.y), 1.0);
    return max(0.0, log2(max(across / texelMetres, 1e-6)));
}

float Noise2Lod(float2 xz, float slice, float lod)
{
    float2 uv = lerp(Smooth(xz, 64.0), xz, saturate(lod));
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(uv.x, slice, uv.y), lod).r;
}

float2 Footprints(float2 xz, float size)
{
    return SAMPLE_TEXTURE2D_LOD(_CloudFoot, sampler_CloudFoot, Smooth(xz / size, 256.0), 0).rg;
}

float2 FootprintsRound(float2 xz, float size)
{
    float2 t = xz / size * 256.0 - 0.5, i = floor(t), f = t - i;
    float2 w0 = (1.0 - f) * (1.0 - f) * (1.0 - f) / 6.0, w1 = (4.0 - 6.0 * f * f + 3.0 * f * f * f) / 6.0, w3 = f * f * f / 6.0, w2 = 1.0 - w0 - w1 - w3;
    float2 near = w0 + w1, far = w2 + w3;
    float2 a = (i - 0.5 + w1 / near) / 256.0, b = (i + 1.5 + w3 / far) / 256.0;
    return (SAMPLE_TEXTURE2D_LOD(_CloudFoot, sampler_CloudFoot, a, 0).rg * near.x + SAMPLE_TEXTURE2D_LOD(_CloudFoot, sampler_CloudFoot, float2(b.x, a.y), 0).rg * far.x) * near.y
        + (SAMPLE_TEXTURE2D_LOD(_CloudFoot, sampler_CloudFoot, float2(a.x, b.y), 0).rg * near.x + SAMPLE_TEXTURE2D_LOD(_CloudFoot, sampler_CloudFoot, b, 0).rg * far.x) * far.y;
}

float4 _CirrusGrid;
#include "SkyTufts.hlsl"

float MidLayer(float3 p, float3 q, float lod)
{
    [branch] if (_CloudFluff > 0.0) return Tufts(p, q, lod);
    const float bottom = 5000.0, thick = 350.0;
    float h = (p.y - bottom) / thick;
    if (h < 0.0 || h > 1.0) return 0.0;
    float amount = saturate((Noise2(q.xz / 40000.0, 0.91) - 0.55) * 4.0);
    if (amount < 0.01) return 0.0;
    float profile = saturate(h / 0.3) * saturate((1.0 - h) / 0.4);
    float n = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / 2000.0, lod).r * 0.6
            + SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 4000.0, lod).r * 0.4;
    return saturate(Rescale(n, 1.0 - amount * profile * 0.8, 1.0, 0.0, 1.0)) * 0.6;
}

float3 SheetPlace(float2 xz)
{
    float2 lean = _CloudWindDir * (5175.0 - _CloudBase) / (_CloudTop - _CloudBase) * 2500.0;
    return float3(xz.x + _CloudWind.x + _CloudBy.x - lean.x, 5175.0 - _CloudWind.y * 0.3, xz.y + _CloudWind.z + _CloudBy.z - lean.y);
}

static const float StormDeck = 0.1;
static const float DeckRagged = 0.5;
static const float StormBaseShade = 0.9;
static const float StormFoot = 0.08;
static const float StormFull = 0.3;
static const float StormSkin = 0.5;
static const float StormLumps = 0.55;
static const float StormCarveLight = 0.4;
static const float StormHeartWhole = 0.7;
static const float AnvilDownwind = 2500.0;
static const float StormWobble = 900.0;
static const float AnvilFeather = 0.45;
static const float AnvilCarve = 0.75;
static const float AnvilEdge = 2.5;
static const float TallBulgeSize = 3000.0;
static const float TallBulgeFrom = 0.04;
static const float TallBulgeFull = 0.15;
static const float TallBulge = 1700.0;
static const float TallBulgeTurns = 9.0;
static const float TallTaper = 0.6;
static const float TallSoftSide = 0.6;
static const float BaseCurl = 0.05;
static const float BaseSoft = 0.05;
static const float TowersBroad = 1.6;
static const float DeckHeavyFrom = 0.3;
static const float DeckHeavySharp = 2.4;
static const float DeckHeartWhole = 0.7;
static const float DeckThin = 0.8;
static const float DeckDense = 1.2;
static const float DeckSmooth = 0.75;
static const float DeckRough = 1.35;
static const float DeckLift = 0.02;
static const float DeckLiftShare = 0.4;
static const float DeckPush = 500.0;
static const float DeckWander = 5000.0;
static const float ScudFrom = 0.35;
static const float ScudFull = 0.8;
static const float ScudCover = 0.55;
static const float ScudDense = 1.2;
static const float ScudFarthest = 30000.0;
static float RagLow = 0.0, RagCotton = 1.0, ScudSlope = 5.0, RagBody = 1.0;

float StormSize(float dark)
{
    return saturate((dark - 0.45) / 0.5);
}

float StormSummit(float dark)
{
    return lerp(0.62, 0.92, StormSize(dark));
}

float4 RegionAt(float2 xz, float mip)
{
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    float beyond = RegionBeyond(uv);
    float4 here = SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, Smooth(uv, 128.0 / exp2(mip)), mip);
    [branch] if (beyond > 0.0) here = lerp(here, RegionMean(uv), beyond);
    return here;
}

float4 RegionWide(float2 xz)
{
    return RegionAt(xz, 2.0);
}

#include "CloudBakes.hlsl"

float DeckHeavyAt(float2 xz, float2 push)
{
    return saturate((HeavyAt(xz) * 0.65 + (push.x + 0.5) * 0.35 - DeckHeavyFrom) * DeckHeavySharp);
}

float ScudAt(float3 q, float h, float amount, float dist)
{
    if (amount < 0.02 || dist >= ScudFarthest) return 0.0;
    float profile = saturate(h / 0.3) * saturate((1.0 - h) / 0.3);
    float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / float3(1500.0, 600.0, 1500.0) + 0.23, 0).r * 0.6
            + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / 600.0 + 0.61, 0).r * 0.4;
    float fade = dist < 0.0 ? 1.0 : 1.0 - smoothstep(ScudFarthest * 0.5, ScudFarthest, dist);
    return saturate((n * profile - (1.0 - amount * ScudCover)) * ScudSlope) * ScudDense * fade;
}

static const float DeckFull = 0.3;
static const float UnderDeckLight = 0.12;
static const float DeckReach = 25000.0;
static const float DeckHazeDepth = 0.04;
static const int DeckNearSamples = 3;
static const int DeckFineSamples = 3;
static const float3 DeckGreyTint = float3(0.94, 1.0, 1.08);
static const float3 Luminance709 = float3(0.2126, 0.7152, 0.0722);
static const float DeckAlongTop = 0.4;
static const float DeckAlongFadeFrom = 0.25;
static const float DeckBaseFade = 400.0;
static const float DeckBelowLeast = 0.15;
static const float MurkShieldFull = 0.6;
static const float BreakSetFrom = -0.06, BreakSetTo = -0.02;
static const float BreakHighFrom = 0.3, BreakHighTo = 0.4;
static const float BreakLobe = 3.0;
static const float BreakUnderGlow = 1.0;
static const float BreakGlowThrough = 0.15;

float DeckOf(float4 here, float4 sheets)
{
    return saturate(max(max(here.b, here.a * 0.6), max(sheets.b * 0.8, sheets.a * 0.7)) / DeckFull);
}

float DeckAt(float2 xz)
{
    return DeckOf(RegionAt(xz, 1.0), Region2(xz));
}

float DeckAcross(float2 xz, float mip)
{
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    return DeckOf(SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, uv, mip), SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, uv, mip));
}

float DeckAlong(float3 d, out float under, out float near, out float beyond)
{
    under = 0.0;
    near = 0.0;
    beyond = 0.0;
    float level = length(d.xz);
    if (level < 1e-3 || d.y > DeckAlongTop) return 0.0;
    float2 way = d.xz / level;
    float rise = max(d.y, 0.0) / level;
    float shaded = 0.0, all = 0.0, below = 0.0, last = 0.0, farShaded = 0.0, farBelow = 0.0, thickest = 0.0, decks[6];
    [unroll] for (int j = 0; j < 6; j++)
    {
        decks[j] = DeckAcross(_WorldSpaceCameraPos.xz + way * (1500.0 * exp2(j)), max(j - DeckFineSamples + 1, 1));
        thickest = max(thickest, decks[j]);
    }
    [branch] if (thickest <= 0.0) return 0.0;
    [unroll] for (int k = 0; k < 6; k++)
    {
        float t = 1500.0 * exp2(k);
        float w = exp(-t / DeckReach) * (t - last);
        last = t;
        all += w;
        float height = _WorldSpaceCameraPos.y + rise * t + WorldDrop(t);
        float inside = saturate((_CloudBase - height) / DeckBaseFade);
        if (inside <= 0.0) continue;
        below += w * inside;
        float here = decks[k];
        shaded += w * inside * here;
        if (k < DeckNearSamples) near += here * inside / DeckNearSamples;
        else
        {
            farShaded += w * inside * here;
            farBelow += w * inside;
        }
    }
    float fade = 1.0 - smoothstep(DeckAlongFadeFrom, DeckAlongTop, d.y);
    beyond = farShaded / max(farBelow, 1e-4);
    shaded -= farShaded * (1.0 - saturate(near));
    under = shaded / max(below, DeckBelowLeast * all) * fade;
    near *= fade;
    return shaded / all * fade;
}

static const float RegionTexel = 937.5;

float DeckAcrossTheDisc(float2 xz, float wide)
{
    if (_DuskSteady < 0.5) return DeckAt(xz);
    float mip = clamp(log2(max(wide / RegionTexel, 1.0)), 1.0, 5.0);
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    float4 sheets = Region2(xz);
    [branch] if (mip > 1.0) sheets = lerp(SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, saturate(uv), mip - 1.0), sheets, RegionBeyond(uv));
    return DeckOf(RegionAt(xz, mip), sheets);
}

float DeckTowardSun(float3 sun)
{
    float level = length(sun.xz);
    if (level < 1e-3) return DeckAt(_WorldSpaceCameraPos.xz);
    float2 way = sun.xz / level;
    float rise = max(sun.y / level, 0.02);
    float deck = 0.0;
    [loop] for (int k = 0; k < 3; k++)
    {
        float t = clamp((_CloudBase + 1000.0 * k - _WorldSpaceCameraPos.y) / rise, 0.0, SunWayFarthest);
        deck += DeckAcrossTheDisc(_WorldSpaceCameraPos.xz + way * t, t * SunSetsWide / rise);
    }
    return deck / 3.0;
}

float SunBreaksThrough(float3 sun, bool shutAsked, out float shut)
{
    shut = 0.0;
    float low = GlowLeaves() * smoothstep(BreakSetFrom, BreakSetTo, sun.y) * (1.0 - smoothstep(BreakHighFrom, BreakHighTo, sun.y)), overhead = 0.0;
    [branch] if (low > 0.0 && _SunDisc >= 0.5 && !SeaOfCloudSeen()) overhead = DeckAt(_WorldSpaceCameraPos.xz);
    [branch] if (shutAsked || overhead > 0.0) shut = DeckTowardSun(sun);
    return overhead > 0.0 ? low * overhead * (1.0 - shut) * (1.0 - saturate(_StormMurk / MurkShieldFull)) : 0.0;
}

float TowardSunLobe(float3 d, float3 sun)
{
    float2 a = d.xz / max(length(d.xz), 1e-4), b = sun.xz / max(length(sun.xz), 1e-4);
    return pow(saturate(0.5 + 0.5 * dot(a, b)), BreakLobe);
}

float3 DeckGrey(float3 air)
{
    float3 grey = dot(_HorizonColor, Luminance709) * UnderDeckLight * DeckGreyTint;
    return lerp(grey * min(1.0, dot(air, Luminance709) / max(dot(grey, Luminance709), 1e-6)), air, GlowKeptUnderDeck * _Afterglow.x * (1.0 - saturate(_StormMurk)));
}

float3 ShadedByDeck(float3 c, float deck)
{
    return deck > 0.0 ? lerp(c, DeckGrey(c), deck) : c;
}

float3 HazeUnderDeck(float3 seen, float3 d, float3 atmos, float near)
{
    if (near <= 0.0) return seen;
    float far = DeckHazeDepth * near / max(d.y, 0.005);
    return lerp(DeckGrey(atmos), seen, exp(-far * far));
}

struct DeckOnRay
{
    float deck, breaks, shut;
};

float3 UnderDeck(float3 d, float3 air, float3 sun, bool shutAsked, out DeckOnRay seen)
{
    float under, near, beyond;
    seen.deck = DeckAlong(d, under, near, beyond);
    seen.breaks = SunBreaksThrough(sun, shutAsked, seen.shut);
    return ShadedByDeck(air, under * (1.0 - seen.breaks * TowardSunLobe(d, sun) * (1.0 - beyond)));
}

static bool LandClose = false;

float LandAt(float2 xz)
{
    float land = 0.0;
    [branch] if (!LandClose) return land;
    for (int isle = 0; isle < 4; isle++)
    {
        float2 off = xz - _CloudLand4[isle].xy;
        float within = saturate(1.0 - dot(off, off) * _CloudLand4[isle].z);
        land = max(land, _CloudLand4[isle].w * within * within);
    }
    return land;
}

float StormKept(float2 xz);

float NearStormTower(float4 wide)
{
    return smoothstep(0.02, 0.22, wide.g) * smoothstep(0.05, 0.3, wide.b);
}

float Anvil(float3 q, float layer, float2 at, bool fine)
{
    if (layer < 0.5) return 0.0;
    float4 wide = RegionWide(at - _CloudWindDir * AnvilDownwind);
    float summit = StormSummit(wide.b);
    float band = saturate((layer - summit + 0.1) / 0.04) * saturate((summit + 0.03 - layer) / 0.07);
    if (band <= 0.0) return 0.0;
    float amount = NearStormTower(wide) * band;
    if (amount < 0.05) return 0.0;
    amount *= StormKept(at);
    float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / float3(8000.0, 4000.0, 8000.0) + 0.4, 0).r;
    if (fine)
        n = n * (1.0 - AnvilFeather) + (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 1500.0 + 0.7, 0).r * 0.6
             + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / 600.0 + 0.2, 0).r * 0.4) * AnvilFeather;
    return saturate((amount - AnvilCarve * (1.0 - n) - 0.03) * AnvilEdge);
}

#include "HeapShapes.hlsl"

#include "BrokenOvercast.hlsl"

#include "StormAfar.hlsl"
#include "StormBody.hlsl"
#ifdef SKY_STORM_ALOFT
#include "StormAloft.hlsl"
#endif

#include "HeapsDensity.hlsl"

#include "PlainHeaps.hlsl"

bool CastClearsAll(float2 at, float clears, bool light, out float storm)
{
    float2 uv = (at + HeapWander.xy * 9000.0 - _CloudRegionRect.xy) * _CloudRegionRect.z;
    float3 here = SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, uv, 0).gba;
    float over = here.z * (1.0 - HeapsSplit());
    storm = over * 0.5;
    return max(here.x, here.y) <= 0.0 && over <= FairSheetFrom && 2.0 * (light ? CottonLightDense : 1.0) * (1.0 + 1.5 * storm) <= clears;
}
#ifdef SKY_MOUNTAIN
#define Density DensityWithNoMountain
#endif

float Density(float3 p, float dist, out float local, out float storm)
{
    CastHere = 0.0;
    float whole = CastWholeNow, cast = CastShareNow;
    [branch] if (_CloudFluff > 0.0 && !CastKnown) cast = CastShare(p.xz, whole);
    CastOver = cast;
    float heaps = 0.0;
    local = 0.0;
    storm = 0.0;
    float layer, sheets = 0.0;
    float2 leant;
    float3 placed = PlainPlace(p, layer, leant);
    [branch] if (SheetAlone || (cast < 1.0 && !(PlainHere && dist < 0.0 && !TuftsShade) && p.y >= SheetFrom && p.y <= SheetTo))
        sheets = MidLayer(p, SheetAlone ? SheetPlace(p.xz) : placed, MarchLod(p, dist, MidLayerTexel));
    if (SheetAlone) return sheets;
#ifdef SKY_STORM_ALOFT
    StormHere tower = (StormHere)0;
    tower.kept = 1.0;
    [branch] if (_CloudFluff > 0.0) tower = StormAloftAt(p, dist);
    AloftKept = tower.kept;
#endif
    [branch] if (HeapsClear && sheets <= 0.0)
    {
        local = 1.0;
    }
    else
    {
        bool castAlone = cast >= 1.0;
        [branch] if (_CloudFluff > 0.0 && !castAlone) HeapWander = SAMPLE_TEXTURE2D_LOD(_CloudWander, sampler_CloudFoot, placed.xz / WanderSpan, 0);
        [branch] if (!castAlone && cast >= CastAlone) castAlone = CastClearsAll(p.xz - leant, CastClears * smoothstep(0.4, 1.0, cast), dist < 0.0, storm);
        FairFound = false;
        local = castAlone && cast < 1.0 ? 1.0 : 0.0;
        [branch] if (!castAlone)
        {
            [branch] if (_CloudFluff > 0.0 && layer >= 0.0 && layer <= 1.0) HeapField = PlainField(layer, placed, HeapWander);
            [branch] if (!PlainHere) heaps = HeapsDensity(p, dist, sheets, local, storm);
            float2 bodyIs = float2(local, storm);
            float bodyThick = heaps;
            [branch] if (PlainHere || FairFound) heaps = PlainHeaps(p, dist, sheets, local, storm);
            [flatten] if (FairFound && bodyThick > heaps)
            {
                heaps = bodyThick;
                local = bodyIs.x;
                storm = bodyIs.y;
            }
            heaps = max(heaps - CastClears * smoothstep(0.4, 1.0, cast), 0.0);
        }
#ifdef SKY_STORM_ALOFT
        [flatten] if (tower.thick > heaps)
        {
            heaps = tower.thick;
            local = tower.local;
            storm = tower.storm;
        }
#endif
        [branch] if (cast > 0.0 && p.y > _CloudBase)
        {
            float castLocal = 1.0, sheet = CastDensity(p, placed, dist, whole - CastGathers * (1.0 - cast), castLocal);
            CastHere = sheet > 0.0 ? sheet / (sheet + heaps) : 0.0;
            local = heaps + sheet > 0.0 ? lerp(local, castLocal, CastHere) : cast < 1.0 ? min(local, castLocal) : castLocal;
            heaps += sheet;
        }
    }
    return heaps;
}

#ifdef SKY_MOUNTAIN
#undef Density
float Density(float3 p, float dist, out float local, out float storm)
{
    LidHere = LidShare(p.xz);
    local = 1.0;
    storm = 0.0;
    CastHere = 0.0;
    CastOver = CastShareNow;
    float own = 0.0, mountain = MountainThick(p, dist);
    [branch] if (p.y >= _CloudBase) own = DensityWithNoMountain(p, dist, local, storm);
    [flatten] if (mountain > own)
    {
        local = MountainLocal(p);
        storm = 0.0;
        CastHere = SeaOfCloudSeen() ? 0.0 : CastOver;
    }
    return max(own, mountain);
}
#endif

float LandTops(float3 p)
{
    float layer = saturate((p.y - _CloudBase) / (_CloudTop - _CloudBase));
    float2 lean = _CloudWindDir * layer * 2500.0;
    float land = 0.0;
    for (int isle = 0; isle < 4; isle++)
    {
        float2 off = p.xz - lean - _CloudLand4[isle].xy;
        float apart = max(length(off) - 360.0 - TallBulge * 0.5, 0.0);
        float within = saturate(1.0 - apart * apart * _CloudLand4[isle].z);
        land = max(land, _CloudLand4[isle].w * within * within);
    }
    return land > 0.0 ? _CloudBase + 0.6 * smoothstep(0.0, 0.8, land) * (_CloudTop - _CloudBase) + 100.0 : 0.0;
}

#include "ClearAir.hlsl"
#ifdef SKY_MOUNTAIN
#include "MountainRain.hlsl"
#endif

bool AboveEveryCloud(float3 p)
{
    ClearAir air = OverHead(p);
    [branch] if (air.room <= 0.0 && (_CloudFluff <= 0.0 || CastKnown)) air = BetweenHeaps(p, air);
    return air.room > 0.0;
}

bool NoRainSheetRound(float2 xz)
{
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    return SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, uv, RoundMip).b <= 0.0;
}

static const float LandCloudLeans = 1300.0;
static const float LightReaches = 3100.0, LightBareMip = 2.0;

bool LightMeetsOnlyHeaps(float3 p, float3 sun)
{
    float reach = LightReaches * length(sun.xz);
    float2 middle = p.xz + sun.xz * (LightReaches * 0.5), uv = (middle - _CloudRegionRect.xy) * _CloudRegionRect.z;
    bool bare = !BodiesMarched || length(p.xz - StormsAskedAt) < StormsClearFor - reach || length(p - BodyAskedAt) < BodyClearFor - LightReaches;
    [branch] if (bare && LandClose)
    {
        float4 x = p.x - LANDS(x), z = p.z - LANDS(y), kept = rsqrt(max(LANDS(z), 1e-12)) + reach + LandCloudLeans;
        bare = !any(LANDS(w) > 0.0 && x * x + z * z < kept * kept);
    }
    [branch] if (bare && !MapBare) bare = dot(SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, uv, LightBareMip).gb, 1.0)
        + SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, uv, LightBareMip).b <= 0.0;
    return bare;
}

#include "FarHeaps.hlsl"

struct TowardLight
{
    int samples;
    bool plain, ownAir, farHeap;
    float2 damp;
    float3 way;
    float reach, across, step, gone, weight, reachKept, lit, least, depth;
};

TowardLight LightAsked(int samples, bool far, bool farHeap, float3 d, float3 sun, float mu)
{
    TowardLight a;
    a.way = 0.0;
    a.reach = 0.0;
    a.across = 0.0;
    [branch] if (farHeap)
    {
        a.way = FarHeapWay(d, sun, mu, a.reach, a.across);
        samples = 3;
    }
    a.samples = samples;
    a.farHeap = farHeap;
    a.plain = PlainHere;
    a.ownAir = !far;
    a.damp = PlainAir;
    a.step = samples >= 6 ? 60.0 : 60.0 * 3.61 * 1.9;
    a.gone = 0.0;
    a.weight = 1.0;
    a.lit = 0.0;
    a.least = 1.0;
    a.depth = 0.0;
    float modelled = max(saturate(_CloudSea), saturate(_CloudFluff));
    a.reachKept = modelled > 0.0 ? lerp(1.0, SeaReachKept, modelled * (1.0 - smoothstep(0.08, 0.35, LightStands(sun)))) : 1.0;
    return a;
}

float3 LightSample(inout TowardLight a, float3 p, float3 d, float3 sun, int j)
{
    a.gone += a.step;
    float3 which = float3(j == 0, j == 1, j == 2);
    return a.farHeap ? p + d * (dot(FarHeapInside, which) * lerp(1.0, FarHeapInsideAcross, a.across)) + a.way * (dot(FarHeapReach, which) * a.reach) : p + sun * a.gone;
}

void LightMet(inout TowardLight a, float dens, int j)
{
    float clear = exp(-FarHeapDense * dens);
    a.lit += dot(FarHeapWeights, float3(j == 0, j == 1, j == 2)) * clear;
    a.least = min(a.least, clear);
    a.depth += dens * a.step * a.weight;
    a.step *= 1.9;
    a.weight *= a.reachKept;
}

float LightLeft(TowardLight a)
{
    return a.farHeap ? lerp(a.lit, a.least, FarHeapFoldsDark * (1.0 - a.across)) : a.depth * _CloudDensity;
}

float DensityAlone(float3 p, bool lumpy, bool sheet = false)
{
    float l, s;
    bool above = false;
    SheetAlone = sheet;
    [branch] if (!sheet) above = AboveEveryCloud(p);
    PlainLumpy = lumpy;
    PlainOwnAir = true;
    float dens = 0.0;
    [branch] if (!above) dens = Density(p, -1.0, l, s);
    PlainLumpy = true;
    PlainOwnAir = false;
    PlainHere = false;
    SheetAlone = false;
    return dens;
}

float3 FlashInCloud(float depth, float away)
{
    float od = depth * away / 3.0 * _CloudDensity;
    return _FlashColor.rgb * FlashGain * exp(-away / FlashReach) / (1.0 + FlashThrough * od);
}

static const float HazeLessHigh = 0.6;
static const float MurkSun = 0.9;
static const float MurkSkyLight = 0.3;
static const float StormShadeDepth = 0.75;
static const float RainShaft = 2.5;
static const float NearLookBeyond = 5.0, NearLooksTill = 35.0, NearStep = 10.0, NearStepGrows = 0.25, NearLightLeast = 0.2;
static const int NearLeft = 0, NearAsked = 1, NearMet = 2, NearKnown = 3;
static const float RainShaftGrey = 0.35;
static const float RainRagged = 700.0, RainRaggedWide = 3000.0;
static const float RainHazeFrom = 12000.0;
static const float RainHazeTo = 50000.0;
static const float HazeHighFrom = 2500.0;
static const float HazeHighTo = 9000.0;
#ifdef SKY_MOUNTAIN
#define FarBandFrom _MountainLid.w
#else
static const float FarBandFrom = 60000.0;
#endif
static const int FarBandStrides = 10;
static const int FarBandSunSamples = 1;

float StormShadeBelow(float y)
{
#ifdef SKY_STORM_ALOFT
    return 0.0;
#endif
    return 1.0 - smoothstep(_CloudBase + 2000.0, _CloudBase + 6000.0, y);
}

float RaysShown(float3 sun)
{
    if (_SunDisc < 0.5) return 0.0;
    return smoothstep(-0.1, -0.04, sun.y) * (1.0 - smoothstep(0.26, 0.34, sun.y));
}

#include "MoonSilver.hlsl"
#include "Starlight.hlsl"

float3 FarCloudMeltsInto(float3 d, float3 behind, float3 own, float deck)
{
    float3 glow = NightGlowAt(d);
    if (glow.r + glow.g + glow.b <= 0.0) return behind;
    return lerp(SilverSky(d, normalize(_SunDirection), behind + glow), own, deck * saturate(_Night.x));
}

static const float CloudSeenNowhere = 1.0e7;
static float CloudHazed = 0.0;
static float CloudSeenAt = CloudSeenNowhere;

#include "CloudGold.hlsl"
#include "HighSun.hlsl"

static const float SeaValleyDark = 0.35, SeaValleyRise = 1.6, SeaValleyHeight = 1400.0;
static const float NoonShadeEnough = FluffNoonDeepest / (1.0 + FluffShade);
static const float RimBodyKept = 0.3, RimDeepens = 2.5, RimThroughHaze = 0.85, RimWholeFrom = 0.5;

float RimComesIn()
{
    return smoothstep(0.0, RimWholeFrom, _CloudRim.x);
}

float HeapSunlit(float od, float body, float kept, float gilded)
{
    return max(exp(-od), lerp(0.65, FluffFloor, saturate(_CloudFluff)) * exp(-0.22 * od) * body * kept * gilded);
}

float4 Clouds(float3 d, float3 sun, float2 pixel, float jitter, float3 behind, float deckSeen, float breaks)
{
    CloudSeenAt = CloudSeenNowhere;
#ifdef SKY_MOUNTAIN
    if (UnderTheHorizon(d) && !CloudsSeenBeneath()) return float4(0, 0, 0, 1);
    WithinBelt = EyeWithinBelt();
    WithinLit = 0.0;
    [branch] if (WithinBelt > 0.0) WithinLit = LitWithin(d, sun, SunAt(_WorldSpaceCameraPos.y, sun));
#else
    if (UnderTheHorizon(d) && !SeaOfCloudSeen()) return float4(0, 0, 0, 1);
#endif
    float3 camera = _WorldSpaceCameraPos;
    float3 o = float3(0.0, Earth + camera.y, 0.0);
    float start, end;
    if (!CloudLayerAlong(o, d, start, end)) return float4(0, 0, 0, 1);
    RagLow = RagAt(sun);
    RagCotton = lerp(1.0, RagHeap, RagLow);
    RagBody = lerp(1.0, RagBodyWide, RagLow);
    ScudSlope = lerp(5.0, RagScud, RagLow);
    float duskSoft = 0.0;
    [branch] if (RagLow > 0.0) duskSoft = RagLow * max(smoothstep(0.0, DuskWhole, _Afterglow.x), smoothstep(RagGreyFrom, RagGreyWhole, _SkyHere.z));
    float scale = lerp(1.0, RagStride, duskSoft) / max(_CloudStepScale, 0.1);
    float ds = clamp(25.0 + start * 0.006, 25.0, 400.0) * scale;
    float farFrom = max(start, FarBandFrom);
    float farStride = max(end - farFrom, 0.0) / FarBandStrides;
    bool inFarBand = start >= FarBandFrom;
#ifdef SKY_MOUNTAIN
    float t = inFarBand ? farFrom + farStride * jitter : start + MountainStep(start, ds) * jitter;
#else
    float t = inFarBand ? farFrom + farStride * jitter : start + min(ds * EmptyStride, EmptyStrideMost) * jitter;
#endif

    float stands = LightStands(sun), mu = dot(d, sun), front = FacesTheSun(mu);
    float phase = lerp(Phase(mu, -0.15), Phase(mu, 0.7), 0.45);
    float body = lerp(1.0, LowSunBody, RaysShown(sun)), beside = HighSunBeside(mu, sun), held = HighSunHeld(phase, sun), into = HighSunIntoHeart(mu, sun), glare = HighSunGlare(behind) * beside;
    float rim = _CloudRim.x * GlowLeaves() * smoothstep(0.2, 0.9, mu);
    float rimLobe = rim > 0.0 ? RimComesIn() * GlowLeaves() * _CloudRim.z * Phase(mu, _CloudRim.y) * smoothstep(0.2, 0.5, mu) : 0.0;
    float3 underGlow = breaks > 0.0 ? SunAt(0.0, sun) * BreakUnderGlow * breaks * lerp(1.0, phase, 0.5) : 0.0;
    float3 lightFrom = sun;
    float lightLeast = _CloudFluff > 0.0 ? LightLeastSoft : LightLeast;
    lightLeast = lerp(lightLeast, RagLightLeast, duskSoft);
    [branch] if (_Afterglow.x > 0.0) lightFrom = GlowWay(sun);
    GlowRound around = (GlowRound)0;
    [branch] if (_Afterglow.x > 0.0 && SeaOfCloudSeen())
    {
        around = GlowAllRound(d, sun);
        behind = lerp(behind, around.edge, GlowSkyShare());
    }
    float transmit = 1.0;
    float3 light = 0.0;
    float weighted = 0.0, weight = 0.0, high = 0.0;
    float3 rimSeen = 0.0;
    int empty = EmptyBeforeStriding;
    float castSeen = 0.0, castTill = -1.0, floorKept = 0.0, stormSeen = 0.0;
    float3 roundFrom = 0.0, roundTo = 0.0, lightLast = 0.0, rimLast = 0.0;
    float4 castFrom = 0.0, castTo = 0.0;
    float2 stormsFrom = 0.0, stormsTo = 0.0;
    bool lit = false, bodyLit = false;
    float2 landAlong = LandAlongRay(d, camera);
    CastKnown = _CloudFluff > 0.0;
    MapBare = false;
    BodiesMarched = AnyBodyMarched();
    bool highSun = _CloudFluff >= 1.0 && stands >= 0.7 && max(max(_CloudGold.x, _Afterglow.x), max(rim, Silver)) <= 0.0;
    CastShareNow = 0.0;
    CastWholeNow = 0.0;
    CastNowhere = true;
    CastEverywhere = false;
    float stop = min(end, RoofLeft(o, d));
#ifdef CLOUDS_BEFORE_LAND
    stop = min(stop, LandStop);
    CloudBegins = -1.0;
    CloudEnds = 0.0;
#endif
#ifdef SKY_MOUNTAIN
    float solid = stop;
    [flatten] if (WithinBelt >= 1.0) stop = min(stop, WithinGone);
#endif
    float looksHere = SeaOfCloudSeen() ? LooksFromAbove : lerp(1.0, LooksNearBase, smoothstep(LooksRiseFrom, 1.0, camera.y / _CloudBase));
    float unasked = t, reckonedTo = start, shareLit = lightLeast;
    int near = !inFarBand && start < NearLooksTill ? NearAsked : NearLeft;
    t = near == NearAsked ? start : t;
    float looked = 0.0, scaleFresh = scale, scaleTired = scale, looksMost = _CloudStepsMost * looksHere;
    [loop] for (int i = 0; i < MarchTurns; i++)
    {
        if (!inFarBand && t > FarBandFrom && end > FarBandFrom)
        {
            inFarBand = true;
            t = farFrom + farStride * jitter;
        }
        if (t > stop || transmit < MarchEnds) break;
        [branch] if (_CloudStepsMost > 0.0)
        {
            if (looked >= looksMost)
            {
                bool within = empty == 0 && weight > 0.0;
                light *= within ? 1.0 / max(1.0 - transmit, 1e-4) : 1.0;
                rimSeen *= within ? 1.0 / max(1.0 - transmit, 1e-4) : 1.0;
                transmit = within ? 0.0 : transmit;
                break;
            }
        }
        float turnsLeft = MarchTurns - TurnsSpared - i;
        [branch] if (_CloudStepsMost > 0.0) turnsLeft = min(turnsLeft, 1.0 + max(looksMost - looked - FarBandStrides - 1.0, 0.0) * max(i, 1) / max(looked, 1.0));
        scale = max(scaleTired, HurriedScale(t, min(stop, FarBandFrom), max(turnsLeft, 1.0), scaleTired));
        ds = inFarBand ? farStride : StepAt(t, scale);
        float stride = StrideAt(ds, inFarBand, empty, jitter, i), reckoned = ds;
        [branch] if (near != NearLeft)
        {
            [branch] if (near == NearMet)
            {
                float nearStep = NearStep + NearStepGrows * (t - start);
                near = nearStep < ds ? NearMet : NearLeft;
                shareLit = near == NearMet ? NearLightLeast : lightLeast;
                ds = min(nearStep, ds);
                stride = ds;
                reckoned = t + ds * 0.5 - reckonedTo;
                reckonedTo = t + ds * 0.5;
            }
            else if (near == NearAsked && t > start + NearLooksTill)
            {
                near = NearKnown;
                castTill = -1.0;
                looked = 0.0;
                empty = EmptyBeforeStriding;
                t = unasked;
                i = 0;
                ds = StepAt(t, scale);
                stride = StrideAt(ds, inFarBand, empty, jitter, i);
            }
            else if (near == NearAsked) stride = ds + NearLookBeyond;
        }
        float3 p = AlongRay(o, d, camera, t);
        LandAlongAt(t, landAlong);
        ClearAir air = OverHead(p);
        bool plain = PlainHere;
        HeapsClear = false;
        [branch] if (CastKnown && t > castTill)
        {
            bool follows = castTill > 0.0 && t < castTill + CastShareEvery;
            float asksFrom = follows ? castTill : t;
#ifdef SKY_NO_STRIPES
            castTill = follows ? castTill + CastShareEvery : max(t - CastShareEvery * jitter, 1.0);
#else
            castTill = follows ? castTill + CastShareEvery : t;
#endif
            castFrom = castTo;
            stormsFrom = stormsTo;
            roundFrom = roundTo;
            castTo = CastAsked(camera.xz + d.xz * castTill, stormsTo);
            roundTo = float3(DampRound, OpensHere, GreyRound);
            castFrom = follows ? castFrom : castTo;
            stormsFrom = follows ? stormsFrom : stormsTo;
            roundFrom = follows ? roundFrom : roundTo;
            float4 castLess = min(castFrom, castTo), castMore = max(castFrom, castTo);
            CastNowhere = CastNone(castLess, castMore) || max(stormsFrom.x, stormsTo.x) <= 0.0;
            CastEverywhere = CastAll(castLess, castMore) && min(stormsFrom.x, stormsTo.x) >= 1.0;
            CastShareNow = CastEverywhere ? 1.0 : 0.0;
            CastWholeNow = 0.0;
            MapBare = max(stormsFrom.y, stormsTo.y) <= 0.0;
            [branch] if (MapBare) MapBare = NoRainSheetRound(camera.xz + d.xz * ((asksFrom + castTill) * 0.5));
        }
        float castAlong = saturate(1.0 - (castTill - t) / CastShareEvery);
        RoundIs(CastKnown ? lerp(roundFrom, roundTo, castAlong) : 0.0);
        [branch] if (near == NearKnown)
        {
            near = t < start + NearLooksTill ? NearKnown : NearLeft;
            air.room = near == NearKnown ? AnyRoom : air.room;
        }
        [branch] if (air.room <= 0.0) air = BetweenHeaps(p, air);
        [branch] if (air.room > 0.0)
        {
            [branch] if (near == NearAsked || near == NearKnown)
            {
                t += stride;
                empty++;
            }
            else
            {
                near = NearLeft;
                shareLit = lightLeast;
                float clearTill = ClearTill(p, o, d, t, air, landAlong);
                bool reckoned = clearTill > t;
                [loop] while (true)
                {
                    t += stride;
                    empty++;
                    if (i >= MarchTurns - 1 || t > stop || (!inFarBand && t > FarBandFrom && end > FarBandFrom)) break;
                    ds = inFarBand ? farStride : StepAt(t, scale);
                    stride = StrideAt(ds, inFarBand, empty, jitter, i + 1);
                    if (CastKnown && air.asked && t > castTill) break;
                    [branch] if (reckoned)
                    {
                        if (t > clearTill) break;
                    }
                    else
                    {
                        LandAlongAt(t, landAlong);
                        if (!StillClear(AlongRay(o, d, camera, t), air)) break;
                    }
                    i++;
                }
            }
            continue;
        }
        [branch] if (!CastNowhere)
        {
            CastShareNow = CastShareOf(castFrom, castTo - castFrom, castAlong, CastWholeNow);
            [branch] if (min(stormsFrom.x, stormsTo.x) < 1.0 && CastShareNow > 0.0) CastShareNow *= stormsFrom.x == stormsTo.x ? stormsTo.x : StormKept(p.xz);
        }
        looked++;
        [branch] if (_CloudStepsMost > 0.0)
        {
            float tired = max(looked / looksMost * 2.0 - 1.0, 0.0);
            scaleTired = scaleFresh * (1.0 + TiredSteps * tired * tired);
        }
        float local = 0.0, storm = 0.0, dens = 0.0, tr = 1.0, share = 0.0, cast = 0.0, castWay = 0.0, floorHere = 0.0, flashDepth = 0.0, flashAway = 0.0;
        float3 castSpot = 0.0, toFlash = 0.0;
        bool farHeap = false, shown = false;
        float shadeEnough = AnyHeight;
        int flashes = 0;
        TowardLight toward = (TowardLight)0;
        [loop] for (int asked = 0; asked <= toward.samples + flashes; asked++)
        {
            bool onRay = asked == 0, lighting = asked <= toward.samples, above = false;
            float3 at = p;
            [branch] if (!onRay)
            {
                if (lighting) at = LightSample(toward, p, d, lightFrom, asked - 1);
                else at = p + toFlash * ((asked - toward.samples - 0.5) / 3.0);
                [branch] if (lighting && toward.plain)
                {
                    PlainHere = true;
                    PlainAir = toward.damp;
                }
                else above = AboveEveryCloud(at);
                PlainOwnAir = lighting && toward.plain ? toward.ownAir : false;
            }
            float l = 0.0, s = 0.0, met = 0.0;
            [flatten] if (onRay) InBody = false;
            [branch] if (!above) met = Density(at, onRay ? t : -1.0, l, s);
            [branch] if (!onRay)
            {
                if (lighting)
                {
                    LightMet(toward, met, asked - 1);
                    if (toward.depth * _CloudDensity >= shadeEnough) break;
                }
                else flashDepth += met * lerp(1.0, StormFlashThick, saturate(_CloudFluff) * s);
                continue;
            }
            dens = met;
            local = l;
            storm = s;
            bool beside = dens > 0.001 || local < 1.0;
            if (beside && stride > ds)
            {
                bool met = near == NearAsked;
                near = met ? NearMet : near;
                castTill = met ? -1.0 : castTill;
                t = met ? start + NearStep * jitter : t - (stride - ds);
                empty = 0;
                break;
            }
            if (dens <= 0.001)
            {
                t += stride;
                empty = beside ? 0 : empty + 1;
                break;
            }
            empty = 0;
#ifdef CLOUDS_BEFORE_LAND
            tr = exp(-dens * _CloudDensity * min(ds, stop - t));
            CloudBegins = CloudBegins < 0.0 ? max(t - ds, 0.0) : CloudBegins;
            CloudEnds = min(t + ds, stop);
#else
            tr = exp(-dens * _CloudDensity * reckoned);
#endif
            share = transmit * (1.0 - tr);
            [branch] if (lit && share < (InBody && bodyLit ? BodyLightLeast : shareLit))
            {
                light += share * lightLast;
                rimSeen += share * rimLast;
                weighted += share * t;
                high += share * p.y;
                weight += share;
                transmit *= tr;
                t += ds;
                break;
            }
            shown = true;
            cast = SeaOfCloudSeen() ? 0.0 : CastHere * smoothstep(0.15, 0.4, stands);
            castWay = CastWay;
            castSpot = CastSpot;
            farHeap = FarHeapShare(t) * (1.0 - front) * (1.0 - storm) > frac(jitter + i * 0.618034);
            floorHere = SeaOfCloudSeen() ? CastHere * FloorShare() : 0.0;
            toward = LightAsked(inFarBand ? FarBandSunSamples : t < 20000.0 && duskSoft < 0.5 ? 6 : 3, t > FarOffTheMap, farHeap, d, lightFrom, mu);
#if defined(SKY_MOUNTAIN) || defined(SKY_STORM_ALOFT)
            TuftsShade = false;
#else
            TuftsShade = false;
            [branch] if (!toward.plain && FairFound) TuftsShade = LightMeetsOnlyHeaps(p, lightFrom);
            toward.plain = toward.plain || TuftsShade;
#endif
#ifndef SKY_STORM_ALOFT
            toFlash = FlashSource(p) - p;
            flashAway = length(toFlash);
            flashes = _FlashColor.r > 0.0 && flashAway <= FlashFarthest ? 3 : 0;
#endif
            shadeEnough = highSun && storm <= 0.0 && cast <= 0.0 && !farHeap && flashes == 0 ? NoonShadeEnough : AnyHeight;
        }
        [branch] if (!shown) continue;
        {
            float od = floorHere >= 1.0 ? 0.0 : LightLeft(toward);
            float farLit = od;
            float3 sunAtIt = SunAt(p.y, sun);
            od = farHeap ? 0.0 : od;
            float castOd = od;
            od *= 1.0 + FluffShade * saturate(_CloudFluff) * (1.0 - storm) * smoothstep(0.3, 1.5, od);
            [branch] if (_CloudFluff > 0.0) od = lerp(od, min(od, FluffNoonDeepest), saturate(_CloudFluff) * smoothstep(0.3, 0.7, stands) * (1.0 - storm));
            float lowFluff = _CloudFluff > 0.0 ? saturate(_CloudFluff) * (1.0 - storm) * (1.0 - smoothstep(0.1, 0.35, stands)) : 0.0;
            od *= 1.0 + FluffLowShade * lowFluff * smoothstep(0.15, 1.0, od);
            float kept = 1.0 - (1.0 - RimBodyKept) * rim * (1.0 - storm);
            [branch] if (rim > 0.0) od *= 1.0 + RimDeepens * rim * (1.0 - storm);
            float sunlit = HeapSunlit(od, body, kept, 1.0) * phase;
            float seep = (1.0 - exp(-0.5 * od)) / (1.0 + 0.35 * od) * 0.4;
            float shadeLocal = local;
            float3 seaFloor = 0.0, seaBurn = 0.0;
            [branch] if (_CloudSea > 0.0) shadeLocal = lerp(local, saturate((p.y - _CloudBase) / SeaValleyHeight), saturate(_CloudSea) * (1.0 - storm));
            float3 ambient = lerp(_AmbientBottom, _AmbientTop, saturate(shadeLocal * 1.2)) * lerp(1.0, (FluffHollow + (1.0 - FluffHollow) * saturate(shadeLocal * 1.5))
                * lerp(GatherBaseDark, 1.0, saturate(shadeLocal * 2.5)), saturate(_CloudFluff) * (1.0 - storm)) * lerp(1.0, 0.3, storm * StormShadeBelow(p.y))
                * (0.45 + 0.55 * exp(-lerp(0.04, 0.1, saturate(_CloudFluff)) * od)) * (p.y < 4000.0 ? lerp(0.5, 1.0, _SunDim) : 1.0) * (1.0 - MurkSkyLight * _StormMurk);
#ifdef SKY_STORM_ALOFT
            ambient += dot(sunAtIt, Luminance709) * _CloudLight * AloftBounce * _SunDisc * smoothstep(0.05, 0.3, stands) * saturate(storm * 4.0) * (1.0 - 0.6 * smoothstep(_CloudBase,
                _CloudBase + 7000.0, p.y));
#endif
            float modelled = max(saturate(_CloudSea), saturate(_CloudFluff));
            [branch] if (modelled > 0.0) ambient *= lerp(1.0, SeaValleyDark + (1.0 - SeaValleyDark) * saturate(shadeLocal * SeaValleyRise), modelled * (1.0 - storm));
            [branch] if (modelled > 0.0)
            {
                float lowSea = modelled * (1.0 - storm) * (1.0 - smoothstep(0.08, 0.35, stands));
                ambient *= lerp(1.0, SeaShadeLowSun, lowSea * (1.0 - saturate(shadeLocal * SeaValleyRise)));
                od *= (1.0 - SeaThinThrough * lowSea) * lerp(1.0, SeaFarShadowKept, lowSea * smoothstep(SeaFarFrom, SeaFarTo, t));
                float toward = pow(saturate(dot(d, sun)), SeaGlowFocus);
                sunlit = max(max(exp(-od), SeaSoftLit * exp(-SeaSoftFalls * od)), lerp(0.65, FluffFloor, saturate(_CloudFluff)) * exp(-0.22 * od) * body * kept) * phase
                    + SeaForwardGlow * toward * exp(-SeaGlowFalls * od) * lowSea;
                float skyward = saturate(shadeLocal * SeaValleyRise);
                seaBurn = dot(sunAtIt, Luminance709) * SeaBurnTint * _CloudLight * SeaBurn * lerp(1.0, CottonBurnKept, saturate(_CloudFluff))
                    * pow(saturate(dot(d, sun)), SeaBurnFocus) * exp(-SeaBurnFalls * od) * smoothstep(SeaBurnFrom, SeaBurnTo, t) * lowSea;
                seaFloor = (_AmbientTop * lerp(SeaShadeLowSun * SeaHollowDark, SeaShadeLowSun * SeaSkyCool, skyward) * SeaShadeFloor + sunAtIt * _CloudLight
                    * SeaBounce * float3(1.0, 0.8, 0.6) * exp(-SeaBounceFalls * od)) * lowSea;
            }
            float3 sunHere = sunAtIt;
            float gold = _CloudGold.x * (1.0 - smoothstep(GoldStormFrom, GoldStormGone, storm));
            [branch] if (gold > 0.0 && !plain) gold *= 1.0 - smoothstep(GoldStormyFrom, GoldStormyGone, RegionWide(p.xz).b);
            float skyKept = 1.0, lowLift = 1.0 - front * gold;
            [branch] if (gold > 0.0)
            {
                skyKept = lerp(1.0, lerp(_CloudGold.y, FrontSkyKept, front), gold);
                sunHere = Golden(sunHere, gold, front);
                ambient *= skyKept;
                sunlit = lerp(sunlit, lerp(HeapSunlit(od, body, kept, lerp(1.0, _CloudGold.y, gold)), GoldInFront(castOd), front) * phase, smoothstep(0.0, GoldTakesOver, gold));
            }
            [branch] if (_CloudFluff > 0.0)
            {
                float neutral = FluffTopWhite * saturate(_CloudFluff) * smoothstep(0.3, 0.7, stands) * (1.0 - storm);
                sunHere = lerp(sunHere, dot(sunHere, Luminance709), neutral);
                ambient = lerp(ambient, dot(ambient, Luminance709) * FluffShadeTint, neutral);
            }
            sunlit = HighSunLit(sunlit, held, castOd, into, glare);
            float rimHere = 0.0;
            [branch] if (rim > 0.0) { rimHere = rimLobe * exp(-_CloudRim.w * od) * (1.0 - storm) * (1.0 - floorHere); sunlit += rimHere; }
#ifdef SKY_STORM_ALOFT
            float3 flash = 0.0;
            [branch] if (_FlashColor.r > 0.0) flash = HeartsInCloud(p);
#else
            float3 flash = flashes > 0 ? FlashInCloud(flashDepth, flashAway) : 0.0;
#endif
            float3 l = sunHere * _CloudLight * (sunlit + seep * body * skyKept)
                * (1.0 - StormShadeDepth * storm * StormShadeBelow(p.y) * (1.0 - breaks)) * (1.0 - MurkSun * _StormMurk) + ambient + flash
                + underGlow * exp(-BreakGlowThrough * od) * saturate(1.0 - local * 3.0);
            [branch] if (modelled > 0.0) l += seaFloor * saturate(1.0 - dot(l, Luminance709) / max(dot(seaFloor, Luminance709) * 2.0, 1e-4));
            [branch] if (gold > 0.0) l = GoldHeld(l, gold, front);
            l += seaBurn;
            [branch] if (_CloudSea > 0.0)
            {
                float highSea = saturate(_CloudSea) * (1.0 - storm) * smoothstep(0.35, 0.6, stands);
                l *= lerp(1.0, lerp(SeaNoonHollow, SeaNoonCrown, saturate(shadeLocal * SeaValleyRise)), highSea);
            }
            [branch] if (_CloudFluff > 0.0)
            {
                float3 floorLight = _AmbientTop * FluffShadeFloor * saturate(_CloudFluff) * (1.0 - storm);
                l += floorLight * saturate(1.0 - dot(l, Luminance709) / max(dot(floorLight, Luminance709) * 3.0, 1e-4));
            }
            [branch] if (_CloudFluff > 0.0)
            {
                float graded = saturate(_CloudFluff) * (1.0 - storm);
                float3 baseTint = lerp(FluffBaseTint, FluffBaseLowTint, lowFluff);
                l *= lerp(1.0, lerp(baseTint, 1.0, smoothstep(0.0, FluffGradeTop, local)), graded);
            }
            [branch] if (_CloudFluff > 0.0) l *= 1.0 + GatherTopLift * saturate(_CloudFluff) * saturate(local * 1.6 - 0.5) * smoothstep(0.25, 0.6, stands) * (1.0 - storm);
            [branch] if (cast > 0.0)
            {
                float edgeLit = CastEdgeLit(castSpot, CastWholeNow - CastGathers * (1.0 - CastShareNow), sun);
                float3 shade = dot(_AmbientTop, Luminance709) * CastShade(p.xz + _CloudWind.xz + _CloudBy.xz, castOd, edgeLit);
                l = lerp(l, edgeLit * dot(sunHere, Luminance709) * _CloudLight * exp(-castOd * CastThrough) * max(phase * held, 0.8) * CastBurn
                    * lerp(CastBurnLeast, 1.0, castWay) / max(_SunDim, 0.5) * lerp(1.0, CastBurnFar, smoothstep(CastBurnFrom, CastBurnTo, t)) + shade, cast);
            }
#ifdef SKY_STORM_ALOFT
            float asFloor = 0.7 * saturate(storm * 4.0) * _SunDisc * smoothstep(-0.07, 0.0, sun.y) * (1.0 - smoothstep(0.02, 0.2, sun.y)) * (1.0 - smoothstep(_CloudBase + 600.0,
                _CloudBase + 4200.0, p.y));
            l = lerp(l, dot(l, Luminance709) * FootGilt, asFloor);
#endif
            float shaded = castOd, highIn = SeaOfCloudSeen() ? GlowHighIn(p.y) : local, silverIn = local;
            [branch] if (floorHere > 0.0)
            {
                float2 lean = _CloudWindDir * (p.y - _CloudBase) / (_CloudTop - _CloudBase) * 2500.0;
                float3 q = float3(p.x + _CloudWind.x + _CloudBy.x - lean.x, p.y - _CloudWind.y * 0.3, p.z + _CloudWind.z + _CloudBy.z - lean.y);
#ifdef SKY_STORM_ALOFT
                bool byFlash = _FlashColor.r > 0.0 && _Night.x > 0.5;
                FloorForm form = FloorSeen(q, p.y - _CloudBase, t, byFlash ? HeartWay(p) : lightFrom);
                [branch] if (_FlashColor.r > 0.0) flash = lerp(flash, HeartsOnFloor(p, FloorFlash(form), FloorGilt(form)), floorHere);
                l = lerp(l, FloorLight(form, sun) + flash, floorHere);
#else
                FloorForm form = FloorSeen(q, p.y - _CloudBase, t, lightFrom);
                l = lerp(l, FloorLight(form, sun) + flash * FloorFlash(form), floorHere);
#endif
                shaded = lerp(shaded, FloorShaded(form), floorHere);
                highIn = lerp(highIn, saturate(form.high + form.puff * 0.5), floorHere);
                silverIn = lerp(silverIn, form.high, floorHere);
            }
            float3 glowing = 0.0;
            [branch] if (_Afterglow.x > 0.0)
            {
                [branch] if (SeaOfCloudSeen()) glowing = GlowFromAbove(around, d, sun, p, t, exp(-shaded), saturate(highIn), storm) + flash;
                else glowing = GlowOnCloud(d, sun, p, t, shaded, highIn, storm) + flash;
                l = GlowComesIn(l, glowing);
            }
            [branch] if (Silver > 0.0)
            {
                float3 moonlight = sunAtIt * _CloudLight * (1.0 - StormShadeDepth * storm * StormShadeBelow(p.y));
                l = lerp(l, SilverCloud(mu, shaded, silverIn, dens, moonlight) * (SeaOfCloudSeen() ? 1.0 + SilverAloft * exp(-shaded) : 1.0), Silver);
#ifdef SKY_STORM_ALOFT
                l += flash * Silver;
#endif
            }
            [branch] if (_CloudFluff > 0.0) l *= 1.0 + HeapsLow * HeapsSplit() * LowSunHere(sun) * (1.0 - storm) * lowLift;
            [branch] if (_CloudFluff > 0.0) l = lerp(l, TowerHeld(l), TowerShare(p.y, storm, LightStands(sun)) * (1.0 - cast));
            [branch] if (_CloudFluff > 0.0) l = (l - flash) * (StormFolds >= 1.0 ? 1.0 : StormFolds * lerp(1.0, lerp(FoldsTint, 1.0, StormFolds), smoothstep(0.1, 0.4, stands))) + flash;
            castSeen = max(castSeen, cast);
            floorKept = max(floorKept, floorHere);
            stormSeen = max(stormSeen, storm);
            [branch] if (farHeap)
            {
                l = FarHeapLight(sunAtIt, mu, farLit);
                [branch] if (_Afterglow.x > 0.0) l = GlowComesIn(l, glowing);
                l = t > FarHeapMelted ? min(behind, FarHeapMeltHeld) : l;
                rimHere = 0.0;
            }
#ifdef SKY_MOUNTAIN
            l = lerp(l, WithinLit, WithinBelt);
#endif
            lit = _CloudFluff > 0.0;
            bodyLit = InBody;
            lightLast = l;
            rimLast = rim > 0.0 ? sunHere * _CloudLight * rimHere : 0.0;
#ifdef SKY_STORM_ALOFT
            [flatten] if (rim <= 0.0) rimLast = flash;
#endif
            light += share * l;
            rimSeen += share * rimLast;
            weighted += share * t;
            high += share * p.y;
            weight += share;
            transmit *= tr;
        }
        t += ds;
    }
#ifdef SKY_MOUNTAIN
    [branch] if (WithinBelt > 0.0)
    {
        float gone = transmit * WithinBelt * smoothstep(WithinSees, WithinGone, solid);
        light += gone * WithinLit;
        weighted += gone * WithinGone;
        high += gone * camera.y;
        weight += gone;
        transmit -= gone;
    }
#endif
    MapBare = false;
    CastKnown = false;
    HeapsClear = false;
    PlainHere = false;
    LandHere = true;
    float far = weight > 0.0 ? weighted / weight : start;
    CloudSeenAt = far;
    float height = weight > 0.0 ? high / weight : _CloudBase;
    float haze = smoothstep(12000.0, 58000.0, far) * 0.92 * (1.0 - HazeLessHigh * smoothstep(HazeHighFrom, HazeHighTo, height));
    [branch] if (_CloudSea > 0.0) haze *= lerp(1.0, SeaHazeKept, saturate(_CloudSea) * smoothstep(_CloudBase + 800.0, _CloudBase + 3000.0, height));
    [branch] if (_Afterglow.x > 0.0) haze = GlowHaze(haze, far);
    haze = lerp(haze, smoothstep(CastMeltsFrom, CastMeltsTo, far), castSeen);
    haze = max(haze, floorKept * FloorMelts * smoothstep(FloorMeltsFrom, FloorMeltsTo, far));
    [branch] if (_CloudFluff > 0.0 && _StormAfarWay.w > 0.0)
    {
        haze = max(haze, stormSeen * (1.0 - smoothstep(0.8, 0.99, mu)) * (1.0 - exp(-far / StormAirAway * exp(-max(height, 0.0) / StormAirHigh))));
        behind *= lerp(1.0, min(1.0, FarHeapMeltHeld / max(max(behind.r, max(behind.g, behind.b)), 1e-4)), saturate(stormSeen * 2.0));
    }
    float farShare = FarHeapShare(far);
    haze = lerp(haze, lerp(haze * FarHeapHazeKept, 1.0, smoothstep(FarHeapMeltsFrom, FarHeapMelted, far)), farShare);
    float melted = MeltedOnTheLine(far, height, stormSeen);
    haze = lerp(haze, 1.0, melted);
    CloudHazed = haze;
    float airOnly = saturate((FarHeapAir(far) * AgainstALowSun() - haze) / max(1.0 - haze, 1e-3));
    float3 airBefore = behind * min(1.0, FarHeapMeltHeld / max(max(behind.r, max(behind.g, behind.b)), 1e-4));
    behind *= lerp(1.0, min(1.0, FarHeapMeltHeld * lerp(1.0, FarHeapDiscHeld, smoothstep(FarHeapDiscFrom, FarHeapDiscTo, mu)) / max(max(behind.r, max(behind.g, behind.b)), 1e-4)), farShare);
    [branch] if (_Afterglow.x > 0.0) behind = GlowMelts(behind, haze);
    float3 own = light / max(1.0 - transmit, 1e-4);
    light = lerp(light, FarCloudMeltsInto(d, behind * lerp(1.0, CastStrip, castSeen), own, deckSeen) * (1.0 - transmit), haze);
    [branch] if (rim > 0.0) light += rimSeen * haze * RimThroughHaze * (1.0 - farShare) * (1.0 - melted);
    [branch] if (beside > 0.0) light += dot(SunAt(height, sun), Luminance709) * _CloudLight * HighSunThrough(saturate((transmit - MarchEnds) / (1.0 - MarchEnds)), phase) * beside * (1.0 - haze);
#ifdef SKY_STORM_ALOFT
    float3 struck = rim > 0.0 ? 0.0 : rimSeen * (1.0 - haze);
    light = max(light - struck, 0.0);
#endif
    [branch] if (StarlitShare() > 0.0) light = Starlit(light / max(1.0 - transmit, 1e-4), behind + NightGlowAt(d)) * (1.0 - transmit);
#ifdef SKY_STORM_ALOFT
    light = lerp(light, (behind + NightGlowAt(d)) * (1.0 - transmit) * lerp(StormStarlitFoot, StormStarlit, smoothstep(_CloudBase + 500.0, _CloudBase + 7000.0, height)), 0.85
        * StarlitShare() * saturate(stormSeen * 3.0) * (1.0 - floorKept));
    light += struck;
#endif
    [branch] if (airOnly > 0.0) light = lerp(light, airBefore * (1.0 - transmit), airOnly);
    [branch] if (Silver > 0.0) light = Silvered(light / max(1.0 - transmit, 1e-4)) * (1.0 - transmit);
    [branch] if (max(_CloudSea, _CloudFluff) > 0.0) transmit = saturate((transmit - MarchEnds) / (1.0 - MarchEnds));
    [branch] if (RagLow > 0.0 && _Afterglow.y > RagFirmFrom && transmit < 1.0)
    {
        float firm = pow(max(transmit, 1e-5), 1.0 + RagFirm * smoothstep(RagFirmFrom, RagFirmWhole, _Afterglow.y));
        light *= (1.0 - firm) / (1.0 - transmit);
        transmit = transmit > 1e-5 ? firm : 0.0;
    }
    [branch] if (_StormAfarWay.w > 0.0 && melted > 0.0)
    {
        light *= 1.0 - melted;
        transmit = lerp(transmit, 1.0, melted);
    }
    return float4(light, transmit);
}

#include "StormWayOut.hlsl"
#include "StormRain.hlsl"

static const int RainAskedEach = 4;
static const float RainAskedMip = 4.0, RainAskedEdge = 0.06, RainLevel = 0.001, RainFarthest = 50000.0;

bool NoRainRound(float2 xz)
{
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    return all(abs(uv - 0.5) < 0.5 - RainAskedEdge) && SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, uv, RainAskedMip).b <= 0.0
        && SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, uv, RainAskedMip).b <= 0.0;
}

static const float RainStepMip = 3.0;

bool RainMayLand(float3 p)
{
    float2 uv = ((_CloudFluff > 0.0 ? RainLed(p) : p.xz) - _CloudRegionRect.xy) * _CloudRegionRect.z;
    return RegionBeyond(uv) > 0.0
        || SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, uv, RainStepMip).b + SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, uv, RainStepMip).b > 0.0;
}

float4 RainWithin(float3 d, float jitter, float from, float upto, int steps, float3 air)
{
    float3 sun = normalize(_SunDirection);
    float mu = dot(d, sun);
    float3 camera = _WorldSpaceCameraPos;
    float3 fall = _RainFall.y < -0.1 ? _RainFall.xyz : float3(0.0, -8.0, 0.0);
    float2 slant = fall.xz / -fall.y;
    float ds = (upto - from) / steps;
    float t = from + ds * jitter;
    float2 landAlong = LandAlongRay(d, camera);
    float transmit = 1.0;
    float meltsByDay = AfarDay(sun) * saturate(_CloudFluff);
    float3 light = 0.0;
    bool dry = false, inRain = false;
    [loop] for (int i = 0; i < steps; i++)
    {
        [branch] if (i % RainAskedEach == 0) dry = NoRainRound(camera.xz + d.xz * (t + ds * 0.5 * (RainAskedEach - 1)));
        [branch] if (dry)
        {
            t += ds;
            continue;
        }
        float3 p = camera + d * t;
        LandAlongAt(t, landAlong);
        float rain = 0.0, shaft = 0.0, deckAbove = 0.0, marched = 0.0;
        CeilingsAt(p.xz);
        bool may = !FairHere && !PlainHere;
        [branch] if (may && !inRain) may = RainMayLand(p);
        [branch] if (may)
        {
            float2 lands = _CloudFluff > 0.0 ? RainLandsAt(p) : p.xz;
            lands += StrayOver(lands + _CloudWind.xz + _CloudBy.xz, RainRaggedWide) * RainRagged;
            float4 rainAbove = Region(lands);
            float sheetAbove = Region2(lands).b;
            deckAbove = DeckOf(rainAbove, float4(0.0, 0.0, sheetAbove, 0.0));
            shaft = saturate(max(rainAbove.g, rainAbove.b) * 2.5);
            [branch] if (_CloudFluff > 0.0 && rainAbove.b > RainMapFrom)
                marched = StormMarched(p.xz) * (1.0 - smoothstep(MapStormThinsFrom, MapStormThinsTo, t)) * (1.0 - meltsByDay * smoothstep(LineMeltsFrom, LineMelted, t));
            rain = max(_CloudFluff > 0.0 ? 0.0 : saturate((rainAbove.b - 0.35) * 2.5) * lerp(0.25, RainShaft, shaft), saturate(sheetAbove * 2.2 - 1.0) * 0.5);
            [branch] if (marched > 0.0)
            {
                StormRain storm = StormRainAt(p, rainAbove, lands);
                float tr = exp(-storm.thick * marched * ds);
                light += transmit * (StormRainLight(storm, p, t, mu, sun, air) + FlashGlow(p) * RainFlash) * (1.0 - tr);
                transmit *= tr;
            }
        }
        inRain = max(rain, marched) > 0.0;
        if (rain > 0.0)
        {
            float3 r = p - fall * _RainFall.w;
            float3 q = float3(r.x + slant.x * r.y, r.y, r.z + slant.y * r.y);
            float streak = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / float3(1200.0, 3000.0, 1200.0), 0).r;
            float hazed = smoothstep(RainHazeFrom, RainHazeTo, t);
            float sigma = rain * (0.4 + 0.6 * streak) * 0.0003 * (1.0 - hazed);
            float tr = exp(-sigma * ds);
            float3 haze = lerp(_HorizonColor, DeckGrey(_HorizonColor), deckAbove);
            float3 col = lerp(_AmbientBottom * lerp(0.55, RainShaftGrey, shaft), haze * 0.8,smoothstep(5000.0, 45000.0, t) * lerp(0.6, 0.4, shaft)) + FlashGlow(p) * RainFlash;
            light += transmit * lerp(col, air, hazed) * (1.0 - tr);
            transmit *= tr;
        }
        t += ds;
    }
    [branch] if (_Night.x > 0.001 && transmit < 0.999) light = RainByNight(light / (1.0 - transmit), d, sun, air) * (1.0 - transmit);
    return float4(light, transmit);
}

float4 Rain(float3 d, float jitter, float3 air)
{
    float under = _CloudBase - _WorldSpaceCameraPos.y, toBase = min(abs(under) / max(abs(d.y), RainLevel), RainFarthest);
    float from = under >= 0.0 ? 0.0 : d.y < 0.0 ? toBase : RainFarthest, upto = under >= 0.0 && d.y > RainLevel ? toBase : RainFarthest;
    float4 rain = float4(0.0, 0.0, 0.0, 1.0);
    [branch] if (upto > from) rain = RainWithin(d, jitter, from, upto, 24, air);
    return rain;
}

static const float CirrusHeight = 11500.0;
static const float CirrusGridPeriod = 360000.0;
#include "CombedCirrus.hlsl"
#ifdef SKY_HIGH_CLOUDS
#include "HighClouds.hlsl"
#endif

float CirrusCover(float3 d, bool fine = true)
{
#ifdef SKY_HIGH_CLOUDS
    return HighCover(d, fine);
#endif
    if (d.y < 0.01 || _CirrusCover <= 0.0) return 0.0;
    float t = (CirrusHeight - _WorldSpaceCameraPos.y) / d.y;
    if (_CirrusCombed > 0.0) return CombedCirrus(d, fine);
    float2 xz = _WorldSpaceCameraPos.xz + d.xz * t + _CloudWind.xz * 2.0 + _CloudBy.xz;
    float3 q = float3(xz.x / 30000.0, 0.37, xz.y / 10000.0);
    float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q, SheetLod(CirrusHeight, d, 10000.0 / 64.0)).r * 0.7
            + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q * float3(5, 1, 3), SheetLod(CirrusHeight, d, 10000.0 / 3.0 / 32.0)).r * 0.3;
    return saturate((n - (1.0 - _CirrusCover * 0.6)) * 3.0) * smoothstep(0.02, 0.2, d.y) * 0.55;
}

float3 CirrusSunlight(float3 d, float3 sun)
{
    return SunAt(CirrusHeight, sun) * 0.75 * (0.6 + 0.4 * Phase(dot(d, sun), 0.5));
}

#include "VeilsTorn.hlsl"

float3 Cirrus(float3 d, float3 sun, float3 sky)
{
    [branch] if (VeilsQuiet >= 1.0) return sky;
#ifdef SKY_HIGH_CLOUDS
    return HighSeen(d, sun, sky);
#endif
    float cover = CirrusCover(d);
    cover *= 1.0 - VeilsQuiet;
    if (cover <= 0.0) return sky;
    float3 lit = CirrusSunlight(d, sun) + _AmbientTop * 0.5;
    [branch] if (_CirrusCombed > 0.0) lit = CombedLight(d, sun);
    [branch] if (_Afterglow.x > 0.0) lit = lerp(lit, GlowOnHigh(d, sun, CirrusHeight), _Afterglow.x);
    return lerp(sky, lit, cover);
}

#include "LowSunRays.hlsl"

float3 Veils(float3 d, float3 sun, float3 sky)
{
    if (d.y < 0.005) return sky;
    float mu = dot(d, sun);
    float3 camera = _WorldSpaceCameraPos;
    float fade = smoothstep(0.0, 0.03, d.y);

    float2 xz = camera.xz + d.xz * ((9000.0 - camera.y) / d.y), xz2 = camera.xz + d.xz * ((4500.0 - camera.y) / d.y);
    float2 dm = xz2 + _CloudWind.xz + _CloudBy.xz;
    float4 w = SheetsBent(xz + StormVeilRags(xz), xz + _CloudWind.xz * 2.0 + _CloudBy.xz, HighMip);
    float mid = SheetsBent(xz2, dm, MiddleMip).g;
    [branch] if (mid > 0.0) mid *= MidThins(camera.xz, length(xz2 - camera.xz));
    [branch] if (w.r <= 0.0 && mid <= 0.0) return sky;
    float fair = FairVeils(d, camera);
    w.r *= lerp(1.0, FairHighKept, fair) * StormVeilThick(xz);
    [branch] if (w.r > SheetEnds) w.r *= FibresKept(w.r, xz + _CloudWind.xz * 2.0 + _CloudBy.xz, d);
    w.r = SheetFadesOut(w.r);
    [branch] if (w.r > 0.0)
    {
        float2 dr = xz + _CloudWind.xz * 2.0 + _CloudBy.xz;
        float3 lit = SunAt(9000.0, sun);
#ifdef SKY_HIGH_CLOUDS
        lit = lerp(lit, dot(lit, Lum), smoothstep(CombedWhiteFrom, CombedWhiteWhole, sun.y));
#endif
        float3 white = lit * 0.75 * (0.6 + 0.4 * Phase(mu, 0.5)) + _AmbientTop * 0.5;
        [branch] if (_Afterglow.x > 0.0) white = lerp(white, GlowOnHigh(d, sun, 9000.0), _Afterglow.x);
        float streak = 0.5;
        [branch] if (VeilsQuiet < 1.0) streak = Noise2Lod(dr / float2(40000.0, 15000.0), 0.52, SheetLod(9000.0, d, 15000.0 / 64.0));
        sky = lerp(sky, white, saturate(w.r * (0.7 + 0.3 * streak) * 0.5) * fade * (1.0 - QuietThins * VeilsQuiet));
        float angle = acos(clamp(mu, -1.0, 1.0)) * 57.29578;
        float offTheRing = (angle - 22.5) / 1.1, ring = exp(-offTheRing * offTheRing) + 0.3 * exp(-pow(max(angle - 22.5, 0.0) / 3.0, 2.0)) * step(22.5, angle);
        sky += lit * float3(1.0, 0.94, 0.88) * ring * w.r * (1.0 - w.g) * 0.2 * fade * GlowLeaves();
        float thin = 0.0;
        [branch] if (VeilsQuiet < 1.0) thin = saturate(w.r * 5.0) * saturate((0.5 - w.r) * 5.0) * saturate((Noise2Lod(dr / 20000.0, 0.9, SheetLod(9000.0, d, 20000.0 / 64.0)) - 0.4) * 4.0);
        thin *= 1.0 - VeilsQuiet;
        if (thin > 0.0)
        {
            float n = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, float3(dr.x / 2400.0, 0.3, dr.y / 2400.0), SheetLod(9000.0, d, 2400.0 / 32.0)).r;
#ifdef SKY_HIGH_CLOUDS
            thin *= VeilTuftsKept;
#endif
            sky = lerp(sky, white, saturate((n - 0.4) * 3.0) * thin * 0.75 * fade);
        }
    }

    mid = SheetFadesOut(mid);
    [branch] if (mid > 0.0)
    {
        float lumps = Noise2Lod(dm / 12000.0, 0.44, SheetLod(4500.0, d, 12000.0 / 64.0)), whole = lerp(1.0, FairMidKept * smoothstep(FairMidFrom, FairMidTo, lumps), fair);
        mid *= RagsKept(mid * whole, dm, d);
        float cover = saturate(mid * (0.8 + 0.4 * lumps) * 1.15);
        float3 grey = _AmbientTop * (0.45 + 0.15 * lumps) + SunAt(4500.0, sun) * (0.06 + 0.5 * pow(saturate(mu), 24.0));
        [branch] if (_Afterglow.x > 0.0) grey = lerp(grey, GlowOnHigh(d, sun, 4500.0) * lerp(GlowSheetShare, 1.0, lumps), _Afterglow.x);
        sky = lerp(sky, grey, min(cover, 0.985) * fade * whole);
    }
    return sky;
}

static const float FlashSeeps = 0.35, VeilThinsFrom = 0.25, VeilThin = 0.7;

float4 BeforeStormsAfar(float4 clouds, float3 d, float3 sun, float3 air, float deck)
{
    float seeps = FlashSeeps * saturate(_FlashColor.r) * _Night.x;
    [branch] if (_StormAfarWay.w <= 0.0 || max(max(clouds.a, seeps), AfarDay(sun) * CloudHazed - VeilThinsFrom) < 0.004) return clouds;
    float under = deck * AfarDay(sun);
    deck -= under;
    [branch] if (deck >= 1.0) return clouds;
    float4 storms = StormsAfar(d, sun, HazeToward(d), air, under);
    if (clouds.a > 0.5) CloudSeenAt = min(CloudSeenAt, AfarSeenAt);
    float thins = AfarDay(sun) * smoothstep(VeilThinsFrom, VeilThin, CloudHazed) * (1.0 - storms.a);
    clouds = lerp(clouds, float4(0.0, 0.0, 0.0, 1.0), thins);
    return float4(clouds.rgb + max(clouds.a, seeps) * (1.0 - deck) * storms.rgb, clouds.a * lerp(storms.a, 1.0, deck));
}

float4 CloudsAndRain(float3 d, float3 sun, float2 pixel, float jitter, float3 air, float deckSeen, float breaks)
{
    float4 c = Clouds(d, sun, pixel, jitter, air, deckSeen, breaks);
    float4 rain = Rain(d, jitter, air);
    return BeforeStormsAfar(float4(rain.rgb + rain.a * c.rgb, rain.a * c.a), d, sun, air, deckSeen);
}

float3 _CloudViewRight, _CloudViewUp, _CloudViewForward;
float2 _CloudViewTan;
float3 _PrevViewRight, _PrevViewUp, _PrevViewForward;
float2 _PrevViewTan;

float3 ViewDirection(float2 uv)
{
    float2 ndc = uv * 2.0 - 1.0;
    return normalize(_CloudViewForward + ndc.x * _CloudViewTan.x * _CloudViewRight + ndc.y * _CloudViewTan.y * _CloudViewUp);
}

float2 ViewUV(float3 d, float3 right, float3 up, float3 forward, float2 tans, out bool inside)
{
    float z = dot(d, forward);
    float2 ndc = float2(dot(d, right), dot(d, up)) / max(z, 1e-4) / tans;
    inside = z > 0.0 && all(abs(ndc) <= 1.0);
    return ndc * 0.5 + 0.5;
}

#endif
