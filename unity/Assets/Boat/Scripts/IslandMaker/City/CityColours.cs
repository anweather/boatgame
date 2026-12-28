using System;
using System.Collections.Generic;
using UnityEngine;

// The colour of what a great city's walls and roofs are made of (CityMaterials' names), on whatever ground the city lies: a name is looked for among the looks of the city's own kit (CityTheme.kit, which the catalog of the cities' kinds holds to be the kind's), then among the stones, plants, grounds and goods of the island's biome (CityLookSources), then among the kit looks every city shares (CityMaterials.KitLooks), and last among the biome's wrecks, whose hull is tarred. A name found nowhere is drawn in a stand-in's colour, and Fallen says so for the log.
public static class CityColours
{
    static readonly Color WallOtherwise = new(0.8f, 0.76f, 0.68f), RoofOtherwise = new(0.45f, 0.36f, 0.24f);
    static readonly LookSource[] Sources = (LookSource[])Enum.GetValues(typeof(LookSource));

    static readonly Dictionary<string, string> Shared = new()
    {
        ["worn plank"] = CityLooks.WornPlank,
        ["tarred plank"] = CityLooks.HullTar,
        ["rope"] = CityLooks.Rope,
        ["sailcloth"] = CityLooks.OldSail,
    };

    static readonly Dictionary<string, Color> DriedPlants = new()
    {
        ["aloe"] = new(0.52f, 0.5f, 0.36f),
        ["bird's-nest fern"] = new(0.42f, 0.36f, 0.2f),
        ["blaeberry"] = new(0.36f, 0.28f, 0.2f),
        ["bracken"] = new(0.5f, 0.33f, 0.17f),
        ["coral heath"] = new(0.46f, 0.32f, 0.26f),
        ["dune grass"] = new(0.66f, 0.58f, 0.4f),
        ["ginger"] = new(0.55f, 0.47f, 0.28f),
        ["glasswort"] = new(0.5f, 0.34f, 0.26f),
        ["heliconia"] = new(0.48f, 0.4f, 0.22f),
        ["moss campion"] = new(0.34f, 0.38f, 0.22f),
        ["swamp fern"] = new(0.4f, 0.34f, 0.2f),
        ["wildflowers"] = new(0.55f, 0.5f, 0.32f),
    };

    public static Color Wall(CityPlan plan) => Find(plan.theme, plan.materials, plan.materials?.wall) ?? WallOtherwise;

    public static Color Roof(CityPlan plan) => Find(plan.theme, plan.materials, plan.materials?.roof) ?? RoofOtherwise;

    public static string Fallen(CityPlan plan)
    {
        var m = plan.materials;
        var fallen = Array.FindAll(new[] { ("walls", m?.wall), ("roofs", m?.roof) }, e => Find(plan.theme, m, e.Item2) == null);
        return fallen.Length == 0 ? null : $"CITY {plan.name} ({plan.theme?.id}) on {m?.biome}: no colour is known for its {string.Join(" and its ", Array.ConvertAll(fallen, e => $"{e.Item1} of {e.Item2 ?? "nothing"}"))}; a stand-in's is drawn";
    }

    public static Color? Find(CityTheme theme, CityMaterials materials, string entry)
    {
        if (theme == null || materials == null || entry == null) return null;
        foreach (var l in CityLooks.All)
            if (l.city == theme.kit && l.entry == entry) return l.Colour;
        foreach (var source in Sources)
            if (CityLookSources.Has(materials.biome, source, entry)) return CityLookSources.ColourOf(materials.biome, source, entry);
        if (DriedPlants.TryGetValue(entry, out var dried)) return dried;
        if (Shared.TryGetValue(entry, out var look)) return KitMesh.ColourOf(look);
        return Array.IndexOf(CityLookSources.BiomeOf(materials.biome)?.wrecks ?? Array.Empty<string>(), entry) >= 0 ? KitMesh.ColourOf(CityLooks.HullTar) : null;
    }
}
