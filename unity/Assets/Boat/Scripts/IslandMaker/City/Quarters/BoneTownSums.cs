using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How the bone quarter works as a town: the shortest walk between two places along its ways (Walk, in metres), what every home needs within a walk (water, a children's green, the market, its work, the landing), where everybody goes at dawn, noon and dusk and how many pass each stretch of each way (Flow), how much of the ways lies in reach of a lamp (Lit) and from how much of them a landmark is seen to steer by (Seen).
public enum BoneHour { Dawn, Noon, Dusk }

public static class BoneTownSums
{
    sealed class Net
    {
        public readonly List<Vector2> at = new();
        public readonly List<BoneWay> of = new();
        public readonly List<List<(int to, float far)>> next = new();

        public int Add(Vector2 p, BoneWay way)
        {
            at.Add(p);
            of.Add(way);
            next.Add(new List<(int, float)>());
            return at.Count - 1;
        }

        public void Join(int a, int b)
        {
            float d = Vector2.Distance(at[a], at[b]);
            next[a].Add((b, d));
            next[b].Add((a, d));
        }
    }

    static readonly Lazy<Net> net = new(() =>
    {
        var n = new Net();
        foreach (var w in BoneLandingWays.All)
        {
            int was = -1;
            for (float s = 0f; s <= w.Length + 0.74f; s += 1.5f)
            {
                int i = n.Add(w.At(Mathf.Min(s, w.Length), out _, out _), w);
                if (was >= 0) n.Join(was, i);
                was = i;
            }
        }
        int ways = n.at.Count;
        foreach (var l in BoneLandingWays.Levels)
        {
            int c = n.Add(l.at, null);
            for (int i = 0; i < ways; i++) if (l.Outside(n.at[i]) < 0.6f) n.Join(c, i);
        }
        for (int i = 0; i < ways; i++)
            for (int j = i + 1; j < ways; j++)
                if (n.of[i] != n.of[j] && Vector2.Distance(n.at[i], n.at[j]) < Mathf.Min(n.of[i].half + n.of[j].half, 2.6f) + 0.5f) n.Join(i, j);
        return n;
    });

    static int Nearest(Vector2 p) => Enumerable.Range(0, net.Value.at.Count).OrderBy(i => (net.Value.at[i] - p).sqrMagnitude).First();

    static (float far, List<int> line) Way(Vector2 a, Vector2 b)
    {
        var n = net.Value;
        int from = Nearest(a), to = Nearest(b);
        var far = Enumerable.Repeat(float.MaxValue, n.at.Count).ToArray();
        var was = Enumerable.Repeat(-1, n.at.Count).ToArray();
        var open = new SortedSet<(float, int)> { (0f, from) };
        far[from] = 0f;
        while (open.Count > 0)
        {
            var (d, i) = open.Min;
            open.Remove(open.Min);
            if (i == to) break;
            foreach (var (j, l) in n.next[i])
            {
                if (d + l >= far[j]) continue;
                open.Remove((far[j], j));
                far[j] = d + l;
                was[j] = i;
                open.Add((far[j], j));
            }
        }
        var line = new List<int>();
        for (int i = to; i >= 0; i = was[i]) line.Add(i);
        return (far[to] + Vector2.Distance(n.at[from], a) + Vector2.Distance(n.at[to], b), line);
    }

    public static float Walk(Vector2 a, Vector2 b) => Way(a, b).far;

    public static readonly Vector2 Landing = new(230f, 279f), FishLanding = new(170f, 274f), Boiling = new(151f, 274.5f), Store = new(179.5f, 267f), Beach = new(300f, 270f), Hall = new(222f, 112f), Inn = new(236f, 254.6f);

    public static readonly Vector2[] Greens = { BoneLandingWays.NewaGreen.at, BoneLandingWays.Green.at };

    public static Vector2 WorkOf(BoneHouse h) => h.trade switch
    {
        "whaler" or "try-boiler" or "baleen splitter" => Boiling,
        "rib-setter" or "rib carrier" => Store,
        "fisher" or "crab catcher" or "eel catcher" or "diver" => FishLanding,
        "kelp-cutter" or "kelp-layers" or "kelp raker" or "net mender" or "boat menders" => Beach,
        "pilot" or "quay-keeper" => Landing,
        "listener" or "lamp trimmers" or "lamp-master" or "count-keeper" or "tally-scratcher" or "bell ringer" => Hall,
        _ => h.Door,
    };

    static Vector2 Closest(Vector2 from, IEnumerable<Vector2> some) => some.OrderBy(s => Walk(from, s)).First();

    public readonly struct Needs
    {
        public readonly BoneHouse house;
        public readonly BoneHome home;
        public readonly float water, green, market, work, landing;

        public Needs(BoneHouse h)
        {
            house = h;
            home = BoneHomes.Of(h.name);
            var at = h.Door + h.Front * 0.6f;
            water = BoneTownWorks.Water.Min(w => Walk(at, w));
            green = Greens.Min(g => Walk(at, g));
            market = Walk(at, BoneLandingWays.MarketPlace.at);
            work = Vector2.Distance(WorkOf(h), h.Door) < 0.1f ? 0f : Walk(at, WorkOf(h));
            landing = Walk(at, Landing);
        }
    }

    static readonly Lazy<Needs[]> homes = new(() => BoneLanding.Houses.Where(h => h.lived).Select(h => new Needs(h)).ToArray());

    public static Needs[] Homes => homes.Value;

    public static List<(Vector2 a, Vector2 b, BoneWay way, int people)> Flow(BoneHour hour)
    {
        var n = net.Value;
        var passed = new Dictionary<(int, int), int>();
        void Go(Vector2 a, Vector2 b, int people)
        {
            if (people <= 0) return;
            var line = Way(a, b).line;
            for (int i = 1; i < line.Count; i++)
            {
                var key = (Mathf.Min(line[i], line[i - 1]), Mathf.Max(line[i], line[i - 1]));
                passed[key] = (passed.TryGetValue(key, out int was) ? was : 0) + people;
            }
        }
        foreach (var h in BoneLanding.Houses.Where(h => h.lived))
        {
            var home = BoneHomes.Of(h.name);
            var door = h.Door + h.Front * 0.6f;
            bool away = Vector2.Distance(WorkOf(h), h.Door) > 0.1f;
            switch (hour)
            {
                case BoneHour.Dawn:
                    Go(door, Closest(door, BoneTownWorks.Water), 1);
                    if (away) Go(door, WorkOf(h), home.grown);
                    break;
                case BoneHour.Noon:
                    Go(door, Closest(door, Greens), home.children);
                    Go(away ? WorkOf(h) : door, BoneLandingWays.MarketPlace.at, 1);
                    break;
                default:
                    if (away) Go(WorkOf(h), door, 1);
                    if (h.Seed % 4 != 0) Go(door, Hall, home.grown);
                    else Go(door, Inn, 1);
                    break;
            }
        }
        if (hour == BoneHour.Noon)
        {
            Go(FishLanding, BoneLandingWays.MarketPlace.at, 6);
            Go(Boiling, Landing, 6);
            Go(Beach, Landing, 3);
            Go(Landing, BoneLandingWays.MarketPlace.at, 12);
        }
        return passed.Select(p => (n.at[p.Key.Item1], n.at[p.Key.Item2], n.of[p.Key.Item1] ?? n.of[p.Key.Item2], p.Value)).ToList();
    }

    public static int Busiest(BoneHour hour, string way)
    {
        var on = Flow(hour).Where(f => f.way != null && f.way.name == way).ToList();
        return on.Count == 0 ? 0 : on.Max(f => f.people);
    }

    public static List<Vector3> Lamps(SettlementPlan plan)
    {
        var at = new List<Vector3>();
        void Of(KitRecipe r, Vector3 corner, float turn)
        {
            foreach (var g in r.glows)
                if (g.look == CityLooks.HomeFlameHigh && g.at.z < 1f) at.Add(corner + Quaternion.Euler(0f, turn, 0f) * g.at);
        }
        foreach (var (r, corner, turn) in plan.pieces) Of(r, corner, turn);
        foreach (var b in plan.buildings.Where(b => b.kit is BoneLandingKit.RibHouse or BoneLandingKit.KelpHut)) Of(SettlementKinds.Make(b), new Vector3(CottageDress.Corner(b).x, b.floor, CottageDress.Corner(b).y), b.Turn);
        return at;
    }

    public static float Lit(SettlementPlan plan, Func<BoneWay, bool> which, float reach)
    {
        var lamps = Lamps(plan).Select(l => new Vector2(l.x, l.z)).ToList();
        int lit = 0, all = 0;
        foreach (var w in BoneLandingWays.All.Where(which))
            for (float s = 0f; s < w.Length; s += 1f, all++)
            {
                var p = w.At(s, out _, out _);
                if (lamps.Any(l => (l - p).sqrMagnitude < reach * reach)) lit++;
            }
        return lit / (float)all;
    }

    public static bool Sees(Vector3 eye, Vector3 to, string but)
    {
        float length = Vector3.Distance(eye, to);
        for (float s = 1f; s < length - 4f; s += 0.6f)
        {
            var p = Vector3.Lerp(eye, to, s / length);
            if (BoneLanding.Ground.Height(p.x, p.z) > p.y) return false;
            foreach (var h in BoneLanding.Houses)
            {
                if (h.kit == BoneLandingKit.RibHall || h.name == but) continue;
                var d = new Vector2(p.x, p.z) - h.at;
                float x = Mathf.Abs(Vector2.Dot(d, h.Across)), z = Mathf.Abs(Vector2.Dot(d, h.Front));
                if (x < h.wide * 0.5f && z < h.deep * 0.5f && p.y < BoneLanding.FloorOf(h) + h.high * Mathf.Sqrt(1f - 4f * x * x / (h.wide * h.wide))) return false;
            }
        }
        return true;
    }

    public static float Seen()
    {
        int seen = 0, all = 0;
        foreach (var w in BoneLandingWays.All)
            for (float s = 1f; s < w.Length; s += 3f, all++)
            {
                var p = w.At(s, out _, out float h);
                var eye = new Vector3(p.x, h + 1.6f, p.y);
                if (Sees(eye, new Vector3(247f, 54f, 92f), "") || Sees(eye, new Vector3(BoneLandingWays.SkullFloor.at.x, BoneLandingWays.SkullFloorAt + 14f, BoneLandingWays.SkullFloor.at.y), "the Old One's skull") || Sees(eye, new Vector3(BoneTownWorks.SeaGateX, BoneTownWorks.SeaGateHigh, BoneTownWorks.SeaGateZ), "")) seen++;
            }
        return seen / (float)all;
    }
}
