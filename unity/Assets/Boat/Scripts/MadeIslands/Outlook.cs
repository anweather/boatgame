using System;
using System.Collections.Generic;
using UnityEngine;

// What an eye on a height sees over the sea that a boat off the same shore does not (D36, the goal a view gives away): every other island of the world by the curve of the world, the air and how big it stands in the eye, and what gives it away by the hour (Giveaways: its skyline, a hearth's smoke, a landing's lamps). An island is told by its recipe alone, so asking costs no island made. Metres and degrees, bearings from north by east.
public sealed class FarIsle
{
    public int key;
    public string name;
    public Vector2 centre;
    public float reach, top;
    public bool peopled, city;

    public static FarIsle Of(PlacedIsland p, WorldSites sites) => new FarIsle
    {
        key = p.key, name = sites.NameOf(p.key), centre = p.centre, reach = p.recipe.LandReach, top = MadeIslands.OutlinePeak(p.recipe) + p.recipe.biome.canopy * Outlook.CrownShare, city = sites.cityKeys.Contains(p.key), peopled = sites.cityKeys.Contains(p.key),
    };
}

public sealed class Goal
{
    public FarIsle isle;
    public Giveaway by;
    public float away, bearing, tall, wide;

    public string Line() => string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} of {1}, {2:0.0} km off at {3:0} degrees, {4:0.00} by {5:0.0} degrees in the eye", by.said, isle.name, away / 1000f, bearing, tall, wide);
}

public static class Outlook
{
    public const float WorldRadius = 2000000f, BoatEye = 2.5f, OffShore = 250f, CrownShare = 0.7f, LeastTall = 0.12f, LeastWide = 0.25f, FairSee = 45000f;

    public static float Horizon(float eye) => Mathf.Sqrt(2f * WorldRadius * Mathf.Max(eye, 0f));

    public static float Sunk(float eye, float away)
    {
        float past = Mathf.Max(0f, away - Horizon(eye));
        return past * past / (2f * WorldRadius);
    }

    public static float TallInTheEye(float eye, float top, float away) => Mathf.Atan2(top - Sunk(eye, away), Mathf.Max(away, 1f)) * Mathf.Rad2Deg;

    public static Goal Seen(FarIsle isle, Vector2 from, float eye, Giveaway by, float see)
    {
        var off = World.Offset(from, isle.centre);
        float away = Mathf.Max(1f, off.magnitude);
        if (away > Mathf.Min(by.carries, see)) return null;
        var g = new Goal { isle = isle, by = by, away = away, bearing = Mathf.Repeat(Mathf.Atan2(off.x, off.y) * Mathf.Rad2Deg, 360f), tall = TallInTheEye(eye, isle.top * by.ofTheTop + by.over, away), wide = by.wide > 0f ? Mathf.Atan2(by.wide, away) * Mathf.Rad2Deg : 2f * Mathf.Atan2(isle.reach, away) * Mathf.Rad2Deg };
        return g.tall >= by.leastTall && g.wide >= by.leastWide ? g : null;
    }

    public static bool FromTheWater(FarIsle isle, Vector2 shoreOf, float reach, Giveaway by, float see)
    {
        var off = World.Offset(shoreOf, isle.centre);
        float away = off.magnitude;
        if (away <= reach + OffShore) return true;
        return Seen(isle, shoreOf + off / away * (reach + OffShore), BoatEye, by, see) != null;
    }

    public static List<Goal> New(IEnumerable<FarIsle> isles, Vector2 centre, float reach, Vector3 eye, Func<Vector3, float, float, bool> open, float see = FairSee)
    {
        var found = new List<Goal>();
        var from = centre + new Vector2(eye.x, eye.z);
        foreach (var isle in isles)
            foreach (var by in Giveaways.All)
            {
                if (!by.Has(isle) || FromTheWater(isle, centre, reach, by, see)) continue;
                var g = Seen(isle, from, eye.y, by, see);
                if (g != null && (open == null || open(eye, g.bearing, g.tall))) found.Add(g);
            }
        return found;
    }
}

public sealed class Giveaway
{
    public string id, said;
    public TellKind tell;
    public float carries, over, ofTheTop, wide, leastTall, leastWide, from, to, inRain, inFog;
    public Func<FarIsle, bool> Has;

    public bool Shows(float hour) => from <= to ? hour >= from && hour <= to : hour >= from || hour <= to;
}

public static class Giveaways
{
    public static readonly Giveaway Skyline = new()
    {
        id = "skyline", said = "the back", tell = TellKind.Mark, carries = 40000f, ofTheTop = 1f, leastTall = Outlook.LeastTall, leastWide = Outlook.LeastWide, from = 6f, to = 19.5f, inRain = 0.35f, inFog = 0f, Has = i => i.top > 0f,
    };

    public static readonly Giveaway Smoke = new()
    {
        id = "smoke", said = "the smoke", tell = TellKind.Plume, carries = 16000f, ofTheTop = 0.1f, over = 90f, wide = 40f, leastTall = 0.2f, leastWide = 0.1f, from = 5f, to = 20.5f, inRain = 0f, inFog = 0f, Has = i => i.peopled,
    };

    public static readonly Giveaway Lamps = new()
    {
        id = "lamps", said = "the lamps", tell = TellKind.Glow, carries = 14000f, ofTheTop = 0f, over = 9f, wide = 60f, leastTall = 0f, leastWide = 0.1f, from = 18.8f, to = 5.5f, inRain = 0.5f, inFog = 0.1f, Has = i => i.peopled,
    };

    public static readonly Giveaway[] All = { Skyline, Smoke, Lamps };
}
