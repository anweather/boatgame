using System;
using System.Collections.Generic;
using UnityEngine;

// Where somebody can stand dry in a great city (#578): what is really over a head, read off the very shapes the city is drawn from (a stall's awning, a row of eaves, an arcade, a tree's crown), sampled Fine apart: a cell is dry when something hangs over it between Low and High and nothing stands in it. Along the edge of what is dry, a body in from the drip and out of any walled room, places are set in bays of two or three, each with its face to the rain (Spots). Worked out once on a worker soon after the city stands, so that it is known at the first drop; without -city-clothes nobody asks.
public sealed class RainCover
{
    public const float Fine = 0.25f, Low = 1.92f, High = 9f, Apart = 0.62f, BayApart = 1.7f, Room = 0.27f;
    public const int MostInABay = 3;
    const float FromFeet = 0.3f, ToHead = 1.85f;

    readonly Func<Vector2, float> ground;
    readonly Dictionary<Vector2Int, float> over = new(), feet = new();
    readonly HashSet<Vector2Int> stands = new();
    readonly Dictionary<Vector2Int, List<StallTops>> counters = new();
    readonly List<StallTops> stalls = new();
    const float StallCell = 4f, LiesFlat = 0.35f;

    public int Dry => over.Count;

    public RainCover(Func<Vector2, float> ground) => this.ground = ground;

    static Vector2Int Cell(Vector2 p) => new(Mathf.FloorToInt(p.x / Fine), Mathf.FloorToInt(p.y / Fine));

    static Vector2 Middle(Vector2Int c) => new((c.x + 0.5f) * Fine, (c.y + 0.5f) * Fine);

    float Feet(Vector2Int c)
    {
        if (!feet.TryGetValue(c, out float y)) feet[c] = y = ground(Middle(c));
        return y;
    }

    public void Add(KitMesh mesh)
    {
        foreach (var s in mesh.skins) Add(s.vertices, s.triangles);
        Add(mesh.thatch.vertices, mesh.thatch.triangles);
    }

    public void Add(IReadOnlyList<Vector3> points, IReadOnlyList<int> triangles)
    {
        for (int t = 0; t < triangles.Count; t += 3)
        {
            Vector3 a = points[triangles[t]], b = points[triangles[t + 1]] - a, c = points[triangles[t + 2]] - a;
            Sample(a, b, c);
            Goods(a, b, c);
        }
    }

    void Sample(Vector3 a, Vector3 b, Vector3 c)
    {
        int m = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(b.magnitude, c.magnitude) / (Fine * 0.8f)), 1, 200);
        for (int i = 0; i < m; i++)
            for (int j = 0; i + j < m; j++)
            {
                At(a + b * ((i + 0.33f) / m) + c * ((j + 0.33f) / m));
                if (i + j + 1 < m) At(a + b * ((i + 0.67f) / m) + c * ((j + 0.67f) / m));
            }
    }

    static Vector2Int StallAt(Vector2 p) => new(Mathf.FloorToInt(p.x / StallCell), Mathf.FloorToInt(p.y / StallCell));

    void Stall(Vector2 at, Vector2 facing)
    {
        var around = new StallTops(at, facing, ground(at));
        stalls.Add(around);
        for (int k = 0; k < 9; k++)
        {
            var c = StallAt(at) + new Vector2Int(k % 3 - 1, k / 3 - 1);
            if (!counters.TryGetValue(c, out var l)) counters[c] = l = new List<StallTops>();
            l.Add(around);
        }
    }

    void Goods(Vector3 a, Vector3 b, Vector3 c)
    {
        if (!counters.TryGetValue(StallAt(new Vector2(a.x, a.z)), out var near) || Vector3.Cross(b, c).normalized.y < LiesFlat) return;
        int m = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(b.magnitude, c.magnitude) / (Fine * 0.25f)), 1, 80);
        for (int i = 0; i <= m; i++)
            for (int j = 0; i + j <= m; j++)
                foreach (var s in near) s.See(a + b * ((float)i / m) + c * ((float)j / m));
    }

    void At(Vector3 p)
    {
        var c = Cell(new Vector2(p.x, p.z));
        float h = p.y - Feet(c);
        if (h > FromFeet && h < ToHead) stands.Add(c);
        else if (h >= Low && h < High && (!over.TryGetValue(c, out float was) || h < was)) over[c] = h;
    }

    bool Clear(Vector2 p)
    {
        int n = Mathf.CeilToInt(Room / Fine);
        var at = Cell(p);
        for (int j = -n; j <= n; j++)
            for (int i = -n; i <= n; i++)
            {
                var c = at + new Vector2Int(i, j);
                if ((Middle(c) - p).magnitude < Room + Fine * 0.4f && stands.Contains(c)) return false;
            }
        return true;
    }

    bool Covered(Vector2Int c)
    {
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
                if (!over.ContainsKey(c + new Vector2Int(i, j))) return false;
        return true;
    }

    Vector2? Outward(Vector2Int c)
    {
        var sum = Vector2.zero;
        for (int k = 0; k < 16; k++)
        {
            float a = k * Mathf.PI / 8f;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            int n = 1;
            while (n <= 5 && Cell(Middle(c) + way * (n * Fine)) is var q && over.ContainsKey(q) && !stands.Contains(q)) n++;
            if (n <= 5 && !stands.Contains(Cell(Middle(c) + way * (n * Fine)))) sum += way / n;
        }
        return sum.magnitude < 0.5f ? null : sum.normalized;
    }

    public List<(Vector2 at, Vector2 facing, int bay)> Spots(Func<Vector2, bool> indoors)
    {
        var edge = new List<(Vector2 at, Vector2 facing)>();
        foreach (var c in over.Keys)
            if (Covered(c) && Clear(Middle(c)) && !indoors(Middle(c)) && Outward(c) is { } out_) edge.Add((Middle(c), out_));
        edge.Sort((x, y) => x.at.x != y.at.x ? x.at.x.CompareTo(y.at.x) : x.at.y.CompareTo(y.at.y));
        return Bays(edge);
    }

    static List<(Vector2 at, Vector2 facing, int bay)> Bays(List<(Vector2 at, Vector2 facing)> edge)
    {
        var near = new Dictionary<Vector2Int, List<int>>();
        static Vector2Int Wide(Vector2 p) => new(Mathf.FloorToInt(p.x / BayApart), Mathf.FloorToInt(p.y / BayApart));
        for (int i = 0; i < edge.Count; i++)
        {
            if (!near.TryGetValue(Wide(edge[i].at), out var l)) near[Wide(edge[i].at)] = l = new List<int>();
            l.Add(i);
        }
        List<int> Round(Vector2 p)
        {
            var all = new List<int>();
            for (int k = 0; k < 9; k++)
                if (near.TryGetValue(Wide(p) + new Vector2Int(k % 3 - 1, k / 3 - 1), out var l)) all.AddRange(l);
            return all;
        }
        var spots = new List<(Vector2 at, Vector2 facing, int bay)>();
        var used = new bool[edge.Count];
        for (int i = 0, bay = 0; i < edge.Count; i++)
        {
            if (used[i]) continue;
            var mine = new List<int> { i };
            var round = Round(edge[i].at);
            while (mine.Count < MostInABay && Next(edge, round, used, mine) is >= 0 and var next) mine.Add(next);
            foreach (int m in mine) spots.Add((edge[m].at, edge[m].facing, bay));
            foreach (int m in mine)
                foreach (int k in Round(edge[m].at)) used[k] |= (edge[k].at - edge[m].at).magnitude < BayApart;
            bay++;
        }
        return spots;
    }

    static int Next(List<(Vector2 at, Vector2 facing)> edge, List<int> round, bool[] used, List<int> mine)
    {
        int best = -1;
        float least = Apart * 1.5f;
        foreach (int k in round)
        {
            if (used[k] || Vector2.Dot(edge[k].facing, edge[mine[0]].facing) < 0.3f) continue;
            float off = float.PositiveInfinity;
            foreach (int m in mine) off = Mathf.Min(off, (edge[k].at - edge[m].at).magnitude);
            if (off >= Apart && off < least) (best, least) = (k, off);
        }
        return best;
    }

    public static (List<(Vector2 at, Vector2 facing, int bay)> spots, List<(Vector2 at, Vector2 facing, int number, Vector3[] sheet)> cloths) Of(CityBlocks blocks, IEnumerable<KitMesh> furniture, SquaresLaid squares, Func<Vector2, float> underfoot, IEnumerable<(Vector2 at, Vector2 facing)> kept)
    {
        var cover = new RainCover(underfoot);
        var stalls = new List<(Vector2 at, Vector2 facing)>(kept);
        foreach (var (at, facing) in stalls) cover.Stall(at, facing);
        foreach (var k in blocks.kits)
        {
            if (k.recipe.nearOnly || EarthworksLaid.Is(k.recipe)) continue;
            var mesh = new KitMesh { plainBones = true, leavesApart = true };
            mesh.Add(k.recipe, k.corner, k.turn, k.mirrored);
            cover.Add(mesh);
        }
        if (furniture != null)
            foreach (var m in furniture) cover.Add(m);
        if (squares != null)
            foreach (var q in squares.squares)
                foreach (var m in new[] { q.things, q.houses })
                    if (m != null) cover.Add(m);
        var rooms = new Dictionary<Vector2Int, List<(Vector2 at, Vector2 front, float width, float depth)>>();
        const float wide = 12f;
        static Vector2Int Wide(Vector2 p) => new(Mathf.FloorToInt(p.x / wide), Mathf.FloorToInt(p.y / wide));
        foreach (var (_, at, front, width, depth) in blocks.floors)
        {
            if (!rooms.TryGetValue(Wide(at), out var l)) rooms[Wide(at)] = l = new List<(Vector2, Vector2, float, float)>();
            l.Add((at, front.normalized, width, depth));
        }
        static bool Within(Vector2 p, (Vector2 at, Vector2 front, float width, float depth) r) => Mathf.Abs(Vector2.Dot(p - r.at, new Vector2(r.front.y, -r.front.x))) < r.width * 0.5f + 0.1f && Mathf.Abs(Vector2.Dot(p - r.at, r.front)) < r.depth * 0.5f + 0.1f;
        var cloths = new List<(Vector2 at, Vector2 facing, int number, Vector3[] sheet)>();
        for (int i = 0; i < cover.stalls.Count; i++)
            if (cover.stalls[i].Cloth(i) is { } sheet) cloths.Add((stalls[i].at, stalls[i].facing, i, sheet));
        var spots = cover.Spots(p =>
        {
            for (int k = 0; k < 9; k++)
                if (rooms.TryGetValue(Wide(p) + new Vector2Int(k % 3 - 1, k / 3 - 1), out var l) && l.Exists(r => Within(p, r))) return true;
            return false;
        });
        return (spots, cloths);
    }
}
