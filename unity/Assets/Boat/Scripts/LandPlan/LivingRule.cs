using UnityEngine;

// What the land gives a plant and what comes of it (#1807, -life-first), as plain sums anybody can ask of a place: how wet it is from how much of the hill drains through it and how near a stream runs, how deep its soil lies, and how well a wood would stand there. LivingLand asks it of an island made for a city, ValleyLife of the Valley Island (#1770).
public static class LivingRule
{
    public const float DrainsFrom = 3.4f, DrainsTo = 8.6f, StreamWets = 16f, SoilOnLevel = 0.62f, SoilSlides = 1.7f, SunTilt = 1.5f, SaltFades = 95f, BySurf = 26f, ReedWet = 0.72f, ReedSlope = 0.085f, BareSlope = 0.6f, ThinSoil = 0.22f, ThinSlope = 0.42f, WoodFrom = 0.44f, ScrubFrom = 0.33f, HerdsKeep = 0.62f, HerdsFar = 330f, HerdsSlope = 0.2f, DriftShare = 0.3f;

    public static float Wet(float squareMetres, float cell, float slope, float toStream, float overStream)
    {
        float drains = Mathf.Log((squareMetres + 16f) / cell / (slope + 0.04f));
        float byStream = Mathf.Exp(-toStream / StreamWets) * Mathf.Clamp01(1.2f - overStream / 3.5f);
        return Mathf.Max(Mathf.Clamp01((drains - DrainsFrom) / (DrainsTo - DrainsFrom)), byStream);
    }

    public static float Soil(float slope, float ridge, float laid, float wet) => Mathf.Clamp01(SoilOnLevel - slope * SoilSlides - Mathf.Clamp(ridge, -4f, 8f) * 0.035f + laid + wet * 0.22f);

    public static float Salt(float toSea, float upwind, float shelter) => Mathf.Max(Mathf.Exp(-toSea / BySurf), Mathf.Exp(-upwind / SaltFades) * (1f - 0.75f * shelter));

    public static float Grazed(float walk, float slope) => Mathf.Clamp01(1.25f - walk / HerdsFar) * Mathf.Clamp01(1.3f - slope / HerdsSlope);

    public static float Wood(float soil, float wet, float shelter, float sun, float salt, float ridge, float drift)
    {
        float water = 1f - Mathf.Abs(wet - 0.45f) * 0.9f;
        return soil * 0.62f + water * 0.3f + shelter * 0.24f + (sun - 0.5f) * 0.12f - salt * 0.95f - Mathf.Max(0f, ridge) * 0.022f + (drift - 0.5f) * DriftShare;
    }

    public static Grows Best(float slope, float soil, float wood, float herds)
    {
        if (slope > BareSlope || soil < ThinSoil && slope > ThinSlope) return Grows.Bare;
        wood -= herds * HerdsKeep;
        if (wood > WoodFrom) return Grows.Wood;
        return wood > ScrubFrom && herds < 0.55f ? Grows.Scrub : Grows.Meadow;
    }
}
