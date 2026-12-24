using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands in the giant landing's rooms (docs/design/studies/city-from-ground/quarters/giant/inside.md), and nothing stands: a floor that rises and falls lets nothing keep its feet, so every piece hangs from the roof or is tied to the wall. Each is drawn in its own frame, x along the wall it belongs to, z out from it into the room, y up from the floor: the hammock, the fire basket over its tray, the hung table and its sling seats, the breath bell (its tongue so light that a breath carries bell and tongue together and says nothing, and a stir rings it), the net store, the tied shelf, each household's work (GiantWork) and the one thing that is only theirs, by the home's name.
public sealed partial class GiantThings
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
}
