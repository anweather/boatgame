using System.Collections.Generic;
using UnityEngine;

// A city plan's streets as one network a person walks (C35): a point every few metres along each street and bridge, two streets joined where they meet (within their half widths and CityLayouts.JoinWithin), every street that reaches the market or a square (CitySquares) joined across it; the island's own paths count where they come within the city's reach (ReachShare of its radius), and those wholly beyond are the island's other sites' paths, not the city's. Its pieces (the market's first), how far each other piece lies from it, the walk by the streets from a point within a bound, and the walk between two doors beside the straight line between them. RouteNodes walks it with a cost a metre by street (C123's main street).
public sealed class CityNetwork
{
    public const float Every = 2f, LeastApart = 30f, ReachShare = 1.5f, OwnShare = 1.05f;
    public const int Pairs = 600;

    public readonly CityPlan plan;
    public readonly List<Vector2> nodes = new();
    public readonly List<CityStreet> streetOf = new();
    public readonly List<CityStreet> streets = new();
    readonly List<List<(int to, float metres)>> edges = new();
    readonly Dictionary<(int, int), List<int>> cells = new();
    public int[] piece;
    public int pieces, market;

    public const float CellSize = 16f;

    public static bool Belongs(CityPlan plan, CityStreet s)
    {
        if (!s.island) return true;
        foreach (var p in s.way.points)
            if ((new Vector2(p.x, p.z) - plan.centre).magnitude <= plan.radius * ReachShare) return true;
        return false;
    }

    public CityNetwork(CityPlan plan)
    {
        this.plan = plan;
        market = Add(plan.market, null);
        var squares = new List<(int node, Vector2 at, float radius)>();
        foreach (var a in plan.areas)
            if (CitySquares.IsSquare(a)) squares.Add((Add(a.at, null), a.at, a.radius));
        foreach (var s in plan.streets)
        {
            if (!Belongs(plan, s)) continue;
            streets.Add(s);
            int first = nodes.Count;
            var pts = s.way.points;
            for (int k = 0; k < pts.Count; k++)
            {
                var b = new Vector2(pts[k].x, pts[k].z);
                if (k > 0)
                {
                    var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                    int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Every));
                    for (int j = 1; j < steps; j++) Add(Vector2.Lerp(a, b, j / (float)steps), s);
                }
                Add(b, s);
            }
            for (int k = first + 1; k < nodes.Count; k++) Link(k - 1, k);
        }
        for (int k = 1 + squares.Count; k < nodes.Count; k++)
        {
            var key = Key(nodes[k]);
            if (!cells.TryGetValue(key, out var l)) cells[key] = l = new List<int>();
            l.Add(k);
        }
        for (int k = 1 + squares.Count; k < nodes.Count; k++)
        {
            var (ci, cj) = Key(nodes[k]);
            var s = streetOf[k];
            for (int di = -1; di <= 1; di++)
                for (int dj = -1; dj <= 1; dj++)
                {
                    if (!cells.TryGetValue((ci + di, cj + dj), out var l)) continue;
                    foreach (int m in l)
                    {
                        if (m <= k || streetOf[m] == s) continue;
                        if ((nodes[m] - nodes[k]).magnitude <= Reach(s, streetOf[m])) Link(k, m);
                    }
                }
            if ((nodes[k] - plan.market).magnitude <= plan.marketRadius + s.way.halfWidth + CityLayouts.JoinWithin) Link(k, market);
            foreach (var (node, at, radius) in squares)
                if ((nodes[k] - at).magnitude <= radius + s.way.halfWidth + CityLayouts.JoinWithin) Link(k, node);
        }
        Pieces();
    }

    static (int, int) Key(Vector2 p) => ((int)Mathf.Floor(p.x / CellSize), (int)Mathf.Floor(p.y / CellSize));

    float Half(CityStreet s) => s.kind == CityStreetKind.Bridge ? plan.Rules.laneHalf : s.way.halfWidth;

    float Reach(CityStreet a, CityStreet b) => Half(a) + Half(b) + CityLayouts.JoinWithin;

    int Add(Vector2 p, CityStreet s)
    {
        nodes.Add(p);
        streetOf.Add(s);
        edges.Add(new List<(int, float)>());
        return nodes.Count - 1;
    }

    void Link(int a, int b)
    {
        float m = (nodes[a] - nodes[b]).magnitude;
        edges[a].Add((b, m));
        edges[b].Add((a, m));
    }

    void Pieces()
    {
        piece = new int[nodes.Count];
        for (int k = 0; k < piece.Length; k++) piece[k] = -1;
        var stack = new Stack<int>();
        pieces = 0;
        for (int k = 0; k < piece.Length; k++)
        {
            if (piece[k] >= 0) continue;
            piece[k] = pieces;
            stack.Push(k);
            while (stack.Count > 0)
            {
                int n = stack.Pop();
                foreach (var (m, _) in edges[n])
                    if (piece[m] < 0)
                    {
                        piece[m] = pieces;
                        stack.Push(m);
                    }
            }
            pieces++;
        }
    }

    public int Apart => PiecesApart().Count;

    public bool Joined(int node) => piece[node] == piece[market];

    public List<int> PiecesApart(bool all = true)
    {
        var found = new List<int>();
        var seen = new HashSet<int>();
        for (int k = 1; k < nodes.Count; k++)
            if (streetOf[k] != null && !Joined(k) && seen.Add(piece[k]) && (all || Counted(piece[k]))) found.Add(piece[k]);
        return found;
    }

    public bool Counted(int which)
    {
        var mine = StreetsOf(which);
        foreach (var s in mine)
            if (!s.island) return true;
        foreach (var p in plan.plots)
        {
            var door = Door(p);
            foreach (var s in mine)
                if (s.way.Nearest(door, out _) <= s.way.halfWidth + CityLayouts.FrontWithin) return true;
        }
        return false;
    }

    public bool Serves(CityStreet s)
    {
        if (!s.island) return true;
        foreach (var p in s.way.points)
            if ((new Vector2(p.x, p.z) - plan.centre).magnitude <= plan.radius * OwnShare) return true;
        for (int k = 1; k < nodes.Count; k++)
            if (streetOf[k] == s) return Joined(k);
        return false;
    }

    public List<CityStreet> StreetsOf(int which)
    {
        var found = new List<CityStreet>();
        for (int k = 1; k < nodes.Count; k++)
            if (piece[k] == which && streetOf[k] != null && !found.Contains(streetOf[k])) found.Add(streetOf[k]);
        return found;
    }

    public List<CityStreet> StreetsApart()
    {
        var found = new List<CityStreet>();
        foreach (int q in PiecesApart()) found.AddRange(StreetsOf(q));
        return found;
    }

    public List<(float d, Vector2 from, Vector2 to)> Closest(int which, int most, float apart)
    {
        var pairs = new List<(float d, Vector2 from, Vector2 to)>();
        for (int a = 1; a < nodes.Count; a++)
        {
            if (piece[a] != which) continue;
            float best = float.MaxValue;
            int to = -1;
            for (int b = 1; b < nodes.Count; b += 2)
            {
                if (!Joined(b)) continue;
                float d = (nodes[a] - nodes[b]).sqrMagnitude;
                if (d < best)
                {
                    best = d;
                    to = b;
                }
            }
            if (to >= 0) pairs.Add((Mathf.Sqrt(best), nodes[a], nodes[to]));
        }
        pairs.Sort((x, y) => x.d.CompareTo(y.d));
        var kept = new List<(float d, Vector2 from, Vector2 to)>();
        foreach (var p in pairs)
        {
            if (kept.Count >= most) break;
            if (kept.Exists(k => (k.from - p.from).magnitude < apart)) continue;
            kept.Add(p);
        }
        return kept;
    }

    public float Gap(int which)
    {
        var c = Closest(which, 1, 0f);
        return c.Count == 0 ? float.PositiveInfinity : c[0].d;
    }

    public int Nearest(Vector2 p)
    {
        var (ci, cj) = Key(p);
        int best = -1;
        float d = float.MaxValue;
        for (int r = 0; r <= 2 && best < 0; r++)
            for (int di = -r; di <= r; di++)
                for (int dj = -r; dj <= r; dj++)
                {
                    if (!cells.TryGetValue((ci + di, cj + dj), out var l)) continue;
                    foreach (int k in l)
                    {
                        float e = (nodes[k] - p).sqrMagnitude;
                        if (e < d)
                        {
                            d = e;
                            best = k;
                        }
                    }
                }
        if (best >= 0) return best;
        for (int k = 1; k < nodes.Count; k++)
        {
            float e = (nodes[k] - p).sqrMagnitude;
            if (e < d)
            {
                d = e;
                best = k;
            }
        }
        return best;
    }

    public float[] From(int from, float most = float.PositiveInfinity)
    {
        var dist = new float[nodes.Count];
        for (int k = 0; k < dist.Length; k++) dist[k] = float.PositiveInfinity;
        var open = new SortedSet<(float d, int n)>();
        dist[from] = 0f;
        open.Add((0f, from));
        while (open.Count > 0)
        {
            var (d, n) = open.Min;
            open.Remove(open.Min);
            if (d > most) break;
            foreach (var (m, c) in edges[n])
            {
                float e = d + c;
                if (e >= dist[m]) continue;
                if (!float.IsPositiveInfinity(dist[m])) open.Remove((dist[m], m));
                dist[m] = e;
                open.Add((e, m));
            }
        }
        return dist;
    }

    public List<Vector2> Route(int from, int to) => RouteNodes(from, to, null).ConvertAll(n => nodes[n]);

    public List<int> RouteNodes(int from, int to, System.Func<CityStreet, float> cost)
    {
        var dist = new float[nodes.Count];
        var prev = new int[nodes.Count];
        for (int k = 0; k < dist.Length; k++) { dist[k] = float.PositiveInfinity; prev[k] = -1; }
        var open = new SortedSet<(float d, int n)>();
        dist[from] = 0f;
        open.Add((0f, from));
        while (open.Count > 0)
        {
            var (d, n) = open.Min;
            open.Remove(open.Min);
            if (n == to) break;
            foreach (var (m, c) in edges[n])
            {
                float e = d + (cost == null ? c : c * Mathf.Max(cost(streetOf[n]), cost(streetOf[m])));
                if (e >= dist[m]) continue;
                if (!float.IsPositiveInfinity(dist[m])) open.Remove((dist[m], m));
                dist[m] = e;
                prev[m] = n;
                open.Add((e, m));
            }
        }
        var route = new List<int>();
        if (float.IsPositiveInfinity(dist[to])) return route;
        for (int n = to; n >= 0; n = prev[n]) route.Add(n);
        route.Reverse();
        return route;
    }

    public (int a, int b, float metres) Farthest()
    {
        int Far(float[] d)
        {
            int best = market;
            for (int k = 0; k < d.Length; k++)
                if (!float.IsPositiveInfinity(d[k]) && d[k] > d[best]) best = k;
            return best;
        }
        int a = Far(From(market));
        var fromA = From(a);
        int b = Far(fromA);
        return (a, b, fromA[b]);
    }

    public float Walk(int from, int to, float most)
    {
        var dist = new Dictionary<int, float> { [from] = 0f };
        var open = new SortedSet<(float d, int n)> { (0f, from) };
        while (open.Count > 0)
        {
            var (d, n) = open.Min;
            open.Remove(open.Min);
            if (n == to) return d;
            if (d > most) return float.PositiveInfinity;
            foreach (var (m, c) in edges[n])
            {
                float e = d + c;
                if (dist.TryGetValue(m, out var old))
                {
                    if (e >= old) continue;
                    open.Remove((old, m));
                }
                dist[m] = e;
                open.Add((e, m));
            }
        }
        return float.PositiveInfinity;
    }

    public static Vector2 Door(CityPlot p) => p.at + p.front * (p.depth * 0.5f);

    public int HomesApart()
    {
        int n = 0;
        foreach (var p in plan.plots)
            if (p.type.zone == CityZone.Dwelling && !Joined(Nearest(Door(p))) && Counted(piece[Nearest(Door(p))])) n++;
        return n;
    }

    public List<float> DoorRatios(int pairs = Pairs)
    {
        var doors = new List<Vector2>();
        foreach (var p in plan.plots)
            if (p.type.zone == CityZone.Dwelling) doors.Add(Door(p));
        var ratios = new List<float>();
        if (doors.Count < 2) return ratios;
        var at = new int[doors.Count];
        var off = new float[doors.Count];
        for (int k = 0; k < doors.Count; k++)
        {
            at[k] = Nearest(doors[k]);
            off[k] = (nodes[at[k]] - doors[k]).magnitude;
        }
        int sources = Mathf.Min(doors.Count, Mathf.Max(1, Mathf.CeilToInt(Mathf.Sqrt(pairs))));
        int each = Mathf.CeilToInt(pairs / (float)sources);
        for (int i = 0; i < sources; i++)
        {
            int a = (int)((long)i * doors.Count / sources);
            var dist = From(at[a]);
            for (int j = 0, tried = 1; j < each && tried < doors.Count; tried++)
            {
                int b = (int)((a + (long)tried * 7919) % doors.Count);
                float straight = (doors[a] - doors[b]).magnitude;
                if (b == a || straight < LeastApart) continue;
                float walk = dist[at[b]];
                if (float.IsPositiveInfinity(walk)) continue;
                ratios.Add((walk + off[a] + off[b]) / straight);
                j++;
            }
        }
        ratios.Sort();
        return ratios;
    }

    public static float Middle(List<float> sorted) => sorted.Count == 0 ? 1f : sorted[sorted.Count / 2];

    public static float Share(List<float> sorted, float within)
    {
        if (sorted.Count == 0) return 1f;
        int n = 0;
        foreach (var x in sorted)
            if (x <= within) n++;
        return n / (float)sorted.Count;
    }
}
