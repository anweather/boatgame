using UnityEngine;
using static CapCraft;

// The work half done in a cap town's home where somebody works cloth, colour or paper: the dye, the loom, the spinning, the rags, the ink.
public static class CapClothTrades
{
    internal static void Dyeing(CapCraft c)
    {
        string[] dyes = { Dye, CityLooks.Madder, CityLooks.Woad };
        for (int k = 0; k < 3; k++)
        {
            var at = V(-0.5f + 0.5f * k, 0f, 0.42f + 0.05f * (k % 2));
            c.Turned(at, k == 1 ? WornTuff : Tuff, 16, (0.17f, 0f), (0.22f, 0.12f), (0.235f, 0.42f), (0.25f, 0.5f), (0.21f, 0.5f), (0.19f, 0.4f));
            c.Turned(at, dyes[k], 14, (0.2f, 0.42f), (0.12f, 0.425f), (0.001f, 0.43f));
            c.Bent(dyes[k], 0.02f, 5, at + V(0.22f, 0.3f, 0.09f), at + V(0.22f, 0.51f, 0.05f), at + V(0.1f, 0.44f, 0f));
        }
        c.Stick(V(-0.4f, 0.4f, 0.45f), V(-0.2f, 1.05f, 0.25f), 0.016f);
        c.Stick(c.OnWall(-0.68f, 1.78f, 0.14f), c.OnWall(0.66f, 1.76f, 0.14f), 0.02f);
        for (int k = 0; k < 9; k++) c.Skein(c.OnWall(-0.58f + 0.145f * k, 1.76f, 0.13f), c.Between(0.45f, 0.72f), new[] { Dye, WornDye, CityLooks.Madder, CityLooks.Linen, CityLooks.Woad }[(k * 3 + c.number) % 5], 0.075f);
        for (int k = 0; k < 6; k++) c.Turned(V(-0.6f + 0.22f * k, 0.004f, 0.68f + 0.06f * (k % 2)), dyes[k % 3], 9, (0.04f + 0.03f * c.U(), 0f), (0.001f, 0.002f));
    }

    internal static void Loom(CapCraft c)
    {
        foreach (float s in new[] { -1f, 1f }) c.Bent(Shelf, 0.036f, 7, V(s * 0.66f, 0f, 0.5f), V(s * 0.65f, 0.9f, 0.34f), V(s * 0.63f, 1.72f, 0.16f));
        c.Stick(V(-0.72f, 1.66f, 0.18f), V(0.72f, 1.66f, 0.18f), 0.034f, WornShelf, 7);
        c.Stick(V(-0.72f, 0.3f, 0.46f), V(0.72f, 0.3f, 0.46f), 0.05f, WornShelf, 8);
        string a0 = c.Any(Dye, CityLooks.Madder, CityLooks.Woad), b0 = c.Any(CityLooks.Linen, CityLooks.Plait);
        c.g.Sheet(1, 14, (i, j) => V(-0.5f + i, 0.34f + 0.05f * j, 0.482f - 0.0095f * j), (_, j) => j % 5 == 1 || j % 5 == 2 ? b0 : j == 8 ? Dye : a0, false, false);
        c.g.Sheet(1, 14, (i, j) => V(-0.5f + i, 0.34f + 0.05f * j, 0.478f - 0.0095f * j), (_, j) => j % 5 == 1 || j % 5 == 2 ? b0 : a0, false, true);
        for (int k = 0; k < 34; k++) c.Stick(V(-0.495f + 0.03f * k, 1.02f, 0.346f), V(-0.495f + 0.03f * k, 1.66f, 0.2f), 0.0032f, CityLooks.Linen, 3);
        c.Stick(V(-0.6f, 1.12f, 0.36f), V(0.6f, 1.12f, 0.36f), 0.018f);
        CapGrowth.Boulder(c.g, V(0.2f, 1.055f, 0.37f), V(0.11f, 0.022f, 0.025f), 0f, 2, Puff);
        c.Basket(V(0.1f, 0f, 0.62f), 0.14f, 0.16f, a0, 0.7f);
        CapGrowth.Puffball(c.g, V(-0.3f, 0.05f, 0.66f), 0.06f, 3, b0);
    }

    internal static void Ink(CapCraft c)
    {
        CapTrades.Bench(c, 1.2f, 0.5f, 0.6f);
        foreach (float x in new[] { -0.55f, 0.18f }) c.Stick(V(x, 0.6f, 0.26f), V(x, 1.1f, 0.26f), 0.017f);
        c.Stick(V(-0.58f, 1.08f, 0.26f), V(0.21f, 1.08f, 0.26f), 0.015f);
        for (int k = 0; k < 4; k++)
        {
            var p = V(-0.46f + 0.18f * k, 0.9f, 0.26f);
            c.Rope(p + Vector3.up * 0.18f, p + Vector3.up * 0.09f, 0f, 0.008f, 1);
            CapGrowth.Cap(c.g, new CapForm { at = p - Vector3.up * 0.06f, reach = 0.06f, high = 0.15f, inner = 0.008f, droop = 0.05f, number = k, sides = 12, rings = 5, skin = CityLooks.Linen, crown = CityLooks.CapSkin, rim = Dark });
            c.Bent(Dark, 0.005f, 4, p + V(0.04f, -0.08f, 0f), p + V(0.04f, -0.14f, 0f));
            c.Bowl(V(-0.46f + 0.18f * k, 0.6f, 0.26f), 0.07f, 0.05f, Tuff, Dark);
        }
        for (int k = 0; k < 6; k++) c.Jar(V(0.3f + 0.1f * (k % 3), 0.6f, 0.16f + 0.13f * (k / 3)), 0.04f, 0.1f, k % 2 == 0 ? Tuff : Dark, Shelf);
        for (int k = 0; k < 6; k++) c.Turned(V(-0.4f + 0.17f * k, 0.004f, 0.56f + 0.08f * c.U()), Dark, 8, (0.02f + 0.035f * c.U(), 0f), (0.001f, 0.001f));
        foreach (float x in new[] { -0.3f, 0.1f, 0.42f }) c.Cloth(c.OnWall(x - 0.13f, 1.8f, 0.04f), c.OnWall(x + 0.13f, 1.8f, 0.04f), 0.42f, CityLooks.Linen, 0.012f);
    }

    internal static void Spinning(CapCraft c)
    {
        CapGrowth.Boulder(c.g, V(-0.28f, 0.08f, 0.34f), V(0.22f, 0.1f, 0.16f), 0f, 3, Tuff);
        c.Stick(V(-0.4f, 0.1f, 0.34f), V(-0.32f, 0.72f, 0.34f), 0.018f);
        c.In(V(-0.32f, 0.62f, 0.36f), Quaternion.Euler(90f, 0f, 0f), () =>
        {
            c.Turned(Vector3.zero, Shelf, 22, (0.27f, -0.02f), (0.285f, 0f), (0.27f, 0.02f), (0.25f, 0f), (0.27f, -0.02f));
            for (int k = 0; k < 8; k++) c.Stick(Vector3.zero, V(0.26f * Mathf.Cos(0.785f * k), 0f, 0.26f * Mathf.Sin(0.785f * k)), 0.008f);
        });
        c.Stick(V(0.12f, 0f, 0.36f), V(0.1f, 0.92f, 0.32f), 0.014f);
        CapGrowth.Puffball(c.g, V(0.1f, 0.92f, 0.32f), 0.1f, 4, CityLooks.Linen);
        c.Bent(CityLooks.Linen, 0.004f, 3, V(0.1f, 0.88f, 0.36f), V(-0.06f, 0.6f, 0.4f), V(-0.3f, 0.36f, 0.37f));
        c.Basket(V(0.42f, 0f, 0.36f), 0.18f, 0.2f, CityLooks.Linen, 0.9f);
        foreach (var (p, l) in new[] { (V(0.14f, 0.05f, 0.56f), Dye), (V(0.26f, 0.05f, 0.6f), CityLooks.Woad), (V(-0.02f, 0.045f, 0.58f), CityLooks.Madder) }) CapGrowth.Puffball(c.g, p, 0.052f, 1, l);
        foreach (float x in new[] { -0.3f, 0f, 0.32f }) c.Skein(c.OnWall(x, 1.62f, 0.03f), 0.42f, c.Any(CityLooks.Linen, Dye, CityLooks.Woad), 0.07f);
    }

    internal static void Rags(CapCraft c)
    {
        string[] rags = { CityLooks.Madder, CityLooks.Woad, CityLooks.Linen, WornDye, CityLooks.Cloth, CityLooks.OldPlait, Dye };
        for (int k = 0; k < 26; k++)
        {
            float a = 2.4f * k, d = 0.3f * Mathf.Sqrt(k / 26f);
            CapGrowth.Boulder(c.g, V(-0.25f + d * Mathf.Cos(a), 0.05f + 0.3f * (1f - k / 26f), 0.32f + 0.75f * d * Mathf.Sin(a)), V(0.12f, 0.05f, 0.1f), 70f * k, k, rags[k % 7]);
        }
        for (int k = 0; k < 3; k++) c.Basket(V(0.18f + 0.2f * k, 0f, 0.26f + 0.14f * (k % 2)), 0.11f, 0.18f, rags[k * 2], 0.8f);
        c.Rope(c.OnWall(-0.58f, 1.72f, 0.05f), c.OnWall(0.56f, 1.7f, 0.05f), 0.06f, 0.014f);
        for (int k = 0; k < 7; k++) c.Cloth(c.OnWall(-0.54f + 0.155f * k, 1.7f - 0.05f * Mathf.Sin(0.52f * k), 0.06f), c.OnWall(-0.41f + 0.155f * k, 1.7f - 0.05f * Mathf.Sin(0.52f * k), 0.06f), c.Between(0.25f, 0.55f), rags[(k * 3) % 7], 0.03f);
    }
}
