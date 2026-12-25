// Experiment #1208 (T162): would a sand spit trailing off a made island's downwind point, and a sandbar tying a twin island's two lobes, tell a crew where the lee and the shallows are? dotnet run --project core/Experiments/E1208 -c Release -- <folder> [islands a world]
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static readonly int[] Worlds = { 1, 2, 3, 4, 5 };
    public const float Pale = -3f, LargestRadius = 300f;

    const double TimedAtLeast = 250;

    sealed class Island
    {
        public int world;
        public PlacedIsland placed;
        public IslandShape shape;
        public Vector2 wind;
        public SpitTrial trial;
        public float from;
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1208";
        int perWorld = args.Length > 1 ? int.Parse(args[1]) : 30;
        Directory.CreateDirectory(folder);
        var log = new StringWriter();
        void Say(string s)
        {
            Console.WriteLine(s);
            log.WriteLine(s);
        }
        var small = new List<Island>();
        var twins = new List<Island>();
        int pairs = 0, placedAll = 0;
        foreach (int world in Worlds)
        {
            var belts = new WindBelts(world);
            var all = IslandLayout.All(world).Where(p => !p.recipe.Grown).ToList();
            placedAll += all.Count;
            pairs += ClosePairs(all);
            int taken = 0, twinsTaken = 0;
            foreach (var p in all.OrderBy(x => Seeded.Unit(world, x.key, 1208 + x.k)))
            {
                bool twin = p.recipe.form == Landform.Twins && twinsTaken < 6;
                bool want = p.recipe.radius <= LargestRadius && taken < perWorld;
                if (!twin && !want) continue;
                var shape = IslandMaker.Fitted(p.recipe, out _);
                var w = belts.Wind(p.centre);
                var isl = new Island { world = world, placed = p, shape = shape, wind = w.sqrMagnitude > 1e-6f ? w.normalized : Vector2.right };
                isl.trial = new SpitTrial(shape, isl.wind, true, true);
                isl.from = shape.recipe.Reach + (isl.trial.spit?.length ?? 0f) + SpitTrial.Margin;
                if (want)
                {
                    small.Add(isl);
                    taken++;
                }
                if (twin && shape.recipe.form == Landform.Twins)
                {
                    twins.Add(isl);
                    twinsTaken++;
                }
            }
        }
        Say($"{small.Count} islands of {LargestRadius:0} m or less across and {twins.Count} twin islands, from worlds {string.Join(", ", Worlds)} (no grown land); the wind is the belt's at each island's place");
        var spits = small.Where(i => i.trial.spit != null).ToList();
        Say($"spits: {spits.Count} of {small.Count} islands have a low shore within {SpitTrial.LeeLook:0} degrees of downwind and get one; {small.Count - spits.Count} do not ({string.Join(", ", small.Where(i => i.trial.spit == null).GroupBy(i => i.trial.why).Select(g => $"{g.Count()} {g.Key}"))})");
        foreach (var scale in new[] { IslandScale.Islet, IslandScale.Small, IslandScale.Medium })
        {
            var of = small.Where(i => i.shape.recipe.scale == scale).ToList();
            if (of.Count > 0) Say($"  {scale}: {of.Count(i => i.trial.spit != null)} of {of.Count}");
        }
        if (spits.Count > 0) Say($"  spit length {spits.Average(i => i.trial.spit.length):0} m on average ({spits.Min(i => i.trial.spit.length):0} to {spits.Max(i => i.trial.spit.length):0})");
        var errGame = new List<float>();
        var errSpit = new List<float>();
        var added = new List<float>();
        foreach (var isl in spits)
        {
            PaleWater(isl, out float gameBearing, out float trialBearing, out float addedShare);
            float down = IslandShape.Bearing(isl.wind);
            errGame.Add(Mathf.Abs(Mathf.DeltaAngle(gameBearing, down)));
            errSpit.Add(Mathf.Abs(Mathf.DeltaAngle(trialBearing, down)));
            added.Add(addedShare);
        }
        if (spits.Count > 0)
        {
            Say($"the pale water (shallower than {-Pale:0} m) as a pointer: the bearing from the island's middle to the middle of its pale water, against downwind");
            Say($"  today:      {errGame.Average():0} degrees off on average, within 30 degrees on {Pc(errGame.Count(e => e <= 30f), errGame.Count)} of the islands");
            Say($"  with spits: {errSpit.Average():0} degrees off on average, within 30 degrees on {Pc(errSpit.Count(e => e <= 30f), errSpit.Count)}");
            Say($"  the spit adds pale water {added.Average() * 100f:0}% of the island's own pale water on average ({added.Min() * 100f:0}% to {added.Max() * 100f:0}%)");
        }
        Landings(Say, "spits", spits);
        var barred = twins.Where(i => i.trial.bar != null).ToList();
        Say($"bars: {twins.Count} twin islands, {barred.Count} with water between their lobes (the rest are joined already) get a bar; the bar's middle at {(barred.Count > 0 ? barred.Average(i => i.trial.bar.top[12]) : 0f):0.00} m on average, {barred.Count(i => i.trial.bar.top[12] < 0f)} of them under water at the middle");
        Landings(Say, "bars", barred);
        Say($"close pairs of placed islands (the water between them under twice the smaller one's radius): {pairs} in {placedAll} islands of the five worlds");
        var warm = small[0];
        MakeMs(warm.shape.Height, warm.from);
        MakeMs(warm.trial.Height, warm.from);
        double game = 0, trial = 0;
        foreach (var isl in spits.Concat(barred))
        {
            game += MakeMs(isl.shape.Height, isl.from);
            trial += MakeMs(isl.trial.Height, isl.from);
        }
        int timed = spits.Count + barred.Count;
        Say($"making the heights (241 x 241 over the same square): {game / timed:0.0} ms an island today, {trial / timed:0.0} ms with the spit or bar ({(trial / game - 1) * 100:+0;-0}%)");
        File.WriteAllText(Path.Combine(folder, "run.txt"), log.ToString().Replace("\r\n", "\n"));
        Pictures(folder, spits, barred);
    }

    static int ClosePairs(List<PlacedIsland> all)
    {
        int n = 0;
        for (int a = 0; a < all.Count; a++)
            for (int b = a + 1; b < all.Count; b++)
            {
                float ra = all[a].recipe.radius * Mathf.Sqrt(all[a].recipe.stretch), rb = all[b].recipe.radius * Mathf.Sqrt(all[b].recipe.stretch);
                float gap = World.Distance(all[a].centre, all[b].centre) - ra - rb;
                if (gap < 2f * Mathf.Min(ra, rb)) n++;
            }
        return n;
    }

    static void PaleWater(Island isl, out float gameBearing, out float trialBearing, out float addedShare)
    {
        float reach = isl.from, step = reach / 100f;
        Vector2 game = Vector2.zero, trial = Vector2.zero;
        int gameN = 0, trialN = 0;
        for (int j = 0; j <= 200; j++)
            for (int i = 0; i <= 200; i++)
            {
                var p = new Vector2(-reach + i * step, -reach + j * step);
                float h = isl.shape.Height(p), t = SpitTrial.Joined(h, isl.trial.Laid(p));
                if (h < 0f && h >= Pale) { game += p; gameN++; }
                if (t < 0f && t >= Pale) { trial += p; trialN++; }
            }
        gameBearing = IslandShape.Bearing(game / Mathf.Max(gameN, 1));
        trialBearing = IslandShape.Bearing(trial / Mathf.Max(trialN, 1));
        addedShare = (float)(trialN - gameN) / Mathf.Max(gameN, 1);
    }

    static void Landings(Action<string> say, string what, List<Island> islands)
    {
        int before = 0, after = 0, lost = 0, none = 0, gaps = 0, gapsKept = 0;
        var notes = new List<string>();
        foreach (var isl in islands)
        {
            var shape = isl.shape;
            var t = isl.trial;
            var b = IslandCheck.Landings(shape.Height, p => shape.GroundAt(p), isl.from);
            var a = IslandCheck.Landings(t.Height, p => t.GroundAt(p), isl.from);
            before += b.Count;
            after += a.Count;
            if (a.Count == 0)
            {
                none++;
                int rays = 0, raysBefore = 0;
                for (int k = 0; k < 120; k++)
                {
                    var way = IslandShape.Compass(k * IslandCheck.BearingStep);
                    if (IslandCheck.Landable(t.Height, p => t.GroundAt(p), way, isl.from, out _)) rays++;
                    if (IslandCheck.Landable(shape.Height, p => shape.GroundAt(p), way, isl.from, out _)) raysBefore++;
                }
                notes.Add($"    none left: world {isl.world} ({isl.placed.i}, {isl.placed.j}) {shape.recipe.Line()}; landable rays {raysBefore} of 120 before, {rays} after; landings before at {string.Join(", ", b.Select(l => $"{l.bearing:0} ({l.arc:0} wide)"))}; downwind {IslandShape.Bearing(isl.wind):0}");
            }
            foreach (var l in b)
                if (!a.Any(x => Mathf.Abs(Mathf.DeltaAngle(x.bearing, l.bearing)) <= Mathf.Max(l.arc, x.arc) * 0.5f + 3f)) lost++;
            if (shape.recipe.reef != ReefKind.None)
            {
                var way = IslandShape.Compass(shape.beachBearings[0]);
                if (IslandCheck.Landable(shape.Height, p => shape.GroundAt(p), way, isl.from, out _))
                {
                    gaps++;
                    if (IslandCheck.Landable(t.Height, p => t.GroundAt(p), way, isl.from, out _)) gapsKept++;
                }
            }
        }
        say($"  landings with {what}: {before} before, {after} after; {lost} landings gone, {none} islands left with none; the reef's gap: {gapsKept} of {gaps} still a way in");
        foreach (var n in notes) say(n);
    }

    static double Spent() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    static double MakeMs(Func<Vector2, float> height, float reach)
    {
        double best = double.MaxValue;
        int cells = IslandDraft.MostCells;
        float step = 2f * reach / (cells - 1);
        float sink = 0f;
        for (int run = 0; run < 2; run++)
        {
            double from = Spent();
            int reps = 0;
            do
            {
                for (int j = 0; j < cells; j++)
                    for (int i = 0; i < cells; i++) sink += height(new Vector2(-reach + i * step, -reach + j * step));
                reps++;
            }
            while (Spent() - from < TimedAtLeast);
            best = Math.Min(best, (Spent() - from) / reps);
        }
        return best + (sink == float.MaxValue ? 1 : 0);
    }

    static string Pc(int a, int of) => of == 0 ? "-" : $"{100f * a / of:0}%";

    const int Tile = 250;

    static void Pictures(string folder, List<Island> spits, List<Island> barred)
    {
        using var list = new StringWriter();
        var shown = spits.Select((x, n) => (x, n: n - spits.FindIndex(y => y.world == x.world))).OrderBy(z => z.n).ThenBy(z => z.x.world).Select(z => z.x).Take(10).ToList();
        for (int sheet = 0; sheet * 5 < shown.Count; sheet++)
        {
            var rows = shown.Skip(sheet * 5).Take(5).ToList();
            var pic = new Picture(Tile * 2, Tile * rows.Count);
            for (int row = 0; row < rows.Count; row++)
            {
                Draw(pic, 0, row, rows[row], false);
                Draw(pic, 1, row, rows[row], true);
                var r = rows[row].shape.recipe;
                list.WriteLine($"spits-{sheet + 1}.png row {row + 1}: world {rows[row].world} square ({rows[row].placed.i}, {rows[row].placed.j}), {r.Line()}; wind toward {IslandShape.Bearing(rows[row].wind):0} degrees; spit {rows[row].trial.spit.length:0} m");
            }
            pic.Save(Path.Combine(folder, $"spits-{sheet + 1}.png"));
        }
        var near = shown.Where(i => i.shape.recipe.scale != IslandScale.Islet).OrderByDescending(i => i.trial.spit.length / i.shape.recipe.radius).Take(3).ToList();
        var big = new Picture(400 * 2, 400 * near.Count);
        for (int row = 0; row < near.Count; row++)
        {
            Draw(big, 0, row, near[row], false, 400, true);
            Draw(big, 1, row, near[row], true, 400, true);
            var r = near[row].shape.recipe;
            list.WriteLine($"close.png row {row + 1}: world {near[row].world} square ({near[row].placed.i}, {near[row].placed.j}), {r.Line()}; wind toward {IslandShape.Bearing(near[row].wind):0} degrees; spit {near[row].trial.spit.length:0} m, {2f * (near[row].trial.spit.length * 0.9f + 60f):0} m across the picture");
        }
        big.Save(Path.Combine(folder, "close.png"));
        var bars = barred.Take(4).ToList();
        if (bars.Count > 0)
        {
            var pic = new Picture(Tile * 2, Tile * bars.Count);
            for (int row = 0; row < bars.Count; row++)
            {
                Draw(pic, 0, row, bars[row], false);
                Draw(pic, 1, row, bars[row], true);
                var r = bars[row].shape.recipe;
                list.WriteLine($"bars.png row {row + 1}: world {bars[row].world} square ({bars[row].placed.i}, {bars[row].placed.j}), {r.Line()}; wind toward {IslandShape.Bearing(bars[row].wind):0} degrees; bar's middle {bars[row].trial.bar.top[12]:0.00} m");
            }
            pic.Save(Path.Combine(folder, "bars.png"));
        }
        File.WriteAllText(Path.Combine(folder, "pictures.txt"), list.ToString().Replace("\r\n", "\n"));
    }

    static void Draw(Picture pic, int col, int row, Island isl, bool laid, int Tile = Tile, bool close = false)
    {
        var r = isl.shape.recipe;
        float half = r.OwnLandReach * 1.05f + 40f;
        if (isl.trial.spit != null) half = Mathf.Max(half, isl.trial.lee.magnitude + isl.trial.spit.length + 40f);
        var middle = Vector2.zero;
        if (close)
        {
            middle = isl.trial.lee + isl.wind * isl.trial.spit.length * 0.4f;
            half = isl.trial.spit.length * 0.9f + 60f;
        }
        float px = 2f * half / Tile;
        var h = new float[Tile * Tile];
        var sand = new bool[Tile * Tile];
        Vector2 At(int x, int y) => middle + new Vector2(-half + (x + 0.5f) * px, half - (y + 0.5f) * px);
        for (int y = 0; y < Tile; y++)
            for (int x = 0; x < Tile; x++)
            {
                var p = At(x, y);
                float own = isl.shape.Height(p), put = laid ? isl.trial.Laid(p) : float.NegativeInfinity;
                h[y * Tile + x] = laid ? SpitTrial.Joined(own, put) : own;
                sand[y * Tile + x] = put > own || (laid && own < 1.2f && SpitTrial.Joined(own, put) > own + 0.01f && SpitTrial.Joined(own, put) >= 0f);
            }
        for (int y = 0; y < Tile; y++)
            for (int x = 0; x < Tile; x++)
            {
                float v = h[y * Tile + x];
                var p = At(x, y);
                float gx = (h[y * Tile + Mathf.Min(x + 1, Tile - 1)] - h[y * Tile + Mathf.Max(x - 1, 0)]) / (2f * px);
                float gy = (h[Mathf.Max(y - 1, 0) * Tile + x] - h[Mathf.Min(y + 1, Tile - 1) * Tile + x]) / (2f * px);
                float slope = Mathf.Sqrt(gx * gx + gy * gy);
                var n = new Vector3(-gx, -gy, 1f).normalized;
                float shade = Mathf.Clamp01(0.3f + 0.6f * Vector3.Dot(n, new Vector3(-0.5f, 0.5f, 0.7f).normalized));
                Color c;
                if (v < 0f)
                {
                    float d = Mathf.Clamp01(-v / 25f);
                    isl.shape.Height(p, out float inland, out _);
                    c = !sand[y * Tile + x] && isl.shape.ReefAt(p, inland) > 0.5f ? new Color(0.82f, 0.62f, 0.55f) : Color.Lerp(new Color(0.55f, 0.85f, 0.85f), new Color(0.08f, 0.2f, 0.42f), Mathf.Sqrt(d));
                    shade = 1f;
                }
                else if (sand[y * Tile + x]) c = new Color(0.95f, 0.87f, 0.62f);
                else
                {
                    float beach = isl.shape.BeachAt(p);
                    if (slope > IslandShape.CliffSlope) c = new Color(0.42f, 0.36f, 0.33f);
                    else if ((beach > 0.3f && v < 2.6f) || v < 0.9f) c = new Color(0.95f, 0.87f, 0.62f);
                    else
                    {
                        float f = v / Mathf.Max(r.peak, 1f);
                        c = f < 0.35f ? new Color(0.48f, 0.64f, 0.36f) : f < 0.7f ? new Color(0.36f, 0.52f, 0.3f) : new Color(0.56f, 0.52f, 0.44f);
                    }
                }
                pic.Set(col * Tile + x, row * Tile + y, c.r * shade, c.g * shade, c.b * shade);
            }
        var mid = new Vector2(col * Tile + 18, row * Tile + 18);
        for (int s = -12; s <= 12; s++) pic.Set((int)(mid.x + isl.wind.x * s), (int)(mid.y - isl.wind.y * s), 1f, 1f, 1f);
        pic.Dot((int)(mid.x + isl.wind.x * 12), (int)(mid.y - isl.wind.y * 12), 2, 1f, 1f, 1f);
        for (int y = 0; y < Tile; y++) pic.Set(col * Tile, row * Tile + y, 0f, 0f, 0f);
        for (int x = 0; x < Tile; x++) pic.Set(col * Tile + x, row * Tile, 0f, 0f, 0f);
    }
}
