using System;
using UnityEngine;

// One picture of a leaf sheet as it is painted (#1709, -cut-leaves): leaves, needles, twigs and strips of bark laid one over another, each with its own edge, its halves lit apart and its shade on what lies under it, in linear light; the fourth channel is the edge, a half on the outline. What each picture is made of is IslandSprayPaint's.
public sealed class IslandSprayCanvas
{
    public const int T = CutLeaves.Tile;
    const float Soft = 3f, Ring = 3f, Shaded = 6f;

    public readonly Color[] tile = new Color[T * T];
    readonly int seed;
    int turn;

    public IslandSprayCanvas(int seed, Color ground)
    {
        this.seed = seed;
        ground.a = 0f;
        Array.Fill(tile, ground);
    }

    public float U() => 0.5f + 0.5f * KitNoise.Hash(seed, turn++, 9973);

    public float U(float from, float to) => Mathf.Lerp(from, to, U());

    public static Vector2 Way(float a) => new(Mathf.Cos(a), Mathf.Sin(a));

    void Lay(int x, int y, float outside, Color colour)
    {
        if (outside >= Shaded) return;
        ref var was = ref tile[y * T + x];
        float over = was.a > 0.5f ? Mathf.Clamp01(0.5f - outside) : outside < Ring ? 1f : 0f, shade = Mathf.Lerp(0.6f, 1f, Mathf.Clamp01(outside / Shaded)) * (1f - over), a = Mathf.Max(was.a, Mathf.Clamp01(0.5f - outside / Soft));
        was = new Color(was.r * shade + colour.r * over, was.g * shade + colour.g * over, was.b * shade + colour.b * over, a);
    }

    static (int x0, int x1, int y0, int y1) Within(Vector2 a, Vector2 b, float r) =>
        (Mathf.Max(2, Mathf.FloorToInt(Mathf.Min(a.x, b.x) - r - Shaded)), Mathf.Min(T - 3, Mathf.CeilToInt(Mathf.Max(a.x, b.x) + r + Shaded)), Mathf.Max(2, Mathf.FloorToInt(Mathf.Min(a.y, b.y) - r - Shaded)), Mathf.Min(T - 3, Mathf.CeilToInt(Mathf.Max(a.y, b.y) + r + Shaded)));

    public void Twig(Vector2 a, Vector2 b, float thick, float thin, Color c)
    {
        var d = b - a;
        float l = d.magnitude;
        if (l < 0.01f) return;
        d /= l;
        var (x0, x1, y0, y1) = Within(a, b, Mathf.Max(thick, thin));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float px = x + 0.5f - a.x, py = y + 0.5f - a.y, t = Mathf.Clamp(px * d.x + py * d.y, 0f, l), qx = px - d.x * t, qy = py - d.y * t, w = Mathf.Lerp(thick, thin, t / l);
                Lay(x, y, Mathf.Sqrt(qx * qx + qy * qy) - w, c * (1f + 0.35f * Mathf.Clamp((d.x * py - d.y * px) / w, -1f, 1f)));
            }
    }

    public void Leaf(Vector2 foot, float way, float length, float half, Color colour, Color vein, float blunt = 0.78f, float ribbed = 0.3f, float hurt = 0f)
    {
        Vector2 d = Way(way), s = new(-d.y, d.x), end = foot + d * length;
        float bend = U(-0.14f, 0.14f) * length, lit = U(0.8f, 1.18f), side = U() < 0.5f ? 1f : -1f, bitten = U() < hurt ? U(0.3f, 0.75f) : -9f;
        var (x0, x1, y0, y1) = Within(foot, end, half + Mathf.Abs(bend));
        float gap = Mathf.Max(5f, length * 0.11f), rib = Mathf.Max(0.7f, 0.07f * half);
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float px = x + 0.5f - foot.x, py = y + 0.5f - foot.y, along = px * d.x + py * d.y, t = Mathf.Clamp01(along / length), off = px * s.x + py * s.y - bend * t * t, out_ = Mathf.Abs(off);
                float h = half * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Pow(t, blunt))), 0.72f);
                if (bitten > 0f && off * side > 0f) h *= 1f - 0.6f * Mathf.Clamp01(1f - Mathf.Abs(t - bitten) * 10f);
                float outside = Mathf.Max(out_ - h, Mathf.Max(-along, along - length));
                if (outside >= Shaded) continue;
                float ribs = Mathf.Repeat((along - out_ * 0.9f) / gap, 1f), mid = Mathf.Clamp01(1.4f - out_ / rib) * 0.7f, veins = Mathf.Clamp01(1f - Mathf.Abs(ribs - 0.5f) * 7f) * ribbed;
                float tone = lit * (off * side > 0f ? 1.15f : 0.83f) * Mathf.Lerp(0.72f, 1f, Mathf.Clamp01(-outside * 0.25f)) * (0.86f + 0.24f * t);
                Lay(x, y, outside, Color.Lerp(colour * tone, vein * lit, Mathf.Max(mid, veins)));
            }
    }

    public void Flower(Vector2 at, float r, int petals, float broad, Color petal, Color eye, float flat = 1f)
    {
        float turned = U(0f, 6.28f), lean = U(0f, 3.14f);
        Vector2 across = Way(lean), up = new(-across.y, across.x);
        var (x0, x1, y0, y1) = Within(at, at, r);
        for (int k = 0; k < petals; k++)
        {
            float lit = U(0.82f, 1.14f);
            Vector2 d = Way(turned + k * 2f * Mathf.PI / petals), s = new(-d.y, d.x);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    var q = new Vector2(x + 0.5f, y + 0.5f) - at;
                    var p = across * Vector2.Dot(q, across) + up * (Vector2.Dot(q, up) / flat);
                    float along = Vector2.Dot(p, d) / r, out_ = Mathf.Abs(Vector2.Dot(p, s)) / r, t = Mathf.Clamp01(along);
                    float h = broad * Mathf.Pow(t, 0.7f) * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(t, 6f))) + 0.04f, outside = Mathf.Max(out_ - h, Mathf.Max(-along, along - 0.95f)) * r * flat;
                    Lay(x, y, outside, Color.Lerp(eye, petal, Mathf.Clamp01(t * 3.2f - 0.3f)) * (lit * (0.74f + 0.36f * t) * (1f - 0.2f * Mathf.Clamp01(1f - out_ * 9f))));
                }
        }
    }

    public void Dab(Vector2 at, float across, float along, float way, Color colour)
    {
        Vector2 d = Way(way), s = new(-d.y, d.x);
        var (x0, x1, y0, y1) = Within(at, at, Mathf.Max(across, along));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                var q = new Vector2(x + 0.5f, y + 0.5f) - at;
                float a = Vector2.Dot(q, d) / along, b = Vector2.Dot(q, s) / across, l = Mathf.Sqrt(a * a + b * b);
                Lay(x, y, (l - 1f) * Mathf.Min(across, along), colour * (1f - 0.26f * l + 0.2f * Mathf.Clamp(q.y / Mathf.Max(across, along), -1f, 1f)));
            }
    }

    public void Paint(int from, int to, Func<float, float, (float outside, Color colour)> shape)
    {
        for (int y = 2; y < T - 2; y++)
            for (int x = Mathf.Max(2, from); x < Mathf.Min(T - 2, to); x++)
            {
                var (outside, colour) = shape(x + 0.5f, y + 0.5f);
                Lay(x, y, outside, colour);
            }
    }

    public void Bark(float from, float to, Func<float, float, Color> colour)
    {
        for (int y = 0; y < T; y++)
            for (int x = Mathf.RoundToInt(from * T); x < Mathf.Min(T, Mathf.RoundToInt(to * T)); x++)
            {
                var c = colour((x + 0.5f) / T, (y + 0.5f) / T);
                c.a = 1f;
                tile[y * T + x] = c;
            }
    }

    public float Rough(float x, float y, int salt) => KitNoise.Noise(x, y, seed + salt);
}
