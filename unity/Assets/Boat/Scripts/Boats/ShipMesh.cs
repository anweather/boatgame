using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The ship drawn (B261), the plan without the engine: every part of her parts list (ShipParts.All) as triangles, gathered a building-kit look at a time so she is drawn in as few pieces as she has looks: a box as six flat faces (a wooden look's box as a plank: one strip of the kit's painted planks along its length, a strip chosen by which strake, board or piece it is, its butts staggered, B302; parts under her waterline in the look's wet colour), a round spar or rope as an eight-sided log with its ends shut, a turned rail post as a six-sided one swelling at its middle, a ring (the wheel, a porthole's frame) as a sixteen-sided band, a cloth (a flag) as a thin box; each face's texture laid by its size in metres. ShipLook makes the meshes; ShipMeshTests (core) prove it.
public static class ShipMesh
{
    public const int RoundSides = 8, TurnedSides = 6, RingSides = 16, CaskSides = 12;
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

    public const int HullAlong = 256, HullUp = 64;
    public const float HullSeaMargin = 0.03f;

    public static float HullBottom(BoatDesign d) => -d.depth - d.keelDepth;

    public static float HullTop(BoatDesign d) => Mathf.Max(HullPlan.TopAt(d, -d.length * 0.5f), HullPlan.TopAt(d, d.length * 0.5f));

    public static float[] HullHalves(BoatDesign d, out float most)
    {
        var halves = new float[HullAlong * HullUp];
        most = 0f;
        float bottom = HullBottom(d), top = HullTop(d);
        bool planked = d.name == ShipPlan.Lines.name;
        var skins = new Vector2[HullAlong][];
        for (int i = 0; i < HullAlong && planked; i++) skins[i] = ShipParts.Skin((i + 0.5f) / HullAlong * d.length - d.length * 0.5f);
        for (int j = 0; j < HullUp; j++)
            for (int i = 0; i < HullAlong; i++)
            {
                float z = (i + 0.5f) / HullAlong * d.length - d.length * 0.5f, y = bottom + (j + 0.5f) / HullUp * (top - bottom);
                float half = y > HullPlan.TopAt(d, z) ? HullPlan.HalfWidth(d, z) : HullPlan.HalfWidthAt(d, z, y);
                float skin = ShipParts.SkinHalf(skins[i], Mathf.Min(y + 0.5f * (top - bottom) / HullUp, ShipParts.Sheer(z)));
                if (!float.IsNaN(skin)) half = Mathf.Min(half, skin + HullSeaMargin - ShipParts.StrakeThick * 0.5f);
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

    public const float WetAbove = 0.3f;
    public const int TwistSteps = 2;

    public static bool Wet(ShipParts.Part p) => p.at.y < ShipPlan.Waterline + WetAbove;

    public static SortedDictionary<(KitLook look, bool wet), Piece> Build(IEnumerable<ShipParts.Part> parts)
    {
        var pieces = new SortedDictionary<(KitLook look, bool wet), Piece>();
        foreach (var p in parts)
        {
            var key = (p.look, Wet(p));
            if (!pieces.TryGetValue(key, out var piece)) pieces[key] = piece = new Piece();
            Add(piece, p);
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

    public static int KeyOf(ShipParts.Part p)
    {
        int side = p.at.x < 0f ? 0 : 1;
        switch (p.kind)
        {
            case ShipParts.Kind.Strake:
            case ShipParts.Kind.Wale:
            {
                float bottom = HullPlan.BottomAt(ShipPlan.Lines, p.at.z), top = ShipParts.Sheer(p.at.z);
                int k = Mathf.Clamp(Mathf.FloorToInt((p.at.y - bottom) / Mathf.Max(top - bottom, 0.01f) * ShipParts.Strakes), 0, ShipParts.Strakes - 1);
                return k * 2 + side;
            }
            case ShipParts.Kind.Ceiling:
                return 3000 + Mathf.FloorToInt((p.at.y - ShipPlan.LowerDeck) / ShipParts.CastlePlank) * 2 + side;
            case ShipParts.Kind.CastleSide:
                return 100 + Mathf.FloorToInt((p.at.y - ShipParts.Sheer(p.at.z)) / ShipParts.CastlePlank) * 2 + side;
            case ShipParts.Kind.Board:
                return 1000 + Mathf.RoundToInt(p.at.x / ShipParts.BoardPitch) + Mathf.RoundToInt(p.at.y * 2f) * 97;
            default:
                return 5000 + Mathf.RoundToInt(p.at.x * 3f) * 7 + Mathf.RoundToInt(p.at.y * 3f) * 131 + Mathf.RoundToInt(p.at.z * 3f) * 1009;
        }
    }

    public static int StripOf(int key, int strips) => Mathf.Min(strips - 1, Mathf.FloorToInt(Seeded.Unit(ShipStrips, key) * strips));

    const int ShipStrips = 268;

    public static void Add(Piece piece, ShipParts.Part p)
    {
        switch (p.shape)
        {
            case ShipParts.Shape.Round: Log(piece, p, RoundSides, 1f); break;
            case ShipParts.Shape.Turned: Log(piece, p, TurnedSides, TurnedSwell); break;
            case ShipParts.Shape.Ring: Ring(piece, p); break;
            case ShipParts.Shape.Tapered: Shaped(piece, p, TaperedRings, TaperedRings, 2.5f); break;
            case ShipParts.Shape.Pointed: Shaped(piece, p, CutRings, PointedRings, 1.4f); break;
            case ShipParts.Shape.Band: Band(piece, p); break;
            case ShipParts.Shape.Hewn: Hewn(piece, p); break;
            case ShipParts.Shape.Torus: Torus(piece, p); break;
            case ShipParts.Shape.Blade: Shaped(piece, p, BladeLoomRings, BladeTipRings, 4f); break;
            case ShipParts.Shape.Cask: Log(piece, p, CaskSides, StoresAboard.CaskSwell); break;
            default:
                if (KitPalette.Strips(p.look) > 0) Planked(piece, p);
                else Box(piece, p);
                break;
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
        if (!p.backButted) piece.Flat(c[0], c[2], c[3], c[1], y, x, -p.Forward);
        if (!p.foreButted) piece.Flat(c[4], c[5], c[7], c[6], x, y, p.Forward);
    }

    static void Planked(Piece piece, ShipParts.Part p)
    {
        var c = p.Corners();
        var sizes = new[] { p.size.x, p.size.y, p.size.z };
        var dirs = new[] { p.Right, p.Up, p.Forward };
        int along = 0;
        for (int k = 1; k < 3; k++) if (sizes[k] > sizes[along]) along = k;
        int across = along == 0 ? 1 : 0;
        for (int k = 0; k < 3; k++) if (k != along && sizes[k] > sizes[across]) across = k;
        int strips = KitPalette.Strips(p.look), key = KeyOf(p), strip = StripOf(key, strips);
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

    static readonly (float along, float wide)[] TaperedRings = { (0f, 0.62f), (0.04f, 0.9f), (0.12f, 1f) };
    static readonly (float along, float wide)[] CutRings = { (0f, 0.9f), (0.02f, 1f) };
    static readonly (float along, float wide)[] PointedRings = { (0f, 0.3f), (0.05f, 0.62f), (0.12f, 0.86f), (0.24f, 1f) };

    static void Shaped(Piece piece, ShipParts.Part p, (float along, float wide)[] back, (float along, float wide)[] front, float reachOfThick)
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

    static void Hewn(Piece piece, ShipParts.Part p)
    {
        int key = KeyOf(p);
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

    public static Vector3 HewnEnd(ShipParts.Part p, bool front)
    {
        float half = p.size.z * 0.5f;
        return p.at + p.Forward * (front ? half : -half);
    }

    static void Torus(Piece piece, ShipParts.Part p)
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

    static void Band(Piece piece, ShipParts.Part p)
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
