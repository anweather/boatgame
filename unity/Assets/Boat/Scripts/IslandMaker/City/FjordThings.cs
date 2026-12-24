using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What stands in the fjord town's homes, each a box on the floor and the way it is drawn (HulkThing, HulkCraft: x along the wall it stands against, z into the room, y up): the iron stove with wet mittens over it and the open hearth of the poor, its bench, the bed built like a cupboard with a curtain, the low bed of a loft, the long table, the painted cupboard and chest, oars and coats in the hall, the bench of water buckets; the work each kind of household lives by; and the one thing that is only theirs. Boards and panels are the kit's own boxes, so a wall's grain runs on them; what is turned, woven or hung is grown.
public static class FjordThings
{
    const string Old = CityLooks.OldPlank, Worn = CityLooks.WornPlank, Fresh = CityLooks.FreshPlank, Dark = CityLooks.DarkWood, Iron = CityLooks.Soot, Brass = CityLooks.Gilding, Copper = CityLooks.Copper, Linen = CityLooks.Linen, Wool = CityLooks.Cloth, Rope = CityLooks.OldRope, Bone = CityLooks.BoneIvory, Clay = CityLooks.Clay, DriedFish = CityLooks.Stockfish;
    const float Round = 2f * Mathf.PI;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static Quaternion Roll(float d) => Quaternion.Euler(0f, 0f, d);

    static Quaternion Yaw(float d) => Quaternion.Euler(0f, d, 0f);

    public static void FjordBoard(this HulkCraft c, string look, Vector3 at, Vector3 size, Quaternion? turn = null)
    {
        bool was = c.r.Within;
        c.r.Within = true;
        c.r.Add(SolidShape.Box, look, c.Out(at), size, c.g.turn * (turn ?? Quaternion.identity));
        c.r.Within = was;
    }

    static void FjordTurned(this HulkCraft c, Vector3 foot, string look, int sides, params (float up, float round)[] rings) => c.g.Tube(rings.Select(q => foot + Vector3.up * q.up).ToArray(), t => rings[Mathf.RoundToInt(t * (rings.Length - 1))].round, sides, (_, _) => look);

    static void FjordRing(this HulkCraft c, Vector3 at, Vector3 x, Vector3 y, float round, float thick, string look, int parts = 12) => c.g.Tube(Enumerable.Range(0, parts + 1).Select(k => at + (x * Mathf.Cos(Round * k / parts) + y * Mathf.Sin(Round * k / parts)) * round).ToArray(), _ => thick, 5, (_, _) => look, null, false);

    static void FjordDisc(this HulkCraft c, Vector3 at, Vector3 way, float round, float thick, string look, int sides = 12) => c.g.Tube(new[] { at - way * thick * 0.5f, at + way * thick * 0.5f }, _ => round, sides, (_, _) => look);

    static float FjordOverhead(this HulkCraft c, float x, float z)
    {
        var at = c.Out(V(x, 0f, z));
        return c.room.roof == null ? c.room.high : c.room.roof(new Vector2(at.x, at.z));
    }

    static void Legs(HulkCraft c, string look, float wide, float z0, float z1, float high, float thick = 0.06f)
    {
        foreach (float x in new[] { -wide * 0.5f + thick, wide * 0.5f - thick })
            foreach (float z in new[] { z0 + thick * 0.6f, z1 - thick * 0.6f }) c.FjordBoard(look, V(x, high * 0.5f, z), V(thick, high, thick));
    }

    static void Panel(HulkCraft c, string frame, string field, Vector3 at, float wide, float high, float deep = 0.02f)
    {
        c.FjordBoard(field, at, V(wide, high, deep));
        foreach (float s in new[] { -1f, 1f })
        {
            c.FjordBoard(frame, at + V(s * (wide * 0.5f - 0.03f), 0f, deep * 0.6f), V(0.06f, high, deep));
            c.FjordBoard(frame, at + V(0f, s * (high * 0.5f - 0.03f), deep * 0.6f), V(wide - 0.12f, 0.06f, deep));
        }
    }

    static void Rose(HulkCraft c, Vector3 at, float size, string petal)
    {
        for (int k = 0; k < 5; k++)
        {
            float a = Round * k / 5f + 0.3f;
            c.FjordDisc(at + V(Mathf.Cos(a), Mathf.Sin(a), 0f) * size * 0.5f, Vector3.forward, size * 0.36f, 0.008f, petal, 7);
        }
        c.FjordDisc(at + V(0f, 0f, 0.006f), Vector3.forward, size * 0.24f, 0.01f, CityLooks.Saffron, 7);
        foreach (float s in new[] { -1f, 1f }) c.g.Tube(new[] { at + V(s * size * 0.8f, -size * 0.2f, 0f), at + V(s * size * 1.35f, 0f, 0f), at + V(s * size * 1.8f, size * 0.42f, 0f) }, t => size * 0.02f + size * 0.13f * Mathf.Sin(Mathf.PI * t), 5, (_, _) => CityLooks.LeafDeep);
    }

    static void Coat(HulkCraft c, Vector3 hook, float drop, string look, bool arms = true)
    {
        c.Spar(Dark, hook + V(0f, 0f, -0.1f), hook + V(0f, 0.03f, 0.02f), 0.022f, 5);
        c.g.Tube(new[] { hook, hook - V(0f, 0.06f, -0.01f), hook - V(0f, 0.16f, -0.02f), hook - V(0f, 0.5f * drop, -0.02f), hook - V(0f, drop, -0.01f) }, t => t < 0.1f ? 0.035f : t < 0.3f ? 0.09f : t < 0.6f ? 0.15f : t < 0.9f ? 0.135f : 0.17f, 9, (_, _) => look, (a, t) => (0.62f + 0.38f * Mathf.Abs(Mathf.Cos(a))) * (1f + 0.1f * t * Mathf.Sin(4f * a + c.seed)));
        if (!arms) return;
        foreach (float s in new[] { -1f, 1f }) c.g.Tube(new[] { hook + V(s * 0.1f, -0.13f, 0.02f), hook + V(s * 0.19f, -0.3f, 0.04f), hook + V(s * 0.2f, -0.66f, 0.05f) }, t => 0.062f - 0.014f * t, 7, (_, _) => look);
    }

    static void Sock(HulkCraft c, Vector3 at, float size, string look, bool mitten)
    {
        if (mitten)
        {
            c.g.Tube(new[] { at, at - V(0f, 0.45f, 0f) * size, at - V(0f, 0.75f, 0f) * size, at - V(0f, 1.05f, 0f) * size }, t => size * (t < 0.3f ? 0.2f : t < 0.9f ? 0.27f : 0.12f), 7, (_, _) => look);
            c.g.Tube(new[] { at + V(0.16f, -0.5f, 0f) * size, at + V(0.38f, -0.72f, 0f) * size }, t => size * (0.13f - 0.05f * t), 6, (_, _) => look);
            return;
        }
        c.g.Tube(new[] { at, at - V(0f, 0.5f, 0f) * size, at - V(0f, 1.1f, 0f) * size, at - V(0f, 1.42f, 0f) * size, at + V(0.1f, -1.58f, 0f) * size, at + V(0.36f, -1.62f, 0f) * size, at + V(0.62f, -1.62f, 0f) * size }, t => size * (t < 0.2f ? 0.24f : t < 0.6f ? 0.2f : 0.17f), 9, (_, _) => look, (a, _) => 0.72f + 0.28f * Mathf.Abs(Mathf.Cos(a)));
    }

    static void Mug(HulkCraft c, Vector3 at, string look)
    {
        c.g.Tube(new[] { at, at + Vector3.up * 0.1f }, _ => 0.036f, 8, (_, _) => look);
        c.FjordRing(at + V(0.045f, 0.05f, 0f), Vector3.right, Vector3.up, 0.024f, 0.007f, look, 6);
    }

    static void Candle(HulkCraft c, Vector3 at, string stick, float shine = 0.55f)
    {
        c.FjordTurned(at, stick, 9, (0f, 0.055f), (0.015f, 0.055f), (0.03f, 0.018f), (0.12f, 0.016f), (0.135f, 0.03f), (0.15f, 0.03f));
        c.g.Tube(new[] { at + Vector3.up * 0.15f, at + Vector3.up * 0.27f }, _ => 0.013f, 7, (_, _) => Bone);
        c.g.Tube(new[] { at + Vector3.up * 0.275f, at + Vector3.up * 0.295f, at + Vector3.up * 0.335f }, t => 0.003f + 0.011f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.25f + t)), 6, (_, _) => CityLooks.LampFlame);
        c.lit.small.Add((c.Out(at + Vector3.up * 0.33f), shine, CityLooks.LampFlame));
    }

    static void Stockfish(HulkCraft c, Vector3 at, float size, int number)
    {
        float lean = 8f * (c.U(number, 9711) - 0.5f);
        var by = Quaternion.Euler(0f, 70f * (c.U(number, 9712) - 0.5f), lean);
        Vector3 P(float x, float y, float z) => at + by * (V(x, y, z) * size);
        foreach (float s in new[] { -1f, 1f })
        {
            c.g.Leaf(2, 5, (i, j) =>
            {
                float t = j / 5f, wide = 0.05f + 0.17f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.1f + 0.78f * t));
                return P(s * (0.012f + wide * i / 2f), -0.12f - 0.9f * t, 0.05f * Mathf.Sin(Mathf.PI * i / 2f) + 0.03f * i * Mathf.Sin(3f * t + number));
            }, number % 3 == 0 ? CityLooks.PaleHide : DriedFish, CityLooks.PaleHide);
            c.g.Leaf(1, 1, (i, j) => P(s * (0.02f + 0.1f * i * (1f - 0.5f * j)), 0.04f - 0.16f * j + 0.05f * i, 0f), DriedFish, DriedFish);
        }
        c.Rope(P(-0.02f, -0.1f, 0f), P(0f, 0.06f, 0f), 0f, 0.01f);
    }

    static void Fleece(HulkCraft c, Vector3 at, float wide, float deep, string look, float thick = 0.035f) => c.g.Sheet(18, 5, (i, j) =>
    {
        float a = Round * i / 18f, t = 1f - j / 5f, lump = 1f + 0.07f * Mathf.Sin(3f * a + c.seed) + 0.04f * Mathf.Sin(5f * a);
        return at + V(Mathf.Cos(a) * wide * 0.5f * t * lump, thick * Mathf.Sqrt(1f - t * t) - 0.03f * t * t * t + 0.004f * Mathf.Sin(6f * a + 7f * t) * t, Mathf.Sin(a) * deep * 0.5f * t * lump);
    }, (_, _) => look, true);

    static void Hide(HulkCraft c, Vector3 at, float wide, float deep, string look) => c.g.Sheet(28, 5, (i, j) =>
    {
        float a = Round * i / 28f, t = 1f - j / 5f, legs = Mathf.Pow(Mathf.Max(0f, -Mathf.Cos(4f * a)), 2f), neck = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(a)), 14f);
        float reach = 0.74f + 0.3f * legs + 0.26f * neck + 0.02f * Mathf.Sin(9f * a);
        return at + V(Mathf.Cos(a) * wide * 0.5f * t * reach, 0.022f * Mathf.Sqrt(Mathf.Max(0f, 1f - t * t)) + 0.003f * Mathf.Sin(11f * a + 9f * t), Mathf.Sin(a) * deep * 0.5f * t * reach);
    }, (_, _) => look, true);

    public static HulkThing Goods(FjordHousehold who, int number) => new("bales and casks waiting to be stowed", 1.7f, 1.5f, 1.1f, c =>
    {
        c.FjordBoard(Worn, V(0f, 0.05f, 0.75f), V(1.6f, 0.05f, 1.3f));
        string[] sacking = { CityLooks.OldSail, Linen, CityLooks.OldSail, who.second };
        for (int k = 0; k < 5; k++)
        {
            float x = k < 3 ? -0.5f + 0.5f * k : -0.26f + 0.5f * (k - 3), y = k < 3 ? 0.26f : 0.62f, z = 0.42f;
            var turn = Yaw(7f * (c.U(k + number, 9741) - 0.5f));
            c.FjordBoard(sacking[(k + number) % 4], V(x, y, z), V(0.46f, 0.35f, 0.54f), turn);
            foreach (float d in new[] { -0.12f, 0.12f }) c.FjordBoard(Rope, V(x + d, y, z), V(0.018f, 0.362f, 0.552f), turn);
        }
        for (int k = 0; k < 3; k++) RigShapes.Cask(c.g, V(-0.52f + 0.5f * k, 0.075f, 1.08f), 0.62f + 0.12f * (k % 2), 0.21f, false, 0f, k == 1 ? CityLooks.HullBrown : Worn, k == number % 3 ? DriedFish : null);
        c.Seat(V(0.5f, 0.45f, 0.42f));
    });

    static void Mattress(HulkCraft c, FjordHousehold who, string cover, float x0, float x1, float z0, float z1, float y, int heads)
    {
        c.FjordBoard(CityLooks.OldSail, V((x0 + x1) * 0.5f, y, (z0 + z1) * 0.5f), V(x1 - x0, 0.14f, z1 - z0));
        float w = z1 - z0;
        c.g.Sheet(7, 5, (i, j) =>
        {
            float u = i / 7f, v = j / 5f;
            return V(Mathf.Lerp(x0 + 0.46f, x1, u), y + 0.08f + 0.07f * Mathf.Sin(Mathf.PI * v) * (0.8f + 0.2f * Mathf.Sin(5f * u + c.seed)) - (j is 0 or 5 ? 0.1f : 0f), z0 + w * v);
        }, (i, _) => i == 0 ? Linen : i % 3 == 2 ? who.second : cover, false, true);
        for (int k = 0; k < heads; k++) c.g.Tube(new[] { V(x0 + 0.22f, y + 0.14f, z0 + w * (k + 0.1f) / heads), V(x0 + 0.22f, y + 0.16f, z0 + w * (k + 0.5f) / heads), V(x0 + 0.22f, y + 0.14f, z0 + w * (k + 0.9f) / heads) }, t => 0.05f + 0.06f * Mathf.Sin(Mathf.PI * t), 7, (_, _) => Linen);
    }

    static void Laundry(HulkCraft c, FjordHousehold who, float y, float z, float from, float to, int n)
    {
        c.Spar(Fresh, V(from - 0.05f, y, z), V(to + 0.05f, y, z), 0.028f, 6);
        string[] looks = { who.cloth, Linen, who.cover, Wool, who.second };
        for (int k = 0; k < n; k++)
        {
            float x = Mathf.Lerp(from + 0.06f, to - 0.1f, k / (float)Mathf.Max(1, n - 1));
            Sock(c, V(x, y - 0.01f, z), 0.27f, looks[(k / 2) % 5], k / 2 % 2 == 1);
        }
    }

    public static HulkThing Stove(FjordHousehold who) => new("the stove", 1.5f, 0.84f, 1.98f, c =>
    {
        c.FjordBoard(CityLooks.Slate, V(0f, 0.03f, 0.42f), V(1.3f, 0.06f, 0.82f));
        foreach (float x in new[] { -0.24f, 0.24f }) foreach (float z in new[] { 0.26f, 0.6f }) c.g.Tube(new[] { V(x, 0.05f, z), V(x * 1.1f, 0.12f, z), V(x, 0.24f, z) }, t => 0.03f + 0.012f * t, 6, (_, _) => Iron);
        c.FjordBoard(Iron, V(0f, 0.46f, 0.43f), V(0.66f, 0.46f, 0.5f));
        c.FjordBoard(Iron, V(0f, 0.7f, 0.43f), V(0.76f, 0.04f, 0.6f));
        c.FjordBoard(Iron, V(0f, 0.42f, 0.69f), V(0.34f, 0.3f, 0.03f));
        c.FjordBoard(CityLooks.HomeFlameLow, V(0f, 0.36f, 0.706f), V(0.24f, 0.1f, 0.006f));
        for (int k = 0; k < 6; k++) c.FjordBoard(Iron, V(-0.12f + 0.048f * k, 0.36f, 0.71f), V(0.016f, 0.12f, 0.012f));
        c.FjordDisc(V(0.12f, 0.45f, 0.72f), Vector3.forward, 0.022f, 0.03f, Brass, 8);
        foreach (float x in new[] { -0.26f, 0.26f }) c.FjordBoard(Iron, V(x, 0.46f, 0.685f), V(0.06f, 0.36f, 0.02f));
        c.FjordBoard(Iron, V(-0.02f, 0.94f, 0.34f), V(0.44f, 0.36f, 0.3f));
        c.FjordBoard(Iron, V(-0.02f, 1.14f, 0.34f), V(0.52f, 0.04f, 0.38f));
        c.g.Tube(new[] { V(-0.02f, 1.15f, 0.3f), V(-0.02f, 1.5f, 0.3f), V(-0.02f, c.FjordOverhead(-0.02f, 0.3f) + 0.06f, 0.3f) }, _ => 0.075f, 9, (_, _) => Iron, null, false);
        c.FjordDisc(V(-0.02f, 1.5f, 0.3f), Vector3.up, 0.09f, 0.03f, Iron, 9);
        string kettle = who.hand % 2 == 0 ? Copper : Iron;
        c.FjordTurned(V(0.24f, 0.72f, 0.55f), kettle, 12, (0f, 0.1f), (0.03f, 0.125f), (0.1f, 0.13f), (0.16f, 0.09f), (0.175f, 0.05f), (0.2f, 0.018f), (0.22f, 0.02f));
        c.g.Tube(new[] { V(0.34f, 0.78f, 0.55f), V(0.42f, 0.86f, 0.55f), V(0.46f, 0.89f, 0.55f) }, t => 0.024f - 0.012f * t, 6, (_, _) => kettle);
        c.g.Tube(new[] { V(0.15f, 0.88f, 0.55f), V(0.17f, 0.98f, 0.55f), V(0.31f, 0.98f, 0.55f), V(0.33f, 0.88f, 0.55f) }, _ => 0.009f, 5, (_, _) => kettle);
        Laundry(c, who, 1.72f, 0.62f, -0.62f, 0.62f, 5);
        foreach (float x in new[] { -0.66f, 0.66f }) c.Rope(V(x, 1.72f, 0.62f), V(x, c.FjordOverhead(x, 0.62f), 0.62f), 0f, 0.014f);
        c.FjordBoard(Worn, V(0.56f, 0.15f, 0.2f), V(0.34f, 0.3f, 0.36f));
        for (int k = 0; k < 7; k++) c.Spar(k % 2 == 0 ? CityLooks.Log : Fresh, V(0.46f + 0.07f * (k % 4), 0.33f + 0.07f * (k / 4), 0.04f), V(0.45f + 0.07f * (k % 4), 0.33f + 0.07f * (k / 4), 0.4f), 0.066f, 6);
        c.Fire(V(0f, 0.6f, 1f));
        c.lit.fireMost = 0.7f;
        c.lit.small.Add((c.Out(V(0f, 0.45f, 1f)), 0.4f, CityLooks.Ember));
    });

    public static HulkThing Hearth(FjordHousehold who) => new("the hearth", 1.5f, 1.05f, 1.98f, c =>
    {
        c.FjordBoard(CityLooks.Rubble, V(0f, 0.16f, 0.5f), V(1.44f, 0.32f, 1f));
        c.FjordBoard(CityLooks.Slate, V(0f, 0.34f, 0.5f), V(1.5f, 0.05f, 1.04f));
        c.FjordBoard(CityLooks.OldLimewash, V(0f, 0.95f, 0.06f), V(1.4f, 1.18f, 0.12f));
        c.FjordBoard(CityLooks.OldLimewash, V(-0.65f, 0.95f, 0.4f), V(0.12f, 1.18f, 0.62f));
        c.FjordBoard(Dark, V(0f, 1.5f, 0.7f), V(1.5f, 0.12f, 0.1f));
        float hood = c.FjordOverhead(0f, 0.3f) + 0.04f;
        for (int k = 0; k < 3; k++)
        {
            float y0 = Mathf.Lerp(1.55f, hood, k / 3f), y1 = Mathf.Lerp(1.55f, hood, (k + 1f) / 3f);
            Vector3 H(float s, float back, float y)
            {
                float t = Mathf.Sqrt((y - 1.55f) / Mathf.Max(0.1f, hood - 1.55f));
                return V(s * Mathf.Lerp(0.72f, 0.26f, t), y, back > 0f ? Mathf.Lerp(0.74f, 0.44f, t) : 0.02f);
            }
            void Side(Vector3 a, Vector3 b, Vector3 d, Vector3 e) { c.g.Facet(a, b, d, CityLooks.OldLimewash); c.g.Facet(a, d, e, CityLooks.OldLimewash); }
            Side(H(-1f, 1f, y0), H(1f, 1f, y0), H(1f, 1f, y1), H(-1f, 1f, y1));
            Side(H(-1f, 0f, y0), H(-1f, 1f, y0), H(-1f, 1f, y1), H(-1f, 0f, y1));
            Side(H(1f, 1f, y0), H(1f, 0f, y0), H(1f, 0f, y1), H(1f, 1f, y1));
        }
        foreach (var (x, z, a) in new[] { (-0.05f, 0.42f, 20f), (0.08f, 0.52f, -35f), (0f, 0.36f, 80f) })
        {
            var way = Quaternion.Euler(0f, a, 0f) * Vector3.right * 0.26f;
            c.Spar(Iron, V(x, 0.42f, z) - way, V(x, 0.45f, z) + way, 0.075f, 6);
        }
        for (int k = 0; k < 7; k++) c.FjordBoard(CityLooks.Ember, V(-0.14f + 0.05f * k, 0.385f, 0.4f + 0.05f * (k % 3)), V(0.06f, 0.03f, 0.05f), Yaw(37f * k));
        for (int k = 0; k < 7; k++)
        {
            float a = 2.4f * k, o = 0.03f + 0.018f * k, h = 0.3f - 0.022f * k;
            var foot = V(o * Mathf.Cos(a), 0.4f, 0.45f + o * Mathf.Sin(a));
            c.g.Tube(new[] { foot, foot + V(0.015f, h * 0.3f, 0f), foot + V(-0.01f, h * 0.7f, 0.01f), foot + V(0.01f, h, 0f) }, t => 0.004f + 0.034f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.2f + 0.8f * t)) * (1f - 0.5f * t), 6, (_, _) => k % 3 == 0 ? CityLooks.HomeFlameLow : CityLooks.HomeFlameHigh);
        }
        c.Spar(Iron, V(-0.55f, 0.36f, 0.18f), V(-0.55f, 1.4f, 0.18f), 0.03f, 5);
        c.Spar(Iron, V(-0.55f, 1.3f, 0.18f), V(0.02f, 1.3f, 0.45f), 0.025f, 5);
        c.Spar(Iron, V(0.02f, 1.3f, 0.45f), V(0.02f, 1.08f, 0.45f), 0.012f, 4);
        c.g.Tube(new[] { V(-0.12f, 0.94f, 0.45f), V(-0.09f, 1.06f, 0.45f), V(0.02f, 1.1f, 0.45f), V(0.13f, 1.06f, 0.45f), V(0.16f, 0.94f, 0.45f) }, _ => 0.008f, 5, (_, _) => Iron);
        c.FjordTurned(V(0.02f, 0.72f, 0.45f), Iron, 11, (0f, 0.08f), (0.04f, 0.14f), (0.12f, 0.165f), (0.2f, 0.14f), (0.23f, 0.155f), (0.235f, 0.12f));
        Laundry(c, who, 1.78f, 0.88f, -0.6f, 0.6f, 4);
        foreach (float x in new[] { -0.64f, 0.64f }) c.Rope(V(x, 1.78f, 0.88f), V(x, c.FjordOverhead(x, 0.88f), 0.88f), 0f, 0.014f);
        for (int k = 0; k < 6; k++) c.Spar(k % 2 == 0 ? CityLooks.Log : Fresh, V(0.36f, 0.41f + 0.075f * (k / 3), 0.16f + 0.09f * (k % 3)), V(0.68f, 0.41f + 0.075f * (k / 3), 0.16f + 0.09f * (k % 3)), 0.075f, 6);
        c.Fire(V(0f, 0.7f, 0.95f));
        c.lit.fireMost = 0.95f;
        c.lit.small.Add((c.Out(V(0f, 0.75f, 0.85f)), 0.6f, CityLooks.HomeFlameHigh));
    });

    public static HulkThing StoveBench(FjordHousehold who) => new("the bench by the stove", 1.3f, 0.44f, 0.95f, c =>
    {
        c.FjordBoard(who.wood, V(0f, 0.42f, 0.22f), V(1.26f, 0.05f, 0.4f));
        foreach (float x in new[] { -0.58f, 0.58f }) c.FjordBoard(who.wood, V(x, 0.42f, 0.21f), V(0.05f, 0.84f, 0.38f));
        Panel(c, who.wood, Worn, V(0f, 0.68f, 0.03f), 1.12f, 0.42f);
        c.FjordBoard(who.wood, V(0f, 0.2f, 0.37f), V(1.12f, 0.3f, 0.03f));
        Fleece(c, V(-0.22f, 0.45f, 0.22f), 0.66f, 0.42f, Linen, 0.05f);
        c.FjordTurned(V(0.36f, 0.45f, 0.2f), who.cloth, 9, (0f, 0.05f), (0.03f, 0.09f), (0.08f, 0.1f), (0.13f, 0.08f), (0.16f, 0.02f));
        foreach (float d in new[] { -0.02f, 0.04f }) c.Spar(Fresh, V(0.3f, 0.52f, 0.2f + d), V(0.48f, 0.64f, 0.16f - d), 0.009f, 4);
        foreach (float x in new[] { -0.3f, 0.25f }) c.Seat(V(x, 0.47f, 0.24f));
    });

    static void Served(HulkCraft c, FjordHousehold who, float m)
    {
        switch (who.living)
        {
            case FjordLiving.Fisher or FjordLiving.BoatBuilder:
                c.FjordBoard(Dark, V(0.06f, 0.782f, m), V(0.62f, 0.022f, 0.2f));
                foreach (float z in new[] { -0.045f, 0.045f }) c.g.Tube(new[] { V(-0.2f, 0.812f, m + z), V(-0.1f, 0.818f, m + z), V(0.06f, 0.816f, m + z), V(0.22f, 0.806f, m + z), V(0.27f, 0.806f, m + z), V(0.33f, 0.808f, m + z) }, t => t < 0.1f ? 0.014f : t < 0.7f ? 0.036f : t < 0.9f ? 0.012f : 0.03f, 8, (_, _) => CityLooks.PaleHide, (a, t) => t > 0.85f ? 0.4f + 0.6f * Mathf.Abs(Mathf.Cos(a)) : 1f);
                break;
            case FjordLiving.Smith or FjordLiving.Lodgers:
                c.FjordDisc(V(0.06f, 0.778f, m), Vector3.up, 0.15f, 0.016f, Dark, 14);
                c.FjordTurned(V(0.06f, 0.786f, m), Iron, 14, (0f, 0.09f), (0.03f, 0.13f), (0.1f, 0.14f), (0.16f, 0.115f), (0.17f, 0.125f), (0.172f, 0.11f));
                c.FjordDisc(V(0.06f, 0.948f, m), Vector3.up, 0.112f, 0.008f, CityLooks.HullBrown, 14);
                c.Spar(Worn, V(0.09f, 0.94f, m), V(0.24f, 1.1f, m + 0.04f), 0.018f, 6);
                break;
            case FjordLiving.SheepFarmer:
                c.FjordBoard(Dark, V(0.06f, 0.782f, m), V(0.42f, 0.022f, 0.24f));
                c.g.Tube(new[] { V(0.02f, 0.794f, m), V(0.02f, 0.81f, m), V(0.02f, 0.87f, m), V(0.02f, 0.885f, m) }, t => t is < 0.1f or > 0.9f ? 0.095f : 0.105f, 14, (_, _) => CityLooks.GoldBoard);
                c.FjordTurned(V(0.36f, 0.77f, m), Worn, 11, (0f, 0.065f), (0.14f, 0.055f), (0.2f, 0.05f), (0.205f, 0.02f));
                break;
            default:
                c.FjordBoard(Dark, V(0.06f, 0.782f, m), V(0.5f, 0.022f, 0.2f));
                c.g.Tube(new[] { V(-0.14f, 0.835f, m), V(-0.13f, 0.84f, m), V(-0.03f, 0.85f, m), V(0.07f, 0.84f, m), V(0.13f, 0.82f, m) }, t => 0.052f + 0.03f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.25f + 0.7f * t)), 9, (_, _) => CityLooks.HullBrown);
                foreach (float x in new[] { 0.185f, 0.235f }) c.FjordDisc(V(x, 0.8f + 0.1f * (x - 0.185f), m), new Vector3(0.35f, 1f, 0f).normalized, 0.06f, 0.018f, Linen, 9);
                break;
        }
    }

    public static HulkThing Table(FjordHousehold who, int people, float wide) => new("the table", wide, 1.66f, 0.8f, c =>
    {
        const float m = 0.83f;
        for (int k = 0; k < 3; k++) c.FjordBoard(Worn, V(0f, 0.74f, m - 0.24f + 0.24f * k), V(wide, 0.045f, 0.236f));
        foreach (float x in new[] { -wide * 0.36f, wide * 0.36f })
        {
            foreach (float s in new[] { -1f, 1f }) c.FjordBoard(Dark, V(x, 0.36f, m + s * 0.15f), V(0.07f, 0.78f, 0.07f), Quaternion.Euler(-s * 22f, 0f, 0f));
            c.FjordBoard(Dark, V(x, 0.7f, m), V(0.07f, 0.06f, 0.62f));
        }
        c.FjordBoard(Dark, V(0f, 0.32f, m), V(wide * 0.72f, 0.06f, 0.04f));
        c.FjordBoard(who.cloth, V(0f, 0.767f, m), V(wide * 0.92f, 0.008f, 0.26f));
        foreach (float s in new[] { -1f, 1f }) c.FjordBoard(Linen, V(s * wide * 0.44f, 0.772f, m), V(0.05f, 0.006f, 0.26f));
        int laid = Mathf.Clamp(people, 1, 6);
        for (int k = 0; k < laid; k++)
        {
            float s = k % 2 == 0 ? -1f : 1f, x = wide * (-0.32f + 0.64f * (k / 2 + 0.5f) / Mathf.Max(1, (laid + 1) / 2));
            c.Bowl(V(x, 0.765f, m + s * 0.24f), 0.085f, k % 3 == 0 ? Clay : Old, k % 2 == 0 ? CityLooks.BreadCrust : null);
            c.Spar(Fresh, V(x + 0.12f, 0.773f, m + s * 0.16f), V(x + 0.13f, 0.773f, m + s * 0.32f), 0.014f, 4);
            Mug(c, V(x - 0.14f, 0.765f, m + s * 0.2f), k % 2 == 0 ? Old : Clay);
        }
        Served(c, who, m);
        Candle(c, V(-wide * 0.3f, 0.77f, m), Brass);
        foreach (float s in new[] { -1f, 1f })
        {
            float z = m + s * 0.6f;
            c.FjordBoard(Worn, V(0f, 0.43f, z), V(wide * 0.94f, 0.05f, 0.28f));
            foreach (float x in new[] { -wide * 0.36f, wide * 0.36f }) c.FjordBoard(Dark, V(x, 0.2f, z), V(0.05f, 0.41f, 0.24f));
            for (int k = 0; k < Mathf.Max(1, laid / 2); k++) c.Seat(V((k - (Mathf.Max(1, laid / 2) - 1) * 0.5f) * 0.55f, 0.46f, z), s < 0f ? 0f : 180f);
        }
    });

    public static HulkThing SmallTable(FjordHousehold who, int people) => new("the small table", 0.9f, 1.15f, 0.8f, c =>
    {
        c.FjordBoard(Worn, V(0f, 0.73f, 0.34f), V(0.86f, 0.045f, 0.62f));
        Legs(c, Dark, 0.8f, 0.06f, 0.62f, 0.71f);
        c.FjordBoard(who.cloth, V(0f, 0.757f, 0.34f), V(0.5f, 0.006f, 0.6f));
        for (int k = 0; k < Mathf.Clamp(people, 1, 3); k++) c.Bowl(V(-0.28f + 0.28f * k, 0.757f, 0.4f - 0.14f * (k % 2)), 0.08f, k == 0 ? Clay : Old, CityLooks.BreadCrust);
        Candle(c, V(0.3f, 0.757f, 0.14f), Iron);
        Mug(c, V(-0.1f, 0.757f, 0.2f), Old);
        c.FjordBoard(who.wood, V(0f, 0.43f, 0.94f), V(0.7f, 0.045f, 0.26f));
        foreach (float x in new[] { -0.27f, 0.27f }) c.FjordBoard(who.wood, V(x, 0.21f, 0.94f), V(0.045f, 0.42f, 0.23f));
        c.Seat(V(0f, 0.46f, 0.94f), 180f);
    });

    public static HulkThing BoxBed(FjordHousehold who, int tiers, float ceiling)
    {
        float high = Mathf.Min(ceiling - 0.08f, tiers > 1 ? 2.32f : 2.02f);
        return new(tiers > 1 ? "a box bed of two floors" : "a box bed", 1.96f, 1.16f, high, c =>
        {
            const float d = 1.16f, w = 1.96f;
            foreach (float x in new[] { -w * 0.5f + 0.02f, w * 0.5f - 0.02f }) c.FjordBoard(Worn, V(x, high * 0.5f, d * 0.5f), V(0.04f, high, d));
            c.FjordBoard(who.wood, V(0f, high - 0.02f, d * 0.5f), V(w, 0.05f, d));
            c.FjordBoard(who.wood, V(0f, high - 0.02f, d + 0.02f), V(w + 0.06f, 0.09f, 0.07f));
            foreach (float x in new[] { -w * 0.5f + 0.08f, w * 0.5f - 0.08f }) c.FjordBoard(who.wood, V(x, high * 0.5f, d - 0.015f), V(0.16f, high - 0.04f, 0.035f));
            for (int t = 0; t < tiers; t++)
            {
                float y0 = tiers > 1 ? t * (high - 0.1f) * 0.5f : 0f, y1 = tiers > 1 ? (t + 1) * (high - 0.1f) * 0.5f : high - 0.1f, bed = y0 + (tiers > 1 ? 0.16f : 0.42f), rim = bed + 0.24f;
                c.FjordBoard(who.wood, V(0f, (y0 + rim) * 0.5f, d - 0.03f), V(w - 0.3f, rim - y0, 0.03f));
                if (tiers == 1 || t == 0)
                    foreach (float x in new[] { -0.42f, 0.42f })
                    {
                        if (tiers == 1) Panel(c, Worn, who.wood, V(x, 0.33f, d - 0.005f), 0.72f, 0.5f);
                        Rose(c, V(x, tiers == 1 ? 0.33f : 0.2f, d + 0.012f), tiers == 1 ? 0.13f : 0.09f, x < 0f ? CityLooks.Madder : Linen);
                    }
                else c.FjordBoard(Worn, V(0f, rim - 0.02f, d - 0.01f), V(w - 0.3f, 0.05f, 0.05f));
                c.FjordBoard(who.wood, V(0f, y1 - 0.05f, d - 0.03f), V(w - 0.3f, 0.12f, 0.03f));
                foreach (float s in new[] { -1f, 1f }) c.FjordBoard(who.wood, V(s * (w * 0.5f - 0.26f), y1 - 0.14f, d - 0.03f), V(0.3f, 0.1f, 0.028f), Roll(s * -38f));
                c.FjordBoard(Old, V(0f, bed - 0.03f, d * 0.5f), V(w - 0.08f, 0.04f, d - 0.06f));
                Mattress(c, who, t == 0 ? who.cover : who.second, -w * 0.5f + 0.06f, w * 0.5f - 0.06f, 0.03f, d - 0.07f, bed + 0.06f, 2);
                c.Spar(Brass, V(-w * 0.5f + 0.16f, y1 - 0.13f, d - 0.07f), V(w * 0.5f - 0.16f, y1 - 0.13f, d - 0.07f), 0.018f, 5);
                float hangs = y1 - 0.13f - (rim - 0.05f), from = -w * 0.5f + 0.18f, wide = 0.62f;
                c.g.Leaf(12, 3, (i, j) => V(from + wide * i / 12f * (1f - 0.12f * Mathf.Sin(Mathf.PI * j / 3f)), y1 - 0.13f - hangs * j / 3f, d - 0.07f + 0.034f * Mathf.Sin(Mathf.PI * i) + 0.03f * Mathf.Cos(Mathf.PI * i)), who.cloth);
                c.Seat(V(0f, bed + 0.16f, d * 0.5f), 90f, true, 2);
            }
            if (tiers > 1)
                for (int k = 0; k < 2; k++) c.FjordBoard(Worn, V(0.6f, 0.4f + 0.34f * k, d), V(0.34f, 0.04f, 0.07f));
            else c.Seat(V(0.3f, 0.66f, d - 0.12f));
        });
    }

    public static HulkThing LowBed(FjordHousehold who, int number) => new("a low bed", 1.88f, 1.06f, 0.74f, c =>
    {
        string wood = number % 2 == 0 ? Worn : who.wood;
        foreach (float x in new[] { -0.92f, 0.92f }) c.FjordBoard(wood, V(x, x < 0f ? 0.36f : 0.27f, 0.53f), V(0.045f, x < 0f ? 0.72f : 0.54f, 1.02f));
        foreach (float z in new[] { 0.03f, 1.02f }) c.FjordBoard(wood, V(0f, 0.27f, z), V(1.8f, 0.2f, 0.035f));
        Mattress(c, who, number % 2 == 0 ? who.cover : who.second, -0.89f, 0.89f, 0.06f, 1f, 0.33f, 2);
        c.Seat(V(0f, 0.44f, 0.53f), 90f, true, 2);
    });

    public static HulkThing Pallet(FjordHousehold who) => new("straw and a fleece to sleep on", 1.84f, 0.96f, 0.3f, c =>
    {
        c.FjordBoard(CityLooks.HomeStraw, V(0f, 0.06f, 0.48f), V(1.8f, 0.12f, 0.92f));
        Mattress(c, who, who.cover, -0.86f, 0.86f, 0.06f, 0.9f, 0.16f, 2);
        c.Seat(V(0f, 0.27f, 0.48f), 90f, true, 2);
    });

    public static HulkThing WallShelf(FjordHousehold who, int number) => new("a small shelf on the wall", 0.9f, 0.24f, 1.72f, c =>
    {
        c.FjordBoard(who.wood, V(0f, 1.3f, 0.11f), V(0.86f, 0.03f, 0.2f));
        foreach (float x in new[] { -0.36f, 0.36f }) c.FjordBoard(who.wood, V(x, 1.22f, 0.06f), V(0.03f, 0.14f, 0.12f));
        c.FjordBoard(who.wood, V(0f, 1.12f, 0.02f), V(0.86f, 0.05f, 0.025f));
        for (int k = 0; k < 4; k++)
        {
            float x = -0.32f + 0.2f * k;
            if ((k + number) % 3 == 0) c.Pot(V(x, 1.316f, 0.11f), 0.2f, Clay);
            else if ((k + number) % 3 == 1) Mug(c, V(x, 1.316f, 0.11f), Old);
            else c.FjordTurned(V(x, 1.316f, 0.11f), Copper, 10, (0f, 0.06f), (0.09f, 0.055f), (0.13f, 0.03f), (0.19f, 0.032f));
            c.Spar(Iron, V(x, 1.12f, 0.03f), V(x, 1.13f, 0.075f), 0.012f, 4);
            if (k % 2 == 0) c.g.Leaf(3, 2, (i, j) => V(x - 0.08f + 0.053f * i, 1.12f - 0.17f * j, 0.07f + 0.02f * Mathf.Sin(2f * i + j)), k == 0 ? Linen : who.cloth);
        }
    });

    public static HulkThing Hanging(FjordHousehold who, int number) => new("a weaving on the wall", 1.06f, 0.16f, 1.86f, c =>
    {
        c.Spar(Dark, V(-0.52f, 1.76f, 0.06f), V(0.52f, 1.76f, 0.06f), 0.028f, 6);
        string[] bands = { who.cloth, Linen, who.cover, Linen, who.second, who.cloth, Wool };
        for (int k = 0; k < 7; k++) c.FjordBoard(bands[(k + number) % 7], V(0f, 1.68f - 0.13f * k, 0.06f + 0.004f * (k % 2)), V(0.92f, 0.131f, 0.012f));
        for (int row = 0; row < 2; row++)
            for (int k = 0; k < 6; k++) c.FjordBoard(row == 0 ? CityLooks.Indigo : CityLooks.Saffron, V(-0.375f + 0.15f * k, 1.55f - 0.52f * row, 0.072f), V(0.075f, 0.075f, 0.008f), Roll(45f));
        for (int k = 0; k < 18; k++) c.Rope(V(-0.44f + 0.052f * k, 0.84f, 0.06f), V(-0.44f + 0.052f * k, 0.75f, 0.06f), 0f, 0.008f, Linen);
    });

    public static HulkThing Cradle(FjordHousehold who) => new("a painted cradle", 0.92f, 0.6f, 0.75f, c =>
    {
        foreach (float x in new[] { -0.36f, 0.36f })
        {
            c.FjordBoard(who.wood, V(x, x < 0f ? 0.42f : 0.34f, 0.3f), V(0.03f, x < 0f ? 0.6f : 0.42f, 0.42f));
            c.g.Tube(Enumerable.Range(0, 7).Select(k => V(x, 0.035f + 0.07f * Mathf.Pow((k - 3) / 3f, 2f), 0.3f + 0.095f * (k - 3))).ToArray(), _ => 0.022f, 5, (_, _) => Dark);
        }
        foreach (float d in new[] { -1f, 1f }) c.FjordBoard(who.wood, V(0f, 0.32f, 0.3f + 0.19f * d), V(0.72f, 0.3f, 0.025f), Quaternion.Euler(12f * d, 0f, 0f));
        Rose(c, V(0.05f, 0.33f, 0.525f), 0.08f, Linen);
        c.FjordBoard(Old, V(0f, 0.16f, 0.3f), V(0.72f, 0.03f, 0.34f));
        c.g.Tube(new[] { V(-0.3f, 0.36f, 0.3f), V(-0.12f, 0.4f, 0.3f), V(0.15f, 0.39f, 0.3f), V(0.32f, 0.34f, 0.3f) }, t => 0.1f + 0.05f * Mathf.Sin(Mathf.PI * t), 9, (_, j) => j < 2 ? Linen : who.cover);
    });

    public static HulkThing Stool(FjordHousehold who) => new("a stool with a cushion", 0.46f, 0.46f, 0.5f, c =>
    {
        c.FjordDisc(V(0f, 0.42f, 0.23f), Vector3.up, 0.18f, 0.04f, Worn, 12);
        for (int k = 0; k < 3; k++) c.Spar(Dark, V(0.1f * Mathf.Cos(2.1f * k), 0.41f, 0.23f + 0.1f * Mathf.Sin(2.1f * k)), V(0.19f * Mathf.Cos(2.1f * k), 0f, 0.23f + 0.19f * Mathf.Sin(2.1f * k)), 0.034f, 6);
        c.FjordTurned(V(0f, 0.435f, 0.23f), who.cloth, 14, (0f, 0.145f), (0.02f, 0.17f), (0.045f, 0.15f), (0.058f, 0.06f), (0.055f, 0.01f));
        c.Seat(V(0f, 0.47f, 0.23f));
    });

    public static HulkThing Firewood(int number) => new("split logs stacked to dry", 1.1f, 0.46f, 1.0f, c =>
    {
        foreach (float x in new[] { -0.5f, 0.5f }) c.FjordBoard(Dark, V(x, 0.45f, 0.22f), V(0.05f, 0.9f, 0.05f));
        for (int row = 0; row < 7; row++)
            for (int k = 0; k < 7 - row % 2; k++)
            {
                if (row == 6 && c.U(k, 9721) < 0.5f) continue;
                float x = -0.44f + 0.137f * k + 0.068f * (row % 2), y = 0.07f + 0.116f * row, turn = 6.28f * c.U(row * 9 + k, 9722);
                c.g.Tube(new[] { V(x, y, 0.04f), V(x, y, 0.4f + 0.05f * c.U(row * 9 + k, 9723)) }, _ => 0.073f, 6, (_, j) => j == 1 ? CityLooks.Log : Fresh, (a, _) => 0.86f + 0.14f * Mathf.Abs(Mathf.Sin(a + turn)));
            }
    });

    public static void Row(HulkCraft c, FjordHousehold who, float length, float reach, int sleepers)
    {
        float wide = Mathf.Min(reach + 0.1f, sleepers * 0.32f);
        string[] covers = { who.cover, who.second, Wool, who.cloth };
        c.FjordBoard(CityLooks.HomeStraw, V(0f, 0.05f, 0f), V(length, 0.09f, wide * 2f));
        for (int k = 0; k < sleepers; k++)
        {
            float z0 = -wide + 2f * wide * k / sleepers, z1 = -wide + 2f * wide * (k + 1f) / sleepers, w = z1 - z0;
            c.g.Sheet(6, 4, (i, j) =>
            {
                float u = i / 6f, v = j / 4f;
                return V(Mathf.Lerp(-length * 0.5f + 0.4f, length * 0.5f - 0.02f, u), 0.1f + 0.09f * Mathf.Sin(Mathf.PI * v) * (0.75f + 0.25f * Mathf.Sin(4f * u + k + c.seed)), z0 + 0.01f + (w - 0.02f) * v);
            }, (i, _) => i == 0 ? Linen : covers[k % 4], false, true);
            c.g.Tube(new[] { V(-length * 0.5f + 0.2f, 0.14f, z0 + w * 0.12f), V(-length * 0.5f + 0.2f, 0.16f, z0 + w * 0.5f), V(-length * 0.5f + 0.2f, 0.14f, z0 + w * 0.88f) }, t => 0.045f + 0.05f * Mathf.Sin(Mathf.PI * t), 7, (_, _) => Linen);
            c.Seat(V(0f, 0.12f, (z0 + z1) * 0.5f), 90f, true);
        }
    }

    public static HulkThing Cupboard(FjordHousehold who) => new("the painted cupboard", 1.12f, 0.46f, 1.98f, c =>
    {
        c.FjordBoard(who.wood, V(0f, 0.42f, 0.22f), V(1.1f, 0.84f, 0.42f));
        c.FjordBoard(Worn, V(0f, 0.86f, 0.23f), V(1.16f, 0.045f, 0.46f));
        foreach (float x in new[] { -0.27f, 0.27f })
        {
            Panel(c, who.wood, Worn, V(x, 0.42f, 0.435f), 0.46f, 0.66f, 0.016f);
            Rose(c, V(x, 0.42f, 0.452f), 0.12f, CityLooks.Madder);
        }
        foreach (float x in new[] { -0.53f, 0.53f }) c.FjordBoard(who.wood, V(x, 1.42f, 0.14f), V(0.04f, 1.08f, 0.26f));
        c.FjordBoard(Worn, V(0f, 1.42f, 0.02f), V(1.06f, 1.08f, 0.025f));
        c.FjordBoard(who.wood, V(0f, 1.95f, 0.16f), V(1.2f, 0.07f, 0.32f));
        for (int row = 0; row < 2; row++)
        {
            float y = 1.2f + 0.34f * row;
            c.FjordBoard(Worn, V(0f, y, 0.14f), V(1.04f, 0.03f, 0.23f));
            for (int k = 0; k < 4; k++)
            {
                var plate = V(-0.38f + 0.255f * k, y + 0.125f, 0.075f);
                c.FjordDisc(plate, Vector3.forward, 0.108f, 0.014f, Bone, 16);
                c.FjordRing(plate + V(0f, 0f, 0.008f), Vector3.right, Vector3.up, 0.1f, 0.009f, Bone, 16);
                c.FjordRing(plate + V(0f, 0f, 0.008f), Vector3.right, Vector3.up, 0.072f, 0.005f, (row + k) % 2 == 0 ? CityLooks.Woad : CityLooks.Madder, 14);
                c.FjordDisc(plate + V(0f, 0f, 0.008f), Vector3.forward, 0.02f, 0.006f, (row + k) % 2 == 0 ? CityLooks.Woad : CityLooks.Madder, 8);
            }
        }
        c.Pot(V(-0.34f, 0.885f, 0.24f), 0.24f, Clay);
        c.Bowl(V(0.02f, 0.885f, 0.27f), 0.13f, Old, CityLooks.HullWeed);
        c.g.Tube(new[] { V(0.32f, 0.92f, 0.2f), V(0.32f, 1.0f, 0.2f) }, _ => 0.13f, 14, (_, _) => CityLooks.GoldBoard);
    });

    public static HulkThing Chest(FjordHousehold who, int number) => new("a painted chest", 1.02f, 0.52f, 0.56f, c =>
    {
        string look = number % 2 == 0 ? who.wood : CityLooks.BlueBoard;
        c.FjordBoard(look, V(0f, 0.22f, 0.26f), V(0.98f, 0.38f, 0.46f));
        c.g.Tube(new[] { V(-0.5f, 0.4f, 0.26f), V(0.5f, 0.4f, 0.26f) }, _ => 0.235f, 12, (_, _) => look, (a, _) => 1f - 0.45f * Mathf.Abs(Mathf.Sin(a)));
        foreach (float x in new[] { -0.32f, 0.32f }) c.FjordBoard(Iron, V(x, 0.22f, 0.26f), V(0.05f, 0.39f, 0.475f));
        c.FjordBoard(Iron, V(0f, 0.36f, 0.495f), V(0.1f, 0.13f, 0.02f));
        Rose(c, V(0f, 0.18f, 0.495f), 0.085f, CityLooks.Madder);
        c.Seat(V(0f, 0.53f, 0.28f));
    });

    public static HulkThing Coats(FjordHousehold who) => new("wet coats on their pegs", 0.5f + 0.3f * Mathf.Min(4, who.people), 0.3f, 1.9f, c =>
    {
        int n = Mathf.Min(4, who.people) + 1;
        float wide = 0.5f + 0.3f * Mathf.Min(4, who.people);
        c.FjordBoard(Dark, V(0f, 1.72f, 0.03f), V(wide, 0.1f, 0.03f));
        string[] looks = { CityLooks.GoldBoard, CityLooks.TanSail, who.cover, Wool, CityLooks.Russet };
        for (int k = 0; k < n; k++) Coat(c, V(-wide * 0.5f + wide * (k + 0.5f) / n, 1.72f, 0.15f), k == n - 1 && who.people > 2 ? 0.55f : 0.98f + 0.14f * c.U(k, 9441), looks[(k + c.seed) % 5]);
        for (int k = 0; k < Mathf.Min(3, who.people); k++)
            foreach (float d in new[] { -0.06f, 0.06f })
            {
                float x = -wide * 0.3f + 0.3f * k + d;
                c.g.Tube(new[] { V(x, 0.3f, 0.13f), V(x, 0.1f, 0.13f), V(x, 0.05f, 0.16f), V(x, 0.04f, 0.27f) }, t => t < 0.4f ? 0.05f : 0.046f - 0.008f * t, 7, (_, _) => k == 1 ? CityLooks.DarkHide : CityLooks.HullOldTar);
            }
    });

    public static HulkThing Oars(FjordHousehold who) => new("oars against the wall", 0.96f, 0.36f, 1.95f, c =>
    {
        c.FjordBoard(Dark, V(0f, 1.3f, 0.04f), V(0.9f, 0.08f, 0.07f));
        float top = Mathf.Min(2.25f, c.FjordOverhead(0f, 0.06f) - 0.06f);
        for (int k = 0; k < 4; k++)
        {
            float x = -0.33f + 0.2f * k;
            var foot = V(x, 0.02f, 0.28f);
            var head = V(x + 0.03f * (k % 2), top - 0.12f * (k % 2), 0.07f);
            var way = (head - foot).normalized;
            c.Spar(k % 2 == 0 ? Fresh : Worn, foot, foot + way * (top - 0.66f), 0.042f, 7);
            c.FjordBoard(k == 1 ? CityLooks.RustBoard : Worn, foot + way * (top - 0.4f), V(0.125f, 0.62f, 0.022f), Quaternion.FromToRotation(Vector3.up, way));
        }
        SmallThings.Coil(c.g, V(0.34f, 0f, 0.18f), 0.15f, 4, 0.04f, CityLooks.Rope, Rope);
        for (int k = 0; k < 3; k++) c.g.Tube(new[] { V(0.42f, 1.24f - 0.17f * k, 0.1f), V(0.42f, 1.17f - 0.17f * k, 0.1f), V(0.42f, 1.1f - 0.17f * k, 0.1f) }, t => 0.03f + 0.04f * Mathf.Sin(Mathf.PI * t), 8, (_, _) => k == 1 ? CityLooks.RustBoard : Fresh);
    });

    public static HulkThing Water(FjordHousehold who) => new("the bench of water buckets", 1.02f, 0.44f, 1.25f, c =>
    {
        c.FjordBoard(Worn, V(0f, 0.5f, 0.22f), V(1f, 0.05f, 0.4f));
        Legs(c, Dark, 0.98f, 0.04f, 0.4f, 0.48f);
        for (int k = 0; k < 2; k++)
        {
            var at = V(-0.25f + 0.48f * k, 0.525f, 0.22f);
            c.FjordTurned(at, k == 0 ? Worn : Fresh, 11, (0f, 0.13f), (0.12f, 0.142f), (0.27f, 0.155f), (0.27f, 0.135f), (0.2f, 0.13f));
            c.FjordDisc(at + Vector3.up * 0.215f, Vector3.up, 0.128f, 0.01f, CityLooks.SpringWater, 11);
            foreach (float y in new[] { 0.06f, 0.21f }) c.FjordRing(at + Vector3.up * y, Vector3.right, Vector3.forward, 0.146f + 0.03f * y, 0.007f, Iron, 11);
            c.g.Tube(Enumerable.Range(0, 7).Select(i => at + V(0.15f * Mathf.Cos(Mathf.PI * i / 6f), 0.27f + 0.13f * Mathf.Sin(Mathf.PI * i / 6f), 0f)).ToArray(), _ => 0.008f, 4, (_, _) => Iron);
        }
        c.Spar(Dark, V(0.38f, 1.2f, 0.02f), V(0.38f, 1.22f, 0.1f), 0.02f, 4);
        c.g.Tube(new[] { V(0.38f, 1.18f, 0.08f), V(0.38f, 0.95f, 0.08f) }, _ => 0.009f, 5, (_, _) => Copper);
        c.g.Tube(new[] { V(0.38f, 0.86f, 0.09f), V(0.38f, 0.9f, 0.08f), V(0.38f, 0.94f, 0.08f) }, t => 0.04f + 0.02f * t, 9, (_, _) => Copper);
        c.FjordBoard(Dark, V(0f, 0.12f, 0.22f), V(0.86f, 0.03f, 0.36f));
        c.Pot(V(-0.2f, 0.135f, 0.22f), 0.26f, Clay);
        c.g.Tube(new[] { V(0.2f, 0.135f, 0.22f), V(0.2f, 0.24f, 0.22f) }, _ => 0.14f, 12, (_, _) => Iron);
    });

    public static HulkThing Stores(int number) => new("a barrel and two sacks", 1.12f, 0.6f, 0.95f, c =>
    {
        RigShapes.Cask(c.g, V(-0.28f, 0f, 0.3f), 0.8f, 0.27f, false, 0f, number % 2 == 0 ? Worn : CityLooks.HullBrown, number % 3 == 0 ? DriedFish : null);
        SmallThings.Sack(c.g, V(0.26f, 0f, 0.28f), 0.46f, 0.42f, 0.64f, Linen, Rope, 20f, number);
        SmallThings.Sack(c.g, V(0.42f, 0f, 0.5f), 0.34f, 0.32f, 0.42f, CityLooks.OldSail, Rope, 70f, number + 1);
    });

    public static HulkThing SpinningWheel(FjordHousehold who) => new("a spinning wheel", 0.96f, 0.56f, 1.15f, c =>
    {
        var hub = V(-0.18f, 0.62f, 0.28f);
        c.FjordRing(hub, Vector3.right, Vector3.up, 0.31f, 0.02f, Dark, 18);
        for (int k = 0; k < 8; k++) c.Spar(Worn, hub, hub + V(Mathf.Cos(Round * k / 8f), Mathf.Sin(Round * k / 8f), 0f) * 0.3f, 0.018f, 5);
        c.FjordDisc(hub, Vector3.forward, 0.04f, 0.08f, Dark, 8);
        c.FjordBoard(Dark, V(0.05f, 0.36f, 0.28f), V(0.86f, 0.05f, 0.13f), Roll(9f));
        foreach (float z in new[] { -0.06f, 0.06f }) c.Spar(Dark, V(-0.18f, 0.33f, 0.28f + z), V(-0.18f, 0.66f, 0.28f + z), 0.03f, 6);
        foreach (var (x, z) in new[] { (-0.38f, 0.28f), (0.4f, 0.1f), (0.4f, 0.46f) }) c.Spar(Dark, V(x * 0.8f, 0.36f, 0.28f), V(x, 0f, z), 0.035f, 6);
        c.Spar(Dark, V(0.34f, 0.42f, 0.28f), V(0.36f, 1.05f, 0.24f), 0.024f, 6);
        c.FjordTurned(V(0.36f, 0.86f, 0.24f), Wool, 12, (0f, 0.022f), (0.04f, 0.052f), (0.1f, 0.066f), (0.17f, 0.062f), (0.24f, 0.044f), (0.29f, 0.018f));
        c.g.Tube(new[] { V(0.24f, 0.62f, 0.2f), V(0.24f, 0.62f, 0.36f) }, _ => 0.04f, 8, (_, _) => who.cloth);
        c.Rope(hub + V(0f, 0.31f, 0f), V(0.24f, 0.66f, 0.28f), 0f, 0.008f, Linen);
        c.Rope(V(0.24f, 0.66f, 0.28f), V(0.36f, 0.96f, 0.24f), 0f, 0.006f, Linen);
    });

    public static HulkThing Loom(FjordHousehold who) => new("a loom with a rug half woven", 1.6f, 0.62f, 1.9f, c =>
    {
        foreach (float x in new[] { -0.74f, 0.74f })
        {
            c.FjordBoard(Dark, V(x, 0.94f, 0.16f), V(0.09f, 1.86f, 0.09f), Quaternion.Euler(3f, 0f, 0f));
            c.FjordBoard(Dark, V(x, 0.03f, 0.3f), V(0.09f, 0.07f, 0.56f));
        }
        c.g.Tube(new[] { V(-0.79f, 1.78f, 0.19f), V(0.79f, 1.78f, 0.19f) }, _ => 0.045f, 8, (_, _) => Worn);
        c.g.Tube(new[] { V(-0.79f, 0.3f, 0.16f), V(0.79f, 0.3f, 0.16f) }, _ => 0.06f, 8, (_, _) => Worn);
        string[] bands = { who.cloth, Linen, who.cover, who.cloth, Wool, who.second, Linen, who.cover };
        for (int k = 0; k < 8; k++) c.FjordBoard(bands[k], V(0f, 0.4f + 0.085f * k, 0.215f), V(1.26f, 0.084f, 0.016f));
        for (int k = 0; k < 9; k++) c.FjordBoard(k % 2 == 0 ? CityLooks.Saffron : CityLooks.Indigo, V(-0.52f + 0.13f * k, 0.612f, 0.226f), V(0.07f, 0.07f, 0.008f), Roll(45f));
        for (int k = 0; k < 26; k++) c.Rope(V(-0.62f + 0.0496f * k, 1.05f, 0.215f), V(-0.62f + 0.0496f * k, 1.76f, 0.225f), 0f, 0.007f, Linen);
        c.FjordBoard(Fresh, V(0.04f, 1.18f, 0.225f), V(1.5f, 0.05f, 0.03f));
        c.FjordBoard(who.wood, V(0f, 0.42f, 0.5f), V(0.8f, 0.04f, 0.22f));
        foreach (float x in new[] { -0.32f, 0.32f }) c.FjordBoard(who.wood, V(x, 0.2f, 0.5f), V(0.04f, 0.4f, 0.2f));
        SmallThings.Basket(c.g, V(0.62f, 0.07f, 0.44f), 0.3f, 0.2f, CityLooks.HomeStraw, Old, who.cloth);
        c.Seat(V(0f, 0.45f, 0.5f), 180f);
    });

    public static HulkThing Fleeces(FjordHousehold who) => new("fleeces and skeins of wool", 1.3f, 0.5f, 1.8f, c =>
    {
        c.Spar(Dark, V(-0.62f, 1.66f, 0.14f), V(0.62f, 1.66f, 0.14f), 0.035f, 6);
        foreach (float x in new[] { -0.58f, 0.58f }) c.FjordBoard(Dark, V(x, 1.66f, 0.07f), V(0.05f, 0.07f, 0.16f));
        string[] looks = { who.cloth, Linen, who.cover, CityLooks.Saffron, who.second, Wool };
        for (int k = 0; k < 6; k++)
        {
            float x = -0.48f + 0.19f * k, drop = 0.46f + 0.06f * (k % 3);
            c.g.Tube(new[] { V(x - 0.035f, 1.68f - drop * 0.5f, 0.14f), V(x - 0.02f, 1.7f, 0.14f), V(x + 0.02f, 1.7f, 0.14f), V(x + 0.035f, 1.68f - drop * 0.5f, 0.14f), V(x + 0.012f, 1.68f - drop, 0.14f), V(x - 0.012f, 1.68f - drop, 0.14f), V(x - 0.035f, 1.68f - drop * 0.5f, 0.14f) }, _ => 0.03f, 6, (_, _) => looks[k], null, false);
        }
        for (int k = 0; k < 3; k++) Fleece(c, V(-0.2f + 0.05f * k, 0.03f + 0.075f * k, 0.27f), 0.78f, 0.46f, k == 1 ? Wool : Linen, 0.12f);
        SmallThings.Basket(c.g, V(0.44f, 0f, 0.27f), 0.42f, 0.3f, CityLooks.HomeStraw, Old, Linen);
    });

    public static HulkThing Nets(FjordHousehold who) => new("a net being mended", 1.7f, 0.66f, 1.95f, c =>
    {
        float y = Mathf.Min(1.9f, c.FjordOverhead(0f, 0.1f) - 0.15f);
        c.Spar(Dark, V(-0.8f, y, 0.1f), V(0.8f, y, 0.1f), 0.04f, 6);
        SmallThings.Net(c.g, (u, v) => V(-0.76f + 1.52f * u, y - 0.02f - 1.12f * v + 0.1f * Mathf.Sin(Mathf.PI * u) * v, 0.12f + 0.3f * v * v + 0.03f * Mathf.Sin(9f * u + 4f * v)), 15, 11, 0.0075f, Rope);
        for (int k = 0; k < 6; k++) c.g.Tube(new[] { V(-0.68f + 0.27f * k, y + 0.03f, 0.13f), V(-0.62f + 0.27f * k, y + 0.03f, 0.13f), V(-0.56f + 0.27f * k, y + 0.03f, 0.13f) }, t => 0.028f + 0.03f * Mathf.Sin(Mathf.PI * t), 7, (_, _) => k % 3 == 1 ? CityLooks.RustBoard : Fresh);
        c.FjordBoard(who.wood, V(-0.36f, 0.4f, 0.46f), V(0.7f, 0.045f, 0.3f));
        foreach (float x in new[] { -0.64f, -0.08f }) c.FjordBoard(who.wood, V(x, 0.19f, 0.46f), V(0.045f, 0.39f, 0.26f));
        c.FjordTurned(V(0.42f, 0f, 0.4f), Worn, 12, (0f, 0.2f), (0.3f, 0.235f), (0.3f, 0.21f), (0.2f, 0.2f));
        SmallThings.Coil(c.g, V(0.42f, 0.18f, 0.4f), 0.17f, 4, 0.032f, Linen, Rope);
        for (int k = 0; k < 7; k++) c.g.Tube(new[] { V(0.42f + 0.225f * Mathf.Cos(0.5f * k), 0.3f, 0.4f + 0.225f * Mathf.Sin(0.5f * k)), V(0.42f + 0.24f * Mathf.Cos(0.5f * k), 0.26f, 0.4f + 0.24f * Mathf.Sin(0.5f * k)), V(0.42f + 0.25f * Mathf.Cos(0.5f * k), 0.3f, 0.4f + 0.25f * Mathf.Sin(0.5f * k)) }, _ => 0.004f, 3, (_, _) => Iron);
        c.Seat(V(-0.36f, 0.43f, 0.46f), 180f);
    });

    static void Bench(HulkCraft c, float wide)
    {
        for (int k = 0; k < 2; k++) c.FjordBoard(Worn, V(0f, 0.82f, 0.19f + 0.29f * k), V(wide, 0.08f, 0.28f));
        Legs(c, Dark, wide - 0.1f, 0.06f, 0.6f, 0.78f, 0.09f);
        c.FjordBoard(Dark, V(0f, 0.2f, 0.33f), V(wide - 0.2f, 0.04f, 0.46f));
    }

    static void Tools(HulkCraft c, float y, float wide, int n)
    {
        c.FjordBoard(Dark, V(0f, y, 0.02f), V(wide, 0.08f, 0.03f));
        for (int k = 0; k < n; k++)
        {
            float x = -wide * 0.44f + wide * 0.88f * k / Mathf.Max(1, n - 1);
            switch (k % 4)
            {
                case 0:
                    c.Spar(Fresh, V(x, y + 0.02f, 0.06f), V(x, y - 0.3f, 0.06f), 0.026f, 6);
                    c.FjordBoard(Iron, V(x, y + 0.03f, 0.06f), V(0.13f, 0.045f, 0.045f));
                    break;
                case 1:
                    c.FjordBoard(CityLooks.CoinSilver, V(x, y - 0.24f, 0.05f), V(0.09f, 0.32f, 0.006f), Roll(4f));
                    c.FjordBoard(Dark, V(x - 0.01f, y - 0.03f, 0.05f), V(0.12f, 0.1f, 0.024f));
                    break;
                case 2:
                    c.Spar(Fresh, V(x, y - 0.02f, 0.06f), V(x, y - 0.14f, 0.06f), 0.03f, 6);
                    c.FjordBoard(CityLooks.CoinSilver, V(x, y - 0.23f, 0.06f), V(0.028f, 0.17f, 0.008f));
                    break;
                default:
                    foreach (float s in new[] { -1f, 1f }) c.Spar(Iron, V(x - s * 0.02f, y, 0.06f), V(x + s * 0.045f, y - 0.32f, 0.06f), 0.016f, 5);
                    break;
            }
        }
    }

    public static HulkThing Smithing(FjordHousehold who) => new("an anvil and the smith's tools", 1.6f, 0.86f, 1.75f, c =>
    {
        Tools(c, 1.6f, 1.5f, 8);
        c.FjordTurned(V(-0.36f, 0f, 0.48f), CityLooks.Log, 11, (0f, 0.25f), (0.1f, 0.23f), (0.46f, 0.22f), (0.47f, 0.2f));
        c.FjordBoard(Iron, V(-0.36f, 0.52f, 0.48f), V(0.28f, 0.1f, 0.2f));
        c.FjordBoard(Iron, V(-0.36f, 0.6f, 0.48f), V(0.17f, 0.1f, 0.11f));
        c.FjordBoard(CityLooks.Slate, V(-0.33f, 0.69f, 0.48f), V(0.42f, 0.11f, 0.15f));
        c.g.Tube(new[] { V(-0.54f, 0.69f, 0.48f), V(-0.68f, 0.71f, 0.48f), V(-0.8f, 0.74f, 0.48f) }, t => 0.062f * (1f - 0.85f * t), 8, (_, _) => CityLooks.Slate);
        c.Spar(Fresh, V(-0.42f, 0.77f, 0.54f), V(-0.14f, 0.785f, 0.44f), 0.028f, 6);
        c.FjordBoard(Iron, V(-0.44f, 0.79f, 0.545f), V(0.06f, 0.07f, 0.13f), Yaw(18f));
        c.FjordBoard(Dark, V(0.44f, 0.4f, 0.3f), V(0.62f, 0.06f, 0.5f));
        foreach (float x in new[] { 0.18f, 0.7f }) c.FjordBoard(Dark, V(x, 0.19f, 0.3f), V(0.06f, 0.38f, 0.44f));
        for (int k = 0; k < 4; k++) c.FjordRing(V(0.26f + 0.12f * k, 0.52f, 0.12f + 0.04f * (k % 2)), Vector3.right, Quaternion.Euler(60f, 0f, 0f) * Vector3.up, 0.07f, 0.014f, Iron, 9);
        for (int k = 0; k < 5; k++) c.Spar(Iron, V(0.24f, 0.05f + 0.02f * (k % 2), 0.12f + 0.08f * k), V(0.66f, 0.05f + 0.02f * (k % 2), 0.14f + 0.08f * k), 0.022f, 4);
        c.FjordTurned(V(0.5f, 0.43f, 0.38f), Worn, 11, (0f, 0.12f), (0.2f, 0.14f), (0.2f, 0.12f), (0.14f, 0.115f));
    });

    public static HulkThing Carpentry(FjordHousehold who) => new("a joiner's bench with a plank in it", 1.9f, 0.68f, 1.75f, c =>
    {
        Tools(c, 1.62f, 1.7f, 9);
        Bench(c, 1.8f);
        c.FjordBoard(Fresh, V(0.1f, 0.88f, 0.42f), V(1.5f, 0.035f, 0.17f));
        c.FjordBoard(Dark, V(0.3f, 0.935f, 0.42f), V(0.3f, 0.075f, 0.075f));
        c.FjordBoard(Iron, V(0.3f, 0.985f, 0.42f), V(0.05f, 0.09f, 0.05f), Roll(24f));
        for (int k = 0; k < 9; k++)
        {
            var at = V(-0.75f + 0.19f * k, k % 3 == 0 ? 0.025f : 0.89f, 0.2f + 0.3f * c.U(k, 9601));
            if (k % 3 != 0) at.y = 0.88f;
            c.g.Tube(Enumerable.Range(0, 8).Select(i => at + V(0.016f * i, 0.025f + 0.025f * Mathf.Sin(1.7f * i), 0.025f * Mathf.Cos(1.7f * i))).ToArray(), _ => 0.009f, 3, (_, _) => Fresh);
        }
        c.FjordBoard(Dark, V(-0.78f, 0.74f, 0.66f), V(0.24f, 0.18f, 0.06f));
        c.Spar(Dark, V(-0.78f, 0.74f, 0.66f), V(-0.78f, 0.74f, 0.68f), 0.05f, 7);
        for (int k = 0; k < 5; k++) c.FjordBoard(k % 2 == 0 ? Fresh : Worn, V(0f, 0.24f + 0.035f * k, 0.32f), V(1.5f - 0.1f * k, 0.03f, 0.22f), Yaw(1.5f * (k - 2)));
    });

    public static HulkThing Counter(FjordHousehold who) => new("a counter with scales and shelves behind it", 1.9f, 1.75f, 2f, c =>
    {
        for (int row = 0; row < 4; row++)
        {
            float y = 0.42f + 0.44f * row;
            c.FjordBoard(Worn, V(0f, y, 0.16f), V(1.84f, 0.035f, 0.3f));
            for (int k = 0; k < 7; k++)
            {
                float x = -0.78f + 0.26f * k;
                int what = (k + row * 3 + c.seed) % 5;
                string[] looks = { who.cloth, Linen, who.cover, CityLooks.Saffron, CityLooks.Russet };
                if (row == 3 && what > 2) continue;
                switch (what)
                {
                    case 0: c.Pot(V(x, y + 0.018f, 0.17f), 0.25f, Clay); break;
                    case 1: for (int j = 0; j < 3; j++) c.FjordBoard(looks[(j + k) % 5], V(x, y + 0.05f + 0.066f * j, 0.16f), V(0.23f, 0.06f, 0.24f)); break;
                    case 2: c.g.Tube(new[] { V(x, y + 0.02f, 0.17f), V(x, y + 0.2f, 0.17f), V(x, y + 0.25f, 0.17f), V(x, y + 0.31f, 0.17f) }, t => t < 0.5f ? 0.06f : 0.024f, 9, (_, _) => k % 2 == 0 ? CityLooks.GlassGreen : CityLooks.GlassAmber); break;
                    case 3: SmallThings.Coil(c.g, V(x, y + 0.02f, 0.17f), 0.1f, 4, 0.034f, CityLooks.Rope, Rope); break;
                    default: c.FjordBoard(who.wood, V(x, y + 0.11f, 0.16f), V(0.21f, 0.18f, 0.24f)); break;
                }
            }
        }
        foreach (float x in new[] { -0.93f, 0.93f }) c.FjordBoard(Dark, V(x, 0.98f, 0.16f), V(0.04f, 1.96f, 0.32f));
        c.FjordBoard(who.wood, V(-0.2f, 0.45f, 1.45f), V(1.46f, 0.86f, 0.44f));
        for (int k = 0; k < 3; k++) Panel(c, Worn, who.wood, V(-0.68f + 0.48f * k, 0.45f, 1.68f), 0.43f, 0.68f, 0.018f);
        c.FjordBoard(Worn, V(-0.2f, 0.9f, 1.45f), V(1.54f, 0.05f, 0.54f));
        var foot = V(-0.55f, 0.925f, 1.45f);
        c.FjordTurned(foot, Brass, 9, (0f, 0.08f), (0.02f, 0.07f), (0.05f, 0.014f), (0.4f, 0.012f));
        c.Spar(Brass, foot + V(-0.2f, 0.42f, 0f), foot + V(0.2f, 0.38f, 0f), 0.016f, 5);
        foreach (float s in new[] { -1f, 1f })
        {
            var end = foot + V(0.2f * s, s < 0f ? 0.42f : 0.38f, 0f);
            for (int k = 0; k < 3; k++) c.Rope(end, end + V(0.075f * Mathf.Cos(2.1f * k), -0.24f, 0.075f * Mathf.Sin(2.1f * k)), 0f, 0.005f);
            c.Bowl(end - V(0f, 0.27f, 0f), 0.085f, Brass, s < 0f ? Linen : null);
        }
        for (int k = 0; k < 4; k++) c.FjordTurned(V(-0.2f + 0.08f * k, 0.925f, 1.38f), Brass, 8, (0f, 0.03f - 0.004f * k), (0.05f - 0.007f * k, 0.03f - 0.004f * k), (0.06f - 0.007f * k, 0.01f));
        c.FjordBoard(Linen, V(0.3f, 0.93f, 1.46f), V(0.3f, 0.014f, 0.36f), Yaw(9f));
        c.FjordBoard(CityLooks.DarkHide, V(0.3f, 0.927f, 1.46f), V(0.33f, 0.01f, 0.39f), Yaw(9f));
    });

    public static HulkThing Desk(FjordHousehold who) => new("a writing desk and its chair", 1.24f, 1.18f, 1.15f, c =>
    {
        c.FjordBoard(Dark, V(0f, 0.74f, 0.33f), V(1.2f, 0.045f, 0.62f));
        Legs(c, Dark, 1.14f, 0.06f, 0.6f, 0.72f);
        c.FjordBoard(Dark, V(0f, 0.65f, 0.33f), V(1.06f, 0.12f, 0.52f));
        c.FjordBoard(Dark, V(0f, 0.9f, 0.1f), V(1.1f, 0.03f, 0.2f));
        foreach (float x in new[] { -0.52f, 0f, 0.52f }) c.FjordBoard(Dark, V(x, 0.83f, 0.1f), V(0.03f, 0.14f, 0.2f));
        for (int k = 0; k < 6; k++) c.FjordBoard(new[] { CityLooks.DarkHide, who.cloth, CityLooks.PaleHide }[k % 3], V(-0.42f + 0.055f * k, 1.0f, 0.1f), V(0.045f, 0.17f + 0.02f * (k % 2), 0.14f));
        foreach (float s in new[] { -1f, 1f }) c.FjordBoard(Linen, V(0.02f + s * 0.11f, 0.79f, 0.42f), V(0.22f, 0.012f, 0.3f), Roll(s * -7f));
        for (int j = 0; j < 7; j++) foreach (float s in new[] { -1f, 1f }) c.FjordBoard(CityLooks.MarkBlack, V(0.02f + s * 0.11f, 0.798f, 0.31f + 0.036f * j), V(0.15f, 0.003f, 0.008f), Roll(s * -7f));
        c.FjordTurned(V(0.4f, 0.765f, 0.4f), Iron, 8, (0f, 0.03f), (0.04f, 0.035f), (0.05f, 0.015f));
        c.g.Tube(new[] { V(0.4f, 0.8f, 0.4f), V(0.45f, 0.92f, 0.38f), V(0.53f, 1.03f, 0.35f) }, t => 0.004f + 0.022f * Mathf.Sin(Mathf.PI * t), 4, (_, _) => Linen, (a, _) => 0.2f + 0.8f * Mathf.Abs(Mathf.Cos(a)));
        Candle(c, V(-0.42f, 0.765f, 0.42f), Brass, 0.7f);
        c.FjordBoard(Dark, V(0f, 0.44f, 0.88f), V(0.44f, 0.045f, 0.42f));
        Legs(c, Dark, 0.42f, 0.68f, 1.08f, 0.42f, 0.045f);
        foreach (float x in new[] { -0.19f, 0.19f }) c.FjordBoard(Dark, V(x, 0.76f, 1.09f), V(0.04f, 0.62f, 0.04f), Quaternion.Euler(6f, 0f, 0f));
        for (int k = 0; k < 3; k++) c.FjordBoard(Dark, V(0f, 0.66f + 0.17f * k, 1.08f + 0.018f * k), V(0.36f, 0.07f, 0.025f), Quaternion.Euler(6f, 0f, 0f));
        c.Seat(V(0f, 0.47f, 0.88f), 180f);
    });

    public static HulkThing SeaBags(FjordHousehold who) => new("the lodgers' sea bags on their hooks", 1.7f, 0.42f, 1.8f, c =>
    {
        c.FjordBoard(who.wood, V(0f, 1.68f, 0.03f), V(1.66f, 0.13f, 0.03f));
        string[] looks = { CityLooks.OldSail, Linen, CityLooks.TanSail, who.cover, CityLooks.OldSail };
        for (int k = 0; k < 5; k++)
        {
            float x = -0.68f + 0.34f * k, l = 0.62f + 0.12f * c.U(k, 9611);
            c.Spar(Iron, V(x, 1.66f, 0.04f), V(x, 1.69f, 0.13f), 0.018f, 5);
            if (k == 3) { Coat(c, V(x, 1.66f, 0.13f), 0.8f, CityLooks.GoldBoard); continue; }
            c.g.Tube(new[] { V(x, 1.66f, 0.13f), V(x, 1.56f, 0.14f), V(x, 1.5f, 0.15f), V(x, 1.56f - l * 0.6f, 0.17f), V(x, 1.56f - l, 0.17f), V(x, 1.54f - l, 0.17f) }, t => t < 0.1f ? 0.02f : t < 0.3f ? 0.035f : t < 0.5f ? 0.11f : 0.135f, 9, (_, _) => looks[k], (a, t) => 1f + 0.08f * Mathf.Sin(3f * a + 5f * t + k));
            for (int j = 0; j <= k; j++) c.FjordBoard(CityLooks.MarkBlack, V(x - 0.05f + 0.025f * j, 1.68f, 0.047f), V(0.008f, 0.06f, 0.004f));
        }
        c.FjordBoard(Worn, V(0f, 0.36f, 0.22f), V(1.6f, 0.045f, 0.34f));
        foreach (float x in new[] { -0.72f, 0f, 0.72f }) c.FjordBoard(Dark, V(x, 0.17f, 0.22f), V(0.05f, 0.35f, 0.3f));
        foreach (float x in new[] { -0.45f, 0.35f }) c.Seat(V(x, 0.39f, 0.24f));
    });

    public static HulkThing Washtub(FjordHousehold who) => new("a washtub and its board", 0.86f, 0.8f, 0.95f, c =>
    {
        c.FjordTurned(V(0f, 0f, 0.42f), Worn, 14, (0f, 0.3f), (0.16f, 0.33f), (0.4f, 0.37f), (0.4f, 0.34f), (0.3f, 0.33f));
        c.FjordDisc(V(0f, 0.32f, 0.42f), Vector3.up, 0.325f, 0.012f, CityLooks.OldLimewash, 14);
        foreach (float y in new[] { 0.08f, 0.33f }) c.FjordRing(V(0f, y, 0.42f), Vector3.right, Vector3.forward, 0.318f + 0.12f * y, 0.01f, Iron, 14);
        var lean = Quaternion.Euler(-18f, 0f, 0f);
        c.FjordBoard(Worn, V(0f, 0.55f, 0.22f), V(0.36f, 0.7f, 0.025f), lean);
        for (int k = 0; k < 8; k++) c.FjordBoard(CityLooks.CoinSilver, V(0f, 0.55f, 0.22f) + lean * V(0f, -0.18f + 0.055f * k, 0.018f), V(0.3f, 0.025f, 0.02f), lean);
        c.g.Tube(new[] { V(-0.36f, 0.42f, 0.5f), V(-0.2f, 0.43f, 0.6f), V(0f, 0.36f, 0.55f), V(0.14f, 0.35f, 0.42f) }, t => 0.05f + 0.03f * Mathf.Sin(7f * t), 8, (_, _) => Linen);
    });

    public static HulkThing Cheeses(FjordHousehold who) => new("a shelf of cheeses and a churn", 1.2f, 0.5f, 1.7f, c =>
    {
        foreach (float x in new[] { -0.57f, 0.57f }) c.FjordBoard(Dark, V(x, 0.84f, 0.17f), V(0.05f, 1.68f, 0.32f));
        for (int row = 0; row < 3; row++)
        {
            float y = 0.74f + 0.34f * row;
            c.FjordBoard(Worn, V(0f, y, 0.17f), V(1.1f, 0.035f, 0.32f));
            for (int k = 0; k < 4; k++) if (c.U(k + row * 5, 9621) < 0.85f) c.g.Tube(new[] { V(-0.4f + 0.265f * k, y + 0.02f, 0.18f), V(-0.4f + 0.265f * k, y + 0.05f, 0.18f), V(-0.4f + 0.265f * k, y + 0.12f, 0.18f), V(-0.4f + 0.265f * k, y + 0.14f, 0.18f) }, t => t is < 0.1f or > 0.9f ? 0.1f : 0.115f, 13, (_, _) => k % 2 == row % 2 ? CityLooks.GoldBoard : CityLooks.BreadCrust);
        }
        c.FjordTurned(V(-0.22f, 0f, 0.26f), Worn, 11, (0f, 0.17f), (0.25f, 0.15f), (0.56f, 0.12f), (0.58f, 0.13f), (0.59f, 0.04f));
        foreach (float y in new[] { 0.1f, 0.3f, 0.5f }) c.FjordRing(V(-0.22f, y, 0.26f), Vector3.right, Vector3.forward, 0.172f - 0.08f * y, 0.009f, Iron, 11);
        c.Spar(Fresh, V(-0.22f, 0.56f, 0.26f), V(-0.22f, 0.7f, 0.4f), 0.026f, 6);
        SmallThings.Basket(c.g, V(0.28f, 0f, 0.26f), 0.4f, 0.26f, CityLooks.HomeStraw, Old, CityLooks.HullWeed);
    });

    public static HulkThing Carving(FjordHousehold who) => new("a stool, a knife and a floor of shavings", 1.1f, 0.9f, 1f, c =>
    {
        c.FjordBoard(Dark, V(0f, 0.62f, 0.2f), V(1f, 0.05f, 0.36f));
        Legs(c, Dark, 0.96f, 0.05f, 0.36f, 0.6f, 0.05f);
        for (int k = 0; k < 4; k++) Bird(c, V(-0.38f + 0.2f * k, 0.645f, 0.2f), 0.13f, k < 2 ? Fresh : k == 2 ? Bone : Worn, k * 40f, k > 0);
        c.FjordBoard(CityLooks.CoinSilver, V(0.36f, 0.652f, 0.24f), V(0.13f, 0.006f, 0.022f), Yaw(30f));
        c.Spar(Dark, V(0.42f, 0.655f, 0.205f), V(0.5f, 0.655f, 0.16f), 0.022f, 6);
        c.FjordTurned(V(-0.05f, 0f, 0.66f), Worn, 10, (0f, 0.03f), (0.38f, 0.03f), (0.38f, 0.17f), (0.42f, 0.17f));
        foreach (float a in new[] { 0.4f, 2.5f, 4.6f }) c.Spar(Dark, V(-0.05f, 0.38f, 0.66f), V(-0.05f + 0.2f * Mathf.Cos(a), 0f, 0.66f + 0.2f * Mathf.Sin(a)), 0.03f, 6);
        for (int k = 0; k < 16; k++)
        {
            var at = V(-0.4f + 0.8f * c.U(k, 9631), 0.012f, 0.3f + 0.6f * c.U(k, 9632));
            c.g.Tube(Enumerable.Range(0, 5).Select(i => at + Yaw(50f * k) * V(0.02f * i, 0.014f + 0.013f * Mathf.Sin(1.9f * i), 0.012f * Mathf.Cos(1.9f * i))).ToArray(), _ => 0.006f, 3, (_, _) => Fresh);
        }
        c.Seat(V(-0.05f, 0.42f, 0.66f), 180f);
    });

    static void Bird(HulkCraft c, Vector3 at, float size, string look, float turn, bool open, bool hung = false)
    {
        var by = Yaw(turn);
        Vector3 P(float x, float y, float z) => at + by * (V(x, y, z) * size);
        c.g.Tube(new[] { P(-0.95f, 0.42f, 0f), P(-0.5f, 0.36f, 0f), P(0f, 0.32f, 0f), P(0.4f, 0.42f, 0f), P(0.62f, 0.62f, 0f), P(0.8f, 0.62f, 0f), P(1.02f, 0.58f, 0f) }, t => size * (t < 0.1f ? 0.05f : t < 0.25f ? 0.14f : t < 0.45f ? 0.25f : t < 0.6f ? 0.2f : t < 0.75f ? 0.14f : t < 0.9f ? 0.11f : 0.02f), 7, (_, j) => j > 5 ? Dark : look);
        if (open || hung)
            foreach (float s in new[] { -1f, 1f }) c.g.Leaf(3, 2, (i, j) => P(0.2f - 0.5f * j * (1f - 0.25f * i) - 0.12f * i, 0.42f + (hung ? 0.13f : 0.2f) * i - 0.03f * i * i, s * (0.12f + 0.3f * i)), look);
        if (!hung) c.Spar(Dark, P(0f, 0f, 0f), P(0f, 0.2f, 0f), size * 0.07f, 4);
    }

    static void Shelf(HulkCraft c, string look, float y, float wide = 0.9f)
    {
        c.FjordBoard(look, V(0f, y, 0.2f), V(wide, 0.045f, 0.38f));
        foreach (float x in new[] { -wide * 0.38f, wide * 0.38f }) c.FjordBoard(Dark, V(x, y * 0.5f, 0.2f), V(0.05f, y, 0.3f));
    }

    static void Hull(HulkCraft c, Vector3 at, float half, float wide, float deep, string look, string rail, bool cut = false)
    {
        foreach (float s in cut ? new[] { 1f } : new[] { -1f, 1f })
            c.g.Leaf(10, 4, (i, j) =>
            {
                float u = i / 5f - 1f, t = j / 4f, full = Mathf.Pow(Mathf.Max(0f, 1f - u * u), 0.55f);
                return at + V(half * u * (0.86f + 0.14f * t), deep * (t - 1f) * (0.55f + 0.45f * full) + 0.32f * deep * u * u * t, s * wide * full * Mathf.Sqrt(t));
            }, look, rail);
        foreach (float s in cut ? new[] { 1f } : new[] { -1f, 1f }) c.g.Tube(Enumerable.Range(0, 11).Select(i => i / 5f - 1f).Select(u => at + V(half * u, 0.32f * deep * u * u, s * wide * Mathf.Pow(Mathf.Max(0f, 1f - u * u), 0.55f))).ToArray(), _ => 0.012f + 0.01f * half, 5, (_, _) => rail, null, false);
    }

    public static (float wide, float deep, float high) SizeOf(string own) => own switch
    {
        "a bed that is a boat" => (2.5f, 1.2f, 1.1f),
        "a clock taller than a man" => (0.6f, 0.4f, 2.12f),
        "a wall of books" or "a wall of little drawers" => (1.7f, 0.4f, 1.98f),
        "a child's boat on the stocks" => (1.7f, 0.72f, 0.9f),
        "a spyglass on three legs" => (0.9f, 0.8f, 1.5f),
        "a lamb asleep by the stove" => (0.9f, 0.62f, 0.45f),
        "a quilt of forty fleeces" or "seven sheep bells, big to small" or "a board of the lodgers' marks" or "half hulls of every boat built" => (1.4f, 0.2f, 1.9f),
        "a second place laid for years" => (1.1f, 1.7f, 1.1f),
        "a hundred carved birds" => (1.5f, 0.42f, 1.9f),
        _ => (1f, 0.5f, 1.8f),
    };

    public static HulkThing Own(FjordHousehold who)
    {
        var (wide, deep, high) = SizeOf(who.own);
        return new HulkThing(who.own, wide, deep, high, c => Owned(c, who));
    }

    static void Owned(HulkCraft c, FjordHousehold who)
    {
        var g = c.g;
        switch (who.own)
        {
            case "a boat in full sail hung from a beam":
                Shelf(c, who.wood, 0.86f, 0.98f);
                foreach (float x in new[] { -0.2f, 0.2f }) c.FjordBoard(Dark, V(x, 0.95f, 0.22f), V(0.04f, 0.14f, 0.2f));
                Hull(c, V(0f, 1.13f, 0.22f), 0.44f, 0.12f, 0.2f, CityLooks.RustBoard, Linen);
                foreach (var (x, h) in new[] { (-0.14f, 0.52f), (0.14f, 0.6f) })
                {
                    c.Spar(Fresh, V(x, 1.06f, 0.22f), V(x, 1.1f + h, 0.22f), 0.016f, 6);
                    g.Leaf(4, 4, (i, j) => V(x - 0.13f + 0.065f * i, 1.18f + (h - 0.12f) * j / 4f, 0.22f + 0.05f * Mathf.Sin(Mathf.PI * j / 4f)), Linen);
                }
                g.Leaf(3, 3, (i, j) => V(0.2f + 0.24f * i / 3f * (1f - j / 3f), 1.14f + 0.44f * j / 3f, 0.22f), Linen);
                c.Spar(Fresh, V(0.38f, 1.16f, 0.22f), V(0.58f, 1.24f, 0.22f), 0.014f, 5);
                break;
            case "a whale's backbone to sit on":
                g.Tube(new[] { V(0f, 0f, 0.26f), V(0f, 0.04f, 0.26f), V(0f, 0.2f, 0.26f), V(0f, 0.36f, 0.26f), V(0f, 0.4f, 0.26f) }, t => t is < 0.3f or > 0.7f ? 0.19f : 0.15f, 14, (_, _) => Bone);
                foreach (var a in new[] { 0.2f, Mathf.PI - 0.2f, Mathf.PI * 1.5f }) g.Tube(new[] { V(0.12f * Mathf.Cos(a), 0.22f, 0.26f - 0.1f * Mathf.Sin(a)), V(0.3f * Mathf.Cos(a), 0.25f, 0.26f - 0.18f * Mathf.Sin(a)), V(0.46f * Mathf.Cos(a), 0.3f, 0.26f - 0.22f * Mathf.Sin(a)) }, t => 0.05f + 0.035f * t, 7, (_, _) => Bone, (b, _) => 0.45f + 0.55f * Mathf.Abs(Mathf.Cos(b)));
                g.Tube(new[] { V(-0.4f, 1.0f, 0.06f), V(-0.2f, 1.42f, 0.06f), V(0.1f, 1.62f, 0.06f), V(0.42f, 1.58f, 0.06f) }, t => 0.045f - 0.02f * t, 7, (_, _) => Bone);
                c.Seat(V(0f, 0.41f, 0.26f));
                break;
            case "a string of floats, one for every lost net":
                c.FjordBoard(Worn, V(0f, 1.74f, 0.02f), V(0.92f, 0.1f, 0.035f));
                for (int k = 0; k < 4; k++)
                {
                    float x = -0.36f + 0.24f * k, y = 1.72f;
                    c.Spar(Dark, V(x, 1.75f, 0.03f), V(x, 1.77f, 0.1f), 0.022f, 6);
                    int count = 3 + (k * 2 + 1) % 3;
                    c.Rope(V(x, 1.76f, 0.09f), V(x, y - 0.21f * count, 0.1f), 0f, 0.014f);
                    for (int n = 0; n < count; n++)
                    {
                        float round = 0.082f - 0.012f * ((n + k) % 3);
                        var at = V(x, y - 0.13f - 0.205f * n, 0.1f);
                        bool glass = (n + k) % 2 == 0;
                        g.Tube(new[] { at - Vector3.up * round, at - Vector3.up * round * 0.85f, at - Vector3.up * round * 0.45f, at, at + Vector3.up * round * 0.45f, at + Vector3.up * round * 0.85f, at + Vector3.up * round }, t => round * Mathf.Max(0.06f, Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(2f * t - 1f, 2f)))), 12, (_, _) => glass ? CityLooks.GlassGreen : n % 3 == 1 ? CityLooks.HullBrown : Worn);
                        if (!glass) continue;
                        c.FjordRing(at, Vector3.right, Vector3.up, round + 0.004f, 0.006f, Rope, 14);
                        c.FjordRing(at, Vector3.forward, Vector3.up, round + 0.004f, 0.006f, Rope, 14);
                        c.FjordRing(at, Vector3.right, Vector3.forward, round + 0.004f, 0.006f, Rope, 14);
                    }
                }
                break;
            case "a halibut's tail nailed over the door":
                g.Leaf(6, 4, (i, j) => V((-0.1f - 0.34f * j / 4f) * (1f - i / 3f), 1.78f - 0.42f * j / 4f + 0.12f * Mathf.Sin(Mathf.PI * i / 6f) * j / 4f, 0.04f + 0.02f * (i % 2)), CityLooks.HullOldTar, CityLooks.HullOldTar);
                c.FjordBoard(Worn, V(0f, 0.76f, 0.2f), V(0.9f, 0.045f, 0.36f));
                Legs(c, Dark, 0.86f, 0.04f, 0.36f, 0.74f);
                foreach (float x in new[] { -0.24f, 0.1f, 0.3f }) g.Tube(new[] { V(x, 0.78f, 0.2f), V(x, 0.96f, 0.2f), V(x, 1.02f, 0.2f), V(x, 1.06f, 0.2f) }, t => t < 0.6f ? 0.05f : 0.02f, 8, (_, _) => x < 0f ? CityLooks.GlassBlue : CityLooks.GlassGreen);
                break;
            case "seven spoons on the wall, a hook empty":
                c.FjordBoard(who.wood, V(0f, 1.52f, 0.03f), V(0.96f, 0.16f, 0.035f));
                for (int k = 0; k < 8; k++)
                {
                    float x = -0.41f + 0.117f * k;
                    c.Spar(Iron, V(x, 1.5f, 0.04f), V(x, 1.51f, 0.085f), 0.012f, 4);
                    if (k == 5) continue;
                    g.Tube(new[] { V(x, 1.53f, 0.075f), V(x, 1.36f, 0.075f), V(x, 1.3f, 0.075f) }, _ => 0.009f, 5, (_, _) => Fresh);
                    g.Tube(new[] { V(x, 1.31f, 0.075f), V(x, 1.27f, 0.08f), V(x, 1.21f, 0.08f) }, t => 0.012f + 0.024f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.2f + t)), 7, (_, _) => Fresh, (a, _) => 0.5f + 0.5f * Mathf.Abs(Mathf.Cos(a)));
                }
                Shelf(c, who.wood, 0.8f, 0.92f);
                for (int k = 0; k < 7; k++) Mug(c, V(-0.36f + 0.115f * k, 0.823f, 0.2f), k % 2 == 0 ? Clay : Old);
                break;
            case "a man's boots nobody may move":
                Fleece(c, V(0f, 0.01f, 0.3f), 0.7f, 0.36f, CityLooks.Russet, 0.02f);
                foreach (float s in new[] { -1f, 1f }) g.Tube(new[] { V(0.09f * s, 0.62f, 0.24f), V(0.09f * s, 0.4f, 0.25f), V(0.09f * s, 0.12f, 0.24f), V(0.1f * s, 0.07f, 0.3f), V(0.11f * s, 0.065f, 0.42f) }, t => t < 0.3f ? 0.085f : t < 0.6f ? 0.066f : 0.056f, 9, (_, _) => CityLooks.DarkHide);
                Coat(c, V(0f, 1.7f, 0.14f), 0.9f, CityLooks.Indigo);
                g.Tube(new[] { V(0f, 1.72f, 0.13f), V(0f, 1.76f, 0.13f), V(0f, 1.77f, 0.13f), V(0f, 1.86f, 0.13f) }, t => t < 0.4f ? 0.16f : 0.085f, 11, (_, _) => CityLooks.HullOldTar);
                Candle(c, V(0.36f, 0f, 0.3f), Iron, 0.3f);
                break;
            case "a board of the lodgers' marks":
                c.FjordBoard(who.wood, V(0f, 1.3f, 0.025f), V(1.34f, 1f, 0.035f));
                for (int k = 0; k < 20; k++)
                {
                    float x = -0.52f + 0.26f * (k % 5), y = 1.66f - 0.24f * (k / 5);
                    c.FjordBoard(Worn, V(x, y, 0.05f), V(0.2f, 0.18f, 0.015f));
                    for (int j = 0; j < 3; j++) c.FjordBoard(k % 4 == 0 ? CityLooks.MarkRed : CityLooks.MarkBlack, V(x + 0.05f * (c.U(k * 3 + j, 9641) - 0.5f), y + 0.05f * (j - 1), 0.06f), V(0.11f, 0.014f, 0.006f), Roll(180f * c.U(k * 3 + j, 9642)));
                }
                break;
            case "a fiddle left for the rent":
                Shelf(c, who.wood, 0.8f, 0.9f);
                var lean = Quaternion.Euler(-14f, 0f, 9f);
                Vector3 F(float x, float y, float z) => V(-0.05f, 0.83f, 0.24f) + lean * V(x, y, z);
                g.Tube(new[] { F(0f, 0.17f, -0.025f), F(0f, 0.17f, 0.025f) }, _ => 0.12f, 18, (_, _) => CityLooks.RustBoard, (a, _) => 0.86f - 0.32f * Mathf.Cos(2f * a) - 0.16f * Mathf.Cos(4f * a));
                c.FjordBoard(Dark, F(0f, 0.42f, 0.035f), V(0.032f, 0.38f, 0.02f), lean);
                g.Tube(new[] { F(0f, 0.61f, 0.03f), F(0f, 0.66f, 0.02f), F(0f, 0.665f, 0.05f) }, t => 0.024f - 0.006f * t, 6, (_, _) => Dark);
                for (int k = 0; k < 4; k++) c.Rope(F(-0.011f + 0.0075f * k, 0.06f, 0.04f), F(-0.009f + 0.006f * k, 0.6f, 0.05f), 0f, 0.003f, Linen);
                foreach (float s in new[] { -1f, 1f }) c.FjordBoard(CityLooks.MarkBlack, F(0.05f * s, 0.16f, 0.028f), V(0.008f, 0.09f, 0.006f), lean * Roll(-10f * s));
                c.Spar(Dark, V(0.24f, 0.84f, 0.12f), V(0.34f, 1.44f, 0.05f), 0.012f, 5);
                break;
            case "a rose of iron":
                Shelf(c, who.wood, 0.8f, 0.7f);
                c.FjordTurned(V(0f, 0.823f, 0.2f), Iron, 9, (0f, 0.1f), (0.03f, 0.09f), (0.05f, 0.02f));
                g.Tube(new[] { V(0f, 0.86f, 0.2f), V(0.03f, 1.05f, 0.2f), V(-0.01f, 1.3f, 0.2f) }, _ => 0.012f, 6, (_, _) => Iron);
                for (int ring = 0; ring < 3; ring++)
                    for (int k = 0; k < 5 + ring; k++)
                    {
                        float a = Round * (k + 0.5f * ring) / (5 + ring), o = 0.045f + 0.045f * ring;
                        var out_ = V(Mathf.Cos(a), 0f, Mathf.Sin(a));
                        g.Leaf(2, 2, (i, j) => V(-0.01f, 1.3f, 0.2f) + out_ * (o * (0.3f + 0.45f * j)) + Vector3.Cross(out_, Vector3.up) * (o * 0.75f * (i - 1)) + Vector3.up * (0.11f - 0.028f * ring - 0.012f * j * ring), ring == 2 ? Iron : CityLooks.LavaRust);
                    }
                foreach (float s in new[] { -1f, 1f }) g.Leaf(3, 2, (i, j) => V(0.02f + s * (0.04f + 0.06f * i), 1.04f + 0.03f * i, 0.2f + 0.035f * (j - 1) * Mathf.Sin(Mathf.PI * (i + 0.4f) / 3.6f)), Iron);
                break;
            case "a candle tree with twelve arms":
                c.FjordTurned(V(0f, 0f, 0.26f), Iron, 9, (0f, 0.2f), (0.02f, 0.19f), (0.05f, 0.03f), (1.5f, 0.016f), (1.6f, 0.03f));
                for (int k = 0; k < 12; k++)
                {
                    float a = Round * k / 4f + 0.52f * (k / 4), y = 0.8f + 0.32f * (k / 4), o = 0.24f - 0.045f * (k / 4);
                    var end = V(o * Mathf.Cos(a), y + 0.1f, 0.26f + o * Mathf.Sin(a) * 0.8f);
                    g.Tube(new[] { V(0f, y, 0.26f), Vector3.Lerp(V(0f, y, 0.26f), end, 0.6f) - Vector3.up * 0.08f, end }, _ => 0.009f, 5, (_, _) => Iron);
                    c.FjordDisc(end, Vector3.up, 0.032f, 0.012f, Iron, 7);
                    g.Tube(new[] { end, end + Vector3.up * 0.1f }, _ => 0.012f, 6, (_, _) => Bone);
                    if (k % 3 == 0) g.Tube(new[] { end + Vector3.up * 0.105f, end + Vector3.up * 0.125f, end + Vector3.up * 0.16f }, t => 0.003f + 0.01f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.25f + t)), 5, (_, _) => CityLooks.LampFlame);
                }
                c.lit.small.Add((c.Out(V(0f, 1.5f, 0.5f)), 0.7f, CityLooks.LampFlame));
                break;
            case "a cockerel of iron":
                Shelf(c, who.wood, 0.8f, 0.8f);
                c.FjordTurned(V(0f, 0.823f, 0.2f), Iron, 9, (0f, 0.11f), (0.02f, 0.1f), (0.04f, 0.014f), (0.26f, 0.012f));
                g.Tube(new[] { V(-0.17f, 1.24f, 0.2f), V(-0.06f, 1.13f, 0.2f), V(0.08f, 1.14f, 0.2f), V(0.15f, 1.27f, 0.2f), V(0.17f, 1.39f, 0.2f), V(0.21f, 1.4f, 0.2f), V(0.28f, 1.385f, 0.2f) }, t => t < 0.1f ? 0.03f : t < 0.4f ? 0.1f : t < 0.6f ? 0.075f : t < 0.8f ? 0.045f : 0.012f, 8, (_, _) => Iron, (a, _) => 0.45f + 0.55f * Mathf.Abs(Mathf.Sin(a)));
                for (int k = 0; k < 5; k++) g.Tube(new[] { V(-0.14f, 1.18f, 0.19f + 0.005f * k), V(-0.26f - 0.015f * k, 1.36f - 0.02f * k, 0.18f + 0.01f * k), V(-0.36f, 1.4f - 0.055f * k, 0.18f + 0.01f * k), V(-0.4f, 1.32f - 0.06f * k, 0.18f + 0.01f * k) }, t => 0.014f - 0.007f * t, 5, (_, _) => k % 2 == 0 ? Iron : CityLooks.LavaRust);
                for (int k = 0; k < 3; k++) c.FjordDisc(V(0.14f + 0.03f * k, 1.45f - 0.008f * k, 0.2f), Vector3.forward, 0.026f, 0.012f, CityLooks.RustBoard, 7);
                break;
            case "a bed that is a boat":
                Hull(c, V(0f, 0.62f, 0.6f), 1.2f, 0.56f, 0.52f, who.wood, Worn);
                foreach (float x in new[] { -0.6f, 0.6f }) c.FjordBoard(Dark, V(x, 0.08f, 0.6f), V(0.1f, 0.16f, 0.8f));
                foreach (float s in new[] { -1f, 1f }) c.FjordBoard(who.wood, V(1.16f * s, 0.8f, 0.6f), V(0.08f, 0.5f, 0.06f), Roll(-14f * s));
                Mattress(c, who, who.cover, -0.72f, 0.72f, 0.29f, 0.91f, 0.5f, 2);
                c.Seat(V(0f, 0.6f, 0.6f), 90f, true, 2);
                break;
            case "half hulls of every boat built":
                for (int k = 0; k < 5; k++)
                {
                    float y = 1.76f - 0.27f * k, half = 0.56f - 0.05f * (k * 2 % 5);
                    c.FjordBoard(Dark, V(0f, y - 0.03f, 0.02f), V(1.3f, 0.2f, 0.025f));
                    Hull(c, V(0f, y + 0.03f, 0.035f), half, 0.07f, 0.13f, new[] { Fresh, CityLooks.RustBoard, Worn, CityLooks.BlueBoard, Fresh }[k], Dark, true);
                }
                break;
            case "a child's boat on the stocks":
                foreach (float x in new[] { -0.45f, 0f, 0.45f }) c.FjordBoard(Dark, V(x, 0.17f, 0.36f), V(0.08f, 0.34f, 0.4f));
                g.Tube(new[] { V(-0.8f, 0.72f, 0.36f), V(-0.7f, 0.44f, 0.36f), V(-0.4f, 0.37f, 0.36f), V(0.4f, 0.37f, 0.36f), V(0.7f, 0.44f, 0.36f), V(0.8f, 0.72f, 0.36f) }, _ => 0.022f, 6, (_, _) => Fresh);
                for (int k = 0; k < 7; k++)
                {
                    float u = -0.75f + 0.25f * k, full = Mathf.Sqrt(1f - u * u);
                    g.Tube(Enumerable.Range(0, 9).Select(i => i / 4f - 1f).Select(s => V(0.72f * u, 0.4f + 0.3f * s * s + 0.06f * u * u, 0.36f + 0.29f * full * s)).ToArray(), _ => 0.013f, 5, (_, _) => Worn);
                }
                foreach (float s in new[] { -1f, 1f })
                    for (int row = 0; row < 2; row++) g.Leaf(10, 1, (i, j) => { float u = i / 5f - 1f, t = 0.3f + 0.24f * (row + j); return V(0.76f * u, 0.4f + 0.3f * t * t + 0.12f * u * u, 0.36f + s * 0.31f * t * Mathf.Pow(Mathf.Max(0f, 1f - u * u), 0.55f)); }, row == 0 ? Fresh : Worn);
                break;
            case "a clock taller than a man":
                c.FjordBoard(who.wood, V(0f, 0.25f, 0.18f), V(0.52f, 0.5f, 0.32f));
                c.FjordBoard(who.wood, V(0f, 0.95f, 0.17f), V(0.36f, 0.94f, 0.26f));
                c.FjordBoard(who.wood, V(0f, 1.68f, 0.18f), V(0.52f, 0.54f, 0.32f));
                c.FjordBoard(Dark, V(0f, 1.97f, 0.18f), V(0.58f, 0.06f, 0.37f));
                foreach (float s in new[] { -1f, 1f }) c.FjordBoard(Dark, V(0.12f * s, 2.03f, 0.3f), V(0.28f, 0.05f, 0.05f), Roll(-22f * s));
                c.FjordBoard(CityLooks.MarkBlack, V(0f, 0.98f, 0.303f), V(0.2f, 0.66f, 0.006f));
                c.Spar(Brass, V(0.03f, 1.28f, 0.315f), V(-0.02f, 0.86f, 0.315f), 0.012f, 5);
                c.FjordDisc(V(-0.022f, 0.83f, 0.318f), Vector3.forward, 0.055f, 0.014f, Brass, 14);
                c.FjordDisc(V(0f, 1.68f, 0.345f), Vector3.forward, 0.2f, 0.012f, Brass, 20);
                c.FjordDisc(V(0f, 1.68f, 0.352f), Vector3.forward, 0.175f, 0.012f, Bone, 20);
                for (int k = 0; k < 12; k++) c.FjordBoard(CityLooks.MarkBlack, V(0.145f * Mathf.Sin(Round * k / 12f), 1.68f + 0.145f * Mathf.Cos(Round * k / 12f), 0.361f), V(0.012f, k % 3 == 0 ? 0.045f : 0.026f, 0.004f), Roll(-30f * k));
                c.FjordBoard(CityLooks.MarkBlack, V(0.03f, 1.72f, 0.364f), V(0.014f, 0.1f, 0.004f), Roll(-38f));
                c.FjordBoard(CityLooks.MarkBlack, V(-0.055f, 1.66f, 0.366f), V(0.01f, 0.14f, 0.004f), Roll(70f));
                Rose(c, V(0f, 0.26f, 0.346f), 0.11f, CityLooks.Madder);
                break;
            case "a globe with the sea worn off":
                c.FjordTurned(V(0f, 0f, 0.26f), Dark, 9, (0f, 0.2f), (0.04f, 0.18f), (0.07f, 0.04f), (0.62f, 0.035f), (0.66f, 0.06f));
                g.Sheet(18, 10, (i, j) => { float a = Round * i / 18f, b = Mathf.PI * (j / 10f - 0.5f); return V(0f, 0.95f, 0.26f) + V(Mathf.Cos(a) * Mathf.Cos(b), Mathf.Sin(b), Mathf.Sin(a) * Mathf.Cos(b)) * 0.225f; }, (i, j) => 0.5f + 0.5f * KitNoise.Hash(i / 3, j / 2, 9651) < 0.4f ? CityLooks.GoldBoard : j is > 2 and < 7 ? Linen : CityLooks.BlueBoard, true);
                c.FjordRing(V(0f, 0.95f, 0.26f), Quaternion.Euler(0f, 0f, 22f) * Vector3.up, Vector3.right, 0.255f, 0.012f, Brass, 20);
                c.FjordRing(V(0f, 0.95f, 0.26f), Vector3.right, Vector3.forward, 0.275f, 0.018f, Dark, 20);
                foreach (float s in new[] { -1f, 1f }) g.Tube(new[] { V(0f, 0.66f, 0.26f), V(0.2f * s, 0.72f, 0.26f), V(0.275f * s, 0.95f, 0.26f) }, _ => 0.014f, 5, (_, _) => Dark);
                break;
            case "a wall of little drawers":
                c.FjordBoard(Dark, V(0f, 0.98f, 0.17f), V(1.66f, 1.94f, 0.32f));
                for (int k = 0; k < 7; k++)
                    for (int row = 0; row < 8; row++)
                    {
                        var at = V(-0.69f + 0.23f * k, 0.2f + 0.225f * row, 0.335f + (c.U(k * 9 + row, 9661) < 0.1f ? 0.05f : 0f));
                        c.FjordBoard((k * 3 + row * 5) % 7 == 0 ? CityLooks.GoldBoard : who.wood, at, V(0.205f, 0.2f, 0.03f));
                        c.FjordDisc(at + V(0f, 0f, 0.025f), Vector3.forward, 0.013f, 0.02f, Brass, 6);
                    }
                break;
            case "a glass jar of foreign shells":
                Shelf(c, who.wood, 0.86f, 0.8f);
                for (int k = 0; k < 22; k++)
                {
                    float a = 2.4f * k, o = 0.11f * Mathf.Sqrt((k % 8 + 0.5f) / 8f);
                    var at = V(o * Mathf.Cos(a), 0.92f + 0.045f * (k / 4), 0.2f + o * Mathf.Sin(a));
                    g.Tube(new[] { at, at + V(0.02f * Mathf.Cos(a), 0.02f, 0.02f), at + V(0.045f * Mathf.Cos(a), 0.03f, 0.045f * Mathf.Sin(a)) }, t => 0.032f * (1f - 0.9f * t), 6, (_, _) => new[] { Bone, CityLooks.Coral, CityLooks.Clay, CityLooks.GoldBoard }[k % 4]);
                }
                foreach (float y in new[] { 0.885f, 1.2f }) c.FjordRing(V(0f, y, 0.2f), Vector3.right, Vector3.forward, 0.15f, 0.011f, CityLooks.GlassClear, 14);
                for (int k = 0; k < 7; k++) c.Spar(CityLooks.GlassClear, V(0.15f * Mathf.Cos(Round * k / 7f), 0.885f, 0.2f + 0.15f * Mathf.Sin(Round * k / 7f)), V(0.15f * Mathf.Cos(Round * k / 7f), 1.2f, 0.2f + 0.15f * Mathf.Sin(Round * k / 7f)), 0.008f, 4);
                c.FjordTurned(V(0f, 1.2f, 0.2f), Fresh, 12, (0f, 0.13f), (0.05f, 0.13f), (0.06f, 0.05f));
                break;
            case "a wall of books":
                foreach (float x in new[] { -0.82f, 0f, 0.82f }) c.FjordBoard(Dark, V(x, 0.98f, 0.17f), V(0.045f, 1.94f, 0.32f));
                c.FjordBoard(Dark, V(0f, 0.98f, 0.02f), V(1.66f, 1.94f, 0.025f));
                string[] spines = { CityLooks.DarkHide, CityLooks.RustBoard, CityLooks.PaleHide, CityLooks.GreenBoard, CityLooks.DarkHide, CityLooks.BlueBoard, CityLooks.HullBrown };
                for (int row = 0; row < 6; row++)
                {
                    float y = 0.08f + 0.315f * row;
                    c.FjordBoard(Dark, V(0f, y, 0.17f), V(1.66f, 0.03f, 0.32f));
                    foreach (float from in new[] { -0.79f, 0.03f })
                    {
                        float x = from;
                        for (int k = 0; x < from + 0.7f; k++)
                        {
                            float w = 0.034f + 0.03f * c.U(k + row * 40, 9671), h = 0.2f + 0.07f * c.U(k + row * 40, 9672);
                            if (c.U(k + row * 40, 9673) < 0.07f) { x += 0.09f; continue; }
                            c.FjordBoard(spines[(int)(6.99f * c.U(k + row * 40, 9674))], V(x + w * 0.5f, y + 0.015f + h * 0.5f, 0.2f), V(w - 0.003f, h, 0.19f), k % 11 == 7 ? Roll(-9f) : null);
                            x += w + (k % 11 == 7 ? 0.03f : 0f);
                        }
                    }
                }
                c.FjordBoard(Dark, V(0f, 1.97f, 0.18f), V(1.72f, 0.05f, 0.36f));
                break;
            case "a spyglass on three legs":
                var head = V(0f, 1.12f, 0.36f);
                foreach (float a in new[] { 0.5f, 2.6f, 4.7f }) c.Spar(Dark, head, V(0.32f * Mathf.Cos(a), 0f, 0.38f + 0.32f * Mathf.Sin(a)), 0.03f, 6);
                c.FjordDisc(head, Vector3.up, 0.05f, 0.08f, Brass, 9);
                Vector3 from0 = head + V(-0.42f, -0.03f, 0.05f), way0 = V(0.92f, 0.34f, -0.06f).normalized;
                foreach (var (a, b, r) in new[] { (0f, 0.26f, 0.034f), (0.24f, 0.55f, 0.043f), (0.53f, 0.94f, 0.054f) }) g.Tube(new[] { from0 + way0 * a, from0 + way0 * b }, _ => r, 12, (_, _) => a > 0.5f ? CityLooks.DarkHide : Brass);
                foreach (float a in new[] { 0.25f, 0.54f, 0.93f }) g.Tube(new[] { from0 + way0 * (a - 0.012f), from0 + way0 * (a + 0.012f) }, _ => 0.035f + 0.027f * a, 12, (_, _) => Brass);
                break;
            case "a lamb asleep by the stove":
                g.Tube(new[] { V(-0.42f, 0.05f, 0.31f), V(0f, 0.05f, 0.31f), V(0.42f, 0.05f, 0.31f) }, _ => 0.05f, 6, (_, _) => Dark);
                c.FjordTurned(V(0f, 0f, 0.31f), CityLooks.HomeStraw, 12, (0.02f, 0.3f), (0.12f, 0.3f), (0.18f, 0.24f));
                g.Tube(new[] { V(-0.26f, 0.22f, 0.31f), V(-0.2f, 0.25f, 0.31f), V(-0.06f, 0.28f, 0.31f), V(0.1f, 0.27f, 0.31f), V(0.18f, 0.25f, 0.32f) }, t => 0.05f + 0.1f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.14f + 0.8f * t)), 11, (_, _) => Linen, (a, t) => 1f + 0.06f * Mathf.Sin(6f * a + 11f * t));
                g.Tube(new[] { V(0.17f, 0.31f, 0.33f), V(0.25f, 0.3f, 0.38f), V(0.33f, 0.24f, 0.42f), V(0.36f, 0.22f, 0.43f) }, t => t < 0.3f ? 0.065f : t < 0.7f ? 0.055f : 0.03f, 8, (_, j) => j < 3 ? Linen : CityLooks.MarkBlack);
                foreach (float s in new[] { -1f, 1f }) g.Tube(new[] { V(0.22f, 0.33f, 0.37f + 0.05f * s), V(0.2f, 0.31f, 0.38f + 0.12f * s) }, t => 0.024f - 0.012f * t, 5, (_, _) => CityLooks.MarkBlack);
                foreach (float s in new[] { 0f, 1f }) g.Tube(new[] { V(0.1f - 0.2f * s, 0.18f, 0.42f), V(0.2f - 0.2f * s, 0.17f, 0.47f), V(0.27f - 0.2f * s, 0.175f, 0.46f) }, _ => 0.02f, 5, (_, _) => CityLooks.MarkBlack);
                break;
            case "a ram's horns with a hat on each":
                c.FjordBoard(Dark, V(0f, 1.42f, 0.03f), V(0.26f, 0.34f, 0.04f));
                g.Tube(new[] { V(0f, 1.44f, 0.05f), V(0f, 1.42f, 0.16f), V(0f, 1.32f, 0.24f) }, t => 0.09f - 0.04f * t, 8, (_, _) => Bone);
                foreach (float s in new[] { -1f, 1f }) g.Tube(Enumerable.Range(0, 12).Select(i => i * 0.52f).Select(a => V(s * (0.07f + 0.035f * a + 0.13f * (1f - Mathf.Cos(a)) * 0.6f), 1.5f + 0.13f * Mathf.Sin(a), 0.12f + 0.012f * a)).ToArray(), t => 0.046f * (1f - 0.8f * t), 7, (_, j) => j % 2 == 0 ? CityLooks.BoneHoney : CityLooks.BoneGrey);
                foreach (float s in new[] { -1f, 1f })
                {
                    var hat = V(0.3f * s, 1.6f, 0.17f);
                    g.Tube(new[] { hat, hat + Vector3.up * 0.015f, hat + Vector3.up * 0.02f, hat + Vector3.up * 0.13f, hat + Vector3.up * 0.15f }, t => t < 0.4f ? 0.16f : t < 0.9f ? 0.09f : 0.05f, 12, (_, j) => j == 3 ? who.cloth : s < 0f ? CityLooks.HullOldTar : CityLooks.Russet);
                }
                Shelf(c, who.wood, 0.7f, 0.86f);
                for (int k = 0; k < 3; k++) Fleece(c, V(0f, 0.74f + 0.05f * k, 0.2f), 0.66f, 0.34f, k == 1 ? Wool : Linen, 0.07f);
                break;
            case "a quilt of forty fleeces":
                c.Spar(Dark, V(-0.66f, 1.84f, 0.07f), V(0.66f, 1.84f, 0.07f), 0.035f, 6);
                string[] wools = { Linen, Wool, CityLooks.HullBrown, Linen, CityLooks.Smoked };
                for (int k = 0; k < 40; k++)
                {
                    var at = V(-0.56f + 0.16f * (k % 8), 1.72f - 0.24f * (k / 8), 0.06f + 0.012f * (k % 3));
                    g.Tube(new[] { at - Vector3.forward * 0.02f, at + Vector3.forward * 0.015f, at + Vector3.forward * 0.03f }, t => 0.115f - 0.05f * t, 4, (_, _) => wools[(k * 3 + k / 8) % 5], (a, _) => 1f);
                }
                break;
            case "seven sheep bells, big to small":
                c.FjordBoard(who.wood, V(0f, 1.62f, 0.02f), V(1.16f, 0.16f, 0.035f));
                for (int k = 0; k < 7; k++)
                {
                    float big = 0.105f - 0.009f * k, x = -0.48f + 0.158f * k + 0.004f * k * (k - 6f), hang = 1.42f;
                    c.Spar(Dark, V(x, 1.61f, 0.03f), V(x, 1.61f, 0.12f), 0.02f, 6);
                    c.FjordRing(V(x, hang + 0.13f, 0.1f), Vector3.right, Vector3.up, 0.055f, 0.012f, Rope, 10);
                    c.FjordTurned(V(x, hang - 2.1f * big + 0.1f, 0.1f), k % 3 == 1 ? Copper : Brass, 12, (0f, big * 0.55f), (0f, big * 0.92f), (big * 0.12f, big * 0.95f), (big * 0.6f, big * 0.72f), (big * 1.5f, big * 0.58f), (big * 1.85f, big * 0.4f), (big * 2f, 0.01f));
                    c.Spar(Iron, V(x, hang + 0.05f, 0.1f), V(x, hang - 2.1f * big + 0.075f, 0.1f), 0.024f, 6);
                }
                break;
            case "a hundred carved birds":
                for (int row = 0; row < 4; row++) c.FjordBoard(Worn, V(0f, 0.62f + 0.36f * row, 0.13f), V(1.44f, 0.03f, 0.24f));
                foreach (float x in new[] { -0.7f, 0.7f }) c.FjordBoard(Dark, V(x, 0.92f, 0.13f), V(0.035f, 1.84f, 0.25f));
                for (int k = 0; k < 28; k++) Bird(c, V(-0.59f + 0.195f * (k % 7) + 0.03f * c.U(k, 9681), 0.635f + 0.36f * (k / 7), 0.13f), 0.095f, new[] { Fresh, Worn, Bone, Fresh, CityLooks.HullOldTar }[(k * 3 + k / 7) % 5], 150f * c.U(k, 9682) - 75f, k % 3 == 0);
                break;
            case "a second place laid for years":
                c.FjordBoard(Dark, V(0f, 0.73f, 0.86f), V(1f, 0.045f, 0.66f));
                Legs(c, Dark, 0.94f, 0.56f, 1.16f, 0.71f);
                c.FjordBoard(Linen, V(0f, 0.757f, 0.86f), V(0.7f, 0.006f, 0.64f));
                foreach (float s in new[] { -1f, 1f })
                {
                    float z = 0.86f + 0.19f * s;
                    c.FjordDisc(V(0f, 0.768f, z), Vector3.up, 0.12f, 0.012f, CityLooks.OldLimewash, 14);
                    c.Bowl(V(0f, 0.772f, z), 0.075f, s < 0f ? CityLooks.BlueBoard : Clay, s < 0f ? null : CityLooks.BreadCrust);
                    c.Spar(Fresh, V(0.16f, 0.766f, z - 0.08f), V(0.16f, 0.766f, z + 0.08f), 0.013f, 4);
                    Mug(c, V(-0.2f, 0.76f, z), s < 0f ? CityLooks.BlueBoard : Old);
                    float at = 0.86f + 0.6f * s;
                    c.FjordBoard(who.wood, V(0f, 0.44f, at), V(0.42f, 0.045f, 0.36f));
                    foreach (float x in new[] { -0.18f, 0.18f }) foreach (float d in new[] { -0.15f, 0.15f }) c.FjordBoard(Dark, V(x, 0.21f, at + d), V(0.04f, 0.43f, 0.04f));
                    foreach (float x in new[] { -0.18f, 0.18f }) c.FjordBoard(Dark, V(x, 0.74f, at + 0.17f * s), V(0.035f, 0.62f, 0.035f));
                    for (int k = 0; k < 2; k++) c.FjordBoard(who.wood, V(0f, 0.78f + 0.17f * k, at + 0.17f * s), V(0.36f, 0.09f, 0.025f));
                }
                g.Tube(new[] { V(0f, 0.98f, 0.1f), V(0f, 0.95f, 0.1f), V(0f, 0.72f, 0.12f), V(0f, 0.5f, 0.13f) }, t => 0.13f + 0.07f * t, 9, (_, _) => CityLooks.Woad, (a, _) => 0.35f + 0.65f * Mathf.Abs(Mathf.Cos(a)));
                Candle(c, V(0.36f, 0.757f, 0.86f), Iron, 0.45f);
                c.Seat(V(0f, 0.47f, 1.46f), 180f);
                break;
        }
    }

    public static void Hangs(HulkCraft c, FjordHousehold who, Vector3 hook, int number)
    {
        switch (who.living)
        {
            case FjordLiving.Fisher:
                c.Spar(Dark, hook + V(-0.5f, -0.04f, 0f), hook + V(0.5f, -0.04f, 0f), 0.03f, 6);
                for (int k = 0; k < 6; k++) Stockfish(c, hook + V(-0.42f + 0.168f * k, -0.07f, 0f), 0.46f + 0.08f * c.U(k, 9713), k);
                break;
            case FjordLiving.SheepFarmer or FjordLiving.Lodgers:
                c.Spar(Fresh, hook + V(-0.6f, -0.05f, 0f), hook + V(0.6f, -0.05f, 0f), 0.042f, 7);
                foreach (float x in new[] { -0.55f, 0.55f }) c.Rope(hook + V(x, 0.12f, 0f), hook + V(x, -0.07f, 0f), 0f, 0.02f);
                for (int k = 0; k < 6; k++) c.FjordRing(hook + V(-0.4f + 0.16f * k, -0.14f, 0f), Quaternion.Euler(0f, 70f + 9f * k, 0f) * Vector3.right, Vector3.up, 0.1f, 0.018f, CityLooks.HullBrown, 14);
                break;
            case FjordLiving.BoatBuilder:
                foreach (float d in new[] { -0.12f, 0f, 0.12f }) c.FjordBoard(d == 0f ? Fresh : Worn, hook + V(0.1f * d, -0.06f, d), V(1.5f, 0.03f, 0.1f));
                foreach (float x in new[] { -0.5f, 0.5f }) c.FjordBoard(Dark, hook + V(x, -0.09f, 0f), V(0.04f, 0.03f, 0.42f));
                break;
            case FjordLiving.Alone:
                for (int k = 0; k < 7; k++)
                {
                    var at = hook + V(-0.5f + 0.17f * k, -0.2f - 0.05f * (k * 3 % 4), 0.2f * ((k * 5 % 7) / 7f - 0.5f));
                    c.Rope(V(at.x, hook.y, at.z), at + Vector3.up * 0.04f, 0f, 0.004f, Linen);
                    Bird(c, at, 0.11f, k % 3 == 0 ? Bone : Fresh, 40f * k, true, true);
                }
                break;
            default:
                for (int k = 0; k < 5; k++)
                {
                    var at = hook + V(-0.24f + 0.12f * k, 0f, 0f);
                    Herb(c, at, k);
                }
                break;
        }
    }

    static void Herb(HulkCraft c, Vector3 at, int k)
    {
        string leaf = k % 2 == 0 ? CityLooks.Herb : k % 3 == 0 ? CityLooks.Russet : CityLooks.HomeStraw;
        for (int i = 0; i < 9; i++)
        {
            float a = Round * i / 9f, o = 0.02f + 0.045f * c.U(k * 9 + i, 9701), l = 0.26f + 0.12f * c.U(k * 9 + i, 9702);
            var end = at + V(Mathf.Cos(a) * o, -l, Mathf.Sin(a) * o);
            c.g.Tube(new[] { at + V(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.008f, at - Vector3.up * 0.07f + V(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.007f, Vector3.Lerp(at - Vector3.up * 0.07f, end, 0.6f) }, _ => 0.0035f, 3, (_, _) => CityLooks.HomeStraw);
            c.g.Tube(new[] { Vector3.Lerp(at - Vector3.up * 0.07f, end, 0.4f), Vector3.Lerp(at - Vector3.up * 0.07f, end, 0.7f), end }, t => 0.006f + 0.016f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.15f + t * 0.8f)), 5, (_, _) => i % 3 == 0 ? CityLooks.HomeStraw : leaf);
        }
        c.Rope(at, at + Vector3.up * 0.05f, 0f, 0.012f);
        c.FjordDisc(at - Vector3.up * 0.06f, Vector3.up, 0.016f, 0.03f, Rope, 6);
    }

    public static void Rug(HulkCraft c, FjordHousehold who, float wide, float deep)
    {
        if (who.living is FjordLiving.SheepFarmer or FjordLiving.Alone)
        {
            Hide(c, V(-0.14f * wide, 0.006f, 0f), Mathf.Min(1.7f, wide * 0.8f), Mathf.Min(1.2f, deep * 0.8f), who.living == FjordLiving.Alone ? CityLooks.Smoked : Wool);
            if (who.living == FjordLiving.SheepFarmer) Hide(c, V(0.32f * wide, 0.006f, 0.24f * deep), Mathf.Min(1.1f, wide * 0.5f), Mathf.Min(0.8f, deep * 0.55f), CityLooks.Smoked);
            return;
        }
        string[] looks = { who.cloth, Linen, who.cover, Wool, who.second, who.cloth, CityLooks.Russet };
        bool along = who.hand % 2 == 0;
        float full = along ? deep : wide, far = along ? wide : deep;
        if (who.living == FjordLiving.Smith) (full, far) = (full * 0.55f, far * 0.75f);
        int n = Mathf.RoundToInt(full / 0.13f);
        for (int k = 0; k < n; k++)
        {
            float at = -full * 0.5f + full * (k + 0.5f) / n;
            string look = who.living == FjordLiving.Smith ? k % 5 == 2 ? who.second : Wool : looks[(k * 3 + k / 4) % 7];
            c.FjordBoard(look, along ? V(0f, 0.007f, at) : V(at, 0.007f, 0f), along ? V(far, 0.012f, full / n) : V(full / n, 0.012f, far));
        }
        foreach (float s in new[] { -1f, 1f }) c.FjordBoard(who.second, along ? V(s * (far * 0.5f + 0.015f), 0.004f, 0f) : V(0f, 0.004f, s * (far * 0.5f + 0.015f)), along ? V(0.03f, 0.006f, full) : V(full, 0.006f, 0.03f));
    }

    public static void SillLamp(KitRecipe r, Grown g, Vector3 at)
    {
        g.Tube(new[] { at, at + Vector3.up * 0.02f, at + Vector3.up * 0.03f, at + Vector3.up * 0.08f, at + Vector3.up * 0.1f }, t => t < 0.3f ? 0.065f : t < 0.6f ? 0.02f : 0.055f, 9, (_, _) => CityLooks.Gilding);
        g.Tube(new[] { at + Vector3.up * 0.1f, at + Vector3.up * 0.14f, at + Vector3.up * 0.2f, at + Vector3.up * 0.3f }, t => t < 0.5f ? 0.05f : 0.035f, 9, (_, _) => CityLooks.OiledLamp);
    }
}
