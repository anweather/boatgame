// The line where the sea meets the sky (687, unity/docs/sea-and-waves.md "The line where the sea meets the sky"). The mesh stands within a tenth of a pixel of the true line, but a line so nearly level cut off at whole dots, or at quarters of one, is drawn in long steps: so over its last dot and a half the sea goes over into what the screen shows just over the line, and the line's place is worked out and not cut. Before that it pales into the haze over a hair's breadth, as much as the air is damp or thick (SeaLineHair, once a corner): hardly at all on a clear evening. Waves lower than the eye stand less than a dot over the line and are taken with it; where they are tall beside the eye (LineTallFrom), how near the line a piece of water is, is told by how far off it lies, so a crest close by that stands over the line stays whole.
#ifndef BOAT_SEA_LINE_INCLUDED
#define BOAT_SEA_LINE_INCLUDED

static const float LineAskedLeast = 0.006, LineHairSeen = 4.0, LineSoftDots = 1.5, LineOverDots = 1.5, LineTallFrom = 1.5, LineTallWhole = 2.5;
static const float LineClearReach = 60000.0, LineDampReach = 18000.0, LineDampFrom = 0.1, LineDampWhole = 0.8, LineThickFrom = 0.00003, LineThickWhole = 0.00015;
static const float LineHairByDay = 0.5, LineHairMost = 0.85, LineHairThin = 0.0006, LineHairWide = 0.003, LineHairFrom = 0.1, LineHairWhole = 0.4, LineDayFrom = 0.1, LineDayWhole = 0.5;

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

half3 SeaMeetsTheSky(half3 drawn, float3 p, float down, float asks, float hair, float2 screen)
{
    [branch] if (down > asks) return drawn;
    float dip = HorizonDip(EyeOver(_SeaLevel));
    float3 toward = p - _WorldSpaceCameraPos;
    float seenFrom = max(length(toward), 1.0);
    float below = max((EyeOver(_SeaLevel) + WorldDrop(seenFrom)) / seenFrom - dip, 0.0);
    float dot_ = 2.0 / (abs(UNITY_MATRIX_P._m11) * _ScreenSize.y);
    float away = smoothstep(LineHairFrom, LineHairWhole, seenFrom / max(dip * WorldShell(), 1.0));
    drawn = lerp(drawn, HazeBehind(toward), (half)(hair * away * exp(-below / SeaLineWide(hair))));
    float under = lerp(down - dip, below, smoothstep(LineTallFrom, LineTallWhole, _SeaHs / EyeOver(_SeaLevel)));
    float sea = saturate(under / (dot_ * LineSoftDots));
    [branch] if (sea >= 1.0) return drawn;
    float2 falls = float2(ddx(down), ddy(down));
    float2 up = -falls / max(length(falls), 1e-9) * (max(down - dip, 0.0) / dot_ + LineOverDots);
    half3 over = OnScreenAt(screen + up.x * ddx(screen) + up.y * ddy(screen));
    return lerp(over, drawn, (half)sea);
}

#endif
