using System;
using UnityEngine;

// The five pictures carved on the old shrine's panels (B154), the song's first verse read left to right: the village, the great storm's tower over it, the canoes leaving, the star they steered by, the island beyond; each as how deep the stone is cut at a place on the panel, drawn from grooves, discs and triangles.
public static class ShrinePictures
{
    public static float Relief(int picture, float u, float v)
    {
        var p = new Vector2(u * OldShrine.PanelWide, v * OldShrine.PanelHigh);
        float frame = Frame(p);
        float figure = picture switch
        {
            0 => Village(p),
            1 => Storm(p),
            2 => Leaving(p),
            3 => Star(p),
            _ => Beyond(p),
        };
        return Mathf.Max(frame, figure);
    }

    const float Stroke = 0.022f;

    static float Line(Vector2 p, Vector2 a, Vector2 b, float wide = Stroke)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
        float d = (p - (a + ab * t)).magnitude;
        return Groove(d, wide);
    }

    static float Groove(float d, float wide) => d > wide * 0.5f ? 0f : Mathf.Sqrt(1f - Mathf.Pow(d / (wide * 0.5f), 2f));

    static float Lines(Vector2 p, float wide, params Vector2[] pts)
    {
        float m = 0f;
        for (int i = 0; i + 1 < pts.Length; i++) m = Mathf.Max(m, Line(p, pts[i], pts[i + 1], wide));
        return m;
    }

    static float Disc(Vector2 p, Vector2 c, float r) => (p - c).magnitude < r ? 0.8f : 0f;

    static float Ring(Vector2 p, Vector2 c, float r, float wide = Stroke) => Groove(Mathf.Abs((p - c).magnitude - r), wide);

    static float Tri(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
    {
        float S(Vector2 x, Vector2 y, Vector2 z) => (x.x - z.x) * (y.y - z.y) - (y.x - z.x) * (x.y - z.y);
        float d1 = S(p, a, b), d2 = S(p, b, c), d3 = S(p, c, a);
        bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
        return neg && pos ? 0f : 0.8f;
    }

    static float Waves(Vector2 p, float y, float from, float to, float tall = 0.03f)
    {
        float m = 0f;
        for (float x = from; x < to - 0.01f; x += 0.09f)
        {
            var c = new Vector2(x + 0.045f, y);
            float d = (p - c).magnitude;
            if (p.y >= y) m = Mathf.Max(m, Groove(Mathf.Abs(d - 0.045f), Stroke * 0.8f) * (Mathf.Abs(p.x - c.x) <= 0.045f ? 1f : 0f));
        }
        return m * (tall > 0f ? 1f : 0f);
    }

    static float Frame(Vector2 p)
    {
        float inset = 0.045f;
        float dx = Mathf.Min(Mathf.Abs(p.x - inset), Mathf.Abs(p.x - (OldShrine.PanelWide - inset)));
        float dy = Mathf.Min(Mathf.Abs(p.y - inset), Mathf.Abs(p.y - (OldShrine.PanelHigh - inset)));
        bool inX = p.x > inset - Stroke && p.x < OldShrine.PanelWide - inset + Stroke, inY = p.y > inset - Stroke && p.y < OldShrine.PanelHigh - inset + Stroke;
        return Mathf.Max(inY ? Groove(dx, Stroke) : 0f, inX ? Groove(dy, Stroke) : 0f);
    }

    static float Hut(Vector2 p, float x, float y, float s)
    {
        float walls = Lines(p, Stroke, new Vector2(x - 0.06f * s, y), new Vector2(x - 0.06f * s, y + 0.08f * s), new Vector2(x + 0.06f * s, y + 0.08f * s), new Vector2(x + 0.06f * s, y));
        float roof = Tri(p, new Vector2(x - 0.09f * s, y + 0.08f * s), new Vector2(x + 0.09f * s, y + 0.08f * s), new Vector2(x, y + 0.17f * s));
        float door = Line(p, new Vector2(x, y), new Vector2(x, y + 0.04f * s));
        return Mathf.Max(walls, Mathf.Max(roof, door));
    }

    static float Person(Vector2 p, float x, float y, float s)
    {
        float head = Disc(p, new Vector2(x, y + 0.11f * s), 0.018f * s);
        float body = Line(p, new Vector2(x, y + 0.09f * s), new Vector2(x, y + 0.04f * s));
        float legs = Mathf.Max(Line(p, new Vector2(x, y + 0.04f * s), new Vector2(x - 0.02f * s, y)), Line(p, new Vector2(x, y + 0.04f * s), new Vector2(x + 0.02f * s, y)));
        float arms = Line(p, new Vector2(x - 0.03f * s, y + 0.06f * s), new Vector2(x + 0.03f * s, y + 0.08f * s));
        return Mathf.Max(Mathf.Max(head, body), Mathf.Max(legs, arms));
    }

    static float Palm(Vector2 p, float x, float y, float s)
    {
        var top = new Vector2(x + 0.04f * s, y + 0.24f * s);
        float trunk = Lines(p, Stroke, new Vector2(x, y), new Vector2(x + 0.025f * s, y + 0.12f * s), top);
        float fronds = 0f;
        foreach (var a in new[] { 20f, 70f, 110f, 160f, 200f, 340f })
        {
            float r = a * Mathf.Deg2Rad;
            fronds = Mathf.Max(fronds, Line(p, top, top + new Vector2(Mathf.Cos(r), Mathf.Sin(r) * 0.6f) * 0.08f * s));
        }
        return Mathf.Max(trunk, fronds);
    }

    static float Canoe(Vector2 p, float x, float y, float s, bool sail = true, int crew = 2)
    {
        float hull = Mathf.Max(Lines(p, Stroke * 1.2f, new Vector2(x - 0.11f * s, y + 0.035f * s), new Vector2(x - 0.07f * s, y), new Vector2(x + 0.07f * s, y), new Vector2(x + 0.12f * s, y + 0.04f * s)),
            Line(p, new Vector2(x - 0.11f * s, y + 0.035f * s), new Vector2(x + 0.12f * s, y + 0.04f * s)));
        float m = hull;
        if (sail)
        {
            m = Mathf.Max(m, Line(p, new Vector2(x, y + 0.035f * s), new Vector2(x, y + 0.2f * s)));
            m = Mathf.Max(m, Tri(p, new Vector2(x + 0.012f * s, y + 0.19f * s), new Vector2(x + 0.012f * s, y + 0.06f * s), new Vector2(x + 0.09f * s, y + 0.07f * s)));
        }
        for (int i = 0; i < crew; i++) m = Mathf.Max(m, Disc(p, new Vector2(x - 0.06f * s + i * 0.035f * s, y + 0.06f * s), 0.014f * s));
        return m;
    }

    static float StarShape(Vector2 p, Vector2 c, float r)
    {
        float m = Disc(p, c, r * 0.28f);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            float len = i % 2 == 0 ? r : r * 0.6f;
            m = Mathf.Max(m, Line(p, c, c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * len));
        }
        return m;
    }

    static float Village(Vector2 p)
    {
        float m = Waves(p, 0.1f, 0.08f, 0.82f);
        m = Mathf.Max(m, Waves(p, 0.17f, 0.12f, 0.78f));
        m = Mathf.Max(m, Line(p, new Vector2(0.08f, 0.26f), new Vector2(0.82f, 0.26f)));
        m = Mathf.Max(m, Hut(p, 0.24f, 0.27f, 1.2f));
        m = Mathf.Max(m, Hut(p, 0.47f, 0.27f, 1.5f));
        m = Mathf.Max(m, Hut(p, 0.69f, 0.27f, 1.1f));
        m = Mathf.Max(m, Palm(p, 0.12f, 0.27f, 1.6f));
        m = Mathf.Max(m, Palm(p, 0.78f, 0.27f, 1.3f));
        m = Mathf.Max(m, Person(p, 0.34f, 0.5f, 1.4f));
        m = Mathf.Max(m, Person(p, 0.58f, 0.5f, 1.2f));
        m = Mathf.Max(m, Mathf.Max(Disc(p, new Vector2(0.45f, 0.95f), 0.07f), Ring(p, new Vector2(0.45f, 0.95f), 0.11f)));
        return m;
    }

    static float Storm(Vector2 p)
    {
        float m = Waves(p, 0.09f, 0.08f, 0.82f);
        m = Mathf.Max(m, Line(p, new Vector2(0.08f, 0.17f), new Vector2(0.82f, 0.17f)));
        m = Mathf.Max(m, Hut(p, 0.2f, 0.18f, 0.9f));
        m = Mathf.Max(m, Hut(p, 0.36f, 0.18f, 0.8f));
        m = Mathf.Max(m, Palm(p, 0.72f, 0.18f, 0.9f));
        m = Mathf.Max(m, Lines(p, Stroke, new Vector2(0.38f, 0.42f), new Vector2(0.33f, 0.62f), new Vector2(0.36f, 0.82f), new Vector2(0.3f, 0.95f)));
        m = Mathf.Max(m, Lines(p, Stroke, new Vector2(0.6f, 0.42f), new Vector2(0.65f, 0.62f), new Vector2(0.61f, 0.82f), new Vector2(0.68f, 0.95f)));
        m = Mathf.Max(m, Lines(p, Stroke, new Vector2(0.38f, 0.42f), new Vector2(0.44f, 0.38f), new Vector2(0.52f, 0.4f), new Vector2(0.6f, 0.42f)));
        m = Mathf.Max(m, Tri(p, new Vector2(0.1f, 0.95f), new Vector2(0.84f, 0.95f), new Vector2(0.5f, 1.1f)));
        m = Mathf.Max(m, Lines(p, Stroke * 1.2f, new Vector2(0.5f, 0.42f), new Vector2(0.44f, 0.33f), new Vector2(0.5f, 0.31f), new Vector2(0.4f, 0.22f)));
        for (int i = 0; i < 5; i++) m = Mathf.Max(m, Line(p, new Vector2(0.12f + i * 0.04f, 0.88f - i * 0.1f), new Vector2(0.09f + i * 0.04f, 0.8f - i * 0.1f), Stroke * 0.8f));
        for (int i = 0; i < 4; i++) m = Mathf.Max(m, Line(p, new Vector2(0.75f + (i % 2) * 0.04f, 0.88f - i * 0.12f), new Vector2(0.72f + (i % 2) * 0.04f, 0.8f - i * 0.12f), Stroke * 0.8f));
        return m;
    }

    static float Leaving(Vector2 p)
    {
        float m = Waves(p, 0.12f, 0.08f, 0.82f);
        m = Mathf.Max(m, Waves(p, 0.36f, 0.3f, 0.82f));
        m = Mathf.Max(m, Lines(p, Stroke, new Vector2(0.06f, 0.5f), new Vector2(0.14f, 0.52f), new Vector2(0.22f, 0.48f)));
        m = Mathf.Max(m, Hut(p, 0.12f, 0.52f, 0.7f));
        m = Mathf.Max(m, Canoe(p, 0.42f, 0.2f, 1.6f));
        m = Mathf.Max(m, Canoe(p, 0.6f, 0.45f, 1.3f));
        m = Mathf.Max(m, Canoe(p, 0.36f, 0.62f, 1.1f));
        for (int i = 0; i < 3; i++) m = Mathf.Max(m, Line(p, new Vector2(0.15f + i * 0.05f, 0.25f - i * 0.02f), new Vector2(0.22f + i * 0.05f, 0.26f - i * 0.02f), Stroke * 0.7f));
        foreach (var (bx, by, bs) in new[] { (0.62f, 0.92f, 1f), (0.73f, 0.97f, 0.8f), (0.68f, 0.84f, 0.7f) })
            m = Mathf.Max(m, Lines(p, Stroke * 0.9f, new Vector2(bx - 0.04f * bs, by + 0.02f * bs), new Vector2(bx, by), new Vector2(bx + 0.04f * bs, by + 0.02f * bs)));
        return m;
    }

    static float Star(Vector2 p)
    {
        float m = StarShape(p, new Vector2(0.45f, 0.93f), 0.16f);
        m = Mathf.Max(m, Disc(p, new Vector2(0.16f, 1.05f), 0.018f));
        m = Mathf.Max(m, Disc(p, new Vector2(0.75f, 1.02f), 0.018f));
        m = Mathf.Max(m, Disc(p, new Vector2(0.2f, 0.78f), 0.014f));
        m = Mathf.Max(m, Disc(p, new Vector2(0.72f, 0.74f), 0.014f));
        for (int i = 0; i < 6; i++) m = Mathf.Max(m, Disc(p, new Vector2(0.45f - i * 0.012f, 0.68f - i * 0.075f), 0.016f));
        m = Mathf.Max(m, Canoe(p, 0.38f, 0.17f, 1.5f));
        m = Mathf.Max(m, Waves(p, 0.11f, 0.08f, 0.82f));
        return m;
    }

    static float Beyond(Vector2 p)
    {
        float m = Waves(p, 0.1f, 0.08f, 0.82f);
        m = Mathf.Max(m, Waves(p, 0.2f, 0.08f, 0.82f));
        float hill = (p - new Vector2(0.55f, 0.24f)).magnitude;
        if (p.y >= 0.24f) m = Mathf.Max(m, Groove(Mathf.Abs(hill - 0.3f), Stroke * 1.2f));
        for (int i = 0; i < 4; i++)
        {
            float x = 0.38f + i * 0.09f, y = 0.24f + Mathf.Sqrt(Mathf.Max(0f, 0.09f - Mathf.Pow(x - 0.55f, 2f))) - 0.02f;
            m = Mathf.Max(m, Tri(p, new Vector2(x - 0.04f, y), new Vector2(x + 0.04f, y), new Vector2(x, y + 0.14f)));
        }
        m = Mathf.Max(m, Lines(p, Stroke, new Vector2(0.67f, 0.48f), new Vector2(0.67f, 0.3f)));
        m = Mathf.Max(m, StarShape(p, new Vector2(0.55f, 0.98f), 0.07f));
        m = Mathf.Max(m, Canoe(p, 0.18f, 0.14f, 1.2f));
        return m;
    }
}
