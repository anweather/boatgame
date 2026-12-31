using System.Collections.Generic;
using UnityEngine;

// The cities made land first put into the played world as the game loads (#1794), only with -land-first: the recipes and the islands already chosen for them are read from the resources on the main thread and handed to the island maker before anything asks where an island lies. Without the switch nothing is read and nobody is handed in.
public static class HulksFirstInPlay
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    static void Begin()
    {
        LandFirst.By = null;
        if (!CommandLine.Has(LandFirst.Flag)) return;
        var recipes = new List<(string file, string text)>();
        string chosen = null;
        foreach (var t in Resources.LoadAll<TextAsset>(CityRecipes.Folder))
            if (t.name == LandFirstCities.Chosen) chosen = t.text;
            else recipes.Add((t.name + ".json", t.text));
        var towns = new List<(string file, string text)>();
        foreach (var t in Resources.LoadAll<TextAsset>(CityRecipes.TownFolder)) towns.Add((t.name + ".json", t.text));
        towns.Sort((a, b) => string.CompareOrdinal(a.file, b.file));
        var ships = new List<(string file, string text)>();
        foreach (var t in Resources.LoadAll<TextAsset>(HulkRecipe.Folder)) ships.Add((t.name + ".json", t.text));
        LandFirst.By = new HulkCitiesFirst(new LandFirstCities(recipes, chosen, towns, CommandLine.Has(DirtStays.Flag)), ships);
        Debug.Log($"LAND FIRST {recipes.Count} kinds of city on land, {towns.Count} towns and {ships.Count} of ships from their recipes; their islands {(chosen == null ? "chosen as they are asked for" : "handed out with the game")}");
    }
}
