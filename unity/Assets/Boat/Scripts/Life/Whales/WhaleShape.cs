using System.Collections.Generic;
using UnityEngine;

// A great whale's body from numbers (#1502), a grown one of 15 m: a row of rings from her nose to the root of her tail, each as wide, as high over the backbone and as deep under it as the row says, the guard before her blowhole and the low fin on her back raised out of them; two long flippers, two flukes with a notch between and an eye a side. A point is said as x right, y over the backbone, z metres back from the nose, and Whale.shader hangs it on the backbone's joints (WhalePose); a flipper's points are out from its own shoulder. The uv says which part it is and how far out along it. The same triangles in every pose.
public sealed class WhaleShape
{
    public enum Part { Body, FlipperLeft, FlipperRight, Flukes, Eye }

    public const float ShoulderAt = 4.85f, ShoulderOut = 1.3f, ShoulderHigh = -0.62f, FlipperLong = 4.7f, FlukeHalf = 2.45f, FlukesFrom = 13.55f, EyeAt = 3.45f, EyeHigh = -0.3f;

    static readonly float[,] rows =
    {
        { 0f, 0.04f, -0.06f, -0.12f }, { 0.12f, 0.3f, 0.04f, -0.34f }, { 0.4f, 0.55f, 0.13f, -0.56f }, { 1f, 0.82f, 0.27f, -0.84f }, { 1.8f, 1.01f, 0.45f, -1.06f }, { 2.6f, 1.14f, 0.68f, -1.24f },
        { 3.5f, 1.25f, 0.88f, -1.38f }, { 4.6f, 1.38f, 1.1f, -1.48f }, { 6f, 1.45f, 1.3f, -1.46f }, { 7.4f, 1.38f, 1.33f, -1.3f }, { 8.8f, 1.17f, 1.22f, -1.06f }, { 10f, 0.93f, 1.06f, -0.84f },
        { 11.2f, 0.65f, 0.84f, -0.64f }, { 12.3f, 0.41f, 0.6f, -0.48f }, { 13.2f, 0.25f, 0.38f, -0.33f }, { 14f, 0.15f, 0.2f, -0.19f }, { 14.6f, 0.05f, 0.06f, -0.06f },
    };

    public readonly List<Vector3> points = new(), normals = new();
    public readonly List<Vector2> parts = new();
    public readonly List<int> tris = new();

    public static (float wide, float top, float under) Ring(float s)
    {
        int last = rows.GetLength(0) - 1, i = 0;
        s = Mathf.Clamp(s, 0f, rows[last, 0]);
        while (i < last - 1 && s > rows[i + 1, 0]) i++;
        float wide = rows[i + 1, 0] - rows[i, 0], u = (s - rows[i, 0]) / wide;
        float Of(int c)
        {
            float Slope(int k) => k == 0 ? (rows[1, c] - rows[0, c]) / (rows[1, 0] - rows[0, 0]) : k == last ? (rows[last, c] - rows[last - 1, c]) / (rows[last, 0] - rows[last - 1, 0]) : (rows[k + 1, c] - rows[k - 1, c]) / (rows[k + 1, 0] - rows[k - 1, 0]);
            float u2 = u * u, u3 = u2 * u;
            return rows[i, c] * (2f * u3 - 3f * u2 + 1f) + Slope(i) * wide * (u3 - 2f * u2 + u) + rows[i + 1, c] * (3f * u2 - 2f * u3) + Slope(i + 1) * wide * (u3 - u2);
        }
        return (Mathf.Max(Of(1), 0.01f), Of(2), Of(3));
    }

    public static float HalfAt(float s, float high)
    {
        var (wide, top, under) = Ring(s);
        float mid = Mid(top, under);
        float y = high > mid ? (high - mid) / (top - mid) : (mid - high) / (mid - under);
        return y >= 1f ? 0f : wide * Mathf.Sqrt(1f - y * y);
    }

    static float Mid(float top, float under) => Mathf.Lerp(under, top, 0.46f);

    static float Raised(float s, float round)
    {
        float over = Mathf.Max(0f, Mathf.Sin(round));
        float guard = 0.13f * Bump(s, 2.35f, 0.42f) * Mathf.Pow(over, 24f);
        float fin = s < 9.55f ? 0f : 0.36f * Mathf.SmoothStep(0f, 1f, (s - 9.55f) / 0.85f) * (1f - Mathf.SmoothStep(0f, 1f, (s - 10.4f) / 0.32f)) * Mathf.Pow(over, 60f);
        float knuckles = 0.045f * Mathf.Max(0f, Mathf.Sin((s - 10.8f) * 11f)) * Bump(s, 12.1f, 1.4f) * Mathf.Pow(over, 40f);
        return guard + fin + knuckles;
    }

    static float Bump(float s, float at, float wide)
    {
        float d = (s - at) / wide;
        return Mathf.Exp(-d * d);
    }

    static Vector3 On(float s, float round)
    {
        var (wide, top, under) = Ring(s);
        float mid = Mid(top, under), x = Mathf.Cos(round), y = Mathf.Sin(round);
        float flat = y < 0f && s < 8f ? 0.05f * Mathf.Sin(round * 3f) : 0f;
        return new Vector3(wide * x * (1f + flat), mid + (y > 0f ? (top - mid) * y : (mid - under) * y) + Raised(s, round), s);
    }

    public static WhaleShape Build(bool near)
    {
        var shape = new WhaleShape();
        shape.Body(near ? 84 : 22, near ? 36 : 12);
        for (int side = 0; side < 2; side++) shape.Flipper(side == 0 ? -1f : 1f, near ? 16 : 5, near ? 10 : 4);
        shape.Flukes(near ? 28 : 8, near ? 8 : 2);
        if (near)
            for (int side = 0; side < 2; side++) shape.Eyeball(side == 0 ? -1f : 1f);
        return shape;
    }

    void Body(int rings, int sides)
    {
        int first = points.Count;
        for (int k = 0; k <= rings; k++)
        {
            float t = k / (float)rings, s = 14.6f * Mathf.Lerp(t * t, t, 0.72f);
            for (int i = 0; i <= sides; i++)
            {
                float round = i * Mathf.PI * 2f / sides - Mathf.PI * 0.5f;
                points.Add(On(s, round));
                const float e = 0.02f;
                var across = On(s, round + e) - On(s, round - e);
                var back = On(Mathf.Min(s + e, 14.6f), round) - On(Mathf.Max(s - e, 0f), round);
                var n = Vector3.Cross(across, back);
                normals.Add(n.sqrMagnitude > 1e-12f ? n.normalized : Vector3.up);
                parts.Add(new Vector2((int)Part.Body, t));
            }
        }
        int wide = sides + 1;
        for (int k = 0; k < rings; k++)
            for (int i = 0; i < sides; i++) Quad(first + k * wide + i, first + k * wide + i + 1, first + (k + 1) * wide + i, first + (k + 1) * wide + i + 1);
    }

    void Quad(int a, int b, int c, int d) => tris.AddRange(new[] { a, c, b, b, c, d });

    void Blade(int first, int spans, int chords, bool turned)
    {
        int wide = 2 * chords;
        for (int k = 0; k < spans; k++)
            for (int i = 0; i < wide; i++)
            {
                int a = first + k * wide + i, b = first + k * wide + (i + 1) % wide, c = a + wide, d = b + wide;
                if (turned) Quad(b, a, d, c);
                else Quad(a, b, c, d);
            }
    }

    void Section(float x, float lead, float trail, float thick, int chords, Part part, float t, float droop, float ragged)
    {
        int wide = 2 * chords;
        for (int i = 0; i < wide; i++)
        {
            float a = i * Mathf.PI * 2f / wide, c = 0.5f - 0.5f * Mathf.Cos(a);
            float foil = thick * (1.9f * Mathf.Sqrt(Mathf.Max(c, 0f)) - 1.9f * c) * (a <= Mathf.PI ? 1f : -1f);
            points.Add(new Vector3(x, foil + droop, Mathf.Lerp(lead, trail + ragged, c)));
            normals.Add(new Vector3(0f, a <= Mathf.PI ? 1f : -1f, 0.6f * Mathf.Sign(c - 0.3f) * Mathf.Abs(c - 0.3f)).normalized);
            parts.Add(new Vector2((int)part, t));
        }
    }

    void Flipper(float side, int spans, int chords)
    {
        int first = points.Count;
        for (int k = 0; k <= spans; k++)
        {
            float t = k / (float)spans, x = t * FlipperLong;
            float chord = Mathf.Lerp(0.95f, 0.5f, t) * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(t, 7f))) + 0.02f;
            float bows = 0.5f * t * t + 0.35f * Mathf.Sin(t * Mathf.PI) * -0.4f;
            float lumps = 0.055f * Mathf.Max(0f, Mathf.Sin(t * 34f)) * (1f - 0.4f * t);
            float lead = bows - chord * 0.45f - lumps;
            Section(side * x, lead, lead + chord + lumps, 0.13f * (1f - 0.75f * t), chords, side < 0f ? Part.FlipperLeft : Part.FlipperRight, t, -0.25f * t * t, 0.03f * Mathf.Sin(t * 41f));
        }
        Blade(first, spans, chords, side < 0f);
    }

    public static (float lead, float trail) Fluke(float t)
    {
        float lead = FlukesFrom + 0.32f + 1.18f * Mathf.Pow(t, 1.35f), notch = 0.34f * Mathf.Exp(-t * t * 260f);
        float trail = 14.72f + 0.2f * Mathf.Sin(t * Mathf.PI * 0.9f) + 0.42f * t * t * t - notch;
        return (Mathf.Min(lead, trail - 0.015f), trail);
    }

    void Flukes(int spans, int chords)
    {
        int first = points.Count;
        for (int k = 0; k <= spans; k++)
        {
            float x = k * 2f / spans - 1f, t = Mathf.Abs(x);
            var (lead, trail) = Fluke(t);
            Section(x * FlukeHalf, lead, trail, 0.1f * (1f - 0.85f * t) + 0.012f, chords, Part.Flukes, t, 0f, 0.028f * Mathf.Sin(t * 47f) * Mathf.Clamp01(t * 6f));
        }
        Blade(first, spans, chords, false);
    }

    void Eyeball(float side)
    {
        const int rings = 6, sides = 12;
        const float round = 0.125f;
        int first = points.Count;
        var middle = new Vector3(side * (HalfAt(EyeAt, EyeHigh) - 0.045f), EyeHigh, EyeAt);
        for (int k = 0; k <= rings; k++)
            for (int i = 0; i < sides; i++)
            {
                float a = k * Mathf.PI * 0.5f / rings, b = i * Mathf.PI * 2f / sides;
                var n = new Vector3(side * Mathf.Cos(a), Mathf.Sin(a) * Mathf.Sin(b), Mathf.Sin(a) * Mathf.Cos(b));
                points.Add(middle + n * round);
                normals.Add(n);
                parts.Add(new Vector2((int)Part.Eye, side));
            }
        for (int k = 0; k < rings; k++)
            for (int i = 0; i < sides; i++)
            {
                int a = first + k * sides + i, b = first + k * sides + (i + 1) % sides;
                if (side > 0f) Quad(a, b, a + sides, b + sides);
                else Quad(b, a, b + sides, a + sides);
            }
    }
}
