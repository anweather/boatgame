using System.Collections.Generic;
using UnityEngine;

// Where the sleeping hills stand in a world (brief 407; the user, 2026-12-24: "farther out but be flexible on locations. We may decide that they move in later"): a line a hill in All, its bearing and its distance from home. To move one, change its line and nothing else. The rule then takes the nearest free water to that spot (Choose): clear of every island, farther from a city, out of the Evening Door's quiet water, off the ice and the sand. The one that holds the city stands on the latitude where the noon sun falls through the hole in its roof onto the market (LightNorth): there the bearing gives way and the distance is kept.
public readonly struct HillLine
{
    public readonly string key;
    public readonly HillSize size;
    public readonly int seed;
    public readonly float bearing, away;

    public HillLine(string key, HillSize size, int seed, float bearing, float away)
    {
        this.key = key;
        this.size = size;
        this.seed = seed;
        this.bearing = bearing;
        this.away = away;
    }

    public HillLine At(float bearing, float away) => new(key, size, seed, bearing, away);
}

public readonly struct HillNeighbour
{
    public readonly Vector2 at;
    public readonly float reach, keepsOff;

    public HillNeighbour(Vector2 at, float reach, float keepsOff)
    {
        this.at = at;
        this.reach = reach;
        this.keepsOff = keepsOff;
    }
}

public static class SleepingHillPlace
{
    public const string TheCitys = "the city's hill";
    public const float ClearOfAnIsland = 900f, ClearOfACity = 9000f, FromTheIce = 12000f, FromTheSand = 9000f, LooksTo = 60000f, LooksEvery = 1000f, LightNorth = 31300f;

    public static readonly HillLine[] All =
    {
        new(TheCitys, HillSize.Great, 1, 293f, 84000f),
        new("the western hill", HillSize.Middle, 2, 236f, 58000f),
        new("the southern hill", HillSize.Small, 3, 158f, 47000f),
    };

    public static readonly HillLine NearHome = All[0].At(320f, 42000f);

    public static Vector2 Asked(HillLine line)
    {
        var at = World.HomeCentre + new Vector2(Mathf.Sin(line.bearing * Mathf.Deg2Rad), Mathf.Cos(line.bearing * Mathf.Deg2Rad)) * line.away;
        if (line.size == HillSize.Great)
        {
            float north = LightNorth - HillCape.Hall.y, up = north - World.HomeCentre.y, east = Mathf.Sqrt(Mathf.Max(0f, line.away * line.away - up * up));
            at = new Vector2(World.HomeCentre.x + (Mathf.Repeat(line.bearing, 360f) < 180f ? east : -east), north);
        }
        return World.Wrap(at);
    }

    public static bool Free(Vector2 at, float reach, IReadOnlyList<HillNeighbour> others)
    {
        if (World.North - at.y < FromTheIce || at.y - World.South < FromTheSand || EveningDoorPlace.InQuiet(at, reach)) return false;
        foreach (var o in others) if (World.Distance(at, o.at) - reach - o.reach < o.keepsOff) return false;
        return true;
    }

    public static Vector2? Choose(HillLine line, float reach, IReadOnlyList<HillNeighbour> others)
    {
        var asked = Asked(line);
        bool held = line.size == HillSize.Great;
        for (float off = 0f; off <= LooksTo; off += LooksEvery)
        {
            Vector2? best = null;
            float nearest = float.MaxValue;
            int round = off <= 0f ? 1 : held ? 2 : Mathf.CeilToInt(2f * Mathf.PI * off / (2f * LooksEvery));
            for (int k = 0; k < round; k++)
            {
                float a = k * 2f * Mathf.PI / round;
                var at = World.Wrap(asked + new Vector2(Mathf.Cos(a), held ? 0f : Mathf.Sin(a)) * off);
                if (!Free(at, reach, others)) continue;
                float differs = Mathf.Abs(World.Distance(at, World.HomeCentre) - line.away);
                if (differs < nearest) (nearest, best) = (differs, at);
            }
            if (best != null) return best;
        }
        return null;
    }
}
