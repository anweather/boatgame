using System.Collections.Generic;
using UnityEngine;

// The trial of a made island's ground asked of its recipe (experiment #1208, off by default): once a world's islands are placed and its cities chosen, -sand-spits gives each island that suits it the steady belt wind at its place, never a city's. An island is fitted as it was first, so it is the same island with a trial or without, and the trial's ground is kept only when the island still passes its checks, its reef's gap is still a way in, and it keeps its landings.
public static class IslandTrials
{
    public static bool Asked(IslandRecipe r) => r.SandWind != Vector2.zero;

    public static void Ask(int worldSeed, List<PlacedIsland> placed, WorldSites sites) => Ask(worldSeed, placed, sites, SandSpits.On);

    public static void Ask(int worldSeed, List<PlacedIsland> placed, WorldSites sites, bool spits)
    {
        if (!spits) return;
        foreach (var p in placed)
        {
            if (sites.cityKeys.Contains(p.key) || p.recipe.Grown) continue;
            var wind = SandSpits.Suits(p.recipe) && WindOverLand.Steady != null ? WindOverLand.Steady(worldSeed, p.centre) : Vector2.zero;
            if (wind.sqrMagnitude >= 1e-6f) p.recipe = p.recipe.WithTrials(wind.normalized);
        }
    }

    public static IslandShape Fitted(IslandRecipe recipe, out int tries)
    {
        var shape = IslandMaker.Fitted(recipe.WithTrials(Vector2.zero), out tries);
        if (recipe.SandWind != Vector2.zero && SandSpits.Suits(shape.recipe)) shape = KeptWith(shape, shape.recipe.WithTrials(recipe.SandWind));
        return shape;
    }

    static IslandShape KeptWith(IslandShape before, IslandRecipe recipe)
    {
        var after = new IslandShape(recipe);
        if (!after.sand.Any) return before;
        if (GapIsAWayIn(before) && !GapIsAWayIn(after)) return before;
        return KeepsEvery(IslandCheck.Landings(before), IslandCheck.Landings(after)) && IslandCheck.Fit(after) ? after : before;
    }

    public static bool KeepsEvery(List<Landing> before, List<Landing> after)
    {
        foreach (var l in before)
            if (!after.Exists(x => Mathf.Abs(Mathf.DeltaAngle(x.bearing, l.bearing)) <= Mathf.Max(l.arc, x.arc) * 0.5f + IslandCheck.BearingStep)) return false;
        return true;
    }

    public static bool GapIsAWayIn(IslandShape shape) => shape.recipe.reef != ReefKind.None && IslandCheck.Landable(shape.Height, p => shape.GroundAt(p), IslandShape.Compass(shape.beachBearings[0]), shape.recipe.Reach, out _);
}
