using System.Collections.Generic;
using UnityEngine;

// The crowns of an ordinary planted island's trees taller than a hut, as its far shape holds them (#1709, -cut-leaves): the trees alone, laid by the same rules from the same seed as when the island is raised (IslandPlanting, its rocks and palms left out, so a tree here and there stands a step aside), each as high as its shape and in the colour its leaves have from far off, so a wood does not go out when the near island gives way to its far shape. Home's are HomePlanted's own.
public static class PlantedCrowns
{
    public const float Drawn = 0.4f, High = 0.85f;

    public static Color Leaf(IslandPlant kind) => kind switch
    {
        IslandPlant.RedPine => new Color(0.072f, 0.111f, 0.049f, 1f),
        IslandPlant.Birch => new Color(0.199f, 0.228f, 0.047f, 1f),
        IslandPlant.Oak => new Color(0.129f, 0.171f, 0.042f, 1f),
        IslandPlant.Ash => new Color(0.085f, 0.144f, 0.034f, 1f),
        IslandPlant.Alder => new Color(0.08f, 0.137f, 0.03f, 1f),
        IslandPlant.Willow => new Color(0.144f, 0.202f, 0.05f, 1f),
        IslandPlant.ButtressTree or IslandPlant.BrowsedTree => new Color(0.095f, 0.152f, 0.039f, 1f),
        IslandPlant.StiltTree => new Color(0.096f, 0.140f, 0.043f, 1f),
        IslandPlant.UmbrellaThorn => new Color(0.149f, 0.173f, 0.049f, 1f),
        IslandPlant.Ohia => new Color(0.112f, 0.132f, 0.046f, 1f),
        IslandPlant.OldThicket => new Color(0.085f, 0.1f, 0.036f, 1f),
        _ => default,
    };

    public static float Tall(IslandPlant kind, int shape) => Whole(kind, WindCushion.Own(kind, shape));

    static float Whole(IslandPlant kind, int shape) => kind switch
    {
        IslandPlant.RedPine => shape == 0 ? 14.3f : shape == 1 ? 12.2f : 15.8f,
        IslandPlant.Birch => shape == 0 ? 9.2f : shape == 1 ? 7.8f : 10.2f,
        IslandPlant.Oak or IslandPlant.Ash => 8.9f,
        IslandPlant.Alder => shape == 0 ? 10.7f : shape == 1 ? 8.9f : 12.2f,
        IslandPlant.Willow => 7.6f,
        IslandPlant.Hawthorn => 3.1f,
        IslandPlant.ButtressTree => shape == 0 ? 18.8f : shape == 1 ? 16.1f : 21.6f,
        IslandPlant.BrowsedTree => shape == 0 ? 29.7f : shape == 1 ? 27.6f : 31.7f,
        IslandPlant.TreeFern => shape == 0 ? 3.5f : shape == 1 ? 2.6f : 4.6f,
        IslandPlant.StiltTree => shape == 2 ? 7f : 5.6f,
        IslandPlant.Nipa => 3.4f,
        IslandPlant.UmbrellaThorn => shape < 2 ? 4.9f : 3.8f,
        IslandPlant.OldThicket => shape == 0 ? 5f : 4.4f,
        IslandPlant.Ohia => shape == 0 ? 8.7f : shape == 1 ? 6.9f : 10.1f,
        _ => 0f,
    };

    public static List<HomePlanted.FarCrown> Of(IslandPlan plan)
    {
        var crowns = new List<HomePlanted.FarCrown>();
        var planted = plan.planted ?? plan.woodsAfar;
        if (!CutLeaves.On || planted == null || planted.home != null || plan.made == null || IslandLeaves.Of(planted.biome) == null) return crowns;
        var rules = planted.rules ?? PlantRules.Of(planted.biome);
        if (rules == null) return crowns;
        var crown = new Dictionary<IslandPlant, float>();
        foreach (var rule in rules)
            if (rule.crown > 0f && !crown.ContainsKey(rule.kind)) crown[rule.kind] = rule.crown;
        if (planted.living != null)
            foreach (var rule in PlantRules.Living(planted.biome))
                if (rule.crown > 0f && !crown.ContainsKey(rule.kind)) crown[rule.kind] = rule.crown;
        var laid = IslandPlanting.Lay(planted, plan.made, BeachPlants.Heights(plan, out int n, out float step), n, step, plan.half, new List<Vector3>(), true);
        foreach (var p in laid.pieces)
        {
            var leaf = Leaf(p.kind);
            if (leaf.a > 0f && crown.TryGetValue(p.kind, out float wide)) crowns.Add(new HomePlanted.FarCrown { at = WindPruned.TopOver(p, Tall(p.kind, p.shape) * p.high * High), foot = p.at.y - p.sunk, high = Tall(p.kind, p.shape) * p.high * High, crown = wide * p.size * Drawn, leaf = leaf });
        }
        return crowns;
    }
}
