// The overcast seen from above (#1518, -cloud-fluff with -cloud-sea, the eye over the clouds' base): a floor of rounded billows with holes to the
// sea (FloorDensity), its top a height map of domes at three sizes, lit from that map's slope and height (FloorLight). From below nothing here is read. The afterglow and
// the moon's silver light it by the same form: how shaded a place is (FloorShaded) in place of a march toward the light, how high in place of its height.
#ifndef BOAT_OVERCAST_FLOOR
#define BOAT_OVERCAST_FLOOR

static const float FloorNoonSky = 0.15, FloorLowSky = 0.085, FloorBigSize = 12000.0, FloorMidSize = 5000.0, FloorSmallSize = 1500.0;
static const float FloorLowest = 190.0, FloorTall = 580.0, FloorSoft = 25.0, FloorMid = 0.18, FloorSmall = 0.07, FloorDense = 1.6, FloorRoundTill = 4000.0;
static const float FloorPuffs = 190.0, FloorLevelFrom = 18000.0, FloorLevelTo = 42000.0, FloorPuffTiny = 150.0, FloorBulge = 260.0, FloorBulgeSize = 2400.0;
static const float FloorBulgeTurns = 0.011, FloorPuffBig = 1200.0, FloorPuffSmall = 400.0, FloorFarFrom = 3000.0, FloorFarTo = 20000.0, FloorPuffsFar = 0.35;
static const float FloorMidFrom = 25000.0, FloorMidTo = 60000.0, FloorMeltsFrom = 12000.0, FloorMeltsTo = 48000.0, FloorMelts = 0.85, FloorHoleAt = 0.48;
static const float FloorHoleSpan = 0.13, FloorEyeRise = 690.0, FloorSmallFrom = 4000.0, FloorSmallTo = 10000.0;

static const float FloorShadeMost = 0.03, FloorHollowLit = 0.4;

static const float3 FloorSunWhite = float3(1.02, 0.94, 0.80), FloorSkyBlue = float3(0.14, 0.215, 0.35);
static const float3 FloorSunWarm = float3(1.06, 0.9, 0.72);
static const float FloorReliefTurns = 0.9, FloorSeepsRound = 0.25, FloorSunLeast = 0.35, FloorShadowLit = 0.4, FloorHollowSees = 0.28, FloorPuffOpens = 0.9, FloorBounced = 0.75, FloorBlueDeep = 0.7;

static const float3 FloorNightTint = float3(0.55, 0.95, 1.9);
static const float FloorNightFrom = -0.06, FloorNightWhole = -0.125, FloorFlashThin = 1.0, FloorFlashDeep = 0.8;

static float FloorSunk = 0.0;

#ifdef SKY_STORM_ALOFT
float FloorSunken(float2 with_);
float StormShadeOnFloor(float3 p, float3 sun);
#endif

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
#ifdef SKY_STORM_ALOFT
    up *= FloorSunken(q.xz);
#endif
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

static const float FloorMetSteps = 3.0, FloorMetSteep = 2.5, FloorMetFarthest = 60000.0;

float FloorAway(float3 d, float height)
{
    float over = _WorldSpaceCameraPos.y - height, bend = WorldDrop(length(d.xz));
    if (over <= 0.0) return 0.0;
    float inside = d.y * d.y - 4.0 * bend * over;
    return d.y >= 0.0 || inside < 0.0 ? FloorMetFarthest : min(2.0 * over / (sqrt(inside) - d.y), FloorMetFarthest);
}

float FloorMet(float3 d)
{
    float height = _CloudBase + FloorLowest + FloorTall * 0.6, away = FloorAway(d, height);
    float steep = saturate(-d.y * FloorMetSteep), mean = height;
    [loop] for (int k = 0; k < (int)FloorMetSteps; k++)
    {
        float up = height - _CloudBase;
        float2 at = _WorldSpaceCameraPos.xz + d.xz * away + _CloudWind.xz + _CloudBy.xz - _CloudWindDir * (up / (_CloudTop - _CloudBase) * 2500.0);
        height = lerp(mean, _CloudBase + FloorNear(FloorBent(float3(at.x, height - _CloudWind.y * 0.3, at.y)), away), steep);
        away = FloorAway(d, height);
    }
    return away;
}

struct FloorForm
{
    float facing, puff, relief, high, open, lightUp;
};

FloorForm FloorSeen(float3 q, float up, float dist, float3 sun)
{
    float2 bent = FloorBent(q);
#ifdef SKY_STORM_ALOFT
    float sunken = FloorSunken(q.xz), stands = up;
    up *= sunken;
#endif
    float flat = max(length(sun.xz), 1e-3), reach = 70.0 + dist * 0.004;
    float2 way = sun.xz / flat, aside = float2(-way.y, way.x);
#ifdef SKY_STORM_ALOFT
    float climbs = (FloorSunken(q.xz + way * 800.0) / sunken - 1.0) / 800.0;
#endif
    float slope = 0.0, across = 0.0, hidden = 0.0;
    [loop] for (int k = 0; k < 6; k++)
    {
        float side = k % 2 == 0 ? 1.0 : -1.0, away = 400.0 + (k - 4) * 800.0;
        float2 beside = k < 4 ? (k < 2 ? way : aside) * (-side * reach) : way * away;
        float high = FloorNear(bent + beside, dist);
#ifdef SKY_STORM_ALOFT
        high *= 1.0 - climbs * dot(beside, way);
#endif
        if (k < 2) slope += side * high;
        else if (k < 4) across += side * high;
        else hidden = max(hidden, (high - up) / away - sun.y / flat);
    }
    slope /= 2.0 * reach;
    across /= 2.0 * reach;
    float facing = (slope * flat + sun.y) / sqrt(1.0 + slope * slope + across * across);
    FloorForm form;
    form.facing = facing;
    form.lightUp = saturate(sun.y);
    form.puff = FloorPuff(q, dist);
    form.relief = form.puff - FloorPuff(q + sun * lerp(28.0, 80.0, smoothstep(500.0, 6000.0, dist)), dist);
    form.high = saturate((up + FloorSunk - FloorLowest) / FloorTall);
    form.open = 1.0 - smoothstep(0.0, 0.5, hidden);
#ifdef SKY_STORM_ALOFT
    float shade = StormShadeOnFloor(float3(q.x - _CloudWind.x - _CloudBy.x, _CloudBase + stands, q.z - _CloudWind.z - _CloudBy.z), sun) * (1.0 - 0.6 * _Afterglow.x);
    form.open *= 1.0 - shade;
    form.facing -= 0.7 * shade * saturate(form.facing + 0.5);
#endif
    return form;
}

float FloorFlash(FloorForm form)
{
    return saturate(FloorFlashThin - FloorFlashDeep * smoothstep(0.1, 0.9, form.high + form.puff * 0.8)) * (1.0 + form.relief);
}

float FloorGilt(FloorForm form)
{
    return saturate(smoothstep(-0.12, 0.62, form.facing + form.relief * 0.7) * lerp(0.35, 1.0, form.open) + form.puff * 0.55 - 0.03);
}

float FloorShaded(FloorForm form)
{
    float faces = smoothstep(-0.12 + 0.75 * form.lightUp, 0.62 + 0.4 * form.lightUp, form.facing + form.relief * 0.7);
    float lit = saturate(faces * lerp(0.35, 1.0, form.open) + form.puff * 0.55 - 0.03) * lerp(FloorHollowLit, 1.0, form.high);
    return -log(max(lit, FloorShadeMost));
}

float3 FloorLight(FloorForm form, float3 sun)
{
    float facing = form.facing, puff = form.puff, relief = form.relief, high = form.high;
    float noon = smoothstep(0.1, 0.32, LightStands(sun));
    float falls = saturate((facing + relief * FloorReliefTurns + FloorSeepsRound) / (max(sun.y, FloorSunLeast) + FloorSeepsRound)) * lerp(FloorShadowLit, 1.0, form.open);
    float sees = saturate(FloorHollowSees + (1.0 - FloorHollowSees) * smoothstep(0.0, 0.8, high + puff * FloorPuffOpens));
    float3 day = FloorSunWhite * lerp(FloorSunWarm, 1.0, smoothstep(0.12, 0.5, sun.y)) * (falls * sees * lerp(FloorBounced, 1.0, sees)) + FloorSkyBlue * lerp(FloorBlueDeep, 1.0, sees);
    float gilt = FloorGilt(form) * smoothstep(-0.07, 0.01, sun.y);
    float3 shade = lerp(float3(0.045, 0.04, 0.065), float3(0.1, 0.085, 0.125), saturate(high + puff * 0.8));
    float3 ember = lerp(float3(1.06, 0.93, 0.83), 1.0, smoothstep(0.02, 0.11, sun.y));
    float3 low = FloorSteps(shade, float3(0.27, 0.18, 0.13) * ember, float3(0.8, 0.53, 0.27) * ember, gilt) * (1.0 + 0.7 * puff + 0.6 * relief);
    low *= lerp(FloorNightTint, 1.0, smoothstep(FloorNightWhole, FloorNightFrom, sun.y));
    float skyLight = dot(_AmbientTop, Luminance709);
    return lerp(low * saturate(skyLight / FloorLowSky), day * saturate(skyLight / FloorNoonSky), noon);
}

#endif
