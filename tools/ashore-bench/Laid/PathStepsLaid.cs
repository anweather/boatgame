// The steps in an island's paths (704, -steps-of-what-lies) for the ashore bench: written for bench.mjs as they are made for the game, near an eye in their near form and else in the one for afar; and `ashorelaid.dll path-steps <seed> home|<key> ... [--plants]`: every flight there, of what, how long and high, its triangles in both forms, what it adds to the ground's fine skin and to the making, and an eye before each to draw it from, with the steps or without.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class PathStepsLaid
{
    public static int Written(string folder, RaisedIsland island, List<Vector3> eyes, List<float> corners, List<int> tris)
    {
        var pieces = island.Of<PathStepsStep.Made>().pieces;
        if (pieces == null) return 0;
        int Level(PathStepsStep.Piece p) => eyes.Min(e => p.square.At(p.square.Away(e), 0));
        foreach (var p in pieces)
        {
            var form = p.earth[Level(p)];
            int from = corners.Count / 22;
            for (int k = 0; k < form.verts.Length; k++) Scene.Corner(corners, form.verts[k], form.normals[k], form.colors[k], form.looks != null ? form.looks[k] : Vector4.zero, form.overs != null ? form.overs[k] : Vector4.zero, Vector4.zero);
            foreach (int t in form.tris) tris.Add(from + t);
        }
        var (v, own) = (new List<float>(), new List<int>());
        foreach (var form in pieces.Select(p => p.things[Level(p)]).Append(island.Of<LedgesStep.Made>().boat).Where(f => f != null))
        {
            int from = v.Count / 16;
            for (int k = 0; k < form.verts.Length; k++)
            {
                Vector3 a = form.verts[k], n = form.normals[k];
                Vector4 c = form.tints[k], d = form.tells[k];
                v.AddRange(new[] { a.x, a.y, a.z, n.x, n.y, n.z, c.x, c.y, c.z, c.w, d.x, d.y, d.z, d.w, form.grains[k].x, form.grains[k].y });
            }
            own.AddRange(form.tris.Select(t => t + from));
        }
        Bytes.Write(Path.Combine(folder, "path-steps.bin"), v);
        Bytes.Write(Path.Combine(folder, "path-steps-tris.bin"), own);
        Console.WriteLine($"path steps: {pieces.Count} flights, {own.Count / 3} triangles of stone and wood");
        return own.Count;
    }

    static RaisedIsland Raised(int seed, string place, bool plants, out double seconds)
    {
        IslandPlan plan;
        IslandPlantsSwitch.On = plants;
        if (place == "home") plan = HomeScene.PlanOf(seed, plants);
        else if (place == "forest") plan = IslandPlan.Forest(seed);
        else
        {
            MadeIslands.Stop();
            var source = MadeIslands.Use();
            source.rivered = IslandWorld.Current.RiversToFollow;
            source.Only = place == "great" ? GreatFallSite.KeyOf(source, seed) : int.Parse(place);
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == source.Only);
            var into = new List<IslandPlan>();
            source.In(seed, placed.i, placed.j, into);
            plan = into[0];
        }
        plan.WornPaths();
        var island = new RaisedIsland(plan, seed);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        foreach (var step in RaisingStep.ByMake.Where(s => s is GroundStep or PathStepsStep)) step.Make(island);
        seconds = clock.Elapsed.TotalSeconds;
        return island;
    }

    public static void Ledges() => (IslandWorld.Current.LedgesPasses, IslandWorld.Current.Assets) = (Environment.GetCommandLineArgs().Contains(LedgesSwitch.Asked), "unity/Assets/StreamingAssets");

    public static int LedgesSaid(IEnumerable<int> seeds)
    {
        (IslandWorld.Current.LedgesPasses, IslandWorld.Current.Assets) = (true, "unity/Assets/StreamingAssets");
        foreach (int seed in seeds)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var source = MadeIslands.Use();
            var found = LedgesSites.In(source, seed);
            double took = clock.Elapsed.TotalSeconds;
            foreach (var (key, spot) in found)
            {
                var p = source.PlacedIn(seed).Find(q => q.key == key);
                var pass = new LedgesPass(IslandWorld.Current.Ledges);
                string Eye(float x, float z, float up, float tx, float tz, float tup)
                {
                    Vector2 a = spot.World(new Vector2(x, z)), b = spot.World(new Vector2(tx, tz));
                    return $"@{a.x:0.0}:{spot.level + pass.Bare(new Vector2(x, z)) + up:0.0}:{a.y:0.0}>{b.x:0.0}:{spot.level + pass.Bare(new Vector2(tx, tz)) + tup:0.0}:{b.y:0.0}";
                }
                Console.WriteLine($"world {seed}: {p.recipe.biome.id} {key}, {(p.centre - IslandPlan.Home(seed).centre).magnitude / 1000f:0.0} km from home, r {p.recipe.radius:0}, {spot.off:0.0} m of earth moved round the rim\n  mouth {Eye(0.6f, -7.5f, 1.65f, -0.5f, 8f, 1.6f)}\n  within {Eye(-0.5f, 5f, 1.65f, 0f, 15f, 1.8f)}\n  turn {Eye(4f, 21f, 1.65f, 13f, 26.5f, 1.8f)}\n  back {Eye(18f, 29.5f, 1.65f, 9f, 24.2f, 1.2f)}\n  top {Eye(23.4f, 33.2f, 1.65f, 30f, 38f, 0.8f)}\n  far {Eye(-6f, -45f, 2f, 2f, 10f, 4f)}");
            }
            Console.WriteLine($"world {seed}: {found.Count} islands have it, looked for in {took:0.0} s");
        }
        return 0;
    }

    public static int Said(int seed, string[] places)
    {
        GorgesAnswered.Fill();
        CliffsAnswered.Fill();
        CliffsHanded.SeenBy(BrokenCliffsStep.FromAfar);
        BrokenCliffsStep.Folder = Path.Combine("unity/Assets/StreamingAssets", WallSets.FolderName);
        BrokenCliffsStep.On = CliffLayersSwitch.On = !Environment.GetCommandLineArgs().Contains("--no-cliffs");
        Ledges();
        if (places.Contains("great")) IslandWorld.Current.GreatFalls = IslandWorld.Current.TornFalls = IslandWorld.Current.RiversToFollow = true;
        bool plants = Environment.GetCommandLineArgs().Contains("--plants");
        foreach (string place in places)
        {
            IslandWorld.Current.PathSteps = false;
            Raised(seed, place, plants, out _);
            var bare = Raised(seed, place, plants, out double without);
            int before = bare.Of<GroundStep.Made>().skin?.tris.Length / 3 ?? 0;
            Seams(bare, bare.Of<PathStepsStep.Made>());
            IslandWorld.Current.PathSteps = true;
            var island = Raised(seed, place, plants, out double with);
            var g = island.Of<PathStepsStep.Made>();
            var paths = island.plan.WornPaths().Where(p => !p.Area).ToList();
            float whole = paths.Sum(p => Enumerable.Range(1, p.line.Count - 1).Sum(i => (p.line[i] - p.line[i - 1]).magnitude));
            int Tris(Func<PathStepsStep.Piece, PathStepsStep.Form> of) => g.pieces?.Sum(p => of(p).tris.Length / 3) ?? 0;
            Console.WriteLine($"{seed} {place} {MadeIslands.Use().Only} {StepsPaint.BiomeOf(island.plan)}: {paths.Count} paths, {whole:0} m; {g.flights.Count} flights, {g.flights.Sum(f => f.laid.steps.Count)} steps, {g.flights.Sum(f => f.of.to - f.of.from):0} m, {string.Join(", ", g.flights.GroupBy(f => f.stuff).Select(k => $"{k.Count()} {k.Key}"))}");
            Console.WriteLine($"  triangles: near earth {Tris(p => p.earth[0])}, things {Tris(p => p.things[0])}; afar {Tris(p => p.earth[1])}, {Tris(p => p.things[1])}; fine skin {before} to {island.Of<GroundStep.Made>().skin?.tris.Length / 3 ?? 0}; ground made in {without:0.00} s, with steps {with:0.00} s");
            Seams(island, g);
            Dearest(g);
            foreach (var f in g.flights.OrderByDescending(f => f.of.climbs).Take(12))
            {
                var laid = f.laid;
                float foot = f.of.up > 0 ? 0f : laid.length, way = f.of.up > 0 ? 1f : -1f;
                Vector2 low = laid.Point(foot) - laid.Ahead(foot) * way * 2.2f, high = laid.Point(laid.length * 0.5f + way * laid.length * 0.1f);
                Console.WriteLine($"  {f.stuff} {laid.steps.Count} steps, {f.of.to - f.of.from:0.0} m long, {f.of.climbs:0.0} m up, {f.place.fromBeach:0} m from the beach, rock {f.place.bareRock:0.00} ledges {f.place.ledges:0.00}: @{low.x:0.0}:{laid.ground(low) + 1.65f:0.0}:{low.y:0.0}>{high.x:0.0}:{laid.ground(high) + 0.2f:0.0}:{high.y:0.0}");
            }
        }
        return 0;
    }

    static void Dearest(PathStepsStep.Made g)
    {
        var (most, draws, shade, about) = (0, 0, 0, 0f);
        foreach (var f in g.flights)
        {
            var at = new Vector3(f.of.middle.x, f.laid.ground(f.of.middle) + 1.65f, f.of.middle.y);
            var (tris, drawn, throws) = (0, 0, 0);
            foreach (var p in g.pieces)
            {
                float away = p.square.Away(at);
                if (away > PathStepsStep.SeenTo) continue;
                int level = p.square.At(away, 0);
                bool whole = away < PathStepsStep.ThingsTo && p.things[level].tris.Length > 0;
                tris += (p.earth[level].tris.Length + (whole ? p.things[level].tris.Length : 0)) / 3;
                drawn += whole ? 2 : 1;
                if (level == 0) throws += p.things[0].tris.Length / 3;
            }
            about += tris / (float)g.flights.Count;
            if (tris > most) (most, draws, shade) = (tris, drawn, throws);
        }
        Console.WriteLine($"  drawn all round from where it is dearest: {most} triangles in {draws} draws, {shade} of them throw a shadow; {about:0} from the middle of a flight on the mean");
    }

    static void Seams(RaisedIsland island, PathStepsStep.Made g)
    {
        var skin = island.Of<GroundStep.Made>().skin;
        if (skin == null) return;
        var at = new Dictionary<(int, int), float>();
        (int, int) Key(Vector3 v) => (Mathf.RoundToInt(v.x * 50f), Mathf.RoundToInt(v.z * 50f));
        foreach (var v in skin.Drawn) at[Key(v)] = v.y;
        float Grid(Vector2 p) => IslandRocks.GroundAt(island.heights, island.n, island.step, island.plan.half, p);
        int off = 0, rim = 0;
        float most = 0f, mostUp = 0f;
        Vector3 worst = default, upmost = default;
        foreach (var v in skin.Drawn)
        {
            float apart = Mathf.Abs(v.y - Grid(new Vector2(v.x, v.z)));
            if (skin.Inside(new Vector2(v.x, v.z)) < 0.01f)
            {
                rim++;
                if (apart > 0.02f) off++;
                if (apart > most) (most, worst) = (apart, v);
            }
        }
        if (Environment.GetEnvironmentVariable("STEPS_AT") is { } near)
        {
            var w = near.Split(':').Select(float.Parse).ToArray();
            foreach (var f in g.flights)
                foreach (var (v, k) in StepsShapes.Earth(f.laid, false).verts.Select((v, k) => (v, k)))
                    if ((new Vector2(v.x - w[0], v.z - w[1])).magnitude < w[2]) Console.WriteLine($"    {k / 19}:{k % 19} {v} ground {f.laid.ground(new Vector2(v.x, v.z)):0.00} over {v.y - f.laid.ground(new Vector2(v.x, v.z)):0.00} skin {(at.TryGetValue(Key(new Vector3(Mathf.Round(v.x * 2f) / 2f, 0f, Mathf.Round(v.z * 2f) / 2f)), out float y) ? y : -1f):0.00}");
        }
        foreach (var f in g.flights)
            foreach (var v in StepsShapes.Earth(f.laid, false).verts)
            {
                float over = v.y - f.laid.ground(new Vector2(v.x, v.z));
                if (over > mostUp) (mostUp, upmost) = (over, v);
            }
        Console.WriteLine($"  the skin's rim: {off} of {rim} corners off the grid by over 2 cm, the most {most:0.00} m at {worst}; the trodden earth over the ground by {mostUp:0.00} m at most, at {upmost}");
    }
}
