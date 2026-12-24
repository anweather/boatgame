// What grows and lies about in the city under the sea, each a small shape made once and laid many times (brief 316): corals, sponges, anemones, weed, shells, jars, baskets, floats, fish and lamps, at two finenesses; a corner says how much of the thing's own colour it has and how far it gives to the water.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class DeepShape
{
    public string name;
    public readonly List<Vector3> at = new(), out_ = new();
    public readonly List<Color> tint = new();
    public readonly List<int> faces = new();

    public int Corner(Vector3 p, Vector3 n, float bright, float white, float gives)
    {
        at.Add(p);
        out_.Add(n.sqrMagnitude > 0f ? n.normalized : Vector3.up);
        tint.Add(new Color(bright, white, gives, 1f));
        return at.Count - 1;
    }

    public void Tube(IReadOnlyList<Vector3> line, Func<float, float> thick, int sides, float bright, float white, Func<float, float> gives, bool capped = true)
    {
        int first = at.Count, n = line.Count;
        var side = Vector3.Cross((line[1] - line[0]).normalized, Mathf.Abs((line[1] - line[0]).normalized.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        for (int i = 0; i < n; i++)
        {
            var way = (line[Mathf.Min(n - 1, i + 1)] - line[Mathf.Max(0, i - 1)]).normalized;
            side = (side - way * Vector3.Dot(side, way)).normalized;
            var other = Vector3.Cross(way, side);
            float t = i / (n - 1f), r = thick(t);
            for (int s = 0; s < sides; s++)
            {
                float a = s * 2f * Mathf.PI / sides;
                var o = side * Mathf.Cos(a) + other * Mathf.Sin(a);
                Corner(line[i] + o * r, o, bright * (0.7f + 0.3f * t), white * t * t, gives(t));
            }
        }
        for (int i = 0; i + 1 < n; i++)
            for (int s = 0; s < sides; s++)
            {
                int a = first + i * sides + s, b = first + i * sides + (s + 1) % sides;
                faces.AddRange(new[] { a, b, a + sides, b, b + sides, a + sides });
            }
        if (!capped) return;
        int tip = Corner(line[n - 1] + (line[n - 1] - line[n - 2]).normalized * thick(1f) * 0.6f, line[n - 1] - line[n - 2], bright, white, gives(1f)), last = first + (n - 1) * sides;
        for (int s = 0; s < sides; s++) faces.AddRange(new[] { last + s, last + (s + 1) % sides, tip });
    }

    public void Turned(Vector3 foot, Vector3 way, int sides, Func<float, float> round, params (float r, float up, float bright, float white)[] by)
    {
        int first = at.Count;
        var side = Vector3.Cross(way, Mathf.Abs(way.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var other = Vector3.Cross(way, side);
        for (int i = 0; i < by.Length; i++)
        {
            var (b, a) = (by[Mathf.Min(i + 1, by.Length - 1)], by[Mathf.Max(i - 1, 0)]);
            float over = b.up - a.up, out__ = a.r - b.r;
            for (int s = 0; s <= sides; s++)
            {
                float t = s % sides * 2f * Mathf.PI / sides;
                var o = side * Mathf.Cos(t) + other * Mathf.Sin(t);
                Corner(foot + way * by[i].up + o * (by[i].r * round(t)), o * over + way * out__, by[i].bright, by[i].white, 0f);
            }
        }
        for (int i = 0; i + 1 < by.Length; i++)
            for (int s = 0; s < sides; s++)
            {
                int a = first + i * (sides + 1) + s, b = a + sides + 1;
                faces.AddRange(new[] { a, a + 1, b, a + 1, b + 1, b });
            }
    }

    public void Sheet(int n, int m, float thick, Func<float, float, (Vector3 at, float bright, float white, float gives)> of)
    {
        int layers = thick > 0f ? 2 : 1, first = at.Count, row = n + 1;
        for (int l = 0; l < layers; l++)
            for (int j = 0; j <= m; j++)
                for (int i = 0; i <= n; i++)
                {
                    float u = i / (float)n, v = j / (float)m;
                    const float e = 0.03f;
                    var p = of(u, v);
                    var out__ = Vector3.Cross(of(u + e, v).at - of(u - e, v).at, of(u, Mathf.Min(1f, v + e)).at - of(u, Mathf.Max(0f, v - e)).at).normalized * (l == 0 ? 1f : -1f);
                    bool rim = i == 0 || i == n || j == m;
                    Corner(p.at + out__ * (rim ? 0.15f * thick : thick * 0.5f), out__, p.bright * (l == 0 ? 1f : 0.72f), p.white, p.gives);
                }
        for (int l = 0; l < layers; l++)
            for (int j = 0; j < m; j++)
                for (int i = 0; i < n; i++)
                {
                    int a = first + l * row * (m + 1) + j * row + i;
                    faces.AddRange(new[] { a, a + 1, a + row, a + 1, a + row + 1, a + row });
                }
    }

    public void Egg(Vector3 c, Vector3 r, int round, int tall, float bright, float white, float gives, Func<Vector3, float> out__ = null)
    {
        int first = at.Count;
        for (int j = 0; j <= tall; j++)
            for (int i = 0; i <= round; i++)
            {
                float a = i * 2f * Mathf.PI / round, b = (j / (float)tall - 0.5f) * Mathf.PI;
                var d = new Vector3(Mathf.Cos(b) * Mathf.Cos(a), Mathf.Sin(b), Mathf.Cos(b) * Mathf.Sin(a));
                float k = out__?.Invoke(d) ?? 1f;
                Corner(c + Vector3.Scale(d, r) * k, new Vector3(d.x / r.x, d.y / r.y, d.z / r.z), bright * (0.72f + 0.28f * Mathf.Clamp01(d.y + 0.6f)) * (0.6f + 0.4f * k), white, gives);
            }
        for (int j = 0; j < tall; j++)
            for (int i = 0; i < round; i++)
            {
                int a = first + j * (round + 1) + i;
                faces.AddRange(new[] { a, a + 1, a + round + 1, a + 1, a + round + 2, a + round + 1 });
            }
    }
}

public static class DeepShapes
{
    static float U(int seed, int i) => Seeded.Unit(seed, 32000 + i);

    static readonly Func<float, float> Still = _ => 0f;

    static Vector3[] Curve(Vector3 a, Vector3 way, float long_, Vector3 bend, int n)
    {
        var line = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (n - 1f);
            line[i] = a + way * (long_ * t) + bend * (t * t * long_);
        }
        return line;
    }

    static DeepShape Staghorn(int seed, bool fine)
    {
        var s = new DeepShape();
        int count = 0;
        void Branch(Vector3 at, Vector3 way, float long_, float thick, int deep)
        {
            int me = count++;
            var bend = new Vector3(U(seed, me * 5) - 0.5f, 0.35f, U(seed, me * 5 + 1) - 0.5f) * 0.5f;
            var line = Curve(at, way, long_, bend, fine ? 4 : 2);
            s.Tube(line, t => thick * (1f - 0.35f * t), fine ? 5 : 3, 0.85f, deep == 0 ? 0.55f : 0.05f, Still);
            if (deep == 0) return;
            int n = 2 + (U(seed, me * 5 + 2) > 0.45f ? 1 : 0);
            for (int i = 0; i < n; i++)
            {
                float a = (i + U(seed, me * 5 + 3)) * 2f * Mathf.PI / n;
                var next = ((line[^1] - line[^2]).normalized + new Vector3(Mathf.Cos(a), 0.25f, Mathf.Sin(a)) * 0.75f).normalized;
                Branch(line[^1], next, long_ * 0.74f, thick * 0.68f, deep - 1);
            }
        }
        for (int i = 0; i < (fine ? 6 : 5); i++)
        {
            float a = i * 1.047f + U(seed, 900 + i);
            Branch(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.12f, new Vector3(Mathf.Cos(a), 0.9f, Mathf.Sin(a)).normalized, 0.3f, 0.055f, fine ? 2 : 1);
        }
        return s;
    }

    static DeepShape Table(int seed, bool fine)
    {
        var s = new DeepShape();
        s.Tube(Curve(Vector3.down * 0.15f, Vector3.up, 0.55f, Vector3.zero, 3), t => 0.2f - 0.08f * t + 0.22f * t * t, fine ? 7 : 4, 0.6f, 0f, Still, false);
        int round = fine ? 30 : 16, rings = fine ? 6 : 2;
        for (int face = 0; face < 2; face++)
        {
            int first = s.at.Count;
            for (int j = 0; j <= rings; j++)
                for (int i = 0; i <= round; i++)
                {
                    float a = (i % round) * 2f * Mathf.PI / round, t = j / (float)rings, r = t * (0.85f + 0.22f * GorgeNoise.At(Mathf.Cos(a) * 1.7f, Mathf.Sin(a) * 1.7f, 0f, seed) + 0.1f * GorgeNoise.At(Mathf.Cos(a) * 5f, Mathf.Sin(a) * 5f, 1f, seed));
                    float y = 0.42f + 0.1f * t * t + 0.05f * GorgeNoise.At(Mathf.Cos(a) * r * 4f, 3f, Mathf.Sin(a) * r * 4f, seed) - face * 0.05f * (1.2f - t);
                    s.Corner(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), new Vector3(-Mathf.Cos(a) * 0.2f, face == 0 ? 1f : -1f, -Mathf.Sin(a) * 0.2f), face == 0 ? 0.66f + 0.2f * t : 0.38f, j == rings ? 0.35f : 0f, 0f);
                }
            for (int j = 0; j < rings; j++)
                for (int i = 0; i < round; i++)
                {
                    int a = first + j * (round + 1) + i;
                    s.faces.AddRange(new[] { a, a + 1, a + round + 1, a + 1, a + round + 2, a + round + 1 });
                }
        }
        return s;
    }

    static DeepShape Brain(int seed, bool fine)
    {
        var s = new DeepShape();
        s.Egg(new Vector3(0f, 0.08f, 0f), new Vector3(0.62f, 0.52f, 0.58f), fine ? 22 : 9, fine ? 13 : 5, 1f, 0f, 0f, d => 0.98f + 0.2f * GorgeNoise.At(d.x * 1.5f, d.y * 1.5f, d.z * 1.5f, seed + 2) + 0.07f * GorgeNoise.At(d.x * 3.4f, d.y * 3.4f, d.z * 3.4f, seed + 1));
        return s;
    }

    static float FanWide(float a, int seed) => (0.8f + 0.16f * GorgeNoise.Along(a * 2.3f, seed) + 0.09f * GorgeNoise.Along(a * 7f, seed + 1)) * (1f - 0.2f * a * a);

    static Vector3 OnFan(float a, float r, int seed)
    {
        float cup = 0.24f * r * r * (0.5f + 0.5f * Mathf.Cos(a)) + 0.05f * Mathf.Sin(a * 4f + seed) * r;
        return new Vector3(Mathf.Sin(a) * r, 0.13f + Mathf.Cos(a) * r * 0.98f, cup);
    }

    static float FanGives(Vector3 p) => 0.6f * Mathf.Pow(Mathf.Clamp01(p.y), 1.4f);

    static void Web(DeepShape s, int seed, int n, int m) => s.Sheet(n, m, 0f, (u, v) =>
    {
        float a = (u - 0.5f) * 2.7f, r = Mathf.Lerp(0.03f, FanWide(a, seed), v);
        var p = OnFan(a, r, seed);
        return (p, 0.72f + 0.28f * v, 0.25f * v * v, Mathf.Max(0.03f, FanGives(p)));
    });

    static DeepShape Fan(int seed, bool fine)
    {
        var s = new DeepShape();
        s.Tube(new[] { new Vector3(0f, -0.1f, 0f), new Vector3(0.015f, 0.04f, 0.01f), new Vector3(0f, 0.17f, 0f) }, t => 0.075f - 0.045f * Mathf.Sqrt(t), fine ? 7 : 4, 0.6f, 0f, Still, false);
        Web(s, seed, fine ? 16 : 8, fine ? 7 : 3);
        int veins = fine ? 9 : 3;
        for (int i = 0; i < veins; i++)
        {
            float a = ((i + 0.5f) / veins - 0.5f) * 2.3f + 0.12f * (U(seed, i) - 0.5f), long_ = FanWide(a, seed) * (0.62f + 0.3f * U(seed, 30 + i));
            var line = new Vector3[fine ? 5 : 3];
            for (int k = 0; k < line.Length; k++)
            {
                float t = k / (line.Length - 1f);
                line[k] = OnFan(a * Mathf.Pow(t, 0.45f), 0.02f + long_ * t, seed);
            }
            int first = s.at.Count;
            s.Tube(line, t => 0.022f * (1f - 0.75f * t), 3, 0.78f, 0f, Still, false);
            for (int k = first; k < s.at.Count; k++) s.tint[k] = new Color(s.tint[k].r, 0f, Mathf.Min(0.019f, FanGives(s.at[k])), 1f);
        }
        return s;
    }

    static DeepShape Sponge(int seed, bool fine)
    {
        var s = new DeepShape();
        int sides = fine ? 13 : 7;
        for (int i = 0; i < 5; i++)
        {
            float a = i * 1.257f + U(seed, i), high = (i == 0 ? 0.75f : 0.35f) + 0.55f * U(seed, 10 + i), r = 0.1f + 0.05f * U(seed, 20 + i), off = U(seed, 40 + i) * 6f;
            var foot = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (i == 0 ? 0f : 0.21f);
            var way = (Vector3.up + foot * 0.9f).normalized;
            float Round(float t) => 1f + 0.07f * Mathf.Sin(t * 3f + off) + (fine ? 0.04f * Mathf.Sin(t * 5f + off) : 0f);
            if (fine) s.Turned(foot, way, sides, Round, (r * 1.15f, -0.08f, 0.55f, 0f), (r * 0.8f, high * 0.22f, 0.72f, 0f), (r * 1.06f, high * 0.58f, 0.86f, 0f), (r * 1.02f, high * 0.86f, 0.95f, 0.04f), (r * 0.98f, high * 0.97f, 1f, 0.12f), (r * 0.84f, high, 1f, 0.16f), (r * 0.7f, high * 0.965f, 0.74f, 0.04f), (r * 0.62f, high * 0.82f, 0.44f, 0f), (r * 0.45f, high * 0.55f, 0.2f, 0f), (0.01f, high * 0.5f, 0.14f, 0f));
            else s.Turned(foot, way, sides, Round, (r, -0.08f, 0.6f, 0f), (r * 1.04f, high * 0.6f, 0.86f, 0f), (r * 0.92f, high, 1f, 0.12f), (r * 0.66f, high * 0.93f, 0.55f, 0f), (0.01f, high * 0.6f, 0.2f, 0f));
        }
        return s;
    }

    static void Leaves(DeepShape s, int seed, int many, int n, int m, float thick)
    {
        for (int l = 0; l < many; l++)
        {
            float a0 = l * 2.4f + 0.7f * U(seed, l), share = l / (float)many, tilt = 0.22f + 0.62f * share, wide = 1.5f + 0.7f * U(seed, 20 + l), high = 0.66f - 0.26f * share + 0.12f * U(seed, 30 + l), off = U(seed, 40 + l) * 6f;
            s.Sheet(n, m, thick, (u, v) =>
            {
                float x = (u - 0.5f) * 2f, round = 1f - 0.34f * x * x * v, ruff = Mathf.Sin(u * 11f + off) * 0.065f * v * v;
                float a = a0 + x * wide * (0.35f + 0.25f * v), r = 0.07f + (0.62f * tilt * v + 0.16f * v * v) * round + ruff;
                return (new Vector3(Mathf.Cos(a) * r, -0.06f + high * v * (1.05f - 0.42f * tilt * v) * round + ruff * 0.5f, Mathf.Sin(a) * r), 0.46f + 0.5f * v, v > 0.95f ? 0.42f : 0f, 0f);
            });
        }
    }

    static DeepShape Lettuce(int seed, bool fine)
    {
        var s = new DeepShape();
        if (fine) s.Egg(new Vector3(0f, -0.02f, 0f), new Vector3(0.17f, 0.13f, 0.17f), 8, 5, 0.5f, 0f, 0f);
        Leaves(s, seed, fine ? 8 : 7, fine ? 9 : 4, fine ? 5 : 2, fine ? 0.026f : 0f);
        return s;
    }

    static DeepShape Anemone(int seed, bool fine)
    {
        var s = new DeepShape();
        s.Tube(Curve(Vector3.down * 0.1f, Vector3.up, 0.42f, Vector3.zero, 3), t => 0.36f + 0.1f * t, fine ? 10 : 6, 0.6f, 0f, Still);
        int n = fine ? 64 : 18;
        for (int i = 0; i < n; i++)
        {
            float a = i * 2.4f, r = 0.44f * Mathf.Sqrt((i + 0.5f) / n);
            var foot = new Vector3(Mathf.Cos(a) * r, 0.32f, Mathf.Sin(a) * r);
            s.Tube(Curve(foot, (Vector3.up + foot * 1.8f).normalized, 0.34f + 0.2f * U(seed, i), foot * 0.5f, fine ? 4 : 2), t => 0.032f * (1f - 0.3f * t) * (n < 30 ? 1.9f : 1f), 3, 0.95f, 0.8f, t => 0.55f * t);
        }
        return s;
    }

    static DeepShape Weed(int seed, bool fine)
    {
        var s = new DeepShape();
        for (int i = 0; i < (fine ? 16 : 7); i++)
        {
            float a = i * 2.4f, r = 0.25f * Mathf.Sqrt(i / 16f), high = 0.35f + 0.5f * U(seed, i), w = 0.035f * (fine ? 1f : 1.7f);
            var foot = new Vector3(Mathf.Cos(a) * r, -0.05f, Mathf.Sin(a) * r);
            var side = new Vector3(Mathf.Cos(a * 1.7f), 0f, Mathf.Sin(a * 1.7f)) * w;
            int first = s.at.Count, m = fine ? 4 : 2;
            for (int j = 0; j <= m; j++)
            {
                float t = j / (float)m;
                var p = foot + new Vector3(foot.x * t, high * t, foot.z * t);
                for (int k = -1; k <= 1; k += 2) s.Corner(p + side * k * (1f - 0.8f * t * t), Vector3.up + side * 10f, 0.55f + 0.45f * t, 0.1f * t, 0.6f * t * t);
            }
            for (int j = 0; j < m; j++) s.faces.AddRange(new[] { first + j * 2, first + j * 2 + 1, first + j * 2 + 2, first + j * 2 + 1, first + j * 2 + 3, first + j * 2 + 2 });
        }
        return s;
    }

    static DeepShape Kelp(int seed, bool fine)
    {
        var s = new DeepShape();
        int leaves = fine ? 40 : 18;
        s.Tube(Curve(Vector3.zero, Vector3.up, 1f, Vector3.zero, fine ? 9 : 5), t => 0.002f, 3, 0.6f, 0f, t => t);
        for (int i = 0; i < leaves; i++)
        {
            float t = (i + 0.7f) / leaves, a = i * 2.4f + U(seed, i), long_ = 0.125f * (0.7f + 0.6f * U(seed, 40 + i)), w = fine ? 0.018f : 0.028f;
            var foot = Vector3.up * t;
            var way = new Vector3(Mathf.Cos(a), 0.9f, Mathf.Sin(a)).normalized;
            var side = Vector3.Cross(way, Vector3.up).normalized * w;
            int first = s.at.Count;
            for (int j = 0; j < 4; j++)
            {
                float u = j / 3f, wide = j == 0 ? 0.25f : j == 3 ? 0.15f : 1f;
                var p = foot + way * (long_ * u) + Vector3.down * (0.045f * u * u);
                s.Corner(p - side * wide, Vector3.up * 0.6f + side * 20f, 0.7f + 0.3f * u, 0.15f, t);
                s.Corner(p + side * wide, Vector3.up * 0.6f - side * 20f, 0.95f, 0.15f, t);
            }
            for (int j = 0; j < 3; j++) s.faces.AddRange(new[] { first + j * 2, first + j * 2 + 1, first + j * 2 + 2, first + j * 2 + 1, first + j * 2 + 3, first + j * 2 + 2 });
        }
        return s;
    }

    static DeepShape Fish(int seed, bool fine, float tall, float beak)
    {
        var s = new DeepShape();
        int n = fine ? 11 : 6, sides = fine ? 8 : 5;
        float High(float t) => tall * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.04f + 0.9f * Mathf.Pow(t, 0.72f))), 0.75f) * (t > 0.8f ? 0.75f : 1f);
        for (int i = 0; i < n; i++)
        {
            float t = i / (n - 1f), h = High(t) * 0.5f, w = h * 0.5f, z = 0.5f - t * 0.82f;
            for (int k = 0; k < sides; k++)
            {
                float a = k * 2f * Mathf.PI / sides;
                s.Corner(new Vector3(Mathf.Cos(a) * w, Mathf.Sin(a) * h, z), new Vector3(Mathf.Cos(a), Mathf.Sin(a) * 0.6f, 0.4f - t), 0.7f + 0.3f * Mathf.Sin(a), i < 2 ? beak : Mathf.Sin(a) < -0.5f ? 0.45f : 0f, t);
            }
        }
        for (int i = 0; i + 1 < n; i++)
            for (int k = 0; k < sides; k++)
            {
                int a = i * sides + k, b = i * sides + (k + 1) % sides;
                s.faces.AddRange(new[] { a, b, a + sides, b, b + sides, a + sides });
            }
        void Fin(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float bend)
        {
            int f = s.at.Count;
            foreach (var p in new[] { a, b, c, d }) s.Corner(p, Vector3.right, 0.85f, 0.25f, Mathf.Clamp01(bend + 0.5f - p.z));
            s.faces.AddRange(new[] { f, f + 1, f + 2, f, f + 2, f + 3 });
        }
        Fin(new Vector3(0f, 0.03f, -0.3f), new Vector3(0f, tall * 0.62f, -0.54f), new Vector3(0f, 0f, -0.44f), new Vector3(0f, -tall * 0.62f, -0.54f), 0f);
        Fin(new Vector3(0f, tall * 0.42f, 0.2f), new Vector3(0f, tall * 0.72f, 0.05f), new Vector3(0f, tall * 0.6f, -0.2f), new Vector3(0f, tall * 0.3f, -0.24f), 0f);
        Fin(new Vector3(0f, -tall * 0.42f, 0.02f), new Vector3(0f, -tall * 0.7f, -0.08f), new Vector3(0f, -tall * 0.55f, -0.2f), new Vector3(0f, -tall * 0.3f, -0.24f), 0f);
        for (int k = -1; k <= 1; k += 2)
        {
            Fin(new Vector3(tall * 0.22f * k, -0.02f, 0.2f), new Vector3(tall * 0.62f * k, 0.03f, 0.08f), new Vector3(tall * 0.6f * k, -0.1f, 0.02f), new Vector3(tall * 0.22f * k, -0.08f, 0.14f), 0f);
            s.Egg(new Vector3(tall * 0.15f * k, tall * 0.12f, 0.36f), Vector3.one * 0.022f, 5, 4, 0.02f, 0f, 0.1f);
        }
        return s;
    }

    static DeepShape Shell(int seed, bool fine)
    {
        var s = new DeepShape();
        var line = new Vector3[fine ? 22 : 10];
        for (int i = 0; i < line.Length; i++)
        {
            float t = i / (line.Length - 1f), a = t * 13f, r = 0.5f * (1f - t) * (1f - t * 0.3f);
            line[i] = new Vector3(Mathf.Cos(a) * r, 0.28f + 0.75f * t * t, Mathf.Sin(a) * r);
        }
        s.Tube(line, t => 0.36f * (1f - t) + 0.02f, fine ? 7 : 5, 1f, 0.35f, Still);
        return s;
    }

    static DeepShape Turned(bool fine, float[] r, float[] y, float white)
    {
        var s = new DeepShape();
        int sides = fine ? 12 : 7;
        for (int i = 0; i < r.Length; i++)
            for (int k = 0; k <= sides; k++)
            {
                float a = k * 2f * Mathf.PI / sides;
                int j = Mathf.Min(i, r.Length - 2);
                var n = new Vector2(y[j + 1] - y[j], r[j] - r[j + 1]);
                s.Corner(new Vector3(Mathf.Cos(a) * r[i], y[i], Mathf.Sin(a) * r[i]), new Vector3(Mathf.Cos(a) * n.x, n.y, Mathf.Sin(a) * n.x), 0.7f + 0.3f * i / r.Length, i % 2 * white, 0f);
            }
        for (int i = 0; i + 1 < r.Length; i++)
            for (int k = 0; k < sides; k++)
            {
                int a = i * (sides + 1) + k;
                s.faces.AddRange(new[] { a, a + 1, a + sides + 1, a + 1, a + sides + 2, a + sides + 1 });
            }
        return s;
    }

    static DeepShape Star(bool fine)
    {
        var s = new DeepShape();
        for (int i = 0; i < 5; i++)
        {
            float a = i * 1.2566f;
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            s.Tube(Curve(Vector3.up * 0.1f, way, 1f, Vector3.down * 0.1f, 4), t => 0.24f * (1f - 0.8f * t), fine ? 6 : 4, 1f, 0.2f, Still);
        }
        return s;
    }

    static DeepShape Hammock(bool fine)
    {
        var s = new DeepShape();
        int n = fine ? 14 : 6, m = fine ? 7 : 3;
        for (int i = 0; i <= n; i++)
            for (int k = 0; k <= m; k++)
            {
                float t = i / (float)n - 0.5f, u = k / (float)m - 0.5f, wide = 0.42f * (1f - 1.9f * t * t), low = -0.2f * (1f - 4f * t * t);
                float y = low + 1.5f * u * u * wide + 0.008f * Mathf.Sin(t * 40f + u * 9f);
                s.Corner(new Vector3(t, y, u * wide), new Vector3(0.6f * t, 1f, -2.4f * u), 0.8f + 0.2f * Mathf.Abs(u), k == 0 || k == m || k % 3 == 1 ? 0.55f : 0f, 0.9f * (1f - 4f * t * t));
            }
        for (int i = 0; i < n; i++)
            for (int k = 0; k < m; k++)
            {
                int a = i * (m + 1) + k;
                s.faces.AddRange(new[] { a, a + 1, a + m + 1, a + 1, a + m + 2, a + m + 1 });
            }
        return s;
    }

    static DeepShape Bow(bool fine)
    {
        var s = new DeepShape();
        int n = fine ? 9 : 5;
        for (int side = -1; side <= 1; side += 2)
        {
            var loop = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                float a = i * 2f * Mathf.PI / (n - 1);
                loop[i] = new Vector3(side * 0.42f * (1f - Mathf.Cos(a)), 0.3f * Mathf.Sin(a) + 0.12f * (1f - Mathf.Cos(a)), 0f);
            }
            s.Tube(loop, t => 0.055f, 4, 1f, 0.2f, t => 0.3f * Mathf.Sin(t * Mathf.PI), false);
            s.Tube(new[] { Vector3.zero, new Vector3(side * 0.22f, 0.35f, 0.1f), new Vector3(side * 0.34f, 0.95f, 0.05f) }, t => 0.05f, 4, 0.9f, 0.2f, t => t);
        }
        s.Egg(Vector3.zero, new Vector3(0.12f, 0.11f, 0.12f), 6, 4, 1f, 0.1f, 0f);
        return s;
    }

    static DeepShape Spoon(bool fine)
    {
        var s = new DeepShape();
        s.Tube(new[] { new Vector3(-0.5f, 0.05f, 0f), new Vector3(0.1f, 0.1f, 0f), new Vector3(0.4f, 0.05f, 0f) }, _ => 0.035f, 5, 1f, 0.3f, Still);
        s.Egg(new Vector3(0.55f, 0.05f, 0f), new Vector3(0.2f, 0.05f, 0.14f), 8, 5, 1f, 0.3f, 0f);
        return s;
    }

    static DeepShape Broom(bool fine)
    {
        var s = new DeepShape();
        for (int i = 0; i < (fine ? 14 : 6); i++)
        {
            float a = i * 2.4f, r = 0.09f * Mathf.Sqrt(i);
            s.Tube(new[] { new Vector3(Mathf.Cos(a) * 0.05f, 0.75f, Mathf.Sin(a) * 0.05f), new Vector3(Mathf.Cos(a) * r, -0.3f, Mathf.Sin(a) * r) }, t => 0.05f - 0.03f * t, 3, 0.9f, 0f, Still, false);
        }
        return s;
    }

    static DeepShape Cloth(bool fine)
    {
        var s = new DeepShape();
        s.Sheet(fine ? 10 : 5, fine ? 10 : 5, 0f, (u, v) => (new Vector3(u - 0.5f, -v, 0f), 0.86f + 0.14f * Mathf.Sin(u * 15f), v is > 0.8f and < 0.93f || v is > 0.06f and < 0.12f ? 0.8f : 0f, v));
        return s;
    }

    static DeepShape Wrap(bool fine)
    {
        var s = new DeepShape();
        s.Sheet(fine ? 30 : 12, fine ? 18 : 7, 0f, (u, v) =>
        {
            float open = 0.8f - 0.2f * Mathf.Cos((u - 0.238f) * 6.6f), a = u * 6.9f, t = v * open;
            float r = 0.325f * Mathf.Pow(Mathf.Sin(Mathf.PI * (0.015f + 0.52f * t)), 0.62f) * (1f + 0.045f * Mathf.Sin(a * 9f) * t) + 0.045f * u * t + 0.05f * Mathf.Max(0f, v - 0.8f) * (1f + Mathf.Sin(a * 4f));
            float rib = Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 4.5f)), 14f);
            return (new Vector3(Mathf.Cos(a) * r, t * 1.32f - 0.16f - 0.07f * (1f - t) * (1f - t), Mathf.Sin(a) * r * 0.86f), 0.74f + 0.1f * Mathf.Sin(t * 26f + 5f * Mathf.Abs(Mathf.Sin(a * 4.5f))) + 0.22f * t, 0.4f * rib + (v > 0.96f ? 0.5f : 0f), 0.03f);
        });
        return s;
    }

    static DeepShape Lamp(bool fine, bool cage)
    {
        var s = new DeepShape();
        if (!cage)
        {
            s.Egg(Vector3.zero, new Vector3(0.115f, 0.13f, 0.115f), fine ? 14 : 8, fine ? 10 : 6, 1f, 0.6f, 0f, d => 1f + 0.08f * Mathf.Cos(Mathf.Atan2(d.z, d.x) * 6f));
            for (int i = 0; i < 6; i++) s.Tube(Curve(new Vector3(Mathf.Cos(i * 1.05f) * 0.06f, -0.1f, Mathf.Sin(i * 1.05f) * 0.06f), Vector3.down, 0.24f, new Vector3(Mathf.Cos(i * 1.05f), 0f, Mathf.Sin(i * 1.05f)) * 0.15f, 4), t => 0.008f, 3, 0.6f, 0.2f, t => 0.3f * t);
            return s;
        }
        for (int i = 0; i < 6; i++)
        {
            var o = new Vector3(Mathf.Cos(i * 1.047f), 0f, Mathf.Sin(i * 1.047f));
            var line = new Vector3[6];
            for (int k = 0; k < 6; k++) line[k] = o * (0.19f * Mathf.Sin(0.25f + k * 0.53f)) + Vector3.up * (0.2f - 0.08f * k);
            s.Tube(line, _ => 0.012f, 4, 0.9f, 0.4f, Still);
        }
        return s;
    }

    static DeepShape Speck(string name, DeepShape far)
    {
        var s = new DeepShape();
        void Blade(Vector3 foot, Vector3 tip, Vector3 side, float gives)
        {
            int a = s.Corner(foot - side, Vector3.Cross(tip - foot, side) + Vector3.up * 0.3f, 0.6f, 0f, 0f);
            s.Corner(foot + side, Vector3.Cross(tip - foot, side) + Vector3.up * 0.3f, 0.6f, 0f, 0f);
            s.Corner(tip, Vector3.up, 1f, 0.2f, gives);
            s.faces.AddRange(new[] { a, a + 1, a + 2 });
        }
        Vector3 Round(float a, float r, float y) => new(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
        int seed = name.EndsWith("1") ? 32131 : 32100;
        if (name.StartsWith("fan"))
        {
            Web(s, seed, 5, 2);
            Blade(new Vector3(0f, -0.1f, 0f), new Vector3(0f, 0.2f, 0f), new Vector3(0.05f, 0f, 0f), 0f);
        }
        else if (name.StartsWith("staghorn"))
            for (int i = 0; i < 9; i++)
            {
                Vector3 foot = Round(i * 2.4f, 0.06f, 0f), tip = Round(i * 2.4f, 0.2f + 0.36f * U(1, i), 0.42f + 0.36f * U(2, i)), side = Round(i * 2.4f + 1.57f, 0.045f, 0f);
                int k = s.Corner(foot - side, Round(i * 2.4f, 0.6f, 0.6f), 0.55f, 0f, 0f);
                s.Corner(foot + side, Round(i * 2.4f, 0.6f, 0.6f), 0.55f, 0f, 0f);
                s.Corner(tip - side * 0.8f, Round(i * 2.4f - 0.7f, 0.4f, 0.8f), 0.95f, 0.35f, 0f);
                s.Corner(tip + side * 0.8f, Round(i * 2.4f + 0.7f, 0.4f, 0.8f), 0.95f, 0.35f, 0f);
                s.faces.AddRange(new[] { k, k + 1, k + 2, k + 1, k + 3, k + 2 });
            }
        else if (name.StartsWith("table") || name.StartsWith("brain"))
        {
            bool flat = name.StartsWith("table");
            int n = flat ? 9 : 7, mid = s.Corner(Vector3.up * (flat ? 0.44f : 0.6f), Vector3.up, 0.9f, 0f, 0f), first = s.at.Count;
            for (int j = 0; j < 2; j++)
                for (int i = 0; i < n; i++)
                {
                    float a = i * 2f * Mathf.PI / n, r = flat ? j == 0 ? 0.92f : 0.1f : j == 0 ? 0.5f : 0.58f;
                    s.Corner(Round(a, r, flat ? j == 0 ? 0.5f : 0f : j == 0 ? 0.42f : -0.1f), Round(a, flat ? 0.2f : 0.8f, flat ? 1f : 0.6f - j * 0.6f), j == 0 ? 0.95f : 0.55f, 0f, 0f);
                }
            for (int i = 0; i < n; i++)
            {
                int a = first + i, b = first + (i + 1) % n;
                s.faces.AddRange(new[] { mid, a, b, a, b, a + n, b, b + n, a + n });
            }
        }
        else if (name.StartsWith("lettuce")) Leaves(s, seed + 93, 5, 3, 1, 0f);
        else if (name.StartsWith("sponge"))
            for (int i = 0; i < 4; i++)
            {
                var foot = i == 0 ? Vector3.zero : Round(i * 1.9f, 0.2f, 0f);
                float high = 0.6f + 0.45f * U(3, i);
                s.Turned(foot, (Vector3.up + foot * 0.9f).normalized, 5, _ => 1f, (0.11f, -0.06f, 0.6f, 0f), (0.13f, high, 1f, 0.1f), (0.01f, high * 0.8f, 0.24f, 0f));
            }
        else return far;
        return s;
    }

    public static List<(string name, DeepShape near, DeepShape far, DeepShape speck)> All()
    {
        var all = new List<(string, DeepShape, DeepShape, DeepShape)>();
        void Add(string name, Func<bool, DeepShape> made)
        {
            var far = made(false);
            all.Add((name, made(true), far, Speck(name, far)));
        }
        for (int v = 0; v < 2; v++)
        {
            int seed = 32100 + v * 31;
            Add("staghorn" + v, f => Staghorn(seed, f));
            Add("table" + v, f => Table(seed, f));
            Add("brain" + v, f => Brain(seed, f));
            Add("fan" + v, f => Fan(seed, f));
            Add("sponge" + v, f => Sponge(seed, f));
            Add("lettuce" + v, f => Lettuce(seed, f));
            Add("weed" + v, f => Weed(seed, f));
        }
        Add("anemone", f => Anemone(32200, f));
        Add("kelp", f => Kelp(32210, f));
        Add("parrotfish", f => Fish(32220, f, 0.4f, 0.8f));
        Add("smallfish", f => Fish(32230, f, 0.3f, 0f));
        Add("shell", f => Shell(32240, f));
        Add("jar", f => Turned(f, new[] { 0.5f, 0.85f, 1f, 0.8f, 0.45f, 0.55f, 0.4f, 0.3f }, new[] { 0f, 0.35f, 0.8f, 1.3f, 1.6f, 1.75f, 1.72f, 1f }, 0.12f));
        Add("jar1", f => Turned(f, new[] { 0.32f, 0.5f, 0.72f, 0.78f, 0.5f, 0.24f, 0.22f, 0.34f, 0.2f }, new[] { 0f, 0.3f, 0.9f, 1.4f, 1.95f, 2.2f, 2.5f, 2.62f, 2.3f }, 0.4f));
        Add("basket", f => Turned(f, new[] { 0.7f, 0.86f, 0.92f, 1f, 1.02f, 0.92f, 0.8f, 0.2f }, new[] { 0f, 0.25f, 0.5f, 0.75f, 0.9f, 0.88f, 0.5f, 0.45f }, 0.35f));
        Add("float", f => Turned(f, new[] { 0.05f, 0.6f, 0.95f, 1f, 0.75f, 0.35f, 0.02f }, new[] { -1f, -0.75f, -0.3f, 0.2f, 0.7f, 0.95f, 1.02f }, 0.2f));
        Add("bladder", f => Turned(f, new[] { 0.04f, 0.2f, 0.7f, 1f, 0.9f, 0.5f, 0.02f }, new[] { -1.8f, -1.2f, -0.6f, 0.1f, 0.7f, 1.1f, 1.25f }, 0.1f));
        Add("star", f => Star(f));
        Add("spoon", f => Spoon(f));
        Add("hammock", f => Hammock(f));
        Add("bow", f => Bow(f));
        Add("broom", f => Broom(f));
        Add("cloth", f => Cloth(f));
        Add("wrap", f => Wrap(f));
        Add("lamp", f => Lamp(f, false));
        Add("cage", f => Lamp(f, true));
        return all;
    }
}
