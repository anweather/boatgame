using System.Collections.Generic;
using UnityEngine;

// The walk up home's hill as whoever plants it needs it (#202), found from the island's own path and never written down as places: where the path bends and how far along, the seat at the top (a stone worn smooth, looking down on the village), the way on from the top to the old wood by the stream, and the lines nothing may grow into: from the top down to the village, the dock, the reef's gap, the cay one was wrecked on and the next island, and at each bend the one new thing it shows. All in metres from the island's middle.
public sealed class HomeWalk
{
    public const float TurnOver = 7f, TurnLeast = 55f, BendsApart = 12f, SeatOff = 6.6f, SeatClear = 3f, SeatEye = 1.2f, Eye = 1.6f, WoodShort = 7f, WayStep = 6f, WaySteepest = 0.42f, WayWander = 1.4f;

    public struct Bend
    {
        public Vector2 at, going;
        public float along, turned;
    }

    public struct Sight
    {
        public string name;
        public Vector3 from, to;
        public float halfFrom, halfTo;

        public bool Hides(Vector2 at, float crown, float top)
        {
            var a = new Vector2(from.x, from.z);
            var way = new Vector2(to.x, to.z) - a;
            float length = way.magnitude;
            way /= length;
            var off = at - a;
            float along = Vector2.Dot(off, way);
            if (along < 0.5f || along > length - crown) return false;
            float share = along / length;
            return Mathf.Abs(off.x * way.y - off.y * way.x) < Mathf.Lerp(halfFrom, halfTo, share) + crown && top > Mathf.Lerp(from.y, to.y, share) - 0.3f;
        }
    }

    public readonly List<Bend> bends = new();
    public readonly List<Sight> sights = new();
    public readonly List<Vector2> path = new(), onward = new();
    public readonly Vector2 village, dock, top, seat, toVillage;
    public readonly float length, topHigh;
    public Vector2? stream { get; private set; }

    public HomeWalk(IslandPlan plan, System.Func<Vector2, float> height)
    {
        village = plan.village - plan.centre;
        dock = plan.DockHead - plan.centre;
        top = plan.path.Top - plan.centre;
        topHigh = plan.path.top.y;
        toVillage = (village - top).normalized;
        foreach (var p in plan.path.points) path.Add(new Vector2(p.x, p.z) - plan.centre);
        for (int k = 1; k < path.Count; k++) length += (path[k] - path[k - 1]).magnitude;
        Bends();
        seat = Seat(plan);
        Onward(plan, height);
        var eye = new Vector3(top.x, height(top) + Eye, top.y);
        Look("the village", eye, village, height(village) + 3.5f, 4f, 20f);
        Look("the dock", eye, dock, 1f, 3f, 9f);
        var g = plan.Grown;
        if (g == null) return;
        Look("the reef's gap", eye, g.gap - plan.centre, 0f, 3f, 16f);
        Look("the cay", eye, g.wreckCentre - plan.centre, 2f, 3f, 30f);
        var next = IslandPlan.ForestCentreFrom(g.old) - plan.centre;
        Look("the next island", eye, top + (next - top).normalized * 900f, 20f, 3f, 40f);
    }

    Vector2 Seat(IslandPlan plan)
    {
        var aside = new Vector2(toVillage.y, -toVillage.x);
        var best = top + toVillage * SeatOff;
        float most = float.MinValue;
        for (int k = -9; k <= 9; k++)
        {
            float a = k * 10f * Mathf.Deg2Rad;
            var p = top + (toVillage * Mathf.Cos(a) + aside * Mathf.Sin(a)) * SeatOff;
            float clear = plan.path.From(plan.centre + p);
            foreach (var stone in new[] { plan.path.StormShrine, plan.path.CalmStone }) clear = Mathf.Min(clear, (stone - plan.centre - p).magnitude - 0.5f);
            float worth = Mathf.Min(clear, SeatClear) * 2f + Mathf.Cos(a);
            if (worth <= most) continue;
            most = worth;
            best = p;
        }
        return best;
    }

    public void Look(string name, Vector3 from, Vector2 to, float high, float halfFrom, float halfTo) => sights.Add(new Sight { name = name, from = from, to = new Vector3(to.x, high, to.y), halfFrom = halfFrom, halfTo = halfTo });

    public bool Hides(Vector2 at, float crown, float topOf)
    {
        foreach (var s in sights)
            if (s.Hides(at, crown, topOf)) return true;
        return false;
    }

    public Vector2 At(float metres, out Vector2 going)
    {
        going = (path[1] - path[0]).normalized;
        for (int k = 1; k < path.Count; k++)
        {
            var ab = path[k] - path[k - 1];
            float l = ab.magnitude;
            if (l > 1e-4f) going = ab / l;
            if (metres <= l) return path[k - 1] + going * metres;
            metres -= l;
        }
        return path[path.Count - 1];
    }

    void Bends()
    {
        var found = new List<Bend>();
        for (float d = TurnOver; d < length - TurnOver; d += 1f)
        {
            var at = At(d, out _);
            Vector2 before = at - At(d - TurnOver, out _), after = At(d + TurnOver, out _) - at;
            found.Add(new Bend { at = at, going = after.normalized, along = d, turned = Vector2.Angle(before, after) });
        }
        found.Sort((a, b) => b.turned != a.turned ? b.turned.CompareTo(a.turned) : a.along.CompareTo(b.along));
        foreach (var b in found)
        {
            if (b.turned < TurnLeast) break;
            if (bends.TrueForAll(o => Mathf.Abs(o.along - b.along) >= BendsApart)) bends.Add(b);
        }
        bends.Sort((a, b) => a.along.CompareTo(b.along));
    }

    void Onward(IslandPlan plan, System.Func<Vector2, float> height)
    {
        var g = plan.Grown;
        if (g == null || g.streams.Count == 0) return;
        Vector2 to = default;
        float nearest = float.MaxValue;
        foreach (var s in g.streams)
            foreach (var p in s.at)
            {
                var local = p - plan.centre;
                float d = (local - top).magnitude;
                if (d >= nearest) continue;
                nearest = d;
                to = local;
            }
        to += (top - to).normalized * WoodShort;
        stream = to;
        var from = top + (to - top).normalized * HillPath.Pad;
        var along = to - from;
        float whole = along.magnitude;
        var way = along / whole;
        var side = new Vector2(-way.y, way.x);
        List<Vector2> best = null;
        float gentlest = float.MaxValue;
        for (int bow = -12; bow <= 12; bow++)
        {
            var line = new List<Vector2>();
            float steepest = 0f;
            int steps = Mathf.CeilToInt(whole / WayStep);
            for (int k = 0; k <= steps; k++)
            {
                float t = k / (float)steps;
                var p = from + along * t + side * (Mathf.Sin(t * Mathf.PI) * bow * 0.05f * whole);
                if (k > 0 && k < steps) p += side * ((PlantFields.At(plan.seed, 61, p, 19f) - 0.5f) * 2f * WayWander);
                line.Add(p);
                if (k == 0) continue;
                steepest = Mathf.Max(steepest, Mathf.Abs(height(p) - height(line[k - 1])) / (p - line[k - 1]).magnitude);
                if (height(p) < 1.5f) steepest += 10f;
            }
            float cost = Mathf.Max(steepest, WaySteepest * 0.6f) + 0.012f * Mathf.Abs(bow);
            if (cost >= gentlest) continue;
            gentlest = cost;
            best = line;
        }
        if (best != null && gentlest < 1f) onward.AddRange(best);
    }
}
