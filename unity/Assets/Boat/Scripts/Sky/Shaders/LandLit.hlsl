// The light an island throws up on the belly of its own cloud (#1109, -find-the-way; LandUnder.cs says its colour): laid once over the drawn sky before
// the sea, where no solid thing hides it, only while an island's lit cloud is near, so neither the clouds' march nor the sky's own pixels ask anything
// for it. The way looked along meets the clouds' foot at a place: over the island's cloud it is seen from beneath and wears the whole colour, and where
// it comes in through the cloud's side it wears less of it the higher that is.
#ifndef BOAT_LAND_LIT
#define BOAT_LAND_LIT

float4 _CloudLandUnder[4];
float _LandLitHigh;

static const float LandLitWide = 0.95, LandLitSoft = 0.62, LandLitRoom = 300.0, LandLitFades = 700.0, LandLitShadeTo = 0.9, LandLitSunFrom = 1.8;

float LandLitBelly(float4 clouds)
{
    float shines = dot(clouds.rgb, Luminance709) / max(1.0 - clouds.a, 0.05) / max(dot(_AmbientTop, Luminance709), 1e-4);
    return saturate(1.0 - clouds.a) * (1.0 - smoothstep(LandLitShadeTo, LandLitSunFrom, shines));
}

float LandLitThere(float seen, float from, float to)
{
    return smoothstep(from - LandLitRoom - LandLitFades, from - LandLitRoom, seen) * (1.0 - smoothstep(to + LandLitRoom, to + LandLitRoom + LandLitFades, seen));
}

float3 LandLitTint(float3 d, float seen)
{
    float start = 0.0, end = 0.0;
    float3 tint = 1.0;
    if (!CloudLayerAlong(float3(0.0, Earth + _WorldSpaceCameraPos.y, 0.0), d, start, end)) return tint;
    float2 met = _WorldSpaceCameraPos.xz + d.xz * start, along = d.xz / max(length(d.xz), 1e-4);
    float rises = d.y / max(length(d.xz), 1e-4);
    [loop] for (int k = 0; k < 4; k++)
    {
        float4 at = _CloudLand4[k], under = _CloudLandUnder[k];
        if (under.w <= 0.0 || at.w <= 0.0) continue;
        float wide = LandLitWide / sqrt(at.z);
        float2 off = met - at.xy;
        float ahead = dot(off, along), aside = max(dot(off, off) - ahead * ahead, 0.0), half_ = sqrt(max(wide * wide - aside, 0.0)), into = max(-ahead - half_, 0.0);
        if (aside >= wide * wide || ahead > half_) continue;
        float edge = 1.0 - smoothstep(LandLitSoft, 1.0, (into > 0.0 ? sqrt(aside) : length(off)) / wide);
        tint = lerp(tint, under.rgb, under.w * edge * exp(-into * rises / _LandLitHigh) * LandLitThere(seen, start + into, start + half_ - ahead));
    }
    return tint;
}

#endif
