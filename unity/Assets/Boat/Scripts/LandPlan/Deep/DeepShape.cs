// One small shape of the city under the sea as corners and faces, and the ways to lay one: a tube along a line, a profile turned round, a sheet, an egg; a corner says how much of the thing's own colour it has and how far it gives to the water (brief 316).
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
