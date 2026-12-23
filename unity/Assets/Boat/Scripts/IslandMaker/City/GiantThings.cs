using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands in the giant landing's rooms (docs/design/studies/city-from-ground/quarters/giant/inside.md), and nothing stands: a floor that rises and falls lets nothing keep its feet, so every piece hangs from the roof or is tied to the wall. Each is drawn in its own frame, x along the wall it belongs to, z out from it into the room, y up from the floor: the hammock, the fire basket over its tray, the hung table and its sling seats, the breath bell (its tongue so light that a breath carries bell and tongue together and says nothing, and a stir rings it), the net store, the tied shelf, each household's work (GiantWork) and the one thing that is only theirs, by the home's name.
public sealed class GiantThings
{
    public const string Weed = GiantGrowth.Weed, WornWeed = GiantGrowth.WornWeed, Scale = GiantGrowth.Scale, Thicket = GiantGrowth.Thicket, WornThicket = GiantGrowth.WornThicket, Barnacle = GiantGrowth.Barnacle, Pearl = GiantGrowth.Pearl, Dulse = CityLooks.Dulse, Great = CityLooks.GreatRope, Lit = CityLooks.PearlLit;
    const float Round = 2f * Mathf.PI;

    public readonly KitRecipe r;
    public readonly Grown g;
    public readonly KitStorey room;
    public readonly GiantHousehold who;
    public readonly Func<Vector3, float> roof;
    public int number;
    public float shine = 1.15f;

    public GiantThings(KitRecipe r, Grown g, KitStorey room, GiantHousehold who, Func<Vector3, float> roof, int number)
    {
        this.r = r;
        this.g = g;
        this.room = room;
        this.who = who;
        this.roof = roof;
        this.number = number;
    }

    public float U(int k) => CapGrowth.U(number, k, 9501);

    public static Vector3 V(float x, float y, float z) => new(x, y, z);

    public Vector3 World(Vector3 p) => g.at + g.turn * p;

    public void In(Vector3 at, float turn, Action draw)
    {
        var (was, way) = (g.at, g.turn);
        (g.at, g.turn) = (World(at), way * Quaternion.Euler(0f, turn, 0f));
        draw();
        (g.at, g.turn) = (was, way);
    }

    public float Up(float x, float z)
    {
        var w = World(V(x, 0f, z));
        return roof(w) - g.at.y - 0.14f;
    }

    public void Cord(Vector3 a, Vector3 b, float thick = 0.02f, string look = null, float sag = 0f) => CapGrowth.Rope(g, a, b, sag, thick, sag > 0f ? 6 : 1, look);

    public void Hook(float x, float y, float z, float thick = 0.02f, string look = null)
    {
        float up = Up(x, z);
        Cord(V(x, y, z), V(x, Mathf.Max(up, y + 0.05f), z), thick, look);
    }

    public void Stick(Vector3 a, Vector3 b, float round = 0.03f, string look = null) => GiantGrowth.Pole(g, a, b, round, number, look);

    public void Lathe(Vector3 at, string look, int sides, params (float reach, float up)[] line) => g.Sheet(sides, line.Length - 1, (i, j) => at + V(Mathf.Cos(Round * i / sides) * line[j].reach, line[j].up, Mathf.Sin(Round * i / sides) * line[j].reach), (_, _) => look, true);

    public void Bowl(Vector3 at, float reach, string look = Pearl, string holds = null)
    {
        g.Handled(reach < HandWords.CupMost ? HandWords.Cup : null, () =>
        {
            Lathe(at, look, 11, (reach * 0.45f, 0f), (reach * 0.85f, reach * 0.35f), (reach, reach * 0.8f), (reach * 0.9f, reach * 0.78f), (reach * 0.5f, reach * 0.25f), (0.002f, reach * 0.2f));
            if (holds != null) CapGrowth.Puffball(g, at + Vector3.up * reach * 0.62f, reach * 0.72f, number, holds);
        });
    }

    public void Pot(Vector3 at, float reach, string look, string lid = null)
    {
        Lathe(at, look, 12, (reach * 0.5f, 0f), (reach * 0.95f, reach * 0.55f), (reach, reach * 1f), (reach * 0.72f, reach * 1.5f), (reach * 0.78f, reach * 1.66f), (reach * 0.6f, reach * 1.6f), (reach * 0.5f, reach * 1.2f), (0.002f, reach * 1.1f));
        if (lid != null) Lathe(at + Vector3.up * reach * 1.6f, lid, 11, (reach * 0.76f, 0f), (reach * 0.4f, reach * 0.16f), (reach * 0.1f, reach * 0.2f), (0.002f, reach * 0.34f));
    }

    public void HungPot(float x, float y, float z, float reach, string look, string lid = null)
    {
        Pot(V(x, y, z), reach, look, lid);
        for (int k = 0; k < 3; k++) Cord(V(x + Mathf.Cos(2.1f * k) * reach * 0.8f, y + reach * 1.5f, z + Mathf.Sin(2.1f * k) * reach * 0.8f), V(x, y + reach * 3f, z), 0.014f);
        Hook(x, y + reach * 3f, z);
    }

    public void HungSkin(float x, float y, float z, float size, string look = null)
    {
        g.Tube(new[] { V(x, y, z), V(x, y + 0.3f * size, z), V(x, y + 0.62f * size, z), V(x, y + 0.85f * size, z), V(x, y + size, z) }, t => size * (0.08f + 0.24f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.2f + 0.74f * t))), 9, (_, _) => look ?? CityLooks.OldWeed);
        GiantGrowth.Turns(g, V(x, y + 0.93f * size, z), Vector3.up, 0.07f * size, 2, 0.012f, Dulse);
        Hook(x, y + size, z);
    }

    public void Bundle(Vector3 at, Vector3 size, string look, bool tied = true)
    {
        CapGrowth.Boulder(g, at, size, 40f * U(3), number, look);
        if (tied) GiantGrowth.Turns(g, at + Vector3.up * size.y * 0.1f, Vector3.right, Mathf.Max(size.y, size.z) * 0.94f, 1, 0.014f);
    }

    public void Cloth(Vector3 a, Vector3 b, float drop, string look) => CapLandingKit.Cloth(g, a, b, drop, look, number);

    public void Skein(Vector3 hook, float drop, string look, float wide = 0.05f)
    {
        g.Tube(new[] { hook, hook - Vector3.up * drop * 0.2f, hook - Vector3.up * drop * 0.7f, hook - Vector3.up * drop }, t => wide * (0.4f + 0.7f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.1f + 0.8f * t))), 6, (_, _) => look);
    }

    public void Peg(float y, float from, float to) => Stick(V(from, y, 0.1f), V(to, y, 0.1f), 0.026f);

    public void Board(float x0, float x1, float y, float z0, float z1, int logs = 5)
    {
        for (int k = 0; k < logs; k++) Stick(V(x0, y, Mathf.Lerp(z0, z1, (k + 0.5f) / logs)), V(x1, y, Mathf.Lerp(z0, z1, (k + 0.5f) / logs)), (z1 - z0) / logs * 0.48f, k % 3 == 1 ? WornThicket : Thicket);
    }

    public void HungBoard(float half, float y, float z0, float z1, int logs = 5)
    {
        Board(-half, half, y, z0, z1, logs);
        foreach (float x in new[] { -half + 0.1f, half - 0.1f })
            foreach (float z in new[] { z0 + 0.03f, z1 - 0.03f })
            {
                Hook(x, y - 0.04f, z, 0.022f, Great);
                GiantGrowth.Turns(g, V(x, y, z), Vector3.up, 0.03f, 2, 0.011f);
            }
    }

    public void Lamp(float x, float y, float z, float size, bool main = false)
    {
        float up = Up(x, z);
        var at = World(V(x, y - size - 0.12f, z));
        GiantGrowth.Lamp(r, g, V(x, Mathf.Max(up, y + size + 0.05f), z), Mathf.Max(size + 0.05f, up - y), size);
        r.glows.RemoveAt(r.glows.Count - 1);
        room.small.Add((at, size * ((main ? 1.3f * shine : shine)), Lit));
        if (main && room.lamp == null) room.lamp = at;
    }

    public void Hammock(float long_, float low, float z, string cover, string second, bool slept = true, float wide = 0.72f)
    {
        float half = long_ * 0.5f;
        if (slept) g.Rest(V(0f, low + 0.06f, z), 90f, RestPose.Lying, 1, "hammock");
        Vector3 On(float t, float v, float over)
        {
            float s = Mathf.Sin(Mathf.PI * t), w = wide * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * (0.06f + 0.88f * t))), 0.6f);
            return V(-half + long_ * t, low + 0.62f * (1f - Mathf.Pow(Mathf.Max(0f, s), 0.8f)) + 0.62f * v * v * s + over, z + w * v);
        }
        g.Sheet(14, 5, (i, j) => On(i / 14f, j / 5f - 0.5f, 0f), (i, _) => i % 7 == 3 ? second : CityLooks.Bleached);
        g.Sheet(14, 5, (i, j) => On(i / 14f, j / 5f - 0.5f, -0.012f), (_, _) => CityLooks.Bleached, false, true);
        if (slept)
        {
            g.Sheet(8, 6, (i, j) => On(0.3f + 0.55f * i / 8f, 0.98f * (j / 6f - 0.5f), 0.05f + 0.03f * CapGrowth.Wave(0.9f * i + j, number, 1, 4)), (i, j) => i is 1 or 6 ? second : cover);
            CapGrowth.Boulder(g, On(0.17f, 0f, 0.05f), V(0.17f, 0.08f, 0.2f), 0f, number, CityLooks.Linen);
        }
        foreach (float s in new[] { -1f, 1f })
        {
            var ring = V(s * (half + 0.16f), low + 0.8f, z);
            for (int k = 0; k < 5; k++) Cord(On(s < 0f ? 0f : 1f, k / 4f - 0.5f, 0f), ring, 0.012f);
            float up = Up(ring.x, z);
            Cord(ring, V(ring.x + s * 0.06f, Mathf.Max(up, ring.y + 0.1f), z), 0.032f, Great);
            GiantGrowth.Turns(g, ring, Vector3.right, 0.03f, 3, 0.012f, Dulse);
        }
    }

    public void Fire(float z, bool big = false, bool pot = true)
    {
        float s = big ? 1.7f : 1f, y = big ? 0.72f : 0.5f;
        var at = V(0f, y, z);
        foreach (var (dx, dz) in new[] { (-0.34f, -0.28f), (0.34f, -0.28f), (-0.34f, 0.28f), (0.34f, 0.28f) }) CapGrowth.Boulder(g, V(dx * s, 0.02f, z + dz * s), V(0.07f, 0.05f, 0.07f) * s, 0f, 2, CityLooks.Slate);
        g.Sheet(14, 3, (i, j) => V(Mathf.Cos(Round * i / 14f), 0f, Mathf.Sin(Round * i / 14f) * 0.8f) * (0.5f * s * (1f - j / 3f)) + V(0f, 0.09f + (j == 0 ? 0.06f : 0f), z), (_, j) => j == 0 ? CityLooks.ScaleInner : j == 2 ? CityLooks.OldScale : CityLooks.ScaleEdge, true);
        Lathe(at, CityLooks.OldScale, 12, (0.1f * s, -0.02f), (0.24f * s, 0.04f), (0.32f * s, 0.17f * s), (0.29f * s, 0.17f * s), (0.2f * s, 0.07f * s));
        for (int k = 0; k < 9; k++) CapGrowth.Puffball(g, at + V(Mathf.Cos(2.4f * k) * 0.075f * s * Mathf.Sqrt(k), 0.08f * s + 0.012f * (k % 3), Mathf.Sin(2.4f * k) * 0.075f * s * Mathf.Sqrt(k)), 0.055f * s, k, k % 3 == 2 ? CityLooks.Soot : CityLooks.RedBoard);
        for (int k = 0; k < 4; k++) g.Sheet(5, 3, (i, j) => at + V(Mathf.Cos(1.6f * k) * 0.09f * s + Mathf.Cos(Round * i / 5f) * 0.035f * s * (1f - j / 3f), (0.11f + 0.05f * j + 0.015f * k * j) * s, Mathf.Sin(1.6f * k) * 0.09f * s + Mathf.Sin(Round * i / 5f) * 0.035f * s * (1f - j / 3f)), (_, j) => j == 0 ? CityLooks.RedBoard : CityLooks.OchreBoard, true);
        float ring = y + (big ? 1.7f : 0.95f);
        for (int k = 0; k < 3; k++) Cord(at + V(Mathf.Cos(2.1f * k + 0.5f) * 0.3f * s, 0.16f * s, Mathf.Sin(2.1f * k + 0.5f) * 0.3f * s), V(0f, ring, z), 0.016f, CityLooks.Soot);
        Hook(0f, ring, z, 0.035f, CityLooks.OldLog);
        if (pot)
        {
            Pot(V(0f, y + 0.36f * s, z), 0.14f * s, CityLooks.Soot, CityLooks.OldLog);
            Cord(V(0f, y + 0.62f * s, z), V(0f, ring, z), 0.014f, CityLooks.Soot);
        }
        room.fire ??= World(at + Vector3.up * 0.2f);
        room.small.Add((World(at + V(0f, 0.75f * s, 0.42f * s)), big ? 0.2f : 0.06f, CityLooks.Ember));
    }

    public void Seat(float x, float z, string cushion = null)
    {
        const float y = 0.42f;
        g.Rest(V(x, y + 0.04f, z), 0f, RestPose.Seat, 1, "hung seat");
        Board(x - 0.27f, x + 0.27f, y, z - 0.13f, z + 0.13f, 3);
        if (cushion != null) CapGrowth.Boulder(g, V(x, y + 0.04f, z), V(0.22f, 0.05f, 0.13f), 0f, number, cushion);
        foreach (float s in new[] { -0.23f, 0.23f }) Hook(x + s, y - 0.03f, z, 0.02f);
    }

    public void Table(float half, float z, int people, bool front = true, bool behind = false, bool ends = true)
    {
        HungBoard(half, 0.7f, z - 0.27f, z + 0.27f);
        g.Leaf(6, 4, (i, j) => V(-half * 0.42f + half * 0.84f * i / 6f, 0.76f - (j is 0 or 4 ? 0.14f : 0f), z - 0.3f + 0.15f * j), who.second);
        for (int k = 0; k < Mathf.Min(people, 6); k++)
        {
            float x = -half * 0.8f + 1.6f * half * (k + 0.5f) / Mathf.Min(people, 6), dz = k % 2 == 0 ? 0.13f : -0.13f;
            Bowl(V(x, 0.765f, z + dz), 0.075f, k % 3 == 1 ? CityLooks.OldLog : Pearl, k % 3 == 0 ? WornWeed : null);
            if (k % 2 == 0) g.Handled(HandWords.Cup, () => Lathe(V(x + 0.13f, 0.76f, z + dz * 0.6f), Pearl, 8, (0.025f, 0f), (0.035f, 0.05f), (0.032f, 0.09f), (0.024f, 0.085f), (0.002f, 0.02f)));
        }
        Pot(V(half * 0.08f, 0.76f, z), 0.085f, CityLooks.OldLog, Pearl);
        Lamp(0f, 1.42f, z, 0.13f, true);
        int left = Mathf.Min(people, 5);
        if (front) for (int k = 0; k < 2 && left > 0; k++, left--) Seat((k - 0.5f) * Mathf.Max(0.62f, half), z + 0.55f, k == 0 ? who.cover : who.second);
        if (behind) for (int k = 0; k < 2 && left > 0; k++, left--) Seat((k - 0.5f) * Mathf.Max(0.62f, half), z - 0.55f, who.second);
        if (ends && left > 0) In(V(-half - 0.3f, 0f, z), 90f, () => Seat(0f, 0f, who.cover));
    }

    public void Bell(float x, float z)
    {
        float up = Up(x, z), y = Mathf.Min(1.95f, up - 0.25f);
        Hook(x, y, z, 0.016f, Dulse);
        g.Handled(HandWords.ShellBell, () =>
        {
            Lathe(V(x, y - 0.2f, z), Pearl, 12, (0.115f, 0f), (0.1f, 0.05f), (0.075f, 0.13f), (0.03f, 0.19f), (0.002f, 0.2f));
            Lathe(V(x, y - 0.2f, z), CityLooks.ScaleInner, 12, (0.002f, 0.18f), (0.066f, 0.12f), (0.092f, 0.04f), (0.114f, 0f));
            Cord(V(x, y - 0.05f, z), V(x, y - 0.28f, z), 0.01f);
            CapGrowth.Puffball(g, V(x, y - 0.27f, z), 0.024f, 3, CityLooks.OldLog);
        });
        GiantGrowth.KnottedCord(g, V(x, y - 0.28f, z), 0.3f, 3, number);
    }

    public void Store(float half, int seed)
    {
        for (int k = 0; k < 6; k++) CapGrowth.Boulder(g, V(-half * 0.6f + half * 0.6f * (k % 3), 0.2f + 0.33f * (k / 3), 0.24f), V(half * 0.36f, 0.2f, 0.2f), 30f * k, seed + k, k % 3 == 0 ? CityLooks.DriedWeed : k % 3 == 1 ? who.second : WornWeed);
        GiantGrowth.Net(g, (u, v) => V(-half + 2f * half * u, 0.03f + 0.98f * v, 0.1f + 0.38f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Clamp01(v * 0.94f))), 0.6f) * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * (0.1f + 0.8f * u))), 0.5f)), 7, 6, 0.012f);
        Stick(V(-half - 0.05f, 1.02f, 0.1f), V(half + 0.05f, 1.02f, 0.1f), 0.03f);
        foreach (float x in new[] { -half, half }) Hook(x, 1.02f, 0.1f, 0.025f, Great);
    }

    public void Shelf(float half, float y, int things)
    {
        Board(-half, half, y, 0.05f, 0.3f, 3);
        foreach (float x in new[] { -half + 0.05f, half - 0.05f }) foreach (float z in new[] { 0.07f, 0.28f }) Hook(x, y - 0.03f, z, 0.016f);
        Cord(V(-half, y + 0.12f, 0.31f), V(half, y + 0.12f, 0.31f), 0.012f, Dulse);
        for (int k = 0; k < things; k++)
        {
            float x = -half + 2f * half * (k + 0.5f) / things;
            switch ((k + number) % 4)
            {
                case 0: Pot(V(x, y + 0.04f, 0.18f), 0.07f, CityLooks.OldLog, Pearl); break;
                case 1: Bowl(V(x, y + 0.04f, 0.18f), 0.08f, CityLooks.OldScale, who.second); break;
                case 2: CapGrowth.Boulder(g, V(x, y + 0.1f, 0.18f), V(0.08f, 0.07f, 0.08f), 0f, k, CityLooks.DriedWeed); break;
                default: Lathe(V(x, y + 0.04f, 0.18f), Pearl, 9, (0.04f, 0f), (0.06f, 0.08f), (0.03f, 0.17f), (0.035f, 0.2f)); break;
            }
        }
    }

    public void OnTheWall(int kind, float half)
    {
        switch (kind % 7)
        {
            case 0: Shelf(half, 1.38f, 3); break;
            case 1:
                Peg(1.72f, -half, half);
                Cloth(V(-half * 0.8f, 1.7f, 0.12f), V(half * 0.8f, 1.7f, 0.12f), 0.85f, who.cover);
                Cloth(V(-half * 0.45f, 1.71f, 0.15f), V(half * 0.45f, 1.71f, 0.15f), 0.5f, who.second);
                break;
            case 2:
                Peg(1.72f, -half, half);
                for (int k = 0; k < 5; k++) GiantGrowth.KnottedCord(g, V(-half * 0.8f + 0.4f * half * k, 1.7f, 0.12f), 0.4f + 0.3f * U(k), 3 + k % 3, number + k, k % 2 == 0 ? null : Great);
                break;
            case 3:
                Peg(1.62f, -half, half);
                for (int k = 0; k < 3; k++) g.Tube(Enumerable.Range(0, 26).Select(i => V(-half * 0.6f + 0.6f * half * k + 0.13f * Mathf.Sin(0.75f * i), 1.42f - 0.17f * Mathf.Cos(0.75f * i), 0.09f + 0.004f * i)).ToArray(), _ => 0.018f, 5, (_, _) => k == 1 ? Dulse : Great);
                break;
            case 4:
                foreach (var (x, y, s) in new[] { (-0.45f, 1.5f, 0.2f), (0.3f, 1.66f, 0.15f), (0.42f, 1.24f, 0.17f), (-0.05f, 1.18f, 0.12f) })
                    g.Sheet(14, 4, (i, j) => V(x * half * 1.6f + Mathf.Cos(Round * i / 14f) * s * (1f - j / 4f), y + Mathf.Sin(Round * i / 14f) * s * (1f - j / 4f), 0.05f + 0.05f * Mathf.Sin(1.57f * j / 4f)), (i, j) => (i / 2 + j) % 2 == 0 ? CityLooks.Bleached : CityLooks.OldWeed, true, true);
                break;
            case 5:
                Peg(1.75f, -half, half);
                for (int k = 0; k < 9; k++) GiantLandingWorks.WeedHung(g, V(-half * 0.85f + 0.21f * half * k, 1.74f, 0.11f), 0.4f + 0.3f * U(k), number + k);
                break;
            default:
                Peg(1.68f, -half, half);
                foreach (float x in new[] { -0.4f, 0.4f })
                {
                    Cloth(V(x * half * 1.4f - 0.17f, 1.66f, 0.13f), V(x * half * 1.4f + 0.17f, 1.66f, 0.13f), 0.8f, x < 0f ? who.second : CityLooks.OldWeed);
                    CapGrowth.Puffball(g, V(x * half * 1.4f, 1.66f, 0.15f), 0.12f, number, CityLooks.DriedWeed);
                }
                break;
        }
    }

    public void Mat(float x, float z, float reach, string look, string other)
    {
        g.Sheet(20, 5, (i, j) => V(x + Mathf.Cos(Round * i / 20f) * reach * (1f - j / 5f), GiantLandingKit.FloorTop + 0.03f, z + Mathf.Sin(Round * i / 20f) * reach * 0.86f * (1f - j / 5f)), (_, j) => j % 2 == 0 ? look : other, true);
    }

    public void Work(GiantWork work)
    {
        switch (work)
        {
            case GiantWork.Breath:
                Stick(V(-0.75f, 1.78f, 0.12f), V(0.75f, 1.78f, 0.12f), 0.035f);
                for (int k = 0; k < 13; k++) GiantGrowth.KnottedCord(g, V(-0.68f + 0.113f * k, 1.76f, 0.13f), 0.75f + 0.2f * Mathf.Sin(1.3f * k), 7 + k % 4, number + k, k % 4 == 1 ? Dulse : k % 4 == 2 ? CityLooks.Bleached : Great);
                HungPot(0.1f, 0.62f, 0.5f, 0.19f, Pearl);
                for (int k = 0; k < 7; k++) Stick(V(0.1f + 0.15f * Mathf.Cos(0.9f * k), 0.93f, 0.5f + 0.15f * Mathf.Sin(0.9f * k)), V(0.1f + 0.15f * Mathf.Cos(0.9f * k), 0.99f, 0.5f + 0.15f * Mathf.Sin(0.9f * k)), 0.007f, Dulse);
                Hook(-0.45f, 0.5f, 0.45f, 0.012f, Dulse);
                g.Tube(new[] { V(-0.45f, 0.5f, 0.45f), V(-0.45f, 0.36f, 0.45f), V(-0.45f, 0.2f, 0.45f) }, t => 0.06f * (1.1f - t), 8, (_, _) => CityLooks.Slate);
                break;
            case GiantWork.ScaleMend:
                HungBoard(0.65f, 0.72f, 0.2f, 0.72f);
                GiantLandingYards.Stack(g, V(-0.2f, 0.76f, 0.46f), 1, number, 0.72f);
                GiantLandingYards.Stack(g, V(0.45f, 0.76f, 0.46f), 4, number, 0.26f);
                Stick(V(0.1f, 0.83f, 0.3f), V(0.3f, 0.95f, 0.5f), 0.014f, WornThicket);
                Peg(1.7f, -0.6f, 0.6f);
                for (int k = 0; k < 7; k++) Stick(V(-0.5f + 0.16f * k, 1.68f, 0.13f), V(-0.5f + 0.16f * k, 1.38f - 0.05f * (k % 3), 0.13f), k % 2 == 0 ? 0.017f : 0.024f, k % 2 == 0 ? Pearl : CityLooks.OldLog);
                Lamp(-0.35f, 1.3f, 0.6f, 0.1f);
                break;
            case GiantWork.Ropewalk:
                foreach (float x in new[] { -0.75f, 0.75f }) Stick(V(x, 0f, 0.3f), V(x, Up(x, 0.3f), 0.3f), 0.05f);
                for (int k = 0; k < 3; k++) g.Tube(new[] { V(-0.75f, 0.9f + 0.18f * k, 0.32f), V(0.05f, 1.05f + 0.03f * k, 0.36f), V(0.75f, 1.08f, 0.32f) }, _ => 0.028f, 6, (_, _) => k == 1 ? Dulse : Great);
                Lathe(V(0.05f, 0.98f, 0.36f), CityLooks.OldLog, 9, (0.02f, 0f), (0.1f, 0.05f), (0.08f, 0.17f), (0.002f, 0.2f));
                GiantLandingYards.Coil(g, V(-0.35f, 0f, 0.55f), 0.3f);
                GiantLandingYards.Coil(g, V(-0.35f, 0.3f, 0.55f), 0.22f, Dulse);
                GiantGrowth.Net(g, (u, v) => V(-0.72f + 0.74f * u, 0.02f + 0.66f * Mathf.Sin(Mathf.PI * v), 0.2f + 0.7f * v), 5, 5, 0.012f);
                break;
            case GiantWork.Cook:
                HungPot(-0.45f, 0.55f, 0.5f, 0.24f, CityLooks.Soot, CityLooks.OldLog);
                HungPot(0.15f, 0.72f, 0.45f, 0.16f, CityLooks.OldLog, Pearl);
                Peg(1.75f, -0.7f, 0.7f);
                for (int k = 0; k < 6; k++)
                {
                    Stick(V(-0.55f + 0.14f * k, 1.73f, 0.13f), V(-0.55f + 0.14f * k, 1.38f, 0.13f), 0.011f, CityLooks.OldLog);
                    CapGrowth.Puffball(g, V(-0.55f + 0.14f * k, 1.35f, 0.13f), 0.035f, k, k % 2 == 0 ? Pearl : CityLooks.OldLog);
                }
                for (int k = 0; k < 4; k++) GiantLandingWorks.Fish(g, V(0.36f + 0.11f * k, 1.74f, 0.2f), 0.32f, k);
                GiantLandingYards.Basket(g, V(0.55f, 0.01f, 0.42f), 0.22f, number, WornWeed);
                break;
            case GiantWork.Oldest:
                g.Leaf(6, 10, (i, j) => V(-0.32f + 0.64f * i / 6f, 0.5f + 0.75f * Mathf.Pow(Mathf.Abs(j / 10f - 0.62f) / 0.62f, 1.7f) + 0.05f * Mathf.Pow(i / 3f - 1f, 2f), 0.95f - 0.82f * j / 10f), CityLooks.DulseWeave);
                foreach (float x in new[] { -0.33f, 0.33f }) foreach (float z in new[] { 0.95f, 0.13f }) Hook(x, z > 0.5f ? 0.82f : 1.24f, z, 0.026f, Great);
                CapGrowth.Boulder(g, V(0f, 0.6f, 0.42f), V(0.26f, 0.06f, 0.2f), 0f, 3, CityLooks.Linen);
                Stick(V(0.62f, 0f, 0.3f), V(0.5f, 1.15f, 0.12f), 0.022f, CityLooks.OldLog);
                break;
            case GiantWork.Weave:
                Stick(V(-0.72f, 1.78f, 0.35f), V(0.72f, 1.78f, 0.35f), 0.045f);
                foreach (float x in new[] { -0.68f, 0.68f }) Hook(x, 1.78f, 0.35f, 0.03f, Great);
                Stick(V(-0.66f, 0.62f, 0.4f), V(0.66f, 0.62f, 0.4f), 0.04f);
                GiantGrowth.Woven(g, (u, v) => V(-0.52f + 1.04f * u, 1.1f + 0.66f * v, 0.36f), 14, 10, 0.008f, who.cover, who.second);
                for (int k = 0; k < 14; k++)
                {
                    float x = -0.5f + 0.077f * k;
                    Cord(V(x, 1.1f, 0.36f), V(x, 0.42f, 0.38f), 0.008f, CityLooks.Linen);
                    if (k % 2 == 0) CapGrowth.Puffball(g, V(x, 0.38f, 0.38f), 0.035f, k, Barnacle);
                }
                Stick(V(-0.6f, 1.06f, 0.42f), V(0.45f, 1.1f, 0.42f), 0.014f, Pearl);
                break;
            case GiantWork.Drums:
                foreach (var (x, y, s) in new[] { (-0.42f, 0.75f, 0.32f), (0.3f, 1.15f, 0.22f), (0.42f, 0.42f, 0.2f) })
                {
                    g.Sheet(16, 4, (i, j) => V(x + Mathf.Cos(Round * i / 16f) * s * (1f + 0.1f * Mathf.Sin(Mathf.PI * j / 4f)), y + Mathf.Sin(Round * i / 16f) * s * (1f + 0.1f * Mathf.Sin(Mathf.PI * j / 4f)), 0.18f + s * j / 4f), (i, j) => j is 0 or 3 ? Dulse : i % 4 == 0 ? Great : CityLooks.OldLog, true, true);
                    g.Sheet(16, 2, (i, j) => V(x + Mathf.Cos(Round * i / 16f) * s * (1f - j / 2f), y + Mathf.Sin(Round * i / 16f) * s * (1f - j / 2f), 0.18f + s), (_, j) => j == 0 ? CityLooks.HidePale : CityLooks.Linen, true, true);
                    foreach (float o in new[] { -0.8f, 0.8f }) Hook(x + o * s, y + 0.55f * s, 0.18f + 0.5f * s, 0.018f);
                }
                Stick(V(-0.1f, 1.3f, 0.12f), V(-0.3f, 1.68f, 0.12f), 0.018f);
                CapGrowth.Puffball(g, V(-0.3f, 1.7f, 0.12f), 0.055f, 2, Pearl);
                break;
            case GiantWork.Lashing:
                Peg(1.72f, -0.7f, 0.7f);
                Peg(1.1f, -0.7f, 0.7f);
                for (int k = 0; k < 8; k++)
                {
                    float x = -0.55f + 0.37f * (k % 4), y = k < 4 ? 1.48f : 0.86f;
                    g.Tube(Enumerable.Range(0, 22).Select(i => V(x + 0.11f * Mathf.Sin(0.8f * i), y - 0.16f * Mathf.Cos(0.8f * i), 0.11f + 0.005f * i)).ToArray(), _ => 0.014f + 0.005f * (k % 3), 5, (_, _) => k % 5 == 1 ? Dulse : k % 2 == 0 ? Great : CityLooks.Rope);
                }
                Stick(V(-0.5f, 0.5f, 0.12f), V(0.1f, 0.56f, 0.14f), 0.03f, Pearl);
                CapGrowth.Boulder(g, V(0.45f, 0.18f, 0.4f), V(0.22f, 0.18f, 0.2f), 0f, 4, Great);
                break;
            case GiantWork.Sorting:
                for (int k = 0; k < 3; k++)
                {
                    float x = -0.5f + 0.5f * k;
                    GiantLandingYards.Basket(g, V(x, 0.42f + 0.1f * (k % 2), 0.42f), 0.2f, number + k, k == 1 ? CityLooks.OldScale : k == 0 ? Scale : CityLooks.ScaleEdge);
                    foreach (float o in new[] { -0.17f, 0.17f }) Hook(x + o, 0.62f + 0.1f * (k % 2), 0.42f, 0.014f);
                }
                Peg(1.7f, -0.7f, 0.7f);
                for (int k = 0; k < 5; k++) In(V(-0.56f + 0.28f * k, 1.36f, 0.14f), 0f, () => ShownScale(0.24f + 0.03f * (k % 2), k % 2 == 0 ? Scale : CityLooks.OldScale));
                break;
            case GiantWork.Pearls:
                HungBoard(0.62f, 0.74f, 0.2f, 0.68f);
                Lathe(V(0f, 0.78f, 0.44f), CityLooks.OldLog, 14, (0.24f, 0f), (0.28f, 0.05f), (0.25f, 0.045f), (0.002f, 0.02f));
                for (int k = 0; k < 16; k++) CapGrowth.Puffball(g, V(Mathf.Cos(2.4f * k) * 0.055f * Mathf.Sqrt(k), 0.82f, 0.44f + Mathf.Sin(2.4f * k) * 0.055f * Mathf.Sqrt(k)), 0.02f + 0.012f * U(k), k, k == 5 ? CityLooks.Slate : Pearl);
                Peg(1.74f, -0.65f, 0.65f);
                for (int k = 0; k < 9; k++) for (int j = 0; j < 7; j++) CapGrowth.Puffball(g, V(-0.56f + 0.14f * k, 1.7f - 0.075f * j - 0.02f * (k % 3), 0.13f), 0.02f, j, (j + k) % 5 == 0 ? Dulse : Pearl);
                Lamp(0.45f, 1.28f, 0.5f, 0.1f);
                break;
            case GiantWork.Nets:
                Stick(V(-0.75f, 1.8f, 0.3f), V(0.75f, 1.8f, 0.3f), 0.035f);
                foreach (float x in new[] { -0.7f, 0.7f }) Hook(x, 1.8f, 0.3f, 0.025f);
                GiantGrowth.Net(g, (u, v) => V(-0.7f + 1.4f * u, 0.35f + 1.42f * v + 0.12f * Mathf.Sin(5f * u) * (1f - v), 0.3f + 0.22f * (1f - v)), 13, 12, 0.008f, Great);
                for (int k = 0; k < 6; k++) CapGrowth.Puffball(g, V(-0.6f + 0.24f * k, 0.33f, 0.52f), 0.04f, k, k % 2 == 0 ? Pearl : CityLooks.OldLog);
                Stick(V(0.05f, 0.95f, 0.45f), V(0.3f, 1.02f, 0.45f), 0.014f, Dulse);
                break;
            case GiantWork.Goats:
                Stick(V(-0.75f, 1.75f, 0.25f), V(0.75f, 1.75f, 0.25f), 0.04f);
                foreach (float x in new[] { -0.7f, 0.7f }) Hook(x, 1.75f, 0.25f, 0.025f);
                for (int k = 0; k < 2; k++) g.Leaf(6, 7, (i, j) => V(-0.62f + 0.62f * k + 0.1f * i * (0.8f + 0.2f * Mathf.Sin(1.3f * j)), 1.78f - 0.13f * j, 0.27f + 0.05f * CapGrowth.Wave(i + 2f * j, k, 2, 6)), k == 0 ? CityLooks.Bleached : CityLooks.HidePale);
                HungSkin(0.62f, 0.8f, 0.4f, 0.55f, CityLooks.Linen);
                HungSkin(0.38f, 0.62f, 0.5f, 0.45f, CityLooks.Bleached);
                Lathe(V(-0.2f, 0.01f, 0.5f), CityLooks.OldLog, 11, (0.16f, 0f), (0.19f, 0.2f), (0.17f, 0.2f), (0.002f, 0.05f));
                break;
            case GiantWork.Oil:
                for (int k = 0; k < 4; k++) HungSkin(-0.55f + 0.34f * k, 0.5f + 0.16f * (k % 2), 0.36f, 0.62f, k % 2 == 0 ? CityLooks.OldLog : CityLooks.OldWeed);
                Board(-0.6f, 0.6f, 0.36f, 0.12f, 0.34f, 3);
                foreach (float x in new[] { -0.55f, 0.55f }) Cord(V(x, 0.36f, 0.14f), V(x, 1.4f, 0.05f), 0.016f);
                for (int k = 0; k < 5; k++) Bowl(V(-0.46f + 0.23f * k, 0.4f, 0.23f), 0.07f, Pearl, k % 2 == 0 ? CityLooks.OchreBoard : null);
                Lathe(V(0.35f, 1.35f, 0.3f), Pearl, 10, (0.02f, 0f), (0.03f, 0.1f), (0.12f, 0.22f));
                break;
            case GiantWork.Diving:
                CapGrowth.Boulder(g, V(-0.45f, 0.14f, 0.45f), V(0.2f, 0.16f, 0.18f), 0f, 4, CityLooks.Slate);
                GiantGrowth.Turns(g, V(-0.45f, 0.16f, 0.45f), Vector3.forward, 0.18f, 2, 0.016f, Great);
                Cord(V(-0.45f, 0.32f, 0.45f), V(-0.3f, 1.6f, 0.12f), 0.03f, Great, 0.1f);
                Peg(1.68f, -0.6f, 0.6f);
                GiantGrowth.Net(g, (u, v) => V(0.05f + 0.42f * u, 0.9f + 0.7f * v, 0.14f + 0.16f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(1.1f - v))), 6, 7, 0.009f);
                for (int k = 0; k < 6; k++) CapGrowth.Boulder(g, V(0.14f + 0.13f * (k % 3), 1f + 0.12f * (k / 3), 0.2f), V(0.07f, 0.05f, 0.07f), 50f * k, k, k % 2 == 0 ? Barnacle : Pearl);
                foreach (float x in new[] { -0.12f, 0.02f }) g.Sheet(10, 2, (i, j) => V(x + 0.055f * Mathf.Cos(Round * i / 10f) * (1f - j / 2f), 1.45f + 0.05f * Mathf.Sin(Round * i / 10f) * (1f - j / 2f), 0.15f), (_, j) => j == 0 ? CityLooks.OldLog : CityLooks.ScaleInner, true, true);
                Cord(V(-0.17f, 1.46f, 0.14f), V(0.07f, 1.66f, 0.1f), 0.012f, Dulse);
                break;
            case GiantWork.Tally:
                g.Leaf(1, 1, (i, j) => V(-0.62f + 1.24f * i, 0.72f + 0.98f * j, 0.08f), CityLooks.OldLog);
                foreach (float y in new[] { 0.7f, 1.72f }) Peg(y, -0.68f, 0.68f);
                for (int k = 0; k < 40; k++) CapGrowth.Puffball(g, V(-0.53f + 0.118f * (k % 10), 0.86f + 0.22f * (k / 10) + 0.05f * U(k), 0.1f), 0.032f, k, k % 7 == 2 ? Dulse : k % 5 == 0 ? CityLooks.Slate : Pearl);
                for (int k = 0; k < 5; k++) Cord(V(-0.5f + 0.24f * k, 1.68f, 0.11f), V(-0.42f + 0.2f * k, 0.76f, 0.11f), 0.012f, k % 2 == 0 ? Dulse : Great);
                break;
            case GiantWork.Baskets:
                for (int k = 0; k < 3; k++) GiantLandingYards.Basket(g, V(-0.5f + 0.48f * k, 0.01f, 0.36f), 0.24f - 0.04f * k, number + k, k == 0 ? CityLooks.DriedWeed : k == 1 ? Pearl : Dulse);
                Lathe(V(0.1f, 0.8f, 0.4f), CityLooks.Bleached, 14, (0.14f, 0f), (0.2f, 0.12f), (0.2f, 0.2f));
                for (int k = 0; k < 14; k++) Stick(V(0.1f + Mathf.Cos(Round * k / 14f) * 0.2f, 0.95f, 0.4f + Mathf.Sin(Round * k / 14f) * 0.2f), V(0.1f + Mathf.Cos(Round * k / 14f) * 0.27f, 1.28f, 0.4f + Mathf.Sin(Round * k / 14f) * 0.27f), 0.007f, Thicket);
                foreach (float x in new[] { -0.08f, 0.28f }) Hook(x, 0.98f, 0.4f, 0.014f);
                Skein(V(-0.55f, 1.75f, 0.14f), 0.85f, CityLooks.DriedWeed, 0.1f);
                Skein(V(-0.3f, 1.75f, 0.14f), 0.7f, CityLooks.OldWeed, 0.09f);
                break;
            case GiantWork.Dyeing:
                HungPot(-0.45f, 0.4f, 0.48f, 0.25f, CityLooks.OldLog);
                CapGrowth.Boulder(g, V(-0.45f, 0.72f, 0.48f), V(0.17f, 0.03f, 0.17f), 0f, 3, Dulse);
                HungPot(0.15f, 0.36f, 0.45f, 0.2f, CityLooks.OldLog);
                CapGrowth.Boulder(g, V(0.15f, 0.62f, 0.45f), V(0.14f, 0.03f, 0.14f), 0f, 3, CityLooks.Madder);
                Peg(1.76f, -0.7f, 0.7f);
                for (int k = 0; k < 9; k++) Skein(V(-0.6f + 0.15f * k, 1.74f, 0.14f), 0.5f + 0.14f * (k % 3), new[] { Dulse, CityLooks.Madder, CityLooks.DulseWeave, CityLooks.Linen }[k % 4], 0.055f);
                break;
            case GiantWork.Pilot:
                foreach (float y in new[] { 0.78f, 1.7f }) Peg(y, -0.72f, 0.72f);
                for (int k = 0; k < 9; k++) Stick(V(-0.62f + 1.2f * U(k), 0.82f + 0.2f * U(k + 20), 0.11f), V(-0.62f + 1.2f * U(k + 40), 1.4f + 0.28f * U(k + 60), 0.12f), 0.01f, CityLooks.Bleached);
                for (int k = 0; k < 5; k++) g.Tube(Enumerable.Range(0, 9).Select(i => V(-0.62f + 0.155f * i, 0.95f + 0.16f * k + 0.09f * Mathf.Sin(0.4f * i + k), 0.125f)).ToArray(), _ => 0.009f, 4, (_, _) => Thicket);
                for (int k = 0; k < 11; k++) CapGrowth.Puffball(g, V(-0.58f + 1.15f * U(k + 80), 0.9f + 0.7f * U(k + 90), 0.13f), k == 4 ? 0.055f : 0.026f, k, k == 4 ? Dulse : Pearl);
                break;
            case GiantWork.BoatLash:
                foreach (float x in new[] { -0.62f, 0.62f }) Hook(x, 1.62f, 0.16f, 0.022f);
                for (int k = 0; k < 3; k++)
                {
                    Stick(V(-0.85f, 1.6f - 0.14f * k, 0.12f), V(0.62f, 1.62f - 0.14f * k, 0.14f), 0.022f);
                    g.Leaf(2, 4, (i, j) => V(0.6f + 0.1f * j, 1.62f - 0.14f * k + (i - 1f) * 0.06f * Mathf.Sin(Mathf.PI * (0.2f + 0.2f * j)), 0.14f), Thicket);
                }
                GiantLandingYards.Stack(g, V(-0.35f, 0.02f, 0.42f), 4, number, 0.6f);
                for (int k = 0; k < 4; k++) g.Tube(Enumerable.Range(0, 8).Select(i => V(0.12f + 0.12f * k, 0.35f + 0.5f * Mathf.Sin(0.4f * i), 0.12f + 0.5f * Mathf.Cos(0.4f * i) * 0.8f + 0.1f)).ToArray(), _ => 0.018f, 5, (_, _) => WornThicket);
                break;
            case GiantWork.Fish:
                Peg(1.78f, -0.75f, 0.75f);
                for (int k = 0; k < 9; k++) GiantLandingWorks.Fish(g, V(-0.66f + 0.165f * k, 1.77f, 0.16f), 0.36f + 0.16f * (k % 3), number + k);
                HungBoard(0.55f, 0.72f, 0.24f, 0.62f, 4);
                GiantLandingWorks.Fish(g, V(-0.2f, 1.3f, 0.45f), 0.34f, 2);
                CapGrowth.Boulder(g, V(0.2f, 0.8f, 0.43f), V(0.2f, 0.05f, 0.1f), 10f, 3, CityLooks.Slate);
                GiantLandingYards.Basket(g, V(-0.5f, 0.01f, 0.4f), 0.22f, number, CityLooks.Linen);
                break;
            case GiantWork.Watch:
                Peg(1.66f, -0.6f, 0.6f);
                g.Tube(Enumerable.Range(0, 14).Select(i => V(-0.35f + 0.26f * Mathf.Cos(0.42f * i) * (1f - 0.05f * i), 1.32f + 0.24f * Mathf.Sin(0.42f * i) * (1f - 0.05f * i), 0.13f + 0.008f * i)).ToArray(), t => 0.1f - 0.08f * t, 9, (i, _) => i % 3 == 0 ? CityLooks.OldLog : Pearl);
                for (int k = 0; k < 3; k++) Lamp(0.15f + 0.25f * k, 1.2f, 0.3f, 0.09f);
                Cloth(V(-0.6f, 1.02f, 0.12f), V(0.1f, 1.02f, 0.12f), 0.6f, Dulse);
                Skein(V(0.5f, 1.05f, 0.14f), 0.6f, Great, 0.07f);
                break;
            case GiantWork.Selling:
                HungPot(-0.5f, 0.5f, 0.42f, 0.2f, CityLooks.OldLog, Pearl);
                Hook(0.15f, 1.3f, 0.45f, 0.016f);
                Stick(V(-0.2f, 1.3f, 0.45f), V(0.5f, 1.26f, 0.45f), 0.016f, Pearl);
                foreach (float s in new[] { -0.19f, 0.48f })
                {
                    for (int k = 0; k < 3; k++) Cord(V(s, 1.28f, 0.45f), V(s + 0.11f * Mathf.Cos(2.1f * k), 0.92f, 0.45f + 0.11f * Mathf.Sin(2.1f * k)), 0.007f);
                    Lathe(V(s, 0.9f, 0.45f), CityLooks.OldScale, 11, (0.06f, 0f), (0.13f, 0.03f), (0.12f, 0.03f), (0.002f, 0.008f));
                }
                Peg(1.7f, -0.7f, 0.7f);
                for (int k = 0; k < 4; k++) In(V(-0.5f + 0.33f * k, 1.4f, 0.13f), 0f, () => ShownScale(0.27f, k % 2 == 0 ? Scale : GiantGrowth.WornScale));
                break;
            case GiantWork.Water:
                g.Tube(Enumerable.Range(0, 9).Select(i => V(-0.6f + 0.15f * i, 1.5f + 0.1f * Mathf.Sin(Mathf.PI * i / 8f), 0.14f)).ToArray(), t => 0.035f + 0.02f * Mathf.Sin(Mathf.PI * t), 7, (_, _) => CityLooks.OldLog);
                foreach (float x in new[] { -0.5f, 0.5f }) HungSkin(x, 0.55f, 0.2f, 0.75f);
                HungSkin(0f, 0.5f, 0.42f, 0.55f, CityLooks.OldLog);
                Lathe(V(-0.15f, 0.01f, 0.55f), CityLooks.OldScale, 13, (0.12f, 0f), (0.26f, 0.12f), (0.24f, 0.12f), (0.002f, 0.04f));
                break;
            case GiantWork.Barnacles:
                Peg(1.55f, -0.6f, 0.6f);
                for (int k = 0; k < 4; k++)
                {
                    Stick(V(-0.45f + 0.28f * k, 1.53f, 0.13f), V(-0.45f + 0.28f * k, 1.05f, 0.13f), 0.018f, CityLooks.OldLog);
                    CapGrowth.Boulder(g, V(-0.45f + 0.28f * k, 1f, 0.13f), V(0.05f, 0.05f, 0.09f), 0f, k, CityLooks.Slate);
                }
                for (int k = 0; k < 2; k++) GiantLandingYards.Basket(g, V(-0.35f + 0.6f * k, 0.01f, 0.38f), 0.24f, number + k, Barnacle);
                break;
            default:
                Peg(1.74f, -0.7f, 0.7f);
                Cloth(V(-0.55f, 1.72f, 0.14f), V(0.35f, 1.72f, 0.14f), 0.95f, CityLooks.Linen);
                foreach (var (x, y, look) in new[] { (-0.4f, 1.45f, Dulse), (0f, 1.2f, CityLooks.Woad), (-0.2f, 1.02f, CityLooks.DriedWeed), (0.15f, 1.52f, CityLooks.Madder) }) g.Leaf(1, 1, (i, j) => V(x + 0.17f * i, y + 0.15f * j, 0.215f), look);
                GiantLandingYards.Basket(g, V(0.42f, 0.01f, 0.4f), 0.2f, number, who.second);
                for (int k = 0; k < 4; k++) Lathe(V(-0.5f + 0.17f * k, 0.6f, 0.14f), k % 2 == 0 ? who.cover : Great, 8, (0.02f, 0f), (0.055f, 0.03f), (0.055f, 0.1f), (0.02f, 0.13f));
                Board(-0.6f, 0.1f, 0.56f, 0.06f, 0.22f, 2);
                foreach (float x in new[] { -0.55f, 0.05f }) Cord(V(x, 0.56f, 0.2f), V(x, 1f, 0.04f), 0.014f);
                break;
        }
    }

    void ShownScale(float size, string look)
    {
        g.Sheet(6, 5, (i, j) =>
        {
            float a = i / 3f - 1f, b = j / 5f, narrow = b < 0.45f ? 0.8f + 0.42f * b : Mathf.Sqrt(Mathf.Max(0.02f, 1f - Mathf.Pow((b - 0.45f) / 0.58f, 2.4f)));
            return V(a * 0.5f * size * narrow, size * (0.6f - 1.2f * b), 0.1f * size * (1f - a * a));
        }, (i, j) => j == 4 || i is 0 or 5 ? CityLooks.ScaleEdge : look, false, true);
        Cord(V(0f, size * 0.6f, 0.02f), V(0f, size * 0.6f + 0.12f, 0f), 0.01f);
    }

    public void Own(string home)
    {
        switch (home)
        {
            case "the ropewalker's house": GiantGrowth.Fist(g, V(0f, 0.42f, 0.42f), 0.36f, 4, false); break;
            case "the knot maker's house":
                g.Leaf(1, 1, (i, j) => V(-0.6f + 1.2f * i, 0.65f + 1.05f * j, 0.06f), CityLooks.OldLog);
                for (int k = 0; k < 15; k++) In(V(-0.46f + 0.23f * (k % 5), 0.85f + 0.32f * (k / 5), 0.11f), 0f, () => { if (k % 3 == 0) GiantGrowth.Fist(g, Vector3.zero, 0.075f, k, false); else g.Tube(Enumerable.Range(0, 19).Select(i => V(0.08f * Mathf.Sin((1 + k % 2) * 0.35f * i), 0.08f * Mathf.Sin((2 + k % 3) * 0.35f * i + 0.5f), 0.02f * Mathf.Cos(1.05f * i))).ToArray(), _ => 0.014f, 5, (_, _) => k % 4 == 1 ? Dulse : Great); });
                break;
            case "the scale mender's house": In(V(0f, 1.2f, 0.1f), 0f, () => ShownScale(0.95f, CityLooks.HidePale)); break;
            case "the drum maker's house":
                g.Sheet(18, 3, (i, j) => V(Mathf.Cos(Round * i / 18f) * 0.45f, 1.2f + Mathf.Sin(Round * i / 18f) * 0.45f, 0.08f + 0.09f * j), (_, _) => CityLooks.OldLog, true, true);
                g.Sheet(18, 2, (i, j) => V(Mathf.Cos(Round * i / 18f) * 0.45f * (1f - j / 2f), 1.2f + Mathf.Sin(Round * i / 18f) * 0.45f * (1f - j / 2f), 0.34f), (_, _) => CityLooks.HidePale, true, true, (i, _) => i is 3 or 4);
                break;
            case "the weed weaver's house":
                Stick(V(-0.55f, 1.8f, 0.1f), V(0.55f, 1.8f, 0.1f), 0.03f);
                GiantGrowth.Woven(g, (u, v) => V(-0.45f + 0.9f * u, 0.85f + 0.93f * v, 0.1f), 18, 18, 0.004f, CityLooks.DulseWeave, CityLooks.Bleached);
                break;
            case "the girth-keeper's house": foreach (float x in new[] { -0.08f, 0.1f }) g.Tube(new[] { V(x, 1.5f, 0.12f), V(x, 1.25f, 0.13f), V(x, 1.2f, 0.17f), V(x, 1.19f, 0.32f) }, t => 0.07f - 0.02f * t, 8, (_, _) => CityLooks.OldLog); break;
            case "the scale-gatherer's house":
                In(V(0f, 1.35f, 0.12f), 0f, () => ShownScale(0.5f, CityLooks.OldScale));
                for (int k = 0; k < 14; k++) CapGrowth.Puffball(g, V(0.38f * Mathf.Cos(Round * k / 14f), 1.34f + 0.42f * Mathf.Sin(Round * k / 14f), 0.08f), 0.028f, k, Pearl);
                break;
            case "the oldest rider's house":
                GiantGrowth.KnottedCord(g, V(0f, 1.95f, 0.12f), 1.6f, 9, 7, Dulse);
                GiantGrowth.Fist(g, V(0f, 0.36f, 0.14f), 0.1f, 2, false);
                for (int k = 0; k < 6; k++) GiantGrowth.KnottedCord(g, V(-0.42f + 0.14f * k + (k > 2 ? 0.14f : 0f), 1.9f, 0.1f), 0.4f + 0.1f * (k % 3), 4, k, CityLooks.Linen);
                break;
            case "the pearl picker's house":
                HungPot(0f, 0.95f, 0.28f, 0.13f, CityLooks.Linen);
                CapGrowth.Puffball(g, V(0f, 1.2f, 0.28f), 0.075f, 1, CityLooks.Slate);
                break;
            case "the net mender's house":
                CapGrowth.Puffball(g, V(0f, 1.25f, 0.24f), 0.17f, 1, CityLooks.Woad);
                GiantGrowth.Net(g, (u, v) => V(0f, 1.25f, 0.24f) + V(Mathf.Cos(Round * u) * Mathf.Cos(3f * v - 1.5f), Mathf.Sin(3f * v - 1.5f), Mathf.Sin(Round * u) * Mathf.Cos(3f * v - 1.5f)) * 0.185f, 8, 6, 0.006f);
                Hook(0f, 1.42f, 0.24f);
                break;
            case "the goat herd's house":
                CapGrowth.Boulder(g, V(0f, 1.3f, 0.12f), V(0.1f, 0.16f, 0.1f), 0f, 1, CityLooks.Linen);
                foreach (float s in new[] { -1f, 1f }) g.Tube(Enumerable.Range(0, 10).Select(i => V(s * (0.06f + 0.05f * i), 1.42f + 0.32f * Mathf.Sin(0.32f * i), 0.14f + 0.02f * i)).ToArray(), t => 0.045f * (1.1f - t), 7, (i, _) => i % 2 == 0 ? CityLooks.OldLog : CityLooks.HidePale);
                break;
            case "the oil seller's house": Lamp(0f, 1.05f, 0.35f, 0.21f); break;
            case "the twins' house":
                foreach (float x in new[] { -0.27f, 0.27f })
                {
                    Cloth(V(x - 0.16f, 1.72f, 0.12f), V(x + 0.16f, 1.72f, 0.12f), 0.8f, x < 0f ? CityLooks.DulseWeave : CityLooks.Woad);
                    Bowl(V(x, 0.48f, 0.3f), 0.1f, Pearl);
                }
                HungBoard(0.45f, 0.44f, 0.18f, 0.42f, 3);
                break;
            case "the diver's house":
                CapGrowth.Boulder(g, V(0f, 0.24f, 0.36f), V(0.24f, 0.26f, 0.22f), 0f, 9, CityLooks.HideDark);
                GiantGrowth.Turns(g, V(0f, 0.26f, 0.36f), Vector3.forward, 0.24f, 3, 0.022f, Dulse);
                Hook(0f, 0.5f, 0.36f, 0.035f, Great);
                break;
            case "the far reeve's house":
                Peg(1.62f, -0.5f, 0.5f);
                for (int k = 0; k < 18; k++) CapGrowth.Boulder(g, V(-0.42f + 0.17f * (k % 6), 0.95f + 0.25f * (k / 6), 0.1f), V(0.055f, 0.045f, 0.06f), 0f, k, k == 11 ? Dulse : Scale);
                break;
            case "the basket maker's house": GiantLandingYards.Basket(g, V(0f, 0.01f, 0.5f), 0.47f, 5, CityLooks.DriedWeed); break;
            case "the cord dyer's house":
                Skein(V(0f, 1.8f, 0.16f), 1.15f, CityLooks.RedBoard, 0.13f);
                break;
            case "the last house": Lamp(0f, 1.3f, 0.25f, 0.24f); break;
            case "the pilot's house":
                g.Leaf(6, 4, (i, j) => V(-0.42f + 0.14f * i, 1.7f - 0.2f * j, 0.08f + 0.02f * Mathf.Sin(i + j)), CityLooks.Linen);
                for (int k = 0; k < 7; k++) CapGrowth.Boulder(g, V(-0.3f + 0.6f * U(k + 5), 1.05f + 0.5f * U(k + 15), 0.11f), V(0.05f, 0.04f, 0.012f), 40f * k, k, k == 3 ? Dulse : CityLooks.OldWeed);
                break;
            case "the boat lasher's house":
                In(V(0f, 1.05f, 0.24f), 90f, () => g.Leaf(8, 10, (i, j) => { float v = j / 5f - 1f, full = Mathf.Sqrt(Mathf.Max(0f, 1f - v * v)); return V(0.13f * full * (i / 4f - 1f), -0.1f * full * (1f - Mathf.Pow(i / 4f - 1f, 2f)) + 0.05f * v * v, 0.4f * v); }, Scale));
                Stick(V(0.05f, 1f, 0.24f), V(0.05f, 1.5f, 0.24f), 0.01f);
                g.Leaf(1, 1, (i, j) => V(0.05f - 0.26f * i * (1f - 0.8f * j), 1.12f + 0.34f * j, 0.24f), CityLooks.DulseWeave);
                foreach (float x in new[] { -0.36f, 0.36f }) Hook(x, 1.09f, 0.24f, 0.01f);
                break;
            case "the fishmonger's house":
                foreach (float s in new[] { -1f, 1f }) g.Tube(Enumerable.Range(0, 11).Select(i => V(0.42f * Mathf.Cos(0.314f * i), 1.32f + s * 0.38f * Mathf.Sin(0.314f * i), 0.12f)).ToArray(), _ => 0.035f, 6, (_, _) => CityLooks.Linen);
                for (int k = 1; k < 10; k++) foreach (float s in new[] { -1f, 1f }) g.Tube(new[] { V(0.4f * Mathf.Cos(0.314f * k), 1.32f + s * 0.36f * Mathf.Sin(0.314f * k), 0.13f), V(0.33f * Mathf.Cos(0.314f * k), 1.32f + s * 0.24f * Mathf.Sin(0.314f * k), 0.17f) }, t => 0.026f * (1.1f - t), 5, (_, _) => Pearl);
                break;
            case "the harbour watch's house": g.Tube(Enumerable.Range(0, 20).Select(i => V((0.05f + 0.022f * i) * Mathf.Cos(0.62f * i), 1.3f + (0.05f + 0.022f * i) * Mathf.Sin(0.62f * i), 0.12f + 0.01f * i)).ToArray(), t => 0.02f + 0.1f * t, 9, (i, _) => i % 3 == 0 ? CityLooks.HidePale : Pearl); break;
            case "the pearl seller's house": for (int k = 0; k < 13; k++) for (int j = 0; j < 15; j++) CapGrowth.Puffball(g, V(-0.48f + 0.08f * k, 1.85f - 0.095f * j, 0.16f + 0.02f * Mathf.Sin(k + 0.7f * j)), 0.017f, j, (k * 3 + j) % 11 == 0 ? Dulse : Pearl); break;
            case "the blowhole cook's house":
                HungPot(0f, 0.72f, 0.32f, 0.2f, CityLooks.Slate, Dulse);
                g.Tube(new[] { V(0.14f, 0.94f, 0.32f), V(0.3f, 1f, 0.34f), V(0.36f, 1.14f, 0.36f) }, t => 0.04f - 0.022f * t, 7, (_, _) => CityLooks.Slate);
                break;
            case "the scale seller's house":
                Stick(V(0f, 0.75f, 0.2f), V(0f, 1.75f, 0.16f), 0.03f);
                Stick(V(-0.32f, 1.5f, 0.2f), V(0.32f, 1.5f, 0.2f), 0.03f);
                for (int j = 0; j < 7; j++) for (int k = 0; k < 6; k++) In(V(-0.3f + 0.12f * k + 0.05f * (j % 2), 1.44f - 0.11f * j, 0.27f - 0.008f * Mathf.Pow(k - 2.5f, 2f)), 0f, () => ShownScale(0.14f, (j + k) % 4 == 0 ? CityLooks.OldScale : Scale));
                break;
            case "the breath-counter's house":
                for (int k = 0; k < 24; k++) GiantGrowth.KnottedCord(g, V(-0.6f + 0.052f * k, 1.92f, 0.08f + 0.02f * (k % 2)), 1.3f, 6 + k % 5, k, k == 17 ? Dulse : k % 2 == 0 ? CityLooks.Bleached : Great);
                break;
            case "the big family's house":
                Cord(V(-0.7f, 1.72f, 0.2f), V(0.7f, 1.72f, 0.2f), 0.016f, null, 0.06f);
                for (int k = 0; k < 5; k++) Cloth(V(-0.62f + 0.26f * k, 1.67f, 0.2f), V(-0.42f + 0.26f * k, 1.67f, 0.2f), 0.22f + 0.05f * k, k % 2 == 0 ? CityLooks.DulseWeave : CityLooks.Bleached);
                break;
            case "the barnacle breaker's hut":
                CapGrowth.Boulder(g, V(0f, 1.25f, 0.15f), V(0.16f, 0.09f, 0.1f), 0f, 1, CityLooks.Slate);
                foreach (float x in new[] { -0.09f, 0f, 0.09f }) Stick(V(x * 0.6f, 1.22f, 0.15f), V(x * 2.4f, 0.75f, 0.15f), 0.016f, CityLooks.OldLog);
                break;
            case "the ferry boy's hut":
                Stick(V(-0.55f, 1.3f, 0.1f), V(0.25f, 1.42f, 0.1f), 0.024f, CityLooks.OldLog);
                g.Leaf(2, 5, (i, j) => V(0.22f + 0.09f * j, 1.42f + 0.012f * j + (i - 1f) * 0.08f * Mathf.Sin(Mathf.PI * (0.2f + 0.16f * j)), 0.1f), CityLooks.OldLog);
                for (int k = 0; k < 6; k++) GiantGrowth.Turns(g, V(-0.45f + 0.1f * k, 1.315f + 0.015f * k, 0.1f), Vector3.right, 0.028f, 1, 0.008f, k % 2 == 0 ? Dulse : Pearl);
                break;
            case "the widow's hut":
                foreach (float x in new[] { -0.1f, 0.1f }) Lathe(V(x, 0.92f, 0.26f), x < 0f ? Pearl : CityLooks.OldLog, 9, (0.04f, 0f), (0.055f, 0.08f), (0.05f, 0.13f), (0.03f, 0.12f), (0.002f, 0.03f));
                HungBoard(0.28f, 0.88f, 0.14f, 0.38f, 3);
                break;
            case "the cord picker's hut":
                CapGrowth.Puffball(g, V(0f, 0.36f, 0.42f), 0.34f, 3, Great);
                for (int k = 0; k < 9; k++) GiantGrowth.Turns(g, V(0f, 0.4f, 0.42f), V(Mathf.Cos(1.1f * k), Mathf.Sin(1.7f * k), Mathf.Sin(1.1f * k)), 0.34f, 1, 0.014f, k % 3 == 0 ? Dulse : k % 3 == 1 ? CityLooks.Rope : CityLooks.Bleached);
                break;
            case "the water carrier's hut": g.Tube(Enumerable.Range(0, 11).Select(i => V(-0.5f + 0.1f * i, 1.42f + 0.12f * Mathf.Sin(Mathf.PI * i / 10f) - 0.07f * Mathf.Exp(-Mathf.Pow((i - 5f) / 1.2f, 2f)), 0.12f)).ToArray(), t => 0.04f + 0.025f * Mathf.Sin(Mathf.PI * t), 7, (_, _) => CityLooks.OldLog); break;
            case "the scale washer's hut": In(V(0f, 1.3f, 0.1f), 0f, () => ShownScale(0.62f, CityLooks.ScaleInner)); break;
            case "the weed cutter's hut":
                Skein(V(0f, 1.2f, 0.18f), 0.36f, CityLooks.DriedWeed, 0.08f);
                CapGrowth.Puffball(g, V(0f, 1.26f, 0.18f), 0.075f, 1, CityLooks.Bleached);
                foreach (float s in new[] { -1f, 1f })
                {
                    Stick(V(0f, 1.12f, 0.18f), V(s * 0.17f, 1f, 0.2f), 0.02f, CityLooks.DriedWeed);
                    Stick(V(s * 0.04f, 0.88f, 0.18f), V(s * 0.08f, 0.7f, 0.2f), 0.024f, CityLooks.DriedWeed);
                }
                Hook(0f, 1.32f, 0.18f, 0.01f, Dulse);
                break;
            case "the goat boy's hut":
                CapGrowth.Boulder(g, V(0f, 0.12f, 0.42f), V(0.38f, 0.1f, 0.3f), 0f, 2, CityLooks.DriedWeed);
                g.Tube(new[] { V(-0.2f, 0.28f, 0.42f), V(-0.05f, 0.3f, 0.42f), V(0.12f, 0.29f, 0.42f), V(0.2f, 0.36f, 0.44f) }, t => 0.1f - 0.02f * t, 9, (_, _) => CityLooks.Linen);
                CapGrowth.Boulder(g, V(0.27f, 0.42f, 0.47f), V(0.09f, 0.06f, 0.06f), 0f, 2, CityLooks.Linen);
                foreach (float s in new[] { -1f, 1f }) g.Leaf(1, 1, (i, j) => V(0.22f - 0.05f * i, 0.45f - 0.05f * j, 0.47f + s * (0.05f + 0.07f * j)), CityLooks.HidePale);
                break;
            default:
                Lathe(V(0f, 1.1f, 0.25f), Pearl, 12, (0.05f, 0f), (0.03f, 0.05f), (0.1f, 0.12f), (0.11f, 0.24f), (0.095f, 0.23f), (0.002f, 0.1f));
                HungBoard(0.22f, 1.06f, 0.14f, 0.36f, 2);
                break;
        }
    }
}
