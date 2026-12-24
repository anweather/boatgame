using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How the cap landing works as a town (docs/design/studies/city-from-ground/quarters/cap/town/): who lives in each home and where they work, the ways as one network, what each home walks to fresh water, the children's green, the market, its work and the landing, how many feet each way carries at dawn, noon and dusk, how much of the main street is lit, and from how much of the streets the queen cap is seen. Read off the plan and what stands on it; no seed and no roll.
public sealed class CapWalkedHome
{
    public readonly SettlementBuilding building;
    public readonly int children;
    public readonly string[] works;
    public readonly Dictionary<CapWalk, float> walks = new();

    public CapWalkedHome(SettlementBuilding building, int children, string[] works)
    {
        this.building = building;
        this.children = children;
        this.works = works;
    }
}

public enum CapWalk { Water, Green, Market, Work, Landing }

public sealed class CapTown
{
    public readonly CapLandingPlan plan;
    public readonly CapNet net;
    public readonly List<CapWalkedHome> homes = new();
    public readonly Dictionary<PlaceHour, Dictionary<(int a, int b), float>> feet = new();
    public readonly List<Vector2> lights = new(), posts = new();

    public const string Home = "home", Hills = "the hills", Hall = "the queen cap hall", InnName = "the inn", WorksName = "the lantern works", Slip = "the boat slip", DyeHouse = "the dye house", Mill = "the spore mill", SmokeHouse = "the eel smokehouse", Stones = "the hill gate", Lookout = "the lookout";

    const int InnChildren = 1;

    static readonly (string name, string works)[] People =
    {
        ("the harbour keeper's house", "the quay|the lookout>the quay"), ("the rope mender's house", "the boat slip>home|the market"), ("the eel catcher's house", "the quay"),
        ("the net maker's house", "home|the quay"), ("the pilot's house", "the quay|the market"), ("the crab woman's house", "the quay"), ("the flour seller's house", "the market|the market"),
        ("the miller's house", "the spore mill>home|the spore mill>home"), ("the bridge walker's house", "the bridges>the market"), ("the sieve maker's house", "home|the market"), ("the dyer's house", "the dye house>home|the market"),
        ("the cloth seller's house", "the market|the market"), ("the old dyer's house", "home"), ("the ring keeper's house", "the queen cap hall"), ("the snail herd's house", "the hills|the market"),
        ("the moss scraper's house", "the queen cap hall|home"), ("the store keeper's house", "the market|the market"), ("the counter's house", "the queen cap hall|the market"), ("the weaver's house", "home|the dye house>home"),
        ("the gatherer's house", "the hills|the hills"), ("the grandmother's house", "home"), ("the young couple's house", "the hills|the lantern works"), ("the harbour master's house", "the quay|the queen cap hall"),
        ("the night listener's house", "the hill gate>the hills"), ("the lamp feeder's house", "the streets>the market|home"), ("the eel house", "the eel smokehouse>the quay|the market"), ("the lantern seller's house", "the market|the lantern works"),
        ("the baker's house", "home|the market"), ("the ink maker's house", "home|the market"), ("the queen's gatekeeper's house", "the queen cap hall|the hill gate"), ("the ferryman's hut", "the quay"), ("the digger's hut", "the boat slip>the hills"),
        ("the widow's hut", "the dye house>the market"), ("the rag picker's hut", "the dye house>the market"), ("the eel smoker's hut", "the eel smokehouse>home|the eel smokehouse"), ("the brothers' hut", "the boat slip>the quay|the boat slip>the quay"),
        ("the puffball picker's hut", "the hills"), ("the root cutter's hut", "the boat slip>the hills"), ("the ferry girl's hut", "the quay"), ("the old digger's hut", "home"), ("the inn", "the inn|the inn"),
        ("the boat carver's house", "the boat slip|the boat slip"), ("the hull scraper's house", "the boat slip|the dye house"), ("the rope walker's house", "the boat slip|the market"), ("the vat keeper's house", "the dye house|the dye house"),
        ("the stone keeper's house", "the hill gate|the hills"), ("the spore sower's house", "the hills|the hills"), ("the puffball farmer's house", "the hills|the spore mill"), ("the net dryer's house", "the quay|home"),
        ("the trap maker's house", "home|the quay"), ("the tide watcher's house", "the lookout|the quay"), ("the lantern maker's house", "the lantern works|the lantern works"), ("the lantern trimmer's house", "the lantern works|the market"),
    };

    public CapTown(CapLandingPlan plan, SettlementPlan settlement)
    {
        this.plan = plan;
        net = new CapNet(plan);
        foreach (var b in plan.buildings)
        {
            var who = Array.Find(People, h => h.name == b.household.name);
            if (who.name == null) continue;
            homes.Add(new CapWalkedHome(b, CapHousehold.Of(who.name)?.children ?? InnChildren, who.works.Split('|').Select(w => w.Split('>').First(Has)).ToArray()));
        }
        Walks();
        Feet();
        Lights(settlement);
    }

    bool Has(string work) => work == Home || work == Hills || Place(work) != null;

    public Vector2? Place(string name)
    {
        if (name == CapLanding.MarketName) return CapLanding.MarketAt;
        if (name == CapLanding.QuayName) return CapLanding.QuayHead + new Vector2(0f, 8f);
        if (name == Hills) return plan.ways.Find(w => w.name == "the hill path").line[^1];
        int b = plan.buildings.FindIndex(o => o.household.name == name);
        if (b >= 0) return CapLanding.DoorOf(plan.buildings[b]);
        return plan.places.Find(o => o.name == name)?.at;
    }

    int Door(SettlementBuilding b) => net.Near(CapLanding.DoorOf(b), w => w.name == $"{b.household.name}'s path");

    static bool Walked(CapStreet w) => w.kind != CapWay.Door;

    int Goal(string name)
    {
        int b = plan.buildings.FindIndex(o => o.household.name == name);
        return b >= 0 ? Door(plan.buildings[b]) : net.Near(Place(name).Value, Walked);
    }

    List<(string name, float[] far, int[] toward)> Goals(CapUse use) => plan.places.Where(o => o.use == use).Select(o =>
    {
        var (far, toward) = net.From(net.Near(o.at, Walked));
        return (o.name, far, toward);
    }).ToList();

    void Walks()
    {
        var water = Goals(CapUse.Water);
        var greens = Goals(CapUse.Green);
        var (market, _) = net.From(Goal(CapLanding.MarketName));
        var (landing, _) = net.From(net.Near(CapLanding.Square, Walked));
        foreach (var h in homes)
        {
            int door = Door(h.building);
            var (far, _) = net.From(door);
            if (water.Count > 0) h.walks[CapWalk.Water] = water.Min(w => w.far[door]);
            if (greens.Count > 0) h.walks[CapWalk.Green] = greens.Min(w => w.far[door]);
            h.walks[CapWalk.Market] = market[door];
            h.walks[CapWalk.Landing] = landing[door];
            var out_ = h.works.Where(w => w != Home).Select(w => far[Goal(w)]).ToList();
            if (out_.Count > 0) h.walks[CapWalk.Work] = out_.Average();
        }
    }

    public (float median, float worst, string whose, int over100, int count) Told(CapWalk walk)
    {
        var all = homes.Where(h => h.walks.ContainsKey(walk)).OrderBy(h => h.walks[walk]).ToList();
        if (all.Count == 0) return (float.NaN, float.NaN, "", 0, 0);
        return (all[all.Count / 2].walks[walk], all[^1].walks[walk], all[^1].building.household.name, all.Count(h => h.walks[walk] > 100f), all.Count);
    }

    void Feet()
    {
        foreach (PlaceHour hour in Enum.GetValues(typeof(PlaceHour))) feet[hour] = new Dictionary<(int, int), float>();
        var trees = new Dictionary<int, (float[] far, int[] toward)>();
        void Go(PlaceHour hour, int from, int to, float count)
        {
            if (!trees.TryGetValue(to, out var tree)) trees[to] = tree = net.From(to);
            for (int i = from; i != to && tree.toward[i] >= 0; i = tree.toward[i])
            {
                var key = (Math.Min(i, tree.toward[i]), Math.Max(i, tree.toward[i]));
                feet[hour][key] = (feet[hour].TryGetValue(key, out float was) ? was : 0f) + count;
            }
        }
        int Nearest(CapUse use, int from)
        {
            var goals = plan.places.Where(o => o.use == use).Select(o => net.Near(o.at, Walked)).ToList();
            var (far, _) = net.From(from);
            return goals.Count == 0 ? -1 : goals.OrderBy(g => far[g]).First();
        }
        int market = Goal(CapLanding.MarketName), inn = Goal(InnName), quay = Goal(CapLanding.QuayName);
        foreach (var h in homes)
        {
            int door = Door(h.building), water = Nearest(CapUse.Water, door), green = Nearest(CapUse.Green, door);
            Go(PlaceHour.Dawn, door, water, 2f);
            foreach (string w in h.works.Where(w => w != Home)) Go(PlaceHour.Dawn, door, Goal(w), 1f);
            Go(PlaceHour.Noon, door, water, 1f);
            foreach (string w in h.works.Where(w => w != Home && w != Hills)) Go(PlaceHour.Noon, door, Goal(w), 2f);
            if (green >= 0 && h.children > 0) Go(PlaceHour.Noon, door, green, 2f * (h.children + 0.5f));
            Go(PlaceHour.Dusk, door, market, 2f * (h.works.Length + 0.7f * h.children));
            Go(PlaceHour.Dusk, market, inn, 0.4f * h.works.Length);
        }
        foreach (string from in new[] { WorksName, DyeHouse, Mill, SmokeHouse, Slip }.Where(Has))
        {
            Go(PlaceHour.Noon, Goal(from), quay, 8f);
            Go(PlaceHour.Noon, Goal(from), market, 6f);
        }
    }

    internal float HeightAt(float x, float z) => plan.Height(new Vector2(x, z));

    public List<CapFolk> Folk(CapHour hour, SettlementPlan settlement) => Folk((PlaceHour)hour, settlement).Select(CapFolk.Of).ToList();

    public List<PlacePerson> Folk(PlaceHour hour, SettlementPlan settlement) => new CapCrowd(this, hour, settlement).Gathered();

    public float Carried(PlaceHour hour, Func<CapStreet, bool> of)
    {
        float sum = 0f;
        foreach (var (key, n) in feet[hour])
            if (of(net.way[key.a]) && of(net.way[key.b])) sum += n * Vector2.Distance(net.at[key.a], net.at[key.b]);
        return sum;
    }

    public float Busiest(PlaceHour hour, CapStreet w) => feet[hour].Where(f => net.way[f.Key.a] == w && net.way[f.Key.b] == w).Select(f => f.Value).DefaultIfEmpty(0f).Max();

    void Lights(SettlementPlan settlement)
    {
        var grown = new HashSet<string>(plan.caps.Select(c => c.name)) { "a wild cap", "undergrowth", "a cap of the queen's ring" };
        foreach (var (recipe, corner, turn) in settlement.pieces)
        {
            if (grown.Contains(recipe.type) || recipe.type.StartsWith("the bridge")) continue;
            if (recipe.type is "a moss lamp" or "a street lantern") posts.Add(new Vector2(corner.x, corner.z));
            foreach (var g in recipe.glows)
            {
                var at = corner + Quaternion.Euler(0f, turn, 0f) * g.at;
                if (at.y - HeightAt(at.x, at.z) < 7f) lights.Add(new Vector2(at.x, at.z));
            }
        }
    }

    public (float share, float dark) Lit(Func<CapStreet, bool> of, float reach)
    {
        int all = 0, lit = 0;
        float run = 0f, dark = 0f;
        foreach (var w in plan.ways.Where(of))
        {
            run = 0f;
            for (float s = 0f; s < CapLanding.LengthOf(w.line); s += 0.5f, all++)
            {
                var p = CapLanding.At(w.line, s, out _);
                if (lights.Any(l => Vector2.Distance(l, p) < reach)) { lit++; run = 0f; }
                else dark = Mathf.Max(dark, run += 0.5f);
            }
        }
        return (lit / (float)Mathf.Max(1, all), dark);
    }

    public float WidestLampGap(Vector2[] line, float beside) => TownNets.WidestLampGap(posts, line, beside);

    public List<(Vector2 at, bool seen)> QueenSeen()
    {
        var marks = new List<Vector3>();
        var queen = plan.QueenAt;
        float foot = HeightAt(queen.x, queen.y);
        foreach (float up in new[] { CapLandingKit.QueenHigh + 8f, CapLandingKit.QueenHigh - 2f, 20f })
            foreach (float side in up < 25f ? new[] { 0f } : new[] { -0.8f, -0.4f, 0f, 0.4f, 0.8f }) marks.Add(new Vector3(side, foot + up, 0f));
        var said = new List<(Vector2, bool)>();
        foreach (var w in plan.ways.Where(w => w.kind != CapWay.Door))
            for (float s = 0f; s < CapLanding.LengthOf(w.line); s += 4f)
            {
                var p = CapLanding.At(w.line, s, out _);
                var eye = new Vector3(p.x, HeightAt(p.x, p.y) + 1.65f, p.y);
                var way = (queen - p).normalized;
                said.Add((p, marks.Any(m => Open(eye, new Vector3(queen.x - way.y * m.x * CapLandingKit.QueenReach, m.y, queen.y + way.x * m.x * CapLandingKit.QueenReach)))));
            }
        return said;
    }

    bool Open(Vector3 eye, Vector3 to)
    {
        float far = Vector3.Distance(eye, to);
        for (float s = 1f; s < far - 4f; s += 1.2f)
        {
            var q = Vector3.Lerp(eye, to, s / far);
            var flat = new Vector2(q.x, q.z);
            if (q.y < HeightAt(q.x, q.z)) return false;
            foreach (var c in plan.caps.Concat(plan.wild))
            {
                float foot = HeightAt(c.at.x, c.at.y), off = Vector2.Distance(flat, c.at + c.lean) / c.reach;
                if (off < 1f && q.y > foot + c.high - 0.13f * c.reach && q.y < foot + c.high + c.dome * Mathf.Sqrt(1f - off * off)) return false;
                if (q.y < foot + c.high && Vector2.Distance(flat, c.at) < c.round) return false;
            }
            foreach (var b in plan.buildings)
                if (b.kit != CapLandingKit.QueenHall && q.y < b.floor + b.eaves + 0.6f * b.rise && CapLanding.OffPlot(b, flat) < 0f) return false;
        }
        return true;
    }
}
