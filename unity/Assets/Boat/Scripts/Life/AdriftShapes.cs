// The small shapes the things adrift are drawn with (#1127, #1324), as plain points and triangles: each fits a box one long (z) and one wide (x), its top at 1 over the water and its foot a little under it, so a piece's length, width and height are the drawing's scale. A frond is a rib with leaflets, a coconut a round, a branch a stick with bunches of leaves, leaves and weed ragged low mounds, a plank a box; every face has its own points and looks outward.
using System.Collections.Generic;
using UnityEngine;

public sealed class AdriftShapes
{
    public readonly List<Vector3> points = new(), normals = new();
    public readonly List<int> triangles = new();
    readonly Vector3 inside;

    AdriftShapes(Vector3 inside) => this.inside = inside;

    static readonly Vector3 Under = new(0f, -4f, 0f);

    public static AdriftShapes Of(AdriftKind kind) =>
        kind == AdriftKind.Frond ? Frond() :
        kind == AdriftKind.Coconut ? Round() :
        kind == AdriftKind.Branch ? Branch() :
        kind == AdriftKind.Plank ? Box(new AdriftShapes(Vector3.zero), new Vector3(0.5f, 1f, 0.5f), -0.5f) :
        Mound(kind.id, kind == AdriftKind.Weed ? 11 : 7);

    void Face(Vector3 a, Vector3 b, Vector3 c)
    {
        var n = Vector3.Cross(b - a, c - a);
        if (n.sqrMagnitude < 1e-12f) return;
        n = n.normalized;
        if (Vector3.Dot(n, (a + b + c) / 3f - inside) < 0f)
        {
            (b, c) = (c, b);
            n = -n;
        }
        int at = points.Count;
        points.Add(a);
        points.Add(b);
        points.Add(c);
        for (int k = 0; k < 3; k++)
        {
            normals.Add(n);
            triangles.Add(at + k);
        }
    }

    static AdriftShapes Mound(int id, int sides)
    {
        var shape = new AdriftShapes(Under);
        var rim = new Vector3[sides];
        var crown = new Vector3[sides];
        for (int k = 0; k < sides; k++)
        {
            float turn = (k + 0.5f * Seeded.Unit(id, k, 1)) / sides * 2f * Mathf.PI, out_ = 0.5f * Mathf.Lerp(0.65f, 1f, Seeded.Unit(id, k, 2));
            var way = new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn));
            rim[k] = way * out_ + Vector3.up * -0.6f;
            crown[k] = way * (out_ * 0.7f) + Vector3.up * Mathf.Lerp(0.5f, 1f, Seeded.Unit(id, k, 3));
        }
        var top = Vector3.up;
        for (int k = 0; k < sides; k++)
        {
            int next = (k + 1) % sides;
            shape.Face(top, crown[k], crown[next]);
            shape.Face(crown[k], rim[k], rim[next]);
            shape.Face(crown[k], rim[next], crown[next]);
        }
        return shape;
    }

    static AdriftShapes Frond()
    {
        const int leaflets = 9;
        var shape = new AdriftShapes(Under);
        Vector3 Rib(float t) => new(0f, 1f - 1.1f * (2f * t - 1f) * (2f * t - 1f), t - 0.5f);
        for (int k = 0; k < leaflets; k++)
        {
            float from = 0.12f + 0.8f * k / leaflets, to = from + 0.8f * 0.7f / leaflets;
            float reach = 0.5f * Mathf.Sqrt(Mathf.Max(0.1f, 1f - Mathf.Abs(2f * from - 0.9f)));
            for (int side = -1; side <= 1; side += 2)
                shape.Face(Rib(from), Rib(to), new Vector3(side * reach, Rib(to).y - 0.5f, Mathf.Min(0.5f, to - 0.5f + 0.06f)));
        }
        for (int k = 0; k < 4; k++)
        {
            var wide = Vector3.right * 0.03f;
            Vector3 a = Rib(k / 4f), b = Rib((k + 1) / 4f);
            shape.Face(a - wide, b - wide, b + wide);
            shape.Face(a - wide, b + wide, a + wide);
        }
        return shape;
    }

    static AdriftShapes Round()
    {
        const int around = 7;
        const float half = 1.15f, middle = 1f - half;
        var shape = new AdriftShapes(new Vector3(0f, middle, 0f));
        Vector3 At(int ring, int k)
        {
            float up = ring * Mathf.PI / 4f, turn = 2f * Mathf.PI * k / around;
            return new Vector3(0.5f * Mathf.Sin(up) * Mathf.Sin(turn), middle + half * Mathf.Cos(up), 0.5f * Mathf.Sin(up) * Mathf.Cos(turn));
        }
        for (int ring = 0; ring < 4; ring++)
            for (int k = 0; k < around; k++)
            {
                shape.Face(At(ring, k), At(ring + 1, k), At(ring + 1, k + 1));
                shape.Face(At(ring, k), At(ring + 1, k + 1), At(ring, k + 1));
            }
        return shape;
    }

    static AdriftShapes Branch()
    {
        var shape = new AdriftShapes(Vector3.zero);
        Box(shape, new Vector3(0.05f, 0.3f, 0.5f), -0.3f);
        for (int k = 0; k < 6; k++)
        {
            float side = k % 2 == 0 ? 1f : -1f, z = Mathf.Lerp(-0.1f, 0.38f, k / 5f), high = Mathf.Lerp(0.55f, 1f, Seeded.Unit(2, k, 1));
            var middle = new Vector3(side * 0.26f, 0f, z);
            var top = middle + Vector3.up * high;
            var ring = new[] { new Vector3(-0.24f, 0f, 0f), new Vector3(0f, 0f, 0.11f), new Vector3(0.24f, 0f, 0f), new Vector3(0f, 0f, -0.11f) };
            var bunch = new AdriftShapes(middle - Vector3.up);
            for (int c = 0; c < 4; c++) bunch.Face(top, middle + ring[c], middle + ring[(c + 1) % 4]);
            shape.Join(bunch);
        }
        return shape;
    }

    void Join(AdriftShapes other)
    {
        int at = points.Count;
        points.AddRange(other.points);
        normals.AddRange(other.normals);
        foreach (int t in other.triangles) triangles.Add(at + t);
    }

    static AdriftShapes Box(AdriftShapes shape, Vector3 half, float foot)
    {
        Vector3 Corner(int k) => new((k & 1) == 0 ? -half.x : half.x, (k & 2) == 0 ? foot : half.y, (k & 4) == 0 ? -half.z : half.z);
        foreach (var (a, b, c, d) in new[] { (2, 3, 7, 6), (0, 1, 5, 4), (0, 1, 3, 2), (4, 5, 7, 6), (0, 2, 6, 4), (1, 3, 7, 5) })
        {
            shape.Face(Corner(a), Corner(b), Corner(c));
            shape.Face(Corner(a), Corner(c), Corner(d));
        }
        return shape;
    }
}
