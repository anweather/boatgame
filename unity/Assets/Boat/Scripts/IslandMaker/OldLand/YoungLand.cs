using System.Collections.Generic;

// What an old island was before the water (#1770), as far as its wearing and its places must know it: the kinds of place it would have had with its shore and hills never worn, so none is lost, and its gorge with falls and a bridge, whose ground the wearing goes round. Found once for a recipe, by the island maker (IslandMaker.Fitted) before the island's shape is asked for a height.
public sealed class YoungLand
{
    public readonly List<SiteType> places;
    public readonly GorgePlan gorge;

    public YoungLand(IslandRecipe recipe)
    {
        var shape = new IslandShape(recipe.Young());
        places = SitePlanner.Plan(new IslandShape(recipe.NeverWorn()), recipe.Granted, null, true).sites.ConvertAll(s => s.type);
        if (recipe.form == Landform.Valleys || !places.Exists(t => t.work == SiteWork.Gorge)) return;
        gorge = Gorge.River(shape, true, new Flood(recipe.Reach, p => shape.Inland(p, out _) > 0f ? shape.Natural(p) : -1f), new HashSet<HillLake>());
        if (!gorge.HasGorge) gorge = null;
    }

    public static void Know(IslandRecipe recipe)
    {
        if (recipe.Years > 0) recipe.First ??= new YoungLand(recipe);
    }
}
