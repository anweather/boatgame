using System.Linq;
using UnityEngine;
using static CapCraft;

// The work half done in a cap town's home where somebody makes or keeps food: the quern, the oven, the sieves, the scales, the dug root, the snails.
public static class CapFoodTrades
{
    internal static void Quern(CapCraft c)
    {
        CapGrowth.Boulder(c.g, V(-0.35f, 0.16f, 0.4f), V(0.27f, 0.3f, 0.27f), 0f, c.number, WornTuff);
        c.Turned(V(-0.35f, 0.4f, 0.4f), Tuff, 18, (0.3f, 0f), (0.31f, 0.1f), (0.28f, 0.11f), (0.001f, 0.11f));
        c.Turned(V(-0.35f, 0.51f, 0.4f), WornTuff, 18, (0.24f, 0f), (0.25f, 0.1f), (0.2f, 0.13f), (0.05f, 0.12f), (0.04f, 0.07f), (0.001f, 0.06f));
        c.Stick(V(-0.18f, 0.6f, 0.46f), V(-0.17f, 0.82f, 0.47f), 0.02f);
        c.Turned(V(-0.35f, 0.5f, 0.4f), Puff, 18, (0.3f, 0.005f), (0.27f, 0.03f), (0.24f, 0.02f));
        foreach (var p in new[] { V(0.12f, 0f, 0.2f), V(0.62f, 0f, 0.2f), V(0.12f, 0f, 0.62f), V(0.62f, 0f, 0.62f) }) c.Stick(p, p + V(0f, 0.72f, 0f), 0.02f);
        c.Board(V(0.09f, 0.68f, 0.17f), V(0.65f, 0.74f, 0.65f), Shelf, Dye);
        c.Turned(V(0.37f, 0.74f, 0.41f), WornPuff, 12, (0.19f, 0f), (0.1f, 0.06f), (0.001f, 0.085f));
        c.Turned(V(0.37f, 0f, 0.41f), Tuff, 14, (0.14f, 0f), (0.21f, 0.2f), (0.19f, 0.2f), (0.12f, 0.1f), (0.001f, 0.08f));
        c.Turned(V(0.37f, 0.09f, 0.41f), Puff, 12, (0.16f, 0.04f), (0.07f, 0.1f), (0.001f, 0.13f));
        c.Sack(V(0f, 0f, 0.16f), 0.34f, Puff, true);
        c.Shelves(0f, 1f, 1.4f);
        c.Clutter(0f, 0.9f, 1.4f, 5);
    }

    internal static void Oven(CapCraft c)
    {
        c.Board(V(-0.72f, 0f, 0.02f), V(0.3f, 0.5f, 0.9f), WornTuff, Tuff, 0.12f);
        CapGrowth.Boulder(c.g, V(-0.21f, 0.5f, 0.44f), V(0.45f, 0.62f, 0.4f), 0f, c.number, Tuff);
        c.In(V(-0.21f, 0.52f, 0.79f), 0f, () =>
        {
            c.g.Sheet(12, 1, (i, j) => j == 0 ? V(Mathf.Cos(Mathf.PI * i / 12f) * 0.2f, Mathf.Sin(Mathf.PI * i / 12f) * 0.27f, 0.035f) : V(Mathf.Cos(Mathf.PI * i / 12f) * 0.13f, Mathf.Sin(Mathf.PI * i / 12f) * 0.19f, 0.03f), (_, _) => WornTuff);
            c.g.Sheet(12, 1, (i, j) => V(Mathf.Cos(Mathf.PI * i / 12f) * 0.135f * (1 - j), Mathf.Sin(Mathf.PI * i / 12f) * 0.195f * (1 - j), 0.028f), (_, _) => CityLooks.Soot);
            for (int k = 0; k < 5; k++) CapGrowth.Boulder(c.g, V(-0.08f + 0.04f * k, 0.03f, 0.035f), V(0.028f, 0.03f, 0.012f), 0f, k, k % 2 == 0 ? CityLooks.Ember : CityLooks.RedBoard);
        });
        c.Light(V(-0.21f, 0.68f, 1f), 0.3f, CityLooks.OchreBoard);
        for (int k = 0; k < 6; k++) c.Loaf(V(-0.55f + 0.13f * (k % 5), k == 5 ? 0.56f : 0.5f, 0.86f - 0.03f * (k % 2)), 0.05f);
        CapTrades.TrestleEnd(c, 0.52f, 0.36f);
        for (int k = 0; k < 7; k++) c.Loaf(V(0.42f + 0.11f * (k % 3), 0.62f + 0.07f * (k / 3), 0.25f + 0.13f * (k % 2)), 0.075f);
        c.Stick(V(0.68f, 0f, 0.55f), c.OnWall(0.6f, 1.75f, 0.05f), 0.016f);
        if (c.Shelves(-0.1f, 1.1f, 1.5f))
            for (int k = 0; k < 6; k++) c.Loaf(c.OnWall(-0.55f + 0.18f * k, 1.5f, 0.11f), 0.075f);
    }

    internal static void Sieves(CapCraft c)
    {
        CapTrades.Bench(c, 1.2f, 0.5f, 0.55f);
        void Sieve(Vector3 at, Quaternion turn, float s, bool strung) => c.In(at, turn, () =>
        {
            c.Turned(Vector3.zero, Shelf, 18, (s, 0f), (s, 0.09f), (s * 0.94f, 0.09f), (s * 0.94f, 0f));
            if (strung) c.Turned(V(0f, 0.02f, 0f), CityLooks.Linen, 16, (s * 0.95f, 0f), (0.001f, 0.004f));
            else for (int k = 0; k < 7; k++) c.Stick(V(-s * 0.9f * Mathf.Sqrt(1f - Mathf.Pow((k - 3f) / 3.6f, 2f)), 0.05f, s * (k - 3f) / 3.6f), V(s * 0.9f * Mathf.Sqrt(1f - Mathf.Pow((k - 3f) / 3.6f, 2f)), 0.05f, s * (k - 3f) / 3.6f), 0.004f, CityLooks.Linen, 3);
        });
        Sieve(V(-0.3f, 0.55f, 0.28f), Quaternion.identity, 0.2f, false);
        for (int k = 0; k < 4; k++) Sieve(V(0.28f, 0.55f + 0.085f * k, 0.27f), Quaternion.Euler(0f, 20f * k, 2f * k), 0.17f - 0.008f * k, true);
        foreach (var (x, y, s) in new[] { (-0.42f, 1.42f, 0.2f), (0.02f, 1.52f, 0.17f), (0.4f, 1.4f, 0.21f) }) Sieve(c.OnWall(x, y, 0.02f), Quaternion.Euler(90f, 0f, 0f), s, true);
        for (int k = 0; k < 4; k++) c.g.Tube(Enumerable.Range(0, 9).Select(q => V(-0.1f + 0.19f * Mathf.Cos(CapCraft.Round * q / 8f), 0.02f + 0.03f * k, 0.5f + 0.1f * Mathf.Sin(CapCraft.Round * q / 8f))).ToList(), _ => 0.014f, 4, (_, _) => Shelf);
    }

    internal static void Snails(CapCraft c)
    {
        void Shell(Vector3 at, float s, float turn, string look) => c.In(at, Quaternion.Euler(0f, turn, 14f), () => c.g.Tube(Enumerable.Range(0, 27).Select(k =>
        {
            float t = k / 26f, a = 2.6f * CapCraft.Round * t, d = s * Mathf.Pow(1f - 0.93f * t, 1.3f);
            return V(Mathf.Cos(a) * d * 0.62f, s * 0.62f + Mathf.Sin(a) * d * 0.62f, s * 0.3f * t);
        }).ToList(), t => s * 0.4f * Mathf.Pow(1f - 0.93f * t, 1.1f), 9, (_, j) => j % 4 == 0 ? CityLooks.CapSkin : look));
        Shell(V(-0.32f, 0f, 0.34f), 0.3f, 15f, Puff);
        Shell(V(0.14f, 0f, 0.26f), 0.2f, -30f, Lilac);
        Shell(V(0f, 0f, 0.54f), 0.12f, 60f, Puff);
        for (int k = 0; k < 5; k++) c.Jar(V(0.36f + 0.13f * (k % 2), 0.2f * (k / 2) * (k < 4 ? 1f : 1f), 0.24f + 0.12f * (k % 2)), 0.065f, 0.18f, k % 2 == 0 ? CityLooks.MilkPool : Tuff, Shelf);
        c.Bent(Shelf, 0.017f, 6, V(0.6f, 0f, 0.5f), c.OnWall(0.58f, 1.55f, 0.06f), c.OnWall(0.5f, 1.82f, 0.1f), c.OnWall(0.38f, 1.74f, 0.14f));
        if (c.Shelves(-0.1f, 0.9f, 1.25f))
            foreach (float x in new[] { -0.42f, -0.18f, 0.06f, 0.24f }) Shell(c.OnWall(x, 1.25f, 0.11f), 0.085f, 70f * x, c.Any(Puff, Lilac, CapCraft.WornFlesh));
    }

    internal static void Scales(CapCraft c)
    {
        c.Sack(V(-0.48f, 0f, 0.28f), 0.5f, CityLooks.Cloth);
        c.Sack(V(-0.18f, 0f, 0.22f), 0.46f, Puff);
        c.Sack(V(-0.32f, 0.42f, 0.26f), 0.4f, CityLooks.OldPlait);
        for (int k = 0; k < 3; k++) c.Board(V(0.12f + 0.03f * k, 0.33f * k, 0.08f), V(0.6f - 0.03f * k, 0.31f + 0.33f * k, 0.48f), k % 2 == 0 ? WornShelf : Shelf, null, 0.03f);
        for (int k = 0; k < 3; k++) c.Board(V(0.1f + 0.03f * k, 0.12f + 0.33f * k, 0.07f), V(0.62f - 0.03f * k, 0.17f + 0.33f * k, 0.49f), CityLooks.CapSkin);
        c.Stick(c.OnWall(-0.3f, 1.86f, 0f), c.OnWall(-0.3f, 1.8f, 0.36f), 0.018f);
        var arm = c.OnWall(-0.3f, 1.72f, 0.32f);
        c.Rope(arm + V(0f, 0.09f, 0f), arm, 0f, 0.012f, 1);
        c.Stick(arm + V(-0.25f, -0.04f, 0f), arm + V(0.25f, 0.04f, 0f), 0.011f);
        foreach (float s in new[] { -1f, 1f })
        {
            var end = arm + V(0.25f * s, 0.04f * s, 0f);
            c.Rope(end, end - V(0.06f, 0.3f, 0f), 0f, 0.008f, 1);
            c.Rope(end, end - V(-0.06f, 0.3f, 0f), 0f, 0.008f, 1);
            c.Bowl(end - V(0f, 0.33f, 0f), 0.09f, 0.04f, Flesh, s < 0f ? Puff : null);
        }
        c.MossJar(V(0.36f, 0.98f, 0.26f), 0.06f, 0.17f);
    }

    internal static void Digging(CapCraft c)
    {
        foreach (var (x, look) in new[] { (-0.5f, WornShelf), (-0.34f, Shelf) })
        {
            var top = c.OnWall(x + 0.03f, 1.55f, 0.04f);
            c.Stick(V(x, 0.28f, 0.34f), top, 0.018f, look, 6);
            c.g.Leaf(4, 4, (i, j) => V(x + (i / 4f - 0.5f) * 0.18f * (1f - 0.4f * Mathf.Pow(1f - j / 4f, 3f)), 0.02f + 0.29f * j / 4f, 0.4f - 0.05f * j / 4f + 0.02f * Mathf.Abs(i - 2f)), CityLooks.Dulled);
        }
        CapGrowth.Boulder(c.g, V(0.15f, 0.12f, 0.36f), V(0.2f, 0.18f, 0.18f), 0f, 4, Tuff);
        c.Bent(CityLooks.OldLog, 0.075f, 8, V(-0.2f, 0.36f, 0.4f), V(0.05f, 0.38f, 0.36f), V(0.3f, 0.34f, 0.36f), V(0.52f, 0.4f, 0.3f));
        c.Bent(Flesh, 0.05f, 8, V(0.42f, 0.375f, 0.32f), V(0.55f, 0.42f, 0.28f), V(0.6f, 0.5f, 0.24f));
        for (int k = 0; k < 6; k++) c.Bent(CityLooks.OldLog, 0.018f, 5, V(-0.1f + 0.1f * k, 0.36f, 0.4f), V(-0.12f + 0.12f * k, 0.22f, 0.5f), V(-0.16f + 0.14f * k, 0.05f, 0.56f));
        c.Basket(V(0.46f, 0f, 0.52f), 0.12f, 0.2f, CityLooks.OldLog, 0.7f);
        for (int k = 0; k < 4; k++) c.Bundle(c.OnWall(0f + 0.17f * k, 1.7f, 0.08f), 0.36f, CityLooks.OldLog, 5);
    }
}
