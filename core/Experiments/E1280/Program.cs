// Experiment #1280: would an island's surf read as real if the swell's bending over the shallows set how high it breaks (big on the points, small in the bays)? dotnet run --project core/Experiments/E1280 -c Release -- <folder> [islands a world]
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;
using Unity.Mathematics;

public static class Program
{
    public static readonly int[] Worlds = { 1, 2, 3, 4, 5 };
    public static readonly float[] Periods = { 10f, 6f };
    public const int Directions = 8, Cells = 241, LeastOfAKind = 3;
    public const float OpenHeight = 1.5f, Exposed = 0.9f, ShownToward = 90f, SmallestRadius = 60f, Taken = 1.5f;

    sealed class Island
    {
        public int world;
        public PlacedIsland placed;
        public IslandShape shape;
        public SeaFloor floor;
        public SurfBed bed;
        public Shore shore, breaking;
        public readonly Dictionary<(int, float), Swell> swells = new();
        public double ms;
    }

    sealed class Swell
    {
        public float[] traced, today;
        public int landed, lost;
    }

    sealed class Ratios
    {
        public readonly List<float> traced = new(), today = new(), tracedAll = new(), todayAll = new(), tracedLevel = new(), tracedPoints = new(), tracedBays = new();
        public int over, disagreeUpOnPoint, disagreeUpInBay, disagreeDownOnPoint, disagreeDownInBay, disagreeUp, disagreeDown;
        public readonly List<float> lean = new();
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1280";
        int perWorld = args.Length > 1 ? int.Parse(args[1]) : 12;
        Directory.CreateDirectory(folder);
        var log = new StringWriter();
        void Say(string s)
        {
            Console.WriteLine(s);
            log.WriteLine(s);
        }
        float breakDepth = Surf.BreakDepthPerHeight * OpenHeight;
        Say(Snell(breakDepth));
        var islands = Choose(perWorld);
        Say($"{islands.Count} islands from worlds {string.Join(", ", Worlds)}: every landform and size each world rolls, {SmallestRadius:0} m and over, no grown land, no reef (a reef's shelter is the game's already, and the rays stop on it)");
        Say($"swell from {Directions} ways, {string.Join(" s and ", Periods)} s; open sea {OpenHeight} m high, so the rays stop at {breakDepth:0.00} m deep ({Surf.BreakDepthPerHeight} x the height, Surf's own breaking depth); rays {Tracer.RayApart} m apart at sea, the island's ground on a {Cells} x {Cells} grid over its reach");
        foreach (float t in Periods)
        {
            float deep = islands.Average(i => i.shape.recipe.deep);
            Say($"  {t} s: {Waves.Speed(t, 1000f) * t:0} m long in deep water, {Waves.Speed(t, deep) * t:0} m at the sea floor's {deep:0} m, {Waves.Speed(t, breakDepth) * t:0} m where it breaks; shoaling there {Waves.Shoaling(t, breakDepth):0.00} x (the same all round the shore: it does not move surf from bay to point)");
        }
        foreach (var isl in islands) Work(isl, breakDepth);
        Say($"tracing one swell way and period on one island: {islands.Average(i => i.ms) / (Directions * Periods.Length):0} ms on average, {islands.Max(i => i.ms) / (Directions * Periods.Length):0} ms at most (all {Directions * Periods.Length} for an island {islands.Average(i => i.ms) / 1000:0.0} s; one thread)");
        Say("");
        Say($"Point against bay: the mean height factor on the points (stand > {Shore.PointFrom}) over that in the bays, on the shore today's Lee calls open to that swell (Lee >= {Exposed}), an island and swell with {LeastOfAKind}+ shore samples of each:");
        foreach (float t in Periods)
        {
            var r = Tally(islands, t);
            Say($"  {t} s ({r.traced.Count} island-swells):");
            Say($"    today (Lee):   median {Median(r.today):0.00}, quartiles {Quart(r.today, 0.25f):0.00} to {Quart(r.today, 0.75f):0.00}");
            Say($"    traced:        median {Median(r.traced):0.00}, quartiles {Quart(r.traced, 0.25f):0.00} to {Quart(r.traced, 0.75f):0.00}; over {Taken}: {Pc(r.over, r.traced.Count)}");
            Say($"    traced on the points {Median(r.tracedPoints):0.00}, in the bays {Median(r.tracedBays):0.00}, the open shore as a whole {Median(r.tracedLevel):0.00} (medians of the means; 1 is the open sea's height before shoaling)");
            Say($"    the whole shore, every way the swell comes: today {Median(r.todayAll):0.00}, traced {Median(r.tracedAll):0.00}");
            Say($"    how the traced height leans with the stand (slope of factor on stand, open shore): median {Median(r.lean):0.00} per unit stand");
            Say($"    where the two disagree most on each island-swell: traced over today by most {Pc(r.disagreeUpOnPoint, r.disagreeUp)} on a point, {Pc(r.disagreeUpInBay, r.disagreeUp)} in a bay; traced under today by most {Pc(r.disagreeDownOnPoint, r.disagreeDown)} on a point, {Pc(r.disagreeDownInBay, r.disagreeDown)} in a bay (the shore: {ShareOfKinds(islands)})");
        }
        Say("");
        Say("By island (10 s): point/bay ratio traced against today, the mean over the swell ways that have both on the open shore:");
        foreach (var isl in islands)
        {
            var tr = new List<float>();
            var td = new List<float>();
            for (int d = 0; d < Directions; d++)
                if (PointBay(isl, isl.swells[(d, 10f)], out float a, out float b, out _, out _, out _))
                {
                    tr.Add(a);
                    td.Add(b);
                }
            int lost = isl.swells.Values.Sum(s => s.lost), landed = isl.swells.Values.Sum(s => s.landed);
            Say($"  world {isl.world} ({isl.placed.i}, {isl.placed.j}) {isl.shape.recipe.form} {isl.shape.recipe.scale} {isl.shape.recipe.radius:0} m: traced {(tr.Count > 0 ? tr.Average() : 0f):0.00}, today {(td.Count > 0 ? td.Average() : 0f):0.00} ({tr.Count} ways); rays landed {landed}, {lost} off the breaking line read (another loop of it)");
        }
        var shown = Shown(islands);
        Say("");
        Say($"Round the shore, the pictures' islands, swell toward {ShownToward:0} degrees (from the west), every 30 degrees of bearing from the middle: kind, today, traced 10 s, traced 6 s");
        foreach (var isl in shown)
        {
            Say($"  world {isl.world} ({isl.placed.i}, {isl.placed.j}), {isl.shape.recipe.Line()}");
            int d = Mathf.RoundToInt(ShownToward / (360f / Directions)) % Directions;
            var a = isl.swells[(d, 10f)];
            var b = isl.swells[(d, 6f)];
            var row = new List<string>();
            for (int bearing = 0; bearing < 360; bearing += 30)
            {
                int i = isl.shore.onBearing[bearing];
                string k = isl.shore.KindAt(i) == ShoreKind.Point ? "P" : isl.shore.KindAt(i) == ShoreKind.Bay ? "B" : "-";
                row.Add($"{bearing,3}{k} {a.today[i]:0.00} {a.traced[i]:0.00} {b.traced[i]:0.00}");
            }
            Say("    " + string.Join(" | ", row.Take(6)));
            Say("    " + string.Join(" | ", row.Skip(6)));
        }
        File.WriteAllText(Path.Combine(folder, "run.txt"), log.ToString().Replace("\r\n", "\n"));
        Pictures(folder, shown);
    }

    static List<Island> Choose(int perWorld)
    {
        var o = new List<Island>();
        foreach (int world in Worlds)
        {
            var counts = new HashSet<string>();
            int taken = 0;
            foreach (var p in IslandLayout.All(world).OrderBy(x => Seeded.Unit(world, x.key, 1280 + x.k)))
            {
                if (taken >= perWorld) break;
                var r = p.recipe;
                if (r.Grown || r.reef != ReefKind.None || r.radius < SmallestRadius) continue;
                if (!counts.Add(r.form + " " + r.scale)) continue;
                o.Add(new Island { world = world, placed = p, shape = IslandMaker.Fitted(r, out _) });
                taken++;
            }
        }
        return o;
    }

    static void Work(Island isl, float breakDepth)
    {
        var r = isl.shape.recipe;
        isl.floor = new SeaFloor(isl.shape.Height, r.Reach, Cells);
        var f = isl.floor;
        var (cells, ways) = ShoreField.Make(f.heights, f.n, f.step, false);
        isl.bed = new SurfBed { cells = new Unity.Collections.NativeArray<float4>(cells), ways = new Unity.Collections.NativeArray<float4>(ways), n = f.n, step = f.step, corner = new float2(-f.reach - f.step * 0.5f, -f.reach - f.step * 0.5f), present = true };
        isl.shore = new Shore(p => isl.shape.Inland(p, out _), r.OwnLandReach * 1.1f + 20f, Mathf.Clamp(r.radius / 60f, 1.5f, 6f), Mathf.Clamp(r.radius * 0.45f, 30f, 150f));
        isl.breaking = new Shore(p => breakDepth + f.Bilinear(f.heights, p), f.reach * 0.98f, Mathf.Clamp(r.radius / 60f, 1.5f, 6f), Mathf.Clamp(r.radius * 0.45f, 30f, 150f));
        double began = Spent();
        foreach (float t in Periods)
        {
            var tracer = new Tracer(f, t, breakDepth);
            for (int d = 0; d < Directions; d++)
            {
                var toward = IslandShape.Compass(d * 360f / Directions);
                var rays = tracer.Trace(toward, false);
                var s = new Swell { traced = Tracer.Refraction(isl.shore, isl.breaking, rays, out int landed, out int lost) };
                s.landed = landed;
                s.lost = lost;
                s.today = new float[isl.shore.line.Count];
                for (int i = 0; i < s.today.Length; i++)
                {
                    var p = isl.shore.line[i];
                    s.today[i] = Surf.Lee(isl.bed.WayAt(new float2(p.x, p.y)), new float2(toward.x, toward.y));
                }
                isl.swells[(d, t)] = s;
            }
        }
        isl.ms = Spent() - began;
    }

    static string Snell(float breakDepth)
    {
        var floor = new SeaFloor(p => -Mathf.Clamp(0.05f * (250f - p.x), 0f, 30f), 300f, Cells);
        float worst = 0f, first = 0f, last = 0f;
        int rays = 0;
        foreach (float t in Periods)
            foreach (var ray in new Tracer(floor, t, breakDepth).Trace(IslandShape.Compass(60f), true))
            {
                if (!ray.landed || ray.path.Count < 8 || Mathf.Abs(ray.end.y) > 150f) continue;
                rays++;
                float start = 0f;
                for (int k = 1; k < ray.path.Count; k++)
                {
                    var way = (ray.path[k] - ray.path[k - 1]).normalized;
                    var mid = (ray.path[k] + ray.path[k - 1]) * 0.5f;
                    float depth = -floor.Bilinear(floor.heights, mid);
                    if (depth < breakDepth) break;
                    float kept = way.y / Waves.Speed(t, depth);
                    if (k == 1) start = kept;
                    worst = Mathf.Max(worst, Mathf.Abs(kept / start - 1f));
                }
                first = Mathf.Atan2(ray.path[1].y - ray.path[0].y, ray.path[1].x - ray.path[0].x) * Mathf.Rad2Deg;
                last = Mathf.Atan2(ray.way.y, ray.way.x) * Mathf.Rad2Deg;
            }
        return $"check: on a plain beach sloping 1 in 20, a 6 s sea 30 degrees off the beach's normal turns to {last:0.0} degrees where it breaks; Snell's sin over speed holds along {rays} rays to {worst * 100f:0.00}% at worst (from {first:0} degrees at sea)";
    }

    static bool PointBay(Island isl, Swell s, out float traced, out float today, out float level, out float points, out float bays)
    {
        float tp = 0f, tb = 0f, dp = 0f, db = 0f, all = 0f;
        int np = 0, nb = 0, n = 0;
        for (int i = 0; i < s.today.Length; i++)
        {
            if (s.today[i] < Exposed) continue;
            var k = isl.shore.KindAt(i);
            all += s.traced[i];
            n++;
            if (k == ShoreKind.Point)
            {
                tp += s.traced[i];
                dp += s.today[i];
                np++;
            }
            else if (k == ShoreKind.Bay)
            {
                tb += s.traced[i];
                db += s.today[i];
                nb++;
            }
        }
        traced = today = level = points = bays = 0f;
        if (np < LeastOfAKind || nb < LeastOfAKind) return false;
        points = tp / np;
        bays = tb / nb;
        traced = points / Mathf.Max(bays, 0.02f);
        today = dp / np / (db / nb);
        level = all / n;
        return true;
    }

    static Ratios Tally(List<Island> islands, float period)
    {
        var o = new Ratios();
        foreach (var isl in islands)
            for (int d = 0; d < Directions; d++)
            {
                var s = isl.swells[(d, period)];
                if (PointBay(isl, s, out float a, out float b, out float level, out float points, out float bays))
                {
                    o.traced.Add(a);
                    o.today.Add(b);
                    o.tracedLevel.Add(level);
                    o.tracedPoints.Add(points);
                    o.tracedBays.Add(bays);
                    if (a > Taken) o.over++;
                    o.lean.Add(Lean(isl, s));
                }
                float tp = 0f, tb = 0f, dp = 0f, db = 0f;
                int np = 0, nb = 0;
                float up = 0f, down = 0f;
                int upAt = -1, downAt = -1;
                for (int i = 0; i < s.today.Length; i++)
                {
                    var k = isl.shore.KindAt(i);
                    if (k == ShoreKind.Point) { tp += s.traced[i]; dp += s.today[i]; np++; }
                    if (k == ShoreKind.Bay) { tb += s.traced[i]; db += s.today[i]; nb++; }
                    if (s.today[i] < Exposed) continue;
                    float gap = s.traced[i] - s.today[i];
                    if (gap > up) { up = gap; upAt = i; }
                    if (gap < down) { down = gap; downAt = i; }
                }
                if (np > 0 && nb > 0 && tb > 0f)
                {
                    o.tracedAll.Add(tp / np / (tb / nb));
                    o.todayAll.Add(dp / np / (db / nb));
                }
                if (upAt >= 0)
                {
                    o.disagreeUp++;
                    if (isl.shore.KindAt(upAt) == ShoreKind.Point) o.disagreeUpOnPoint++;
                    if (isl.shore.KindAt(upAt) == ShoreKind.Bay) o.disagreeUpInBay++;
                }
                if (downAt >= 0)
                {
                    o.disagreeDown++;
                    if (isl.shore.KindAt(downAt) == ShoreKind.Point) o.disagreeDownOnPoint++;
                    if (isl.shore.KindAt(downAt) == ShoreKind.Bay) o.disagreeDownInBay++;
                }
            }
        return o;
    }

    static float Lean(Island isl, Swell s)
    {
        double sx = 0, sy = 0, sxx = 0, sxy = 0;
        int n = 0;
        for (int i = 0; i < s.today.Length; i++)
        {
            if (s.today[i] < Exposed) continue;
            float x = isl.shore.stand[i], y = s.traced[i];
            sx += x;
            sy += y;
            sxx += x * x;
            sxy += x * y;
            n++;
        }
        double v = sxx - sx * sx / Math.Max(n, 1);
        return n < 3 || v <= 1e-9 ? 0f : (float)((sxy - sx * sy / n) / v);
    }

    static string ShareOfKinds(List<Island> islands)
    {
        int p = 0, b = 0, all = 0;
        foreach (var isl in islands)
            for (int i = 0; i < isl.shore.line.Count; i++)
            {
                all++;
                if (isl.shore.KindAt(i) == ShoreKind.Point) p++;
                if (isl.shore.KindAt(i) == ShoreKind.Bay) b++;
            }
        return $"{Pc(p, all)} points, {Pc(b, all)} bays";
    }

    static List<Island> Shown(List<Island> islands)
    {
        var o = new List<Island>();
        void Take(Island i)
        {
            if (i != null && !o.Contains(i)) o.Add(i);
        }
        Take(islands.Where(i => i.shape.recipe.form == Landform.Dome).OrderBy(i => i.shape.recipe.stretch + i.shape.recipe.rough).FirstOrDefault());
        Take(islands.FirstOrDefault(i => i.shape.recipe.form == Landform.Crescent));
        Take(islands.FirstOrDefault(i => i.shape.recipe.form == Landform.Twins));
        foreach (var i in islands.OrderByDescending(i => i.shore.stand.Max() - i.shore.stand.Min()))
        {
            if (o.Count >= 6) break;
            Take(i);
        }
        return o;
    }

    const int Tile = 300;

    static void Pictures(string folder, List<Island> shown)
    {
        using var list = new StringWriter();
        for (int sheet = 0; sheet * 3 < shown.Count; sheet++)
        {
            var rows = shown.Skip(sheet * 3).Take(3).ToList();
            var pic = new Picture(Tile * 3, Tile * rows.Count);
            int d = Mathf.RoundToInt(ShownToward / (360f / Directions)) % Directions;
            for (int row = 0; row < rows.Count; row++)
            {
                var isl = rows[row];
                Draw(pic, 0, row, isl, isl.swells[(d, 10f)], 0f, d);
                Draw(pic, 1, row, isl, isl.swells[(d, 10f)], 10f, d);
                Draw(pic, 2, row, isl, isl.swells[(d, 6f)], 6f, d);
                list.WriteLine($"plan-{sheet + 1}.png row {row + 1}: world {isl.world} square ({isl.placed.i}, {isl.placed.j}), {isl.shape.recipe.Line()}");
            }
            pic.Save(Path.Combine(folder, $"plan-{sheet + 1}.png"));
        }
        list.WriteLine($"columns: today's surf height (Lee, by which way the shore faces), the traced height for a 10 s swell with its rays, the same for a 6 s wind sea; the swell travels toward {ShownToward:0} degrees (east, left to right), the arrow; the shore dark blue at 0, yellow at the open sea's height (1), red at {Tracer.Most} and over");
        File.WriteAllText(Path.Combine(folder, "pictures.txt"), list.ToString().Replace("\r\n", "\n"));
    }

    static Color Ramp(float f) => f < 1f ? Color.Lerp(new Color(0.05f, 0.1f, 0.55f), new Color(1f, 0.9f, 0.2f), f) : Color.Lerp(new Color(1f, 0.9f, 0.2f), new Color(0.9f, 0.05f, 0.05f), (f - 1f) / (Tracer.Most - 1f));

    static void Draw(Picture pic, int col, int row, Island isl, Swell s, float period, int d)
    {
        bool traced = period > 0f;
        var f = isl.floor;
        float half = f.reach, px = 2f * half / Tile;
        Vector2 At(int x, int y) => new Vector2(-half + (x + 0.5f) * px, half - (y + 0.5f) * px);
        for (int y = 0; y < Tile; y++)
            for (int x = 0; x < Tile; x++)
            {
                float h = f.Bilinear(f.heights, At(x, y));
                Color c = h < 0f ? Color.Lerp(new Color(0.55f, 0.75f, 0.8f), new Color(0.1f, 0.2f, 0.38f), Mathf.Sqrt(Mathf.Clamp01(-h / 30f))) : Color.Lerp(new Color(0.55f, 0.6f, 0.45f), new Color(0.75f, 0.72f, 0.65f), Mathf.Clamp01(h / 40f));
                pic.Set(col * Tile + x, row * Tile + y, c.r, c.g, c.b);
            }
        void Spot(Vector2 p, int r, Color c)
        {
            int x = (int)((p.x + half) / px), y = (int)((half - p.y) / px);
            if (x < 1 || y < 1 || x >= Tile - 1 || y >= Tile - 1) return;
            if (r <= 1) pic.Set(col * Tile + x, row * Tile + y, c.r, c.g, c.b);
            else pic.Dot(col * Tile + x, row * Tile + y, r, c.r, c.g, c.b);
        }
        var rays = traced ? new Tracer(f, period, Surf.BreakDepthPerHeight * OpenHeight).Trace(IslandShape.Compass(d * 360f / Directions), true) : new List<Ray>();
        for (int k = 0; k < rays.Count; k += 5)
            {
                var path = rays[k].path;
                for (int j = 1; j < path.Count; j++)
                {
                    var a = path[j - 1];
                    var b = path[j];
                    int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / (px * 0.5f)));
                    for (int q = 0; q <= steps; q++) Spot(Vector2.Lerp(a, b, q / (float)steps), 1, new Color(0.85f, 0.9f, 0.95f));
                }
            }
        for (int i = 0; i < isl.shore.line.Count; i++) Spot(isl.shore.line[i], 2, Ramp(traced ? s.traced[i] : s.today[i]));
        var toward = IslandShape.Compass(ShownToward);
        var mid = new Vector2(col * Tile + 22, row * Tile + 22);
        for (int q = -14; q <= 14; q++) pic.Set((int)(mid.x + toward.x * q), (int)(mid.y - toward.y * q), 1f, 1f, 1f);
        pic.Dot((int)(mid.x + toward.x * 14), (int)(mid.y - toward.y * 14), 3, 1f, 1f, 1f);
        for (int y = 0; y < Tile; y++) pic.Set(col * Tile, row * Tile + y, 0f, 0f, 0f);
        for (int x = 0; x < Tile; x++) pic.Set(col * Tile + x, row * Tile, 0f, 0f, 0f);
    }

    static double Spent() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    static string Pc(int a, int of) => of == 0 ? "-" : $"{100f * a / of:0}%";

    static float Median(List<float> v) => Quart(v, 0.5f);

    static float Quart(List<float> v, float q)
    {
        if (v.Count == 0) return 0f;
        var s = v.OrderBy(x => x).ToList();
        return s[Mathf.Clamp((int)(q * (s.Count - 1) + 0.5f), 0, s.Count - 1)];
    }
}
