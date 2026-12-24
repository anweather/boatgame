using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The few shapes everything on the crown of the peak is made of (docs/design/studies/city-from-ground/quarters/peak-crown/kinds.md): poles, ropes and lashings, silvered boards, a round wall with its holes, a shingled cone, cloth on a line, a jar, a basket, a lamp of horn, a split-bamboo gutter; and its looks: grey-gold stone, silvered wood, undyed cloth, one deep blue.
public static class PeakParts
{
    public const string Board = CityLooks.GreyLog, OldBoard = CityLooks.OldPlank, Timber = CityLooks.OldLog, Rock = CityLooks.CliffBare, Stone = CityLooks.Rubble, Pale = CityLooks.AshStone, Deep = CityLooks.Dulled, Plaster = CityLooks.Cob, Cloth = CityLooks.Linen, Wool = CityLooks.PaleHide, Blue = CityLooks.Indigo, Rope = CityLooks.OldRope, Cane = CityLooks.Bleached, OldCane = CityLooks.Plait, Horn = CityLooks.OilPane, Flame = CityLooks.LampFlame, Clay = CityLooks.CapFoot, Soot = CityLooks.Soot, Net = CityLooks.OldSail, Water = CityLooks.FreshWater, Turf = CityLooks.CliffTurf, Copper = CityLooks.Copper;

    public static float U(int seed, int k, int salt) => 0.5f + 0.5f * TestGround.Hash(seed * 31 + k, k * 17 + salt, salt);

    public static void Pole(Grown g, Vector3 a, Vector3 b, float round, string look = Timber, int sides = 7) => g.Tube(new[] { a, Vector3.Lerp(a, b, 0.5f), b }, t => round * (1.05f - 0.14f * t), sides, (_, _) => look);

    public static void Line(Grown g, Vector3 a, Vector3 b, float sag, float round = 0.018f, int parts = 6, string look = Rope)
    {
        var path = new Vector3[parts + 1];
        for (int k = 0; k <= parts; k++) path[k] = Vector3.Lerp(a, b, k / (float)parts) - Vector3.up * (4f * sag * k / parts * (1f - k / (float)parts));
        g.Tube(path, _ => round, 4, (_, _) => look, null, false);
    }

    public static void Lashed(Grown g, Vector3 at, float round, Vector3? along = null)
    {
        var way = (along ?? Vector3.up).normalized;
        g.Tube(new[] { at - way * 0.08f, at + way * 0.08f }, _ => round, 8, (_, _) => Rope);
    }

    public static void Block(KitRecipe r, string look, Vector3 at, Vector3 size, Quaternion turn) => r.Add(SolidShape.Box, look, at, size, turn);

    public static void Between(KitRecipe r, string look, Vector3 a, Vector3 b, float wide, float thick)
    {
        var way = b - a;
        if (way.sqrMagnitude < 1e-6f) return;
        r.Add(SolidShape.Box, look, (a + b) * 0.5f, new Vector3(wide, thick, way.magnitude), Quaternion.LookRotation(way.normalized, Mathf.Abs(way.normalized.y) > 0.98f ? Vector3.right : Vector3.up));
    }

    public readonly struct Hole
    {
        public readonly float at, wide, low, high;
        public readonly bool door;

        public Hole(float at, float wide, float low, float high, bool door = false)
        {
            this.at = at;
            this.wide = wide;
            this.low = low;
            this.high = high;
            this.door = door;
        }
    }

    public static Vector3 Round(Vector3 middle, float degrees, float round, float y) => middle + new Vector3(Mathf.Sin(degrees * Mathf.Deg2Rad) * round, y, Mathf.Cos(degrees * Mathf.Deg2Rad) * round);

    static List<float> Marks(float from, float to, float each, IEnumerable<float> held)
    {
        var all = new List<float> { from, to };
        foreach (float h in held) if (h > from + 1e-3f && h < to - 1e-3f) all.Add(h);
        all.Sort();
        var made = new List<float>();
        for (int i = 0; i + 1 < all.Count; i++)
        {
            if (all[i + 1] - all[i] < 1e-3f) continue;
            int n = Mathf.Max(1, Mathf.RoundToInt((all[i + 1] - all[i]) / each));
            for (int k = 0; k < n; k++) made.Add(Mathf.Lerp(all[i], all[i + 1], k / (float)n));
        }
        made.Add(to);
        return made;
    }

    public static void Wall(Grown g, Vector3 middle, float low, float high, Func<float, float, float> outer, float thick, IReadOnlyList<Hole> holes, Func<float, float, string> look, string within, float each = 0.34f, bool rows = true)
    {
        var angles = new List<float>();
        var ups = new List<float>();
        foreach (var h in holes)
        {
            float half = h.wide * 0.5f / outer(h.at, h.low) * Mathf.Rad2Deg;
            foreach (float s in new[] { -1f, 1f }) angles.Add(((h.at + s * half) % 360f + 360f) % 360f);
            ups.Add(h.low);
            ups.Add(h.high);
        }
        var a = Marks(0f, 360f, each / outer(0f, 1f) * Mathf.Rad2Deg, angles);
        var y = Marks(low, high, rows ? each : high - low, ups);
        bool Open(float deg, float up)
        {
            foreach (var h in holes)
                if (up > h.low && up < h.high && Mathf.Abs(Mathf.DeltaAngle(deg, h.at)) < h.wide * 0.5f / outer(h.at, h.low) * Mathf.Rad2Deg - 1e-3f) return true;
            return false;
        }
        bool Holed(int i, int j) => Open((a[i] + a[i + 1]) * 0.5f, (y[j] + y[j + 1]) * 0.5f);
        int across = a.Count - 1, along = y.Count - 1;
        g.Sheet(across, along, (i, j) => Round(middle, a[i], outer(a[i], y[j]), y[j]), (i, j) => look(a[i], y[j]), false, true, Holed);
        bool was = g.within;
        g.within = true;
        g.Sheet(across, along, (i, j) => Round(middle, a[i], outer(a[i], y[j]) - thick, y[j]), (_, _) => within, false, false, Holed);
        g.within = was;
        void Quad(Vector3 p, Vector3 q, Vector3 r, Vector3 s, string l)
        {
            g.Facet(p, q, r, l);
            g.Facet(p, r, s, l);
        }
        foreach (var h in holes)
        {
            float half = h.wide * 0.5f / outer(h.at, h.low) * Mathf.Rad2Deg, a0 = h.at - half, a1 = h.at + half;
            Vector3 P(float deg, float up, bool in_) => Round(middle, deg, outer((deg + 360f) % 360f, up) - (in_ ? thick : 0f), up);
            string l = h.door ? Timber : Board;
            Quad(P(a0, h.low, false), P(a0, h.high, false), P(a0, h.high, true), P(a0, h.low, true), l);
            Quad(P(a1, h.low, true), P(a1, h.high, true), P(a1, h.high, false), P(a1, h.low, false), l);
            Quad(P(a0, h.high, false), P(a1, h.high, false), P(a1, h.high, true), P(a0, h.high, true), l);
            if (!h.door) Quad(P(a0, h.low, true), P(a1, h.low, true), P(a1, h.low, false), P(a0, h.low, false), l);
        }
    }

    public static void Shingles(KitRecipe r, Grown g, Vector3 middle, float eaves, float rise, float round, int seed, float peak = 0.18f, Func<float, float> bent = null, string look = null)
    {
        int rows = Mathf.Max(5, Mathf.RoundToInt(round / 0.42f));
        Vector3 At(float deg, float v, float up)
        {
            float s = bent?.Invoke(v) ?? v + 0.16f * Mathf.Sin(Mathf.PI * v) * -1f;
            return Round(middle, deg, Mathf.Lerp(round, peak, v), eaves + rise * s + up);
        }
        var was = g.shown;
        for (int row = 0; row < rows; row++)
        {
            float v0 = row / (float)rows, v1 = Mathf.Min(1f, (row + 1.32f) / rows), out_ = Mathf.Lerp(round, peak, v0);
            int n = Mathf.Max(7, Mathf.RoundToInt(2f * Mathf.PI * out_ / 0.36f));
            for (int k = 0; k < n; k++)
            {
                float a0 = 360f * (k + 0.5f * (row % 2)) / n, a1 = a0 + 360f / n * 0.94f, drop = 0.05f * U(seed + row * 7, k, 9201), lift = 0.05f + 0.035f * U(seed + row * 9, k, 9202);
                float vs = Mathf.Max(0f, v0 - drop / rows * 4f);
                Vector3 a = At(a0, vs, lift), b = At(a1, vs, lift), c = At(a1, v1, 0.012f), d = At(a0, v1, 0.012f);
                float t = U(seed + row * 3, k, 9203);
                string l = look ?? (t < 0.17f ? OldBoard : t < 0.24f ? Timber : t > 0.985f ? Turf : Board);
                g.Facet(a, d, c, l);
                g.Facet(a, c, b, l);
                Vector3 a2 = a - Vector3.up * 0.05f, b2 = b - Vector3.up * 0.05f;
                g.Facet(a2, a, b, OldBoard);
                g.Facet(a2, b, b2, OldBoard);
            }
        }
        g.shown = was;
        const int sides = 26;
        g.Sheet(sides, 5, (i, j) => At(360f * i / sides, j / 5f, -0.06f), (_, _) => OldBoard, true, false);
        g.Tube(new[] { middle + Vector3.up * (eaves + rise - 0.12f), middle + Vector3.up * (eaves + rise + 0.2f) }, _ => peak + 0.08f, 9, (_, _) => Timber);
        for (int k = 0; k < 6; k++)
        {
            float a = 60f * k + 20f * U(seed, k, 9204);
            Line(g, At(a, 0f, 0.1f), At(a, 0.92f, 0.09f), -0.02f, 0.022f, 4);
            var s = At(a, 0f, -0.42f);
            Line(g, At(a, 0f, 0.1f), s, 0f, 0.02f, 1);
            Boulder(g, s, 0.15f + 0.05f * U(seed, k, 9205), seed + k);
        }
    }

    public static void Boulder(Grown g, Vector3 at, float size, int seed, string look = null)
    {
        g.Sheet(7, 5, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / 7f, u = Mathf.PI * (j / 5f - 0.5f), s = size * (0.86f + 0.28f * U(seed, (i % 7) * 7 + j, 9206));
            return at + new Vector3(Mathf.Cos(a) * Mathf.Cos(u) * s, Mathf.Sin(u) * s * 0.78f, Mathf.Sin(a) * Mathf.Cos(u) * s * 0.9f);
        }, (_, _) => look ?? (seed % 3 == 0 ? Deep : Stone), true);
    }

    public static void Lamp(KitRecipe r, Grown g, Vector3 at, float size = 0.26f, float hang = 0.22f)
    {
        if (hang > 0f) Line(g, at + Vector3.up * (size * 0.6f + hang), at + Vector3.up * size * 0.5f, 0f, 0.012f, 1);
        g.Tube(new[] { at - Vector3.up * size * 0.5f, at - Vector3.up * size * 0.1f, at + Vector3.up * size * 0.32f }, t => size * (0.36f + 0.16f * Mathf.Sin(Mathf.PI * t)), 7, (_, _) => Horn);
        g.Tube(new[] { at + Vector3.up * size * 0.32f, at + Vector3.up * size * 0.62f }, t => size * (0.56f - 0.45f * t), 7, (_, _) => Timber);
        r.Glow(SolidShape.Dome, Flame, at, Vector3.one * size * 1.25f, Quaternion.identity);
    }

    public static void Jar(Grown g, Vector3 foot, float high, int seed, string look = null)
    {
        float round = high * (0.3f + 0.06f * U(seed, 1, 9207));
        g.Tube(new[] { foot, foot + Vector3.up * high * 0.3f, foot + Vector3.up * high * 0.62f, foot + Vector3.up * high * 0.86f, foot + Vector3.up * high }, t => round * (t < 0.1f ? 0.62f : t < 0.55f ? 1f : t < 0.8f ? 0.86f : t < 0.95f ? 0.46f : 0.55f), 11, (_, _) => look ?? (seed % 4 == 0 ? Deep : Clay));
    }

    public static void Basket(Grown g, Vector3 foot, float round, float high, int seed, string full = null)
    {
        g.Tube(new[] { foot, foot + Vector3.up * high * 0.5f, foot + Vector3.up * high }, t => round * (0.78f + 0.22f * t), 11, (i, j) => (i + j + seed) % 3 == 0 ? OldCane : Cane, null, false);
        g.Sheet(11, 1, (i, j) => foot + new Vector3(j * round * 0.97f * Mathf.Cos(2f * Mathf.PI * i / 11f), high * (full == null ? 0.12f : 0.86f) + (1 - j) * 0.09f, j * round * 0.97f * Mathf.Sin(2f * Mathf.PI * i / 11f)), (_, _) => full ?? OldCane, true, true);
    }

    public static void Hung(Grown g, Vector3 a, Vector3 b, float drop, string look, int seed, float puff = 0.05f, string hem = null)
    {
        int across = Mathf.Max(3, Mathf.RoundToInt(Vector3.Distance(a, b) / 0.22f)), along = Mathf.Max(3, Mathf.RoundToInt(drop / 0.28f));
        var side = Vector3.Cross((b - a).normalized, Vector3.up);
        g.Leaf(across, along, (i, j) =>
        {
            float u = i / (float)across, v = j / (float)along;
            return Vector3.Lerp(a, b, u) - Vector3.up * (drop * v + 0.05f * Mathf.Sin(Mathf.PI * u)) + side * (puff * v * Mathf.Sin(u * 11f + seed) + puff * 1.2f * v * Mathf.Sin(v * 3f + seed * 2f));
        }, look);
        if (hem != null) Line(g, a - Vector3.up * (drop - 0.04f), b - Vector3.up * (drop - 0.04f), 0.05f, 0.03f, across, hem);
    }

    public static void Gutter(Grown g, Vector3 a, Vector3 b, float round = 0.075f)
    {
        var way = (b - a).normalized;
        var side = Vector3.Cross(way, Vector3.up).normalized;
        int n = Mathf.Max(2, Mathf.RoundToInt(Vector3.Distance(a, b) / 1.6f));
        g.Tube(Enumerable.Range(0, n + 1).Select(k => Vector3.Lerp(a, b, k / (float)n)).ToArray(), _ => round, 6, (_, j) => j % 3 == 2 ? OldCane : Cane);
        g.Sheet(1, 1, (i, j) => Vector3.Lerp(a, b, j) + side * ((i - 0.5f) * 1.5f * round) + Vector3.up * round * 1.04f, (_, _) => Water);
    }
}
