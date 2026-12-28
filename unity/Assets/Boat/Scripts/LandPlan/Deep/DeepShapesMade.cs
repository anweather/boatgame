// The small things of the city under the sea that do not grow on rock (brief 316): fish, shells, jars, floats, beds, brooms, cloths and lamps.
using System;
using UnityEngine;

public static partial class DeepShapes
{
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
}
