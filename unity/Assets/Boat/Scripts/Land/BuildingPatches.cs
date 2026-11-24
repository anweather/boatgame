using UnityEngine;

// Village buildings cut into patches (D38, X12; the user: boats and village buildings together): a hut from its numbers (HutPlan), its woven wall round with the doorway left open and its thatch from the eaves to the peak in rings that grow fewer toward the peak, linked where the thatch rests on the wall; the dock's walk and head (DockDeck's planks as one skin each), the piles left whole. The village has no smokehouse yet. Plain C#, built in the core.
public static class BuildingPatches
{
    public static Patches Hut(HutPlan.Hut h)
    {
        var set = new Patches();
        float size = PatchShapes.WoodPatch, round = 2f * Mathf.PI * h.r;
        int cols = PatchShapes.Fit(round, size), rows = PatchShapes.Fit(h.wall, size);
        float door = h.doorTo * Mathf.Deg2Rad, doorHalf = HutPlan.DoorWide * 0.5f / h.r;
        var wall = set.AddSkin("the hut's wall", PatchMaterial.Wattle, cols, rows, size, (int c, int r, out Vector3 p) =>
        {
            float a = (c + 0.5f) * 2f * Mathf.PI / cols, y = (r + 0.5f) * h.wall / rows;
            p = h.middle + new Vector3(Mathf.Sin(a) * h.r, y, Mathf.Cos(a) * h.r);
            float off = Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, door * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
            return !(off < doorHalf && y < HutPlan.DoorHigh);
        }, wraps: true);
        float reach = h.RoofReach, slope = h.peak - h.eaves, slant = Mathf.Sqrt(reach * reach + slope * slope);
        int roofRows = PatchShapes.Fit(slant, size), roofCols = PatchShapes.Fit(2f * Mathf.PI * reach, size);
        var roof = set.AddSkin("the hut's thatch", PatchMaterial.Thatch, roofCols, roofRows, size, (int c, int r, out Vector3 p) =>
        {
            float t = (r + 0.5f) / roofRows, rr = reach * (1f - t);
            int round = PatchShapes.Fit(2f * Mathf.PI * rr, size);
            float a = (c + 0.5f) * 2f * Mathf.PI / round;
            p = h.middle + new Vector3(Mathf.Sin(a) * rr, h.eaves + slope * t, Mathf.Cos(a) * rr);
            return c < round;
        }, linkReach: size * 1.5f);
        set.LinkSkins(wall, roof, PatchShapes.Touch + 0.2f);
        set.Finish();
        return set;
    }

    public static Patches Dock(float walkWidth, float walkLength, float headWidth, float headDepth)
    {
        var set = new Patches();
        var walk = PatchShapes.Flat(set, "the dock's walk", PatchMaterial.Plank, 0f, 0f, walkLength, walkWidth * 0.5f, (x, z) => true);
        var head = PatchShapes.Flat(set, "the dock's head", PatchMaterial.Plank, 0f, walkLength, walkLength + headDepth, headWidth * 0.5f, (x, z) => true);
        set.LinkSkins(walk, head, PatchShapes.Touch);
        set.Finish();
        return set;
    }
}
