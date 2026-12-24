// The island tool's `not-drawn [first seed] [last seed] [city]`: over the seeds given (1 to 10), what each great city's plan lays that its kit has no piece for, the city nearest to home first: how many a city on average and at most, with what else its kit lacks altogether (people, a door's lamp, a stair, the countryside's pieces). A piece here is what a player's build leaves out and the Editor marks in magenta (Undrawn). Counted by the plan's own list and the waterfront's moorings, before the few the scene leaves out for want of room; with the triangles of those it does draw.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

[PlaceTool("not-drawn")]
public static class NotDrawnTool
{
    public sealed class Laid
    {
        public int seed;
        public string name, city;
        public float km;
        public int stairs;
        public readonly SortedDictionary<string, int> kinds = new();
    }

    public static bool Lacks(string city, string kind) => KitBuildings.Face(city).StreetPiece(kind) == null && !KitBuildings.DrawsPlain(KitBuildings.City(city), kind);

    public static Laid Count(CityPlan plan)
    {
        var laid = new Laid { name = plan.name, city = plan.theme.kit, stairs = plan.stairs.Count };
        foreach (var f in plan.furniture) laid.kinds[f.kind] = laid.kinds.GetValueOrDefault(f.kind) + 1;
        int moorings = plan.waterfront.Where(e => e.kind == CityEdgeKind.Quay).Sum(e => e.moorings.Count);
        if (moorings > 0) laid.kinds["bollard"] = laid.kinds.GetValueOrDefault("bollard") + moorings;
        return laid;
    }

    public static List<string> LackedAltogether(KitCity kit)
    {
        var lacked = new List<string>();
        if (kit.people == null) lacked.Add("people");
        if (kit.doorLamp == null) lacked.Add("door lamp");
        if (kit.stair == null) lacked.Add("stair");
        if (kit.fieldWall == null) lacked.Add("field wall");
        lacked.AddRange(((SettlementRole[])Enum.GetValues(typeof(SettlementRole))).Where(r => kit.SettlementPiece(r) == null).Select(r => KitBuildings.KindOf(r)));
        return lacked;
    }

    public static int Run(string[] args)
    {
        int from = args.Length > 1 ? int.Parse(args[1]) : 1, to = args.Length > 2 ? int.Parse(args[2]) : 10;
        string only = args.Length > 3 ? args[3] : null;
        var asked = new List<(int seed, PlacedIsland island, WorldSites sites)>();
        foreach (var world in Enumerable.Range(from, to - from + 1).AsParallel().AsOrdered().Select(seed =>
        {
            var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
            var sites = WorldSites.Make(seed, placed);
            return sites.cityKeys.Where(k => only == null || sites.ThemeOf(k).kit == only).Select(k => (seed, placed.First(p => p.key == k), sites)).ToList();
        })) asked.AddRange(world);
        var laid = new Laid[asked.Count];
        Parallel.For(0, asked.Count, k =>
        {
            var (seed, island, sites) = asked[k];
            laid[k] = Count(IslandsKeptInTheCore.Settled(seed, island, SiteGrant.City, sites.OrderOf(island)).Item2.city);
            laid[k].seed = seed;
            laid[k].km = World.Distance(island.centre, World.HomeCentre) / 1000f;
        });
        foreach (var of in laid.GroupBy(c => c.city).OrderBy(g => g.Min(c => c.km)))
        {
            var kit = KitBuildings.City(of.Key);
            Console.WriteLine($"## {kit.id}: {of.Count()} cities, the nearest {of.Min(c => c.km):0} km from home ({string.Join(", ", of.OrderBy(c => c.km).Select(c => $"seed {c.seed} {c.name} {c.km:0} km"))})");
            Console.WriteLine("| piece | a city | the most | drawn |");
            Console.WriteLine("|---|---|---|---|");
            foreach (var kind in of.SelectMany(c => c.kinds.Keys).Distinct().OrderByDescending(k => of.Average(c => c.kinds.GetValueOrDefault(k))))
                Console.WriteLine($"| {kind} | {of.Average(c => c.kinds.GetValueOrDefault(kind)):0} | {of.Max(c => c.kinds.GetValueOrDefault(kind))} | {(Lacks(kit.id, kind) ? "no" : kit.StreetPiece(kind) ?? "plain")} |");
            var drawn = of.SelectMany(c => c.kinds.Keys).Distinct().Where(k => kit.StreetPiece(k) != null).ToDictionary(k => k, k => KitBuildings.Furniture(kit.id, kit.StreetPiece(k)));
            Console.WriteLine($"drawn in a city: {of.Average(c => c.kinds.Where(k => drawn.ContainsKey(k.Key)).Sum(k => k.Value * drawn[k.Key].NearTriangles)):0} triangles near, in {drawn.Values.SelectMany(r => r.Looks).Distinct().Count()} looks, a draw a look in each 64 m tile; the dearest {string.Join(", ", drawn.Values.GroupBy(r => r.type).Select(g => g.First()).OrderByDescending(r => r.NearTriangles).Take(3).Select(r => $"{r.type} {r.NearTriangles}"))}");
            Console.WriteLine($"left out of a city: {of.Average(c => c.kinds.Where(k => Lacks(kit.id, k.Key)).Sum(k => k.Value)):0} pieces; stairs {of.Average(c => c.stairs):0.0}; lacked altogether: {string.Join(", ", LackedAltogether(kit))}");
            Console.WriteLine();
        }
        return 0;
    }
}
