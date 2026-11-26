using System.Collections.Generic;
using UnityEngine;

// Where the ship can lie off an island (D34). The ship draws 2.9 m and turns in about 115 m (ADR 0021), so she anchors where the water is 4.5 m deep with that much room round her to swing, come in from the open sea along a landing's bearing with that depth all the way, and her crew rows the rest; where 4.5 m of water comes within 40 m of a landing she can lie close in (a deep landing), and where that is a great city's dredged harbour she lies alongside its quay. An island with no anchorage within a long row is for small boats only.
public sealed class Anchorage
{
    public Vector2 at, landing;
    public float depth, row;
    public bool close, quay;
}

public sealed class FloatingQuay
{
    public Vector2 at, to;
}

public static class ShipAccess
{
    public const float Draft = 2.9f, UnderKeel = 1.6f, Swing = 58f, LongestRow = 800f, QuayWithin = 40f, Step = 4f;

    public static float Deep => Draft + UnderKeel;

    static bool Room(IslandShape shape, Vector2 at)
    {
        if (shape.Height(at) > -Deep) return false;
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            if (shape.Height(at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Swing) > -Deep) return false;
        }
        return true;
    }

    public static List<Anchorage> All(IslandShape shape)
    {
        var found = new List<Anchorage>();
        float from = shape.recipe.Reach + Swing;
        foreach (var l in IslandCheck.Landings(shape))
        {
            var way = IslandShape.Compass(l.bearing);
            Vector2? last = null;
            for (float t = from; t > 0f; t -= Step)
            {
                var p = way * t;
                if (shape.Height(p) > -Deep) break;
                if (Room(shape, p)) last = p;
            }
            if (!last.HasValue) continue;
            float row = (last.Value - l.shore).magnitude;
            found.Add(new Anchorage { at = last.Value, landing = l.shore, depth = -shape.Height(last.Value), row = row, close = Quay(shape, l.shore, way) || Floats(shape, l.shore), quay = (Quay(shape, l.shore, way) && Dredged(shape, l.shore)) || Floats(shape, l.shore) });
        }
        found.Sort((a, b) => a.row.CompareTo(b.row));
        return found;
    }

    static bool Quay(IslandShape shape, Vector2 shore, Vector2 seaward)
    {
        for (float t = 0f; t <= QuayWithin; t += 2f)
            if (shape.Height(shore + seaward * t) <= -Deep) return true;
        return false;
    }

    static bool Floats(IslandShape shape, Vector2 shore)
    {
        foreach (var f in shape.floats)
            if ((f.at - shore).magnitude < QuayWithin && shape.Height(f.to) <= -Deep) return true;
        return false;
    }

    static bool Dredged(IslandShape shape, Vector2 shore)
    {
        foreach (var w in shape.works)
            if (w.kind == EarthworkKind.Harbour && (w.at - shore).magnitude < w.radius) return true;
        return false;
    }

    public static Anchorage Best(IslandShape shape)
    {
        var all = All(shape);
        foreach (var a in all)
            if (a.quay) return a;
        foreach (var a in all)
            if (a.close) return a;
        return all.Count > 0 ? all[0] : null;
    }

    public static bool ForSmallBoatsOnly(IslandShape shape)
    {
        var best = Best(shape);
        return best == null || (!best.close && best.row > LongestRow);
    }
}
