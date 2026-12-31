// Experiment #1794, cities made land first in the game's world. `choices <world> ...` writes the islands handed out with the game (Resources/CityRecipes/chosen.txt), as they are and with -life-first, with the kind that takes the city nearest home on its first line as it stands; `takes <kind> <seeds> [winds]` says which islands take a city, by seed and the way the weather comes; `stands <kind> <seeds>` lays each seed as the game's own world would, under its wind and with its slip, so that a recipe's seed is one the game can use, and with -life-first after it as that switch lays them; `ships <from> <to>` says which worlds have a city of old ships, the island it takes and what turned the others down; `floors <kind>:<world> -paved-streets` says where its paving lies twice or not at all; `folk <kind>:<world>` says who stands in the water, in a crowd or at the market; `where <from> <to>` says which kinds of city a world has and how far from home; `starts <kind>:<world>` says where each start of the page for the PC stands and how its places lie from there; `towns <kind> <town,town> <seed,seed>` lays a city's towns and says how each fares. dotnet run --project core/Experiments/E1794 -c Release -- choices 1
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    const string Folder = "unity/Assets/Resources/CityRecipes", Chosen = Folder + "/chosen.txt";

    public static void Main(string[] asked)
    {
        var args = asked.Where(a => a != LifeFirst.Flag).ToArray();
        if (args.Length < asked.Length) Given(true);
        if (args[0] == "choices") Choices(args.Skip(1).Select(int.Parse));
        if (args[0] == "towns") Towns(args[1], args[2].Split(','), args[3].Split(',').Select(int.Parse).ToArray());
        if (args[0] == "takes") Takes(args[1], int.Parse(args[2]), args.Length > 3 ? int.Parse(args[3]) : 8);
        if (args[0] == "ships") Ships(int.Parse(args[1]), int.Parse(args[2]));
        if (args[0] == "stands") Stands(args[1], int.Parse(args[2]));
        if (args[0] == "starts") Starts(args[1].Split(':'));
        if (args[0] == "folk") Folks(args[1].Split(':'));
        if (args[0] == "sights") Sights(args[1].Split(':'));
        if (args[0] == "floors") Floors(args[1].Split(':'));
        if (args[0] == "stream") Stream(args[1].Split(':'));
        if (args[0] == "squares") Squares(args[1].Split(':'));
        if (args[0] == "ground") Ground(args[1].Split(':'));
        if (args[0] == "walk") Walk(int.TryParse(args[1], out _) ? null : args[1], args.Skip(int.TryParse(args[1], out _) ? 1 : 2).Select(int.Parse));
        if (args[0] == "map") Map(args[1], args[2], args.Skip(3).Select(int.Parse));
        if (args[0] == "day") Day(args.Skip(1).Select(int.Parse));
        if (args[0] == "where") Where(int.Parse(args[1]), int.Parse(args[2]));
    }

    static void Given(bool life) => typeof(CommandLine).GetField("given", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, life ? new[] { LifeFirst.Flag } : Array.Empty<string>());

    static void Choices(IEnumerable<int> worlds)
    {
        string nearest = File.ReadLines(Chosen).First();
        worlds = worlds.ToList();
        var lines = new List<string>();
        foreach (bool life in new[] { false, true })
        {
            Given(life);
            LandFirst.By = new HulkCitiesFirst(new LandFirstCities(Directory.GetFiles(Folder, "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))), nearest, CityRecipes.TownsKept()), OfShips());
            foreach (int world in worlds)
            {
                IslandWorld.Use(new IslandWorld());
                WorldSites.Make(world, IslandLayout.All(world, IslandWorld.Current.HandMade(world)));
            }
            lines.AddRange(FirstIslands.Lines().Where(l => !lines.Contains(l)));
        }
        lines.Sort(StringComparer.Ordinal);
        File.WriteAllText(Chosen, nearest + "\n" + string.Join("\n", lines) + "\n");
        Console.WriteLine($"{lines.Count} islands chosen");
    }

    static void Starts(string[] at)
    {
        LandFirstStands.HandIn();
        var s = new LandFirstStands(at[0], int.Parse(at[1]));
        Console.WriteLine($"{at[0]}:{at[1]} {s.plan.name}: land first {s.first}, {s.home / 1000f:0.0} km from home, {s.plan.Houses} homes, {s.plan.people} people; the quay's deck {s.deck:0.0} m over the sea, the ground there {s.ground(s.quay):0.0}; the raft {s.raftOff:0} m off, deep water all the way {s.raftHasWater}");
        foreach (var (name, place) in s.Places())
        {
            var (metres, hour, up) = s.Told(place);
            Console.WriteLine($"    {name}: {metres:0} m at {hour} o'clock, {up:0} m up");
        }
    }

    static void Folks(string[] at)
    {
        LandFirstStands.HandIn();
        var s = new LandFirstStands(at[0], int.Parse(at[1]));
        Console.WriteLine($"{at[0]}: {new FolkRead(s.plan, s.shape, int.Parse(at[1])).Said()}");
    }

    static void Sights(string[] at)
    {
        LandFirstStands.HandIn();
        var s = new LandFirstStands(at[0], int.Parse(at[1]));
        Console.WriteLine($"{at[0]}: {new SightsRead(s.plan, s.shape).Said()}");
    }

    static void Floors(string[] at)
    {
        LandFirstStands.HandIn();
        var s = new LandFirstStands(at[0], int.Parse(at[1]));
        Console.WriteLine($"{at[0]}: {(new FloorsRead(s.plan, s.shape) is { paved: not null } read ? read.Said() : "of earth")}");
    }

    static void Stream(string[] at)
    {
        LandFirstStands.HandIn();
        var s = new LandFirstStands(at[0], int.Parse(at[1]));
        Console.WriteLine($"{at[0]}: {new YardStream(s.plan, s.shape).Said()}");
    }

    static void Squares(string[] at)
    {
        LandFirstStands.HandIn();
        var s = new LandFirstStands(at[0], int.Parse(at[1]));
        Console.WriteLine($"{at[0]}: {new SquaresRead(s.plan, s.shape).Said()}");
    }

    static void Ground(string[] at)
    {
        LandFirstStands.HandIn();
        var s = new LandFirstStands(at[0], int.Parse(at[1]));
        Console.WriteLine($"{at[0]}: {new GroundRead(s.plan, s.shape).Said()}");
    }

    static void AsPlayed()
    {
        typeof(CommandLine).GetField("given", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, new[] { "Boat", "-land-first", LifeFirst.Flag, CityFloors.Flag, PavedStreets.Flag, SquaresLaid.Flag, "-gravel-streams", "-island-plants" });
        LandFirstStands.HandIn();
    }

    static void Walk(string kind, IEnumerable<int> worlds)
    {
        AsPlayed();
        foreach (int world in worlds)
            foreach (var read in WayRead.Of(world, kind)) Console.WriteLine(read.Rows());
    }

    static void Map(string kind, string folder, IEnumerable<int> worlds)
    {
        AsPlayed();
        Directory.CreateDirectory(folder);
        foreach (int world in worlds)
            foreach (var (plan, shape) in WayRead.Cities(world, kind)) WayMap.Write(plan, shape, world, Path.Combine(folder, $"{plan.theme.id}-{world}"));
    }

    static void Day(IEnumerable<int> worlds)
    {
        AsPlayed();
        foreach (int world in worlds)
            foreach (var read in FolkOverADay.Of(world)) Console.WriteLine(read.Said());
    }

    static void Where(int from, int to)
    {
        for (int world = from; world <= to; world++)
        {
            var all = IslandLayout.All(world, new IslandWorld().HandMade(world));
            var sites = WorldSites.Make(world, all);
            var home = IslandWorld.Current.Home(world).centre;
            Console.WriteLine($"world {world}: " + string.Join(", ", all.Where(p => sites.cityKeys.Contains(p.key)).OrderBy(p => (p.centre - home).sqrMagnitude).Select(p => $"{sites.ThemeOf(p).id} {(p.centre - home).magnitude / 1000f:0} km")));
        }
    }

    static IEnumerable<(string file, string text)> OfShips() => Directory.GetFiles("unity/Assets/Resources/" + HulkRecipe.Folder, "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList();

    static void Ships(int from, int to)
    {
        var known = OfShips().First();
        var recipe = HulkRecipe.Of(known.text, known.file);
        var by = new HulkCitiesFirst(new LandFirstCities(Array.Empty<(string, string)>()), OfShips());
        var orders = new List<(int world, CityOrder order)>();
        for (int world = from; world <= to; world++)
        {
            IslandWorld.Use(new IslandWorld());
            var all = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
            var sites = WorldSites.Make(world, all);
            var own = all.FirstOrDefault(p => sites.ThemeOf(p)?.id == recipe.kind);
            if (own == null) Console.WriteLine($"world {world}: has no city of ships");
            else orders.Add((world, sites.OrderOf(own)));
        }
        var said = new string[orders.Count];
        var why = new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
        int found = 0, first = 0;
        Parallel.For(0, orders.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            var (world, order) = orders[k];
            var o = new System.Text.StringBuilder($"world {world}:");
            for (int turn = 0; turn < FirstIslands.Turns; turn++)
            {
                var laid = HulkCitiesFirst.Laid(new IslandShape(by.Island(order.theme, world, order.key, turn)), order, recipe, out var refused);
                if (laid != null)
                {
                    o.Append($" TAKEN at turn {turn}, {laid.plan.Houses} ships lived in, {laid.plan.people} people, swell {laid.plan.ships.swell:0.00}");
                    System.Threading.Interlocked.Increment(ref found);
                    if (turn == 0) System.Threading.Interlocked.Increment(ref first);
                    break;
                }
                foreach (string r in refused) why.AddOrUpdate(r.Split(':')[0], 1, (_, n) => n + 1);
                o.Append($"\n    {turn}: {string.Join("; ", refused)}");
            }
            said[k] = o.ToString();
        });
        foreach (string s in said) Console.WriteLine(s);
        Console.WriteLine($"{orders.Count} worlds with a city of ships, {found} find an island, {first} of them the first one tried; refused for: {string.Join("; ", why.OrderByDescending(w => w.Value).Select(w => $"{w.Key} {w.Value}"))}");
    }

    static void Stands(string kind, int seeds)
    {
        var recipe = CityRecipes.Kept(kind);
        LandFirst.By = new LandFirstCities(new[] { (kind + ".json", File.ReadAllText(Path.Combine(Folder, kind + ".json"))) }, null, CityRecipes.TownsKept());
        var order = new CityOrder { theme = CityRecipes.ThemeOf(recipe), name = recipe.name, key = 1, weatherFrom = WorldSites.WeatherFrom(WorldSites.GameSeed) };
        var rows = new string[seeds];
        Parallel.For(0, seeds, new ParallelOptions { MaxDegreeOfParallelism = 4 }, seed =>
        {
            var shape = new IslandShape(FreshIsland.Shape(recipe.land, seed).recipe);
            var said = new CityPromises(new FreshCity(shape, order.weatherFrom, order.key, recipe));
            var laid = LandFirst.By.Lay(new IslandShape(shape.recipe), order);
            if (laid != null) FittedOut.Finish(new IslandShape(shape.recipe) { worn = laid.ground, beds = laid.beds }, laid.plan, order.key);
            string so = laid == null ? "REFUSED" : laid.plan.slip is { Holds: true } ? "taken" : $"REFUSED, no slip ({(laid.plan.shipyard == null ? "no place for the yard" : $"{laid.plan.slip.depth:0.0} m deep at its foot, {laid.plan.slip.wayOut.Count} points of a way out")})";
            rows[seed] = $"{kind} {seed}: {so}, homes {said.city.plots.Houses}, full {said.full:0.00}, seen {said.seen:0.00}, wrong {said.Wrong}; {string.Join("; ", said.all.Where(p => !p.Kept).Select(p => $"{p.name} {p.wrong.Count}, {p.wrong[0]}"))}";
        });
        foreach (var r in rows) Console.WriteLine(r);
    }

    static void Towns(string kind, string[] towns, int[] seeds)
    {
        var recipe = CityRecipes.Kept(kind);
        var rows = new string[seeds.Length];
        Parallel.For(0, seeds.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, n =>
        {
            var city = new FreshCity(FreshIsland.Shape(recipe.land, seeds[n]), WorldSites.WeatherFrom(WorldSites.GameSeed), 1, recipe);
            var laid = CityTowns.Lay(city, towns.Select(t => CityRecipes.KeptTown(kind, t)), 1);
            var said = laid.Select(t => (t, p: new CityPromises(t.laid)));
            rows[n] = $"{kind} {seeds[n]}: " + string.Join("; ", city.Plan.absent.Concat(said.Select(s => $"{s.t.recipe.name} {s.t.site.found}, {s.t.site.fromTheCity:0} m off, {s.t.laid.plots.Houses} of {s.t.recipe.Homes} homes, wrong {s.p.Wrong}: {string.Join("; ", s.p.all.Where(p => !p.Kept).Select(p => p.wrong[0]))}")));
        });
        foreach (var r in rows) Console.WriteLine(r);
    }

    static void Takes(string kind, int seeds, int winds)
    {
        var recipe = CityRecipes.Kept(kind);
        var rows = new string[seeds * winds];
        Parallel.For(0, rows.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, n =>
        {
            int seed = n / winds, w = n % winds;
            float a = w * Mathf.PI * 2f / winds;
            var shape = FreshIsland.Shape(recipe.land, seed);
            FreshCity city;
            try { city = new FreshCity(shape, new Vector2(Mathf.Cos(a), Mathf.Sin(a)), seed, recipe); }
            catch (Exception e)
            {
                rows[n] = $"{kind} {seed} wind {w}: BROKE, {e.Message}";
                return;
            }
            var said = new CityPromises(city);
            rows[n] = $"{kind} {seed} wind {w}: dry pier {LandFirstCities.DryPier(p => city.land.bed[p], city.Plan):0} m of {(city.Plan.quayEnd - city.Plan.quay).magnitude:0}, wrong {said.Wrong}, homes {city.plots.Houses}, full {said.full:0.00}, seen {said.seen:0.00}, land {CityIslands.LandOf(shape.recipe, shape) / 1e6f:0.00} km2, reach {shape.recipe.Reach:0}; {string.Join("; ", said.all.Where(p => !p.Kept).Select(p => $"{p.name} {p.wrong.Count}"))}";
        });
        foreach (var r in rows) Console.WriteLine(r);
    }
}
