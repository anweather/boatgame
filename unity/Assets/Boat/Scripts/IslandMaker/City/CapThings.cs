using UnityEngine;
using static CapCraft;

// The things that stand in the cap town's homes, each made by CapCraft in the frame of its own place (docs/design/cities/cap/furniture.md): the pod beds, the tuff stove and the ember pot, the tables and where one sits at them, stores, water, clothes. The work of each trade half done is in CapTrades, the one thing that is only that household's in CapOwnThings.
public static class CapThings
{
    public static CapThing Double(string cover, bool poor = false) => new("a bed for two", 1.96f, 1.22f, 0.65f, c =>
    {
        c.Bed(0f, 0.62f, 1.9f, 1.16f, cover, 2, "bed", poor ? 0.24f : 0.42f, c.U() < 0.5f ? 0f : 180f);
        if (c.U() < 0.55f) c.Hanging(0f, poor ? 1.1f : 1.5f, 1.86f, poor ? 0.7f : 0.95f, cover);
        else if (!poor)
        {
            c.Shelves(0f, 0.9f, 1.32f);
            c.Clutter(0f, 0.8f, 1.32f, 4);
        }
    });

    public static CapThing Single(string cover, bool poor = false) => new("a bed", 1.86f, 0.84f, 0.6f, c =>
    {
        c.Bed(0f, 0.43f, 1.82f, 0.8f, cover, 1, "bed", poor ? 0.22f : 0.4f, c.U() < 0.5f ? 0f : 180f);
        if (c.U() < 0.5f) c.Hanging(0f, poor ? 0.9f : 1.25f, 1.8f, 0.8f, cover);
        else if (!poor)
        {
            c.Shelves(0.4f, 0.6f, 1.25f);
            c.Clutter(0.4f, 0.5f, 1.25f, 3);
        }
    });

    public static CapThing Child(string cover, bool least = false) => new("a child's bed", least ? 1.06f : 1.26f, least ? 0.62f : 0.7f, 0.5f, c =>
    {
        float along = least ? 1.03f : 1.22f, deep = least ? 0.59f : 0.66f;
        c.Bed(0f, 0.02f + deep * 0.5f, along, deep, cover, 1, "a child's bed", 0.3f, c.U() < 0.5f ? 0f : 180f);
        var p = V(c.Between(-0.2f, 0.2f), 0.46f, 0.4f);
        CapGrowth.Puffball(c.g, p, 0.055f, 1, Shelf);
        CapGrowth.Puffball(c.g, p + V(0.06f, 0.04f, 0f), 0.035f, 2, Shelf);
    });

    public static CapThing Shared(string cover) => new("a bed two children share", 1.42f, 0.98f, 0.5f, c =>
    {
        c.Bed(0f, 0.5f, 1.38f, 0.94f, cover, 2, "a child's bed", 0.3f, c.U() < 0.5f ? 0f : 180f);
        CapGrowth.Little(c.g, V(0.1f, 0.42f, 0.55f), 0.14f, 0.06f, c.number);
    });

    public static CapThing Stove() => new("a tuff stove", 1.12f, 0.82f, 2.3f, c =>
    {
        c.lit.fire = c.World(V(0f, 0.86f, 0.86f));
        c.Board(V(-0.56f, 0f, 0.01f), V(0.56f, 0.05f, 0.82f), WornTuff);
        c.Board(V(-0.5f, 0.05f, 0.0f), V(0.5f, 1.25f, 0.13f), Tuff, null, 0.06f);
        foreach (var p in new[] { V(-0.27f, 0.05f, 0.27f), V(0.27f, 0.05f, 0.27f), V(0f, 0.05f, 0.64f) }) CapGrowth.Boulder(c.g, p + Vector3.up * 0.1f, V(0.1f, 0.2f, 0.1f), 0f, 3, WornTuff);
        c.Turned(V(0f, 0f, 0.42f), Tuff, 18, (0.14f, 0.27f), (0.33f, 0.38f), (0.4f, 0.55f), (0.39f, 0.6f), (0.33f, 0.58f), (0.28f, 0.46f), (0.001f, 0.42f));
        c.Turned(V(0f, 0f, 0.42f), CityLooks.Soot, 14, (0.32f, 0.57f), (0.27f, 0.47f), (0.001f, 0.44f));
        for (int k = 0; k < 9; k++)
        {
            float a = 2.4f * k, d = 0.21f * Mathf.Sqrt(k / 9f);
            CapGrowth.Boulder(c.g, V(Mathf.Cos(a) * d, 0.5f + 0.03f * c.U(), 0.42f + Mathf.Sin(a) * d), V(0.06f, 0.045f, 0.05f), 70f * k, k, k % 3 == 2 ? CityLooks.Soot : k % 3 == 1 ? CityLooks.Ember : CityLooks.RedBoard);
        }
        for (int k = 0; k < 4; k++) c.g.Tube(new[] { V(0.07f * (k - 1.5f), 0.5f, 0.42f), V(0.08f * (k - 1.5f) + 0.015f, 0.57f, 0.43f), V(0.05f * (k - 1.5f), 0.64f + 0.035f * (k % 2), 0.42f) }, t => 0.034f * (1.04f - t), 6, (_, _) => k % 2 == 0 ? CityLooks.Ember : CityLooks.OchreBoard);
        c.Turned(V(0f, 0f, 0.34f), Tuff, 16, (0.45f, 1.18f), (0.47f, 1.25f), (0.3f, 1.55f), (0.15f, 1.8f), (0.13f, 1.95f));
        c.Turned(V(0f, 0f, 0.34f), CityLooks.Soot, 14, (0.12f, 1.75f), (0.28f, 1.5f), (0.44f, 1.2f));
        c.Bent(WornTuff, 0.13f, 10, V(0f, 1.9f, 0.34f), V(0f, 2.12f, 0.2f), V(0f, 2.24f, -0.3f));
        if (c.U() < 0.65f)
        {
            c.Turned(V(0f, 0.6f, 0.44f), CityLooks.Soot, 12, (0.1f, 0f), (0.17f, 0.06f), (0.18f, 0.14f), (0.15f, 0.2f), (0.17f, 0.21f), (0.13f, 0.18f), (0.001f, 0.16f));
            c.Bent(Dark, 0.009f, 4, V(-0.17f, 0.79f, 0.44f), V(-0.08f, 0.96f, 0.44f), V(0.08f, 0.96f, 0.44f), V(0.17f, 0.79f, 0.44f));
        }
        else c.Loaf(V(0.27f, 0.6f, 0.4f), 0.09f);
        c.Stick(V(0.44f, 0.05f, 0.62f), V(0.38f, 0.95f, 0.14f), 0.014f, Dark);
        c.Basket(V(-0.42f, 0.05f, 0.66f), 0.14f, 0.2f, WornShelf, 0.8f);
        c.Clutter(0f, 0.01f, 1.3f, 0);
    });

    public static CapThing EmberPot(bool poor) => new("an ember pot", 0.9f, 0.66f, 1.05f, c =>
    {
        c.lit.fire = c.World(V(0f, 0.78f, 0.74f));
        c.Board(V(-0.45f, 0f, 0.01f), V(0.45f, 0.06f, 0.66f), WornTuff);
        c.Board(V(-0.42f, 0.06f, 0f), V(0.42f, 0.95f, 0.1f), Tuff, null, 0.05f);
        c.Turned(V(0f, 0.06f, 0.36f), Tuff, 16, (0.17f, 0f), (0.27f, 0.14f), (0.29f, 0.28f), (0.24f, 0.42f), (0.26f, 0.46f), (0.2f, 0.45f), (0.15f, 0.34f), (0.001f, 0.32f));
        for (int k = 0; k < 7; k++) CapGrowth.Boulder(c.g, V(0.11f * Mathf.Sqrt(k / 7f) * Mathf.Cos(2.4f * k), 0.42f, 0.36f + 0.11f * Mathf.Sqrt(k / 7f) * Mathf.Sin(2.4f * k)), V(0.05f, 0.04f, 0.045f), 60f * k, k, k == 3 ? CityLooks.Soot : k % 2 == 0 ? CityLooks.Ember : CityLooks.RedBoard);
        for (int k = 0; k < 7; k++)
        {
            float a = 0.35f + 0.41f * k;
            c.In(V(Mathf.Cos(a) * 0.285f, 0.26f, 0.36f + Mathf.Sin(a) * 0.285f), 90f - a * Mathf.Rad2Deg, () => c.Turned(V(0f, 0f, -0.012f), CityLooks.Ember, 7, (0.024f, 0f), (0.02f, 0.05f), (0.001f, 0.07f)));
        }
        c.Turned(V(0f, 0.52f, 0.36f), CityLooks.Soot, 12, (0.12f, 0.02f), (0.18f, 0.06f), (0.19f, 0.13f), (0.16f, 0.17f), (0.13f, 0.14f), (0.001f, 0.12f));
        c.Stick(V(0.04f, 0.62f, 0.36f), V(0.16f, 0.9f, 0.3f), 0.01f);
        if (!poor) c.Jar(V(-0.34f, 0.06f, 0.4f), 0.08f, 0.22f, Tuff, Shelf);
        c.Bowl(V(0.34f, 0.06f, 0.52f), 0.1f, 0.1f, WornTuff, WornShelf);
    });

    static void Laid(CapCraft c, float y, float reach, int people)
    {
        for (int k = 0; k < people; k++)
        {
            float a = CapCraft.Round * (k + 0.3f * c.U()) / people + 0.6f;
            var p = V(Mathf.Cos(a) * reach * 0.62f, y, Mathf.Sin(a) * reach * 0.62f);
            c.Bowl(p, 0.075f, 0.05f, c.Any(Flesh, CapCraft.WornFlesh), k % 2 == 0 ? c.Any(CityLooks.CapSkin, Puff) : null);
            c.Stick(p + V(0.02f, 0.05f, 0f), p + V(0.12f, 0.055f, 0.05f), 0.006f);
        }
        c.Jar(V(0.05f, y, 0.02f), 0.06f, 0.17f, Tuff);
        c.Loaf(V(-0.1f, y, -0.05f), 0.1f);
        c.g.Handled(HandWords.Cup, () => c.Turned(V(0.16f, y, -0.12f), Puff, 8, (0.03f, 0f), (0.036f, 0.07f), (0.03f, 0.068f), (0.001f, 0.02f)));
    }

    internal static void CapTable(CapCraft c, Vector3 at, float reach, float high)
    {
        c.g.Tube(new[] { at, at + V(0.02f, high * 0.5f, 0.01f), at + V(0f, high - 0.03f, 0f) }, t => reach * (0.3f - 0.13f * Mathf.Sin(Mathf.PI * t)), 10, (_, j) => j < 2 ? CityLooks.CapFoot : Flesh);
        int m = c.number;
        c.g.Sheet(26, 5, (i, j) =>
        {
            float a = CapCraft.Round * i / 26f, w = 1f + 0.025f * CapGrowth.Wave(a, m, 2, 6);
            var (s, y) = new[] { (0.25f, -0.09f), (0.93f, -0.055f), (1f, -0.02f), (0.97f, 0.004f), (0.5f, 0f), (0f, 0f) }[j];
            return at + V(Mathf.Cos(a) * s * reach * w, high + y, Mathf.Sin(a) * s * reach * w);
        }, (_, j) => j == 0 ? CityLooks.CapGill : j < 3 ? CityLooks.CapSkin : c.number % 2 == 0 ? CapCraft.WornFlesh : Shelf, true);
    }

    public static CapThing Nook(int people, string cushion, float ceiling) => new("a table with a bench at the wall", 1.5f, 1.22f, 1f, c =>
    {
        c.g.Sheet(16, 1, (i, j) => c.OnWall((i / 16f - 0.5f) * 1.44f, 0.44f, j == 0 ? -0.02f : 0.42f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Clamp(i / 16f, 0.05f, 0.95f))), 0.3f)), (_, _) => Shelf);
        c.g.Sheet(16, 2, (i, j) => c.OnWall((i / 16f - 0.5f) * 1.44f, j == 0 ? 0f : j == 1 ? 0.34f : 0.44f, (j == 0 ? 0.24f : 0.42f) * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Clamp(i / 16f, 0.05f, 0.95f))), 0.3f)), (_, j) => j == 0 ? Tuff : Puff);
        for (int k = 0; k < 3; k++) CapGrowth.Boulder(c.g, c.OnWall(-0.45f + 0.45f * k, 0.48f, 0.2f), V(0.19f, 0.06f, 0.15f), 20f * (c.U() - 0.5f), k + c.number, k == 1 ? Puff : cushion);
        c.Seat(V(-0.3f, 0.5f, 0.28f), 0f);
        c.Seat(V(0.3f, 0.5f, 0.28f), 0f);
        CapTable(c, V(0f, 0f, 0.82f), 0.38f, 0.7f);
        c.In(V(0f, 0f, 0.82f), 0f, () => Laid(c, 0.704f, 0.38f, Mathf.Min(people, 4)));
        c.Pouffe(V(-0.55f, 0f, 0.93f), 0.21f, Puff, 90f);
        if (people > 2) c.Pouffe(V(0.55f, 0f, 0.95f), 0.21f, WornPuff, -90f);
        c.Hung(V(0f, ceiling, 0.72f), Mathf.Max(0.35f, ceiling - 1.62f), 0.17f, true);
    });

    public static CapThing RoundTable(int people, string cushion, float ceiling) => new("a table with puffballs round it", 1.5f, 1.3f, 0.74f, c =>
    {
        CapTable(c, V(0f, 0f, 0.65f), 0.42f, 0.66f);
        c.In(V(0f, 0f, 0.65f), 40f, () => Laid(c, 0.664f, 0.42f, Mathf.Min(4, people)));
        var at = new[] { V(-0.53f, 0f, 0.5f), V(0.53f, 0f, 0.72f), V(0.1f, 0f, 0.2f), V(-0.2f, 0f, 1.1f) };
        for (int k = 0; k < Mathf.Clamp(people, 2, 4); k++) c.Pouffe(at[k], c.Between(0.19f, 0.22f), k % 2 == 0 ? Puff : cushion, Mathf.Atan2(-at[k].x, 0.65f - at[k].z) * Mathf.Rad2Deg);
        c.Hung(V(0f, ceiling, 0.6f), Mathf.Max(0.35f, ceiling - 1.6f), 0.18f, true);
    });

    public static CapThing SmallTable(string cushion, float ceiling, bool poor) => new("a small table and two seats", 1.06f, 0.74f, 0.7f, c =>
    {
        CapTable(c, V(0f, 0f, 0.36f), 0.29f, 0.6f);
        c.In(V(0f, 0f, 0.36f), 25f, () => Laid(c, 0.604f, 0.28f, 2));
        c.Pouffe(V(-0.36f, 0f, 0.42f), 0.17f, Puff, 90f);
        c.Pouffe(V(0.36f, 0f, 0.4f), 0.17f, cushion, -90f);
        if (!poor) c.Hung(V(0f, ceiling, 0.4f), Mathf.Max(0.35f, ceiling - 1.6f), 0.15f, true);
    });

    public static CapThing Squat(string cushion) => new("a stone to eat at and a cushion", 0.72f, 0.46f, 0.4f, c =>
    {
        CapGrowth.Boulder(c.g, V(0.16f, 0.13f, 0.24f), V(0.18f, 0.16f, 0.17f), 0f, c.number, WornTuff);
        c.Bowl(V(0.16f, 0.28f, 0.24f), 0.08f, 0.055f, Flesh, CityLooks.CapSkin);
        CapGrowth.Boulder(c.g, V(-0.18f, 0.07f, 0.24f), V(0.16f, 0.09f, 0.16f), 20f, c.number, cushion);
        c.Seat(V(-0.18f, 0.16f, 0.24f), 90f);
    });

    public static CapThing SackAndJar() => new("a sack and a jar", 0.5f, 0.36f, 0.5f, c =>
    {
        c.Sack(V(-0.09f, 0f, 0.18f), 0.34f, Puff, true);
        c.Jar(V(0.15f, 0f, 0.18f), 0.09f, 0.27f, WornTuff, Shelf);
        c.Strung(c.OnWall(-0.24f, 1.6f, 0.05f), c.OnWall(0.24f, 1.57f, 0.05f), 5, 0.05f);
    });

    public static CapThing WaterJars() => new("water jars and a cup", 0.42f, 0.34f, 0.5f, c =>
    {
        c.Jar(V(-0.09f, 0f, 0.17f), 0.11f, 0.38f, WornTuff, Shelf);
        c.Jar(V(0.11f, 0f, 0.2f), 0.09f, 0.28f, Tuff);
        c.Turned(V(-0.09f, 0.42f, 0.17f), Flesh, 8, (0.028f, 0f), (0.038f, 0.06f), (0.03f, 0.06f), (0.001f, 0.01f));
    });

    public static CapThing LowTray(int people, string cushion, bool poor) => new("a low tray and cushions", people > 1 ? 1.3f : 0.86f, people > 1 ? 1.05f : 0.8f, 0.4f, c =>
    {
        if (people <= 1)
        {
            CapGrowth.Boulder(c.g, V(0.12f, 0.08f, 0.32f), V(0.14f, 0.15f, 0.14f), 0f, c.number, Tuff);
            c.Turned(V(0.12f, 0.21f, 0.32f), poor ? WornShelf : CityLooks.CapSkin, 16, (0.16f, -0.02f), (0.26f, 0.012f), (0.27f, 0.035f), (0.24f, 0.03f), (0.001f, 0.018f));
            c.In(V(0.12f, 0f, 0.32f), 10f, () => Laid(c, 0.24f, 0.24f, 1));
            CapGrowth.Boulder(c.g, V(-0.26f, 0.07f, 0.5f), V(0.16f, 0.09f, 0.16f), 20f, c.number, cushion);
            c.Seat(V(-0.26f, 0.16f, 0.5f), 115f);
            return;
        }
        c.Mat(V(0f, 0f, 0.55f), 0.63f, 0.5f, CityLooks.OldPlait, cushion);
        CapGrowth.Boulder(c.g, V(0f, 0.1f, 0.6f), V(0.17f, 0.17f, 0.17f), 0f, c.number, Tuff);
        c.Turned(V(0f, 0.26f, 0.6f), poor ? WornShelf : CityLooks.CapSkin, 18, (0.2f, -0.02f), (0.33f, 0.015f), (0.34f, 0.04f), (0.31f, 0.035f), (0.001f, 0.02f));
        c.In(V(0f, 0f, 0.6f), 10f, () => Laid(c, 0.29f, 0.3f, Mathf.Clamp(people, 1, 3)));
        for (int k = 0; k < Mathf.Clamp(people, 1, 3); k++)
        {
            var p = new[] { V(-0.47f, 0.07f, 0.55f), V(0.47f, 0.07f, 0.5f), V(0.02f, 0.07f, 0.16f) }[k];
            CapGrowth.Boulder(c.g, p, V(0.18f, 0.09f, 0.17f), 30f * k, c.number + k, k == 1 ? Puff : cushion);
            c.Seat(p + Vector3.up * 0.09f, Mathf.Atan2(-p.x, 0.6f - p.z) * Mathf.Rad2Deg);
        }
    });

    public static CapThing Niche(bool rich) => new("a tuff niche of food", 1f, 0.46f, 1.6f, c =>
    {
        float high = rich ? 1.62f : 1.25f;
        foreach (float x in new[] { -0.46f, 0.46f }) c.Board(V(x - 0.05f, 0f, 0.02f), V(x + 0.05f, high, 0.44f), Tuff, null, 0.03f);
        c.Board(V(-0.5f, 0f, 0f), V(0.5f, high, 0.08f), WornTuff);
        int rows = rich ? 4 : 3;
        for (int k = 0; k <= rows; k++)
        {
            float y = 0.04f + (high - 0.08f) * k / rows;
            c.Board(V(-0.46f, y - 0.04f, 0.04f), V(0.46f, y, 0.42f), Tuff);
            if (k == rows) break;
            for (int j = 0; j < 3; j++)
            {
                var p = V(-0.28f + 0.28f * j + 0.04f * (c.U() - 0.5f), y, 0.25f);
                float room = (high - 0.08f) / rows - 0.08f;
                if (k == 0) c.Jar(p, 0.115f, Mathf.Min(room, 0.3f), c.Any(Tuff, WornTuff), Shelf);
                else if ((j + k + c.number) % 4 == 0) for (int q = 0; q < 3; q++) c.Loaf(p + V(0.05f * (q - 1), 0.055f * (q == 1 ? 1 : 0), 0.02f * q), 0.085f);
                else if ((j + k) % 3 == 0) c.Bowl(p, 0.11f, 0.08f, Flesh, c.Any(Puff, CityLooks.CapSkin));
                else c.Jar(p, 0.08f, Mathf.Min(room, c.Between(0.15f, 0.24f)), c.Any(Flesh, Tuff, CapCraft.WornFlesh), c.U() < 0.6f ? c.Any(Shelf, CityLooks.CapSkin) : null);
            }
        }
        if (rich) c.MossJar(V(0.3f, high, 0.22f), 0.06f, 0.15f);
        c.Basket(V(-0.22f, high, 0.23f), 0.13f, 0.15f, Flesh);
    });

    public static CapThing Sacks() => new("sacks and a basket", 0.95f, 0.5f, 1.75f, c =>
    {
        c.Sack(V(-0.26f, 0f, 0.27f), 0.5f, Puff);
        c.Sack(V(0.12f, 0f, 0.24f), 0.42f, CityLooks.Cloth, true);
        c.Basket(V(0.38f, 0f, 0.3f), 0.15f, 0.24f, Flesh, 0.9f);
        c.Strung(c.OnWall(-0.42f, 1.72f, 0.05f), c.OnWall(0.42f, 1.68f, 0.05f), 7, 0.05f);
        c.Strung(c.OnWall(-0.36f, 1.5f, 0.05f), c.OnWall(0.4f, 1.46f, 0.05f), 6, 0.045f, Puff);
    });

    public static CapThing Water() => new("a water basin", 0.56f, 0.5f, 0.85f, c =>
    {
        c.Turned(V(0f, 0f, 0.26f), Tuff, 16, (0.17f, 0f), (0.12f, 0.12f), (0.13f, 0.4f), (0.25f, 0.62f), (0.26f, 0.7f), (0.21f, 0.69f), (0.15f, 0.56f), (0.001f, 0.52f));
        c.Turned(V(0f, 0f, 0.26f), CityLooks.MilkPool, 14, (0.2f, 0.645f), (0.001f, 0.648f));
        c.Turned(V(0.08f, 0.66f, 0.3f), Flesh, 9, (0.03f, 0f), (0.055f, 0.035f), (0.045f, 0.035f), (0.001f, 0.01f));
        c.Jar(V(0.22f, 0f, 0.4f), 0.1f, 0.3f, WornTuff);
        c.Stick(c.OnWall(-0.13f, 1.22f, -0.02f), c.OnWall(-0.13f, 1.24f, 0.09f), 0.014f);
        var a = c.OnWall(-0.2f, 1.23f, 0.06f);
        c.Cloth(a, a + V(0.15f, 0f, 0f), 0.38f, CityLooks.Linen, 0.02f);
    });

    public static CapThing Pegs(int people, string cover, string second) => new("cloaks over a chest", 0.98f, 0.46f, 1.75f, c =>
    {
        c.Board(V(-0.45f, 0.05f, 0.05f), V(0.45f, 0.36f, 0.43f), WornShelf, Shelf, 0.05f);
        c.Board(V(-0.47f, 0.36f, 0.03f), V(0.47f, 0.42f, 0.45f), Shelf, null, 0.05f);
        foreach (float x in new[] { -0.28f, 0.28f }) c.Board(V(x - 0.03f, 0.03f, 0.025f), V(x + 0.03f, 0.428f, 0.455f), CityLooks.CapSkin);
        for (int k = 0; k < 3; k++) CapGrowth.Boulder(c.g, V(-0.25f + 0.02f * k, 0.44f + 0.05f * k, 0.24f), V(0.15f, 0.035f, 0.12f), 6f * k, k + c.number, new[] { second, CityLooks.Linen, cover }[k]);
        c.Turned(V(0.24f, 0.42f, 0.25f), CityLooks.Plait, 12, (0.17f, 0f), (0.165f, 0.012f), (0.08f, 0.03f), (0.07f, 0.1f), (0.001f, 0.12f));
        int many = Mathf.Clamp(people, 1, 3);
        for (int k = 0; k < many; k++) c.Cloak((k - (many - 1) * 0.5f) * 0.34f, 1.7f - 0.06f * (k % 2), k == 0 ? cover : k == 1 ? second : CityLooks.OldPlait);
    });

    public static CapThing Hooks(int people, string cover, string second) => new("cloaks on the wall", 0.32f + 0.28f * Mathf.Clamp(people - 1, 0, 2), 0.18f, 1.8f, c =>
    {
        int many = Mathf.Clamp(people, 1, 3);
        for (int k = 0; k < many; k++) c.Cloak((k - (many - 1) * 0.5f) * 0.28f, 1.7f - 0.06f * (k % 2), k == 0 ? cover : k == 1 ? second : CityLooks.OldPlait);
        for (int k = 0; k < many; k++)
            foreach (float s in new[] { -0.05f, 0.05f }) CapGrowth.Boulder(c.g, V((k - (many - 1) * 0.5f) * 0.28f + s, 0.03f, 0.13f), V(0.035f, 0.05f, 0.09f), 0f, k, WornShelf);
    });

    public static CapThing Wash() => new("a wash bowl on a stool", 0.5f, 0.45f, 0.75f, c =>
    {
        CapTable(c, V(0f, 0f, 0.24f), 0.21f, 0.58f);
        c.Bowl(V(0f, 0.584f, 0.24f), 0.15f, 0.1f, Tuff, CityLooks.MilkPool);
        c.Jar(V(0.16f, 0f, 0.38f), 0.08f, 0.26f, Flesh);
        var disc = c.OnWall(0f, 1.45f, 0.03f);
        c.In(disc, Quaternion.Euler(90f, 0f, 0f), () => c.Turned(Vector3.zero, WornShelf, 16, (0.15f, -0.02f), (0.16f, 0.01f), (0.13f, 0.015f)));
        c.In(disc, Quaternion.Euler(90f, 0f, 0f), () => c.Turned(Vector3.zero, CityLooks.MilkPool, 16, (0.13f, 0.012f), (0.001f, 0.013f)));
    });

    public static CapThing Lamp() => new("lantern caps grown from a stone", 0.5f, 0.45f, 1f, c =>
    {
        CapGrowth.Boulder(c.g, V(0f, 0.06f, 0.24f), V(0.2f, 0.14f, 0.18f), 20f, c.number, Tuff);
        c.Lit(V(-0.05f, 0.1f, 0.22f), 0.16f, c.Between(0.8f, 1.02f), true);
        c.Lit(V(0.11f, 0.1f, 0.28f), 0.11f, 0.56f);
        c.Lit(V(-0.12f, 0.1f, 0.34f), 0.08f, 0.32f);
    });

    public static CapThing Work(CapWork work, bool poor, bool low = false) => CapTrades.Work(work, poor, low);
}
