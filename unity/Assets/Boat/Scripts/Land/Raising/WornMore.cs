using UnityEngine;

// A raised island's own trodden ground (IslandPlan.VillageGround) trodden further in one round place while it stands (-our-shelf, ShelfWear): the ground's map and the mask that keeps the grass off are made again from the plan's with what is worn there laid over, and put in the old ones' place. The plan's own map is not touched, so the same place asked again with more or less worn is never worn twice.
public static class WornMore
{
    public static bool On(RaisedIsland island, Vector2 middle, float round, System.Func<Vector2, float> worn)
    {
        var map = island.plan.VillageGround;
        var look = island.Of<GroundLookStep.Made>();
        if (map == null || look.village == null || island.Of<GrassStep.Made>().grass is not { } grass) return false;
        var cells = (byte[])map.rgba.Clone();
        var bare = map.bare?.Again();
        int i0 = Mathf.Max(0, Mathf.FloorToInt((middle.x - round - map.corner.x) / map.texel)), i1 = Mathf.Min(map.width - 1, Mathf.CeilToInt((middle.x + round - map.corner.x) / map.texel));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((middle.y - round - map.corner.y) / map.texel)), j1 = Mathf.Min(map.height - 1, Mathf.CeilToInt((middle.y + round - map.corner.y) / map.texel));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                byte by = (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(worn(map.corner + new Vector2((i + 0.5f) * map.texel, (j + 0.5f) * map.texel))));
                int k = (j * map.width + i) * 4;
                if (by > cells[k]) cells[k] = by;
                if (by * 7 / 10 > cells[k + 1]) cells[k + 1] = (byte)(by * 7 / 10);
                if (bare != null && i < bare.wide && j < bare.deep && by > bare.cells[j * bare.wide + i]) bare.cells[j * bare.wide + i] = by;
            }
        GroundLookStep.VillageAgain(island, look, cells, map);
        if (bare != null) grass.KeptOff(bare);
        return true;
    }
}
