using System;
using UnityEngine;

// How a lamp's light falls on the ground and its grass (FireLight.hlsl, which reads no light of Unity's, only FireLights' slots): the strength and reach that light the ground by a lamp as the paving beside it is lit by Unity's own light, which lamps are nearest the eye, how each fades out as the next comes as near, and which fires' slots they may have (one with no fire, or whose fire is out of sight). A lamp beside a paving is fitted to it (FittedTo): where a lawn in the usual light would be seen brighter than that paving is by the same lamp (a low lamp, whose light grazes the paving and stands full on the blades, by a dark paving: the chalk city's), its light on the ground is drawn in and made weaker until it is not; by a pale paving, the bone city's, it is the usual one. Lawn is how much of a light a green lawn gives back, read off the brightest of the grass beside the chalk city's street.
public readonly struct LampFit
{
    public readonly float bright, reaches;

    public LampFit(float bright, float reaches)
    {
        this.bright = bright;
        this.reaches = reaches;
    }
}

public static class GroundLamps
{
    public const float Bright = 1.2f, Reaches = 1.4f, Within = 60f, FadesBy = 3f, PicksEvery = 0.1f, FireSeenFrom = 400f;
    public const float Lawn = 0.17f, LawnWrap = 0.8f, Unseen = 0.0025f, BesideTo = 6f, BesideEvery = 0.5f, DrawnInBy = 0.05f, LeastReaches = 0.3f, LikedAt = 1f;

    public static readonly LampFit Usual = new(Bright, Reaches);

    public static float Paved(float high, float range, float bright, float along)
    {
        float away = high * high + along * along, r = away / (range * range), edge = Math.Max(0f, 1f - r * r);
        return LampHeld.Of(bright * edge * edge / away) * high / (float)Math.Sqrt(away);
    }

    public static float Grown(float high, float range, float bright, float along, float wrap, LampFit fit)
    {
        float away = high * high + along * along, reach = range * fit.reaches, edge = Math.Max(0f, 1f - away / (reach * reach));
        return LampHeld.Of(bright * fit.bright * edge * edge * edge / (away + 1f)) * (high / (float)Math.Sqrt(away) + wrap) / (1f + wrap);
    }

    public static bool NoBrighter(float high, float range, float bright, float paving, LampFit fit)
    {
        for (float along = 0f; along <= BesideTo; along += BesideEvery)
            if (Lawn * Grown(high, range, bright, along, LawnWrap, fit) > paving * Paved(high, range, bright, along) + Unseen) return false;
        return true;
    }

    public static float Seen(Color colour)
    {
        var c = colour.linear;
        return 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
    }

    public static LampFit FittedTo(float high, float range, float bright, float paving)
    {
        if (NoBrighter(high, range, bright, paving, Usual)) return Usual;
        var best = new LampFit(0f, LeastReaches);
        for (float reaches = Reaches; reaches >= LeastReaches; reaches -= DrawnInBy)
        {
            float under = 0f, over = Bright;
            for (int halved = 0; halved < 10; halved++)
            {
                float tried = (under + over) * 0.5f;
                if (NoBrighter(high, range, bright, paving, new LampFit(tried, reaches))) under = tried;
                else over = tried;
            }
            var fit = new LampFit(under, reaches);
            if (Grown(high, range, bright, LikedAt, LawnWrap, fit) > Grown(high, range, bright, LikedAt, LawnWrap, best)) best = fit;
        }
        return best;
    }

    public static bool Free(Vector4 fire, Vector3 eye) => fire.w <= 0f || (new Vector3(fire.x, fire.y, fire.z) - eye).sqrMagnitude > FireSeenFrom * FireSeenFrom;

    public static float Share(float away, float next) => Math.Min(1f, Math.Max(0f, 1f - away / Math.Min(Within, next)) * FadesBy);

    public static int Put(int[] nearest, float[] away, int found, int lamp, float far)
    {
        if (far >= Within || (found == nearest.Length && far >= away[found - 1])) return found;
        int slot = found < nearest.Length ? found++ : found - 1;
        for (; slot > 0 && away[slot - 1] > far; slot--) (nearest[slot], away[slot]) = (nearest[slot - 1], away[slot - 1]);
        (nearest[slot], away[slot]) = (lamp, far);
        return found;
    }
}
