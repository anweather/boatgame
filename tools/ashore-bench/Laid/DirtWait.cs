// What -dirt-stays, or with `life-wait` in its place -life-first, adds to the wait until a great city stands (#1819), as far as plain sums go: `ashorelaid.dll dirt-wait <kind>:<world> -land-first [-life-first]` lays the world, settles the city's island and makes every raising step of it, first without the switch and then with it, twice each, and says the seconds of each part beside what was planned and made: the cities planned to choose the islands, the plants, the stones, the triangles, the bytes of the pictures.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public static class DirtWait
{
    sealed class Counting : ILandFirst
    {
        readonly ILandFirst by;
        public int laid;

        public Counting(ILandFirst by) => this.by = by;

        public string Shipped => by.Shipped;

        public string WordsOf(CityTheme theme) => by.WordsOf(theme);

        public string PrintOf(CityTheme theme) => by.PrintOf(theme);

        public IslandRecipe Island(CityTheme theme, int worldSeed, int key, int turn) => by.Island(theme, worldSeed, key, turn);

        public LaidFirst Lay(IslandShape shape, CityOrder order)
        {
            System.Threading.Interlocked.Increment(ref laid);
            return by.Lay(shape, order);
        }

        public ShipsMade Ships(CityPlan plan) => by.Ships(plan);
    }

    static void Life(bool on)
    {
        var given = CommandLine.Given.Where(a => a != LifeFirst.Flag);
        typeof(CommandLine).GetField("given", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).SetValue(null, (on ? given.Append(LifeFirst.Flag) : given).ToArray());
    }

    public static int Said(string city, Func<bool, ILandFirst> first, bool life = false)
    {
        var words = city.Split(':');
        int world = int.Parse(words[1]);
        IslandPlantsSwitch.On = UnderfootLook.On = true;
        MadeIslands.Use();
        var said = new List<Dictionary<string, string>>();
        for (int k = 0; k < 4; k++)
        {
            if (life) Life(k % 2 == 1);
            said.Add(One(words[0], world, new Counting(first(!life && k % 2 == 1))));
        }
        Console.WriteLine($"| {city} | without | with | again without | again with |\n|---|---|---|---|---|");
        foreach (string row in said.SelectMany(s => s.Keys).Distinct()) Console.WriteLine($"| {row} | {string.Join(" | ", said.Select(s => s.TryGetValue(row, out var v) ? v : ""))} |");
        return 0;
    }

    static Dictionary<string, string> One(string kind, int world, Counting by)
    {
        var rows = new Dictionary<string, string>();
        double sum = 0.0;
        T Timed<T>(string name, Func<T> of)
        {
            GC.Collect();
            var clock = Stopwatch.StartNew();
            var made = of();
            double took = clock.Elapsed.TotalSeconds;
            sum += took;
            if (took > 0.02 || !name.EndsWith("Step")) rows[name + ", s"] = $"{took:0.00}";
            return made;
        }
        LandFirst.By = by;
        IslandWorld.Use(new IslandWorld());
        var placed = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
        var sites = Timed("the world laid", () => WorldSites.Make(world, placed));
        rows["cities planned to choose islands"] = by.laid.ToString();
        by.laid = 0;
        var p = placed.First(o => sites.cityKeys.Contains(o.key) && sites.ThemeOf(o.key).id == kind);
        var shape = IslandMaker.Fitted(p.recipe, out _);
        var here = Timed("the island settled", () => IslandMaker.Settle(shape, sites.GrantOf(p), sites.OrderOf(p)));
        rows["cities planned to settle it"] = by.laid.ToString();
        var r = shape.recipe;
        var plan = new IslandPlan { kind = IslandKind.High, seed = r.seed, centre = p.centre, half = Mathf.Ceil(r.Reach / 8f) * 8f, radius = r.radius, stretch = r.stretch, turn = r.turn, rough = r.rough, peak = r.peak, birdsWheel = r.biome.birdsWheel, palms = 0f, rocks = 0 };
        plan.GridPoints(out float step);
        var bare = new CityBare(here.city, plan.half);
        (plan.bare, plan.built) = (bare.Bare, bare.built);
        var ground = new MadeGround(shape, plan.half, step);
        Timed("the ground asked", () =>
        {
            ground.Warm();
            return 0;
        });
        plan.made = ground;
        plan.streetsByTheMetre = CityFloors.On;
        Timed("the plants handed", () => IslandPlantsHanded.Fill(plan, shape, here, world, ground));
        var island = new RaisedIsland(plan, world);
        foreach (var make in RaisingStep.ByMake)
            Timed(make.GetType().Name, () =>
            {
                make.Make(island);
                return 0;
            });
        var floor = Timed("the sea's floor", () => SeaFloorLies.Of(ground, island.heights, island.n, island.step, plan.half));
        rows["all of it, s"] = $"{sum:0.00}";
        rows["homes"] = here.city.Houses.ToString();
        rows["plants"] = Stands.Today(island).Sum(s => s.places.Count).ToString();
        rows["rocks"] = island.Of<RocksStep.Made>().rocks?.rocks.Count.ToString();
        rows["points of the ground"] = (island.n * island.n).ToString();
        rows["pictures of the dirt, KB"] = $"{((island.Of<UnderfootStep.Made>().runnels?.dots.Length ?? 0) + (island.Of<UnderfootStep.Made>().leftFine?.dots.Length ?? 0) + (floor?.Length ?? 0)) / 1024}";
        rows["kept on the disk, MB"] = $"{IslandsKept.Bytes("wait", shape, here).Length / 1048576f:0.0}";
        return rows;
    }
}
