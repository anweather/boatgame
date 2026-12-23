using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How the hulk landing works as a town (docs/design/studies/city-from-ground/quarters/hulks/town/): every street, plank and deck as one network, what each hull's people walk to fresh water, a children's green, the market, their work and the landing, how many feet each way carries at dawn, noon and dusk, how much of the streets a lamp lights and how far apart the lamps are, and from how much of them the flagship's mark sail is seen past the hulls. Read off the plan and what stands on it; no seed and no roll.
public enum HulkUse { Water, Wash, Green, Garden, Works, Watch, Gate, Square, Seat }

public readonly struct HulkPlace
{
    public readonly string name;
    public readonly HulkUse use;
    public readonly Vector2 at;
    public readonly float reach;

    public HulkPlace(string name, HulkUse use, Vector2 at, float reach = 3f)
    {
        this.name = name;
        this.use = use;
        this.at = at;
        this.reach = reach;
    }
}

public enum HulkWalk { Water, Green, Market, Work, Landing }

public enum HulkHour { Dawn, Noon, Dusk }

public sealed class HulkNet
{
    const float Every = 1.4f;
    public readonly List<Vector2> at = new();
    public readonly List<float> up = new();
    public readonly List<HulkWay> way = new();
    public readonly List<List<(int to, float far)>> next = new();

    public HulkNet(HulkLandingPlan p)
    {
        foreach (var w in p.ways)
        {
            float length = HulkLanding.LengthOf(w.line);
            int parts = Mathf.Max(1, Mathf.CeilToInt(length / Every)), first = at.Count;
            for (int k = 0; k <= parts; k++)
            {
                at.Add(HulkLanding.Along(w.line, length * k / parts, out _));
                up.Add(HulkLandingWorks.Level(w, length * k / parts));
                way.Add(w);
                next.Add(new List<(int, float)>());
                if (k > 0) Join(first + k - 1, first + k);
            }
        }
        for (int a = 0; a < at.Count; a++)
            for (int b = a + 1; b < at.Count; b++)
                if (way[a] != way[b] && Mathf.Abs(up[a] - up[b]) < 0.8f && Vector2.Distance(at[a], at[b]) <= way[a].half + way[b].half + 0.35f) Join(a, b);
    }

    void Join(int a, int b)
    {
        float far = new Vector3(at[a].x - at[b].x, up[a] - up[b], at[a].y - at[b].y).magnitude;
        next[a].Add((b, far));
        next[b].Add((a, far));
    }

    public int Near(Vector2 p, Func<HulkWay, bool> of)
    {
        int best = -1;
        for (int i = 0; i < at.Count; i++)
            if (of(way[i]) && (best < 0 || Vector2.Distance(at[i], p) < Vector2.Distance(at[best], p))) best = i;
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
}

public sealed class HulkTown
{
    public readonly HulkLandingPlan plan;
    public readonly HulkNet net;
    public readonly List<(SettlementBuilding hull, HulkHousehold who, Dictionary<HulkWalk, float> walks)> homes = new();
    public readonly Dictionary<HulkHour, Dictionary<(int a, int b), float>> feet = new();
    public readonly List<Vector2> lights = new(), posts = new();
    public readonly List<string> workless = new();
    readonly Dictionary<int, (float[] far, int[] toward)> trees = new();

    public HulkTown(HulkLandingPlan plan, SettlementPlan settlement)
    {
        this.plan = plan;
        net = new HulkNet(plan);
        foreach (var b in plan.buildings)
            if (HulkHousehold.Of(b.household.name) is { } who) homes.Add((b, who, new Dictionary<HulkWalk, float>()));
        Lights(settlement);
        Walks();
        Feet();
    }

    static bool OnFoot(HulkWay w) => w.kind != HulkWayKind.Door;

    int DoorOf(SettlementBuilding b) => net.Near(HulkLanding.DoorOf(b), w => b.kit == HulkLandingKit.Flagship ? w.kind == HulkWayKind.Deck : w.name == $"{b.household.name}'s brow");

    int? Goal(string name) => name switch
    {
        "the market" => net.Near(HulkLanding.FlagAt + new Vector2(0f, 2f), w => w.kind == HulkWayKind.Deck),
        "the quay" => net.Near(new Vector2(290.4f, 195f), w => w.name == HulkLanding.FingerName),
        "the streets" => net.Near(new Vector2(295f, 247.7f), w => w.name == HulkLanding.RowName),
        "the island" => net.Near(new Vector2(327f, 452f), w => w.name == "the island causeway"),
        _ when plan.places.Exists(q => q.name == name) => net.Near(plan.places.Find(q => q.name == name).at, OnFoot),
        _ when plan.buildings.Exists(b => b.household.name == name) => DoorOf(plan.Hull(name)),
        _ => null,
    };

    (float[] far, int[] toward) Tree(int goal) => trees.TryGetValue(goal, out var t) ? t : trees[goal] = net.From(goal);

    List<int> Goals(HulkUse use) => plan.places.Where(q => q.use == use).Select(q => net.Near(q.at, OnFoot)).ToList();

    List<int> WorksOf(HulkHousehold who)
    {
        var goals = new List<int>();
        foreach (string work in who.works)
        {
            string first = work.Split('>').FirstOrDefault(w => w == HulkHousehold.Home || Goal(w) != null);
            if (first == null) workless.Add($"{who.home}: {work}");
            else if (first != HulkHousehold.Home && first != who.home) goals.Add(Goal(first).Value);
        }
        return goals;
    }

    public List<int> Waters => Goals(HulkUse.Water) is { Count: > 0 } w ? w : new List<int> { Goal("the island").Value };

    void Walks()
    {
        List<int> water = Waters, greens = Goals(HulkUse.Green);
        int market = Goal("the market").Value, landing = net.Near(new Vector2(290.4f, 207f), w => w.name == HulkLanding.FingerName);
        foreach (var (hull, who, walks) in homes)
        {
            int door = DoorOf(hull);
            walks[HulkWalk.Water] = water.Min(w => Tree(w).far[door]);
            if (greens.Count > 0) walks[HulkWalk.Green] = greens.Min(w => Tree(w).far[door]);
            walks[HulkWalk.Market] = Tree(market).far[door];
            walks[HulkWalk.Landing] = Tree(landing).far[door];
            var works = WorksOf(who);
            if (works.Count > 0) walks[HulkWalk.Work] = works.Average(w => Tree(w).far[door]);
        }
    }

    public (float median, float worst, string whose, int over, int count) Told(HulkWalk walk, float past = 100f)
    {
        var all = homes.Where(h => h.walks.ContainsKey(walk)).OrderBy(h => h.walks[walk]).ToList();
        if (all.Count == 0) return (float.NaN, float.NaN, "", 0, 0);
        return (all[all.Count / 2].walks[walk], all[^1].walks[walk], all[^1].who.home, all.Count(h => h.walks[walk] > past), all.Count);
    }

    void Feet()
    {
        foreach (HulkHour hour in Enum.GetValues(typeof(HulkHour))) feet[hour] = new Dictionary<(int, int), float>();
        void Go(HulkHour hour, int from, int to, float count)
        {
            var toward = Tree(to).toward;
            for (int i = from; i != to && toward[i] >= 0; i = toward[i])
            {
                var key = (Math.Min(i, toward[i]), Math.Max(i, toward[i]));
                feet[hour][key] = feet[hour].GetValueOrDefault(key) + count;
            }
        }
        int Nearest(List<int> goals, int from) => goals.OrderBy(g => Tree(g).far[from]).First();
        List<int> water = Waters, greens = Goals(HulkUse.Green);
        int market = Goal("the market").Value, quay = Goal("the quay").Value, inn = Goal("the inn").Value;
        foreach (var (hull, who, _) in homes)
        {
            int door = DoorOf(hull);
            var works = WorksOf(who);
            Go(HulkHour.Dawn, Nearest(water, door), door, 2f);
            foreach (int w in works) Go(HulkHour.Dawn, door, w, 1f);
            Go(HulkHour.Noon, Nearest(water, door), door, 1f);
            foreach (int w in works) Go(HulkHour.Noon, door, w, 2f);
            if (who.children > 0 && greens.Count > 0) Go(HulkHour.Noon, door, Nearest(greens, door), 2f * (who.children + 0.5f));
            Go(HulkHour.Dusk, door, market, 2f * (who.grown + 0.7f * who.children));
            Go(HulkHour.Dusk, market, inn, 0.4f * who.grown);
        }
        foreach (string from in new[] { "the tar boiler", "the smokehouse", "the net loft", "the sail loft", "the rope walk", "the breakers' float" })
        {
            if (Goal(from) is not { } g) continue;
            Go(HulkHour.Noon, g, quay, 8f);
            Go(HulkHour.Noon, g, market, 6f);
        }
    }

    public float Carried(Func<HulkWay, bool> of) => feet.Values.Sum(hour => hour.Sum(f => of(net.way[f.Key.a]) && of(net.way[f.Key.b]) ? f.Value * Vector2.Distance(net.at[f.Key.a], net.at[f.Key.b]) : 0f));

    public float Busiest(HulkWay w) => feet.Values.SelectMany(h => h).Where(f => net.way[f.Key.a] == w && net.way[f.Key.b] == w).Select(f => f.Value).DefaultIfEmpty(0f).Max();

    void Lights(SettlementPlan settlement)
    {
        void Lit(KitRecipe r, Vector3 corner, Quaternion turn, float mirror)
        {
            foreach (var g in r.glows)
            {
                if (g.look != HulkShapes.Lamp) continue;
                var at = corner + turn * (float.IsNaN(mirror) ? g.at : new Vector3(mirror - g.at.x, g.at.y, g.at.z));
                if (at.y < 6.2f) lights.Add(new Vector2(at.x, at.z));
            }
        }
        foreach (var (recipe, corner, turn) in settlement.pieces)
        {
            if (recipe.type == "a street lamp") posts.Add(new Vector2(corner.x, corner.z));
            Lit(recipe, corner, Quaternion.Euler(0f, turn, 0f), float.NaN);
        }
        foreach (var b in plan.buildings)
        {
            var s = HulkLanding.Stand(b, HulkSwell.Calm);
            Lit(HulkLandingKit.Make(b), s.corner, s.turn, b.mirrored ? b.wide : float.NaN);
        }
    }

    public (float share, float dark) Lit(Func<HulkWay, bool> of, float reach)
    {
        int all = 0, lit = 0;
        float dark = 0f;
        foreach (var w in plan.ways.Where(of))
        {
            float run = 0f;
            for (float s = 0f; s < HulkLanding.LengthOf(w.line); s += 0.5f, all++)
            {
                var p = HulkLanding.Along(w.line, s, out _);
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

    static bool Hidden(HulkLandingPlan plan, Vector3 eye, Vector3 to)
    {
        float far = Vector3.Distance(eye, to);
        for (float s = 0.6f; s < far - 9f; s += 0.8f)
        {
            var q = Vector3.Lerp(eye, to, s / far);
            foreach (var b in plan.buildings)
            {
                float top = b.kit switch { HulkLandingKit.HighStern => 7f, HulkLandingKit.Broadside => 5.2f, HulkLandingKit.HalfSunk => 3.3f, HulkLandingKit.Loft => 5.8f, HulkLandingKit.Flagship => 9f, _ => 5.4f };
                if (q.y < top && HulkLanding.OffPlot(b, new Vector2(q.x, q.z)) < -0.3f) return true;
            }
        }
        return false;
    }

    public List<(Vector2 at, bool seen)> MarkSeen()
    {
        var said = new List<(Vector2, bool)>();
        foreach (var w in plan.ways.Where(w => w.Afloat))
            for (float s = 0f; s < HulkLanding.LengthOf(w.line); s += 3f)
            {
                var p = HulkLanding.Along(w.line, s, out _);
                var eye = new Vector3(p.x, HulkLandingWorks.Level(w, s) + 1.65f, p.y);
                said.Add((p, new[] { -4f, 0f, 4f }.Any(x => !Hidden(plan, eye, new Vector3(300f + x, 28f, 315f)))));
            }
        return said;
    }

    public List<string> DeadEnds()
    {
        var said = new List<string>();
        foreach (var w in plan.ways.Where(w => w.Afloat))
            foreach (var end in new[] { w.line[0], w.line[^1] })
            {
                var met = plan.ways.Where(o => o != w && SettlementSums.Nearest(o.line, end, out _) < o.half + w.half + 0.35f).ToList();
                bool worth = plan.places.Any(q => Vector2.Distance(q.at, end) < q.reach + w.half + 1.5f);
                if (!met.Any(o => o.kind != HulkWayKind.Door) && !worth) said.Add($"{w.name} at {end.x:0},{end.y:0}");
            }
        return said;
    }
}
