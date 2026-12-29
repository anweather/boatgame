// The quay's wall on both sides of a landing as the game draws it (CityGround.Waterfront): each length a wall of the kit's wall stone down to the sea's bed and a fill behind it paved as its streets are, here as pieces of the building kit so that the bench paints their stone.
using System;
using UnityEngine;

public static class QuayStone
{
    const float WallThick = 0.6f, WallUnder = 1.5f, FillUnder = 0.5f, Shortest = 0.05f;

    public static void Lay(CityPlan plan, CityBlocks blocks, Func<Vector2, float> ground)
    {
        var kit = CityThemes.KitOf(plan.theme);
        if (kit == null || KitBuildings.Face(plan.theme.id)?.Ground is not { } looks) return;
        void Slab(string look, Vector2 a, Vector2 b, float bed, float top, float thick)
        {
            float length = (b - a).magnitude;
            if (length < Shortest) return;
            var r = new KitRecipe(kit.id, "quay wall", BuildingRole.Street, true, length, thick, 0) { Bones = BoneForm.Plain };
            r.Begin(KitPart.Wall, look);
            r.Add(SolidShape.Box, look, new Vector3(length * 0.5f, (top - bed) * 0.5f, 0f), new Vector3(length, top - bed, thick), Quaternion.identity);
            var way = (b - a) / length;
            blocks.kits.Add(new CityBlocks.Laid(r, new Vector3(a.x, bed, a.y), Quaternion.LookRotation(new Vector3(-way.y, 0f, way.x), Vector3.up), false));
        }
        foreach (var e in plan.waterfront)
        {
            if (e.kind != CityEdgeKind.Quay) continue;
            for (int k = 1; k < e.edge.Count; k++) Slab(looks.wall, e.edge[k - 1], e.edge[k], Mathf.Min(ground((e.edge[k - 1] + e.edge[k]) * 0.5f), -WallUnder), e.top, WallThick);
            for (int k = 1; k < e.line.Count; k++) Slab(looks.paved, e.line[k - 1], e.line[k], Mathf.Min(ground(e.line[k - 1]), ground(e.line[k])) - FillUnder, e.top, (e.half + CityShore.FillPad) * 2f);
        }
    }
}
