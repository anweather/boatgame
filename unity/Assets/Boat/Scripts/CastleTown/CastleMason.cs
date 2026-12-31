using System;
using System.Collections.Generic;
using UnityEngine;

// Lays the castle town's shapes (#1824) as flat faces: each of a stuff, a colour, how near one must be to see it, whether it bars a body and whether it is indoors. All makers build in a frame of their own (across, up, ahead) that is set on the ground.
public enum CastleStuff : byte { Ashlar, Rubble, Plaster, Timber, Slate, Tile, Thatch, Planks, Iron, Glass, Cloth, Leaf, Earth, Gravel, Setts, Flags, Water, Straw, Gilt, Grass, Skin, Lamp, Boards, Rock, Corn, Hide, Fleece }

[Flags]
public enum CastleSeen : byte { Near = 1, Mid = 2, Far = 4, Sky = 8, Hand = 16, Room = 32, Day = 64, Night = 128, Close = Near | Mid, Wide = Near | Mid | Far, All = Wide | Sky, Away = Mid | Far, Distant = Far | Sky }

public struct CastleFace
{
    public Vector3 a, b, c, d, normal;
    public Vector3 na, nb, nc, nd;
    public byte wa, wb, wc, wd;
    public Color32 tint;
    public CastleStuff stuff;
    public CastleSeen seen;
    public byte step, room;
    public bool solid, indoors, triangle;
}

public sealed partial class CastleMason
{
    public readonly List<CastleFace> faces = new();
    public CastleStuff stuff;
    public Color32 tint = new(255, 255, 255, 255);
    public CastleSeen seen = CastleSeen.All;
    public byte step, room;
    public bool solid = true, indoors;
    public const byte Plain = 128;
    public System.Func<Vector3, byte> wear;
    public System.Func<Vector2, float> ground;

    Vector3 origin;
    Vector2 across = new(1f, 0f), ahead = new(0f, 1f);
    bool mirrored;

    public readonly struct Frame
    {
        public readonly Vector3 origin;
        public readonly Vector2 across, ahead;
        public readonly bool mirrored;

        public Frame(Vector3 origin, Vector2 across, Vector2 ahead, bool mirrored)
        {
            this.origin = origin;
            this.across = across;
            this.ahead = ahead;
            this.mirrored = mirrored;
        }
    }

    public static readonly Frame Flat = new(Vector3.zero, new Vector2(1f, 0f), new Vector2(0f, 1f), false);

    public Frame Held => new(origin, across, ahead, mirrored);

    public void Set(Frame f)
    {
        origin = f.origin;
        across = f.across;
        ahead = f.ahead;
        mirrored = f.mirrored;
    }

    public void Stand(Vector2 at, float high, Vector2 facing, bool mirror = false)
    {
        origin = new Vector3(at.x, high, at.y);
        ahead = facing.normalized;
        across = new Vector2(ahead.y, -ahead.x) * (mirror ? -1f : 1f);
        mirrored = mirror;
    }

    public Frame Within(float x, float y, float z, float turn)
    {
        var was = Held;
        Vector3 at = At(x, y, z);
        float c = Mathf.Cos(turn * Mathf.Deg2Rad), s = Mathf.Sin(turn * Mathf.Deg2Rad);
        Vector2 u = across * c + ahead * s, v = ahead * c - across * s;
        origin = at;
        across = u;
        ahead = v;
        return was;
    }

    public Vector3 At(float x, float y, float z) => new(origin.x + across.x * x + ahead.x * z, origin.y + y, origin.z + across.y * x + ahead.y * z);

    public Vector3 At(Vector3 p) => At(p.x, p.y, p.z);

    public Vector2 OnGround(float x, float z) => new(origin.x + across.x * x + ahead.x * z, origin.z + across.y * x + ahead.y * z);

    public void Use(CastleStuff s, Color32 colour, CastleSeen near = CastleSeen.All)
    {
        stuff = s;
        tint = colour;
        seen = near;
    }

    public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d) => World(At(a), At(b), At(c), At(d), false, mirrored);

    public void Three(Vector3 a, Vector3 b, Vector3 c) => World(At(a), At(b), At(c), At(c), true, mirrored);

    public void World(Vector3 a, Vector3 b, Vector3 c, Vector3 d, bool triangle, bool turned)
    {
        Vector3 n = triangle ? Vector3.Cross(b - a, c - a) : Vector3.Cross(c - a, d - b);
        float l = n.magnitude;
        if (l < 1e-7f) return;
        n *= (turned ? -1f : 1f) / l;
        if (!triangle && Panelled((a, n), (b, n), (c, n), (d, n), n, l * 0.5f)) return;
        Put(a, b, c, d, n, n, n, n, n, triangle);
    }

    byte Worn(Vector3 p) => wear?.Invoke(p) ?? Plain;

    void Put(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 n, Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd, bool triangle)
    {
        faces.Add(new CastleFace { a = a, b = b, c = c, d = d, normal = n, na = na, nb = nb, nc = nc, nd = nd, wa = Worn(a), wb = Worn(b), wc = Worn(c), wd = Worn(d), tint = tint, stuff = stuff, seen = seen, step = step, room = seen >= CastleSeen.Room && seen != CastleSeen.All ? room : (byte)0, solid = solid, indoors = indoors, triangle = triangle });
    }

    Vector3 Way(Vector3 n) => new(across.x * n.x + ahead.x * n.z, n.y, across.y * n.x + ahead.y * n.z);

    public void Soft(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd)
    {
        if ((b - c).sqrMagnitude < 1e-10f)
        {
            Soft(a, b, d, d, na, nb, nd, nd);
            return;
        }
        Vector3 p = At(a), q = At(b), r = At(c), s = At(d), n = Vector3.Cross(r - p, s - q);
        if (n.sqrMagnitude < 1e-12f) return;
        n = n.normalized;
        Vector3 up = Way(na), vp = Way(nb), wp = Way(nc), xp = Way(nd);
        if (Vector3.Dot(n, up + vp + wp + xp) < 0f) n = -n;
        bool triangle = (r - s).sqrMagnitude < 1e-10f;
        if (!triangle && Panelled((p, up.normalized), (q, vp.normalized), (r, wp.normalized), (s, xp.normalized), n, Vector3.Cross(r - p, s - q).magnitude * 0.5f)) return;
        Put(p, q, r, s, n, up.normalized, vp.normalized, wp.normalized, xp.normalized, triangle);
    }

    public void Loft(IReadOnlyList<Vector3> spine, IReadOnlyList<Vector2> thick, int sides, bool ends = true)
    {
        int n = spine.Count;
        Vector3 Along(int k) => (spine[Mathf.Min(k + 1, n - 1)] - spine[Mathf.Max(k - 1, 0)]).normalized;
        Vector3 Out(int k, int j, out Vector3 normal)
        {
            Vector3 way = Along(k), side = Mathf.Abs(way.y) > 0.95f ? Vector3.right : Vector3.Cross(Vector3.up, way).normalized, up = Vector3.Cross(way, side);
            float a = 2f * Mathf.PI * j / sides, c = Mathf.Cos(a), s = Mathf.Sin(a);
            normal = (side * (c / Mathf.Max(0.01f, thick[k].x)) + up * (s / Mathf.Max(0.01f, thick[k].y))).normalized;
            return spine[k] + side * (c * thick[k].x) + up * (s * thick[k].y);
        }
        for (int k = 0; k + 1 < n; k++)
            for (int j = 0; j < sides; j++)
            {
                Vector3 a = Out(k, j, out var na), b = Out(k, j + 1, out var nb), c = Out(k + 1, j + 1, out var nc), d = Out(k + 1, j, out var nd);
                Soft(a, b, c, d, na, nb, nc, nd);
            }
        if (!ends) return;
        foreach (int k in new[] { 0, n - 1 })
            for (int j = 0; j < sides; j++)
            {
                Vector3 a = Out(k, j, out var na), b = Out(k, j + 1, out var nb), way = Along(k) * (k == 0 ? -1f : 1f), tip = spine[k] + way * (Mathf.Min(thick[k].x, thick[k].y) * 0.5f);
                Soft(a, b, tip, tip, na + way, nb + way, way, way);
            }
    }

    [Flags]
    public enum Side { None = 0, Left = 1, Right = 2, Under = 4, Top = 8, Back = 16, Front = 32, Sides = Left | Right | Back | Front, Ends = Left | Right }

    public void Box(float x0, float x1, float y0, float y1, float z0, float z1, Side open = Side.None)
    {
        Vector3 P(int k) => new((k & 1) == 0 ? x0 : x1, (k & 2) == 0 ? y0 : y1, (k & 4) == 0 ? z0 : z1);
        Eight(P, open);
    }

    public void Eight(Func<int, Vector3> p, Side open = Side.None)
    {
        if ((open & Side.Left) == 0) Quad(p(0), p(4), p(6), p(2));
        if ((open & Side.Right) == 0) Quad(p(1), p(3), p(7), p(5));
        if ((open & Side.Under) == 0) Quad(p(0), p(1), p(5), p(4));
        if ((open & Side.Top) == 0) Quad(p(2), p(6), p(7), p(3));
        if ((open & Side.Back) == 0) Quad(p(0), p(2), p(3), p(1));
        if ((open & Side.Front) == 0) Quad(p(4), p(5), p(7), p(6));
    }

    public void Cube(float x, float y, float z, float wide, float high, float deep, Side open = Side.None) => Box(x - wide * 0.5f, x + wide * 0.5f, y, y + high, z - deep * 0.5f, z + deep * 0.5f, open);

    public void Beam(Vector3 from, Vector3 to, float wide, float thick, Side open = Side.None)
    {
        Vector3 way = (to - from).normalized, side = Mathf.Abs(way.y) > 0.98f ? Vector3.right : Vector3.Cross(Vector3.up, way).normalized, up = Vector3.Cross(way, side);
        Vector3 P(int k) => ((k & 4) == 0 ? from : to) + side * ((k & 1) == 0 ? -wide * 0.5f : wide * 0.5f) + up * ((k & 2) == 0 ? -thick * 0.5f : thick * 0.5f);
        Eight(P, open);
    }

    public static Vector2 Round(float r, float degrees) => new(Mathf.Cos(degrees * Mathf.Deg2Rad) * r, Mathf.Sin(degrees * Mathf.Deg2Rad) * r);

    public bool facets;

    public void Drum(float x, float z, float low, float high, float y0, float y1, int sides, float turn = 0f, bool top = true, bool under = false)
    {
        Vector3 P(float r, int k, float y)
        {
            Vector2 at = Round(r, turn + 360f * k / sides);
            return new Vector3(x + at.x, y, z + at.y);
        }
        bool round = sides >= 6 && !facets && Mathf.Abs(y1 - y0) > 0.01f;
        float lean = (low - high) / Mathf.Max(0.01f, y1 - y0);
        Vector3 N(float k)
        {
            Vector2 at = Round(1f, turn + 360f * k / sides);
            return new Vector3(at.x, lean, at.y);
        }
        for (int k = 0; k < sides; k++)
        {
            if (round && high > 0.01f && low > 0.01f) Soft(P(low, k, y0), P(high, k, y1), P(high, k + 1, y1), P(low, k + 1, y0), N(k), N(k), N(k + 1), N(k + 1));
            else if (round && low > 0.01f) Soft(P(low, k, y0), new Vector3(x, y1, z), new Vector3(x, y1, z), P(low, k + 1, y0), N(k), N(k + 0.5f), N(k + 0.5f), N(k + 1));
            else if (high > 0.01f && low > 0.01f) Quad(P(low, k, y0), P(high, k, y1), P(high, k + 1, y1), P(low, k + 1, y0));
            else if (high > 0.01f) Three(P(0f, k, y0), P(high, k, y1), P(high, k + 1, y1));
            else Three(P(low, k, y0), new Vector3(x, y1, z), P(low, k + 1, y0));
            if (top && high > 0.01f) Three(P(high, k, y1), new Vector3(x, y1, z), P(high, k + 1, y1));
            if (under && low > 0.01f) Three(P(low, k + 1, y0), new Vector3(x, y0, z), P(low, k, y0));
        }
    }

    public void Ring(float x, float z, float inner, float outer, float y0, float y1, int sides, float turn = 0f, float from = 0f, float to = 360f, Side open = Side.None)
    {
        float each = 360f / sides;
        int first = Mathf.RoundToInt(from / each), last = Mathf.RoundToInt(to / each);
        for (int k = first; k < last; k++)
        {
            float a = turn + k * each, b = a + each;
            Slice(x, z, inner, outer, a, b, y0, y1, open | (k == first && last - first < sides ? Side.None : Side.Back) | (k == last - 1 && last - first < sides ? Side.None : Side.Front));
        }
    }

    public void Slice(float x, float z, float inner, float outer, float a, float b, float y0, float y1, Side open = Side.None)
    {
        Vector3 P(float r, float t, float y)
        {
            Vector2 at = Round(r, t);
            return new Vector3(x + at.x, y, z + at.y);
        }
        if ((open & Side.Right) == 0) Quad(P(outer, a, y0), P(outer, a, y1), P(outer, b, y1), P(outer, b, y0));
        if ((open & Side.Left) == 0 && inner > 0.01f) Quad(P(inner, b, y0), P(inner, b, y1), P(inner, a, y1), P(inner, a, y0));
        if ((open & Side.Top) == 0) Quad(P(inner, a, y1), P(inner, b, y1), P(outer, b, y1), P(outer, a, y1));
        if ((open & Side.Under) == 0) Quad(P(inner, b, y0), P(inner, a, y0), P(outer, a, y0), P(outer, b, y0));
        if ((open & Side.Back) == 0) Quad(P(inner, a, y0), P(inner, a, y1), P(outer, a, y1), P(outer, a, y0));
        if ((open & Side.Front) == 0) Quad(P(outer, b, y0), P(outer, b, y1), P(inner, b, y1), P(inner, b, y0));
    }

    public void Slab(IReadOnlyList<Vector2> ring, float y0, float y1, bool top = true, bool under = true, bool edge = true)
    {
        int n = ring.Count;
        float turned = 0f;
        for (int k = 0; k < n; k++) turned += ring[k].x * ring[(k + 1) % n].y - ring[(k + 1) % n].x * ring[k].y;
        Vector3 P(int k, float y)
        {
            Vector2 p = ring[(turned > 0f ? k : 2 * n - 1 - k) % n];
            return new Vector3(p.x, y, p.y);
        }
        for (int k = 0; edge && k < n; k++) Quad(P(k, y0), P(k, y1), P(k + 1, y1), P(k + 1, y0));
        for (int k = 1; k + 1 < n; k += 2)
        {
            bool last = k + 2 >= n;
            if (top && last) Three(P(0, y1), P(k + 1, y1), P(k, y1));
            else if (top) Quad(P(0, y1), P(k + 2, y1), P(k + 1, y1), P(k, y1));
            if (under && last) Three(P(0, y0), P(k, y0), P(k + 1, y0));
            else if (under) Quad(P(0, y0), P(k, y0), P(k + 1, y0), P(k + 2, y0));
        }
    }
}
