using System.Collections.Generic;

// The island maker's way in (D24): the island of a square from the world's seed, its recipe rolled and shaped, then checked; one that fails is shaped again from the next seed of the same recipe, and at the last its cliffs and reef are taken away, so every island has a beach to land on. The same square always makes the same island (D2).
public static class IslandMaker
{
    public const int Tries = 6;

    public static IslandShape For(int worldSeed, int i, int j) => Fitted(IslandRecipe.Roll(worldSeed, i, j), out _);

    public static IslandShape Fitted(IslandRecipe recipe, out int tries)
    {
        int first = recipe.seed;
        for (tries = 1; tries <= Tries; tries++)
        {
            var shape = new IslandShape(recipe);
            if (IslandCheck.Fit(shape)) return shape;
            var next = IslandRecipe.Of(recipe.biome, first + tries * 7919);
            next.warmth = recipe.warmth;
            next.wetness = recipe.wetness;
            next.strangeness = recipe.strangeness;
            recipe = next;
        }
        recipe.cliffs = 0f;
        recipe.reef = ReefKind.None;
        recipe.beaches = (int)IslandRecipe.MostBeaches;
        return new IslandShape(recipe);
    }

    public static List<IslandShape> Sheet(int worldSeed, int count)
    {
        var all = new List<IslandShape>();
        for (int k = 0; k < count; k++)
        {
            var b = Biomes.All[k % Biomes.All.Length];
            all.Add(Fitted(IslandRecipe.Of(b, worldSeed * 131 + k * 977), out _));
        }
        return all;
    }
}
