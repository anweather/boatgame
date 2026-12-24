using UnityEngine;
using static BoneFurniture;
using static BoneFurnitureParts;

// The bone city's furniture a home lives with, each piece in its three forms: hearths, beds, sleeping platforms and mats, tables, stools, chests, shelves, hanging stores, lamps, and the inn's long table and benches.
public static class BoneFurnitureHome
{
    const string SplitFish = "bone.fish", Soot = "bone.soot";

    static void Box(KitRecipe r, KitPart part, string look, Vector3 lo, Vector3 hi) => KitBuildings.Slab(r, part, look, lo, hi);

    static void Slats(KitRecipe r, string look, float x0, float x1, float z0, float z1, float y, float thick, float slat, float gap)
    {
        r.Bones = BoneForm.Plain;
        r.Begin(KitPart.Decking, look);
        for (float z = z0; z + slat <= z1 + 1e-3f; z += slat + gap) r.Box(look, V(x0, y - thick, z), V(x1, y, z + slat));
        r.Bones = BoneForm.Fitted;
    }

    public static void MakeHearth(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                KitParts.Footing(r, Shingle, V(f * 0.5f, 0f, d * 0.5f), f * 0.36f, 0.16f, 3 + r.seed, 8);
                KitParts.Tub(r, Vertebra, V(f * 0.5f, 0.02f, d * 0.5f), 0.36f, 0.3f);
                Disc(r, V(f * 0.5f, 0.28f, d * 0.5f), 0.26f, 0.04f, Soot);
                break;
            case 1:
                Box(r, KitPart.Floor, Shingle, V(0.12f, 0f, 0.12f), V(f - 0.12f, 0.05f, d - 0.12f));
                Box(r, KitPart.Floor, Soot, V(0.25f, 0.05f, 0.22f), V(f - 0.25f, 0.07f, d - 0.22f));
                r.Bones = BoneForm.AlongX;
                r.Begin(KitPart.Footing, Vertebra);
                r.Box(Vertebra, V(0f, 0f, 0f), V(f, 0.14f, 0.12f));
                r.Box(Vertebra, V(0f, 0f, d - 0.12f), V(f, 0.14f, d));
                r.Bones = BoneForm.Fitted;
                Drum(r, V(0.08f, 0f, d * 0.5f), 0.14f, 0.42f);
                Drum(r, V(f - 0.08f, 0f, d * 0.5f), 0.14f, 0.42f);
                KitParts.Beam(r, Rib, V(0.02f, 0.46f, d * 0.5f), V(f - 0.02f, 0.46f, d * 0.5f), 0.05f);
                break;
            default:
                r.Bones = BoneForm.AlongX;
                r.Begin(KitPart.Footing, Vertebra);
                r.Box(Vertebra, V(0f, 0f, 0f), V(f, 0.25f, 0.16f));
                r.Box(Vertebra, V(0f, 0f, d - 0.16f), V(f, 0.25f, d));
                r.Bones = BoneForm.AlongZ;
                r.Box(Vertebra, V(0f, 0f, 0.16f), V(0.16f, 0.25f, d - 0.16f));
                r.Box(Vertebra, V(f - 0.16f, 0f, 0.16f), V(f, 0.25f, d - 0.16f));
                r.Bones = BoneForm.Fitted;
                Box(r, KitPart.Floor, Shingle, V(0.16f, 0f, 0.16f), V(f - 0.16f, 0.22f, d - 0.16f));
                foreach (var foot in new[] { V(0.08f, 0f, 0.1f), V(f - 0.08f, 0f, 0.1f), V(f * 0.5f, 0f, d - 0.08f) })
                    KitParts.Beam(r, Rib, foot, V(f * 0.5f, 1.1f, d * 0.45f), 0.05f);
                KitParts.Beam(r, Rope, V(f * 0.5f, 1.08f, d * 0.45f), V(f * 0.5f, 0.6f, d * 0.45f), 0.015f);
                KitParts.Tub(r, Vertebra, V(f * 0.5f, 0.36f, d * 0.45f), 0.32f, 0.24f);
                break;
        }
    }

    public static void MakeBed(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(r.type).forms[form].y;
        switch (form)
        {
            case 0:
            {
                int ribs = d > 1.1f ? 3 : 2;
                for (int i = 0; i < ribs; i++)
                {
                    float x = 0.15f + (f - 0.3f) * i / (ribs - 1);
                    KitParts.Arch(r, Rib, null, 0.05f, d - 0.05f, x, 0.09f, 0.4f, 0f, -0.32f, 0.08f, false);
                }
                Slats(r, Baleen, 0.1f, f - 0.1f, 0.08f, d - 0.08f, top - 0.12f, 0.03f, 0.12f, 0.04f);
                Box(r, KitPart.Floor, Rye, V(0.12f, top - 0.12f, 0.1f), V(f - 0.12f, top, d - 0.1f));
                break;
            }
            case 1:
                Box(r, KitPart.Floor, Shingle, V(0.05f, 0f, 0.05f), V(f - 0.05f, top - 0.2f, d - 0.05f));
                r.Bones = BoneForm.AlongX;
                r.Begin(KitPart.Footing, Vertebra);
                r.Box(Vertebra, V(0f, 0f, 0f), V(f, top - 0.16f, 0.12f));
                r.Bones = BoneForm.Fitted;
                Box(r, KitPart.Floor, Rye, V(0.08f, top - 0.2f, 0.12f), V(f - 0.08f, top - 0.08f, d - 0.06f));
                Box(r, KitPart.Floor, Rye, V(0.08f, top - 0.08f, 0.15f), V(0.45f, top, d - 0.12f));
                break;
            default:
                Dressed(r, KitPart.Panel, Baleen, V(0f, 0f, 0f), V(f, top - 0.05f, 0.05f));
                Dressed(r, KitPart.Panel, Baleen, V(0f, 0f, d - 0.05f), V(f, top + 0.25f, d));
                Dressed(r, KitPart.Panel, Baleen, V(0f, 0f, 0.05f), V(0.05f, top + 0.15f, d - 0.05f));
                Dressed(r, KitPart.Panel, Baleen, V(f - 0.05f, 0f, 0.05f), V(f, top + 0.1f, d - 0.05f));
                Slats(r, Rib, 0.05f, f - 0.05f, 0.08f, d - 0.08f, top - 0.12f, 0.03f, 0.1f, 0.05f);
                Box(r, KitPart.Floor, Rye, V(0.07f, top - 0.12f, 0.07f), V(f - 0.07f, top, d - 0.07f));
                KitParts.Beam(r, Rib, V(0.02f, top + 0.2f, 0.02f), V(0.02f, top + 0.2f, d - 0.02f), 0.06f);
                break;
        }
    }

    public static void MakePlatform(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(Platform).forms[form].y;
        switch (form)
        {
            case 0:
                foreach (var c in new[] { V(0.15f, 0f, 0.15f), V(f - 0.15f, 0f, 0.15f), V(0.15f, 0f, d - 0.15f), V(f - 0.15f, 0f, d - 0.15f) }) Drum(r, c, 0.26f, top - 0.1f);
                Slats(r, Rib, 0.02f, f - 0.02f, 0.02f, d - 0.02f, top - 0.06f, 0.04f, 0.13f, 0.03f);
                for (int k = 0; k < 3; k++) Box(r, KitPart.Floor, Rye, V(0.08f + k * (f - 0.16f) / 3f, top - 0.06f, 0.1f), V(0.08f + (k + 1) * (f - 0.16f) / 3f - 0.04f, top, d - 0.1f));
                break;
            case 1:
                Box(r, KitPart.Floor, Shingle, V(0f, 0f, 0f), V(f, top - 0.15f, d));
                r.Begin(KitPart.Pitch, Kelp);
                r.Add(SolidShape.Box, Kelp, V(f * 0.5f, top - 0.1f, d * 0.5f), V(f - 0.1f, 0.1f, d - 0.1f), Quaternion.identity);
                for (int k = 0; k < 2; k++) Box(r, KitPart.Floor, Rye, V(0.1f + k * (f - 0.2f) * 0.5f, top - 0.05f, 0.15f), V(0.1f + (k + 1) * (f - 0.2f) * 0.5f - 0.05f, top, d - 0.15f));
                break;
            default:
                foreach (var c in new[] { V(0.15f, 0f, 0.15f), V(f - 0.15f, 0f, 0.15f), V(0.15f, 0f, d - 0.15f), V(f - 0.15f, 0f, d - 0.15f) }) Drum(r, c, 0.24f, top - 0.25f);
                Slats(r, Rib, 0.02f, f - 0.02f, 0.02f, d - 0.02f, top - 0.2f, 0.04f, 0.13f, 0.03f);
                Box(r, KitPart.Floor, Rye, V(0.06f, top - 0.2f, 0.06f), V(f - 0.06f, top - 0.1f, d - 0.06f));
                for (int k = 0; k < 4; k++) Dressed(r, KitPart.Panel, Baleen, V(0.05f + k * (f - 0.1f) / 4f, 0f, d - 0.05f), V(0.05f + (k + 1) * (f - 0.1f) / 4f - 0.03f, top + 0.05f + 0.05f * (k % 2), d));
                Dressed(r, KitPart.Panel, Baleen, V(0f, 0f, 0.05f), V(0.05f, top, d - 0.05f));
                Dressed(r, KitPart.Panel, Baleen, V(f - 0.05f, 0f, 0.05f), V(f, top, d - 0.05f));
                break;
        }
    }

    public static void MakeMats(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                Roll(r, 0.02f, f - 0.02f, d * 0.5f, 0f, 0.22f);
                break;
            case 1:
                Roll(r, 0.02f, f - 0.02f, d * 0.28f, 0f, 0.2f);
                Roll(r, 0.06f, f - 0.06f, d * 0.72f, 0f, 0.2f);
                break;
            default:
                r.Begin(KitPart.Pitch, Kelp);
                r.Add(SolidShape.Box, Kelp, V(f * 0.5f, 0.05f, d * 0.5f), V(f, 0.1f, d), Quaternion.identity);
                Roll(r, 0.05f, f - 0.05f, d * 0.5f, 0.1f, 0.2f);
                break;
        }
    }

    public static void MakeTable(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(Table).forms[form].y;
        switch (form)
        {
            case 0:
                KitParts.Arch(r, Rib, null, 0.12f, f - 0.12f, d * 0.4f, 0.08f, 0f, 0f, top - 0.1f, 0.07f);
                KitParts.Arch(r, Rib, null, 0.1f, d - 0.1f, f * 0.5f, 0.08f, 0f, 0f, top - 0.1f, 0.07f, false);
                Blade(r, V(0f, top - 0.1f, 0f), V(f, top, d));
                break;
            case 1:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.4f, 0.28f);
                Drum(r, V(f * 0.5f, 0.28f, d * 0.5f), 0.34f, 0.24f);
                Disc(r, V(f * 0.5f, top - 0.1f, d * 0.5f), f, 0.1f, Vertebra);
                break;
            default:
                foreach (float x in new[] { 0.12f, f - 0.12f })
                {
                    Drum(r, V(x, 0f, d * 0.5f), 0.2f, top - 0.05f);
                    KitParts.Beam(r, Rib, V(x, 0.05f, 0.05f), V(x, 0.05f, d - 0.05f), 0.06f);
                }
                Dressed(r, KitPart.Plank, Baleen, V(0f, top - 0.05f, 0f), V(f, top, d));
                break;
        }
    }

    public static void MakeStool(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                r.Begin(KitPart.Footing, Vertebra);
                r.Add(SolidShape.Round, Vertebra, V(f * 0.5f, 0.2f, d * 0.45f), V(0.34f, 0.4f, 0.32f), Quaternion.identity);
                r.Begin(KitPart.Post, Vertebra);
                r.Add(SolidShape.Pyramid, Vertebra, V(f * 0.5f, 0.52f, d * 0.85f), V(0.12f, 0.24f, 0.08f), Quaternion.Euler(-8f, 0f, 0f));
                break;
            case 1:
                Drum(r, V(0.1f, 0f, d * 0.5f), 0.18f, 0.28f);
                Drum(r, V(f - 0.1f, 0f, d * 0.5f), 0.18f, 0.28f);
                KitParts.Arch(r, Rib, null, 0.06f, f - 0.06f, d * 0.5f, 0.12f, 0.28f, 0f, 0.12f, 0.1f);
                break;
            default:
                r.Begin(KitPart.Tub, Baleen);
                r.Add(SolidShape.Round, Baleen, V(f * 0.5f, 0.15f, d * 0.5f), V(f - 0.04f, 0.3f, d - 0.04f), Quaternion.identity);
                KitParts.Lashing(r, V(f * 0.5f, 0.2f, d * 0.5f), f - 0.04f);
                Disc(r, V(f * 0.5f, 0.3f, d * 0.5f), f - 0.02f, 0.1f, Rye);
                break;
        }
    }

    public static void MakeChest(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(Chest).forms[form].y;
        switch (form)
        {
            case 0:
                KitParts.Beam(r, Rib, V(0f, 0.04f, 0.08f), V(f, 0.04f, 0.08f), 0.07f);
                KitParts.Beam(r, Rib, V(0f, 0.04f, d - 0.08f), V(f, 0.04f, d - 0.08f), 0.07f);
                KitParts.Screen(r, null, Baleen, V(0.04f, 0.08f, 0.02f), true, f - 0.08f, h - 0.08f, 4, 1, d - 0.04f);
                Dressed(r, KitPart.Panel, Baleen, V(0.03f, h - 0.03f, 0.02f), V(f - 0.03f, h, d - 0.02f));
                break;
            case 1:
                r.Begin(KitPart.Tub, Vertebra);
                r.Add(SolidShape.Round, Vertebra, V(f * 0.5f, (h - 0.06f) * 0.5f, d * 0.5f), V(f, h - 0.06f, d), Quaternion.identity, KitCost.Of(SolidShape.Round) * 2);
                Blade(r, V(0.02f, h - 0.06f, 0.02f), V(f - 0.02f, h, d - 0.02f));
                break;
            default:
                Dressed(r, KitPart.Panel, Baleen, V(0f, 0f, 0f), V(f, h - 0.08f, d));
                foreach (float x in new[] { 0.18f, f - 0.18f }) KitParts.Lashing(r, V(x, (h - 0.08f) * 0.5f, d * 0.5f), d, false);
                KitParts.Beam(r, Rib, V(0f, h - 0.04f, d * 0.5f), V(f, h - 0.04f, d * 0.5f), 0.08f);
                break;
        }
    }

    public static void MakeShelf(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(Shelf).forms[form].y;
        switch (form)
        {
            case 0:
                foreach (float x in new[] { 0.1f, f * 0.5f, f - 0.1f })
                    for (int k = 0; k < 3; k++) Drum(r, V(x, k * h / 3f, d * 0.5f), 0.18f, h / 3f - 0.02f);
                KitParts.Beam(r, Rib, V(0f, h * 0.48f, d * 0.5f), V(f, h * 0.48f, d * 0.5f), 0.1f);
                KitParts.Beam(r, Rib, V(0f, h - 0.02f, d * 0.5f), V(f, h - 0.02f, d * 0.5f), 0.1f);
                Pots(r, f, d, h * 0.48f + 0.05f, 3);
                break;
            case 1:
                foreach (float x in new[] { 0.1f, f - 0.1f })
                    for (int k = 0; k < 3; k++) Drum(r, V(x, k * h / 3f, d * 0.5f), 0.18f, h / 3f - 0.02f);
                Blade(r, V(0f, h * 0.33f, 0f), V(f, h * 0.33f + 0.06f, d));
                Blade(r, V(0f, h - 0.06f, 0f), V(f, h, d));
                Pots(r, f, d, h * 0.33f + 0.06f, 2);
                break;
            default:
                KitParts.Post(r, Rib, V(0.04f, 0f, d * 0.5f), h, 0.08f);
                KitParts.Post(r, Rib, V(f - 0.04f, 0f, d * 0.5f), h, 0.08f);
                for (int k = 1; k <= 3; k++) Dressed(r, KitPart.Plank, Baleen, V(0.08f, k * h / 3f - 0.04f, 0f), V(f - 0.08f, k * h / 3f, d));
                Pots(r, f, d, h / 3f, 4);
                break;
        }
    }

    static void Pots(KitRecipe r, float f, float d, float y, int n)
    {
        for (int k = 0; k < n; k++) Disc(r, V((k + 0.5f) * f / n, y, d * 0.5f), 0.12f, 0.14f, Vertebra);
    }

    static void HungFish(KitRecipe r, float x0, float x1, float y, float z, int n)
    {
        r.Begin(KitPart.Panel, SplitFish);
        for (int k = 0; k < n; k++)
        {
            float x = x0 + (x1 - x0) * (k + 0.5f) / n;
            r.Add(SolidShape.Prism, SplitFish, V(x, y - 0.2f, z), V(0.12f, 0.36f, 0.02f), Quaternion.Euler(0f, 0f, 180f));
        }
    }

    public static void MakeHanging(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(Hanging).forms[form].y;
        switch (form)
        {
            case 0:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.3f, 0.22f);
                KitParts.Post(r, Rib, V(f * 0.5f, 0.22f, d * 0.5f), h - 0.22f, 0.07f);
                KitParts.Beam(r, Rib, V(0.02f, h - 0.1f, d * 0.5f), V(f - 0.02f, h - 0.1f, d * 0.5f), 0.05f);
                HungFish(r, 0.05f, f - 0.05f, h - 0.12f, d * 0.5f, 4);
                break;
            case 1:
                KitParts.Post(r, Rib, V(0.05f, 0f, d * 0.6f), h, 0.07f);
                KitParts.Post(r, Rib, V(f - 0.05f, 0f, d * 0.6f), h, 0.07f);
                Dressed(r, KitPart.Plank, Baleen, V(0f, h - 0.08f, d * 0.4f), V(f, h, d * 0.8f));
                r.Begin(KitPart.Pitch, Kelp);
                for (int k = 0; k < 3; k++) r.Add(SolidShape.Cone, Kelp, V(0.2f + k * (f - 0.4f) * 0.5f, h - 0.4f, d * 0.6f), V(0.18f, 0.6f, 0.14f), Quaternion.Euler(180f, 0f, 0f));
                break;
            default:
                Drum(r, V(f * 0.5f, 0f, d * 0.6f), 0.26f, 0.2f);
                KitParts.Post(r, Rib, V(f * 0.5f, 0.2f, d * 0.6f), h - 0.2f, 0.07f);
                KitParts.Beam(r, Rib, V(f * 0.5f, h - 0.05f, d * 0.6f), V(f * 0.5f, h - 0.2f, d * 0.3f), 0.05f);
                r.Begin(KitPart.Panel, Rope);
                r.Add(SolidShape.Round, Rope, V(f * 0.5f, h - 0.6f, d * 0.35f), V(0.32f, 0.6f, 0.28f), Quaternion.identity);
                HungFish(r, f * 0.5f - 0.12f, f * 0.5f + 0.12f, h - 0.45f, d * 0.35f, 2);
                break;
        }
    }

    static void Flame(KitRecipe r, Vector3 cup)
    {
        Disc(r, cup, 0.16f, 0.07f, Vertebra);
        r.Begin(KitPart.Tub, Soot);
        r.Add(SolidShape.Cone, Soot, cup + V(0f, 0.1f, 0f), V(0.04f, 0.06f, 0.04f), Quaternion.identity);
    }

    public static void MakeLamp(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(Lamp).forms[form].y;
        switch (form)
        {
            case 0:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.28f, 0.16f);
                KitParts.Post(r, Rib, V(f * 0.5f, 0.16f, d * 0.5f), h - 0.24f, 0.05f);
                Flame(r, V(f * 0.5f, h - 0.08f, d * 0.5f));
                break;
            case 1:
                KitParts.Arch(r, Rib, Vertebra, 0.06f, f - 0.06f, d * 0.5f, 0.06f, 0f, 0.12f, h - 0.16f, 0.05f);
                KitParts.Beam(r, Rope, V(f * 0.5f, h - 0.06f, d * 0.5f), V(f * 0.5f, h - 0.4f, d * 0.5f), 0.012f);
                Flame(r, V(f * 0.5f, h - 0.47f, d * 0.5f));
                break;
            default:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.34f, 0.24f);
                Drum(r, V(f * 0.5f, 0.24f, d * 0.5f), 0.28f, 0.22f);
                Flame(r, V(f * 0.5f, 0.46f, d * 0.5f));
                break;
        }
    }

    public static void MakeLongTable(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(LongTable).forms[form].y;
        switch (form)
        {
            case 0:
                foreach (float x in new[] { 0.2f, f - 0.2f }) KitParts.Arch(r, Rib, null, 0.08f, d - 0.08f, x, 0.08f, 0f, 0f, top - 0.1f, 0.07f, false);
                Blade(r, V(0f, top - 0.1f, 0f), V(f * 0.52f, top, d));
                Blade(r, V(f * 0.48f, top - 0.1f, 0f), V(f, top, d));
                break;
            case 1:
                Legs(r, f, d, top - 0.06f, 3, 0.28f);
                Dressed(r, KitPart.Plank, Baleen, V(0f, top - 0.06f, 0f), V(f, top, d));
                break;
            default:
                foreach (float x in new[] { 0.2f, f * 0.5f, f - 0.2f })
                {
                    Drum(r, V(x, 0f, d * 0.5f), 0.24f, (top - 0.06f) * 0.5f);
                    Drum(r, V(x, (top - 0.06f) * 0.5f, d * 0.5f), 0.2f, (top - 0.06f) * 0.5f);
                }
                Slats(r, Rib, 0f, f, 0f, d, top, 0.06f, 0.14f, 0.03f);
                break;
        }
        Disc(r, V(f * 0.3f, top, d * 0.5f), 0.12f, 0.1f, Vertebra);
        Disc(r, V(f * 0.65f, top, d * 0.4f), 0.12f, 0.1f, Vertebra);
    }

    public static void MakeInnBench(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, top = Of(InnBench).forms[form].y;
        switch (form)
        {
            case 0:
                Drum(r, V(0.15f, 0f, d * 0.5f), 0.26f, top - 0.12f);
                Drum(r, V(f - 0.15f, 0f, d * 0.5f), 0.26f, top - 0.12f);
                KitParts.Arch(r, Rib, null, 0.1f, f - 0.1f, d * 0.5f, 0.14f, top - 0.12f, 0f, 0.1f, 0.12f);
                break;
            case 1:
                Legs(r, f, d, top - 0.05f, 2, 0.26f);
                Dressed(r, KitPart.Plank, Baleen, V(0f, top - 0.05f, 0f), V(f, top, d));
                break;
            default:
                Legs(r, f, d, top - 0.1f, 3, 0.22f);
                KitParts.Beam(r, Rib, V(0f, top - 0.05f, d * 0.3f), V(f, top - 0.05f, d * 0.3f), 0.1f);
                KitParts.Beam(r, Rib, V(0f, top - 0.05f, d * 0.7f), V(f, top - 0.05f, d * 0.7f), 0.1f);
                break;
        }
    }
}
