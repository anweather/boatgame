// The path kit's stones (C172, first the hill path's, F63; the user's: more, a fist to a hand and a half across, half sunk, grouped where steep or worn): stones from Smallest to Largest across their middle, set into the path's earth to below their widest girth and tilted a little, as many as the ground the path crosses shows (PathEarthLook), more at a path's sides than down its trodden line, gathered into groups (Group: a slow pattern along the path from the seed) and more where the ground is steep across or along it (Steep) and the more the path is worn, over a trodden area more toward its rim; a few shapes turned and sized from the seed, and flat stones bedded across a path that asks for them as steps where it climbs (Steps), some runs of it and not all; as one faceted mesh in the frame it is asked for, that the land's shader draws as rock and that casts its shadow.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class PathStones
{
    public const float Apart = 0.2f, Smallest = 0.045f, Largest = 0.135f, Sunk = 0.15f, GroupEvery = 1.6f, SteepFrom = 0.12f, SteepFull = 0.45f;
    const int Salt = 6301;
    public readonly List<Vector3> verts = new(), normals = new();
    public readonly List<Color> colors = new();
    public readonly List<int> tris = new();
    public readonly List<Vector3> stones = new();

    public static PathStones Of(IReadOnlyList<WornPath> paths, Func<Vector2, float> groundAt, Vector2 frame)
    {
        if (paths == null || paths.Count == 0) return null;
        return Laid(new PathStones(), paths, groundAt, frame);
    }

    public static PathStones In(IReadOnlyList<WornPath> paths, Func<Vector2, float> groundAt, Vector2 frame, Vector2 low, float wide) => Laid(new PathStones { low = low, high = low + new Vector2(wide, wide), whole = false }, paths, groundAt, frame);

    Vector2 low, high;
    bool whole = true;

    bool Holds(Vector2 local) => whole || local.x >= low.x && local.x < high.x && local.y >= low.y && local.y < high.y;

    bool Nears(Vector2 a, Vector2 b, float past) => whole || Mathf.Max(a.x, b.x) + past >= low.x && Mathf.Min(a.x, b.x) - past < high.x && Mathf.Max(a.y, b.y) + past >= low.y && Mathf.Min(a.y, b.y) - past < high.y;

    static PathStones Laid(PathStones made, IReadOnlyList<WornPath> paths, Func<Vector2, float> groundAt, Vector2 frame)
    {
        foreach (var path in paths)
            if (!path.stony) continue;
            else if (path.Area) made.OnArea(path, groundAt, frame);
            else
            {
                made.Along(path, groundAt, frame);
                if (path.steps) made.Steps(path, groundAt, frame);
            }
        made.Set();
        return made;
    }

    const int SlabCorners = 7, FacesASlabCorner = 3, FacesAStoneCorner = 4;

    readonly struct Lying
    {
        public readonly Vector3 at;
        public readonly Vector2 way;
        public readonly float size, turn;
        public readonly int seed, kind, k;
        public readonly bool slab;

        public Lying(Vector3 at, Vector2 way, float size, float turn, int kind, int k) => (this.at, this.way, this.size, this.turn, this.kind, this.k, seed, slab) = (at, way, size, turn, kind, k, 0, false);

        public Lying(Vector3 at, Vector2 way, float size, int seed, int k) => (this.at, this.way, this.size, this.seed, this.k, turn, kind, slab) = (at, way, size, seed, k, 0f, 0, true);

        public int Corners => 3 * (slab ? SlabCorners * FacesASlabCorner : RingOf(kind) * FacesAStoneCorner);
    }

    readonly List<Lying> lying = new();

    static int RingOf(int kind) => 6 + kind;

    void Set()
    {
        lying.RemoveAll(l => float.IsNaN(l.at.y));
        int corners = 0;
        foreach (var l in lying) corners += l.Corners;
        verts.Capacity = normals.Capacity = colors.Capacity = tris.Capacity = corners;
        foreach (var l in lying)
            if (l.slab) Slab(l.at, l.way, l.size, l.seed, l.k);
            else Stone(l.at, l.size, l.turn, l.way, l.kind, l.k);
        lying.Clear();
    }

    void Along(WornPath path, Func<Vector2, float> groundAt, Vector2 frame)
    {
        float share = PathEarthLook.Of(path.ground).stones * Mathf.Lerp(0.6f, 1.2f, path.wear);
        int k = 0;
        float run = 0f;
        for (int i = 0; i + 1 < path.line.Count; i++)
        {
            var a = path.line[i];
            var b = path.line[i + 1];
            float wide = path.halfWide[i];
            float length = (b - a).magnitude;
            var ahead = length > 1e-4f ? (b - a) / length : Vector2.zero;
            var side = new Vector2(-ahead.y, ahead.x);
            bool nears = Nears(a - frame, b - frame, wide * 1.2f);
            for (float t = 0f; t < length; t += Apart, k++)
            {
                if (!nears) continue;
                float across = (Seeded.Unit(path.seed + Salt, k, 1) * 2f - 1f) * wide * 1.15f;
                float sides = Mathf.Abs(across) / wide;
                var at = a + ahead * t + side * across;
                if (!Holds(at - frame)) continue;
                float often = Mathf.Lerp(0.2f, 0.75f, sides) * share, grouped = 0.45f + 1.3f * Group(path.seed, run + t), roll = Seeded.Unit(path.seed + Salt, k, 2);
                if (roll > often * (grouped + 1.01f) || roll > often * (grouped + Steep(at - frame, ahead, side, groundAt))) continue;
                if (path.From(at, out float there) > there * 1.2f) continue;
                Laid(path, k, at, groundAt, frame);
            }
            run += length;
        }
    }

    public const float StepsFrom = 0.28f, StepRise = 0.24f, StepDeep = 0.17f, StepThick = 0.11f, StepsShare = 0.6f, StepsRunEvery = 9f;

    void Steps(WornPath path, Func<Vector2, float> groundAt, Vector2 frame)
    {
        float run = 0f, next = 0f;
        int k = 0;
        for (int i = 0; i + 1 < path.line.Count; i++)
        {
            var a = path.line[i];
            float length = (path.line[i + 1] - a).magnitude;
            if (length < 1e-4f) continue;
            var ahead = (path.line[i + 1] - a) / length;
            for (; next < run + length; k++)
            {
                var local = a + ahead * (next - run) - frame;
                float climbs = (groundAt(local + ahead * 0.6f) - groundAt(local - ahead * 0.6f)) / 1.2f, slope = Mathf.Abs(climbs);
                bool here = slope >= StepsFrom && Seeded.Unit(path.seed + Salt, Mathf.FloorToInt(next / StepsRunEvery), 21) < StepsShare;
                if (here) lying.Add(new Lying(new Vector3(local.x, groundAt(local) + StepThick * 0.45f, local.y), climbs > 0f ? ahead : -ahead, path.halfWide[i], path.seed, k));
                next += here ? Mathf.Max(StepRise / slope, 0.45f) * Mathf.Lerp(0.85f, 1.3f, Seeded.Unit(path.seed + Salt, k, 22)) : 0.5f;
            }
            run += length;
        }
    }

    void Slab(Vector3 middle, Vector2 up, float half, int seed, int k)
    {
        float wide = half * Mathf.Lerp(0.7f, 1.05f, Seeded.Unit(seed + Salt, k, 23)), turned = (Seeded.Unit(seed + Salt, k, 24) - 0.5f) * 0.5f;
        var ahead = new Vector2(up.x * Mathf.Cos(turned) - up.y * Mathf.Sin(turned), up.x * Mathf.Sin(turned) + up.y * Mathf.Cos(turned));
        var side = new Vector2(-ahead.y, ahead.x);
        var top = new Vector3[SlabCorners];
        for (int j = 0; j < SlabCorners; j++)
        {
            float angle = j * Mathf.PI * 2f / SlabCorners, out_ = Mathf.Lerp(0.82f, 1.12f, Seeded.Unit(seed + Salt, k, 25 + j));
            var at = side * (Mathf.Cos(angle) * wide * out_) + ahead * (Mathf.Sin(angle) * StepDeep * out_);
            top[j] = middle + new Vector3(at.x, 0f, at.y);
        }
        for (int j = 0; j < SlabCorners; j++)
        {
            var a = top[j];
            var b = top[(j + 1) % SlabCorners];
            var under = Vector3.down * (StepThick * 2.2f);
            Face(middle, a, b);
            Face(a, b + under, b);
            Face(a, a + under, b + under);
        }
    }

    public static float Group(int seed, float along)
    {
        float t = along / GroupEvery;
        int knot = Mathf.FloorToInt(t);
        float f = t - knot;
        f = f * f * (3f - 2f * f);
        float n = Mathf.Lerp(Seeded.Unit(seed + Salt, knot, 7), Seeded.Unit(seed + Salt, knot + 1, 7), f);
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 0.85f, n));
    }

    public static float Steep(Vector2 local, Vector2 ahead, Vector2 side, Func<Vector2, float> groundAt)
    {
        float along = Mathf.Abs(groundAt(local + ahead * 0.5f) - groundAt(local - ahead * 0.5f));
        float across = Mathf.Abs(groundAt(local + side * 0.5f) - groundAt(local - side * 0.5f));
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(SteepFrom, SteepFull, Mathf.Max(along, across)));
    }

    void OnArea(WornPath path, Func<Vector2, float> groundAt, Vector2 frame)
    {
        float share = PathEarthLook.Of(path.ground).stones * Mathf.Lerp(0.6f, 1.2f, path.wear);
        float reach = path.halfWide[0];
        if (!Nears(path.line[0] - frame, path.line[0] - frame, reach + Apart)) return;
        int k = 0;
        for (float y = -reach; y <= reach; y += Apart)
            for (float x = -reach; x <= reach; x += Apart, k++)
            {
                var offset = new Vector2(x, y) + new Vector2(Seeded.Unit(path.seed + Salt, k, 1) - 0.5f, Seeded.Unit(path.seed + Salt, k, 6) - 0.5f) * Apart;
                float sides = offset.magnitude / reach;
                var at = path.line[0] + offset;
                if (!Holds(at - frame)) continue;
                float round = Mathf.Atan2(offset.y, offset.x) * reach;
                float often = Mathf.Lerp(0.06f, 0.5f, sides) * share, grouped = 0.45f + 1.3f * Group(path.seed, round), roll = Seeded.Unit(path.seed + Salt, k, 2);
                if (sides > 1.1f || roll > often * (grouped + 1.01f) || roll > often * (grouped + Steep(at - frame, Vector2.right, Vector2.up, groundAt))) continue;
                Laid(path, k, at, groundAt, frame);
            }
    }

    void Laid(WornPath path, int k, Vector2 at, Func<Vector2, float> groundAt, Vector2 frame)
    {
        float u = Seeded.Unit(path.seed + Salt, k, 3);
        float size = Mathf.Lerp(Smallest, Largest, Mathf.Pow(u, 1.6f));
        var local = at - frame;
        var tilt = new Vector2(Seeded.Unit(path.seed + Salt, k, 8) - 0.5f, Seeded.Unit(path.seed + Salt, k, 9) - 0.5f) * 24f;
        lying.Add(new Lying(new Vector3(local.x, groundAt(local) - size * Sunk, local.y), tilt, size, Seeded.Unit(path.seed + Salt, k, 4) * 360f, Mathf.FloorToInt(Seeded.Unit(path.seed + Salt, k, 5) * 3f), k));
    }

    public void Bedded(Vector3 surface, float size, int seed, int k)
    {
        var tilt = new Vector2(Seeded.Unit(seed + Salt, k, 8) - 0.5f, Seeded.Unit(seed + Salt, k, 9) - 0.5f) * 24f;
        Stone(surface - Vector3.up * (size * Sunk), size, Seeded.Unit(seed + Salt, k, 4) * 360f, tilt, Mathf.FloorToInt(Seeded.Unit(seed + Salt, k, 5) * 3f), k);
    }

    public void Root(IReadOnlyList<Vector3> line, float thick)
    {
        for (int i = 0; i + 1 < line.Count; i++)
        {
            var a = line[i];
            var b = line[i + 1];
            var along = (b - a).normalized;
            var side = Vector3.Cross(along, Vector3.up);
            if (side.sqrMagnitude < 1e-6f) side = Vector3.right;
            side = side.normalized;
            var up = Vector3.Cross(side, along).normalized;
            float ta = thick * (1f - 0.6f * i / (line.Count - 1f)), tb = thick * (1f - 0.6f * (i + 1) / (line.Count - 1f));
            for (int j = 0; j < 4; j++)
            {
                float u0 = j * Mathf.PI * 0.5f, u1 = (j + 1) * Mathf.PI * 0.5f;
                var d0 = side * Mathf.Cos(u0) + up * Mathf.Sin(u0);
                var d1 = side * Mathf.Cos(u1) + up * Mathf.Sin(u1);
                Face(a + d0 * ta, b + d0 * tb, b + d1 * tb, WornChannel);
                Face(a + d0 * ta, b + d1 * tb, a + d1 * ta, WornChannel);
            }
        }
    }

    static readonly Color BareChannel = new(0f, 1f, 0f, 1f), WornChannel = new(0f, 0f, 1f, 1f);

    void Stone(Vector3 at, float size, float turn, Vector2 tilt, int kind, int k)
    {
        stones.Add(at);
        int ring = RingOf(kind);
        float high = size * (0.5f + 0.15f * kind);
        var rot = Quaternion.Euler(tilt.x, turn, tilt.y);
        var girth = new Vector3[ring];
        var shoulder = new Vector3[ring];
        for (int j = 0; j < ring; j++)
        {
            float angle = j * Mathf.PI * 2f / ring;
            float reach = size * (0.8f + 0.4f * Seeded.Unit(Salt + kind, k, j)) * (j % 2 == 0 ? 1f : 0.88f);
            var dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle) * 0.75f);
            girth[j] = at + rot * (dir * reach);
            shoulder[j] = at + rot * (dir * reach * (0.62f + 0.1f * Seeded.Unit(Salt + kind, k, j + 16)) + Vector3.up * high * 0.62f);
        }
        var top = at + rot * new Vector3(size * 0.12f, high, 0f);
        var bottom = at + new Vector3(0f, -size * 0.6f, 0f);
        for (int j = 0; j < ring; j++)
        {
            int next = (j + 1) % ring;
            Face(girth[j], shoulder[j], shoulder[next]);
            Face(girth[j], shoulder[next], girth[next]);
            Face(shoulder[j], top, shoulder[next]);
            Face(girth[next], bottom, girth[j]);
        }
    }

    void Face(Vector3 a, Vector3 b, Vector3 c) => Face(a, b, c, BareChannel);

    void Face(Vector3 a, Vector3 b, Vector3 c, Color colour)
    {
        var normal = Vector3.Cross(b - a, c - a).normalized;
        int first = verts.Count;
        Corner(a, normal, colour);
        Corner(b, normal, colour);
        Corner(c, normal, colour);
        tris.Add(first);
        tris.Add(first + 1);
        tris.Add(first + 2);
    }

    void Corner(Vector3 at, Vector3 normal, Color colour)
    {
        verts.Add(at);
        normals.Add(normal);
        colors.Add(colour);
    }
}
