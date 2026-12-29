using System.Collections.Generic;
using UnityEngine;

// The salt pans of a city on dikes (#1794): each parted by low curbs of salt block into beds, their brine from pale to deep pink as it thickens from the first bed to the last, a crust in the last ones, and salt raked up in white heaps along a curb to dry. One kit recipe a pan.
public static class BrinePans
{
    public const string Name = "salt pan";
    public const float Bed = 9f, CurbWide = 0.5f, CurbHigh = 0.5f, Deep = 0.32f, HeapEvery = 2.6f, Sunk = 0.3f;

    public static int Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground)
    {
        var kit = CityThemes.KitOf(plan.theme);
        int n = 0;
        if (kit?.brine == null) return n;
        foreach (var pan in plan.pans)
        {
            var corner = pan.mid - pan.Side * (pan.wide * 0.5f) - pan.front * (pan.deep * 0.5f);
            blocks.kits.Add(new CityBlocks.Laid(Made(kit, pan.wide, pan.deep, n++), new Vector3(corner.x, ground(pan.mid), corner.y), CityBlocks.Facing(-pan.front), false));
        }
        return n;
    }

    static KitRecipe Made(KitCity kit, float wide, float deep, int seed)
    {
        var r = new KitRecipe(kit.id, Name, BuildingRole.Street, true, wide, deep, seed) { Bones = BoneForm.Plain, dressed = true };
        var brine = kit.brine;
        int across = Mathf.Max(1, Mathf.RoundToInt(wide / Bed)), back = Mathf.Max(1, Mathf.RoundToInt(deep / Bed));
        float U(int k) => Seeded.Unit(seed, 1810 + k);
        void Both(KitPart part, SolidShape shape, string look, Vector3 at, Vector3 size)
        {
            r.Begin(part, look);
            r.Add(shape, look, at, size, Quaternion.identity);
            r.Plain(shape, look, at, size, Quaternion.identity);
        }
        for (int i = 0; i < across; i++)
            for (int j = 0; j < back; j++)
            {
                int turn = j % 2 == 0 ? i : across - 1 - i;
                float thick = (j * across + turn + U(1)) / (across * back);
                string look = brine[Mathf.Clamp(Mathf.FloorToInt(thick * (brine.Length - 1)), 0, brine.Length - 2)];
                Vector3 mid = new(wide * (i + 0.5f) / across, Deep * 0.5f - Sunk * 0.5f, deep * (j + 0.5f) / back);
                Both(KitPart.Tub, SolidShape.Box, look, mid, new Vector3(wide / across, Deep + Sunk, deep / back));
                if (thick > 0.45f) Heaps(r, kit.brineHeap, mid, wide / across, deep / back, seed * 31 + i * 7 + j);
            }
        for (int i = 0; i <= across; i++) Both(KitPart.Wall, SolidShape.Box, kit.streetWall, new Vector3(wide * i / across, CurbHigh * 0.5f - Sunk * 0.5f, deep * 0.5f), new Vector3(CurbWide, CurbHigh + Sunk, deep + CurbWide));
        for (int j = 0; j <= back; j++) Both(KitPart.Wall, SolidShape.Box, kit.streetWall, new Vector3(wide * 0.5f, CurbHigh * 0.5f - 0.01f - Sunk * 0.5f, deep * j / back), new Vector3(wide, CurbHigh + Sunk, CurbWide));
        r.block.Add(new KitSolid(SolidShape.Box, brine[2], -1, new Vector3(wide * 0.5f, 0f, deep * 0.5f), new Vector3(wide, Deep * 2f, deep), Quaternion.identity, 0, 0f, BoneForm.Plain));
        r.Shut("a pan of brine: waded, not entered");
        return r;
    }

    static void Heaps(KitRecipe r, string heap, Vector3 mid, float wide, float deep, int seed)
    {
        int many = Mathf.FloorToInt((wide - 1.6f) / HeapEvery);
        for (int k = 0; k < many; k++)
        {
            float own = Seeded.Unit(seed, k, 1811), big = Mathf.Lerp(1f, 1.7f, own);
            if (own < 0.25f) continue;
            r.Begin(KitPart.Floor, heap);
            var at = new Vector3(mid.x - wide * 0.5f + 1.2f + HeapEvery * k + own, Deep + big * 0.28f, mid.z + deep * 0.5f - 1.1f);
            r.Add(SolidShape.Cone, heap, at, new Vector3(big, big * 0.62f, big), Quaternion.identity);
            r.Plain(SolidShape.Cone, heap, at, new Vector3(big, big * 0.62f, big), Quaternion.identity);
        }
    }
}
