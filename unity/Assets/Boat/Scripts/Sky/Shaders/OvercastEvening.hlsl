// The end of a grey day (-cloud-fluff): under an overcast with the sun low the deck is one whole deck, slate and a little violet, its rolls just told, faintly rose from
// below toward where the sun goes down, and under its far edge the one long bar of light along the line is left as it is. Where the marched sheet was thin or torn the last
// sun burned through it as orange blots in a deck gone nearly black. A hole is left open, its edge widened, and the light on its edge is held to the deck's (680): filled
// with slate, only its rim was left to see. The glow is seen through the deck's thin places and not before it, and the high veils in a hole are smooth and pale (686).
// SkyOver.hlsl asks it of every pixel over the line; a fair evening and the night are not touched. By day the bar of light under a grey deck is a cool grey and not brown
// (GreyDayOnTheLine), for the haze as for the sky.
#ifndef BOAT_OVERCAST_EVENING
#define BOAT_OVERCAST_EVENING

static const float EveningFrom = 0.36, EveningWhole = 0.14, EveningGone = -0.16, EveningLeaves = -0.07, EveningGreyFrom = 0.25, EveningGreyWhole = 0.5, EveningThereFrom = 0.12,
    EveningThereWhole = 0.36;
static const float EveningBarTill = 0.012, EveningDeckFrom = 0.055, EveningDeckFar = 22000.0, EveningLit = 0.17, EveningOverhead = 0.75;
static const float EveningHolesTill = 0.6, EveningHolesShut = 0.8, EveningHolesLeft = 0.08, EveningEvenTone = 0.8, EveningHeldFrom = 0.75, EveningHeldWhole = 0.95,
    EveningEdgeHeld = 10.0, EveningFormHeld = 30.0, EveningFormShut = 1.2, EveningEdgeToward = 0.7;
static const float EveningRoseFrom = 0.26, EveningRoseWhole = 0.02, EveningRoseLeaves = -0.03, EveningRoseGone = -0.1, EveningRoseLit = 0.4, EveningRoseFalls = 4.5;
static const float EveningRollsWide = 14000.0, EveningRollsNarrow = 5200.0, EveningThinsFrom = 0.15, EveningThinsWhole = 0.5,
    EveningRollDark = 0.8, EveningRollPale = 1.25, EveningQuiet = 1.25, EveningDusk = 0.55;
static const float3 EveningPale = float3(0.15, 0.19, 0.24);
static const float3 EveningSlate = float3(0.9, 0.93, 1.14), EveningRose = float3(1.0, 0.4, 0.42);

float4 OvercastAtEvening(float4 clouds, float3 d, float3 sun, out float quiet, out float seeps)
{
    quiet = 0.0;
    seeps = 1.0;
    [branch] if (_CloudFluff <= 0.0 || _SunDisc < 0.5 || _SkyHere.z <= EveningGreyFrom || sun.y >= EveningFrom) return clouds;
    float low = smoothstep(EveningFrom, EveningWhole, sun.y) * smoothstep(EveningGone, EveningLeaves, sun.y) * smoothstep(EveningGreyFrom, EveningGreyWhole, _SkyHere.z);
    if (low <= 0.0 || d.y <= EveningBarTill || SeaOfCloudSeen()) return clouds;
    float level = max(length(d.xz), 1e-3), away = min((_CloudBase - _WorldSpaceCameraPos.y) * level / d.y, EveningDeckFar);
    float there = smoothstep(EveningThereFrom, EveningThereWhole, RegionAt(_WorldSpaceCameraPos.xz + d.xz / level * away, RoundMip).a);
    float whole = saturate(_CloudFluff) * low * there * smoothstep(EveningBarTill, EveningDeckFrom, d.y);
    float bright = dot(_HorizonColor, Luminance709), lit = bright * EveningLit, form = dot(clouds.rgb, Luminance709);
    float setting = smoothstep(EveningRoseFrom, EveningRoseWhole, sun.y) * smoothstep(EveningRoseGone, EveningRoseLeaves, sun.y), toward = GlowToward(d, sun);
    float2 over = _WorldSpaceCameraPos.xz + d.xz / level * away + _CloudWind.xz + _CloudBy.xz;
    float rolls = Noise2Lod(over / EveningRollsWide, 0.37, SheetLod(_CloudBase, d, EveningRollsWide / 64.0)) * 0.6
        + Noise2Lod(over / EveningRollsNarrow, 0.71, SheetLod(_CloudBase, d, EveningRollsNarrow / 64.0)) * 0.4;
    float thins = smoothstep(EveningThinsFrom, EveningThinsWhole, rolls);
    float3 deck = EveningSlate * lit * lerp(1.1, EveningOverhead, saturate(d.y * 1.4))
        + EveningRose * (bright * EveningRoseLit * setting * toward * toward * toward * exp(-EveningRoseFalls * d.y) * thins * thins)
        + DuskGrey * (EveningDusk * _Afterglow.x);
    float facing = toward * toward * toward * toward, held = smoothstep(EveningHeldFrom, EveningHeldWhole, whole) * (1.0 - EveningEdgeToward * facing);
    float shut = smoothstep(EveningHolesTill, EveningHolesShut, _SkyHere.z), covered = 1.0 - clouds.a, own = form / max(covered, 1e-3) / lit;
    float relief = own / (1.0 + own * own * lerp(EveningFormHeld, EveningFormShut, shut) * held);
    deck *= lerp(EveningEvenTone, 0.74 + 0.52 * relief / (relief + 0.6), smoothstep(0.0, lerp(0.01, 1.0, held), covered)) * lerp(1.0, lerp(EveningRollDark, EveningRollPale, thins), held);
    float gaps = clouds.a * lerp(1.0, EveningHolesLeft, shut);
    quiet = saturate(EveningQuiet * whole);
    seeps = lerp(1.0, thins * thins, whole);
    clouds.rgb /= 1.0 + held * EveningEdgeHeld * max(own - 1.0, 0.0);
    return lerp(clouds, float4(deck * (1.0 - gaps), gaps), whole);
}

static const float GreyDayFrom = 0.14, GreyDayWhole = 0.36, GreyLineWhole = 0.03, GreyLineGone = 0.2, GreyLineMost = 0.92, GreyBrownFrom = 0.72, GreyBrownWhole = 0.98;
static const float3 GreyLine = float3(0.87, 0.98, 1.18);

float3 GreyDayOnTheLine(float3 seen, float3 d, float3 sun)
{
    [branch] if (_CloudFluff <= 0.0 || d.y >= GreyLineGone || sun.y <= GreyDayFrom || _SkyHere.z <= EveningGreyFrom || SeaOfCloudSeen()) return seen;
    float grey = saturate(_CloudFluff) * smoothstep(GreyDayFrom, GreyDayWhole, sun.y) * smoothstep(EveningGreyFrom, EveningGreyWhole, _SkyHere.z) * (1.0 - smoothstep(GreyLineWhole,
        GreyLineGone, d.y));
    return lerp(seen, dot(seen, Luminance709) * GreyLine, GreyLineMost * grey * smoothstep(GreyBrownFrom, GreyBrownWhole, seen.r / max(seen.b, 1e-4)));
}

#endif
