using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// How the hulk landing works as a town, in plain sums (docs/design/studies/city-from-ground/quarters/hulks/town.md): its ways as one net a person walks, each home's walk to fresh water, a children's raft, the market, its work and the landing; who lives and works where; the walks everyone takes at dawn, noon and dusk, added up along the ways; how far apart the lamps stand; and from how much of the streets the flagship's mark sail or another landmark is seen over the hulls.
public sealed class HulkTown
{
    public readonly HulkLandingPlan plan;
    public readonly List<Vector2> at = new();
    public readonly List<HulkWay> on = new();
    readonly List<List<(int to, float far)>> next = new();
    readonly Dictionary<string, int> doors = new();
    const float Step = 0.75f;

    static readonly Dictionary<string, (int people, string work, string raft)> homes = new()
    {
        ["the inn"] = (2, "home", ""), ["the berth reeve's stern"] = (1, "the quay", ""), ["the lamp trimmer's hull"] = (2, "the streets", ""), ["the oar maker's hull"] = (2, "home", "child"), ["the sail patcher's hull"] = (1, "the sail loft", ""), ["the wreck finder's stern"] = (2, "the wreck", ""),
        ["the chandler's hull"] = (1, "home", ""), ["the ferrywoman's stern"] = (1, "the finger", ""), ["the figure carver's stern"] = (1, "home", ""), ["the pump mender's hull"] = (2, "the wreck", "child"), ["the lasher's hull"] = (3, "the streets", "child"), ["the net mother's stern"] = (3, "the net loft", "child"),
        ["the cooper's hull"] = (2, "the smokehouse", ""), ["the bell ringer's hull"] = (1, "the quay", ""), ["the pilot's stern"] = (2, "the finger", "child"), ["the salvage seller's hull"] = (1, "home", ""), ["the block maker's stern"] = (2, "the rope walk", "child"), ["the head pumper's hull"] = (3, "the streets", ""),
        ["the rope seller's hull"] = (1, "home", ""), ["the knot judge's stern"] = (1, "the flagship", ""), ["the wreck broker's stern"] = (2, "the flagship", ""), ["the old captain's stern"] = (1, "the flagship", ""), ["the fish hull"] = (2, "home", ""), ["the lantern maker's hull"] = (2, "the flagship", "child"), ["the hatch keeper's hull"] = (3, "the rope walk", "child"),
        ["the ferry boys' half hull"] = (3, "the finger", ""), ["the widow's half hull"] = (1, "home", ""), ["the eel woman's half hull"] = (1, "the net loft", ""), ["the twins' half hull"] = (2, "the tar boiler", "child"), ["the rag sorter's half hull"] = (2, "the sail loft", "child"), ["the old pumper's half hull"] = (1, "the net loft", ""), ["the oakum pickers' half hull"] = (2, "the tar boiler", ""), ["the crab man's half hull"] = (2, "the finger", "child"),
    };

    public static IEnumerable<string> Homes => homes.Keys;
    public static (int people, string work, string raft) Of(string home) => homes[home];
    public int People => homes.Values.Sum(h => h.people);

    public HulkTown(HulkLandingPlan plan)
    {
        this.plan = plan;
        var up = new List<float>();
        foreach (var w in plan.ways)
        {
            float length = HulkLanding.LengthOf(w.line);
            int n = Mathf.Max(1, Mathf.CeilToInt(length / Step)), first = at.Count;
            for (int k = 0; k <= n; k++)
            {
                float s = length * k / n;
                at.Add(HulkLanding.Along(w.line, s, out _));
                up.Add(HulkLandingWorks.Level(w, s));
                on.Add(w);
                next.Add(new());
                if (k > 0) Join(at.Count - 2, at.Count - 1, length / n);
            }
            if (w.kind == HulkWayKind.Door) doors[w.name[..^"'s brow".Length]] = first;
        }
        for (int i = 0; i < at.Count; i++)
            for (int j = i + 1; j < at.Count; j++)
            {
                if (on[i] == on[j] || Mathf.Abs(up[i] - up[j]) > 0.75f) continue;
                float far = Vector2.Distance(at[i], at[j]);
                if (far <= on[i].half + on[j].half + 0.3f) Join(i, j, far);
            }
    }

    void Join(int i, int j, float far)
    {
        next[i].Add((j, far));
        next[j].Add((i, far));
    }

    public int Door(string hull) => doors[hull];

    public int Nearest(Vector2 p, Func<HulkWay, bool> of) => Enumerable.Range(0, at.Count).Where(i => of(on[i])).OrderBy(i => Vector2.Distance(at[i], p)).First();

    public int Nearest(string way, Vector2 p) => Nearest(p, w => w.name == way);

    public (float[] far, int[] back) From(IEnumerable<int> starts)
    {
        var far = Enumerable.Repeat(float.PositiveInfinity, at.Count).ToArray();
        var back = Enumerable.Repeat(-1, at.Count).ToArray();
        var queue = new SortedSet<(float, int)>();
        foreach (int s in starts)
        {
            far[s] = 0f;
            queue.Add((0f, s));
        }
        while (queue.Count > 0)
        {
            var (d, i) = queue.Min;
            queue.Remove((d, i));
            foreach (var (j, step) in next[i])
            {
                if (d + step >= far[j] - 1e-5f) continue;
                queue.Remove((far[j], j));
                (far[j], back[j]) = (d + step, i);
                queue.Add((far[j], j));
            }
        }
        return (far, back);
    }

    public IEnumerable<int> Water => plan.places.Where(o => o.kind == HulkStandKind.Rain).Select(o => Nearest(o.way, o.at)).Append(Market);
    public IEnumerable<int> Rafts => plan.ways.Where(w => w.kind == HulkWayKind.Green).Select(w => Nearest(w.name, HulkLanding.Along(w.line, HulkLanding.LengthOf(w.line) * 0.5f, out _)));
    public int Market => Nearest($"{HulkLanding.Flag}'s deck", new Vector2(300f, 318f));
    public int Landing => Nearest(HulkLanding.FingerName, new Vector2(290.4f, 190f));

    public int Work(string home) => Of(home).work switch
    {
        "home" => Door(home),
        "the quay" => Nearest(HulkLanding.QuayName, new Vector2(296f, 210.6f)),
        "the finger" => Landing,
        "the streets" => Nearest(HulkLanding.RowName, new Vector2(300f, 247.7f)),
        "the wreck" => Nearest(HulkLanding.WalkName, new Vector2(253.2f, 229f)),
        "the flagship" => Market,
        var works => Door(works),
    };

    public List<(string home, float water, float raft, float market, float work, float landing)> Walks()
    {
        float[] water = From(Water).far, raft = From(Rafts).far, market = From(new[] { Market }).far, landing = From(new[] { Landing }).far;
        return Homes.Select(h => (h, water[Door(h)], raft[Door(h)], market[Door(h)], From(new[] { Work(h) }).far[Door(h)], landing[Door(h)])).ToList();
    }

    public Dictionary<(int, int), int> Flow(string when)
    {
        var walked = new Dictionary<(int, int), int>();
        void Go(int from, IEnumerable<int> to, int people)
        {
            if (people == 0) return;
            var (_, back) = From(to);
            for (int i = from; back[i] >= 0; i = back[i])
            {
                var step = i < back[i] ? (i, back[i]) : (back[i], i);
                walked[step] = walked.GetValueOrDefault(step) + people;
            }
        }
        foreach (string h in Homes)
        {
            var (people, work, raft) = Of(h);
            int door = Door(h), grown = raft == "" ? people : Mathf.Max(1, people - 1), place = Work(h);
            switch (when)
            {
                case "dawn":
                    Go(door, Water, 2);
                    if (work != "home") Go(door, new[] { place }, grown);
                    break;
                case "noon":
                    Go(place, new[] { Market }, grown);
                    if (raft != "") Go(door, Rafts, 2);
                    break;
                default:
                    if (work != "home") Go(place, new[] { door }, grown);
                    if (HulkShapes.U(door, 7, 9941) < 0.45f) Go(door, new[] { Door("the inn") }, 2);
                    break;
            }
        }
        for (int k = 0; k < (when == "noon" ? 8 : 4); k++) Go(Landing, new[] { when == "dusk" ? Door("the inn") : Market }, 2);
        return walked;
    }

    public (float farthest, float lit) Light(Func<HulkWay, bool> of, float within)
    {
        var lamps = HulkLanding.Lamps(plan).Select(l => l.at).ToList();
        var far = Enumerable.Range(0, at.Count).Where(i => of(on[i])).Select(i => lamps.Min(l => Vector2.Distance(l, at[i]))).ToList();
        return (far.Max(), far.Count(f => f <= within) / (float)far.Count);
    }

    static float TopOf(SettlementBuilding b) => b.kit switch
    {
        HulkLandingKit.HalfSunk => b.floor + 2.9f,
        HulkLandingKit.Loft => b.floor + 5.9f,
        HulkLandingKit.HighStern => b.floor + HulkLandingKit.DeckOf(b) + 2.2f,
        HulkLandingKit.Flagship => b.floor + 1.4f,
        _ => b.floor + HulkLandingKit.DeckOf(b) + 1.6f,
    };

    public static readonly (string name, Vector3 at)[] Landmarks = { ("the mark sail", new(300f, 33f, 315f)), ("the smokehouse tower", new(361.8f, 11.5f, 263f)), ("the wreck's sheer legs", new(246f, 15.5f, 232.4f)) };

    public bool Sees(Vector2 from, float up, Vector3 mark)
    {
        var to = new Vector2(mark.x, mark.z);
        float length = Vector2.Distance(from, to);
        for (float s = 0.6f; s < length - 9f; s += 0.6f)
        {
            var p = Vector2.Lerp(from, to, s / length);
            float line = Mathf.Lerp(up, mark.y, s / length);
            foreach (var b in plan.buildings)
                if (line < TopOf(b) && (b.at - p).sqrMagnitude < 900f && HulkLanding.OffPlot(b, p) < -0.4f) return false;
        }
        return true;
    }

    public (float sail, float any) Seen()
    {
        var streets = Enumerable.Range(0, at.Count).Where(i => on[i].Afloat && on[i].name != "the island causeway").Where((_, k) => k % 3 == 0).ToList();
        int sail = 0, any = 0;
        foreach (int i in streets)
        {
            float eye = on[i].up[0] + 1.6f;
            bool saw = Sees(at[i], eye, Landmarks[0].at);
            if (saw) sail++;
            if (saw || Landmarks.Skip(1).Any(m => Sees(at[i], eye, m.at))) any++;
        }
        return (sail / (float)streets.Count, any / (float)streets.Count);
    }

    public List<string> DeadEnds()
    {
        var said = new List<string>();
        foreach (var w in plan.ways.Where(w => w.Afloat))
            foreach (var end in new[] { w.line[0], w.line[^1] })
                if (!plan.ways.Any(o => o != w && o.kind != HulkWayKind.Door && HulkLanding.LengthOf(o.line) > 0f && Vector2.Distance(HulkLanding.Nearest(o.line, end, out _), end) <= o.half + 2.6f)) said.Add($"{w.name} ends at {end.x:0},{end.y:0}");
        return said;
    }
}
