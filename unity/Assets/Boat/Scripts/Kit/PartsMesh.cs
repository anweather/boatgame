using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Building-kit parts as triangles (B261, C175; R41 moved it down from the boats, where it was ShipMesh): each part by its shape (a box as six flat faces, a wooden look's box as a plank laid in one strip of the look's painted planks chosen by its key, a round spar or rope as an eight-sided log with its ends shut, a turned post swelling at its middle, a ring, a band, a hewn log, a rope's turn, a blade, a cask), gathered a look at a time, wet or dry by a height handed in, and the tarred look's faces shaded smooth across its pieces. ShipMesh hands in the ship's keys and waterline; PartsDrawn makes Unity's meshes of it.
public static class PartsMesh
{
    public const int RoundSides = 8, TurnedSides = 6, RingSides = 16, CaskSides = 12;
    public const float TurnedSwell = 1.25f, RingBand = 0.3f, RingBandMost = 0.08f;
    public const float CaskSwell = 1.16f, BoardPitch = 0.2f;
    public const int TwistSteps = 2;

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

        public void Faced(int i, Vector3 facing)
        {
            Triangle(i, i + 1, i + 2, facing);
            Triangle(i, i + 2, i + 3, facing);
        }

        void Triangle(int a, int b, int c, Vector3 facing)
        {
            bool turned = Vector3.Dot(Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]), facing) < 0f;
            triangles.Add(a);
            triangles.Add(turned ? c : b);
            triangles.Add(turned ? b : c);
        }

        public void Laid(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud, Vector3 outward)
        {
            var n = Vector3.Cross(b - a, d - a);
            n = n.sqrMagnitude > 1e-12f ? n.normalized : outward.normalized;
            if (Vector3.Dot(n, outward) < 0f) n = -n;
            int i = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            for (int k = 0; k < 4; k++) normals.Add(n);
            uvs.Add(ua); uvs.Add(ub); uvs.Add(uc); uvs.Add(ud);
            Triangle(i, i + 1, i + 2, n);
            Triangle(i, i + 2, i + 3, n);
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

    public static SortedDictionary<(KitLook look, bool wet), Piece> Build(IEnumerable<BuiltParts.Part> parts) => Build(parts, KeyOf, float.NegativeInfinity);

    public static SortedDictionary<(KitLook look, bool wet), Piece> Build(IEnumerable<BuiltParts.Part> parts, System.Func<BuiltParts.Part, int> keyOf, float wetBelow)
    {
        var pieces = new SortedDictionary<(KitLook look, bool wet), Piece>();
        foreach (var p in parts)
        {
            var key = (p.look, p.at.y < wetBelow);
            if (!pieces.TryGetValue(key, out var piece)) pieces[key] = piece = new Piece();
            Add(piece, p, keyOf);
        }
        Smooth(pieces.Where(k => k.Key.look == KitLook.Tarred).Select(k => k.Value), SmoothWithin);
        return pieces;
    }

    public const float SmoothWithin = 35f, SmoothGrid = 500f;

    public static void Smooth(IEnumerable<Piece> pieces, float within)
    {
        float least = Mathf.Cos(within * Mathf.PI / 180f);
        var at = new Dictionary<(int, int, int), List<(Piece piece, int i)>>();
        var was = new Dictionary<Piece, Vector3[]>();
        foreach (var piece in pieces)
        {
            was[piece] = piece.normals.ToArray();
            for (int i = 0; i < piece.vertices.Count; i++)
            {
                var v = piece.vertices[i];
                var key = (Mathf.RoundToInt(v.x * SmoothGrid), Mathf.RoundToInt(v.y * SmoothGrid), Mathf.RoundToInt(v.z * SmoothGrid));
                if (!at.TryGetValue(key, out var same)) at[key] = same = new List<(Piece, int)>();
                same.Add((piece, i));
            }
        }
        foreach (var same in at.Values)
            foreach (var (piece, i) in same)
            {
                var own = was[piece][i];
                var sum = Vector3.zero;
                foreach (var (other, j) in same)
                    if (Vector3.Dot(own, was[other][j]) >= least) sum += was[other][j];
                piece.normals[i] = sum.normalized;
            }
    }

    public static int KeyOf(BuiltParts.Part p)
    {
        switch (p.kind)
        {
            case BuiltParts.Kind.Board:
                return 1000 + Mathf.RoundToInt(p.at.x / BoardPitch) + Mathf.RoundToInt(p.at.y * 2f) * 97;
            default:
                return 5000 + Mathf.RoundToInt(p.at.x * 3f) * 7 + Mathf.RoundToInt(p.at.y * 3f) * 131 + Mathf.RoundToInt(p.at.z * 3f) * 1009;
        }
    }

    public static int StripOf(int key, int strips) => Mathf.Min(strips - 1, Mathf.FloorToInt(Seeded.Unit(ShipStrips, key) * strips));

    const int ShipStrips = 268;

    public static void Add(Piece piece, BuiltParts.Part p, System.Func<BuiltParts.Part, int> keyOf)
    {
        switch (p.shape)
        {
            case BuiltParts.Shape.Round: Log(piece, p, RoundSides, 1f); break;
            case BuiltParts.Shape.Turned: Log(piece, p, TurnedSides, TurnedSwell); break;
            case BuiltParts.Shape.Ring: Ring(piece, p); break;
            case BuiltParts.Shape.Tapered: Shaped(piece, p, TaperedRings, TaperedRings, 2.5f); break;
            case BuiltParts.Shape.Pointed: Shaped(piece, p, CutRings, PointedRings, 1.4f); break;
            case BuiltParts.Shape.Band: Band(piece, p); break;
            case BuiltParts.Shape.Hewn: Hewn(piece, p, keyOf); break;
            case BuiltParts.Shape.Torus: Torus(piece, p); break;
            case BuiltParts.Shape.Blade: Shaped(piece, p, BladeLoomRings, BladeTipRings, 4f); break;
            case BuiltParts.Shape.Cask: Log(piece, p, CaskSides, CaskSwell); break;
            default:
                if (KitPalette.Strips(p.look) > 0) Planked(piece, p, keyOf);
                else Box(piece, p);
                break;
        }
    }

    static void Box(Piece piece, BuiltParts.Part p)
    {
        var c = p.Corners();
        float x = p.size.x, y = p.size.y, z = p.size.z;
        piece.Flat(c[0], c[4], c[6], c[2], z, y, -p.Right);
        piece.Flat(c[1], c[3], c[7], c[5], y, z, p.Right);
        piece.Flat(c[0], c[1], c[5], c[4], x, z, -p.Up);
        piece.Flat(c[2], c[6], c[7], c[3], z, x, p.Up);
        if (!p.backButted) piece.Flat(c[0], c[2], c[3], c[1], y, x, -p.Forward);
        if (!p.foreButted) piece.Flat(c[4], c[5], c[7], c[6], x, y, p.Forward);
    }

    static void Planked(Piece piece, BuiltParts.Part p, System.Func<BuiltParts.Part, int> keyOf)
    {
        var c = p.Corners();
        var sizes = new[] { p.size.x, p.size.y, p.size.z };
        var dirs = new[] { p.Right, p.Up, p.Forward };
        int along = 0;
        for (int k = 1; k < 3; k++) if (sizes[k] > sizes[along]) along = k;
        int across = along == 0 ? 1 : 0;
        for (int k = 0; k < 3; k++) if (k != along && sizes[k] > sizes[across]) across = k;
        int strips = KitPalette.Strips(p.look), key = keyOf(p), strip = StripOf(key, strips);
        float length = KitPalette.PlankLength(p.look), shift = Seeded.Unit(ShipStrips + 1, key);
        Vector2 Uv(Vector3 at)
        {
            float u = Vector3.Dot(at, dirs[along]) / length + shift;
            float v = (strip + 0.5f + Vector3.Dot(at - p.at, dirs[across]) / Mathf.Max(sizes[across], 1e-4f) * KitPalette.StripFill) / strips;
            return new Vector2(u, v);
        }
        void Face(int a, int b, int cc, int d, Vector3 outward) => piece.Laid(c[a], c[b], c[cc], c[d], Uv(c[a]), Uv(c[b]), Uv(c[cc]), Uv(c[d]), outward);
        void Skin(int a, int b, int cc, int d, Vector3 outward)
        {
            int n = p.Cut ? TwistSteps : 1;
            Vector3 At(float s, float t) => Vector3.Lerp(Vector3.Lerp(c[a], c[b], s), Vector3.Lerp(c[d], c[cc], s), t);
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    Vector3 q0 = At(i / (float)n, j / (float)n), q1 = At((i + 1) / (float)n, j / (float)n), q2 = At((i + 1) / (float)n, (j + 1) / (float)n), q3 = At(i / (float)n, (j + 1) / (float)n);
                    piece.Laid(q0, q1, q2, q3, Uv(q0), Uv(q1), Uv(q2), Uv(q3), outward);
                }
        }
        Skin(0, 4, 6, 2, -p.Right);
        Skin(1, 3, 7, 5, p.Right);
        Face(0, 1, 5, 4, -p.Up);
        Face(2, 6, 7, 3, p.Up);
        if (!p.backButted) Face(0, 2, 3, 1, -p.Forward);
        if (!p.foreButted) Face(4, 5, 7, 6, p.Forward);
    }

    static Vector3 Around(BuiltParts.Part p, int k, int sides, float swell)
    {
        float a = k * 2f * Mathf.PI / sides;
        return p.Right * (Mathf.Cos(a) * p.size.x * 0.5f * swell) + p.Up * (Mathf.Sin(a) * p.size.y * 0.5f * swell);
    }

    static void Log(Piece piece, BuiltParts.Part p, int sides, float swell)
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

    static readonly (float along, float wide)[] TaperedRings = { (0f, 0.62f), (0.04f, 0.9f), (0.12f, 1f) };
    static readonly (float along, float wide)[] CutRings = { (0f, 0.9f), (0.02f, 1f) };
    static readonly (float along, float wide)[] PointedRings = { (0f, 0.3f), (0.05f, 0.62f), (0.12f, 0.86f), (0.24f, 1f) };

    static void Shaped(Piece piece, BuiltParts.Part p, (float along, float wide)[] back, (float along, float wide)[] front, float reachOfThick)
    {
        float half = p.size.z * 0.5f, reach = Mathf.Min(p.size.z * 0.5f, Mathf.Max(p.size.x, p.size.y) * reachOfThick);
        var rings = new List<(float z, float wide)>();
        foreach (var (along, wide) in back) rings.Add((-half + Mathf.Min(along * reach / 0.24f, half), wide));
        for (int k = front.Length - 1; k >= 0; k--) rings.Add((half - Mathf.Min(front[k].along * reach / 0.24f, half), front[k].wide));
        int sides = RoundSides;
        float round = Mathf.PI * (p.size.x + p.size.y) * 0.5f / sides;
        for (int r = 0; r + 1 < rings.Count; r++)
        {
            var from = p.at + p.Forward * rings[r].z;
            var to = p.at + p.Forward * rings[r + 1].z;
            float length = Mathf.Max((to - from).magnitude, 1e-4f);
            for (int k = 0; k < sides; k++)
            {
                var a0 = Around(p, k, sides, rings[r].wide);
                var a1 = Around(p, k + 1, sides, rings[r].wide);
                var b0 = Around(p, k, sides, rings[r + 1].wide);
                var b1 = Around(p, k + 1, sides, rings[r + 1].wide);
                float slope = (rings[r].wide - rings[r + 1].wide) * (p.size.x + p.size.y) * 0.25f / length;
                Vector3 N(Vector3 a) => (a.normalized + p.Forward * slope).normalized;
                piece.Quad(from + a0, from + a1, to + b1, to + b0, N(a0), N(a1), N(b1), N(b0), round, length);
            }
        }
        var first = new Vector3[sides];
        var last = new Vector3[sides];
        var lastRing = rings[rings.Count - 1];
        for (int k = 0; k < sides; k++)
        {
            first[k] = p.at + p.Forward * rings[0].z + Around(p, k, sides, rings[0].wide);
            last[k] = p.at + p.Forward * lastRing.z + Around(p, k, sides, lastRing.wide);
        }
        piece.Fan(p.at + p.Forward * rings[0].z, first, -p.Forward);
        piece.Fan(p.at + p.Forward * lastRing.z, last, p.Forward);
    }

    static readonly (float along, float wide)[] HewnBack = { (0f, 0.55f), (0.05f, 0.82f), (0.12f, 0.97f) };
    static readonly (float along, float wide)[] HewnFront = { (0f, 0.4f), (0.07f, 0.68f), (0.16f, 0.86f), (0.3f, 0.98f) };
    static readonly (float along, float wide)[] BladeLoomRings = { (0f, 0.3f), (0.24f, 0.75f) };
    static readonly (float along, float wide)[] BladeTipRings = { (0f, 0.55f), (0.04f, 0.85f), (0.1f, 1f) };
    public const int HewnRings = 6, HewnSeed = 175;
    public const float HewnReach = 1.2f, HewnBend = 0.035f, HewnLumps = 0.05f, TorusTwist = 0.6f;
    public const int TorusAround = 12, TorusSides = 5;

    static void Hewn(Piece piece, BuiltParts.Part p, System.Func<BuiltParts.Part, int> keyOf)
    {
        int key = keyOf(p);
        float half = p.size.z * 0.5f, reach = Mathf.Min(half, Mathf.Max(p.size.x, p.size.y) * HewnReach);
        float bend = (Seeded.Unit(HewnSeed, key, 1) - 0.5f) * 2f * HewnBend, sag = (Seeded.Unit(HewnSeed, key, 2) - 0.5f) * HewnBend;
        var rings = new List<(float z, float wide)>();
        foreach (var (along, wide) in HewnBack) rings.Add((-half + along * reach / 0.3f, wide));
        float from = -half + reach * 0.6f, to = half - reach * 1.2f;
        for (int k = 0; k < HewnRings; k++)
            rings.Add((Mathf.Lerp(from, to, k / (float)(HewnRings - 1)), 1f + (Seeded.Unit(HewnSeed, key, 10 + k) - 0.5f) * 2f * HewnLumps));
        for (int k = HewnFront.Length - 1; k >= 0; k--) rings.Add((half - HewnFront[k].along * reach / 0.3f, HewnFront[k].wide));
        Vector3 Centre(float z)
        {
            float u = Mathf.Sin(Mathf.PI * Mathf.Clamp01((z + half) / p.size.z));
            return p.at + p.Forward * z + p.Right * (bend * u) + p.Up * (sag * u);
        }
        int sides = RoundSides;
        float round = Mathf.PI * (p.size.x + p.size.y) * 0.5f / sides;
        for (int r = 0; r + 1 < rings.Count; r++)
        {
            var from3 = Centre(rings[r].z);
            var to3 = Centre(rings[r + 1].z);
            float length = Mathf.Max((to3 - from3).magnitude, 1e-4f);
            float slope = (rings[r].wide - rings[r + 1].wide) * (p.size.x + p.size.y) * 0.25f / length;
            for (int k = 0; k < sides; k++)
            {
                var a0 = Around(p, k, sides, rings[r].wide);
                var a1 = Around(p, k + 1, sides, rings[r].wide);
                var b0 = Around(p, k, sides, rings[r + 1].wide);
                var b1 = Around(p, k + 1, sides, rings[r + 1].wide);
                Vector3 N(Vector3 a) => (a.normalized + p.Forward * slope).normalized;
                piece.Quad(from3 + a0, from3 + a1, to3 + b1, to3 + b0, N(a0), N(a1), N(b1), N(b0), round, length);
            }
        }
        var first = new Vector3[sides];
        var last = new Vector3[sides];
        var lastRing = rings[rings.Count - 1];
        for (int k = 0; k < sides; k++)
        {
            first[k] = Centre(rings[0].z) + Around(p, k, sides, rings[0].wide);
            last[k] = Centre(lastRing.z) + Around(p, k, sides, lastRing.wide);
        }
        piece.Fan(Centre(rings[0].z), first, -p.Forward);
        piece.Fan(Centre(lastRing.z), last, p.Forward);
    }

    public static Vector3 HewnEnd(BuiltParts.Part p, bool front)
    {
        float half = p.size.z * 0.5f;
        return p.at + p.Forward * (front ? half : -half);
    }

    static void Torus(Piece piece, BuiltParts.Part p)
    {
        float tube = p.size.z * 0.5f, ring = Mathf.Max(Mathf.Min(p.size.x, p.size.y) * 0.5f - tube, tube);
        float along = 2f * Mathf.PI * ring / TorusAround, round = 2f * Mathf.PI * tube;
        Vector3 Spoke(int i) { float a = i * 2f * Mathf.PI / TorusAround; return p.Right * Mathf.Cos(a) + p.Up * Mathf.Sin(a); }
        Vector3 Out(int i, int j) { float b = j * 2f * Mathf.PI / TorusSides; return Spoke(i) * Mathf.Cos(b) + p.Forward * Mathf.Sin(b); }
        for (int i = 0; i < TorusAround; i++)
            for (int j = 0; j < TorusSides; j++)
            {
                Vector3 P(int a, int b) => p.at + Spoke(a) * ring + Out(a, b) * tube;
                int k = piece.vertices.Count;
                piece.vertices.Add(P(i, j)); piece.vertices.Add(P(i + 1, j)); piece.vertices.Add(P(i + 1, j + 1)); piece.vertices.Add(P(i, j + 1));
                piece.normals.Add(Out(i, j)); piece.normals.Add(Out(i + 1, j)); piece.normals.Add(Out(i + 1, j + 1)); piece.normals.Add(Out(i, j + 1));
                float u0 = i * along, u1 = (i + 1) * along, v0 = j * round / TorusSides, v1 = (j + 1) * round / TorusSides;
                piece.uvs.Add(new Vector2(u0 + v0 * TorusTwist, v0)); piece.uvs.Add(new Vector2(u1 + v0 * TorusTwist, v0));
                piece.uvs.Add(new Vector2(u1 + v1 * TorusTwist, v1)); piece.uvs.Add(new Vector2(u0 + v1 * TorusTwist, v1));
                piece.Faced(k, Out(i, j) + Out(i + 1, j + 1));
            }
    }

    static void Band(Piece piece, BuiltParts.Part p)
    {
        float band = Mathf.Min(RingBandMost * 0.5f, Mathf.Min(p.size.x, p.size.y) * 0.2f);
        var r = p.Right * (p.size.x * 0.5f);
        var u = p.Up * (p.size.y * 0.5f);
        var f = p.Forward * (p.size.z * 0.5f);
        Vector3[] outer = { -r - u, r - u, r + u, -r + u };
        var ri = p.Right * (p.size.x * 0.5f - band);
        var ui = p.Up * (p.size.y * 0.5f - band);
        Vector3[] inner = { -ri - ui, ri - ui, ri + ui, -ri + ui };
        for (int k = 0; k < 4; k++)
        {
            int n = (k + 1) % 4;
            Vector3 side = (outer[k] + outer[n]).normalized;
            float wide = (outer[n] - outer[k]).magnitude;
            piece.Flat(p.at - f + outer[k], p.at - f + outer[n], p.at + f + outer[n], p.at + f + outer[k], wide, p.size.z, side);
            piece.Flat(p.at - f + inner[n], p.at - f + inner[k], p.at + f + inner[k], p.at + f + inner[n], wide, p.size.z, -side);
            piece.Flat(p.at + f + outer[k], p.at + f + outer[n], p.at + f + inner[n], p.at + f + inner[k], wide, band, p.Forward);
            piece.Flat(p.at - f + outer[n], p.at - f + outer[k], p.at - f + inner[k], p.at - f + inner[n], wide, band, -p.Forward);
        }
    }

    static void Ring(Piece piece, BuiltParts.Part p)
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
