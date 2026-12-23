using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How the cap landing works as a town (docs/design/studies/city-from-ground/quarters/cap/town/): who lives in each home and where they work, the ways as one network, what each home walks to fresh water, the children's green, the market, its work and the landing, how many feet each way carries at dawn, noon and dusk, how much of the main street is lit, and from how much of the streets the queen cap is seen. Read off the plan and what stands on it; no seed and no roll.
public sealed class CapHome
{
    public readonly SettlementBuilding building;
    public readonly int children;
    public readonly string[] works;
    public readonly Dictionary<CapWalk, float> walks = new();

    public CapHome(SettlementBuilding building, int children, string[] works)
    {
        this.building = building;
        this.children = children;
        this.works = works;
    }
}

public enum CapWalk { Water, Green, Market, Work, Landing }

public enum CapHour { Dawn, Noon, Dusk }

public enum CapPose { Stand, Walk, Carry, Sit, Work, Play }

public readonly struct CapFolk
{
    public readonly Vector3 at;
    public readonly float turn;
    public readonly CapPose pose;
    public readonly bool child;
    public readonly int number;

    public CapFolk(Vector3 at, float turn, CapPose pose, bool child, int number)
    {
        this.at = at;
        this.turn = turn;
        this.pose = pose;
        this.child = child;
        this.number = number;
    }
}

public sealed class CapNet
{
    public readonly List<Vector2> at = new();
    public readonly List<CapStreet> way = new();
    public readonly List<List<(int to, float far)>> next = new();
    const float Every = 1.5f;

    public CapNet(CapLandingPlan p)
    {
        foreach (var w in p.ways)
        {
            float length = CapLanding.LengthOf(w.line);
            int parts = Mathf.Max(1, Mathf.CeilToInt(length / Every)), first = at.Count;
            for (int k = 0; k <= parts; k++)
            {
                at.Add(CapLanding.At(w.line, length * k / parts, out _));
                way.Add(w);
                next.Add(new List<(int, float)>());
                if (k > 0) Join(first + k - 1, first + k);
            }
        }
        for (int a = 0; a < at.Count; a++)
            for (int b = a + 1; b < at.Count; b++)
                if (way[a] != way[b] && Vector2.Distance(at[a], at[b]) <= Mathf.Max(0.8f, Mathf.Max(way[a].half, way[b].half) + 0.15f)) Join(a, b);
    }

    void Join(int a, int b)
    {
        float far = Vector2.Distance(at[a], at[b]);
        next[a].Add((b, far));
        next[b].Add((a, far));
    }

    public int Near(Vector2 p, Func<CapStreet, bool> of = null)
    {
        int best = -1;
        for (int i = 0; i < at.Count; i++)
            if ((of == null || of(way[i])) && (best < 0 || Vector2.Distance(at[i], p) < Vector2.Distance(at[best], p))) best = i;
        return best;
    }

    public (float[] far, int[] toward) From(int goal)
    {
        var far = Enumerable.Repeat(float.PositiveInfinity, at.Count).ToArray();
        var toward = Enumerable.Repeat(-1, at.Count).ToArray();
        var open = new SortedSet<(float, int)> { (0f, goal) };
        far[goal] = 0f;
        while (open.Count > 0)
        {
            var (d, i) = open.Min;
            open.Remove((d, i));
            foreach (var (to, step) in next[i])
            {
                if (d + step >= far[to]) continue;
                open.Remove((far[to], to));
                far[to] = d + step;
                toward[to] = i;
                open.Add((far[to], to));
            }
        }
        return (far, toward);
    }

    public float ShareInLoops()
    {
        var one = Enumerable.Range(0, at.Count).ToArray();
        int Root(int i) => one[i] == i ? i : one[i] = Root(one[i]);
        bool Counted(int i) => way[i].kind is not CapWay.Door and not CapWay.Quay;
        for (int i = 1; i < at.Count; i++)
            if (way[i].kind == CapWay.Stem && way[i - 1] == way[i]) one[Root(i)] = Root(i - 1);
        for (int i = 0; i < at.Count; i++)
            foreach (var (to, _) in next[i])
                if (way[to] != way[i] && Counted(i) && Counted(to)) one[Root(i)] = Root(to);
        var paths = new List<(int a, int b, float far)>();
        for (int i = 1; i < at.Count; i++)
            if (way[i - 1] == way[i] && Counted(i) && Root(i) != Root(i - 1)) paths.Add((Root(i - 1), Root(i), Vector2.Distance(at[i - 1], at[i])));
        float all = paths.Sum(q => q.far), looped = 0f;
        for (int cut = 0; cut < paths.Count; cut++)
        {
            var reached = new HashSet<int> { paths[cut].a };
            for (bool more = true; more && !reached.Contains(paths[cut].b);)
            {
                more = false;
                for (int k = 0; k < paths.Count; k++)
                    if (k != cut && reached.Contains(paths[k].a) != reached.Contains(paths[k].b)) more = reached.Add(reached.Contains(paths[k].a) ? paths[k].b : paths[k].a);
            }
            if (reached.Contains(paths[cut].b)) looped += paths[cut].far;
        }
        return looped / all;
    }
}

public sealed class CapTown
{
    public readonly CapLandingPlan plan;
    public readonly CapNet net;
    public readonly List<CapHome> homes = new();
    public readonly Dictionary<CapHour, Dictionary<(int a, int b), float>> feet = new();
    public readonly List<Vector2> lights = new(), posts = new();

    public const string Home = "home", Hills = "the hills", Hall = "the queen cap hall", InnName = "the inn", WorksName = "the lantern works", Slip = "the boat slip", DyeHouse = "the dye house", Mill = "the spore mill", SmokeHouse = "the eel smokehouse", Stones = "the hill gate", Lookout = "the lookout";

    static readonly (string name, int children, string works)[] People =
    {
        ("the harbour keeper's house", 1, "the quay|the lookout>the quay"), ("the rope mender's house", 2, "the boat slip>home|the market"), ("the eel catcher's house", 2, "the quay|the eel smokehouse>home"),
        ("the net maker's house", 1, "home|the quay"), ("the pilot's house", 1, "the quay|the market"), ("the crab woman's house", 1, "the quay"), ("the flour seller's house", 2, "the market|the market"),
        ("the miller's house", 2, "the spore mill>home|the spore mill>home"), ("the bridge walker's house", 0, "the bridges>the market|the market"), ("the sieve maker's house", 1, "home"), ("the dyer's house", 2, "the dye house>home|the market"),
        ("the cloth seller's house", 0, "the market|the market"), ("the old dyer's house", 0, "home"), ("the ring keeper's house", 1, "the hills|the queen cap hall"), ("the snail herd's house", 3, "the hills|the market"),
        ("the moss scraper's house", 2, "the queen cap hall|home"), ("the store keeper's house", 1, "the market|the market"), ("the counter's house", 1, "the queen cap hall|the market"), ("the weaver's house", 2, "home|the dye house>home"),
        ("the gatherer's house", 3, "the hills|the hills"), ("the grandmother's house", 0, "home"), ("the young couple's house", 1, "the hills|the lantern works"), ("the harbour master's house", 1, "the quay|the queen cap hall"),
        ("the night listener's house", 0, "the hill gate>the hills"), ("the lamp feeder's house", 1, "the streets>the market|home"), ("the eel house", 1, "the eel smokehouse>the quay|the market"), ("the lantern seller's house", 0, "the market|the lantern works"),
        ("the baker's house", 2, "home|the market"), ("the ink maker's house", 1, "home|the market"), ("the queen's gatekeeper's house", 0, "the queen cap hall"), ("the ferryman's hut", 1, "the quay"), ("the digger's hut", 2, "the boat slip>the hills"),
        ("the widow's hut", 2, "the dye house>the market"), ("the rag picker's hut", 1, "the dye house>the market"), ("the eel smoker's hut", 1, "the eel smokehouse>home"), ("the brothers' hut", 0, "the boat slip>the quay|the boat slip>the quay"),
        ("the puffball picker's hut", 1, "the hills"), ("the root cutter's hut", 2, "the boat slip>the hills|the dye house>the market"), ("the ferry girl's hut", 0, "the quay"), ("the old digger's hut", 0, "home"), ("the inn", 1, "the inn|the inn"),
        ("the boat carver's house", 2, "the boat slip|the boat slip"), ("the hull scraper's house", 2, "the boat slip|the dye house"), ("the rope walker's house", 1, "the boat slip|the market"), ("the vat keeper's house", 3, "the dye house|the dye house"),
        ("the stone keeper's house", 1, "the hill gate|the hills"), ("the spore sower's house", 2, "the hills|the hills"), ("the puffball farmer's house", 2, "the hills|the spore mill"), ("the net dryer's house", 2, "the quay|home"),
        ("the trap maker's house", 2, "home|the quay"), ("the tide watcher's house", 0, "the lookout|the quay"), ("the lantern maker's house", 2, "the lantern works|the lantern works"), ("the lantern trimmer's house", 1, "the lantern works|the market"),
    };

    public CapTown(CapLandingPlan plan, SettlementPlan settlement)
    {
        this.plan = plan;
        net = new CapNet(plan);
        foreach (var b in plan.buildings)
        {
            var who = Array.Find(People, h => h.name == b.household.name);
            if (who.name == null) continue;
            homes.Add(new CapHome(b, who.children, who.works.Split('|').Select(w => w.Split('>').First(Has)).ToArray()));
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
        foreach (CapHour hour in Enum.GetValues(typeof(CapHour))) feet[hour] = new Dictionary<(int, int), float>();
        var trees = new Dictionary<int, (float[] far, int[] toward)>();
        void Go(CapHour hour, int from, int to, float count)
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
            Go(CapHour.Dawn, door, water, 2f);
            foreach (string w in h.works.Where(w => w != Home)) Go(CapHour.Dawn, door, Goal(w), 1f);
            Go(CapHour.Noon, door, water, 1f);
            foreach (string w in h.works.Where(w => w != Home && w != Hills)) Go(CapHour.Noon, door, Goal(w), 2f);
            if (green >= 0 && h.children > 0) Go(CapHour.Noon, door, green, 2f * (h.children + 0.5f));
            Go(CapHour.Dusk, door, market, 2f * (h.works.Length + 0.7f * h.children));
            Go(CapHour.Dusk, market, inn, 0.4f * h.works.Length);
        }
        foreach (string from in new[] { WorksName, DyeHouse, Mill, SmokeHouse, Slip }.Where(Has))
        {
            Go(CapHour.Noon, Goal(from), quay, 8f);
            Go(CapHour.Noon, Goal(from), market, 6f);
        }
    }

    public List<CapFolk> Folk(CapHour hour, SettlementPlan settlement)
    {
        var all = new List<CapFolk>();
        int n = 0;
        int asked = 0;
        float U(int salt) => CapGrowth.U(++asked, (int)hour, salt);
        void Put(Vector2 at, float turn, CapPose pose, bool child = false, float up = 0f, float apart = 0.55f)
        {
            n++;
            if (all.Any(f => Vector2.Distance(new Vector2(f.at.x, f.at.z), at) < apart)) return;
            all.Add(new CapFolk(new Vector3(at.x, CapLandingGround.HeightAt(at.x, at.y) + up, at.y), turn, pose, child, n));
        }
        float To(Vector2 from, Vector2 to) => Mathf.Atan2(to.x - from.x, to.y - from.y) * Mathf.Rad2Deg;
        Vector2 Off(Vector2 at, float turn, float side, float ahead)
        {
            float a = turn * Mathf.Deg2Rad;
            return at + new Vector2(Mathf.Cos(a), -Mathf.Sin(a)) * side + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * ahead;
        }
        foreach (var (recipe, corner, turn) in settlement.pieces)
        {
            var at = new Vector2(corner.x, corner.z);
            switch (recipe.type)
            {
                case "spore stall" when hour == CapHour.Dusk:
                    Put(Off(at, turn, 0.55f, -0.85f), turn, CapPose.Stand);
                    for (int k = 0; k < 3; k++)
                        if (U(8701 + k) < 0.7f) Put(Off(at, turn, -0.9f + 0.9f * k, 1.25f + 0.3f * U(8705)), turn + 180f + 50f * (U(8706) - 0.5f), k == 1 && U(8707) < 0.5f ? CapPose.Carry : CapPose.Stand, U(8708) < 0.2f);
                    break;
                case "an inn table" when hour == CapHour.Dusk:
                    for (int k = 0; k < 4; k++)
                    {
                        float a = 1.57f * k + 0.5f;
                        var seat = Off(at, turn, Mathf.Cos(a) * 1.12f, Mathf.Sin(a) * 1.12f);
                        if (U(8711) < 0.85f) Put(seat, To(seat, at), CapPose.Sit, false, 0.38f);
                    }
                    break;
                case "a well":
                case "the spring":
                    if (hour == CapHour.Dusk && U(8712) < 0.5f) break;
                    Put(Off(at, turn, 0.15f, 1.95f), turn + 180f, CapPose.Work);
                    Put(Off(at, turn, -1.3f, 2.3f), turn + 40f, CapPose.Carry);
                    Put(Off(at, turn, 1.25f, 2.35f), turn + 230f, CapPose.Stand);
                    if (U(8713) < 0.7f) Put(Off(at, turn, 1.9f, 1.7f), turn + 250f, CapPose.Stand, true);
                    break;
                case "the washing stones" when hour != CapHour.Dusk:
                    for (int k = 0; k < 3; k++) Put(Off(at, turn, -2f + 1.4f * k, -0.55f), turn, CapPose.Work, false, -0.1f);
                    break;
                case "the boat slip" when hour != CapHour.Dusk:
                    foreach (var (x, z, way, up) in new[] { (2.9f, -3.4f, 250f, 0f), (-3f, -7.6f, 90f, 0f), (3.4f, -9.2f, 270f, 1.6f), (3.5f, -6.2f, 280f, 1.6f), (-6.2f, -9.6f, 200f, 0f), (5.2f, 0.4f, 200f, 0f), (-7f, 0.6f, 200f, 0f) }) Put(at + new Vector2(x, z), way, x == 5.2f ? CapPose.Carry : x == -7f ? CapPose.Stand : CapPose.Work, false, up);
                    break;
                case "the dye yard" when hour != CapHour.Dusk:
                    foreach (var (x, z, way) in new[] { (-2.4f, -2.1f, 215f), (0.9f, -2.2f, 150f), (1.4f, -0.2f, 240f), (2.6f, -4.9f, 60f) }) Put(at + new Vector2(x, z), way, CapPose.Work);
                    break;
                case "the eel jetty" when hour != CapHour.Dusk:
                    Put(at + new Vector2(0.1f, 9.6f), 270f, CapPose.Work, false, 1.12f - CapLandingGround.HeightAt(at.x + 0.1f, at.y + 9.6f));
                    Put(at + new Vector2(0.2f, 4f), 200f, CapPose.Carry, false, 1.12f - CapLandingGround.HeightAt(at.x + 0.2f, at.y + 4f));
                    break;
                case "a spawn bed" when hour == CapHour.Dawn:
                    if (U(8714) < 0.4f) Put(Off(at, turn, 0.6f, 1.05f), turn + 180f, CapPose.Work);
                    break;
                case "the lookout":
                    var post = Off(at, turn, 0.45f, 2.4f);
                    Put(post, turn, CapPose.Stand, false, corner.y - CapLandingGround.HeightAt(post.x, post.y) + 0.02f);
                    break;
                case "the hill gate":
                    Put(Off(at, turn, 2.9f, -1.5f), turn + 200f, CapPose.Stand);
                    break;
            }
        }
        if (hour == CapHour.Noon)
            foreach (var g in plan.places.Where(o => o.use == CapUse.Green))
            {
                foreach (var (recipe, corner, turn) in settlement.pieces.Where(q => Vector2.Distance(new Vector2(q.corner.x, q.corner.z), g.at) < g.reach + 0.6f).ToList())
                {
                    var at = new Vector2(corner.x, corner.z);
                    if (recipe.type == "a yard thing" && recipe.seed > 700)
                    {
                        Put(Off(at, turn, -0.4f, 0.12f), turn, CapPose.Sit, false, 0.5f);
                        if (U(8721) < 0.4f) Put(Off(at, turn, 0.45f, 0.12f), turn + 20f, CapPose.Sit, U(8722) < 0.4f, 0.5f);
                    }
                    var spots = recipe.type switch
                    {
                        "a play thing: swing" => new[] { (-0.95f, 0.7f, 0.86f, 0f, CapPose.Sit), (0.95f, 0.05f, 0.62f, 0f, CapPose.Sit), (-0.9f, -0.7f, 0f, 0f, CapPose.Stand) },
                        "a play thing: slide" => new[] { (-2.3f, 0f, 1.12f, 270f, CapPose.Sit), (-0.2f, 0.15f, 2f, 270f, CapPose.Stand), (0.9f, 1.75f, 0f, 210f, CapPose.Walk) },
                        "a play thing: steps" => new[] { (1.35f * Mathf.Cos(1.5f), 1.35f * Mathf.Sin(1.5f), 0.5f, 300f, CapPose.Play), (1.35f * Mathf.Cos(3.75f), 1.35f * Mathf.Sin(3.75f), 0.83f, 150f, CapPose.Play) },
                        "a play thing: bounce" => new[] { (0f, 0f, 1.15f, 40f, CapPose.Play), (1.05f, 0.5f, 0.75f, 250f, CapPose.Play), (-1.3f, 0.7f, 0f, 120f, CapPose.Stand) },
                        "a play thing: rock" => new[] { (1.3f, 0f, 0.84f, 270f, CapPose.Sit), (-1.3f, 0f, 0.46f, 90f, CapPose.Sit) },
                        "a play thing: hollow" => new[] { (0.3f, 0f, 1.36f, 90f, CapPose.Sit), (-2.4f, 0.2f, 0f, 90f, CapPose.Stand) },
                        "a play thing: shell" => new[] { (1.5f, 0.9f, 0f, 235f, CapPose.Stand), (-0.1f, 0f, 2.1f, 30f, CapPose.Sit) },
                        _ => Array.Empty<(float, float, float, float, CapPose)>(),
                    };
                    foreach (var (x, z, up, way, pose) in spots)
                        if (U(8723) < 0.88f) Put(at + new Vector2(x, z), way, pose, true, up + corner.y - CapLandingGround.HeightAt(at.x + x, at.y + z), 0.3f);
                }
            }
        float total = feet[hour].Sum(f => f.Value * Vector2.Distance(net.at[f.Key.a], net.at[f.Key.b])), each = total / (hour == CapHour.Dusk ? 95f : 75f), run = 0f;
        foreach (var (key, count) in feet[hour].OrderBy(f => f.Key.a).ThenBy(f => f.Key.b))
        {
            run += count * Vector2.Distance(net.at[key.a], net.at[key.b]);
            if (run < each || net.way[key.a] != net.way[key.b]) continue;
            run -= each;
            var way = net.way[key.a];
            bool back = U(8731) < 0.5f;
            Vector2 a = net.at[back ? key.b : key.a], b = net.at[back ? key.a : key.b];
            float turn = To(a, b);
            if (way.kind is CapWay.Door or CapWay.Quay) continue;
            var at = Off(Vector2.Lerp(a, b, U(8732)), turn, (back ? -1f : 1f) * way.half * (0.2f + 0.55f * U(8733)), 0f);
            Put(at, turn, U(8734) < (hour == CapHour.Dusk ? 0.2f : 0.45f) ? CapPose.Carry : CapPose.Walk, U(8735) < 0.15f, 0.03f, 0.8f);
            if (U(8736) < 0.4f) Put(Off(at, turn, 0.75f, -0.15f), turn, CapPose.Walk, U(8737) < 0.4f, 0.03f, 0.5f);
        }
        return all;
    }

    public float Carried(CapHour hour, Func<CapStreet, bool> of)
    {
        float sum = 0f;
        foreach (var (key, n) in feet[hour])
            if (of(net.way[key.a]) && of(net.way[key.b])) sum += n * Vector2.Distance(net.at[key.a], net.at[key.b]);
        return sum;
    }

    public float Busiest(CapHour hour, CapStreet w) => feet[hour].Where(f => net.way[f.Key.a] == w && net.way[f.Key.b] == w).Select(f => f.Value).DefaultIfEmpty(0f).Max();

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
                if (at.y - CapLandingGround.HeightAt(at.x, at.z) < 7f) lights.Add(new Vector2(at.x, at.z));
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

    public float WidestLampGap(Vector2[] line, float beside)
    {
        float last = 0f, worst = 0f, length = CapLanding.LengthOf(line);
        for (float s = 0f; s <= length; s += 0.5f)
        {
            var p = CapLanding.At(line, s, out _);
            if (posts.Any(l => Vector2.Distance(l, p) < beside)) last = s;
            worst = Mathf.Max(worst, s - last);
        }
        return worst;
    }

    public List<(Vector2 at, bool seen)> QueenSeen()
    {
        var marks = new List<Vector3>();
        var queen = CapLanding.QueenAt;
        float foot = CapLandingGround.HeightAt(queen.x, queen.y);
        foreach (float up in new[] { CapLandingKit.QueenHigh + 8f, CapLandingKit.QueenHigh - 2f, 20f })
            foreach (float side in up < 25f ? new[] { 0f } : new[] { -0.8f, -0.4f, 0f, 0.4f, 0.8f }) marks.Add(new Vector3(side, foot + up, 0f));
        var said = new List<(Vector2, bool)>();
        foreach (var w in plan.ways.Where(w => w.kind != CapWay.Door))
            for (float s = 0f; s < CapLanding.LengthOf(w.line); s += 4f)
            {
                var p = CapLanding.At(w.line, s, out _);
                var eye = new Vector3(p.x, CapLandingGround.HeightAt(p.x, p.y) + 1.65f, p.y);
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
            if (q.y < CapLandingGround.HeightAt(q.x, q.z)) return false;
            foreach (var c in plan.caps.Concat(plan.wild))
            {
                float foot = CapLandingGround.HeightAt(c.at.x, c.at.y), off = Vector2.Distance(flat, c.at + c.lean) / c.reach;
                if (off < 1f && q.y > foot + c.high - 0.13f * c.reach && q.y < foot + c.high + c.dome * Mathf.Sqrt(1f - off * off)) return false;
                if (q.y < foot + c.high && Vector2.Distance(flat, c.at) < c.round) return false;
            }
            foreach (var b in plan.buildings)
                if (b.kit != CapLandingKit.QueenHall && q.y < b.floor + b.eaves + 0.6f * b.rise && CapLanding.OffPlot(b, flat) < 0f) return false;
        }
        return true;
    }
}
