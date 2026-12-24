using System.Linq;
using UnityEngine;
using static CapCraft;

// The work half done in a cap town's home where somebody lives by the water or the bridges: nets, rope, eel traps, crab pots, charts, oars, bridge boards, eels in the smoke.
public static class CapWaterTrades
{
    internal static void Net(CapCraft c, bool low)
    {
        if (!low) c.Net(c.OnWall(-0.66f, 1.82f, 0.05f), c.OnWall(0.6f, 1.76f, 0.05f), 0.95f, 18, 13);
        CapTrades.Bench(c, 1.1f, 0.42f, 0.42f);
        c.Coil(V(-0.35f, 0.42f, 0.24f), 0.12f, 0.012f);
        c.Board(V(0.05f, 0.42f, 0.2f), V(0.27f, 0.435f, 0.24f), Shelf);
        for (int k = 0; k < 6; k++) CapGrowth.Puffball(c.g, V(0.36f + 0.09f * (k % 3), 0.07f + 0.08f * (k / 3), 0.5f + 0.05f * (k % 2)), 0.055f, k, k % 2 == 0 ? Puff : Shelf);
        c.Net(V(0.5f, 0.62f, 0.2f), V(-0.1f, 0.5f, 0.42f), 0.42f, 8, 6, CityLooks.Rope);
    }

    internal static void Rope(CapCraft c)
    {
        foreach (var (x, y, s) in new[] { (-0.42f, 1.5f, 0.2f), (0.02f, 1.62f, 0.17f), (0.4f, 1.46f, 0.22f) })
        {
            if (c.Windowed(x, 2f * s)) continue;
            var h = c.OnWall(x, y, 0.09f);
            c.Stick(c.OnWall(x, y + s * 0.9f, -0.02f), c.OnWall(x, y + s * 0.95f, 0.16f), 0.018f);
            c.In(h, Quaternion.Euler(90f, 0f, 0f), () => c.Coil(Vector3.zero, s, 0.018f, 5));
        }
        CapTrades.Bench(c, 1.24f, 0.5f, 0.55f);
        c.Board(V(-0.56f, 0.55f, 0.16f), V(-0.46f, 0.86f, 0.4f), Shelf);
        for (int k = 0; k < 3; k++) c.Bent(CityLooks.Rope, 0.011f, 5, V(-0.46f, 0.66f + 0.08f * k, 0.28f), V(-0.1f, 0.68f + 0.03f * k, 0.28f), V(0.1f, 0.68f, 0.28f));
        c.Bent(CityLooks.Rope, 0.024f, 7, V(0.08f, 0.68f, 0.28f), V(0.35f, 0.6f, 0.3f), V(0.6f, 0.52f, 0.4f), V(0.5f, 0.05f, 0.5f));
        c.Coil(V(0.36f, 0.02f, 0.5f), 0.16f, 0.024f, 4);
        CapGrowth.Boulder(c.g, V(0.09f, 0.68f, 0.28f), V(0.06f, 0.06f, 0.06f), 0f, 3, WornShelf);
    }

    internal static void EelTraps(CapCraft c)
    {
        void Trap(Vector3 at, Quaternion turn, float size, int done) => c.In(at, turn, () =>
        {
            for (int k = 0; k < 9; k++)
            {
                float a = CapCraft.Round * k / 9f;
                c.Bent(CityLooks.Plait, 0.007f, 4, V(Mathf.Cos(a) * 0.15f * size, 0f, Mathf.Sin(a) * 0.15f * size), V(Mathf.Cos(a) * 0.16f * size, 0.35f * size, Mathf.Sin(a) * 0.16f * size), V(Mathf.Cos(a) * 0.05f * size, 0.75f * size, Mathf.Sin(a) * 0.05f * size));
            }
            for (int j = 0; j < done; j++)
            {
                float y = 0.75f * size * j / 8f, s = j < 5 ? 0.158f * size : Mathf.Lerp(0.15f, 0.055f, (j - 4f) / 4f) * size;
                c.g.Tube(Enumerable.Range(0, 13).Select(k => V(Mathf.Cos(CapCraft.Round * k / 12f) * s, y, Mathf.Sin(CapCraft.Round * k / 12f) * s)).ToList(), _ => 0.009f, 4, (_, _) => CityLooks.OldPlait);
            }
        });
        Trap(V(-0.38f, 0f, 0.28f), Quaternion.identity, 1.05f, 9);
        Trap(V(-0.02f, 0.17f, 0.2f), Quaternion.Euler(0f, 20f, 82f), 1f, 9);
        Trap(V(0.02f, 0.48f, 0.2f), Quaternion.Euler(0f, 10f, 86f), 0.95f, 9);
        Trap(V(0.42f, 0f, 0.42f), Quaternion.Euler(4f, 0f, 0f), 0.95f, 4);
        c.Turned(V(0.02f, 0f, 0.52f), WornTuff, 12, (0.13f, 0f), (0.17f, 0.22f), (0.15f, 0.21f), (0.001f, 0.17f));
        foreach (float x in new[] { -0.3f, 0f, 0.28f }) c.Eel(c.OnWall(x, 1.72f, 0.07f), c.OnWall(x + 0.02f, 1.08f, 0.07f), 0.03f);
        c.Stick(c.OnWall(-0.42f, 1.73f, 0.05f), c.OnWall(0.4f, 1.73f, 0.05f), 0.016f);
        c.Stick(V(0.58f, 0f, 0.4f), c.OnWall(0.55f, 1.85f, 0.04f), 0.014f);
    }

    internal static void CrabPots(CapCraft c)
    {
        for (int k = 0; k < 3; k++)
        {
            int q = k;
            c.In(new[] { V(-0.36f, 0f, 0.3f), V(-0.32f, 0.31f, 0.28f), V(0.12f, 0f, 0.3f) }[k], 14f * k - 8f, () =>
            {
                for (int j = 0; j < 5; j++) c.Bent(Shelf, 0.011f, 5, V(-0.2f + 0.1f * j, 0f, -0.16f), V(-0.2f + 0.1f * j, 0.25f, -0.12f), V(-0.2f + 0.1f * j, 0.3f, 0f), V(-0.2f + 0.1f * j, 0.25f, 0.12f), V(-0.2f + 0.1f * j, 0f, 0.16f));
                foreach (var p in new[] { V(0f, 0f, -0.16f), V(0f, 0.25f, 0.12f), V(0f, 0f, 0.16f), V(0f, 0.3f, 0f) }) c.Stick(p - V(0.21f, 0f, 0f), p + V(0.21f, 0f, 0f), 0.011f);
                if (q < 2) c.In(V(-0.19f, 0.29f, 0.02f), 0f, () => c.Net(V(0f, 0f, 0.05f), V(0.38f, 0f, 0.05f), 0.24f, 9, 5));
            });
        }
        CapGrowth.Boulder(c.g, V(0.47f, 0.05f, 0.34f), V(0.12f, 0.06f, 0.09f), 20f, 5, CityLooks.Madder);
        CapGrowth.Boulder(c.g, V(0.42f, 0.05f, 0.54f), V(0.1f, 0.05f, 0.075f), 70f, 6, CityLooks.CapSkin);
        foreach (float s in new[] { -1f, 1f }) c.Bent(CityLooks.Madder, 0.022f, 5, V(0.47f + 0.1f * s, 0.05f, 0.36f), V(0.47f + 0.17f * s, 0.07f, 0.43f), V(0.47f + 0.1f * s, 0.06f, 0.5f));
        c.Shelves(0f, 1f, 1.3f);
        c.Clutter(0f, 0.9f, 1.3f, 5);
    }

    internal static void Charts(CapCraft c)
    {
        CapTrades.Bench(c, 1.24f, 0.64f, 0.74f);
        c.g.Leaf(10, 6, (i, j) => V(-0.38f + 0.76f * i / 10f, 0.75f + 0.05f * Mathf.Pow(Mathf.Abs(i / 5f - 1f), 6f), 0.12f + 0.46f * j / 6f), CityLooks.Linen);
        for (int k = 0; k < 4; k++) c.g.Tube(Enumerable.Range(0, 13).Select(q => V(-0.14f + 0.13f * k * 0.9f + (0.05f + 0.012f * k) * Mathf.Cos(CapCraft.Round * q / 12f) * (1f + 0.2f * CapGrowth.Wave(CapCraft.Round * q / 12f, k + c.number, 2, 4)), 0.755f, 0.22f + 0.09f * (k % 3) + 0.045f * Mathf.Sin(CapCraft.Round * q / 12f))).ToList(), _ => 0.003f, 3, (_, _) => Dye);
        for (int k = 0; k < 5; k++) c.Bent(CityLooks.Tarred, 0.0025f, 3, V(-0.34f, 0.756f, 0.16f + 0.09f * k), V(0f, 0.756f, 0.18f + 0.08f * k), V(0.34f, 0.756f, 0.15f + 0.09f * k));
        c.Bowl(V(0.48f, 0.74f, 0.26f), 0.045f, 0.045f, Tuff, Dye);
        c.Stick(V(0.5f, 0.76f, 0.26f), V(0.57f, 0.95f, 0.22f), 0.006f, Puff);
        c.MossJar(V(-0.5f, 0.74f, 0.2f), 0.06f, 0.17f);
        for (int k = 0; k < 5; k++) c.Stick(V(-0.42f + 0.07f * k, 0.09f + 0.06f * (k % 2), 0.2f), V(-0.36f + 0.07f * k, 0.1f + 0.06f * (k % 2), 0.62f), 0.032f, k % 2 == 0 ? CityLooks.Linen : CityLooks.Cloth, 8);
        c.Coil(V(0.25f, 0.01f, 0.4f), 0.13f, 0.012f, 4);
        CapGrowth.Boulder(c.g, V(0.4f, 0.06f, 0.5f), V(0.05f, 0.09f, 0.05f), 0f, 1, Tuff);
        c.Shelves(0f, 1f, 1.42f);
        c.Clutter(0f, 0.9f, 1.42f, 5);
    }

    internal static void Oars(CapCraft c)
    {
        CapTrades.Bench(c, 1.1f, 0.4f, 0.5f);
        void Paddle(Vector3 a, Vector3 b, bool cut)
        {
            c.Stick(a, b, 0.021f, cut ? Shelf : WornShelf, 7);
            var way = (b - a).normalized;
            var side = Vector3.Cross(way, Vector3.forward).normalized;
            c.g.Leaf(6, 4, (i, j) => b + way * (-0.42f + 0.44f * i / 6f) + side * ((j / 4f - 0.5f) * 0.17f * Mathf.Sin(Mathf.PI * Mathf.Clamp(0.12f + 0.82f * i / 6f, 0f, 1f))) + Vector3.forward * 0.004f, cut ? Shelf : WornShelf);
        }
        Paddle(V(-0.55f, 0.54f, 0.2f), V(0.58f, 0.54f, 0.24f), true);
        foreach (float x in new[] { -0.45f, -0.25f }) Paddle(V(x, 0.02f, 0.5f), c.OnWall(x + 0.05f, 1.85f, 0.05f), false);
        c.Coil(V(0.3f, 0.01f, 0.5f), 0.15f, 0.02f, 5);
        for (int k = 0; k < 14; k++) c.Bent(Shelf, 0.006f, 3, V(-0.3f + 0.05f * k, 0.01f, 0.46f + 0.12f * c.U()), V(-0.28f + 0.05f * k, 0.03f, 0.48f + 0.12f * c.U()), V(-0.25f + 0.05f * k, 0.012f, 0.5f + 0.1f * c.U()));
        c.Stick(V(0.1f, 0.52f, 0.33f), V(0.28f, 0.52f, 0.36f), 0.012f, Dark);
    }

    internal static void Boards(CapCraft c)
    {
        CapTrades.Bench(c, 1.3f, 0.36f, 0.5f);
        c.Board(V(-0.62f, 0.5f, 0.1f), V(0.5f, 0.55f, 0.32f), Shelf, Shelf, 0.04f);
        foreach (var p in new[] { V(-0.54f, 0.551f, 0.21f), V(-0.44f, 0.551f, 0.21f) }) c.Turned(p, CityLooks.Tarred, 8, (0.022f, 0f), (0.001f, 0.001f));
        for (int k = 0; k < 6; k++) c.Board(V(-0.58f + 0.02f * (k % 3), 0.015f + 0.055f * k, 0.44f), V(0.4f + 0.03f * (k % 2), 0.06f + 0.055f * k, 0.66f), k % 2 == 0 ? WornShelf : Shelf, null, 0.03f);
        c.Board(V(0.2f, 0.55f, 0.13f), V(0.31f, 0.63f, 0.21f), WornShelf);
        c.Stick(V(0.255f, 0.59f, 0.2f), V(0.3f, 0.6f, 0.42f), 0.016f);
        c.Coil(V(0.5f, 0.02f, 0.5f), 0.12f, 0.02f, 5);
        foreach (float x in new[] { -0.4f, 0f, 0.4f }) c.Skein(c.OnWall(x, 1.65f, 0.03f), 0.5f, CityLooks.Rope, 0.07f);
    }

    internal static void Smoking(CapCraft c)
    {
        c.lit.fire ??= c.World(V(0f, 0.62f, 0.42f));
        c.Board(V(-0.42f, 0f, 0.02f), V(0.42f, 0.42f, 0.6f), WornTuff, Tuff, 0.1f);
        for (int k = 0; k < 6; k++) CapGrowth.Boulder(c.g, V(-0.2f + 0.08f * k, 0.44f, 0.32f + 0.05f * (k % 2)), V(0.05f, 0.035f, 0.05f), 40f * k, k, k % 2 == 0 ? CityLooks.Ember : CityLooks.Soot);
        c.Light(V(0f, 0.7f, 0.6f), 0.25f, CityLooks.OchreBoard);
        foreach (float s in new[] { -1f, 1f }) c.Stick(V(s * 0.52f, 0f, 0.34f), V(s * 0.46f, 1.3f, 0.3f), 0.022f);
        foreach (float y in new[] { 1.02f, 1.26f }) c.Stick(V(-0.52f, y, 0.3f), V(0.52f, y, 0.3f), 0.014f);
        for (int k = 0; k < 7; k++) c.Eel(V(-0.4f + 0.135f * k, k % 2 == 0 ? 1.26f : 1.02f, 0.31f), V(-0.39f + 0.135f * k, (k % 2 == 0 ? 1.26f : 1.02f) - 0.4f, 0.32f), 0.024f, k % 3 == 0 ? CityLooks.Stockfish : CityLooks.Smoked);
        c.Basket(V(0.52f, 0f, 0.52f), 0.1f, 0.16f, WornShelf);
    }
}
