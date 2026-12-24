using System;
using System.Collections.Generic;
using UnityEngine;

// The small things of the ship made as a home (ShipMade): letters cut as strokes for her name, the sand glass, bells, charts, stools, mugs, chests, crates, sacks, baskets, hammocks slung with a sleeper or rolled, pots; the keepsake each great city gives her, hung at its place in ShipMade.Keepsakes; what stands on her open decks as she is lived in; and what 24 people bring aboard for the last voyage: bundles, hens in their coop, seedlings in trays and tubs, a cradle, a loom, the village's bell, their cups on one beam, and the home fire's coals in a pot on sand.
public static class ShipMadeThings
{
    const string Board = CityLooks.ShipBoard, Trodden = CityLooks.ShipTrodden, Tar = CityLooks.ShipTar, Oak = CityLooks.ShipOak, Dark = CityLooks.ShipOakDark, Pale = CityLooks.ShipOakPale, Beam = CityLooks.ShipBeam, Cream = CityLooks.ShipCream, Orange = CityLooks.BillOrange, Iron = CityLooks.Soot, Copper = CityLooks.Copper, Rope = CityLooks.Rope;
    const float Main = ShipPlan.MainDeck, Low = ShipPlan.LowerDeck;

    static readonly Dictionary<char, string> strokes = new()
    {
        ['A'] = "0014 1412 1210", ['B'] = "", ['C'] = "2010 1004 0424", ['D'] = "0004 0414 1422 2210 1000", ['E'] = "2000 0004 0424 0212", ['F'] = "0004 0424 0212", ['G'] = "2404 0400 0020 2022 2212", ['H'] = "0004 2024 0222", ['I'] = "1014", ['J'] = "2420 2010 1001", ['K'] = "0004 0224 0220", ['L'] = "0400 0020", ['M'] = "0004 0412 1224 2420", ['N'] = "0004 0420 2024", ['O'] = "0004 0424 2420 2000", ['P'] = "0004 0424 2422 2202", ['Q'] = "0004 0424 2420 2000 1120", ['R'] = "0004 0424 2422 2202 1220", ['S'] = "0020 2022 2202 0204 0424", ['T'] = "0424 1014", ['U'] = "0400 0020 2024", ['V'] = "0410 1024", ['W'] = "0400 0012 1220 2024", ['X'] = "0024 0420", ['Y'] = "0412 2412 1210", ['Z'] = "0424 2400 0020",
    };

    public static void Letters(ShipWright w, string text, Vector3 middle, Vector3 right, Vector3 up, float high, float thick, string look)
    {
        strokes['A'] = "0004 0424 2420 0222";
        strokes['B'] = "0004 0424 2420 2000 0222";
        float step = high * 0.82f, at = -(text.Length - 1) * step * 0.5f;
        var toward = Vector3.Cross(right, up);
        foreach (char c in text.ToUpperInvariant())
        {
            if (strokes.TryGetValue(c, out string s))
                foreach (string line in s.Split(' '))
                {
                    if (line.Length < 4) continue;
                    Vector3 P(char x, char y) => middle + right * (at + ((x - '0') * 0.5f - 0.5f) * high * 0.52f) + up * ((y - '0') / 4f - 0.5f) * high;
                    Vector3 a = P(line[0], line[1]), b = P(line[2], line[3]), way = (b - a).normalized;
                    w.Timber(look, a - way * thick * 0.5f, b + way * thick * 0.5f, thick * 0.6f, thick, Vector3.Cross(toward, way));
                }
            at += step;
        }
    }

    public static void Glass(ShipWright w, Vector3 foot)
    {
        foreach (float y in new[] { 0.015f, 0.29f }) w.Spar(Beam, foot + Vector3.up * y, foot + Vector3.up * (y + 0.025f), 0.17f, 0.17f, 8);
        for (int k = 0; k < 3; k++)
        {
            var off = Quaternion.Euler(0f, 120f * k, 0f) * Vector3.forward * 0.07f;
            w.Spar(Copper, foot + off + Vector3.up * 0.03f, foot + off + Vector3.up * 0.3f, 0.014f, 0.014f, 4, false);
        }
        w.g.Tube(new[] { foot + Vector3.up * 0.04f, foot + Vector3.up * 0.1f, foot + Vector3.up * 0.165f, foot + Vector3.up * 0.23f, foot + Vector3.up * 0.29f }, t => Mathf.Abs(t - 0.5f) < 0.05f ? 0.008f : 0.05f * Mathf.Sin(Mathf.PI * (0.25f + 1.6f * Mathf.Abs(t - 0.5f))) + 0.005f, 8, (_, j) => j < 3 ? CityLooks.OchreBoard : CityLooks.Linen);
    }

    public static void Bell(ShipWright w, Vector3 top, float size, string look, int sides = 12)
    {
        w.g.Tube(new[] { top, top - Vector3.up * size * 0.25f, top - Vector3.up * size * 0.9f, top - Vector3.up * size * 1.7f, top - Vector3.up * size * 2f }, t => size * (t < 0.1f ? 0.25f : t < 0.4f ? 0.55f : t < 0.8f ? 0.72f : 1.02f), sides, (_, _) => look, null, false);
        if (sides < 8) return;
        w.g.Tube(new[] { top - Vector3.up * size * 0.25f, top - Vector3.up * size * 0.3f }, _ => size * 0.5f, 10, (_, _) => look);
        w.Rope(top - Vector3.up * size * 0.5f, top - Vector3.up * size * 2.5f, 0f, size * 0.12f, 1, Iron);
        w.g.Tube(new[] { top - Vector3.up * size * 2f, top - Vector3.up * size * 2.3f }, _ => size * 0.16f, 6, (_, _) => Iron);
    }

    public static void Chart(ShipWright w, Vector3 at, Quaternion turn, float wide, float deep)
    {
        Vector3 P(float x, float z, float up = 0f) => at + turn * new Vector3(x * wide * 0.5f, up, z * deep * 0.5f);
        w.Flat(CityLooks.Linen, P(-1, -1), P(1, -1), P(1, 1), P(-1, 1), Vector3.up);
        foreach (var (x, z, s, look) in new[] { (-0.55f, 0.3f, 0.2f, CityLooks.Moss), (0.1f, -0.35f, 0.26f, CityLooks.Herb), (0.6f, 0.45f, 0.17f, CityLooks.Moss), (0.7f, -0.55f, 0.1f, CityLooks.OldSail), (-0.3f, -0.65f, 0.12f, CityLooks.Herb) })
            for (int k = 0; k < 6; k++)
            {
                float a = k * Mathf.PI / 3f, b = (k + 1) * Mathf.PI / 3f, ra = s * (0.8f + 0.4f * ShipWright.U(k + (int)(x * 50f), 81)), rb = s * (0.8f + 0.4f * ShipWright.U((k + 1) % 6 + (int)(x * 50f), 81));
                w.Flat(look, P(x, z, 0.002f), P(x + Mathf.Cos(a) * ra, z + Mathf.Sin(a) * ra * 1.4f, 0.002f), P(x + Mathf.Cos(b) * rb, z + Mathf.Sin(b) * rb * 1.4f, 0.002f), P(x, z, 0.002f), Vector3.up);
            }
        var way = new[] { (-0.55f, 0.1f), (-0.3f, -0.35f), (0f, -0.05f), (0.35f, 0.15f), (0.6f, 0.2f) };
        for (int i = 1; i < way.Length; i++) w.Rope(P(way[i - 1].Item1, way[i - 1].Item2, 0.004f), P(way[i].Item1, way[i].Item2, 0.004f), 0f, 0.008f, 1, Orange, 3);
    }

    public static void Stool(ShipWright w, Vector3 foot, float high = 0.45f)
    {
        w.Spar(Trodden, foot + Vector3.up * (high - 0.04f), foot + Vector3.up * high, 0.34f, 0.36f, 10);
        for (int k = 0; k < 3; k++)
        {
            var off = Quaternion.Euler(0f, 120f * k + 20f, 0f) * Vector3.forward;
            w.Spar(Beam, foot + off * 0.17f, foot + off * 0.1f + Vector3.up * (high - 0.03f), 0.04f, 0.045f, 5, false);
        }
    }

    public static void Mug(ShipWright w, Vector3 foot, string look)
    {
        w.g.Tube(new[] { foot, foot + Vector3.up * 0.092f }, _ => 0.04f, 7, (_, j) => j == 2 ? Iron : look);
        w.g.Tube(new[] { foot + new Vector3(0.036f, 0.078f, 0f), foot + new Vector3(0.068f, 0.05f, 0f), foot + new Vector3(0.036f, 0.02f, 0f) }, _ => 0.008f, 3, (_, _) => look, null, false);
    }

    public static void Jar(ShipWright w, Vector3 foot, float high, float round, string look, string filled = null)
    {
        w.g.Tube(new[] { foot, foot + Vector3.up * high * 0.25f, foot + Vector3.up * high * 0.55f, foot + Vector3.up * high * 0.82f, foot + Vector3.up * high }, t => round * (t < 0.1f ? 0.62f : t < 0.4f ? 0.95f : t < 0.7f ? 1f : t < 0.9f ? 0.62f : 0.7f), 8, (_, j) => filled == null && j == 5 ? Iron : look);
        if (filled != null) w.g.Tube(new[] { foot + Vector3.up * high, foot + Vector3.up * (high + 0.01f) }, _ => round * 0.6f, 8, (_, _) => filled);
    }

    public static void Chest(ShipWright w, Vector3 foot, float turn, string look = null, float wide = 0.85f, float deep = 0.46f, float high = 0.44f)
    {
        look ??= Oak;
        var q = Quaternion.Euler(0f, turn, 0f);
        Vector3 P(float x, float y, float z) => foot + q * new Vector3(x, y, z);
        w.Box(look, P(0f, high * 0.42f, 0f), new Vector3(wide, high * 0.84f, deep), q);
        w.Box(Trodden, P(0f, high * 0.92f, 0f), new Vector3(wide + 0.04f, high * 0.16f, deep + 0.04f), q);
        foreach (float x in new[] { -0.32f, 0.32f }) w.Box(Iron, P(x * wide, high * 0.51f, 0f), new Vector3(0.04f, high * 1.03f, deep + 0.055f), q);
        foreach (float x in new[] { -1f, 1f }) w.g.Tube(new[] { P(x * wide * 0.5f, high * 0.62f, -0.08f), P(x * (wide * 0.5f + 0.04f), high * 0.5f, 0f), P(x * wide * 0.5f, high * 0.62f, 0.08f) }, _ => 0.014f, 4, (_, _) => Rope, null, false);
    }

    public static void Crate(ShipWright w, Vector3 foot, Vector3 size, float turn)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        for (int k = 0; k < 3; k++) w.Box(k == 1 ? Pale : Board, foot + Vector3.up * size.y * (k + 0.5f) / 3f, new Vector3(size.x, size.y / 3f - 0.012f, size.z), q);
        foreach (float x in new[] { -1f, 1f }) foreach (float z in new[] { -1f, 1f }) w.Box(Beam, foot + q * new Vector3(x * size.x * 0.49f, size.y * 0.5f, z * size.z * 0.49f), new Vector3(0.05f, size.y + 0.01f, 0.05f), q);
    }

    static string Cloth(string look) => look switch
    {
        CityLooks.Mat or CityLooks.OldSail or CityLooks.TanSail or CityLooks.Linen => CityLooks.SackCloth,
        CityLooks.Russet or CityLooks.Herb => CityLooks.WrapRed,
        CityLooks.Woad => CityLooks.WrapBlue,
        _ => look,
    };

    static void Soft(ShipWright w, Vector3 foot, float high, float round, Vector2 lean, string look, int key)
    {
        const int pleats = 4, sides = 2 * pleats;
        w.g.painted = (i, j) => new Vector2(i / (float)sides, 1f - j / (float)SoftShapes.SackRows);
        w.g.Sheet(sides, SoftShapes.SackRows, (i, j) => foot + SoftShapes.Sack(2f * Mathf.PI * (i % sides) / sides, SoftShapes.SackRows - j, high, round, lean, key, pleats), (_, _) => Cloth(look), true);
        w.g.painted = null;
        w.Band(foot + SoftShapes.SackNeck(high, lean), Vector3.up, round * 0.2f, 0.014f, 1);
    }

    public static void Sack(ShipWright w, Vector3 foot, float high, float round, string look, float lean = 0f) => Soft(w, foot, high, round, new Vector2(lean, 0.4f * lean), look, Mathf.RoundToInt(foot.x * 53f + foot.z * 17f));

    public static void Basket(ShipWright w, Vector3 foot, float high, float round, string filled)
    {
        w.g.Tube(new[] { foot, foot + Vector3.up * high * 0.5f, foot + Vector3.up * high }, t => round * (0.78f + 0.24f * t), 11, (i, j) => (i + j) % 2 == 0 ? CityLooks.Mat : CityLooks.OldRope);
        w.Band(foot + Vector3.up * high, Vector3.up, round, 0.022f, 1);
        if (filled == null) return;
        for (int k = 0; k < 7; k++)
        {
            float a = k * 2.4f, q = round * 0.6f * Mathf.Sqrt(k / 7f);
            Lump(w, foot + new Vector3(Mathf.Cos(a) * q, high + 0.01f, Mathf.Sin(a) * q), round * 0.34f, filled);
        }
    }

    public static void Lump(ShipWright w, Vector3 at, float round, string look, int sides = 7) => w.g.Tube(new[] { at - Vector3.up * round * 0.92f, at - Vector3.up * round * 0.42f, at + Vector3.up * round * 0.42f, at + Vector3.up * round * 0.92f }, t => round * (t is > 0.2f and < 0.8f ? 0.95f : 0.28f), sides, (_, _) => look, null, false);

    public static void Slung(ShipWright w, Vector3 a, Vector3 b, float sag, string cloth, string blanket, bool asleep, int number)
    {
        const int along = 10, across = 6;
        Vector3 inA = Vector3.Lerp(a, b, 0.13f) - Vector3.up * sag * 0.45f, inB = Vector3.Lerp(a, b, 0.87f) - Vector3.up * sag * 0.45f;
        var side = Vector3.Cross(Vector3.up, (b - a).normalized);
        Vector3 P(int i, int j, float lift)
        {
            float t = i / (float)along, s = 2f * j / across - 1f, open = 0.06f + 0.3f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * t)), 0.6f);
            return Vector3.Lerp(inA, inB, t) - Vector3.up * (sag * 0.75f * Mathf.Sin(Mathf.PI * t) - 0.34f * open * s * s * 1.9f - lift * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 1.1f)) * (1f - s * s)) + side * s * open;
        }
        w.g.Leaf(along, across, (i, j) => P(i, j, 0f), cloth);
        foreach (var (from, to) in new[] { (a, inA), (b, inB) })
            for (int k = -1; k <= 1; k++) w.Rope(from, to + side * 0.05f * k, 0f, 0.014f, 1, null, 3);
        if (!asleep) return;
        w.g.Sheet(along, across, (i, j) => P(i, j, 0.27f + 0.04f * Mathf.Sin(3f * i + number)) + Vector3.up * 0.02f, (i, _) => i >= along - 2 ? null : blanket, false, Vector3.Dot(Vector3.Cross(P(5, 6, 0f) - P(5, 0, 0f), P(8, 3, 0f) - P(3, 3, 0f)), Vector3.up) > 0f);
        Lump(w, P(9, 3, 0.16f), 0.115f, number % 3 == 0 ? CityLooks.OldRope : number % 3 == 1 ? CityLooks.Soot : CityLooks.ShipBeam, 8);
    }

    public static void Rolled(ShipWright w, Vector3 a, Vector3 b, string cloth)
    {
        w.g.Tube(new[] { a, Vector3.Lerp(a, b, 0.15f), Vector3.Lerp(a, b, 0.5f) - Vector3.up * 0.03f, Vector3.Lerp(a, b, 0.85f), b }, t => t is < 0.08f or > 0.92f ? 0.03f : 0.115f, 7, (_, _) => cloth);
        for (int k = 1; k < 5; k++) w.Band(Vector3.Lerp(a, b, k / 5f), (b - a).normalized, 0.112f, 0.014f, k);
    }

    public static void Lamp(ShipWright w, Vector3 hook, float drop, float size) => w.Lantern(hook, drop, size, Copper);

    public static void Kettle(ShipWright w, Vector3 foot, float size, string filled = null)
    {
        w.g.Tube(new[] { foot, foot + Vector3.up * size * 0.3f, foot + Vector3.up * size * 0.9f, foot + Vector3.up * size * 1.25f, foot + Vector3.up * size * 1.3f }, t => size * (t < 0.1f ? 0.55f : t < 0.4f ? 0.92f : t < 0.7f ? 1f : 0.88f), 12, (_, _) => Iron);
        if (filled != null) w.g.Tube(new[] { foot + Vector3.up * size * 1.27f, foot + Vector3.up * size * 1.31f }, _ => size * 0.8f, 10, (_, _) => filled);
        w.g.Tube(new[] { foot + new Vector3(-size * 0.88f, size * 1.25f, 0f), foot + new Vector3(-size * 0.5f, size * 1.95f, 0f), foot + new Vector3(size * 0.5f, size * 1.95f, 0f), foot + new Vector3(size * 0.88f, size * 1.25f, 0f) }, _ => 0.012f, 4, (_, _) => Iron, null, false);
    }

    public static void Bundle(ShipWright w, Vector3 foot, float size, string look, float turn)
    {
        Soft(w, foot, size * 1.06f, size * 0.66f, Vector2.zero, look, Mathf.RoundToInt(turn));
    }

    public static void BedRoll(ShipWright w, Vector3 a, Vector3 b, float round, string look)
    {
        w.g.Tube(new[] { a, b }, _ => round, 9, (i, _) => i % 9 == 0 ? CityLooks.OldSail : look);
        foreach (float t in new[] { 0.2f, 0.8f }) w.Band(Vector3.Lerp(a, b, t), (b - a).normalized, round, 0.016f, 1);
    }

    public static void Hen(ShipWright w, Vector3 foot, float turn, string look)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        Vector3 P(float z, float y, float x = 0f) => foot + q * new Vector3(x, y, z);
        w.g.Tube(new[] { P(-0.2f, 0.3f), P(-0.12f, 0.23f), P(0f, 0.18f), P(0.1f, 0.22f), P(0.14f, 0.31f), P(0.155f, 0.37f), P(0.185f, 0.4f) }, t => t < 0.1f ? 0.03f : t < 0.25f ? 0.07f : t < 0.45f ? 0.1f : t < 0.6f ? 0.085f : t < 0.8f ? 0.045f : 0.033f, 6, (_, _) => look);
        w.Rope(P(0.205f, 0.4f), P(0.245f, 0.385f), 0f, 0.022f, 1, Orange, 4);
        w.g.Tube(new[] { P(0.15f, 0.42f), P(0.175f, 0.455f), P(0.2f, 0.43f) }, _ => 0.012f, 4, (_, _) => CityLooks.OldRed);
        foreach (float x in new[] { -0.035f, 0.035f }) w.Rope(P(0.01f, 0.12f, x), P(0.015f, 0f, x), 0f, 0.014f, 1, Orange, 3);
    }

    public static void Coop(ShipWright w, Vector3 foot, float turn)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        Vector3 P(float x, float y, float z) => foot + q * new Vector3(x, y, z);
        w.Box(Board, P(0f, 0.04f, 0f), new Vector3(1.7f, 0.06f, 0.6f), q);
        w.Box(Dark, P(0f, 0.34f, -0.29f), new Vector3(1.7f, 0.6f, 0.03f), q);
        w.Flat(CityLooks.OldThatch, P(-0.92f, 0.62f, 0.42f), P(0.92f, 0.62f, 0.42f), P(0.92f, 0.86f, -0.36f), P(-0.92f, 0.86f, -0.36f), Vector3.up);
        w.Flat(Dark, P(-0.92f, 0.6f, 0.42f), P(0.92f, 0.6f, 0.42f), P(0.92f, 0.84f, -0.36f), P(-0.92f, 0.84f, -0.36f), Vector3.down);
        for (int k = 0; k <= 12; k++) w.Spar(Beam, P(-0.84f + 0.14f * k, 0.05f, 0.29f), P(-0.84f + 0.14f * k, 0.65f, 0.29f), k % 6 == 0 ? 0.05f : 0.022f, k % 6 == 0 ? 0.05f : 0.022f, 4, false);
        foreach (float x in new[] { -0.84f, 0.84f }) for (int k = 0; k < 4; k++) w.Spar(Beam, P(x, 0.05f, 0.29f - 0.17f * k), P(x, 0.68f + 0.05f * k, 0.29f - 0.17f * k), 0.022f, 0.022f, 4, false);
        w.Box(Trodden, P(0f, 0.2f, 0.33f), new Vector3(1.72f, 0.07f, 0.03f), q);
        string[] looks = { CityLooks.Linen, CityLooks.OldRope, CityLooks.HullBrown, CityLooks.Soot, CityLooks.Linen };
        for (int k = 0; k < 5; k++) Hen(w, P(-0.62f + 0.31f * k, 0.07f, 0.02f - 0.1f * (k % 2)), turn + (k % 2 == 0 ? 15f : 140f) + 13f * k, looks[k]);
    }

    public static void Seedlings(ShipWright w, Vector3 foot, float wide, float deep, float turn, float tall, int number)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        w.Box(Board, foot + Vector3.up * 0.07f, new Vector3(wide, 0.14f, deep), q);
        w.Flat(CityLooks.HullBrown, foot + q * new Vector3(-wide * 0.46f, 0.145f, -deep * 0.44f), foot + q * new Vector3(wide * 0.46f, 0.145f, -deep * 0.44f), foot + q * new Vector3(wide * 0.46f, 0.145f, deep * 0.44f), foot + q * new Vector3(-wide * 0.46f, 0.145f, deep * 0.44f), Vector3.up);
        int across = Mathf.Max(2, Mathf.RoundToInt(wide / 0.13f)), rows = Mathf.Max(1, Mathf.RoundToInt(deep / 0.16f));
        for (int i = 0; i < across; i++)
            for (int j = 0; j < rows; j++)
            {
                float u = ShipWright.U(number * 31 + i * 7 + j, 91);
                var at = foot + q * new Vector3(wide * ((i + 0.5f) / across - 0.5f) * 0.9f, 0.14f, deep * ((j + 0.5f) / rows - 0.5f) * 0.85f);
                Sprig(w, at, tall * (0.7f + 0.6f * u), number + i, u < 0.4f ? CityLooks.Moss : CityLooks.Herb, 3);
            }
    }

    public static void Sprig(ShipWright w, Vector3 foot, float high, int number, string look, int leaves)
    {
        w.Rope(foot, foot + Vector3.up * high * 0.8f, 0f, 0.008f, 1, look, 3);
        for (int k = 0; k < leaves; k++)
        {
            float a = k * 2.4f + number, y = high * (0.35f + 0.6f * k / Mathf.Max(1, leaves - 1));
            Vector3 way = new Vector3(Mathf.Cos(a), 0.55f, Mathf.Sin(a)).normalized * high * 0.42f, side = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a)) * high * 0.13f, p = foot + Vector3.up * y;
            w.Flat(look, p, p + way * 0.5f + side, p + way, p + way * 0.5f - side, Vector3.up);
            w.Flat(look, p, p + way * 0.5f + side, p + way, p + way * 0.5f - side, Vector3.down);
        }
    }

    public static void Tub(ShipWright w, Vector3 foot, float round, float tree, int number)
    {
        w.Cask(foot, round * 1.25f, round, false, 0f, Oak, CityLooks.HullBrown);
        var top = foot + Vector3.up * round * 1.25f;
        if (tree < 0.6f)
        {
            for (int k = 0; k < 7; k++) Sprig(w, top + new Vector3(Mathf.Cos(k * 2.4f), 0f, Mathf.Sin(k * 2.4f)) * round * 0.5f * Mathf.Sqrt(k / 7f), tree * (0.8f + 0.4f * ShipWright.U(number + k, 92)), k + number, k % 3 == 0 ? CityLooks.Moss : CityLooks.Herb, 6);
            return;
        }
        w.g.Tube(new[] { top - Vector3.up * 0.05f, top + new Vector3(0.03f, tree * 0.4f, 0.02f), top + new Vector3(-0.02f, tree * 0.7f, 0f) }, t => 0.035f * (1f - 0.5f * t), 6, (_, _) => CityLooks.OldLog);
        for (int k = 0; k < 19; k++)
        {
            float a = k * 2.4f, y = 1f - 2f * (k + 0.5f) / 19f, q = Mathf.Sqrt(1f - y * y);
            var at = top + Vector3.up * tree * 0.78f + new Vector3(Mathf.Cos(a) * q, y * 0.75f, Mathf.Sin(a) * q) * tree * 0.3f;
            Sprig(w, at, tree * 0.28f, k + number, k % 3 == 0 ? CityLooks.Moss : CityLooks.Herb, 2);
        }
    }

    public static void Coals(ShipWright w, Vector3 foot)
    {
        w.Box(Oak, foot + Vector3.up * 0.09f, new Vector3(0.95f, 0.18f, 0.95f));
        w.Flat(CityLooks.OchreBoard, foot + new Vector3(-0.44f, 0.185f, -0.44f), foot + new Vector3(0.44f, 0.185f, -0.44f), foot + new Vector3(0.44f, 0.185f, 0.44f), foot + new Vector3(-0.44f, 0.185f, 0.44f), Vector3.up);
        for (int k = 0; k < 3; k++)
        {
            var off = Quaternion.Euler(0f, 120f * k, 0f) * Vector3.forward;
            w.Spar(Iron, foot + off * 0.26f + Vector3.up * 0.18f, foot + off * 0.17f + Vector3.up * 0.36f, 0.035f, 0.035f, 4, false);
        }
        var pot = foot + Vector3.up * 0.34f;
        w.g.Tube(new[] { pot, pot + Vector3.up * 0.09f, pot + Vector3.up * 0.25f, pot + Vector3.up * 0.34f }, t => 0.27f * (t < 0.1f ? 0.55f : t < 0.5f ? 0.92f : t < 0.9f ? 1f : 0.9f), 12, (_, _) => CityLooks.HullBrown);
        for (int k = 0; k < 14; k++)
        {
            float a = k * 2.4f, q = 0.2f * Mathf.Sqrt(k / 14f);
            var coal = pot + new Vector3(Mathf.Cos(a) * q, 0.34f + 0.03f * (k % 3), Mathf.Sin(a) * q);
            w.g.Tube(new[] { coal - Vector3.up * 0.02f, coal + Vector3.up * 0.021f, coal + Vector3.up * 0.046f }, t => t < 0.9f ? 0.047f : 0.014f, 5, (_, _) => k % 4 == 1 ? CityLooks.Soot : CityLooks.Ember, null, false);
        }
        w.r.Glow(SolidShape.Dome, CityLooks.FireLight, pot + Vector3.up * 0.62f, Vector3.one * 0.4f, Quaternion.identity);
    }

    public static void Loom(ShipWright w, Vector3 foot, float turn)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        Vector3 P(float x, float y, float z) => foot + q * new Vector3(x, y, z);
        foreach (float x in new[] { -0.5f, 0.5f }) w.Timber(Beam, P(x, 0f, 0.15f), P(x, 1.5f, -0.08f), 0.08f, 0.07f, q * Vector3.right);
        foreach (float y in new[] { 0.35f, 1.42f }) w.Spar(Beam, P(-0.58f, y, 0.1f - 0.11f * y), P(0.58f, y, 0.1f - 0.11f * y), 0.07f, 0.07f, 6);
        w.Flat(CityLooks.Russet, P(-0.4f, 1.38f, -0.02f), P(0.4f, 1.38f, -0.02f), P(0.4f, 0.85f, 0.04f), P(-0.4f, 0.85f, 0.04f), q * Vector3.forward);
        w.Flat(CityLooks.Russet, P(-0.4f, 1.38f, -0.03f), P(0.4f, 1.38f, -0.03f), P(0.4f, 0.85f, 0.03f), P(-0.4f, 0.85f, 0.03f), q * Vector3.back);
        for (int k = 0; k < 14; k++) w.Rope(P(-0.39f + 0.06f * k, 0.86f, 0.035f), P(-0.39f + 0.06f * k, 0.37f, 0.08f), 0f, 0.006f, 1, CityLooks.Linen, 3);
    }

    public static void Cradle(ShipWright w, Vector3 foot, float turn)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        Vector3 P(float x, float y, float z) => foot + q * new Vector3(x, y, z);
        foreach (float z in new[] { -0.32f, 0.32f }) w.Bent(Beam, new[] { P(-0.3f, 0.09f, z), P(-0.15f, 0.025f, z), P(0f, 0f, z), P(0.15f, 0.025f, z), P(0.3f, 0.09f, z) }, _ => 0.04f, _ => 0.05f, Vector3.up);
        w.Box(Board, P(0f, 0.09f, 0f), new Vector3(0.4f, 0.04f, 0.8f), q);
        foreach (float x in new[] { -1f, 1f }) w.Box(Orange, P(x * 0.23f, 0.22f, 0f), new Vector3(0.03f, 0.26f, 0.84f), q * Quaternion.Euler(0f, 0f, -12f * x));
        foreach (float z in new[] { -0.41f, 0.41f }) w.Box(Board, P(0f, z < 0f ? 0.3f : 0.22f, z), new Vector3(0.46f, z < 0f ? 0.42f : 0.26f, 0.03f), q);
        w.Box(CityLooks.Linen, P(0f, 0.24f, 0.08f), new Vector3(0.36f, 0.12f, 0.6f), q);
        Lump(w, P(0f, 0.3f, -0.26f), 0.075f, CityLooks.ShipBeam);
    }

    public static void Keepsake(ShipWright w, string gift)
    {
        ShipKeepsake k = default;
        foreach (var o in ShipMade.Keepsakes) if (o.gift == gift) k = o;
        var at = k.at;
        switch (gift)
        {
            case "bells":
                w.Rope(at + Vector3.left * 0.62f, at + Vector3.right * 0.62f, 0.13f, 0.03f, 6, CityLooks.Russet);
                for (int i = 0; i < 5; i++)
                {
                    float t = (i + 0.5f) / 5f;
                    Bell(w, at + new Vector3(-0.62f + 1.24f * t, -0.52f * t * (1f - t) - 0.01f, 0f), 0.045f + 0.012f * (i % 2), Copper, 7);
                }
                break;
            case "fireglass":
                w.Rope(new Vector3(at.x, ShipPlan.LowerDeckRoom.ceiling, at.z), at + Vector3.up * 0.14f, 0f, 0.016f, 1, Iron);
                w.g.Tube(new[] { at - Vector3.up * 0.12f, at - Vector3.up * 0.06f, at + Vector3.up * 0.05f, at + Vector3.up * 0.13f }, t => 0.115f * (t < 0.1f ? 0.4f : t < 0.8f ? 1f : 0.45f), 9, (_, _) => CityLooks.FireGlass);
                w.Net(at + new Vector3(-0.1f, 0.12f, -0.08f), at + new Vector3(0.1f, 0.12f, -0.08f), at + new Vector3(0.1f, -0.1f, -0.11f), at + new Vector3(-0.1f, -0.1f, -0.11f), 0f, 0.07f, Iron);
                w.r.Glow(SolidShape.Dome, CityLooks.FireGlass, at, Vector3.one * 0.45f, Quaternion.identity);
                break;
            case "saltlamp":
                w.Box(Beam, at + Vector3.up * 0.02f, new Vector3(0.3f, 0.04f, 0.24f));
                w.g.Tube(new[] { at + Vector3.up * 0.04f, at + Vector3.up * 0.13f, at + new Vector3(0.02f, 0.26f, 0f), at + new Vector3(0.03f, 0.35f, 0.01f) }, t => 0.12f * (1f - 0.55f * t * t), 6, (_, _) => CityLooks.SaltLamp);
                w.r.Glow(SolidShape.Dome, CityLooks.SaltLamp, at + Vector3.up * 0.25f, Vector3.one * 0.5f, Quaternion.identity);
                break;
            case "ribs":
                foreach (float s in new[] { -1f, 1f })
                {
                    var path = new[] { at + new Vector3(s * 0.72f, 0f, 0.1f), at + new Vector3(s * 0.85f, 0.75f, 0.12f), at + new Vector3(s * 0.77f, 1.6f, 0.1f), at + new Vector3(s * 0.42f, 2.25f, 0.08f), at + new Vector3(s * -0.03f, 2.5f, 0.08f + 0.05f * s) };
                    w.g.Tube(ShipMadeHull.Smooth(path, 12), t => 0.085f * (1f - 0.55f * t), 8, (_, _) => CityLooks.OldBone, (a, t) => 1f + 0.25f * Mathf.Cos(2f * a));
                }
                w.Band(at + new Vector3(0f, 2.48f, 0.08f), Vector3.right, 0.07f, 0.03f, 2);
                break;
            case "scale":
                for (int i = 0; i < 3; i++)
                {
                    float r = 0.62f - 0.17f * i;
                    int band = i;
                    w.g.Tube(new[] { at + Vector3.forward * (0.03f + 0.035f * i), at + Vector3.forward * (0.06f + 0.035f * i) }, _ => r, 18, (_, _) => band == 1 ? CityLooks.ScalePearl : CityLooks.ScaleGrey, (a, _) => (1f + 0.05f * Mathf.Cos(5f * a)) * (Mathf.Sin(a) < 0f ? 1f : 0.93f));
                }
                break;
            case "floats":
                float z0 = at.z - 1.6f, z1 = at.z + 1.6f;
                Vector3 On(float z, float up) => new(ShipParts.Half(z) - 0.2f, ShipParts.SideTop(z) + up, z);
                w.Net(On(z0, 0.5f), On(z1, 0.5f), On(z1, -0.3f), On(z0, -0.3f), 0.18f, 0.25f, CityLooks.BarkCord);
                for (int i = 0; i < 9; i++) Lump(w, On(Mathf.Lerp(z0, z1, i / 8f), 0.44f - 0.6f * (i / 8f) * (1f - i / 8f) * (i % 2 == 0 ? 1f : 1.6f)) + Vector3.left * 0.05f, 0.08f + 0.025f * (i % 3), i % 3 == 0 ? CityLooks.HoneyWax : i % 3 == 1 ? CityLooks.BarkCord : CityLooks.Mat);
                break;
            case "grownlamp":
                foreach (var hook in new[] { new Vector3(at.x, ShipPlan.LowerDeckRoom.ceiling, at.z), new Vector3(-0.42f, ShipPlan.Cabin.ceiling, 11.45f) })
                {
                    var pot = hook - Vector3.up * 0.22f;
                    w.Rope(hook, pot + Vector3.up * 0.2f, 0f, 0.014f);
                    w.g.Tube(new[] { pot - Vector3.up * 0.09f, pot, pot + Vector3.up * 0.04f }, t => 0.06f + 0.06f * t, 8, (_, _) => CityLooks.HullBrown);
                    foreach (var (off, s) in new[] { (Vector3.zero, 0.115f), (new Vector3(0.09f, -0.03f, 0.03f), 0.065f), (new Vector3(-0.07f, -0.01f, 0.06f), 0.075f) })
                    {
                        var c = pot + off + Vector3.up * 0.13f;
                        w.Rope(pot + off * 0.5f, c, 0f, 0.03f, 1, CityLooks.Linen);
                        w.g.Tube(new[] { c - Vector3.up * 0.015f, c + Vector3.up * 0.02f, c + Vector3.up * s * 0.6f, c + Vector3.up * s * 0.85f }, t => s * (t < 0.5f ? 1f : t < 0.8f ? 0.7f : 0.15f), 9, (_, _) => CityLooks.GrownLamp);
                    }
                    w.r.Glow(SolidShape.Dome, CityLooks.GrownLamp, pot + Vector3.up * 0.1f, Vector3.one * 0.5f, Quaternion.identity);
                }
                break;
            case "bird":
                w.Timber(Beam, at + Vector3.forward * 0.1f, at + Vector3.back * 0.55f, 0.05f, 0.05f, Vector3.up);
                var bird = at + new Vector3(0f, -0.55f, -0.5f);
                w.Rope(at + Vector3.back * 0.5f, bird, 0f, 0.012f);
                w.g.Tube(new[] { bird + new Vector3(0f, 0f, -0.28f), bird + new Vector3(0f, 0f, -0.08f), bird + new Vector3(0f, 0.02f, 0.14f), bird + new Vector3(0f, 0.03f, 0.3f) }, t => t < 0.1f ? 0.02f : t < 0.5f ? 0.075f : t < 0.8f ? 0.055f : 0.01f, 7, (_, _) => CityLooks.EggShell);
                foreach (float s in new[] { -1f, 1f })
                    for (int i = 0; i < 4; i++)
                    {
                        Vector3 root = bird + new Vector3(s * 0.05f, 0.03f, 0.08f - 0.07f * i), tip = bird + new Vector3(s * (0.75f - 0.08f * i), 0.24f - 0.05f * i, -0.05f - 0.15f * i), side = Vector3.forward * 0.06f;
                        foreach (var up in new[] { Vector3.up, Vector3.down }) w.Flat(CityLooks.WhiteFeather, root - side, root + side, tip + side * 0.3f, tip - side * 0.3f, up);
                    }
                for (int i = 0; i < 4; i++) Lump(w, bird + new Vector3(0f, -0.18f - 0.14f * i, 0f), 0.05f, i % 2 == 0 ? CityLooks.EggShell : CityLooks.Woad, 6);
                break;
            case "knot":
                for (int strand = 0; strand < 2; strand++)
                {
                    float off = strand == 0 ? -0.028f : 0.028f;
                    var path = new Vector3[25];
                    for (int i = 0; i <= 24; i++)
                    {
                        float a = 2f * Mathf.PI * i / 24f;
                        path[i] = at + new Vector3(0.26f * Mathf.Sin(a) + off, 0.17f * Mathf.Sin(2f * a), -0.06f - 0.045f * Mathf.Cos(a) - Mathf.Abs(off));
                    }
                    w.g.Tube(path, _ => 0.042f, 5, (_, j) => j % 5 == 0 ? CityLooks.OldRope : Rope, null, false);
                }
                foreach (float y in new[] { -0.2f, 0.2f }) w.Band(new Vector3(0f, at.y + y, ShipPlan.MastForward), Vector3.up, ShipPlan.MainMast.diameter * 0.52f, 0.045f, 3);
                break;
        }
    }

    public static bool Indoors(string gift) => gift is "fireglass" or "saltlamp" or "grownlamp";

    public static void OnDeck(ShipWright w, ShipDress d)
    {
        foreach (var k in ShipMade.Keepsakes) if (d.Has(k.gift) && !Indoors(k.gift)) Keepsake(w, k.gift);
        foreach (float s in new[] { -1f, 1f })
        {
            w.Cask(new Vector3(s * 2.28f, Main, 7.98f), 0.86f, 0.29f, false, 0f, Oak, CityLooks.Woad);
            if (s > 0f || d.Worn) w.Cask(new Vector3(s * 0.98f, Main, 8.02f), 0.8f, 0.27f, false, 0f, Pale);
        }
        w.Box(Oak, new Vector3(0f, Main + 0.42f, 6.1f), new Vector3(1.15f, 0.05f, 0.24f));
        foreach (float x in new[] { -0.5f, 0.5f }) w.Box(Oak, new Vector3(x, Main + 0.2f, 6.1f), new Vector3(0.05f, 0.4f, 0.2f));
        for (int k = 0; k < 4; k++)
        {
            var foot = new Vector3(-0.42f + 0.28f * k, Main + 0.45f, 6.1f);
            w.g.Tube(new[] { foot, foot + Vector3.up * 0.2f }, t => 0.085f + 0.025f * t, 8, (_, _) => k % 2 == 0 ? Oak : Pale, null, false);
            w.g.Tube(new[] { foot + Vector3.up * 0.12f, foot + Vector3.up * 0.125f }, _ => 0.095f, 8, (_, _) => Orange);
        }
        w.Coil(new Vector3(-2.8f, Main, 5.95f), 0.28f, 4);
        w.Coil(new Vector3(2.78f, Main, 5.75f), 0.28f, 4);
        w.Coil(new Vector3(2.75f, Main, -0.6f), 0.33f, 3);
        Smoke(w);
        if (!d.Worn) return;
        for (int k = 0; k < 3; k++) Tub(w, new Vector3(-1.25f - 0.42f * k, ShipPlan.ForeDeck, 8.75f), 0.16f, 0.34f, k);
        RigShapes.Bunting(w.g, new Vector3(-3.1f, 1.7f, -5.6f), new Vector3(-0.35f, 3.4f, -5.25f), 0.25f, 4);
        Line(w, new Vector3(3.1f, 2.45f, 4.1f), new Vector3(0.35f, 2.65f, 6.5f), d.age == ShipAge.LastNight ? 7 : 5);
        w.Box(Board, new Vector3(-2.95f, Main + 0.42f, -2.9f), new Vector3(0.34f, 0.05f, 1.7f));
        foreach (float z in new[] { -3.6f, -2.2f }) w.Box(Oak, new Vector3(-2.95f, Main + 0.2f, z), new Vector3(0.3f, 0.4f, 0.06f));
        Basket(w, new Vector3(-2.95f, Main + 0.445f, -3.45f), 0.24f, 0.17f, CityLooks.OldRed);
        Mug(w, new Vector3(-2.9f, Main + 0.445f, -2.3f), Cream);
        w.NetHeap(new Vector3(2.55f, Main, -3.68f), 0.5f, 0.48f, 0.35f, CityLooks.Net);
        Bumper(w, new Vector3(-(ShipParts.Half(-6f) + 0.16f), -0.75f, -6f), new Vector3(-ShipParts.Half(-6f), 0.3f, -6f));
        Bumper(w, new Vector3(-(ShipParts.Half(6f) + 0.16f), -0.8f, 6f), new Vector3(-ShipParts.Half(6f), 0.3f, 6f));
        if (d.age == ShipAge.LastNight) LastNightOnDeck(w);
    }

    static void Bumper(ShipWright w, Vector3 at, Vector3 hung)
    {
        const int parts = 12;
        w.g.Sheet(parts, 5, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / parts, b = 2f * Mathf.PI * j / 5f, q = 0.3f + 0.1f * Mathf.Cos(b);
            return at + new Vector3(0.1f * Mathf.Sin(b), Mathf.Sin(a) * q, Mathf.Cos(a) * q);
        }, (i, _) => i % 2 == 0 ? Rope : CityLooks.OldRope, true);
        w.Rope(hung, at + Vector3.up * 0.3f, 0f, 0.05f);
    }

    static void Smoke(ShipWright w)
    {
        var foot = new Vector3(ShipMadeRooms.Galley.x - 0.05f, Main, ShipMadeRooms.Galley.z);
        w.Spar(Iron, new[] { foot, foot + Vector3.up * 2.2f, foot + Vector3.up * 3.95f }, _ => 0.12f, 9, false);
        w.g.Tube(new[] { foot + Vector3.up * 3.9f, foot + Vector3.up * 3.95f, foot + Vector3.up * 4.12f, foot + Vector3.up * 4.3f }, t => t < 0.2f ? 0.13f : t < 0.9f ? 0.2f - 0.02f * t : 0.02f, 9, (_, _) => Copper);
        w.Band(foot + Vector3.up * 0.05f, Vector3.up, 0.15f, 0.035f, 1);
    }

    static void Line(ShipWright w, Vector3 a, Vector3 b, int n)
    {
        w.Rope(a, b, 0.22f, 0.018f, 6);
        string[] looks = { CityLooks.Linen, CityLooks.Woad, CityLooks.Russet, CityLooks.OldSail, CityLooks.Herb, CityLooks.Linen, CityLooks.TanSail };
        for (int k = 0; k < n; k++)
        {
            float t0 = 0.08f + 0.88f * k / n, t1 = t0 + 0.62f / n;
            Vector3 P(float t) => Vector3.Lerp(a, b, t) - Vector3.up * (0.88f * t * (1f - t));
            RigShapes.Cloth(w.g, P(t0), P(t1), 0.4f + 0.3f * ShipWright.U(k, 95), k, looks[k % looks.Length]);
        }
    }

    static void LastNightOnDeck(ShipWright w)
    {
        Coop(w, new Vector3(-2.6f, Main, 0.95f), 90f);
        Coals(w, new Vector3(0f, Main, 2.15f));
        foreach (float s in new[] { -1f, 1f }) w.Timber(Oak, new Vector3(s * 0.95f, Main, 5.1f), new Vector3(s * 0.18f, Main + 2.5f, 5.1f), 0.12f, 0.12f, Vector3.forward);
        w.Timber(Oak, new Vector3(0f, Main + 2.42f, 4.85f), new Vector3(0f, Main + 2.42f, 5.35f), 0.12f, 0.12f, Vector3.up);
        Bell(w, new Vector3(0f, Main + 2.32f, 5.1f), 0.36f, Copper);
        w.Rope(new Vector3(0f, Main + 1.4f, 5.1f), new Vector3(0.05f, Main + 0.75f, 5.12f), 0f, 0.03f);
        Tub(w, new Vector3(2.6f, Main, 0.6f), 0.3f, 1.5f, 5);
        Tub(w, new Vector3(2.7f, Main, 3.6f), 0.26f, 1.15f, 9);
        for (int k = 0; k < 4; k++) Seedlings(w, new Vector3(2.55f, Main + (k % 2) * 0.32f, -2.15f - 0.62f * (k / 2)), 0.5f, 0.55f, 0f, 0.17f, k);
        w.Box(Board, new Vector3(2.55f, Main + 0.3f, -2.46f), new Vector3(0.6f, 0.03f, 1.3f));
        string[] cloths = { CityLooks.Russet, CityLooks.Woad, CityLooks.OldSail, CityLooks.TanSail, CityLooks.Herb, CityLooks.Linen };
        int n = 0;
        foreach (var (x, z, s) in new[] { (-2.75f, 3.4f, 0.36f), (-2.8f, 3.9f, 0.32f), (-2.35f, 3.62f, 0.3f), (-2.7f, 6.55f, 0.36f), (-2.6f, 7.1f, 0.3f), (2.7f, 6.4f, 0.42f), (2.45f, 6.95f, 0.33f), (2.8f, 1.35f, 0.33f), (-2.1f, -5.6f, 0.36f), (-2.2f, -5.1f, 0.3f) }) Bundle(w, new Vector3(x, Main, z), s, cloths[n % 6], 37f * n++);
        Chest(w, new Vector3(-2.95f, Main, -0.42f), 90f, CityLooks.WhiteBoard);
        Cradle(w, new Vector3(0.95f, Main, 2.95f), 70f);
        Loom(w, new Vector3(-1.0f, ShipPlan.WheelDeck, -9.1f), 180f);
        foreach (float s in new[] { -1f, 1f }) for (int k = 0; k < 3; k++) w.Paper(new Vector3(s * (0.9f + 0.75f * k), 1.9f - 0.1f * k, ShipPlan.Forecastle - 0.3f), 0.1f, 0.1f);
        w.Rope(new Vector3(-0.35f, 2.35f, 0.75f), new Vector3(-0.3f, 2.35f, 6.75f), 0.35f, 0.02f, 8);
        w.Rope(new Vector3(0f, 2.35f, -5.25f), new Vector3(0f, 2.35f, 0.75f), 0.35f, 0.02f, 8);
        for (int k = 0; k < 5; k++)
        {
            float t = (k + 0.5f) / 5f;
            w.Paper(new Vector3(-0.35f, 2.35f - 1.4f * t * (1f - t), 0.75f + 6f * t), 0.05f, 0.095f);
            w.Paper(new Vector3(0f, 2.35f - 1.4f * t * (1f - t), -5.25f + 6f * t), 0.05f, 0.095f);
        }
    }
}
