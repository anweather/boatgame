using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How the stilt quarter works as a town (docs/design/studies/city-from-ground/quarters/stilt/town/): its ways as one walked network, who lives in each home and where each of them goes at dawn, at noon and at dusk, and from these how many walk on each metre of boardwalk, how far each home is from water, a green, the market, its work and the landing, how much of each way is lit after dark, and from how much of the ways something tall is in sight to steer by. Every number is a sum over the plan; nothing is drawn or rolled.
public enum StiltPlaceKind { Water, Wash, Green, Market, Landing, Work, Lookout, Temple, Inn, Garden, Square, Edge, Seat, Shop }

public readonly struct StiltPlace
{
    public readonly string name, way;
    public readonly StiltPlaceKind kind;
    public readonly Vector2 at, half;
    public readonly float turn;

    public StiltPlace(string name, StiltPlaceKind kind, string way, Vector2 at, Vector2 half = default, float turn = 0f)
    {
        this.name = name;
        this.kind = kind;
        this.way = way;
        this.at = at;
        this.half = half;
        this.turn = turn;
    }
}

public enum StiltHour { Dawn, Noon, Dusk }

public sealed class StiltTown
{
    public const float Every = 0.5f, MainLamp = 15f, OtherLamp = 25f, WaterWithin = 100f, EyeHigh = 1.62f;
    public const string AtHome = "at home", OutByCanoe = "out by canoe";

    public sealed class Home
    {
        public string name, use, work, second;
        public int people, grown, children, old, node;
        public SettlementBuilding building;
    }

    public readonly StiltQuarterPlan plan;
    public readonly List<Home> homes = new();
    public readonly List<(StiltWay way, float s, Vector3 at)> nodes = new();
    readonly List<List<(int to, float cost, float felt)>> links = new();
    readonly Dictionary<string, (int from, int count)> laid = new();
    readonly Dictionary<(int, bool), (float[] far, int[] back)> known = new();

    static readonly Dictionary<string, string[]> Works = new()
    {
        ["stilt driver"] = new[] { "the canoe yard", StiltQuarter.Quay }, ["canoe builder"] = new[] { "the canoe yard" }, ["ropemaker"] = new[] { "the canoe yard" }, ["paddle carver"] = new[] { "the canoe yard" }, ["canoe mender"] = new[] { "the canoe yard", StiltQuarter.Quay }, ["shipwright"] = new[] { "the canoe yard" },
        ["mark keeper"] = new[] { "the tide temple" }, ["watch keeper"] = new[] { "the watch" }, ["pilot"] = new[] { StiltQuarter.Quay }, ["net weaver"] = new[] { StiltQuarter.Jetty }, ["harbour keeper"] = new[] { StiltQuarter.Quay }, ["ferry keeper"] = new[] { "the ferry post" }, ["water keeper"] = new[] { "the rain house" },
        ["pot hauler"] = new[] { StiltQuarter.Jetty }, ["fisher"] = new[] { StiltQuarter.Jetty }, ["netter"] = new[] { StiltQuarter.Jetty }, ["widow"] = new[] { "the water market" },
        ["smoker"] = new[] { "the smokehouse" }, ["dyer"] = new[] { "the bark tannery" }, ["bark cutter"] = new[] { "the bark tannery", OutByCanoe }, ["tannery crew"] = new[] { "the bark tannery" }, ["works crew"] = new[] { "the smokehouse" },
        ["hive climber"] = new[] { "the gardens", OutByCanoe }, ["pole cutter"] = new[] { "the gardens", OutByCanoe }, ["gardener"] = new[] { "the gardens" }, ["shell picker"] = new[] { "the picking flats" }, ["lamp keeper"] = new[] { "the ferry post" },
    };

    static readonly string[] Seconds = { "the water market", "the west store", "the gardens", "the east store", "the bark tannery", "the smokehouse", "the water market", StiltQuarter.Jetty };

    public StiltTown(StiltQuarterPlan plan)
    {
        this.plan = plan;
        foreach (var w in plan.ways)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(w.Length / Every));
            laid[w.name] = (nodes.Count, n + 1);
            for (int i = 0; i <= n; i++)
            {
                float s = w.Length * i / n;
                var (at, _, level) = w.At(s);
                nodes.Add((w, s, new Vector3(at.x, level, at.y)));
                links.Add(new List<(int, float, float)>());
                if (i > 0) Join(nodes.Count - 2, nodes.Count - 1);
            }
        }
        for (int a = 0; a < nodes.Count; a++)
            foreach (var w in plan.ways)
            {
                if (w == nodes[a].way) continue;
                var p = new Vector2(nodes[a].at.x, nodes[a].at.z);
                if (w.Nearest(p, out float s) > w.half + 0.3f || Mathf.Abs(w.At(s).level - nodes[a].at.y) > 0.3f) continue;
                Join(a, On(w.name, s));
            }
        int k = 0;
        foreach (var (b, way, people) in plan.buildings)
        {
            if (people == 0) continue;
            int grown = Mathf.Max(1, Mathf.CeilToInt(people * 0.5f)), children = Mathf.Min(people - grown, Mathf.RoundToInt(people * 0.35f));
            homes.Add(new Home { name = b.household.name, use = b.household.use, people = people, grown = grown, children = children, old = people - grown - children, building = b, node = At(way, b.at + b.front * (b.deep * 0.5f)), work = WorkOf(b.household.use), second = grown < 2 ? null : Second(k++) });
        }
    }

    string WorkOf(string use) => Works.TryGetValue(use, out var at) ? at.FirstOrDefault(p => p == OutByCanoe || Has(p)) ?? AtHome : AtHome;

    string Second(int k)
    {
        for (int i = 0; i < Seconds.Length; i++)
            if (Has(Seconds[(k + i) % Seconds.Length])) return Seconds[(k + i) % Seconds.Length];
        return AtHome;
    }

    public bool Has(string place) => plan.places.Any(p => p.name == place);

    void Join(int a, int b)
    {
        float cost = Vector3.Distance(nodes[a].at, nodes[b].at);
        float felt = cost * (Ease(nodes[a].way) + Ease(nodes[b].way)) * 0.5f;
        links[a].Add((b, cost, felt));
        links[b].Add((a, cost, felt));
    }

    static float Ease(StiltWay w) => Main(w) ? 0.85f : w.half >= 1.5f ? 0.95f : w.half >= 1f ? 1.1f : 1.3f;

    int On(string way, float s)
    {
        var (from, count) = laid[way];
        return from + Mathf.Clamp(Mathf.RoundToInt(s / nodes[from].way.Length * (count - 1)), 0, count - 1);
    }

    public int At(string way, Vector2 p)
    {
        plan.Way(way).Nearest(p, out float s);
        return On(way, s);
    }

    public int NodeOf(string place)
    {
        var p = plan.places.First(q => q.name == place);
        return At(p.way, p.at);
    }

    (float[] far, int[] back) From(int start, bool felt = false)
    {
        if (known.TryGetValue((start, felt), out var have)) return have;
        var far = Enumerable.Repeat(float.PositiveInfinity, nodes.Count).ToArray();
        var back = Enumerable.Repeat(-1, nodes.Count).ToArray();
        var next = new PriorityQueue();
        far[start] = 0f;
        next.Put(start, 0f);
        while (next.Take(out int a, out float at))
        {
            if (at > far[a]) continue;
            foreach (var (b, metres, ease) in links[a])
            {
                float cost = felt ? ease : metres;
                if (far[a] + cost >= far[b]) continue;
                far[b] = far[a] + cost;
                back[b] = a;
                next.Put(b, far[b]);
            }
        }
        return known[(start, felt)] = (far, back);
    }

    sealed class PriorityQueue
    {
        readonly List<(float cost, int node)> heap = new();

        public void Put(int node, float cost)
        {
            heap.Add((cost, node));
            for (int i = heap.Count - 1; i > 0 && heap[i].cost < heap[(i - 1) / 2].cost; i = (i - 1) / 2) (heap[i], heap[(i - 1) / 2]) = (heap[(i - 1) / 2], heap[i]);
        }

        public bool Take(out int node, out float cost)
        {
            (cost, node) = heap.Count > 0 ? heap[0] : default;
            if (heap.Count == 0) return false;
            heap[0] = heap[^1];
            heap.RemoveAt(heap.Count - 1);
            for (int i = 0; ;)
            {
                int l = 2 * i + 1, r = l + 1, least = i;
                if (l < heap.Count && heap[l].cost < heap[least].cost) least = l;
                if (r < heap.Count && heap[r].cost < heap[least].cost) least = r;
                if (least == i) return true;
                (heap[i], heap[least]) = (heap[least], heap[i]);
                i = least;
            }
        }
    }

    public float Walk(int from, int to) => From(from).far[to];

    public float Walk(Home h, string place) => Walk(h.node, NodeOf(place));

    public (string name, float far) Nearest(int from, StiltPlaceKind kind)
    {
        var best = ("none", float.PositiveInfinity);
        foreach (var p in plan.places)
            if (p.kind == kind && Walk(from, At(p.way, p.at)) is var far && far < best.Item2) best = (p.name, far);
        return best;
    }

    void Trip(float[] used, int from, int to, float people)
    {
        var (far, back) = From(from, true);
        if (float.IsInfinity(far[to])) return;
        for (int a = to; a >= 0; a = back[a]) used[a] += people;
    }

    public List<int> Path(int from, int to)
    {
        var (_, back) = From(from, true);
        var path = new List<int>();
        for (int a = to; a >= 0; a = back[a]) path.Add(a);
        return path;
    }

    void Trip(float[] used, int from, string place, float people)
    {
        if (place is null or AtHome or OutByCanoe || !Has(place)) return;
        Trip(used, from, NodeOf(place), people);
    }

    string Shop(int k)
    {
        var shops = plan.places.Where(p => p.kind == StiltPlaceKind.Shop).ToList();
        return shops.Count == 0 ? null : shops[k % shops.Count].name;
    }

    public static string QuarterOf(string way, string kit) => kit is StiltQuarterKit.Temple ? "the temple's pool" : way switch
    {
        StiltQuarter.Quay or StiltQuarter.LongWalk => "the landing",
        StiltQuarter.HoneyLane or StiltQuarter.CrabLane or StiltQuarter.MarketSteps or StiltQuarter.MarketDeck => "the market",
        StiltQuarter.Needle or StiltQuarter.Kettle => "the sisters' lane",
        StiltQuarter.RaftLane or StiltQuarter.DuckLane => "the rafts",
        StiltQuarter.ShellWalk => "the shell walk",
        StiltQuarter.WorksWalk => "the works",
        StiltQuarter.RainCross => "the market",
        _ => "the ring houses",
    };

    public float[] Used(StiltHour hour)
    {
        var used = new float[nodes.Count];
        string market = "the water market";
        foreach (var h in homes)
        {
            string water = Nearest(h.node, StiltPlaceKind.Water).name, green = Nearest(h.node, StiltPlaceKind.Green).name;
            switch (hour)
            {
                case StiltHour.Dawn:
                    Trip(used, h.node, h.work, Mathf.Max(1, h.grown - 1));
                    if (h.second != null) Trip(used, h.node, h.second, 1);
                    Trip(used, h.node, water, 2);
                    break;
                case StiltHour.Noon:
                    Trip(used, h.node, market, 2);
                    Trip(used, h.node, Shop(homes.IndexOf(h)), 1);
                    Trip(used, h.node, green, h.children);
                    Trip(used, h.node, h.old > 0 ? green : null, h.old);
                    break;
                default:
                    Trip(used, h.node, h.work, Mathf.Max(1, h.grown - 1));
                    if (h.second != null) Trip(used, h.node, h.second, 1);
                    Trip(used, h.node, green, h.children + h.old);
                    Trip(used, h.node, water, 1);
                    if (homes.IndexOf(h) % 4 == 0) Trip(used, h.node, "the inn", 1);
                    if (homes.IndexOf(h) % 5 == 0) Trip(used, h.node, "the tide temple", 1);
                    break;
            }
        }
        int quay = NodeOf(StiltQuarter.Quay);
        const int strangers = 24, porters = 16;
        if (hour == StiltHour.Dawn)
            foreach (var from in new[] { "the west store", "the east store", StiltQuarter.Jetty }) Trip(used, NodeOf(from), market, porters / 2);
        if (hour == StiltHour.Noon)
        {
            Trip(used, quay, market, strangers);
            Trip(used, NodeOf(market), "the tide temple", strangers / 3);
            foreach (var p in plan.places)
                if (p.kind == StiltPlaceKind.Work) Trip(used, At(p.way, p.at), p.way is StiltQuarter.Jetty ? market : "the west store", 4);
        }
        if (hour != StiltHour.Dusk) return used;
        Trip(used, quay, "the inn", strangers / 2);
        Trip(used, NodeOf(market), StiltQuarter.Quay, strangers);
        Trip(used, NodeOf(market), "the west store", porters);
        return used;
    }

    public List<(string home, float water, float green, float market, float work, float landing)> Table()
    {
        return homes.Select(h => (h.name, Nearest(h.node, StiltPlaceKind.Water).far, Nearest(h.node, StiltPlaceKind.Green).far, Nearest(h.node, StiltPlaceKind.Market).far, h.work is AtHome or OutByCanoe ? 0f : Walk(h, h.work), Nearest(h.node, StiltPlaceKind.Landing).far)).ToList();
    }

    public List<Vector3> Lamps(SettlementPlan v)
    {
        var lamps = new List<Vector3>();
        foreach (var (recipe, corner, _) in v.pieces)
            foreach (var g in recipe.glows)
                if (g.shape != SolidShape.Box) lamps.Add(corner + g.at);
        foreach (var b in v.buildings)
            foreach (var g in SettlementKinds.Make(b, CottageDress.Below(b, plan.Mud)).glows)
                if (g.shape != SolidShape.Box) lamps.Add(CottageDress.World(b, new Vector3(b.mirrored ? b.wide - g.at.x : g.at.x, g.at.y, g.at.z)));
        return lamps;
    }

    public (float lit, float gap) Lit(StiltWay w, List<Vector3> lamps)
    {
        float reach = Main(w) ? MainLamp * 0.5f : OtherLamp * 0.5f, dark = 0f, gap = 0f;
        int lit = 0, all = 0;
        for (float s = 0f; s <= w.Length; s += Every, all++)
        {
            var at = w.At(s).at;
            bool near = lamps.Any(l => Vector2.Distance(new Vector2(l.x, l.z), at) <= reach);
            lit += near ? 1 : 0;
            dark = near ? 0f : dark + Every;
            gap = Mathf.Max(gap, dark);
        }
        return ((float)lit / all, gap);
    }

    public static bool Main(StiltWay w) => w.kind is StiltWayKind.Quay or StiltWayKind.Walk;

    public List<(Vector2 at, string a, string b)> Crossings()
    {
        var found = new List<(Vector2 at, string a, string b)>();
        foreach (var w in plan.ways)
            foreach (float s in new[] { 0f, w.Length })
            {
                var (at, _, level) = w.At(s);
                foreach (var o in plan.ways)
                    if (o != w && o.Nearest(at, out float t) < o.half + 0.6f && Mathf.Abs(o.At(t).level - level) < 0.3f && found.All(f => Vector2.Distance(f.at, at) > 4f)) found.Add((at, w.name, o.name));
            }
        return found;
    }

    static float RoofOver(SettlementBuilding b, Vector2 p)
    {
        var d = p - b.at;
        float x = Mathf.Abs(Vector2.Dot(d, b.Across)), z = Mathf.Abs(Vector2.Dot(d, b.front)), hx = b.wide * 0.5f, hz = b.deep * 0.5f;
        if (x > hx + 0.4f || z > hz) return -99f;
        float slope = b.kit == StiltQuarterKit.Temple ? Mathf.Clamp01(d.magnitude / hx) : b.sideOn ? z / hz : x / hx;
        return b.floor + b.eaves + b.rise * Mathf.Max(0f, 1f - slope);
    }

    public bool Sees(Vector3 eye, Vector3 top)
    {
        float far = Vector3.Distance(eye, top);
        foreach (var (b, _, _) in plan.buildings)
        {
            if (Vector2.Distance(b.at, new Vector2(top.x, top.z)) < 1.5f || b.kit == StiltQuarterKit.WaterMarket) continue;
            float reach = b.wide + b.deep;
            var way = new Vector2(top.x - eye.x, top.z - eye.z);
            float t = Mathf.Clamp01(Vector2.Dot(b.at - new Vector2(eye.x, eye.z), way) / way.sqrMagnitude);
            if (Vector2.Distance(b.at, new Vector2(eye.x, eye.z) + way * t) > reach) continue;
            for (float s = 1f; s < far - 1f; s += 0.6f)
            {
                var p = Vector3.Lerp(eye, top, s / far);
                if (RoofOver(b, new Vector2(p.x, p.z)) > p.y) return false;
            }
        }
        return true;
    }

    public (float any, Dictionary<string, float> each) Seen()
    {
        var tall = plan.Landmarks.ToList();
        var count = tall.ToDictionary(t => t.name, _ => 0);
        int any = 0, all = 0;
        for (int i = 0; i < nodes.Count; i += 8)
        {
            all++;
            bool one = false;
            foreach (var (name, top) in tall)
            {
                if (!Sees(nodes[i].at + Vector3.up * EyeHigh, top)) continue;
                count[name]++;
                one = true;
            }
            any += one ? 1 : 0;
        }
        return ((float)any / all, count.ToDictionary(c => c.Key, c => (float)c.Value / all));
    }

    public float WorkingAtHome => homes.Sum(h => h.work == AtHome ? Mathf.Max(1, h.grown - 1) + (h.second == AtHome ? 1 : 0) : h.second == AtHome ? 1 : 0) / (float)homes.Sum(h => h.grown);
}
