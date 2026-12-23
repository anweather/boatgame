using System.Collections.Generic;
using UnityEngine;

// The one island of dinosaurs in a world (K44; the user, 2026-12-22: "a few, rarely seen"), chosen from the seed as the great cities are: a cloud jungle large enough for a huge animal, strange enough to be far out, where the ship can anchor and a long-neck has gentle ground enough in one piece, with trees on it, to walk, a stream runs if any has one, and no great site stands if there is a choice, never in the waters kept quiet round the Evening Door. A world with no such jungle has one made: of its large, strange islands the one whose warmth and wetness suit the jungle best becomes a jungle, its ground kept. Nobody lives there: its grant, Wild, plans no site with people in it. What lives there (NatureOf) is the jungle's own share of animals, with the long-necks and the pack and no jaguar.
public static class DinosaurIsland
{
    public const string Jungle = "jungle", Jaguar = "jaguar";
    public const float StrangeFrom = 0.5f, WettedTo = 0.9f;
    public const float GentleSlope = 0.42f, GentleLand = 60000f, GentleStep = 12f, GentleFrom = 2f, WoodedBelow = 0.7f;
    public const int Salt = 1634;

    public static PlacedIsland Choose(WorldSites w, List<PlacedIsland> placed)
    {
        var jungle = Biomes.Find(Jungle);
        var suited = new List<(int rank, float key, PlacedIsland p)>();
        var others = new List<(int rank, float key, PlacedIsland p)>();
        foreach (var p in placed)
        {
            var r = p.recipe;
            if (r.strangeness < StrangeFrom || SiteRules.SizeOf(r.EstimatedLand) != SiteSize.Large || w.GrantOf(p) == SiteGrant.City || WorldSites.Quiet(p)) continue;
            int great = w.GrantOf(p) == SiteGrant.Great ? 1 : 0;
            bool high = r.peak >= IslandMaker.RiverPeak;
            if (r.biome.id == Jungle) suited.Add((great + (high && r.wetness >= IslandMaker.RiverWetness ? 0 : 2), Seeded.Unit(w.worldSeed, p.key, Salt), p));
            else if (r.biome.id != WorldSites.GiantBiome) others.Add((great + (high ? 0 : 2), -jungle.Fit(r.warmth, r.wetness, jungle.strangeness), p));
        }
        return First(suited, r => r) ?? First(others, r => r.AsJungle(jungle));
    }

    public static IslandNature NatureOf(IslandRecipe recipe)
    {
        var life = IslandNature.For(recipe, SiteSize.Large);
        life.animals.RemoveAll(a => a.name == Jaguar);
        life.animals.Add(life.of.Animal(Natures.LongNeck));
        life.animals.Add(life.of.Animal(Natures.Raptors));
        return life;
    }

    static PlacedIsland First(List<(int rank, float key, PlacedIsland p)> of, System.Func<IslandRecipe, IslandRecipe> made)
    {
        of.Sort((a, b) => a.rank != b.rank ? a.rank.CompareTo(b.rank) : a.key != b.key ? a.key.CompareTo(b.key) : a.p.key.CompareTo(b.p.key));
        foreach (var (_, _, p) in of)
        {
            var recipe = made(p.recipe);
            var shape = IslandMaker.Fitted(recipe, out _);
            if (Gentle(shape) < GentleLand) continue;
            var best = ShipAccess.Best(shape);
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

    public static float Gentle(IslandShape shape)
    {
        float reach = shape.recipe.LandReach;
        int n = Mathf.CeilToInt(2f * reach / GentleStep) + 1, most = 0;
        var open = new bool[n * n];
        var h = new float[n * n];
        for (int c = 0; c < h.Length; c++) h[c] = shape.Natural(new Vector2(-reach + c % n * GentleStep, -reach + c / n * GentleStep));
        for (int y = 1; y < n - 1; y++)
            for (int x = 1; x < n - 1; x++)
            {
                int c = y * n + x;
                float gx = (h[c + 1] - h[c - 1]) / (2f * GentleStep), gy = (h[c + n] - h[c - n]) / (2f * GentleStep);
                open[c] = h[c] >= GentleFrom && gx * gx + gy * gy <= GentleSlope * GentleSlope;
            }
        var waiting = new Stack<int>();
        for (int from = 0; from < open.Length; from++)
        {
            if (!open[from]) continue;
            int land = 0;
            open[from] = false;
            waiting.Push(from);
            while (waiting.Count > 0)
            {
                int c = waiting.Pop();
                if (h[c] < WoodedBelow * shape.recipe.peak) land++;
                foreach (int o in new[] { c + 1, c - 1, c + n, c - n })
                {
                    if (!open[o]) continue;
                    open[o] = false;
                    waiting.Push(o);
                }
            }
            most = Mathf.Max(most, land);
        }
        return most * GentleStep * GentleStep;
    }

    static IslandRecipe AsJungle(this IslandRecipe r, Biome jungle)
    {
        var made = r.Bare();
        made.biome = jungle;
        made.wetness = Mathf.Max(r.wetness, WettedTo);
        return made;
    }
}
