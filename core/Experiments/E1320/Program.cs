// The worn lanes experiment's entry (#1320): e1320 <folder> lays the valley's fishing quarter as the game does, then wears its hill-row doors' ways down to the road, prints which doors a drawn way reaches before and after, the walks, grades and the ways by how many doors they carry, and draws plan.png and the eye-height views from the road up a lane and from a hill-row door down into the folder.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class E1320Program
{
    public const float Raster = 0.25f, TrunkFrom = 3, FrontReach = 6f;
    public const int ViewWide = 720, ViewHigh = 400;

    public static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1320";
        Directory.CreateDirectory(folder);
        var g = SettlementGrounds.Valley;
        var plan = FishingQuarter.Lay(g);
        var works = new GroundWorks(g.Height, (x, z) => GroundWorks.Stands(false), plan.pads);
        var hill = Enumerable.Range(0, plan.houses.Count).Where(i => plan.houses[i].row > 0).ToList();
        Console.WriteLine($"the quarter: {plan.houses.Count} houses, {hill.Count} on the hill rows, {plan.lanes.Count} lane lines (stubs and paths among them)");
        var today = Today(plan, hill, works);
        var worn = new WornWays(g, plan, works.Height, hill);
        Console.WriteLine();
        Console.WriteLine("today's lanes (every 30 to 40 m straight up the hill, a stub at each hill door):");
        Console.WriteLine($"  hill-row doors a drawn way joins to the road: {today.reached} of {hill.Count}; {hill.Count - today.reached} with only a stub that reaches no lane");
        Console.WriteLine($"  of those reached, the walk to the road along the ways: {today.walk:0.0} m on average, {today.detour:0.00} times the straight line to the road");
        Console.WriteLine($"  the long lanes: {today.lanes}, steepest {today.steepest:0.00} (1 in {1f / today.steepest:0.0}), {today.stepped:0} m of them steeper than 1 in 2 (steps)");
        Console.WriteLine();
        Console.WriteLine("worn ways (each door by the easiest grade down to the road, joining the ways already worn):");
        Console.WriteLine($"  hill-row doors a drawn way joins to the road: {worn.ways.Count} of {hill.Count}");
        float straight = worn.ways.Average(w => Straight(plan, plan.houses[w.door].Door));
        float walked = worn.ways.Average(w => w.length);
        Console.WriteLine($"  the walk to the road: {walked:0.0} m on average, {walked / straight:0.00} times the straight line");
        Console.WriteLine($"  steepest step {worn.ways.Max(w => w.steepest):0.00} (1 in {1f / worn.ways.Max(w => w.steepest):0.0}); doors whose way has steps (steeper than 1 in 2): {worn.ways.Count(w => w.stepped > 0f)}, {worn.ways.Sum(w => w.stepped):0} m of steps in all");
        var cells = Enumerable.Range(0, worn.carried.Length).Where(k => worn.carried[k] > 0).ToList();
        Console.WriteLine($"  way laid: {cells.Count:0} m (cells of 1 m); carrying 1 door {cells.Count(k => worn.carried[k] == 1)} m, 2 to 4 doors {cells.Count(k => worn.carried[k] >= 2 && worn.carried[k] <= 4)} m, 5 to 9 {cells.Count(k => worn.carried[k] >= 5 && worn.carried[k] <= 9)} m, 10 or more {cells.Count(k => worn.carried[k] >= 10)} m; the busiest carries {worn.carried.Max()} doors");
        var mouths = Mouths(plan, worn);
        Console.WriteLine($"  mouths on the road: {mouths.Count} (doors through each: {string.Join(", ", mouths.Select(m => m.doors))}); today: {today.lanes} lanes");
        var steep = new WornWays(g, plan, works.Height, hill, 0.25f);
        var steepCells = steep.carried.Count(c => c > 0);
        Console.WriteLine($"  a walker who minds the slope half as much (easy grade 1 in 4, not 1 in 8): {steep.ways.Count} of {hill.Count} reached, walk {steep.ways.Average(w => w.length):0.0} m ({steep.ways.Average(w => w.length) / straight:0.00} times the straight line), steepest 1 in {1f / steep.ways.Max(w => w.steepest):0.0}, {steepCells} m of way, the busiest carrying {steep.carried.Max()}, {Mouths(plan, steep).Count} mouths on the road");
        var toTrunk = worn.ways.Select(w => ToTrunk(worn, w)).OrderBy(x => x).ToList();
        Console.WriteLine($"  from a hill door along its own way to a way carrying {TrunkFrom} doors or more (or the road): a quarter within {toTrunk[toTrunk.Count / 4]:0} m, half within {toTrunk[toTrunk.Count / 2]:0} m, three quarters within {toTrunk[toTrunk.Count * 3 / 4]:0} m");
        foreach (float reach in new[] { 12f, 20f }) Console.WriteLine($"  doors within {reach} m of a trunk: {toTrunk.Count(x => x <= reach)} of {hill.Count}");
        var keep = Kept(plan, worn, hill, out var dropped);
        Console.WriteLine();
        Console.WriteLine($"the second variant, the ways first (a trunk carries {TrunkFrom} doors or more; a hill house is kept where its door is within {FrontReach} m of a trunk or the road): {keep.Count} kept, {dropped.Count} dropped");
        var rasterToday = RasterOf(plan.road, plan.lanes.Select(l => (l, FishingQuarter.LaneWide * 0.5f, 3)));
        var rasterWorn = RasterOf(plan.road, WornLines(plan, worn, null));
        var rasterKept = RasterOf(plan.road, WornLines(plan, worn, keep));
        var a = Plan(g, plan, works, rasterToday, null, null);
        var b = Plan(g, plan, works, rasterWorn, worn, null);
        var c = Plan(g, plan, works, rasterKept, worn, dropped);
        E1320Sheet.Beside(a, b).Save(Path.Combine(folder, "plan.png"));
        E1320Sheet.Beside(Plan(g, plan, works, RasterOf(plan.road, WornLines(plan, steep, null)), steep, null), c).Save(Path.Combine(folder, "plan-variants.png"));
        var busiest = mouths.OrderByDescending(m => m.doors).First();
        var up = busiest.at + (busiest.at - Road(plan, busiest.at)).normalized * 2f;
        var views = new List<(string name, Vector2 eye, Vector2 at, float lift)>
        {
            ("lane-up", new Vector2(212f, 204f), new Vector2(218f, 236f), 4f),
            ("busiest-up", Road(plan, busiest.at) - (busiest.at - Road(plan, busiest.at)).normalized * 1f, up + (busiest.at - Road(plan, busiest.at)).normalized * 30f, 4f),
            ("terrace-down", new Vector2(220f, 247f), new Vector2(211f, 200f), 0f),
        };
        var rows = new List<E1320Sheet>();
        foreach (var v in views)
        {
            var eye = new Vector3(v.eye.x, works.Height(v.eye.x, v.eye.y) + 1.7f, v.eye.y);
            var at = new Vector3(v.at.x, works.Height(v.at.x, v.at.y) + v.lift, v.at.y);
            rows.Add(E1320Sheet.Beside(View(g, plan, works, rasterToday, eye, at), View(g, plan, works, rasterWorn, eye, at)));
            Console.WriteLine($"view {v.name}: eye {v.eye.x:0},{v.eye.y:0} toward {v.at.x:0},{v.at.y:0}");
        }
        E1320Sheet.Above(rows.ToArray()).Save(Path.Combine(folder, "views.png"));
        return 0;
    }

    static float Straight(QuarterPlan plan, Vector2 p) => Vector2.Distance(p, Road(plan, p));

    static Vector2 Road(QuarterPlan plan, Vector2 p)
    {
        Vector2 best = plan.road[0];
        float d = float.MaxValue;
        for (int r = 1; r < plan.road.Count; r++)
        {
            var a = plan.road[r - 1];
            var ab = plan.road[r] - a;
            var q = a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            float e = Vector2.Distance(p, q);
            if (e < d)
            {
                d = e;
                best = q;
            }
        }
        return best;
    }

    sealed class TodayCount
    {
        public int reached, lanes;
        public float walk, detour, steepest, stepped;
    }

    static TodayCount Today(QuarterPlan plan, List<int> hill, GroundWorks works)
    {
        float cell = 0.5f;
        var from = WornWays.From;
        int across = Mathf.RoundToInt(WornWays.Across / cell), up = Mathf.RoundToInt(WornWays.Up / cell);
        var way = new bool[across * up];
        var road = new bool[across * up];
        void Mark(Vector2[] line, float half, bool isRoad)
        {
            for (int k = 1; k < line.Length; k++)
            {
                var a = line[k - 1];
                var b = line[k];
                int i0 = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - half - from.x) / cell), i1 = Mathf.CeilToInt((Mathf.Max(a.x, b.x) + half - from.x) / cell);
                int j0 = Mathf.FloorToInt((Mathf.Min(a.y, b.y) - half - from.y) / cell), j1 = Mathf.CeilToInt((Mathf.Max(a.y, b.y) + half - from.y) / cell);
                for (int j = Mathf.Max(0, j0); j <= Mathf.Min(up - 1, j1); j++)
                    for (int i = Mathf.Max(0, i0); i <= Mathf.Min(across - 1, i1); i++)
                        if (WornWays.Segment(from + new Vector2(i + 0.5f, j + 0.5f) * cell, a, b) < half)
                        {
                            way[j * across + i] = true;
                            if (isRoad) road[j * across + i] = true;
                        }
            }
        }
        Mark(plan.road.ToArray(), FishingQuarter.RoadWide * 0.5f, true);
        foreach (var l in plan.lanes) Mark(l, FishingQuarter.LaneWide * 0.5f, false);
        var dist = new float[across * up];
        for (int k = 0; k < dist.Length; k++) dist[k] = float.MaxValue;
        var open = new PriorityQueue<int, float>();
        for (int k = 0; k < dist.Length; k++)
            if (road[k])
            {
                dist[k] = 0f;
                open.Enqueue(k, 0f);
            }
        while (open.TryDequeue(out int k, out float c))
        {
            if (c > dist[k]) continue;
            int i = k % across, j = k / across;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    int ni = i + di, nj = j + dj;
                    if ((di == 0 && dj == 0) || ni < 0 || nj < 0 || ni >= across || nj >= up) continue;
                    int m = nj * across + ni;
                    if (!way[m]) continue;
                    float next = c + cell * (di != 0 && dj != 0 ? 1.4142f : 1f);
                    if (next < dist[m])
                    {
                        dist[m] = next;
                        open.Enqueue(m, next);
                    }
                }
        }
        var t = new TodayCount();
        var walks = new List<float>();
        var ratios = new List<float>();
        foreach (int d in hill)
        {
            var h = plan.houses[d];
            var p = h.Door - h.pad.Along * 0.5f;
            int i = Mathf.FloorToInt((p.x - from.x) / cell), j = Mathf.FloorToInt((p.y - from.y) / cell);
            float best = float.MaxValue;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    int ni = i + di, nj = j + dj;
                    if (ni >= 0 && nj >= 0 && ni < across && nj < up) best = Mathf.Min(best, dist[nj * across + ni]);
                }
            if (best == float.MaxValue) continue;
            t.reached++;
            walks.Add(best);
            ratios.Add(best / Mathf.Max(1f, Straight(plan, h.Door)));
        }
        t.walk = walks.Count > 0 ? walks.Average() : 0f;
        t.detour = ratios.Count > 0 ? walks.Sum() / ReachedStraight(plan, hill, dist, from, cell, across, up) : 0f;
        foreach (var l in plan.lanes.Where(l => Length(l) > 15f))
        {
            t.lanes++;
            for (float s = 0f; s < Length(l) - 0.5f; s += 0.5f)
            {
                var a = AlongLine(l, s);
                var b = AlongLine(l, s + 0.5f);
                float grade = Mathf.Abs(works.Height(b.x, b.y) - works.Height(a.x, a.y)) / 0.5f;
                t.steepest = Mathf.Max(t.steepest, grade);
                if (grade > WornWays.StepsFrom) t.stepped += 0.5f;
            }
        }
        return t;
    }

    static float ReachedStraight(QuarterPlan plan, List<int> hill, float[] dist, Vector2 from, float cell, int across, int up)
    {
        float sum = 0f;
        foreach (int d in hill)
        {
            var h = plan.houses[d];
            var p = h.Door - h.pad.Along * 0.5f;
            int i = Mathf.FloorToInt((p.x - from.x) / cell), j = Mathf.FloorToInt((p.y - from.y) / cell);
            bool reached = false;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    int ni = i + di, nj = j + dj;
                    if (ni >= 0 && nj >= 0 && ni < across && nj < up && dist[nj * across + ni] < float.MaxValue) reached = true;
                }
            if (reached) sum += Straight(plan, h.Door);
        }
        return Mathf.Max(1f, sum);
    }

    static float Length(Vector2[] l)
    {
        float s = 0f;
        for (int i = 1; i < l.Length; i++) s += Vector2.Distance(l[i - 1], l[i]);
        return s;
    }

    static Vector2 AlongLine(Vector2[] l, float s)
    {
        for (int i = 1; i < l.Length; i++)
        {
            float d = Vector2.Distance(l[i - 1], l[i]);
            if (s <= d) return Vector2.Lerp(l[i - 1], l[i], s / Mathf.Max(1e-6f, d));
            s -= d;
        }
        return l[^1];
    }

    static List<(Vector2 at, int doors)> Mouths(QuarterPlan plan, WornWays worn)
    {
        var ends = worn.ways.Select(w => w.line[^1]).ToList();
        var mouths = new List<(Vector2 at, int doors)>();
        foreach (var e in ends)
        {
            int k = mouths.FindIndex(m => Vector2.Distance(m.at, e) < 4f);
            if (k < 0) mouths.Add((e, 1));
            else mouths[k] = (mouths[k].at, mouths[k].doors + 1);
        }
        return mouths.OrderBy(m => m.at.x).ToList();
    }

    static float ToTrunk(WornWays worn, WornWay w)
    {
        float s = 0f;
        for (int i = 1; i < w.line.Count; i++)
        {
            s += Vector2.Distance(w.line[i - 1], w.line[i]);
            if (worn.Carried(w.line[i]) >= TrunkFrom) return s;
        }
        return s;
    }

    static HashSet<int> Kept(QuarterPlan plan, WornWays worn, List<int> hill, out List<int> dropped)
    {
        var keep = new HashSet<int>();
        dropped = new List<int>();
        foreach (var w in worn.ways)
            if (ToTrunk(worn, w) <= FrontReach) keep.Add(w.door);
        foreach (int d in hill)
            if (!keep.Contains(d)) dropped.Add(d);
        return keep;
    }

    static IEnumerable<(Vector2[] line, float half, int carried)> WornLines(QuarterPlan plan, WornWays worn, HashSet<int> keep)
    {
        foreach (var w in worn.ways)
        {
            if (keep != null && !keep.Contains(w.door)) continue;
            for (int i = 1; i < w.line.Count; i++)
            {
                int c = Mathf.Max(worn.Carried(w.line[i - 1]), worn.Carried(w.line[i]));
                yield return (new[] { w.line[i - 1], w.line[i] }, HalfWide(c), c);
            }
        }
    }

    public static float HalfWide(int carried) => Mathf.Min(FishingQuarter.LaneWide * 0.5f, 0.45f + 0.22f * Mathf.Sqrt(carried));

    static int[] RasterOf(List<Vector2> road, IEnumerable<(Vector2[] line, float half, int carried)> ways)
    {
        int across = Mathf.RoundToInt(WornWays.Across / Raster), up = Mathf.RoundToInt(WornWays.Up / Raster);
        var r = new int[across * up];
        void Mark(Vector2[] line, float half, int c)
        {
            for (int k = 1; k < line.Length; k++)
            {
                var a = line[k - 1];
                var b = line[k];
                int i0 = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - half - WornWays.From.x) / Raster), i1 = Mathf.CeilToInt((Mathf.Max(a.x, b.x) + half - WornWays.From.x) / Raster);
                int j0 = Mathf.FloorToInt((Mathf.Min(a.y, b.y) - half - WornWays.From.y) / Raster), j1 = Mathf.CeilToInt((Mathf.Max(a.y, b.y) + half - WornWays.From.y) / Raster);
                for (int j = Mathf.Max(0, j0); j <= Mathf.Min(up - 1, j1); j++)
                    for (int i = Mathf.Max(0, i0); i <= Mathf.Min(across - 1, i1); i++)
                        if (WornWays.Segment(WornWays.From + new Vector2(i + 0.5f, j + 0.5f) * Raster, a, b) < half) r[j * across + i] = Mathf.Max(r[j * across + i], c);
            }
        }
        Mark(road.ToArray(), FishingQuarter.RoadWide * 0.5f, 99);
        foreach (var (line, half, c) in ways) Mark(line, half, c);
        return r;
    }

    static int RasterAt(int[] r, float x, float z)
    {
        int across = Mathf.RoundToInt(WornWays.Across / Raster), up = Mathf.RoundToInt(WornWays.Up / Raster);
        int i = Mathf.FloorToInt((x - WornWays.From.x) / Raster), j = Mathf.FloorToInt((z - WornWays.From.y) / Raster);
        return i >= 0 && j >= 0 && i < across && j < up ? r[j * across + i] : 0;
    }

    static readonly Color Grass = new(0.42f, 0.55f, 0.28f), Earth = new(0.62f, 0.52f, 0.38f), RoadColour = new(0.72f, 0.64f, 0.5f);

    static Color WayColour(int c) => c == 0 ? Grass : c >= 99 ? RoadColour : Color.Lerp(Color.Lerp(Grass, Earth, 0.45f), Earth, Mathf.Clamp01((c - 1) / 6f));

    static Color PlanWay(int c) => c >= 99 ? new Color(0.85f, 0.78f, 0.62f) : c >= 10 ? new Color(0.55f, 0.15f, 0.1f) : c >= 5 ? new Color(0.85f, 0.35f, 0.15f) : c >= 2 ? new Color(0.98f, 0.75f, 0.25f) : new Color(1f, 1f, 0.75f);

    static E1320Sheet Plan(ISettlementGround g, QuarterPlan plan, GroundWorks works, int[] ways, WornWays worn, List<int> dropped)
    {
        var min = new Vector2(125f, 150f);
        var max = new Vector2(350f, 280f);
        float step = 0.25f;
        var pic = new E1320Sheet(Mathf.RoundToInt((max.x - min.x) / step), Mathf.RoundToInt((max.y - min.y) / step));
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Vector2 To(Vector2 p) => new((p.x - min.x) / step, pic.height - (p.y - min.y) / step);
        System.Threading.Tasks.Parallel.For(0, pic.height, j =>
        {
            for (int i = 0; i < pic.width; i++)
            {
                float x = min.x + (i + 0.5f) * step, z = max.y - (j + 0.5f) * step;
                float y = works.Height(x, z);
                float dx = works.Height(x + 0.5f, z) - works.Height(x - 0.5f, z), dz = works.Height(x, z + 0.5f) - works.Height(x, z - 0.5f);
                var n = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(n, light)) * 0.6f + 0.4f;
                var c = new Color(0.5f, 0.6f, 0.36f);
                if (Mathf.Max(g.Water, g.WaterAt(x, z)) > y) c = new Color(0.25f, 0.38f, 0.48f);
                bool contour = Mathf.Floor(y) != Mathf.Floor(works.Height(x + 1f, z)) || Mathf.Floor(y) != Mathf.Floor(works.Height(x, z + 1f));
                float k = contour ? 0.85f : 1f;
                c = new Color(c.r * lit * k, c.g * lit * k, c.b * lit * k);
                int w = RasterAt(ways, x, z);
                if (w > 0) c = worn == null && w < 99 ? new Color(0.72f, 0.64f, 0.5f) : PlanWay(w);
                pic.Set(i, j, c);
            }
        });
        for (int k = 0; k < plan.houses.Count; k++)
        {
            var h = plan.houses[k];
            var c = WornWays.Centre(h);
            var front = -h.pad.Along;
            var side = new Vector2(front.y, -front.x);
            var corners = new[] { c + front * (h.deep * 0.5f) - side * (h.wide * 0.5f), c + front * (h.deep * 0.5f) + side * (h.wide * 0.5f), c - front * (h.deep * 0.5f) + side * (h.wide * 0.5f), c - front * (h.deep * 0.5f) - side * (h.wide * 0.5f) };
            bool gone = dropped != null && dropped.Contains(k);
            pic.Polygon(corners.Select(To).ToArray(), gone ? new Color(0.35f, 0.35f, 0.35f) : h.row == 0 ? new Color(0.8f, 0.78f, 0.72f) : new Color(0.66f, 0.63f, 0.57f));
            var d = To(h.Door);
            pic.Dot(d.x, d.y, 1.5f, gone ? new Color(0.2f, 0.2f, 0.2f) : Color.black);
            if (gone)
            {
                var a0 = To(corners[0]);
                var a2 = To(corners[2]);
                var a1 = To(corners[1]);
                var a3 = To(corners[3]);
                pic.Line(a0.x, a0.y, a2.x, a2.y, 1f, new Color(0.9f, 0.1f, 0.1f));
                pic.Line(a1.x, a1.y, a3.x, a3.y, 1f, new Color(0.9f, 0.1f, 0.1f));
            }
        }
        return pic;
    }

    static E1320Sheet View(ISettlementGround g, QuarterPlan plan, GroundWorks works, int[] ways, Vector3 eye, Vector3 at)
    {
        var v = new E1320Eye(eye, at, ViewWide, ViewHigh, 70f);
        v.Ground(works.Height, (x, z) => Mathf.Max(g.Water, g.WaterAt(x, z)), (x, z) => WayColour(RasterAt(ways, x, z)), 220f);
        var roof = new Color(0.55f, 0.46f, 0.3f);
        foreach (var h in plan.houses)
        {
            var c = WornWays.Centre(h);
            var front = -h.pad.Along;
            var side = new Vector2(front.y, -front.x);
            v.House(c, front, h.wide, h.deep, h.pad.floor, h.eaves, h.rise, h.boards ? new Color(0.46f, 0.34f, 0.22f) : new Color(0.66f, 0.63f, 0.57f), roof);
            if (h.chimney) v.Box(c + side * (h.wide * 0.5f - 0.45f), front, 0.6f, 0.6f, h.pad.floor + h.eaves, h.pad.floor + h.eaves + h.rise + 0.7f, new Color(0.5f, 0.48f, 0.44f));
        }
        return v.sheet;
    }
}
