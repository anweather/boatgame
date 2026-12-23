// The sky's shared code (Sky.shader, the skybox; CloudPass.shader, the clouds traced at low resolution
// and kept from frame to frame): the air (Atmosphere.cs, after Hillaire 2020), the cloud density (two
// maps: the seeded cloud map and the regional weather round the camera), the march toward the sun, rain
// and cirrus. See Sky.shader for what each part draws.
#ifndef BOAT_SKY_COMMON
#define BOAT_SKY_COMMON

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "SkyLooks.hlsl"

TEXTURE3D(_CloudShape); SAMPLER(sampler_CloudShape);
TEXTURE3D(_CloudDetail); SAMPLER(sampler_CloudDetail);
TEXTURE2D(_CloudRegion); SAMPLER(sampler_CloudRegion);
TEXTURE2D(_CloudFoot); SAMPLER(sampler_CloudFoot);
TEXTURE2D(_CloudRegion2); SAMPLER(sampler_CloudRegion2);
float _SunDim;
float _StormMurk;
float4 _FlashColor;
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
float2 _CloudWindDir;
float4 _CloudWind;
float4 _CloudBy;
float4 _RainFall;
float _CloudBase, _CloudTop, _CloudCoverage, _CloudDensity, _CloudLight, _CirrusCover;

bool SeaOfCloudSeen()
{
    return _CloudSea > 0.0 && _WorldSpaceCameraPos.y > _CloudBase;
}
float4 _SunsetBlue;
TEXTURE2D(_CloudCeilings); SAMPLER(sampler_CloudCeilings);
float _SeaLevel;
float3 _SunDirection, _SunColor;
float _SunDisc;
float3 _HorizonColor, _AmbientTop, _AmbientBottom;

#include "../../Air/Shaders/Air.hlsl"
#include "StarField.hlsl"
#include "Afterglow.hlsl"
#define Earth WorldShell()

bool UnderTheHorizon(float3 d)
{
    return d.y < -HorizonDip(EyeOver(_SeaLevel));
}

float3 OverTheHorizon(float3 d)
{
    float dip = HorizonDip(EyeOver(_SeaLevel));
    float up = dip > 0.0 ? d.y + dip * saturate(1.0 - d.y / (2.0 * dip)) : d.y;
    return normalize(float3(d.x, max(up, 0.0), d.z));
}

float3 JustOverTheLine(float way, float rise)
{
    return normalize(float3(cos(way), rise - HorizonDip(EyeOver(_SeaLevel)), sin(way)));
}
static const float LowSunBody = 0.35;
static const float SunWayFarthest = 60000.0;
static const float MarchEnds = 0.01;
static const int EmptyBeforeStriding = 4;
static const float EmptyStride = 3.0;
static const float EmptyStrideMost = 250.0;
static const float TiredSteps = 12.0, LooksFromAbove = 2.5;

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

bool CloudLayerAlong(float3 o, float3 d, out float start, out float end)
{
    float base = Earth + _CloudBase, top = Earth + _CloudTop, high = length(o);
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

static const float RegionBeyondFade = 0.25;
static const float RegionWhole = 7.0;

float RegionBeyond(float2 uv)
{
    float2 past = max(-uv, uv - 1.0);
    return saturate(max(past.x, past.y) / RegionBeyondFade);
}

float4 Region2(float2 xz)
{
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    float beyond = RegionBeyond(uv);
    float4 here = SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, uv, 0);
    [branch] if (beyond > 0.0) here = lerp(here, SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, saturate(uv), RegionWhole), beyond);
    return here;
}

float4 Region2Soft(float2 xz)
{
    const float n = 128.0;
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    float beyond = RegionBeyond(uv);
    float4 mean = SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, saturate(uv), RegionWhole);
    if (beyond >= 1.0) return mean;
    float2 t = uv * n - 0.5;
    float2 i = floor(t), f = t - i, f2 = f * f, f3 = f2 * f;
    float2 w0 = (1.0 - 3.0 * f + 3.0 * f2 - f3) / 6.0, w1 = (4.0 - 6.0 * f2 + 3.0 * f3) / 6.0;
    float2 w2 = (1.0 + 3.0 * f + 3.0 * f2 - 3.0 * f3) / 6.0, w3 = f3 / 6.0;
    float2 g0 = w0 + w1, g1 = w2 + w3;
    float2 h0 = (i - 0.5 + w1 / g0) / n, h1 = (i + 1.5 + w3 / g1) / n;
    float4 near = (SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, float2(h0.x, h0.y), 0) * g0.x
          + SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, float2(h1.x, h0.y), 0) * g1.x) * g0.y
         + (SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, float2(h0.x, h1.y), 0) * g0.x
          + SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_CloudRegion2, float2(h1.x, h1.y), 0) * g1.x) * g1.y;
    return lerp(near, mean, beyond);
}

float4 RegionNear(float2 xz);

float4 Region(float2 xz)
{
    float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
    float beyond = RegionBeyond(uv);
    float4 here = 0.0;
    [branch] if (beyond < 1.0) here = RegionNear(xz);
    [branch] if (beyond > 0.0) here = lerp(here, SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, saturate(uv), RegionWhole), beyond);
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

static const float SunLowFrom = 0.1, SunLowEdge = 0.99962, SunLowBright = 6.0;
static const float3 LowSunWarmth = float3(1.0, 0.62, 0.36);
static const float LowSunRadius = 0.0272, LowSunSquashedMost = 1.33, LowSunRoundFrom = 0.1045;
static const float LowSunCore = 1.3, LowSunBloom = 0.45, LowSunBloomFalls = 3.0, LowSunUnderDims = 0.3;
static const float3 LowSunHot = float3(1.0, 0.86, 0.56), LowSunRim = float3(1.0, 0.42, 0.12);

float3 SinkingSun(float3 d, float3 sun, float3 glare, float3 glareUnheld)
{
    float3 right = normalize(cross(float3(0.0, 1.0, 0.0), sun) + float3(1e-5, 0.0, 0.0));
    float3 upward = cross(sun, right);
    float squash = lerp(LowSunSquashedMost, 1.0, saturate(sun.y / LowSunRoundFrom));
    float2 off = float2(dot(d, right) / squash, dot(d, upward)) / LowSunRadius;
    float r = length(off);
    float body = 1.0 - smoothstep(0.72, 1.1, r);
    float bloom = exp(-max(r - 0.85, 0.0) * LowSunBloomFalls) * (1.0 - body);
    float under = saturate(-off.y);
    float3 tint = lerp(LowSunHot, LowSunRim, saturate(smoothstep(0.2, 1.05, r) + under * 0.35));
    float bright = max(dot(glareUnheld, float3(0.2126, 0.7152, 0.0722)), 1e-5);
    float3 disc = tint * bright * LowSunCore * (1.0 - LowSunUnderDims * under);
    return lerp(glare, disc, body) + tint * bright * LowSunBloom * bloom;
}

float4 _GreenFlash;
static const float3 FlashGreen = float3(0.3, 0.85, 0.45);
static const float3 Lum = float3(0.2126, 0.7152, 0.0722);
static const float GreenRimLowest = 5.0, GreenRimInner = 0.6, GreenRimOuter = 1.04, DiscEdge = 0.9, GreenRimMost = 0.85, FlashHighest = 0.08, FlashBand = 0.12, FlashNarrowest = 0.12, FlashBright = 2.5, FlashHaloWide = 2.0, FlashHaloShare = 0.35, FlashKept = 0.6, SpotLift = 1.5, SliverGreenFrom = 0.3;

float3 GreenTinted(float3 col, float most, float amount)
{
    float3 green = FlashGreen * (min(dot(col, Lum), most) / dot(FlashGreen, Lum));
    return lerp(col, green, saturate(amount));
}

float3 GreenFlashed(float3 d, float3 sun, float3 col, float3 unheld)
{
    float clear = _GreenFlash.x;
    float3 flat = float3(sun.x, 0.0, sun.z);
    if (clear <= 0.0 || dot(d, flat) <= 0.0) return col;
    float dip = HorizonDip(EyeOver(_SeaLevel));
    float above = asin(clamp(d.y, -1.0, 1.0)) + dip;
    if (above < 0.0) return col;
    float topOver = asin(clamp(sun.y, -1.0, 1.0)) + dip + DiscEdge * LowSunRadius;
    float3 right = normalize(cross(float3(0.0, 1.0, 0.0), sun) + float3(1e-5, 0.0, 0.0));
    float3 upward = cross(sun, right);
    float squash = lerp(LowSunSquashedMost, 1.0, saturate(sun.y / LowSunRoundFrom));
    float2 off = float2(dot(d, right) / squash, dot(d, upward)) / LowSunRadius;
    float r = length(off);
    float bright = max(dot(unheld, Lum), 1e-5) * LowSunCore * _GreenFlash.z * FlashBright;
    float rim = smoothstep(GreenRimInner, DiscEdge, r) * (1.0 - smoothstep(DiscEdge, GreenRimOuter, r)) * smoothstep(0.1, 0.95, off.y / max(r, 1e-4));
    float low = 1.0 - saturate(topOver / (GreenRimLowest * LowSunRadius));
    float3 seen = GreenTinted(col, bright, rim * low * low * clear * GreenRimMost);
    float sliver = max(topOver, 0.0) / (DiscEdge * LowSunRadius);
    float flash = topOver > 0.0 ? 1.0 - smoothstep(0.08, SliverGreenFrom, sliver) : 1.0 - saturate(-topOver / max(_GreenFlash.y, 1e-5));
    float band = lerp(FlashBand / max(sliver, FlashBand), 1.0, flash * flash);
    float disc = 1.0 - smoothstep(0.72, 1.1, r);
    float top = disc * smoothstep(1.0 - band, 1.0 - band * 0.3, above / max(topOver, 1e-5)) * step(0.0, topOver);
    seen = GreenTinted(seen, bright * FlashKept, top * smoothstep(0.0, 0.3, flash) * clear);
    float2 lens = float2(off.x / (FlashNarrowest + 0.05), above / LowSunRadius / FlashHighest);
    float lensSq = dot(lens, lens);
    float spot = (exp(-2.0 * lensSq) + FlashHaloShare * exp(-2.0 * lensSq / (FlashHaloWide * FlashHaloWide))) * step(topOver, 0.0);
    float3 lit = FlashGreen * (min(dot(seen, Lum) * SpotLift, bright * FlashKept) / dot(FlashGreen, Lum));
    return lerp(seen, lit, saturate(spot * flash * clear));
}

float SeaCutsTheSun(float3 d)
{
    return smoothstep(0.0, 0.0006, d.y + HorizonDip(EyeOver(_SeaLevel)));
}

static const float AirShoulderFrom = 0.8;

float3 UnderWhite(float3 c)
{
    float most = max(c.r, max(c.g, c.b));
    if (most <= AirShoulderFrom) return c;
    float span = 1.0 - AirShoulderFrom;
    float held = AirShoulderFrom + span * (1.0 - exp(-(most - AirShoulderFrom) / span));
    return c * (held / most);
}

float4 _SkyDeep;

float3 SkyDeepened(float3 c)
{
    if (_SkyDeep.x <= 0.0 && _SkyDeep.y <= 0.0) return c;
    float t = saturate(dot(c, Lum) / max(_SkyDeep.z, 1e-6));
    float3 share = max(c / max(max(c.r, max(c.g, c.b)), 1e-6), 1e-4);
    return c * pow(t, _SkyDeep.x) * pow(share, _SkyDeep.y * (1.0 - t));
}

float3 SkyTinted(float3 d, float3 sun)
{
    float toward = saturate(dot(d, sun));
    return lerp(_SunColor.rgb, dot(_SunColor.rgb, Lum), _SunsetBlue.x * (1.0 - toward * toward));
}

static const float3 HazeNeutral = float3(0.8, 0.86, 0.93);
static const float HazeNeutralShare = 0.9, HazeNeutralTo = 0.16;

float3 Atmosphere(float3 d, float3 sun, float disc)
{
    float3 through;
    float3 air = OverTheHorizon(d);
    float3 unheld = AirSkyFromTable(air, sun, through) * _SkyExposure * SkyTinted(air, sun);
    float3 col = UnderWhite(SkyDeepened(unheld));
    [branch] if (_CloudFluff > 0.0) col = lerp(col, dot(col, Lum) * HazeNeutral, HazeNeutralShare * saturate(_CloudFluff) * smoothstep(0.15, 0.45, sun.y) * (1.0 - smoothstep(0.0, HazeNeutralTo, air.y)));
    float low = 1.0 - saturate(sun.y / SunLowFrom);
    float nu = saturate(dot(air, sun));
    col *= lerp(1.0, LowSunWarmth, low * nu * nu * nu * nu);
    [branch] if (_Afterglow.x > 0.0) col = lerp(col, GlowSky(air, sun), GlowSkyShare());
    float edge = lerp(0.99955, SunLowEdge, low);
    float shape = smoothstep(edge, lerp(0.9998, SunLowEdge + 0.00004, low), dot(d, sun)) * disc;
    float3 high = _SunColor * through * 20.0 * lerp(1.0, SunLowBright, low);
    float sunk = smoothstep(0.0, 0.6, low);
    float cut = disc * SeaCutsTheSun(d) * step(0.0, dot(d, sun));
    col = lerp(col + high * shape * (1.0 - sunk) * SeaCutsTheSun(d), SinkingSun(d, sun, col, unheld), sunk * cut);
    [branch] if (_GreenFlash.x > 0.0) col = GreenFlashed(d, sun, col, unheld);
    return col;
}

float3 Atmosphere(float3 d, float3 sun)
{
    return Atmosphere(d, sun, _SunDisc);
}

float3 SunAt(float y, float3 sun)
{
    return _SunColor * AirTransmittance(AtmoGround + y * 0.001, sun.y) * (y < 4000.0 ? _SunDim * lerp(1.0, _SunDim, 0.85) : 1.0);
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

float MidLayerAt(float2 xz)
{
    float2 lean = _CloudWindDir * (5175.0 - _CloudBase) / (_CloudTop - _CloudBase) * 2500.0;
    float3 q = float3(xz.x + _CloudWind.x + _CloudBy.x - lean.x, 5175.0 - _CloudWind.y * 0.3, xz.y + _CloudWind.z + _CloudBy.z - lean.y);
    return MidLayer(float3(xz.x, 5175.0, xz.y), q, 0.0);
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
    [branch] if (beyond > 0.0) here = lerp(here, SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, saturate(uv), RegionWhole), beyond);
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
    return saturate((n * profile - (1.0 - amount * ScudCover)) * 5.0) * ScudDense * fade;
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
    float shaded = 0.0, all = 0.0, below = 0.0, last = 0.0, farShaded = 0.0, farBelow = 0.0;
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
        float here = DeckAcross(_WorldSpaceCameraPos.xz + way * t, max(k - DeckFineSamples + 1, 1));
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

float DeckTowardSun(float3 sun)
{
    float level = length(sun.xz);
    if (level < 1e-3) return DeckAt(_WorldSpaceCameraPos.xz);
    float2 way = sun.xz / level;
    float rise = max(sun.y / level, 0.02);
    float deck = 0.0;
    [unroll] for (int k = 0; k < 3; k++)
    {
        float t = clamp((_CloudBase + 1000.0 * k - _WorldSpaceCameraPos.y) / rise, 0.0, SunWayFarthest);
        deck += DeckAt(_WorldSpaceCameraPos.xz + way * t);
    }
    return deck / 3.0;
}

float SunBreaksThrough(float3 sun)
{
    float low = GlowLeaves() * smoothstep(BreakSetFrom, BreakSetTo, sun.y) * (1.0 - smoothstep(BreakHighFrom, BreakHighTo, sun.y));
    if (low <= 0.0 || _SunDisc < 0.5 || SeaOfCloudSeen()) return 0.0;
    float overhead = DeckAt(_WorldSpaceCameraPos.xz);
    if (overhead <= 0.0) return 0.0;
    return low * overhead * (1.0 - DeckTowardSun(sun)) * (1.0 - saturate(_StormMurk / MurkShieldFull));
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

float3 UnderDeck(float3 d, float3 air, float3 sun)
{
    float under, near, beyond;
    DeckAlong(d, under, near, beyond);
    return ShadedByDeck(air, under * (1.0 - SunBreaksThrough(sun) * TowardSunLobe(d, sun) * (1.0 - beyond)));
}

float LandAt(float2 xz)
{
    float land = 0.0;
    for (int isle = 0; isle < 4; isle++)
    {
        float2 off = xz - _CloudLand4[isle].xy;
        float within = saturate(1.0 - dot(off, off) * _CloudLand4[isle].z);
        land = max(land, _CloudLand4[isle].w * within * within);
    }
    return land;
}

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
    float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / float3(8000.0, 4000.0, 8000.0) + 0.4, 0).r;
    if (fine)
        n = n * (1.0 - AnvilFeather) + (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 1500.0 + 0.7, 0).r * 0.6
             + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / 600.0 + 0.2, 0).r * 0.4) * AnvilFeather;
    return saturate((amount - AnvilCarve * (1.0 - n) - 0.03) * AnvilEdge);
}

static const float SeaBend = 450.0, SeaBendSize = 1800.0, SeaBendTurns = 7.0, SeaDome = 0.8, SeaEdgeSoft = 0.4, SeaBillowed = 1.0, SeaErodeKept = 0.5;
static const float SeaLumpBig = 700.0, SeaLumpSmall = 220.0, SeaLumpBigShare = 0.65, SeaLumpBulge = 0.45, SeaLumpEats = 1.0, SeaLumpInside = 1.5, SeaLumpSmallTill = 12000.0, SeaLumpBigTill = 30000.0;
static const float3 SeaShadeLowSun = float3(1.0, 0.95, 1.4);
static const float SeaThinThrough = 0.65, SeaBounce = 0.12, SeaNoonLumps = 0.9;
static const float SeaMountain = 2.0, SeaMountainSize = 24000.0, SeaMountainFrom = 0.45, SeaMountainFull = 0.8, SeaRidgeSize = 8000.0, SeaRidge = 0.5, SeaHazeKept = 0.45, SeaMountainWide = 1.2, SeaShadeFloor = 0.16, SeaTowerSoft = 0.6, SeaTowerLumpsKept = 0.5, SeaHollowDark = 0.35, SeaSkyCool = 1.5, SeaBounceFalls = 0.25, SeaOverReachesUp = 0.004;
static const float SeaLumpTiny = 70.0, SeaLumpTinyTill = 4000.0, SeaLumpTinyShare = 0.5, SeaFringeKept = 0.6, SeaTinyEats = 1.2, SeaNoonLumpsDeeper = 1.6, SeaNoonErodeKept = 0.4, SeaBurn = 8.0, SeaBurnFocus = 8.0, SeaBurnFalls = 0.5, SeaBurnFrom = 4000.0, SeaBurnTo = 15000.0;
static const float3 SeaBurnTint = float3(1.0, 0.9, 0.7), SeaNoonHollow = float3(0.8, 0.88, 1.05), SeaNoonCrown = float3(1.12, 1.12, 1.1);
static const float SeaReachKept = 0.6, SeaFarShadowKept = 0.15, SeaFarFrom = 6000.0, SeaFarTo = 30000.0, SeaGlowFocus = 6.0, SeaForwardGlow = 3.0, SeaGlowFalls = 0.3, SeaSoftLit = 0.3, SeaSoftFalls = 0.2, SeaNearSoft = 1.0, SeaNearFrom = 1500.0, SeaNearTo = 5000.0;
static const float3 FluffShadeTint = float3(0.9, 0.98, 1.12);
static const float GatherScale = 0.2, GatherShift = 7000.0, GatherTall = 0.5, GatherHeaped = 0.7, GatherDense = 1.0, GatherBaseDark = 0.6, GatherFat = 1.8, GatherTopLift = 0.8, FluffCrown = 1.6, FluffTopWhite = 1.0, FluffShadeFloor = 0.15, FluffStrideJitter = 0.4;
static const float SwellSize = 40000.0, SwellShift = 8000.0, SwellFrom = 0.5, SwellFull = 0.95, SwellRidgeShift = 9000.0, FairSheetFrom = 0.35, FairSheetGone = 0.55, FairRainGone = 0.25;
static const float GatherWobbleLod = 3.0, GatherWobble = 1600.0, GatherWobbleSize = 4000.0, GatherWobbleTurns = 9.0;
static const float FluffLightEdge = 1.5, FluffSteps = 5.0, FluffMipMost = 1.0, FluffLightStep = 150.0, FluffTiny = 120.0, FluffTinyTill = 6000.0, FluffEatsFar = 0.7, FluffEatsNear = 5000.0, FluffEatsFarFrom = 22000.0, FluffErodeSharp = 1.0, FluffStride = 2.0;
static const float CottonFrom = 0.24, CottonSteep = 1.3, CottonLumps = 0.85, CottonBillows = 0.75, CottonLightDense = 1.2, CottonEdge = 1.0, CottonToe = 3.0, CottonWisps = 1.4, CottonWispsWithin = 1.5, CottonDome = 1.7, CottonRoof = 3.0, CottonTowerWanders = 1.0, CottonLightLumps = 0.4, CottonBurnKept = 0.25, CottonBaseSoft = 0.06, CottonBaseVaries = 0.035, CottonWhole = 0.55;
static const float FluffLowShade = 1.6, FluffGradeTop = 0.75;
static const float3 FluffBaseTint = float3(0.66, 0.72, 0.86), FluffBaseLowTint = float3(0.55, 0.5, 0.75);
static const float3 FluffNestNearWeights = float3(0.25, 0.4, 0.35);
static const float FluffMass = 2400.0, FluffMassShare = 0.62, FluffInside = 4.0, FluffEdge = 5.0, FluffFloor = 0.75;
static const float FluffSharp = 0.5, FluffBulge = 0.4, FluffShade = 0.3, FluffHollow = 0.8, FluffBig = 1500.0, FluffSmall = 300.0, FluffEats = 1.3, FluffSmallTill = 15000.0, FluffBigTill = 80000.0, FluffTower = 0.5, FluffErodeSolid = 3.0, FluffNestNear = 3000.0, FluffNestFar = 9000.0, FluffMassFar = 0.8, FluffFringe = 0.32, FluffFringeReach = 0.2, FluffTowerTaper = 0.75, FluffNoonDeepest = 4.0, FluffFarErodeKept = 0.3, FluffFarErodeFrom = 8000.0, FluffFarErodeTo = 25000.0;

float FluffShown(float stepLong, float size)
{
    return saturate(2.0 - stepLong * FluffSteps / size);
}

float FluffRead(float3 at, float stepLong, float size, float shown, bool detail)
{
    if (shown <= 0.0) return 0.5;
    float lod = min(max(log2(stepLong * (detail ? 32.0 : 64.0) / size) - FluffSharp, 0.0), FluffMipMost);
    float n = detail ? SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, at / size, lod).r : SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, at / size, lod).r;
    return lerp(0.5, n, shown);
}

float Fluff(float3 fq, float v, float heaped, float dist)
{
    if (heaped <= 0.0) return 0.0;
    float stepLong = dist < 0.0 ? FluffLightStep : 25.0 + dist * 0.006;
    float mass = FluffRead(fq + 580.0, stepLong, FluffMass, FluffShown(stepLong, FluffMass), false);
    float big = FluffRead(fq + 568.0, stepLong, FluffBig, FluffShown(stepLong, FluffBig), false);
    float near = dist < 0.0 ? 0.0 : 1.0 - smoothstep(FluffSmallTill * 0.5, FluffSmallTill, dist);
    float small = near > 0.0 ? FluffRead(fq + 39.0, stepLong, FluffSmall, FluffShown(stepLong, FluffSmall) * near, true) : 0.5;
    float close = dist < 0.0 ? 0.0 : 1.0 - smoothstep(FluffTinyTill * 0.5, FluffTinyTill, dist);
    float tiny = close > 0.0 ? FluffRead(fq + 77.0, stepLong, FluffTiny, FluffShown(stepLong, FluffTiny) * close, true) : 0.5;
    float nearDetail = dist < 0.0 ? 0.0 : 1.0 - smoothstep(FluffNestNear, FluffNestFar, dist);
    float massShare = dist < 0.0 ? FluffMassShare : lerp(FluffMassShare, FluffMassFar, smoothstep(FluffNestNear, FluffNestFar * 3.0, dist));
    float3 weights = lerp(float3(0.78, 0.17, 0.05), FluffNestNearWeights, nearDetail);
    float billows = mass * massShare + (big * weights.x + small * weights.y + tiny * weights.z) * (1.0 - massShare);
    float reach = dist < 0.0 ? 1.0 : 1.0 - smoothstep(FluffBigTill * 0.6, FluffBigTill, dist);
    float eats = dist < 0.0 ? FluffEats : lerp(FluffEats, FluffEatsFar, smoothstep(FluffEatsNear, FluffEatsFarFrom, dist));
    return (FluffBulge - billows) * eats * _CloudFluff * heaped * reach * (1.0 - saturate(v * FluffInside));
}

float NoiseBroad(float2 xz, float slice, float texels, float lod)
{
    float2 uv = Smooth(xz, texels);
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(uv.x, slice, uv.y), lod).r;
}

float SeaMountains(float2 xz, float texels, float lod)
{
    float m = smoothstep(SeaMountainFrom, SeaMountainFull, NoiseBroad(xz / SeaMountainSize, 0.13, texels, lod));
    return m * SeaMountain + (NoiseBroad(xz / SeaRidgeSize, 0.41, texels, lod) - 0.5) * SeaRidge;
}

float2 BroadWander(float2 xz)
{
    return float2(Footprints(xz + 2000.0, 24000.0).g, Footprints(xz.yx + 9000.0, 24000.0).g) - 0.5;
}

float Swells(float2 xz)
{
    return smoothstep(SwellFrom, SwellFull, Footprints(xz + SwellShift, SwellSize).g) * SeaMountain + (Footprints(xz + SwellRidgeShift, 24000.0).g - 0.5) * SeaRidge;
}

float SeaLumps(float3 at, float v, float local, float dist)
{
    float stepLong = 25.0 + dist * 0.006;
    float big = FluffRead(at + 211.0, stepLong, SeaLumpBig, FluffShown(stepLong, SeaLumpBig) * (1.0 - smoothstep(SeaLumpBigTill * 0.5, SeaLumpBigTill, dist)), false);
    float near = 1.0 - smoothstep(SeaLumpSmallTill * 0.5, SeaLumpSmallTill, dist);
    float small = near > 0.0 ? FluffRead(at + 97.0, stepLong, SeaLumpSmall, FluffShown(stepLong, SeaLumpSmall) * near, true) : 0.5;
    float close = 1.0 - smoothstep(SeaLumpTinyTill * 0.5, SeaLumpTinyTill, dist);
    float tiny = close > 0.0 ? FluffRead(at + 53.0, stepLong, SeaLumpTiny, FluffShown(stepLong, SeaLumpTiny) * close, true) : 0.5;
    small = lerp(small, small * (1.0 - SeaLumpTinyShare) + tiny * SeaLumpTinyShare, close);
    float noonSea = smoothstep(0.35, 0.6, _SunDirection.y);
    float lumps = big * SeaLumpBigShare + lerp(0.5, small, lerp(SeaNoonLumps, 1.0, 1.0 - smoothstep(0.2, 0.6, _SunDirection.y))) * (1.0 - SeaLumpBigShare);
    return ((SeaLumpBulge - lumps) * lerp(1.0, SeaNoonLumpsDeeper, noonSea) + (0.5 - tiny) * SeaTinyEats * close) * SeaLumpEats * saturate(_CloudSea) * smoothstep(0.1, 0.5, local) * (1.0 - saturate(v * SeaLumpInside));
}

static const float CastFrom = 0.2, CastFull = 0.27, CastWhole = 0.5, CastMip = 5.0, CastLowest = 60.0, CastSag = 260.0, CastDeep = 1000.0, CastTearAt = 0.41, CastTearSpan = 0.3, CastOpens = 0.5, CastClosesFrom = 9000.0, CastClosesTo = 40000.0, CastRagged = 1.3, CastDense = 0.8, CastThins = 0.16, CastBurnFrom = 6000.0, CastBurnTo = 20000.0, CastBurnFar = 0.1, CastBurn = 1.5, CastRollDeep = 0.96, CastGrain = 0.25, CastMeltsFrom = 18000.0, CastMeltsTo = 80000.0, CastFrays = 900.0;
static const float3 CastStrip = float3(1.27, 1.16, 1.05), CastThrough = float3(1.2, 1.05, 0.88);
static const float3 CastDark = float3(0.07, 0.125, 0.27), CastPale = float3(1.5, 1.75, 2.15);
static const float CastClears = 3.0, CastGathers = 1.2;
static const float LandCapFrom = 0.12, LandCapGone = 0.3;
static const float CastWall = 1.2, CastWedge = 3.5, CastBurnLeast = 0.5, CastRough = 1.6;
static float CastHere = 0.0, CastWay = 0.0, CastOver = 0.0;

float CastShare(float2 xz, out float whole)
{
    whole = 0.0;
    if (_CloudFluff <= 0.0) return 0.0;
    float4 broad = RegionAt(xz, CastMip);
    whole = smoothstep(CastFull, CastWhole, broad.a);
    return saturate(_CloudFluff) * smoothstep(CastFrom, CastFull, broad.a) * (1.0 - smoothstep(0.02, 0.1, max(broad.b, broad.g)));
}

float CastNoise(float2 xz, float slice)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(xz.x, slice, xz.y), 0).r;
}

float CastCover(float2 xz, float whole, out float way)
{
    way = CastNoise(xz / 12000.0, 0.21);
    float2 bent = xz + (float2(way, CastNoise(xz / 12000.0, 0.71)) - 0.3) * 2400.0;
    float tear = CastNoise(bent / 24000.0, 0.47) * 0.6 + CastNoise(bent / 10000.0, 0.63) * 0.4;
    return (CastTearAt + whole * 0.4 - tear) / CastTearSpan;
}

float CastRolls(float2 xz)
{
    float2 bent = xz + (float2(CastNoise(xz / 12000.0, 0.11), CastNoise(xz / 12000.0, 0.87)) - 0.3) * float2(2600.0, 1900.0);
    bent = float2(bent.x + bent.y, bent.y - bent.x);
    float broad = FootprintsRound(bent * 0.5 + 9000.0, 24000.0).r, fine = CastNoise(bent / 12000.0, 0.57);
    float grain = CastNoise(bent / 5000.0, 0.35) * 0.6 + CastNoise(bent / 2000.0, 0.93) * 0.4 - 0.25;
    return smoothstep(0.1, 0.75, broad * 0.65 + fine * 0.55 + grain * CastGrain);
}

static const float FloorNoonSun = 0.957, FloorNoonSky = 0.15, FloorLowSky = 0.085, FloorBigSize = 12000.0, FloorMidSize = 5000.0, FloorSmallSize = 1500.0, FloorLowest = 190.0, FloorTall = 580.0, FloorSoft = 25.0, FloorMid = 0.18, FloorSmall = 0.07, FloorDense = 1.6, FloorRoundTill = 4000.0, FloorPuffs = 190.0, FloorLevelFrom = 18000.0, FloorLevelTo = 42000.0, FloorPuffTiny = 150.0, FloorBulge = 260.0, FloorBulgeSize = 2400.0, FloorBulgeTurns = 0.011, FloorPuffBig = 1200.0, FloorPuffSmall = 400.0, FloorFarFrom = 3000.0, FloorFarTo = 20000.0, FloorPuffsFar = 0.35, FloorMidFrom = 25000.0, FloorMidTo = 60000.0, FloorMeltsFrom = 12000.0, FloorMeltsTo = 48000.0, FloorMelts = 0.85, FloorHoleAt = 0.48, FloorHoleSpan = 0.13, FloorEyeRise = 690.0, FloorSmallFrom = 4000.0, FloorSmallTo = 10000.0;

static float FloorSunk = 0.0;

float FloorShare()
{
    return saturate(_CloudSea) * smoothstep(_CloudBase, _CloudBase + FloorEyeRise, _WorldSpaceCameraPos.y);
}

float FloorDome(float cone)
{
    return 1.0 - (1.0 - cone) * (1.0 - cone);
}

float2 FloorBent(float3 q)
{
    float2 way = float2(CastNoise(q.xz / 12000.0, 0.31), CastNoise(q.xz / 12000.0, 0.77)) - 0.4;
    float bulge = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / FloorBulgeSize + 0.13, 0).r - 0.3, turn = q.y * FloorBulgeTurns + way.x * 9.0;
    return q.xz + way * 1500.0 + float2(cos(turn), sin(turn)) * bulge * FloorBulge;
}

float FloorCone(float2 at, float size)
{
    return SAMPLE_TEXTURE2D_LOD(_CloudFoot, sampler_CloudFoot, at / size, 0).r;
}

float2 FloorBroad(float2 bent)
{
    return SAMPLE_TEXTURE2D_LOD(_CloudFoot, sampler_CloudFoot, (bent + 3000.0) / FloorBigSize, 0).rg;
}

float FloorMost(float2 broad)
{
    return FloorLowest + FloorTall * (FloorDome(broad.r) * lerp(0.45, 1.0, smoothstep(0.15, 0.85, broad.g)) * (1.0 - FloorMid - FloorSmall) + FloorMid + FloorSmall);
}

float FloorHeight(float2 bent, float dist, float2 broad)
{
    float mid = lerp(FloorDome(FloorCone(float2(bent.x + bent.y, bent.y - bent.x) + 700.0, FloorMidSize)), 0.6, smoothstep(FloorMidFrom, FloorMidTo, dist));
    float small = dist < FloorSmallTo ? lerp(FloorDome(FloorCone(bent, FloorSmallSize)), 0.6, smoothstep(FloorSmallFrom, FloorSmallTo, dist)) : 0.6;
    return FloorMost(broad) - FloorTall * (FloorMid * (1.0 - mid) + FloorSmall * (1.0 - small));
}

float FloorNear(float2 bent, float dist)
{
    return FloorHeight(bent, dist, FloorBroad(bent));
}

float FloorPuff(float3 q, float dist)
{
    float stepLong = 25.0 + dist * 0.006;
    float big = FluffRead(q, stepLong, FloorPuffBig, FluffShown(stepLong, FloorPuffBig * 0.5), true) - 0.5;
    float small = dist < 9000.0 ? FluffRead(q + 130.0, stepLong, FloorPuffSmall, FluffShown(stepLong, FloorPuffSmall) * (1.0 - smoothstep(4000.0, 9000.0, dist)), true) - 0.5 : 0.0;
    float tiny = dist < 3500.0 ? FluffRead(q + 70.0, stepLong, FloorPuffTiny, FluffShown(stepLong, FloorPuffTiny) * (1.0 - smoothstep(1500.0, 3500.0, dist)), true) - 0.5 : 0.0;
    float close = 1.0 - smoothstep(1500.0, 5000.0, dist);
    return (big * lerp(0.65, 0.42, close) + small * lerp(0.3, 0.4, close) + tiny * 0.22) * lerp(1.0, FloorPuffsFar, smoothstep(FloorFarFrom, FloorFarTo, dist));
}

float FloorDensity(float3 q, float up, float far, float whole, out float local)
{
    local = 1.0;
    if (up > FloorLowest + FloorTall + FloorPuffs * 0.5) return 0.0;
    float2 bent = FloorBent(q);
    float2 broad = far < FloorRoundTill ? FootprintsRound(bent + 3000.0, FloorBigSize) : FloorBroad(bent);
    if (up > FloorMost(broad) + FloorPuffs * 0.5) return 0.0;
    float roof = lerp(FloorHeight(bent, far, broad), FloorLowest + FloorTall * 0.6, smoothstep(FloorLevelFrom, FloorLevelTo, far));
    if (up > roof + FloorPuffs * 0.5) return 0.0;
    float ragged = FloorPuff(q, far);
    float2 torn = q.xz + (float2(CastNoise(q.xz / 12000.0, 0.21), CastNoise(q.xz / 12000.0, 0.71)) - 0.3) * 2400.0;
    float open = (FloorHoleAt + (whole - 1.0) * 0.4 - CastNoise(torn / 24000.0, 0.47) * 0.4 - CastNoise(torn / 7500.0, 0.63) * 0.6 - ragged * 0.25) / FloorHoleSpan;
    float sinks = (1.0 - smoothstep(-0.3, 0.6, open)) * 500.0 * lerp(0.5, 1.0, whole);
    FloorSunk = sinks * (1.0 - whole);
    roof += ragged * FloorPuffs - sinks;
    local = 0.9;
    return saturate(open * 2.0 + 1.0) * smoothstep(0.0, 160.0, up) * (1.0 - smoothstep(roof - FloorSoft - far * 0.002 - 150.0 * smoothstep(FloorLevelFrom, FloorLevelTo, far), roof, up)) * FloorDense;
}

float3 FloorSteps(float3 a, float3 b, float3 c, float at)
{
    return at < 0.5 ? lerp(a, b, at * 2.0) : lerp(b, c, at * 2.0 - 1.0);
}

float3 FloorLight(float3 q, float up, float dist, float3 sun)
{
    float2 bent = FloorBent(q);
    float flat = max(length(sun.xz), 1e-3), reach = 70.0 + dist * 0.004;
    float2 way = sun.xz / flat, aside = float2(-way.y, way.x);
    float slope = (FloorNear(bent - way * reach, dist) - FloorNear(bent + way * reach, dist)) / (2.0 * reach);
    float across = (FloorNear(bent - aside * reach, dist) - FloorNear(bent + aside * reach, dist)) / (2.0 * reach);
    float facing = (slope * flat + sun.y) / sqrt(1.0 + slope * slope + across * across);
    float puff = FloorPuff(q, dist), relief = puff - FloorPuff(q + sun * lerp(28.0, 80.0, smoothstep(500.0, 6000.0, dist)), dist);
    float high = saturate((up + FloorSunk - FloorLowest) / FloorTall);
    float hidden = 0.0;
    [unroll] for (int k = 0; k < 2; k++)
    {
        float away = 400.0 + k * 800.0;
        hidden = max(hidden, (FloorNear(bent + way * away, dist) - up) / away - sun.y / flat);
    }
    float open = 1.0 - smoothstep(0.0, 0.5, hidden);
    float noon = smoothstep(0.15, 0.4, sun.y);
    float faces = facing + max(FloorNoonSun - sun.y, 0.0) * 0.92;
    float lit = saturate(smoothstep(0.2, 0.8, high) * smoothstep(0.4, 0.95, faces) * 0.95 + relief * 0.5 + puff * 0.35);
    float crown = smoothstep(0.55, 0.85, high + puff * 0.4) * smoothstep(0.8, 0.97, faces + relief * 0.25) * saturate(0.55 + puff * 1.6 + relief * 2.4);
    float3 day = FloorSteps(float3(0.035, 0.05, 0.088), float3(0.092, 0.115, 0.157), float3(0.25, 0.283, 0.335), lit) * (1.0 + 0.8 * puff + 0.5 * relief) + crown * float3(0.7, 0.68, 0.63);
    float gilt = saturate(smoothstep(-0.12, 0.62, facing + relief * 0.7) * lerp(0.35, 1.0, open) + puff * 0.55 - 0.03) * smoothstep(-0.07, 0.01, sun.y);
    float3 shade = lerp(float3(0.045, 0.04, 0.065), float3(0.1, 0.085, 0.125), saturate(high + puff * 0.8));
    float3 ember = lerp(float3(1.06, 0.93, 0.83), 1.0, smoothstep(0.02, 0.11, sun.y));
    float3 low = FloorSteps(shade, float3(0.27, 0.18, 0.13) * ember, float3(0.8, 0.53, 0.27) * ember, gilt) * (1.0 + 0.7 * puff + 0.6 * relief);
    float skyLight = dot(_AmbientTop, Luminance709);
    return lerp(low * saturate(skyLight / FloorLowSky), day * saturate(skyLight / FloorNoonSky), noon);
}

float CastDensity(float3 p, float3 q, float dist, float whole, out float local)
{
    float up = p.y - _CloudBase;
    local = saturate(up / CastDeep);
    if (up > CastDeep + CastSag) return 0.0;
    float way, floorSeen = FloorShare();
    float ground = 0.0;
    [branch] if (floorSeen > 0.0)
    {
        ground = FloorDensity(q, up, abs(dist), whole, local);
        if (floorSeen >= 1.0) return ground;
        local = saturate(up / CastDeep);
    }
    float cover = CastCover(q.xz, whole, way) + (dist > 0.0 ? 2.0 * smoothstep(CastClosesFrom, CastClosesTo, dist) : 0.0);
    cover -= CastOpens * (1.0 - smoothstep(-0.2, 0.9, cover));
    if (cover < -CastRagged)
    {
        local = ground * floorSeen > 0.0 ? local : 1.0;
        return ground * floorSeen;
    }
    way = smoothstep(0.15, 0.6, way);
    CastWay = way;
    float sag = Noise2(q.xz / 8000.0, 0.83) * CastSag;
    float deep = CastDeep * smoothstep(-0.4, lerp(CastWall, CastWedge, way), cover);
    float stepLong = dist < 0.0 ? FluffLightStep : 25.0 + dist * 0.006;
    float rag = FluffRead(q + 390.0, stepLong, 2400.0, FluffShown(stepLong, 2400.0), false) - 0.3;
    if (dist >= 0.0 && dist < 15000.0) rag += (0.5 - FluffRead(q, stepLong, 750.0, FluffShown(stepLong, 750.0), true)) * 0.75;
    if (dist >= 0.0 && dist < 7000.0) rag += (0.5 - FluffRead(q + 150.0, stepLong, 160.0, FluffShown(stepLong, 160.0) * (1.0 - dist / 7000.0), true)) * 0.6;
    rag *= CastRough;
    float bottom = CastLowest + sag, frays = saturate(1.0 - cover);
    float top = bottom + deep * (1.0 + 0.8 * rag * frays);
    bottom = min(bottom + frays * max(rag + 0.1, 0.0) * CastFrays, top - 0.35 * deep);
    float v = saturate(cover * 1.5 + 0.2 - rag * CastRagged * (1.0 - saturate(cover * 0.6)));
    v *= smoothstep(bottom - 40.0, bottom + 160.0, up) * (1.0 - smoothstep(top - 0.5 * deep, top, up));
    return lerp(v * v * CastDense, ground, floorSeen);
}

TEXTURE2D(_CloudWander);
static const float WanderSpan = 24000.0;
static const float SheetFrom = 5000.0, SheetTo = 5350.0;
static bool FairHere = false;

float HeapsDensity(float3 p, float dist, out float local, out float storm)
{
    local = 0.0;
    storm = 0.0;
    float gather = saturate(_CloudFluff);
    float seaForm = SeaShapesClouds ? saturate(_CloudSea) * (1.0 - gather) : 0.0;
    float layer = (p.y - _CloudBase) / (_CloudTop - _CloudBase);
    if (layer < 0.0 || layer > 1.0) return 0.0;
    float2 lean = _CloudWindDir * layer * 2500.0;
    float3 q = float3(p.x + _CloudWind.x + _CloudBy.x - lean.x, p.y - _CloudWind.y * 0.3, p.z + _CloudWind.z + _CloudBy.z - lean.y);
    float2 warp, wander;
    [branch] if (gather > 0.0)
    {
        float4 wandered = SAMPLE_TEXTURE2D_LOD(_CloudWander, sampler_CloudFoot, q.xz / WanderSpan, 0);
        warp = wandered.xy;
        wander = wandered.zw;
    }
    else warp = wander = WarpAt(q.xz);
    float4 wide = 0.0;
    [branch] if (!FairHere) wide = RegionWide(p.xz - lean);
    float4 rg = Region(p.xz - lean + warp * 9000.0);
    float2 isles = p.xz - lean + warp * 500.0;
    float landKept = gather > 0.0 ? (1.0 - CastOver) * (1.0 - gather * smoothstep(LandCapFrom, LandCapGone, wide.a)) : 1.0;
    float land = LandAt(isles) * landKept;
    float2 bulge = 0.0;
    if (layer > TallBulgeFrom && max(max(wide.g * 4.0, NearStormTower(wide)), land) > 0.05)
    {
        float turn = layer * TallBulgeTurns + warp.x * 6.0;
        bulge = (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / TallBulgeSize, 0).r - 0.5) * float2(cos(turn), sin(turn))
            * TallBulge * smoothstep(TallBulgeFrom, TallBulgeFull, layer);
    }
    if (bulge.x != 0.0)
        land = LandAt(isles + bulge) * landKept;
    float towers = land;
    if (max(wide.g, wide.b) > 0.001)
        towers = max(saturate(RegionAt(p.xz - lean + warp * StormWobble + bulge, 1.0).g * TowersBroad), land);
    rg.r = max(rg.r, land * 1.2);
    float4 front = 0.0;
    [branch] if (!FairHere || (p.y >= SheetFrom && p.y <= SheetTo)) front = Region2(p.xz - lean + warp * 7000.0 + StrayOver(q.xz, 6000.0) * 3000.0);
    float rainSheet = front.b;
    float sheetBase = 0.2 * (1.0 - smoothstep(0.12, 0.75, rainSheet));
    storm = max(max(rg.b * lerp(0.35, 1.0, saturate(max(towers, rg.a - 0.5))), rg.a * 0.5), rainSheet * sqrt(rainSheet) * 0.8);
    float sheets = max(MidLayer(p, q, MarchLod(p, dist, MidLayerTexel)) * saturate(1.0 - front.g * 1.6), Anvil(q, layer, p.xz - lean + warp * StormWobble, dist >= 0.0));
    float boost = 1.0 + 1.5 * storm;

    float air = saturate(max(rg.r * _CloudCoverage, rg.a * 1.4));
    float type = saturate(0.75 + (KindAt(q.xz) - 0.5) * 0.5 - smoothstep(0.5, 0.8, air) * 0.9 - rainSheet * 2.0);
    float2 seaBend = 0.0;
    [branch] if (seaForm > 0.0)
    {
        float seaTwist = layer * SeaBendTurns + warp.x * 6.0;
        seaBend = (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / SeaBendSize + 0.23, 0).r - 0.5) * float2(cos(seaTwist), sin(seaTwist)) * SeaBend * seaForm;
    }
    float2 cells = Footprints(q.xz + warp * 3000.0 + seaBend, 24000.0);
    float2 heapCells = cells;
    float2 wobble = 0.0;
    [branch] if (gather > 0.0)
    {
        float twist = layer * GatherWobbleTurns + warp.y * 6.0;
        wobble = (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / GatherWobbleSize + 0.47, GatherWobbleLod).r - 0.5) * float2(cos(twist), sin(twist)) * GatherWobble;
        heapCells = lerp(cells, FootprintsRound((q.xz + wander * 3000.0 + wobble + seaBend) * GatherScale + GatherShift, 24000.0), gather);
    }
    float foot = saturate((heapCells.r - (1.0 - air * (0.8 + 0.4 * heapCells.g) * lerp(1.0, GatherFat, gather))) / 0.5);
    float2 push = PushAt(q.xz);
    float small = Footprints(q.xz * 4.0 + warp * 1500.0 + push * 2400.0, 24000.0).r;
    float sheet = saturate((small * 0.85 + cells.r * 0.15 - (1.0 - air * (1.2 + 0.3 * cells.g))) / 0.35);
    float heap = foot;
    type = lerp(type, 1.0, gather * (1.0 - smoothstep(FairSheetFrom, FairSheetGone, rg.a)) * (1.0 - saturate(rainSheet / FairRainGone)));
    type = saturate(type + GatherHeaped * gather * smoothstep(0.3, 0.6, type));
    foot = lerp(sheet, foot, type);
    float heads = 0.0;
    [branch] if (!FairHere) heads = Footprints(q.xz * 0.4 + 5000.0, 24000.0).r;
    float mass = saturate(towers * 2.0) * (0.6 + 0.4 * heads);
    float core = saturate((rg.b - 0.03) / 0.75) * smoothstep(0.2, 0.6, rg.a);
    storm = max(storm, StormBaseShade * core);
    float mountain = 0.0;
    float towering = max(seaForm, FluffTower * gather);
    [branch] if (towering > 0.0)
    {
        mountain = gather > 0.0 ? Swells(q.xz + wander * 3000.0 + wobble * CottonTowerWanders) : SeaMountains(q.xz + warp * 3000.0, 64.0, 0.0);
        float widen = 1.0 + SeaMountainWide * saturate(mountain) * towering;
        heap = 1.0 - pow(saturate(1.0 - heap), widen);
        foot = 1.0 - pow(saturate(1.0 - foot), widen);
    }
    float low = lerp((0.03 + 0.06 * cells.g) * (0.55 + 0.45 * small), lerp(0.16, GatherTall * (0.6 + 0.4 * heapCells.g), gather), type) * lerp(1.0, 0.015 + 0.985 * lerp(pow(heap, 1.35), 1.0 - pow(saturate(1.0 - heap), CottonDome), gather), type);
    [branch] if (towering > 0.0) low = min(low * (1.0 + max(mountain, -0.3) * towering * type), 0.95);
    float tower = smoothstep(0.0, 0.8, towers) * 0.6 * (0.5 + 0.5 * heads);
    float dark = max(rg.b, wide.b);
    float stormy = smoothstep(0.0, 0.2, max(core, saturate((wide.b - 0.03) / 0.75)));
    float stormTower = stormy * lerp(StormFoot, StormSummit(dark) * (0.94 + 0.06 * heads), smoothstep(0.0, StormFull, towers));
    float top = max(low, max(tower * (1.0 - stormy), max(smoothstep(0.0, 1.0, core) * StormDeck, stormTower)));
    float sheetTop = sheetBase + smoothstep(0.0, 0.6, rainSheet) * (0.22 + 0.08 * cells.g) * (1.0 - 0.6 * sheetBase / 0.2);
    float sheetRim = saturate((rainSheet - (1.0 - cells.r * 0.7 - small * 0.3) * 0.35 * (1.0 - rainSheet)) * 2.4);
    float sheetBottom = max(0.0, sheetBase + (small - 0.5) * 0.03 * saturate(rainSheet * 3.0));
    float solid = foot * lerp(1.0, smoothstep(0.05, 0.24, foot), type);
    float deckRim = saturate(core * 2.0 - DeckRagged * (1.0 - cells.r)) * (1.0 - smoothstep(StormDeck, StormDeck * 1.6, layer));
    float towerRim = stormy * saturate(towers / (StormSkin * lerp(0.45, 1.0, StormSize(dark)))) * 0.45;
    float rim = max(solid * (1.0 - stormy * smoothstep(low, low + 0.04, layer)), max(mass * (1.0 - stormy), max(deckRim, towerRim)));
    float bottom = 0.0;
    if (sheetRim >= 0.02 && sheetTop > top && layer < sheetTop)
    {
        if (sheetBottom <= top)
        {
            top = sheetTop;
            rim = max(rim, sheetRim);
        }
        else if (layer > sheetBottom)
        {
            top = sheetTop;
            rim = sheetRim;
            bottom = sheetBottom;
        }
    }
    if (rim < 0.02 || layer >= top)
    {
        local = _CloudFluff > 0.0 && sheets > 0.0 ? TuftLit(p.y) : 1.0;
        return sheets * boost;
    }
    float deck = saturate(1.0 - type * 1.6) * (1.0 - saturate((top - 0.25) * 3.0));
    float lift = 0.0, scud = 0.0;
    if (deck > 0.0)
    {
        scud = deck * smoothstep(ScudFrom, ScudFull, (warp.y + 0.5) * 0.6 + (push.y + 0.5) * 0.4);
        lift = min(DeckLift * scud, (top - bottom) * DeckLiftShare);
    }
    if (layer < bottom + lift)
    {
        local = 0.25;
        return max(ScudAt(q, (layer - bottom) / lift, scud, dist), sheets) * boost;
    }
    float thick = top - bottom;
    bottom += lift;
    local = (layer - bottom) / (top - bottom);
    float cotton = gather * (1.0 - deck) * (1.0 - stormy) * (1.0 - saturate(towers * 4.0));
    float tall = saturate((top - 0.25) * 3.0) * (1.0 - cotton);
    float roof = lerp(pow(saturate(1.0 - local), lerp(0.3, 0.8, type)), saturate((top - layer) / 0.18), tall);
    float side = saturate(rim * lerp(2.2, 1.3, type));
    float heaped = max(tall, stormy * saturate(deckRim * 2.0));
    float curl = BaseCurl * heaped * (1.0 - saturate(side * 3.0));
    if (tall > 0.0)
        side = lerp(side, saturate((side - TallTaper * local * local) / TallSoftSide), tall);
    [branch] if (seaForm > 0.0)
        side = lerp(side, saturate((side - SeaDome * local * local) / (1.0 - SeaDome * 0.5)), seaForm * (1.0 - tall));
    [branch] if (gather > 0.0 && mountain > 0.0)
    {
        float rising = saturate(mountain) * FluffTower * gather * type;
        side = lerp(side, saturate((side - FluffTowerTaper * local * local) / (1.0 - FluffTowerTaper * 0.5)), rising);
    }
    [branch] if (cotton > 0.0) roof = lerp(roof, 1.0 - pow(saturate(local), CottonRoof), cotton);
    float baseVaries = gather * type * (1.0 - stormy);
    float envelope = side * roof * saturate((layer - bottom - max(curl, CottonBaseVaries * (push.x + 0.5) * baseVaries)) / max(lerp(0.012, BaseSoft, heaped), CottonBaseSoft * baseVaries));
    float towerCarved = towerRim > 0.0 ? stormy : 0.0;
    float carve = lerp(lerp(lerp(0.5, 0.8, type), 0.7, tall), lerp(StormCarveLight, 0.7, StormSize(dark)), towerCarved);
    if (envelope < 0.03) return sheets * boost;
    float big = lerp(lerp(lerp(0.25, 0.5, type), 0.8, tall), lerp(0.8, StormLumps, StormSize(dark)), towerCarved);
    float3 qd = q + float3(push.x * DeckPush + warp.x * DeckWander, 0.0, push.y * DeckPush + warp.y * DeckWander) * deck;
    float lumps = 0.0;
    if (deck < 1.0)
        lumps = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, qd / 1500.0 + 0.31, 0).r * (1.0 - deck);
    float heavy = 1.0;
    if (deck > 0.0)
    {
        float whole = StormSize(dark) * saturate(core * 2.0);
        heavy = lerp(DeckHeavyAt(q.xz, push), 1.0, DeckHeartWhole * whole);
        float coarse = warp.x + 0.5;
        float broad = smoothstep(0.35, 0.65, coarse), mixed = 0.0;
        if (broad < 1.0)
            mixed = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, qd / 1000.0 + 0.17, 0).r * (1.0 - broad);
        if (broad > 0.0)
            mixed += SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, qd / 2400.0 + 0.53, 0).r * broad;
        lumps += mixed * deck;
        carve *= lerp(1.0, lerp(DeckSmooth, DeckRough, saturate(coarse * 0.6 + heavy * 0.6)), deck * (1.0 - whole));
    }
    float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, qd / 4000.0, 0).r * big + lumps * (1.0 - big);
    float v = envelope - carve * (1.0 - n) * (1.0 - StormHeartWhole * towerCarved * envelope) - 0.03;
    float whole = smoothstep(0.0, CottonWhole, envelope);
    [branch] if (cotton > 0.0) v = lerp(v, (envelope - CottonFrom) * CottonSteep + (n - 0.5) * CottonLumps * (dist < 0.0 ? CottonLightLumps : 1.0) * whole, cotton);
    float detail = dist < 0.0 ? 0.0 : 1.0 - smoothstep(25000.0, 50000.0, dist), wispy = 0.5;
    if (detail > 0.0 && v > -0.15)
    {
        float3 dq = qd + float3(0, _CloudWind.y, 0);
        float dn = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, dq / 600.0, _CloudFluff > 0.0 ? max(log2((25.0 + dist * 0.006) * 32.0 / 600.0) - FluffErodeSharp, 0.0) : 0.0).r;
        float fine = 1.0 - smoothstep(3000.0, 12000.0, dist);
        if (fine > 0.0)
            dn = lerp(dn, dn * 0.65 + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, dq / 150.0 + 0.37, _CloudFluff > 0.0 ? max(log2((25.0 + dist * 0.006) * 32.0 / 150.0) - FluffErodeSharp, 0.0) : 0.0).r * 0.35, fine);
        wispy = lerp(0.5, dn, detail);
        float erode = lerp(1.0 - dn, dn, saturate(local * 3.0 + tall + SeaBillowed * seaForm));
        v -= erode * lerp(lerp(0.3, 0.15, type), 0.15, tall) * detail * (1.0 - (1.0 - SeaErodeKept * lerp(1.0, SeaNoonErodeKept, smoothstep(0.35, 0.6, _SunDirection.y))) * seaForm) * lerp(1.0, FluffFarErodeKept, gather * smoothstep(FluffFarErodeFrom, FluffFarErodeTo, dist)) * (1.0 - saturate(v * FluffErodeSolid) * gather) * (1.0 - cotton);
    }
    [branch] if (seaForm > 0.0 && detail > 0.0 && v > -SeaLumpEats * 0.5)
        v -= SeaLumps(qd + float3(0, _CloudWind.y, 0), v, local, dist) * (1.0 - deck) * (1.0 - tall) * lerp(1.0, SeaTowerLumpsKept, saturate(mountain) * seaForm);
    [branch] if (_CloudFluff > 0.0 && (detail > 0.0 || dist < 0.0) && v > -FluffEats * 0.5)
        v -= Fluff(qd + float3(0, _CloudWind.y, 0), v, lerp(0.6, 1.0, saturate(type + tall)) * (1.0 - deck), dist) * lerp(1.0, FluffCrown, saturate(local * 2.0 - 0.6)) * lerp(1.0, CottonBillows * (dist < 0.0 ? CottonLightLumps : 1.0) * whole, cotton);
    float body = lerp(1.0, lerp(DeckThin, DeckDense, heavy), deck) * thick / (top - bottom);
    float edge = lerp(4.0, dist < 0.0 ? FluffLightEdge : FluffEdge, saturate(_CloudFluff) * (1.0 - deck));
    [branch] if (seaForm > 0.0 && dist >= 0.0) edge = lerp(edge, edge * SeaEdgeSoft * lerp(1.0, SeaTowerSoft, saturate(mountain)) * lerp(SeaNearSoft, 1.0, smoothstep(SeaNearFrom, SeaNearTo, dist)), seaForm * (1.0 - deck));
    float shaped = saturate(v * edge);
    [branch] if (cotton > 0.0 && dist < 0.0) shaped = lerp(shaped, pow(saturate(v * CottonEdge), CottonToe) * CottonLightDense, cotton);
    [branch] if (cotton > 0.0 && dist >= 0.0)
    {
        float toe = pow(saturate(v * CottonEdge), CottonToe);
        float wisps = CottonWisps * (1.0 - wispy) * saturate(1.0 - v * CottonWispsWithin);
        shaped = lerp(shaped, toe * (1.0 - saturate(wisps)), cotton);
    }
    float fringed = max(saturate(_CloudFluff), seaForm * SeaFringeKept * (1.0 - smoothstep(0.35, 0.6, _SunDirection.y)));
    [branch] if (fringed > 0.0 && dist >= 0.0) shaped = max(shaped, FluffFringe * fringed * (1.0 - deck) * (1.0 - cotton) * smoothstep(-FluffFringeReach, 0.0, v) * (1.0 - storm));
    return max(shaped * 2.0 * lerp(0.6, 1.0, saturate(type + tall + rainSheet)) * body * lerp(1.0, GatherDense, gather * type * (1.0 - deck)), sheets) * boost;
}

TEXTURE2D(_CloudFields);
static const float FieldsSpan = 120000.0, LandCloudReaches = 4500.0, FarOffTheMap = 50000.0, LightLeast = 0.004, CastShareEvery = 1500.0;
static bool PlainHere = false, PlainOwnAir = false, PlainLumpy = true, CastKnown = false;
static float CastShareNow = 0.0, CastWholeNow = 0.0;
static float2 PlainAir = 0.0;
static float DampMost = 1.0;

bool LandCloudNear(float2 xz)
{
    float close = 0.0;
    [unroll] for (int isle = 0; isle < 4; isle++)
    {
        float2 off = xz - _CloudLand4[isle].xy;
        float reach = _CloudLand4[isle].w > 0.0 ? rsqrt(max(_CloudLand4[isle].z, 1e-12)) + LandCloudReaches : 0.0;
        close = max(close, reach * reach - dot(off, off));
    }
    return close > 0.0;
}

float3 PlainPlace(float3 p, out float layer, out float2 lean)
{
    layer = (p.y - _CloudBase) / (_CloudTop - _CloudBase);
    lean = _CloudWindDir * layer * 2500.0;
    return float3(p.x + _CloudWind.x + _CloudBy.x - lean.x, p.y - _CloudWind.y * 0.3, p.z + _CloudWind.z + _CloudBy.z - lean.y);
}

float3 PlainField(float layer, float3 q, float4 wander)
{
    float twist = layer * GatherWobbleTurns + wander.y * 6.0;
    float2 wobble = (SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / GatherWobbleSize + 0.47, GatherWobbleLod).r - 0.5) * float2(cos(twist), sin(twist)) * GatherWobble;
    return SAMPLE_TEXTURE2D_LOD(_CloudFields, sampler_CloudFoot, (q.xz + wander.zw * 3000.0 + wobble) / FieldsSpan, 0).rgb;
}

float PlainHeap(float3 field, float air, out float top, out float mountain)
{
    float heap = saturate((field.r - (1.0 - air * (0.8 + 0.4 * field.g) * GatherFat)) / 0.5);
    mountain = field.b;
    heap = 1.0 - pow(1.0 - heap, 1.0 + SeaMountainWide * saturate(mountain) * FluffTower);
    top = min(GatherTall * (0.6 + 0.4 * field.g) * (0.015 + 0.985 * (1.0 - pow(1.0 - heap, CottonDome))) * (1.0 + max(mountain, -0.3) * FluffTower), 0.95);
    return heap * smoothstep(0.05, 0.24, heap);
}

float PlainEnvelope(float layer, float2 qxz, float rim, float top, float mountain, bool light, out float local)
{
    local = layer / top;
    float side = saturate(rim * 1.3);
    side = lerp(side, saturate((side - FluffTowerTaper * local * local) / (1.0 - FluffTowerTaper * 0.5)), saturate(mountain) * FluffTower);
    float base = 1.0;
    [branch] if (layer < CottonBaseVaries + CottonBaseSoft) base = saturate((layer - CottonBaseVaries * (light && !PlainLumpy ? 0.5 : PushAt(qxz).x + 0.5)) / CottonBaseSoft);
    return side * (1.0 - local * local * local) * base;
}

float HeapStuff(float envelope, float local, float3 q, float dist)
{
    float whole = smoothstep(0.0, CottonWhole, envelope);
    float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 4000.0, 0).r * 0.5 + SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 1500.0 + 0.31, 0).r * 0.5;
    float v = (envelope - CottonFrom) * CottonSteep + (n - 0.5) * CottonLumps * whole;
    float detail = 1.0 - smoothstep(25000.0, 50000.0, dist), wispy = 0.5;
    if (detail > 0.0 && v > -FluffEats * 0.5)
    {
        float3 dq = q + float3(0, _CloudWind.y, 0);
        [branch] if (v > -0.15 && v < 1.0 / CottonWispsWithin)
        {
            float dn = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, dq / 600.0, max(log2((25.0 + dist * 0.006) * 32.0 / 600.0) - FluffErodeSharp, 0.0)).r;
            float fine = 1.0 - smoothstep(3000.0, 12000.0, dist);
            if (fine > 0.0)
                dn = lerp(dn, dn * 0.65 + SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, dq / 150.0 + 0.37, max(log2((25.0 + dist * 0.006) * 32.0 / 150.0) - FluffErodeSharp, 0.0)).r * 0.35, fine);
            wispy = lerp(0.5, dn, detail);
        }
        v -= Fluff(dq, v, 1.0, dist) * lerp(1.0, FluffCrown, saturate(local * 2.0 - 0.6)) * CottonBillows * whole;
    }
    float toe = pow(saturate(v * CottonEdge), CottonToe);
    return toe * (1.0 - saturate(CottonWisps * (1.0 - wispy) * saturate(1.0 - v * CottonWispsWithin))) * 2.0;
}

float HeapStuffLight(float envelope, float local, float3 q)
{
    float v = (envelope - CottonFrom) * CottonSteep;
    [branch] if (PlainLumpy)
    {
        float whole = smoothstep(0.0, CottonWhole, envelope);
        float n = SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 4000.0, 0).r * 0.5 + SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, q / 1500.0 + 0.31, 0).r * 0.5;
        v += (n - 0.5) * CottonLumps * CottonLightLumps * whole;
        v -= Fluff(q + float3(0, _CloudWind.y, 0), v, 1.0, -1.0) * lerp(1.0, FluffCrown, saturate(local * 2.0 - 0.6)) * CottonBillows * CottonLightLumps * whole;
    }
    return pow(saturate(v * CottonEdge), CottonToe) * CottonLightDense * 2.0;
}

float PlainHeaps(float3 p, float dist, out float local, out float storm)
{
    local = 0.0;
    storm = 0.0;
    CastHere = 0.0;
    float layer;
    float2 lean;
    float3 q = PlainPlace(p, layer, lean);
    if (layer < 0.0 || layer > 1.0) return 0.0;
    local = 1.0;
    float4 wander = SAMPLE_TEXTURE2D_LOD(_CloudWander, sampler_CloudFoot, q.xz / WanderSpan, 0);
    float top, mountain, sheets = 0.0;
    float3 field = PlainField(layer, q, wander);
    float rim = PlainHeap(field, DampMost, top, mountain);
    [branch] if (p.y >= SheetFrom && p.y <= SheetTo) sheets = MidLayer(p, q, MarchLod(p, dist, MidLayerTexel));
    [branch] if (sheets <= 0.0 && (rim < 0.02 || layer >= top)) return 0.0;
    PlainAir = Region(p.xz - lean + wander.xy * 9000.0).ra;
    storm = PlainAir.y * 0.5;
    float boost = 1.0 + 1.5 * storm;
    [branch] if (sheets > 0.0) sheets *= saturate(1.0 - Region2(p.xz - lean + wander.xy * 7000.0 + StrayOver(q.xz, 6000.0) * 3000.0).g * 1.6) * boost;
    rim = PlainHeap(field, saturate(max(PlainAir.x * _CloudCoverage, PlainAir.y * 1.4)), top, mountain);
    if (rim < 0.02 || layer >= top)
    {
        local = sheets > 0.0 ? TuftLit(p.y) : 1.0;
        return sheets;
    }
    float envelope = PlainEnvelope(layer, q.xz, rim, top, mountain, false, local);
    if (envelope < 0.03) return sheets;
    return max(HeapStuff(envelope, local, q, dist) * boost, sheets);
}

float PlainLight(float3 p, float2 damp)
{
    float layer;
    float2 lean;
    float3 q = PlainPlace(p, layer, lean);
    if (layer < 0.0 || layer > 1.0) return 0.0;
    float4 wander = SAMPLE_TEXTURE2D_LOD(_CloudWander, sampler_CloudFoot, q.xz / WanderSpan, 0);
    [branch] if (PlainOwnAir) damp = SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_CloudRegion, (p.xz - lean + wander.xy * 9000.0 - _CloudRegionRect.xy) * _CloudRegionRect.z, 0).ra;
    float top, mountain, local;
    float rim = PlainHeap(PlainField(layer, q, wander), saturate(max(damp.x * _CloudCoverage, damp.y * 1.4)), top, mountain);
    if (rim < 0.02 || layer >= top) return 0.0;
    float envelope = PlainEnvelope(layer, q.xz, rim, top, mountain, true, local);
    if (envelope < 0.03) return 0.0;
    return HeapStuffLight(envelope, local, q) * (1.0 + 0.75 * damp.y);
}

float Density(float3 p, float dist, out float local, out float storm)
{
    CastHere = 0.0;
    float whole = CastWholeNow, cast = CastShareNow;
    [branch] if (_CloudFluff > 0.0 && !CastKnown) cast = CastShare(p.xz, whole);
    CastOver = cast;
    float heaps = 0.0;
    local = 0.0;
    storm = 0.0;
    [branch] if (cast < 1.0)
    {
        [branch] if (PlainHere && dist >= 0.0) heaps = PlainHeaps(p, dist, local, storm);
        else if (PlainHere) heaps = PlainLight(p, PlainAir);
        else heaps = HeapsDensity(p, dist, local, storm);
        heaps = max(heaps - CastClears * smoothstep(0.4, 1.0, cast), 0.0);
    }
    [branch] if (cast > 0.0 && p.y > _CloudBase)
    {
        float2 lean = _CloudWindDir * (p.y - _CloudBase) / (_CloudTop - _CloudBase) * 2500.0;
        float castLocal;
        float sheet = CastDensity(p, float3(p.x + _CloudWind.x + _CloudBy.x - lean.x, p.y - _CloudWind.y * 0.3, p.z + _CloudWind.z + _CloudBy.z - lean.y), dist, whole - CastGathers * (1.0 - cast), castLocal);
        CastHere = sheet > 0.0 ? sheet / (sheet + heaps) : 0.0;
        local = heaps + sheet > 0.0 ? lerp(local, castLocal, CastHere) : cast < 1.0 ? min(local, castLocal) : castLocal;
        return heaps + sheet;
    }
    return heaps;
}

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

bool AboveEveryCloud(float3 p)
{
    ClearAir air = OverHead(p);
    [branch] if (air.room <= 0.0 && _CloudFluff <= 0.0) air = BetweenHeaps(p, air);
    return air.room > 0.0;
}

static const float FarHeapFrom = 9000.0, FarHeapWhole = 16000.0, FarHeapMeltsFrom = 34000.0, FarHeapMelted = 62000.0, FarHeapMeltHeld = 1.1, FarHeapHazeKept = 0.2;
static const float3 FarHeapReach = float3(120.0, 320.0, 750.0), FarHeapWeights = float3(0.4, 0.35, 0.25), FarHeapInside = float3(350.0, 750.0, 1300.0);
static const float FarHeapUp = 0.45, FarHeapDense = 4.0, FarHeapNarrow = 0.4, FarHeapWideAcross = 2.2, FarHeapWideBySun = 0.5, FarHeapInsideAcross = 0.3, FarHeapFoldsDark = 1.0, FarHeapSunHalf = 0.12, FarHeapSunSets = -0.018, FarHeapSunGone = -0.045;
static const float4 FarHeapOpens = float4(0.38, 0.82, 0.87, 1.0), FarHeapOpensAcross = float4(0.1, 0.6, 0.65, 1.0);
static const float FarHeapDiscHeld = 5.0, FarHeapDiscFrom = 0.9985, FarHeapDiscTo = 0.9997;
static const float3 FringeBySun = float3(1.75, 1.17, 0.35), FringeRound = float3(0.78, 0.31, 0.083), FringeFar = float3(0.25, 0.09, 0.037), LitAcross = float3(0.85, 0.51, 0.21), FringeDeep = float3(0.42, 0.17, 0.07), FringeGlow = float3(0.72, 0.29, 0.09);
static const float3 BodyBySun = float3(0.066, 0.034, 0.034), BodyRound = float3(0.026, 0.015, 0.023), BodyAcross = float3(0.037, 0.032, 0.047);

float FarHeapShare(float t)
{
    if (SeaOfCloudSeen()) return 0.0;
    return saturate(_CloudRim.x) * saturate(_CloudGold.x) * smoothstep(FarHeapFrom, FarHeapWhole, t) * smoothstep(FarHeapSunGone, FarHeapSunSets, _SunDirection.y) * GlowLeaves();
}

float3 FarHeapWay(float3 d, float3 sun, float mu, out float reach, out float across)
{
    float3 aside = (sun - d * mu) / max(sqrt(max(1.0 - mu * mu, 0.0)), 0.02);
    float round = smoothstep(0.995, 0.96, mu);
    across = smoothstep(0.7, 0.2, mu);
    reach = lerp(lerp(FarHeapNarrow, 1.0, smoothstep(0.8, 0.97, mu)) + FarHeapWideBySun * smoothstep(0.93, 0.985, mu), FarHeapWideAcross, across);
    return normalize(aside * round + float3(0.0, FarHeapUp + 1.0 - round, 0.0));
}

float3 FarHeapLight(float3 p, float3 sun, float mu, float lit)
{
    float across = smoothstep(0.7, 0.2, mu), bySun = smoothstep(0.93, 0.985, mu);
    float3 fringe = lerp(lerp(FringeFar, FringeRound, smoothstep(0.75, 0.87, mu)), FringeBySun, smoothstep(0.93, 0.98, mu));
    float3 shade = lerp(BodyRound, BodyBySun, smoothstep(0.85, 0.99, mu));
    float3 c = SunAt(p.y, sun);
    float most = max(c.r, max(c.g, c.b));
    float3 dark = lerp(shade, BodyAcross, across);
    float3 middle = lerp(min(fringe, lerp(FringeDeep, FringeGlow, bySun)), LitAcross * float3(0.36, 0.31, 0.33), across);
    float4 opens = lerp(FarHeapOpens, FarHeapOpensAcross, across);
    float3 seen = lit < opens.y ? lerp(dark, middle, smoothstep(opens.x, opens.y, lit)) : lerp(middle, lerp(fringe, LitAcross, across), smoothstep(opens.z, opens.w, lit));
    return seen * most / (most + FarHeapSunHalf);
}

float LightReaching(float3 p, float3 sun, int samples, bool far, bool farHeap, float3 d, float mu)
{
    float3 way = 0.0;
    float reach = 0.0, across = 0.0, lit = 0.0, least = 1.0;
    [branch] if (farHeap)
    {
        way = FarHeapWay(d, sun, mu, reach, across);
        samples = 3;
    }
    bool plain = PlainHere;
    float2 damp = PlainAir;
    float depth = 0.0, step = samples >= 6 ? 60.0 : 60.0 * 3.61 * 1.9, t = 0.0, weight = 1.0;
    float modelled = max(saturate(_CloudSea), saturate(_CloudFluff));
    float reachKept = modelled > 0.0 ? lerp(1.0, SeaReachKept, modelled * (1.0 - smoothstep(0.08, 0.35, sun.y))) : 1.0;
    [loop] for (int j = 0; j < 6; j++)
    {
        if (j >= samples) break;
        t += step;
        float l, s, dens = 0.0;
        float3 which = float3(j == 0, j == 1, j == 2);
        float3 at = farHeap ? p + d * (dot(FarHeapInside, which) * lerp(1.0, FarHeapInsideAcross, across)) + way * (dot(FarHeapReach, which) * reach) : p + sun * t;
        bool above = false;
        [branch] if (plain)
        {
            PlainHere = true;
            PlainOwnAir = !far;
            PlainAir = damp;
        }
        else above = AboveEveryCloud(at);
        [branch] if (!above) dens = Density(at, -1.0, l, s);
        float clear = exp(-FarHeapDense * dens);
        lit += dot(FarHeapWeights, which) * clear;
        least = min(least, clear);
        depth += dens * step * weight;
        step *= 1.9;
        weight *= reachKept;
    }
    PlainHere = plain;
    PlainLumpy = true;
    PlainOwnAir = false;
    return farHeap ? lerp(lit, least, FarHeapFoldsDark * (1.0 - across)) : depth * _CloudDensity;
}

float DensityAlone(float3 p, bool lumpy)
{
    float l, s;
    bool above = AboveEveryCloud(p);
    PlainLumpy = lumpy;
    PlainOwnAir = true;
    float dens = 0.0;
    [branch] if (!above) dens = Density(p, -1.0, l, s);
    PlainLumpy = true;
    PlainOwnAir = false;
    PlainHere = false;
    return dens;
}

float3 FlashInCloud(float3 p)
{
    if (_FlashColor.r <= 0.0) return 0.0;
    float3 source = FlashSource(p);
    float3 toward = source - p;
    float away = length(toward);
    if (away > FlashFarthest) return 0.0;
    float depth = 0.0;
    [loop] for (int j = 0; j < 3; j++)
    {
        float3 q = p + toward * ((j + 0.5) / 3.0);
        float l, s;
        if (!AboveEveryCloud(q)) depth += Density(q, -1.0, l, s);
    }
    float od = depth * away / 3.0 * _CloudDensity;
    return _FlashColor.rgb * FlashGain * exp(-away / FlashReach) / (1.0 + FlashThrough * od);
}

static const float HazeLessHigh = 0.6;
static const float MurkSun = 0.9;
static const float MurkSkyLight = 0.3;
static const float StormShadeDepth = 0.75;
static const float RainShaft = 2.5;
static const float RainShaftGrey = 0.35;
static const float RainRagged = 700.0, RainRaggedWide = 3000.0;
static const float RainHazeFrom = 12000.0;
static const float RainHazeTo = 50000.0;
static const float HazeHighFrom = 2500.0;
static const float HazeHighTo = 9000.0;
static const float FarBandFrom = 60000.0;
static const int FarBandStrides = 10;
static const int FarBandSunSamples = 1;

float StormShadeBelow(float y)
{
    return 1.0 - smoothstep(_CloudBase + 2000.0, _CloudBase + 6000.0, y);
}

float RaysShown(float3 sun)
{
    if (_SunDisc < 0.5) return 0.0;
    return smoothstep(-0.1, -0.04, sun.y) * (1.0 - smoothstep(0.26, 0.34, sun.y));
}

static float Silver = 0.0;
static const float SilverInk = 0.002, SilverWhite = 0.4;
static const float3 SilverInkDeep = float3(0.052, 0.125, 1.0), SilverInkLight = float3(0.095, 0.24, 1.0);
static const float SilverDull = 12.0, SilverInkLightFrom = 0.012;
static const float SilverDeep = 0.16, SilverHighest = 0.55, SilverLineFalls = 20.0, SilverRound = 0.8, SilverRoundFalls = 9.0, SilverHalo = 1.2, SilverHaloFalls = 30.0;
static const float SilverBody = 0.15, SilverBase = 0.55, SilverSkin = 1.1, SilverSeeps = 0.42, SilverSeepsLess = 0.4, SilverFormShows = 0.12, SilverThin = 1.9, SilverThick = 0.6, SilverMost = 0.42;
static const float SilverFacing = 0.85, SilverFringe = 6.0, SilverFringeFocus = 7.0, SilverBurn = 55.0, SilverBurnFocus = 32.0;

float3 Silvered(float3 c)
{
    float lum = dot(c, Lum);
    float t = saturate(log2(max(lum, 1e-6) / SilverInk) / log2(SilverWhite / SilverInk));
    float3 hue = float3(0.05 + 0.35 * pow(t, 2.4), 0.13 + 0.42 * pow(t, 1.6), 1.0);
    hue = lerp(hue, float3(1.0, 0.98, 0.93), smoothstep(SilverWhite, 1.0, lum));
    float dull = saturate((1.0 - c.b * dot(hue, Lum) / max(lum, 1e-6)) * SilverDull);
    return lerp(c, hue * (lum / dot(hue, Lum)), Silver * dull);
}

float3 SilverSky(float3 d, float3 moon, float3 c)
{
    float up = saturate(d.y), away = acos(clamp(dot(d, moon), -1.0, 1.0));
    float share = lerp(SilverDeep * lerp(1.0, SilverHighest, up), 1.0, exp(-up * SilverLineFalls))
        + SilverRound * exp(-away * SilverRoundFalls) + SilverHalo * exp(-away * SilverHaloFalls);
    float lum = dot(c, Lum) * share;
    float3 ink = lerp(SilverInkDeep, SilverInkLight, saturate(lum / SilverInkLightFrom));
    return lerp(c, ink * (lum / dot(ink, Lum)), Silver);
}

float3 SilverCloud(float mu, float od, float local, float dens, float3 moonlight)
{
    float toward = saturate(mu);
    float skin = exp(-od * SilverSkin) + SilverSeeps * exp(-od * SilverSeepsLess);
    float scattered = SilverFacing + SilverFringe * pow(toward, SilverFringeFocus) + SilverBurn * pow(toward, SilverBurnFocus);
    float shade = SilverBody * lerp(SilverBase, 1.0, saturate(local * 1.5)) * (0.5 + 1.1 / (1.0 + SilverFormShows * od)) * lerp(SilverThin, SilverThick, saturate(dens));
    float lit = dot(moonlight, Lum) * scattered * skin;
    return Silvered((SilverMost * (1.0 - exp(-lit / SilverMost)) + dot(_AmbientTop, Lum) * shade).xxx);
}

float3 FarCloudMeltsInto(float3 d, float3 behind, float3 own)
{
    float3 glow = NightGlowAt(d);
    if (glow.r + glow.g + glow.b <= 0.0) return behind;
    float under, near, beyond;
    return lerp(SilverSky(d, normalize(_SunDirection), behind + glow), own, DeckAlong(d, under, near, beyond) * saturate(_Night.x));
}

static const float CloudSeenNowhere = 1.0e7;
static float CloudSeenAt = CloudSeenNowhere;

static const float3 GoldLight = float3(1.0, 0.5, 0.13);
static const float GoldShoulder = 0.62, GoldShoulderSpan = 0.3;
static const float GoldStormFrom = 0.16, GoldStormGone = 0.36, GoldStormyFrom = 0.02, GoldStormyGone = 0.15;

float3 Golden(float3 c, float gold)
{
    float most = max(c.r, max(c.g, c.b));
    return lerp(c, GoldLight * most, _CloudGold.w * gold) * lerp(1.0, _CloudGold.z, gold);
}

float3 GoldHeld(float3 c, float gold)
{
    float most = max(c.r, max(c.g, c.b));
    if (most <= GoldShoulder) return c;
    float held = GoldShoulder + GoldShoulderSpan * (1.0 - exp(-(most - GoldShoulder) / GoldShoulderSpan));
    return c * lerp(1.0, held / most, gold);
}

static const float SeaValleyDark = 0.35, SeaValleyRise = 1.6, SeaValleyHeight = 1400.0;
static const float RimBodyKept = 0.3, RimDeepens = 2.5, RimThroughHaze = 0.85;

float4 Clouds(float3 d, float3 sun, float2 pixel, float jitter, float3 behind)
{
    CloudSeenAt = CloudSeenNowhere;
    if (UnderTheHorizon(d) && !SeaOfCloudSeen()) return float4(0, 0, 0, 1);
    float3 camera = _WorldSpaceCameraPos;
    float3 o = float3(0.0, Earth + camera.y, 0.0);
    float start, end;
    if (!CloudLayerAlong(o, d, start, end)) return float4(0, 0, 0, 1);
    float scale = 1.0 / max(_CloudStepScale, 0.1);
    float ds = clamp(25.0 + start * 0.006, 25.0, 400.0) * scale;
    float farFrom = max(start, FarBandFrom);
    float farStride = max(end - farFrom, 0.0) / FarBandStrides;
    bool inFarBand = start >= FarBandFrom;
    float t = inFarBand ? farFrom + farStride * jitter : start + min(ds * EmptyStride, EmptyStrideMost) * jitter;

    float mu = dot(d, sun);
    float phase = lerp(Phase(mu, -0.15), Phase(mu, 0.7), 0.45);
    float body = lerp(1.0, LowSunBody, RaysShown(sun));
    float rim = _CloudRim.x * GlowLeaves() * smoothstep(0.2, 0.9, mu);
    float rimLobe = rim > 0.0 ? GlowLeaves() * _CloudRim.z * Phase(mu, _CloudRim.y) * smoothstep(0.2, 0.5, mu) : 0.0;
    float breaks = SunBreaksThrough(sun);
    float3 underGlow = breaks > 0.0 ? SunAt(0.0, sun) * BreakUnderGlow * breaks * lerp(1.0, phase, 0.5) : 0.0;
    float3 lightFrom = sun;
    [branch] if (_Afterglow.x > 0.0) lightFrom = GlowWay(sun, SeaOfCloudSeen());
    float transmit = 1.0;
    float3 light = 0.0;
    float weighted = 0.0, weight = 0.0, high = 0.0;
    float3 rimSeen = 0.0;
    int empty = EmptyBeforeStriding;
    float castSeen = 0.0, castTill = -1.0, floorKept = 0.0;
    float3 lightLast = 0.0, rimLast = 0.0;
    bool lit = false;
    CastKnown = _CloudFluff > 0.0;
    CastShareNow = 0.0;
    CastWholeNow = 0.0;
    float stop = min(end, RoofLeft(o, d));
    float looked = 0.0, scaleFresh = scale, looksMost = _CloudStepsMost * (SeaOfCloudSeen() ? LooksFromAbove : 1.0);
    [loop] for (int i = 0; i < 220; i++)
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
            scale = scaleFresh * (1.0 + TiredSteps * pow(max(looked / looksMost * 2.0 - 1.0, 0.0), 2.0));
        }
        ds = inFarBand ? farStride : StepAt(t, scale);
        float stride = StrideAt(ds, inFarBand, empty, jitter, i);
        float3 p = AlongRay(o, d, camera, t);
        ClearAir air = OverHead(p);
        bool plain = PlainHere;
        [branch] if (CastKnown && t > castTill)
        {
            CastShareNow = CastShare(p.xz, CastWholeNow);
            castTill = t + CastShareEvery;
        }
        [branch] if (air.room <= 0.0) air = BetweenHeaps(p, air);
        [branch] if (air.room > 0.0)
        {
            [loop] while (true)
            {
                t += stride;
                empty++;
                if (i >= 219 || t > stop || (!inFarBand && t > FarBandFrom && end > FarBandFrom)) break;
                ds = inFarBand ? farStride : StepAt(t, scale);
                stride = StrideAt(ds, inFarBand, empty, jitter, i + 1);
                if (!StillClear(AlongRay(o, d, camera, t), air) || (CastKnown && air.asked && t > castTill)) break;
                i++;
            }
            continue;
        }
        looked++;
        float local, storm;
        float dens = Density(p, t, local, storm);
        bool beside = dens > 0.001 || local < 1.0;
        if (beside && stride > ds)
        {
            t -= stride - ds;
            empty = 0;
            continue;
        }
        if (dens <= 0.001)
        {
            t += stride;
            empty = beside ? 0 : empty + 1;
            continue;
        }
        empty = 0;
        float tr = exp(-dens * _CloudDensity * ds);
        float share = transmit * (1.0 - tr);
        [branch] if (lit && share < LightLeast)
        {
            light += share * lightLast;
            rimSeen += share * rimLast;
            weighted += share * t;
            high += share * p.y;
            weight += share;
            transmit *= tr;
            t += ds;
            continue;
        }
        float cast = SeaOfCloudSeen() ? 0.0 : CastHere * smoothstep(0.15, 0.4, sun.y), castWay = CastWay;
        {
            bool farHeap = FarHeapShare(t) * (1.0 - storm) > frac(jitter + i * 0.618034);
            float floorHere = SeaOfCloudSeen() ? CastHere * FloorShare() : 0.0;
            float od = floorHere >= 1.0 && max(Silver, _Afterglow.x) <= 0.0 ? 0.0 : LightReaching(p, lightFrom, inFarBand ? FarBandSunSamples : t < 20000.0 ? 6 : 3, t > FarOffTheMap, farHeap, d, mu);
            float farLit = od;
            od = farHeap ? 0.0 : od;
            float castOd = od;
            od *= 1.0 + FluffShade * saturate(_CloudFluff) * (1.0 - storm) * smoothstep(0.3, 1.5, od);
            [branch] if (_CloudFluff > 0.0) od = lerp(od, min(od, FluffNoonDeepest), saturate(_CloudFluff) * smoothstep(0.3, 0.7, sun.y) * (1.0 - storm));
            float lowFluff = _CloudFluff > 0.0 ? saturate(_CloudFluff) * (1.0 - storm) * (1.0 - smoothstep(0.1, 0.35, sun.y)) : 0.0;
            od *= 1.0 + FluffLowShade * lowFluff * smoothstep(0.15, 1.0, od);
            float kept = 1.0 - (1.0 - RimBodyKept) * rim * (1.0 - storm);
            [branch] if (rim > 0.0) od *= 1.0 + RimDeepens * rim * (1.0 - storm);
            float sunlit = max(exp(-od), lerp(0.65, FluffFloor, saturate(_CloudFluff)) * exp(-0.22 * od) * body * kept) * phase;
            float seep = (1.0 - exp(-0.5 * od)) / (1.0 + 0.35 * od) * 0.4;
            float shadeLocal = local;
            float3 seaFloor = 0.0, seaBurn = 0.0;
            [branch] if (_CloudSea > 0.0) shadeLocal = lerp(local, saturate((p.y - _CloudBase) / SeaValleyHeight), saturate(_CloudSea) * (1.0 - storm));
            float3 ambient = lerp(_AmbientBottom, _AmbientTop, saturate(shadeLocal * 1.2)) * lerp(1.0, (FluffHollow + (1.0 - FluffHollow) * saturate(shadeLocal * 1.5)) * lerp(GatherBaseDark, 1.0, saturate(shadeLocal * 2.5)), saturate(_CloudFluff) * (1.0 - storm)) * lerp(1.0, 0.3, storm * StormShadeBelow(p.y))
                * (0.45 + 0.55 * exp(-lerp(0.04, 0.1, saturate(_CloudFluff)) * od)) * (p.y < 4000.0 ? lerp(0.5, 1.0, _SunDim) : 1.0) * (1.0 - MurkSkyLight * _StormMurk);
            float modelled = max(saturate(_CloudSea), saturate(_CloudFluff));
            [branch] if (modelled > 0.0) ambient *= lerp(1.0, SeaValleyDark + (1.0 - SeaValleyDark) * saturate(shadeLocal * SeaValleyRise), modelled * (1.0 - storm));
            [branch] if (modelled > 0.0)
            {
                float lowSea = modelled * (1.0 - storm) * (1.0 - smoothstep(0.08, 0.35, sun.y));
                ambient *= lerp(1.0, SeaShadeLowSun, lowSea * (1.0 - saturate(shadeLocal * SeaValleyRise)));
                od *= (1.0 - SeaThinThrough * lowSea) * lerp(1.0, SeaFarShadowKept, lowSea * smoothstep(SeaFarFrom, SeaFarTo, t));
                float toward = pow(saturate(dot(d, sun)), SeaGlowFocus);
                sunlit = max(max(exp(-od), SeaSoftLit * exp(-SeaSoftFalls * od)), lerp(0.65, FluffFloor, saturate(_CloudFluff)) * exp(-0.22 * od) * body * kept) * phase
                    + SeaForwardGlow * toward * exp(-SeaGlowFalls * od) * lowSea;
                float skyward = saturate(shadeLocal * SeaValleyRise);
                seaBurn = dot(SunAt(p.y, sun), Luminance709) * SeaBurnTint * _CloudLight * SeaBurn * lerp(1.0, CottonBurnKept, saturate(_CloudFluff)) * pow(saturate(dot(d, sun)), SeaBurnFocus) * exp(-SeaBurnFalls * od) * smoothstep(SeaBurnFrom, SeaBurnTo, t) * lowSea;
                seaFloor = (_AmbientTop * lerp(SeaShadeLowSun * SeaHollowDark, SeaShadeLowSun * SeaSkyCool, skyward) * SeaShadeFloor + SunAt(p.y, sun) * _CloudLight * SeaBounce * float3(1.0, 0.8, 0.6) * exp(-SeaBounceFalls * od)) * lowSea;
            }
            float3 sunHere = SunAt(p.y, sun);
            float gold = _CloudGold.x * (1.0 - smoothstep(GoldStormFrom, GoldStormGone, storm));
            [branch] if (gold > 0.0 && !plain) gold *= 1.0 - smoothstep(GoldStormyFrom, GoldStormyGone, RegionWide(p.xz).b);
            [branch] if (gold > 0.0)
            {
                sunHere = Golden(sunHere, gold);
                ambient *= lerp(1.0, _CloudGold.y, gold);
                sunlit = max(exp(-od), lerp(0.65, FluffFloor, saturate(_CloudFluff)) * exp(-0.22 * od) * body * kept * lerp(1.0, _CloudGold.y, gold)) * phase;
            }
            [branch] if (_CloudFluff > 0.0)
            {
                float neutral = FluffTopWhite * saturate(_CloudFluff) * smoothstep(0.3, 0.7, sun.y) * (1.0 - storm);
                sunHere = lerp(sunHere, dot(sunHere, Luminance709), neutral);
                ambient = lerp(ambient, dot(ambient, Luminance709) * FluffShadeTint, neutral);
            }
            float rimHere = 0.0;
            [branch] if (rim > 0.0) { rimHere = rimLobe * exp(-_CloudRim.w * od) * (1.0 - storm) * (1.0 - floorHere); sunlit += rimHere; }
            float3 flash = FlashInCloud(p);
            float3 l = sunHere * _CloudLight * (sunlit + seep * body * lerp(1.0, _CloudGold.y, gold)) * (1.0 - StormShadeDepth * storm * StormShadeBelow(p.y) * (1.0 - breaks)) * (1.0 - MurkSun * _StormMurk) + ambient + flash
                + underGlow * exp(-BreakGlowThrough * od) * saturate(1.0 - local * 3.0);
            [branch] if (modelled > 0.0) l += seaFloor * saturate(1.0 - dot(l, Luminance709) / max(dot(seaFloor, Luminance709) * 2.0, 1e-4));
            [branch] if (gold > 0.0) l = GoldHeld(l, gold);
            l += seaBurn;
            [branch] if (_CloudSea > 0.0)
            {
                float highSea = saturate(_CloudSea) * (1.0 - storm) * smoothstep(0.35, 0.6, sun.y);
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
            [branch] if (_CloudFluff > 0.0) l *= 1.0 + GatherTopLift * saturate(_CloudFluff) * saturate(local * 1.6 - 0.5) * smoothstep(0.25, 0.6, sun.y) * (1.0 - storm);
            [branch] if (cast > 0.0)
            {
                float3 shade = dot(_AmbientTop, Luminance709) * lerp(CastDark, CastPale, (1.0 - CastRollDeep * CastRolls(p.xz + _CloudWind.xz + _CloudBy.xz)) / (1.0 + CastThins * castOd));
                l = lerp(l, dot(sunHere, Luminance709) * _CloudLight * exp(-castOd * CastThrough) * max(phase, 0.8) * CastBurn * lerp(CastBurnLeast, 1.0, castWay) / max(_SunDim, 0.5) * lerp(1.0, CastBurnFar, smoothstep(CastBurnFrom, CastBurnTo, t)) + shade, cast);
            }
            [branch] if (floorHere > 0.0)
            {
                float2 lean = _CloudWindDir * (p.y - _CloudBase) / (_CloudTop - _CloudBase) * 2500.0;
                l = lerp(l, FloorLight(float3(p.x + _CloudWind.x + _CloudBy.x - lean.x, p.y - _CloudWind.y * 0.3, p.z + _CloudWind.z + _CloudBy.z - lean.y), p.y - _CloudBase, t, sun), floorHere);
            }
            [branch] if (_Afterglow.x > 0.0) l = GlowComesIn(l, GlowOnCloud(d, sun, p, t, castOd, local, storm, SeaOfCloudSeen()) + flash);
            [branch] if (Silver > 0.0) l = lerp(l, SilverCloud(mu, castOd, local, dens, SunAt(p.y, sun) * _CloudLight * (1.0 - StormShadeDepth * storm * StormShadeBelow(p.y))), Silver);
            castSeen = max(castSeen, cast);
            floorKept = max(floorKept, floorHere);
            [branch] if (farHeap)
            {
                l = t > FarHeapMelted ? min(behind, FarHeapMeltHeld) : FarHeapLight(p, sun, mu, farLit);
                rimHere = 0.0;
            }
            lit = _CloudFluff > 0.0;
            lightLast = l;
            rimLast = rim > 0.0 ? sunHere * _CloudLight * rimHere : 0.0;
            light += share * l;
            rimSeen += share * rimLast;
            weighted += share * t;
            high += share * p.y;
            weight += share;
            transmit *= tr;
        }
        t += ds;
    }
    CastKnown = false;
    PlainHere = false;
    float far = weight > 0.0 ? weighted / weight : start;
    CloudSeenAt = far;
    float height = weight > 0.0 ? high / weight : _CloudBase;
    float haze = smoothstep(12000.0, 58000.0, far) * 0.92 * (1.0 - HazeLessHigh * smoothstep(HazeHighFrom, HazeHighTo, height));
    [branch] if (_CloudSea > 0.0) haze *= lerp(1.0, SeaHazeKept, saturate(_CloudSea) * smoothstep(_CloudBase + 800.0, _CloudBase + 3000.0, height));
    [branch] if (_Afterglow.x > 0.0) haze = GlowHaze(haze, far);
    haze = lerp(haze, smoothstep(CastMeltsFrom, CastMeltsTo, far), castSeen);
    haze = max(haze, floorKept * FloorMelts * smoothstep(FloorMeltsFrom, FloorMeltsTo, far));
    float farShare = FarHeapShare(far);
    haze = lerp(haze, lerp(haze * FarHeapHazeKept, 1.0, smoothstep(FarHeapMeltsFrom, FarHeapMelted, far)), farShare);
    behind *= lerp(1.0, min(1.0, FarHeapMeltHeld * lerp(1.0, FarHeapDiscHeld, smoothstep(FarHeapDiscFrom, FarHeapDiscTo, mu)) / max(max(behind.r, max(behind.g, behind.b)), 1e-4)), farShare);
    [branch] if (_Afterglow.x > 0.0) behind = GlowMelts(behind, haze);
    float3 own = light / max(1.0 - transmit, 1e-4);
    light = lerp(light, FarCloudMeltsInto(d, behind * lerp(1.0, CastStrip, castSeen), own) * (1.0 - transmit), haze);
    [branch] if (rim > 0.0) light += rimSeen * haze * RimThroughHaze * (1.0 - farShare);
    [branch] if (Silver > 0.0) light = Silvered(light / max(1.0 - transmit, 1e-4)) * (1.0 - transmit);
    [branch] if (max(_CloudSea, _CloudFluff) > 0.0) transmit = saturate((transmit - MarchEnds) / (1.0 - MarchEnds));
    return float4(light, transmit);
}

float4 RainWithin(float3 d, float jitter, float upto, int steps, float3 air)
{
    float3 camera = _WorldSpaceCameraPos;
    float3 fall = _RainFall.y < -0.1 ? _RainFall.xyz : float3(0.0, -8.0, 0.0);
    float2 slant = fall.xz / -fall.y;
    float ds = upto / steps;
    float t = ds * jitter;
    float transmit = 1.0;
    float3 light = 0.0;
    for (int i = 0; i < steps; i++)
    {
        float3 p = camera + d * t;
        float rain = 0.0, shaft = 0.0, sheetAbove = 0.0;
        float4 rainAbove = 0.0;
        CeilingsAt(p.xz);
        [branch] if (!FairHere && !PlainHere)
        {
            float2 stray = StrayOver(p.xz + _CloudWind.xz + _CloudBy.xz, RainRaggedWide) * RainRagged;
            rainAbove = Region(p.xz + stray);
            sheetAbove = Region2(p.xz + stray).b;
            shaft = saturate(max(rainAbove.g, rainAbove.b) * 2.5);
            rain = max(saturate((rainAbove.b - 0.35) * 2.5) * lerp(0.25, RainShaft, shaft), saturate(sheetAbove * 2.2 - 1.0) * 0.5);
        }
        if (rain > 0.0)
        {
            float3 r = p - fall * _RainFall.w;
            float3 q = float3(r.x + slant.x * r.y, r.y, r.z + slant.y * r.y);
            float streak = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, q / float3(1200.0, 3000.0, 1200.0), 0).r;
            float hazed = smoothstep(RainHazeFrom, RainHazeTo, t);
            float sigma = rain * (0.4 + 0.6 * streak) * 0.0003 * (1.0 - hazed);
            float tr = exp(-sigma * ds);
            float3 haze = lerp(_HorizonColor, DeckGrey(_HorizonColor), DeckOf(rainAbove, float4(0.0, 0.0, sheetAbove, 0.0)));
            float3 col = lerp(_AmbientBottom * lerp(0.55, RainShaftGrey, shaft), haze * 0.8,smoothstep(5000.0, 45000.0, t) * lerp(0.6, 0.4, shaft)) + FlashGlow(p) * RainFlash;
            light += transmit * lerp(col, air, hazed) * (1.0 - tr);
            transmit *= tr;
        }
        t += ds;
    }
    return float4(light, transmit);
}

float4 Rain(float3 d, float jitter, float3 air)
{
    return RainWithin(d, jitter, d.y > 0.001 ? min((_CloudBase - _WorldSpaceCameraPos.y) / d.y, 50000.0) : 50000.0, 24, air);
}

static const float CirrusHeight = 11500.0;
static const float CirrusGridPeriod = 360000.0;
static const float2 WispCell = float2(24000.0, 12000.0), SmallCell = float2(12000.0, 6000.0), SheetCell = float2(30000.0, 20000.0);
static const float2 WispLong = float2(13000.0, 24000.0), SmallLong = float2(5000.0, 12500.0), SheetLong = float2(40000.0, 54000.0);
static const float WispHead = 0.11, WispMiddle = 0.25, WispViews = 7.0, WispBundles = 10.0, WispSheets = 4.0;
static const float2 WispTilt = float2(0.98058, 0.19612), WispReach = float2(-3400.0, 600.0), WispAlong = float2(0.86, 0.10);
static const float2 PartedWithin = float2(21000.0, 13500.0);
static const float2 PartedNarrow = float2(0.32, 0.60), PartedLong = float2(0.50, 1.0), PartedBack = float2(-0.03, 0.27);
static const float PartedApart = 0.085, PartedTurn = 0.13, PartedBody = 0.62;
static const float WispAcross = 0.17, WispLowest = 0.05, WispTurn = 0.5, WispOwnTurn = 0.25, WispTurnSize = 90000.0;
static const float2 WispLow = float2(0.05, 0.17), SmallLow = float2(0.16, 0.30), WispEndOn = float2(0.08, 0.30);
static const float SheetRaised = 0.38, SheetTurn = 0.05, SheetFall = 0.03, SheetFallBend = 1.4, SheetLeanMost = 1.8;
static const float2 WispsShown = float2(0.62, 0.45), SmallShown = float2(0.45, 0.25), SheetsShown = float2(0.35, 0.9);
static const float2 WispStrength = float2(0.6, 1.0), SmallStrength = float2(0.3, 0.85), SheetStrength = float2(0.7, 1.0);
static const float2 GroupSize = float2(45000.0, 24000.0), GroupFrom = float2(5.0, 4.0);
static const float GroupLeast = 0.43, FlowAlong = 120000.0, FlowReach = 16000.0;
static const float CombedWhite = 1.45, CombedShade = 1.0, CombedDeep = 1.4, CombedSunward = 0.03, CombedLingers = 0.6, CombedEvening = 0.72, CombedFromUnder = 0.3;

TEXTURE2D_ARRAY(_CirrusWisps); SAMPLER(sampler_CirrusWisps);
static float CirrusLit = 1.0;
static float CombedLowSun = 0.0;
static float3 CombedToSun = 0.0;

float WispHash(float2 p)
{
    p = frac(p * float2(0.1031, 0.1030));
    p += dot(p, p.yx + 33.33);
    return frac((p.x + p.y) * p.x);
}

float ClumpNoise(float2 p, float2 period)
{
    float2 i = floor(p), f = p - i, s = f * f * (3.0 - 2.0 * f);
    float2 j = i + 1.0;
    i -= period * floor(i / period);
    j -= period * floor(j / period);
    float a = WispHash(float2(i.x, i.y) + 0.37), b = WispHash(float2(j.x, i.y) + 0.37);
    float c = WispHash(float2(i.x, j.y) + 0.37), e = WispHash(float2(j.x, j.y) + 0.37);
    return lerp(lerp(a, b, s.x), lerp(c, e, s.x), s.y);
}

float2 CellKey(float2 cell, float along, float row)
{
    float2 n = float2(CirrusGridPeriod / along, CirrusGridPeriod / row);
    return cell - n * floor(cell / n);
}

struct WispRay
{
    float2 eye;
    float3 d;
    float high, pixel;
};

float WispTexel(float2 place, float slice, float2 x, float2 y)
{
    float2 share = float2(1.0, 2.0);
    return SAMPLE_TEXTURE2D_ARRAY_GRAD(_CirrusWisps, sampler_CirrusWisps, place * share, slice, x * share, y * share).r;
}

float WispShaded(float2 place, float2 sunward, float slice, float2 x, float2 y)
{
    [branch] if (CombedLowSun <= 0.0) return 0.0;
    float2 toward = clamp(place + sunward * CombedSunward, 0.001, float2(0.999, 0.499));
    float deep = WispTexel(toward, slice, max(abs(x), float2(CombedSunward, 0.0)), max(abs(y), float2(0.0, CombedSunward)));
    return CombedLowSun * (1.0 - exp(-CombedDeep * deep));
}

float3 WispFrame(float3 v, float2 turn)
{
    float along = v.x * turn.x + v.y * turn.y;
    return float3(along * WispTilt.x - v.z * WispTilt.y, v.y * turn.x - v.x * turn.y, along * WispTilt.y + v.z * WispTilt.x);
}

float2 WispMoved(float3 by, float3 ray, float2 facing, float toward)
{
    float3 p = by - ray * (dot(by.yz, facing) / toward);
    return float2(p.x, p.z * facing.x - p.y * facing.y);
}

float WispParted(float2 place, float kind, float first, float next, float parted, float h2, float2 x, float2 y, float2 sunward, float shows, inout float2 lit)
{
    float clear = 1.0;
    [loop] for (int k = 0; k < 3; k++)
    {
        float side = k == 0 ? 0.0 : k * 2.0 - 3.0;
        float3 own = frac(h2 * float3(97.3, 41.7, 173.9) + k * float3(0.381966, 0.618034, 0.271828));
        float narrow = lerp(1.0, lerp(PartedNarrow.x, PartedNarrow.y, own.x), parted), whole = lerp(1.0, k == 0 ? 1.0 : lerp(PartedLong.x, PartedLong.y, own.y), parted);
        float past = place.x - WispHead - (k == 0 ? 0.0 : parted * lerp(PartedBack.x, PartedBack.y, own.z));
        float beside = place.y - WispMiddle - parted * (side * PartedApart * (0.7 + 0.8 * own.z) + (own.y - 0.5) * PartedTurn * past);
        float2 at = float2(WispHead + past / whole, WispMiddle + beside / narrow), size = float2(1.0 / whole, 1.0 / narrow);
        if (at.x <= 0.0 || at.x >= 1.0 || at.y <= 0.0 || at.y >= 0.5) continue;
        float slice = fmod(kind + k * 3.0, WispBundles) * WispViews + first;
        float here = lerp(WispTexel(at, slice, x * size, y * size), WispTexel(at, slice + 1.0, x * size, y * size), next) * shows * (k == 0 ? 1.0 : parted * lerp(0.6, 1.0, own.x));
        here = lerp(here, PartedBody * here * sqrt(max(here, 0.0)), parted * smoothstep(-0.02, 0.13, past));
        lit += here * float2(1.0 - (here > 0.0 ? WispShaded(at, sunward, slice + round(next), x * size, y * size) : 0.0), 1.0);
        clear *= 1.0 - here;
    }
    return 1.0 - clear;
}

float Wisp(float2 cell, bool small, WispRay ray, float shown, inout float2 lit)
{
    float2 size = small ? SmallCell : WispCell, longs = small ? SmallLong : WispLong, strength = small ? SmallStrength : WispStrength;
    float salt = small ? 7.41 : 1.37;
    float2 key = CellKey(cell, size.x, size.y);
    if (WispHash(key + float2(salt, 0.17)) >= shown) return 0.0;
    float h1 = WispHash(key + float2(0.31 + salt, 0.6)), h2 = WispHash(key + float2(0.77 + salt, 0.23));
    float2 head = (cell + float2(0.12 + 0.73 * h2, 0.2 + 0.6 * frac(h1 * 57.93 + 0.13))) * size, turn;
    if (ClumpNoise(head / GroupSize + GroupFrom, CirrusGridPeriod / GroupSize) < GroupLeast) return 0.0;
    float alike = ClumpNoise(head / WispTurnSize + 0.5, CirrusGridPeriod / WispTurnSize.xx) * 2.0 - 1.0;
    sincos(alike * WispTurn + (frac(h2 * 89.31 + 0.53) * 2.0 - 1.0) * WispOwnTurn, turn.y, turn.x);
    float3 to = WispFrame(float3(head - ray.eye, ray.high), turn), d = WispFrame(ray.d, turn);
    float off = length(to.yz);
    float2 facing = to.yz / off;
    float toward = dot(d.yz, facing);
    if (to.z <= 0.0 || toward < 0.02) return 0.0;
    float whole = longs.x * pow(longs.y / longs.x, h1), scale = off / (toward * whole);
    float2 place = float2(d.x, d.z * facing.x - d.y * facing.y) * scale - float2(to.x / whole, 0.0) + float2(WispHead, WispMiddle);
    if (place.x <= 0.0 || place.x >= 1.0 || place.y <= 0.0 || place.y >= 0.5) return 0.0;
    float3 beside = normalize(float3(0.0, d.z, -d.y));
    float2 x = WispMoved(beside, d, facing, toward) * scale * ray.pixel, y = WispMoved(cross(beside, d), d, facing, toward) * scale * ray.pixel;
    float3 sun = WispFrame(CombedToSun, turn);
    float2 sunward = float2(sun.x, sun.z * facing.x - sun.y * facing.y);
    float around = atan2(to.z, to.y) / PI;
    if (frac(h1 * 311.7 + 0.41) < 0.5)
    {
        place.y = 0.5 - place.y;
        around = 1.0 - around;
        sunward.y = -sunward.y;
        x.y = -x.y;
        y.y = -y.y;
    }
    float view = clamp(around * (WispViews - 1.0), 0.0, WispViews - 1.001), first = floor(view);
    float kind = floor(frac(h1 * 131.7 + 0.29) * WispBundles * 0.9999), slice = kind * WispViews + first, next = smoothstep(0.15, 0.85, view - first);
    float shows = lerp(strength.x, strength.y, frac(h2 * 211.37 + 0.61)) * smoothstep(WispEndOn.x, WispEndOn.y, sqrt(saturate(1.0 - d.x * d.x))) * (small ? smoothstep(SmallLow.x, SmallLow.y, ray.d.z) : 1.0);
    float parted = small ? 0.0 : smoothstep(PartedWithin.x, PartedWithin.y, length(float2(off, max(to.x, max(-to.x - 0.6 * whole, 0.0)))));
    [branch] if (parted > 0.0) return WispParted(place, kind, first, next, parted, h2, x, y, sunward, shows, lit);
    float here = lerp(WispTexel(place, slice, x, y), WispTexel(place, slice + 1.0, x, y), next) * shows;
    lit += here * float2(1.0 - (here > 0.0 ? WispShaded(place, sunward, slice + round(next), x, y) : 0.0), 1.0);
    return here;
}

struct SheetSeen
{
    float2 lean, away, beside;
    float pixelAway, pixelBeside;
};

float Sheet(float2 p, float2 cell, SheetSeen seen, float front, inout float2 lit)
{
    float2 key = CellKey(cell, SheetCell.x, SheetCell.y);
    float h1 = WispHash(key + float2(10.01, 0.6)), h2 = WispHash(key + float2(10.47, 0.23));
    float2 head = (cell + float2(0.25 + 0.6 * h2, 0.2 + 0.6 * frac(h1 * 57.93 + 0.13))) * SheetCell;
    float whole = SheetLong.x * pow(SheetLong.y / SheetLong.x, h1);
    float s, c;
    sincos((frac(h2 * 89.31 + 0.53) - 0.5) * 2.0 * SheetTurn, s, c);
    float2 axis = float2(c, s), across = float2(-s, c);
    float2 at = float2(dot(p - head, axis), dot(p - head, across)) / whole;
    float2 lean = float2(dot(seen.lean, axis), dot(seen.lean, across));
    float fall = SheetFall * pow(saturate(at.x), SheetFallBend);
    fall = SheetFall * pow(saturate(at.x - lean.x * fall), SheetFallBend);
    float2 place = at - lean * fall + float2(WispHead, WispMiddle);
    if (place.x <= 0.0 || place.x >= 1.0 || place.y <= 0.0 || place.y >= 0.5) return 0.0;
    float2 x = float2(dot(seen.away, axis), dot(seen.away, across)) * seen.pixelAway / whole;
    float2 y = float2(dot(seen.beside, axis), dot(seen.beside, across)) * seen.pixelBeside / whole;
    float slice = WispBundles * WispViews + floor(frac(h1 * 131.7 + 0.29) * WispSheets * 0.9999);
    float here = WispTexel(place, slice, x, y) * lerp(SheetStrength.x, SheetStrength.y, frac(h2 * 211.37 + 0.61)) * front;
    float2 sun = CombedToSun.xy / max(length(CombedToSun.xy), 1e-4);
    lit += here * float2(1.0 - (here > 0.0 ? WispShaded(place, float2(dot(sun, axis), dot(sun, across)), slice, x, y) : 0.0), 1.0);
    return here;
}

float CombedSheets(float2 eye, float2 flat, float up, float front, float blur, inout float2 lit)
{
    float over = abs(CirrusHeight - _WorldSpaceCameraPos.y) * (1.0 + SheetRaised) / (up + SheetRaised);
    float2 p = eye + flat * over;
    float2 flowPeriod = float2(CirrusGridPeriod / FlowAlong, CirrusGridPeriod / FlowAlong);
    p.y += (ClumpNoise(p / FlowAlong + 0.5, flowPeriod) - 0.5) * 2.0 * FlowReach;
    SheetSeen seen;
    seen.away = flat / max(length(flat), 1e-4);
    seen.beside = float2(-seen.away.y, seen.away.x);
    seen.lean = seen.away * min(length(flat) / (up + SheetRaised), SheetLeanMost);
    seen.pixelBeside = over * SkyPixelSpread * blur;
    seen.pixelAway = seen.pixelBeside * (1.0 + SheetRaised * up) / (up + SheetRaised);
    float clear = 1.0;
    [loop] for (int n = 0; n < 9; n++) clear *= 1.0 - Sheet(p, floor(p / SheetCell) + float2(n % 3 - 2, n / 3 - 1), seen, front, lit);
    return (1.0 - clear) * smoothstep(0.03, 0.25, up);
}

void WispCells(WispRay ray, float2 size, float whole, out int2 from, out int2 count)
{
    float2 nearer = ray.d.xy * max(ray.high + WispReach.x, 0.0) / ray.d.z, farther = ray.d.xy * (ray.high + WispReach.y) / ray.d.z;
    from = (int2)floor((ray.eye + min(nearer, farther) - whole * float2(WispAlong.x, WispAcross)) / size);
    count = (int2)floor((ray.eye + max(nearer, farther) + whole * float2(WispAlong.y, WispAcross)) / size) - from + 1;
}

float CombedCirrus(float3 d, bool fine)
{
    if (d.y < 0.03) return 0.0;
    float2 along = _CirrusGrid.zw, side = float2(-along.y, along.x), camera = _WorldSpaceCameraPos.xz;
    float thick = saturate((_CirrusCover - 0.3) / 0.55), front = smoothstep(SheetsShown.x, SheetsShown.y, thick), blur = fine ? 1.0 : 4.0;
    CombedLowSun = 1.0 - smoothstep(0.02, 0.3, _SunDirection.y);
    float2 sunFlat = float2(dot(_SunDirection.xz, along), dot(_SunDirection.xz, side));
    CombedToSun = float3(sunFlat / max(length(sunFlat), 1e-4), -CombedFromUnder);
    WispRay ray;
    ray.eye = float2(dot(camera, along), dot(camera, side)) + _CirrusGrid.xy;
    ray.d = float3(dot(d.xz, along), dot(d.xz, side), d.y);
    ray.high = CirrusHeight - _WorldSpaceCameraPos.y;
    ray.pixel = SkyPixelSpread * blur;
    float clear = 1.0;
    float2 lit = 0.0, sheetsLit = 0.0;
    [branch] if (d.y > WispLowest && ray.high > 0.0)
    {
        int2 from, count, fromSmall, countSmall;
        WispCells(ray, WispCell, WispLong.y, from, count);
        WispCells(ray, SmallCell, SmallLong.y, fromSmall, countSmall);
        int large = count.x * count.y, all = large + (d.y > SmallLow.x ? countSmall.x * countSmall.y : 0);
        [loop] for (int n = 0; n < min(all, 64); n++)
        {
            bool small = n >= large;
            int m = small ? n - large : n, row = small ? countSmall.x : count.x;
            float2 cell = (small ? fromSmall : from) + int2(m % row, m / row);
            clear *= 1.0 - Wisp(cell, small, ray, small ? lerp(SmallShown.x, SmallShown.y, thick) : lerp(WispsShown.x, WispsShown.y, thick), lit);
        }
    }
    float low = smoothstep(WispLow.x, WispLow.y, d.y), wisps = (1.0 - clear) * low, sheets = 0.0;
    [branch] if (front > 0.0) sheets = CombedSheets(ray.eye, ray.d.xy, d.y, front, blur, sheetsLit);
    lit = lit * low + sheetsLit;
    CirrusLit = lit.y > 0.0 ? lit.x / lit.y : 1.0;
    return (1.0 - (1.0 - wisps) * (1.0 - sheets)) * 0.97;
}

float3 CirrusSunlight(float3 d, float3 sun);

float3 CombedLight(float3 d, float3 sun)
{
    float3 above = float3(sun.x, sun.y < 0.0 ? sun.y * CombedLingers : sun.y, sun.z);
    float white = CombedWhite * lerp(1.0, CombedEvening, CombedLowSun);
    return lerp(_AmbientTop * CombedShade, CirrusSunlight(d, above) * white + _AmbientTop * 0.5, CirrusLit);
}

float CirrusCover(float3 d, bool fine = true)
{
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

float3 Cirrus(float3 d, float3 sun, float3 sky)
{
    float cover = CirrusCover(d);
    if (cover <= 0.0) return sky;
    float shaded = lerp(CirrusLit, 1.0, saturate(dot(d, sun) * 1.5 - 0.3));
    float3 lit = CirrusSunlight(d, sun) * shaded + _AmbientTop * 0.5;
    [branch] if (_CirrusCombed > 0.0) lit = CombedLight(d, sun);
    [branch] if (_Afterglow.x > 0.0) lit = lerp(lit, GlowOnHigh(d, sun, CirrusHeight), _Afterglow.x);
    return lerp(sky, lit, cover);
}

static const float3 CrossedAt = float3(300.0, 1000.0, 3000.0), CrossedThick = float3(600.0, 800.0, 2000.0);
static const float MidCrossedAt = 5175.0, MidCrossedThick = 350.0;

float CrossedTowardSun(float3 from, float3 sun, float height, float thick, out float2 xz)
{
    xz = 0.0;
    float r = length(from);
    float above = r - (Earth + height);
    float b = dot(from, sun);
    float c = above * (r + Earth + height);
    float disc = b * b - c;
    if (disc < 0.0) return 0.0;
    float s = above > 0.0 ? -b - sqrt(disc) : -b + sqrt(disc);
    if (s <= 0.0 || s > 400000.0) return 0.0;
    float3 at = from + sun * s;
    xz = _WorldSpaceCameraPos.xz + at.xz;
    return min(thick / max(abs(dot(normalize(at), sun)), 0.01), 20000.0);
}

float SunPastClouds(float3 from, float3 sun)
{
    float2 xz;
    float through = CrossedTowardSun(from, sun, MidCrossedAt, MidCrossedThick, xz);
    float depth = through > 0.0 ? MidLayerAt(xz) * through : 0.0;
    [loop] for (int k = 0; k < 3; k++)
    {
        float height = _CloudBase + dot(CrossedAt, float3(k == 0, k == 1, k == 2));
        through = CrossedTowardSun(from, sun, height, dot(CrossedThick, float3(k == 0, k == 1, k == 2)), xz);
        [branch] if (through > 0.0) depth += DensityAlone(float3(xz.x, height, xz.y), false) * through;
    }
    return exp(-depth * _CloudDensity);
}

static const float UnshadedScattering = 0.01;
static const float ShadowedBelow = 5400.0;
static const float DampHaze = 0.016;
static const float RaysDepth = 10.0;
static const float RaysDeepestAtHorizon = 1.5;
static const float RaysDarkest = 0.35;
float _RaysFaded;
static const float RaysAround = 0.05;

bool InSunlight(float3 at, float3 sun)
{
    float b = dot(at, sun);
    return b >= 0.0 || dot(at, at) - b * b >= Earth * Earth;
}

float AirSunlitShare(float3 d, float3 sun, float jitter)
{
    float3 o = float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0);
    float reach = min(Exit(o, d, Earth + 12000.0), 80000.0);
    float nu = dot(d, sun);
    float phaseR = 3.0 / (16.0 * PI) * (1.0 + nu * nu);
    const float g = 0.8;
    float phaseM = 3.0 / (8.0 * PI) * (1.0 - g * g) * (1.0 + nu * nu) / ((2.0 + g * g) * pow(max(1.0 + g * g - 2.0 * g * nu, 1e-4), 1.5));
    float from = 0.0;
    if (!InSunlight(o + d * reach, sun)) from = reach;
    else if (!InSunlight(o, sun))
    {
        float to = reach;
        for (int k = 0; k < 8; k++)
        {
            float mid = 0.5 * (from + to);
            if (InSunlight(o + d * mid, sun)) to = mid;
            else from = mid;
        }
        from = to;
    }
    float lit = 0.0, all = 0.0, scattered = 0.0;
    const int shadowed = 4;
    for (int j = 0; j < shadowed; j++)
    {
        float t = from * (j + jitter) / shadowed;
        float3 at = o + d * t;
        float r = length(at);
        float km = (r - Earth) * 0.001;
        float3 ray, ext;
        float mie;
        Air(km, ray, mie, ext);
        scattered += (ray.g + 0.004 * exp(-km / 3.0)) * AirMulti(AtmoGround + km, dot(at / r, sun)).g * exp(-ext.g * t * 0.001) * from / shadowed;
    }
    float top = lerp(reach, clamp(Exit(o, d, Earth + ShadowedBelow), from, reach), smoothstep(0.0, 0.03, sun.y));
    const int steps = 24, above = 4;
    [loop] for (int i = 0; i < steps + above; i++)
    {
        bool shaded = i < steps;
        float a = shaded ? from : top, b = shaded ? top : reach, n = shaded ? steps : above;
        float dt = (b - a) / n;
        float t = lerp(a, b, ((shaded ? i : i - steps) + jitter) / n);
        float3 at = o + d * t;
        float r = length(at);
        float km = (r - Earth) * 0.001;
        float3 ray, ext;
        float mie;
        Air(km, ray, mie, ext);
        float haze = 0.004 * exp(-km / 3.0), muS = dot(at / r, sun), through = exp(-ext.g * t * 0.001) * dt;
        scattered += (ray.g + haze) * AirMulti(AtmoGround + km, muS).g * through;
        float damp = DampHaze * saturate(1.0 - abs(km - 4.4) / 1.6);
        float w = (ray.g * phaseR + (haze + damp) * phaseM) * AirTransmittance(AtmoGround + km, muS).g * through;
        if (w <= 0.0) continue;
        all += w;
        lit += w * (shaded ? SunPastClouds(at, sun) : 1.0);
    }
    scattered *= UnshadedScattering;
    return (lit + scattered) / max(all + scattered, 1e-9);
}

float3 CirrusPlace(float3 d)
{
    float2 xz = d.xz * ((CirrusHeight - _WorldSpaceCameraPos.y) / max(d.y, 0.01));
    return float3(xz.x, sqrt(max((Earth + CirrusHeight) * (Earth + CirrusHeight) - dot(xz, xz), 0.0)), xz.y);
}

float Brightness(float3 c) { return dot(c, float3(0.2126, 0.7152, 0.0722)); }

float RaysShade(float3 d, float3 sun, float jitter, float3 air)
{
    float shown = RaysShown(sun);
    if (shown <= 0.0 || d.y <= 0.0) return 1.0;
    shown *= 1.0 - DeckTowardSun(sun);
    if (shown <= 0.0) return 1.0;
    float depth = RaysDepth * lerp(RaysDeepestAtHorizon, 1.0, smoothstep(0.0, 0.12, sun.y));
    float caught = 1.0 - _RaysFaded;
    float airShade = 1.0 - shown * caught * RaysDarkest * (1.0 - exp(-depth / RaysDarkest * (1.0 - AirSunlitShare(d, sun, jitter))));
    float cover = CirrusCover(d, false);
    if (cover <= 0.0) return airShade;
    float3 sunlight = CirrusSunlight(d, sun);
    float sky = Brightness(air);
    float before = sky * (1.0 - cover) + cover * Brightness(sunlight + _AmbientTop * 0.5);
    float lost = sky * (1.0 - airShade) + cover * shown * Brightness(sunlight) * (1.0 - SunPastClouds(CirrusPlace(d), sun));
    return saturate(1.0 - lost / max(before, 1e-6));
}

float3 Veils(float3 d, float3 sun, float3 sky)
{
    if (d.y < 0.005) return sky;
    float mu = dot(d, sun);
    float3 camera = _WorldSpaceCameraPos;
    float fade = smoothstep(0.0, 0.03, d.y);

    float2 xz = camera.xz + d.xz * ((9000.0 - camera.y) / d.y);
    float4 w = Region2Soft(xz);
    float2 dr = xz + _CloudWind.xz * 2.0 + _CloudBy.xz;
    float3 lit = SunAt(9000.0, sun);
    float3 white = lit * 0.75 * (0.6 + 0.4 * Phase(mu, 0.5)) + _AmbientTop * 0.5;
    [branch] if (_Afterglow.x > 0.0) white = lerp(white, GlowOnHigh(d, sun, 9000.0), _Afterglow.x);
    if (w.r > 0.01)
    {
        float streak = Noise2Lod(dr / float2(40000.0, 15000.0), 0.52, SheetLod(9000.0, d, 15000.0 / 64.0));
        sky = lerp(sky, white, saturate(w.r * (0.7 + 0.3 * streak) * 0.5) * fade);
        float angle = acos(clamp(mu, -1.0, 1.0)) * 57.29578;
        float ring = exp(-pow((angle - 22.5) / 1.1, 2.0)) + 0.3 * exp(-pow(max(angle - 22.5, 0.0) / 3.0, 2.0)) * step(22.5, angle);
        sky += lit * float3(1.0, 0.94, 0.88) * ring * w.r * (1.0 - w.g) * 0.2 * fade * GlowLeaves();
        float thin = saturate(w.r * 5.0) * saturate((0.5 - w.r) * 5.0) * saturate((Noise2Lod(dr / 20000.0, 0.9, SheetLod(9000.0, d, 20000.0 / 64.0)) - 0.4) * 4.0);
        if (thin > 0.01)
        {
            float n = SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, float3(dr.x / 2400.0, 0.3, dr.y / 2400.0), SheetLod(9000.0, d, 2400.0 / 32.0)).r;
            sky = lerp(sky, white, saturate((n - 0.4) * 3.0) * thin * 0.75 * fade);
        }
    }

    float2 xz2 = camera.xz + d.xz * ((4500.0 - camera.y) / d.y);
    float mid = Region2Soft(xz2).g;
    if (mid > 0.01)
    {
        float lumps = Noise2Lod((xz2 + _CloudWind.xz + _CloudBy.xz) / 12000.0, 0.44, SheetLod(4500.0, d, 12000.0 / 64.0));
        float cover = saturate(mid * (0.8 + 0.4 * lumps) * 1.15);
        float3 grey = _AmbientTop * (0.45 + 0.15 * lumps) + SunAt(4500.0, sun) * (0.06 + 0.5 * pow(saturate(mu), 24.0));
        [branch] if (_Afterglow.x > 0.0) grey = lerp(grey, GlowOnHigh(d, sun, 4500.0) * lerp(GlowSheetShare, 1.0, lumps), _Afterglow.x);
        sky = lerp(sky, grey, min(cover, 0.985) * fade);
    }
    return sky;
}

float4 CloudsAndRain(float3 d, float3 sun, float2 pixel, float jitter, float3 air)
{
    float4 c = Clouds(d, sun, pixel, jitter, air);
    float4 rain = Rain(d, jitter, air);
    return float4(rain.rgb + rain.a * c.rgb, rain.a * c.a);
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
