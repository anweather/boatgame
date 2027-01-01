// The shapes the kit of steps is put together from (699): a rounded beam along a line, a slab with worn edges, the corners and their numbers, and the plain noise that roughens them.
using System.Collections.Generic;
using UnityEngine;

public class StepsSkin
{
    public const float OfEarth = 0f, OfWood = 0.25f, OfStone = 0.5f, OfRoot = 0.75f, OfLeaf = 1f;

    public readonly List<Vector3> verts = new(), normals = new();
    public readonly List<Color> told = new();
    public readonly List<Vector2> grain = new();
    public readonly List<int> tris = new();

    public static float Wavers(float x, float y, float z)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y), k = Mathf.FloorToInt(z);
        float u = x - i, v = y - j, w = z - k;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        w = w * w * (3f - 2f * w);
        float a = Mathf.Lerp(Seeded.Unit(i, j, k), Seeded.Unit(i + 1, j, k), u), b = Mathf.Lerp(Seeded.Unit(i, j + 1, k), Seeded.Unit(i + 1, j + 1, k), u);
        float c = Mathf.Lerp(Seeded.Unit(i, j, k + 1), Seeded.Unit(i + 1, j, k + 1), u), d = Mathf.Lerp(Seeded.Unit(i, j + 1, k + 1), Seeded.Unit(i + 1, j + 1, k + 1), u);
        return Mathf.Lerp(Mathf.Lerp(a, b, v), Mathf.Lerp(c, d, v), w) * 2f - 1f;
    }

    public static float Rough(Vector3 at, float size) => Wavers(at.x / size, at.y / size, at.z / size) * 0.65f + Wavers(at.x / size * 2.3f + 9f, at.y / size * 2.3f, at.z / size * 2.3f) * 0.35f;

    public int Corner(Vector3 at, Color what, Vector2 along)
    {
        verts.Add(at);
        normals.Add(Vector3.zero);
        told.Add(what);
        grain.Add(along);
        return verts.Count - 1;
    }

    public void Tri(int a, int b, int c)
    {
        tris.Add(a);
        tris.Add(b);
        tris.Add(c);
        var n = Vector3.Cross(verts[b] - verts[a], verts[c] - verts[a]);
        normals[a] += n;
        normals[b] += n;
        normals[c] += n;
    }

    public void Settled(int from)
    {
        for (int i = from; i < verts.Count; i++) normals[i] = normals[i].sqrMagnitude > 1e-16f ? normals[i].normalized : Vector3.up;
    }

    public void FacingUp(int first)
    {
        float up = 0f;
        for (int i = first; i < verts.Count; i++) up += normals[i].y;
        if (up >= 0f) return;
        Turned(first);
    }

    public void Turned(int first)
    {
        for (int i = 0; i + 2 < tris.Count; i += 3)
            if (tris[i] >= first)
            {
                int keep = tris[i + 1];
                tris[i + 1] = tris[i + 2];
                tris[i + 2] = keep;
            }
        for (int i = first; i < verts.Count; i++) normals[i] = -normals[i];
    }

    public void Slab(StepsLaid laid, Vector3 top, Vector2 ahead, List<Vector2> shape, float thick, float round, Vector2 tilt, int k, float half, float middle)
    {
        int n = shape.Count, first = verts.Count;
        var side = new Vector2(ahead.y, -ahead.x);
        float tone = 0.25f + 0.6f * Seeded.Unit(laid.seed + 77, k, 91);
        float[] shrink = { 0.93f, 1f, 0.995f, 0.965f, 0.9f, 0.55f }, down = { 1f, 0.72f, 0.3f, 0.07f, 0.012f, 0f };
        if (round > 0.2f) (shrink[3], shrink[4], shrink[5], down[2], down[3], down[4]) = (0.86f, 0.62f, 0.3f, 0.4f, 0.16f, 0.04f);
        Color Said(Vector2 p, float lift)
        {
            float far = Mathf.Abs(middle + p.x) / Mathf.Max(half, 0.2f), moss = laid.age * Mathf.Clamp01(far * 1.9f - 0.9f + 0.7f * Wavers(top.x * 2f + p.x * 3f, 5f, top.z * 2f + p.y * 3f) - 0.5f * laid.used * (1f - far)) * (0.35f + 0.65f * lift);
            return new Color(tone, moss, Mathf.Clamp01(1.1f - far) * lift * laid.used, OfStone);
        }
        for (int ring = 0; ring < 6; ring++)
            for (int j = 0; j < n; j++)
            {
                var p = shape[j] * shrink[ring];
                float gone = down[ring] * thick, worn = ring >= 3 ? 0.028f * laid.used * Mathf.Clamp01(1f - Mathf.Abs(middle + p.x) / Mathf.Max(half * 0.8f, 0.1f)) : 0f;
                var out_ = side * p.x + ahead * p.y;
                var at = new Vector3(top.x + out_.x, top.y - gone - worn + tilt.x * p.x + tilt.y * p.y, top.z + out_.y);
                float rough = Rough(at + Vector3.one * k, 0.16f) * (ring == 0 ? 0.01f : ring < 3 ? 0.028f : 0.011f);
                at += new Vector3(out_.normalized.x * rough, ring >= 3 ? rough : 0f, out_.normalized.y * rough);
                Corner(at, Said(p, ring >= 3 ? 1f : 0.3f), new Vector2(p.x, p.y + gone));
            }
        for (int ring = 0; ring < 5; ring++)
            for (int j = 0; j < n; j++)
            {
                int a = first + ring * n + j, b = first + ring * n + (j + 1) % n, c = a + n, d = b + n;
                Tri(a, c, b);
                Tri(b, c, d);
            }
        int mid = Corner(new Vector3(top.x, top.y - 0.02f * laid.used * (Mathf.Abs(middle) < half * 0.5f ? 1f : 0f), top.z), Said(Vector2.zero, 1f), Vector2.zero);
        for (int j = 0; j < n; j++) Tri(first + 5 * n + j, mid, first + 5 * n + (j + 1) % n);
        FacingUp(first);
        Settled(first);
    }

    public void Rounded(StepsLaid laid, List<Vector3> line, List<float> wide, int round, float square, PathStep step, float what, float tone, float rough)
    {
        int first = verts.Count;
        float gone = 0f;
        bool log = what == OfWood;
        for (int i = 0; i < line.Count; i++)
        {
            var way = (line[Mathf.Min(i + 1, line.Count - 1)] - line[Mathf.Max(i - 1, 0)]).normalized;
            if (i > 0) gone += (line[i] - line[i - 1]).magnitude;
            var up = Mathf.Abs(way.y) > 0.8f ? Vector3.right : Vector3.up;
            var side = Vector3.Cross(up, way).normalized;
            up = Vector3.Cross(way, side);
            float x = line.Count > 2 ? (i / (line.Count - 1f) * 2f - 1f) : 1f;
            for (int j = 0; j <= round; j++)
            {
                float turn = (j + 0.5f) * Mathf.PI * 2f / round, c = Mathf.Cos(turn), n = Mathf.Sin(turn);
                float far = Mathf.Pow(Mathf.Pow(Mathf.Abs(c), square) + Mathf.Pow(Mathf.Abs(n), square), -1f / square);
                var out_ = side * c + up * n;
                far *= 1f + rough * 1.6f * Rough(new Vector3(gone * 2.2f + step.k * 7.7f, j % round * 0.9f, step.own * 50f), 1f);
                if (log && n > 0.2f) far -= 0.22f * laid.used * Mathf.Clamp01(1f - x * x * 1.3f) * (n - 0.2f);
                if (i == 0 || i == line.Count - 1) far *= 0.94f;
                float topward = Mathf.Clamp01(n * 1.4f), moss = log ? laid.age * Mathf.Clamp01(Mathf.Abs(x) * 1.7f - 0.75f + 0.8f * Wavers(step.k * 1.7f, x * 3f, j * 0.35f)) * (0.4f + 0.6f * topward) : 0f;
                Corner(line[i] + out_ * (wide[i] * far), new Color(tone, moss, log ? topward * Mathf.Clamp01(1.25f - Mathf.Abs(x) * 1.1f) * laid.used : 0.3f, what), new Vector2(gone, turn * wide[i]));
            }
        }
        for (int i = 0; i + 1 < line.Count; i++)
            for (int j = 0; j < round; j++)
            {
                int a = first + i * (round + 1) + j, b = a + 1, c = a + round + 1, d = c + 1;
                Tri(a, b, c);
                Tri(b, d, c);
            }
        for (int i = 0; i < line.Count; i++)
        {
            int a = first + i * (round + 1), b = a + round;
            var both = normals[a] + normals[b];
            normals[a] = both;
            normals[b] = both;
        }
        for (int end = 0; end < 2; end++)
        {
            int row = first + (end == 0 ? 0 : line.Count - 1) * (round + 1), from = verts.Count;
            for (int j = 0; j < round; j++) Corner(verts[row + j], new Color(tone, 0f, 1f, what), new Vector2(-1f, wide[end == 0 ? 0 : line.Count - 1]));
            int mid = Corner(line[end == 0 ? 0 : line.Count - 1], new Color(tone, 0f, 1f, what), new Vector2(-1f, 0f));
            for (int j = 0; j < round; j++)
                if (end == 0) Tri(mid, from + (j + 1) % round, from + j);
                else Tri(mid, from + j, from + (j + 1) % round);
        }
        Settled(first);
    }
}
