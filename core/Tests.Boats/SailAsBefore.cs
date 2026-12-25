// The sail's cloth and its rope work as they were summed before the sums that never change were kept (brief 341): what SailShape and SailTrim must still give, to the bit.
using System.Collections.Generic;
using UnityEngine;
using Shape = SailTrim.Shape;

public static class SailAsBefore
{
    const int Across = SailShape.Across, Up = SailShape.Up;
    const float Belly = SailShape.Belly, PanelBulge = SailShape.PanelBulge, RobandEvery = SailTrim.RobandEvery, ReefPointEvery = SailTrim.ReefPointEvery, ReefPointLong = SailTrim.ReefPointLong;
    const int RopeSides = SailTrim.RopeSides, RingSides = SailTrim.RingSides, PointSides = SailTrim.PointSides;
    static float[] ReefRows => SailTrim.ReefRows;

    public static void Cloth(Vector3[] points, bool square, float fill, float shiver, float wind, float time, SailShape.Hang hang, bool aback, float panel = 0f)
    {
        float full = Mathf.Abs(fill), side = fill >= 0f ? 1f : -1f;
        float slack = 1f - full;
        float looseFoot = square ? 1f : 0.08f;
        float wide = hang.Widest, tall = hang.y[Up] - hang.y[0];
        for (int j = 0; j <= Up; j++)
        {
            float rowWide = hang.wide[j], clear = hang.clear[j], ahead = clear < 0f ? -1f : 1f;
            for (int i = 0; i <= Across; i++)
            {
                float u = i / (float)Across, v = j / (float)Up;
                float hold, up, free, along;
                if (square)
                {
                    float out_ = Mathf.Abs(2f * u - 1f);
                    float corner = Mathf.Pow(out_, 3f) * Mathf.Pow(1f - v, 3f);
                    hold = (0.4f + 0.6f * Mathf.Cos(out_ * Mathf.PI * 0.5f)) * (1f - corner);
                    up = Mathf.Sin(Mathf.PI * 0.5f * Mathf.Pow(1f - v, 0.7f));
                    free = hold * up;
                    along = u - 0.5f;
                }
                else
                {
                    hold = Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.8f)) * (0.25f + 0.75f * u);
                    up = Mathf.Sin(Mathf.PI * Mathf.Lerp(looseFoot * 0.5f, 1f, v));
                    free = Mathf.Max(hold * up, u * (1f - v) * looseFoot);
                    along = u;
                }
                float x = side * full * rowWide * Belly * hold * (square ? up : 0.35f + 0.65f * up);
                x += slack * 0.035f * wide * free * Mathf.Sin(u * 9f + v * 1.3f + 0.9f * Mathf.Sin(time * 0.9f + v * 2f));
                x += shiver * wide * 0.07f * (0.3f + 0.7f * wind) * free * (Mathf.Sin(u * 11f - time * 17f + v * 2.5f) + 0.5f * Mathf.Sin(u * 19f - time * 29f - v * 4f));
                float edge = square ? (1f - v) * (1f - v) : u * u * (1f - Mathf.Abs(2f * v - 1f) * 0.5f);
                x += full * wind * wide * 0.012f * edge * Mathf.Sin((square ? u : v) * 14f - time * 21f + (square ? v : u) * 5f);
                if (panel > 0f)
                {
                    float across = square ? u * rowWide : v * tall;
                    float inPanel = across / panel - Mathf.Floor(across / panel);
                    x += side * full * PanelBulge * Mathf.Min(panel, 1f) * Mathf.Sin(Mathf.PI * inPanel) * (square ? hold * up : free);
                }
                float drawn = 1f - 0.035f * full * Mathf.Abs(along) * (square ? 2f : 1f) - 0.02f * slack * Mathf.Abs(along);
                float lift = square ? full * 0.05f * tall * (1f - v) * hold + SailShape.Arched(hang.arch, 2f * u - 1f, v) : 0f;
                float droop = square ? 0f : slack * looseFoot * 0.12f * tall * u * (1f - v) * (1f - v);
                if (aback)
                {
                    float off = Mathf.Abs(2f * u - 1f);
                    x *= Mathf.Clamp01(off * 2.4f) * (0.6f + 0.4f * off);
                }
                if (square && clear != 0f) x = ahead * Mathf.Max(ahead * x, -hang.back);
                points[j * (Across + 1) + i] = new Vector3(x + clear, hang.y[j] - droop + lift, -hang.luff - rowWide * along * drawn);
            }
        }
    }

    public static void Rope(Shape s, Vector3[] points, int across, int up, float wide, bool square, bool reefs, Vector3 yard, float yardRound)
    {
        s.Clear();
        float r = SailTrim.RopeRound(wide);
        var edge = new List<Vector3>();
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
                    Tube(s, new List<Vector3> { from, Vector3.Lerp(from, to, 0.5f) + new Vector3(face * r, 0f, 0f), to }, r * 0.45f, PointSides);
                }
            }
        }
    }

    static void Tube(Shape s, List<Vector3> line, float round, int sides)
    {
        int start = s.verts.Count;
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
                float t = k / (float)sides * Mathf.PI * 2f;
                var n = a * Mathf.Cos(t) + b * Mathf.Sin(t);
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
        var line = new List<Vector3>();
        for (int k = 0; k <= RingSides; k++)
        {
            float t = k / (float)RingSides * Mathf.PI * 2f;
            line.Add(middle + new Vector3(Mathf.Cos(t) * round, Mathf.Sin(t) * round, 0f));
        }
        Tube(s, line, rope, 4);
    }
}
