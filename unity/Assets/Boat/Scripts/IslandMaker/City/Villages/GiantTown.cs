using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How the giant landing works as a town (docs/design/studies/city-from-ground/quarters/giant/town/): the ways as one network, what each home (GiantHousehold) walks to fresh water, the children's green, the market, its work and the landing, how many feet each way carries at dawn, noon and dusk, how the main street is lit, from how much of the streets the brow is seen, how much of the ways lies on a loop, and where its people stand at an hour, for the bench's pictures. Read off the plan and what stands on it; no seed and no roll.
public enum GiantWalk { Water, Green, Market, Work, Landing }

public enum GiantHour { Dawn, Noon, Dusk }

public enum GiantPose { Stand, Walk, Carry, Sit, Work, Play }

public readonly struct GiantFolk
{
    public readonly Vector3 at;
    public readonly float turn;
    public readonly GiantPose pose;
    public readonly bool child;
    public readonly int number;

    public GiantFolk(Vector3 at, float turn, GiantPose pose, bool child, int number)
    {
        this.at = at;
        this.turn = turn;
        this.pose = pose;
        this.child = child;
        this.number = number;
    }
}

public sealed class GiantNet
{
    public readonly List<Vector2> at = new();
    public readonly List<GiantStreet> way = new();
    public readonly List<List<(int to, float far)>> next = new();
    const float Every = 1.5f, Round = 2f * Mathf.PI;
    public static readonly GiantStreet MarketGround = new(GiantLanding.MarketName, GiantWay.Hand, 3f, Vector2.zero, Vector2.zero);

    public GiantNet(GiantLandingPlan p)
    {
        foreach (var w in p.ways) Line(w, Enumerable.Range(0, Parts(w.line) + 1).Select(k => CapLanding.At(w.line, CapLanding.LengthOf(w.line) * k / Parts(w.line), out _)));
        Line(MarketGround, Enumerable.Range(0, 37).Select(k => p.Market + new Vector2(Mathf.Cos(Round * k / 36f), Mathf.Sin(Round * k / 36f)) * 7.2f));
        for (int a = 0; a < at.Count; a++)
            for (int b = a + 1; b < at.Count; b++)
                if (way[a] != way[b] && Vector2.Distance(at[a], at[b]) <= Mathf.Max(0.8f, way[a].half + way[b].half + 0.1f)) Join(a, b);
    }

    static int Parts(Vector2[] line) => Mathf.Max(1, Mathf.CeilToInt(CapLanding.LengthOf(line) / Every));

    void Line(GiantStreet w, IEnumerable<Vector2> points)
    {
        int k = 0;
        foreach (var q in points)
        {
            at.Add(q);
            way.Add(w);
            next.Add(new List<(int, float)>());
            if (k++ > 0) Join(at.Count - 2, at.Count - 1);
        }
    }

    void Join(int a, int b)
    {
        float far = Vector2.Distance(at[a], at[b]);
        next[a].Add((b, far));
        next[b].Add((a, far));
    }

    public int Near(Vector2 p, Func<GiantStreet, bool> of = null)
    {
        int best = -1;
        for (int i = 0; i < at.Count; i++)
            if ((of == null || of(way[i])) && (best < 0 || Vector2.Distance(at[i], p) < Vector2.Distance(at[best], p))) best = i;
        return best;
    }

    public (float[] far, int[] toward) From(int goal, bool laden = false)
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
                if (d + step >= far[to] || laden && way[to].stiled) continue;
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
        bool Counted(int i) => way[i].kind is not GiantWay.Door and not GiantWay.Quay;
        for (int i = 1; i < at.Count; i++)
            if (way[i] == MarketGround && way[i - 1] == way[i]) one[Root(i)] = Root(i - 1);
        for (int i = 0; i < at.Count; i++)
            foreach (var (to, _) in next[i])
                if (way[to] != way[i] && Counted(i) && Counted(to)) one[Root(i)] = Root(to);
        var paths = new List<(int a, int b, float far)>();
        for (int i = 1; i < at.Count; i++)
            if (way[i - 1] == way[i] && Counted(i) && Root(i) != Root(i - 1)) paths.Add((Root(i - 1), Root(i), Vector2.Distance(at[i - 1], at[i])));
        float all = paths.Sum(q => q.far), looped = 0f;
        for (int cut = 0; cut < paths.Count; cut++)
        {
            var joined = Enumerable.Range(0, at.Count).ToArray();
            int In(int i) => joined[i] == i ? i : joined[i] = In(joined[i]);
            for (int k = 0; k < paths.Count; k++)
                if (k != cut) joined[In(paths[k].a)] = In(paths[k].b);
            if (In(paths[cut].a) == In(paths[cut].b)) looped += paths[cut].far;
        }
        return looped / all;
    }
}

public sealed class GiantTown
{
    public readonly GiantLandingPlan plan;
    public readonly GiantNet net;
    public readonly List<(SettlementBuilding building, GiantHousehold who, Dictionary<GiantWalk, float> walks, string[] works)> homes = new();
    public readonly Dictionary<GiantHour, Dictionary<(int a, int b), float>> feet = new();
    public readonly List<Vector2> lights = new(), posts = new();
    readonly SettlementPlan settlement;

    public const string Girths = "the girths", Shore = "the shore", Back = "the back", Hall = "the brow house", InnName = "the inn", Rope = "the rope walk", Scales = "the scale yard", Boats = "the boat yard", FishLanding = "the fish landing";

    public static bool Main(GiantStreet w) => w.kind is GiantWay.Arm or GiantWay.Nape or GiantWay.Spine || w.name == GiantLanding.ClimbName;

    public static bool Lane(GiantStreet w) => (w.kind is GiantWay.Girth or GiantWay.Ledge or GiantWay.Fold) && w.name != "the Goat Path";

    public GiantTown(GiantLandingPlan plan, SettlementPlan settlement)
    {
        this.plan = plan;
        this.settlement = settlement;
        net = new GiantNet(plan);
        foreach (var b in plan.buildings)
            if (GiantHousehold.Of(b.household.name) is { } who) homes.Add((b, who, new Dictionary<GiantWalk, float>(), who.works.Select(w => w.Split('>').First(o => o == GiantHousehold.Home || Place(o) != null)).ToArray()));
        Walks();
        Feet();
        foreach (var (recipe, corner, turn) in settlement.pieces)
        {
            if (recipe.type is "a pearl lamp" or "a street lamp") posts.Add(new Vector2(corner.x, corner.z));
            foreach (var g in recipe.glows)
            {
                var at = corner + Quaternion.Euler(0f, turn, 0f) * g.at;
                lights.Add(new Vector2(at.x, at.z));
            }
        }
    }

    public Vector2? Place(string name)
    {
        switch (name)
        {
            case GiantLanding.MarketName: return plan.Market;
            case GiantLanding.QuayName: case "the quay": return GiantLanding.QuayHead + new Vector2(0f, 10f);
            case Girths: return new Vector2(310f, 262f);
            case Shore: return plan.Way("the Finger Path").line[^1];
            case Back: return (plan.Way("the Goat Path") ?? plan.Way(GiantLanding.SpineName)).line[^1];
        }
        int b = plan.buildings.FindIndex(o => o.household.name == name);
        if (b >= 0) return plan.DoorOf(plan.buildings[b]);
        return plan.places.Find(o => o.name == name)?.at;
    }

    static bool Walked(GiantStreet w) => w.kind != GiantWay.Door;

    int Door(SettlementBuilding b) => net.Near(plan.DoorOf(b), w => w.name == $"{b.household.name}'s path");

    int Goal(string name)
    {
        int b = plan.buildings.FindIndex(o => o.household.name == name);
        return b >= 0 ? Door(plan.buildings[b]) : net.Near(Place(name).Value, Walked);
    }

    void Walks()
    {
        List<float[]> To(GiantUse use) => plan.places.Where(o => o.use == use).Select(o => net.From(net.Near(o.at, Walked)).far).ToList();
        var water = To(GiantUse.Water);
        var greens = To(GiantUse.Green);
        var market = net.From(Goal(GiantLanding.MarketName)).far;
        var landing = net.From(net.Near(GiantLanding.Palm, Walked)).far;
        foreach (var h in homes)
        {
            int door = Door(h.building);
            var far = net.From(door).far;
            if (water.Count > 0) h.walks[GiantWalk.Water] = water.Min(w => w[door]);
            if (greens.Count > 0) h.walks[GiantWalk.Green] = greens.Min(w => w[door]);
            h.walks[GiantWalk.Market] = market[door];
            h.walks[GiantWalk.Landing] = landing[door];
            var gone = h.works.Where(w => w != GiantHousehold.Home).Select(w => far[Goal(w)]).ToList();
            if (gone.Count > 0) h.walks[GiantWalk.Work] = gone.Average();
        }
    }

    public (float median, float worst, string whose, int over100, int count) Told(GiantWalk walk)
    {
        var all = homes.Where(h => h.walks.ContainsKey(walk)).OrderBy(h => h.walks[walk]).ToList();
        if (all.Count == 0) return (-1f, -1f, "", 0, 0);
        return (all[all.Count / 2].walks[walk], all[^1].walks[walk], all[^1].building.household.name, all.Count(h => h.walks[walk] > 100f), all.Count);
    }

    void Feet()
    {
        foreach (GiantHour hour in Enum.GetValues(typeof(GiantHour))) feet[hour] = new Dictionary<(int, int), float>();
        var trees = new Dictionary<(int, bool), (float[] far, int[] toward)>();
        void Go(GiantHour hour, int from, int to, float count, bool laden = false)
        {
            if (!trees.TryGetValue((to, laden), out var tree)) trees[(to, laden)] = tree = net.From(to, laden);
            for (int i = from; i != to && tree.toward[i] >= 0; i = tree.toward[i])
            {
                var key = (Math.Min(i, tree.toward[i]), Math.Max(i, tree.toward[i]));
                feet[hour][key] = (feet[hour].TryGetValue(key, out float was) ? was : 0f) + count;
            }
        }
        int Nearest(GiantUse use, int from)
        {
            var goals = plan.places.Where(o => o.use == use).Select(o => net.Near(o.at, Walked)).ToList();
            var far = net.From(from).far;
            return goals.Count == 0 ? -1 : goals.OrderBy(g => far[g]).First();
        }
        int market = Goal(GiantLanding.MarketName), inn = Goal(InnName), quay = Goal(GiantLanding.QuayName), hall = Goal(Hall);
        foreach (var h in homes)
        {
            int door = Door(h.building), water = Nearest(GiantUse.Water, door), green = Nearest(GiantUse.Green, door);
            Go(GiantHour.Dawn, door, water, 2f);
            foreach (string w in h.works.Where(w => w != GiantHousehold.Home)) Go(GiantHour.Dawn, door, Goal(w), 1f);
            Go(GiantHour.Noon, door, water, 1f);
            foreach (string w in h.works.Where(w => w != GiantHousehold.Home && w != Back)) Go(GiantHour.Noon, door, Goal(w), 2f);
            if (green >= 0 && h.who.children > 0) Go(GiantHour.Noon, door, green, 2f * (h.who.children + 0.5f));
            Go(GiantHour.Dusk, door, market, 2f * (h.who.grown + 0.7f * h.who.children));
            Go(GiantHour.Dusk, market, inn, 0.25f * h.who.grown);
        }
        Go(GiantHour.Noon, quay, market, 24f, true);
        Go(GiantHour.Noon, market, hall, 10f);
        foreach (string from in new[] { Rope, Scales, FishLanding, Boats }.Where(w => Place(w) != null))
        {
            Go(GiantHour.Noon, Goal(from), quay, 8f, true);
            Go(GiantHour.Noon, Goal(from), market, 6f, true);
        }
    }

    public float Carried(GiantHour hour, Func<GiantStreet, bool> of) => feet[hour].Where(f => of(net.way[f.Key.a]) && of(net.way[f.Key.b])).Sum(f => f.Value * Vector2.Distance(net.at[f.Key.a], net.at[f.Key.b]));

    public float Busiest(GiantHour hour, GiantStreet w) => feet[hour].Where(f => net.way[f.Key.a] == w && net.way[f.Key.b] == w).Select(f => f.Value).DefaultIfEmpty(0f).Max();

    public (float share, float dark) Lit(Func<GiantStreet, bool> of, float reach)
    {
        int all = 0, lit = 0;
        float dark = 0f;
        foreach (var w in plan.ways.Where(of))
        {
            float run = 0f;
            for (float s = 0f; s < CapLanding.LengthOf(w.line); s += 0.5f, all++)
            {
                var p = CapLanding.At(w.line, s, out _);
                if (lights.Any(l => Vector2.Distance(l, p) < reach))
                {
                    lit++;
                    run = 0f;
                }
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

    public List<(Vector2 at, bool seen)> BrowSeen()
    {
        var hall = plan.buildings.Find(b => b.kit == GiantLandingKit.BrowHouse);
        var marks = new[] { -14f, -5f, 5f, 14f }.Select(z => new Vector3(hall.at.x, hall.floor + 8f, hall.at.y + z)).ToArray();
        var said = new List<(Vector2, bool)>();
        foreach (var w in plan.ways.Where(w => w.kind != GiantWay.Door))
            for (float s = 0f; s < CapLanding.LengthOf(w.line); s += 4f)
            {
                var p = CapLanding.At(w.line, s, out _);
                var eye = new Vector3(p.x, w.kind == GiantWay.Quay ? 2.8f : plan.H(p) + 1.65f, p.y);
                said.Add((p, marks.Any(m => Open(eye, m))));
            }
        return said;
    }

    bool Open(Vector3 eye, Vector3 to)
    {
        float far = Vector3.Distance(eye, to);
        for (float s = 1f; s < far - 9f; s += 1.2f)
        {
            var q = Vector3.Lerp(eye, to, s / far);
            var flat = new Vector2(q.x, q.z);
            if (q.y < plan.H(flat)) return false;
            foreach (var b in plan.buildings)
                if (b.kit != GiantLandingKit.BrowHouse && q.y < b.floor + b.eaves + 0.7f * b.rise && q.y > b.floor && GiantLanding.OffPlot(b, flat) < 0f) return false;
        }
        return true;
    }

    public List<GiantFolk> Folk(GiantHour hour)
    {
        var all = new List<GiantFolk>();
        int n = 0, asked = 0;
        float U(int salt) => CapGrowth.U(++asked, (int)hour, salt);
        void Put(Vector2 at, float turn, GiantPose pose, bool child = false, float up = 0f, float apart = 0.55f)
        {
            n++;
            if (all.Any(f => Vector2.Distance(new Vector2(f.at.x, f.at.z), at) < apart)) return;
            all.Add(new GiantFolk(new Vector3(at.x, plan.H(at) + up, at.y), turn, pose, child, n));
        }
        Vector2 Off(Vector2 at, float turn, float side, float ahead)
        {
            float a = turn * Mathf.Deg2Rad;
            return at + new Vector2(Mathf.Cos(a), -Mathf.Sin(a)) * side + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * ahead;
        }
        foreach (var (recipe, corner, turn) in settlement.pieces)
        {
            var at = new Vector2(corner.x, corner.z);
            foreach (var (x, z, up, way, pose, child) in Doing(recipe.type, hour))
                if (U(9301) < 0.9f) Put(Off(at, turn, x, z), turn + way, pose, child, up + (up > 0.02f ? corner.y - plan.H(Off(at, turn, x, z)) : 0f), child ? 0.3f : 0.5f);
        }
        float total = feet[hour].Sum(f => f.Value * Vector2.Distance(net.at[f.Key.a], net.at[f.Key.b])), each = total / (hour == GiantHour.Dusk ? 80f : 65f), run = 0f;
        foreach (var (key, count) in feet[hour].OrderBy(f => f.Key.a).ThenBy(f => f.Key.b))
        {
            run += count * Vector2.Distance(net.at[key.a], net.at[key.b]);
            if (run < each || net.way[key.a] != net.way[key.b]) continue;
            run -= each;
            var way = net.way[key.a];
            if (way.kind is GiantWay.Door or GiantWay.Quay) continue;
            bool back = U(9302) < 0.5f;
            Vector2 a = net.at[back ? key.b : key.a], b = net.at[back ? key.a : key.b];
            float turn = Mathf.Atan2(b.x - a.x, b.y - a.y) * Mathf.Rad2Deg;
            var at = Off(Vector2.Lerp(a, b, U(9303)), turn, (back ? -1f : 1f) * way.half * (0.2f + 0.5f * U(9304)), 0f);
            Put(at, turn, U(9305) < (hour == GiantHour.Dusk ? 0.15f : 0.4f) ? GiantPose.Carry : GiantPose.Walk, U(9306) < 0.15f, 0.02f, 0.8f);
            if (U(9307) < 0.35f) Put(Off(at, turn, 0.75f, -0.15f), turn, GiantPose.Walk, U(9308) < 0.4f, 0.02f, 0.5f);
        }
        return all;
    }

    static (float x, float z, float up, float way, GiantPose pose, bool child)[] Doing(string type, GiantHour hour)
    {
        bool dusk = hour == GiantHour.Dusk, noon = hour == GiantHour.Noon;
        return type switch
        {
            "a hung stall" when !dusk => new[] { (0.4f, -1f, 0f, 0f, GiantPose.Stand, false), (-0.6f, 1.25f, 0f, 170f, GiantPose.Stand, false) },
            "a hung stall" => new[] { (0.4f, -1f, 0f, 0f, GiantPose.Stand, false), (-0.8f, 1.25f, 0f, 160f, GiantPose.Stand, false), (0.3f, 1.4f, 0f, 200f, GiantPose.Carry, false) },
            "a water spout" or "a rain scale" when !dusk => new[] { (0.2f, 1.7f, 0f, 180f, GiantPose.Work, false), (1.5f, 1.9f, 0f, 220f, GiantPose.Carry, false), (-1.5f, 1.8f, 0f, 120f, GiantPose.Stand, true) },
            "an inn table" when dusk => new[] { (-0.9f, 0.62f, 0.42f, 180f, GiantPose.Sit, false), (0.5f, 0.62f, 0.42f, 180f, GiantPose.Sit, false), (0.2f, -0.62f, 0.42f, 0f, GiantPose.Sit, false), (1.9f, 0.2f, 0f, 250f, GiantPose.Stand, false) },
            "a seat" when !dusk => new[] { (0f, 0f, 0.46f, 0f, GiantPose.Sit, false) },
            "the rope walk" when !dusk => new[] { (0.4f, 2.2f, 0f, 0f, GiantPose.Work, false), (-0.8f, 13f, 0f, 0f, GiantPose.Walk, false), (0.9f, 22f, 0f, 180f, GiantPose.Work, false), (0.3f, 41.4f, 0f, 180f, GiantPose.Work, false) },
            "the scale bench" when !dusk => new[] { (-0.6f, 0.75f, 0f, 180f, GiantPose.Work, false), (0.7f, 0.75f, 0f, 180f, GiantPose.Work, false), (0f, -0.8f, 0f, 0f, GiantPose.Work, false) },
            "the boat in the yard" when !dusk => new[] { (1.7f, 0.4f, 0f, 270f, GiantPose.Work, false), (-1.8f, -1.2f, 0f, 90f, GiantPose.Work, false), (1.6f, 2.8f, 0f, 240f, GiantPose.Carry, false) },
            "the fish table" when !dusk => new[] { (-0.5f, 0.75f, 0f, 180f, GiantPose.Work, false), (0.7f, 0.75f, 0f, 180f, GiantPose.Work, false) },
            "the back's watch" => new[] { (0f, 0f, 4.12f, 180f, GiantPose.Stand, false) },
            "a play thing: swing" when noon => new[] { (0f, 0.1f, 0.62f, 0f, GiantPose.Sit, true), (0f, -1.3f, 0f, 0f, GiantPose.Stand, true) },
            "a play thing: net" when noon => new[] { (-0.7f, 0.3f, 0.75f, 40f, GiantPose.Play, true), (0.9f, -0.4f, 0.75f, 250f, GiantPose.Play, true) },
            "a play thing: slide" when noon => new[] { (0f, -0.6f, 1.5f, 0f, GiantPose.Sit, true), (1.2f, 2.6f, 0f, 200f, GiantPose.Play, true) },
            "a play thing: climb" when noon => new[] { (0.2f, 0f, 1.72f, 90f, GiantPose.Sit, true), (1.5f, 0.6f, 0f, 240f, GiantPose.Play, true) },
            "a play thing: ladder" when noon => new[] { (0f, -1.2f, 0.4f, 0f, GiantPose.Play, true), (0f, 1.1f, 0.4f, 0f, GiantPose.Play, true) },
            _ => Array.Empty<(float, float, float, float, GiantPose, bool)>(),
        };
    }
}
