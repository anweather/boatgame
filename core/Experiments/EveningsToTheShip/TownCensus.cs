// The towns of a world counted for the thought that each part of the ship is a town's own work (docs/design/studies/ship-from-the-towns.md): how far the five great cities lie from home and one another, and which villages, farmsteads and hermits lie about home, how far, in what hops a raft must dare to come there, on what ground each stands and which city it looks to.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class TownCensus
{
    sealed class Town
    {
        public int seed;
        public string biome, looksTo;
        public SettlementKind kind;
        public float km, hop;
    }

    static double At(List<double> v, double share)
    {
        v.Sort();
        return v.Count == 0 ? double.NaN : v[Math.Min(v.Count - 1, (int)(v.Count * share))];
    }

    static string Spread(IEnumerable<double> values)
    {
        var v = values.ToList();
        return $"{At(v, 0.5):0} ({At(v, 0.1):0} to {At(v, 0.9):0})";
    }

    static float HopTo(EveningSea sea, int key)
    {
        for (float r = 2f; r <= EveningCrew.DaresToKm; r += 1f)
            if (!float.IsInfinity(sea.WayKm(EveningWorld.HomeKey, key, r))) return r;
        return float.PositiveInfinity;
    }

    static readonly SettlementKind[] Lived = { SettlementKind.SmallVillage, SettlementKind.Farmstead, SettlementKind.Hermit, SettlementKind.GreatSite, SettlementKind.City };

    public static string Of(int from, int to)
    {
        var towns = new List<Town>();
        var byRank = new List<double>[WorldSites.Cities];
        for (int k = 0; k < byRank.Length; k++) byRank[k] = new List<double>();
        var apart = new List<double>();
        var themes = new SortedDictionary<string, int>(StringComparer.Ordinal);
        var nearest = new SortedDictionary<string, int>(StringComparer.Ordinal);
        var seeds = Enumerable.Range(from, to - from + 1).ToList();
        foreach (int seed in seeds)
        {
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            var sites = WorldSites.Make(seed, placed);
            var regions = CityRegions.Make(sites, placed);
            var order = regions.cityAt.Select((c, k) => (km: World.Distance(c, World.HomeCentre) / 1000f, theme: regions.cityThemes[k].id, at: c)).OrderBy(x => x.km).ToList();
            for (int k = 0; k < order.Count; k++)
            {
                byRank[k].Add(order[k].km);
                themes[order[k].theme] = themes.GetValueOrDefault(order[k].theme) + 1;
                apart.Add(order.Where((_, o) => o != k).Min(o => World.Distance(o.at, order[k].at)) / 1000f);
            }
            nearest[order[0].theme] = nearest.GetValueOrDefault(order[0].theme) + 1;
            var world = EveningWorld.Of(seed);
            var sea = new EveningSea(world);
            foreach (var i in world.isles) sea.sighted.Add(i.key);
            foreach (var i in world.isles)
            {
                if (i.people == null || i.key == EveningWorld.HomeKey) continue;
                var region = regions.byKey[i.key];
                towns.Add(new Town { seed = seed, biome = i.biome, kind = i.people.Value, km = sea.LegKm(EveningWorld.HomeKey, i.key), hop = HopTo(sea, i.key), looksTo = regions.cityThemes[region.city].id });
            }
        }
        var sb = new StringBuilder($"{seeds.Count} seeds\n\n| the city, by how near home | km from home, middle (a tenth to nine tenths) |\n|---|---|\n");
        for (int k = 0; k < byRank.Length; k++) sb.Append($"| {k + 1} | {Spread(byRank[k])} |\n");
        sb.Append($"\nkm from a city to the next: {Spread(apart)}\ncities of each kind, of {seeds.Count} worlds: {string.Join(", ", themes.Select(t => $"{t.Key} {t.Value}"))}\nthe nearest one's kind: {string.Join(", ", nearest.Select(t => $"{t.Key} {t.Value}"))}\n");
        sb.Append("\n| within the study's water (26 km of home, 9 km of the city) | a world | in 8 km hops | in 14 km hops | km from home |\n|---|---|---|---|---|\n");
        foreach (var kind in Lived)
        {
            var of = towns.Where(t => t.kind == kind).ToList();
            string PerWorld(Func<Town, bool> which) => Spread(seeds.Select(s => (double)of.Count(t => t.seed == s && which(t))));
            sb.Append($"| {kind} | {PerWorld(_ => true)} | {PerWorld(t => t.hop <= 8f)} | {PerWorld(t => t.hop <= 14f)} | {Spread(of.Select(t => (double)t.km))} |\n");
        }
        foreach (var (name, which) in new (string, Func<Town, bool>)[] { ("8 km", t => t.hop <= 8f), ("14 km", t => t.hop <= 14f), ("any", _ => true) })
        {
            var villages = towns.Where(t => which(t) && t.kind is SettlementKind.SmallVillage or SettlementKind.City && which(t)).ToList();
            var places = towns.Where(which).ToList();
            string Least(List<Town> of, Func<Town, string> by) => string.Join(", ", Enumerable.Range(1, 7).Select(n => $"{n}+ {100.0 * seeds.Count(s => of.Where(t => t.seed == s).Select(by).Distinct().Count() >= n) / seeds.Count:0}%"));
            sb.Append($"\nhops of {name}: kinds of city the villages look to: {Least(villages, t => t.looksTo)}\nvillages and the city, kinds of ground: {Least(villages, t => t.biome)}\nevery lived-in place, kinds of ground: {Least(places, t => t.biome)}\nnumber of villages and the city: {string.Join(", ", Enumerable.Range(1, 10).Select(n => $"{n}+ {100.0 * seeds.Count(s => villages.Count(t => t.seed == s) >= n) / seeds.Count:0}%"))}\n");
        }
        sb.Append($"\nground the villages and the city stand on, of all of them: {string.Join(", ", towns.Where(t => t.kind is SettlementKind.SmallVillage or SettlementKind.City).GroupBy(t => t.biome).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}"))}\n");
        return sb.ToString();
    }
}
