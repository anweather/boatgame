using System;
using System.Collections.Generic;
using UnityEngine;

// The one small map of a place's trodden ground, four bytes a cell, read filtered by Shaders/TroddenGround.hlsl: r how trodden (0 nobody walks, 1 smooth and bare), g its tone (the middle plain, darker toward soot and mud, paler toward ash, scales and blown sand), b how thick the fine litter lies (chips, straw, scales: the tone says which), a how hollow it is (where water stands, a keel's or a barrow's groove; past Damp it never dries).
public sealed class TroddenMap
{
    public const float Finest = 0.125f, Beyond = 5f, Plain = 0.5f, Damp = 0.72f, Bend = 0.32f, Strayed = 5f, Yard = 1.35f, YardWear = 0.7f;
    public const int MostCells = 768;

    public Vector2 corner;
    public float texel;
    public int wide, deep;
    public byte[] rgba;
    float[] tread, tone, litter, hollow;
    int seed;
    List<(int i0, int i1, int j0, int j1, Action<int, Vector2> cell)> laid;

    public Vector4 Rect => new(corner.x, corner.y, 1f / (texel * wide), 1f / (texel * deep));

    public Color At(Vector2 p)
    {
        int i = Mathf.FloorToInt((p.x - corner.x) / texel), j = Mathf.FloorToInt((p.y - corner.y) / texel);
        if (i < 0 || j < 0 || i >= wide || j >= deep) return new Color(0f, Plain, 0f, 0f);
        int k = (j * wide + i) * 4;
        return new Color(rgba[k] / 255f, rgba[k + 1] / 255f, rgba[k + 2] / 255f, rgba[k + 3] / 255f);
    }

    public static TroddenMap Of(TroddenSite site)
    {
        if (site == null || site.marks.Count + site.ways.Count == 0) return null;
        Vector2 lo = Vector2.one * float.MaxValue, hi = Vector2.one * float.MinValue;
        void Grow(Vector2 p, float r)
        {
            lo = Vector2.Min(lo, p - Vector2.one * r);
            hi = Vector2.Max(hi, p + Vector2.one * r);
        }
        foreach (var m in site.marks) Grow(m.at, Mathf.Max(m.half.x, m.half.y) + Beyond);
        foreach (var w in site.walls) Grow(w.from, 2f);
        if (site.marks.Count + site.walls.Count == 0)
            foreach (var w in site.ways)
                foreach (var p in w.line) Grow(p, w.half + 2f);
        float across = Mathf.Max(hi.x - lo.x, hi.y - lo.y), texel = Mathf.Max(Finest, across / site.most);
        var map = new TroddenMap { corner = lo, texel = texel, wide = Mathf.CeilToInt((hi.x - lo.x) / texel), deep = Mathf.CeilToInt((hi.y - lo.y) / texel), seed = site.seed };
        map.wide = Mathf.Clamp(map.wide, 1, site.most);
        map.deep = Mathf.Clamp(map.deep, 1, site.most);
        map.Make(site);
        return map;
    }

    void Make(TroddenSite site)
    {
        int n = wide * deep;
        tread = new float[n];
        tone = new float[n];
        litter = new float[n];
        hollow = new float[n];
        laid = new List<(int, int, int, int, Action<int, Vector2>)>();
        foreach (var w in site.ways) Way(w);
        foreach (var w in site.walls) Wall(w, site.windFrom);
        foreach (var m in site.marks) Mark(m);
        rgba = new byte[n * 4];
        LowWork.For(0, deep, j =>
        {
            foreach (var (i0, i1, j0, j1, cell) in laid)
                if (j >= j0 && j <= j1)
                    for (int i = i0; i <= i1; i++) cell(j * wide + i, corner + new Vector2((i + 0.5f) * texel, (j + 0.5f) * texel));
            for (int i = 0; i < wide; i++)
            {
                int k = j * wide + i;
                float edge = Mathf.Clamp01(Mathf.Min(Mathf.Min(i, wide - 1 - i), Mathf.Min(j, deep - 1 - j)) / 6f);
                rgba[k * 4] = Byte(tread[k] * edge);
                rgba[k * 4 + 1] = Byte(Plain + 0.5f * Mathf.Clamp(tone[k], -1f, 1f) * edge);
                rgba[k * 4 + 2] = Byte(Mathf.Min(litter[k], site.litterMost) * edge);
                rgba[k * 4 + 3] = Byte(hollow[k] * edge);
            }
        });
        laid = null;
        tread = tone = litter = hollow = null;
    }

    static byte Byte(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    static float Fall(float d, float whole, float gone) => 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(whole, gone, d));

    float Noise(Vector2 p, float size, int salt)
    {
        float x = p.x / size, y = p.y / size;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float u = x - i, v = y - j;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        float A(int a, int b) => Seeded.Unit(seed + salt, i + a, j + b);
        return Mathf.Lerp(Mathf.Lerp(A(0, 0), A(1, 0), u), Mathf.Lerp(A(0, 1), A(1, 1), u), v) * 2f - 1f;
    }

    void Each(Vector2 lo, Vector2 hi, Action<int, Vector2> cell)
    {
        int i0 = Mathf.Max(0, Mathf.FloorToInt((lo.x - corner.x) / texel)), i1 = Mathf.Min(wide - 1, Mathf.CeilToInt((hi.x - corner.x) / texel));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((lo.y - corner.y) / texel)), j1 = Mathf.Min(deep - 1, Mathf.CeilToInt((hi.y - corner.y) / texel));
        laid.Add((i0, i1, j0, j1, cell));
    }

    static float Off(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
        return (a + ab * t - p).magnitude;
    }

    static bool Further(Vector2 p, Vector2 a, Vector2 b, float square)
    {
        float abx = b.x - a.x, aby = b.y - a.y, x = p.x - a.x, y = p.y - a.y, t = (x * abx + y * aby) / Mathf.Max(abx * abx + aby * aby, 1e-6f);
        t = t < 0f ? 0f : t > 1f ? 1f : t;
        x -= abx * t;
        y -= aby * t;
        return x * x + y * y > square;
    }

    public Vector2 Bent(Vector2 p) => p + new Vector2(Noise(p, 4.3f, 11), Noise(p, 4.3f, 12)) * Bend;

    public const float StreetFull = 0.8f, StreetGone = 1.22f, StreetStrays = 1.1f, RutOf = 0.7f;

    void Way(TroddenWay w)
    {
        if (w.street)
        {
            Street(w);
            return;
        }
        float reach = w.half + Strayed, wear = w.half > Yard ? YardWear * w.wear : w.wear;
        float past = Mathf.Max(reach, 1.6f * w.half + 0.4f) + Bend * 1.5f;
        for (int k = 1; k < w.line.Length; k++)
        {
            Vector2 a = w.line[k - 1], b = w.line[k];
            Each(Vector2.Min(a, b) - Vector2.one * (reach + Bend * 2f), Vector2.Max(a, b) + Vector2.one * (reach + Bend * 2f), (c, p) =>
            {
                if (Further(p, a, b, past * past)) return;
                float d = Off(Bent(p), a, b), half = w.half * (1f + 0.22f * Noise(p, 2.7f, 13));
                if (d < reach) tread[c] = Mathf.Max(tread[c], wear * 0.36f * Fall(d, w.half, reach) * (1f + 0.35f * Noise(p, 1.9f, 15)));
                tread[c] = Mathf.Max(tread[c], wear * Fall(d, half * 0.45f, half * 1.3f + 0.35f));
                hollow[c] = Mathf.Max(hollow[c], 0.46f * wear * Fall(d, 0f, half * 0.9f) * Mathf.Clamp01(0.55f + 0.9f * Noise(p, 1.5f, 14)));
                if (w.barrow) hollow[c] = Mathf.Max(hollow[c], 0.6f * Fall(d, 0.05f, 0.17f));
            });
        }
    }

    public const float GrowsEvery = 9f, GrowsFrom = 0.3f, GrowsTo = 0.7f;
    const int GrowsSalt = 7717;

    public static float Grown(Vector2 p, float least)
    {
        if (least >= 1f) return 1f;
        Vector2 q = p / GrowsEvery;
        int i = Mathf.FloorToInt(q.x), j = Mathf.FloorToInt(q.y);
        float u = Mathf.SmoothStep(0f, 1f, q.x - i), v = Mathf.SmoothStep(0f, 1f, q.y - j);
        float open = Mathf.Lerp(Mathf.Lerp(Seeded.Unit(GrowsSalt, i, j), Seeded.Unit(GrowsSalt, i + 1, j), u), Mathf.Lerp(Seeded.Unit(GrowsSalt, i, j + 1), Seeded.Unit(GrowsSalt, i + 1, j + 1), u), v);
        return Mathf.Lerp(least, Mathf.Lerp(least, 1f, 0.6f), Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(GrowsFrom, GrowsTo, open)));
    }

    void Street(TroddenWay w)
    {
        float reach = w.half * StreetGone + StreetStrays + Bend;
        for (int k = 1; k < w.line.Length; k++)
        {
            Vector2 a = w.line[k - 1], b = w.line[k];
            Each(Vector2.Min(a, b) - Vector2.one * reach, Vector2.Max(a, b) + Vector2.one * reach, (c, p) =>
            {
                if (Further(p, a, b, reach * reach)) return;
                float d = Off(Bent(p), a, b);
                if (w.barrow)
                {
                    float round = Mathf.Max(0.17f, texel * 0.9f), rut = Fall(d, round * 0.3f, round * 1.5f) * Mathf.Clamp01(0.75f + 0.8f * Noise(p, 6.5f, 16));
                    hollow[c] = Mathf.Max(hollow[c], RutOf * rut);
                    tread[c] = Mathf.Max(tread[c], w.wear * rut);
                    tone[c] = Mathf.Lerp(tone[c], -0.34f, rut);
                    return;
                }
                float edge = 0.5f * Noise(p, 3.4f, 13) + 0.25f * Noise(p, 1.2f, 17), half = w.half * Grown(p, w.least), bare = Fall(d, half * StreetFull + edge, half * StreetGone + 0.3f + edge);
                tread[c] = Mathf.Max(tread[c], w.wear * bare * (0.84f + 0.16f * Noise(p, 5.2f, 18)));
                hollow[c] = Mathf.Max(hollow[c], 0.5f * bare * Mathf.Clamp01(0.15f + 0.95f * Noise(p, 2.6f, 14)));
                litter[c] = Mathf.Max(litter[c], 0.22f * bare * Mathf.Clamp01(Noise(p, 2.1f, 19)));
            });
        }
    }

    void Wall(TroddenWall w, Vector2 windFrom)
    {
        float reach = w.house ? 1.1f : 0.7f, sheltered = Mathf.Max(0f, Vector2.Dot(w.outward, windFrom.normalized));
        Each(Vector2.Min(w.from, w.to) - Vector2.one * reach, Vector2.Max(w.from, w.to) + Vector2.one * reach, (c, p) =>
        {
            float out_ = Vector2.Dot(p - w.from, w.outward);
            if (out_ < -0.15f) return;
            float d = Off(p, w.from, w.to), foot = Fall(d, 0.12f, 0.45f + 0.15f * Noise(p, 0.9f, 21));
            tread[c] *= 1f - 0.75f * foot;
            litter[c] = Mathf.Max(litter[c], 0.3f * foot);
            tone[c] += foot * (sheltered > 0.3f ? 0.45f * sheltered : -0.16f);
            if (w.house) hollow[c] = Mathf.Max(hollow[c], 0.34f * Fall(Mathf.Abs(d - 0.62f), 0.04f, 0.15f) * (0.7f + 0.6f * Noise(p, 0.6f, 22)));
        });
    }

    void Mark(TroddenMark m)
    {
        float most = Mathf.Max(m.half.x, m.half.y) + Beyond;
        Each(m.at - Vector2.one * most, m.at + Vector2.one * most, (c, p) =>
        {
            var l = m.Local(p);
            float ragged = Noise(p, 1.1f, 31), fine = Noise(p, 0.42f, 32), d = m.Outside(l) + 0.28f * ragged + 0.1f * fine;
            void Tread(float whole, float gone, float much = 1f) => tread[c] = Mathf.Max(tread[c], much * Fall(d, whole, gone));
            void Toned(float share, float to) => tone[c] = Mathf.Lerp(tone[c], to, Mathf.Clamp01(share));
            void Litter(float share) => litter[c] = Mathf.Max(litter[c], Mathf.Clamp01(share));
            void Hollow(float share) => hollow[c] = Mathf.Max(hollow[c], share);
            switch (m.work)
            {
                case TroddenWork.Door:
                    Tread(0.5f, 1.5f);
                    Hollow(0.55f * Fall(new Vector2(l.x, (l.y - 0.45f) * 1.6f).magnitude, 0.1f, 0.55f));
                    break;
                case TroddenWork.Spill:
                    float fan = Fall(Mathf.Abs(l.x) - 0.18f - 0.32f * Mathf.Max(0f, l.y), 0f, 0.25f) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.1f, 0.5f, l.y)) * Fall(l.y + 0.4f * fine, 1.3f, 2.5f);
                    Toned(0.8f * fan, -0.42f);
                    Hollow(0.8f * fan * (0.8f + 0.35f * fine));
                    break;
                case TroddenWork.Well:
                    Tread(1.4f, 3.1f);
                    float mud = Fall(d, 0.6f, 2.1f), run = Fall(Mathf.Abs(l.x + 0.3f * Noise(p, 1.4f, 33)), 0.08f, 0.32f) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.4f, l.y)) * Fall(l.y - m.half.y, 3f, 4.8f);
                    float wet = Mathf.Max(mud * (0.72f + 0.35f * ragged), run);
                    Toned(0.95f * wet, -0.62f);
                    Hollow(0.95f * wet);
                    break;
                case TroddenWork.Puddle:
                    float pool = Fall(d, -0.12f, 0.16f), wetted = Fall(d, 0f, 0.7f);
                    Tread(0.1f, 0.8f);
                    Toned(0.9f * wetted, -0.55f);
                    Hollow(0.45f * wetted + 0.55f * pool);
                    litter[c] *= 1f - pool;
                    break;
                case TroddenWork.Fire:
                    Tread(1.8f, 3.4f);
                    Toned(Fall(d, 1.3f, 3.1f) * (0.75f + 0.8f * ragged), -0.42f);
                    Toned(Fall(d, 0.7f, 2.3f) * Mathf.Clamp01(1.6f * Noise(p, 0.8f, 38)), 0.7f);
                    Toned(Fall((l - new Vector2(m.half.x + 1f, 0.9f)).magnitude + 0.4f * ragged, 0.3f, 1.2f), 0.9f);
                    Toned(Fall(d + 0.35f * fine, 0.35f, 1.25f), -0.98f);
                    hollow[c] *= 1f - Fall(d, 0.6f, 1.6f);
                    Litter(0.5f * Fall(d, 0.6f, 2.2f));
                    break;
                case TroddenWork.Drips:
                    float line = Fall(Mathf.Abs(l.x + 0.45f * Noise(p, 3.7f, 39)), 0.05f, 0.34f) * Fall(Mathf.Abs(l.y) - m.half.y, -0.6f, 0.3f), spots = Mathf.Clamp01(0.35f + 1.4f * Noise(p, 0.33f, 40));
                    tread[c] = Mathf.Max(tread[c], 0.95f * line);
                    Toned(0.85f * line * spots, -0.5f);
                    break;
                case TroddenWork.Strewn:
                    float trail = Fall(Mathf.Abs(l.x + 0.6f * Noise(p, 3.1f, 41)), 0.1f, 0.75f) * Fall(Mathf.Abs(l.y) - m.half.y, -0.4f, 0.4f);
                    Litter(0.7f * trail * (0.7f + 0.6f * ragged));
                    break;
                case TroddenWork.Tar:
                    Tread(0.8f, 2f);
                    Toned(Fall(d, 0.2f, 1.1f) + 0.8f * Mathf.Clamp01((Noise(p, 0.35f, 34) - 0.45f) * 5f) * Fall(d, 0.8f, 2.1f), -0.95f);
                    break;
                case TroddenWork.Chop:
                    Tread(0.6f, 1.9f, 0.75f);
                    Litter(1.1f * Fall(d, 0.3f, 1.9f) * (0.8f + 0.4f * fine));
                    Toned(0.7f * Fall(d, 0.3f, 1.5f), 0.12f);
                    break;
                case TroddenWork.Straw:
                    Tread(0.4f, 1.5f, 0.6f);
                    Litter(1.05f * Fall(d, 0.2f, 2.3f) * (0.75f + 0.5f * ragged));
                    Toned(0.5f * Fall(d, 0.2f, 1.6f), 0.1f);
                    break;
                case TroddenWork.Peat:
                    Tread(0.4f, 1.5f, 0.75f);
                    Toned(0.9f * Fall(d, 0.15f, 1.2f), -0.6f);
                    Litter(0.7f * Fall(d, 0.2f, 1.4f));
                    break;
                case TroddenWork.Fish:
                case TroddenWork.Shells:
                    Tread(0.7f, 1.9f);
                    Toned(Fall(d, 0.2f, 1.3f) * (0.55f + 0.4f * fine), 0.5f);
                    Litter(0.95f * Fall(d, 0.3f, 1.6f));
                    break;
                case TroddenWork.Kelp:
                    Tread(0.6f, 1.8f);
                    Toned(0.8f * Fall(d, 0.1f, 1f) * (0.7f + 0.5f * fine), -0.45f);
                    Litter(0.5f * Fall(d, 0.2f, 1.3f));
                    break;
                case TroddenWork.Net:
                case TroddenWork.Loom:
                    Tread(0.6f, 1.7f, 0.95f);
                    Litter(0.35f * Fall(d, 0.2f, 1.2f));
                    break;
                case TroddenWork.Wash:
                    Tread(0.8f, 1.8f);
                    float drips = Fall(Mathf.Abs(l.x), 0.15f, 0.55f) * Fall(Mathf.Abs(l.y) - m.half.y, 0f, 0.4f);
                    Toned(0.6f * drips, -0.3f);
                    Hollow(0.66f * drips * (0.7f + 0.5f * fine));
                    break;
                case TroddenWork.Landing:
                    Tread(0.6f, 2.2f);
                    float keel = 0f;
                    for (int k = -1; k <= 1; k++) keel = Mathf.Max(keel, Fall(Mathf.Abs(l.x - 1.15f * k - 0.2f * Noise(new Vector2(l.y, k * 9f), 3f, 35)), 0.07f, 0.24f));
                    Hollow(0.62f * keel * Fall(Mathf.Abs(l.y) - m.half.y, 0f, 1.5f));
                    Toned(0.35f * keel, -0.35f);
                    break;
                case TroddenWork.Boat:
                    Tread(0.5f, 1.5f, 0.85f);
                    float slid = Fall(Mathf.Abs(l.x), 0.08f, 0.28f) * Fall(Mathf.Abs(l.y) - m.half.y, 0.8f, 2.8f);
                    Hollow(0.62f * slid);
                    Toned(0.4f * slid, -0.35f);
                    Litter(0.25f * Fall(d, 0.1f, 0.9f));
                    break;
                case TroddenWork.Pen:
                    Tread(0f, 1.2f, 0.85f);
                    Toned(0.75f * Fall(d, 0f, 0.8f) * (0.75f + 0.4f * ragged), -0.45f);
                    Hollow(Fall(d, 0f, 0.7f) * Mathf.Clamp01(0.5f + 0.5f * Noise(p, 0.38f, 36)) * 0.85f);
                    Litter(0.6f * Fall(d, 0f, 1f) * (0.6f + 0.6f * fine));
                    break;
                case TroddenWork.Fowl:
                    Tread(0.6f, 1.7f, 0.62f);
                    Hollow(Fall(d, 0.4f, 1.5f) * Mathf.Clamp01((Noise(p, 0.3f, 37) - 0.25f) * 1.6f) * 0.62f);
                    Litter(0.3f * Fall(d, 0.3f, 1.4f));
                    break;
                case TroddenWork.Stall:
                    Tread(1f, 2.2f);
                    Litter(0.4f * Fall(d, 0.4f, 1.6f) * (0.7f + 0.6f * fine));
                    break;
                case TroddenWork.Bench:
                    Tread(0.45f, 1.3f);
                    Hollow(0.52f * Fall(Mathf.Abs(Mathf.Abs(l.x) - m.half.x - 0.42f - 0.12f * ragged), 0.06f, 0.3f) * Fall(Mathf.Abs(l.y) - m.half.y, -0.3f, 0.1f) * Mathf.Clamp01(0.5f + 1.3f * Noise(p, 0.7f, 42)));
                    break;
                case TroddenWork.Swing:
                    Tread(0.3f, 1.4f);
                    Hollow(0.68f * Fall(new Vector2(l.x * 2.6f, l.y).magnitude, 0.3f, 1.25f));
                    break;
            }
        });
    }
}
