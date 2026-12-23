using System.Collections.Generic;
using UnityEngine;

// The one island of dinosaurs in a world (K44; the user, 2026-12-22: "a few, rarely seen"), chosen from the seed as the great cities are: a cloud jungle large enough for a huge animal, strange enough to be far out, where the ship can anchor, a stream runs if any has one, and no great site stands if there is a choice. A world with no such jungle has one made: of its large, strange islands the one whose warmth and wetness suit the jungle best becomes a jungle, its ground kept. Nobody lives there: its grant, Wild, plans no site with people in it.
public static class DinosaurIsland
{
    public const string Jungle = "jungle";
    public const float StrangeFrom = 0.5f, WettedTo = 0.9f;
    public const int Salt = 1634;

    public static PlacedIsland Choose(WorldSites w, List<PlacedIsland> placed)
    {
        var jungle = Biomes.Find(Jungle);
        var suited = new List<(int rank, float key, PlacedIsland p)>();
        var others = new List<(int rank, float key, PlacedIsland p)>();
        foreach (var p in placed)
        {
            var r = p.recipe;
            if (r.strangeness < StrangeFrom || SiteRules.SizeOf(r.EstimatedLand) != SiteSize.Large || w.GrantOf(p) == SiteGrant.City) continue;
            int great = w.GrantOf(p) == SiteGrant.Great ? 1 : 0;
            bool high = r.peak >= IslandMaker.RiverPeak;
            if (r.biome.id == Jungle) suited.Add((great + (high && r.wetness >= IslandMaker.RiverWetness ? 0 : 2), Seeded.Unit(w.worldSeed, p.key, Salt), p));
            else if (r.biome.id != WorldSites.GiantBiome) others.Add((great + (high ? 0 : 2), -jungle.Fit(r.warmth, r.wetness, jungle.strangeness), p));
        }
        return First(suited, r => r) ?? First(others, r => r.AsJungle(jungle));
    }

    static PlacedIsland First(List<(int rank, float key, PlacedIsland p)> of, System.Func<IslandRecipe, IslandRecipe> made)
    {
        of.Sort((a, b) => a.rank != b.rank ? a.rank.CompareTo(b.rank) : a.key != b.key ? a.key.CompareTo(b.key) : a.p.key.CompareTo(b.p.key));
        foreach (var (_, _, p) in of)
        {
            var recipe = made(p.recipe);
            var best = ShipAccess.Best(IslandMaker.Fitted(recipe, out _));
            if (best == null || best.row > ShipAccess.LongestRow) continue;
            if (recipe != p.recipe)
            {
                p.asPlaced ??= p.recipe;
                p.recipe = recipe;
            }
            return p;
        }
        return null;
    }

    static IslandRecipe AsJungle(this IslandRecipe r, Biome jungle)
    {
        var made = r.Bare();
        made.biome = jungle;
        made.wetness = Mathf.Max(r.wetness, WettedTo);
        return made;
    }
}
