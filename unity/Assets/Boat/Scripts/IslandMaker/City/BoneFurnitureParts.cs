using UnityEngine;

// What several pieces of the bone city's furniture are made of: boxes and bones dressed as their stuff, vertebra drums and discs, baleen blades and slats, pots and hung fish, and the names of its looks.
public static class BoneFurnitureParts
{
    public const string Rib = "bone.rib", Vertebra = "bone.vertebra", Shingle = "bone.shingle", Baleen = "bone.baleen", Kelp = "bone.kelp", Rye = "bone.rye", Rope = CityLooks.Rope;
    public const string Chest = "chest", Shelf = "shelf", Hanging = "hanging store", Lamp = "lamp";
    public const string NetFrame = "net frame", BandLoom = "band loom", CordTwister = "cord twister";
    public const string CarverBench = "carver's bench", CombBench = "comb bench", PlateRack = "plate rack", ToolRack = "tool rack", WorkBlock = "work block", InnBench = "inn bench", Cask = "cask", PlateStack = "plate stack";

    public static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    public static void Dressed(KitRecipe r, KitPart part, string look, Vector3 lo, Vector3 hi)
    {
        r.Bones = BoneForm.Plain;
        KitBuildings.Slab(r, part, look, lo, hi);
        r.Bones = BoneForm.Fitted;
    }

    public static void Drum(KitRecipe r, Vector3 foot, float wide, float high, string look = Vertebra)
    {
        r.Bones = BoneForm.AlongY;
        r.Begin(KitPart.Footing, look);
        r.Add(SolidShape.Round, look, foot + Vector3.up * (high * 0.5f), V(wide, high, wide), Quaternion.identity);
        r.Bones = BoneForm.Fitted;
    }

    public static void Disc(KitRecipe r, Vector3 foot, float wide, float high, string look)
    {
        r.Begin(KitPart.Tub, look);
        r.Add(SolidShape.Round, look, foot + Vector3.up * (high * 0.5f), V(wide, high, wide), Quaternion.identity);
    }

    public static void Blade(KitRecipe r, Vector3 lo, Vector3 hi)
    {
        r.Begin(KitPart.Plank, Rib);
        r.Add(SolidShape.Pyramid, Rib, (lo + hi) * 0.5f, hi - lo, Quaternion.identity);
    }

    public static void Roll(KitRecipe r, float x0, float x1, float z, float y, float thick)
    {
        r.Begin(KitPart.Panel, Rye);
        r.Add(SolidShape.Round, Rye, V((x0 + x1) * 0.5f, y + thick * 0.5f, z), V(thick, x1 - x0, thick), Quaternion.Euler(0f, 0f, 90f));
        KitParts.Lashing(r, V(x0 + (x1 - x0) * 0.25f, y + thick * 0.5f, z), thick, false);
        KitParts.Lashing(r, V(x0 + (x1 - x0) * 0.75f, y + thick * 0.5f, z), thick, false);
    }

    public static void Pegs(KitRecipe r, Vector3 at, int n)
    {
        r.Bones = BoneForm.Plain;
        r.Begin(KitPart.Post, Rib);
        for (int k = 0; k < n; k++) r.Add(SolidShape.Box, Rib, at + V(0.03f * (k % 4) - 0.05f, 0.015f, 0.03f * (k / 4)), V(0.015f, 0.015f, 0.12f), Quaternion.Euler(0f, 20f * k, 0f));
        r.Bones = BoneForm.Fitted;
    }

    public static void Carving(KitRecipe r, Vector3 at, float high)
    {
        r.Begin(KitPart.Panel, Rib);
        r.Add(SolidShape.Prism, Rib, at + V(0f, high * 0.5f, 0f), V(high * 1.4f, high, high * 0.4f), Quaternion.identity);
    }

    public static void Legs(KitRecipe r, float f, float d, float top, int n, float wide)
    {
        for (int k = 0; k < n; k++) Drum(r, V(0.15f + (f - 0.3f) * k / Mathf.Max(1, n - 1), 0f, d * 0.5f), wide, top);
    }
}
