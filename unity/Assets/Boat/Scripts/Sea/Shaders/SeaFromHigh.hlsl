// The sea as it lies under an eye on a cliff (SeaFromHigh.cs, compiled in by SEA_FROM_HIGH alone, with -sea-blue and the eye well over a deck): the waves FarWaves.cs picks,
// each cut into groups of its own and its crests bent, so no crest runs from edge to edge and no two lie evenly apart; a second train across them; the wind's gusts lying
// dark on the water in long patches; and all of it gone into the haze and the glitter by five kilometres. What the mesh carries of a wave is taken out of the slope as much
// as it was laid in, so near the foot too the light falls on the broken sea. The air under an eye hundreds of metres up is blue, for little of it lies before the water,
// where at the line it is the pale of a hundred kilometres (455).
#ifndef BOAT_SEA_FROM_HIGH_INCLUDED
#define BOAT_SEA_FROM_HIGH_INCLUDED

#if defined(SEA_FROM_HIGH)
float4 _SeaFromHigh;
static const float HighLong = 50.0, HighBentWide = 1.7, HighBent = 1.7, HighGroupAlong = 1.3, HighGroupAcross = 1.7, HighLeast = 0.0, HighMost = 1.7;
static const float HighGoneFrom = 900.0, HighGoneBy = 4500.0, HighChop = 0.15, HighChopNear = 0.35, HighChopFrom = 40.0, HighChopWhole = 300.0, HighGustDark = 0.14, HighVeins = 0.35,
    HighSwellShown = 0.4, HighLanesFrom = 1500.0, HighLanesWhole = 6000.0, HighLanesDark = 2.0, HighNearSky = 0.16, HighFarDark = 0.22, HighLineKept = 0.6, HighLineWarm = 0.55, HighLineFalls = 14.0,
    HighAirFrom = 100.0, HighAirWhole = 900.0, HighAirLine = 0.02, HighAirDown = 0.3, HighAirLowSun = 0.35;
static const half3 HighAirBlue = half3(0.16, 0.36, 0.62);

float HighSeen(float away)
{
    return 1.0 - smoothstep(HighGoneFrom, HighGoneBy, away);
}

float2 HighWaves(float2 rest, float2 dx, float2 dy, float3 look, float lowered, float share, float away, out float crest, out float drawnSlopes, out float2 swelling)
{
    crest = drawnSlopes = 0.0;
    swelling = 0.0;
    float2 slope = 0.0;
    int count = (int)_SeaFarWaves.x;
    float spacing = SeaSpacing(rest), seen = lerp(1.0, HighSeen(away), share);
    float2 at = rest + _SeaOrigin.xy, dxk = float2(dx.x, dy.x), dyk = float2(dx.y, dy.y);
    for (int j = 0; j < count; j++)
    {
        float4 A = _SeaFarA[j], B = _SeaFarB[j];
        float2 along = A.x * dxk + A.y * dyk;
        float resolved = saturate((B.y * rsqrt(max(dot(along, along), 1e-6)) - _SeaFarPixels.x) * _SeaFarPixels.y) * seen;
        float carried = B.z > 1.5 ? 0.0 : saturate((B.y / spacing - 2.0) * 0.5);
        if (max(resolved, carried) <= 0.0) continue;
        float taken = lerp(min(carried, resolved), carried, share);
        float a = A.w * (B.z < 0.5 ? lowered : B.z < 1.5 ? look.z : 1.0) * (B.z > 1.5 ? share : 1.0);
        float f = A.z * dot(A.xy, rest) - B.x;
        float2 lengths = at / B.y;
        float bend = GustNoise(lengths * (1.0 / HighBentWide) + j * 7.77 + 3.3) - 0.5;
        float2 turned = float2(dot(lengths, A.xy), lengths.y * A.x - lengths.x * A.y) * float2(1.0 / HighGroupAlong, 1.0 / HighGroupAcross);
        float group = lerp(HighLeast, HighMost, smoothstep(0.2, 0.8, GustNoise(turned + j * 17.31)));
        float bent = f + share * 6.2831853 * HighBent * bend;
        float c = 0.0, s = 0.0, cBent = cos(bent), sBent = sin(bent);
        [branch] if (taken > 0.0)
        {
            c = cos(f);
            s = sin(f);
        }
        [branch] if (look.y > 0.0 && B.z < 1.5)
        {
            SeaSeamTurn((int)B.w, look.y, c, s);
            SeaSeamTurn((int)B.w, look.y, cBent, sBent);
        }
        group = lerp(1.0, group, share);
        float ak = a * A.z;
        slope += A.xy * (ak * (resolved * group * cBent - taken * c));
        crest += a * (resolved * group * sBent - taken * s);
        float left = saturate(resolved * group * group - carried);
        drawnSlopes += ak * ak * left * lerp(left, 1.0, share);
        if (B.y >= HighLong) swelling += A.xy * (ak * group * cBent * resolved);
    }
    crest *= look.x;
    drawnSlopes *= 0.5 * look.x * look.x;
    swelling *= look.x;
    return slope * look.x;
}

float2 HighChopped(float2 at, float2 a, float2 b, float2 c, float2 d, float away)
{
    float4 where = float4(GustNoise(at / 37.0 + 5.1), GustNoise(at / 53.0 + 29.0), GustNoise(at / 71.0 + 67.0), GustNoise(at / 29.0 + 83.0));
    where = smoothstep(0.25, 0.75, where);
    return (a * where.x + b * where.y + c * where.z + d * where.w) * (HighSeen(away) * lerp(HighChopNear, 1.0, smoothstep(HighChopFrom, HighChopWhole, away)));
}

float HighGusts(float2 at, float away, float lowSun)
{
    float2 way = normalize(_SeaWind.xy + float2(1e-4, 0.0)), turned = float2(dot(at, way), at.y * way.x - at.x * way.y);
    float bend = GustNoise(at / 130.0 + 91.0) - 0.5;
    float2 bent = turned + 60.0 * float2(bend, -bend);
    float patch = 0.6 * GustNoise(bent / float2(410.0, 150.0)) + 0.4 * GustNoise(bent / float2(130.0, 47.0) + 13.0);
    float gusts = smoothstep(0.42, 0.75, patch) * HighSeen(0.6 * away), lanes = lowSun * smoothstep(HighLanesFrom, HighLanesWhole, away);
    [branch] if (lanes > 0.0) gusts += HighLanesDark * lanes * smoothstep(0.35, 0.65, GustNoise(bent / float2(900.0, 340.0) + 27.0));
    return gusts;
}

half3 HighByLowSun(half3 color, half3 sky, half3 atTheLine, float turned, float up, float behind, float shown)
{
    color = lerp(color, atTheLine * HighLineKept, HighLineWarm * shown * behind * (1.0 - _Night.x) * exp2(-HighLineFalls * up));
    return lerp(color, sky, HighNearSky * shown * max(turned, 0.0)) * (1.0 + HighFarDark * shown * min(turned, 0.0));
}

half3 HighAired(half3 color, float3 trueWS, float down, float shut, float sunUp)
{
    float3 toward = trueWS - _WorldSpaceCameraPos;
    float clear = (1.0 - shut) * (1.0 - saturate(_FogLook.x)) * lerp(HighAirLowSun, 1.0, smoothstep(0.1, 0.6, sunUp));
    float blue = clear * smoothstep(HighAirFrom, HighAirWhole, EyeOver(_SeaLevel)) * sqrt(smoothstep(HighAirLine, HighAirDown, down));
    return lerp(HazeBehind(toward) * lerp(half3(1.0, 1.0, 1.0), HighAirBlue, blue), color, AirSeen(length(toward)));
}
#endif

#endif
