// The signs tried for the village's storm (#1153) that the game does not have, for the pictures that chose between them: a dark cloth on a mast over the great tree, and a red lamp hung there with every other lamp taken down. The chosen one, the pale sail let down over the tree, is HomeVillageWorks' own; "smoke" is thick smoke from every hearth, "none" the village ready with no sign.
using System.Collections.Generic;
using UnityEngine;

public static class HomeSigns
{
    public const float MastOver = 12f, ClothWide = 9f, ClothHigh = 8f;

    public static HomeStorm Shown(HomeStorm storm, string sign) => storm;

    public static System.Func<int, int, string> Sail(string sign) => sign switch { "white" => (_, _) => CityLooks.Coral, "black" => (_, _) => CityLooks.HomeDark, "halves" => (_, j) => j < 5 ? CityLooks.HomeDark : CityLooks.Coral, _ => null };

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Of(HomeVillagePlan plan, HomeStorm now, string sign)
    {
        var all = new List<(KitRecipe, Vector3, float)>();
        if (!now.Any || now.Raised <= 0f || sign is not ("dark" or "red")) return all;
        var r = new KitRecipe("plain", "a sign tried", BuildingRole.Street, true, 1f, 1f, 3);
        var at = plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y);
        all.Add((r, new Vector3(at.x, plan.Ground(at), at.y), plan.site.Facing));
        float top = HomeFlameTree.High + MastOver;
        HomeParts.Bar(r, CityLooks.Drift, new Vector3(0.4f, HomeFlameTree.High, 0.2f), new Vector3(0.4f, top, 0.2f), 0.2f);
        if (sign == "dark") new Grown(r).Leaf(8, 6, (i, j) => new Vector3(0.4f + ClothWide * (i / 8f - 0.5f), top - 0.3f - ClothHigh * j / 6f, 0.5f + 0.5f * Mathf.Sin(i * 0.9f + j * 0.6f)), CityLooks.HomeDark);
        else
        {
            r.Add(SolidShape.Round, CityLooks.FlameDeep, new Vector3(0.4f, top - 1.2f, 0.2f), new Vector3(1.7f, 2.2f, 1.7f), Quaternion.identity);
            r.Glow(SolidShape.Round, CityLooks.FlameDeep, new Vector3(0.4f, top - 1.2f, 0.2f), new Vector3(1.8f, 1.8f, 1.8f), Quaternion.identity);
        }
        return all;
    }
}
