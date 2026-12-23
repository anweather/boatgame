using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The insides of the cap landing's inn and lantern works (docs/design/studies/city-from-ground/quarters/cap/inside/): the inn's room round its tuff stem, to be glad of after a storm (the great stove with wet cloaks and boots before it, the long tables, the counter and its kegs, the keepers' bed behind their curtain) and the sleeping room up in its cap; the works at work (lantern caps growing in their beds, mash in the vat, the trimming bench, caps hung to ripen, crates packed for the quay).
public static class CapInside
{
    const float Front = -Mathf.PI * 0.5f, Round = 2f * Mathf.PI;
    const string Flesh = CapCraft.Flesh, Shelf = CapCraft.Shelf, Puff = CapCraft.Puff, Moss = CapCraft.Moss, Tuff = CapCraft.Tuff, Dye = CapCraft.Dye, Lantern = CapCraft.Lantern, WornTuff = CapCraft.WornTuff, WornShelf = CapCraft.WornShelf;

    public const float InnHearth = 2.02f;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static CapThing GreatStove() => new("the great stove", 1.7f, 1f, 2.4f, c =>
    {
        c.Board(V(-0.85f, 0f, 0f), V(0.85f, 0.08f, 1f), WornTuff, null, 0.1f);
        foreach (float s in new[] { -1f, 1f }) CapGrowth.Boulder(c.g, V(s * 0.62f, 0.3f, 0.3f), V(0.24f, 0.85f, 0.28f), 0f, 3, Tuff);
        c.Board(V(-0.62f, 0.08f, 0f), V(0.62f, 1.6f, 0.12f), WornTuff);
        c.Board(V(-0.75f, 1.12f, 0.03f), V(0.75f, 1.26f, 0.66f), Tuff, null, 0.08f);
        c.g.Tube(new[] { V(0f, 1.24f, 0.3f), V(0f, 1.6f, 0.27f), V(0f, 2.1f, 0.2f), V(0f, 2.6f, 0.02f), V(0f, 2.9f, -0.4f) }, t => 0.42f - 0.24f * Mathf.Min(1f, 2f * t), 14, (_, j) => j % 2 == 0 ? Tuff : WornTuff);
        c.Board(V(-0.38f, 0.08f, 0.14f), V(0.38f, 0.2f, 0.62f), CityLooks.Soot, null, 0.05f);
        for (int k = 0; k < 17; k++)
        {
            float a = 2.4f * k, d = 0.27f * Mathf.Sqrt(k / 17f);
            CapGrowth.Boulder(c.g, V(Mathf.Cos(a) * d * 1.2f, 0.24f + 0.09f * (1f - k / 17f), 0.38f + Mathf.Sin(a) * d * 0.7f), V(0.075f, 0.055f, 0.06f), 70f * k, k, k % 4 == 3 ? CityLooks.Soot : k % 2 == 0 ? CityLooks.Ember : CityLooks.RedBoard);
        }
        for (int k = 0; k < 5; k++) c.g.Tube(new[] { V(-0.16f + 0.08f * k, 0.3f, 0.38f), V(-0.14f + 0.075f * k + 0.03f * (k % 2), 0.46f, 0.38f), V(-0.1f + 0.05f * k, 0.6f + 0.08f * (k % 2), 0.38f) }, t => 0.045f * (1.04f - t), 6, (_, _) => k % 2 == 0 ? CityLooks.Ember : CityLooks.OchreBoard);
        c.lit.fire = c.World(V(0f, 0.75f, 1.15f));
        c.Light(V(0f, 0.8f, 1.15f), 0.6f, CityLooks.OchreBoard);
        c.Bent(CityLooks.Tarred, 0.013f, 5, V(0f, 1.12f, 0.42f), V(0f, 0.92f, 0.42f));
        c.Turned(V(0f, 0.6f, 0.42f), CityLooks.Soot, 14, (0.13f, 0f), (0.22f, 0.08f), (0.24f, 0.2f), (0.2f, 0.28f), (0.23f, 0.3f), (0.17f, 0.26f), (0.001f, 0.24f));
        for (int k = 0; k < 5; k++) c.Jar(V(-0.6f + 0.3f * k, 1.26f, 0.3f + 0.08f * (k % 2)), 0.07f, 0.2f, c.Any(Tuff, Flesh, WornTuff), k % 2 == 0 ? Shelf : null);
        for (int k = 0; k < 3; k++)
            foreach (float s in new[] { -0.05f, 0.05f }) CapGrowth.Boulder(c.g, V(-0.6f + 0.2f * k + s, 0.12f, 0.82f), V(0.04f, 0.07f, 0.1f), 10f * k, k, k == 1 ? CityLooks.CapBrown : CityLooks.OldLog);
        foreach (float s in new[] { -1f, 1f }) c.Stick(c.OnWall(s * 0.95f, 1.95f, -0.02f), c.OnWall(s * 0.95f, 1.95f, 0.6f), 0.02f);
    });

    static CapThing WetCloaks() => new("wet cloaks on a line", 0.9f, 0.3f, 1.9f, c =>
    {
        c.Cloak(-0.28f, 1.75f, CityLooks.Woad);
        c.Cloak(0f, 1.7f, CityLooks.Tarred);
        c.Cloak(0.28f, 1.76f, CityLooks.Madder);
        for (int k = 0; k < 4; k++) c.Turned(V(-0.3f + 0.2f * k, 0.004f, 0.16f), CityLooks.MilkPool, 9, (0.07f + 0.04f * c.U(), 0f), (0.001f, 0.002f));
    });

    static CapThing Counter() => new("the counter and its kegs", 1.7f, 1f, 1.7f, c =>
    {
        c.g.Sheet(20, 2, (i, j) => V(-0.82f + 1.64f * i / 20f, j == 0 ? 0f : j == 1 ? 0.8f : 0.94f, 0.78f + (j == 2 ? 0.14f : 0f) + 0.1f * Mathf.Sin(Mathf.PI * i / 20f)), (i, j) => j == 1 ? Puff : i / 2 % 2 == 0 ? Shelf : WornShelf);
        c.g.Sheet(20, 1, (i, j) => V(-0.82f + 1.64f * i / 20f, 0.94f, (j == 0 ? 0.92f : 0.5f) + 0.1f * Mathf.Sin(Mathf.PI * i / 20f)), (_, _) => Shelf);
        c.g.Sheet(20, 1, (i, j) => V(-0.82f + 1.64f * i / 20f, j == 0 ? 0.94f : 0f, 0.5f + 0.1f * Mathf.Sin(Mathf.PI * i / 20f)), (_, _) => WornShelf);
        for (int k = 0; k < 4; k++)
        {
            var p = V(-0.6f + 0.4f * k, k % 2 == 0 ? 0.36f : 0.36f, 0.22f);
            c.g.Tube(new[] { p - V(0f, 0f, 0.2f), p - V(0f, 0f, 0.1f), p + V(0f, 0f, 0.08f), p + V(0f, 0f, 0.2f) }, t => 0.15f + 0.035f * Mathf.Sin(Mathf.PI * t), 14, (_, j) => j == 2 ? CityLooks.OldLog : WornShelf);
        }
        c.Shelves(0f, 1.6f, 0.98f, 1.32f, 1.66f);
        c.Clutter(0f, 1.5f, 0.98f, 9);
        for (int k = 0; k < 10; k++) c.Turned(c.OnWall(-0.7f + 0.155f * k, 1.32f, 0.1f), c.Any(Flesh, Tuff, Puff), 9, (0.035f, 0f), (0.045f, 0.08f), (0.038f, 0.08f), (0.001f, 0.02f));
        c.Clutter(0f, 1.5f, 1.66f, 9);
        for (int k = 0; k < 4; k++) c.Turned(V(-0.55f + 0.33f * k, 0.94f, 0.8f), k == 1 ? Dye : Flesh, 9, (0.035f, 0f), (0.048f, 0.09f), (0.04f, 0.09f), (0.001f, 0.03f));
        c.Jar(V(0.62f, 0.94f, 0.72f), 0.09f, 0.25f, Tuff);
        c.Loaf(V(-0.7f, 0.94f, 0.68f), 0.11f);
        c.MossJar(V(0.28f, 0.94f, 0.66f), 0.05f, 0.15f);
    });

    static CapThing KeepersBed() => new("a bed for two", 1.96f, 1.24f, 1f, c =>
    {
        c.Bed(0f, 0.62f, 1.88f, 1.12f, CityLooks.Madder, 2, "bed");
        foreach (float s in new[] { -1f, 1f }) c.Stick(V(s * 0.95f, 0f, 1.2f), V(s * 0.95f, 2.2f, 1.2f), 0.026f);
        c.Stick(V(-0.97f, 2.18f, 1.2f), V(0.97f, 2.18f, 1.2f), 0.02f);
        c.Cloth(V(-0.93f, 2.17f, 1.2f), V(-0.45f, 2.17f, 1.2f), 2f, Dye, 0.07f);
        c.Cloth(V(0.72f, 2.17f, 1.2f), V(0.93f, 2.17f, 1.2f), 2f, Dye, 0.07f);
        c.Hanging(0f, 1.5f, 1.9f, 0.95f, CityLooks.Woad);
    });

    static CapThing LongTable(int number) => new("a table and stools", 1.42f, 0.98f, 0.74f, c =>
    {
        foreach (float s in new[] { -0.4f, 0.4f }) c.g.Tube(new[] { V(s, 0f, 0.49f), V(s, 0.36f, 0.49f), V(s, 0.66f, 0.49f) }, t => 0.11f - 0.05f * Mathf.Sin(Mathf.PI * t), 10, (_, _) => Flesh);
        c.g.Sheet(28, 4, (i, j) =>
        {
            float a = Round * i / 28f, w = 1f + 0.025f * CapGrowth.Wave(a, c.number, 3, 7);
            var (s, y) = new[] { (0.9f, 0.62f), (1f, 0.66f), (0.98f, 0.69f), (0.5f, 0.69f), (0f, 0.69f) }[j];
            return V(Mathf.Cos(a) * 0.68f * s * w, y, 0.49f + Mathf.Sin(a) * 0.28f * s * w);
        }, (i, j) => j < 2 ? CityLooks.CapSkin : (i / 3) % 2 == 0 ? Shelf : WornShelf, true);
        foreach (var (x, z, f) in new[] { (-0.34f, 0.12f, 0f), (0.3f, 0.12f, 0f), (-0.3f, 0.86f, 180f), (0.36f, 0.86f, 180f) }) c.Pouffe(V(x, 0f, z), 0.17f, x < 0f ? Puff : CapCraft.WornPuff, f);
        for (int k = 0; k < 4; k++) c.Bowl(V(-0.42f + 0.28f * k, 0.69f, 0.42f + 0.14f * (k % 2)), 0.075f, 0.05f, Flesh, k == number ? null : CityLooks.CapSkin);
        for (int k = 0; k < 4; k++) c.Turned(V(-0.3f + 0.24f * k, 0.69f, 0.56f - 0.12f * (k % 2)), k == 2 ? Dye : Puff, 8, (0.03f, 0f), (0.04f, 0.08f), (0.034f, 0.08f), (0.001f, 0.02f));
        c.Loaf(V(0.02f, 0.69f, 0.49f), 0.1f);
        if (number == 1) for (int k = 0; k < 9; k++) CapGrowth.Puffball(c.g, V(0.4f + 0.045f * (k % 3), 0.705f, 0.44f + 0.045f * (k / 3)), 0.015f, k, k % 2 == 0 ? Dye : Puff);
        c.Hung(V(0f, 3.2f, 0.49f), 1.5f, 0.19f, number == 0);
    });

    public static CapRoom InnRoom(Grown g, KitRecipe r, KitStorey lit, WallForm w, float x, float plane, float wide, int hinge, IEnumerable<float> windows, int seed)
    {
        var room = new CapRoom(w, CapLandingKit.FloorTop, new Vector2(x, plane + KitRecipe.Body + 0.62f * wide + 0.05f));
        CapHomes.Doorway(room, x, plane, wide, hinge);
        foreach (float a in windows) room.Window(a, 0.34f);
        var stem = new Vector2(w.at.x, w.at.z + 0.25f);
        room.Keep(stem, Vector2.right, 0.34f, 0.34f);
        room.Lay(GreatStove(), InnHearth);
        room.Lay(Counter(), 0.42f, false);
        room.Lay(KeepersBed(), 2.95f);
        room.Lay(LongTable(0), -0.7f, false);
        room.Lay(LongTable(1), Front - 0.9f, false);
        room.Lay(CapThings.Water(), 1.15f, true, false);
        room.Lay(WetCloaks(), 2.6f, false, false);
        CapHomes.Decked(g, room, null, CapGrowth.Lilac, CapGrowth.Tuff, 0f);
        var c = CapHomes.Draw(g, r, room, lit, seed);
        g.within = true;
        g.at = new Vector3(stem.x, 0f, stem.y);
        g.Tube(new[] { V(0f, 0f, 0f), V(0.02f, 0.4f, 0f), V(0f, 1.6f, 0f), V(0.03f, 2.7f, 0f), V(0f, 3.4f, 0f) }, t => 0.36f - 0.14f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 1.1f)), 16, (_, j) => j % 2 == 0 ? Tuff : WornTuff);
        for (int k = 0; k < 40; k++)
        {
            float a = 2.4f * k, y = 0.85f + 0.028f * k;
            c.g.turn = Quaternion.Euler(0f, a * Mathf.Rad2Deg, 0f);
            c.Stick(V(0f, y, 0.22f), V(0.03f, y + 0.05f, 0.25f), 0.006f, k % 5 == 0 ? Dye : CityLooks.Tarred, 4);
        }
        for (int k = 0; k < 4; k++)
        {
            g.turn = Quaternion.Euler(0f, 90f * k + 20f, 0f);
            c.Stick(V(0f, 1.95f, 0.18f), V(0f, 2.02f, 0.36f), 0.017f);
            if (k % 2 == 0) c.Turned(V(0f, 1.86f, 0.33f), k == 0 ? CityLooks.Plait : CityLooks.OldPlait, 12, (0.17f, 0f), (0.165f, 0.012f), (0.08f, 0.03f), (0.07f, 0.1f), (0.001f, 0.12f));
            else c.Hung(V(0f, 2.02f, 0.35f), 0.2f, 0.1f);
        }
        (g.at, g.turn) = (Vector3.zero, Quaternion.identity);
        for (int k = 0; k < 9; k++)
        {
            float a = 0.7f * k;
            var p = CapGrowth.OnWall(w, a, 2.72f, -w.thick - 0.34f);
            c.number = seed + k;
            c.Bundle(p + Vector3.up * 0.25f, 0.42f, k % 3 == 0 ? CityLooks.OldPlait : Shelf, 6);
        }
        c.Mat(new Vector3(stem.x, room.floor + 0.002f, stem.y - 1f), 0.75f, 0.5f, CityLooks.OldPlait, Dye);
        g.within = false;
        CapHomes.Litter(c, room, seed + 5, false, 6);
        return room;
    }

    public static CapRoom Sleeping(Grown g, KitRecipe r, KitStorey lit, WallForm w, float floor, int seed)
    {
        var door = CapGrowth.OnWall(w, 0.1f, floor + 0.4f, -w.thick - 0.36f);
        var room = new CapRoom(w, floor, new Vector2(door.x, door.z));
        room.Use("the door", new Vector2(door.x, door.z));
        room.Leave(new Vector2(door.x, door.z), new Vector2(0f, 1f), 0.55f, 0.5f);
        foreach (float a in new[] { -2.3f, -1.57f, -0.85f, 1.3f, 2.3f }) room.Window(a, 0.32f);
        room.Lay(CapThings.Single(Dye), 1.35f);
        room.Lay(CapThings.Single(CityLooks.Woad), 2.75f);
        room.Lay(CapThings.Single(CityLooks.Madder), -2.2f);
        room.Lay(CapThings.Child(CityLooks.Plait), -1.05f, true, false);
        room.Lay(CapThings.Wash(), 3.6f, true, false);
        room.Lay(CapThings.Hooks(2, CityLooks.Tarred, CityLooks.Linen), 0.5f, false, false);
        CapHomes.Decked(g, room, null, Shelf, WornShelf, 0.09f);
        var c = CapHomes.Draw(g, r, room, lit, seed);
        g.within = true;
        c.Hung(new Vector3(w.at.x, floor + 2.75f, w.at.z), 0.72f, 0.2f, true);
        foreach (float s in new[] { -1f, 1f }) c.Light(new Vector3(w.at.x + s, floor + 1.7f, w.at.z), 0.6f);
        c.Mat(new Vector3(w.at.x, floor + 0.002f, w.at.z), 0.8f, 0.7f, CityLooks.Plait, Dye);
        var hinge = CapGrowth.OnWall(w, 0.1f + 0.44f / w.across, floor, -0.1f);
        g.within = false;
        g.at = new Vector3(hinge.x + 0.06f, floor + 0.03f, hinge.z);
        g.turn = Quaternion.Euler(0f, -12f, 0f);
        c.Board(V(0f, 0f, -0.02f), V(0.86f, 1.9f, 0.02f), WornShelf);
        c.Board(V(0.04f, 0.3f, -0.03f), V(0.82f, 0.4f, 0.03f), Shelf);
        c.Board(V(0.04f, 1.45f, -0.03f), V(0.82f, 1.55f, 0.03f), Shelf);
        (g.at, g.turn) = (Vector3.zero, Quaternion.identity);
        CapHomes.Litter(c, room, seed + 5, false, 4);
        return room;
    }

    static CapThing GrowingBed(int number) => new("a bed of growing caps", 1.75f, 0.85f, 1.1f, c =>
    {
        c.Board(V(-0.86f, 0f, 0.02f), V(0.86f, 0.4f, 0.84f), WornTuff, Tuff, 0.1f);
        c.Board(V(-0.78f, 0.38f, 0.1f), V(0.78f, 0.43f, 0.76f), CityLooks.EarthFloor, null, 0.06f);
        for (int k = 0; k < 15; k++)
        {
            float x = -0.68f + 0.34f * (k % 5) + 0.09f * (c.U() - 0.5f), z = 0.2f + 0.22f * (k / 5) + 0.06f * (c.U() - 0.5f), t = number == 0 ? k / 15f : 0.4f + 0.5f * c.U();
            CapGrowth.Little(c.g, V(x, 0.42f, z), 0.1f + 0.62f * t * (0.6f + 0.5f * c.U()), 0.035f + 0.1f * t, k + c.number, Lantern, t > 0.3f);
        }
        c.Light(V(-0.4f, 0.95f, 0.5f), 0.42f);
        c.Light(V(0.45f, 0.95f, 0.5f), 0.42f);
        c.Stick(V(0.8f, 0.42f, 0.7f), V(0.8f, 0.7f, 0.7f), 0.012f);
    });

    static CapThing Vat() => new("the mash vat", 1.05f, 0.95f, 1f, c =>
    {
        c.Turned(V(0f, 0f, 0.47f), WornTuff, 20, (0.34f, 0f), (0.42f, 0.2f), (0.45f, 0.62f), (0.47f, 0.7f), (0.4f, 0.7f), (0.37f, 0.55f));
        c.Turned(V(0f, 0f, 0.47f), CapCraft.WornPuff, 18, (0.39f, 0.58f), (0.2f, 0.6f), (0.001f, 0.59f));
        for (int k = 0; k < 7; k++) CapGrowth.Puffball(c.g, V(0.25f * Mathf.Cos(2.4f * k), 0.59f, 0.47f + 0.25f * Mathf.Sin(2.4f * k)), 0.03f, k, Puff);
        c.Stick(V(0.1f, 0.5f, 0.45f), V(-0.22f, 1.42f, 0.3f), 0.022f);
        c.Sack(V(0.42f, 0f, 0.16f), 0.36f, Puff, true);
    });

    static CapThing Trimming() => new("the trimming bench", 1.8f, 0.8f, 1f, c =>
    {
        c.Board(V(-0.88f, 0.76f, 0.05f), V(0.88f, 0.83f, 0.78f), WornShelf, Shelf, 0.06f);
        foreach (float s in new[] { -0.6f, 0.6f }) CapGrowth.Boulder(c.g, V(s, 0.12f, 0.42f), V(0.16f, 0.65f, 0.3f), 0f, 4, Tuff);
        for (int k = 0; k < 7; k++) c.In(V(-0.7f + 0.2f * k, 0.89f, 0.38f + 0.13f * (k % 2)), Quaternion.Euler(170f * (k % 2), 50f * k, 12f * (k % 3)), () => CapGrowth.Little(c.g, Vector3.zero, 0.16f, 0.1f, k, k == 4 ? null : Lantern));
        for (int k = 0; k < 3; k++) c.Board(V(0.5f + 0.09f * k, 0.83f, 0.55f), V(0.54f + 0.09f * k, 0.838f, 0.74f), CityLooks.Tarred);
        for (int k = 0; k < 16; k++) CapGrowth.Boulder(c.g, V(-0.7f + 1.4f * c.U(), 0.02f, 0.5f + 0.3f * c.U()), V(0.03f, 0.015f, 0.025f), 40f * k, k, k % 2 == 0 ? Lantern : Flesh);
        c.Pouffe(V(0f, 0f, 0.68f), 0.17f, Puff, 180f);
        c.Shelves(0f, 1.3f, 1.35f);
        for (int k = 0; k < 9; k++) c.MossJar(c.OnWall(-0.56f + 0.14f * k, 1.35f, 0.1f), 0.05f, k % 3 == 0 ? 0.2f : 0.15f);
        c.Hung(V(0f, 2.6f, 0.4f), 0.95f, 0.15f, true);
    });

    static CapThing Crates() => new("crates packed for the quay", 1.35f, 0.75f, 1.05f, c =>
    {
        void Crate(Vector3 at, float turn, bool open) => c.In(at, turn, () =>
        {
            for (int k = 0; k < 3; k++)
                foreach (float s in new[] { -1f, 1f })
                {
                    c.Board(V(-0.3f, 0.02f + 0.14f * k, s * 0.23f - 0.012f), V(0.3f, 0.14f + 0.14f * k, s * 0.23f + 0.012f), k % 2 == 0 ? Shelf : WornShelf, null, 0.005f);
                    c.Board(V(s * 0.3f - 0.012f, 0.02f + 0.14f * k, -0.23f), V(s * 0.3f + 0.012f, 0.14f + 0.14f * k, 0.23f), k % 2 == 0 ? Shelf : WornShelf, null, 0.005f);
                }
            c.Board(V(-0.29f, open ? 0.26f : 0.4f, -0.22f), V(0.29f, open ? 0.3f : 0.43f, 0.22f), open ? CityLooks.Mat : WornShelf);
            if (!open) return;
            for (int k = 0; k < 6; k++) CapGrowth.Little(c.g, V(-0.18f + 0.18f * (k % 3), 0.26f, -0.09f + 0.18f * (k / 3)), 0.17f, 0.08f, k, Lantern);
            c.Light(V(0f, 0.6f, 0.1f), 0.25f);
        });
        Crate(V(-0.34f, 0f, 0.36f), 4f, false);
        Crate(V(-0.32f, 0.44f, 0.36f), -7f, true);
        Crate(V(0.34f, 0f, 0.38f), -5f, true);
        c.Coil(V(0.36f, 0.02f, 0.68f), 0.09f, 0.014f, 4);
    });

    static CapThing Ripening() => new("caps hung to ripen", 1.3f, 0.5f, 1f, c =>
    {
        foreach (float s in new[] { -0.6f, 0.6f }) c.Stick(V(s, 0f, 0.3f), V(s, 2.15f, 0.26f), 0.03f, WornShelf, 6);
        foreach (float y in new[] { 1.55f, 2.1f }) c.Stick(V(-0.64f, y, 0.27f), V(0.64f, y, 0.27f), 0.02f);
        for (int k = 0; k < 6; k++) c.Hung(V(-0.5f + 0.2f * k, 2.1f, 0.27f), 0.3f + 0.05f * (k % 2), 0.08f);
        for (int k = 0; k < 6; k++) c.Hung(V(-0.5f + 0.2f * k, 1.55f, 0.27f), 0.32f + 0.1f * (k % 3), 0.095f);
        c.Turned(V(-0.3f, 0f, 0.3f), Tuff, 14, (0.18f, 0f), (0.23f, 0.24f), (0.2f, 0.24f), (0.001f, 0.16f));
        c.Basket(V(0.3f, 0f, 0.3f), 0.2f, 0.28f, Lantern, 0.8f);
    });

    public static CapRoom Lanterns(Grown g, KitRecipe r, KitStorey lit, WallForm w, float x, float plane, float wide, int hinge, IEnumerable<float> windows, int seed)
    {
        var room = new CapRoom(w, CapLandingKit.FloorTop, new Vector2(x, plane + KitRecipe.Body + 0.62f * wide + 0.05f));
        CapHomes.Doorway(room, x, plane, wide, hinge);
        foreach (float a in windows) room.Window(a, 0.36f);
        room.Lay(Crates(), Front + 0.9f * hinge, false);
        room.Lay(GrowingBed(0), 0.15f);
        room.Lay(GrowingBed(1), Mathf.PI - 0.15f);
        room.Lay(Trimming(), Mathf.PI * 0.5f, false);
        room.Lay(Ripening(), 2.3f, false);
        room.Lay(Vat(), 0.85f);
        room.Lay(CapThings.Water(), Front - 0.75f, true, false);
        room.Lay(CapThings.Hooks(2, CityLooks.OldPlait, CityLooks.Linen), Front - 1f, false, false);
        CapHomes.Decked(g, room, null, CapGrowth.Lilac, CapGrowth.Tuff, 0f);
        var c = CapHomes.Draw(g, r, room, lit, seed);
        CapHomes.Litter(c, room, seed + 5, false, 6);
        return room;
    }
}
