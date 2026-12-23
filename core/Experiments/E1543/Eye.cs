// What an eye sees of an island (#1543): a picture from a point over the sea or on a ridge, the ground met column by column from near to far, lit by a low sun from one side, green on gentle ground and rock on steep, hazed with distance; no trees.
using System;
using UnityEngine;

public static class Eye
{
    public static Picture See(Func<Vector2, float> ground, Vector2 from, float up, float bearing, float pitch, float fov, int w, int hh, float far, float finest)
    {
        var pic = new Picture(w, hh);
        float focal = w * 0.5f / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad), horizon = hh * 0.5f + focal * Mathf.Tan(pitch * Mathf.Deg2Rad);
        for (int y = 0; y < hh; y++)
            for (int x = 0; x < w; x++)
            {
                float t = Mathf.Clamp01((horizon - y) / hh);
                pic.Set(x, y, Mathf.Lerp(0.82f, 0.5f, t), Mathf.Lerp(0.88f, 0.68f, t), Mathf.Lerp(0.93f, 0.88f, t));
            }
        var ahead = IslandShape.Compass(bearing);
        var side = new Vector2(ahead.y, -ahead.x);
        var sunWay = (side * -0.8f + ahead * -0.45f).normalized;
        var sun = new Vector3(sunWay.x, 0.55f, sunWay.y).normalized;
        LowWork.For(0, w, px =>
        {
            var way = ahead + side * ((px + 0.5f - w * 0.5f) / focal);
            int top = hh;
            for (float d = finest * 2f; d < far && top > 0;)
            {
                var p = from + way * d;
                float h = Mathf.Max(ground(p), 0f);
                int sy = (int)(horizon - (h - up) / d * focal);
                if (sy < top)
                {
                    float e = Mathf.Max(finest, d / focal);
                    Color c;
                    if (h <= 0f) c = new Color(0.16f, 0.3f, 0.42f);
                    else
                    {
                        float gx = ground(p + new Vector2(e, 0f)) - ground(p - new Vector2(e, 0f)), gy = ground(p + new Vector2(0f, e)) - ground(p - new Vector2(0f, e));
                        var n = new Vector3(-gx / (2f * e), 1f, -gy / (2f * e));
                        float slope = Mathf.Sqrt(n.x * n.x + n.z * n.z);
                        float light = 0.3f + 0.95f * Mathf.Clamp01(Vector3.Dot(n.normalized, sun));
                        c = Color.Lerp(new Color(0.34f, 0.48f, 0.24f), new Color(0.5f, 0.44f, 0.38f), Mathf.Clamp01((slope - 0.8f) / 0.5f)) * light;
                        if (h < 1.5f) c = new Color(0.85f, 0.78f, 0.6f) * light;
                    }
                    c = Color.Lerp(c, new Color(0.78f, 0.85f, 0.91f), 1f - Mathf.Exp(-d / 9000f));
                    for (int y = Mathf.Max(sy, 0); y < top; y++) pic.Set(px, y, c.r, c.g, c.b);
                    top = Mathf.Max(sy, 0);
                }
                d += Mathf.Max(finest * 0.5f, d / 900f);
            }
        });
        return pic;
    }
}
