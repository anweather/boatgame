// The two ways of laying a great city on one worn island measured alike (#1792): `ashorelaid.dll fresh-measure <seed> [fresh|freshtoday]` lays it and says how far each house stands from its street and off its height, what was dug and walled, how steep the streets are, which ends and corners have no reason, how much of the streets has houses on both sides, the walks to water, the market, a green and the landing, and what it cost to lay.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class FreshMeasured
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    const float Pace = 1.3f, Every = 4f;

    public static void Line(int seed, float x, float z, float degrees, float far)
    {
        var (shape, _, fresh) = FreshScene.Laid(seed, "fresh");
        var way = IslandShape.Compass(degrees);
        for (float d = 0f; d <= far; d += 0.5f)
        {
            var p = new Vector2(x, z) + way * d;
            int c = fresh.level.ground.CellOf(p);
            Console.WriteLine(string.Format(Inv, "{0:0.0} m {1:0.0},{2:0.0} worn {3:0.00} levelled {4:0.00} height {5:0.00} owner {6} wall {7:0.0}", d, p.x, p.y, fresh.level.before[p], fresh.level.ground[p], shape.Height(p), fresh.level.owner[c], shape.beds.runs.Min(r => r.line.Min(q => new Vector2(q.x - p.x, q.z - p.y).magnitude))));
        }
    }

    static double Spent() => System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    public static void Said(int seed, string word)
    {
        FreshScene.Laid(seed, word);
        double began = Spent();
        var (shape, sites, fresh) = FreshScene.Laid(seed, word);
        double took = Spent() - began;
        var plan = sites.city;
        void Row(string what, string value) => Console.WriteLine($"{word}\t{what}\t{value}");
        string F(float v, string form = "0") => v.ToString(form, Inv);
        var land = fresh?.land ?? new FreshLand(FreshIsland.Shape(FreshScene.RecipeOf(null).land, seed), GroundLayers.WeatherFrom(seed), FreshScene.RecipeOf(null));
        var walked = plan.streets.Where(s => s.way.points.Count > 1 && s.kind != CityStreetKind.Bridge && InTown(plan, s)).ToList();
        var homes = plan.plots.Where(CityPlans.Home).ToList();
        Row("quay from the harbour of the land read, m", F((plan.quay - new LandRead(land).harbour.shore).magnitude));
        Row("homes", $"{homes.Count}");
        Row("buildings", $"{plan.plots.Count}");
        var off = homes.Select(p => Off(plan, walked, p)).ToList();
        Row("homes over 1 m from their street's or square's edge", $"{off.Count(o => o.gap > 1f)}");
        Row("homes over 2.5 m from their street's edge", $"{off.Count(o => o.gap > 2.5f)}");
        Row("homes over 1 m above or below their street", $"{off.Count(o => Mathf.Abs(o.high) > 1f)}");
        Row("retaining wall, m", F(shape.beds.runs.Sum(r => r.Length)));
        Row("of the earth, by the first levelling, m3", F(Levelled(shape, land)));
        float cut = 0f, filled = 0f;
        var mid = Vector2.Lerp(plan.quay, plan.market, 0.75f);
        for (float y = -420f; y <= 420f; y += 2f)
            for (float x = -420f; x <= 420f; x += 2f)
            {
                var p = mid + new Vector2(x, y);
                if (!land.worn.Holds(p) || land.worn[p] < 0.2f) continue;
                float by = shape.Height(p) - land.worn[p];
                if (by > 0f) filled += by * 4f;
                else cut -= by * 4f;
            }
        Row("earth cut, m3", F(cut));
        Row("earth filled, m3", F(filled));
        float steep = 0f, stairs = 0f, all = 0f;
        foreach (var s in walked)
            for (int k = 1; k < s.way.points.Count; k++)
            {
                float run = Flat(s.way.points[k] - s.way.points[k - 1]).magnitude, rise = Mathf.Abs(s.way.points[k].y - s.way.points[k - 1].y);
                all += run;
                if (run > 0.05f && rise / run > 0.2f) steep += run;
                if (run > 0.05f && rise / run > 0.45f) stairs += run;
            }
        Row("streets, m", F(all));
        Row("steeper than 1 in 5, m", F(steep));
        Row("of it steeper than a stair of 1 in 2.2, m", F(stairs));
        var (ends, without) = Ends(plan, walked);
        Row("dead ends", $"{ends}");
        Row("dead ends with nothing there", $"{without}");
        var (corners, bare) = Corners(plan, walked);
        Row("corners", $"{corners}");
        Row("corners with nothing there", $"{bare}");
        float built = 0f, both = 0f, one = 0f, seen = 0f;
        var shares = new List<(string name, float metres, float left, float right, bool core)>();
        foreach (var s in walked)
        {
            float metres = 0f, lefts = 0f, rights = 0f;
            foreach (var (at, way) in Along(s, Every))
            {
                if (OnASquare(plan, at)) continue;
                built += Every;
                var side = new Vector2(way.y, -way.x);
                bool left = Fronted(plan, at, side, s.way.halfWidth), right = Fronted(plan, at, -side, s.way.halfWidth);
                (metres, lefts, rights) = (metres + Every, lefts + (left ? Every : 0f), rights + (right ? Every : 0f));
                both += left && right ? Every : 0f;
                one += left || right ? Every : 0f;
                seen += plan.great != null && Sees(shape, at, plan.great.at) ? Every : 0f;
            }
            if (metres > 0f) shares.Add((s.name + (StreetUpkeep.Lane(s) ? " (lane)" : ""), metres, lefts, rights, Between(plan, s)));
        }
        var core = shares.Where(o => o.core && !o.name.EndsWith("(lane)")).ToList();
        if (core.Count > 0) Row("street sides built on between the landing, the market and the great house, lanes and squares left out, %", F(100f * core.Sum(o => o.left + o.right) / core.Sum(o => o.metres * 2f)));
        if (fresh != null)
            foreach (var g in shares.GroupBy(o => o.name).OrderByDescending(g => g.Sum(o => o.metres))) Console.WriteLine($"street\t{g.Key}\t{F(g.Sum(o => o.metres))} m\t{F(100f * Mathf.Max(g.Sum(o => o.left), g.Sum(o => o.right)) / g.Sum(o => o.metres))} % and {F(100f * Mathf.Min(g.Sum(o => o.left), g.Sum(o => o.right)) / g.Sum(o => o.metres))} %\t{(g.Any(o => o.core) ? "core" : "")}");
        Row("street with houses on both sides, squares left out, %", F(100f * both / built));
        Row("street with a house on one side at least, %", F(100f * one / built));
        Row("street from where the great house can be seen, %", F(100f * seen / built));
        var graph = new Walks(plan);
        var doors = homes.Select(p => p.Building + p.front * (p.BuildingDepth * 0.5f)).ToList();
        void Walk(string what, IEnumerable<Vector2> to)
        {
            var far = graph.From(to);
            var w = doors.Select(d => graph.At(far, d)).OrderBy(m => m).ToList();
            Row($"from a door to {what}, m: middle and worst", $"{F(w[w.Count / 2])} and {(w[^1] > 1e6f ? $"{w.Count(m => m > 1e6f)} homes cut off" : F(w[^1]))}");
            Row($"from a door to {what}, minutes: worst", w[^1] > 1e6f ? "-" : F(w[^1] / Pace / 60f, "0.0"));
        }
        Walk("water", plan.furniture.Where(f => f.kind is "well-head").Select(f => f.at).Concat(plan.areas.Where(a => a.kind == CityYard.Square || CityPlaces.IsPlace(a)).Select(a => a.at)));
        Walk("the market", new[] { plan.market });
        Walk("the landing", new[] { plan.quay });
        var greens = plan.areas.Where(a => a.kind == CityOpen.Green).Select(a => a.at).ToList();
        if (greens.Count > 0) Walk("a children's green", greens);
        Row("lamps", $"{plan.furniture.Count(f => f.kind == "lamp post")}");
        Row("seconds to lay, processor time, the land worn included", took.ToString("0.0", Inv));
    }

    static float Levelled(IslandShape shape, FreshLand land)
    {
        float sum = 0f;
        foreach (var w in shape.works.Where(w => w.kind == EarthworkKind.Level))
            for (float y = -500f; y <= 500f; y += 4f)
                for (float x = -500f; x <= 500f; x += 4f)
                {
                    var p = w.at + new Vector2(x, y);
                    if (land.worn.Holds(p) && land.worn[p] > 0.2f) sum += Mathf.Abs(w.Apply(p, land.worn[p]) - land.worn[p]) * 16f;
                }
        return sum;
    }

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static bool InTown(CityPlan plan, CityStreet s) => s.way.points.Any(p => plan.plots.Any(o => (o.at - Flat(p)).magnitude < 30f)) && s.way.points.Average(p => (Flat(p) - plan.market).magnitude) < 420f;

    static (float gap, float high) Off(CityPlan plan, List<CityStreet> streets, CityPlot p)
    {
        var door = p.Building + p.front * (p.BuildingDepth * 0.5f);
        float best = float.MaxValue, high = 0f;
        foreach (var s in streets)
            if (s.way.Nearest(door, out float y) - s.way.halfWidth is var d && d < best) (best, high) = (d, p.floor - y);
        foreach (var (at, radius, top) in plan.areas.Where(a => a.radius > 8f).Select(a => (a.at, a.radius, a.top)).Append((plan.market, plan.marketRadius, p.floor)))
            if ((door - at).magnitude - radius is var d && d < best) (best, high) = (d, top > float.MinValue ? p.floor - top : 0f);
        return (best, high);
    }

    static IEnumerable<(Vector2 at, Vector2 way)> Along(CityStreet s, float every)
    {
        float left = every * 0.5f;
        for (int k = 1; k < s.way.points.Count; k++)
        {
            Vector2 a = Flat(s.way.points[k - 1]), b = Flat(s.way.points[k]);
            float far = (b - a).magnitude, gone = 0f;
            while (far - gone >= left && far > 1e-4f)
            {
                gone += left;
                yield return (Vector2.Lerp(a, b, gone / far), (b - a) / far);
                left = every;
            }
            left -= far - gone;
        }
    }

    static bool OnASquare(CityPlan plan, Vector2 at) => (at - plan.market).magnitude < plan.marketRadius || plan.areas.Any(a => a.radius > 8f && (a.at - at).magnitude < a.radius);

    static bool Between(CityPlan plan, CityStreet s) => plan.great != null && Along(s, Every).DefaultIfEmpty().Average(o => Mathf.Min(FreshLines.Off(o.at, plan.quay, plan.market), FreshLines.Off(o.at, plan.market, plan.great.at))) < 55f;

    static bool Fronted(CityPlan plan, Vector2 at, Vector2 side, float half)
    {
        for (float off = half + 0.5f; off <= half + 6f; off += 1f)
            if (plan.plots.Any(p => (p.at - at).sqrMagnitude < 900f && new SquareOblong(p.Building, p.front, p.BuildingWidth, p.BuildingDepth).Off(at + side * off) <= 1.5f)) return true;
        return false;
    }

    static bool Sees(IslandShape shape, Vector2 at, Vector2 great)
    {
        float from = shape.Height(at) + 1.65f, to = shape.Height(great) + 11f, far = (great - at).magnitude;
        for (float d = 6f; d < far - 14f; d += 6f)
            if (shape.Height(Vector2.Lerp(at, great, d / far)) > Mathf.Lerp(from, to, d / far)) return false;
        return true;
    }

    static bool Something(CityPlan plan, Vector2 at, float within) =>
        plan.furniture.Any(f => f.kind is not "lamp post" && (f.at - at).magnitude < within) || plan.areas.Any(a => a.radius > 3f && (a.at - at).magnitude < a.radius + within * 0.5f && a.kind is not (CityJoins.Joint or CityJoins.LaneJoint)) || plan.plots.Any(p => !CityPlans.Home(p) && (p.at - at).magnitude < within + (p.width + p.depth) * 0.35f);

    static (int, int) Ends(CityPlan plan, List<CityStreet> streets)
    {
        var ends = DeadEnds(plan, streets).ToList();
        return (ends.Count, ends.Count(e => !Something(plan, Flat(e.first ? e.of.way.points[0] : e.of.way.points[^1]), 9f)));
    }

    public static IEnumerable<(CityStreet of, bool first)> DeadEnds(CityPlan plan, List<CityStreet> streets)
    {
        foreach (var s in streets)
            foreach (bool first in new[] { true, false })
            {
                var at = Flat(first ? s.way.points[0] : s.way.points[^1]);
                if (plan.streets.Any(o => o != s && o.way.Nearest(at, out _) < o.way.halfWidth + 1.6f) || plan.areas.Any(a => a.radius > 0f && (a.at - at).magnitude < a.radius + 2f) || (at - plan.quay).magnitude < 12f) continue;
                if (plan.wall != null && plan.wall.gates.Any(g => (g.at - at).magnitude < 14f) || (at - plan.market).magnitude > 260f) continue;
                yield return (s, first);
            }
    }

    static (int, int) Corners(CityPlan plan, List<CityStreet> streets)
    {
        var found = new List<Vector2>();
        foreach (var s in streets)
            foreach (var e in new[] { s.way.points[0], s.way.points[^1] })
            {
                var at = Flat(e);
                if (found.Any(f => (f - at).magnitude < 8f) || !streets.Any(o => o != s && o.way.Nearest(at, out _) < o.way.halfWidth + 1.6f)) continue;
                int arms = 0;
                foreach (var o in streets)
                    if (o.way.Nearest(at, out _) < o.way.halfWidth + 1.6f) arms += Mathf.Min((Flat(o.way.points[0]) - at).magnitude, (Flat(o.way.points[^1]) - at).magnitude) < 5f ? 1 : 2;
                if (arms >= 3) found.Add(at);
            }
        return (found.Count, found.Count(f => !Something(plan, f, 9f) && !(plan.great != null && (plan.great.at - f).magnitude < 60f)));
    }

    sealed class Walks
    {
        readonly List<Vector2> at = new();
        readonly List<List<(int to, float far)>> next = new();

        public Walks(CityPlan plan)
        {
            foreach (var s in plan.streets)
            {
                int last = -1;
                foreach (var p in s.way.points)
                {
                    at.Add(Flat(p));
                    next.Add(new List<(int, float)>());
                    int me = at.Count - 1;
                    if (last >= 0) Tie(last, me);
                    for (int k = 0; k < me; k++)
                        if ((at[k] - at[me]).magnitude < 4.6f && k != last) Tie(k, me);
                    last = me;
                }
                foreach (var end in new[] { s.way.points[0], s.way.points[^1] })
                {
                    int me = at.FindIndex(q => (q - Flat(end)).sqrMagnitude < 1e-4f);
                    foreach (var o in plan.streets)
                        if (o != s && o.way.Nearest(Flat(end), out _) < o.way.halfWidth + 2f)
                            for (int k = 0; k < at.Count; k++)
                                if (k != me && o.way.points.Any(q => (Flat(q) - at[k]).sqrMagnitude < 1e-4f) && (at[k] - at[me]).magnitude < 14f) Tie(k, me);
                }
            }
            foreach (var a in plan.areas)
                if (a.radius > 3f)
                {
                    at.Add(a.at);
                    next.Add(new List<(int, float)>());
                    for (int k = 0; k < at.Count - 1; k++)
                        if ((at[k] - a.at).magnitude < a.radius + 5f) Tie(k, at.Count - 1);
                }
        }

        void Tie(int a, int b)
        {
            float far = (at[a] - at[b]).magnitude;
            next[a].Add((b, far));
            next[b].Add((a, far));
        }

        public float[] From(IEnumerable<Vector2> to)
        {
            var far = Enumerable.Repeat(float.MaxValue, at.Count).ToArray();
            var open = new NearestFirst(at.Count);
            foreach (var p in to)
                for (int k = 0; k < at.Count; k++)
                    if ((at[k] - p).magnitude is var d && d < 24f && d < far[k])
                    {
                        far[k] = d;
                        open.Push(d, k);
                    }
            while (open.Count > 0)
            {
                int c = open.Pop(out float gone);
                if (gone > far[c]) continue;
                foreach (var (o, step) in next[c])
                    if (gone + step < far[o])
                    {
                        far[o] = gone + step;
                        open.Push(gone + step, o);
                    }
            }
            return far;
        }

        public float At(float[] far, Vector2 door)
        {
            float best = float.MaxValue;
            for (int k = 0; k < at.Count; k++)
                if (far[k] < float.MaxValue && (at[k] - door).magnitude is var d && d < 26f) best = Mathf.Min(best, far[k] + d);
            return best;
        }
    }
}
