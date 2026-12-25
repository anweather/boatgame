using UnityEngine;
using static BoneCityParts;

// The bone city's spine slip, where the ship is built: a way of vertebrae down to the water, keel blocks and rib shores under her, tall rib frames over her, rib sheer legs at its head, and ribs, planks, baleen and vertebrae stacked beside her.
public static class BoneCitySlip
{
    public static void Slip(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, cx = w * 0.5f;
        var needs = ShipBerth.Needs;
        float half = needs.x * 0.5f + 0.05f, keel = 0.7f;
        float length = Mathf.Max(needs.z + 0.1f, d * 0.7f), z1 = d - 0.8f, z0 = z1 - length;
        r.ShipOn(new Vector3(cx - half, keel, z0), new Vector3(cx + half, keel + needs.y + 0.05f, z1));
        r.Bones = BoneForm.AlongX;
        for (float z = 0.4f; z + 0.9f < d - 0.05f; z += 1.25f)
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(cx - 0.9f, 0f, z), new Vector3(cx + 0.9f, 0.25f, z + 0.9f));
        for (float z = z0 + 1f; z < z1 - 0.5f; z += 2.4f)
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(cx - 0.45f, 0.25f, z - 0.35f), new Vector3(cx + 0.45f, keel, z + 0.35f));
        r.Bones = BoneForm.Fitted;
        for (float z = z0 + 3f; z < z1 - 2f; z += 4f)
            foreach (float s in new[] { -1f, 1f })
            {
                var foot = new Vector3(cx + s * (half + 1.3f), 0f, z);
                r.Bones = BoneForm.AlongY;
                KitBuildings.Slab(r, KitPart.Footing, Vertebra, foot - new Vector3(0.3f, 0f, 0.3f), foot + new Vector3(0.3f, 0.3f, 0.3f));
                r.Bones = BoneForm.Fitted;
                KitParts.Beam(r, Rib, foot + Vector3.up * 0.3f, new Vector3(cx + s * (half + 0.35f), 3.4f, z), 0.18f);
            }
        float rise = 10.5f;
        for (float z = 3f; z < d - 0.6f; z += 5f)
            KitParts.Arch(r, Rib, Vertebra, 0.6f, w - 0.6f, z, 0.4f, 0f, 0.8f, rise, 0.45f);
        KitParts.Beam(r, Rib, new Vector3(cx, 0.8f + rise + 0.2f, 3f), new Vector3(cx, 0.8f + rise + 0.2f, d - 2f), 0.3f);
        float zs = Mathf.Min(z0 - 2.5f, 5f);
        var apex = new Vector3(cx, 9f, zs + 0.8f);
        KitParts.Beam(r, Rib, new Vector3(cx - 3.2f, 0f, zs), apex, 0.25f);
        KitParts.Beam(r, Rib, new Vector3(cx + 3.2f, 0f, zs), apex, 0.25f);
        KitParts.Lashing(r, apex, 0.25f);
        KitParts.Beam(r, CityLooks.Rope, apex, apex - Vector3.up * 5.5f, 0.03f);
        float sx0 = 1.1f, sx1 = cx - half - 1.8f, zr0 = z0 + 1f, zr1 = Mathf.Min(z0 + 13f, z1 - 1f);
        r.Bones = BoneForm.Plain;
        foreach (float z in new[] { zr0, (zr0 + zr1) * 0.5f, zr1 })
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(sx0, 0f, z - 0.25f), new Vector3(sx1, 0.3f, z + 0.25f));
        r.Bones = BoneForm.Fitted;
        for (int k = 0; k < 2; k++)
            for (float x = sx0 + 0.15f; x < sx1 - 0.1f; x += 0.4f)
                KitParts.Beam(r, Rib, new Vector3(x, 0.45f + k * 0.32f, zr0 - 0.6f), new Vector3(x, 0.45f + k * 0.32f, zr1 + 0.6f), 0.3f);
        float px0 = cx + half + 1.8f, px1 = w - 1.1f;
        for (int k = 0; k < 4; k++)
        {
            float y = 0.3f + k * 0.2f;
            KitParts.Plank(r, CityLooks.FreshPlank, new Vector3(px0, y, zr0), new Vector3(px1, y + 0.12f, zr1));
            if (k < 3) KitParts.Plank(r, Rib, new Vector3(px0, y + 0.12f, zr0 + 1f), new Vector3(px1, y + 0.2f, zr0 + 1.2f));
        }
        r.Bones = BoneForm.Plain;
        foreach (float z in new[] { zr0 + 0.5f, zr1 - 0.5f })
            KitBuildings.Slab(r, KitPart.Footing, Vertebra, new Vector3(px0, 0f, z - 0.3f), new Vector3(px1, 0.3f, z + 0.3f));
        r.Bones = BoneForm.Fitted;
        StoodPlates(r, px0, px1, 1.2f, 2f, r.seed);
        StoodPlates(r, px0 + 0.15f, px1 - 0.15f, 1.9f, 1.8f, r.seed + 1);
        KitParts.Footing(r, Vertebra, new Vector3((sx0 + sx1) * 0.5f, 0f, 1.8f), 0.7f, 0.55f, r.seed, 7);
        r.Door(cx, 3f, 3f, 0f);
        r.Block(SolidShape.Prism, Rib, new Vector3(0.4f, 0f, 2.8f), new Vector3(w - 0.4f, 0.8f + rise + 0.4f, d - 0.6f));
        r.Block(SolidShape.Box, Vertebra, new Vector3(sx0, 0f, zr0), new Vector3(w - 1.1f, 1f, zr1));
        r.Shut("the yard in the open where the ship is built, with no roof but its frames");
    }

    const int StoodPlateGrowth = 113;
    const float StoodPlateGap = 0.16f, StoodPlateShortest = 0.7f;

    static void StoodPlates(KitRecipe r, float x0, float x1, float z, float high, int seed)
    {
        KitBuildings.Slab(r, KitPart.Footing, Rib, new Vector3(x0, 0f, z - 0.12f), new Vector3(x1, 0.14f, z + 0.12f));
        r.Begin(KitPart.Screen, Baleen);
        int n = Mathf.FloorToInt((x1 - x0 + StoodPlateGap) / (PlateWide + StoodPlateGap));
        float from = (x0 + x1 - (n * (PlateWide + StoodPlateGap) - StoodPlateGap)) * 0.5f;
        for (int i = 0; i < n; i++)
        {
            float u = Seeded.Unit(seed, StoodPlateGrowth, i);
            if (u < 0.12f) continue;
            float a = from + i * (PlateWide + StoodPlateGap), top = high * Mathf.Lerp(StoodPlateShortest, 1f, u);
            float lean = (Seeded.Unit(seed, StoodPlateGrowth + 1, i) - 0.5f) * 8f;
            r.Add(SolidShape.Box, Baleen, new Vector3(a + PlateWide * 0.5f, 0.14f + top * 0.5f, z), new Vector3(PlateWide, top, PlateThick * 2f), Quaternion.Euler(lean * 0.4f, 0f, lean));
        }
        KitBuildings.Slab(r, KitPart.Beam, Rib, new Vector3(x0, high * 0.55f, z - 0.16f), new Vector3(x1, high * 0.55f + 0.08f, z - 0.08f));
    }
}
