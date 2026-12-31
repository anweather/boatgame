using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The stairs of a city hung in a face (#1794): a ledge is far higher over the next than it lies behind it, so a stair between two of them is cut slantwise along the rock, as long as its climb asks for, from the edge of the one to the edge of the other. Of all pairs of places that would do the shortest is taken that crosses no other street, no square and no hall.
public static class LedgeStairs
{
    public const float Least = 5f, Most = 46f, Steepest = 0.68f, RisesCost = 0.5f, Near = 5f;

    readonly struct Pair
    {
        public readonly float cost;
        public readonly Vector3 a, b;
        public readonly FreshWay from, to;

        public Pair(Vector3 a, Vector3 b, FreshWay from, FreshWay to, float half)
        {
            (this.a, this.b, this.from, this.to) = (a, b, from, to);
            var way = (Flat(b) - Flat(a)).normalized;
            float clear = Far(a, b) - Aslant.Over(from, Flat(a), way, half) - Aslant.Over(to, Flat(b), way, half);
            cost = Far(a, b) + Mathf.Abs(a.y - b.y) * RisesCost + Mathf.Max(0f, Mathf.Abs(a.y - b.y) - Mathf.Max(0f, clear) * Aslant.Steepest) * Aslant.Costs;
        }
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static float Far(Vector3 a, Vector3 b) => (Flat(a) - Flat(b)).magnitude;

    static bool Climbs(Vector3 a, Vector3 b, float streets) => Far(a, b) is var far && far >= Least && far <= Most && Mathf.Abs(a.y - b.y) <= (far - streets) * Steepest;

    public static FreshWay Between(SideStreets streets, List<FreshWay> from, List<FreshWay> to, System.Func<Vector2, bool> may = null, bool must = true)
    {
        var pairs = new List<Pair>();
        foreach (var w in from)
            foreach (var o in to)
                if (o != w) Joined(pairs, w, o, may, streets.level.Recipe.streets.laneHalf);
        pairs.Sort((p, q) => p.cost != q.cost ? p.cost.CompareTo(q.cost) : p.a.x != q.a.x ? p.a.x.CompareTo(q.a.x) : p.b.x.CompareTo(q.b.x));
        float half = streets.level.Recipe.streets.laneHalf;
        return First(streets, pairs.FindAll(p => !Aslant.Hugs(p.from, Flat(p.a), p.a.y, p.to, Flat(p.b), p.b.y, half))) ?? (must ? First(streets, pairs) : null);
    }

    static FreshWay First(SideStreets streets, List<Pair> pairs)
    {
        foreach (var p in pairs)
            if (streets.Clear(Flat(p.a), Flat(p.b), p.from, p.to)) return streets.Lane(Flat(p.a), p.a.y, Flat(p.b), p.b.y, "a stair cut slantwise from ledge to ledge");
        return null;
    }

    static void Joined(List<Pair> pairs, FreshWay from, FreshWay to, System.Func<Vector2, bool> may, float half)
    {
        float streets = from.half + to.half + SideStreets.PastTheEdge * 2f;
        foreach (var a in from.line.Points)
            foreach (var b in to.line.Points)
                if (Climbs(a, b, streets) && (may == null || may((Flat(a) + Flat(b)) * 0.5f))) pairs.Add(new Pair(a, b, from, to, half));
    }

    public static void Climb(SideStreets streets)
    {
        var level = streets.level;
        var asked = level.Recipe.streets;
        var rows = level.ways.Where(w => w.terrace).ToList();
        var made = new List<Vector2>();
        foreach (var w in rows)
        {
            var over = rows.Where(o => o != w && High(o) > High(w) + level.Recipe.terraces.storey * 0.5f).ToList();
            for (float along = asked.crossEvery * 0.5f; along < w.Length; along += asked.crossEvery)
            {
                var up = Between(streets, new List<FreshWay> { Round(w, along) }, over, mid => !made.Exists(m => (m - mid).magnitude < asked.crossApart), false);
                if (up == null) continue;
                level.ways.Add(up);
                made.Add((up.Flat(0) + up.Flat(up.line.Count - 1)) * 0.5f);
            }
        }
    }

    static float High(FreshWay w) => w.line.Points.Average(p => p.y);

    static FreshWay Round(FreshWay w, float at)
    {
        var part = new FreshWay { half = w.half };
        float gone = 0f;
        for (int k = 1; k < w.line.Count; k++)
        {
            gone += (w.Flat(k) - w.Flat(k - 1)).magnitude;
            if (Mathf.Abs(gone - at) < Near) part.line.Add(w.line[k]);
        }
        return part;
    }
}
