using System.Collections.Generic;
using UnityEngine;

// A sail's rope work as drawn (C180), in plain sums over its cloth's points (SailShape): the bolt rope sewn round its edges, the robands lashing its head to the yard every RobandEvery metres, and on a canvas square sail two rows of reef points, short ties hanging on both faces; rebuilt with the cloth each time it is shaped, so the rope follows the belly and the luff.
public static class SailTrim
{
    public const int RopeSides = 5, RingSides = 7, PointSides = 3;
    public const float RobandEvery = 0.4f, ReefPointEvery = 0.32f, ReefPointLong = 0.13f;
    public static readonly float[] ReefRows = { 0.14f, 0.27f };

    public sealed class Shape
    {
        public readonly List<Vector3> verts = new(), normals = new();
        public readonly List<Vector2> uvs = new();
        public readonly List<int> tris = new();
        internal readonly List<Vector3> line = new();

        public void Clear()
        {
            verts.Clear();
            normals.Clear();
            uvs.Clear();
            tris.Clear();
        }
    }

    static readonly Vector2[][] Rounds = System.Array.ConvertAll(new[] { 0, 1, 2, 3, 4, 5, 6, 7 }, sides =>
    {
        var round = new Vector2[sides + 1];
        for (int k = 0; k <= sides && sides > 0; k++)
        {
            float t = k / (float)sides * Mathf.PI * 2f;
            round[k] = new Vector2(Mathf.Cos(t), Mathf.Sin(t));
        }
        return round;
    });

    public static float RopeRound(float wide) => Mathf.Clamp(wide * 0.004f, 0.009f, 0.02f);

    public static void Build(Shape s, Vector3[] points, int across, int up, float wide, bool square, bool reefs, Vector3 yard, float yardRound)
    {
        s.Clear();
        float r = RopeRound(wide);
        var edge = s.line;
        edge.Clear();
        for (int i = 0; i <= across; i++) edge.Add(points[i]);
        for (int j = 1; j <= up; j++) edge.Add(points[j * (across + 1) + across]);
        for (int i = across - 1; i >= 0; i--) edge.Add(points[up * (across + 1) + i]);
        for (int j = up - 1; j >= 0; j--) edge.Add(points[j * (across + 1)]);
        Tube(s, edge, r, RopeSides);
        int bands = Mathf.Max(2, Mathf.RoundToInt(wide / RobandEvery));
        int last = -1;
        for (int b = 0; b <= bands; b++)
        {
            float f = b / (float)bands;
            int i = Mathf.Clamp(Mathf.RoundToInt(f * across), 0, across);
            if (i == last) continue;
            last = i;
            var head = points[up * (across + 1) + i];
            Ring(s, new Vector3(yard.x, yard.y, head.z), yardRound * 0.5f + r * 0.9f, r * 0.8f);
        }
        if (!square || !reefs) return;
        foreach (float row in ReefRows)
        {
            int j = Mathf.Clamp(Mathf.RoundToInt(row * up), 1, up - 1);
            int count = Mathf.Max(2, Mathf.RoundToInt(wide / ReefPointEvery));
            for (int k = 1; k < count; k++)
            {
                float f = k / (float)count * across;
                int i = Mathf.Clamp(Mathf.FloorToInt(f), 0, across - 1);
                var at = Vector3.Lerp(points[j * (across + 1) + i], points[j * (across + 1) + i + 1], f - i);
                for (int face = -1; face <= 1; face += 2)
                {
                    var from = at + new Vector3(face * r * 1.4f, 0f, 0f);
                    var to = from + new Vector3(face * r * 1.2f, -ReefPointLong, ((k % 2) - 0.5f) * 0.03f);
                    var tie = s.line;
                    tie.Clear();
                    tie.Add(from);
                    tie.Add(Vector3.Lerp(from, to, 0.5f) + new Vector3(face * r, 0f, 0f));
                    tie.Add(to);
                    Tube(s, tie, r * 0.45f, PointSides);
                }
            }
        }
    }

    static void Tube(Shape s, List<Vector3> line, float round, int sides)
    {
        int start = s.verts.Count;
        var turned = Rounds[sides];
        float run = 0f;
        var a = Vector3.zero;
        for (int p = 0; p < line.Count; p++)
        {
            var along = (line[Mathf.Min(p + 1, line.Count - 1)] - line[Mathf.Max(p - 1, 0)]).normalized;
            if (along.sqrMagnitude < 1e-8f) along = Vector3.up;
            var carried = a - along * Vector3.Dot(a, along);
            if (carried.sqrMagnitude < 1e-6f) carried = Vector3.Cross(along, Mathf.Abs(along.x) < 0.9f ? Vector3.right : Vector3.up);
            a = carried.normalized;
            var b = Vector3.Cross(along, a);
            if (p > 0) run += Vector3.Distance(line[p], line[p - 1]);
            for (int k = 0; k <= sides; k++)
            {
                var n = a * turned[k].x + b * turned[k].y;
                s.verts.Add(line[p] + n * round);
                s.normals.Add(n);
                s.uvs.Add(new Vector2(k / (float)sides * 0.25f, run * 2f));
            }
        }
        for (int p = 0; p + 1 < line.Count; p++)
            for (int k = 0; k < sides; k++)
            {
                int a0 = start + p * (sides + 1) + k, a1 = a0 + 1, b0 = a0 + sides + 1, b1 = b0 + 1;
                s.tris.Add(a0); s.tris.Add(b0); s.tris.Add(a1);
                s.tris.Add(a1); s.tris.Add(b0); s.tris.Add(b1);
            }
        Cap(s, line[0], line[0] - line[Mathf.Min(1, line.Count - 1)], start, sides);
        Cap(s, line[^1], line[^1] - line[Mathf.Max(line.Count - 2, 0)], start + (line.Count - 1) * (sides + 1), sides);
    }

    static void Cap(Shape s, Vector3 end, Vector3 outward, int ring, int sides)
    {
        int middle = s.verts.Count;
        var n = outward.sqrMagnitude > 1e-12f ? outward.normalized : Vector3.up;
        s.verts.Add(end);
        s.normals.Add(n);
        s.uvs.Add(Vector2.zero);
        for (int k = 0; k < sides; k++)
        {
            int a = ring + k, b = ring + k + 1;
            bool outward_ = Vector3.Dot(Vector3.Cross(s.verts[a] - end, s.verts[b] - end), n) > 0f;
            s.tris.Add(middle); s.tris.Add(outward_ ? a : b); s.tris.Add(outward_ ? b : a);
        }
    }

    static void Ring(Shape s, Vector3 middle, float round, float rope)
    {
        var line = s.line;
        line.Clear();
        for (int k = 0; k <= RingSides; k++)
        {
            var way = Rounds[RingSides][k];
            line.Add(middle + new Vector3(way.x * round, way.y * round, 0f));
        }
        Tube(s, line, rope, 4);
    }
}
