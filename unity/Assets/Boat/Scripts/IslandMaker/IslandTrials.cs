using System.Collections.Generic;
using UnityEngine;

// The two trials of a made island's ground asked of its recipe (experiments #1208 and #1300, both off by default): once a world's islands are placed and its cities chosen, -sand-spits gives each island that suits it the steady belt wind at its place and -slid-flank marks the high islands its rule picks, never a city's. An island is fitted as it was first, so it is the same island with a trial or without, and the trial's ground is kept only when the island still passes its checks, its reef's gap is still a way in, and it keeps its landings: every one with the sand, one at least off the slide's scar.
public static class IslandTrials
{
    public static bool Asked(IslandRecipe r) => r.slid || r.SandWind != Vector2.zero;

    public static void Ask(int worldSeed, List<PlacedIsland> placed, WorldSites sites) => Ask(worldSeed, placed, sites, SandSpits.On, SlidFlank.On);

    public static void Ask(int worldSeed, List<PlacedIsland> placed, WorldSites sites, bool spits, bool slides)
    {
        if (!spits && !slides) return;
        foreach (var p in placed)
        {
            if (sites.cityKeys.Contains(p.key) || p.recipe.Grown) continue;
            bool slid = slides && SlidFlank.Suits(p.recipe);
            var wind = spits && SandSpits.Suits(p.recipe) && WindOverLand.Steady != null ? WindOverLand.Steady(worldSeed, p.centre) : Vector2.zero;
            if (wind.sqrMagnitude < 1e-6f) wind = Vector2.zero;
            if (slid || wind != Vector2.zero) p.recipe = p.recipe.WithTrials(slid, wind.normalized);
        }
    }

    public static IslandShape Fitted(IslandRecipe recipe, out int tries)
    {
        var shape = IslandMaker.Fitted(recipe.WithTrials(false, Vector2.zero), out tries);
        if (recipe.slid && SlidFlank.Suits(shape.recipe)) shape = KeptWith(shape, shape.recipe.WithTrials(true, Vector2.zero));
        if (recipe.SandWind != Vector2.zero && SandSpits.Suits(shape.recipe)) shape = KeptWith(shape, shape.recipe.WithTrials(shape.recipe.slid, recipe.SandWind));
        return shape;
    }

    static IslandShape KeptWith(IslandShape before, IslandRecipe recipe)
    {
        var after = new IslandShape(recipe);
        if (after.sand != null && !after.sand.Any) return before;
        if (GapIsAWayIn(before) && !GapIsAWayIn(after)) return before;
        var landings = IslandCheck.Landings(after);
        bool kept = after.sand != null ? KeepsEvery(IslandCheck.Landings(before), landings) : landings.Exists(l => !after.slide.InTheScar(l.shore));
        return kept && IslandCheck.Fit(after) ? after : before;
    }

    public static bool KeepsEvery(List<Landing> before, List<Landing> after)
    {
        foreach (var l in before)
            if (!after.Exists(x => Mathf.Abs(Mathf.DeltaAngle(x.bearing, l.bearing)) <= Mathf.Max(l.arc, x.arc) * 0.5f + IslandCheck.BearingStep)) return false;
        return true;
    }

    public static bool GapIsAWayIn(IslandShape shape) => shape.recipe.reef != ReefKind.None && IslandCheck.Landable(shape.Height, p => shape.GroundAt(p), IslandShape.Compass(shape.beachBearings[0]), shape.recipe.Reach, out _);
}
