using System.Linq;
using UnityEngine;
using static CapCraft;

// Households' own things that tell of their trade (CapOwnThings): the worn tool, the first piece made, the sample wall.
public static class CapOwnTradeThings
{
    internal static void WornScrapers(CapCraft c)
    {
        c.Stick(c.OnWall(-0.26f, 1.02f, 0.03f), c.OnWall(0.26f, 1.02f, 0.03f), 0.016f);
        for (int k = 0; k < 5; k++)
        {
            float x = -0.2f + 0.1f * k, long_ = 0.34f - 0.045f * k;
            c.Stick(c.OnWall(x, 1.01f, 0.05f), c.OnWall(x, 1.01f - long_, 0.05f), 0.011f);
            c.Turned(c.OnWall(x, 0.95f - long_, 0.05f), CityLooks.Tarred, 8, (0.03f, 0f), (0.034f, 0.02f), (0.012f, 0.06f));
        }
    }

    internal static void PurpleHand(CapCraft c)
    {
        CapGrowth.Puffball(c.g, c.OnWall(0f, 0.86f, 0.004f), 0.05f, 1, CapGrowth.Dye);
        for (int k = 0; k < 5; k++)
        {
            float a = (k == 0 ? 158f : 118f - 19f * k) * Mathf.Deg2Rad, long_ = k == 0 ? 0.075f : 0.1f - 0.012f * Mathf.Abs(k - 2.4f);
            c.Stick(c.OnWall(0.035f * Mathf.Cos(a), 0.86f + 0.035f * Mathf.Sin(a), 0.004f), c.OnWall(long_ * Mathf.Cos(a), 0.86f + long_ * Mathf.Sin(a), 0.004f), 0.011f, CapGrowth.Dye);
        }
    }

    internal static void SporeJar(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.42f);
        c.Jar(CapOwnThings.OnPlinth, 0.09f, 0.2f, CapGrowth.Puff);
        CapGrowth.Puffball(c.g, CapOwnThings.OnPlinth + V(0f, 0.19f, 0f), 0.062f, 2, CityLooks.Soot);
        CapGrowth.Little(c.g, V(0.2f, 0f, 0.3f), 0.16f, 0.07f, c.number);
    }

    internal static void BirdNet(CapCraft c)
    {
        c.Stick(V(-0.2f, 0f, 0.1f), c.OnWall(0.1f, 0.94f, 0.05f), 0.014f);
        c.g.Tube(Enumerable.Range(0, 13).Select(i => c.OnWall(0.1f + 0.15f * Mathf.Cos(CapCraft.Round * i / 12f), 0.78f + 0.13f * Mathf.Sin(CapCraft.Round * i / 12f), 0.06f)).ToList(), _ => 0.009f, 5, (_, _) => Shelf);
        c.Net(c.OnWall(-0.03f, 0.79f, 0.08f), c.OnWall(0.23f, 0.79f, 0.08f), 0.34f, 7, 7, CityLooks.Net);
    }

    internal static void FirstLantern(CapCraft c)
    {
        c.Stick(c.OnWall(0f, 0.92f, -0.03f), c.OnWall(0f, 0.94f, 0.2f), 0.014f);
        c.Rope(c.OnWall(0f, 0.93f, 0.19f), c.OnWall(0f, 0.8f, 0.19f), 0f, 0.012f, 1);
        c.g.at += c.g.turn * c.OnWall(0f, 0.66f, 0.19f);
        CapGrowth.Cap(c.g, new CapForm { at = Vector3.zero, reach = 0.15f, high = 0.13f, inner = 0.03f, droop = 0.02f, number = c.number, sides = 12, rings = 4, skin = CityLooks.CapBrown, crown = CityLooks.CapBrown, rim = CityLooks.CapFoot });
    }

    internal static void LongShears(CapCraft c)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            c.Stick(c.OnWall(0.07f * s, 0.93f, 0.04f), c.OnWall(-0.02f * s, 0.68f, 0.04f), 0.013f, CityLooks.Tarred);
            c.Stick(c.OnWall(-0.02f * s, 0.68f, 0.045f), c.OnWall(-0.012f * s, 0.4f, 0.045f), 0.009f, CityLooks.Linen);
        }
        c.Stick(c.OnWall(0f, 0.95f, -0.03f), c.OnWall(0f, 0.96f, 0.09f), 0.012f);
    }

    internal static void PairOfScales(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.4f);
        c.Stick(CapOwnThings.OnPlinth, CapOwnThings.OnPlinth + V(0f, 0.44f, 0f), 0.014f);
        c.Stick(CapOwnThings.OnPlinth + V(-0.24f, 0.4f, 0f), CapOwnThings.OnPlinth + V(0.24f, 0.44f, 0f), 0.01f);
        foreach (float s in new[] { -1f, 1f })
        {
            var end = CapOwnThings.OnPlinth + V(0.24f * s, 0.42f + 0.02f * s, 0f);
            foreach (float q in new[] { -0.05f, 0.05f }) c.Rope(end, end + V(q, -0.24f, 0f), 0f, 0.006f, 1);
            c.Bowl(end - V(0f, 0.27f, 0f), 0.075f, 0.035f, CityLooks.OchreBoard, s < 0f ? Puff : null);
        }
    }

    internal static void Millstone(CapCraft c)
    {
        c.In(V(0f, 0.27f, 0.14f), Quaternion.Euler(78f, 0f, 0f), () => c.Turned(Vector3.zero, WornTuff, 22, (0.05f, 0.09f), (0.26f, 0.09f), (0.28f, 0.05f), (0.27f, 0f), (0.05f, 0f), (0.05f, 0.09f)));
        CapGrowth.Little(c.g, V(0.2f, 0f, 0.36f), 0.14f, 0.05f, 2);
        CapGrowth.Little(c.g, V(0.26f, 0f, 0.4f), 0.09f, 0.035f, 3);
    }

    internal static void Mallet(CapCraft c)
    {
        c.Stick(c.OnWall(0f, 1.42f, -0.02f), c.OnWall(0f, 1.46f, 0.12f), 0.018f);
        c.Stick(c.OnWall(0f, 1.5f, 0.07f), c.OnWall(0.03f, 0.98f, 0.07f), 0.018f, WornShelf, 7);
        c.Stick(c.OnWall(-0.15f, 1.5f, 0.09f), c.OnWall(0.15f, 1.5f, 0.09f), 0.065f, CityLooks.OldLog, 10);
        CapOwnThings.Plinth(c, 0.3f);
        c.Board(V(-0.2f, 0.27f, 0.14f), V(0.2f, 0.31f, 0.4f), Shelf, null, 0.03f);
        for (int k = 0; k < 11; k++) c.Turned(V(-0.16f + 0.032f * k, 0.311f, 0.27f), Dark, 5, (0.006f, 0f), (0.001f, 0.001f));
    }

    internal static void Samples(CapCraft c)
    {
        for (int k = 0; k < 20; k++)
        {
            float x = -0.24f + 0.12f * (k % 5), y = 1.62f - 0.17f * (k / 5);
            c.Cloth(c.OnWall(x - 0.045f, y, 0.02f), c.OnWall(x + 0.045f, y, 0.02f), 0.13f, new[] { Dye, WornDye, CityLooks.Madder, CityLooks.Woad, CityLooks.Linen, Lilac, CityLooks.CapSkin }[(k * 4 + k / 5) % 7], 0.008f);
        }
        CapOwnThings.Plinth(c, 0.3f);
        c.Bowl(V(0f, 0.29f, 0.26f), 0.14f, 0.09f, Tuff, Dye);
    }

    internal static void FirstCloth(CapCraft c)
    {
        c.Stick(c.OnWall(-0.28f, 1.75f, 0.05f), c.OnWall(0.28f, 1.75f, 0.05f), 0.016f);
        c.Cloth(c.OnWall(-0.24f, 1.75f, 0.06f), c.OnWall(0.24f, 1.75f, 0.06f), 1.05f, WornDye, 0.02f);
        c.Cloth(c.OnWall(-0.1f, 1.75f, 0.075f), c.OnWall(0.1f, 1.75f, 0.075f), 1.02f, Dye, 0.02f);
        CapOwnThings.Plinth(c, 0.2f);
        c.Lit(V(0f, 0.16f, 0.28f), 0.05f, 0.14f);
    }

    internal static void IronChest(CapCraft c)
    {
        c.Board(V(-0.29f, 0.02f, 0.06f), V(0.29f, 0.32f, 0.44f), CityLooks.OldLog, null, 0.02f);
        c.g.Tube(new[] { V(-0.29f, 0.32f, 0.25f), V(0.29f, 0.32f, 0.25f) }, _ => 0.18f, 14, (_, _) => CityLooks.OldLog);
        foreach (float x in new[] { -0.2f, 0f, 0.2f }) c.g.Tube(new[] { V(x - 0.022f, 0.322f, 0.25f), V(x + 0.022f, 0.322f, 0.25f) }, _ => 0.187f, 14, (_, _) => Dark);
        c.Board(V(-0.035f, 0.2f, 0.43f), V(0.035f, 0.33f, 0.46f), CityLooks.OchreBoard);
    }

    internal static void Days(CapCraft c)
    {
        c.Stick(c.OnWall(-0.28f, 1.8f, 0.05f), c.OnWall(0.28f, 1.8f, 0.05f), 0.014f);
        for (int k = 0; k < 42; k++)
        {
            var p = c.OnWall(-0.24f + 0.08f * (k % 7), 1.68f - 0.13f * (k / 7), 0.04f);
            c.In(p, Quaternion.Euler(90f, 0f, 0f), () => c.Turned(Vector3.zero, k < 26 ? k % 7 == 6 ? Dye : CityLooks.CapSkin : Puff, 9, (0.028f, -0.008f), (0.03f, 0.004f), (0.001f, 0.008f)));
        }
        for (int k = 0; k < 7; k++) c.Rope(c.OnWall(-0.24f + 0.08f * k, 1.8f, 0.035f), c.OnWall(-0.24f + 0.08f * k, 0.98f, 0.035f), 0f, 0.007f, 1);
        CapOwnThings.Plinth(c, 0.3f);
        c.Bowl(V(0f, 0.29f, 0.26f), 0.12f, 0.08f, Flesh, CityLooks.CapSkin);
    }

    internal static void ChildsLoom(CapCraft c)
    {
        foreach (float s in new[] { -0.2f, 0.2f }) c.Stick(V(s, 0f, 0.36f), V(s, 0.75f, 0.18f), 0.017f);
        foreach (float t in new[] { 0.2f, 0.95f }) c.Stick(V(-0.23f, 0.75f * t, 0.36f - 0.18f * t), V(0.23f, 0.75f * t, 0.36f - 0.18f * t), 0.015f);
        for (int k = 0; k < 11; k++) c.Stick(V(-0.15f + 0.03f * k, 0.15f, 0.325f), V(-0.15f + 0.03f * k, 0.71f, 0.19f), 0.003f, CityLooks.Linen, 3);
        c.g.Leaf(4, 4, (i, j) => V(-0.15f + 0.075f * i, 0.16f + 0.06f * j + 0.02f * (i % 2), 0.327f - 0.0145f * j), CityLooks.Madder);
    }

    internal static void FleshGlobe(CapCraft c)
    {
        foreach (float a in new[] { 0.5f, 2.6f, 4.7f }) c.Stick(V(0.18f * Mathf.Cos(a), 0f, 0.26f + 0.18f * Mathf.Sin(a)), V(0.05f * Mathf.Cos(a), 0.4f, 0.26f + 0.05f * Mathf.Sin(a)), 0.018f);
        CapGrowth.Puffball(c.g, V(0f, 0.58f, 0.26f), 0.21f, 1, Flesh);
        c.g.Tube(Enumerable.Range(0, 17).Select(k => V(0.245f * Mathf.Cos(CapCraft.Round * k / 16f), 0.6f + 0.06f * Mathf.Cos(CapCraft.Round * k / 16f), 0.26f + 0.245f * Mathf.Sin(CapCraft.Round * k / 16f))).ToList(), _ => 0.011f, 5, (_, _) => CityLooks.OchreBoard);
        for (int k = 0; k < 9; k++)
        {
            float a = 2.4f * k, u = -0.1f + 0.1f * k;
            CapGrowth.Boulder(c.g, V(0.205f * Mathf.Cos(a) * Mathf.Cos(u), 0.59f + 0.18f * Mathf.Sin(u), 0.26f + 0.205f * Mathf.Sin(a) * Mathf.Cos(u)), V(0.035f, 0.03f, 0.03f), 40f * k, k, k % 3 == 0 ? CityLooks.CapSkin : Dye);
        }
    }

    internal static void CentipedeLeg(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.3f);
        c.g.Tube(new[] { V(-0.22f, 0.3f, 0.2f), V(-0.1f, 0.8f, 0.18f), V(0.12f, 1f, 0.2f), V(0.24f, 0.62f, 0.3f), V(0.27f, 0.3f, 0.36f) }, t => 0.04f * (1.25f - t), 8, (_, j) => j % 2 == 0 ? CityLooks.CapCrown : Dark);
    }

    internal static void QueenLoaf(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.4f);
        c.g.Tube(new[] { CapOwnThings.OnPlinth - V(0f, 0.03f, 0f), CapOwnThings.OnPlinth + V(0f, 0.2f, 0f) }, t => 0.07f - 0.015f * t, 10, (_, _) => Puff);
        CapGrowth.Cap(c.g, new CapForm { at = CapOwnThings.OnPlinth + V(0f, 0.16f, 0f), reach = 0.23f, high = 0.17f, droop = 0.04f, inner = 0.03f, number = 5, sides = 20, rings = 7, skin = CityLooks.OchreBoard, crown = CityLooks.CapBrown, rim = Puff });
    }

    internal static void InkBlots(CapCraft c)
    {
        for (int k = 0; k < 3; k++)
        {
            int q = k;
            c.In(V(-0.19f + 0.19f * k, 0f, 0.26f), k % 2 == 0 ? 28f : -28f, () =>
            {
                c.Board(V(-0.105f, 0.04f, -0.012f), V(0.105f, 1.3f, 0.012f), WornShelf);
                c.Board(V(-0.085f, 0.08f, -0.016f), V(0.085f, 1.26f, 0.016f), CityLooks.Linen);
                for (int j = 0; j < 5; j++) c.In(V(0.09f * (c.U() - 0.5f), 0.25f + 0.2f * j, 0.017f), Quaternion.Euler(90f, 0f, 0f), () => c.Turned(Vector3.zero, Dark, 9, (0.02f + 0.045f * c.U(), 0f), (0.001f, 0.001f)));
            });
        }
    }

    internal static void SmokedGlass(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.34f);
        c.In(V(0f, 0.6f, 0.25f), Quaternion.Euler(82f, 0f, 0f), () =>
        {
            c.Turned(Vector3.zero, CityLooks.OldLog, 18, (0.2f, -0.02f), (0.22f, 0f), (0.2f, 0.02f), (0.17f, 0f));
            c.Turned(Vector3.zero, CityLooks.Slate, 18, (0.18f, 0.004f), (0.001f, 0.008f));
        });
    }

    internal static void SmallHands(CapCraft c)
    {
        c.Cloth(c.OnWall(-0.26f, 1.65f, 0.03f), c.OnWall(0.26f, 1.65f, 0.03f), 0.75f, CityLooks.Linen, 0.006f);
        for (int k = 0; k < 3; k++)
        {
            float s = 0.7f + 0.2f * k;
            var p = c.OnWall(-0.16f + 0.16f * k, 1.22f + 0.07f * (k % 2), 0.055f);
            CapGrowth.Boulder(c.g, p, V(0.035f, 0.04f, 0.006f) * s, 0f, k, Dye);
            for (int f = 0; f < 5; f++) c.Stick(p, p + V(0.075f * Mathf.Cos(0.35f + 0.55f * f), 0.085f * Mathf.Sin(0.35f + 0.55f * f), 0f) * s, 0.008f * s, Dye);
        }
        CapOwnThings.Plinth(c, 0.28f);
        c.Bowl(V(0f, 0.27f, 0.26f), 0.13f, 0.09f, Tuff, Dye);
    }

    internal static void CapPrints(CapCraft c)
    {
        for (int k = 0; k < 9; k++)
        {
            int q = k;
            var p = c.OnWall(-0.19f + 0.19f * (k % 3), 1.65f - 0.27f * (k / 3), 0.02f);
            c.Board(p + V(-0.085f, -0.12f, -0.012f), p + V(0.085f, 0.12f, 0.004f), k % 2 == 0 ? CityLooks.Linen : Puff);
            c.In(p + V(0f, 0f, 0.012f), Quaternion.Euler(90f, 0f, 0f), () => c.Turned(Vector3.zero, new[] { Dark, CityLooks.CapSkin, Dye, CityLooks.CapBrown }[q % 4], 14, (0.04f + 0.004f * q, 0f), (0.001f, 0.003f)));
        }
        CapOwnThings.Plinth(c, 0.3f);
        c.Jar(V(0f, 0.28f, 0.26f), 0.09f, 0.16f, Tuff, Shelf);
    }

    internal static void GiantTrap(CapCraft c)
    {
        for (int k = 0; k < 14; k++)
        {
            float a = CapCraft.Round * k / 14f;
            c.Bent(CityLooks.OldPlait, 0.011f, 4, V(0.2f * Mathf.Cos(a), 0.02f, 0.26f + 0.18f * Mathf.Sin(a)), V(0.26f * Mathf.Cos(a), 0.5f, 0.26f + 0.2f * Mathf.Sin(a)), V(0.12f * Mathf.Cos(a), 1.1f, 0.26f + 0.1f * Mathf.Sin(a)));
        }
        foreach (var (y, s) in new[] { (0.06f, 0.2f), (0.3f, 0.25f), (0.55f, 0.255f), (0.8f, 0.21f), (1.05f, 0.13f) }) c.Turned(V(0f, y, 0.26f), CityLooks.Plait, 16, (s, 0f), (s + 0.012f, 0.012f), (s, 0.024f));
    }
}
