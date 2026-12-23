// The island tool's `island-homes [from seed] [to seed] [csv]` (the ordinary islands' homes): every farmstead and village the plan puts on a made island that is not a city's, with its size, the ground it stands on (its biome, height, slope and way to the shore), its island's size, how far it is from home and whose people it is by the nearest city; a table by seed, and one line a settlement in the csv for the map.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

[PlaceTool("island-homes")]
public static class IslandHomesTool
{
    public sealed class Found
    {
        public int seed, key, rooms;
        public string kind, biome, people, name;
        public SiteSize size;
        public float height, slope, shore, km, cityKm;
        public Vector2 island, at;
    }

    public static string KindOf(IslandSite site) => site.type.id == "farmstead" ? "farmstead" : site.type.id != "village" ? null : site.rooms <= IslandHomes.HamletMost ? "hamlet" : "small village";

    public static List<Found> Of(int seed, out int islands, out WorldSites world)
    {
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        var sites = WorldSites.Make(seed, placed);
        world = sites;
        islands = placed.Count;
        var list = new List<Found>();
        Parallel.ForEach(placed.Where(p => sites.GrantOf(p) != SiteGrant.City), p =>
        {
            var (shape, plan) = IslandsKeptInTheCore.Settled(seed, p, sites.GrantOf(p), null);
            foreach (var s in plan.sites)
            {
                string kind = KindOf(s);
                if (kind == null) continue;
                const float d = 6f;
                float slope = new Vector2(shape.Height(s.at + new Vector2(d, 0f)) - shape.Height(s.at - new Vector2(d, 0f)), shape.Height(s.at + new Vector2(0f, d)) - shape.Height(s.at - new Vector2(0f, d))).magnitude / (2f * d);
                float shore = IslandCheck.Landings(shape).Select(l => (l.shore - s.at).magnitude).DefaultIfEmpty(-1f).Min();
                int city = sites.cityKeys.OrderBy(k => World.Distance(sites.CentreOf(k), p.centre)).First();
                var f = new Found { seed = seed, key = p.key, rooms = s.rooms, kind = kind, biome = p.recipe.biome.id, people = sites.ThemeOf(city).id, name = sites.NameOf(p.key), size = plan.size, height = shape.Height(s.at), slope = slope, shore = shore, km = World.Distance(p.centre, World.HomeCentre) / 1000f, cityKm = World.Distance(p.centre, sites.CentreOf(city)) / 1000f, island = p.centre, at = s.at };
                lock (list) list.Add(f);
            }
        });
        return list.OrderBy(f => f.km).ThenBy(f => f.at.x).ToList();
    }

    public static int Run(string[] args)
    {
        int from = args.Length > 1 ? int.Parse(args[1]) : 1, to = args.Length > 2 ? int.Parse(args[2]) : from;
        var all = new List<Found>();
        Console.WriteLine("| seed | islands | farmsteads | hamlets | small villages | with homes | nearest city's people, by settlements | the ten nearest home |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|");
        var cities = new List<string>();
        for (int seed = from; seed <= to; seed++)
        {
            var list = Of(seed, out int islands, out var world);
            all.AddRange(list);
            foreach (int k in world.cityKeys) cities.Add($"{seed},{world.ThemeOf(k).id},{world.CentreOf(k).x:0},{world.CentreOf(k).y:0}");
            string By(IEnumerable<Found> f) => string.Join(", ", f.GroupBy(x => x.people).OrderByDescending(x => x.Count()).Select(x => $"{x.Key} {x.Count()}"));
            Console.WriteLine($"| {seed} | {islands} | {list.Count(x => x.kind == "farmstead")} | {list.Count(x => x.kind == "hamlet")} | {list.Count(x => x.kind == "small village")} | {list.Select(x => x.key).Distinct().Count()} | {By(list)} | {By(list.Take(10))} |");
        }
        if (args.Length <= 3) return 0;
        string N(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
        File.WriteAllLines(args[3], new[] { "seed,key,name,kind,homes,people,biome,island,height,slope,shore,km,cityKm,x,z,sx,sz" }.Concat(all.Select(f => $"{f.seed},{f.key},{f.name},{f.kind},{f.rooms},{f.people},{f.biome},{f.size},{N(f.height)},{N(f.slope)},{N(f.shore)},{N(f.km)},{N(f.cityKm)},{N(f.island.x)},{N(f.island.y)},{N(f.at.x)},{N(f.at.y)}")));
        File.WriteAllLines(Path.ChangeExtension(args[3], ".cities.csv"), cities);
        return 0;
    }
}
