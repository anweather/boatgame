// An island's outline from the sea in the game's own pixels (#1274): from an eye 2 m over the water, 60 degrees tall over 1080 rows, the highest row of land over the sea's line in each column, the 2,000 km world's curve taken off; how alike two outlines are; and what an outline has to know it by.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class Outline
{
    public const float Eye = 2f, FieldOfView = 60f, Rows = 1080f, Radius = WorldShapes.NewGameKm * 1000f;
    public static readonly float Pixel = 2f * Mathf.Tan(FieldOfView * 0.5f * Mathf.Deg2Rad) / Rows;
    public static readonly float Dip = Mathf.Sqrt(2f * Eye / Radius), Horizon = Mathf.Sqrt(2f * Eye * Radius);

    public float[] tops;
    public float top, area;

    public int Width => tops.Length;

    public static float RowOver(float h, float d) => ((h - Eye - d * d / (2f * Radius)) / d + (d > Horizon ? Dip : (Eye + d * d / (2f * Radius)) / d)) / Pixel;

    public static Outline Of(Grid g, float distance, float bearing, bool curved = true)
    {
        var toEye = IslandShape.Compass(bearing);
        var side = new Vector2(toEye.y, -toEye.x);
        int wide = Mathf.CeilToInt(g.half * 1.5f / Mathf.Max(distance - g.half * 1.42f, distance * 0.2f) / Pixel) + 2;
        var cols = new float[wide * 2 + 1];
        int n = g.n;
        var xs = new float[n * n];
        var ys = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                float h = g.h[k];
                if (h <= 0f)
                {
                    ys[k] = -1f;
                    continue;
                }
                float x = -g.half + i * g.step, z = -g.half + j * g.step;
                float d = distance - (x * toEye.x + z * toEye.y);
                if (d < 50f)
                {
                    ys[k] = -1f;
                    continue;
                }
                xs[k] = (x * side.x + z * side.y) / d / Pixel;
                ys[k] = curved ? RowOver(h, d) : h / d / Pixel;
            }
        void Edge(int a, int b)
        {
            float ya = ys[a], yb = ys[b];
            if (ya < 0f && yb < 0f) return;
            Fill(xs[a], ya, xs[b], yb);
        }
        void Fill(float xa, float ya, float xb, float yb)
        {
            if (ya < 0f && yb < 0f) return;
            if (ya < 0f || yb < 0f)
            {
                int only = Mathf.RoundToInt(ya < 0f ? xb : xa) + wide;
                if (only >= 0 && only < cols.Length) cols[only] = Mathf.Max(cols[only], Mathf.Max(ya, yb));
                return;
            }
            if (xa > xb) (xa, xb, ya, yb) = (xb, xa, yb, ya);
            int from = Mathf.RoundToInt(xa), to = Mathf.RoundToInt(xb);
            for (int c = from; c <= to; c++)
            {
                float y = xb - xa < 1e-3f ? Mathf.Max(ya, yb) : Mathf.Lerp(ya, yb, Mathf.Clamp01((c - xa) / (xb - xa)));
                if (c + wide >= 0 && c + wide < cols.Length && y > cols[c + wide]) cols[c + wide] = y;
            }
        }
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                if (i + 1 < n) Edge(k, k + 1);
                if (j + 1 < n) Edge(k, k + n);
            }
        for (int t = 0; t < g.overTris.Count; t += 3)
            for (int e = 0; e < 3; e++)
            {
                Vector3 p = g.over[g.overTris[t + e]], q = g.over[g.overTris[t + (e + 1) % 3]];
                float dp = distance - (p.x * toEye.x + p.z * toEye.y), dq = distance - (q.x * toEye.x + q.z * toEye.y);
                Fill((p.x * side.x + p.z * side.y) / dp / Pixel, curved ? RowOver(p.y, dp) : p.y / dp / Pixel, (q.x * side.x + q.z * side.y) / dq / Pixel, curved ? RowOver(q.y, dq) : q.y / dq / Pixel);
            }
        return Trim(cols);
    }

    public const float Shown = 0.5f;

    static Outline Trim(float[] cols)
    {
        int a = 0, b = cols.Length - 1;
        while (a <= b && cols[a] < Shown) a++;
        while (b >= a && cols[b] < Shown) b--;
        var o = new Outline { tops = new float[Math.Max(0, b - a + 1)] };
        for (int k = 0; k < o.tops.Length; k++)
        {
            float v = cols[a + k];
            o.tops[k] = v;
            o.top = Mathf.Max(o.top, v);
            o.area += v;
        }
        return o;
    }

    public Outline Scaled(float by)
    {
        int w = Math.Max(1, Mathf.RoundToInt(tops.Length * by));
        var o = new Outline { tops = new float[w] };
        for (int k = 0; k < w; k++)
        {
            float from = k / by, to = Mathf.Min((k + 1) / by, tops.Length);
            float v = 0f;
            for (int c = (int)from; c < Mathf.Max(to, (int)from + 1) && c < tops.Length; c++) v = Mathf.Max(v, tops[c]);
            o.tops[k] = v * by;
            o.top = Mathf.Max(o.top, o.tops[k]);
            o.area += o.tops[k];
        }
        return o;
    }

    public const float NotSeen = 0.7f, WorstTenth = 0.9f, SizeForgiven = 0.25f, NarrowestSlide = 0.3f;

    static float Same(float[] a, float[] b, int shift)
    {
        int from = Math.Min(0, shift), to = Math.Max(a.Length, b.Length + shift);
        float off = 0f, all = 0f, tall = 0f;
        var apart = new float[to - from];
        for (int c = from; c < to; c++)
        {
            float x = c >= 0 && c < a.Length ? a[c] : 0f, y = c - shift >= 0 && c - shift < b.Length ? b[c - shift] : 0f;
            off += Mathf.Max(0f, Mathf.Abs(x - y) - NotSeen);
            all += Mathf.Max(x, y);
            tall = Mathf.Max(tall, Mathf.Max(x, y));
            apart[c - from] = Mathf.Max(0f, Mathf.Abs(x - y) - NotSeen);
        }
        if (all <= 0f) return 0f;
        System.Array.Sort(apart);
        return Mathf.Max(0f, (1f - off / all) * (1f - apart[(int)(apart.Length * WorstTenth)] / tall));
    }

    public static float Alike(Outline a, Outline b)
    {
        if (a.Width == 0 || b.Width == 0) return a.Width == b.Width ? 1f : 0f;
        float best = 0f;
        foreach (float by in new[] { 1f, 1f - SizeForgiven, 1f - SizeForgiven * 0.5f, 1f + SizeForgiven * 0.5f, 1f + SizeForgiven })
        {
            var s = by == 1f ? b : b.Scaled(by);
            int slack = Math.Max(1, (int)(Math.Max(a.Width, s.Width) * NarrowestSlide)), mid = (a.Width - s.Width) / 2, stride = Math.Max(1, slack / 8);
            int at = mid;
            float here = 0f;
            for (int d = -slack; d <= slack; d += stride)
            {
                float v = Same(a.tops, s.tops, mid + d);
                if (v <= here) continue;
                here = v;
                at = mid + d;
            }
            for (int d = -stride + 1; d < stride; d++) here = Mathf.Max(here, Same(a.tops, s.tops, at + d));
            best = Mathf.Max(best, here);
        }
        return best;
    }

    public const float StandsOutShare = 0.3f, StandsOutLeast = 1.5f;

    public Outline WhatStandsOut()
    {
        int half = Math.Max(1, (int)(Width * StandsOutShare * 0.5f));
        var low = new float[Width];
        for (int k = 0; k < Width; k++)
        {
            low[k] = k - half < 0 || k + half >= Width ? 0f : float.MaxValue;
            for (int c = Math.Max(0, k - half); c <= Math.Min(Width - 1, k + half); c++) low[k] = Mathf.Min(low[k], tops[c]);
        }
        var left = new float[Width];
        for (int k = 0; k < Width; k++)
        {
            float under = 0f;
            for (int c = Math.Max(0, k - half); c <= Math.Min(Width - 1, k + half); c++) under = Mathf.Max(under, low[c]);
            float slope = Mathf.Min(1f, Mathf.Min(k + 1, Width - k) / (float)half);
            left[k] = Mathf.Max(0f, tops[k] - Mathf.Max(under, top * slope * 0.5f));
        }
        return Trim(left);
    }

    public static float AlikeByWhatStandsOut(Outline a, Outline b)
    {
        Outline x = a.WhatStandsOut(), y = b.WhatStandsOut();
        bool plainA = x.top < StandsOutLeast, plainB = y.top < StandsOutLeast;
        return 0.5f * Alike(a, b) + 0.5f * (plainA || plainB ? (plainA == plainB ? 1f : 0f) : Alike(x, y));
    }
}
