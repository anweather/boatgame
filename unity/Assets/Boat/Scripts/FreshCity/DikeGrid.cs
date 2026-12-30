using System.Collections.Generic;
using UnityEngine;

// A city whose people make its ground (#1794): on flats the tide covers they raise dikes, straight in from the ships' water and square across, Cell metres apart, and between every four lies a pan. The grid begins at the landing and its first line runs to the market; each place of the city is moved to the nearest crossing, the great house to the middle of a dike so that it fills a pan of its own. A house stands on the bank of its dike, on one side only: across the street lies the next pan (HasAPan), for the pans' two rows turn from one pan to the next. The main ways are the grid's own lines; the other dikes are raised outward from them, the nearest to the market first, while anybody needs a home.
public static class DikeGrid
{
    public const float Every = 4f, Filled = 0.62f, OutBy = 0.35f, HomeLong = 13f, Same = 0.6f, StoreOff = 1.45f;

    public static bool Of(CityRecipe r) => r.ground.by == LevelledBy.Dikes;

    static float Cell(Districts d) => d.Recipe.terraces.twoRows;

    static Vector2 Axis(Districts d) => -d.seaward;

    static Vector2 Across(Districts d) => new(d.seaward.y, -d.seaward.x);

    public static bool Along(Districts d, Vector2 way) => Mathf.Abs(Vector2.Dot(way, d.seaward)) is < 0.066f or > 0.9978f;

    public static Vector2 To(Districts d, Vector2 p)
    {
        var off = p - d.quay;
        return new Vector2(Vector2.Dot(off, Across(d)), Vector2.Dot(off, Axis(d))) / Cell(d);
    }

    public static Vector2 At(Districts d, Vector2 g) => d.quay + (Across(d) * g.x + Axis(d) * g.y) * Cell(d);

    static int Key(Vector2 node) => Mathf.RoundToInt(node.x) * 1000 + Mathf.RoundToInt(node.y);

    static Vector2 Node(Vector2 g) => new(Mathf.Round(g.x), Mathf.Max(0f, Mathf.Round(g.y)));

    public static void Moved(Districts d)
    {
        var m = To(d, d.market);
        d.market = At(d, new Vector2(0f, Mathf.Max(2f, Mathf.Round(m.magnitude))));
        d.works = At(d, Node(To(d, d.works)));
        d.fields = At(d, Node(To(d, d.fields)));
        Vector2 g = To(d, d.great), by = To(d, d.market), best = by + new Vector2(1.5f, 1f);
        for (int i = -4; i <= 3; i++)
            for (int j = 1; j <= 6; j++)
                if (new Vector2(i + 0.5f, j) is var one && (one - by).magnitude > StoreOff && Shallow(d, one) && (one - g).magnitude < (best - g).magnitude) best = one;
        d.great = At(d, best);
    }

    static bool Shallow(Districts d, Vector2 g) => d.read.land.worn[At(d, g)] > BoardedGround.Level - OutBy && d.read.land.worn[At(d, g + new Vector2(0f, 0.6f))] > BoardedGround.Level - OutBy;

    public static List<Vector2> PathOff(Districts d, Vector2 from, Vector2 to)
    {
        var node = At(d, Node(To(d, to)));
        var line = Path(d, from, node);
        int n = Mathf.Max(1, Mathf.RoundToInt((to - node).magnitude / Every));
        for (int k = 1; k <= n; k++) line.Add(Vector2.Lerp(node, to, k / (float)n));
        return line;
    }

    public static List<Vector2> Path(Districts d, Vector2 from, Vector2 to)
    {
        Vector2 a = To(d, from), b = To(d, to);
        bool OnALine(float x) => Mathf.Abs(x - Mathf.Round(x)) < 0.02f;
        var corner = OnALine(a.x) && OnALine(b.y) ? new Vector2(a.x, b.y) : new Vector2(b.x, a.y);
        var line = new List<Vector2>();
        foreach (var (p, q) in new[] { (a, corner), (corner, b) })
        {
            float far = (q - p).magnitude * Cell(d);
            if (far < 1f) continue;
            int n = Mathf.Max(1, Mathf.RoundToInt(far / Every));
            for (int k = line.Count == 0 ? 0 : 1; k <= n; k++) line.Add(At(d, Vector2.Lerp(p, q, k / (float)n)));
        }
        return line;
    }

    public static bool HasAPan(Levelled l, FreshWay w, int k, Vector2 side)
    {
        if (!Of(l.Recipe) || w.main) return false;
        var d = l.main.districts;
        var beside = To(d, w.Flat(k) + side * (Cell(d) * 0.5f));
        int i = Mathf.FloorToInt(beside.x), j = Mathf.FloorToInt(beside.y);
        bool across = Mathf.Abs(Vector2.Dot(side, Axis(d))) > 0.7f;
        return ((i + j) & 1) == 0 != across;
    }

    readonly struct Edge
    {
        public readonly Vector2 from, to;
        public readonly float order;
        public readonly bool across;

        public Edge(Vector2 from, Vector2 to, float order, bool across) => (this.from, this.to, this.order, this.across) = (from, to, order, across);
    }

    public static List<FreshWay> Rows(Levelled l)
    {
        var d = l.main.districts;
        var edges = new List<Edge>();
        int far = Mathf.CeilToInt(Districts.CityReach / Cell(d)) + 1;
        for (int i = -far; i <= far; i++)
            for (int j = 0; j <= far; j++)
                foreach (bool across in new[] { true, false })
                {
                    Vector2 a = new(i, j), b = across ? new Vector2(i + 1, j) : new Vector2(i, j + 1);
                    if (May(l, At(d, a), At(d, b))) edges.Add(new Edge(a, b, (At(d, (a + b) * 0.5f) - d.market).magnitude, across));
                }
        edges.Sort((p, q) => p.order != q.order ? p.order.CompareTo(q.order) : p.across != q.across ? (p.across ? 1 : -1) : p.from.x != q.from.x ? p.from.x.CompareTo(q.from.x) : p.from.y.CompareTo(q.from.y));
        var reached = new HashSet<int>();
        foreach (var w in l.ways)
            for (int k = 0; k < w.line.Count; k++) reached.Add(Key(Node(To(d, w.Flat(k)))));
        var chosen = Chosen(l, edges, reached);
        return Whole(l, chosen);
    }

    static List<Edge> Chosen(Levelled l, List<Edge> edges, HashSet<int> reached)
    {
        var d = l.main.districts;
        var chosen = new List<Edge>();
        var spare = new List<Edge>();
        var room = new Dictionary<string, float>();
        for (bool more = true; more;)
        {
            more = false;
            for (int k = 0; k < edges.Count; k++)
            {
                var e = edges[k];
                if (!reached.Contains(Key(e.from)) && !reached.Contains(Key(e.to))) continue;
                string of = FreshTerraces.Shared(d.At(At(d, (e.from + e.to) * 0.5f)).kind);
                room.TryGetValue(of, out float held);
                edges.RemoveAt(k);
                more = true;
                if (held >= l.Recipe.HomesIn(of))
                {
                    spare.Add(e);
                    break;
                }
                room[of] = held + Cell(d) * Filled / HomeLong;
                chosen.Add(e);
                reached.Add(Key(e.from));
                reached.Add(Key(e.to));
                break;
            }
        }
        spare.AddRange(edges);
        Closed(l, spare, chosen, reached);
        return chosen;
    }

    static void Closed(Levelled l, List<Edge> edges, List<Edge> chosen, HashSet<int> reached)
    {
        int Meet(Vector2 at) => chosen.FindAll(e => e.from == at || e.to == at).Count + (l.ways.Exists(w => w.Within(At(l.main.districts, at), Same)) ? 2 : 0);
        for (int again = 0; again < 3; again++)
            for (int k = edges.Count - 1; k >= 0; k--)
            {
                var e = edges[k];
                bool one = reached.Contains(Key(e.from)), other = reached.Contains(Key(e.to));
                if (!(one && other && (Meet(e.from) == 1 || Meet(e.to) == 1))) continue;
                chosen.Add(e);
                edges.RemoveAt(k);
            }
        for (int again = 0; again < 3; again++) chosen.RemoveAll(e => Meet(e.from) == 1 || Meet(e.to) == 1);
    }

    static List<FreshWay> Whole(Levelled l, List<Edge> chosen)
    {
        var d = l.main.districts;
        var rows = new List<FreshWay>();
        chosen.Sort((p, q) => p.across != q.across ? (p.across ? 1 : -1) : p.across ? p.from.y != q.from.y ? p.from.y.CompareTo(q.from.y) : p.from.x.CompareTo(q.from.x) : p.from.x != q.from.x ? p.from.x.CompareTo(q.from.x) : p.from.y.CompareTo(q.from.y));
        for (int k = 0; k < chosen.Count; k++)
        {
            Vector2 from = chosen[k].from, to = chosen[k].to;
            while (k + 1 < chosen.Count && chosen[k + 1].across == chosen[k].across && (chosen[k + 1].from - to).sqrMagnitude < 0.01f) to = chosen[++k].to;
            var w = new FreshWay { name = l.Recipe.RowName(rows.Count, l.Recipe.terraces.word), why = l.Recipe.terraces.why, rank = RoadRank.Minor, half = l.Recipe.streets.rowHalf, terrace = true };
            foreach (var p in Path(d, At(d, from), At(d, to))) w.line.Add(new Vector3(p.x, l.before[p], p.y));
            l.Graded(w, l.TerraceGrade);
            rows.Add(w);
        }
        return rows;
    }

    static bool May(Levelled l, Vector2 a, Vector2 b)
    {
        var d = l.main.districts;
        var of = d.At((a + b) * 0.5f);
        if (of == null || !FreshTerraces.Lives(of.kind)) return false;
        float far = (b - a).magnitude;
        for (float t = 0f; t <= far; t += Every)
        {
            var p = Vector2.Lerp(a, b, t / far);
            if (l.before[p] < BoardedGround.Level - OutBy || l.ByTheHall(p, 3f) || l.read.living.Kept(p) || t > Every && t < far - Every && (l.BeforeTheShips(p) || l.CourtAt(p, 1f) != null)) return false;
            if (t > Every && t < far - Every && l.ways.Exists(w => w.Within(p, Same))) return false;
        }
        return true;
    }
}
