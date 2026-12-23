using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The things that stand in the cap town's homes, each made by CapCraft in the frame of its own place (docs/design/cities/cap/furniture.md): the pod beds, the tuff stove and the ember pot, the tables and where one sits at them, stores, water, clothes, the work of each trade half done, and the one thing that is only that household's.
public static class CapThings
{
    const string Flesh = CapCraft.Flesh, Shelf = CapCraft.Shelf, Puff = CapCraft.Puff, Moss = CapCraft.Moss, Tuff = CapCraft.Tuff, Lilac = CapCraft.Lilac, Dye = CapCraft.Dye, Lantern = CapCraft.Lantern, WornTuff = CapCraft.WornTuff, WornShelf = CapCraft.WornShelf, WornPuff = CapCraft.WornPuff, WornDye = CapCraft.WornDye, Dark = CapCraft.Dark;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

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

    static void CapTable(CapCraft c, Vector3 at, float reach, float high)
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

    static void Bench(CapCraft c, float wide, float deep, float high, string look = WornShelf)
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
        var g = c.g;
        switch (work)
        {
            case CapWork.Net:
                if (!low) c.Net(c.OnWall(-0.66f, 1.82f, 0.05f), c.OnWall(0.6f, 1.76f, 0.05f), 0.95f, 18, 13);
                Bench(c, 1.1f, 0.42f, 0.42f);
                c.Coil(V(-0.35f, 0.42f, 0.24f), 0.12f, 0.012f);
                c.Board(V(0.05f, 0.42f, 0.2f), V(0.27f, 0.435f, 0.24f), Shelf);
                for (int k = 0; k < 6; k++) CapGrowth.Puffball(g, V(0.36f + 0.09f * (k % 3), 0.07f + 0.08f * (k / 3), 0.5f + 0.05f * (k % 2)), 0.055f, k, k % 2 == 0 ? Puff : Shelf);
                c.Net(V(0.5f, 0.62f, 0.2f), V(-0.1f, 0.5f, 0.42f), 0.42f, 8, 6, CityLooks.Rope);
                break;
            case CapWork.Rope:
                foreach (var (x, y, s) in new[] { (-0.42f, 1.5f, 0.2f), (0.02f, 1.62f, 0.17f), (0.4f, 1.46f, 0.22f) })
                {
                    if (c.Windowed(x, 2f * s)) continue;
                    var h = c.OnWall(x, y, 0.09f);
                    c.Stick(c.OnWall(x, y + s * 0.9f, -0.02f), c.OnWall(x, y + s * 0.95f, 0.16f), 0.018f);
                    c.In(h, Quaternion.Euler(90f, 0f, 0f), () => c.Coil(Vector3.zero, s, 0.018f, 5));
                }
                Bench(c, 1.24f, 0.5f, 0.55f);
                c.Board(V(-0.56f, 0.55f, 0.16f), V(-0.46f, 0.86f, 0.4f), Shelf);
                for (int k = 0; k < 3; k++) c.Bent(CityLooks.Rope, 0.011f, 5, V(-0.46f, 0.66f + 0.08f * k, 0.28f), V(-0.1f, 0.68f + 0.03f * k, 0.28f), V(0.1f, 0.68f, 0.28f));
                c.Bent(CityLooks.Rope, 0.024f, 7, V(0.08f, 0.68f, 0.28f), V(0.35f, 0.6f, 0.3f), V(0.6f, 0.52f, 0.4f), V(0.5f, 0.05f, 0.5f));
                c.Coil(V(0.36f, 0.02f, 0.5f), 0.16f, 0.024f, 4);
                CapGrowth.Boulder(g, V(0.09f, 0.68f, 0.28f), V(0.06f, 0.06f, 0.06f), 0f, 3, WornShelf);
                break;
            case CapWork.EelTraps:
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
                        g.Tube(Enumerable.Range(0, 13).Select(k => V(Mathf.Cos(CapCraft.Round * k / 12f) * s, y, Mathf.Sin(CapCraft.Round * k / 12f) * s)).ToList(), _ => 0.009f, 4, (_, _) => CityLooks.OldPlait);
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
                break;
            case CapWork.Crab:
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
                CapGrowth.Boulder(g, V(0.47f, 0.05f, 0.34f), V(0.12f, 0.06f, 0.09f), 20f, 5, CityLooks.Madder);
                CapGrowth.Boulder(g, V(0.42f, 0.05f, 0.54f), V(0.1f, 0.05f, 0.075f), 70f, 6, CityLooks.CapSkin);
                foreach (float s in new[] { -1f, 1f }) c.Bent(CityLooks.Madder, 0.022f, 5, V(0.47f + 0.1f * s, 0.05f, 0.36f), V(0.47f + 0.17f * s, 0.07f, 0.43f), V(0.47f + 0.1f * s, 0.06f, 0.5f));
                c.Shelves(0f, 1f, 1.3f);
                c.Clutter(0f, 0.9f, 1.3f, 5);
                break;
            case CapWork.Charts:
                Bench(c, 1.24f, 0.64f, 0.74f);
                g.Leaf(10, 6, (i, j) => V(-0.38f + 0.76f * i / 10f, 0.75f + 0.05f * Mathf.Pow(Mathf.Abs(i / 5f - 1f), 6f), 0.12f + 0.46f * j / 6f), CityLooks.Linen);
                for (int k = 0; k < 4; k++) g.Tube(Enumerable.Range(0, 13).Select(q => V(-0.14f + 0.13f * k * 0.9f + (0.05f + 0.012f * k) * Mathf.Cos(CapCraft.Round * q / 12f) * (1f + 0.2f * CapGrowth.Wave(CapCraft.Round * q / 12f, k + c.number, 2, 4)), 0.755f, 0.22f + 0.09f * (k % 3) + 0.045f * Mathf.Sin(CapCraft.Round * q / 12f))).ToList(), _ => 0.003f, 3, (_, _) => Dye);
                for (int k = 0; k < 5; k++) c.Bent(CityLooks.Tarred, 0.0025f, 3, V(-0.34f, 0.756f, 0.16f + 0.09f * k), V(0f, 0.756f, 0.18f + 0.08f * k), V(0.34f, 0.756f, 0.15f + 0.09f * k));
                c.Bowl(V(0.48f, 0.74f, 0.26f), 0.045f, 0.045f, Tuff, Dye);
                c.Stick(V(0.5f, 0.76f, 0.26f), V(0.57f, 0.95f, 0.22f), 0.006f, Puff);
                c.MossJar(V(-0.5f, 0.74f, 0.2f), 0.06f, 0.17f);
                for (int k = 0; k < 5; k++) c.Stick(V(-0.42f + 0.07f * k, 0.09f + 0.06f * (k % 2), 0.2f), V(-0.36f + 0.07f * k, 0.1f + 0.06f * (k % 2), 0.62f), 0.032f, k % 2 == 0 ? CityLooks.Linen : CityLooks.Cloth, 8);
                c.Coil(V(0.25f, 0.01f, 0.4f), 0.13f, 0.012f, 4);
                CapGrowth.Boulder(g, V(0.4f, 0.06f, 0.5f), V(0.05f, 0.09f, 0.05f), 0f, 1, Tuff);
                c.Shelves(0f, 1f, 1.42f);
                c.Clutter(0f, 0.9f, 1.42f, 5);
                break;
            case CapWork.Oars:
                Bench(c, 1.1f, 0.4f, 0.5f);
                void Paddle(Vector3 a, Vector3 b, bool cut)
                {
                    c.Stick(a, b, 0.021f, cut ? Shelf : WornShelf, 7);
                    var way = (b - a).normalized;
                    var side = Vector3.Cross(way, Vector3.forward).normalized;
                    g.Leaf(6, 4, (i, j) => b + way * (-0.42f + 0.44f * i / 6f) + side * ((j / 4f - 0.5f) * 0.17f * Mathf.Sin(Mathf.PI * Mathf.Clamp(0.12f + 0.82f * i / 6f, 0f, 1f))) + Vector3.forward * 0.004f, cut ? Shelf : WornShelf);
                }
                Paddle(V(-0.55f, 0.54f, 0.2f), V(0.58f, 0.54f, 0.24f), true);
                foreach (float x in new[] { -0.45f, -0.25f }) Paddle(V(x, 0.02f, 0.5f), c.OnWall(x + 0.05f, 1.85f, 0.05f), false);
                c.Coil(V(0.3f, 0.01f, 0.5f), 0.15f, 0.02f, 5);
                for (int k = 0; k < 14; k++) c.Bent(Shelf, 0.006f, 3, V(-0.3f + 0.05f * k, 0.01f, 0.46f + 0.12f * c.U()), V(-0.28f + 0.05f * k, 0.03f, 0.48f + 0.12f * c.U()), V(-0.25f + 0.05f * k, 0.012f, 0.5f + 0.1f * c.U()));
                c.Stick(V(0.1f, 0.52f, 0.33f), V(0.28f, 0.52f, 0.36f), 0.012f, Dark);
                break;
            case CapWork.Quern:
                CapGrowth.Boulder(g, V(-0.35f, 0.16f, 0.4f), V(0.27f, 0.3f, 0.27f), 0f, c.number, WornTuff);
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
                break;
            case CapWork.Oven:
                c.Board(V(-0.72f, 0f, 0.02f), V(0.3f, 0.5f, 0.9f), WornTuff, Tuff, 0.12f);
                CapGrowth.Boulder(g, V(-0.21f, 0.5f, 0.44f), V(0.45f, 0.62f, 0.4f), 0f, c.number, Tuff);
                c.In(V(-0.21f, 0.52f, 0.79f), 0f, () =>
                {
                    c.g.Sheet(12, 1, (i, j) => j == 0 ? V(Mathf.Cos(Mathf.PI * i / 12f) * 0.2f, Mathf.Sin(Mathf.PI * i / 12f) * 0.27f, 0.035f) : V(Mathf.Cos(Mathf.PI * i / 12f) * 0.13f, Mathf.Sin(Mathf.PI * i / 12f) * 0.19f, 0.03f), (_, _) => WornTuff);
                    c.g.Sheet(12, 1, (i, j) => V(Mathf.Cos(Mathf.PI * i / 12f) * 0.135f * (1 - j), Mathf.Sin(Mathf.PI * i / 12f) * 0.195f * (1 - j), 0.028f), (_, _) => CityLooks.Soot);
                    for (int k = 0; k < 5; k++) CapGrowth.Boulder(g, V(-0.08f + 0.04f * k, 0.03f, 0.035f), V(0.028f, 0.03f, 0.012f), 0f, k, k % 2 == 0 ? CityLooks.Ember : CityLooks.RedBoard);
                });
                c.Light(V(-0.21f, 0.68f, 1f), 0.3f, CityLooks.OchreBoard);
                for (int k = 0; k < 6; k++) c.Loaf(V(-0.55f + 0.13f * (k % 5), k == 5 ? 0.56f : 0.5f, 0.86f - 0.03f * (k % 2)), 0.05f);
                Bench0(c, 0.52f, 0.36f);
                for (int k = 0; k < 7; k++) c.Loaf(V(0.42f + 0.11f * (k % 3), 0.62f + 0.07f * (k / 3), 0.25f + 0.13f * (k % 2)), 0.075f);
                c.Stick(V(0.68f, 0f, 0.55f), c.OnWall(0.6f, 1.75f, 0.05f), 0.016f);
                if (c.Shelves(-0.1f, 1.1f, 1.5f))
                    for (int k = 0; k < 6; k++) c.Loaf(c.OnWall(-0.55f + 0.18f * k, 1.5f, 0.11f), 0.075f);
                break;
            case CapWork.Sieves:
                Bench(c, 1.2f, 0.5f, 0.55f);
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
                break;
            case CapWork.Boards:
                Bench(c, 1.3f, 0.36f, 0.5f);
                c.Board(V(-0.62f, 0.5f, 0.1f), V(0.5f, 0.55f, 0.32f), Shelf, Shelf, 0.04f);
                foreach (var p in new[] { V(-0.54f, 0.551f, 0.21f), V(-0.44f, 0.551f, 0.21f) }) c.Turned(p, CityLooks.Tarred, 8, (0.022f, 0f), (0.001f, 0.001f));
                for (int k = 0; k < 6; k++) c.Board(V(-0.58f + 0.02f * (k % 3), 0.015f + 0.055f * k, 0.44f), V(0.4f + 0.03f * (k % 2), 0.06f + 0.055f * k, 0.66f), k % 2 == 0 ? WornShelf : Shelf, null, 0.03f);
                c.Board(V(0.2f, 0.55f, 0.13f), V(0.31f, 0.63f, 0.21f), WornShelf);
                c.Stick(V(0.255f, 0.59f, 0.2f), V(0.3f, 0.6f, 0.42f), 0.016f);
                c.Coil(V(0.5f, 0.02f, 0.5f), 0.12f, 0.02f, 5);
                foreach (float x in new[] { -0.4f, 0f, 0.4f }) c.Skein(c.OnWall(x, 1.65f, 0.03f), 0.5f, CityLooks.Rope, 0.07f);
                break;
            case CapWork.Dyeing:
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
                break;
            case CapWork.Loom:
                foreach (float s in new[] { -1f, 1f }) c.Bent(Shelf, 0.036f, 7, V(s * 0.66f, 0f, 0.5f), V(s * 0.65f, 0.9f, 0.34f), V(s * 0.63f, 1.72f, 0.16f));
                c.Stick(V(-0.72f, 1.66f, 0.18f), V(0.72f, 1.66f, 0.18f), 0.034f, WornShelf, 7);
                c.Stick(V(-0.72f, 0.3f, 0.46f), V(0.72f, 0.3f, 0.46f), 0.05f, WornShelf, 8);
                string a0 = c.Any(Dye, CityLooks.Madder, CityLooks.Woad), b0 = c.Any(CityLooks.Linen, CityLooks.Plait);
                g.Sheet(1, 14, (i, j) => V(-0.5f + i, 0.34f + 0.05f * j, 0.482f - 0.0095f * j), (_, j) => j % 5 == 1 || j % 5 == 2 ? b0 : j == 8 ? Dye : a0, false, false);
                g.Sheet(1, 14, (i, j) => V(-0.5f + i, 0.34f + 0.05f * j, 0.478f - 0.0095f * j), (_, j) => j % 5 == 1 || j % 5 == 2 ? b0 : a0, false, true);
                for (int k = 0; k < 34; k++) c.Stick(V(-0.495f + 0.03f * k, 1.02f, 0.346f), V(-0.495f + 0.03f * k, 1.66f, 0.2f), 0.0032f, CityLooks.Linen, 3);
                c.Stick(V(-0.6f, 1.12f, 0.36f), V(0.6f, 1.12f, 0.36f), 0.018f);
                CapGrowth.Boulder(g, V(0.2f, 1.055f, 0.37f), V(0.11f, 0.022f, 0.025f), 0f, 2, Puff);
                c.Basket(V(0.1f, 0f, 0.62f), 0.14f, 0.16f, a0, 0.7f);
                CapGrowth.Puffball(g, V(-0.3f, 0.05f, 0.66f), 0.06f, 3, b0);
                break;
            case CapWork.Tally:
                for (int k = 0; k < 3; k++) c.Stick(c.OnWall(-0.6f + 0.4f * k, 1.8f, 0.05f), c.OnWall(-0.2f + 0.4f * k, 1.8f, 0.05f), 0.018f);
                for (int k = 0; k < 17; k++)
                {
                    var h = c.OnWall(-0.57f + 0.071f * k, 1.79f, 0.05f);
                    float d = c.Between(0.45f, 0.95f);
                    c.Rope(h, h - V(0f, d, 0f), 0f, 0.011f, 1);
                    for (int q = 0; q < 3 + k % 4; q++) CapGrowth.Puffball(g, h - V(0f, d * (q + 1f) / (4f + k % 4), 0f), 0.02f, q, (q * 5 + k) % 7 == 0 ? Dye : q % 2 == 0 ? Puff : CityLooks.CapSkin);
                }
                Bench(c, 1.1f, 0.5f, 0.6f);
                c.Turned(V(-0.2f, 0.6f, 0.3f), Lilac, 18, (0.21f, 0f), (0.2f, 0.03f), (0.18f, 0.02f), (0.001f, 0.015f));
                for (int k = 0; k < 9; k++) CapGrowth.Little(g, V(-0.2f + 0.13f * Mathf.Cos(0.7f * k), 0.61f, 0.3f + 0.13f * Mathf.Sin(0.7f * k)), 0.05f, 0.022f, k, null, false);
                c.Bowl(V(0.2f, 0.6f, 0.3f), 0.08f, 0.06f, Flesh, Puff);
                c.MossJar(V(0.42f, 0.6f, 0.22f), 0.055f, 0.16f);
                break;
            case CapWork.Snails:
                void Shell(Vector3 at, float s, float turn, string look) => c.In(at, Quaternion.Euler(0f, turn, 14f), () => g.Tube(Enumerable.Range(0, 27).Select(k =>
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
                break;
            case CapWork.MossJars:
                Bench(c, 1.2f, 0.46f, 0.55f);
                for (int k = 0; k < 5; k++) c.MossJar(V(-0.5f + 0.16f * k, 0.55f, 0.2f + 0.05f * (k % 2)), 0.065f, 0.19f);
                for (int k = 0; k < 3; k++) c.Jar(V(0.32f + 0.12f * k, 0.55f, 0.24f), 0.055f, 0.17f, Puff);
                c.Turned(V(0.12f, 0f, 0.54f), WornTuff, 14, (0.12f, 0f), (0.18f, 0.18f), (0.165f, 0.18f), (0.001f, 0.12f));
                for (int k = 0; k < 6; k++) CapGrowth.Boulder(g, V(0.12f + 0.08f * Mathf.Cos(k), 0.16f, 0.54f + 0.08f * Mathf.Sin(k)), V(0.07f, 0.05f, 0.06f), 30f * k, k, Moss);
                c.Light(V(0.12f, 0.32f, 0.54f), 0.14f, Moss);
                if (c.Shelves(0f, 1.1f, 1.1f, 1.45f))
                    for (int k = 0; k < 8; k++)
                    if (k % 3 != 2) c.MossJar(c.OnWall(-0.46f + 0.13f * k, 1.1f, 0.1f), 0.05f, 0.15f);
                c.Clutter(0f, 1f, 1.45f, 6);
                c.Stick(V(0.5f, 0.02f, 0.52f), c.OnWall(0.55f, 1.5f, 0.05f), 0.015f);
                break;
            case CapWork.Baskets:
                c.Basket(V(-0.38f, 0f, 0.3f), 0.25f, 0.42f, Flesh, 1f);
                c.Basket(V(0.1f, 0f, 0.24f), 0.19f, 0.3f, Puff, 0.9f);
                c.In(V(0.42f, 0f, 0.4f), 0f, () =>
                {
                    for (int k = 0; k < 13; k++) c.Bent(CityLooks.Plait, 0.008f, 4, V(0.13f * Mathf.Cos(0.483f * k), 0.01f, 0.13f * Mathf.Sin(0.483f * k)), V(0.17f * Mathf.Cos(0.483f * k), 0.2f, 0.17f * Mathf.Sin(0.483f * k)), V(0.25f * Mathf.Cos(0.483f * k + 0.1f), 0.5f + 0.06f * (k % 3), 0.25f * Mathf.Sin(0.483f * k + 0.1f)));
                    for (int j = 0; j < 6; j++) g.Tube(Enumerable.Range(0, 15).Select(q => V(Mathf.Cos(CapCraft.Round * q / 14f), 0f, Mathf.Sin(CapCraft.Round * q / 14f)) * (0.135f + 0.007f * j) + Vector3.up * (0.02f + 0.03f * j)).ToList(), _ => 0.013f, 4, (_, _) => CityLooks.OldPlait);
                });
                for (int k = 0; k < 7; k++) c.Bent(CityLooks.Plait, 0.007f, 4, V(-0.1f + 0.02f * k, 0.01f + 0.01f * (k % 3), 0.5f), V(0.2f + 0.02f * k, 0.015f, 0.56f + 0.02f * (k % 2)), V(0.42f, 0.012f, 0.63f - 0.01f * k));
                c.Strung(c.OnWall(-0.55f, 1.78f, 0.06f), c.OnWall(0.5f, 1.75f, 0.06f), 9, 0.055f);
                c.Strung(c.OnWall(-0.5f, 1.52f, 0.06f), c.OnWall(0.52f, 1.48f, 0.06f), 8, 0.06f, Shelf);
                c.Strung(c.OnWall(-0.55f, 1.25f, 0.06f), c.OnWall(0.45f, 1.22f, 0.06f), 8, 0.05f, Puff);
                break;
            case CapWork.Ink:
                Bench(c, 1.2f, 0.5f, 0.6f);
                foreach (float x in new[] { -0.55f, 0.18f }) c.Stick(V(x, 0.6f, 0.26f), V(x, 1.1f, 0.26f), 0.017f);
                c.Stick(V(-0.58f, 1.08f, 0.26f), V(0.21f, 1.08f, 0.26f), 0.015f);
                for (int k = 0; k < 4; k++)
                {
                    var p = V(-0.46f + 0.18f * k, 0.9f, 0.26f);
                    c.Rope(p + Vector3.up * 0.18f, p + Vector3.up * 0.09f, 0f, 0.008f, 1);
                    CapGrowth.Cap(g, new CapForm { at = p - Vector3.up * 0.06f, reach = 0.06f, high = 0.15f, inner = 0.008f, droop = 0.05f, number = k, sides = 12, rings = 5, skin = CityLooks.Linen, crown = CityLooks.CapSkin, rim = Dark });
                    c.Bent(Dark, 0.005f, 4, p + V(0.04f, -0.08f, 0f), p + V(0.04f, -0.14f, 0f));
                    c.Bowl(V(-0.46f + 0.18f * k, 0.6f, 0.26f), 0.07f, 0.05f, Tuff, Dark);
                }
                for (int k = 0; k < 6; k++) c.Jar(V(0.3f + 0.1f * (k % 3), 0.6f, 0.16f + 0.13f * (k / 3)), 0.04f, 0.1f, k % 2 == 0 ? Tuff : Dark, Shelf);
                for (int k = 0; k < 6; k++) c.Turned(V(-0.4f + 0.17f * k, 0.004f, 0.56f + 0.08f * c.U()), Dark, 8, (0.02f + 0.035f * c.U(), 0f), (0.001f, 0.001f));
                foreach (float x in new[] { -0.3f, 0.1f, 0.42f }) c.Cloth(c.OnWall(x - 0.13f, 1.8f, 0.04f), c.OnWall(x + 0.13f, 1.8f, 0.04f), 0.42f, CityLooks.Linen, 0.012f);
                break;
            case CapWork.Lanterns:
                Bench(c, 1.2f, 0.5f, 0.6f);
                c.Stick(c.OnWall(-0.62f, 1.82f, 0.2f), c.OnWall(0.6f, 1.82f, 0.2f), 0.02f);
                foreach (float x in new[] { -0.58f, 0.56f }) c.Stick(c.OnWall(x, 1.82f, -0.02f), c.OnWall(x, 1.82f, 0.22f), 0.016f);
                for (int k = 0; k < 6; k++) c.Hung(c.OnWall(-0.5f + 0.2f * k, 1.81f, 0.2f), 0.24f + 0.13f * (k % 3), 0.075f + 0.02f * (k % 2));
                for (int k = 0; k < 4; k++) c.In(V(-0.42f + 0.19f * k, 0.65f, 0.28f + 0.05f * (k % 2)), Quaternion.Euler(30f * k, 40f * k, 160f * (k % 2)), () => CapGrowth.Little(g, Vector3.zero, 0.15f, 0.075f, k, k == 2 ? null : Lantern));
                c.Board(V(0.35f, 0.6f, 0.3f), V(0.52f, 0.606f, 0.33f), Dark);
                c.Basket(V(0.3f, 0f, 0.5f), 0.17f, 0.24f, Lantern, 0.9f);
                c.Light(V(0.3f, 0.42f, 0.52f), 0.16f);
                break;
            case CapWork.Stores:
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
                break;
            case CapWork.Spinning:
                CapGrowth.Boulder(g, V(-0.28f, 0.08f, 0.34f), V(0.22f, 0.1f, 0.16f), 0f, 3, Tuff);
                c.Stick(V(-0.4f, 0.1f, 0.34f), V(-0.32f, 0.72f, 0.34f), 0.018f);
                c.In(V(-0.32f, 0.62f, 0.36f), Quaternion.Euler(90f, 0f, 0f), () =>
                {
                    c.Turned(Vector3.zero, Shelf, 22, (0.27f, -0.02f), (0.285f, 0f), (0.27f, 0.02f), (0.25f, 0f), (0.27f, -0.02f));
                    for (int k = 0; k < 8; k++) c.Stick(Vector3.zero, V(0.26f * Mathf.Cos(0.785f * k), 0f, 0.26f * Mathf.Sin(0.785f * k)), 0.008f);
                });
                c.Stick(V(0.12f, 0f, 0.36f), V(0.1f, 0.92f, 0.32f), 0.014f);
                CapGrowth.Puffball(g, V(0.1f, 0.92f, 0.32f), 0.1f, 4, CityLooks.Linen);
                c.Bent(CityLooks.Linen, 0.004f, 3, V(0.1f, 0.88f, 0.36f), V(-0.06f, 0.6f, 0.4f), V(-0.3f, 0.36f, 0.37f));
                c.Basket(V(0.42f, 0f, 0.36f), 0.18f, 0.2f, CityLooks.Linen, 0.9f);
                foreach (var (p, l) in new[] { (V(0.14f, 0.05f, 0.56f), Dye), (V(0.26f, 0.05f, 0.6f), CityLooks.Woad), (V(-0.02f, 0.045f, 0.58f), CityLooks.Madder) }) CapGrowth.Puffball(g, p, 0.052f, 1, l);
                foreach (float x in new[] { -0.3f, 0f, 0.32f }) c.Skein(c.OnWall(x, 1.62f, 0.03f), 0.42f, c.Any(CityLooks.Linen, Dye, CityLooks.Woad), 0.07f);
                break;
            case CapWork.Smoking:
                c.lit.fire ??= c.World(V(0f, 0.62f, 0.42f));
                c.Board(V(-0.42f, 0f, 0.02f), V(0.42f, 0.42f, 0.6f), WornTuff, Tuff, 0.1f);
                for (int k = 0; k < 6; k++) CapGrowth.Boulder(g, V(-0.2f + 0.08f * k, 0.44f, 0.32f + 0.05f * (k % 2)), V(0.05f, 0.035f, 0.05f), 40f * k, k, k % 2 == 0 ? CityLooks.Ember : CityLooks.Soot);
                c.Light(V(0f, 0.7f, 0.6f), 0.25f, CityLooks.OchreBoard);
                foreach (float s in new[] { -1f, 1f }) c.Stick(V(s * 0.52f, 0f, 0.34f), V(s * 0.46f, 1.3f, 0.3f), 0.022f);
                foreach (float y in new[] { 1.02f, 1.26f }) c.Stick(V(-0.52f, y, 0.3f), V(0.52f, y, 0.3f), 0.014f);
                for (int k = 0; k < 7; k++) c.Eel(V(-0.4f + 0.135f * k, k % 2 == 0 ? 1.26f : 1.02f, 0.31f), V(-0.39f + 0.135f * k, (k % 2 == 0 ? 1.26f : 1.02f) - 0.4f, 0.32f), 0.024f, k % 3 == 0 ? CityLooks.Stockfish : CityLooks.Smoked);
                c.Basket(V(0.52f, 0f, 0.52f), 0.1f, 0.16f, WornShelf);
                break;
            case CapWork.Digging:
                foreach (var (x, look) in new[] { (-0.5f, WornShelf), (-0.34f, Shelf) })
                {
                    var top = c.OnWall(x + 0.03f, 1.55f, 0.04f);
                    c.Stick(V(x, 0.28f, 0.34f), top, 0.018f, look, 6);
                    g.Leaf(4, 4, (i, j) => V(x + (i / 4f - 0.5f) * 0.18f * (1f - 0.4f * Mathf.Pow(1f - j / 4f, 3f)), 0.02f + 0.29f * j / 4f, 0.4f - 0.05f * j / 4f + 0.02f * Mathf.Abs(i - 2f)), CityLooks.Dulled);
                }
                CapGrowth.Boulder(g, V(0.15f, 0.12f, 0.36f), V(0.2f, 0.18f, 0.18f), 0f, 4, Tuff);
                c.Bent(CityLooks.OldLog, 0.075f, 8, V(-0.2f, 0.36f, 0.4f), V(0.05f, 0.38f, 0.36f), V(0.3f, 0.34f, 0.36f), V(0.52f, 0.4f, 0.3f));
                c.Bent(Flesh, 0.05f, 8, V(0.42f, 0.375f, 0.32f), V(0.55f, 0.42f, 0.28f), V(0.6f, 0.5f, 0.24f));
                for (int k = 0; k < 6; k++) c.Bent(CityLooks.OldLog, 0.018f, 5, V(-0.1f + 0.1f * k, 0.36f, 0.4f), V(-0.12f + 0.12f * k, 0.22f, 0.5f), V(-0.16f + 0.14f * k, 0.05f, 0.56f));
                c.Basket(V(0.46f, 0f, 0.52f), 0.12f, 0.2f, CityLooks.OldLog, 0.7f);
                for (int k = 0; k < 4; k++) c.Bundle(c.OnWall(0f + 0.17f * k, 1.7f, 0.08f), 0.36f, CityLooks.OldLog, 5);
                break;
            case CapWork.Rags:
                string[] rags = { CityLooks.Madder, CityLooks.Woad, CityLooks.Linen, WornDye, CityLooks.Cloth, CityLooks.OldPlait, Dye };
                for (int k = 0; k < 26; k++)
                {
                    float a = 2.4f * k, d = 0.3f * Mathf.Sqrt(k / 26f);
                    CapGrowth.Boulder(g, V(-0.25f + d * Mathf.Cos(a), 0.05f + 0.3f * (1f - k / 26f), 0.32f + 0.75f * d * Mathf.Sin(a)), V(0.12f, 0.05f, 0.1f), 70f * k, k, rags[k % 7]);
                }
                for (int k = 0; k < 3; k++) c.Basket(V(0.18f + 0.2f * k, 0f, 0.26f + 0.14f * (k % 2)), 0.11f, 0.18f, rags[k * 2], 0.8f);
                c.Rope(c.OnWall(-0.58f, 1.72f, 0.05f), c.OnWall(0.56f, 1.7f, 0.05f), 0.06f, 0.014f);
                for (int k = 0; k < 7; k++) c.Cloth(c.OnWall(-0.54f + 0.155f * k, 1.7f - 0.05f * Mathf.Sin(0.52f * k), 0.06f), c.OnWall(-0.41f + 0.155f * k, 1.7f - 0.05f * Mathf.Sin(0.52f * k), 0.06f), c.Between(0.25f, 0.55f), rags[(k * 3) % 7], 0.03f);
                break;
            case CapWork.Listening:
                CapGrowth.Boulder(g, V(-0.1f, 0.12f, 0.4f), V(0.19f, 0.2f, 0.18f), 0f, 3, Tuff);
                g.Tube(new[] { V(-0.42f, 1.24f, 0.16f), V(-0.2f, 0.82f, 0.3f), V(0f, 0.52f, 0.38f), V(0.3f, 0.5f, 0.42f), V(0.56f, 0.72f, 0.42f) }, t => 0.02f + 0.2f * Mathf.Pow(t, 2.6f), 16, (_, j) => j == 4 ? CityLooks.CapRim : CityLooks.CapSkin, null, false);
                c.In(V(0.56f, 0.72f, 0.42f), Quaternion.FromToRotation(Vector3.up, V(0.26f, 0.22f, 0f)), () => c.Turned(Vector3.zero, CityLooks.CapGill, 16, (0.22f, 0f), (0.25f, 0.035f), (0.21f, 0.01f), (0.06f, -0.16f), (0.001f, -0.2f)));
                c.Pouffe(V(-0.45f, 0f, 0.5f), 0.19f, WornPuff, 0f);
                for (int k = 0; k < 14; k++) c.Stick(c.OnWall(-0.2f + 0.05f * k, 1.5f, 0.01f), c.OnWall(-0.19f + 0.05f * k, 1.5f + (k % 5 == 4 ? 0.16f : 0.11f), 0.012f), 0.006f, k % 5 == 4 ? CityLooks.Madder : Dark, 4);
                break;
            default:
                for (int k = 0; k < 4; k++)
                {
                    float x = -0.5f + 0.17f * k;
                    var top = c.OnWall(x + 0.02f, 1.86f, 0.04f);
                    c.Stick(V(x, 0f, 0.3f), top, 0.018f, k % 2 == 0 ? Shelf : WornShelf, 6);
                    CapGrowth.Little(g, top - V(0f, 0.02f, 0f), 0.12f, 0.07f, k, k == 0 ? Lantern : null);
                }
                Bench(c, 0.8f, 0.4f, 0.46f);
                c.In(c.OnWall(0.35f, 1.5f, 0.05f), Quaternion.Euler(90f, 0f, 0f), () => c.Turned(Vector3.zero, WornShelf, 20, (0.21f, 0f), (0.21f, 0.03f), (0.17f, 0.03f), (0.17f, 0f)));
                for (int k = 0; k < 7; k++)
                {
                    var h = c.OnWall(0.35f + 0.17f * Mathf.Cos(Mathf.PI * (1f + k / 6f)), 1.5f + 0.17f * Mathf.Sin(Mathf.PI * (1f + k / 6f)), 0.09f);
                    c.Stick(h, h - V(0f, c.Between(0.14f, 0.24f), 0f), 0.009f, k % 2 == 0 ? Dark : CityLooks.Dulled);
                }
                c.Bowl(V(0.1f, 0.46f, 0.24f), 0.1f, 0.07f, Tuff, Moss);
                break;
        }
    }

    static void Bench0(CapCraft c, float x, float deep)
    {
        c.Board(V(x - 0.2f, 0.56f, 0.06f), V(x + 0.2f, 0.62f, 0.06f + deep + 0.12f), WornShelf, Shelf, 0.04f);
        CapGrowth.Boulder(c.g, V(x, 0.1f, 0.3f), V(0.13f, 0.46f, 0.16f), 0f, 2, Tuff);
    }

    public static CapThing Own(CapHousehold h) => new(h.own, 0.62f, 0.5f, h.own is "a rope ladder to nowhere" or "glass floats" ? 1.8f : 0.95f, c =>
    {
        void Plinth(float high) => CapGrowth.Boulder(c.g, V(0f, high * 0.35f, 0.26f), V(0.17f, high * 0.65f, 0.16f), 15f, c.number, Tuff);
        var top = V(0f, 0.42f, 0.26f);
        switch (h.own)
        {
            case "a ship's bell":
                c.Bent(Shelf, 0.026f, 6, V(-0.2f, 0f, 0.22f), V(-0.2f, 0.72f, 0.22f), V(0f, 0.9f, 0.22f), V(0.2f, 0.72f, 0.22f), V(0.2f, 0f, 0.22f));
                c.g.Handled(HandWords.Bell, () =>
                {
                    c.Turned(V(0f, 0.42f, 0.22f), CityLooks.OchreBoard, 16, (0.13f, 0.03f), (0.15f, 0f), (0.11f, 0.12f), (0.085f, 0.28f), (0.04f, 0.33f), (0.001f, 0.34f));
                });
                c.Rope(V(0f, 0.88f, 0.22f), V(0f, 0.75f, 0.22f), 0f, 0.02f, 1);
                c.Rope(V(0f, 0.44f, 0.22f), V(0.02f, 0.26f, 0.24f), 0f, 0.02f, 1);
                break;
            case "a rope ladder to nowhere":
                c.Stick(c.OnWall(0f, 1.68f, -0.04f), c.OnWall(0f, 1.76f, 0.17f), 0.024f);
                CapGrowth.Puffball(c.g, c.OnWall(0f, 1.77f, 0.18f), 0.036f, 3, CityLooks.CapSkin);
                foreach (var (proud, round, drop) in new[] { (0.05f, 0.21f, 0.02f), (0.09f, 0.24f, 0f), (0.13f, 0.2f, 0.03f), (0.16f, 0.23f, 0.01f) })
                    c.g.Tube(Enumerable.Range(0, 17).Select(i => c.OnWall(0.8f * round * Mathf.Sin(CapCraft.Round * i / 16f), 1.7f - drop - 1.25f * round * (1f - Mathf.Cos(CapCraft.Round * i / 16f)), proud + 0.012f * Mathf.Sin(2.3f * i))).ToList(), _ => 0.016f, 5, (_, _) => CityLooks.Rope);
                for (int k = 0; k < 7; k++)
                {
                    float a = CapCraft.Round * (0.24f + 0.09f * k), x = 0.18f * Mathf.Sin(a), y = 1.69f - 0.29f * (1f - Mathf.Cos(a));
                    c.Stick(c.OnWall(x, y, 0.03f), c.OnWall(x + 0.015f * (k % 2), y, 0.2f), 0.014f);
                }
                break;
            case "a boat no longer than a hand":
                Plinth(0.42f);
                c.g.Sheet(10, 3, (i, j) => top + V(Mathf.Cos(CapCraft.Round * i / 10f) * (0.05f + 0.04f * j), 0.02f + 0.02f * j, Mathf.Sin(CapCraft.Round * i / 10f) * (0.012f + 0.01f * j)), (_, _) => CityLooks.CapSkin, true);
                c.Stick(top + V(0f, 0.03f, 0f), top + V(0f, 0.16f, 0f), 0.004f);
                c.g.Leaf(2, 2, (i, j) => top + V(0.045f * i * (1f - 0.5f * j), 0.06f + 0.045f * j, 0.004f), CityLooks.Linen);
                break;
            case "a row of worn scrapers":
                c.Stick(c.OnWall(-0.26f, 1.02f, 0.03f), c.OnWall(0.26f, 1.02f, 0.03f), 0.016f);
                for (int k = 0; k < 5; k++)
                {
                    float x = -0.2f + 0.1f * k, long_ = 0.34f - 0.045f * k;
                    c.Stick(c.OnWall(x, 1.01f, 0.05f), c.OnWall(x, 1.01f - long_, 0.05f), 0.011f);
                    c.Turned(c.OnWall(x, 0.95f - long_, 0.05f), CityLooks.Tarred, 8, (0.03f, 0f), (0.034f, 0.02f), (0.012f, 0.06f));
                }
                break;
            case "a knot nobody can undo":
                Plinth(0.42f);
                c.g.Tube(Enumerable.Range(0, 46).Select(i => { float a = CapCraft.Round * i / 45f; return top + V(0.1f * Mathf.Sin(3f * a) + 0.05f * Mathf.Sin(2f * a), 0.13f + 0.09f * Mathf.Cos(2f * a) + 0.03f * Mathf.Sin(7f * a), 0.08f * Mathf.Cos(3f * a)); }).ToList(), _ => 0.021f, 6, (_, _) => CityLooks.Rope);
                break;
            case "a purple hand on the wall":
                CapGrowth.Puffball(c.g, c.OnWall(0f, 0.86f, 0.004f), 0.05f, 1, CapGrowth.Dye);
                for (int k = 0; k < 5; k++)
                {
                    float a = (k == 0 ? 158f : 118f - 19f * k) * Mathf.Deg2Rad, long_ = k == 0 ? 0.075f : 0.1f - 0.012f * Mathf.Abs(k - 2.4f);
                    c.Stick(c.OnWall(0.035f * Mathf.Cos(a), 0.86f + 0.035f * Mathf.Sin(a), 0.004f), c.OnWall(long_ * Mathf.Cos(a), 0.86f + long_ * Mathf.Sin(a), 0.004f), 0.011f, CapGrowth.Dye);
                }
                break;
            case "a stone with a hole":
                Plinth(0.42f);
                c.g.Tube(Enumerable.Range(0, 15).Select(i => top + V(0.095f * Mathf.Cos(CapCraft.Round * i / 14f), 0.13f + 0.1f * Mathf.Sin(CapCraft.Round * i / 14f), 0f)).ToList(), s => 0.05f + 0.012f * Mathf.Sin(9f * s), 9, (_, _) => Tuff);
                break;
            case "a jar of black spores":
                Plinth(0.42f);
                c.Jar(top, 0.09f, 0.2f, CapGrowth.Puff);
                CapGrowth.Puffball(c.g, top + V(0f, 0.19f, 0f), 0.062f, 2, CityLooks.Soot);
                CapGrowth.Little(c.g, V(0.2f, 0f, 0.3f), 0.16f, 0.07f, c.number);
                break;
            case "a puffball with a face":
                Plinth(0.38f);
                CapGrowth.Puffball(c.g, V(0f, 0.55f, 0.26f), 0.17f, 4, CapGrowth.Puff);
                foreach (float x in new[] { -0.055f, 0.06f }) CapGrowth.Puffball(c.g, V(x, 0.59f, 0.415f), 0.017f, 1, CityLooks.Soot);
                c.Bent(CityLooks.Soot, 0.007f, 5, V(-0.06f, 0.51f, 0.418f), V(0f, 0.485f, 0.43f), V(0.07f, 0.515f, 0.415f));
                break;
            case "a net for catching birds":
                c.Stick(V(-0.2f, 0f, 0.1f), c.OnWall(0.1f, 0.94f, 0.05f), 0.014f);
                c.g.Tube(Enumerable.Range(0, 13).Select(i => c.OnWall(0.1f + 0.15f * Mathf.Cos(CapCraft.Round * i / 12f), 0.78f + 0.13f * Mathf.Sin(CapCraft.Round * i / 12f), 0.06f)).ToList(), _ => 0.009f, 5, (_, _) => Shelf);
                c.Net(c.OnWall(-0.03f, 0.79f, 0.08f), c.OnWall(0.23f, 0.79f, 0.08f), 0.34f, 7, 7, CityLooks.Net);
                break;
            case "a trap for one small eel":
                Plinth(0.42f);
                foreach (float x in new[] { -0.1f, -0.03f, 0.04f, 0.11f }) c.g.Tube(Enumerable.Range(0, 11).Select(i => top + V(x, 0.07f + 0.055f * Mathf.Sin(CapCraft.Round * i / 10f), 0.055f * Mathf.Cos(CapCraft.Round * i / 10f))).ToList(), _ => 0.005f, 4, (_, _) => Shelf);
                for (int k = 0; k < 7; k++) c.Stick(top + V(-0.12f, 0.07f + 0.055f * Mathf.Sin(0.9f * k), 0.055f * Mathf.Cos(0.9f * k)), top + V(0.14f, 0.07f + 0.03f * Mathf.Sin(0.9f * k), 0.03f * Mathf.Cos(0.9f * k)), 0.004f);
                break;
            case "a stick notched by tides":
                c.Stick(V(-0.05f, 0f, 0.14f), c.OnWall(0.05f, 0.93f, 0.04f), 0.02f);
                for (int k = 0; k < 9; k++) c.Stick(Vector3.Lerp(V(-0.05f, 0f, 0.14f), c.OnWall(0.05f, 0.93f, 0.04f), 0.18f + 0.085f * k) + V(-0.026f, 0f, 0.012f), Vector3.Lerp(V(-0.05f, 0f, 0.14f), c.OnWall(0.05f, 0.93f, 0.04f), 0.18f + 0.085f * k) + V(0.026f, 0f, 0.012f), 0.006f, k % 3 == 0 ? CapGrowth.Dye : CityLooks.Soot);
                break;
            case "a first lantern, gone brown":
                c.Stick(c.OnWall(0f, 0.92f, -0.03f), c.OnWall(0f, 0.94f, 0.2f), 0.014f);
                c.Rope(c.OnWall(0f, 0.93f, 0.19f), c.OnWall(0f, 0.8f, 0.19f), 0f, 0.012f, 1);
                c.g.at += c.g.turn * c.OnWall(0f, 0.66f, 0.19f);
                CapGrowth.Cap(c.g, new CapForm { at = Vector3.zero, reach = 0.15f, high = 0.13f, inner = 0.03f, droop = 0.02f, number = c.number, sides = 12, rings = 4, skin = CityLooks.CapBrown, crown = CityLooks.CapBrown, rim = CityLooks.CapFoot });
                break;
            case "a pair of long shears":
                foreach (float s in new[] { -1f, 1f })
                {
                    c.Stick(c.OnWall(0.07f * s, 0.93f, 0.04f), c.OnWall(-0.02f * s, 0.68f, 0.04f), 0.013f, CityLooks.Tarred);
                    c.Stick(c.OnWall(-0.02f * s, 0.68f, 0.045f), c.OnWall(-0.012f * s, 0.4f, 0.045f), 0.009f, CityLooks.Linen);
                }
                c.Stick(c.OnWall(0f, 0.95f, -0.03f), c.OnWall(0f, 0.96f, 0.09f), 0.012f);
                break;
            case "a rope ladder rolled up":
                Plinth(0.4f);
                for (int k = 0; k < 9; k++)
                {
                    float a = 1.05f * k, reach = 0.05f + 0.012f * k;
                    c.Stick(V(-0.19f, 0.54f + reach * Mathf.Sin(a), 0.26f + reach * Mathf.Cos(a)), V(0.19f, 0.54f + reach * Mathf.Sin(a), 0.26f + reach * Mathf.Cos(a)), 0.015f);
                }
                foreach (float s in new[] { -0.14f, 0.14f }) c.In(V(s, 0.54f, 0.26f), Quaternion.Euler(0f, 0f, 90f), () => c.Coil(Vector3.zero, 0.15f, 0.016f, 2));
                break;
            case "a stuffed eel":
                Plinth(0.4f);
                c.Board(V(-0.29f, 0.36f, 0.17f), V(0.29f, 0.4f, 0.35f), WornShelf);
                c.Eel(V(-0.28f, 0.47f, 0.25f), V(0.29f, 0.5f, 0.26f), 0.055f, CityLooks.Tarred);
                CapGrowth.Puffball(c.g, V(0.26f, 0.53f, 0.29f), 0.012f, 1, Lantern);
                break;
            case "glass floats":
                c.Net(c.OnWall(-0.26f, 1.55f, 0.06f), c.OnWall(0.26f, 1.55f, 0.06f), 0.6f, 8, 8, CityLooks.Rope);
                foreach (var (x, y, s, l) in new[] { (-0.1f, 1.02f, 0.11f, CityLooks.MilkPool), (0.09f, 0.98f, 0.09f, CityLooks.Woad), (0.0f, 1.16f, 0.08f, Moss) }) c.g.Handled(HandWords.Float, () => CapGrowth.Puffball(c.g, c.OnWall(x, y, 0.13f), s, 1, l));
                c.Light(c.OnWall(0f, 1.1f, 0.3f), 0.1f, Moss);
                break;
            case "a carved boat":
                Plinth(0.42f);
                c.g.Sheet(12, 4, (i, j) =>
                {
                    float a = CapCraft.Round * i / 12f, v = j / 4f, w = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * 0.5f * Mathf.Clamp01(0.3f + v))), 0.6f);
                    return top + V(Mathf.Cos(a) * 0.25f * w, 0.1f * v + 0.05f * v * Mathf.Pow(Mathf.Cos(a), 4f), Mathf.Sin(a) * 0.075f * w * (1f - 0.5f * Mathf.Pow(Mathf.Cos(a), 4f)));
                }, (_, _) => Shelf, true);
                c.Stick(top + V(0.02f, 0.03f, 0f), top + V(0.02f, 0.46f, 0f), 0.009f);
                c.g.Leaf(5, 5, (i, j) => top + V(0.03f + 0.2f * i / 5f * (1f - 0.8f * j / 5f), 0.14f + 0.28f * j / 5f, 0.04f * Mathf.Sin(Mathf.PI * i / 5f)), CityLooks.Linen);
                break;
            case "a great claw":
                Plinth(0.36f);
                c.g.Tube(new[] { V(-0.2f, 0.36f, 0.26f), V(-0.02f, 0.46f, 0.27f), V(0.14f, 0.66f, 0.26f), V(0.1f, 0.88f, 0.25f) }, t => 0.035f + 0.1f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.15f + 0.8f * t)), 10, (_, _) => CityLooks.Madder);
                c.g.Tube(new[] { V(0.12f, 0.6f, 0.27f), V(0.26f, 0.7f, 0.27f), V(0.24f, 0.88f, 0.26f) }, t => 0.05f * (1.1f - t), 8, (_, _) => CityLooks.CapRim);
                break;
            case "a pair of scales":
                Plinth(0.4f);
                c.Stick(top, top + V(0f, 0.44f, 0f), 0.014f);
                c.Stick(top + V(-0.24f, 0.4f, 0f), top + V(0.24f, 0.44f, 0f), 0.01f);
                foreach (float s in new[] { -1f, 1f })
                {
                    var end = top + V(0.24f * s, 0.42f + 0.02f * s, 0f);
                    foreach (float q in new[] { -0.05f, 0.05f }) c.Rope(end, end + V(q, -0.24f, 0f), 0f, 0.006f, 1);
                    c.Bowl(end - V(0f, 0.27f, 0f), 0.075f, 0.035f, CityLooks.OchreBoard, s < 0f ? Puff : null);
                }
                break;
            case "a worn millstone":
                c.In(V(0f, 0.27f, 0.14f), Quaternion.Euler(78f, 0f, 0f), () => c.Turned(Vector3.zero, WornTuff, 22, (0.05f, 0.09f), (0.26f, 0.09f), (0.28f, 0.05f), (0.27f, 0f), (0.05f, 0f), (0.05f, 0.09f)));
                CapGrowth.Little(c.g, V(0.2f, 0f, 0.36f), 0.14f, 0.05f, 2);
                CapGrowth.Little(c.g, V(0.26f, 0f, 0.4f), 0.09f, 0.035f, 3);
                break;
            case "a mallet on a peg":
                c.Stick(c.OnWall(0f, 1.42f, -0.02f), c.OnWall(0f, 1.46f, 0.12f), 0.018f);
                c.Stick(c.OnWall(0f, 1.5f, 0.07f), c.OnWall(0.03f, 0.98f, 0.07f), 0.018f, WornShelf, 7);
                c.Stick(c.OnWall(-0.15f, 1.5f, 0.09f), c.OnWall(0.15f, 1.5f, 0.09f), 0.065f, CityLooks.OldLog, 10);
                Plinth(0.3f);
                c.Board(V(-0.2f, 0.27f, 0.14f), V(0.2f, 0.31f, 0.4f), Shelf, null, 0.03f);
                for (int k = 0; k < 11; k++) c.Turned(V(-0.16f + 0.032f * k, 0.311f, 0.27f), Dark, 5, (0.006f, 0f), (0.001f, 0.001f));
                break;
            case "a drum":
                c.g.Handled(HandWords.Drum, () =>
                {
                    c.Turned(V(0f, 0f, 0.26f), CityLooks.CapSkin, 18, (0.17f, 0f), (0.21f, 0.2f), (0.18f, 0.44f), (0.19f, 0.46f));
                    c.Turned(V(0f, 0.46f, 0.26f), CityLooks.Linen, 18, (0.19f, 0f), (0.17f, 0.012f), (0.001f, 0.014f));
                    for (int k = 0; k < 9; k++) c.Rope(V(0.19f * Mathf.Cos(0.698f * k), 0.45f, 0.26f + 0.19f * Mathf.Sin(0.698f * k)), V(0.18f * Mathf.Cos(0.698f * k + 0.35f), 0.03f, 0.26f + 0.18f * Mathf.Sin(0.698f * k + 0.35f)), 0f, 0.012f, 1);
                });
                c.Stick(V(-0.1f, 0.49f, 0.2f), V(0.18f, 0.49f, 0.32f), 0.011f);
                break;
            case "a wall of samples":
                for (int k = 0; k < 20; k++)
                {
                    float x = -0.24f + 0.12f * (k % 5), y = 1.62f - 0.17f * (k / 5);
                    c.Cloth(c.OnWall(x - 0.045f, y, 0.02f), c.OnWall(x + 0.045f, y, 0.02f), 0.13f, new[] { Dye, WornDye, CityLooks.Madder, CityLooks.Woad, CityLooks.Linen, Lilac, CityLooks.CapSkin }[(k * 4 + k / 5) % 7], 0.008f);
                }
                Plinth(0.3f);
                c.Bowl(V(0f, 0.29f, 0.26f), 0.14f, 0.09f, Tuff, Dye);
                break;
            case "a coat on a stand":
                c.Stick(V(0f, 0f, 0.26f), V(0f, 1.36f, 0.24f), 0.02f);
                c.Turned(V(0f, 0f, 0.26f), Tuff, 12, (0.16f, 0f), (0.14f, 0.06f), (0.001f, 0.08f));
                c.g.Sheet(18, 7, (i, j) =>
                {
                    float a = CapCraft.Round * i / 18f, v = j / 7f, s = new[] { 0.25f, 0.23f, 0.2f, 0.17f, 0.16f, 0.19f, 0.15f, 0.05f }[j] * (1f + 0.07f * Mathf.Sin(9f * a) * (1f - v));
                    return V(Mathf.Cos(a) * s, 0.3f + 1f * v, 0.25f + Mathf.Sin(a) * s * 0.75f);
                }, (_, j) => j == 0 ? CityLooks.OchreBoard : j is 3 ? Dye : CityLooks.Madder, true);
                foreach (float s in new[] { -1f, 1f }) c.g.Tube(new[] { V(s * 0.12f, 1.14f, 0.25f), V(s * 0.27f, 0.98f, 0.27f), V(s * 0.28f, 0.72f, 0.31f) }, t => 0.055f + 0.02f * t, 8, (_, j) => j == 2 ? CityLooks.OchreBoard : CityLooks.Madder);
                break;
            case "a first cloth":
                c.Stick(c.OnWall(-0.28f, 1.75f, 0.05f), c.OnWall(0.28f, 1.75f, 0.05f), 0.016f);
                c.Cloth(c.OnWall(-0.24f, 1.75f, 0.06f), c.OnWall(0.24f, 1.75f, 0.06f), 1.05f, WornDye, 0.02f);
                c.Cloth(c.OnWall(-0.1f, 1.75f, 0.075f), c.OnWall(0.1f, 1.75f, 0.075f), 1.02f, Dye, 0.02f);
                Plinth(0.2f);
                c.Lit(V(0f, 0.16f, 0.28f), 0.05f, 0.14f);
                break;
            case "a ring of stones":
                c.Turned(V(0f, 0f, 0.26f), Lilac, 20, (0.24f, 0f), (0.24f, 0.05f), (0.22f, 0.05f), (0.21f, 0.035f), (0.001f, 0.04f));
                for (int k = 0; k < 9; k++) CapGrowth.Boulder(c.g, V(0.15f * Mathf.Cos(0.698f * k), 0.07f, 0.26f + 0.15f * Mathf.Sin(0.698f * k)), V(0.03f, 0.05f + 0.02f * c.U(), 0.025f), 40f * k, k, k == 4 ? Dye : Tuff);
                c.Lit(V(0f, 0.04f, 0.26f), 0.06f, 0.2f);
                break;
            case "a snail in a box":
                Plinth(0.36f);
                foreach (var (lo, hi) in new[] { (V(-0.22f, 0.36f, 0.1f), V(0.22f, 0.4f, 0.42f)), (V(-0.22f, 0.36f, 0.1f), V(-0.19f, 0.58f, 0.42f)), (V(0.19f, 0.36f, 0.1f), V(0.22f, 0.58f, 0.42f)), (V(-0.22f, 0.36f, 0.1f), V(0.22f, 0.58f, 0.13f)), (V(-0.22f, 0.36f, 0.39f), V(0.22f, 0.45f, 0.42f)) }) c.Board(lo, hi, Shelf, null, 0.01f);
                CapGrowth.MossTuft(c.g, V(-0.02f, 0.41f, 0.26f), 0.15f);
                c.g.Tube(new[] { V(-0.12f, 0.45f, 0.28f), V(0.03f, 0.44f, 0.28f), V(0.12f, 0.48f, 0.28f), V(0.14f, 0.55f, 0.28f) }, t => 0.04f * (1.2f - 0.5f * t), 8, (_, _) => Flesh);
                CapGrowth.Puffball(c.g, V(-0.03f, 0.53f, 0.27f), 0.085f, 6, CityLooks.CapSkin);
                foreach (float z in new[] { 0.265f, 0.295f }) c.Stick(V(0.14f, 0.57f, z), V(0.17f, 0.64f, z), 0.005f, Flesh);
                break;
            case "a moss garden":
                c.Turned(V(0f, 0f, 0.26f), Tuff, 20, (0.18f, 0f), (0.27f, 0.24f), (0.25f, 0.25f), (0.23f, 0.2f), (0.001f, 0.19f));
                for (int k = 0; k < 11; k++) CapGrowth.Boulder(c.g, V(0.16f * Mathf.Sqrt(k / 11f) * Mathf.Cos(2.4f * k), 0.21f, 0.26f + 0.16f * Mathf.Sqrt(k / 11f) * Mathf.Sin(2.4f * k)), V(0.07f, 0.05f + 0.05f * c.U(), 0.06f), 40f * k, k, Moss);
                for (int k = 0; k < 4; k++) CapGrowth.Little(c.g, V(0.1f * Mathf.Cos(1.7f * k), 0.22f, 0.26f + 0.1f * Mathf.Sin(1.7f * k)), 0.12f + 0.05f * k, 0.045f, k);
                c.Light(V(0f, 0.45f, 0.28f), 0.25f, Moss);
                break;
            case "an iron-bound chest":
                c.Board(V(-0.29f, 0.02f, 0.06f), V(0.29f, 0.32f, 0.44f), CityLooks.OldLog, null, 0.02f);
                c.g.Tube(new[] { V(-0.29f, 0.32f, 0.25f), V(0.29f, 0.32f, 0.25f) }, _ => 0.18f, 14, (_, _) => CityLooks.OldLog);
                foreach (float x in new[] { -0.2f, 0f, 0.2f }) c.g.Tube(new[] { V(x - 0.022f, 0.322f, 0.25f), V(x + 0.022f, 0.322f, 0.25f) }, _ => 0.187f, 14, (_, _) => Dark);
                c.Board(V(-0.035f, 0.2f, 0.43f), V(0.035f, 0.33f, 0.46f), CityLooks.OchreBoard);
                break;
            case "a hanging of days":
                c.Stick(c.OnWall(-0.28f, 1.8f, 0.05f), c.OnWall(0.28f, 1.8f, 0.05f), 0.014f);
                for (int k = 0; k < 42; k++)
                {
                    var p = c.OnWall(-0.24f + 0.08f * (k % 7), 1.68f - 0.13f * (k / 7), 0.04f);
                    c.In(p, Quaternion.Euler(90f, 0f, 0f), () => c.Turned(Vector3.zero, k < 26 ? k % 7 == 6 ? Dye : CityLooks.CapSkin : Puff, 9, (0.028f, -0.008f), (0.03f, 0.004f), (0.001f, 0.008f)));
                }
                for (int k = 0; k < 7; k++) c.Rope(c.OnWall(-0.24f + 0.08f * k, 1.8f, 0.035f), c.OnWall(-0.24f + 0.08f * k, 0.98f, 0.035f), 0f, 0.007f, 1);
                Plinth(0.3f);
                c.Bowl(V(0f, 0.29f, 0.26f), 0.12f, 0.08f, Flesh, CityLooks.CapSkin);
                break;
            case "a small loom for a child":
                foreach (float s in new[] { -0.2f, 0.2f }) c.Stick(V(s, 0f, 0.36f), V(s, 0.75f, 0.18f), 0.017f);
                foreach (float t in new[] { 0.2f, 0.95f }) c.Stick(V(-0.23f, 0.75f * t, 0.36f - 0.18f * t), V(0.23f, 0.75f * t, 0.36f - 0.18f * t), 0.015f);
                for (int k = 0; k < 11; k++) c.Stick(V(-0.15f + 0.03f * k, 0.15f, 0.325f), V(-0.15f + 0.03f * k, 0.71f, 0.19f), 0.003f, CityLooks.Linen, 3);
                c.g.Leaf(4, 4, (i, j) => V(-0.15f + 0.075f * i, 0.16f + 0.06f * j + 0.02f * (i % 2), 0.327f - 0.0145f * j), CityLooks.Madder);
                break;
            case "a giant's puffball":
                CapGrowth.Puffball(c.g, V(0f, 0.17f, 0.26f), 0.24f, 5);
                c.Turned(V(0f, 0f, 0.26f), CityLooks.OldPlait, 16, (0.22f, 0f), (0.25f, 0.05f), (0.2f, 0.08f));
                for (int k = 0; k < 5; k++) c.Turned(V(0.16f * Mathf.Cos(1.2f * k), 0.3f + 0.02f * k, 0.26f + 0.17f * Mathf.Sin(1.2f * k)), CityLooks.CapBrown, 6, (0.02f, 0f), (0.001f, 0.01f));
                break;
            case "a row of small shoes":
                c.Shelves(0f, 0.6f, 0.62f, 0.95f);
                for (int k = 0; k < 8; k++)
                {
                    var p = c.OnWall(-0.22f + 0.13f * (k % 4), k < 4 ? 0.62f : 0.95f, 0.1f);
                    float s = 0.7f + 0.08f * k;
                    foreach (float o in new[] { -0.022f, 0.022f }) CapGrowth.Boulder(c.g, p + V(o * s, 0.02f, 0f), V(0.019f, 0.032f, 0.052f) * s, 0f, k, new[] { Dye, CityLooks.Madder, CityLooks.CapSkin, CityLooks.Woad }[k % 4]);
                }
                c.Sack(V(0f, 0f, 0.24f), 0.3f, CityLooks.Linen);
                break;
            case "an empty cradle":
                foreach (float s in new[] { -0.2f, 0.2f }) c.Bent(Shelf, 0.019f, 6, V(s, 0.08f, 0.06f), V(s, 0.02f, 0.25f), V(s, 0.08f, 0.44f));
                c.g.Sheet(20, 5, (i, j) =>
                {
                    float a = CapCraft.Round * i / 20f;
                    var (s, y) = new[] { (0.55f, 0.06f), (0.95f, 0.2f), (1f, 0.32f), (0.93f, 0.32f), (0.8f, 0.2f), (0f, 0.16f) }[j];
                    return V(Mathf.Cos(a) * 0.29f * s, y + (j is 2 or 3 ? 0.07f * Mathf.Max(0f, -Mathf.Cos(a)) : 0f), 0.25f + Mathf.Sin(a) * 0.17f * s);
                }, (_, j) => j == 2 ? CityLooks.CapRim : Flesh, true);
                CapGrowth.Boulder(c.g, V(0.04f, 0.2f, 0.25f), V(0.2f, 0.05f, 0.11f), 0f, 3, CityLooks.Madder);
                c.Strung(c.OnWall(-0.2f, 1.3f, 0.1f), c.OnWall(0.2f, 1.3f, 0.1f), 5, 0.035f, Dye);
                break;
            case "a globe of cap flesh":
                foreach (float a in new[] { 0.5f, 2.6f, 4.7f }) c.Stick(V(0.18f * Mathf.Cos(a), 0f, 0.26f + 0.18f * Mathf.Sin(a)), V(0.05f * Mathf.Cos(a), 0.4f, 0.26f + 0.05f * Mathf.Sin(a)), 0.018f);
                CapGrowth.Puffball(c.g, V(0f, 0.58f, 0.26f), 0.21f, 1, Flesh);
                c.g.Tube(Enumerable.Range(0, 17).Select(k => V(0.245f * Mathf.Cos(CapCraft.Round * k / 16f), 0.6f + 0.06f * Mathf.Cos(CapCraft.Round * k / 16f), 0.26f + 0.245f * Mathf.Sin(CapCraft.Round * k / 16f))).ToList(), _ => 0.011f, 5, (_, _) => CityLooks.OchreBoard);
                for (int k = 0; k < 9; k++)
                {
                    float a = 2.4f * k, u = -0.1f + 0.1f * k;
                    CapGrowth.Boulder(c.g, V(0.205f * Mathf.Cos(a) * Mathf.Cos(u), 0.59f + 0.18f * Mathf.Sin(u), 0.26f + 0.205f * Mathf.Sin(a) * Mathf.Cos(u)), V(0.035f, 0.03f, 0.03f), 40f * k, k, k % 3 == 0 ? CityLooks.CapSkin : Dye);
                }
                break;
            case "a centipede's leg":
                Plinth(0.3f);
                c.g.Tube(new[] { V(-0.22f, 0.3f, 0.2f), V(-0.1f, 0.8f, 0.18f), V(0.12f, 1f, 0.2f), V(0.24f, 0.62f, 0.3f), V(0.27f, 0.3f, 0.36f) }, t => 0.04f * (1.25f - t), 8, (_, j) => j % 2 == 0 ? CityLooks.CapCrown : Dark);
                break;
            case "a lamp shaped like a cat":
                Plinth(0.3f);
                CapGrowth.Boulder(c.g, V(0f, 0.36f, 0.26f), V(0.13f, 0.19f, 0.1f), 0f, 2, Lantern);
                CapGrowth.Puffball(c.g, V(0f, 0.6f, 0.29f), 0.075f, 2, Lantern);
                foreach (float s in new[] { -0.045f, 0.045f }) c.Turned(V(s, 0.65f, 0.28f), Lantern, 5, (0.025f, 0f), (0.001f, 0.055f));
                c.Bent(Lantern, 0.018f, 6, V(0.1f, 0.33f, 0.2f), V(0.22f, 0.36f, 0.24f), V(0.22f, 0.5f, 0.26f));
                foreach (float s in new[] { -0.026f, 0.026f }) CapGrowth.Puffball(c.g, V(s, 0.62f, 0.355f), 0.01f, 1, Dark);
                c.Light(V(0f, 0.6f, 0.5f), 0.3f);
                break;
            case "a tank with one old eel":
                c.Board(V(-0.29f, 0f, 0.05f), V(0.29f, 0.36f, 0.47f), Tuff, null, 0.06f);
                foreach (var (lo, hi) in new[] { (V(-0.29f, 0.36f, 0.05f), V(0.29f, 0.42f, 0.1f)), (V(-0.29f, 0.36f, 0.42f), V(0.29f, 0.42f, 0.47f)), (V(-0.29f, 0.36f, 0.05f), V(-0.24f, 0.42f, 0.47f)), (V(0.24f, 0.36f, 0.05f), V(0.29f, 0.42f, 0.47f)) }) c.Board(lo, hi, WornTuff);
                c.Board(V(-0.25f, 0.37f, 0.09f), V(0.25f, 0.385f, 0.43f), CityLooks.MilkPool);
                c.Eel(V(-0.2f, 0.385f, 0.2f), V(0.21f, 0.392f, 0.33f), 0.04f, Dark);
                break;
            case "a lantern as tall as a child":
                CapGrowth.Boulder(c.g, V(0f, 0.05f, 0.26f), V(0.19f, 0.12f, 0.18f), 0f, 1, Tuff);
                c.Lit(V(0f, 0.08f, 0.26f), 0.25f, 1.12f);
                break;
            case "a loaf like a queen cap":
                Plinth(0.4f);
                c.g.Tube(new[] { top - V(0f, 0.03f, 0f), top + V(0f, 0.2f, 0f) }, t => 0.07f - 0.015f * t, 10, (_, _) => Puff);
                CapGrowth.Cap(c.g, new CapForm { at = top + V(0f, 0.16f, 0f), reach = 0.23f, high = 0.17f, droop = 0.04f, inner = 0.03f, number = 5, sides = 20, rings = 7, skin = CityLooks.OchreBoard, crown = CityLooks.CapBrown, rim = Puff });
                break;
            case "a blotted screen":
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
                break;
            case "a purple robe":
                c.Cloak(0f, 1.75f, Dye);
                c.Stick(V(0.27f, 0f, 0.4f), c.OnWall(0.24f, 1.75f, 0.05f), 0.016f, CityLooks.OchreBoard);
                Plinth(0.3f);
                c.Turned(V(0f, 0.28f, 0.27f), CityLooks.OchreBoard, 14, (0.11f, 0f), (0.115f, 0.06f), (0.1f, 0.06f), (0.1f, 0.01f));
                break;
            case "a jar of foreign coins":
                Plinth(0.3f);
                c.Jar(V(0f, 0.28f, 0.26f), 0.11f, 0.28f, CityLooks.MilkPool);
                for (int k = 0; k < 16; k++) c.Turned(V(0.18f * Mathf.Sqrt(k / 16f) * Mathf.Cos(2.4f * k), 0.29f + 0.004f * (k % 4), 0.3f + 0.12f * Mathf.Sqrt(k / 16f) * Mathf.Sin(2.4f * k)), k % 3 == 0 ? CityLooks.Dulled : CityLooks.OchreBoard, 8, (0.018f, 0f), (0.018f, 0.004f), (0.001f, 0.0045f));
                break;
            case "a root like a man":
                Plinth(0.2f);
                c.Bent(CityLooks.OldLog, 0.055f, 8, V(0f, 0.36f, 0.26f), V(0.02f, 0.52f, 0.26f), V(0f, 0.72f, 0.25f));
                CapGrowth.Puffball(c.g, V(0f, 0.79f, 0.25f), 0.07f, 3, CityLooks.OldLog);
                foreach (float s in new[] { -1f, 1f })
                {
                    c.Bent(CityLooks.OldLog, 0.026f, 6, V(0f, 0.66f, 0.26f), V(0.15f * s, 0.6f, 0.28f), V(0.2f * s, 0.74f, 0.3f));
                    c.Bent(CityLooks.OldLog, 0.032f, 6, V(0f, 0.42f, 0.26f), V(0.08f * s, 0.28f, 0.28f), V(0.12f * s, 0.13f, 0.3f));
                }
                break;
            case "a second cup":
                c.Shelves(0f, 0.55f, 1.05f);
                foreach (float x in new[] { -0.09f, 0.09f }) c.g.Handled(HandWords.Cup, () => c.Turned(c.OnWall(x, 1.05f, 0.11f), x > 0f ? Dye : Flesh, 10, (0.03f, 0f), (0.042f, 0.07f), (0.036f, 0.07f), (0.001f, 0.015f)));
                c.Lit(c.OnWall(0.2f, 1.05f, 0.1f), 0.035f, 0.13f);
                c.Pouffe(V(0f, 0f, 0.26f), 0.2f, WornPuff, 0f);
                break;
            case "a flag nobody knows":
                c.Stick(c.OnWall(-0.29f, 1.85f, 0.06f), c.OnWall(0.29f, 1.85f, 0.06f), 0.014f);
                c.Cloth(c.OnWall(-0.27f, 1.85f, 0.07f), c.OnWall(0f, 1.85f, 0.07f), 0.62f, CityLooks.Woad, 0.02f);
                c.Cloth(c.OnWall(0f, 1.85f, 0.07f), c.OnWall(0.27f, 1.85f, 0.07f), 0.58f, CityLooks.OchreBoard, 0.02f);
                c.In(c.OnWall(0f, 1.56f, 0.12f), Quaternion.Euler(90f, 0f, 0f), () => c.Turned(Vector3.zero, CityLooks.Madder, 12, (0.1f, 0f), (0.001f, 0.004f)));
                c.Sack(V(0f, 0f, 0.26f), 0.32f, CityLooks.OldPlait);
                break;
            case "a smoked glass":
                Plinth(0.34f);
                c.In(V(0f, 0.6f, 0.25f), Quaternion.Euler(82f, 0f, 0f), () =>
                {
                    c.Turned(Vector3.zero, CityLooks.OldLog, 18, (0.2f, -0.02f), (0.22f, 0f), (0.2f, 0.02f), (0.17f, 0f));
                    c.Turned(Vector3.zero, CityLooks.Slate, 18, (0.18f, 0.004f), (0.001f, 0.008f));
                });
                break;
            case "a game half played":
                Plinth(0.26f);
                c.Board(V(-0.2f, 0.25f, 0.08f), V(0.2f, 0.28f, 0.46f), Shelf, WornShelf);
                for (int k = 0; k < 19; k++) CapGrowth.Puffball(c.g, V(-0.16f + 0.08f * (k * 7 % 5), 0.287f, 0.11f + 0.08f * (k * 3 % 4) + 0.01f), 0.021f, k, k % 2 == 0 ? Puff : Dye);
                break;
            case "a tame beetle's cage":
                Plinth(0.3f);
                for (int k = 0; k < 12; k++) c.Bent(CityLooks.Plait, 0.006f, 4, V(0.15f * Mathf.Cos(0.5236f * k), 0.3f, 0.26f + 0.15f * Mathf.Sin(0.5236f * k)), V(0.16f * Mathf.Cos(0.5236f * k), 0.5f, 0.26f + 0.16f * Mathf.Sin(0.5236f * k)), V(0f, 0.68f, 0.26f));
                c.Turned(V(0f, 0.29f, 0.26f), CityLooks.OldPlait, 14, (0.16f, 0f), (0.16f, 0.02f), (0.001f, 0.022f));
                CapGrowth.Boulder(c.g, V(0.02f, 0.34f, 0.27f), V(0.06f, 0.05f, 0.04f), 20f, 2, Moss);
                for (int k = 0; k < 3; k++)
                    foreach (float s in new[] { -1f, 1f }) c.Stick(V(-0.02f + 0.035f * k, 0.335f, 0.27f), V(-0.025f + 0.04f * k, 0.31f, 0.27f + 0.07f * s), 0.004f, Dark, 3);
                c.Light(V(0f, 0.5f, 0.3f), 0.1f, Moss);
                break;
            case "a carved stool":
                CapTable(c, V(0f, 0f, 0.26f), 0.2f, 0.44f);
                for (int k = 0; k < 9; k++) c.Bent(Dye, 0.007f, 4, V(0.1f * Mathf.Cos(0.698f * k), 0.446f, 0.26f + 0.1f * Mathf.Sin(0.698f * k)), V(0.15f * Mathf.Cos(0.698f * k + 0.2f), 0.447f, 0.26f + 0.15f * Mathf.Sin(0.698f * k + 0.2f)));
                c.Seat(V(0f, 0.45f, 0.26f), 0f);
                break;
            case "a string of shells":
                c.g.Handled(HandWords.ShellString, () =>
                {
                    foreach (float x in new[] { -0.2f, 0f, 0.2f })
                    {
                        c.Rope(c.OnWall(x, 1.85f, 0.06f), c.OnWall(x, 0.9f, 0.06f), 0f, 0.008f, 1);
                        for (int k = 0; k < 7; k++) CapGrowth.Boulder(c.g, c.OnWall(x + 0.01f * (k % 2), 1.72f - 0.125f * k, 0.07f), V(0.04f, 0.028f, 0.02f), 50f * k, k, c.Any(Lilac, Puff, CityLooks.CapRim));
                    }
                });
                c.Basket(V(0f, 0f, 0.26f), 0.16f, 0.14f, Lilac, 0.6f);
                break;
            case "a hull no longer than a hand":
                c.Shelves(0f, 0.6f, 0.7f, 1.1f);
                for (int k = 0; k < 5; k++)
                {
                    var p = c.OnWall(-0.2f + 0.1f * k, k % 2 == 0 ? 0.7f : 1.1f, 0.1f);
                    CapGrowth.Boulder(c.g, p + V(0f, 0.03f, 0f), V(0.028f, 0.03f, 0.075f), 90f + 20f * (k - 2), k, k == 2 ? CityLooks.CapSkin : Shelf);
                    c.Stick(p + V(0f, 0.05f, 0f), p + V(0f, 0.17f, 0f), 0.005f);
                }
                Plinth(0.3f);
                break;
            case "a barnacle as big as a head":
                Plinth(0.42f);
                c.Turned(top, CityLooks.Limewash, 13, (0.21f, 0f), (0.17f, 0.12f), (0.1f, 0.27f), (0.07f, 0.26f), (0.05f, 0.12f), (0.001f, 0.1f));
                for (int k = 0; k < 4; k++) c.Turned(top + V(0.17f * Mathf.Cos(1.4f * k + 0.6f), 0f, 0.13f * Mathf.Sin(1.4f * k + 0.6f)), CityLooks.OldLimewash, 9, (0.06f, 0f), (0.03f, 0.08f), (0.015f, 0.05f), (0.001f, 0.04f));
                break;
            case "a knot board":
                c.Board(c.OnWall(-0.28f, 0.85f, 0f), c.OnWall(0.28f, 1.75f, 0.04f), WornShelf);
                for (int k = 0; k < 9; k++)
                {
                    var p = c.OnWall(-0.18f + 0.18f * (k % 3), 1.6f - 0.27f * (k / 3), 0.06f);
                    c.Rope(p + V(-0.06f, 0.05f, 0f), p + V(0.05f, -0.05f, 0.012f), 0.02f, 0.016f, 4);
                    c.Rope(p + V(0.06f, 0.05f, 0.01f), p + V(-0.05f, -0.05f, 0f), k % 2 == 0 ? 0.05f : -0.01f, 0.016f, 4);
                }
                Plinth(0.22f);
                c.Coil(V(0f, 0.24f, 0.26f), 0.15f);
                break;
            case "three small purple hands":
                c.Cloth(c.OnWall(-0.26f, 1.65f, 0.03f), c.OnWall(0.26f, 1.65f, 0.03f), 0.75f, CityLooks.Linen, 0.006f);
                for (int k = 0; k < 3; k++)
                {
                    float s = 0.7f + 0.2f * k;
                    var p = c.OnWall(-0.16f + 0.16f * k, 1.22f + 0.07f * (k % 2), 0.055f);
                    CapGrowth.Boulder(c.g, p, V(0.035f, 0.04f, 0.006f) * s, 0f, k, Dye);
                    for (int f = 0; f < 5; f++) c.Stick(p, p + V(0.075f * Mathf.Cos(0.35f + 0.55f * f), 0.085f * Mathf.Sin(0.35f + 0.55f * f), 0f) * s, 0.008f * s, Dye);
                }
                Plinth(0.28f);
                c.Bowl(V(0f, 0.27f, 0.26f), 0.13f, 0.09f, Tuff, Dye);
                break;
            case "a standing stone in little":
                Plinth(0.26f);
                c.Turned(V(0f, 0.24f, 0.26f), Lilac, 18, (0.23f, 0f), (0.23f, 0.03f), (0.001f, 0.035f));
                for (int k = 0; k < 7; k++) CapGrowth.Boulder(c.g, V(0.17f * Mathf.Cos(0.62f * k), 0.33f, 0.26f + 0.17f * Mathf.Sin(0.62f * k)), V(0.028f, 0.07f, 0.022f), 60f * k, k, Tuff);
                CapGrowth.Boulder(c.g, V(-0.05f, 0.42f, 0.2f), V(0.055f, 0.2f, 0.045f), 12f, 9, Tuff);
                CapGrowth.MossTuft(c.g, V(-0.05f, 0.29f, 0.24f), 0.07f);
                break;
            case "a print of every cap":
                for (int k = 0; k < 9; k++)
                {
                    int q = k;
                    var p = c.OnWall(-0.19f + 0.19f * (k % 3), 1.65f - 0.27f * (k / 3), 0.02f);
                    c.Board(p + V(-0.085f, -0.12f, -0.012f), p + V(0.085f, 0.12f, 0.004f), k % 2 == 0 ? CityLooks.Linen : Puff);
                    c.In(p + V(0f, 0f, 0.012f), Quaternion.Euler(90f, 0f, 0f), () => c.Turned(Vector3.zero, new[] { Dark, CityLooks.CapSkin, Dye, CityLooks.CapBrown }[q % 4], 14, (0.04f + 0.004f * q, 0f), (0.001f, 0.003f)));
                }
                Plinth(0.3f);
                c.Jar(V(0f, 0.28f, 0.26f), 0.09f, 0.16f, Tuff, Shelf);
                break;
            case "a scarecrow's coat":
                c.Stick(V(0f, 0f, 0.26f), V(0f, 1.5f, 0.22f), 0.022f, CityLooks.OldLog);
                c.Stick(V(-0.29f, 1.18f, 0.24f), V(0.29f, 1.22f, 0.24f), 0.018f, CityLooks.OldLog);
                c.Cloth(V(-0.27f, 1.2f, 0.27f), V(0.27f, 1.22f, 0.27f), 0.72f, CityLooks.OldPlait, 0.05f);
                c.Cloth(V(-0.2f, 0.95f, 0.3f), V(-0.02f, 0.95f, 0.3f), 0.18f, CityLooks.Madder, 0.01f);
                c.Cloth(V(0.05f, 0.75f, 0.3f), V(0.2f, 0.75f, 0.3f), 0.16f, CityLooks.Woad, 0.01f);
                CapGrowth.Puffball(c.g, V(0f, 1.45f, 0.24f), 0.12f, 4);
                Plinth(0.14f);
                break;
            case "a bottle with a note in it":
                c.Shelves(0f, 0.6f, 1.1f);
                c.Turned(c.OnWall(0f, 1.1f, 0.11f), CityLooks.MilkPool, 14, (0.055f, 0f), (0.065f, 0.03f), (0.062f, 0.16f), (0.022f, 0.22f), (0.022f, 0.28f), (0.001f, 0.28f));
                c.Stick(c.OnWall(-0.02f, 1.12f, 0.11f), c.OnWall(0.025f, 1.25f, 0.11f), 0.018f, CityLooks.Linen, 7);
                c.Stick(c.OnWall(0f, 1.36f, 0.11f), c.OnWall(0f, 1.41f, 0.11f), 0.016f, CityLooks.OldLog, 7);
                c.Net(c.OnWall(-0.28f, 0.9f, 0.05f), c.OnWall(0.28f, 0.9f, 0.05f), 0.4f, 8, 6, CityLooks.Rope);
                Plinth(0.24f);
                break;
            case "a trap for a giant":
                for (int k = 0; k < 14; k++)
                {
                    float a = CapCraft.Round * k / 14f;
                    c.Bent(CityLooks.OldPlait, 0.011f, 4, V(0.2f * Mathf.Cos(a), 0.02f, 0.26f + 0.18f * Mathf.Sin(a)), V(0.26f * Mathf.Cos(a), 0.5f, 0.26f + 0.2f * Mathf.Sin(a)), V(0.12f * Mathf.Cos(a), 1.1f, 0.26f + 0.1f * Mathf.Sin(a)));
                }
                foreach (var (y, s) in new[] { (0.06f, 0.2f), (0.3f, 0.25f), (0.55f, 0.255f), (0.8f, 0.21f), (1.05f, 0.13f) }) c.Turned(V(0f, y, 0.26f), CityLooks.Plait, 16, (s, 0f), (s + 0.012f, 0.012f), (s, 0.024f));
                break;
            case "a post notched by the tide":
                CapGrowth.Boulder(c.g, V(0f, 0.05f, 0.26f), V(0.2f, 0.12f, 0.18f), 0f, 3, Tuff);
                c.Stick(V(0f, 0.05f, 0.26f), V(0f, 1.6f, 0.24f), 0.07f, CityLooks.OldLog, 9);
                for (int k = 0; k < 15; k++) c.Stick(V(-0.06f, 0.35f + 0.08f * k, 0.32f), V(0.02f + 0.02f * (k * 5 % 4), 0.35f + 0.08f * k, 0.325f), 0.006f, k == 13 ? CityLooks.Madder : Puff, 4);
                break;
            case "a street of little lanterns":
                c.Shelves(0f, 0.62f, 0.75f, 1.25f);
                for (int k = 0; k < 8; k++) c.Lit(c.OnWall(-0.22f + 0.145f * (k % 4), k < 4 ? 0.75f : 1.25f, 0.1f), 0.03f + 0.006f * (k * 3 % 4), 0.11f + 0.02f * (k % 3));
                c.Basket(V(0f, 0f, 0.26f), 0.18f, 0.2f, CityLooks.CapRim, 0.6f);
                break;
            case "a moth on a pin":
                c.Board(c.OnWall(-0.24f, 1.1f, 0f), c.OnWall(0.24f, 1.6f, 0.03f), WornShelf);
                foreach (float s in new[] { -1f, 1f })
                {
                    c.g.Leaf(4, 3, (i, j) => c.OnWall(s * 0.2f * i / 4f, 1.36f + 0.14f * i / 4f - 0.05f * j * (0.6f + i / 8f), 0.045f + 0.01f * i / 4f), Puff);
                    c.g.Leaf(3, 3, (i, j) => c.OnWall(s * 0.13f * i / 3f, 1.33f - 0.05f * i / 3f - 0.05f * j, 0.042f), CityLooks.CapRim);
                }
                c.Stick(c.OnWall(0f, 1.25f, 0.05f), c.OnWall(0f, 1.42f, 0.05f), 0.016f, Dark, 7);
                Plinth(0.32f);
                c.Lit(V(0f, 0.3f, 0.26f), 0.06f, 0.18f);
                break;
            default:
                c.Shelves(0f, 0.6f, 1.2f);
                for (int k = 0; k < 5; k++)
                {
                    var p = c.OnWall(-0.2f + 0.1f * k, 1.2f, 0.12f);
                    c.Bent(k % 2 == 0 ? CityLooks.OldLog : Shelf, 0.009f, 5, p + V(0f, 0.2f, -0.02f), p + V(0f, 0.05f, 0f), p + V(0f, 0.02f, 0.05f));
                    c.Turned(p + V(0f, 0.015f, 0.055f), k % 2 == 0 ? CityLooks.OldLog : Shelf, 8, (0.014f, 0f), (0.024f, 0.045f), (0.018f, 0.045f), (0.001f, 0.02f));
                }
                Plinth(0.4f);
                c.Jar(V(0f, 0.38f, 0.26f), 0.08f, 0.16f, Tuff, Shelf);
                break;
        }
    });
}
