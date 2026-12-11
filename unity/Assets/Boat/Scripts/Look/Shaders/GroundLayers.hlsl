// The ground's layers (B93, GroundLayers.cs): how lush, dry and bare the grass is at a place, from the island's
// layer map (r lush, g dry, b its soft patches, a its worn spots), the palms' shade, how steep it is and finer
// noise; and the grass's colour from them. For the land's shader and the grass that grows from it.
// A generated island's toned look (F42, MadeLooks.Toned) is grained by the same layers (MadeTurf), on its ground and its blades alike.
#ifndef BOAT_GROUND_LAYERS
#define BOAT_GROUND_LAYERS

TEXTURE2D(_GroundLayers);

float GroundHash(float2 p)
{
    p = frac(p * float2(0.1031, 0.1030));
    p += dot(p, p.yx + 33.33);
    return frac((p.x + p.y) * p.y);
}

float GroundNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    float2 u = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(GroundHash(i), GroundHash(i + float2(1, 0)), u.x), lerp(GroundHash(i + float2(0, 1)), GroundHash(i + float2(1, 1)), u.x), u.y);
}

float GroundRough(float2 local)
{
    return GroundNoise(local * 0.35) * 0.6 + GroundNoise(local * 1.7) * 0.4;
}

float GroundGreen(float height, float upright, float rough, float patchy)
{
    return smoothstep(1.7, 3.6, height + (patchy - 0.5) * 2.2 + (rough - 0.5) * 0.8) * smoothstep(0.45, 0.62, upright);
}

float GrassClump(float2 local)
{
    return GroundNoise(local * 0.27 + 5.3) * 0.6 + GroundNoise(local * 0.113 + 17.9) * 0.4;
}

float GrassTussock(float2 local)
{
    return smoothstep(0.25, 0.75, GroundNoise(local * 0.6 + 7.7));
}

float GroundBare(float rockMark, float upright, float rough, float height)
{
    return max(rockMark, (1.0 - smoothstep(0.42, 0.58, upright + (rough - 0.5) * 0.12)) * smoothstep(0.3, 1.2, height));
}

struct GroundLayer
{
    float lush, dry, earth, patch, tone;
};

float4 GroundLayerMap(float2 local, float4 mapRect)
{
    if (mapRect.z <= 0.0) return float4(0.0, 0.0, 0.5, 0.0);
    return SAMPLE_TEXTURE2D_LOD(_GroundLayers, sampler_LinearClamp, (local - mapRect.xy) * mapRect.zw, 0);
}

GroundLayer GroundLayersAt(float2 local, float4 mapRect, float upright, float crownShade)
{
    float4 m = GroundLayerMap(local, mapRect);
    float mid = GroundNoise(local * 0.085);
    float near = GroundNoise(local * 0.21);
    float fine = GroundNoise(local * 0.43);
    GroundLayer l;
    l.patch = m.b;
    l.lush = saturate(m.r * 0.9 + crownShade * 2.6 + (m.b - 0.5) * 0.6 + (mid - 0.5) * 0.4 + (near - 0.5) * 0.35);
    l.dry = 0.9 * smoothstep(0.3, 0.9, m.g * 0.9 + (0.5 - m.b) * 0.5 + (mid - 0.5) * 0.7 + (near - 0.5) * 0.35 - l.lush * 0.6);
    l.tone = mid * 0.5 + near * 0.3 + fine * 0.2;
    float steep = smoothstep(0.86, 0.68, upright + (fine - 0.5) * 0.08 + (mid - 0.5) * 0.06);
    float worn = m.a * smoothstep(0.3, 0.55, fine * 0.4 + near * 0.6);
    l.earth = saturate(max(steep * 0.85, worn));
    return l;
}

float GrassLawn(float cover, float green, GroundLayer l)
{
    return smoothstep(0.55, 0.85, cover) * smoothstep(0.45, 0.75, green) * (1.0 - smoothstep(0.3, 0.7, l.dry)) * (1.0 - smoothstep(0.2, 0.6, l.earth));
}

float GrassRootsOnSand(float green, float cover, float clump, float tussock, float lawn)
{
    float blades = min(cover * lerp(0.55, 1.0, smoothstep(0.1, 0.45, clump + 0.25 * cover)), saturate(green * 1.333));
    return saturate(blades * 6.0) * smoothstep(0.35, 0.6, cover) * (1.0 - lawn) * lerp(0.8, 1.0, smoothstep(0.3, 0.75, tussock));
}

half3 GroundTurf(GroundLayer l, half3 grass, half3 lush, half3 dry, half3 earth, float rough)
{
    half3 c = lerp(grass, lush, l.lush);
    c = lerp(c, dry, l.dry);
    c *= (0.78 + 0.44 * l.tone) * (0.9 + 0.2 * rough);
    return lerp(c, earth * (0.85 + 0.3 * rough), l.earth);
}

half3 MadeTurf(half3 toned, GroundLayer l, float rough)
{
    half3 c = toned * lerp(half3(1.0, 1.0, 1.0), half3(0.62, 0.8, 0.72), l.lush);
    c *= lerp(half3(1.0, 1.0, 1.0), half3(1.3, 1.12, 0.62), l.dry);
    c *= (0.78 + 0.44 * l.tone) * (0.9 + 0.2 * rough);
    return lerp(c, half3(0.16, 0.1, 0.045) * (0.85 + 0.3 * rough), l.earth * 0.6);
}

#endif
