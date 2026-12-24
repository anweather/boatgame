using System.Collections.Generic;
using UnityEngine;

// The town's ground in cells of the wall's step (C52): the cells its built points cover with every gap narrower than Close filled, less what is beyond the wall and what no way in from the edge leaves; how far a place is from the built ground and from the town's main body, and the outlines of what is inside.
internal sealed class CityWallGrid
{
    public const float Close = 30f;
    const float MainClose = 10f, MainShare = 0.25f;

    readonly Vector2 origin;
    readonly int nx, ny;
    readonly bool[] inside;
    bool[] closed;
    float[] near, main;

    public CityWallGrid(List<WallPoint> built, List<(CityStreet street, Vector2 at, bool end)> loose, float margin)
    {
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var b in built)
        {
            lo = Vector2.Min(lo, b.at);
            hi = Vector2.Max(hi, b.at);
        }
        foreach (var l in loose)
        {
            lo = Vector2.Min(lo, l.at);
            hi = Vector2.Max(hi, l.at);
        }
        origin = lo - Vector2.one * margin;
        nx = Mathf.CeilToInt((hi.x - lo.x + margin * 2f) / CityWalls.Step) + 1;
        ny = Mathf.CeilToInt((hi.y - lo.y + margin * 2f) / CityWalls.Step) + 1;
        inside = new bool[nx * ny];
    }

    bool In(int i, int j) => i >= 0 && j >= 0 && i < nx && j < ny && inside[j * nx + i];

    public float FromBuilt(Vector2 p)
    {
        int i = Mathf.FloorToInt((p.x - origin.x) / CityWalls.Step), j = Mathf.FloorToInt((p.y - origin.y) / CityWalls.Step);
        return i >= 0 && j >= 0 && i < nx && j < ny ? near[j * nx + i] : float.MaxValue;
    }

    public float FromMain(Vector2 p)
    {
        int i = Mathf.FloorToInt((p.x - origin.x) / CityWalls.Step), j = Mathf.FloorToInt((p.y - origin.y) / CityWalls.Step);
        return main != null && i >= 0 && j >= 0 && i < nx && j < ny ? main[j * nx + i] : float.MaxValue;
    }

    public void Main(float reach)
    {
        var outer = new bool[nx * ny];
        for (int k = 0; k < outer.Length; k++) outer[k] = !closed[k];
        var fromOut = Distance(outer);
        var core = new bool[nx * ny];
        for (int k = 0; k < core.Length; k++) core[k] = fromOut[k] > reach;
        var fromCore = Distance(core);
        var opened = new bool[nx * ny];
        for (int k = 0; k < opened.Length; k++) opened[k] = closed[k] && fromCore[k] <= reach;
        var part = new int[nx * ny];
        var sizes = new List<int> { 0 };
        var queue = new Queue<int>();
        for (int k = 0; k < opened.Length; k++)
        {
            if (!opened[k] || part[k] != 0) continue;
            int label = sizes.Count, size = 0;
            part[k] = label;
            queue.Enqueue(k);
            while (queue.Count > 0)
            {
                int c = queue.Dequeue(), i = c % nx, j = c / nx;
                size++;
                foreach (int o in new[] { i > 0 ? c - 1 : -1, i < nx - 1 ? c + 1 : -1, j > 0 ? c - nx : -1, j < ny - 1 ? c + nx : -1 })
                    if (o >= 0 && opened[o] && part[o] == 0)
                    {
                        part[o] = label;
                        queue.Enqueue(o);
                    }
            }
            sizes.Add(size);
        }
        int largest = 0;
        foreach (int z in sizes) largest = Mathf.Max(largest, z);
        for (int k = 0; k < opened.Length; k++) opened[k] = opened[k] && sizes[part[k]] >= largest * MainShare;
        main = Distance(opened);
    }

    public bool Inside(Vector2 p) => In(Mathf.FloorToInt((p.x - origin.x) / CityWalls.Step), Mathf.FloorToInt((p.y - origin.y) / CityWalls.Step));

    bool[] Cover(List<WallPoint> built)
    {
        var seed = new bool[nx * ny];
        foreach (var b in built)
        {
            float fx = (b.at.x - origin.x) / CityWalls.Step - 0.5f, fy = (b.at.y - origin.y) / CityWalls.Step - 0.5f, r = b.pad / CityWalls.Step;
            for (int j = Mathf.Max(0, Mathf.FloorToInt(fy - r)); j <= Mathf.Min(ny - 1, Mathf.CeilToInt(fy + r)); j++)
                for (int i = Mathf.Max(0, Mathf.FloorToInt(fx - r)); i <= Mathf.Min(nx - 1, Mathf.CeilToInt(fx + r)); i++)
                    if ((i - fx) * (i - fx) + (j - fy) * (j - fy) <= r * r) seed[j * nx + i] = true;
        }
        return seed;
    }

    bool[] Cells(List<WallPoint> built)
    {
        var at = new bool[nx * ny];
        foreach (var b in built)
        {
            int i = Mathf.FloorToInt((b.at.x - origin.x) / CityWalls.Step), j = Mathf.FloorToInt((b.at.y - origin.y) / CityWalls.Step);
            if (i >= 0 && j >= 0 && i < nx && j < ny) at[j * nx + i] = true;
        }
        return at;
    }

    public void Fill(List<WallPoint> built, List<WallPoint> away, float room, float awayRoom)
    {
        var mine = Cover(built);
        var kept = Cover(away);
        near = Distance(mine);
        var seed = new bool[nx * ny];
        for (int k = 0; k < seed.Length; k++) seed[k] = mine[k] || kept[k];
        var all = away.Count > 0 ? Distance(seed) : near;
        var beyond = new bool[nx * ny];
        for (int k = 0; k < beyond.Length; k++) beyond[k] = all[k] > Close;
        var far = Distance(beyond);
        for (int k = 0; k < inside.Length; k++) inside[k] = seed[k] || far[k] > Close;
        var grown = new bool[nx * ny];
        for (int k = 0; k < grown.Length; k++) grown[k] = !(all[k] <= MainClose);
        var shrink = Distance(grown);
        closed = new bool[nx * ny];
        for (int k = 0; k < closed.Length; k++) closed[k] = shrink[k] > MainClose;
        if (away.Count > 0)
        {
            var fromMine = Distance(Cells(built));
            var fromAway = Distance(Cells(away));
            for (int k = 0; k < inside.Length; k++)
            {
                kept[k] = kept[k] && !mine[k];
                if (kept[k] || !mine[k] && fromMine[k] - room > fromAway[k] - awayRoom) inside[k] = false;
            }
        }
        var reached = new bool[nx * ny];
        var queue = new Queue<int>();
        void Reach(int i, int j)
        {
            if (i < 0 || j < 0 || i >= nx || j >= ny) return;
            int k = j * nx + i;
            if (reached[k] || inside[k]) return;
            reached[k] = true;
            queue.Enqueue(k);
        }
        for (int i = 0; i < nx; i++)
        {
            Reach(i, 0);
            Reach(i, ny - 1);
        }
        for (int j = 0; j < ny; j++)
        {
            Reach(0, j);
            Reach(nx - 1, j);
        }
        for (int k = 0; k < kept.Length; k++)
            if (kept[k]) Reach(k % nx, k / nx);
        while (queue.Count > 0)
        {
            int k = queue.Dequeue(), i = k % nx, j = k / nx;
            Reach(i + 1, j);
            Reach(i - 1, j);
            Reach(i, j + 1);
            Reach(i, j - 1);
        }
        for (int k = 0; k < inside.Length; k++) inside[k] = !reached[k];
    }

    float[] Distance(bool[] seed)
    {
        float a = CityWalls.Step, b = CityWalls.Step * 1.4142f;
        var d = new float[nx * ny];
        for (int k = 0; k < d.Length; k++) d[k] = seed[k] ? 0f : float.MaxValue * 0.25f;
        for (int j = 0; j < ny; j++)
            for (int i = 0; i < nx; i++)
            {
                int k = j * nx + i;
                float v = d[k];
                if (i > 0) v = Mathf.Min(v, d[k - 1] + a);
                if (j > 0)
                {
                    v = Mathf.Min(v, d[k - nx] + a);
                    if (i > 0) v = Mathf.Min(v, d[k - nx - 1] + b);
                    if (i < nx - 1) v = Mathf.Min(v, d[k - nx + 1] + b);
                }
                d[k] = v;
            }
        for (int j = ny - 1; j >= 0; j--)
            for (int i = nx - 1; i >= 0; i--)
            {
                int k = j * nx + i;
                float v = d[k];
                if (i < nx - 1) v = Mathf.Min(v, d[k + 1] + a);
                if (j < ny - 1)
                {
                    v = Mathf.Min(v, d[k + nx] + a);
                    if (i < nx - 1) v = Mathf.Min(v, d[k + nx + 1] + b);
                    if (i > 0) v = Mathf.Min(v, d[k + nx - 1] + b);
                }
                d[k] = v;
            }
        return d;
    }

    public List<List<Vector2>> Outlines()
    {
        int w = nx + 1;
        var next = new Dictionary<int, List<int>>();
        void Edge(int i0, int j0, int i1, int j1)
        {
            int from = j0 * w + i0;
            if (!next.TryGetValue(from, out var l)) next[from] = l = new List<int>();
            l.Add(j1 * w + i1);
        }
        for (int j = 0; j < ny; j++)
            for (int i = 0; i < nx; i++)
            {
                if (!In(i, j)) continue;
                if (!In(i, j - 1)) Edge(i, j, i + 1, j);
                if (!In(i + 1, j)) Edge(i + 1, j, i + 1, j + 1);
                if (!In(i, j + 1)) Edge(i + 1, j + 1, i, j + 1);
                if (!In(i - 1, j)) Edge(i, j + 1, i, j);
            }
        var loops = new List<List<Vector2>>();
        var starts = new List<int>(next.Keys);
        starts.Sort();
        foreach (int s in starts)
            while (next.TryGetValue(s, out var l) && l.Count > 0)
            {
                var loop = new List<Vector2>();
                int at = s;
                while (next.TryGetValue(at, out var outs) && outs.Count > 0)
                {
                    loop.Add(origin + new Vector2(at % w, at / w) * CityWalls.Step);
                    int to = outs[outs.Count - 1];
                    outs.RemoveAt(outs.Count - 1);
                    at = to;
                    if (at == s) break;
                }
                if (loop.Count > 8) loops.Add(loop);
            }
        return loops;
    }
}
