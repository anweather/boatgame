// The islands' sizes, measured (#935): `sizes survey <from> <to> [each]` tables the classes of island over seeds, their land, breadth, shore and how long each takes to walk across and round, the cities' islands, the share in archipelagos and what a sailor sees on the way between places; `sizes cost <seed> <count>` times and weighs the making of a world's largest islands and its cities'; `sizes sound <from> <to>` checks every broad and vast island's landings, rivers, anchorage, sites and ways; `sizes ways <from> <to>` measures the way by sea from home to the nearest city; `sizes one <out.png> <biome> <seed> <class>` draws one; `sizes chart <seed> <out.png>` draws a world from above at one scale; `sizes sheet <out.png> [seeds]` draws the largest of each class from above, shaded, and in profile from the sea at one scale beside the home island.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class SizesTool
{
    public const float WalkMetresASecond = 1.5f, SailMetresASecond = 3f, LookEvery = 1000f, DeckEye = 2.5f, StandingEye = 1.7f;

    public static int Run(string[] args)
    {
        switch (args.Length > 1 ? args[1] : "")
        {
            case "survey":
                Survey(int.Parse(args[2]), int.Parse(args[3]), args.Length > 4 ? int.Parse(args[4]) : 1);
                return 0;
            case "cost":
                Cost(int.Parse(args[2]), int.Parse(args[3]));
                return 0;
            case "ways":
                Ways(int.Parse(args[2]), int.Parse(args[3]));
                return 0;
            case "sound":
                Sound(int.Parse(args[2]), int.Parse(args[3]));
                return 0;
            case "one":
                One(args[2], IslandRecipe.Of(Biomes.Find(args[3]), int.Parse(args[4]), Enum.Parse<IslandScale>(args[5])));
                return 0;
            case "chart":
                Chart(int.Parse(args[2]), args[3]);
                return 0;
            case "sheet":
                Sheet(args[2], args.Skip(3).Select(int.Parse).DefaultIfEmpty(1).ToArray());
                return 0;
        }
        Console.WriteLine("sizes survey|cost|sound|ways|chart|sheet|one ...");
        return 1;
    }

    public sealed class Measured
    {
        public float land, breadth, shore, highest, seaUnseen;
        public int hills, landings;
    }

    static (List<PlacedIsland> placed, WorldSites sites) WorldOf(int seed)
    {
        var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
        return (placed, WorldSites.Make(seed, placed));
    }

    public static Measured Measure(IslandShape shape, int cells = 140)
    {
        var r = shape.recipe;
        float reach = r.LandReach + 20f, step = 2f * reach / (cells - 1);
        var h = new float[cells * cells];
        for (int j = 0; j < cells; j++)
            for (int i = 0; i < cells; i++) h[j * cells + i] = shape.Natural(new Vector2(-reach + i * step, -reach + j * step));
        var m = new Measured();
        var land = new List<Vector2>();
        int edges = 0;
        for (int j = 1; j < cells - 1; j++)
            for (int i = 1; i < cells - 1; i++)
            {
                int c = j * cells + i;
                if (h[c] <= 0f) continue;
                m.land += step * step;
                m.highest = Mathf.Max(m.highest, h[c]);
                int open = (h[c - 1] <= 0f ? 1 : 0) + (h[c + 1] <= 0f ? 1 : 0) + (h[c - cells] <= 0f ? 1 : 0) + (h[c + cells] <= 0f ? 1 : 0);
                edges += open;
                if (open > 0) land.Add(new Vector2(i * step, j * step));
            }
        m.hills = Hills(h, cells);
        m.shore = edges * step * 0.785f;
        for (int a = 0; a < 36; a++)
        {
            var d = new Vector2(Mathf.Cos(a * Mathf.PI / 36f), Mathf.Sin(a * Mathf.PI / 36f));
            float lo = float.MaxValue, hi = float.MinValue;
            foreach (var p in land)
            {
                float t = Vector2.Dot(p, d);
                lo = Mathf.Min(lo, t);
                hi = Mathf.Max(hi, t);
            }
            if (hi > lo) m.breadth = Mathf.Max(m.breadth, hi - lo);
        }
        int all = 0, unseen = 0;
        for (int j = 2; j < cells - 2; j += 3)
            for (int i = 2; i < cells - 2; i += 3)
            {
                if (h[j * cells + i] <= 0f) continue;
                all++;
                if (!SeesTheSea(h, cells, step, i, j)) unseen++;
            }
        m.seaUnseen = all > 0 ? unseen / (float)all : 0f;
        return m;
    }

    public const float HillStands = 12f;

    static int Hills(float[] h, int n)
    {
        var order = Enumerable.Range(0, h.Length).Where(c => h[c] > 0f).OrderByDescending(c => h[c]).ToArray();
        var up = new int[h.Length];
        for (int c = 0; c < up.Length; c++) up[c] = -1;
        int Top(int c)
        {
            while (up[c] != c) c = up[c] = up[up[c]];
            return c;
        }
        int hills = 0;
        foreach (int c in order)
        {
            up[c] = c;
            int i = c % n, j = c / n;
            for (int k = 0; k < 8; k++)
            {
                int x = i + (k % 3 - 1), y = j + (k / 3 - 1);
                if (k >= 4)
                {
                    int m = k + 1;
                    x = i + (m % 3 - 1);
                    y = j + (m / 3 - 1);
                }
                if (x < 0 || y < 0 || x >= n || y >= n || up[y * n + x] < 0) continue;
                int a = Top(c), b = Top(y * n + x);
                if (a == b) continue;
                if (h[a] < h[b]) (a, b) = (b, a);
                if (h[b] - h[c] >= HillStands) hills++;
                up[b] = a;
            }
        }
        foreach (int c in order)
            if (up[c] == c && h[c] >= HillStands) hills++;
        return hills;
    }

    static bool SeesTheSea(float[] h, int n, float step, int i, int j)
    {
        float eye = h[j * n + i] + StandingEye;
        for (int a = 0; a < 48; a++)
        {
            float dx = Mathf.Cos(a * Mathf.PI / 24f), dy = Mathf.Sin(a * Mathf.PI / 24f), steepest = float.MinValue;
            for (int t = 1; ; t++)
            {
                int x = Mathf.RoundToInt(i + dx * t), y = Mathf.RoundToInt(j + dy * t);
                if (x < 0 || y < 0 || x >= n || y >= n) break;
                float g = h[y * n + x], s = (Mathf.Max(g, 0f) - eye) / (t * step);
                if (g <= 0f && s > steepest) return true;
                steepest = Mathf.Max(steepest, s);
            }
        }
        return false;
    }

    static string Hours(float metres, float speed) => metres / speed < 5400f ? $"{metres / speed / 60f:0} min" : $"{metres / speed / 3600f:0.0} h";

    static float Mid(IEnumerable<float> all)
    {
        var s = all.OrderBy(x => x).ToList();
        return s.Count == 0 ? 0f : s[s.Count / 2];
    }

    static void Survey(int from, int to, int each)
    {
        var classes = new Dictionary<IslandScale, List<(IslandRecipe r, Measured m)>>();
        var lines = new List<string>();
        var legs = new List<Leg>();
        int inArchipelago = 0, islands = 0;
        double archipelagoLand = 0, allLand = 0;
        var gate = new object();
        Parallel.For(from, to + 1, seed =>
        {
            var (placed, ws) = WorldOf(seed);
            var mine = new List<(PlacedIsland p, IslandRecipe r, Measured m)>();
            foreach (var p in placed)
            {
                bool city = ws.cityKeys.Contains(p.key), measured = city || Seeded.Plan(p.key, 5) * each < 1f || p.recipe.OwnEstimatedLand > 2500000f;
                var shape = measured ? IslandMaker.Fitted(p.recipe, out _) : null;
                mine.Add((p, shape?.recipe ?? p.recipe, measured ? Measure(shape, city || p.recipe.OwnEstimatedLand > 1000000f ? 200 : 90) : null));
            }
            var found = Legs(seed, placed, ws);
            var o = new StringBuilder();
            foreach (var key in ws.cityKeys)
            {
                var (p, r, m) = mine.First(x => x.p.key == key);
                o.Append($"| {seed} | {ws.NameOf(key)} | {ws.ThemeOf(key).id} | {World.Distance(p.centre, World.HomeCentre) / 1000f:0.0} | {m.land / 1e4f:0} | {m.breadth:0} | {m.hills} | {100f * m.seaUnseen:0}% | {Hours(m.shore, WalkMetresASecond)} |\n");
            }
            lock (gate)
            {
                foreach (var (p, r, m) in mine)
                {
                    float land = m?.land ?? r.EstimatedLand;
                    islands++;
                    allLand += land;
                    if (p.sea == Seascape.Archipelago)
                    {
                        inArchipelago++;
                        archipelagoLand += land;
                    }
                    if (ws.cityKeys.Contains(p.key)) continue;
                    if (!classes.TryGetValue(r.scale, out var list)) classes[r.scale] = list = new List<(IslandRecipe, Measured)>();
                    list.Add((r, m));
                }
                lines.Add(o.ToString());
                legs.AddRange(found);
            }
        });
        int seeds = to - from + 1;
        Console.WriteLine($"seeds {from} to {to}: {islands / (float)seeds:0} islands a world, {allLand / 1e6 / seeds:0.0} km2 of land; in archipelagos {100f * inArchipelago / islands:0}% of the islands, {100 * archipelagoLand / allLand:0}% of the land");
        Console.WriteLine("| class | a world | share of islands | share of land | land ha: least, middle, most | breadth m | walk across | walk round | hills | sea not in sight |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|");
        double sum = classes.Values.Sum(l => l.Sum(x => (double)(x.m?.land ?? x.r.EstimatedLand)));
        int count = classes.Values.Sum(l => l.Count);
        foreach (var kv in classes.OrderBy(k => k.Key))
        {
            var m = kv.Value.Where(x => x.m != null).Select(x => x.m).ToList();
            var land = m.Select(x => x.land / 1e4f).ToList();
            float across = Mid(m.Select(x => x.breadth)), round = Mid(m.Select(x => x.shore));
            Console.WriteLine($"| {kv.Key} | {kv.Value.Count / (float)seeds:0.0} | {100f * kv.Value.Count / count:0}% | {100 * kv.Value.Sum(x => (double)(x.m?.land ?? x.r.EstimatedLand)) / sum:0}% | {land.Min():0.0}, {Mid(land):0.0}, {land.Max():0.0} | {across:0} | {Hours(across, WalkMetresASecond)} | {Hours(round, WalkMetresASecond)} | {Mid(m.Select(x => (float)x.hills)):0} | {100f * Mid(m.Select(x => x.seaUnseen)):0}% |");
        }
        Console.WriteLine();
        Console.WriteLine("| seed | city | kind | km from home | land ha | breadth m | hills | sea not in sight | walk round |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|");
        foreach (var l in lines.OrderBy(l => int.Parse(l.Split('|')[1]))) Console.Write(l);
        Console.WriteLine();
        SayLegs(legs, seeds);
    }

    sealed class Leg
    {
        public float metres, inArchipelago, home;
        public readonly List<(int seen, float widest, bool big)> looks = new();
    }

    static List<Leg> Legs(int seed, List<PlacedIsland> placed, WorldSites ws)
    {
        var spots = Horizon.Spots(placed);
        var found = new List<Leg>();
        var places = placed.Where(p => ws.GrantOf(p) != SiteGrant.None).ToList();
        foreach (var a in places)
            foreach (var b in places.Where(b => b != a).OrderBy(b => World.Distance(a.centre, b.centre)).Take(3))
                if (a.key < b.key) found.Add(LegOf(seed, a.centre, World.Near(b.centre, a.centre), placed, spots, a, b));
        return found;
    }

    static Leg LegOf(int seed, Vector2 a, Vector2 b, List<PlacedIsland> placed, List<Horizon.Spot> spots, PlacedIsland from, PlacedIsland to)
    {
        var leg = new Leg { metres = (b - a).magnitude };
        var way = (b - a) / leg.metres;
        for (float t = LookEvery * 0.5f; t < leg.metres; t += LookEvery)
        {
            var at = World.Wrap(a + way * t);
            int i = Mathf.FloorToInt(at.x / IslandRecipe.Square + 0.5f), j = Mathf.FloorToInt(at.y / IslandRecipe.Square + 0.5f);
            if (IslandLayout.SeaOf(seed, i, j) == Seascape.Archipelago) leg.inArchipelago += LookEvery;
            int seen = Horizon.Seen(spots, at, DeckEye, Air.ClearReach);
            float widest = 0f;
            foreach (var s in spots)
            {
                float d = World.Distance(at, s.at);
                if (d < s.width * 0.5f) continue;
                if (d < 20000f) widest = Mathf.Max(widest, 2f * Mathf.Atan2(s.width * 0.5f, d) * Mathf.Rad2Deg);
            }
            leg.looks.Add((seen, widest, widest > 20f));
        }
        return leg;
    }

    static void SayLegs(List<Leg> legs, int seeds)
    {
        var looks = legs.SelectMany(l => l.looks).ToList();
        float sailed = legs.Sum(l => l.metres);
        var seen = looks.Select(l => l.seen).OrderBy(x => x).ToList();
        Console.WriteLine($"On the way between places (each great site and city to its three nearest, {legs.Count / (float)seeds:0} legs a world, the middle one {Mid(legs.Select(l => l.metres)) / 1000f:0.0} km, {Hours(Mid(legs.Select(l => l.metres)), SailMetresASecond)} at {SailMetresASecond} m/s):");
        Console.WriteLine($"  {100f * legs.Sum(l => l.inArchipelago) / sailed:0}% of the way is through archipelagos; islands in sight from the deck in clear air: middle {seen[seen.Count / 2]}, a tenth of the time {seen[seen.Count / 10]} or fewer, a tenth {seen[seen.Count * 9 / 10]} or more");
        Console.WriteLine($"  the widest island in sight fills {Mid(looks.Select(l => l.widest)):0} degrees of the horizon in the middle look, {looks.Select(l => l.widest).OrderBy(x => x).ElementAt(looks.Count * 9 / 10):0} in the widest tenth; {100f * looks.Count(l => l.big) / looks.Count:0}% of the way has one over 20 degrees");
    }

    static (double seconds, double mb) Take(Action step)
    {
        long before = GC.GetAllocatedBytesForCurrentThread();
        var clock = Stopwatch.StartNew();
        step();
        return (clock.Elapsed.TotalSeconds, (GC.GetAllocatedBytesForCurrentThread() - before) / 1048576.0);
    }

    static void Cost(int seed, int count)
    {
        var (placed, ws) = WorldOf(seed);
        var wanted = placed.Where(p => !ws.cityKeys.Contains(p.key)).OrderByDescending(p => p.recipe.EstimatedLand).Take(count).Concat(placed.Where(p => ws.cityKeys.Contains(p.key))).ToList();
        var warm = IslandMaker.Fitted(wanted[0].recipe, out _);
        IslandMaker.Settle(warm, SiteGrant.Great);
        Console.WriteLine("| island | land ha | half m | grid | shape s | coarse s | sites s | ground s | whole s | ground held MB | made MB |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|");
        foreach (var p in wanted)
        {
            IslandShape shape = null;
            IslandSites sites = null;
            MadeGround ground = null;
            var s = Take(() => shape = IslandMaker.Fitted(p.recipe, out _));
            var c = Take(() => MadeIslands.CoarseOf(p, shape));
            var t = Take(() => sites = IslandMaker.Settle(shape, ws.GrantOf(p), ws.OrderOf(p)));
            var plan = MadeIslands.Outline(p);
            plan.outline = false;
            int n = plan.GridPoints(out float step);
            var g = Take(() =>
            {
                ground = new MadeGround(shape, plan.half, step);
                ground.Warm();
            });
            Console.WriteLine($"| {(ws.ThemeOf(p)?.id ?? p.recipe.scale.ToString())} {p.recipe.biome.id} | {p.recipe.EstimatedLand / 1e4f:0} | {plan.half:0} | {n} at {step:0.0} m | {s.seconds:0.00} | {c.seconds:0.00} | {t.seconds:0.00} | {g.seconds:0.00} | {s.seconds + t.seconds + g.seconds:0.00} | {ground.TilesMade * MadeGround.TileBytes / 1048576.0:0} | {s.mb + t.mb + g.mb:0} |");
        }
    }

    static void Chart(int seed, string path)
    {
        const float Mpp = 100f;
        var (placed, ws) = WorldOf(seed);
        int w = Mathf.RoundToInt(World.Around / Mpp), hh = Mathf.RoundToInt(World.NorthSouth / Mpp);
        var pic = new Picture(w, hh);
        for (int y = 0; y < hh; y++)
            for (int x = 0; x < w; x++)
            {
                int i = Mathf.FloorToInt((World.West + x * Mpp) / IslandRecipe.Square + 0.5f), j = Mathf.FloorToInt((World.North - y * Mpp) / IslandRecipe.Square + 0.5f);
                var sea = IslandLayout.SeaOf(seed, i, j);
                float b = sea == Seascape.Archipelago ? 1.5f : sea == Seascape.Open ? 0.85f : 1.1f;
                pic.Set(x, y, 0.09f * b, 0.21f * b, 0.33f * b);
            }
        Parallel.ForEach(placed, p =>
        {
            var shape = new IslandShape(p.recipe);
            Paint(pic, shape, (p.centre.x - World.West) / Mpp, (World.North - p.centre.y) / Mpp, Mpp, true);
        });
        foreach (var p in placed)
            if (ws.cityKeys.Contains(p.key)) Ringed(pic, (p.centre.x - World.West) / Mpp, (World.North - p.centre.y) / Mpp, 36f, new Color(1f, 0.55f, 0.2f));
        Ringed(pic, (World.HomeCentre.x - World.West) / Mpp, (World.North - World.HomeCentre.y) / Mpp, 14f, new Color(1f, 1f, 1f));
        Save(pic, path);
        Console.WriteLine($"wrote {path}: seed {seed}, {placed.Count} islands, {Mpp:0} m a pixel, cities ringed orange, home white");
    }

    static void Save(Picture pic, string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
        pic.Save(path);
    }

    static void Ringed(Picture pic, float cx, float cy, float r, Color c)
    {
        for (int a = 0; a < 720; a++)
            for (int t = 0; t < 2; t++)
            {
                int x = Mathf.RoundToInt(cx + (r + t) * Mathf.Cos(a * Mathf.PI / 360f)), y = Mathf.RoundToInt(cy + (r + t) * Mathf.Sin(a * Mathf.PI / 360f));
                if (x >= 0 && y >= 0 && x < pic.width && y < pic.height) pic.Set(x, y, c.r, c.g, c.b);
            }
    }

    static void Paint(Picture pic, IslandShape shape, float cx, float cy, float mpp, bool natural)
    {
        float reach = shape.recipe.LandReach + 200f;
        int half = Mathf.CeilToInt(reach / mpp);
        float ox = cx - Mathf.Floor(cx), oy = cy - Mathf.Floor(cy);
        for (int y = -half; y <= half; y++)
            for (int x = -half; x <= half; x++)
            {
                int px = Mathf.FloorToInt(cx) + x, py = Mathf.FloorToInt(cy) + y;
                if (px < 0 || py < 0 || px >= pic.width || py >= pic.height) continue;
                var p = new Vector2((x - ox) * mpp, -(y - oy) * mpp);
                float h = natural ? shape.Natural(p) : shape.Height(p);
                if (h <= 0f)
                {
                    if (!natural && h > -8f) pic.Set(px, py, 0.16f, 0.38f + 0.02f * h, 0.46f + 0.015f * h);
                    continue;
                }
                var c = shape.recipe.biome.Look(natural ? (h < 2f ? IslandGround.Beach : h < shape.recipe.peak * 0.4f ? IslandGround.Low : IslandGround.Mid) : shape.GroundAt(p, 3f)).colour;
                float e = Mathf.Min(mpp, 24f), light = Shade(shape, p, e, natural);
                pic.Set(px, py, c.r * light, c.g * light, c.b * light);
            }
    }

    static float Shade(IslandShape shape, Vector2 p, float e, bool natural)
    {
        float H(Vector2 q) => natural ? shape.Natural(q) : shape.Height(q);
        float gx = (H(p + new Vector2(e, 0f)) - H(p - new Vector2(e, 0f))) / (2f * e), gy = (H(p + new Vector2(0f, e)) - H(p - new Vector2(0f, e))) / (2f * e);
        return Mathf.Clamp(1f + (gx - gy) * 1.6f, 0.35f, 1.6f);
    }

    static void Ways(int from, int to)
    {
        var said = new string[to + 1];
        Parallel.For(from, to + 1, seed =>
        {
            var (placed, ws) = WorldOf(seed);
            var home = World.HomeCentre;
            var city = placed.Where(p => ws.cityKeys.Contains(p.key)).OrderBy(p => World.Distance(p.centre, home)).First();
            var bare = IslandMaker.Fitted(city.asPlaced ?? city.recipe, out _);
            var (shore, seaward) = CityIslands.Harbour(bare, SitePlanner.Plan(bare, SiteGrant.City).sites[0].at);
            var goal = home + World.Offset(home, city.centre) + shore + seaward * 150f;
            var start = IslandPlan.Home(seed).DockHead;
            const float Cell = 100f;
            var lo = Vector2.Min(start, goal) - new Vector2(8000f, 8000f);
            var hi = Vector2.Max(start, goal) + new Vector2(8000f, 8000f);
            int nx = Mathf.CeilToInt((hi.x - lo.x) / Cell), ny = Mathf.CeilToInt((hi.y - lo.y) / Cell);
            var shut = new bool[nx * ny];
            foreach (var p in placed)
            {
                var at = home + World.Offset(home, p.centre) - lo;
                float reach = p.recipe.LandReach + 100f;
                if (at.x < -reach || at.y < -reach || at.x > nx * Cell + reach || at.y > ny * Cell + reach) continue;
                var shape = new IslandShape(p.recipe);
                for (int j = Mathf.Max(0, (int)((at.y - reach) / Cell)); j <= Mathf.Min(ny - 1, (int)((at.y + reach) / Cell)); j++)
                    for (int i = Mathf.Max(0, (int)((at.x - reach) / Cell)); i <= Mathf.Min(nx - 1, (int)((at.x + reach) / Cell)); i++)
                        if (shape.Natural(new Vector2(i * Cell, j * Cell) - at) > -3f) shut[j * nx + i] = true;
            }
            foreach (var a in Horizon.Avoid(seed))
                for (int j = 0; j < ny; j++)
                    for (int i = 0; i < nx; i++)
                        if ((lo + new Vector2(i * Cell, j * Cell) - new Vector2(a.x, a.y)).magnitude < a.z * 0.6f) shut[j * nx + i] = true;
            int Of(Vector2 p) => Mathf.RoundToInt((p.y - lo.y) / Cell) * nx + Mathf.RoundToInt((p.x - lo.x) / Cell);
            var cost = new float[nx * ny];
            Array.Fill(cost, float.MaxValue);
            var open = new WayFinder.Heap();
            int first = Of(start), last = Of(goal);
            void Free(int c)
            {
                for (int dj = -8; dj <= 8; dj++)
                    for (int di = -8; di <= 8; di++)
                        if (c == first && di * di + dj * dj <= 64 || di * di + dj * dj <= 2) shut[c + dj * nx + di] = false;
            }
            Free(first);
            Free(last);
            cost[first] = 0f;
            open.Push(first, 0f);
            while (open.Count > 0)
            {
                int c = open.Pop(out float d);
                if (c == last) break;
                if (d > cost[c]) continue;
                for (int dj = -2; dj <= 2; dj++)
                    for (int di = -2; di <= 2; di++)
                    {
                        int x = c % nx + di, y = c / nx + dj;
                        if (x < 0 || y < 0 || x >= nx || y >= ny || shut[y * nx + x] || (di == 0 && dj == 0)) continue;
                        float next = d + Cell * Mathf.Sqrt(di * di + dj * dj);
                        if (next >= cost[y * nx + x]) continue;
                        cost[y * nx + x] = next;
                        open.Push(y * nx + x, next);
                    }
            }
            said[seed] = $"| {seed} | {ws.NameOf(city.key)} | {World.Distance(city.centre, home) / 1000f:0.0} | {cost[last] / 1000f:0.0} |";
        });
        Console.WriteLine("| seed | nearest city | straight km | by sea km |");
        Console.WriteLine("|---|---|---|---|");
        foreach (var l in said.Where(l => l != null)) Console.WriteLine(l);
    }

    static void Sound(int from, int to)
    {
        var all = Enumerable.Range(from, to - from + 1).SelectMany(s =>
        {
            var (placed, ws) = WorldOf(s);
            return placed.Where(p => IslandRecipe.Big(p.recipe.scale)).Select(p => (s, ws, p));
        }).ToList();
        int one = 0, dry = 0, unanchored = 0, faulty = 0, pathless = 0, great = 0, quiet = 0;
        var gate = new object();
        var rows = new List<float>();
        Parallel.ForEach(all, x =>
        {
            var grant = x.ws.GrantOf(x.p);
            var shape = IslandMaker.Fitted(x.p.recipe, out _);
            var sites = IslandMaker.Settle(shape, grant);
            var best = ShipAccess.Best(shape);
            int landings = IslandCheck.Landings(shape).Count;
            var faults = SiteRules.Faults(sites);
            lock (gate)
            {
                if (landings < 2) one++;
                if (shape.rivers.Count == 0) dry++;
                if (best == null) unanchored++;
                else rows.Add(best.row);
                if (faults.Count > 0) faulty++;
                if (shape.ways.Count < 3) pathless++;
                if (grant == SiteGrant.Great && sites.Count(SiteTier.Great) == 0) quiet++;
                if (grant == SiteGrant.Great) great++;
                if (landings == 0 || faults.Count > 0) Console.WriteLine($"seed {x.s} {x.p.key}: {landings} landings; {string.Join("; ", faults)}");
            }
        });
        Console.WriteLine($"seeds {from} to {to}: {all.Count} broad and vast islands; with one landing or none {one}, no river {dry}, no anchorage {unanchored} (the middle row ashore {Mid(rows):0} m), breaking a site rule {faulty}, under three ways {pathless}; granted a great site {great}, without it {quiet}");
    }

    static void One(string path, IslandRecipe recipe)
    {
        const float Mpp = 5f;
        var clock = Stopwatch.StartNew();
        var shape = IslandMaker.Fitted(recipe, out int tries);
        double made = clock.Elapsed.TotalSeconds;
        IslandMaker.Settle(shape, SiteGrant.Great);
        var m = Measure(shape, 200);
        int side = Mathf.CeilToInt(2f * shape.recipe.LandReach / Mpp) + 20;
        var pic = new Picture(side, side + 160);
        for (int y = 0; y < pic.height; y++)
            for (int x = 0; x < side; x++)
                if (y < side) pic.Set(x, y, 0.09f, 0.21f, 0.33f);
                else pic.Set(x, y, 0.72f, 0.82f, 0.9f);
        Paint(pic, shape, side * 0.5f, side * 0.5f, Mpp, false);
        Profile(pic, 0, side, side + 150, Mpp, 2f, (a, b) => shape.Height(new Vector2(a, b)), shape.recipe.LandReach);
        Save(pic, path);
        Console.WriteLine($"{shape.recipe.Line()}; made in {made:0.0} s in {tries}, settled by {clock.Elapsed.TotalSeconds:0.0} s; {m.land / 1e4f:0} ha, {m.breadth:0} m, {m.hills} hills, highest {m.highest:0}, sea unseen {100f * m.seaUnseen:0}%; {IslandCheck.Landings(shape).Count} landings, {shape.rivers.Count} rivers ({shape.Valleys?.streams.Count(x => x.joins >= 0) ?? 0} joining another), {shape.ways.Count} ways");
    }

    static void Sheet(string path, int[] seeds)
    {
        const float Mpp = 6f, ProfileMpp = 6f, Tall = 3f;
        var picked = new List<(string name, IslandShape shape)>();
        var worlds = seeds.Select(s => (s, WorldOf(s))).ToList();
        foreach (var scale in ((IslandScale[])Enum.GetValues(typeof(IslandScale))).Where(s => s != IslandScale.Unset))
        {
            var all = worlds.SelectMany(w => w.Item2.placed.Where(p => p.recipe.scale == scale && !p.recipe.Grown).Select(p => (w.s, w.Item2.sites, p))).OrderBy(x => x.p.recipe.EstimatedLand).ToList();
            if (all.Count == 0) continue;
            var green = all.Where(x => x.p.recipe.biome.id is "downs" or "pines" or "jungle" or "bamboo" or "palms" or "moor").ToList();
            if (green.Count > 0) all = green;
            var (s, ws, p) = scale >= IslandScale.Huge ? all[all.Count - 1 - all.Count / 8] : all[all.Count / 2];
            picked.Add(($"{scale}, seed {s}", IslandsKeptInTheCore.Settled(s, p, ws.GrantOf(p) == SiteGrant.City ? SiteGrant.Great : ws.GrantOf(p), null).shape));
        }
        picked.Insert(5, ("the largest before D63, seed 11", IslandsKeptInTheCore.Of(IslandRecipe.Of(Biomes.Find("downs"), 649836928, IslandScale.Huge), SiteGrant.Great).shape));
        const int Gap = 24, Strip = 220;
        var home = IslandPlan.Home(1);
        int homeSize = Mathf.CeilToInt(2f * home.half / Mpp);
        var sizes = picked.Select(x => Mathf.CeilToInt(2f * x.shape.recipe.LandReach / Mpp)).ToList();
        int width = Gap * (picked.Count + 2) + homeSize + sizes.Sum(), top = Mathf.Max(homeSize, sizes.Max()) + 2 * Gap;
        var pic = new Picture(width, top + Strip + Gap);
        for (int y = 0; y < pic.height; y++)
            for (int x = 0; x < width; x++)
                if (y < top) pic.Set(x, y, 0.09f, 0.21f, 0.33f);
                else pic.Set(x, y, 0.72f, 0.82f, 0.9f);
        int x0 = Gap;
        for (int y = 0; y < homeSize; y++)
            for (int x = 0; x < homeSize; x++)
            {
                var q = home.centre + new Vector2((x - homeSize / 2) * Mpp, (homeSize / 2 - y) * Mpp);
                float h = home.Height(q);
                if (h <= 0f) continue;
                float light = Mathf.Clamp(1f + (home.Height(q + new Vector2(8f, 0f)) - home.Height(q - new Vector2(8f, 0f)) - home.Height(q + new Vector2(0f, 8f)) + home.Height(q - new Vector2(0f, 8f))) / 16f * 1.6f, 0.35f, 1.6f);
                pic.Set(x0 + x, top / 2 - homeSize / 2 + y, 0.36f * light, 0.52f * light, 0.26f * light);
            }
        Profile(pic, x0, homeSize, top + Strip, ProfileMpp, Tall, (a, b) => home.Height(home.centre + new Vector2(a, b)), home.half);
        Console.WriteLine($"1. the home island, {homeSize * Mpp:0} m across its grid");
        x0 += homeSize + Gap;
        for (int k = 0; k < picked.Count; k++)
        {
            var (name, shape) = picked[k];
            Paint(pic, shape, x0 + sizes[k] * 0.5f, top * 0.5f, Mpp, false);
            Profile(pic, x0, sizes[k], top + Strip, ProfileMpp, Tall, (a, b) => shape.Height(new Vector2(a, b)), shape.recipe.LandReach);
            pic.Number(x0 + 4, 6, k + 2, 3);
            var m = Measure(shape, 200);
            Console.WriteLine($"{k + 2}. {name}: {shape.recipe.Line()}; {m.land / 1e4f:0} ha, {m.breadth:0} m across, {m.hills} hills, the highest {m.highest:0} m, the sea out of sight from {100f * m.seaUnseen:0}% of it; {IslandCheck.Landings(shape).Count} landings, {shape.rivers.Count} rivers ({shape.Valleys?.streams.Count(x => x.joins >= 0) ?? 0} joining another), {shape.ways.Count} ways");
            x0 += sizes[k] + Gap;
        }
        for (int x = 0; x < Mathf.RoundToInt(1000f / Mpp); x++)
            for (int t = 0; t < 4; t++) pic.Set(Gap + x, top - 12 + t, 1f, 1f, 1f);
        Save(pic, path);
        Console.WriteLine($"wrote {path}: {Mpp:0} m a pixel, the white bar 1 km; below, each from the sea to the south, heights drawn {Tall:0} times");
    }

    static void Profile(Picture pic, int x0, int wide, int sea, float mpp, float tall, Func<float, float, float> height, float reach)
    {
        for (int x = 0; x < wide; x++)
        {
            float a = (x - wide / 2) * mpp;
            var skyline = 0f;
            for (float b = -reach; b <= reach; b += 12f)
            {
                float h = height(a, b);
                if (h <= skyline) continue;
                int from = Mathf.RoundToInt(skyline * tall / mpp), to = Mathf.RoundToInt(h * tall / mpp);
                float far = Mathf.Lerp(0.25f, 0.6f, (b + reach) / (2f * reach));
                for (int y = from; y <= to; y++)
                    if (sea - y >= 0) pic.Set(x0 + x, sea - y, far * 0.8f, far, far * 1.05f);
                skyline = h;
            }
        }
        for (int x = 0; x < wide; x++) pic.Set(x0 + x, sea + 1, 0.09f, 0.21f, 0.33f);
    }
}
