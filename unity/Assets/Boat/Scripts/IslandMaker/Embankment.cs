using System.Collections.Generic;
using UnityEngine;

// A city street raised by the water to the quay's height (C41): heaped earth along a line of heights, as wide as the street and FillPad beside it, its bank falling to the land at Batter and to the sea at its face (walled where a boat lies alongside, banked elsewhere); Banks holds an island's embankments over a grid of Cell, so a height asks only the segments that can reach it; applied after the rivers and before the ways, and its top and banks above the sea are made ground (IslandGround.Road). The ground's drawn grid carries a fill (C43, Drawn): a grid point within DrawnReach of a cell of a banked fill's line takes its top, so the triangles under a street's middle lie at the fill's height and not on the bank's slope a cell either side; a walled face is carried only to its edge, so its wall stands at the water, and its fill is built as masonry from the bed to its top (Masonry: the top of a walled fill at a point within its width), which play draws solid, since a fill narrower than the grid's cells sags between them.
public sealed class Embankment
{
    public const float Batter = 0.25f, BankedFace = 0.67f, WalledFace = 4f, Shoulder = 1f, DrawnReach = 1.42f;

    public float half, face = BankedFace;
    public readonly List<Vector3> path = new();
    public Way restore;
    public List<Vector3> before;

    public int Segments => Mathf.Max(1, path.Count - 1);

    public float Top
    {
        get
        {
            float top = float.MinValue;
            foreach (var q in path) top = Mathf.Max(top, q.y);
            return top;
        }
    }

    public float Reach(float top) => half + Mathf.Max(0f, top - IslandShape.LandFloor) / Batter + Shoulder + 1f;

    public void Bounds(int k, out Vector2 low, out Vector2 high, out float top)
    {
        var a = path[Mathf.Min(k, path.Count - 1)];
        var b = path[Mathf.Min(k + 1, path.Count - 1)];
        top = Mathf.Max(a.y, b.y);
        float r = Reach(top);
        low = Vector2.Min(new Vector2(a.x, a.z), new Vector2(b.x, b.z)) - new Vector2(r, r);
        high = Vector2.Max(new Vector2(a.x, a.z), new Vector2(b.x, b.z)) + new Vector2(r, r);
    }

    public void Nearest(int k, Vector2 p, out float off, out float y)
    {
        var a3 = path[Mathf.Min(k, path.Count - 1)];
        var b3 = path[Mathf.Min(k + 1, path.Count - 1)];
        var a = new Vector2(a3.x, a3.z);
        var ab = new Vector2(b3.x, b3.z) - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
        off = (a + ab * t - p).magnitude - half;
        y = Mathf.Lerp(a3.y, b3.y, t);
    }

    public float Surface(int k, Vector2 p, float h)
    {
        Nearest(k, p, out float off, out float y);
        return y - Mathf.Max(0f, off) * (h < 0f ? face : Batter);
    }

    public float Carried(int k, Vector2 p, float h, float grid)
    {
        Nearest(k, p, out float off, out float y);
        float within = face >= WalledFace ? 0f : Mathf.Max(0f, grid * DrawnReach - half);
        return off <= within ? Mathf.Max(h, y) : h;
    }

    public bool Made(int k, Vector2 p, float h)
    {
        Nearest(k, p, out float off, out float y);
        return off <= Mathf.Max(0f, y - h) / Batter + Shoulder;
    }
}

public sealed class Banks
{
    public const float Cell = 16f;

    readonly List<Embankment> all = new();
    readonly Dictionary<long, List<(Embankment bank, int segment)>> cells = new();
    float highest = float.MinValue;

    public int Count => all.Count;

    public IReadOnlyList<Embankment> All => all;

    static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

    static long Key(Vector2 p) => Key(Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell));

    public void Add(Embankment e)
    {
        all.Add(e);
        for (int k = 0; k < e.Segments; k++)
        {
            e.Bounds(k, out var low, out var high, out float top);
            highest = Mathf.Max(highest, top);
            for (int j = Mathf.FloorToInt(low.y / Cell); j <= Mathf.FloorToInt(high.y / Cell); j++)
                for (int i = Mathf.FloorToInt(low.x / Cell); i <= Mathf.FloorToInt(high.x / Cell); i++)
                {
                    long key = Key(i, j);
                    if (!cells.TryGetValue(key, out var list)) cells[key] = list = new List<(Embankment, int)>();
                    list.Add((e, k));
                }
        }
    }

    public void Clear()
    {
        all.Clear();
        cells.Clear();
        highest = float.MinValue;
    }

    public float Apply(Vector2 p, float h)
    {
        if (all.Count == 0 || h >= highest || !cells.TryGetValue(Key(p), out var list)) return h;
        float most = h;
        foreach (var (bank, k) in list) most = Mathf.Max(most, bank.Surface(k, p, h));
        return most;
    }

    public float Drawn(Vector2 p, float h, float grid)
    {
        if (all.Count == 0 || h >= highest || !cells.TryGetValue(Key(p), out var list)) return h;
        float most = h;
        foreach (var (bank, k) in list) most = Mathf.Max(most, bank.Carried(k, p, h, grid));
        return most;
    }

    public bool ByAWall(Vector2 p, float grid)
    {
        if (all.Count == 0 || !cells.TryGetValue(Key(p), out var list)) return false;
        foreach (var (bank, k) in list)
        {
            if (bank.face < Embankment.WalledFace) continue;
            bank.Nearest(k, p, out float off, out _);
            if (off <= grid * Embankment.DrawnReach) return true;
        }
        return false;
    }

    public float Masonry(Vector2 p)
    {
        float top = float.NegativeInfinity;
        if (all.Count == 0 || !cells.TryGetValue(Key(p), out var list)) return top;
        foreach (var (bank, k) in list)
        {
            if (bank.face < Embankment.WalledFace) continue;
            bank.Nearest(k, p, out float off, out float y);
            if (off <= 0f) top = Mathf.Max(top, y);
        }
        return top;
    }

    public bool On(Vector2 p)
    {
        if (all.Count == 0 || !cells.TryGetValue(Key(p), out var list)) return false;
        foreach (var (bank, k) in list)
        {
            bank.Nearest(k, p, out float off, out _);
            if (off <= 0f) return true;
        }
        return false;
    }

    public bool Made(Vector2 p, float h)
    {
        if (all.Count == 0 || h < 0f || !cells.TryGetValue(Key(p), out var list)) return false;
        foreach (var (bank, k) in list)
            if (bank.Made(k, p, h)) return true;
        return false;
    }
}
