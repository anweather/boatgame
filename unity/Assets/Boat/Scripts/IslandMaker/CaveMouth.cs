using System.Collections.Generic;
using UnityEngine;

// A cave's mouth in a height-map island, with no gap (D27). The ground is a grid of quads; the mouth cuts whole cells out of it (the cut), and the cut's edge is one closed loop of the grid's own vertices (the collar), at the very heights the ground mesh gives them. The cave's mesh begins at the collar: each collar vertex is joined to a vertex of the throat, a ring pushed into the hill under the ground, so every edge of the hole is shared by one ground quad and one cave quad and the seam is watertight by construction. The cave inside (rooms, passages) is its own mesh hung from the throat.
public sealed class CaveMouth
{
    public readonly Vector2 origin;
    public readonly float step;
    public readonly Vector2 at, into;
    public readonly float width;
    public readonly HashSet<Vector2Int> cut = new();
    public readonly List<Vector2Int> collarCorners = new();
    public readonly List<Vector3> collar = new();
    public readonly List<Vector3> throat = new();

    CaveMouth(Vector2 origin, float step, Vector2 at, Vector2 into, float width)
    {
        this.origin = origin;
        this.step = step;
        this.at = at;
        this.into = into.normalized;
        this.width = width;
    }

    public Vector2 Corner(Vector2Int c) => origin + new Vector2(c.x * step, c.y * step);

    public Vector2 CellMiddle(Vector2Int c) => origin + new Vector2((c.x + 0.5f) * step, (c.y + 0.5f) * step);

    public static CaveMouth Cut(System.Func<Vector2, float> height, Vector2 origin, float step, Vector2 at, Vector2 into, float width, float depth, float cover = 1.5f)
    {
        var m = new CaveMouth(origin, step, at, into, Mathf.Max(width, step * 3f));
        var across = new Vector2(-m.into.y, m.into.x);
        int reach = Mathf.CeilToInt(m.width / step) + 2;
        var middle = new Vector2Int(Mathf.FloorToInt((at.x - origin.x) / step), Mathf.FloorToInt((at.y - origin.y) / step));
        for (int j = -reach; j <= reach; j++)
            for (int i = -reach; i <= reach; i++)
            {
                var c = middle + new Vector2Int(i, j);
                var off = m.CellMiddle(c) - at;
                float a = Vector2.Dot(off, across) / (m.width * 0.5f), b = Vector2.Dot(off, m.into) / (m.width * 0.5f);
                if (a * a + b * b <= 1f) m.cut.Add(c);
            }
        m.Close();
        m.Chain();
        foreach (var c in m.collarCorners)
        {
            var p = m.Corner(c);
            m.collar.Add(new Vector3(p.x, height(p), p.y));
            var q = p + m.into * depth;
            m.throat.Add(new Vector3(q.x, Mathf.Min(height(p), height(q) - cover - m.width * 0.5f), q.y));
        }
        return m;
    }

    void Close()
    {
        bool changed = true;
        while (changed)
        {
            changed = false;
            var add = new List<Vector2Int>();
            foreach (var c in cut)
            {
                foreach (var d in new[] { new Vector2Int(1, 1), new Vector2Int(1, -1) })
                {
                    var o = c + d;
                    if (cut.Contains(o) && !cut.Contains(new Vector2Int(c.x + d.x, c.y)) && !cut.Contains(new Vector2Int(c.x, c.y + d.y))) add.Add(new Vector2Int(c.x + d.x, c.y));
                }
            }
            foreach (var c in add) changed |= cut.Add(c);
        }
    }

    void Chain()
    {
        var next = new Dictionary<Vector2Int, Vector2Int>();
        foreach (var c in cut)
        {
            var a = c;
            var b = c + new Vector2Int(1, 0);
            var e = c + new Vector2Int(1, 1);
            var f = c + new Vector2Int(0, 1);
            if (!cut.Contains(c + new Vector2Int(0, -1))) next[a] = b;
            if (!cut.Contains(c + new Vector2Int(1, 0))) next[b] = e;
            if (!cut.Contains(c + new Vector2Int(0, 1))) next[e] = f;
            if (!cut.Contains(c + new Vector2Int(-1, 0))) next[f] = a;
        }
        if (next.Count == 0) return;
        var start = new Vector2Int(0, 0);
        bool first = true;
        foreach (var k in next.Keys)
            if (first || k.y < start.y || (k.y == start.y && k.x < start.x))
            {
                start = k;
                first = false;
            }
        var v = start;
        do
        {
            collarCorners.Add(v);
            v = next[v];
        } while (v != start && collarCorners.Count <= next.Count);
    }

    public int OpenEdges => collarCorners.Count;
}
