using System.Collections.Generic;
using UnityEngine;

// The lanterns and the glowing moss of a city that has them grown on its own things (#1794, KitCity.burning): each of a recipe's glows of such a look as a pane that burns in its own colour whatever the city's windows are, so that the game's windows and the test bench draw them in the one mesh they have; what stands in the street burns all night, a house's with its people.
public static class CityLanterns
{
    public static IEnumerable<(KitSolid pane, Color weight)> Burning(KitRecipe r, NightLook look)
    {
        if (KitBuildings.Own(r.city, c => c.burning) is not { } colours) yield break;
        foreach (var g in r.glows)
            if (colours.TryGetValue(g.look, out var c)) yield return (new KitSolid(g.shape, CityLooks.Window, -1, g.at, g.size, g.turn, 0, 0f, BoneForm.Plain), new Color(c.r / Mathf.Max(0.05f, look.window.r), c.g / Mathf.Max(0.05f, look.window.g), c.b / Mathf.Max(0.05f, look.window.b), 1f));
    }

    public static bool AlwaysLit(KitRecipe r) => r.role is BuildingRole.Street or BuildingRole.Furniture;

    public static void Into(List<(KitRecipe recipe, Vector3 corner, Quaternion turn)> burning, KitRecipe piece, Vector3 at, Quaternion turn)
    {
        if (piece != null && piece.glows.Count > 0) burning.Add((piece, at - turn * new Vector3(piece.frontage * 0.5f, 0f, piece.depth * 0.5f), turn));
    }

    public static string PieceIn(CityPlan plan, string kind) => plan.above != null && KitBuildings.Own(plan.theme.kit, c => c.grownPieces) is { } own && own.TryGetValue(kind, out var piece) ? piece : null;
}
