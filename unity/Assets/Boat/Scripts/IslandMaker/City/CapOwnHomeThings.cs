using UnityEngine;
using static CapCraft;

// Households' own things kept for love, play or remembering (CapOwnThings): a puffball with a face, an empty cradle, a game half played, a row of spoons.
public static class CapOwnHomeThings
{
    internal static void FacedPuffball(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.38f);
        CapGrowth.Puffball(c.g, V(0f, 0.55f, 0.26f), 0.17f, 4, CapGrowth.Puff);
        foreach (float x in new[] { -0.055f, 0.06f }) CapGrowth.Puffball(c.g, V(x, 0.59f, 0.415f), 0.017f, 1, CityLooks.Soot);
        c.Bent(CityLooks.Soot, 0.007f, 5, V(-0.06f, 0.51f, 0.418f), V(0f, 0.485f, 0.43f), V(0.07f, 0.515f, 0.415f));
    }

    internal static void Drum(CapCraft c)
    {
        c.g.Handled(HandWords.Drum, () =>
        {
            c.Turned(V(0f, 0f, 0.26f), CityLooks.CapSkin, 18, (0.17f, 0f), (0.21f, 0.2f), (0.18f, 0.44f), (0.19f, 0.46f));
            c.Turned(V(0f, 0.46f, 0.26f), CityLooks.Linen, 18, (0.19f, 0f), (0.17f, 0.012f), (0.001f, 0.014f));
            for (int k = 0; k < 9; k++) c.Rope(V(0.19f * Mathf.Cos(0.698f * k), 0.45f, 0.26f + 0.19f * Mathf.Sin(0.698f * k)), V(0.18f * Mathf.Cos(0.698f * k + 0.35f), 0.03f, 0.26f + 0.18f * Mathf.Sin(0.698f * k + 0.35f)), 0f, 0.012f, 1);
        });
        c.Stick(V(-0.1f, 0.49f, 0.2f), V(0.18f, 0.49f, 0.32f), 0.011f);
    }

    internal static void Coat(CapCraft c)
    {
        c.Stick(V(0f, 0f, 0.26f), V(0f, 1.36f, 0.24f), 0.02f);
        c.Turned(V(0f, 0f, 0.26f), Tuff, 12, (0.16f, 0f), (0.14f, 0.06f), (0.001f, 0.08f));
        c.g.Sheet(18, 7, (i, j) =>
        {
            float a = CapCraft.Round * i / 18f, v = j / 7f, s = new[] { 0.25f, 0.23f, 0.2f, 0.17f, 0.16f, 0.19f, 0.15f, 0.05f }[j] * (1f + 0.07f * Mathf.Sin(9f * a) * (1f - v));
            return V(Mathf.Cos(a) * s, 0.3f + 1f * v, 0.25f + Mathf.Sin(a) * s * 0.75f);
        }, (_, j) => j == 0 ? CityLooks.OchreBoard : j is 3 ? Dye : CityLooks.Madder, true);
        foreach (float s in new[] { -1f, 1f }) c.g.Tube(new[] { V(s * 0.12f, 1.14f, 0.25f), V(s * 0.27f, 0.98f, 0.27f), V(s * 0.28f, 0.72f, 0.31f) }, t => 0.055f + 0.02f * t, 8, (_, j) => j == 2 ? CityLooks.OchreBoard : CityLooks.Madder);
    }

    internal static void StoneRing(CapCraft c)
    {
        c.Turned(V(0f, 0f, 0.26f), Lilac, 20, (0.24f, 0f), (0.24f, 0.05f), (0.22f, 0.05f), (0.21f, 0.035f), (0.001f, 0.04f));
        for (int k = 0; k < 9; k++) CapGrowth.Boulder(c.g, V(0.15f * Mathf.Cos(0.698f * k), 0.07f, 0.26f + 0.15f * Mathf.Sin(0.698f * k)), V(0.03f, 0.05f + 0.02f * c.U(), 0.025f), 40f * k, k, k == 4 ? Dye : Tuff);
        c.Lit(V(0f, 0.04f, 0.26f), 0.06f, 0.2f);
    }

    internal static void BoxedSnail(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.36f);
        foreach (var (lo, hi) in new[] { (V(-0.22f, 0.36f, 0.1f), V(0.22f, 0.4f, 0.42f)), (V(-0.22f, 0.36f, 0.1f), V(-0.19f, 0.58f, 0.42f)), (V(0.19f, 0.36f, 0.1f), V(0.22f, 0.58f, 0.42f)), (V(-0.22f, 0.36f, 0.1f), V(0.22f, 0.58f, 0.13f)), (V(-0.22f, 0.36f, 0.39f), V(0.22f, 0.45f, 0.42f)) }) c.Board(lo, hi, Shelf, null, 0.01f);
        CapGrowth.MossTuft(c.g, V(-0.02f, 0.41f, 0.26f), 0.15f);
        c.g.Tube(new[] { V(-0.12f, 0.45f, 0.28f), V(0.03f, 0.44f, 0.28f), V(0.12f, 0.48f, 0.28f), V(0.14f, 0.55f, 0.28f) }, t => 0.04f * (1.2f - 0.5f * t), 8, (_, _) => Flesh);
        CapGrowth.Puffball(c.g, V(-0.03f, 0.53f, 0.27f), 0.085f, 6, CityLooks.CapSkin);
        foreach (float z in new[] { 0.265f, 0.295f }) c.Stick(V(0.14f, 0.57f, z), V(0.17f, 0.64f, z), 0.005f, Flesh);
    }

    internal static void MossGarden(CapCraft c)
    {
        c.Turned(V(0f, 0f, 0.26f), Tuff, 20, (0.18f, 0f), (0.27f, 0.24f), (0.25f, 0.25f), (0.23f, 0.2f), (0.001f, 0.19f));
        for (int k = 0; k < 11; k++) CapGrowth.Boulder(c.g, V(0.16f * Mathf.Sqrt(k / 11f) * Mathf.Cos(2.4f * k), 0.21f, 0.26f + 0.16f * Mathf.Sqrt(k / 11f) * Mathf.Sin(2.4f * k)), V(0.07f, 0.05f + 0.05f * c.U(), 0.06f), 40f * k, k, Moss);
        for (int k = 0; k < 4; k++) CapGrowth.Little(c.g, V(0.1f * Mathf.Cos(1.7f * k), 0.22f, 0.26f + 0.1f * Mathf.Sin(1.7f * k)), 0.12f + 0.05f * k, 0.045f, k);
        c.Light(V(0f, 0.45f, 0.28f), 0.25f, Moss);
    }

    internal static void GiantPuffball(CapCraft c)
    {
        CapGrowth.Puffball(c.g, V(0f, 0.17f, 0.26f), 0.24f, 5);
        c.Turned(V(0f, 0f, 0.26f), CityLooks.OldPlait, 16, (0.22f, 0f), (0.25f, 0.05f), (0.2f, 0.08f));
        for (int k = 0; k < 5; k++) c.Turned(V(0.16f * Mathf.Cos(1.2f * k), 0.3f + 0.02f * k, 0.26f + 0.17f * Mathf.Sin(1.2f * k)), CityLooks.CapBrown, 6, (0.02f, 0f), (0.001f, 0.01f));
    }

    internal static void SmallShoes(CapCraft c)
    {
        c.Shelves(0f, 0.6f, 0.62f, 0.95f);
        for (int k = 0; k < 8; k++)
        {
            var p = c.OnWall(-0.22f + 0.13f * (k % 4), k < 4 ? 0.62f : 0.95f, 0.1f);
            float s = 0.7f + 0.08f * k;
            foreach (float o in new[] { -0.022f, 0.022f }) CapGrowth.Boulder(c.g, p + V(o * s, 0.02f, 0f), V(0.019f, 0.032f, 0.052f) * s, 0f, k, new[] { Dye, CityLooks.Madder, CityLooks.CapSkin, CityLooks.Woad }[k % 4]);
        }
        c.Sack(V(0f, 0f, 0.24f), 0.3f, CityLooks.Linen);
    }

    internal static void EmptyCradle(CapCraft c)
    {
        foreach (float s in new[] { -0.2f, 0.2f }) c.Bent(Shelf, 0.019f, 6, V(s, 0.08f, 0.06f), V(s, 0.02f, 0.25f), V(s, 0.08f, 0.44f));
        c.g.Sheet(20, 5, (i, j) =>
        {
            float a = CapCraft.Round * i / 20f;
            var (s, y) = new[] { (0.55f, 0.06f), (0.95f, 0.2f), (1f, 0.32f), (0.93f, 0.32f), (0.8f, 0.2f), (0f, 0.16f) }[j];
            return V(Mathf.Cos(a) * 0.29f * s, y + (j is 2 or 3 ? 0.07f * Mathf.Max(0f, -Mathf.Cos(a)) : 0f), 0.25f + Mathf.Sin(a) * 0.17f * s);
        }, (_, j) => j == 2 ? CityLooks.CapRim : Flesh, true);
        CapGrowth.Boulder(c.g, V(0.04f, 0.2f, 0.25f), V(0.2f, 0.05f, 0.11f), 0f, 3, CityLooks.Madder);
        c.Strung(c.OnWall(-0.2f, 1.3f, 0.1f), c.OnWall(0.2f, 1.3f, 0.1f), 5, 0.035f, Dye);
    }

    internal static void CatLamp(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.3f);
        CapGrowth.Boulder(c.g, V(0f, 0.36f, 0.26f), V(0.13f, 0.19f, 0.1f), 0f, 2, Lantern);
        CapGrowth.Puffball(c.g, V(0f, 0.6f, 0.29f), 0.075f, 2, Lantern);
        foreach (float s in new[] { -0.045f, 0.045f }) c.Turned(V(s, 0.65f, 0.28f), Lantern, 5, (0.025f, 0f), (0.001f, 0.055f));
        c.Bent(Lantern, 0.018f, 6, V(0.1f, 0.33f, 0.2f), V(0.22f, 0.36f, 0.24f), V(0.22f, 0.5f, 0.26f));
        foreach (float s in new[] { -0.026f, 0.026f }) CapGrowth.Puffball(c.g, V(s, 0.62f, 0.355f), 0.01f, 1, Dark);
        c.Light(V(0f, 0.6f, 0.5f), 0.3f);
    }

    internal static void TallLantern(CapCraft c)
    {
        CapGrowth.Boulder(c.g, V(0f, 0.05f, 0.26f), V(0.19f, 0.12f, 0.18f), 0f, 1, Tuff);
        c.Lit(V(0f, 0.08f, 0.26f), 0.25f, 1.12f);
    }

    internal static void PurpleRobe(CapCraft c)
    {
        c.Cloak(0f, 1.75f, Dye);
        c.Stick(V(0.27f, 0f, 0.4f), c.OnWall(0.24f, 1.75f, 0.05f), 0.016f, CityLooks.OchreBoard);
        CapOwnThings.Plinth(c, 0.3f);
        c.Turned(V(0f, 0.28f, 0.27f), CityLooks.OchreBoard, 14, (0.11f, 0f), (0.115f, 0.06f), (0.1f, 0.06f), (0.1f, 0.01f));
    }

    internal static void RootMan(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.2f);
        c.Bent(CityLooks.OldLog, 0.055f, 8, V(0f, 0.36f, 0.26f), V(0.02f, 0.52f, 0.26f), V(0f, 0.72f, 0.25f));
        CapGrowth.Puffball(c.g, V(0f, 0.79f, 0.25f), 0.07f, 3, CityLooks.OldLog);
        foreach (float s in new[] { -1f, 1f })
        {
            c.Bent(CityLooks.OldLog, 0.026f, 6, V(0f, 0.66f, 0.26f), V(0.15f * s, 0.6f, 0.28f), V(0.2f * s, 0.74f, 0.3f));
            c.Bent(CityLooks.OldLog, 0.032f, 6, V(0f, 0.42f, 0.26f), V(0.08f * s, 0.28f, 0.28f), V(0.12f * s, 0.13f, 0.3f));
        }
    }

    internal static void SecondCup(CapCraft c)
    {
        c.Shelves(0f, 0.55f, 1.05f);
        foreach (float x in new[] { -0.09f, 0.09f }) c.g.Handled(HandWords.Cup, () => c.Turned(c.OnWall(x, 1.05f, 0.11f), x > 0f ? Dye : Flesh, 10, (0.03f, 0f), (0.042f, 0.07f), (0.036f, 0.07f), (0.001f, 0.015f)));
        c.Lit(c.OnWall(0.2f, 1.05f, 0.1f), 0.035f, 0.13f);
        c.Pouffe(V(0f, 0f, 0.26f), 0.2f, WornPuff, 0f);
    }

    internal static void HalfPlayedGame(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.26f);
        c.Board(V(-0.2f, 0.25f, 0.08f), V(0.2f, 0.28f, 0.46f), Shelf, WornShelf);
        for (int k = 0; k < 19; k++) CapGrowth.Puffball(c.g, V(-0.16f + 0.08f * (k * 7 % 5), 0.287f, 0.11f + 0.08f * (k * 3 % 4) + 0.01f), 0.021f, k, k % 2 == 0 ? Puff : Dye);
    }

    internal static void BeetleCage(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.3f);
        for (int k = 0; k < 12; k++) c.Bent(CityLooks.Plait, 0.006f, 4, V(0.15f * Mathf.Cos(0.5236f * k), 0.3f, 0.26f + 0.15f * Mathf.Sin(0.5236f * k)), V(0.16f * Mathf.Cos(0.5236f * k), 0.5f, 0.26f + 0.16f * Mathf.Sin(0.5236f * k)), V(0f, 0.68f, 0.26f));
        c.Turned(V(0f, 0.29f, 0.26f), CityLooks.OldPlait, 14, (0.16f, 0f), (0.16f, 0.02f), (0.001f, 0.022f));
        CapGrowth.Boulder(c.g, V(0.02f, 0.34f, 0.27f), V(0.06f, 0.05f, 0.04f), 20f, 2, Moss);
        for (int k = 0; k < 3; k++)
            foreach (float s in new[] { -1f, 1f }) c.Stick(V(-0.02f + 0.035f * k, 0.335f, 0.27f), V(-0.025f + 0.04f * k, 0.31f, 0.27f + 0.07f * s), 0.004f, Dark, 3);
        c.Light(V(0f, 0.5f, 0.3f), 0.1f, Moss);
    }

    internal static void CarvedStool(CapCraft c)
    {
        CapThings.CapTable(c, V(0f, 0f, 0.26f), 0.2f, 0.44f);
        for (int k = 0; k < 9; k++) c.Bent(Dye, 0.007f, 4, V(0.1f * Mathf.Cos(0.698f * k), 0.446f, 0.26f + 0.1f * Mathf.Sin(0.698f * k)), V(0.15f * Mathf.Cos(0.698f * k + 0.2f), 0.447f, 0.26f + 0.15f * Mathf.Sin(0.698f * k + 0.2f)));
        c.Seat(V(0f, 0.45f, 0.26f), 0f);
    }

    internal static void StandingStone(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.26f);
        c.Turned(V(0f, 0.24f, 0.26f), Lilac, 18, (0.23f, 0f), (0.23f, 0.03f), (0.001f, 0.035f));
        for (int k = 0; k < 7; k++) CapGrowth.Boulder(c.g, V(0.17f * Mathf.Cos(0.62f * k), 0.33f, 0.26f + 0.17f * Mathf.Sin(0.62f * k)), V(0.028f, 0.07f, 0.022f), 60f * k, k, Tuff);
        CapGrowth.Boulder(c.g, V(-0.05f, 0.42f, 0.2f), V(0.055f, 0.2f, 0.045f), 12f, 9, Tuff);
        CapGrowth.MossTuft(c.g, V(-0.05f, 0.29f, 0.24f), 0.07f);
    }

    internal static void ScarecrowCoat(CapCraft c)
    {
        c.Stick(V(0f, 0f, 0.26f), V(0f, 1.5f, 0.22f), 0.022f, CityLooks.OldLog);
        c.Stick(V(-0.29f, 1.18f, 0.24f), V(0.29f, 1.22f, 0.24f), 0.018f, CityLooks.OldLog);
        c.Cloth(V(-0.27f, 1.2f, 0.27f), V(0.27f, 1.22f, 0.27f), 0.72f, CityLooks.OldPlait, 0.05f);
        c.Cloth(V(-0.2f, 0.95f, 0.3f), V(-0.02f, 0.95f, 0.3f), 0.18f, CityLooks.Madder, 0.01f);
        c.Cloth(V(0.05f, 0.75f, 0.3f), V(0.2f, 0.75f, 0.3f), 0.16f, CityLooks.Woad, 0.01f);
        CapGrowth.Puffball(c.g, V(0f, 1.45f, 0.24f), 0.12f, 4);
        CapOwnThings.Plinth(c, 0.14f);
    }

    internal static void LittleLanterns(CapCraft c)
    {
        c.Shelves(0f, 0.62f, 0.75f, 1.25f);
        for (int k = 0; k < 8; k++) c.Lit(c.OnWall(-0.22f + 0.145f * (k % 4), k < 4 ? 0.75f : 1.25f, 0.1f), 0.03f + 0.006f * (k * 3 % 4), 0.11f + 0.02f * (k % 3));
        c.Basket(V(0f, 0f, 0.26f), 0.18f, 0.2f, CityLooks.CapRim, 0.6f);
    }

    internal static void PinnedMoth(CapCraft c)
    {
        c.Board(c.OnWall(-0.24f, 1.1f, 0f), c.OnWall(0.24f, 1.6f, 0.03f), WornShelf);
        foreach (float s in new[] { -1f, 1f })
        {
            c.g.Leaf(4, 3, (i, j) => c.OnWall(s * 0.2f * i / 4f, 1.36f + 0.14f * i / 4f - 0.05f * j * (0.6f + i / 8f), 0.045f + 0.01f * i / 4f), Puff);
            c.g.Leaf(3, 3, (i, j) => c.OnWall(s * 0.13f * i / 3f, 1.33f - 0.05f * i / 3f - 0.05f * j, 0.042f), CityLooks.CapRim);
        }
        c.Stick(c.OnWall(0f, 1.25f, 0.05f), c.OnWall(0f, 1.42f, 0.05f), 0.016f, Dark, 7);
        CapOwnThings.Plinth(c, 0.32f);
        c.Lit(V(0f, 0.3f, 0.26f), 0.06f, 0.18f);
    }

    internal static void SpoonRow(CapCraft c)
    {
        c.Shelves(0f, 0.6f, 1.2f);
        for (int k = 0; k < 5; k++)
        {
            var p = c.OnWall(-0.2f + 0.1f * k, 1.2f, 0.12f);
            c.Bent(k % 2 == 0 ? CityLooks.OldLog : Shelf, 0.009f, 5, p + V(0f, 0.2f, -0.02f), p + V(0f, 0.05f, 0f), p + V(0f, 0.02f, 0.05f));
            c.Turned(p + V(0f, 0.015f, 0.055f), k % 2 == 0 ? CityLooks.OldLog : Shelf, 8, (0.014f, 0f), (0.024f, 0.045f), (0.018f, 0.045f), (0.001f, 0.02f));
        }
        CapOwnThings.Plinth(c, 0.4f);
        c.Jar(V(0f, 0.38f, 0.26f), 0.08f, 0.16f, Tuff, Shelf);
    }
}
