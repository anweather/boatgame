// Experiment #1207 (T162): would a made island's coast read as real with its beaches in its bays, each bent into a half-heart bay behind its headland, and its cliffs on its points? dotnet run --project core/Experiments/E1207 -c Release -- <folder> [islands a world]
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static readonly int[] Worlds = { 1, 2, 3, 4, 5 };

    const double TimedAtLeast = 250;

    sealed class Island
    {
        public int world;
        public PlacedIsland placed;
        public IslandShape shape;
        public Vector2 wind;
        public Shore shore;
        public IslandShapeTrial game, placedOnly, heart;
    }

    sealed class Tally
    {
        public readonly int[] beaches = new int[3], beachShore = new int[3], cliffShore = new int[3], allShore = new int[3];
        public int islands, landings, landless, lostLanding, quirk;
        public readonly List<string> notes = new();
        public double ms;
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1207";
        int perWorld = args.Length > 1 ? int.Parse(args[1]) : 24;
        Directory.CreateDirectory(folder);
        var log = new StringWriter();
        void Say(string s)
        {
            Console.WriteLine(s);
            log.WriteLine(s);
        }
        var islands = Choose(perWorld);
        Say($"{islands.Count} islands from worlds {string.Join(", ", Worlds)} (no grown land), every kind and size the worlds roll; {islands.Count(i => i.shape.recipe.radius < IslandShapeTrial.SmallestRadius)} islets under {IslandShapeTrial.SmallestRadius:0} m kept as the game makes them (no bays to read)");
        var tallies = new Dictionary<CoastMode, Tally> { [CoastMode.Game] = new(), [CoastMode.Placed] = new(), [CoastMode.HalfHeart] = new() };
        float worstApart = 0f;
        var depthBefore = new List<float>();
        var depthAfter = new List<float>();
        var standBefore = new List<float>();
        var standAfter = new List<float>();
        var landChange = new List<float>();
        int foundBays = 0, madeBays = 0, gameLandMismatch = 0;
        double readMs = 0;
        var warm = islands[0];
        foreach (var mode in new[] { CoastMode.Game, CoastMode.Placed, CoastMode.HalfHeart })
        {
            var t = new IslandShapeTrial(warm.shape, mode, warm.wind);
            MakeMs(t.Height, warm.shape.recipe.Reach);
        }
        foreach (var isl in islands)
        {
            var r = isl.shape.recipe;
            worstApart = Mathf.Max(worstApart, Apart(isl));
            int gameLandings = IslandCheck.Landings(isl.shape).Count;
            double began = Spent();
            isl.shore = IslandShapeTrial.ReadShore(isl.shape);
            isl.placedOnly = new IslandShapeTrial(isl.shape, CoastMode.Placed, isl.wind, isl.shore);
            if (r.radius >= IslandShapeTrial.SmallestRadius) readMs += Spent() - began;
            isl.heart = new IslandShapeTrial(isl.shape, CoastMode.HalfHeart, isl.wind, isl.shore);
            isl.game = new IslandShapeTrial(isl.shape, CoastMode.Game, isl.wind);
            foreach (var b in isl.heart.bays) { if (b.found) foundBays++; else madeBays++; }
            int gameHere = 0;
            if (r.radius < IslandShapeTrial.SmallestRadius) continue;
            foreach (var m in new[] { isl.game, isl.placedOnly, isl.heart })
            {
                var t = tallies[m == isl.game ? CoastMode.Game : m == isl.placedOnly ? CoastMode.Placed : CoastMode.HalfHeart];
                t.islands++;
                foreach (var b in m.beachBearings) t.beaches[(int)isl.shore.KindOnBearing(b)]++;
                for (int b = 0; b < 360; b++)
                {
                    int k = (int)isl.shore.KindOnBearing(b);
                    t.allShore[k]++;
                    float beach = m.BeachOnBearing(b);
                    if (beach > 0.5f) t.beachShore[k]++;
                    else if (m.CliffOnBearing(b) * (1f - beach) > 0.5f) t.cliffShore[k]++;
                }
                int landings = IslandCheck.Landings(m.Height, p => m.GroundAt(p), r.Reach).Count;
                if (m == isl.game)
                {
                    gameHere = landings;
                    if (landings != gameLandings) gameLandMismatch++;
                }
                t.landings += landings;
                if (landings == 0)
                {
                    t.landless++;
                    int rays = 0;
                    for (int k = 0; k < 120; k++)
                        if (IslandCheck.Landable(m.Height, p => m.GroundAt(p), IslandShape.Compass(k * IslandCheck.BearingStep), r.Reach, out _)) rays++;
                    if (rays > 0) t.quirk++;
                    t.notes.Add($"    none by IslandCheck.Landings, {(m == isl.game ? CoastMode.Game : m == isl.placedOnly ? CoastMode.Placed : CoastMode.HalfHeart)}: world {isl.world} ({isl.placed.i}, {isl.placed.j}) {r.Line()}; yet {rays} of 120 rays are landable");
                }
                if (landings < gameHere) t.lostLanding++;
                t.ms += MakeMs(m.Height, r.Reach);
            }
            var own = new Shore(p => isl.heart.Inland(p, out _), r.OwnLandReach * 1.1f + 20f, IslandShapeTrial.Grid(r), IslandShapeTrial.Scale(r));
            foreach (var bay in isl.heart.bays)
            {
                standBefore.Add(isl.shore.StandOnBearing(bay.bearing));
                standAfter.Add(own.StandOnBearing(bay.bearing));
                float width = (bay.downdrift - bay.updrift).magnitude;
                depthBefore.Add(Depth(Between(isl.shore, bay), bay) / width);
                depthAfter.Add(Depth(bay.curve, bay) / width);
            }
            landChange.Add(Land(isl.heart.Height, r) / Mathf.Max(1f, Land(isl.game.Height, r)) - 1f);
        }
        Say($"the trial's copy of the game's ground against IslandShape.Natural: {worstApart:0.000} m apart at worst; its landings differ from IslandCheck.Landings(shape) on {gameLandMismatch} islands");
        Say($"shore read: a point stands out of the chord across its neighbours (scale 0.45 r, 30 to 150 m each side) by more than {Shore.PointFrom:0.00} of that past the island's mean, a bay as far in");
        Say($"the {tallies[CoastMode.Game].islands} islands from {IslandShapeTrial.SmallestRadius:0} m up:");
        foreach (var kv in tallies) Report(Say, kv.Key, kv.Value);
        Say($"bays: {foundBays} beaches put in bays the outline had, {madeBays} on the most hollow stretch left (no bay to spare)");
        Say($"half-heart: bay depth over width {Mean(depthBefore):0.00} as found, {Mean(depthAfter):0.00} bent (median {Median(depthBefore):0.00} to {Median(depthAfter):0.00}); the beach's middle stands {Mean(standBefore):0.00} to {Mean(standAfter):0.00} (negative is in a bay)");
        Say($"half-heart: land area {Mean(landChange) * 100f:+0.0;-0.0}% on average, worst {landChange.Min() * 100f:+0.0;-0.0}%");
        Say($"reading the shore and finding the bays: {readMs / tallies[CoastMode.Game].islands:0.0} ms an island");
        File.WriteAllText(Path.Combine(folder, "run.txt"), log.ToString().Replace("\r\n", "\n"));
        Pictures(folder, islands);
    }

    static List<Island> Choose(int perWorld)
    {
        var o = new List<Island>();
        foreach (int world in Worlds)
        {
            var belts = new WindBelts(world);
            var counts = new Dictionary<string, int>();
            int taken = 0;
            foreach (var p in IslandLayout.All(world).OrderBy(x => Seeded.Unit(world, x.key, 1207 + x.k)))
            {
                if (taken >= perWorld) break;
                if (p.recipe.Grown) continue;
                string key = p.recipe.form + " " + p.recipe.scale;
                counts.TryGetValue(key, out int c);
                if (c >= 1) continue;
                counts[key] = c + 1;
                var shape = IslandMaker.Fitted(p.recipe, out _);
                var w = belts.Wind(p.centre);
                o.Add(new Island { world = world, placed = p, shape = shape, wind = w.sqrMagnitude > 1e-6f ? w.normalized : Vector2.right });
                taken++;
            }
        }
        return o;
    }

    static float Apart(Island isl)
    {
        var t = new IslandShapeTrial(isl.shape, CoastMode.Game, isl.wind);
        float reach = isl.shape.recipe.OwnLandReach, worst = 0f;
        for (int j = 0; j <= 40; j++)
            for (int i = 0; i <= 40; i++)
            {
                var p = new Vector2(-reach + i * reach / 20f, -reach + j * reach / 20f);
                worst = Mathf.Max(worst, Mathf.Abs(t.Height(p) - isl.shape.Natural(p)));
            }
        return worst;
    }

    static List<Vector2> Between(Shore s, Bay bay)
    {
        var o = new List<Vector2>();
        for (int i = bay.from; i <= bay.to; i++) o.Add(s.line[s.Wrap(i)]);
        return o;
    }

    static float Depth(List<Vector2> line, Bay bay)
    {
        var a = bay.updrift;
        var u = (bay.downdrift - a).normalized;
        float most = 0f;
        foreach (var p in line) most = Mathf.Max(most, Mathf.Abs(u.x * (p - a).y - u.y * (p - a).x));
        return most;
    }

    static float Land(Func<Vector2, float> height, IslandRecipe r)
    {
        float reach = r.OwnLandReach * 1.1f + 20f, step = reach / 60f;
        int n = 0;
        for (int j = 0; j <= 120; j++)
            for (int i = 0; i <= 120; i++)
                if (height(new Vector2(-reach + i * step, -reach + j * step)) > 0f) n++;
        return n;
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

    static void Report(Action<string> say, CoastMode mode, Tally t)
    {
        string Share(int[] a) => $"{Pc(a[(int)ShoreKind.Point], a.Sum())} on points, {Pc(a[(int)ShoreKind.Straight], a.Sum())} straight, {Pc(a[(int)ShoreKind.Bay], a.Sum())} in bays";
        say($"{mode}:");
        say($"  beaches' middles: {Share(t.beaches)} ({t.beaches.Sum()} beaches)");
        say($"  beach shore:      {Share(t.beachShore)}");
        say($"  cliff shore:      {Share(t.cliffShore)}");
        say($"  the whole shore:  {Share(t.allShore)}");
        say($"  landings {t.landings} ({(float)t.landings / t.islands:0.00} an island), {t.landless} islands with none ({t.quirk} of them landable on some rays), {t.lostLanding} with fewer than the game's; making the heights (241 x 241) {t.ms / t.islands:0.0} ms an island");
        foreach (var n in t.notes) say(n);
    }

    static string Pc(int a, int of) => of == 0 ? "-" : $"{100f * a / of:0}%";

    static float Mean(List<float> v) => v.Count == 0 ? 0f : v.Average();

    static float Median(List<float> v)
    {
        if (v.Count == 0) return 0f;
        var s = v.OrderBy(x => x).ToList();
        return s[s.Count / 2];
    }

    const int Tile = 250;

    static void Pictures(string folder, List<Island> islands)
    {
        var shown = new List<Island>();
        var forms = new HashSet<string>();
        foreach (var isl in islands.Select((x, n) => (x, n: n - islands.FindIndex(y => y.world == x.world))).OrderBy(z => z.n).ThenBy(z => z.x.world).Select(z => z.x))
        {
            var r = isl.shape.recipe;
            if (r.scale == IslandScale.Islet || r.scale == IslandScale.Huge) continue;
            if (forms.Contains(r.form.ToString()) && shown.Count < 9) continue;
            forms.Add(r.form.ToString());
            shown.Add(isl);
            if (shown.Count == 12) break;
        }
        using var list = new StringWriter();
        for (int sheet = 0; sheet * 4 < shown.Count; sheet++)
        {
            var rows = shown.Skip(sheet * 4).Take(4).ToList();
            var pic = new Picture(Tile * 4, Tile * rows.Count);
            for (int row = 0; row < rows.Count; row++)
            {
                var isl = rows[row];
                Draw(pic, 0, row, isl, isl.game, true);
                Draw(pic, 1, row, isl, isl.game, false);
                Draw(pic, 2, row, isl, isl.placedOnly, false);
                Draw(pic, 3, row, isl, isl.heart, false);
                var r = isl.shape.recipe;
                list.WriteLine($"plan-{sheet + 1}.png row {row + 1}: world {isl.world} square ({isl.placed.i}, {isl.placed.j}), {r.Line()}; wind toward {IslandShape.Bearing(isl.wind):0} degrees");
            }
            pic.Save(Path.Combine(folder, $"plan-{sheet + 1}.png"));
        }
        var close = islands.Where(i => i.world > 1).Where(i => i.shape.recipe.scale >= IslandScale.Medium && i.heart.bays.Count(b => b.found) >= 2 && i.heart.bays.Any(b => b.shift.Max() > 15f)).Take(2).ToList();
        var big = new Picture(400 * 3, 400 * close.Count);
        for (int row = 0; row < close.Count; row++)
        {
            var isl = close[row];
            Draw(big, 0, row, isl, isl.game, false, 400);
            Draw(big, 1, row, isl, isl.placedOnly, false, 400);
            Draw(big, 2, row, isl, isl.heart, false, 400);
            list.WriteLine($"close.png row {row + 1}: world {isl.world} square ({isl.placed.i}, {isl.placed.j}), {isl.shape.recipe.Line()}; wind toward {IslandShape.Bearing(isl.wind):0} degrees");
        }
        big.Save(Path.Combine(folder, "close.png"));
        File.WriteAllText(Path.Combine(folder, "pictures.txt"), list.ToString().Replace("\r\n", "\n"));
    }

    static void Draw(Picture pic, int col, int row, Island isl, IslandShapeTrial m, bool read, int Tile = Tile)
    {
        var r = isl.shape.recipe;
        float half = r.OwnLandReach * 1.05f + 40f, px = 2f * half / Tile;
        var h = new float[Tile * Tile];
        var inl = new float[Tile * Tile];
        Vector2 At(int x, int y) => new Vector2(-half + (x + 0.5f) * px, half - (y + 0.5f) * px);
        for (int y = 0; y < Tile; y++)
            for (int x = 0; x < Tile; x++) h[y * Tile + x] = m.Height(At(x, y), out inl[y * Tile + x], out _);
        for (int y = 0; y < Tile; y++)
            for (int x = 0; x < Tile; x++)
            {
                float v = h[y * Tile + x];
                float gx = (h[y * Tile + Mathf.Min(x + 1, Tile - 1)] - h[y * Tile + Mathf.Max(x - 1, 0)]) / (2f * px);
                float gy = (h[Mathf.Max(y - 1, 0) * Tile + x] - h[Mathf.Min(y + 1, Tile - 1) * Tile + x]) / (2f * px);
                float slope = Mathf.Sqrt(gx * gx + gy * gy);
                var n = new Vector3(-gx, -gy, 1f).normalized;
                float shade = Mathf.Clamp01(0.55f + 0.6f * Vector3.Dot(n, new Vector3(-0.5f, 0.5f, 0.7f).normalized) - 0.25f);
                Color c;
                var p = At(x, y);
                if (v < 0f && inl[y * Tile + x] <= 0f)
                {
                    float d = Mathf.Clamp01(-v / 25f);
                    c = m.ReefAt(p, inl[y * Tile + x]) > 0.5f ? new Color(0.82f, 0.62f, 0.55f) : Color.Lerp(new Color(0.55f, 0.85f, 0.85f), new Color(0.08f, 0.2f, 0.42f), Mathf.Sqrt(d));
                    shade = 1f;
                }
                else
                {
                    float beach = m.BeachAt(p);
                    if (slope > IslandShape.CliffSlope) c = new Color(0.42f, 0.36f, 0.33f);
                    else if ((beach > 0.3f && v < 2.6f) || v < 0.9f) c = new Color(0.95f, 0.87f, 0.62f);
                    else
                    {
                        float f = v / Mathf.Max(r.peak, 1f);
                        c = f < 0.35f ? new Color(0.48f, 0.64f, 0.36f) : f < 0.7f ? new Color(0.36f, 0.52f, 0.3f) : new Color(0.56f, 0.52f, 0.44f);
                    }
                }
                if (read) c = Color.Lerp(c, Color.white, 0.5f);
                pic.Set(col * Tile + x, row * Tile + y, c.r * shade, c.g * shade, c.b * shade);
            }
        if (read)
        {
            for (int i = 0; i < isl.shore.line.Count; i++)
            {
                var k = isl.shore.KindAt(i);
                var c = k == ShoreKind.Point ? new Color(0.85f, 0.1f, 0.1f) : k == ShoreKind.Bay ? new Color(0.1f, 0.25f, 0.95f) : new Color(0.35f, 0.35f, 0.35f);
                Plot(pic, col, row, isl.shore.line[i], half, px, 1, c, Tile);
            }
            foreach (var b in m.beachBearings)
                Plot(pic, col, row, isl.shore.line[isl.shore.onBearing[Mathf.FloorToInt(Mathf.Repeat(b, 360f)) % 360]], half, px, 4, new Color(1f, 0.8f, 0f), Tile);
        }
        var mid = new Vector2(col * Tile + 18, row * Tile + 18);
        for (int s = -12; s <= 12; s++) pic.Set((int)(mid.x + isl.wind.x * s), (int)(mid.y - isl.wind.y * s), 1f, 1f, 1f);
        pic.Dot((int)(mid.x + isl.wind.x * 12), (int)(mid.y - isl.wind.y * 12), 2, 1f, 1f, 1f);
        for (int y = 0; y < Tile; y++) pic.Set(col * Tile, row * Tile + y, 0f, 0f, 0f);
        for (int x = 0; x < Tile; x++) pic.Set(col * Tile + x, row * Tile, 0f, 0f, 0f);
    }

    static void Plot(Picture pic, int col, int row, Vector2 p, float half, float px, int r, Color c, int Tile)
    {
        int x = (int)((p.x + half) / px), y = (int)((half - p.y) / px);
        if (x < 0 || y < 0 || x >= Tile || y >= Tile) return;
        if (r <= 1) pic.Set(col * Tile + x, row * Tile + y, c.r, c.g, c.b);
        else pic.Dot(col * Tile + x, row * Tile + y, r, c.r, c.g, c.b);
    }
}
