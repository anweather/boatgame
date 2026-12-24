using UnityEngine;
using static BoneFurniture;
using static BoneFurnitureParts;

// The bone city's things a home's crafts work with, each in its three forms: nets, baskets, the band loom, treenails, cord, the quern and a carving block.
public static class BoneFurnitureCrafts
{
    const string Sand = "bone.bonesand";

    static void Net(KitRecipe r, Vector3 lo, Vector3 hi)
    {
        r.Bones = BoneForm.Plain;
        r.Begin(KitPart.Screen, Rope);
        int cols = Mathf.Max(2, Mathf.RoundToInt((hi.x - lo.x) / 0.12f)), rows = Mathf.Max(2, Mathf.RoundToInt((hi.y - lo.y) / 0.12f));
        for (int i = 0; i <= cols; i++)
        {
            float x = Mathf.Lerp(lo.x, hi.x, i / (float)cols);
            r.Box(Rope, V(x - 0.006f, lo.y, lo.z), V(x + 0.006f, hi.y, hi.z));
        }
        for (int j = 0; j <= rows; j++)
        {
            float y = Mathf.Lerp(lo.y, hi.y, j / (float)rows);
            r.Box(Rope, V(lo.x, y - 0.006f, lo.z), V(hi.x, y + 0.006f, hi.z));
        }
        r.Bones = BoneForm.Fitted;
    }

    public static void MakeNet(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(NetFrame).forms[form].y;
        switch (form)
        {
            case 0:
                KitParts.Arch(r, Rib, Vertebra, 0.06f, f - 0.06f, d * 0.6f, 0.07f, 0f, 0.2f, h - 0.25f, 0.06f);
                Net(r, V(0.2f, 0.25f, d * 0.6f - 0.01f), V(f - 0.2f, h - 0.3f, d * 0.6f + 0.01f));
                break;
            case 1:
                foreach (var foot in new[] { V(0.05f, 0f, 0.05f), V(f - 0.05f, 0f, 0.05f), V(f * 0.5f, 0f, d - 0.05f) })
                    KitParts.Beam(r, Rib, foot, V(f * 0.5f, h, d * 0.4f), 0.05f);
                r.Begin(KitPart.Panel, Rope);
                r.Add(SolidShape.Cone, Rope, V(f * 0.5f, h * 0.45f, d * 0.4f), V(f * 0.6f, h * 0.8f, d * 0.55f), Quaternion.identity);
                break;
            default:
                Drum(r, V(0.08f, 0f, d * 0.5f), 0.16f, 0.2f);
                Drum(r, V(f - 0.08f, 0f, d * 0.5f), 0.16f, 0.2f);
                KitParts.Post(r, Rib, V(0.08f, 0.2f, d * 0.5f), h - 0.2f, 0.06f);
                KitParts.Post(r, Rib, V(f - 0.08f, 0.2f, d * 0.5f), h - 0.2f, 0.06f);
                Net(r, V(0.12f, 0.35f, d * 0.5f - 0.01f), V(f - 0.12f, h - 0.1f, d * 0.5f + 0.01f));
                KitParts.Tub(r, Baleen, V(f * 0.5f, 0f, d * 0.2f), 0.24f, 0.16f);
                break;
        }
    }

    static void Basket(KitRecipe r, Vector3 foot, float wide, float high)
    {
        r.Begin(KitPart.Tub, Rye);
        r.Add(SolidShape.Round, Rye, foot + Vector3.up * (high * 0.5f), V(wide, high, wide), Quaternion.identity);
    }

    public static void MakeBaskets(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                Basket(r, V(0.2f, 0f, d * 0.5f), 0.36f, 0.26f);
                Basket(r, V(0.2f, 0.26f, d * 0.5f), 0.3f, 0.22f);
                Basket(r, V(f - 0.18f, 0f, d * 0.5f), 0.32f, 0.12f);
                break;
            case 1:
                for (int k = 0; k < 3; k++) Basket(r, V(0.15f + k * 0.28f, 0f, d * 0.5f), 0.24f, 0.2f + 0.06f * (k % 2));
                Roll(r, 0.05f, f - 0.05f, d * 0.85f, 0f, 0.1f);
                break;
            default:
                Basket(r, V(0.2f, 0f, d * 0.5f), 0.36f, f > 0.5f ? 0.7f : 0.5f);
                KitParts.Tub(r, Vertebra, V(f - 0.14f, 0f, d * 0.4f), 0.26f, 0.2f);
                r.Begin(KitPart.Pitch, Rye);
                r.Add(SolidShape.Cone, Rye, V(f - 0.14f, 0.3f, d * 0.4f), V(0.14f, 0.3f, 0.14f), Quaternion.identity);
                break;
        }
    }

    public static void MakeLoom(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(BandLoom).forms[form].y;
        switch (form)
        {
            case 0:
                KitParts.Arch(r, Rib, Vertebra, 0.05f, f - 0.05f, d - 0.1f, 0.06f, 0f, 0.12f, h - 0.2f, 0.05f);
                Drum(r, V(f * 0.5f, 0f, 0.12f), 0.16f, 0.14f);
                Warp(r, V(f * 0.5f, h - 0.15f, d - 0.1f), V(f * 0.5f, 0.14f, 0.12f), 0.08f);
                break;
            case 1:
                KitParts.Post(r, Rib, V(f * 0.5f, 0f, d - 0.06f), h, 0.05f);
                Warp(r, V(f * 0.5f, h - 0.1f, d - 0.06f), V(f * 0.5f, 0.35f, 0.1f), 0.07f);
                KitParts.Beam(r, Rib, V(f * 0.5f - 0.12f, 0.35f, 0.1f), V(f * 0.5f + 0.12f, 0.35f, 0.1f), 0.04f);
                Disc(r, V(f * 0.5f, 0f, 0.15f), 0.36f, 0.04f, Rye);
                break;
            default:
                KitParts.Post(r, Rib, V(0.05f, 0f, d * 0.85f), h, 0.05f);
                KitParts.Post(r, Rib, V(f - 0.05f, 0f, d * 0.85f), h, 0.05f);
                KitParts.Beam(r, Rib, V(0.05f, h - 0.05f, d * 0.85f), V(f - 0.05f, h - 0.05f, d * 0.85f), 0.05f);
                KitParts.Beam(r, Rib, V(0.05f, 0.3f, 0.15f), V(f - 0.05f, 0.3f, 0.15f), 0.07f);
                Drum(r, V(0.05f, 0f, 0.15f), 0.12f, 0.27f);
                Drum(r, V(f - 0.05f, 0f, 0.15f), 0.12f, 0.27f);
                Warp(r, V(f * 0.5f, h - 0.07f, d * 0.85f), V(f * 0.5f, 0.32f, 0.15f), 0.1f);
                break;
        }
    }

    static void Warp(KitRecipe r, Vector3 top, Vector3 foot, float wide)
    {
        r.Bones = BoneForm.Plain;
        var along = foot - top;
        r.Begin(KitPart.Screen, Rope);
        for (int k = 0; k < 5; k++)
        {
            float x = (k / 4f - 0.5f) * wide;
            KitParts.Beam(r, Rope, top + V(x, 0f, 0f), foot + V(x * 0.6f, 0f, 0f), 0.006f, false);
        }
        r.Begin(KitPart.Panel, Kelp);
        r.Add(SolidShape.Box, Kelp, top + along * 0.75f, V(wide * 0.7f, along.magnitude * 0.3f, 0.01f), Quaternion.FromToRotation(Vector3.up, -along.normalized));
        r.Bones = BoneForm.Fitted;
    }

    public static void MakeTreenail(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.42f, 0.4f);
                Pegs(r, V(f * 0.5f, 0.4f, d * 0.45f), 6);
                Disc(r, V(0.1f, 0f, 0.1f), 0.16f, 0.02f, Sand);
                break;
            case 1:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.3f, 0.32f);
                Blade(r, V(0.02f, 0.32f, 0.02f), V(f - 0.02f, 0.38f, d - 0.02f));
                Disc(r, V(f - 0.12f, 0.38f, d * 0.5f), 0.12f, 0.1f, Vertebra);
                Pegs(r, V(0.2f, 0.38f, d * 0.4f), 5);
                break;
            default:
                Drum(r, V(f * 0.5f, 0f, d * 0.4f), 0.4f, 0.36f);
                KitParts.Beam(r, Rib, V(f * 0.3f, 0.36f, d * 0.3f), V(f * 0.3f, 0.5f, d * 0.3f), 0.05f);
                KitParts.Beam(r, Rib, V(f * 0.7f, 0.36f, d * 0.3f), V(f * 0.7f, 0.5f, d * 0.3f), 0.05f);
                Pegs(r, V(f * 0.5f, 0f, d * 0.85f), 8);
                break;
        }
    }

    public static void MakeCord(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth, h = Of(CordTwister).forms[form].y;
        switch (form)
        {
            case 0:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.26f, 0.24f);
                KitParts.Post(r, Rib, V(f * 0.5f, 0.24f, d * 0.5f), h - 0.24f, 0.05f);
                KitParts.Beam(r, Rib, V(f * 0.5f, h - 0.02f, d * 0.5f), V(f * 0.5f, h - 0.1f, d * 0.1f), 0.04f);
                KitParts.Beam(r, Rope, V(f * 0.5f, h - 0.1f, d * 0.1f), V(f * 0.5f, 0.3f, 0.02f), 0.015f);
                Disc(r, V(f * 0.5f, 0.24f, d * 0.5f), 0.2f, 0.06f, Rope);
                break;
            case 1:
                KitParts.Post(r, Rib, V(0.06f, 0f, d * 0.6f), h, 0.05f);
                KitParts.Post(r, Rib, V(f - 0.06f, 0f, d * 0.6f), h, 0.05f);
                KitParts.Beam(r, Rope, V(0.06f, h * 0.8f, d * 0.6f), V(f - 0.06f, h * 0.8f, d * 0.6f), 0.02f);
                KitParts.Beam(r, Rope, V(0.06f, h * 0.7f, d * 0.6f), V(f - 0.06f, h * 0.72f, d * 0.6f), 0.02f);
                Disc(r, V(f * 0.5f, 0f, d * 0.4f), 0.24f, 0.08f, Kelp);
                break;
            default:
                foreach (var foot in new[] { V(0.05f, 0f, 0.05f), V(f - 0.05f, 0f, 0.05f), V(f * 0.5f, 0f, d - 0.05f) })
                    KitParts.Beam(r, Rib, foot, V(f * 0.5f, h, d * 0.45f), 0.04f);
                KitParts.Beam(r, Rope, V(f * 0.5f, h - 0.02f, d * 0.45f), V(f * 0.5f, 0.12f, d * 0.45f), 0.02f);
                Disc(r, V(f * 0.5f, 0f, d * 0.45f), 0.3f, 0.1f, Rope);
                break;
        }
    }

    public static void MakeQuern(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                Disc(r, V(f * 0.5f, 0f, d * 0.5f), 0.42f, 0.14f, Vertebra);
                Disc(r, V(f * 0.5f, 0.14f, d * 0.5f), 0.38f, 0.1f, Vertebra);
                KitParts.Post(r, Rib, V(f * 0.5f + 0.13f, 0.24f, d * 0.5f), 0.12f, 0.03f);
                break;
            case 1:
                KitParts.Footing(r, Shingle, V(f * 0.5f, 0f, d * 0.5f), 0.22f, 0.1f, 7, 6);
                Disc(r, V(f * 0.5f, 0f, d * 0.5f), 0.34f, 0.16f, Vertebra);
                Disc(r, V(f * 0.5f, 0.16f, d * 0.5f), 0.3f, 0.1f, Vertebra);
                KitParts.Tub(r, Vertebra, V(f - 0.08f, 0f, 0.08f), 0.14f, 0.12f);
                break;
            default:
                Blade(r, V(0f, 0f, 0f), V(f, 0.16f, d));
                r.Begin(KitPart.Footing, Vertebra);
                r.Add(SolidShape.Round, Vertebra, V(f * 0.5f, 0.21f, d * 0.5f), V(0.1f, f * 0.4f, 0.1f), Quaternion.Euler(0f, 0f, 90f));
                Disc(r, V(f * 0.15f, 0.16f, d * 0.5f), 0.12f, 0.03f, Sand);
                break;
        }
    }

    public static void MakeCarving(KitRecipe r, int form)
    {
        float f = r.frontage, d = r.depth;
        switch (form)
        {
            case 0:
                Drum(r, V(f * 0.5f, 0f, d * 0.5f), 0.4f, 0.4f);
                Carving(r, V(f * 0.5f, 0.4f, d * 0.5f), 0.1f);
                break;
            case 1:
                Drum(r, V(0.12f, 0f, d * 0.5f), 0.18f, 0.36f);
                Drum(r, V(f - 0.12f, 0f, d * 0.5f), 0.18f, 0.36f);
                Blade(r, V(0f, 0.36f, 0f), V(f, 0.42f, d));
                for (int k = 0; k < 3; k++) Carving(r, V(0.15f + k * (f - 0.3f) * 0.5f, 0.42f, d * 0.5f), 0.06f);
                break;
            default:
                Drum(r, V(0.2f, 0f, d * 0.5f), 0.36f, 0.4f);
                Carving(r, V(0.2f, 0.4f, d * 0.5f), 0.12f);
                KitParts.Post(r, Rib, V(f - 0.08f, 0f, d * 0.5f), 0.6f, 0.04f);
                KitParts.Beam(r, Rib, V(f - 0.2f, 0.45f, d * 0.5f), V(f - 0.02f, 0.45f, d * 0.5f), 0.03f);
                Carving(r, V(f - 0.12f, 0.46f, d * 0.5f), 0.05f);
                break;
        }
    }
}
