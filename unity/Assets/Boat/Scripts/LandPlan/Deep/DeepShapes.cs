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
                    float a = (i % round) * 2f * Mathf.PI / round, t = j / (float)rings, r = t * (0.85f + 0.22f * GorgeNoise.At(Mathf.Cos(a) * 1.7f, Mathf.Sin(a) * 1.7f, 0f, seed));
                    float y = 0.42f + 0.1f * t * t + 0.05f * GorgeNoise.At(Mathf.Cos(a) * r * 4f, 3f, Mathf.Sin(a) * r * 4f, seed) - face * 0.05f * (1.2f - t);
                    s.Corner(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r), new Vector3(-Mathf.Cos(a) * 0.2f, face == 0 ? 1f : -1f, -Mathf.Sin(a) * 0.2f), face == 0 ? 0.75f + 0.25f * t : 0.45f, j == rings ? 0.45f : 0f, 0f);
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
        s.Egg(new Vector3(0f, 0.1f, 0f), new Vector3(0.62f, 0.5f, 0.58f), fine ? 26 : 10, fine ? 16 : 6, 1f, 0f, 0f, d =>
        {
            float g = Mathf.Abs(GorgeNoise.At(d.x * 5.5f, d.y * 5.5f, d.z * 5.5f, seed)) + 0.5f * Mathf.Abs(GorgeNoise.At(d.x * 11f, d.y * 11f, d.z * 11f, seed + 1));
            return 0.93f + 0.15f * Mathf.Min(g, 0.6f) + 0.12f * GorgeNoise.At(d.x * 1.6f, d.y * 1.6f, d.z * 1.6f, seed + 2);
        });
        return s;
    }

    static DeepShape Fan(int seed, bool fine)
    {
        var s = new DeepShape();
        int count = 0;
        void Vein(Vector3 at, float a, float long_, float thick, int deep)
        {
            int me = count++;
            var way = new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0.12f * (U(seed, me) - 0.5f));
            var line = Curve(at, way, long_, new Vector3((U(seed, me + 500) - 0.5f) * 0.5f, 0.1f, 0f), 3);
            s.Tube(line, t => thick * (1f - 0.4f * t), 3, 0.9f, 0f, t => 0.25f * (at.y + long_ * t), false);
            if (deep == 0) return;
            for (int i = 0; i < 2 + (deep > 1 ? 1 : 0); i++) Vein(line[i == 2 ? 1 : 2], a + (i == 0 ? -1f : i == 1 ? 1f : (me & 1) == 0 ? -1.4f : 1.4f) * (0.3f + 0.22f * U(seed, me + i + 700)), long_ * 0.78f, thick * 0.66f, deep - 1);
        }
        Vein(Vector3.zero, 0f, 0.3f, 0.035f, fine ? 4 : 2);
        return s;
    }

    static DeepShape Sponge(int seed, bool fine)
    {
        var s = new DeepShape();
        int sides = fine ? 9 : 5;
        for (int i = 0; i < 5; i++)
        {
            float a = i * 1.257f + U(seed, i), high = 0.45f + 0.75f * U(seed, 10 + i), r = 0.09f + 0.05f * U(seed, 20 + i);
            var foot = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (i == 0 ? 0f : 0.2f);
            var way = (Vector3.up + foot * 0.8f).normalized;
            s.Tube(Curve(foot, way, high, Vector3.zero, fine ? 6 : 3), t => r * (0.8f + 0.35f * t + 0.05f * Mathf.Sin(t * 30f)), sides, 1f, 0.2f, Still, false);
            s.Tube(Curve(foot + way * high, -way, high * 0.4f, Vector3.zero, 2), t => r * (0.97f - 0.25f * t), sides, 0.3f, 0f, Still, false);
        }
        return s;
    }

    static DeepShape Lettuce(int seed, bool fine)
    {
        var s = new DeepShape();
        for (int l = 0; l < 7; l++)
        {
            float a0 = l * 0.9f + U(seed, l), tilt = 0.35f + 0.5f * U(seed, 10 + l);
            int n = fine ? 9 : 4, m = fine ? 4 : 2, first = s.at.Count;
            for (int j = 0; j <= m; j++)
                for (int i = 0; i <= n; i++)
                {
                    float a = a0 + (i / (float)n - 0.5f) * 1.9f, t = j / (float)m, r = 0.12f + 0.5f * t * tilt + 0.05f * Mathf.Sin(i * 2.1f + l) * t;
                    s.Corner(new Vector3(Mathf.Cos(a) * r, 0.6f * t * (1.15f - tilt * 0.7f), Mathf.Sin(a) * r), new Vector3(-Mathf.Cos(a), 0.7f, -Mathf.Sin(a)), 0.55f + 0.45f * t, j == m ? 0.5f : 0f, 0f);
                }
            for (int j = 0; j < m; j++)
                for (int i = 0; i < n; i++)
                {
                    int a = first + j * (n + 1) + i;
                    s.faces.AddRange(new[] { a, a + 1, a + n + 1, a + 1, a + n + 2, a + n + 1 });
                }
        }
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
        if (name.StartsWith("fan"))
            for (int i = 0; i < 11; i++)
            {
                float a = -1.05f + 0.21f * i, r = 0.78f + 0.2f * U(4, i), b = a + 0.12f;
                var root = new Vector3(Mathf.Sin(a) * 0.1f, 0.08f, 0f);
                int k = s.Corner(root, Vector3.forward, 0.6f, 0f, 0f);
                s.Corner(new Vector3(Mathf.Sin(a) * r, 0.05f + Mathf.Cos(a) * r, 0f), Vector3.forward, 1f, 0f, 0.2f);
                s.Corner(new Vector3(Mathf.Sin(b) * r * 0.9f, 0.05f + Mathf.Cos(b) * r * 0.9f, 0.02f), Vector3.forward, 0.85f, 0f, 0.2f);
                s.faces.AddRange(new[] { k, k + 1, k + 2 });
            }
        else if (name.StartsWith("staghorn"))
            for (int i = 0; i < 10; i++) Blade(Round(i * 2.4f, 0.08f, 0f), Round(i * 2.4f, 0.32f + 0.32f * U(1, i), 0.45f + 0.4f * U(2, i)), Round(i * 2.4f + 1.57f, 0.07f, 0f), 0f);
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
        else if (name.StartsWith("lettuce"))
            for (int i = 0; i < 7; i++)
            {
                float a = i * 0.9f, b = a + 0.9f;
                int k = s.Corner(Round(a, 0.12f, 0f), Vector3.up, 0.55f, 0f, 0f);
                s.Corner(Round(b, 0.12f, 0f), Vector3.up, 0.55f, 0f, 0f);
                s.Corner(Round(a - 0.1f, 0.5f, 0.42f + 0.12f * U(5, i)), Vector3.up - Round(a, 0.8f, 0f), 1f, 0.2f, 0f);
                s.Corner(Round(b - 0.2f, 0.46f, 0.36f + 0.12f * U(6, i)), Vector3.up - Round(b, 0.8f, 0f), 0.95f, 0.2f, 0f);
                s.faces.AddRange(new[] { k, k + 1, k + 2, k + 1, k + 3, k + 2 });
            }
        else if (name.StartsWith("sponge"))
            for (int i = 0; i < 5; i++)
            {
                var foot = i == 0 ? Vector3.zero : Round(i * 1.257f, 0.2f, 0f);
                s.Tube(new[] { foot, foot * 1.8f + Vector3.up * (0.6f + 0.5f * U(3, i)) }, t => 0.11f + 0.03f * t, 4, 1f, 0.2f, Still, false);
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
        Add("basket", f => Turned(f, new[] { 0.7f, 0.86f, 0.92f, 1f, 1.02f, 0.92f, 0.8f, 0.2f }, new[] { 0f, 0.25f, 0.5f, 0.75f, 0.9f, 0.88f, 0.5f, 0.45f }, 0.35f));
        Add("float", f => Turned(f, new[] { 0.05f, 0.6f, 0.95f, 1f, 0.75f, 0.35f, 0.02f }, new[] { -1f, -0.75f, -0.3f, 0.2f, 0.7f, 0.95f, 1.02f }, 0.2f));
        Add("bladder", f => Turned(f, new[] { 0.04f, 0.2f, 0.7f, 1f, 0.9f, 0.5f, 0.02f }, new[] { -1.8f, -1.2f, -0.6f, 0.1f, 0.7f, 1.1f, 1.25f }, 0.1f));
        Add("star", f => Star(f));
        Add("spoon", f => Spoon(f));
        Add("hammock", f => Hammock(f));
        Add("bow", f => Bow(f));
        Add("lamp", f => Lamp(f, false));
        Add("cage", f => Lamp(f, true));
        return all;
    }
}
