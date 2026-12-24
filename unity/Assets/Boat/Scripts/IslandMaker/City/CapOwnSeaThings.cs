using System.Linq;
using UnityEngine;
using static CapCraft;

// Households' own things that came off the water or the ropes (CapOwnThings): bells, boats, knots, eels, shells, the tide's marks.
public static class CapOwnSeaThings
{
    internal static void ShipsBell(CapCraft c)
    {
        c.Bent(Shelf, 0.026f, 6, V(-0.2f, 0f, 0.22f), V(-0.2f, 0.72f, 0.22f), V(0f, 0.9f, 0.22f), V(0.2f, 0.72f, 0.22f), V(0.2f, 0f, 0.22f));
        c.g.Handled(HandWords.Bell, () =>
        {
            c.Turned(V(0f, 0.42f, 0.22f), CityLooks.OchreBoard, 16, (0.13f, 0.03f), (0.15f, 0f), (0.11f, 0.12f), (0.085f, 0.28f), (0.04f, 0.33f), (0.001f, 0.34f));
        });
        c.Rope(V(0f, 0.88f, 0.22f), V(0f, 0.75f, 0.22f), 0f, 0.02f, 1);
        c.Rope(V(0f, 0.44f, 0.22f), V(0.02f, 0.26f, 0.24f), 0f, 0.02f, 1);
    }

    internal static void LadderToNowhere(CapCraft c)
    {
        c.Stick(c.OnWall(0f, 1.68f, -0.04f), c.OnWall(0f, 1.76f, 0.17f), 0.024f);
        CapGrowth.Puffball(c.g, c.OnWall(0f, 1.77f, 0.18f), 0.036f, 3, CityLooks.CapSkin);
        foreach (var (proud, round, drop) in new[] { (0.05f, 0.21f, 0.02f), (0.09f, 0.24f, 0f), (0.13f, 0.2f, 0.03f), (0.16f, 0.23f, 0.01f) })
            c.g.Tube(Enumerable.Range(0, 17).Select(i => c.OnWall(0.8f * round * Mathf.Sin(CapCraft.Round * i / 16f), 1.7f - drop - 1.25f * round * (1f - Mathf.Cos(CapCraft.Round * i / 16f)), proud + 0.012f * Mathf.Sin(2.3f * i))).ToList(), _ => 0.016f, 5, (_, _) => CityLooks.Rope);
        for (int k = 0; k < 7; k++)
        {
            float a = CapCraft.Round * (0.24f + 0.09f * k), x = 0.18f * Mathf.Sin(a), y = 1.69f - 0.29f * (1f - Mathf.Cos(a));
            c.Stick(c.OnWall(x, y, 0.03f), c.OnWall(x + 0.015f * (k % 2), y, 0.2f), 0.014f);
        }
    }

    internal static void HandBoat(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.42f);
        c.g.Sheet(10, 3, (i, j) => CapOwnThings.OnPlinth + V(Mathf.Cos(CapCraft.Round * i / 10f) * (0.05f + 0.04f * j), 0.02f + 0.02f * j, Mathf.Sin(CapCraft.Round * i / 10f) * (0.012f + 0.01f * j)), (_, _) => CityLooks.CapSkin, true);
        c.Stick(CapOwnThings.OnPlinth + V(0f, 0.03f, 0f), CapOwnThings.OnPlinth + V(0f, 0.16f, 0f), 0.004f);
        c.g.Leaf(2, 2, (i, j) => CapOwnThings.OnPlinth + V(0.045f * i * (1f - 0.5f * j), 0.06f + 0.045f * j, 0.004f), CityLooks.Linen);
    }

    internal static void Knot(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.42f);
        c.g.Tube(Enumerable.Range(0, 46).Select(i => { float a = CapCraft.Round * i / 45f; return CapOwnThings.OnPlinth + V(0.1f * Mathf.Sin(3f * a) + 0.05f * Mathf.Sin(2f * a), 0.13f + 0.09f * Mathf.Cos(2f * a) + 0.03f * Mathf.Sin(7f * a), 0.08f * Mathf.Cos(3f * a)); }).ToList(), _ => 0.021f, 6, (_, _) => CityLooks.Rope);
    }

    internal static void HoledStone(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.42f);
        c.g.Tube(Enumerable.Range(0, 15).Select(i => CapOwnThings.OnPlinth + V(0.095f * Mathf.Cos(CapCraft.Round * i / 14f), 0.13f + 0.1f * Mathf.Sin(CapCraft.Round * i / 14f), 0f)).ToList(), s => 0.05f + 0.012f * Mathf.Sin(9f * s), 9, (_, _) => Tuff);
    }

    internal static void OneEelTrap(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.42f);
        foreach (float x in new[] { -0.1f, -0.03f, 0.04f, 0.11f }) c.g.Tube(Enumerable.Range(0, 11).Select(i => CapOwnThings.OnPlinth + V(x, 0.07f + 0.055f * Mathf.Sin(CapCraft.Round * i / 10f), 0.055f * Mathf.Cos(CapCraft.Round * i / 10f))).ToList(), _ => 0.005f, 4, (_, _) => Shelf);
        for (int k = 0; k < 7; k++) c.Stick(CapOwnThings.OnPlinth + V(-0.12f, 0.07f + 0.055f * Mathf.Sin(0.9f * k), 0.055f * Mathf.Cos(0.9f * k)), CapOwnThings.OnPlinth + V(0.14f, 0.07f + 0.03f * Mathf.Sin(0.9f * k), 0.03f * Mathf.Cos(0.9f * k)), 0.004f);
    }

    internal static void TideStick(CapCraft c)
    {
        c.Stick(V(-0.05f, 0f, 0.14f), c.OnWall(0.05f, 0.93f, 0.04f), 0.02f);
        for (int k = 0; k < 9; k++) c.Stick(Vector3.Lerp(V(-0.05f, 0f, 0.14f), c.OnWall(0.05f, 0.93f, 0.04f), 0.18f + 0.085f * k) + V(-0.026f, 0f, 0.012f), Vector3.Lerp(V(-0.05f, 0f, 0.14f), c.OnWall(0.05f, 0.93f, 0.04f), 0.18f + 0.085f * k) + V(0.026f, 0f, 0.012f), 0.006f, k % 3 == 0 ? CapGrowth.Dye : CityLooks.Soot);
    }

    internal static void RolledLadder(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.4f);
        for (int k = 0; k < 9; k++)
        {
            float a = 1.05f * k, reach = 0.05f + 0.012f * k;
            c.Stick(V(-0.19f, 0.54f + reach * Mathf.Sin(a), 0.26f + reach * Mathf.Cos(a)), V(0.19f, 0.54f + reach * Mathf.Sin(a), 0.26f + reach * Mathf.Cos(a)), 0.015f);
        }
        foreach (float s in new[] { -0.14f, 0.14f }) c.In(V(s, 0.54f, 0.26f), Quaternion.Euler(0f, 0f, 90f), () => c.Coil(Vector3.zero, 0.15f, 0.016f, 2));
    }

    internal static void StuffedEel(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.4f);
        c.Board(V(-0.29f, 0.36f, 0.17f), V(0.29f, 0.4f, 0.35f), WornShelf);
        c.Eel(V(-0.28f, 0.47f, 0.25f), V(0.29f, 0.5f, 0.26f), 0.055f, CityLooks.Tarred);
        CapGrowth.Puffball(c.g, V(0.26f, 0.53f, 0.29f), 0.012f, 1, Lantern);
    }

    internal static void GlassFloats(CapCraft c)
    {
        c.Net(c.OnWall(-0.26f, 1.55f, 0.06f), c.OnWall(0.26f, 1.55f, 0.06f), 0.6f, 8, 8, CityLooks.Rope);
        foreach (var (x, y, s, l) in new[] { (-0.1f, 1.02f, 0.11f, CityLooks.MilkPool), (0.09f, 0.98f, 0.09f, CityLooks.Woad), (0.0f, 1.16f, 0.08f, Moss) }) c.g.Handled(HandWords.Float, () => CapGrowth.Puffball(c.g, c.OnWall(x, y, 0.13f), s, 1, l));
        c.Light(c.OnWall(0f, 1.1f, 0.3f), 0.1f, Moss);
    }

    internal static void CarvedBoat(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.42f);
        c.g.Sheet(12, 4, (i, j) =>
        {
            float a = CapCraft.Round * i / 12f, v = j / 4f, w = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * 0.5f * Mathf.Clamp01(0.3f + v))), 0.6f);
            return CapOwnThings.OnPlinth + V(Mathf.Cos(a) * 0.25f * w, 0.1f * v + 0.05f * v * Mathf.Pow(Mathf.Cos(a), 4f), Mathf.Sin(a) * 0.075f * w * (1f - 0.5f * Mathf.Pow(Mathf.Cos(a), 4f)));
        }, (_, _) => Shelf, true);
        c.Stick(CapOwnThings.OnPlinth + V(0.02f, 0.03f, 0f), CapOwnThings.OnPlinth + V(0.02f, 0.46f, 0f), 0.009f);
        c.g.Leaf(5, 5, (i, j) => CapOwnThings.OnPlinth + V(0.03f + 0.2f * i / 5f * (1f - 0.8f * j / 5f), 0.14f + 0.28f * j / 5f, 0.04f * Mathf.Sin(Mathf.PI * i / 5f)), CityLooks.Linen);
    }

    internal static void GreatClaw(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.36f);
        c.g.Tube(new[] { V(-0.2f, 0.36f, 0.26f), V(-0.02f, 0.46f, 0.27f), V(0.14f, 0.66f, 0.26f), V(0.1f, 0.88f, 0.25f) }, t => 0.035f + 0.1f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.15f + 0.8f * t)), 10, (_, _) => CityLooks.Madder);
        c.g.Tube(new[] { V(0.12f, 0.6f, 0.27f), V(0.26f, 0.7f, 0.27f), V(0.24f, 0.88f, 0.26f) }, t => 0.05f * (1.1f - t), 8, (_, _) => CityLooks.CapRim);
    }

    internal static void EelTank(CapCraft c)
    {
        c.Board(V(-0.29f, 0f, 0.05f), V(0.29f, 0.36f, 0.47f), Tuff, null, 0.06f);
        foreach (var (lo, hi) in new[] { (V(-0.29f, 0.36f, 0.05f), V(0.29f, 0.42f, 0.1f)), (V(-0.29f, 0.36f, 0.42f), V(0.29f, 0.42f, 0.47f)), (V(-0.29f, 0.36f, 0.05f), V(-0.24f, 0.42f, 0.47f)), (V(0.24f, 0.36f, 0.05f), V(0.29f, 0.42f, 0.47f)) }) c.Board(lo, hi, WornTuff);
        c.Board(V(-0.25f, 0.37f, 0.09f), V(0.25f, 0.385f, 0.43f), CityLooks.MilkPool);
        c.Eel(V(-0.2f, 0.385f, 0.2f), V(0.21f, 0.392f, 0.33f), 0.04f, Dark);
    }

    internal static void ForeignCoins(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.3f);
        c.Jar(V(0f, 0.28f, 0.26f), 0.11f, 0.28f, CityLooks.MilkPool);
        for (int k = 0; k < 16; k++) c.Turned(V(0.18f * Mathf.Sqrt(k / 16f) * Mathf.Cos(2.4f * k), 0.29f + 0.004f * (k % 4), 0.3f + 0.12f * Mathf.Sqrt(k / 16f) * Mathf.Sin(2.4f * k)), k % 3 == 0 ? CityLooks.Dulled : CityLooks.OchreBoard, 8, (0.018f, 0f), (0.018f, 0.004f), (0.001f, 0.0045f));
    }

    internal static void UnknownFlag(CapCraft c)
    {
        c.Stick(c.OnWall(-0.29f, 1.85f, 0.06f), c.OnWall(0.29f, 1.85f, 0.06f), 0.014f);
        c.Cloth(c.OnWall(-0.27f, 1.85f, 0.07f), c.OnWall(0f, 1.85f, 0.07f), 0.62f, CityLooks.Woad, 0.02f);
        c.Cloth(c.OnWall(0f, 1.85f, 0.07f), c.OnWall(0.27f, 1.85f, 0.07f), 0.58f, CityLooks.OchreBoard, 0.02f);
        c.In(c.OnWall(0f, 1.56f, 0.12f), Quaternion.Euler(90f, 0f, 0f), () => c.Turned(Vector3.zero, CityLooks.Madder, 12, (0.1f, 0f), (0.001f, 0.004f)));
        c.Sack(V(0f, 0f, 0.26f), 0.32f, CityLooks.OldPlait);
    }

    internal static void ShellString(CapCraft c)
    {
        c.g.Handled(HandWords.ShellString, () =>
        {
            foreach (float x in new[] { -0.2f, 0f, 0.2f })
            {
                c.Rope(c.OnWall(x, 1.85f, 0.06f), c.OnWall(x, 0.9f, 0.06f), 0f, 0.008f, 1);
                for (int k = 0; k < 7; k++) CapGrowth.Boulder(c.g, c.OnWall(x + 0.01f * (k % 2), 1.72f - 0.125f * k, 0.07f), V(0.04f, 0.028f, 0.02f), 50f * k, k, c.Any(Lilac, Puff, CityLooks.CapRim));
            }
        });
        c.Basket(V(0f, 0f, 0.26f), 0.16f, 0.14f, Lilac, 0.6f);
    }

    internal static void HandHull(CapCraft c)
    {
        c.Shelves(0f, 0.6f, 0.7f, 1.1f);
        for (int k = 0; k < 5; k++)
        {
            var p = c.OnWall(-0.2f + 0.1f * k, k % 2 == 0 ? 0.7f : 1.1f, 0.1f);
            CapGrowth.Boulder(c.g, p + V(0f, 0.03f, 0f), V(0.028f, 0.03f, 0.075f), 90f + 20f * (k - 2), k, k == 2 ? CityLooks.CapSkin : Shelf);
            c.Stick(p + V(0f, 0.05f, 0f), p + V(0f, 0.17f, 0f), 0.005f);
        }
        CapOwnThings.Plinth(c, 0.3f);
    }

    internal static void Barnacle(CapCraft c)
    {
        CapOwnThings.Plinth(c, 0.42f);
        c.Turned(CapOwnThings.OnPlinth, CityLooks.Limewash, 13, (0.21f, 0f), (0.17f, 0.12f), (0.1f, 0.27f), (0.07f, 0.26f), (0.05f, 0.12f), (0.001f, 0.1f));
        for (int k = 0; k < 4; k++) c.Turned(CapOwnThings.OnPlinth + V(0.17f * Mathf.Cos(1.4f * k + 0.6f), 0f, 0.13f * Mathf.Sin(1.4f * k + 0.6f)), CityLooks.OldLimewash, 9, (0.06f, 0f), (0.03f, 0.08f), (0.015f, 0.05f), (0.001f, 0.04f));
    }

    internal static void KnotBoard(CapCraft c)
    {
        c.Board(c.OnWall(-0.28f, 0.85f, 0f), c.OnWall(0.28f, 1.75f, 0.04f), WornShelf);
        for (int k = 0; k < 9; k++)
        {
            var p = c.OnWall(-0.18f + 0.18f * (k % 3), 1.6f - 0.27f * (k / 3), 0.06f);
            c.Rope(p + V(-0.06f, 0.05f, 0f), p + V(0.05f, -0.05f, 0.012f), 0.02f, 0.016f, 4);
            c.Rope(p + V(0.06f, 0.05f, 0.01f), p + V(-0.05f, -0.05f, 0f), k % 2 == 0 ? 0.05f : -0.01f, 0.016f, 4);
        }
        CapOwnThings.Plinth(c, 0.22f);
        c.Coil(V(0f, 0.24f, 0.26f), 0.15f);
    }

    internal static void NoteBottle(CapCraft c)
    {
        c.Shelves(0f, 0.6f, 1.1f);
        c.Turned(c.OnWall(0f, 1.1f, 0.11f), CityLooks.MilkPool, 14, (0.055f, 0f), (0.065f, 0.03f), (0.062f, 0.16f), (0.022f, 0.22f), (0.022f, 0.28f), (0.001f, 0.28f));
        c.Stick(c.OnWall(-0.02f, 1.12f, 0.11f), c.OnWall(0.025f, 1.25f, 0.11f), 0.018f, CityLooks.Linen, 7);
        c.Stick(c.OnWall(0f, 1.36f, 0.11f), c.OnWall(0f, 1.41f, 0.11f), 0.016f, CityLooks.OldLog, 7);
        c.Net(c.OnWall(-0.28f, 0.9f, 0.05f), c.OnWall(0.28f, 0.9f, 0.05f), 0.4f, 8, 6, CityLooks.Rope);
        CapOwnThings.Plinth(c, 0.24f);
    }

    internal static void TidePost(CapCraft c)
    {
        CapGrowth.Boulder(c.g, V(0f, 0.05f, 0.26f), V(0.2f, 0.12f, 0.18f), 0f, 3, Tuff);
        c.Stick(V(0f, 0.05f, 0.26f), V(0f, 1.6f, 0.24f), 0.07f, CityLooks.OldLog, 9);
        for (int k = 0; k < 15; k++) c.Stick(V(-0.06f, 0.35f + 0.08f * k, 0.32f), V(0.02f + 0.02f * (k * 5 % 4), 0.35f + 0.08f * k, 0.325f), 0.006f, k == 13 ? CityLooks.Madder : Puff, 4);
    }
}
