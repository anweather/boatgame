using System.Collections.Generic;
using UnityEngine;

// A driftwood fire a washed-up sailor makes on the beach with two empty hands (#1662), as plain rules: three pieces of driftwood laid together, two of them rubbed until they catch, how long the wood burns and what rain does to it, white smoke while weed smoulders on it, and how far its glow and its smoke are seen, by the village fire's own reach and by how thick the smoke stands on the screen. Off unless started with -beach-fire; nothing in play reads it yet.
public static class BeachFire
{
    public const string Asked = "-beach-fire";
    public static bool On = CommandLine.Has(Asked);

    public const int Pieces = 3, MostPieces = 6;
    public const float LaidWithin = 1f, RubsFor = 20f, RubsAt = 0.3f, CoolsIn = 5f, PieceBurns = 600f, WeedSmokes = 300f;
    public const float VillageSeen = 2700f, VillageWide = VillageLights.ClearGlowLeast, Wide = 0.7f;
    public const float SmokeWide = 4f, SmokeThick = 0.38f, WeedTimes = 1.6f, Noticed = 0.1f, SmokePixels = 3f, Pixel = 60f * Mathf.Deg2Rad / 1080f, FogGlowReach = 2.5f;

    public static bool Laid(IReadOnlyList<Vector2> pieces)
    {
        for (int i = 0; i < pieces.Count; i++)
        {
            int near = 0;
            for (int k = 0; k < pieces.Count; k++) if ((pieces[k] - pieces[i]).magnitude <= LaidWithin) near++;
            if (near >= Pieces) return true;
        }
        return false;
    }

    public static float Rubbed(float heat, bool pieceInEachHand, float handsSpeed, float rain, float seconds)
    {
        bool warms = pieceInEachHand && handsSpeed >= RubsAt && rain < Torches.Drizzle;
        return Mathf.Clamp01(heat + (warms ? seconds / RubsFor : -seconds / CoolsIn));
    }

    public static bool Catches(float heat, bool laid) => laid && heat >= 1f;

    public static float Fed(float fuel) => Mathf.Min(fuel + PieceBurns, MostPieces * PieceBurns);

    public static float Burnt(float fuel, float rain, float seconds)
    {
        float left = Mathf.Max(0f, fuel - seconds);
        return left <= 0f ? 0f : left * Torches.Rained(1f, rain, seconds);
    }

    public static float Flame(float fuel) => Mathf.Clamp01(fuel / PieceBurns);

    public static float GlowSeen(float flame, bool dark) => dark ? VillageSeen * Wide / VillageWide * Mathf.Sqrt(Mathf.Clamp01(flame)) : 0f;

    public static float GlowSeenInFog(float flame, float fogSees) => Mathf.Min(GlowSeen(flame, true), fogSees * FogGlowReach);

    public static float SmokeSeen(float flame, bool weedOn, bool dark, Air air)
    {
        if (dark || flame <= 0f) return 0f;
        float wide = SmokeWide * (weedOn ? WeedTimes : 1f) * Mathf.Sqrt(Mathf.Clamp01(flame));
        float most = wide / (SmokePixels * Pixel), least = 0f;
        for (int i = 0; i < 24; i++)
        {
            float d = 0.5f * (least + most);
            if (SmokeThick * air.Seen(d) >= Noticed) least = d;
            else most = d;
        }
        return least;
    }
}
