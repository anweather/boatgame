using System.Collections.Generic;
using UnityEngine;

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

    public static IslandSites Settle(IslandShape shape, SiteGrant grant)
    {
        var plan = SitePlanner.Plan(shape, grant);
        Shape(shape, plan);
        return plan;
    }

    public static void Shape(IslandShape shape, IslandSites plan)
    {
        shape.works.Clear();
        foreach (var site in plan.sites)
        {
            float r = site.type.radius, ground = shape.Natural(site.at);
            switch (site.type.work)
            {
                case SiteWork.City:
                    shape.works.Add(new Earthwork { kind = EarthworkKind.Level, at = site.at, radius = r * 0.85f, rim = r * 0.4f, level = Mathf.Clamp(ground, 2.5f, 12f), terraces = 3, terrace = Mathf.Clamp(shape.recipe.peak * 0.06f, 1.5f, 4f) });
                    var landings = IslandCheck.Landings(shape);
                    if (landings.Count > 0)
                    {
                        var shore = landings[0].shore;
                        foreach (var l in landings)
                            if ((l.shore - site.at).sqrMagnitude < (shore - site.at).sqrMagnitude) shore = l.shore;
                        var seaward = (shore - site.at).sqrMagnitude > 1f ? (shore - site.at).normalized : Vector2.up;
                        shape.works.Add(new Earthwork { kind = EarthworkKind.Harbour, at = shore + seaward * 45f, radius = r * 0.7f, depth = 4f });
                    }
                    break;
                case SiteWork.Crag:
                    shape.works.Add(new Earthwork { kind = EarthworkKind.Crag, at = site.at, radius = r * 1.1f, level = Mathf.Max(ground + 14f, 22f) });
                    break;
                case SiteWork.Knoll:
                    shape.works.Add(new Earthwork { kind = EarthworkKind.Crag, at = site.at, radius = r * 1.6f, level = ground + 8f });
                    break;
                case SiteWork.Platform:
                    shape.works.Add(new Earthwork { kind = EarthworkKind.Level, at = site.at, radius = r * 0.9f, rim = r * 0.35f, level = Mathf.Max(ground, 1.5f) });
                    break;
            }
        }
        if (shape.works.Count > 0 && !IslandCheck.Fit(shape)) shape.works.RemoveAll(w => w.kind == EarthworkKind.Harbour);
        foreach (var site in plan.sites) site.height = shape.Height(site.at);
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
