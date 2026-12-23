using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A ship's planking as one closed skin with her planks painted on it (HullPaint): her two sides one sheet from the stern round the stem to the stern, her transom, her decks and the lining of her bulwarks. Every point of a sheet is shared by all the faces round it, and a hole's edges are lines of the whole sheet, so no crack can show between two faces however few are left of them. Where a point lies on the painting is said in strakes up and metres along, so a coarser skin shows the same planks.
public static class HulkSkin
{
    public const float RowsEvery = 0.75f, LiningEvery = 1.1f, Snug = 0.1f;

    public static string Of(string tone) => tone switch
    {
        RigShapes.Tar => CityLooks.HullSkinTar,
        RigShapes.OldTar => CityLooks.HullSkinOldTar,
        RigShapes.Bleached => CityLooks.HullSkinBleached,
        RigShapes.Brown => CityLooks.HullSkinBrown,
        _ => throw new ArgumentException($"no hull skin is painted in {tone}"),
    };

    static float Start(HullForm h) => 5.3f * h.number;

    static List<float> Levels(float lowest, float highest, IEnumerable<HullHole> holes, float every)
    {
        var held = new List<float>();
        if (holes != null)
            foreach (var o in holes)
                foreach (float y in new[] { o.lo, o.hi })
                    if (y > lowest + 0.001f && y < highest - 0.001f) held.Add(y);
        held.Sort();
        for (int i = held.Count - 1; i > 0; i--)
            if (held[i] - held[i - 1] < 0.001f) held.RemoveAt(i);
        int n = Mathf.Max(1, Mathf.RoundToInt((highest - lowest) / every));
        var all = new List<float>(held);
        for (int k = 1; k < n; k++)
        {
            float y = Mathf.Lerp(lowest, highest, k / (float)n);
            if (!held.Exists(o => Mathf.Abs(o - y) < Snug)) all.Add(y);
        }
        all.Sort();
        return all;
    }

    static bool Open(IReadOnlyList<HullHole> holes, float hand, float at, float y)
    {
        if (holes == null) return false;
        foreach (var o in holes)
            if (o.hand == hand && Mathf.Abs(at - o.at) < o.half && y > o.lo && y < o.hi) return true;
        return false;
    }

    public static void Sides(Grown g, HullForm h, float from, float to, Func<float, float> low, Func<float, float> high, string look, float first, float strakes, float waterline = float.NaN, IReadOnlyList<HullHole> holes = null, float step = 1.1f, float every = RowsEvery, float inward = 0f)
    {
        var s = HulkShapes.Stations(h, from, to, step, holes);
        var levels = Levels(s.Min(low), s.Max(high), holes, every);
        if (!float.IsNaN(waterline) && !levels.Exists(y => Mathf.Abs(y - waterline) < 0.001f))
        {
            levels.RemoveAll(y => Mathf.Abs(y - waterline) < Snug && !(holes?.Any(o => o.lo == y || o.hi == y) ?? false));
            levels.Add(waterline);
            levels.Sort();
        }
        int up = levels.Count + 2;
        float Y(int i, int j) => j == 0 ? low(s[i]) : j == up - 1 ? high(s[i]) : Mathf.Clamp(levels[j - 1], low(s[i]), high(s[i]));
        float Row(int i, float y)
        {
            float foot = float.IsNaN(waterline) ? low(s[i]) : waterline;
            return y < foot ? Mathf.Max(-HullPaint.Under + 0.05f, (y - foot) / HullPaint.Strake) : first + strakes * (y - foot) / Mathf.Max(0.01f, high(s[i]) - foot);
        }
        var skin = g.Of(look);
        float turned = inward > 0f ? -1f : 1f;
        foreach (float hand in new[] { -1f, 1f })
        {
            var p = new Vector3[s.Count, up];
            var n = new Vector3[s.Count, up];
            var uv = new Vector2[s.Count, up];
            for (int i = 0; i < s.Count; i++)
                for (int j = 0; j < up; j++)
                {
                    float y = Y(i, j);
                    p[i, j] = h.Skin(s[i], y, hand, -inward);
                    n[i, j] = h.Out(s[i], y, hand) * turned;
                    uv[i, j] = new Vector2(HullPaint.Along(Start(h) + hand * h.Along(s[i])), HullPaint.Up(Row(i, y)));
                }
            skin.Painted(p, n, uv, (i, j) => Open(holes, hand, (s[i] + s[i + 1]) * 0.5f, (Y(i, j) + Y(i, j + 1) + Y(i + 1, j) + Y(i + 1, j + 1)) * 0.25f));
        }
    }

    public static void Lip(Grown g, HullForm h, IReadOnlyList<HullHole> holes, float deep, string look)
    {
        var skin = g.Of(look);
        foreach (var o in holes)
        {
            if (o.hand == 0f) continue;
            foreach (float e in new[] { -1f, 1f })
            {
                float s = Mathf.Clamp(o.at + e * o.half, 0.01f, h.length), hi = Mathf.Min(o.hi, h.Rail(s));
                if (hi - o.lo < 0.02f) continue;
                RigShapes.Flat(skin, h.Skin(s, o.lo, o.hand), h.Skin(s, hi, o.hand), h.Skin(s, hi, o.hand, -deep), h.Skin(s, o.lo, o.hand, -deep), h.fore * e);
            }
        }
    }

    public static void Stern(Grown g, HullForm h, float low, float high, string look, float first, float strakes, float foot, IReadOnlyList<HullHole> holes = null, float inset = 0f, float every = RowsEvery)
    {
        if (high - low < 0.02f) return;
        var own = holes?.Where(o => o.hand == 0f && o.hi > low && o.lo < high).ToList() ?? new List<HullHole>();
        var levels = Levels(low, high, own, every);
        levels.Insert(0, low);
        levels.Add(high);
        if (foot > low + 0.02f && !levels.Exists(y => Mathf.Abs(y - foot) < 0.02f)) levels.Add(foot);
        levels.Sort();
        var x = new List<float> { 0f };
        foreach (var o in own) x.AddRange(new[] { o.at - o.half, o.at + o.half });
        x.Sort();
        for (int i = x.Count - 1; i > 0; i--)
            if (x[i] - x[i - 1] < 0.002f) x.RemoveAt(i);
        int across = x.Count + 2, up = levels.Count;
        float X(int i, float y)
        {
            float w = Mathf.Max(0.02f, h.Wide(h.length, y) - inset);
            return i == 0 ? -w : i == across - 1 ? w : Mathf.Clamp(x[i - 1], -w, w);
        }
        var way = (-h.fore - h.up * 0.16f).normalized;
        var p = new Vector3[across, up];
        var n = new Vector3[across, up];
        var uv = new Vector2[across, up];
        for (int i = 0; i < across; i++)
            for (int j = 0; j < up; j++)
            {
                float y = levels[j], at = X(i, y);
                p[i, j] = h.On(h.length, y, at);
                n[i, j] = way;
                float row = y < foot ? Mathf.Max(-HullPaint.Under + 0.05f, (y - foot) / HullPaint.Strake) : first + strakes * (y - foot) / Mathf.Max(0.01f, high - foot);
                uv[i, j] = new Vector2(HullPaint.Along(Start(h) + h.Along(h.length) + 3f + at), HullPaint.Up(row));
            }
        g.Of(look).Painted(p, n, uv, (i, j) =>
        {
            float mid = (X(i, levels[j]) + X(i + 1, levels[j])) * 0.5f;
            return Open(own, 0f, mid, (levels[j] + levels[j + 1]) * 0.5f);
        });
    }

    public static void Panes(Grown g, HullForm h, float y, float high, float half, int count)
    {
        var p = new Vector3[2, 2];
        var n = new Vector3[2, 2];
        var uv = new Vector2[2, 2];
        foreach (int i in new[] { 0, 1 })
            foreach (int j in new[] { 0, 1 })
            {
                p[i, j] = h.On(h.length, y + j * high, (2f * i - 1f) * half) - h.fore * 0.1f;
                n[i, j] = -h.fore;
                uv[i, j] = new Vector2(i * count, j);
            }
        g.Of(CityLooks.LampPanes).Painted(p, n, uv);
    }

    public static void Deck(Grown g, HullForm h, float from, float to, Func<float, float> level, float inset = 0.06f, float step = 1.6f, HulkGap? gap = null, float plank = HullPaint.DeckPlank)
    {
        var s = HulkShapes.Stations(h, from, to, step, null);
        if (gap is { } cut)
        {
            foreach (float e in new[] { cut.s0, cut.s1 })
                if (e > from + 0.01f && e < to - 0.01f) s.Add(e);
            s.Sort();
        }
        int across = gap == null ? 2 : 4;
        float X(int i, int c)
        {
            float w = Mathf.Max(0.005f, h.Wide(s[i], level(s[i])) - inset);
            return c == 0 ? -w : c == across - 1 ? w : Mathf.Clamp(c == 1 ? gap.Value.a0 : gap.Value.a1, -w, w);
        }
        var p = new Vector3[s.Count, across];
        var n = new Vector3[s.Count, across];
        var uv = new Vector2[s.Count, across];
        for (int i = 0; i < s.Count; i++)
            for (int c = 0; c < across; c++)
            {
                float x = X(i, c);
                p[i, c] = h.On(s[i], level(s[i]), x);
                n[i, c] = h.up;
                uv[i, c] = new Vector2((s[i] + Start(h)) / HullPaint.DeckLong, x / plank / HullPaint.DeckRows + 0.5f);
            }
        g.Of(CityLooks.DeckSkin).Painted(p, n, uv, (i, c) => gap is { } hole && c == 1 && (s[i] + s[i + 1]) * 0.5f > hole.s0 && (s[i] + s[i + 1]) * 0.5f < hole.s1);
    }

    public static void Lining(Grown g, HullForm h, float from, float to, Func<float, float> low, Func<float, float> high, float inward, IReadOnlyList<HullHole> holes = null, float step = 1.6f, string look = CityLooks.DeckSkin)
    {
        var s = HulkShapes.Stations(h, from, to, step, holes);
        int rows = Mathf.Clamp(Mathf.CeilToInt(s.Max(o => high(o) - low(o)) / LiningEvery), 1, 5);
        foreach (float hand in new[] { -1f, 1f })
        {
            var p = new Vector3[s.Count, rows + 1];
            var n = new Vector3[s.Count, rows + 1];
            var uv = new Vector2[s.Count, rows + 1];
            for (int i = 0; i < s.Count; i++)
                for (int j = 0; j <= rows; j++)
                {
                    float y = Mathf.Lerp(low(s[i]), high(s[i]), j / (float)rows);
                    p[i, j] = h.Skin(s[i], y, hand, -inward);
                    n[i, j] = -h.Out(s[i], y, hand);
                    float along = h.Along(s[i]) + Start(h) + 2f * hand, up = y - low(s[i]);
                    uv[i, j] = look == CityLooks.DeckSkin ? new Vector2(along / HullPaint.DeckLong, (up / HullPaint.DeckPlank + 3f) / HullPaint.DeckRows) : new Vector2(HullPaint.Along(along), HullPaint.Up(9f + up / HullPaint.Strake));
                }
            g.Of(look).Painted(p, n, uv, (i, j) =>
            {
                float mid = (s[i] + s[i + 1]) * 0.5f;
                return Open(holes, hand, mid, Mathf.Lerp(low(mid), high(mid), (j + 0.5f) / rows));
            });
        }
    }
}
