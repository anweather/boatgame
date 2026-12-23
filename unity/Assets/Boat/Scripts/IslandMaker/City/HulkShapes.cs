using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the hulk quarter is shaped of (docs/design/studies/city-from-ground/quarters/hulks/): a ship's hull as a smooth surface planked strake by strake (each strake lapped over the one under it, its planks of different ages and patches, cut round doors, gunports and gates), her deck, transom, wales, rails and stem; masts with their tops, yards, furled sails, shrouds and ratlines; sails spread as awnings, sagging and patched; ropes, fenders of old rope, lanterns of oiled sailcloth. All grown skins (Grown), drawn whole near and in a few broad faces far off.
public sealed class HullForm
{
    public float length = 24f, beam = 7f, side = 4.9f, draw = 0.7f, bowRise = 1.2f, sternRise = 0.9f, flare = 0.09f, tumble = 0.05f, tuck = 0.5f, sternWide = 0.8f, rake = 1.5f, bluff = 0.3f;
    public Vector3 stem;
    public Vector3 fore = Vector3.right, up = Vector3.up, abeam = Vector3.forward;
    public int number;

    static float Ease(float v) => Mathf.Clamp01(v) * Mathf.Clamp01(v) * (3f - 2f * Mathf.Clamp01(v));

    public float Rail(float s)
    {
        float u = s / length;
        return side + bowRise * Mathf.Pow(Mathf.Max(0f, (0.42f - u) / 0.42f), 1.8f) + sternRise * Mathf.Pow(Mathf.Max(0f, (u - 0.5f) / 0.5f), 1.8f);
    }

    public float Wide(float s, float y)
    {
        float u = Mathf.Clamp01(s / length), t = y / side, high = Ease(t * 1.15f);
        float bowHigh = Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(1f - Mathf.Min(1f, u / bluff), 2.2f))), bowLow = 1f - Mathf.Pow(1f - Mathf.Min(1f, u / (bluff * 1.45f)), 1.9f);
        float aft = Mathf.Max(0f, (u - 0.6f) / 0.4f), stern = Mathf.Lerp(1f - tuck * Mathf.Pow(aft, 1.7f), 1f - (1f - sternWide) * aft * aft, high);
        float body = Mathf.Lerp(bowLow, bowHigh, high) * stern;
        float section = t < 0f ? (1f - flare) * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Min(1f, -y / draw), 2.4f) * (draw > 1f ? 1f : 0.35f))) : 1f - flare * (1f - Ease(t / 0.42f)) - tumble * Mathf.Pow(Mathf.Max(0f, t - 0.5f) * 2f, 1.5f);
        return beam * 0.5f * body * section;
    }

    public Vector3 On(float s, float y, float across)
    {
        float lean = rake * Mathf.Pow(Mathf.Max(0f, 1f - s / (0.3f * length)), 1.5f) * Mathf.Max(-0.3f, y / side);
        float aft = s >= length - 0.01f ? 0.16f * Mathf.Max(0f, y) : 0f;
        return stem - fore * (s - lean + aft) + up * y + abeam * across;
    }

    public Vector3 Skin(float s, float y, float hand, float proud = 0f)
    {
        var p = On(s, y, hand * Wide(s, y));
        return proud == 0f ? p : p + Out(s, y, hand) * proud;
    }

    public Vector3 Out(float s, float y, float hand)
    {
        const float d = 0.2f;
        float s0 = Mathf.Max(0.01f, s - d), s1 = Mathf.Min(length, s + d);
        var along = Skin(s1, y, hand) - Skin(s0, y, hand);
        var rise = Skin(s, y + d, hand) - Skin(s, y - d, hand);
        var n = Vector3.Cross(along, rise).normalized;
        return Vector3.Dot(n, abeam * hand + fore * (s < 0.2f * length ? 0.6f : 0f)) < 0f ? -n : n;
    }
}

public struct HullHole
{
    public float hand, at, half, lo, hi;

    public HullHole(float hand, float at, float half, float lo, float hi)
    {
        this.hand = hand;
        this.at = at;
        this.half = half;
        this.lo = lo;
        this.hi = hi;
    }
}

public readonly struct HulkGap
{
    public readonly float s0, s1, a0, a1;

    public HulkGap(float s0, float s1, float a0, float a1)
    {
        this.s0 = Mathf.Min(s0, s1);
        this.s1 = Mathf.Max(s0, s1);
        this.a0 = Mathf.Min(a0, a1);
        this.a1 = Mathf.Max(a0, a1);
    }
}

public static class HulkShapes
{
    public const string Tar = CityLooks.HullTar, OldTar = CityLooks.HullOldTar, Bleached = CityLooks.HullBleached, Brown = CityLooks.HullBrown, Weed = CityLooks.HullWeed, Red = CityLooks.OldRed, Lamp = CityLooks.OiledLamp;
    public const string Sail = CityLooks.SailLook, OldSail = CityLooks.OldSail, TanSail = CityLooks.TanSail, Fresh = CityLooks.FreshPlank, Plank = CityLooks.WornPlank, OldPlank = CityLooks.OldPlank, Rope = CityLooks.Rope, Iron = CityLooks.Soot, Gilt = CityLooks.Gilding;
    public const float Round = 2f * Mathf.PI, Bulwark = 0.92f, Lap = 0.005f;

    public static float U(int number, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(number, k, salt);

    public static void Face(GrownSkin g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd)
    {
        int at = g.vertices.Count;
        g.vertices.Add(a);
        g.vertices.Add(b);
        g.vertices.Add(c);
        g.vertices.Add(d);
        g.normals.Add(na);
        g.normals.Add(nb);
        g.normals.Add(nc);
        g.normals.Add(nd);
        void Tri(int i, int j, int k)
        {
            var cross = Vector3.Cross(g.vertices[at + j] - g.vertices[at + i], g.vertices[at + k] - g.vertices[at + i]);
            if (cross.sqrMagnitude < 1e-9f) return;
            if (Vector3.Dot(cross, g.normals[at + i] + g.normals[at + j] + g.normals[at + k]) < 0f) (j, k) = (k, j);
            g.triangles.Add(at + i);
            g.triangles.Add(at + j);
            g.triangles.Add(at + k);
        }
        Tri(0, 1, 2);
        Tri(0, 2, 3);
    }

    public static void Flat(GrownSkin g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 toward)
    {
        var n = Vector3.Cross(b - a, c - a);
        if (n.sqrMagnitude < 1e-10f) n = Vector3.Cross(c - a, d - a);
        n = n.normalized;
        if (Vector3.Dot(n, toward) < 0f) n = -n;
        Face(g, a, b, c, d, n, n, n, n);
    }

    public static List<float> Stations(HullForm h, float from, float to, float step, IReadOnlyList<HullHole> holes)
    {
        var at = new List<float>();
        int n = Mathf.Max(1, Mathf.CeilToInt((to - from) / step));
        for (int i = 0; i <= n; i++) at.Add(Mathf.Lerp(from, to, i / (float)n));
        if (from < 0.01f)
            foreach (float s in new[] { 0.03f, 0.12f, 0.3f, 0.55f, 0.85f }) at.Add(s);
        if (holes != null)
            foreach (var o in holes)
                foreach (float e in new[] { o.at - o.half, o.at + o.half })
                    if (e > from && e < to) at.Add(e);
        at.Sort();
        for (int i = at.Count - 1; i > 0; i--)
            if (at[i] - at[i - 1] < 0.004f) at.RemoveAt(i);
        return at;
    }

    static List<(float lo, float hi)> Bands(float lo, float hi, float s, float hand, IReadOnlyList<HullHole> holes)
    {
        var some = new List<(float lo, float hi)> { (lo, hi) };
        if (holes == null) return some;
        foreach (var o in holes)
        {
            if (o.hand != hand || Mathf.Abs(s - o.at) >= o.half) continue;
            var next = new List<(float lo, float hi)>();
            foreach (var (a, b) in some)
            {
                if (b <= o.lo || a >= o.hi)
                {
                    next.Add((a, b));
                    continue;
                }
                if (a < o.lo - 0.01f) next.Add((a, o.lo));
                if (b > o.hi + 0.01f) next.Add((o.hi, b));
            }
            some = next;
        }
        return some;
    }

    public static void Strakes(Grown g, HullForm h, float from, float to, Func<float, float> low, Func<float, float> high, int count, Func<int, int, string> look, IReadOnlyList<HullHole> holes = null, float step = 1.1f, bool lapped = true, float inward = 0f)
    {
        var at = Stations(h, from, to, step, holes);
        foreach (float hand in new[] { -1f, 1f })
            for (int j = 0; j < count; j++)
            {
                float joint = 5.2f + 1.6f * U(h.number, j, 9501), shift = joint * U(h.number, j, 9502);
                for (int i = 1; i < at.Count; i++)
                {
                    float a = at[i - 1], b = at[i], mid = (a + b) * 0.5f;
                    float la = low(a), ha = high(a), lb = low(b), hb = high(b), f0 = j / (float)count, f1 = (j + 1) / (float)count;
                    var skin = g.Of(look(j, Mathf.FloorToInt((mid + shift) / joint) + (hand > 0f ? 40 : 0)));
                    float yMid0 = Mathf.Lerp(low(mid), high(mid), f0), yMid1 = Mathf.Lerp(low(mid), high(mid), f1);
                    foreach (var (y0, y1) in Bands(yMid0, yMid1, mid, hand, holes))
                    {
                        float c0 = (y0 - yMid0) / Mathf.Max(1e-4f, yMid1 - yMid0), c1 = (y1 - yMid0) / Mathf.Max(1e-4f, yMid1 - yMid0);
                        float A0 = c0 <= 0f ? Mathf.Lerp(la, ha, f0) : y0, B0 = c0 <= 0f ? Mathf.Lerp(lb, hb, f0) : y0, A1 = c1 >= 1f ? Mathf.Lerp(la, ha, f1) : y1, B1 = c1 >= 1f ? Mathf.Lerp(lb, hb, f1) : y1;
                        float p0 = lapped ? Lap * (1f - c0) : 0f, p1 = lapped ? Lap * (1f - c1) : 0f, turned = inward > 0f ? -1f : 1f;
                        Vector3 a0 = h.Skin(a, A0, hand, p0 - inward), b0 = h.Skin(b, B0, hand, p0 - inward), a1 = h.Skin(a, A1, hand, p1 - inward), b1 = h.Skin(b, B1, hand, p1 - inward);
                        var tilt = lapped ? h.up * 0.1f : Vector3.zero;
                        Vector3 na = ((h.Out(a, A0, hand) + tilt) * turned).normalized, nb = ((h.Out(b, B0, hand) + tilt) * turned).normalized, nc = ((h.Out(b, B1, hand) + tilt) * turned).normalized, nd = ((h.Out(a, A1, hand) + tilt) * turned).normalized;
                        Face(skin, a0, b0, b1, a1, na, nb, nc, nd);
                        if (lapped && c0 <= 0f) Flat(skin, a0, b0, h.Skin(b, B0, hand, -0.01f), h.Skin(a, A0, hand, -0.01f), -h.up);
                    }
                }
            }
    }

    public static void Ribbon(Grown g, HullForm h, float from, float to, Func<float, float> at, float tall, float proud, string look, IReadOnlyList<HullHole> gaps = null, float step = 1.1f, float inward = 0f, float only = 0f)
    {
        var s = Stations(h, from, to, step, gaps);
        var skin = g.Of(look);
        foreach (float hand in new[] { -1f, 1f })
        {
            if (only != 0f && only != hand) continue;
            for (int i = 1; i < s.Count; i++)
            {
                float a = s[i - 1], b = s[i], ya = at(a), yb = at(b);
                bool open = false;
                if (gaps != null)
                    foreach (var o in gaps) open |= o.hand == hand && Mathf.Abs((a + b) * 0.5f - o.at) < o.half && (ya + yb) * 0.5f + tall > o.lo && (ya + yb) * 0.5f < o.hi;
                if (open) continue;
                Vector3 a0 = h.Skin(a, ya, hand, proud), b0 = h.Skin(b, yb, hand, proud), a1 = h.Skin(a, ya + tall, hand, proud), b1 = h.Skin(b, yb + tall, hand, proud);
                Vector3 i0 = h.Skin(a, ya, hand, -inward - 0.01f), j0 = h.Skin(b, yb, hand, -inward - 0.01f), i1 = h.Skin(a, ya + tall, hand, -inward - 0.01f), j1 = h.Skin(b, yb + tall, hand, -inward - 0.01f);
                Vector3 na = h.Out(a, ya, hand), nb = h.Out(b, yb, hand);
                Face(skin, a0, b0, b1, a1, na, nb, nb, na);
                Flat(skin, a1, b1, j1, i1, h.up);
                Flat(skin, a0, b0, j0, i0, -h.up);
                if (inward > 0f) Face(skin, i0, j0, j1, i1, -na, -nb, -nb, -na);
            }
        }
    }

    public static void Deck(Grown g, HullForm h, float from, float to, Func<float, float> level, float plank, Func<int, int, string> look, float inset = 0.06f, float step = 1.6f, bool facingUp = true, HulkGap? gap = null, float seam = 0.006f)
    {
        var at = Stations(h, from, to, step, null);
        if (gap is { } cut)
        {
            foreach (float s in new[] { cut.s0, cut.s1 })
                if (s > from + 0.01f && s < to - 0.01f) at.Add(s);
            at.Sort();
        }
        int half = Mathf.CeilToInt(h.beam * 0.5f / plank);
        for (int k = -half; k < half; k++)
            for (int i = 1; i < at.Count; i++)
            {
                float a = at[i - 1], b = at[i], ya = level(a), yb = level(b), wa = Mathf.Max(0f, h.Wide(a, ya) - inset), wb = Mathf.Max(0f, h.Wide(b, yb) - inset), mid = (a + b) * 0.5f;
                float jog = seam > 0f ? 0.012f * U(h.number + 3, k + 60, 9511) : 0f;
                string laid = look(k + half, (i + k * 3) / 4);
                if (laid == null || b - a < 0.002f) continue;
                void Board(float lo, float hi)
                {
                    float a0 = Mathf.Clamp(lo, -wa, wa), a1 = Mathf.Clamp(hi, -wa, wa), b0 = Mathf.Clamp(lo, -wb, wb), b1 = Mathf.Clamp(hi, -wb, wb);
                    if (a1 - a0 < 0.01f && b1 - b0 < 0.01f) return;
                    Flat(g.Of(laid), h.On(a, ya + jog, a0), h.On(b, yb + jog, b0), h.On(b, yb + jog, b1), h.On(a, ya + jog, a1), facingUp ? h.up : -h.up);
                }
                float x0 = k * plank + seam, x1 = (k + 1) * plank - seam;
                if (gap is not { } hole || mid < hole.s0 || mid > hole.s1 || x1 < hole.a0 || x0 > hole.a1)
                {
                    Board(x0, x1);
                    continue;
                }
                if (hole.a0 > x0) Board(x0, hole.a0);
                if (hole.a1 < x1) Board(hole.a1, x1);
            }
    }

    public static void Transom(Grown g, HullForm h, float low, float high, int count, Func<int, string> look, IReadOnlyList<HullHole> holes = null, float inset = 0f)
    {
        var way = -h.fore;
        var edges = new List<float>();
        if (holes != null)
            foreach (var o in holes)
            {
                edges.Add(o.at - o.half);
                edges.Add(o.at + o.half);
            }
        edges.Sort();
        for (int j = 0; j < count; j++)
        {
            float y0 = Mathf.Lerp(low, high, j / (float)count), y1 = Mathf.Lerp(low, high, (j + 1) / (float)count);
            var at = new List<float> { -99f };
            at.AddRange(edges);
            at.Add(99f);
            for (int i = 1; i < at.Count; i++)
            {
                if (at[i] - at[i - 1] < 0.003f) continue;
                float mid = Mathf.Clamp((at[i - 1] + at[i]) * 0.5f, -h.beam, h.beam);
                if (at[i - 1] < -90f) mid = at[i] - 0.05f;
                if (at[i] > 90f) mid = at[i - 1] + 0.05f;
                if (at.Count == 2) mid = 0f;
                foreach (var (a, b) in Bands(y0, y1, mid, 0f, holes))
                {
                    Vector3 P(float x, float y, float proud)
                    {
                        float w = h.Wide(h.length, y) - inset;
                        return h.On(h.length, y, Mathf.Clamp(x, -w, w)) + way * proud;
                    }
                    float lap = a <= y0 + 0.001f ? Lap : 0.01f;
                    var skin = g.Of(look(j));
                    var n = (way - h.up * 0.12f).normalized;
                    Face(skin, P(at[i - 1], a, lap), P(at[i], a, lap), P(at[i], b, 0f), P(at[i - 1], b, 0f), n, n, n, n);
                    Flat(skin, P(at[i - 1], a, lap), P(at[i], a, lap), P(at[i], a, -0.02f), P(at[i - 1], a, -0.02f), -h.up);
                }
            }
        }
    }

    public static void Stem(Grown g, HullForm h, string look, float past)
    {
        var path = new List<Vector3>();
        float top = h.Rail(0f) + past;
        for (int i = 0; i <= 8; i++)
        {
            float y = Mathf.Lerp(-h.draw, top, i / 8f);
            path.Add(h.On(0f, y, 0f) + h.fore * (0.1f + 0.2f * Mathf.Max(0f, i - 5) / 3f));
        }
        g.Tube(path, _ => 0.17f, 6, (_, _) => look);
    }

    public static void Line(Grown g, Vector3 a, Vector3 b, float sag, float thick, int parts = 6, string look = null, int sides = 4)
    {
        var path = new Vector3[parts + 1];
        for (int i = 0; i <= parts; i++)
        {
            float t = i / (float)parts;
            path[i] = Vector3.Lerp(a, b, t) - Vector3.up * (4f * sag * t * (1f - t));
        }
        g.Tube(path, _ => thick * 0.5f, sides, (_, _) => look ?? Rope, null, false);
    }

    public static void Spar(Grown g, Vector3 a, Vector3 b, float thickA, float thickB, string look, int sides = 8, int parts = 1)
    {
        var path = new Vector3[parts + 1];
        for (int i = 0; i <= parts; i++) path[i] = Vector3.Lerp(a, b, i / (float)parts);
        g.Tube(path, t => 0.5f * Mathf.Lerp(thickA, thickB, t), sides, (_, _) => look);
    }

    public static void Fender(Grown g, Vector3 at, Vector3 axis, float round, float thick, int number, Vector3? hung = null)
    {
        var u = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var v = Vector3.Cross(axis, u).normalized;
        const int parts = 14;
        g.Sheet(parts, 7, (i, j) =>
        {
            float a = Round * i / parts, b = Round * j / 7f, fat = thick * (1f + 0.14f * Mathf.Cos(a * 7f + number));
            var out_ = u * Mathf.Cos(a) + v * Mathf.Sin(a);
            return at + out_ * (round + fat * Mathf.Cos(b)) + axis * (fat * Mathf.Sin(b));
        }, (i, _) => i % 2 == 0 ? Rope : CityLooks.OldRope, true, true);
        if (hung is { } from) Line(g, from, at + Vector3.up * round, 0f, 0.05f, 1);
    }

    public static void Lantern(KitRecipe r, Grown g, Vector3 hook, float drop, float size = 0.17f, string frame = null)
    {
        frame ??= Iron;
        var was = g.shown;
        var at = hook - Vector3.up * (drop + size);
        if (was == GrownShown.Always) g.shown = GrownShown.Whole;
        if (drop > 0.02f) Line(g, hook, at + Vector3.up * size * 1.5f, 0f, 0.025f, 1);
        g.Tube(new[] { at - Vector3.up * size, at - Vector3.up * size * 0.3f, at + Vector3.up * size * 0.5f, at + Vector3.up * size }, t => size * (0.62f + 0.2f * Mathf.Sin(Mathf.PI * t)), 8, (_, _) => Lamp);
        g.Tube(new[] { at + Vector3.up * size * 0.98f, at + Vector3.up * size * 1.12f, at + Vector3.up * size * 1.6f }, t => size * (t < 0.4f ? 0.92f : 0.9f - 0.8f * t), 8, (_, _) => frame);
        g.Tube(new[] { at - Vector3.up * size * 1.12f, at - Vector3.up * size * 0.98f }, _ => size * 0.8f, 8, (_, _) => frame);
        for (int k = 0; k < 4; k++)
        {
            float a = Round * (k + 0.5f) / 4f;
            var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * size * 0.86f;
            g.Tube(new[] { at + out_ - Vector3.up * size, at + out_ + Vector3.up * size }, _ => size * 0.07f, 4, (_, _) => frame, null, false);
        }
        if (was == GrownShown.Always)
        {
            g.shown = GrownShown.Plain;
            var s = g.Of(Lamp);
            foreach (var way in new[] { Vector3.right, Vector3.forward })
                foreach (float side in new[] { -1f, 1f })
                {
                    var across = Vector3.Cross(Vector3.up, way);
                    Plug(s, at + way * side * size * 0.6f - Vector3.up * size, across, Vector3.up, way * side, size * 1.3f, size * 2f);
                }
        }
        g.shown = was;
        r.Glow(SolidShape.Dome, Lamp, at, Vector3.one * size * 2.4f, Quaternion.identity);
    }

    public static void Spread(Grown g, int across, int along, Func<int, int, Vector3> at, string look, Vector3 toward) => Spread(g, across, along, at, (_, _) => look, toward);

    public static void Spread(Grown g, int across, int along, Func<int, int, Vector3> at, Func<int, int, string> look, Vector3 toward)
    {
        var way = Vector3.Cross(at(0, along) - at(across, 0), at(across, along) - at(0, 0));
        g.Sheet(across, along, at, look, false, Vector3.Dot(way, toward) < 0f);
    }

    public static void Awning(Grown g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float sag, int number, string look, int patches = 4, float hem = 0.12f)
    {
        const int across = 14, along = 12;
        Vector3 At(float u, float v)
        {
            float edge = Mathf.Min(Mathf.Min(u, 1f - u), Mathf.Min(v, 1f - v)), scallop = hem * Mathf.Abs(Mathf.Sin(Mathf.PI * 3f * (u + v))) * Mathf.Clamp01(1f - edge * 9f);
            return Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v) - Vector3.up * (sag * (0.45f * 4f * u * (1f - u) + 0.45f * 4f * v * (1f - v) + 0.1f * Mathf.Sin(9f * u + number) * Mathf.Sin(7f * v)) + scallop);
        }
        var was = g.shown;
        g.shown = was == GrownShown.Always ? GrownShown.Whole : was;
        string[] others = { TanSail, OldSail, Sail, CityLooks.Linen };
        string Pieced(int i, int j)
        {
            string laid = look;
            for (int k = 0; k < patches; k++)
            {
                int u = (int)((across - 2) * U(number, k, 9521)), v = (int)((along - 2) * U(number, k, 9522)), w = 2 + (int)(2.9f * U(number, k, 9523)), q = 2 + (int)(1.9f * U(number, k, 9524));
                if (i < u || i >= u + w || j < v || j >= v + q) continue;
                string other = others[(int)(3.99f * U(number, k, 9526))];
                laid = other == look ? look == OldSail ? Sail : OldSail : other;
            }
            return laid;
        }
        Spread(g, across, along, (i, j) => At(i / (float)across, j / (float)along), Pieced, Vector3.up);
        if (was == GrownShown.Always)
        {
            g.shown = GrownShown.Plain;
            Spread(g, 3, 3, (i, j) => At(i / 3f, j / 3f), look, Vector3.up);
        }
        g.shown = was;
    }

    public static void Furled(Grown g, Vector3 a, Vector3 b, float fat, int number, string look)
    {
        const int parts = 14;
        var path = new Vector3[parts + 1];
        for (int i = 0; i <= parts; i++) path[i] = Vector3.Lerp(a, b, i / (float)parts) - Vector3.up * (0.12f * Mathf.Abs(Mathf.Sin(Mathf.PI * 4f * i / parts)));
        g.Tube(path, t => fat * (0.55f + 0.45f * Mathf.Sin(Mathf.PI * t)) * (0.85f + 0.3f * Mathf.Abs(Mathf.Sin(Mathf.PI * 4f * t))) * (0.9f + 0.2f * U(number, (int)(t * 40f), 9531)), 7, (_, _) => look);
        g.shown = GrownShown.Whole;
        for (int k = 1; k < 8; k++) Fender(g, Vector3.Lerp(a, b, k / 8f), (b - a).normalized, fat * 0.8f, 0.03f, k);
        g.shown = GrownShown.Always;
    }

    public static void Yard(KitRecipe r, Grown g, Vector3 mast, Vector3 along, float half, float thick, float cock, bool sail, int lamps, int number)
    {
        var way = Quaternion.AngleAxis(cock, Vector3.Cross(along, Vector3.up)) * along;
        Vector3 a = mast - way * half, b = mast + way * half;
        g.Tube(new[] { a, mast, b }, t => thick * (0.5f - 0.27f * Mathf.Abs(2f * t - 1f)), 7, (_, _) => OldTar);
        if (sail) Furled(g, Vector3.Lerp(a, b, 0.08f) + Vector3.up * thick * 0.5f, Vector3.Lerp(a, b, 0.92f) + Vector3.up * thick * 0.5f, thick * 0.95f, number, U(number, 1, 9532) < 0.5f ? Sail : OldSail);
        for (int k = 0; k < lamps; k++)
        {
            float t = (k + 0.5f) / lamps;
            if (Mathf.Abs(t - 0.5f) * 2f * half < 0.5f) continue;
            Lantern(r, g, Vector3.Lerp(a, b, t) - Vector3.up * thick * 0.4f, 0.3f + 0.25f * U(number, k, 9533), 0.21f);
        }
    }

    public static void Shrouds(Grown g, Vector3 head, IReadOnlyList<Vector3> feet, float step = 0.42f)
    {
        foreach (var f in feet) Line(g, f, head, 0f, 0.055f, 1);
        g.shown = GrownShown.Whole;
        float tall = head.y - feet[0].y;
        for (float up = 0.5f; up < tall * 0.86f; up += step)
        {
            float t = up / tall;
            for (int i = 1; i < feet.Count; i++) Line(g, Vector3.Lerp(feet[i - 1], head, t), Vector3.Lerp(feet[i], head, t), 0.02f, 0.026f, 1);
        }
        g.shown = GrownShown.Always;
    }

    public static void Top(Grown g, Vector3 at, float reach, float mast)
    {
        g.Tube(new[] { at - Vector3.up * 0.75f, at - Vector3.up * 0.12f, at - Vector3.up * 0.1f, at }, t => t < 0.3f ? mast * 0.6f : reach, 14, (_, j) => j < 2 ? OldTar : Plank);
    }

    public static void Plug(GrownSkin s, Vector3 at, Vector3 right, Vector3 up, Vector3 facing, float wide, float high)
    {
        Flat(s, at - right * wide * 0.5f, at + right * wide * 0.5f, at + right * wide * 0.5f + up * high, at - right * wide * 0.5f + up * high, facing);
    }

    public static void Slab(Grown g, string look, Vector3 centre, Vector3 size, Quaternion turn)
    {
        var s = g.Of(look);
        centre = g.at + g.turn * centre;
        turn = g.turn * turn;
        Vector3 P(float x, float y, float z) => centre + turn * new Vector3(x * size.x, y * size.y, z * size.z);
        foreach (float d in new[] { -0.5f, 0.5f })
        {
            Flat(s, P(d, -0.5f, -0.5f), P(d, 0.5f, -0.5f), P(d, 0.5f, 0.5f), P(d, -0.5f, 0.5f), turn * new Vector3(d, 0f, 0f));
            Flat(s, P(-0.5f, d, -0.5f), P(0.5f, d, -0.5f), P(0.5f, d, 0.5f), P(-0.5f, d, 0.5f), turn * new Vector3(0f, d, 0f));
            Flat(s, P(-0.5f, -0.5f, d), P(0.5f, -0.5f, d), P(0.5f, 0.5f, d), P(-0.5f, 0.5f, d), turn * new Vector3(0f, 0f, d));
        }
    }

    public static void Beam(Grown g, string look, Vector3 a, Vector3 b, float wide, float high)
    {
        var way = (b - a).normalized;
        Slab(g, look, (a + b) * 0.5f, new Vector3(wide, high, Vector3.Distance(a, b)), Quaternion.LookRotation(way, Mathf.Abs(way.y) > 0.98f ? Vector3.right : Vector3.up));
    }

    public static void Net(Grown g, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float sag, float mesh, string look = null)
    {
        Vector3 At(float u, float v) => Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(d, c, u), v) - Vector3.up * (4f * sag * u * (1f - u) * v);
        int across = Mathf.Clamp(Mathf.RoundToInt(Vector3.Distance(a, b) / mesh), 3, 22), down = Mathf.Clamp(Mathf.RoundToInt(Vector3.Distance(a, d) / mesh), 3, 16);
        for (int k = 0; k <= across + down; k++)
        {
            for (int way = 0; way < 2; way++)
            {
                var path = new List<Vector3>();
                for (int j = 0; j <= down; j += Mathf.Max(1, down / 5))
                {
                    int i = way == 0 ? k - j : k - down + j;
                    if (i < 0 || i > across) continue;
                    path.Add(At(i / (float)across, j / (float)down));
                }
                if (path.Count > 1) g.Tube(path, _ => 0.009f, 3, (_, _) => look ?? CityLooks.OldRope, null, false);
            }
        }
        Line(g, a, b, 0f, 0.035f, 1);
    }

    public static void NetHeap(Grown g, Vector3 at, float wide, float deep, float high, int number, string dark)
    {
        Vector3 P(float a, float t)
        {
            float lump = 1f + 0.09f * Mathf.Sin(3f * a + number) + 0.05f * Mathf.Sin(5f * a + 2f * number + 4f * t);
            return at + new Vector3(Mathf.Cos(a) * wide * t * lump, high * (1f - t * t) * (0.8f + 0.25f * Mathf.Sin(2f * a + number + 5f * t)), Mathf.Sin(a) * deep * t * lump);
        }
        g.Sheet(16, 5, (i, j) => P(Round * i / 16f, 1f - j / 5f), (_, _) => dark, true);
        for (int k = 0; k < 12; k++)
        {
            float a0 = Round * U(number, k, 9551), turn = 1.2f + 1.6f * U(number, k, 9552);
            g.Tube(Enumerable.Range(0, 9).Select(i => P(a0 + turn * i / 8f, 0.25f + 0.7f * Mathf.Abs(Mathf.Sin(Mathf.PI * i / 8f + k))) + Vector3.up * 0.015f).ToArray(), _ => 0.013f, 3, (_, _) => k % 3 == 0 ? Rope : CityLooks.OldRope, null, false);
        }
        for (int k = 0; k < 6; k++) Fender(g, P(Round * U(number, k, 9553), 0.45f + 0.5f * U(number, k, 9554)) + Vector3.up * 0.04f, Vector3.right, 0.035f, 0.032f, k);
    }

    public static void Bunting(Grown g, Vector3 a, Vector3 b, float sag, int number)
    {
        Line(g, a, b, sag, 0.022f, 10);
        g.shown = GrownShown.Whole;
        int n = Mathf.RoundToInt(Vector3.Distance(a, b) / 0.5f);
        string[] looks = { CityLooks.Linen, TanSail, CityLooks.Woad, OldSail, CityLooks.Linen, Sail };
        for (int k = 1; k < n; k++)
        {
            Vector3 On(float t) => Vector3.Lerp(a, b, t) - Vector3.up * (4f * sag * t * (1f - t));
            Vector3 p = On((k - 0.3f) / n), q = On((k + 0.3f) / n), low = (p + q) * 0.5f - Vector3.up * (0.34f + 0.12f * U(number, k, 9555)) + new Vector3(0.05f, 0f, 0.05f) * (k % 2 * 2 - 1);
            Flat(g.Of(looks[(int)(5.99f * U(number, k, 9556))]), p, q, low, p, Vector3.back + Vector3.left * 0.4f);
        }
        g.shown = GrownShown.Always;
    }

    public static void Cask(Grown g, Vector3 foot, float high, float round, bool lying, float turn, string look, string filled = null)
    {
        var up = lying ? Quaternion.Euler(0f, turn, 0f) * Vector3.right : Vector3.up;
        var from = lying ? foot + Vector3.up * round - up * high * 0.5f : foot;
        g.Tube(new[] { from, from + up * high * 0.25f, from + up * high * 0.5f, from + up * high * 0.75f, from + up * high }, t => round * (0.82f + 0.18f * Mathf.Sin(Mathf.PI * t)), 11, (i, _) => i % 3 == 0 ? OldPlank : look);
        foreach (float t in new[] { 0.12f, 0.36f, 0.64f, 0.88f }) g.Tube(new[] { from + up * high * (t - 0.022f), from + up * high * (t + 0.022f) }, _ => round * (0.84f + 0.18f * Mathf.Sin(Mathf.PI * t)), 11, (_, _) => Iron, null, false);
        if (filled != null) g.Tube(new[] { from + up * high, from + up * (high + 0.02f) }, _ => round * 0.72f, 10, (_, _) => filled);
    }

    public static void Coil(Grown g, Vector3 at, float round, int turns, float thick = 0.07f)
    {
        var path = new List<Vector3>();
        int n = turns * 12;
        for (int i = 0; i <= n; i++)
        {
            float a = Round * i / 12f, r = round * (0.92f + 0.08f * Mathf.Sin(a * 0.37f)) - 0.04f * (i / 12 % 2);
            path.Add(at + new Vector3(Mathf.Cos(a) * r, thick * 0.5f + thick * 0.78f * i / 12f, Mathf.Sin(a) * r));
        }
        g.Tube(path, _ => thick * 0.55f, 5, (_, j) => j % 5 == 0 ? CityLooks.OldRope : Rope);
    }

    public static void Cloth(Grown g, Vector3 a, Vector3 b, float drop, int number, string look)
    {
        var out_ = Vector3.Cross(b - a, Vector3.up).normalized;
        Spread(g, 7, 4, (i, j) => Vector3.Lerp(a, b, i / 7f) - Vector3.up * (drop * j / 4f * (1f - 0.08f * U(number, i, 9541))) + out_ * (0.05f * j / 4f * Mathf.Sin(2.1f * i + number)), look, Vector3.back + Vector3.left * 0.3f);
    }
}
