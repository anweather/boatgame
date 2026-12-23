using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How the rookery landing works as a place to live: its ways as one walked network (points along each way, joined where ways meet at one height), each home's walk to water, a green, the market, its work and the landing, and how many walk each stretch at dawn, noon and dusk by one plain rule of who goes where. A stair counts one and a half times its length.
public sealed class RookeryWalks
{
    public readonly struct Row
    {
        public readonly string home;
        public readonly float water, green, market, work, landing;

        public Row(string home, float water, float green, float market, float work, float landing)
        {
            this.home = home;
            this.water = water;
            this.green = green;
            this.market = market;
            this.work = work;
            this.landing = landing;
        }
    }

    const float Step = 1.4f, StairSlow = 1.5f;
    public readonly List<Vector3> points = new();
    public readonly List<(int a, int b, float cost, string way)> links = new();
    readonly List<List<(int to, float cost, int link)>> from = new();
    readonly Dictionary<int, (float[] far, int[] by)> walked = new();
    readonly RookPlan plan;

    public RookeryWalks(RookPlan plan)
    {
        this.plan = plan;
        var ofWay = new List<(int first, int count, RookStreet way)>();
        foreach (var w in plan.ways)
        {
            int first = points.Count;
            points.Add(w.line[0]);
            for (int i = 1; i < w.line.Length; i++)
            {
                float l = (w.line[i] - w.line[i - 1]).magnitude;
                int n = Mathf.Max(1, Mathf.CeilToInt(l / Step));
                for (int k = 1; k <= n; k++) points.Add(Vector3.Lerp(w.line[i - 1], w.line[i], k / (float)n));
            }
            for (int i = first + 1; i < points.Count; i++) links.Add((i - 1, i, (points[i] - points[i - 1]).magnitude * (w.kind == RookWay.Stair ? StairSlow : 1f), w.name));
            ofWay.Add((first, points.Count - first, w));
        }
        for (int i = 0; i < ofWay.Count; i++)
            for (int k = 0; k < ofWay.Count; k++)
            {
                if (i == k) continue;
                foreach (int end in new[] { ofWay[i].first, ofWay[i].first + ofWay[i].count - 1 })
                {
                    int best = -1;
                    float near = float.MaxValue;
                    for (int m = ofWay[k].first; m < ofWay[k].first + ofWay[k].count; m++)
                    {
                        if (Mathf.Abs(points[m].y - points[end].y) > 0.9f) continue;
                        float d = Vector3.Distance(points[m], points[end]);
                        if (d < near) (near, best) = (d, m);
                    }
                    if (best >= 0 && near < ofWay[i].way.Widest + ofWay[k].way.Widest + Step * 0.6f) links.Add((end, best, near, ""));
                }
            }
        for (int i = 0; i < points.Count; i++) from.Add(new List<(int, float, int)>());
        for (int l = 0; l < links.Count; l++)
        {
            from[links[l].a].Add((links[l].b, links[l].cost, l));
            from[links[l].b].Add((links[l].a, links[l].cost, l));
        }
    }

    public int Nearest(Vector3 p)
    {
        int best = 0;
        for (int i = 1; i < points.Count; i++)
            if (Off(i, p) < Off(best, p)) best = i;
        return best;
    }

    float Off(int i, Vector3 p) => new Vector2(points[i].x - p.x, points[i].z - p.z).magnitude + 4f * Mathf.Abs(points[i].y - p.y);

    (float[] far, int[] by) All(int start)
    {
        if (walked.TryGetValue(start, out var had)) return had;
        var far = new float[points.Count];
        var by = new int[points.Count];
        Array.Fill(far, float.MaxValue);
        Array.Fill(by, -1);
        far[start] = 0f;
        var open = new SortedSet<(float far, int at)> { (0f, start) };
        while (open.Count > 0)
        {
            var (d, at) = open.Min;
            open.Remove(open.Min);
            foreach (var (to, cost, link) in from[at])
            {
                if (d + cost >= far[to]) continue;
                open.Remove((far[to], to));
                far[to] = d + cost;
                by[to] = link;
                open.Add((far[to], to));
            }
        }
        return walked[start] = (far, by);
    }

    public float From(string way, Vector3 to) => All(Nearest(plan.Way(way).line[0])).far[Nearest(to)];

    float Between(Vector3 a, Vector3 b) => All(Nearest(a)).far[Nearest(b)];

    static Vector3 Flat(Vector2 q) => new(q.x, RookeryLanding.Height(q.x, q.y), q.y);

    public static List<Vector3> Waters
    {
        get
        {
            var all = new List<Vector3> { Flat(RookeryLanding.Basin) };
            foreach (var (ledge, x) in RookeryLanding.Cisterns) all.Add(RookeryCliff.On(ledge, RookeryCliff.AlongAt(x), 0.8f));
            return all;
        }
    }

    public static List<Vector3> Greens => new() { Flat(RookeryLanding.Green), RookeryCliff.On(RookeryLanding.HighGreen.ledge, RookeryCliff.AlongAt(RookeryLanding.HighGreen.x), 5.9f) };

    public Vector3 Work(SettlementBuilding b)
    {
        Vector3 Door(string name) => RookeryLanding.DoorOf(plan.buildings.Find(o => o.household.name == name));
        string n = b.household.name;
        if (n.Contains("digger") || n.Contains("guano") || n.Contains("salter")) return Flat(RookeryLanding.Weigh);
        if (n.Contains("quilter") || n.Contains("weaver") || n.Contains("sisters")) return Door("the feather seller");
        if (n.Contains("egg counter") || n.Contains("oil") || n.Contains("young couple")) return Door("the egg seller");
        if (n.Contains("rope walker") || n.Contains("climber")) return Door("the gallery lift");
        if (n.Contains("egg-taker") || n.Contains("skua")) return plan.Way("the Fourth Flight").line[0];
        if (n.Contains("elder") || n.Contains("grandmother") || n.Contains("watcher")) return RookeryLanding.DoorOf(b);
        return b.household.trade == CottageTrade.Fisher ? Flat(RookeryLanding.Slip) : RookeryLanding.DoorOf(b);
    }

    public IEnumerable<SettlementBuilding> Lived => plan.buildings.Where(b => b.household.use == "home");

    public List<Row> Homes()
    {
        var rows = new List<Row>();
        var quay = plan.Way(RookeryLanding.QuayName).line[^1];
        var market = plan.Way(RookeryLanding.MarketName).line[10];
        foreach (var b in Lived)
        {
            var d = RookeryLanding.DoorOf(b);
            rows.Add(new Row(b.household.name, Waters.Min(w => Between(d, w)), Greens.Min(g => Between(d, g)), Between(d, market), Between(d, Work(b)), Between(d, quay)));
        }
        return rows;
    }

    public Dictionary<int, float> Flow(int hour)
    {
        var used = new Dictionary<int, float>();
        void Walk(Vector3 a, Vector3 b, float people)
        {
            var (_, by) = All(Nearest(a));
            int at = Nearest(b), start = Nearest(a);
            for (int guard = 0; at != start && by[at] >= 0 && guard < 5000; guard++)
            {
                int l = by[at];
                used[l] = used.GetValueOrDefault(l) + people;
                at = links[l].a == at ? links[l].b : links[l].a;
            }
        }
        var market = plan.Way(RookeryLanding.MarketName).line[10];
        var quay = plan.Way(RookeryLanding.QuayName).line[0];
        var hall = RookeryLanding.DoorOf(plan.buildings.Find(b => b.kit == RookeryLandingKit.GannetHall));
        var inn = RookeryLanding.DoorOf(plan.buildings.Find(b => b.kit == RookeryLandingKit.Inn));
        var lookout = plan.Way(RookeryLanding.CountName).line[0];
        foreach (var b in Lived)
        {
            var d = RookeryLanding.DoorOf(b);
            if (hour == 0)
            {
                Walk(d, Waters.OrderBy(w => Between(d, w)).First(), 1f);
                Walk(d, Work(b), 2f);
                Walk(d, market, 1f);
            }
            else if (hour == 1)
            {
                Walk(Work(b), market, 0.7f);
                Walk(d, Greens.OrderBy(g => Between(d, g)).First(), 1f);
                Walk(d, market, 1f);
            }
            else
            {
                Walk(Work(b), d, 2f);
                Walk(d, inn, 0.5f);
                Walk(d, lookout, 0.4f);
            }
        }
        Walk(quay, market, hour == 2 ? 6f : 14f);
        Walk(quay, hall, hour == 1 ? 8f : 3f);
        Walk(quay, inn, hour == 2 ? 14f : 4f);
        Walk(Flat(RookeryLanding.Slip), market, hour == 0 ? 8f : 1f);
        Walk(Flat(RookeryLanding.Weigh), quay, hour == 1 ? 8f : 2f);
        return used;
    }
}
