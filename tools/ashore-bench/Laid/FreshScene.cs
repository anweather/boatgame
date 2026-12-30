// A fresh city on worn land for the ashore bench (#1792): `draw <seed> fresh <folder> --city lived --houses` lays the chalk island of that seed, wears it and plans a city on it land first (FreshCity); `draw <seed> freshtoday <folder>` lays today's way on the same worn island by the same harbour. The rest of the scene is as any made island's. Its eyes `run<stream>:<station>:<metres aside>:<up>:<stations ahead>` stand by a stream (a minus ahead looks up it) and are the same with -gravel-streams and without. BENCH_DIRT_STAYS=1 is -dirt-stays, BENCH_GAME_STREAMS=1 draws a stream as the game does, by the ground alone and not by the bench's own sheet of water, BENCH_GAME_WIND=1 the wind of world 1, under which the game lays its own chalk city.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class FreshScene
{
    public const int Key = 1792;
    public static readonly Vector2 Centre = new(24000f, 6000f);

    public static bool Is(string word) => word is "fresh" or "freshtoday" or "freshlife";

    public static List<FreshTown> towns = new();
    public static LivingLand living;

    static IEnumerable<CityRecipe> TownsAsked(string kind) => (Environment.GetEnvironmentVariable("BENCH_TOWNS") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => CityRecipes.KeptTown(kind, t));

    static Vector2 Wind(int seed) => Environment.GetEnvironmentVariable("BENCH_GAME_WIND") == "1" ? WorldSites.WeatherFrom(WorldSites.GameSeed) : GroundLayers.WeatherFrom(seed);

    public static CityRecipe RecipeOf(string file)
    {
        var recipe = file == null ? CityRecipes.Kept("chalk") : RecipeRead.Of(System.IO.File.ReadAllText(file), System.IO.Path.GetFileName(file));
        recipe.land.DirtStays = Environment.GetEnvironmentVariable("BENCH_DIRT_STAYS") == "1";
        return recipe;
    }

    public static (IslandShape shape, IslandSites sites, FreshCity fresh) Laid(int seed, string word, CityRecipe recipe = null)
    {
        recipe ??= RecipeOf(null);
        var shape = FreshIsland.Shape(recipe.land, seed);
        var from = Wind(seed);
        if (word == "freshlife")
        {
            var alone = new LandRead(new FreshLand(shape, from, recipe));
            shape.given = p => alone.land.worn[p];
            shape.givenWet = p => alone.land.worn.Holds(p) && alone.toStream[p] < 0.8f && alone.overStream[p] < 1f;
            shape.left = alone.land.left;
            shape.lived = LivingTold.Of(living = new LivingLand(alone));
            return (shape, new IslandSites(), null);
        }
        if (word == "fresh")
        {
            var city = new FreshCity(shape, from, seed, recipe);
            towns = CityTowns.Lay(city, TownsAsked(recipe.kind), seed);
            city.life.Give(shape);
            shape.lived = LivingChanged.Of(city);
            shape.runs = city.land.Runs;
            shape.left = city.land.left;
            var sites = new IslandSites { city = city.Plan, grant = SiteGrant.City };
            return (shape, sites, city);
        }
        var land = new FreshLand(shape, from, recipe);
        if (land.flats == null) shape.given = p => land.worn[p];
        var read = new LandRead(land);
        var plan = SitePlanner.Plan(shape, SiteGrant.City);
        var order = new CityOrder { theme = CityRecipes.ThemeOf(recipe), name = "Tonos", weatherFrom = from, key = shape.recipe.seed, houses = recipe.Homes };
        plan.order = order;
        if (land.flats == null && plan.sites.Find(s => s.type.work == SiteWork.City) is { } site) site.at = ByTheHarbour(read, site.type.radius);
        IslandMaker.Shape(shape, plan);
        return (shape, plan, null);
    }

    static Vector2 ByTheHarbour(LandRead read, float radius)
    {
        var o = read.harbour;
        return o.shore - o.seaward * 130f;
    }

    public static void Write(string folder, int seed, string word, string[] asked, View view, bool plants)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        IslandPlantsSwitch.On = plants;
        MadeIslands.Use();
        var recipe = RecipeOf(view.recipe);
        var (shape, sites, fresh) = Laid(seed, word, recipe);
        if (sites.city != null) Console.WriteLine($"{word}: laid in {clock.Elapsed.TotalSeconds:0.0} s; {sites.city.Houses} homes, {sites.city.streets.Count} streets; wall {sites.city.wall?.none ?? $"{sites.city.wall?.Length:0} m, {sites.city.wall?.gates.Count} gates"}");
        if (sites.city != null) Console.WriteLine($"quay {sites.city.quay}, market {sites.city.market}, great {sites.city.great?.at}");
        if (fresh != null) Console.WriteLine("without: " + string.Join(", ", fresh.plots.without));
        var r = shape.recipe;
        var plan = new IslandPlan { kind = IslandKind.High, seed = r.seed, centre = Centre, half = Mathf.Ceil(r.Reach / 8f) * 8f, radius = r.radius, stretch = r.stretch, turn = r.turn, rough = r.rough, peak = r.peak, birdsWheel = r.biome.birdsWheel, palms = 0f, rocks = 0, living = SleepingBody.Is(r) };
        plan.GridPoints(out float step);
        if (sites.city != null)
        {
            var bare = new CityBare(sites.city, plan.half);
            plan.bare = bare.Bare;
            plan.built = bare.built;
        }
        var ground = new MadeGround(shape, plan.half, step);
        plan.made = ground;
        plan.streetsByTheMetre = sites.city != null && CityFloors.On;
        if (sites.city != null && CityFloors.Earthen(sites.city)) plan.cityGround = TroddenGiven.City(sites.city, ground);
        IslandPlantsHanded.Fill(plan, shape, sites, seed, ground);
        var island = new RaisedIsland(plan, seed);
        foreach (var make in RaisingStep.ByMake) make.Make(island);
        MadeWhole.Fill(island);
        if (ground.Graveled && ground.Stations.Count > 0)
            for (int k = 0; k < 2; k++)
            {
                double began = clock.Elapsed.TotalSeconds;
                var again = GravelFine.On(ground, island.heights, island.n, island.step, plan.half);
                Console.WriteLine($"gravel along the streams: {again.squares} squares made in {(clock.Elapsed.TotalSeconds - began) * 1000:0} ms");
            }
        double made = clock.Elapsed.TotalSeconds;
        var growth = IslandGrowth.For(shape, sites, seed, Wind(seed), ground);
        var stands = Stands.Today(island);
        var eyes = new Eyes(plan, growth, island, stands, view.sunWay) { also = name => ByStream(fresh?.land, name) };
        var of = new Scene.Subject { plan = plan, island = island, stands = stands, eyes = eyes.Of, own = eyes, kind = view.recipe == null ? word : recipe.kind, shape = shape, sites = sites };
        if (fresh != null)
            for (int k = 0; k < fresh.land.streams.all.Count; k++)
            {
                var st = fresh.land.streams.all[k];
                Console.WriteLine($"stream {k}: {st.many} stations into {st.into}, half {st.half[0] / 256f:0.0} to {st.half[^1] / 256f:0.0}, inland to {(ground.Stations is { } all ? all.Skip(shape.Runs.first[k]).Take(st.many).Count(o => o.inland > 0.5f) : 0)}, from {fresh.land.Station(st, 0)} to {fresh.land.Station(st, st.many - 1)}, slopes {string.Join(" ", Enumerable.Range(0, 9).Select(q => st.slope[q * (st.many - 1) / 8]))}");
            }
        if (fresh != null) Streams(of, fresh.land);
        else Streams(of, new FreshLand(FreshIsland.Shape(recipe.land, seed), Wind(seed), recipe));
        if (Environment.GetEnvironmentVariable("BENCH_SEA_LAND") is { Length: > 0 } sea) SeaLand.Write(sea, island, ground, asked.Select(eyes.Of).ToList());
        Scene.Written(folder, seed, of, asked, view, clock, made);
    }

    static (Vector3, Vector3)? ByStream(FreshLand land, string name)
    {
        if (land == null || !name.StartsWith("run")) return null;
        var v = name.Substring(3).Split(':').Select(w => float.Parse(w, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        var s = land.streams.all[(int)v[0]];
        int k = Mathf.Clamp((int)v[1], 0, s.many - 1);
        Vector2 At(int n) => land.Station(s, Mathf.Clamp(n, 0, s.many - 1));
        var way = (At(k + 2) - At(k - 2)).normalized;
        var eye = At(k) + new Vector2(-way.y, way.x) * v[2];
        var to = At(k + (int)v[4]);
        return (new Vector3(eye.x, Mathf.Max(land.worn[eye], 0f) + v[3], eye.y), new Vector3(to.x, land.worn[to] + 0.3f, to.y));
    }

    static void Streams(Scene.Subject of, FreshLand land)
    {
        if (Environment.GetEnvironmentVariable("BENCH_GAME_STREAMS") != "1") Streams(of, land.streams, land.hills.from);
    }

    public static void Streams(Scene.Subject of, StreamBeds beds, Vector2 from, Func<Vector2, float> ground = null)
    {
        of.falls ??= new FallsShape();
        var to = of.falls.stream;
        Vector2 Station(StreamBed s, int k) => from + new Vector2(s.x[k], s.y[k]) / 256f;
        foreach (var s in beds.all)
        {
            float along = 0f;
            for (int k = 0; k < s.many; k++)
            {
                var at = Station(s, k);
                var way = (Station(s, Math.Min(k + 1, s.many - 1)) - Station(s, Math.Max(0, k - 1))).normalized;
                Vector2 side = new(way.y, -way.x);
                float half = FreshLand.Half(s, k) + 0.5f, y = Mathf.Max(FreshLand.Bed(s, k) + s.bank[k] / (float)WaterCuts.One * 0.45f, 0.02f), swift = Mathf.Clamp01(s.slope[k] / 40f);
                if (ground != null) (y, half) = (Mathf.Max(FreshLand.Bed(s, k) + s.bank[k] / (float)WaterCuts.One * 0.3f, ground(at) + 0.07f), FreshLand.Half(s, k) * 0.72f);
                int n = to.at.Count;
                for (int c = 0; c <= 4; c++)
                {
                    float u = c * 0.5f - 1f;
                    var p = at + side * (half * u);
                    to.at.Add(new Vector3(p.x, y, p.y));
                    to.uv.Add(new Vector2(u * half, along));
                    to.more.Add(new Vector4(0.08f + swift * 0.35f, 0f, 0f, 0f));
                    to.tint.Add(new Color(1f, 1f, 1f, Mathf.Abs(u) > 0.9f ? 0.25f : 0.85f));
                    if (k == 0 || c == 4) continue;
                    to.tris.AddRange(new[] { n + c - 5, n + c, n + c - 4, n + c - 4, n + c, n + c + 1 });
                }
                along += 2f;
            }
        }
    }
}
