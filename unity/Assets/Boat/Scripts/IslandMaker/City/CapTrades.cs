using System.Linq;
using UnityEngine;
using static CapCraft;

// The work half done in a cap town's home, by its trade (CapWork): what it is called and the room it takes (Work), and the trades of the town itself: the rings' tally, moss, baskets, lanterns, listening. The others are in CapWaterTrades, CapFoodTrades and CapClothTrades.
public static class CapTrades
{
    internal static void Bench(CapCraft c, float wide, float deep, float high, string look = WornShelf)
    {
        c.Board(V(-wide * 0.5f, high - 0.06f, 0.04f), V(wide * 0.5f, high, deep), look, Shelf, 0.05f);
        foreach (float s in new[] { -1f, 1f }) CapGrowth.Boulder(c.g, V(s * (wide * 0.5f - 0.17f), 0.1f, deep * 0.52f), V(0.13f, high - 0.15f, deep * 0.4f), 0f, c.number + (s > 0f ? 5 : 0), Tuff);
    }

    public static CapThing Work(CapWork work, bool poor, bool low = false)
    {
        string what = work switch
        {
            CapWork.Net => "a net half knotted", CapWork.Rope => "a rope half laid", CapWork.EelTraps => "eel traps half woven", CapWork.Crab => "crab pots to mend", CapWork.Charts => "a chart half drawn", CapWork.Oars => "a paddle half cut",
            CapWork.Quern => "a quern and flour half ground", CapWork.Oven => "an oven and its loaves", CapWork.Sieves => "sieves half strung", CapWork.Boards => "a bridge board half cut", CapWork.Dyeing => "vats and wet skeins", CapWork.Loom => "a cloth half woven",
            CapWork.Tally => "the tally of the rings", CapWork.Snails => "shells and slime jars", CapWork.MossJars => "jars of moss half filled", CapWork.Baskets => "a basket half woven", CapWork.Ink => "ink caps dripping", CapWork.Lanterns => "lantern caps half trimmed",
            CapWork.Stores => "a sack on the scales", CapWork.Spinning => "thread half spun", CapWork.Smoking => "eels in the smoke", CapWork.Digging => "a root half cleaned", CapWork.Rags => "rags half sorted", CapWork.Listening => "the listening horn", _ => "the gate's staves and keys",
        };
        float wide = work switch { CapWork.Loom or CapWork.Dyeing or CapWork.Oven => 1.5f, CapWork.Quern or CapWork.Net or CapWork.Rope or CapWork.Boards or CapWork.Stores => 1.4f, _ => 1.3f };
        float deep = work switch { CapWork.Oven => 0.95f, CapWork.Loom or CapWork.Dyeing or CapWork.Quern => 0.78f, _ => 0.68f };
        float high = work switch { CapWork.Loom => 1.7f, CapWork.Oven => 1.3f, CapWork.Smoking or CapWork.Listening => 1.3f, _ => 1f };
        return new CapThing(what, poor ? wide - 0.12f : wide, deep, low ? 1f : Mathf.Max(high, 1.7f), c => Working(c, work, low));
    }

    static void Working(CapCraft c, CapWork work, bool low)
    {
        switch (work)
        {
            case CapWork.Net: CapWaterTrades.Net(c, low); break;
            case CapWork.Rope: CapWaterTrades.Rope(c); break;
            case CapWork.EelTraps: CapWaterTrades.EelTraps(c); break;
            case CapWork.Crab: CapWaterTrades.CrabPots(c); break;
            case CapWork.Charts: CapWaterTrades.Charts(c); break;
            case CapWork.Oars: CapWaterTrades.Oars(c); break;
            case CapWork.Quern: CapFoodTrades.Quern(c); break;
            case CapWork.Oven: CapFoodTrades.Oven(c); break;
            case CapWork.Sieves: CapFoodTrades.Sieves(c); break;
            case CapWork.Boards: CapWaterTrades.Boards(c); break;
            case CapWork.Dyeing: CapClothTrades.Dyeing(c); break;
            case CapWork.Loom: CapClothTrades.Loom(c); break;
            case CapWork.Tally: Tally(c); break;
            case CapWork.Snails: CapFoodTrades.Snails(c); break;
            case CapWork.MossJars: MossJars(c); break;
            case CapWork.Baskets: Baskets(c); break;
            case CapWork.Ink: CapClothTrades.Ink(c); break;
            case CapWork.Lanterns: Lanterns(c); break;
            case CapWork.Stores: CapFoodTrades.Scales(c); break;
            case CapWork.Spinning: CapClothTrades.Spinning(c); break;
            case CapWork.Smoking: CapWaterTrades.Smoking(c); break;
            case CapWork.Digging: CapFoodTrades.Digging(c); break;
            case CapWork.Rags: CapClothTrades.Rags(c); break;
            case CapWork.Listening: Listening(c); break;
            default: Hooked(c); break;
        }
    }

    static void Tally(CapCraft c)
    {
        for (int k = 0; k < 3; k++) c.Stick(c.OnWall(-0.6f + 0.4f * k, 1.8f, 0.05f), c.OnWall(-0.2f + 0.4f * k, 1.8f, 0.05f), 0.018f);
        for (int k = 0; k < 17; k++)
        {
            var h = c.OnWall(-0.57f + 0.071f * k, 1.79f, 0.05f);
            float d = c.Between(0.45f, 0.95f);
            c.Rope(h, h - V(0f, d, 0f), 0f, 0.011f, 1);
            for (int q = 0; q < 3 + k % 4; q++) CapGrowth.Puffball(c.g, h - V(0f, d * (q + 1f) / (4f + k % 4), 0f), 0.02f, q, (q * 5 + k) % 7 == 0 ? Dye : q % 2 == 0 ? Puff : CityLooks.CapSkin);
        }
        Bench(c, 1.1f, 0.5f, 0.6f);
        c.Turned(V(-0.2f, 0.6f, 0.3f), Lilac, 18, (0.21f, 0f), (0.2f, 0.03f), (0.18f, 0.02f), (0.001f, 0.015f));
        for (int k = 0; k < 9; k++) CapGrowth.Little(c.g, V(-0.2f + 0.13f * Mathf.Cos(0.7f * k), 0.61f, 0.3f + 0.13f * Mathf.Sin(0.7f * k)), 0.05f, 0.022f, k, null, false);
        c.Bowl(V(0.2f, 0.6f, 0.3f), 0.08f, 0.06f, Flesh, Puff);
        c.MossJar(V(0.42f, 0.6f, 0.22f), 0.055f, 0.16f);
    }

    static void MossJars(CapCraft c)
    {
        Bench(c, 1.2f, 0.46f, 0.55f);
        for (int k = 0; k < 5; k++) c.MossJar(V(-0.5f + 0.16f * k, 0.55f, 0.2f + 0.05f * (k % 2)), 0.065f, 0.19f);
        for (int k = 0; k < 3; k++) c.Jar(V(0.32f + 0.12f * k, 0.55f, 0.24f), 0.055f, 0.17f, Puff);
        c.Turned(V(0.12f, 0f, 0.54f), WornTuff, 14, (0.12f, 0f), (0.18f, 0.18f), (0.165f, 0.18f), (0.001f, 0.12f));
        for (int k = 0; k < 6; k++) CapGrowth.Boulder(c.g, V(0.12f + 0.08f * Mathf.Cos(k), 0.16f, 0.54f + 0.08f * Mathf.Sin(k)), V(0.07f, 0.05f, 0.06f), 30f * k, k, Moss);
        c.Light(V(0.12f, 0.32f, 0.54f), 0.14f, Moss);
        if (c.Shelves(0f, 1.1f, 1.1f, 1.45f))
            for (int k = 0; k < 8; k++)
            if (k % 3 != 2) c.MossJar(c.OnWall(-0.46f + 0.13f * k, 1.1f, 0.1f), 0.05f, 0.15f);
        c.Clutter(0f, 1f, 1.45f, 6);
        c.Stick(V(0.5f, 0.02f, 0.52f), c.OnWall(0.55f, 1.5f, 0.05f), 0.015f);
    }

    static void Baskets(CapCraft c)
    {
        c.Basket(V(-0.38f, 0f, 0.3f), 0.25f, 0.42f, Flesh, 1f);
        c.Basket(V(0.1f, 0f, 0.24f), 0.19f, 0.3f, Puff, 0.9f);
        c.In(V(0.42f, 0f, 0.4f), 0f, () =>
        {
            for (int k = 0; k < 13; k++) c.Bent(CityLooks.Plait, 0.008f, 4, V(0.13f * Mathf.Cos(0.483f * k), 0.01f, 0.13f * Mathf.Sin(0.483f * k)), V(0.17f * Mathf.Cos(0.483f * k), 0.2f, 0.17f * Mathf.Sin(0.483f * k)), V(0.25f * Mathf.Cos(0.483f * k + 0.1f), 0.5f + 0.06f * (k % 3), 0.25f * Mathf.Sin(0.483f * k + 0.1f)));
            for (int j = 0; j < 6; j++) c.g.Tube(Enumerable.Range(0, 15).Select(q => V(Mathf.Cos(CapCraft.Round * q / 14f), 0f, Mathf.Sin(CapCraft.Round * q / 14f)) * (0.135f + 0.007f * j) + Vector3.up * (0.02f + 0.03f * j)).ToList(), _ => 0.013f, 4, (_, _) => CityLooks.OldPlait);
        });
        for (int k = 0; k < 7; k++) c.Bent(CityLooks.Plait, 0.007f, 4, V(-0.1f + 0.02f * k, 0.01f + 0.01f * (k % 3), 0.5f), V(0.2f + 0.02f * k, 0.015f, 0.56f + 0.02f * (k % 2)), V(0.42f, 0.012f, 0.63f - 0.01f * k));
        c.Strung(c.OnWall(-0.55f, 1.78f, 0.06f), c.OnWall(0.5f, 1.75f, 0.06f), 9, 0.055f);
        c.Strung(c.OnWall(-0.5f, 1.52f, 0.06f), c.OnWall(0.52f, 1.48f, 0.06f), 8, 0.06f, Shelf);
        c.Strung(c.OnWall(-0.55f, 1.25f, 0.06f), c.OnWall(0.45f, 1.22f, 0.06f), 8, 0.05f, Puff);
    }

    static void Lanterns(CapCraft c)
    {
        Bench(c, 1.2f, 0.5f, 0.6f);
        c.Stick(c.OnWall(-0.62f, 1.82f, 0.2f), c.OnWall(0.6f, 1.82f, 0.2f), 0.02f);
        foreach (float x in new[] { -0.58f, 0.56f }) c.Stick(c.OnWall(x, 1.82f, -0.02f), c.OnWall(x, 1.82f, 0.22f), 0.016f);
        for (int k = 0; k < 6; k++) c.Hung(c.OnWall(-0.5f + 0.2f * k, 1.81f, 0.2f), 0.24f + 0.13f * (k % 3), 0.075f + 0.02f * (k % 2));
        for (int k = 0; k < 4; k++) c.In(V(-0.42f + 0.19f * k, 0.65f, 0.28f + 0.05f * (k % 2)), Quaternion.Euler(30f * k, 40f * k, 160f * (k % 2)), () => CapGrowth.Little(c.g, Vector3.zero, 0.15f, 0.075f, k, k == 2 ? null : Lantern));
        c.Board(V(0.35f, 0.6f, 0.3f), V(0.52f, 0.606f, 0.33f), Dark);
        c.Basket(V(0.3f, 0f, 0.5f), 0.17f, 0.24f, Lantern, 0.9f);
        c.Light(V(0.3f, 0.42f, 0.52f), 0.16f);
    }

    static void Listening(CapCraft c)
    {
        CapGrowth.Boulder(c.g, V(-0.1f, 0.12f, 0.4f), V(0.19f, 0.2f, 0.18f), 0f, 3, Tuff);
        c.g.Tube(new[] { V(-0.42f, 1.24f, 0.16f), V(-0.2f, 0.82f, 0.3f), V(0f, 0.52f, 0.38f), V(0.3f, 0.5f, 0.42f), V(0.56f, 0.72f, 0.42f) }, t => 0.02f + 0.2f * Mathf.Pow(t, 2.6f), 16, (_, j) => j == 4 ? CityLooks.CapRim : CityLooks.CapSkin, null, false);
        c.In(V(0.56f, 0.72f, 0.42f), Quaternion.FromToRotation(Vector3.up, V(0.26f, 0.22f, 0f)), () => c.Turned(Vector3.zero, CityLooks.CapGill, 16, (0.22f, 0f), (0.25f, 0.035f), (0.21f, 0.01f), (0.06f, -0.16f), (0.001f, -0.2f)));
        c.Pouffe(V(-0.45f, 0f, 0.5f), 0.19f, WornPuff, 0f);
        for (int k = 0; k < 14; k++) c.Stick(c.OnWall(-0.2f + 0.05f * k, 1.5f, 0.01f), c.OnWall(-0.19f + 0.05f * k, 1.5f + (k % 5 == 4 ? 0.16f : 0.11f), 0.012f), 0.006f, k % 5 == 4 ? CityLooks.Madder : Dark, 4);
    }

    static void Hooked(CapCraft c)
    {
        for (int k = 0; k < 4; k++)
        {
            float x = -0.5f + 0.17f * k;
            var top = c.OnWall(x + 0.02f, 1.86f, 0.04f);
            c.Stick(V(x, 0f, 0.3f), top, 0.018f, k % 2 == 0 ? Shelf : WornShelf, 6);
            CapGrowth.Little(c.g, top - V(0f, 0.02f, 0f), 0.12f, 0.07f, k, k == 0 ? Lantern : null);
        }
        Bench(c, 0.8f, 0.4f, 0.46f);
        c.In(c.OnWall(0.35f, 1.5f, 0.05f), Quaternion.Euler(90f, 0f, 0f), () => c.Turned(Vector3.zero, WornShelf, 20, (0.21f, 0f), (0.21f, 0.03f), (0.17f, 0.03f), (0.17f, 0f)));
        for (int k = 0; k < 7; k++)
        {
            var h = c.OnWall(0.35f + 0.17f * Mathf.Cos(Mathf.PI * (1f + k / 6f)), 1.5f + 0.17f * Mathf.Sin(Mathf.PI * (1f + k / 6f)), 0.09f);
            c.Stick(h, h - V(0f, c.Between(0.14f, 0.24f), 0f), 0.009f, k % 2 == 0 ? Dark : CityLooks.Dulled);
        }
        c.Bowl(V(0.1f, 0.46f, 0.24f), 0.1f, 0.07f, Tuff, Moss);
    }

    internal static void TrestleEnd(CapCraft c, float x, float deep)
    {
        c.Board(V(x - 0.2f, 0.56f, 0.06f), V(x + 0.2f, 0.62f, 0.06f + deep + 0.12f), WornShelf, Shelf, 0.04f);
        CapGrowth.Boulder(c.g, V(x, 0.1f, 0.3f), V(0.13f, 0.46f, 0.16f), 0f, 2, Tuff);
    }
}
