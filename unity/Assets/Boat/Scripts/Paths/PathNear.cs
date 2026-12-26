using System.Collections.Generic;
using UnityEngine;

// The path kit's near map (C172): every path handed to it as four bytes a cell in the frame it is asked for: how far
// the nearest path's middle line is (0 on it, 255 at Range or past it), that path's wear, its half width there (over
// MostHalfWide) and the ground it crosses (PathGround, over Kinds), a Cell apart, or wider where the paths spread so
// that no side passes MostCells. The ground's and the grass's shaders read it
// filtered, so its edge is smooth at any cell (PathKit.hlsl). Where two paths are near, the one whose edge is nearer wins.
public sealed class PathNear
{
    public const float Cell = 0.33f, Range = 4f, MostHalfWide = 2f;
    public const int Kinds = 8, MostCells = 1024;
    public readonly Vector2 corner;
    public readonly float cell;
    public readonly int wide, deep;
    public readonly byte[] cells;

    PathNear(Vector2 corner, float cell, int wide, int deep)
    {
        this.corner = corner;
        this.cell = cell;
        this.wide = wide;
        this.deep = deep;
        cells = new byte[wide * deep * 4];
    }

    public Vector2 Per => new(1f / (wide * cell), 1f / (deep * cell));
    public Vector4 Rect => new(corner.x, corner.y, Per.x, Per.y);

    public static PathNear Of(IReadOnlyList<WornPath> paths, Vector2 frame)
    {
        if (paths == null || paths.Count == 0) return null;
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in paths) p.Bounds(ref lo, ref hi, 0f);
        if (lo.x > hi.x) return null;
        float cell = Mathf.Max(Cell, Mathf.Max(hi.x - lo.x, hi.y - lo.y) / (MostCells - 2f * (Range / Cell + 1f)));
        lo -= Vector2.one * (Range + cell);
        hi += Vector2.one * (Range + cell);
        var map = new PathNear(lo - frame, cell, Mathf.CeilToInt((hi.x - lo.x) / cell), Mathf.CeilToInt((hi.y - lo.y) / cell));
        var from = new float[map.wide * map.deep];
        var edge = new float[map.wide * map.deep];
        var who = new int[map.wide * map.deep];
        var width = new float[map.wide * map.deep];
        var wear = new float[map.wide * map.deep];
        for (int k = 0; k < from.Length; k++)
        {
            from[k] = float.MaxValue;
            edge[k] = float.MaxValue;
            who[k] = -1;
        }
        for (int n = 0; n < paths.Count; n++)
        {
            var p = paths[n];
            if (p.Area) map.Near(lo, p.line[0], p.line[0], p.halfWide[0], p.halfWide[0], p.WearAt(0), p.WearAt(0), n, from, edge, who, width, wear);
            else
                for (int i = 0; i + 1 < p.line.Count; i++) map.Near(lo, p.line[i], p.line[i + 1], p.halfWide[i], p.halfWide[i + 1], p.WearAt(i), p.WearAt(i + 1), n, from, edge, who, width, wear);
        }
        for (int k = 0; k < from.Length; k++)
        {
            int c = k * 4;
            map.cells[c] = (byte)Mathf.RoundToInt(Mathf.Clamp01(from[k] / Range) * 255f);
            if (who[k] < 0) continue;
            var p = paths[who[k]];
            map.cells[c + 1] = (byte)Mathf.RoundToInt(Mathf.Clamp01(wear[k]) * 255f);
            map.cells[c + 2] = (byte)Mathf.RoundToInt(Mathf.Clamp01(width[k] / MostHalfWide) * 255f);
            map.cells[c + 3] = (byte)Mathf.RoundToInt((float)p.ground / (Kinds - 1) * 255f);
        }
        return map;
    }

    public bool On(Vector2 at, float room)
    {
        int i = Mathf.FloorToInt((at.x - corner.x) / cell), j = Mathf.FloorToInt((at.y - corner.y) / cell);
        if (i < 0 || j < 0 || i >= wide || j >= deep) return false;
        int c = (j * wide + i) * 4;
        return cells[c] < 255 && cells[c] / 255f * Range < cells[c + 2] / 255f * MostHalfWide + room;
    }

    public bool Any(Vector2 lo, Vector2 hi)
    {
        int i0 = Mathf.Max(0, Mathf.FloorToInt((lo.x - corner.x) / cell) - 1), i1 = Mathf.Min(wide - 1, Mathf.FloorToInt((hi.x - corner.x) / cell) + 1);
        int j0 = Mathf.Max(0, Mathf.FloorToInt((lo.y - corner.y) / cell) - 1), j1 = Mathf.Min(deep - 1, Mathf.FloorToInt((hi.y - corner.y) / cell) + 1);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
                if (cells[(j * wide + i) * 4] < 255) return true;
        return false;
    }

    void Near(Vector2 lo, Vector2 a, Vector2 b, float wideA, float wideB, float wearA, float wearB, int n, float[] from, float[] edge, int[] who, float[] width, float[] wear)
    {
        float reach = Range + Mathf.Max(wideA, wideB);
        var low = Vector2.Min(a, b) - Vector2.one * reach;
        var high = Vector2.Max(a, b) + Vector2.one * reach;
        int i0 = Mathf.Max(0, Mathf.FloorToInt((low.x - lo.x) / cell)), i1 = Mathf.Min(wide - 1, Mathf.CeilToInt((high.x - lo.x) / cell));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((low.y - lo.y) / cell)), j1 = Mathf.Min(deep - 1, Mathf.CeilToInt((high.y - lo.y) / cell));
        var ab = b - a;
        float length = Mathf.Max(ab.sqrMagnitude, 1e-6f);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var at = lo + new Vector2((i + 0.5f) * cell, (j + 0.5f) * cell);
                float t = Mathf.Clamp01(Vector2.Dot(at - a, ab) / length);
                float d = (a + ab * t - at).magnitude;
                float w = Mathf.Lerp(wideA, wideB, t);
                int k = j * wide + i;
                if (d - w >= edge[k]) continue;
                edge[k] = d - w;
                from[k] = d;
                who[k] = n;
                width[k] = w;
                wear[k] = Mathf.Lerp(wearA, wearB, t);
            }
    }

    public float At(Vector2 local) => Channel(local, 0, Range);

    public float WideAt(Vector2 local) => Channel(local, 2, MostHalfWide);

    public float WearAt(Vector2 local) => Channel(local, 1, 1f);

    public PathGround GroundAt(Vector2 local) => (PathGround)Mathf.RoundToInt(Channel(local, 3, Kinds - 1));

    float Channel(Vector2 local, int channel, float scale)
    {
        int i = Mathf.FloorToInt((local.x - corner.x) / cell), j = Mathf.FloorToInt((local.y - corner.y) / cell);
        if (i < 0 || j < 0 || i >= wide || j >= deep) return channel == 0 ? Range : 0f;
        return cells[(j * wide + i) * 4 + channel] / 255f * scale;
    }
}
