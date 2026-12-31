using System.Collections.Generic;
using UnityEngine;

// The broad steps of a square that climbs its hill (#1794): between one of its levels and the next a few steps of the city's own stone right across it, each a Riser high and Tread deep, in slabs; feet and whatever stands there are told of them (CityUnderfoot).
public static class SquareFlights
{
    public const string Name = "broad steps";
    public const float Riser = 0.17f, Tread = 0.36f, Thick = 0.4f, SlabWide = 1.6f, Under = 0.04f, Joint = 0.012f, FlagDeep = 1.15f;

    public static bool Floors(CityArea a) => a.form is { tread: > 0f };

    public static int Lay(CityPlan plan, CityBlocks blocks, CityUnderfoot underfoot)
    {
        var kit = CityThemes.KitOf(plan.theme);
        var looks = kit?.earthwork ?? EarthworkLooks.Plain;
        string look = looks.step ?? looks.coping;
        int laid = 0;
        foreach (var a in plan.areas)
        {
            if (!Floors(a)) continue;
            var f = a.form;
            float up = f.Reach(f.axis), down = f.Reach(-f.axis);
            for (int k = Mathf.FloorToInt(-down / f.tread + 0.5f); (k - 0.5f) * f.tread < up; k++) Floor(blocks, underfoot, kit, looks, f, k, Mathf.Max(-down, (k - 0.5f) * f.tread), Mathf.Min(up, (k + 0.5f) * f.tread));
            for (int k = Mathf.CeilToInt(-down / f.tread - 0.5f); (k + 0.5f) * f.tread < up; k++)
            {
                float at = (k + 0.5f) * f.tread, low = f.y + k * f.rise;
                if (at < -down) continue;
                laid += Steps(blocks, underfoot, kit, look, f, at, low);
            }
        }
        return laid;
    }

    static int Steps(CityBlocks blocks, CityUnderfoot underfoot, KitCity kit, string look, SquareForm f, float at, float low)
    {
        int many = Mathf.Max(1, Mathf.RoundToInt(f.rise / Riser));
        float each = f.rise / many, deep = many * Tread, wide = Width(f, at);
        Vector2 foot = f.at + f.axis * (at - deep), corner = foot - f.Across * (wide * 0.5f);
        var r = new KitRecipe(kit?.id, Name, BuildingRole.Street, false, wide, deep, Mathf.RoundToInt(at * 10f)) { Bones = BoneForm.Plain, dressed = true };
        r.Begin(KitPart.Stair, look);
        var solid = new List<(Vector3, Vector3, Quaternion)>();
        for (int n = 0; n < many; n++)
        {
            float top = each * (n + 1) + Under, from = n * Tread, to = n == many - 1 ? deep + Tread : from + Tread + Under;
            int slabs = Mathf.Max(1, Mathf.RoundToInt(wide / SlabWide));
            for (int j = 0; j < slabs; j++)
            {
                float x0 = wide * j / slabs, x1 = wide * (j + 1) / slabs;
                r.Add(SolidShape.Box, look, new Vector3((x0 + x1) * 0.5f, top - Thick * 0.5f, (from + to) * 0.5f), new Vector3(x1 - x0 - Joint, Thick, to - from), Quaternion.identity);
            }
            r.Plain(SolidShape.Box, look, new Vector3(wide * 0.5f, top - Thick * 0.5f, (from + to) * 0.5f), new Vector3(wide, Thick, to - from), Quaternion.identity);
            solid.Add((new Vector3(wide * 0.5f, top - Thick * 0.5f, (from + to) * 0.5f), new Vector3(wide, Thick, to - from), Quaternion.identity));
            underfoot?.Add(foot + f.axis * from, foot + f.axis * to, wide * 0.5f, low + top);
        }
        r.block.Add(new KitSolid(SolidShape.Box, look, -1, new Vector3(wide * 0.5f, f.rise * 0.5f, deep * 0.5f), new Vector3(wide, f.rise, deep), Quaternion.identity, 0, 0f, BoneForm.Plain));
        r.Shut("steps across a square: walked on, not entered");
        blocks.kits.Add(new CityBlocks.Laid(r, new Vector3(corner.x, low, corner.y), CityBlocks.Facing(-f.axis), false));
        blocks.held[blocks.kits.Count - 1] = solid;
        return many;
    }

    static void Floor(CityBlocks blocks, CityUnderfoot underfoot, KitCity kit, EarthworkLooks looks, SquareForm f, int level, float from, float to)
    {
        if (to - from < 1f) return;
        float wide = Mathf.Min(Width(f, from + 0.1f), Width(f, to - 0.1f)), y = f.y + level * f.rise, deep = to - from;
        if (wide < 2f) return;
        Vector2 corner = f.at + f.axis * from - f.Across * (wide * 0.5f);
        var r = new KitRecipe(kit?.id, Name, BuildingRole.Street, false, wide, deep, level + 40) { Bones = BoneForm.Plain, dressed = true };
        string look = looks.step ?? looks.coping;
        r.Begin(KitPart.Floor, look);
        int rows = Mathf.Max(1, Mathf.RoundToInt(deep / FlagDeep));
        for (int n = 0; n < rows; n++)
        {
            float z = deep * (n + 0.5f) / rows, x = 0f;
            for (int j = 0; x < wide - 0.05f; j++)
            {
                float own = Seeded.Unit(1804, level * 100 + n, j), flag = Mathf.Lerp(0.9f, 1.9f, own);
                if (wide - x - flag < 0.6f) flag = wide - x;
                r.Add(SolidShape.Box, own > 0.8f ? looks.old : look, new Vector3(x + flag * 0.5f, Under - Thick * 0.5f - 0.02f * own, z), new Vector3(flag - Joint * 2f, Thick, deep / rows - Joint * 2f), Quaternion.identity);
                x += flag;
            }
        }
        var whole = (new Vector3(wide * 0.5f, Under - Thick * 0.5f, deep * 0.5f), new Vector3(wide, Thick, deep), Quaternion.identity);
        r.Plain(SolidShape.Box, look, whole.Item1, whole.Item2, Quaternion.identity);
        r.block.Add(new KitSolid(SolidShape.Box, look, -1, whole.Item1, whole.Item2, Quaternion.identity, 0, 0f, BoneForm.Plain));
        r.Shut("a square's floor: walked on, not entered");
        blocks.kits.Add(new CityBlocks.Laid(r, new Vector3(corner.x, y, corner.y), CityBlocks.Facing(-f.axis), false));
        blocks.held[blocks.kits.Count - 1] = new List<(Vector3, Vector3, Quaternion)> { whole };
        underfoot?.Add(f.at + f.axis * from, f.at + f.axis * to, wide * 0.5f, y + Under);
    }

    static float Width(SquareForm f, float along)
    {
        float half = 0f;
        while (half < f.Widest && f.Off(f.at + f.axis * along + f.Across * half) < 0f) half += 0.25f;
        return half * 2f;
    }
}
