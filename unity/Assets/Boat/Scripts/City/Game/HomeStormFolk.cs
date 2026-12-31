using System.Collections.Generic;
using UnityEngine;

// The home village's twenty-four through the hour before a storm and the hours after it (#1153): each one's day (HomeVillageAlive) cut where the look-out's word finds them, their deeds (HomeStormDeeds) put in its place with the ways between walked, what they take in carried home, the boats led and pushed along their own ways (HomeStormBoats), and their day taken up again when all is mended. Nobody is out while it blows but whoever waits on the landing for a boat that is not back. Late lists every deed somebody could not have reached in time: none may be.
public sealed class HomeStormDue
{
    public readonly float comes, lasts;
    public readonly bool boatOut, ruins, company;

    public HomeStormDue(float comes, float lasts, bool boatOut, bool ruins = false, bool company = false)
    {
        this.company = company;
        this.ruins = ruins;
        this.comes = comes;
        this.lasts = lasts;
        this.boatOut = boatOut;
    }

    public float Goes => comes + lasts;

    public HomeStorm At(float t) => new(t - comes, lasts);
}

public sealed class HomeStormFolk
{
    public const float Brisk = 1.9f, Laden = 1.7f, Slow = 1.25f, Runs = 2.7f, Climbs = 0.62f, Stays = 6f, Deepest = -0.95f, Worth = 15f, WaitsOn = 40f, SitsOn = 6f, SitsBy = 30f, Hastens = 1.35f;

    readonly HomeVillagePlan plan;
    readonly TownRoutes routes;
    readonly HomeStormDue due;
    readonly HomeStormBoats boats;
    public readonly List<string> late = new();

    public HomeStormFolk(HomeVillagePlan plan, TownRoutes routes, HomeStormDue due)
    {
        this.plan = plan;
        this.routes = routes;
        this.due = due;
        boats = HomeStormBoats.Of(plan);
    }

    static bool Child(int who) => HomeCast.All[who].mother >= 0;

    static bool Old(int who) => who is HomeCast.Ratasen or HomeCast.Riramu or HomeCast.Famer or HomeCast.Neth or HomeCast.Zer;

    static float PaceOf(int who, string going) => Child(who) ? Runs : Old(who) ? Slow : going == "walking" ? Brisk : Laden;

    static string GoingOf(int who, string carries) => Child(who) && carries == "walking" ? "running away" : carries;

    public static readonly IReadOnlyDictionary<int, HomeDeed> SailHouse = new Dictionary<int, HomeDeed>
    {
        [HomeCast.Ratasen] = Sits(HomeCast.Ratasen, 3.2f, -5.4f, 250f),
        [HomeCast.Sano] = Sits(HomeCast.Sano, -2.4f, -5f, 120f),
        [HomeCast.Kas] = Sits(HomeCast.Kas, 0.9f, -4.75f, 200f),
    };

    static HomeDeed Sits(int who, float u, float v, float turn) => new HomeDeed { who = who, order = HomeOrder.Wait, from = SitsBy, to = 0f, u = u, v = v, turn = turn, does = "hands in the lap", leads = true }.Sitting();

    bool SitsOut(int who) => due.company && SailHouse.ContainsKey(who);

    bool Holds(HomeDeed d) => d.order != HomeOrder.Wait || d.after || d.who != HomeCast.Niloth || due.boatOut;

    public void Ready(LivePerson one, Vector2 door)
    {
        var before = new List<HomeDeed>();
        var after = new List<HomeDeed>();
        foreach (var d in HomeStormDeeds.All)
            if (d.who == one.index && Holds(d) && !(due.ruins && d.after)) (d.after ? after : before).Add(d);
        if (SitsOut(one.index)) before.Add(SailHouse[one.index]);
        before.Sort((a, b) => b.from.CompareTo(a.from));
        after.Sort((a, b) => a.from.CompareTo(b.from));
        var day = new List<LiveStay>(one.stays);
        one.stays.Clear();
        float leaves = Leaves(day, before, one.index, door, out var from, out bool indoors);
        foreach (var s in day)
        {
            if (s.from >= leaves) break;
            one.stays.Add(s.to <= leaves ? s : HomeVillageAlive.CutAt(plan, s, leaves));
        }
        Run(one, before, d => due.comes - boats.From(d), from, leaves, indoors, door, true);
        bool waits = SitsOrWaits(one.index);
        float on = SitsOut(one.index) ? SitsOn : WaitsOn;
        if (waits) one.stays[one.stays.Count - 1].to = due.Goes + on;
        var last = waits ? Foot(one.stays[one.stays.Count - 1].post) : door;
        float free = waits ? due.Goes + on : due.Goes;
        if (due.ruins) return;
        var (stood, at, isIn) = Run(one, after, d => due.Goes + boats.From(d), last, free, !waits, door, false);
        Resume(one, day, stood, at, isIn, door);
    }

    bool SitsOrWaits(int who) => who == HomeCast.Niloth && due.boatOut || SitsOut(who);

    static Vector2 Foot(LivePost p) => HomeVillageAlive.Foot(p);

    float Leaves(List<LiveStay> day, List<HomeDeed> before, int who, Vector2 door, out Vector2 from, out bool indoors)
    {
        float start = due.comes - boats.From(before[0]), leaves = start - 2f;
        from = door;
        indoors = true;
        for (int k = 0; k < 60; k++)
        {
            var s = day.Find(x => leaves >= x.from && leaves < x.to);
            indoors = s == null;
            from = s == null ? door : HomeVillageAlive.PlaceAt(s, leaves);
            float needs = Metres(routes.Walk(from, StartOf(before[0]), true)) / PaceOf(who, "walking") + (before[0].aloft ? HomeFlameTree.LookOut / Climbs + 6f : 2f);
            if (leaves + needs <= start) break;
            leaves = Mathf.Min(leaves - 1f, start - needs);
        }
        return leaves;
    }

    static float Metres(IReadOnlyList<Vector2> line)
    {
        float sum = 0f;
        for (int i = 1; i < line.Count; i++) sum += (line[i] - line[i - 1]).magnitude;
        return sum;
    }

    Vector2 StartOf(HomeDeed d)
    {
        if (d.boat < 0) return d.aloft ? plan.site.At(HomeVillageWorks.Tree.x + 3.2f, HomeVillageWorks.Tree.y - 2.4f) : plan.site.At(d.u, d.v);
        var line = Beside(d);
        return plan.site.At(line[0].x, line[0].y);
    }

    (float at, Vector2 stood, bool indoors) Run(LivePerson one, List<HomeDeed> deeds, System.Func<HomeDeed, float> starts, Vector2 stood, float at, bool indoors, Vector2 door, bool ends)
    {
        int who = one.index;
        string carries = "walking";
        foreach (var d in deeds)
        {
            float from = starts(d);
            var place = StartOf(d);
            float climb = d.aloft ? (HomeFlameTree.LookOut + 0.9f) / Climbs : 0f;
            if (!indoors)
            {
                float home = Metres(routes.Walk(stood, door, true)) / PaceOf(who, carries), back = Metres(routes.Walk(door, place, true)) / PaceOf(who, "walking");
                if (from - at > home + back + Stays)
                {
                    at = Walks(one, stood, door, at, carries);
                    indoors = true;
                    carries = "walking";
                }
            }
            if (indoors)
            {
                stood = door;
                at = Mathf.Max(at, from - climb - 1f - Metres(routes.Walk(door, place, true)) / PaceOf(who, "walking"));
            }
            string going = d.does == "laying fronds on a roof" && !indoors ? "carrying a log" : indoors || carries == "walking" ? "walking" : carries;
            float arrives = Walks(one, stood, place, at, going, from - climb);
            if (d.aloft) arrives = Climb(one, arrives, true);
            if (arrives > from + 1f) late.Add($"{one.name}: {d.does}{(d.id == null ? "" : ", " + d.id)}, {arrives - from:0} s late");
            indoors = false;
            carries = d.carries;
            float until = from + d.Lasts;
            if (d.boat >= 0)
            {
                until = Hauls(one, d, arrives, from, out stood);
                at = until;
                continue;
            }
            var post = PostOf(d);
            one.stays.Add(new LiveStay { from = arrives, to = until, post = post });
            at = until;
            stood = Foot(post);
            if (!d.aloft) continue;
            at = Climb(one, until, false);
            stood = place;
        }
        if (indoors || !ends || deeds.Count > 0 && SitsOrWaits(who)) return (at, stood, indoors);
        return (Walks(one, stood, door, at, carries), door, true);
    }

    float Walks(LivePerson one, Vector2 from, Vector2 to, float at, string carries, float by = float.PositiveInfinity)
    {
        if ((from - to).magnitude < HomeVillageAlive.Steps) return at;
        string going = GoingOf(one.index, carries);
        IReadOnlyList<Vector2> straight = routes.Walk(from, to, true), line = HomeTerraces.Round(plan, straight);
        float pace = PaceOf(one.index, carries), left = Mathf.Max(0.5f, by - at);
        if (Metres(line) > left * pace * Hastens) line = straight;
        float needs = Metres(line) / left;
        var way = HomeVillageAlive.Way(plan, line, at, by > at ? Mathf.Clamp(needs, pace, pace * Hastens) : pace * Hastens, line == straight);
        way.going = going;
        Wades(way.path);
        one.stays.Add(way);
        return way.to;
    }

    static void Wades(Vector3[] path)
    {
        for (int i = 0; i < path.Length; i++) path[i].y = Mathf.Max(path[i].y, Deepest);
    }

    float Climb(LivePerson one, float at, bool up)
    {
        var tree = plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y);
        float ground = plan.Ground(tree);
        Vector3 P(float x, float y, float z)
        {
            var p = tree + plan.site.Side * x + plan.site.toSea * z;
            return new Vector3(p.x, y, p.y);
        }
        var foot = P(3.2f, 0f, -2.4f);
        foot.y = plan.Ground(new Vector2(foot.x, foot.z)) + HomeVillageAlive.Lifted;
        var path = new[] { foot, P(3.2f, ground + HomeFlameTree.LookOut * 0.5f, -1.95f), P(3.2f, ground + HomeFlameTree.LookOut + 0.33f, -1.5f), P(2.9f, ground + HomeFlameTree.LookOut + 0.33f, -0.2f) };
        if (!up) System.Array.Reverse(path);
        var along = new float[path.Length];
        for (int i = 1; i < along.Length; i++) along[i] = along[i - 1] + (path[i] - path[i - 1]).magnitude;
        var stay = new LiveStay { from = at, to = at + along[along.Length - 1] / Climbs, path = path, along = along, going = "climbing", backward = !up };
        one.stays.Add(stay);
        return stay.to;
    }

    static readonly Dictionary<string, string[]> besides = new()
    {
        ["hands in the lap"] = new[] { "hands in the lap", "nodding", "a hand to the ear", "shrugging", "chin in hand" },
        ["hailing"] = new[] { "hailing", "shading the eyes", "pointing the way", "beckoning" },
        ["beckoning"] = new[] { "beckoning", "hailing", "hands on the hips" },
        ["telling them no"] = new[] { "telling them no", "shrugging" },
        ["cheering"] = new[] { "cheering", "pointing up", "hopping" },
        ["hands on the hips"] = new[] { "hands on the hips", "pointing the way" },
    };

    LivePost PostOf(HomeDeed d)
    {
        var at = plan.site.At(d.u, d.v);
        float up = d.aloft ? plan.Ground(plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y)) + HomeFlameTree.LookOut + 0.33f : HomeVillageAlive.Ground(plan, at);
        if (d.aloft) at = plan.site.At(HomeVillageWorks.Tree.x + 2.9f, HomeVillageWorks.Tree.y - 0.2f);
        bool squats = d.does is "digging" or "filling a gourd" or "covering the fire";
        bool talks = besides.TryGetValue(d.does, out var acts);
        return new LivePost
        {
            at = new Vector3(at.x, up, at.y), heading = HomeVillageSite.Compass(d.turn + plan.site.Facing), posture = d.sits ? Posture.Floor : squats ? Posture.Squat : Posture.Stand, steady = talks ? 0.5f : 1f,
            acts = talks ? acts : new[] { d.does }, place = "storm " + (d.id ?? d.who + " " + d.from), speaks = due.company && SailHouse.TryGetValue(d.who, out var seat) && seat == d, roofed = due.company && SailHouse.TryGetValue(d.who, out var under) && under == d,
        };
    }

    List<Vector2> Beside(HomeDeed d)
    {
        var w = boats.Ways[d.boat];
        bool ahead = d.leads != d.after;
        float off = w.lng * 0.5f + (d.leads ? HomeStormBoats.LeadsBy : HomeStormBoats.FollowsBy);
        var line = new List<Vector2>();
        Vector2 first = (w.On(0.8f) - w.line[0]).normalized, last = (w.line[w.line.Length - 1] - w.On(w.Metres - 0.8f)).normalized;
        const int parts = 24;
        for (int k = 0; k <= parts; k++)
        {
            float m = w.Metres * k / parts + (ahead ? off : -off);
            line.Add(m < 0f ? w.line[0] + first * m : m > w.Metres ? w.line[w.line.Length - 1] + last * (m - w.Metres) : w.On(m));
        }
        if (d.after) line.Reverse();
        return line;
    }

    float Hauls(LivePerson one, HomeDeed d, float arrives, float from, out Vector2 stood)
    {
        var w = boats.Ways[d.boat];
        var line = Beside(d).ConvertAll(p => plan.site.At(p.x, p.y));
        float hauls = w.Metres / HomeStorm.Knots, turns = HomeStorm.TurnsOver;
        LivePost Stands(int at, string does)
        {
            Vector2 p = line[at], to = plan.site.At((d.after ? w.line[w.line.Length - 1] : w.line[w.line.Length - 1]).x, w.line[w.line.Length - 1].y);
            if (at == 0 && !d.after) to = plan.site.At(w.line[0].x, w.line[0].y);
            if (at > 0 && d.after) to = plan.site.At(w.line[0].x, w.line[0].y);
            return new LivePost { at = new Vector3(p.x, Mathf.Max(Deepest, HomeVillageAlive.Ground(plan, p)), p.y), heading = (to - p).normalized, posture = Posture.Stand, steady = 1f, acts = new[] { does }, place = "storm " + d.id, speaks = false };
        }
        string turning = d.leads ? "bracing" : "tying down";
        float sets = d.after ? from + turns : from;
        one.stays.Add(new LiveStay { from = arrives, to = sets, post = Stands(0, d.after ? turning : d.leads ? "listening" : "hands on the hips") });
        var way = HomeVillageAlive.Way(plan, line, sets, 1f);
        way.to = sets + hauls;
        way.going = d.does;
        Wades(way.path);
        one.stays.Add(way);
        stood = line[line.Count - 1];
        if (d.after) return way.to;
        one.stays.Add(new LiveStay { from = way.to, to = way.to + turns + Stays, post = Stands(line.Count - 1, turning) });
        return way.to + turns + Stays;
    }

    void Resume(LivePerson one, List<LiveStay> day, float at, Vector2 stood, bool indoors, Vector2 door)
    {
        foreach (var s in day)
        {
            if (s.Walks || s.to < at + Worth) continue;
            var to = Foot(s.post);
            var from = indoors ? door : stood;
            float needs = Metres(routes.Walk(from, to, true)) / HomeVillageAlive.Ambles, sets = Mathf.Max(at, s.from - needs);
            if (sets + needs > s.to - Worth) continue;
            if (!indoors && sets > at + 60f)
            {
                Walks(one, stood, door, at, "walking");
                indoors = true;
                needs = Metres(routes.Walk(door, to, true)) / HomeVillageAlive.Ambles;
                sets = Mathf.Max(at, s.from - needs);
                from = door;
            }
            var way = HomeVillageAlive.Way(plan, routes.Walk(from, to, true), sets, HomeVillageAlive.Ambles);
            Wades(way.path);
            one.stays.Add(way);
            one.stays.Add(new LiveStay { from = way.to, to = s.to, post = s.post });
            int next = day.IndexOf(s) + 1;
            for (int i = next; i < day.Count; i++) one.stays.Add(day[i]);
            return;
        }
        if (!indoors) Walks(one, stood, door, at, "walking");
    }
}
