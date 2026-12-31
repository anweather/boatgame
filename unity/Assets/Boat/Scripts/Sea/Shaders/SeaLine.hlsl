// The line where the sea meets the sky (687, unity/docs/sea-and-waves.md "The line where the sea meets the sky"). The mesh stands within a tenth of a pixel of the true
// line, but a line so nearly level cut off at whole dots, or at quarters of one, is drawn in long steps: so over its last dot and a half the sea goes over into what the
// screen shows just over the line, and the line's place is worked out and not cut. The farthest water is drawn a fifth of a dot high (SeaLineLifted), so that no dot
// under the line is missed. Before that it pales into the haze over a hair's breadth, as much as the air is damp or thick (SeaLineHair, once a corner): hardly at all on
// a clear evening. Waves lower than the eye stand less than a dot over the line and are taken with it; where they are tall beside the eye (LineTallFrom), how near the
// line a piece of water is, is told by how far off it lies, so a crest close by that stands over the line stays whole.
#ifndef BOAT_SEA_LINE_INCLUDED
#define BOAT_SEA_LINE_INCLUDED

static const float LineLift = 0.0003, LineLiftFrom = 0.3, LineLiftWhole = 0.6;
static const float LineAskedLeast = 0.006, LineHairSeen = 4.0, LineSoftDots = 1.5, LineOverDots = 1.5, LineTallFrom = 1.5, LineTallWhole = 2.5;
static const float LineClearReach = 60000.0, LineDampReach = 18000.0, LineDampFrom = 0.1, LineDampWhole = 0.8, LineThickFrom = 0.00003, LineThickWhole = 0.00015;
static const float LineHairByDay = 0.5, LineHairMost = 0.85, LineHairThin = 0.0006, LineHairWide = 0.003, LineHairFrom = 0.1, LineHairWhole = 0.4, LineDayFrom = 0.1, LineDayWhole = 0.5;

float SeaLineLifted(float seenFrom, float dip)
{
    return dip > 0.0 ? seenFrom * LineLift * smoothstep(LineLiftFrom, LineLiftWhole, seenFrom / (dip * WorldShell())) : 0.0;
}

float SeaLineHair(float sunUp)
{
    float damp = saturate((LineClearReach - 1.0 / max(_Air.x, 1e-6)) / (LineClearReach - LineDampReach));
    float hazed = max(smoothstep(LineDampFrom, LineDampWhole, damp), smoothstep(LineThickFrom, LineThickWhole, _Air.y));
    return LineHairMost * max(hazed, LineHairByDay * smoothstep(LineDayFrom, LineDayWhole, sunUp) * (1.0 - saturate(_Night.x)));
}

float SeaLineWide(float hair)
{
    return lerp(LineHairThin, LineHairWide, hair);
}

float SeaLineAsks(float dip, float hair)
{
    return dip + max(LineAskedLeast, LineHairSeen * SeaLineWide(hair));
}

float3 SeaByTheLine(float3 p, float down, float asks, float hair)
{
    float3 found = float3(1.0, 1.0, 0.0);
    [branch] if (down < asks)
    {
        float eye = EyeOver(_SeaLevel), dip = HorizonDip(eye), seenFrom = max(length(p - _WorldSpaceCameraPos), 1.0);
        float below = max((eye + WorldDrop(seenFrom)) / seenFrom - dip, 0.0), dots = 0.5 * abs(UNITY_MATRIX_P._m11) * _ScreenSize.y;
        found.x -= hair * smoothstep(LineHairFrom, LineHairWhole, seenFrom / max(dip * WorldShell(), 1.0)) * exp(-below / SeaLineWide(hair));
        found.y = saturate(lerp(down - dip, below, smoothstep(LineTallFrom, LineTallWhole, _SeaHs / eye)) * dots / LineSoftDots);
        found.z = max(down - dip, 0.0) * dots + LineOverDots;
    }
    return found;
}

half3 SeaMeetsTheSky(half3 drawn, float3 line_, float down, float2 screen)
{
    [branch] if (line_.y < 1.0)
    {
        float2 falls = float2(ddx(down), ddy(down)), up = -falls / max(length(falls), 1e-9) * line_.z;
        drawn = lerp(OnScreenAt(screen + up.x * ddx(screen) + up.y * ddy(screen)), drawn, (half)line_.y);
    }
    return drawn;
}

#endif
