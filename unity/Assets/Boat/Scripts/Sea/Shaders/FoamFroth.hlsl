// The froth of a whitecap (FoamTorn.hlsl draws with it what the square of foam and the far caps lay): no cells and no net, but noise of many sizes,
// from a car's length to bubbles of a few centimetres, that a thickness is held against. Thick, it closes to white with a torn rim; thinner it is
// patches of fine bubbles; old, it is strands along the wind. What is smaller than a pixel goes to its mean, so it is soft far off and does not
// flicker. FrothMoved carries the square's half-metre texels a little to and fro and down the wind, in tongues, so a crest spills over its front and
// no texel's side is seen.
#ifndef BOAT_FOAM_FROTH_INCLUDED
#define BOAT_FOAM_FROTH_INCLUDED

static const float FrothGain = 2.2, FrothSpills = 1.5, FrothStrays = 0.9, FrothBubbles = 0.045;

struct Froth
{
    float patches, strands, lost;
};

float FrothValue(float2 at)
{
    float2 c = floor(at), f = at - c, a = frac(float2(c.x, c.x + 1.0) * 0.1031) * 37.0 + 1.7, b = frac(float2(c.y, c.y + 1.0) * 0.11369) * 41.0 + 2.3;
    f = f * f * (3.0 - 2.0 * f);
    float4 corners = frac(a.xyxy * b.xxyy * (a.xyxy + b.xxyy) * 0.07153);
    float2 rows = lerp(corners.xz, corners.yw, f.x);
    return lerp(rows.x, rows.y, f.y);
}

float FrothNoise(float2 at, float size, float pixel, float salt)
{
    float kept = 1.0 - smoothstep(0.25, 0.7, pixel / size);
    [branch] if (kept <= 0.0) return 0.5;
    return lerp(0.5, FrothValue(at / size + salt), kept);
}

float FrothPixel(float2 dx, float2 dy)
{
    return sqrt(max(length(dx), length(dy)) * min(length(dx), length(dy)));
}

float2 FrothWay()
{
    return _SeaStreakA.z > _SeaStreakB.z ? _SeaStreakA.xy : _SeaStreakB.xy;
}

float2 FrothMoved(float2 still, float pixel)
{
    float tongues = FrothNoise(still, 1.1, pixel, 27.0), strays = FrothNoise(float2(still.y, -still.x), 0.7, pixel, 63.0);
    float2 way = FrothWay();
    return -way * FrothSpills * tongues * tongues - FrothStrays * (strays - 0.5) * float2(-way.y, way.x);
}

Froth FrothRead(float2 still, float pixel, bool stringy)
{
    float2 turned = float2(still.x * 0.8 - still.y * 0.6, still.x * 0.6 + still.y * 0.8), way = FrothWay();
    float broad = FrothNoise(still, 3.7, pixel, 3.0), torn = FrothNoise(turned, 1.3, pixel, 41.0), crumbs = FrothNoise(float2(still.x * 0.28 +
        still.y * 0.96, still.y * 0.28 - still.x * 0.96), 0.43, pixel, 77.0), specks = FrothNoise(turned, 0.13, pixel, 131.0);
    [branch] if (pixel < FrothBubbles) specks = lerp(specks, FrothNoise(still, FrothBubbles, pixel, 7.0), 0.45);
    Froth o;
    o.patches = 0.5 + FrothGain * (0.2 * broad + 0.26 * torn + 0.29 * crumbs + 0.25 * specks - 0.5);
    o.strands = 0.5;
    o.lost = smoothstep(0.1, 1.2, pixel);
    [branch] if (stringy)
    {
        float2 along = float2(dot(still, way), still.y * way.x - still.x * way.y);
        along.y += 1.3 * (broad - 0.5) + 0.35 * (torn - 0.5);
        float strands = FrothNoise(along * float2(0.09, 1.0), 0.67, pixel, 19.0), hairs = FrothNoise(along * float2(0.09, 1.0), 0.23, pixel, 57.0);
        o.strands = 0.5 + FrothGain * (0.42 * strands + 0.24 * hairs + 0.2 * torn + 0.14 * crumbs - 0.5);
    }
    return o;
}

float FrothCover(float rough, float thick, float lost)
{
    float needs = lerp(1.05, 0.1, thick), soft = 0.12 + 0.25 * lost;
    return smoothstep(needs - soft, needs + soft, rough) * lerp(0.45, 1.0, smoothstep(needs, needs + 0.5, rough));
}

#endif
