using System.Collections.Generic;
using UnityEngine;

// The outline a far tree's picture is drawn in (602, Land/TreePictures): a few levels up the picture, how far to each side the tree reaches there from any side, for each of the three spans of the eye's height the pictures are mixed in, so the card is laid over the tree and little else.
public static class TreeOutline
{
    public const int Levels = 6, Spans = 3;
    public static readonly float[] Ups = { 0f, 0.38397244f, 0.78539816f, 1.36135682f };

    const int Bands = 32, Round = 24, Tilts = 5;
    const float Nearer = 1.06f;

    public static Vector2[] Of(IReadOnlyList<Vector3> verts, float middle, float wide, float high)
    {
        var all = new Vector2[Spans * Levels];
        for (int span = 0; span < Spans; span++) Few(Reach(verts, middle, wide, high, span)).CopyTo(all, span * Levels);
        return all;
    }

    public static Vector2[] Uncut
    {
        get
        {
            var all = new Vector2[Spans * Levels];
            for (int k = 0; k < all.Length; k++) all[k] = new Vector2(1f, 2f * (k % Levels) / (Levels - 1f) - 1f);
            return all;
        }
    }

    static float[] Rings(IReadOnlyList<Vector3> verts, float middle, float high, float tall)
    {
        var rings = new float[Bands];
        for (int k = 0; k < Bands; k++) rings[k] = -1f;
        foreach (var v in verts)
        {
            int band = Mathf.Clamp(Mathf.FloorToInt((v.y - middle + high) / tall), 0, Bands - 1);
            rings[band] = Mathf.Max(rings[band], new Vector2(v.x, v.z).magnitude);
        }
        Joined(rings);
        return rings;
    }

    static float[] Reach(IReadOnlyList<Vector3> verts, float middle, float wide, float high, int span)
    {
        float tall = 2f * high / Bands;
        var rings = Rings(verts, middle, high, tall);
        var reach = new float[Bands];
        for (int tilt = 0; tilt < Tilts; tilt++)
        {
            float up = Mathf.Lerp(Ups[span], Ups[span + 1], tilt / (Tilts - 1f));
            for (int k = 0; k < Bands; k++)
                if (rings[k] >= 0f) Seen(reach, rings[k], k * tall - high, tall, wide, high, up);
        }
        return reach;
    }

    static void Seen(float[] reach, float ring, float foot, float tall, float wide, float high, float up)
    {
        float cos = Mathf.Cos(up), sin = Mathf.Sin(up), half = high * cos + wide * sin;
        for (int a = 0; a < Round; a++)
        {
            float round = a * 2f * Mathf.PI / Round, across = Mathf.Min(1f, Nearer * ring * Mathf.Abs(Mathf.Cos(round)) / wide), over = ring * Mathf.Sin(round) * sin;
            int from = Band((foot * cos + over) / half), to = Band(((foot + tall) * cos + over) / half);
            for (int b = from; b <= to; b++) reach[b] = Mathf.Max(reach[b], across);
        }
    }

    static int Band(float at) => Mathf.Clamp(Mathf.FloorToInt((at * 0.5f + 0.5f) * Bands), 0, Bands - 1);

    static void Joined(float[] rings)
    {
        int last = -1;
        for (int k = 0; k < Bands; k++)
        {
            if (rings[k] < 0f) continue;
            for (int b = last + 1; last >= 0 && b < k; b++) rings[b] = Mathf.Max(rings[last], rings[k]);
            last = k;
        }
    }

    static Vector2[] Few(float[] reach)
    {
        var levels = new List<Vector2>();
        for (int k = 0; k <= Bands; k++) levels.Add(new Vector2(Mathf.Max(reach[Mathf.Max(0, k - 1)], reach[Mathf.Min(Bands - 1, k)]), 2f * k / Bands - 1f));
        while (levels.Count > Levels)
        {
            int least = 1;
            float cost = float.MaxValue;
            for (int k = 1; k < levels.Count - 1; k++)
            {
                float adds = Adds(levels, k);
                if (adds < cost) (least, cost) = (k, adds);
            }
            float lift = Lift(levels, least);
            levels[least - 1] += new Vector2(lift, 0f);
            levels[least + 1] += new Vector2(lift, 0f);
            levels.RemoveAt(least);
        }
        for (int k = 0; k < levels.Count; k++) levels[k] = new Vector2(Mathf.Min(1f, levels[k].x), levels[k].y);
        return levels.ToArray();
    }

    static float Lift(List<Vector2> levels, int k)
    {
        Vector2 under = levels[k - 1], over = levels[k + 1];
        return Mathf.Max(0f, levels[k].x - Mathf.Lerp(under.x, over.x, (levels[k].y - under.y) / (over.y - under.y)));
    }

    static float Adds(List<Vector2> levels, int k)
    {
        float lift = Lift(levels, k), adds = 0f;
        Vector2 under = levels[k - 1], at = levels[k], over = levels[k + 1];
        adds += (under.x + over.x + 2f * lift) * (over.y - under.y) - (under.x + at.x) * (at.y - under.y) - (at.x + over.x) * (over.y - at.y);
        if (k > 1) adds += lift * (under.y - levels[k - 2].y);
        if (k + 2 < levels.Count) adds += lift * (levels[k + 2].y - over.y);
        return adds;
    }
}
