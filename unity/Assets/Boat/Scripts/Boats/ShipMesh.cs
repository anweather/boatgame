using System.Collections.Generic;
using UnityEngine;

// The ship drawn (B261), the plan without the engine: every part of her parts list (ShipParts.All) as triangles, gathered a building-kit look at a time so she is drawn in as few pieces as she has looks: a box as six flat faces, a round spar or rope as an eight-sided log with its ends shut, a turned rail post as a six-sided one swelling at its middle, a ring (the wheel, a porthole's frame) as a sixteen-sided band, a cloth (a flag) as a thin box; each face's texture laid by its size in metres. ShipLook makes the meshes; ShipMeshTests (core) prove it.
public static class ShipMesh
{
    public const int RoundSides = 8, TurnedSides = 6, RingSides = 16;
    public const float TurnedSwell = 1.25f, RingBand = 0.3f, RingBandMost = 0.08f;

    public sealed class Piece
    {
        public readonly List<Vector3> vertices = new List<Vector3>();
        public readonly List<Vector3> normals = new List<Vector3>();
        public readonly List<Vector2> uvs = new List<Vector2>();
        public readonly List<int> triangles = new List<int>();
        public int Triangles => triangles.Count / 3;

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd, float width, float height)
        {
            int i = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            normals.Add(na); normals.Add(nb); normals.Add(nc); normals.Add(nd);
            uvs.Add(new Vector2(0f, 0f)); uvs.Add(new Vector2(width, 0f)); uvs.Add(new Vector2(width, height)); uvs.Add(new Vector2(0f, height));
            Triangle(i, i + 1, i + 2, na + nb + nc);
            Triangle(i, i + 2, i + 3, na + nc + nd);
        }

        void Triangle(int a, int b, int c, Vector3 facing)
        {
            bool turned = Vector3.Dot(Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]), facing) < 0f;
            triangles.Add(a);
            triangles.Add(turned ? c : b);
            triangles.Add(turned ? b : c);
        }

        public void Flat(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float width, float height, Vector3 outward)
        {
            var n = Vector3.Cross(b - a, d - a);
            n = n.sqrMagnitude > 1e-12f ? n.normalized : outward.normalized;
            if (Vector3.Dot(n, outward) < 0f) n = -n;
            Quad(a, b, c, d, n, n, n, n, width, height);
        }

        public void Fan(Vector3 middle, Vector3[] rim, Vector3 normal)
        {
            int m = vertices.Count;
            vertices.Add(middle); normals.Add(normal); uvs.Add(new Vector2(0.5f, 0.5f));
            for (int k = 0; k < rim.Length; k++)
            {
                vertices.Add(rim[k]); normals.Add(normal);
                float a = k * 2f * Mathf.PI / rim.Length;
                uvs.Add(new Vector2(0.5f + 0.5f * Mathf.Cos(a), 0.5f + 0.5f * Mathf.Sin(a)));
            }
            for (int k = 0; k < rim.Length; k++) Triangle(m, m + 1 + k, m + 1 + (k + 1) % rim.Length, normal);
        }
    }

    public const int HullAlong = 128, HullUp = 64;
    public const float HullSeaMargin = 0.03f;

    public static float HullBottom(BoatDesign d) => -d.depth - d.keelDepth;

    public static float HullTop(BoatDesign d) => Mathf.Max(HullPlan.TopAt(d, -d.length * 0.5f), HullPlan.TopAt(d, d.length * 0.5f));

    public static float[] HullHalves(BoatDesign d, out float most)
    {
        var halves = new float[HullAlong * HullUp];
        most = 0f;
        float bottom = HullBottom(d), top = HullTop(d);
        for (int j = 0; j < HullUp; j++)
            for (int i = 0; i < HullAlong; i++)
            {
                float z = (i + 0.5f) / HullAlong * d.length - d.length * 0.5f, y = bottom + (j + 0.5f) / HullUp * (top - bottom);
                float half = y > HullPlan.TopAt(d, z) ? HullPlan.HalfWidth(d, z) : HullPlan.HalfWidthAt(d, z, y);
                halves[j * HullAlong + i] = Mathf.Max(0f, half - HullSeaMargin);
                most = Mathf.Max(most, half);
            }
        for (int k = 0; k < halves.Length; k++) halves[k] = most > 0f ? halves[k] / most : 0f;
        return halves;
    }

    public static bool Inside(BoatDesign d, float[] halves, float most, Vector3 local)
    {
        float u = local.z / d.length + 0.5f, v = (local.y - HullBottom(d)) / (HullTop(d) - HullBottom(d));
        if (u <= 0f || u >= 1f || v <= 0f || v >= 1f) return false;
        int i = Mathf.Min(HullAlong - 1, (int)(u * HullAlong)), j = Mathf.Min(HullUp - 1, (int)(v * HullUp));
        return Mathf.Abs(local.x) < halves[j * HullAlong + i] * most;
    }

    public static SortedDictionary<KitLook, Piece> Build(IEnumerable<ShipParts.Part> parts)
    {
        var pieces = new SortedDictionary<KitLook, Piece>();
        foreach (var p in parts)
        {
            if (!pieces.TryGetValue(p.look, out var piece)) pieces[p.look] = piece = new Piece();
            Add(piece, p);
        }
        return pieces;
    }

    public static void Add(Piece piece, ShipParts.Part p)
    {
        switch (p.shape)
        {
            case ShipParts.Shape.Round: Log(piece, p, RoundSides, 1f); break;
            case ShipParts.Shape.Turned: Log(piece, p, TurnedSides, TurnedSwell); break;
            case ShipParts.Shape.Ring: Ring(piece, p); break;
            default: Box(piece, p); break;
        }
    }

    static void Box(Piece piece, ShipParts.Part p)
    {
        var c = p.Corners();
        float x = p.size.x, y = p.size.y, z = p.size.z;
        piece.Flat(c[0], c[4], c[6], c[2], z, y, -p.Right);
        piece.Flat(c[1], c[3], c[7], c[5], y, z, p.Right);
        piece.Flat(c[0], c[1], c[5], c[4], x, z, -p.Up);
        piece.Flat(c[2], c[6], c[7], c[3], z, x, p.Up);
        piece.Flat(c[0], c[2], c[3], c[1], y, x, -p.Forward);
        piece.Flat(c[4], c[5], c[7], c[6], x, y, p.Forward);
    }

    static Vector3 Around(ShipParts.Part p, int k, int sides, float swell)
    {
        float a = k * 2f * Mathf.PI / sides;
        return p.Right * (Mathf.Cos(a) * p.size.x * 0.5f * swell) + p.Up * (Mathf.Sin(a) * p.size.y * 0.5f * swell);
    }

    static void Log(Piece piece, ShipParts.Part p, int sides, float swell)
    {
        var half = p.Forward * (p.size.z * 0.5f);
        float round = Mathf.PI * (p.size.x + p.size.y) * 0.5f / sides;
        var rings = swell > 1f ? new[] { (-1f, 1f), (0f, swell), (1f, 1f) } : new[] { (-1f, 1f), (1f, 1f) };
        for (int r = 0; r + 1 < rings.Length; r++)
        {
            var from = p.at + half * rings[r].Item1;
            var to = p.at + half * rings[r + 1].Item1;
            float length = (to - from).magnitude;
            for (int k = 0; k < sides; k++)
            {
                var a0 = Around(p, k, sides, rings[r].Item2);
                var a1 = Around(p, k + 1, sides, rings[r].Item2);
                var b0 = Around(p, k, sides, rings[r + 1].Item2);
                var b1 = Around(p, k + 1, sides, rings[r + 1].Item2);
                piece.Quad(from + a0, from + a1, to + b1, to + b0, a0.normalized, a1.normalized, b1.normalized, b0.normalized, round, length);
            }
        }
        var back = new Vector3[sides];
        var front = new Vector3[sides];
        for (int k = 0; k < sides; k++)
        {
            back[k] = p.at - half + Around(p, k, sides, 1f);
            front[k] = p.at + half + Around(p, k, sides, 1f);
        }
        piece.Fan(p.at - half, back, -p.Forward);
        piece.Fan(p.at + half, front, p.Forward);
    }

    static void Ring(Piece piece, ShipParts.Part p)
    {
        float outer = Mathf.Min(p.size.x, p.size.y) * 0.5f;
        float inner = outer - Mathf.Min(RingBandMost, outer * RingBand);
        var half = p.Forward * (p.size.z * 0.5f);
        Vector3 At(int k, float r)
        {
            float a = k * 2f * Mathf.PI / RingSides;
            return p.Right * (Mathf.Cos(a) * r) + p.Up * (Mathf.Sin(a) * r);
        }
        float step = 2f * Mathf.PI * outer / RingSides, band = outer - inner;
        for (int k = 0; k < RingSides; k++)
        {
            Vector3 o0 = At(k, outer), o1 = At(k + 1, outer), i0 = At(k, inner), i1 = At(k + 1, inner);
            piece.Quad(p.at - half + o0, p.at - half + o1, p.at + half + o1, p.at + half + o0, o0.normalized, o1.normalized, o1.normalized, o0.normalized, step, p.size.z);
            piece.Quad(p.at - half + i1, p.at - half + i0, p.at + half + i0, p.at + half + i1, -i1.normalized, -i0.normalized, -i0.normalized, -i1.normalized, step, p.size.z);
            piece.Flat(p.at + half + o0, p.at + half + o1, p.at + half + i1, p.at + half + i0, step, band, p.Forward);
            piece.Flat(p.at - half + o1, p.at - half + o0, p.at - half + i0, p.at - half + i1, step, band, -p.Forward);
        }
    }
}
