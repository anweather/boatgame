using System.Collections.Generic;
using UnityEngine;

// What a fisher can read of the fish (G03, D2's warning signs): birds working over a shoal fed up to the surface, seen far by day; the water boiling where hunters drive it at dawn and dusk, seen nearer; the water's shade, pale over sand, green over the bank, blue past the edge, and the drop-off where one turns to the next, seen close by day; and the hour, when each kind feeds. Nothing here is a shoal's place itself: only what shows. Plain C#, built in the core.
public enum SignKind { BirdsWorking, Boiling }

public readonly struct FishSign
{
    public readonly SignKind kind;
    public readonly Vector2 at;
    public readonly float distance;

    public FishSign(SignKind kind, Vector2 at, float distance)
    {
        this.kind = kind;
        this.at = at;
        this.distance = distance;
    }
}

public static class FishSigns
{
    public const float BirdsSeen = 1200f, BoilSeen = 250f, ColourSeen = 150f;
    public const float LightFrom = 6f, LightTo = 19f, DuskFrom = 4.5f, DuskTo = 20.5f;
    public const float BirdsDive = 2f;

    public static bool Light(float hour) => hour >= LightFrom && hour < LightTo;

    public static bool Glimmer(float hour) => hour >= DuskFrom && hour < DuskTo;

    public static bool Boils(LineShoal s, float hour, int day) =>
        (s.kind.Family == FishFamily.Hunter || s.kind.Family == FishFamily.Roamer) && s.Feeding(hour, day);

    public static bool BirdsOver(LineShoal s, float hour, int day) =>
        Light(hour) && (Boils(s, hour, day) || s.kind.Family == FishFamily.Forage && s.Feeding(hour, day) && s.SwimsAt(hour, day) <= BirdsDive);

    public static void Read(FishingGrounds grounds, Vector2 xz, float hour, int day, List<LineShoal> scratch, List<FishSign> into)
    {
        into.Clear();
        grounds.Near(xz, BirdsSeen, scratch);
        foreach (var s in scratch)
        {
            float d = (s.at - xz).magnitude;
            if (d <= BirdsSeen && BirdsOver(s, hour, day)) into.Add(new FishSign(SignKind.BirdsWorking, s.at, d));
            if (d <= BoilSeen && Glimmer(hour) && Boils(s, hour, day)) into.Add(new FishSign(SignKind.Boiling, s.at, d));
        }
        into.Sort((a, b) => a.distance.CompareTo(b.distance));
    }

    public static bool SeesColour(float hour) => Light(hour);

    public static bool NearestEdge(FishingGrounds grounds, Vector2 xz, float hour, System.Func<Vector2, bool> skip, out Vector2 edge)
    {
        edge = xz;
        if (!SeesColour(hour)) return false;
        for (float r = 0f; r <= ColourSeen; r += 15f)
        {
            int around = r == 0f ? 1 : 16;
            for (int k = 0; k < around; k++)
            {
                float a = k * Mathf.PI * 2f / around;
                var p = xz + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
                if (skip != null && skip(p)) continue;
                if (!grounds.DropOff(p)) continue;
                edge = p;
                return true;
            }
        }
        return false;
    }
}
