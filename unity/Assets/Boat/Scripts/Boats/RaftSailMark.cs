using System.Collections.Generic;
using UnityEngine;
using static RaftMade;

// The crew's mark on the raft's sail (RaftMade, RaftMark): each mark as strokes, laid as flat four-cornered pieces on the cloth where it hangs.
public static class RaftSailMark
{
    public static readonly (Vector2[] line, float wide, float ends, bool red)[][] Marks =
    {
        new[]
        {
            (new Vector2[] { new(0.03f, -0.29f), new(0.01f, -0.14f), new(-0.01f, 0.04f), new(0f, 0.2f) }, 0.3f, 0.07f, true),
            (new Vector2[] { new(0.03f, 0.12f), new(-0.12f, 0.2f), new(-0.33f, 0.3f), new(-0.5f, 0.47f) }, 0.2f, 0.1f, true),
            (new Vector2[] { new(-0.03f, 0.12f), new(0.12f, 0.2f), new(0.34f, 0.31f), new(0.51f, 0.49f) }, 0.2f, 0.1f, true),
            (new Vector2[] { new(-0.56f, -0.34f), new(-0.38f, -0.26f), new(-0.2f, -0.34f), new(0f, -0.27f), new(0.2f, -0.35f), new(0.38f, -0.27f), new(0.56f, -0.34f) }, 0.055f, 0.055f, false),
        },
        new[]
        {
            (Circle(0.27f, 0f, 0f, 13), 0.08f, 0.08f, true),
            (Circle(0.065f, 0f, 0f, 9), 0.13f, 0.13f, true),
            (new Vector2[] { new(0f, 0.36f), new(0.02f, 0.54f) }, 0.06f, 0.06f, true),
            (new Vector2[] { new(0.26f, 0.26f), new(0.4f, 0.38f) }, 0.06f, 0.06f, true),
            (new Vector2[] { new(-0.26f, 0.26f), new(-0.39f, 0.39f) }, 0.06f, 0.06f, true),
            (new Vector2[] { new(0.36f, 0f), new(0.54f, 0.01f) }, 0.06f, 0.06f, true),
            (new Vector2[] { new(-0.36f, 0f), new(-0.53f, -0.02f) }, 0.06f, 0.06f, true),
            (new Vector2[] { new(-0.56f, -0.42f), new(-0.3f, -0.36f), new(0f, -0.43f), new(0.3f, -0.36f), new(0.56f, -0.42f) }, 0.05f, 0.05f, false),
        },
        new[]
        {
            (new Vector2[] { new(-0.1f, 0.44f), new(0.08f, 0.38f), new(0.12f, 0.2f), new(0.09f, -0.1f), new(0f, -0.32f), new(-0.18f, -0.38f), new(-0.32f, -0.26f), new(-0.34f, -0.08f) }, 0.09f, 0.09f, true),
            (new Vector2[] { new(-0.34f, -0.08f), new(-0.22f, -0.15f) }, 0.07f, 0.07f, true),
            (new Vector2[] { new(0.28f, 0.36f), new(0.4f, 0.2f), new(0.28f, 0.04f) }, 0.05f, 0.05f, false),
            (new Vector2[] { new(0.42f, 0.36f), new(0.54f, 0.2f), new(0.42f, 0.04f) }, 0.05f, 0.05f, false),
        },
    };

    static Vector2[] Circle(float round, float x, float y, int parts)
    {
        var line = new Vector2[parts + 1];
        for (int i = 0; i <= parts; i++) line[i] = new Vector2(x + round * Mathf.Cos(2f * Mathf.PI * i / parts + 0.4f), y + round * Mathf.Sin(2f * Mathf.PI * i / parts + 0.4f));
        return line;
    }

    static List<Vector2> Rounded(Vector2[] line, int parts)
    {
        var points = new List<Vector2>();
        for (int i = 0; i + 1 < line.Length; i++)
        {
            Vector2 a = line[Mathf.Max(i - 1, 0)], b = line[i], c = line[i + 1], e = line[Mathf.Min(i + 2, line.Length - 1)];
            for (int j = 0; j < parts; j++)
            {
                float t = j / (float)parts;
                points.Add((b * 2f + (c - a) * t + (a * 2f - b * 5f + c * 4f - e) * (t * t) + (b * 3f - a - c * 3f + e) * (t * t * t)) * 0.5f);
            }
        }
        points.Add(line[line.Length - 1]);
        return points;
    }

    const float MarkSize = 2.15f, MarkHigh = 0.53f;

    public static void Lay(RaftSkins s, RaftDressed d)
    {
        var sail = RaftKeeps.Sail(d.boom, d.fill, false, d.tuck);
        const int across = SailShape.Across, up = SailShape.Up;
        Vector3 On(Vector2 at)
        {
            float u = at.x * across, v = at.y * up;
            int i = (int)u, j = (int)v;
            Vector3 a = sail[j * (across + 1) + i], b = sail[j * (across + 1) + i + 1], c = sail[(j + 1) * (across + 1) + i], e = sail[(j + 1) * (across + 1) + i + 1];
            return Vector3.Lerp(Vector3.Lerp(a, b, u - i), Vector3.Lerp(c, e, u - i), v - j);
        }
        var n = RaftKeeps.SailTurn(d.boom) * Vector3.right;
        foreach (var (look, p, q, r, t) in OnSail(d.mark))
        {
            Vector3 a = On(p), b = On(q), c = On(r), e = On(t);
            foreach (int face in new[] { -1, 1 })
            {
                var off = n * (0.018f * face);
                s.Triangle(look, a + off, b + off, c + off, n * face);
                s.Triangle(look, a + off, c + off, e + off, n * face);
            }
        }
    }

    public static IEnumerable<(string look, Vector2 a, Vector2 b, Vector2 c, Vector2 e)> OnSail(int mark, int fine = 1)
    {
        static Vector2 On(Vector2 m) => new(Mathf.Clamp(0.5f + m.x * MarkSize / RaftKeeps.Wide, 0f, 0.9999f), Mathf.Clamp(MarkHigh + m.y * MarkSize / RaftKeeps.Tall, 0f, 0.9999f));
        var marks = Marks[Mathf.Abs(mark) % Marks.Length];
        for (int k = 0; k < marks.Length; k++)
        {
            var (line, wide, ends, red) = marks[k];
            string look = red ? CityLooks.MarkRed : CityLooks.MarkBlack;
            bool closed = (line[0] - line[line.Length - 1]).sqrMagnitude < 1e-6f;
            var points = Rounded(line, (line.Length > 8 ? 2 : 4) * fine);
            for (int i = 0; i + 1 < points.Count; i++)
            {
                Vector2 Side(int n)
                {
                    int last = points.Count - 1;
                    var way = points[n == last && closed ? 1 : Mathf.Min(n + 1, last)] - points[n == 0 && closed ? last - 1 : Mathf.Max(n - 1, 0)];
                    way = way.normalized;
                    float end = closed ? 1f : Mathf.Min(1f, 0.4f + 0.3f * Mathf.Min(n, last - n));
                    return new Vector2(-way.y, way.x) * (Mathf.Lerp(wide, ends, n / (points.Count - 1f)) * 0.5f * end * (1f + 0.09f * Off(k * 100 + (closed && n == last ? 0 : n / fine), 60) * (fine > 1 ? 0.4f : 1f)));
                }
                Vector2 s0 = Side(i), s1 = Side(i + 1);
                yield return (look, On(points[i] - s0), On(points[i] + s0), On(points[i + 1] + s1), On(points[i + 1] - s1));
            }
        }
    }
}
