// What is already made and where it lies from home (the brief's second question): each kind of island with its view, seat and hearth, the twelve animals by the kinds of island that may hold them (AshoreTable, on its own branch, read here as a list), the homes on ordinary islands by whose people live there, the three creatures of legend and the cities by nearness (the song's five lines are kept by the first five, SongPieces); on how many worlds one lies in an evening's reach by the raft as built, by the raft with her shelter and by the ship, and how far off the nearest is.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class Made
{
    public const float RaftKm = 27f, ShipKm = 60f;

    static readonly (string animal, string[] kinds)[] Animals =
    {
        ("crabs", new[] { "thorn", "birdmount", "palms", "jungle", "mangrove", "cone" }),
        ("gulls", new[] { "downs", "thorn", "birdmount", "pines", "palms", "jungle", "mangrove", "organ", "cone", "moor" }),
        ("goats", new[] { "thorn", "cone" }),
        ("geese", new[] { "downs", "cone", "moor" }),
        ("rabbits", new[] { "downs", "pines", "organ" }),
        ("puffins", new[] { "birdmount", "organ", "moor" }),
        ("fruit bats", new[] { "palms", "jungle", "mangrove" }),
        ("frogs and fireflies", new[] { "downs", "thorn", "birdmount", "pines", "palms", "jungle", "mangrove", "organ", "cone", "moor" }),
        ("larks", new[] { "downs", "thorn", "birdmount", "moor" }),
        ("deer", new[] { "downs", "pines" }),
        ("seals", new[] { "birdmount", "pines", "organ", "moor" }),
    };

    sealed class Near
    {
        public readonly List<float> nearest = new();
        public int raft, sheltered, ship;
    }

    public static string Table(IEnumerable<int> seeds)
    {
        var rows = new Dictionary<string, Near>();
        int worlds = 0;
        foreach (int seed in seeds)
        {
            worlds++;
            var w = EveningWorld.Of(seed);
            var sea = new EveningSea(w);
            foreach (var i in w.isles) sea.sighted.Add(i.key);
            void Row(string name, Func<Isle, bool> fits, float farther = float.PositiveInfinity)
            {
                if (!rows.TryGetValue(name, out var row)) rows[name] = row = new Near();
                float Way(float hop) => w.isles.Where(fits).Select(i => sea.WayKm(EveningWorld.HomeKey, i.key, hop)).DefaultIfEmpty(float.PositiveInfinity).Min();
                float straight = Math.Min(farther, Way(1000f));
                row.nearest.Add(straight);
                if (Way(8f) <= RaftKm) row.raft++;
                if (Way(14f) <= RaftKm) row.sheltered++;
                if (straight <= ShipKm) row.ship++;
            }
            foreach (var b in Biomes.All) Row($"{b.name}", i => !i.HandMade && i.people != SettlementKind.City && i.biome == b.id);
            foreach (var (animal, kinds) in Animals) Row($"{animal}", i => !i.HandMade && i.people != SettlementKind.City && kinds.Contains(i.biome));
            foreach (var folk in CityThemes.All.Select(t => t.id)) Row($"homes of the {folk} people", i => i.people is SettlementKind.Farmstead or SettlementKind.SmallVillage && i.folk == folk);
            Row("homes of any people", i => i.people is SettlementKind.Farmstead or SettlementKind.SmallVillage);
            var (placed, sites) = LegendGrounds.WorldOf(seed);
            float Least(IEnumerable<PlacedIsland> of) => of.Select(LegendGrounds.FromHome).DefaultIfEmpty(float.PositiveInfinity).Min();
            Row("the giant bird's shadow", i => i.legend == "the great shadow", Least(LegendGrounds.Shadowed(placed, sites)));
            Row("the island of dinosaurs", i => i.legend == "dinosaurs", Least(placed.Where(p => p.key == sites.dinosaurKey)));
            Row("the glowing tracks", i => i.legend == "the glowing tracks", Least(LegendGrounds.Mossed(placed, sites)));
            var cities = placed.Where(p => sites.GrantOf(p) == SiteGrant.City).OrderBy(LegendGrounds.FromHome).ToList();
            for (int k = 0; k < 5; k++)
            {
                int key = k < cities.Count ? cities[k].key : -1;
                Row($"city {k + 1} from home", i => i.key == key, k < cities.Count ? LegendGrounds.FromHome(cities[k]) : float.PositiveInfinity);
            }
        }
        var sb = new StringBuilder($"{worlds} worlds\n\n| | raft, 8 km hops | raft with her shelter, 14 km | ship | the nearest, km: least, middle, most |\n|---|---|---|---|---|\n");
        foreach (var (name, r) in rows)
        {
            r.nearest.Sort();
            string Km(float km) => float.IsInfinity(km) ? "none" : $"{km:0}";
            sb.Append($"| {name} | {r.raft} | {r.sheltered} | {r.ship} | {Km(r.nearest[0])}, {Km(r.nearest[r.nearest.Count / 2])}, {Km(r.nearest[^1])} |\n");
        }
        return sb.ToString();
    }
}
