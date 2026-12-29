using System;
using System.Collections.Generic;
using UnityEngine;

// A great city's squares as sites for SquareLaying (#1790), read from its plan and from what is built: the market and each place where its streets meet, each with a use out of what lies by it (the quay, the great house, a gate, how many great streets meet there), a trade its nearest neighbour does not have, its ways in where its streets cross its round, the buildings and doors by it, and the ground that is level with its middle. No city's name is in it.
public static class CitySquareSites
{
    public const float QuayWithin = 60f, GreatWithin = 60f, GateWithin = 34f, Across = 1.6f, LevelBy = 0.3f, Near = 24f, StoneRound = 0.8f, GreatHalf = 2.6f, OnLand = 0.3f;
    public const int CrossingArms = 3;

    public static List<SquareSite> Of(CityPlan plan, Func<Vector2, float> ground, IReadOnlyList<(Vector2 mid, Vector2 front, float wide, float deep)> buildings, IEnumerable<(Vector2 door, Vector2 front)> doors, SquareKit kit)
    {
        var sites = new List<SquareSite>();
        var opening = new List<(Vector2 door, Vector2 front)>(doors);
        foreach (var a in plan.areas)
        {
            bool market = a.kind == "market";
            if (market ? plan.above != null : !CityPlaces.IsPlace(a)) continue;
            float radius = market && a.radius <= 0f ? plan.marketRadius : a.radius;
            if (radius < 4f || (a.form?.poolLong > 0f ? a.top : ground(a.at)) < OnLand) continue;
            var s = new SquareSite { name = a.name ?? "the market", at = a.at, radius = radius, form = a.form, rows = kit.rows, without = kit.without, seed = Seed(a.at), level = Level(a, ground), uphill = Uphill(a.at, radius, ground) };
            if ((market || CitySquares.IsSquare(a)) && a.form == null) s.stones.Add((a.at, StoneRound));
            foreach (var t in plan.oldTrees)
                if ((new Vector2(t.x, t.y) - a.at).magnitude < radius + t.z) s.stones.Add((new Vector2(t.x, t.y), t.z));
            Mouths(plan, s);
            foreach (var b in buildings)
            {
                var o = new SquareOblong(b.mid, b.front, b.wide, b.deep);
                if (o.Off(a.at) < radius + Near) s.stands.Add(o);
            }
            foreach (var d in opening)
                if ((d.door - a.at).magnitude < radius + 4f && Vector2.Dot(a.at - d.door, d.front) > 0f) s.doors.Add(d);
            s.use = market ? SquareUse.Market : UseOf(plan, a, s);
            sites.Add(s);
        }
        Trades(sites, plan.market);
        return sites;
    }

    static int Seed(Vector2 at) => Mathf.FloorToInt(Seeded.Unit(1790, Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f)) * 100000f);

    static Func<Vector2, bool> Level(CityArea a, Func<Vector2, float> ground)
    {
        if (a.form != null) return p => !a.form.OnAnEdge(p) && !a.form.InTheWater(p, a.form.poolLong > 0f ? 0.2f : 0f) && Mathf.Abs(ground(p) - a.form.YAt(p)) < LevelBy;
        float high = ground(a.at);
        var shelf = a.shelf;
        return p => (shelf == null || shelf.Off(p) <= 0.4f) && Mathf.Abs(ground(p) - high) < LevelBy;
    }

    static Vector2 Uphill(Vector2 at, float radius, Func<Vector2, float> ground)
    {
        var best = Vector2.up;
        float most = float.MinValue;
        for (int k = 0; k < 24; k++)
        {
            float a = k * Mathf.PI / 12f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float high = ground(at + way * (radius + 12f)) + ground(at + way * (radius + 24f)) * 0.5f;
            if (high <= most) continue;
            most = high;
            best = way;
        }
        return best;
    }

    static void Mouths(CityPlan plan, SquareSite s)
    {
        foreach (var street in plan.streets)
        {
            if (!street.way.Near(s.at) && street.way.Nearest(s.at, out _) > s.radius + 6f) continue;
            var line = street.way.points.ConvertAll(p => new Vector2(p.x, p.z));
            if (line.Count < 2 || Crossed(s, street, line)) continue;
            EndsOn(s, street, line[0], line[1]);
            EndsOn(s, street, line[line.Count - 1], line[line.Count - 2]);
        }
    }

    static bool Crossed(SquareSite s, CityStreet street, List<Vector2> line)
    {
        bool crossed = false;
        for (int k = 1; k < line.Count; k++)
        {
            Vector2 a = line[k - 1], b = line[k];
            bool inA = s.Off(a) < 0f, inB = s.Off(b) < 0f;
            if (inA == inB) continue;
            float lo = 0f, hi = 1f;
            for (int n = 0; n < 16; n++)
            {
                float mid = (lo + hi) * 0.5f;
                bool before = s.Off(Vector2.Lerp(a, b, mid)) < 0f == inA;
                (lo, hi) = before ? (mid, hi) : (lo, mid);
            }
            Mouth(s, street, Vector2.Lerp(a, b, lo), (inB ? b - a : a - b).normalized);
            crossed = true;
        }
        return crossed;
    }

    static void EndsOn(SquareSite s, CityStreet street, Vector2 end, Vector2 next)
    {
        if (Mathf.Abs(s.Off(end)) < Across && (end - next).sqrMagnitude > 1e-6f) Mouth(s, street, s.Rim(Mathf.Atan2(end.y - s.at.y, end.x - s.at.x), 0f), (end - next).normalized);
    }

    static void Mouth(SquareSite s, CityStreet street, Vector2 at, Vector2 inward)
    {
        if (Vector2.Dot(inward, s.at - at) < 0f) inward = (s.at - at).normalized;
        float half = street.way.halfWidth;
        for (int k = 0; k < s.mouths.Count; k++)
        {
            var m = s.mouths[k];
            if ((m.at - at).magnitude > Mathf.Max(m.half, half) + 0.6f) continue;
            if (half > m.half) s.mouths[k] = new SquareMouth(at, inward, half, half >= GreatHalf);
            return;
        }
        s.mouths.Add(new SquareMouth(at, inward, half, half >= GreatHalf));
    }

    static string UseOf(CityPlan plan, CityArea a, SquareSite s)
    {
        if ((a.at - plan.quay).magnitude <= QuayWithin && NoneNearer(plan, a, plan.quay)) return SquareUse.Quay;
        if (plan.great != null && CityPlaces.RectOff(plan.great.at, plan.great.front, plan.great.width, plan.great.depth, a.at) <= GreatWithin + a.radius && NoneNearer(plan, a, plan.great.at)) return SquareUse.Forecourt;
        if (a.use == CityPlaces.Gate || plan.wall != null && plan.wall.gates.Exists(g => (g.at - a.at).magnitude < a.radius + GateWithin)) return SquareUse.Gate;
        int great = 0;
        foreach (var m in s.mouths)
            if (m.great) great++;
        return great >= CrossingArms && a.radius >= 11f ? SquareUse.Crossing : SquareUse.Quiet;
    }

    static bool NoneNearer(CityPlan plan, CityArea a, Vector2 to) => !plan.areas.Exists(o => o != a && CityPlaces.IsPlace(o) && (o.at - to).sqrMagnitude < (a.at - to).sqrMagnitude);

    static void Trades(List<SquareSite> sites, Vector2 market)
    {
        var order = new List<SquareSite>(sites);
        order.Sort((a, b) => (a.at - market).sqrMagnitude.CompareTo((b.at - market).sqrMagnitude));
        for (int k = 0; k < order.Count; k++)
        {
            var from = order[k].use == SquareUse.Quay ? "fish" : SquareLaying.Trades[(k * 3 + 1) % SquareLaying.Trades.Length];
            order[k].trade = from;
        }
    }
}
