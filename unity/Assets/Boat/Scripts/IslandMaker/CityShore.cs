using System.Collections.Generic;
using UnityEngine;

// How high the sea reaches on a great city's shore (C41), and the city's ground measured against it: the game has no tide, so the sea's still level is its level; on it the highest sea the surf takes (Surf.HighestSea) runs up a shore by Surf.RunUpPerHeight of its height to Surf.HighestRunUp, the swell coming from any side, cut down only where the shore lies inside a reef (ShoreField's lagoon share, fading back to the open sea's within GapFade of the channel the city dredged through it). No street, square or door is laid under that height and Margin: the line. A city that floats (the hulks) rides the sea and has none. Where the plan's streets lie under the line is Wet, sampled as play paves them (every Step, at the middle and both edges). Raise lifts every such stretch to the quay's height (CityPlans.Freeboard over the sea), ramped at its street's grade: an embankment of earth (Earthwork.Embankment), walled as a quay where water a boat floats in lies alongside (its berths every BerthEvery), banked elsewhere; on ground that must not be cut or filled (the giant's back) and over the stilt city's mud, a boardwalk on posts at that height instead; the market's ground the same, and every door at the line or over it.
public static class CityShore
{
    public const float Tide = 0f, HighestSea = 4f, RunUpPerHeight = 0.4f, HighestRunUp = 1.2f, LagoonShare = 0.2f, GapFade = 25f;
    public const float Margin = 0.3f, Step = 2f, ShoreFrom = 2.5f, ShoreWithin = 30f, ShoreEvery = 6f, Alongside = 3f, BerthEvery = 12f, FillPad = 0.5f, Within = 0.02f;
    public const string MarketDeck = "market deck";

    public sealed class Stretch
    {
        public CityStreet street;
        public float from, to;
        public readonly List<Vector2> points = new();

        public float Length => to - from;
    }

    public static float RunUp(float incoming) => Mathf.Min(RunUpPerHeight * incoming, HighestRunUp);

    public static float Shelter(IslandShape shape, Vector2 p)
    {
        if (shape.recipe.reef == ReefKind.None) return 1f;
        shape.Height(p, out float inland, out _);
        if (!shape.InsideReef(inland)) return 1f;
        float gap = float.MaxValue;
        foreach (var w in shape.works)
        {
            if (w.kind != EarthworkKind.Channel) continue;
            var ab = w.to - w.at;
            float t = Mathf.Clamp01(Vector2.Dot(p - w.at, ab) / Mathf.Max(ab.sqrMagnitude, 1e-3f));
            gap = Mathf.Min(gap, Mathf.Max(0f, (w.at + ab * t - p).magnitude - w.radius));
        }
        return gap == float.MaxValue ? LagoonShare : LagoonShare + (1f - LagoonShare) * Mathf.Exp(-gap / GapFade);
    }

    public static float ReachAt(IslandShape shape, Vector2 p) => Tide + RunUp(HighestSea * Shelter(shape, p));

    public static bool Floats(CityPlan plan) => plan.theme.afloat;

    public static float Reach(IslandShape shape, CityPlan plan)
    {
        if (Floats(plan)) return float.NegativeInfinity;
        float most = float.NegativeInfinity;
        foreach (var s in ShorePoints(shape, plan)) most = Mathf.Max(most, ReachAt(shape, s));
        return most == float.NegativeInfinity ? ReachAt(shape, plan.quay) : most;
    }

    public static float Line(IslandShape shape, CityPlan plan) => (plan.reach > float.NegativeInfinity ? plan.reach : Reach(shape, plan)) + Margin;

    public static float Top(float line) => Mathf.Max(Tide + CityPlans.Freeboard, line);

    public static bool Boards(CityPlan plan) => plan.theme.uncut || plan.theme.layout == CityLayout.StiltRings;

    public static float GradeFor(CityStreet s) => s.island ? Way.GradeOf(s.way.kind) : CityLayouts.GradeOf(s.rank);

    public static float DeckAt(CityPlan plan, CityStreet s, float along)
    {
        float most = float.NegativeInfinity;
        foreach (var e in plan.waterfront)
            if (e.street == s && e.kind == CityEdgeKind.Boardwalk && along >= e.from - 1e-3f && along <= e.to + 1e-3f) most = Mathf.Max(most, e.HeightAt(along));
        return most;
    }

    public static void Undo(IslandShape shape)
    {
        foreach (var w in shape.works)
            if (w.kind == EarthworkKind.Embankment && w.restore != null)
                for (int k = 0; k < w.before.Count && k < w.restore.points.Count; k++) w.restore.points[k] = w.before[k];
        shape.works.RemoveAll(w => w.kind == EarthworkKind.Embankment);
    }

    public static void Raise(IslandShape shape, CityPlan plan)
    {
        if (Floats(plan)) return;
        plan.reach = Reach(shape, plan);
        float line = plan.reach + Margin, top = Top(line);
        bool boards = Boards(plan);
        foreach (var s in plan.streets.ToArray())
            if (Counts(plan, s)) RaiseStreet(shape, plan, s, line, top, boards);
        if (MarketUnder(shape, plan, line) > 0)
        {
            if (boards) plan.areas.Add(new CityArea { kind = MarketDeck, at = plan.market, radius = plan.marketRadius, top = top });
            else
            {
                var fill = new Earthwork { kind = EarthworkKind.Embankment, half = plan.marketRadius + FillPad };
                fill.path.Add(new Vector3(plan.market.x, top, plan.market.y));
                fill.Seal();
                shape.works.Add(fill);
            }
        }
        foreach (var p in plan.plots)
        {
            if (p.type.floating) continue;
            float floor = p.floor;
            if (!boards)
                foreach (var q in p.Points(CityPlans.Cell, true)) floor = Mathf.Max(floor, shape.Height(q));
            floor = Mathf.Max(floor, line);
            if (floor > p.floor + 1e-4f) plan.raisedDoors++;
            p.floor = floor;
        }
    }

    static void RaiseStreet(IslandShape shape, CityPlan plan, CityStreet s, float line, float top, bool boards)
    {
        var samples = Samples(s);
        int n = samples.Count;
        var ground = new float[n];
        var profile = new float[n];
        bool any = false;
        for (int i = 0; i < n; i++)
        {
            ground[i] = Ground(shape, s, samples[i].at, samples[i].side, out bool lake);
            bool low = ground[i] < line && !(lake && plan.theme.layout == CityLayout.StiltRings);
            profile[i] = low ? top : float.NegativeInfinity;
            any |= low;
        }
        if (!any) return;
        var padded = (float[])profile.Clone();
        for (int i = 0; i < n; i++)
            if (float.IsNegativeInfinity(profile[i]) && (i > 0 && profile[i - 1] == top || i + 1 < n && profile[i + 1] == top)) padded[i] = top;
        profile = padded;
        float grade = GradeFor(s);
        for (int i = 1; i < n; i++) profile[i] = Mathf.Max(profile[i], profile[i - 1] - grade * (samples[i].along - samples[i - 1].along));
        for (int i = n - 2; i >= 0; i--) profile[i] = Mathf.Max(profile[i], profile[i + 1] - grade * (samples[i + 1].along - samples[i].along));
        float half = s.way.halfWidth;
        int start = -1;
        Earthwork first = null;
        for (int i = 0; i <= n; i++)
        {
            bool up = i < n && profile[i] > ground[i];
            if (up && start < 0) start = i;
            if (up || start < 0) continue;
            var made = Edge(shape, plan, s, samples, profile, Mathf.Max(0, start - 1), Mathf.Min(n - 1, i), half, boards);
            first ??= made;
            start = -1;
        }
        var pts = s.way.points;
        var before = new List<Vector3>(pts);
        float along = 0f;
        int j = 0;
        for (int k = 0; k < pts.Count; k++)
        {
            if (k > 0) along += new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
            while (j + 1 < n && Mathf.Abs(samples[j + 1].along - along) <= Mathf.Abs(samples[j].along - along)) j++;
            if (profile[j] > pts[k].y) pts[k] = new Vector3(pts[k].x, profile[j], pts[k].z);
        }
        if (first != null && s.island && !s.way.laid)
        {
            first.restore = s.way;
            first.before = before;
        }
    }

    static Earthwork Edge(IslandShape shape, CityPlan plan, CityStreet s, List<(Vector2 at, Vector2 side, float along)> samples, float[] profile, int from, int to, float half, bool boards)
    {
        int deep = 0, count = 0;
        var e = new CityEdge { street = s, from = samples[from].along, to = samples[to].along, top = float.MinValue, half = half };
        float lastBerth = float.NegativeInfinity;
        for (int i = from; i <= to; i++)
        {
            var (at, side, along) = samples[i];
            float y = float.IsNegativeInfinity(profile[i]) ? Ground(shape, s, at, side, out _) : profile[i];
            e.line.Add(at);
            e.alongs.Add(along);
            e.heights.Add(y);
            e.top = Mathf.Max(e.top, y);
            float hl = shape.Height(at - side * (half + Alongside)), hr = shape.Height(at + side * (half + Alongside));
            var sea = hl < hr ? -side : side;
            float water = Mathf.Min(hl, hr);
            count++;
            if (water < 0f) e.edge.Add(at + sea * half);
            if (water > -CityPlans.BerthDepth) continue;
            deep++;
            if (along - lastBerth < BerthEvery) continue;
            e.berths.Add(at + sea * (half + 1f));
            lastBerth = along;
        }
        e.kind = boards ? CityEdgeKind.Boardwalk : deep > 0 && deep * 2 >= count ? CityEdgeKind.Quay : CityEdgeKind.Embankment;
        if (e.kind == CityEdgeKind.Embankment) e.berths.Clear();
        plan.waterfront.Add(e);
        if (boards) return null;
        var fill = new Earthwork { kind = EarthworkKind.Embankment, half = half + FillPad, face = e.kind == CityEdgeKind.Quay ? Earthwork.WalledFace : Earthwork.BankedFace };
        for (int i = 0; i < e.line.Count; i++) fill.path.Add(new Vector3(e.line[i].x, e.heights[i], e.line[i].y));
        fill.Seal();
        shape.works.Add(fill);
        return fill;
    }

    public static IEnumerable<Vector2> ShorePoints(IslandShape shape, CityPlan plan)
    {
        float r = plan.radius + CityPlans.Margin;
        for (float y = -r; y <= r; y += ShoreEvery)
            for (float x = -r; x <= r; x += ShoreEvery)
            {
                var p = plan.centre + new Vector2(x, y);
                if (x * x + y * y > r * r) continue;
                float h = shape.Height(p, out _, out bool lake);
                if (lake || h >= 0f || h < -ShoreFrom) continue;
                foreach (var s in plan.streets)
                    if (s.kind != CityStreetKind.Bridge && s.way.Near(p) && s.way.Nearest(p, out _) <= ShoreWithin + s.way.halfWidth)
                    {
                        yield return p;
                        break;
                    }
            }
    }

    public static float Ground(IslandShape shape, CityStreet s, Vector2 at, Vector2 side, out bool lake)
    {
        float half = Mathf.Max(0.6f, s.way.halfWidth);
        float c = shape.Height(at, out _, out bool lc), l = shape.Height(at - side * half, out _, out bool ll), r = shape.Height(at + side * half, out _, out bool lr);
        lake = lc || ll || lr;
        return Mathf.Min(c, Mathf.Min(l, r));
    }

    public static List<(Vector2 at, Vector2 side, float along)> Samples(CityStreet s)
    {
        var line = new List<(Vector2, Vector2, float)>();
        var pts = s.way.points;
        if (pts.Count < 2) return line;
        var flat = new List<Vector2> { new Vector2(pts[0].x, pts[0].z) };
        for (int i = 1; i < pts.Count; i++)
        {
            var a = new Vector2(pts[i - 1].x, pts[i - 1].z);
            var b = new Vector2(pts[i].x, pts[i].z);
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Step));
            for (int j = 1; j <= n; j++) flat.Add(Vector2.Lerp(a, b, j / (float)n));
        }
        float along = 0f;
        for (int i = 0; i < flat.Count; i++)
        {
            var dir = (i + 1 < flat.Count ? flat[i + 1] : flat[i]) - (i > 0 ? flat[i - 1] : flat[i]);
            if (dir.sqrMagnitude < 1e-6f) dir = Vector2.up;
            dir.Normalize();
            if (i > 0) along += (flat[i] - flat[i - 1]).magnitude;
            line.Add((flat[i], new Vector2(dir.y, -dir.x), along));
        }
        return line;
    }

    public static bool Counts(CityPlan plan, CityStreet s) => !Floats(plan) && s.kind != CityStreetKind.Bridge && s.way.points.Count >= 2;

    public static List<Stretch> Wet(IslandShape shape, CityPlan plan, float line)
    {
        var wet = new List<Stretch>();
        foreach (var s in plan.streets)
        {
            if (!Counts(plan, s)) continue;
            var samples = Samples(s);
            var low = new bool[samples.Count];
            for (int i = 0; i < samples.Count; i++)
            {
                float g = Mathf.Max(Ground(shape, s, samples[i].at, samples[i].side, out bool lake), DeckAt(plan, s, samples[i].along));
                low[i] = g < line - Within && !(lake && plan.theme.layout == CityLayout.StiltRings);
            }
            Stretch open = null;
            for (int i = 0; i + 1 < samples.Count; i++)
            {
                bool w = low[i] || low[i + 1];
                if (w)
                {
                    if (open == null)
                    {
                        open = new Stretch { street = s, from = samples[i].along };
                        open.points.Add(samples[i].at);
                    }
                    open.to = samples[i + 1].along;
                    open.points.Add(samples[i + 1].at);
                }
                else if (open != null)
                {
                    wet.Add(open);
                    open = null;
                }
            }
            if (open != null) wet.Add(open);
        }
        return wet;
    }

    public static float Metres(List<Stretch> wet)
    {
        float sum = 0f;
        foreach (var w in wet) sum += w.Length;
        return sum;
    }

    public static float StreetMetres(CityPlan plan)
    {
        float sum = 0f;
        foreach (var s in plan.streets)
            if (s.kind != CityStreetKind.Bridge) sum += s.Length;
        return sum;
    }

    public static int MarketUnder(IslandShape shape, CityPlan plan, float line)
    {
        if (Floats(plan) || plan.areas.Exists(a => a.kind == MarketDeck && a.top >= line)) return 0;
        int under = 0;
        float r = plan.marketRadius;
        for (float y = -r; y <= r; y += Step)
            for (float x = -r; x <= r; x += Step)
                if (x * x + y * y <= r * r && shape.Height(plan.market + new Vector2(x, y)) < line) under++;
        return under;
    }

    public static List<CityPlot> DoorsUnder(CityPlan plan, float line)
    {
        var under = new List<CityPlot>();
        if (Floats(plan)) return under;
        foreach (var p in plan.plots)
            if (!p.type.floating && p.floor < line - Within) under.Add(p);
        return under;
    }
}
