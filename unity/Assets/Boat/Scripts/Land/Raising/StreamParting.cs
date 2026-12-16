using System.Collections.Generic;
using UnityEngine;

// The stream parting round its stones (experiment #1152, -stream-parts): each stone in the forest island's stream as a place on the stream's ribbon (along it and across it, in metres, as the ribbon's own uv), and from them a small map over the ribbon of how the water bends round them (the across offset of a flow past a round post), the white cushion heaped on each stone's upstream face, the V of foam trailing off its sides and the dark slack water in its lee.
public static class StreamParting
{
    public struct Stone
    {
        public float along, across, radius;
    }

    public const float Texel = 0.1f, Cushion = 0.18f, VOpens = 0.35f, VFades = 4f, LeeLong = 3f, Reach = 4f;
    public const int Across = 40;

    public static List<Stone> OnTheRibbon(IList<Vector2> line, IEnumerable<(Vector2 at, float radius)> stones, float halfWide)
    {
        var on = new List<Stone>();
        foreach (var (at, radius) in stones)
        {
            float best = float.MaxValue, bestAlong = 0f, bestAcross = 0f, along = 0f;
            for (int k = 1; k < line.Count; k++)
            {
                var a = line[k - 1];
                var b = line[k];
                var ab = b - a;
                float length = ab.magnitude;
                if (length < 1e-4f) continue;
                var down = ab / length;
                float t = Mathf.Clamp(Vector2.Dot(at - a, down), 0f, length);
                var near = a + down * t;
                float d = (at - near).sqrMagnitude;
                if (d < best)
                {
                    best = d;
                    bestAlong = along + t;
                    bestAcross = Vector2.Dot(at - near, new Vector2(-down.y, down.x));
                }
                along += length;
            }
            if (Mathf.Abs(bestAcross) < halfWide) on.Add(new Stone { along = bestAlong, across = bestAcross, radius = radius });
        }
        on.Sort((x, y) => x.along.CompareTo(y.along));
        return on;
    }

    public const string Flag = "-stream-parts";

    public static bool On = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), Flag) >= 0;

    public static Texture2D Map(IList<Stone> stones, float length, float halfWide)
    {
        int rows = Mathf.Clamp(Mathf.CeilToInt(length / Texel), 2, 16384);
        var map = new Texture2D(Across, rows, TextureFormat.RGBAHalf, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave, name = "Stream parting" };
        var texels = new Color[Across * rows];
        int first = 0;
        var near = new List<Stone>();
        for (int y = 0; y < rows; y++)
        {
            float along = (y + 0.5f) * length / rows;
            near.Clear();
            while (first < stones.Count && stones[first].along < along - Reach * 2f) first++;
            for (int k = first; k < stones.Count && stones[k].along < along + Reach; k++) near.Add(stones[k]);
            for (int x = 0; x < Across; x++)
            {
                float across = ((x + 0.5f) / Across * 2f - 1f) * halfWide;
                var v = near.Count > 0 ? At(near, along, across) : Vector4.zero;
                texels[y * Across + x] = new Color(v.x, v.y, v.z, v.w);
            }
        }
        map.SetPixels(texels);
        map.Apply(false, true);
        return map;
    }

    public static float Step(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / Mathf.Max(to - from, 1e-5f));
        return t * t * (3f - 2f * t);
    }

    public static Vector4 At(IList<Stone> stones, float along, float across)
    {
        float bend = 0f, cushion = 0f, vee = 0f, lee = 0f;
        foreach (var s in stones)
        {
            float da = along - s.along;
            if (da < -Reach || da > Reach * 2f) continue;
            float dc = across - s.across;
            float r = s.radius;
            float d2 = da * da + dc * dc;
            float d = Mathf.Sqrt(d2);
            if (d < r * 0.9f) continue;
            bend += -dc * r * r / Mathf.Max(d2, r * r) * Mathf.Exp(-Mathf.Max(da, 0f) / (LeeLong * r + 1f));
            float face = Mathf.Clamp01(-da / Mathf.Max(d, 1e-4f));
            cushion = Mathf.Max(cushion, Mathf.Exp(-Mathf.Max(d - r, 0f) / Cushion) * face);
            if (da > 0f)
            {
                float edge = r + VOpens * da;
                float off = Mathf.Abs(Mathf.Abs(dc) - edge);
                vee = Mathf.Max(vee, Mathf.Exp(-off / (0.06f + 0.04f * da)) * Mathf.Exp(-da / VFades));
                lee = Mathf.Max(lee, Mathf.Exp(-da / (LeeLong * r)) * (1f - Step(0.6f * r, r + 0.15f * da, Mathf.Abs(dc))));
            }
        }
        return new Vector4(bend, cushion, vee, lee);
    }
}
