using System.Collections.Generic;
using UnityEngine;

// What in the home village keeps the rain off whoever stands under it (-village-weather, VillageRain): the roofs on posts and the great tree of what stands between the houses, by their recipes' canopies, and the sail house over the loom.
public static class HomeVillageRoofs
{
    public const float TreeAbove = 5f, Drier = 0.92f;

    public static List<VillageRain.Roof> Of(HomeVillagePlan plan)
    {
        var all = new List<VillageRain.Roof>();
        foreach (var (recipe, corner, turn) in HomeVillageWorks.Of(plan))
        {
            var way = Quaternion.Euler(0f, turn, 0f);
            foreach (var c in recipe.canopies) all.Add(new VillageRain.Roof(corner + way * c.at, c.reach * Drier));
        }
        var loom = plan.Piece(HomePieceKind.Loom).at;
        foreach (float off in new[] { -0.28f, 0.28f }) all.Add(new VillageRain.Roof(new Vector3(loom.x, plan.Ground(loom) + 2.9f, loom.y) + new Vector3(plan.site.Side.x, 0f, plan.site.Side.y) * (off * HomeVillageKit.SailsWide), HomeVillageKit.SailsDeep * 0.46f));
        return all;
    }
}
