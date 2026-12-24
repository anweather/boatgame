// The three streets of the city under the sea (brief 316): currents, each a line of places one is carried along, that end where the next begins, so that all three make one ring: the Fall over the edge and down the wall, the Lamps along the deep street and through the dark way, the Breath round the market and up through the grotto's roof.
using System.Collections.Generic;
using UnityEngine;

public sealed class DeepCurrents
{
    public const float Pace = 1.9f, Wide = 2.2f, Step = 1f;

    public sealed class Line
    {
        public string name;
        public Vector3[] at;
        public float long_;
    }

    public readonly Line[] lines;

    public DeepCurrents()
    {
        lines = new[]
        {
            Laid("the Fall", new Vector3(13.5f, -5.9f, -26f), new Vector3(22f, -6.6f, -22f), new Vector3(34f, -7f, -17f), new Vector3(49f, -7.3f, -12f), DeepRock.OnWall(59f, -8.2f, 2f), DeepRock.OnWall(62f, -13f, 8.5f), DeepRock.OnWall(60f, -20f, 9.5f), DeepRock.OnWall(61f, -27f, 12f), DeepRock.OnWall(63f, -34f, 15f), DeepRock.OnWall(60f, -40f, 12f), DeepRock.OnWall(52f, -42.6f, 8.5f)),
            Laid("the Lamps", DeepRock.OnWall(52f, -42.6f, 8.5f), DeepRock.OnWall(36f, -42.8f, 7.6f), DeepRock.OnWall(20f, -42.6f, 8f), DeepRock.OnWall(4f, -42.8f, 8.6f), DeepRock.OnWall(-12f, -42.6f, 9f), DeepRock.OnWall(-28f, -43.2f, 9.6f), DeepRock.OnWall(-42f, -42.8f, 8f), new Vector3(-52f, -42.2f, 4f), new Vector3(-52f, -41.8f, -8f), new Vector3(-45f, -38f, -23f), new Vector3(-33f, -33f, -35f), new Vector3(-15f, -30.2f, -38f)),
            Laid("the Breath", new Vector3(-15f, -30.2f, -38f), new Vector3(-3f, -29.6f, -29f), new Vector3(12f, -28.8f, -23f), new Vector3(24f, -27.5f, -31f), new Vector3(23f, -25f, -45f), new Vector3(10f, -23f, -49f), new Vector3(1f, -20.5f, -41f), new Vector3(6f, -16f, -32f), new Vector3(10.6f, -9.8f, -27.5f), new Vector3(13.5f, -5.9f, -26f)),
        };
    }

    static Line Laid(string name, params Vector3[] by)
    {
        var fine = new List<Vector3>();
        for (int i = 0; i + 1 < by.Length; i++)
            for (int k = 0; k < 24; k++)
            {
                Vector3 a = by[Mathf.Max(0, i - 1)], b = by[i], c = by[i + 1], d = by[Mathf.Min(by.Length - 1, i + 2)];
                float t = k / 24f;
                fine.Add((b * 2f + (c - a) * t + (a * 2f - b * 5f + c * 4f - d) * (t * t) + (b * 3f - a - c * 3f + d) * (t * t * t)) * 0.5f);
            }
        fine.Add(by[^1]);
        var even = new List<Vector3> { fine[0] };
        float gone = 0f, whole = 0f;
        for (int i = 0; i + 1 < fine.Count; i++)
        {
            var ab = fine[i + 1] - fine[i];
            float m = ab.magnitude;
            whole += m;
            for (float s = Step - gone; s <= m; s += Step) even.Add(fine[i] + ab * (s / m));
            gone = (gone + m) % Step;
        }
        return new Line { name = name, at = even.ToArray(), long_ = whole };
    }

    public Vector3 At(Vector3 p, out float off)
    {
        var way = Nearest(p, out off);
        return way * (Pace * Mathf.Clamp01(1f - (off - Wide * 0.5f) / Wide));
    }

    public Vector3 Nearest(Vector3 p, out float off)
    {
        off = float.MaxValue;
        var way = Vector3.zero;
        foreach (var l in lines)
            for (int i = 0; i + 1 < l.at.Length; i++)
            {
                var ab = l.at[i + 1] - l.at[i];
                float t = DeepSums.Along(p, l.at[i], l.at[i + 1]), d = (p - l.at[i] - ab * t).magnitude;
                if (d >= off) continue;
                off = d;
                way = ab.normalized;
            }
        return way;
    }
}
