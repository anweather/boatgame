// The island tool's `no-rows` (brief 339): `no-rows numbers` says how regular the game's seas stand today and laid three other ways, beside four real archipelagos and chance; `no-rows costs [way]` what each way costs, how far it moves an island and what it does to the lanes; `no-rows charts <folder> <way>` draws the fullest 80 km of worlds 1 to 6; `no-rows sheet <folder> [world]` the same sea today, three ways and a real one, as a crew's own chart draws it.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class NoRowsTool
{
    public const float Across = 80000f, LeastLand = 70000f;
    const int Worlds = 6;
    static readonly Vector2 TongaMiddle = new(5000f, -14000f);

    static string RealFile => Path.Combine(IslandsKeptInTheCore.Root(), "docs", "design", "studies", "islands-not-in-rows", "real-places.txt");

    public static int Run(string[] args)
    {
        string what = args.Length > 1 ? args[1] : "";
        if (what == "numbers") return Numbers();
        if (what == "costs") return Costs(args.Length > 2 ? args[2] : null);
        if (what == "charts" && args.Length > 3) return Charts(args[2], args[3]);
        if (what == "sheet" && args.Length > 2) return Sheet(args[2], args.Length > 3 ? int.Parse(args[3]) : 6);
        Console.WriteLine("no-rows numbers | costs [way] | charts <folder> <way> | sheet <folder> [world]");
        return 1;
    }

    static List<PlacedIsland> Laid(int seed, Action<int, List<PlacedIsland>, IList<Vector3>> way) => IslandLayout.All(seed, IslandWorld.Current.HandMade(seed), way);

    static List<Vector2> Within(IEnumerable<Vector2> all, Vector2 middle, float across) => all.Select(p => World.Offset(middle, p)).Where(o => Mathf.Abs(o.x) <= across * 0.5f && Mathf.Abs(o.y) <= across * 0.5f).ToList();

    static List<Vector2> Places(IEnumerable<PlacedIsland> placed) => placed.Where(p => p.recipe.EstimatedLand >= LeastLand).Select(p => p.centre).ToList();

    public static Vector2 Fullest(int seed)
    {
        var all = Places(Laid(seed, null));
        var best = Vector2.zero;
        int most = -1;
        for (float z = World.South + Across * 0.5f; z <= World.North - Across * 0.5f; z += 4000f)
            for (float x = World.HomeCentre.x - World.Half + Across * 0.5f; x <= World.HomeCentre.x + World.Half - Across * 0.5f; x += 4000f)
                if (Within(all, new Vector2(x, z), Across).Count is var n && n > most) (most, best) = (n, new Vector2(x, z));
        return best;
    }

    static string Row(string name, Regular r) => $"| {name} | {r.islands} | {r.yard / 1000f:0.0} km | {100f * r.lined:0}% | {r.inStep:0.00}{(r.waveBearing > 0f || r.wave < r.yard * 0.8f ? $" ({r.wave / 1000f:0.0} km)" : "")} | {r.uneven:0.00} |";

    static int Numbers()
    {
        Console.WriteLine("| sea | islands | sea to each | in lines | in step (at) | uneven |");
        Console.WriteLine("|---|---|---|---|---|---|");
        var middles = Enumerable.Range(1, Worlds).AsParallel().AsOrdered().Select(Fullest).ToArray();
        int typical = 0;
        foreach (var (name, what, way) in ThreeWays.All)
        {
            var rows = Enumerable.Range(1, Worlds).AsParallel().AsOrdered().Select(s => Regular.Of(Within(Places(Laid(s, way)), middles[s - 1], Across), Across)).ToList();
            for (int s = 1; s <= Worlds; s++) Console.WriteLine(Row($"{name}, world {s}", rows[s - 1]));
            Console.WriteLine(Row($"**{what}: the mean**", Regular.Mean(rows)));
            typical = Regular.Mean(rows).islands;
        }
        foreach (var sea in RealSea.Read(RealFile)) Console.WriteLine(Row(sea.name, Regular.Of(sea.name == "the Tuamotus" ? Atolls(sea.Places(LeastLand)) : sea.Places(LeastLand), sea.across)));
        Console.WriteLine(Row("chance alone", Regular.Chance(typical, Across)));
        return 0;
    }

    static List<Vector2> Atolls(List<Vector2> isles)
    {
        const float SameRing = 9000f;
        var ring = Enumerable.Range(0, isles.Count).ToArray();
        int Of(int k) => ring[k] == k ? k : ring[k] = Of(ring[k]);
        for (int a = 0; a < isles.Count; a++)
            for (int b = 0; b < a; b++)
                if ((isles[a] - isles[b]).magnitude < SameRing) ring[Of(a)] = Of(b);
        return Enumerable.Range(0, isles.Count).GroupBy(Of).Select(g => new Vector2(g.Average(k => isles[k].x), g.Average(k => isles[k].y))).ToList();
    }

    static int Costs(string only)
    {
        const int Seeds = 20;
        Console.WriteLine("| way | a world laid | moved (median, most) | least water between two (the big) | lanes' length to the straight line (the worst) | lanes narrower than 400 m | empty circles over 10 km | neighbours' water, shore to shore (median) | islands 12 to 24 km from home (the fewest) | islands |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|");
        foreach (var (name, what, way) in ThreeWays.All.Where(w => only == null || w.name == only))
        {
            var moved = new List<float>();
            var water = new List<float>();
            float least = float.MaxValue, leastBig = float.MaxValue, sum = 0f, worst = 0f;
            int lanes = 0, narrow = 0, count = 0, same = 0, near = 0, fewest = int.MaxValue;
            double ms = 0;
            float open = 0f, north = 0f;
    for (int seed = 1; seed <= Seeds; seed++)
            {
                var hand = IslandWorld.Current.HandMade(seed);
                var before = IslandLayout.All(seed, hand, null);
                IslandLayout.All(seed, hand, way);
                var watch = Stopwatch.StartNew();
                var placed = IslandLayout.All(seed, hand, way);
                ms = Math.Max(ms, seed == 1 ? 0 : watch.Elapsed.TotalMilliseconds);
                count += placed.Count;
                int ring = placed.Count(p => World.Distance(p.centre, World.HomeCentre) is > 12000f and < 24000f);
                near += ring;
                fewest = Mathf.Min(fewest, ring);
                if (placed.Count == before.Count) same++;
                foreach (var p in placed) moved.Add(World.Distance(p.centre, p.Laid));
                foreach (var p in placed) north = Mathf.Max(north, Mathf.Abs(p.centre.y - p.Laid.y));
                foreach (var p in placed)
                {
                    float nearest = float.MaxValue;
                    foreach (var o in placed)
                    {
                        if (o == p) continue;
                        float w = World.Distance(p.centre, o.centre) - p.recipe.LandReach - o.recipe.LandReach;
                        nearest = Mathf.Min(nearest, w);
                        if (p.recipe.scale >= IslandScale.Broad) leastBig = Mathf.Min(leastBig, w);
                    }
                    least = Mathf.Min(least, nearest);
                    water.Add(nearest);
                }
                var sites = WorldSites.Make(seed, placed);
                sites.LayWays(hand);
                foreach (var l in sites.lanes)
                {
                    float times = LaneMeetings.Times(l);
                    sum += times;
                    lanes++;
                    worst = Mathf.Max(worst, times);
                    if (l.way.clear < SeaWays.Clear) narrow++;
                }
                int looks = 0, empty = 0;
                for (float z = World.South + 5000f; z < World.North; z += 5000f)
                    for (float x = World.West; x < World.East; x += 5000f)
                    {
                        looks++;
                        if (placed.All(p => World.Distance(p.centre, new Vector2(x, z)) - p.recipe.LandReach > 10000f)) empty++;
                    }
                open += empty / (float)looks / Seeds;
            }
            moved.Sort();
            water.Sort();
            Console.WriteLine($"| {what} | {ms:0} ms | {moved[moved.Count / 2] / 1000f:0.0}, {moved[^1] / 1000f:0.0} km; north or south {north / 1000f:0.0} km | {least:0} m ({leastBig:0} m) | {sum / lanes:0.000} ({worst:0.000}) | {narrow} of {lanes} | {100f * open:0}% of the sea | {water[water.Count / 2] / 1000f:0.0} km | {near / (float)Seeds:0.0} ({fewest}) | {count / Seeds}, as many as today on {same} of {Seeds} |");
        }
        return 0;
    }

    static Picture Chart80(int seed, Vector2 middle)
    {
        var settings = new ChartSettings { aspect = 1f };
        settings.homesAcrossFirst = Across / new Chart(seed).Yardstick;
        var chart = Chart.Whole(seed, settings);
        foreach (var i in chart.islands.Values) i.named = false;
        chart.span.joined = false;
        chart.span.step = 0;
        chart.span.centreX = middle.x;
        chart.span.centreY = middle.y;
        var drawn = ChartDrawing.Draw(chart);
        var png = new Picture(drawn.width, drawn.height);
        Array.Copy(drawn.rgb, png.rgb, drawn.rgb.Length);
        return png;
    }

    static Picture Drawn(int seed, Vector2 middle, Action<int, List<PlacedIsland>, IList<Vector3>> way)
    {
        var near = Laid(seed, way).Where(p => Within(new[] { p.centre }, middle, Across * 1.2f).Count > 0);
        IslandWorld.Current.Source = PlansSource.Of(near);
        IslandWorld.Current.SourceAlone = false;
        return Chart80(seed, middle);
    }

    static int Charts(string folder, string name)
    {
        Directory.CreateDirectory(folder);
        var way = ThreeWays.All.First(w => w.name == name).way;
        for (int seed = 1; seed <= Worlds; seed++) Drawn(seed, Fullest(seed), way).Save(Path.Combine(folder, $"{name}-{seed}.png"));
        return 0;
    }

    static int Sheet(string folder, int seed)
    {
        Directory.CreateDirectory(folder);
        var middle = Fullest(seed);
        foreach (var (name, _, way) in ThreeWays.All) Drawn(seed, middle, way).Save(Path.Combine(folder, $"sheet-{name}.png"));
        IslandWorld.Current.Source = PlansSource.Of(RealSea.Read(RealFile).First(s => s.name == "Tonga"), middle - TongaMiddle, Across * 0.9f);
        IslandWorld.Current.SourceAlone = true;
        Chart80(seed, middle).Save(Path.Combine(folder, "sheet-real.png"));
        return 0;
    }
}
