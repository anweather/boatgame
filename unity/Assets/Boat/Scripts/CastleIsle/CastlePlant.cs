using System.Collections.Generic;
using UnityEngine;

// The strokes of a plant cut from the castle island's sheet (#1823, Kit/IslandSprayCastle): cards of leaves bent a little and lit by the crown they are part of, crowns out of clumps of cards, trunks and boughs wrapped in the sheet's bark. A corner holds its place on the sheet, how much sky reaches it, how loosely it hangs, whether it is leaf (cut by the picture), bark or plain colour. Metres, y up, the foot at 0.
public sealed class CastlePlant
{
    public enum Cell { Pine, PineBough, Blossom, Wild, Bud, Glossy, Bamboo, Bark }
    public const float Leaf = 1f, Wood = 0.35f, Plain0 = 0f;

    public readonly List<Vector3> at = new(), up = new();
    public readonly List<Vector2> on = new();
    public readonly List<Color> tint = new();
    public readonly List<float> open = new(), loose = new(), beat = new(), cut = new();
    public readonly List<int> tris = new();
    readonly int seed;
    int turn;

    public CastlePlant(int seed) => this.seed = seed;

    public int Triangles => tris.Count / 3;

    public float U() => Seeded.Unit(CastleIsleRock.Seed, seed, turn++);

    public float U(float a, float b) => Mathf.Lerp(a, b, U());

    public static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static Vector3 Round(float a) => new(Mathf.Sin(a), 0f, Mathf.Cos(a));

    int Corner(Vector3 p, Vector3 n, Cell cell, float u, float v, float sky, float hangs, float phase, float kind, Color c)
    {
        const float Edge = 0.006f;
        at.Add(p);
        up.Add(n.normalized);
        on.Add(new Vector2(((int)cell % 4 + Mathf.Clamp(u, Edge, 1f - Edge)) / 4f, ((int)cell / 4 + Mathf.Clamp(v, Edge, 1f - Edge)) / 2f));
        tint.Add(c);
        open.Add(Mathf.Clamp01(sky));
        loose.Add(hangs);
        beat.Add(phase);
        cut.Add(kind);
        return at.Count - 1;
    }

    void Tri(int a, int b, int c)
    {
        tris.Add(a);
        tris.Add(b);
        tris.Add(c);
    }

    public void Card(Cell cell, Vector3 foot, Vector3 way, Vector3 face, float length, float wide, Vector3 middle, Vector3 size, Color c, bool bent = true, float hangs = 0.6f)
    {
        way = way.normalized;
        var side = Vector3.Cross(way, face);
        side = side.sqrMagnitude > 1e-6f ? side.normalized : Vector3.Cross(way, Mathf.Abs(way.x) < 0.8f ? Vector3.right : Vector3.forward).normalized;
        var over = Vector3.Cross(side, way);
        float phase = U(), turned = U() < 0.5f ? -1f : 1f;
        int rows = bent ? 3 : 2, last = -1;
        for (int r = 0; r < rows; r++)
        {
            float v = r / (rows - 1f), half = bent ? v < 0.5f ? Mathf.Lerp(0.3f, 0.5f, v * 2f) : Mathf.Lerp(0.5f, 0.38f, v * 2f - 1f) : 0.48f;
            var mid = foot + way * (length * v) + over * (bent ? 0.1f * length * (1f - (2f * v - 1f) * (2f * v - 1f)) : 0f);
            int first = at.Count;
            for (int s = -1; s <= 1; s += 2)
            {
                var p = mid + side * (s * half * wide);
                var o = new Vector3((p.x - middle.x) / size.x, (p.y - middle.y) / size.y, (p.z - middle.z) / size.z);
                Corner(p, o.normalized * 1.1f + Vector3.up * 0.42f + over * 0.25f, cell, 0.5f + s * half * turned, v, 0.32f + 0.42f * Mathf.Clamp01(0.5f + 0.5f * o.y) + 0.30f * Mathf.Clamp01(o.magnitude - 0.35f), hangs * (0.2f + 0.8f * v), phase, Leaf, c);
            }
            if (last >= 0)
            {
                Tri(last, last + 1, first + 1);
                Tri(last, first + 1, first);
            }
            last = first;
        }
    }

    public void Clump(Cell cell, Vector3 mid, Vector3 size, int cards, float length, Vector3 crown, Vector3 whole, Color c, bool bent, float lift = 0.35f, float hangs = 0.6f)
    {
        float round = U(0f, 6.28f);
        for (int k = 0; k < cards; k++)
        {
            float a = round + k * 2.39996f + U(-0.3f, 0.3f), high = cards < 4 ? 0.1f : Mathf.Lerp(-0.45f, 0.95f, (k + 0.5f) / cards), out_ = Mathf.Sqrt(Mathf.Max(0f, 1f - high * high)), deep = U(0.25f, 0.62f), l = length * U(0.82f, 1.18f), tone = U(0.86f, 1.1f);
            var w = Round(a);
            var from = mid + V(w.x * out_ * size.x * deep, high * size.y * 0.62f, w.z * out_ * size.z * deep);
            var way = w + Vector3.up * (U(-0.1f, 0.9f) + lift - (high < 0f ? 0.4f : 0f)) + V(U(-0.35f, 0.35f), 0f, U(-0.35f, 0.35f));
            Card(cell, from - way.normalized * (l * 0.25f), way, Vector3.up + w * 0.45f + V(U(-0.75f, 0.75f), 0f, U(-0.75f, 0.75f)), l, l, crown, whole, new Color(c.r * tone, c.g * tone, c.b * tone, 1f), bent, hangs);
        }
    }

    public void Plain(Vector3 p, Vector3 n, Color c, float hangs) => Corner(p, n, Cell.Bark, 0.5f, 0.5f, 1f, hangs, 0.1f, Plain0, c);

    public void Join(int a, int b, int c, int d)
    {
        Tri(a, b, c);
        if (d != c) Tri(c, b, d);
    }

    public static Vector3 On(Vector3[] line, float t)
    {
        float x = Mathf.Clamp01(t) * (line.Length - 1);
        int i = Mathf.Min((int)x, line.Length - 2);
        float f = x - i;
        Vector3 p0 = line[Mathf.Max(i - 1, 0)], p1 = line[i], p2 = line[i + 1], p3 = line[Mathf.Min(i + 2, line.Length - 1)];
        return 0.5f * (2f * p1 + (p2 - p0) * f + (2f * p0 - 5f * p1 + 4f * p2 - p3) * (f * f) + (3f * p1 - p0 - 3f * p2 + p3) * (f * f * f));
    }

    public void Trunk(Vector3[] line, float thick, float thin, int rings, int sides, bool pine, Color c, float flare = 0.5f, float sky = 0.75f)
    {
        int first = at.Count;
        for (int k = 0; k <= rings; k++)
        {
            float t = k / (float)rings, r = Mathf.Lerp(thick, thin, Mathf.Pow(t, 0.8f)) * (1f + flare * Mathf.Pow(1f - t, 9f));
            Vector3 p = On(line, t), way = (On(line, Mathf.Min(1f, t + 0.03f)) - On(line, Mathf.Max(0f, t - 0.03f))).normalized, a = Vector3.Cross(way, Mathf.Abs(way.y) > 0.5f ? Vector3.right : Vector3.up).normalized, b = Vector3.Cross(a, way);
            for (int s = 0; s <= sides; s++)
            {
                float u = s / (float)sides, g = u * 2f * Mathf.PI;
                var n = a * Mathf.Cos(g) + b * Mathf.Sin(g);
                Corner(p + n * r, n + Vector3.up * 0.1f, Cell.Bark, (pine ? 0.53f : 0.01f) + u * 0.46f, 0.5f * Mathf.Abs(2f - k % 4), sky, 0f, 0f, Wood, c);
            }
        }
        for (int k = 0; k < rings; k++)
            for (int s = 0; s < sides; s++)
            {
                int p = first + k * (sides + 1) + s;
                Tri(p, p + sides + 1, p + 1);
                Tri(p + 1, p + sides + 1, p + sides + 2);
            }
    }

    public void Cane(Vector3[] line, float thick, float thin, int rings, int sides, Color c)
    {
        int first = at.Count;
        for (int k = 0; k <= rings; k++)
        {
            float t = k / (float)rings, r = Mathf.Lerp(thick, thin, t);
            var p = On(line, t);
            for (int s = 0; s <= sides; s++)
            {
                float g = s * 2f * Mathf.PI / sides;
                var n = V(Mathf.Cos(g), 0.05f, Mathf.Sin(g));
                Corner(p + n * r, n, Cell.Bark, 0.5f, 0.5f, 0.35f + 0.6f * t, t * 0.3f, 0f, Plain0, c * (k % 2 == 0 ? 0.92f : 1.06f));
            }
        }
        for (int k = 0; k < rings; k++)
            for (int s = 0; s < sides; s++)
            {
                int p = first + k * (sides + 1) + s;
                Tri(p, p + sides + 1, p + 1);
                Tri(p + 1, p + sides + 1, p + sides + 2);
            }
    }
}
