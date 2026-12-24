// How much of the sun gets through the clouds to a place (CloudPass.shader, Shadow) and, at the four texels round the eye, through them over the sun's whole disc (Disc). Each of the disc's 256
// parts is a dot of its own: when one texel asked for all of them in a row, the whole picture waited for it (#1647, M2 Pro: 6 ms every second picture through the morning and the afternoon).
#ifndef BOAT_CLOUD_SHADE
#define BOAT_CLOUD_SHADE

float4 _CloudShadowRect;
float _CloudShadowLeast;
TEXTURE2D(_CloudDiscTex);

static const float ShadowNone = 0.06, ShadowWhole = 0.16, DiscTall = 0.0285, DiscWide = 0.036, DiscFeltBelow = 0.5, DiscFeltNone = 0.9, GoldenTurn = 2.399963;
static const uint DiscParts = 256, DiscSide = 16;

float ThroughToward(float3 p, float3 sun, float within)
{
    float depth = 0.0, height = _CloudBase + 80.0, step = 260.0;
    float2 landAlong = LandAlongRay(sun, p);
    LandHere = landAlong.x <= landAlong.y;
    [loop] for (int j = 0; j < 7; j++)
    {
        depth += DensityAlone(p + sun * ((height + step * within - p.y) / sun.y), true) * step / sun.y;
        height += step;
        step *= 1.55;
    }
    return max(exp(-depth * _CloudDensity * 0.45), _CloudShadowLeast);
}

float3 ShadedPlace(float2 uv)
{
    return float3(_CloudShadowRect.x + uv.x / _CloudShadowRect.z, 2.0, _CloudShadowRect.y + uv.y / _CloudShadowRect.z);
}

float DiscFelt(float3 sun)
{
    return sun.y < ShadowNone ? 0.0 : 1.0 - smoothstep(DiscFeltBelow, DiscFeltNone, sun.y);
}

float ThroughDiscPart(uint2 at)
{
    float3 sun = normalize(_SunDirection);
    if (DiscFelt(sun) <= 0.0) return 1.0;
    uint2 corner = at / DiscSide, within = at % DiscSide;
    float part = within.y * DiscSide + within.x, away = sqrt((part + 0.5) / DiscParts), turn = part * GoldenTurn;
    float3 aside = normalize(cross(float3(0.0, 1.0, 0.0), sun));
    float3 toward = normalize(sun + aside * (away * cos(turn) * DiscWide) + float3(0.0, away * sin(turn) * DiscTall, 0.0));
    return ThroughToward(ShadedPlace((_CloudShadowRect.w * 0.5 - 0.5 + corner) / _CloudShadowRect.w), toward, frac(part * 0.754877 + 0.5));
}

float ThroughDisc(float2 uv)
{
    uint2 from = uint2(clamp(floor(uv * _CloudShadowRect.w) - _CloudShadowRect.w * 0.5 + 1.0, 0.0, 1.0)) * DiscSide;
    float sum = 0.0;
    [loop] for (uint k = 0; k < DiscParts; k++) sum += LOAD_TEXTURE2D(_CloudDiscTex, from + uint2(k % DiscSide, k / DiscSide)).r;
    return sum / DiscParts;
}

#endif
