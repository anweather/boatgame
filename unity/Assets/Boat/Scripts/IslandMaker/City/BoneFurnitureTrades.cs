using UnityEngine;
using static BoneFurniture;
using static BoneFurnitureParts;

// The bone city's things its trades work with, each in its three forms: the carver's bench, bone heaps, oil jars, the comb bench, plate and tool racks, the work block, casks, the splitting horse and stacks of plates.
public static class BoneFurnitureTrades
{
    public static void MakeCarverBench(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(CarverBench).forms[form].y;
        switch (form)
        {
            case 0:
                Legs(r, f, d, top - 0.08f, 2, 0.24f);
                Blade(r, V(0f, top - 0.08f, 0f), V(f, top, d));
                KitParts.Post(r, Rib, V(f - 0.12f, top, d * 0.3f), 0.2f, 0.05f);
                Carving(r, V(f * 0.4f, top, d * 0.5f), 0.08f);
                break;
            case 1:
                Legs(r, f, d, top - 0.05f, 2, 0.3f);
                Dressed(r, KitPart.Plank, Baleen, V(0f, top - 0.05f, 0f), V(f, top, d));
                KitParts.Tub(r, Vertebra, V(f - 0.15f, top, d * 0.6f), 0.14f, 0.14f);
                Pegs(r, V(f * 0.3f, top, d * 0.4f), 4);
                break;
            default:
                Legs(r, f, d, top - 0.08f, 3, 0.22f);
                Blade(r, V(0f, top - 0.08f, 0f), V(f * 0.52f, top, d));
                Blade(r, V(f * 0.48f, top - 0.08f, 0f), V(f, top, d));
                Carving(r, V(f * 0.25f, top, d * 0.5f), 0.1f);
                Carving(r, V(f * 0.7f, top, d * 0.5f), 0.07f);
                break;
        }
    }

    static void Bones(KitRecipe r, Vector3 at, float len, int n, float rise)
    {
        for (int k = 0; k < n; k++)
        {
            float y = at.y + 0.05f + (k / 3) * rise, z = at.z + (k % 3 - 1) * 0.12f;
            KitParts.Beam(r, Rib, V(at.x - len * 0.5f, y, z), V(at.x + len * 0.5f, y + 0.03f * (k % 2), z), 0.07f);
        }
    }

    public static void MakeBoneHeap(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                Bones(r, V(f * 0.5f, 0f, d * 0.5f), f - 0.1f, 6, 0.1f);
                r.Begin(KitPart.Footing, Vertebra);
                r.Add(SolidShape.Round, Vertebra, V(f * 0.8f, 0.25f, d * 0.5f), V(0.3f, 0.3f, 0.28f), Quaternion.identity);
                break;
            case 1:
                KitParts.Screen(r, null, Baleen, V(0.02f, 0f, 0.02f), true, f - 0.04f, 0.4f, 3, 1, d - 0.04f);
                Bones(r, V(f * 0.5f, 0.3f, d * 0.5f), f * 0.5f, 3, 0.06f);
                break;
            default:
                Drum(r, V(0.15f, 0f, d * 0.5f), 0.2f, 0.18f);
                Drum(r, V(f - 0.15f, 0f, d * 0.5f), 0.2f, 0.18f);
                Bones(r, V(f * 0.5f, 0.18f, d * 0.5f), f - 0.05f, 6, 0.08f);
                break;
        }
    }

    static void Jar(KitRecipe r, Vector3 foot, float wide, float high)
    {
        r.Begin(KitPart.Tub, Vertebra);
        r.Add(SolidShape.Round, Vertebra, foot + Vector3.up * (high * 0.5f), V(wide, high, wide), Quaternion.identity, KitCost.Of(SolidShape.Round) * 2);
        r.Begin(KitPart.Tub, Rye);
        r.Add(SolidShape.Dome, Rye, foot + Vector3.up * high, V(wide * 0.45f, 0.06f, wide * 0.45f), Quaternion.identity);
    }

    public static void MakeOilJars(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                for (int k = 0; k < 3; k++) Jar(r, V(0.15f + k * (f - 0.3f) * 0.5f, 0f, d * 0.5f), 0.28f, 0.6f + 0.08f * (k % 2));
                break;
            case 1:
                Jar(r, V(0.18f, 0f, d * 0.6f), 0.34f, 0.74f);
                Jar(r, V(f - 0.15f, 0f, d * 0.4f), 0.28f, 0.6f);
                KitParts.Beam(r, Rib, V(0.18f, 0.74f, d * 0.6f), V(0.05f, 0.35f, 0.05f), 0.03f);
                break;
            default:
                KitParts.Beam(r, Rib, V(0f, 0.18f, d * 0.2f), V(f, 0.18f, d * 0.2f), 0.06f);
                KitParts.Beam(r, Rib, V(0f, 0.18f, d * 0.8f), V(f, 0.18f, d * 0.8f), 0.06f);
                Drum(r, V(0.06f, 0f, d * 0.5f), 0.12f, 0.15f);
                Drum(r, V(f - 0.06f, 0f, d * 0.5f), 0.12f, 0.15f);
                for (int k = 0; k < 4; k++) Jar(r, V(0.14f + k * (f - 0.28f) / 3f, 0.2f, d * 0.5f), 0.2f, 0.32f);
                break;
        }
    }

    public static void MakeCombBench(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(CombBench).forms[form].y;
        switch (form)
        {
            case 0:
                Legs(r, f, d, top - 0.05f, 2, 0.26f);
                Dressed(r, KitPart.Plank, Baleen, V(0f, top - 0.05f, 0f), V(f, top, d));
                for (int k = 0; k < 4; k++) Dressed(r, KitPart.Panel, Baleen, V(0.15f + k * 0.2f, top, d * 0.3f), V(0.3f + k * 0.2f, top + 0.015f, d * 0.6f));
                break;
            case 1:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.34f, top - 0.07f);
                Blade(r, V(0f, top - 0.07f, 0f), V(f, top, d));
                KitParts.Arch(r, Rib, null, f - 0.3f, f - 0.05f, d * 0.5f, 0.04f, top, 0f, 0.12f, 0.03f);
                break;
            default:
                Legs(r, f, d, top - 0.05f, 3, 0.22f);
                Dressed(r, KitPart.Plank, Baleen, V(0f, top - 0.05f, 0f), V(f, top, d));
                for (int k = 0; k < 5; k++) Dressed(r, KitPart.Panel, Baleen, V(0.1f + k * 0.22f, 0.02f, d * 0.85f), V(0.12f + k * 0.22f, top - 0.1f, d - 0.02f));
                break;
        }
    }

    static void Plates(KitRecipe r, float x0, float x1, float z, float y, float high, int n, float lean)
    {
        r.Bones = BoneForm.Plain;
        r.Begin(KitPart.Panel, Baleen);
        for (int k = 0; k < n; k++)
        {
            float x = x0 + (x1 - x0) * (k + 0.5f) / n, h = high * (0.85f + 0.15f * ((k * 7) % 3) / 2f);
            r.Add(SolidShape.Box, Baleen, V(x, y + h * 0.5f, z), V((x1 - x0) / n - 0.02f, h, 0.02f), Quaternion.Euler(lean, 0f, 0f));
        }
        r.Bones = BoneForm.Fitted;
    }

    public static void MakePlateRack(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(PlateRack).forms[form].y;
        switch (form)
        {
            case 0:
                KitParts.Beam(r, Rib, V(0f, 0.05f, d * 0.5f), V(f, 0.05f, d * 0.5f), 0.08f);
                KitParts.Post(r, Rib, V(0.05f, 0f, d * 0.5f), h, 0.06f);
                KitParts.Post(r, Rib, V(f - 0.05f, 0f, d * 0.5f), h, 0.06f);
                KitParts.Beam(r, Rib, V(0.05f, h - 0.1f, d * 0.5f), V(f - 0.05f, h - 0.1f, d * 0.5f), 0.05f);
                Plates(r, 0.1f, f - 0.1f, d * 0.5f, 0.1f, h - 0.25f, 6, 0f);
                break;
            case 1:
                KitParts.Post(r, Rib, V(0.05f, 0f, d * 0.85f), h, 0.06f);
                KitParts.Post(r, Rib, V(f - 0.05f, 0f, d * 0.85f), h, 0.06f);
                KitParts.Beam(r, Rib, V(0.05f, h - 0.05f, d * 0.85f), V(f - 0.05f, h - 0.05f, d * 0.85f), 0.05f);
                Plates(r, 0.08f, f - 0.08f, d * 0.5f, 0f, h - 0.15f, 5, -14f);
                break;
            default:
                KitParts.Post(r, Rib, V(0.05f, 0f, d * 0.5f), h, 0.06f);
                KitParts.Post(r, Rib, V(f - 0.05f, 0f, d * 0.5f), h, 0.06f);
                KitParts.Beam(r, Rib, V(0.05f, h - 0.05f, d * 0.5f), V(f - 0.05f, h - 0.05f, d * 0.5f), 0.05f);
                Plates(r, 0.1f, f - 0.1f, d * 0.5f, 0.35f, h - 0.5f, 6, 0f);
                for (int k = 0; k < 6; k++) KitParts.Beam(r, Rope, V(0.1f + (f - 0.2f) * (k + 0.5f) / 6f, h - 0.08f, d * 0.5f), V(0.1f + (f - 0.2f) * (k + 0.5f) / 6f, h - 0.15f - 0.02f * k, d * 0.5f), 0.01f);
                break;
        }
    }

    public static void MakeToolRack(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(ToolRack).forms[form].y;
        switch (form)
        {
            case 0:
                KitParts.Post(r, Rib, V(0.05f, 0f, d * 0.6f), h, 0.06f);
                KitParts.Post(r, Rib, V(f - 0.05f, 0f, d * 0.6f), h, 0.06f);
                KitParts.Beam(r, Rib, V(0.05f, h - 0.15f, d * 0.6f), V(f - 0.05f, h - 0.15f, d * 0.6f), 0.06f);
                for (int k = 0; k < 4; k++) KitParts.Beam(r, Rib, V(0.2f + k * 0.17f, h - 0.17f, d * 0.4f), V(0.2f + k * 0.17f, h - 0.6f - 0.08f * (k % 2), d * 0.4f), 0.03f);
                break;
            case 1:
                Dressed(r, KitPart.Panel, Baleen, V(0f, 0.2f, d * 0.8f), V(f, h, d));
                for (int k = 0; k < 3; k++) KitParts.Beam(r, Rib, V(0.15f + k * 0.2f, h * 0.7f, d * 0.8f), V(0.15f + k * 0.2f, h * 0.7f, d * 0.4f), 0.03f);
                Drum(r, V(f * 0.5f, 0f, d * 0.6f), 0.2f, 0.2f);
                break;
            default:
                Drum(r, V(f * 0.3f, 0f, d * 0.5f), 0.28f, 0.3f);
                Drum(r, V(f * 0.7f, 0f, d * 0.5f), 0.28f, 0.3f);
                for (int k = 0; k < 5; k++) KitParts.Beam(r, Rib, V(f * (0.2f + 0.15f * k), 0.25f, d * 0.5f), V(f * (0.18f + 0.15f * k), h, d * (0.4f + 0.04f * k)), 0.03f);
                break;
        }
    }

    public static void MakeWorkBlock(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(WorkBlock).forms[form].y;
        switch (form)
        {
            case 0:
                r.Begin(KitPart.Footing, Vertebra);
                r.Add(SolidShape.Round, Vertebra, V(f * 0.5f, top * 0.5f, d * 0.5f), V(f - 0.05f, top, d - 0.05f), Quaternion.identity);
                break;
            case 1:
                Drum(r, V(0.15f, 0f, d * 0.5f), 0.22f, top - 0.08f);
                Drum(r, V(f - 0.15f, 0f, d * 0.5f), 0.22f, top - 0.08f);
                Blade(r, V(0f, top - 0.08f, 0f), V(f, top, d));
                break;
            default:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), f - 0.05f, top - 0.1f);
                KitParts.Beam(r, Rib, V(0f, top - 0.05f, d * 0.5f), V(f, top - 0.05f, d * 0.5f), 0.08f);
                KitParts.Lashing(r, V(f * 0.5f, top - 0.05f, d * 0.5f), 0.1f, false);
                break;
        }
    }

    public static void MakeCask(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(Cask).forms[form].y;
        switch (form)
        {
            case 0:
                Jar(r, V(f * 0.5f, 0f, d * 0.5f), f - 0.04f, h - 0.06f);
                Blade(r, V(0.05f, h - 0.06f, 0.05f), V(f - 0.05f, h, d - 0.05f));
                break;
            case 1:
                KitParts.Screen(r, null, Baleen, V(0.02f, 0f, 0.02f), true, f - 0.04f, h, 4, 1, d - 0.04f);
                KitParts.Lashing(r, V(f * 0.5f, h * 0.25f, d * 0.5f), f);
                KitParts.Lashing(r, V(f * 0.5f, h * 0.75f, d * 0.5f), f);
                Disc(r, V(f * 0.5f, h, d * 0.5f), f * 0.5f, 0.04f, Rye);
                break;
            default:
                KitParts.Arch(r, Rib, null, 0.02f, d - 0.02f, 0.1f, 0.06f, 0f, 0f, -0.2f, 0.06f, false);
                KitParts.Arch(r, Rib, null, 0.02f, d - 0.02f, f - 0.1f, 0.06f, 0f, 0f, -0.2f, 0.06f, false);
                for (int k = 0; k < 2; k++)
                {
                    r.Begin(KitPart.Tub, Vertebra);
                    r.Add(SolidShape.Round, Vertebra, V(f * 0.5f, 0.16f + k * 0.28f, d * 0.5f), V(0.3f, f - 0.1f, 0.3f), Quaternion.Euler(0f, 0f, 90f), KitCost.Of(SolidShape.Round) * 2);
                }
                break;
        }
    }

    public static void MakeHorse(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(SplittingHorse).forms[form].y;
        switch (form)
        {
            case 0:
                foreach (float x in new[] { 0.15f, f - 0.15f })
                {
                    KitParts.Beam(r, Rib, V(x, 0f, 0.02f), V(x, top - 0.05f, d * 0.5f), 0.05f);
                    KitParts.Beam(r, Rib, V(x, 0f, d - 0.02f), V(x, top - 0.05f, d * 0.5f), 0.05f);
                }
                KitParts.Beam(r, Rib, V(0f, top - 0.05f, d * 0.5f), V(f, top - 0.05f, d * 0.5f), 0.08f);
                Plates(r, f * 0.3f, f * 0.7f, d * 0.5f, top - 0.05f, 0.5f, 1, 0f);
                break;
            case 1:
                Drum(r, V(0.15f, 0f, d * 0.5f), 0.24f, top - 0.08f);
                Drum(r, V(f - 0.15f, 0f, d * 0.5f), 0.24f, top - 0.08f);
                Blade(r, V(0f, top - 0.08f, 0f), V(f, top, d));
                r.Begin(KitPart.Post, Rib);
                r.Add(SolidShape.Prism, Rib, V(f * 0.5f, top + 0.05f, d * 0.5f), V(0.08f, 0.1f, 0.12f), Quaternion.identity);
                break;
            default:
                Legs(r, f, d, top - 0.08f, 3, 0.2f);
                KitParts.Beam(r, Rib, V(0f, top - 0.04f, d * 0.5f), V(f, top - 0.04f, d * 0.5f), 0.08f);
                Plates(r, 0.1f, f * 0.6f, d * 0.5f, top, 0.03f, 2, 90f);
                KitParts.Lashing(r, V(f * 0.35f, top, d * 0.5f), 0.12f, false);
                break;
        }
    }

    public static void MakePlateStack(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(PlateStack).forms[form].y;
        r.Bones = BoneForm.Plain;
        switch (form)
        {
            case 0:
                KitParts.Beam(r, Rib, V(0f, 0.04f, 0.1f), V(f, 0.04f, 0.1f), 0.07f, false);
                KitParts.Beam(r, Rib, V(0f, 0.04f, d - 0.1f), V(f, 0.04f, d - 0.1f), 0.07f, false);
                r.Begin(KitPart.Panel, Baleen);
                for (int k = 0; k < 6; k++) r.Box(Baleen, V(0.02f + 0.01f * (k % 2), 0.08f + k * (h - 0.1f) / 6f, 0.02f), V(f - 0.02f - 0.02f * (k % 3), 0.08f + (k + 1) * (h - 0.1f) / 6f - 0.01f, d - 0.02f));
                break;
            case 1:
                Drum(r, V(0.2f, 0f, d * 0.5f), 0.2f, 0.12f);
                Drum(r, V(f - 0.2f, 0f, d * 0.5f), 0.2f, 0.12f);
                r.Bones = BoneForm.Plain;
                r.Begin(KitPart.Panel, Baleen);
                for (int k = 0; k < 5; k++) r.Add(SolidShape.Box, Baleen, V(f * 0.5f, 0.15f + k * 0.06f, d * 0.5f), V(f * 0.8f, 0.03f, d * 0.4f), Quaternion.Euler(0f, k % 2 == 0 ? 20f : -20f, 0f));
                break;
            default:
                r.Begin(KitPart.Panel, Baleen);
                for (int k = 0; k < 3; k++) r.Box(Baleen, V(0.02f + k * (f - 0.04f) / 3f, 0f, 0.05f), V((k + 1) * (f - 0.04f) / 3f - 0.02f, h - 0.05f * k, d - 0.05f));
                r.Bones = BoneForm.Fitted;
                for (int k = 0; k < 3; k++) KitParts.Lashing(r, V(0.02f + (k + 0.5f) * (f - 0.04f) / 3f, h * 0.5f, d * 0.5f), d - 0.1f, false);
                break;
        }
        r.Bones = BoneForm.Fitted;
    }
}
