using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static RigShapes;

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

    const int Measured = 48;
    float[] along;

    public float Along(float s)
    {
        if (along == null)
        {
            var all = new float[Measured + 1];
            for (int i = 1; i <= Measured; i++)
            {
                float a = length * (i - 1f) * (i - 1f) / (Measured * Measured), b = length * i * (float)i / (Measured * Measured);
                all[i] = all[i - 1] + new Vector2(b - a, Wide(b, side * 0.6f) - Wide(a, side * 0.6f)).magnitude;
            }
            along = all;
        }
        float t = Mathf.Sqrt(Mathf.Clamp01(s / length)) * Measured;
        int k = Mathf.Min(Measured - 1, (int)t);
        float lo = k * (float)k, hi = (k + 1f) * (k + 1f);
        return Mathf.Lerp(along[k], along[k + 1], (t * t - lo) / (hi - lo));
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
    public const float Bulwark = 0.92f, Lap = 0.005f;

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
}
