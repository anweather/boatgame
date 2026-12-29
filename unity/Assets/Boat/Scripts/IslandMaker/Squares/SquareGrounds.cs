using System.Collections.Generic;
using UnityEngine;

// What lies behind and beside a square's houses (#1790), so that no patch is left bare: a yard behind each house where the ground is level and nobody else's, and a garden wall along the edge where no house stands, low where the country is to be seen over it, high before a neighbour's back, with a gap left now and then to walk through.
public static class SquareGrounds
{
    public const float YardDeep = 4.4f, YardShallow = 2.8f, WallLong = 2.6f, WallThick = 0.42f, WallIn = 0.5f, WallOut = 0.35f, NeighbourWithin = 9f, OverTheNext = -0.7f;
    public const int GapEvery = 6;
    public const string High = "high";

    static readonly string[] Uses = { "beds", "wood", "washing", "shed" };

    public static void Lay(SquareLaid l)
    {
        if (!l.site.rows) return;
        Yards(l);
        Walls(l);
    }

    static void Yards(SquareLaid l)
    {
        int n = l.site.seed;
        foreach (var house in l.things.FindAll(t => t.kind == SquareKind.Row))
            foreach (float deep in new[] { YardDeep, YardShallow })
            {
                var on = new SquareOblong(house.on.mid - house.on.front * ((house.on.deep + deep) * 0.5f + 0.05f), house.on.front, house.on.wide, deep);
                if (!Free(l, on)) continue;
                l.things.Add(new SquareThing(SquareKind.BackYard, on, l.site.seed * 61 + n * 7, Uses[n++ % Uses.Length]));
                break;
            }
    }

    static bool Free(SquareLaid l, in SquareOblong on)
    {
        for (int k = 0; k < 25; k++)
            if (!l.site.level(on.At(k % 5 * 0.5f - 1f, k / 5 * 0.5f - 1f))) return false;
        foreach (var m in l.site.mouths)
            if (SquareRows.InTheWay(l.site, m, on)) return false;
        foreach (var s in l.site.stands)
            if (on.Meets(s, 0.3f)) return false;
        foreach (var t in l.things)
            if (on.Meets(t.on, t.kind == SquareKind.Row || t.kind == SquareKind.BackYard ? OverTheNext : 0.2f)) return false;
        return true;
    }

    static void Walls(SquareLaid l)
    {
        foreach (var (from, to) in SquareRows.Between(l.site, l.site.radius))
        {
            if (l.site.form != null)
            {
                Straight(l, from, to);
                continue;
            }
            var within = Along(l, l.site.radius - WallIn, from, to);
            var without = Along(l, l.site.radius + WallOut, from, to);
            l.things.AddRange(without.Count > within.Count ? without : within);
        }
    }

    static void Straight(SquareLaid l, float from, float to)
    {
        var turns = new List<float>(l.site.Turns(from, to));
        for (int e = 1; e < turns.Count; e++)
        {
            Vector2 a = l.site.Rim(turns[e - 1], WallIn), b = l.site.Rim(turns[e], WallIn), along = (b - a).normalized, inward = new(-along.y, along.x);
            if (Vector2.Dot(l.site.at - a, inward) < 0f) inward = -inward;
            float far = (b - a).magnitude;
            int many = Mathf.FloorToInt(far / WallLong);
            for (int k = 0; k < many; k++)
            {
                if (k % GapEvery == GapEvery - 1) continue;
                var on = new SquareOblong(Vector2.Lerp(a, b, (k + 0.5f) / many), inward, far / many * 1.02f, WallThick);
                if (Stands(l, on)) l.things.Add(new SquareThing(SquareKind.GardenWall, on, l.site.seed * 43 + k * 11 + e * 100, Neighboured(l, on) ? High : null));
            }
        }
    }

    static List<SquareThing> Along(SquareLaid l, float round, float from, float to)
    {
        var laid = new List<SquareThing>();
        int many = Mathf.FloorToInt((to - from) * round / WallLong);
        float each = (to - from) * round / Mathf.Max(1, many) * 1.04f;
        for (int k = 0; k < many; k++)
        {
            if (k % GapEvery == GapEvery - 1) continue;
            float a = Mathf.Lerp(from, to, (k + 0.5f) / many);
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var on = new SquareOblong(l.site.at + way * round, -way, each, WallThick);
            if (Stands(l, on)) laid.Add(new SquareThing(SquareKind.GardenWall, on, l.site.seed * 43 + k * 11 + Mathf.RoundToInt(from * 100f), Neighboured(l, on) ? High : null));
        }
        return laid;
    }

    static bool Stands(SquareLaid l, in SquareOblong on)
    {
        for (int k = 0; k < 6; k++)
        {
            var p = on.At(k % 3 - 1f, k / 3 * 2f - 1f);
            if (!l.site.level(p) || l.Still(p) < 0.12f) return false;
        }
        foreach (var s in l.site.stands)
            if (on.Meets(s, 0.8f)) return false;
        foreach (var t in l.things)
            if (t.kind != SquareKind.GardenWall && on.Meets(t.on, 0.1f)) return false;
        return true;
    }

    static bool Neighboured(SquareLaid l, in SquareOblong on)
    {
        foreach (var s in l.site.stands)
            if (s.Off(on.mid - on.front * 3f) < NeighbourWithin) return true;
        return false;
    }
}
