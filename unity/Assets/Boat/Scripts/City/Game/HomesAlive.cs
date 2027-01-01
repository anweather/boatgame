using System.Collections.Generic;
using UnityEngine;

// A farmstead, a hamlet or a small village alive for a day (behind -island-homes): its people (HomesCast) at the places the study gives them (HomesFolk.Rows) from first light until they go in and are abed, walking between by the ways (HomesWalks): at the well and the peat early, at their work by day, another work after noon, round the fire at dusk, a child in before the grown. It is worked out from the world's seed and the game's clock alone, so every player sees the same. It is also told how far off the nearest boat is (Boat): from HailsFrom of the landing the children run down, a grown one comes behind them with a hand up; they stay while she lands and Stays longer, or until she has gone, and go back to what the hour asks; not again until a boat has been FarOff, and not for one that lies there when the day begins. Where the landing is so far that they would come after WaitsMost, nobody sets out (TooFar), and nobody takes up work in the evening they could not be home from. The times of it are taken to the whole Beat, so two players' boats a moment apart give the same. Once a visit the grown one who came down says what the place knows (Hears, HomesTalk).
public sealed class HomesAlive : LiveVillage
{
    public const float Ambles = 1.15f, Runs = 2.45f, Hastes = 1.75f, Lifted = 0.03f, StepLong = 0.8f, HailsFrom = 300f, Lands = 45f, FarOff = 420f, Stays = 40f, WaitsMost = 420f, Beat = 3f, Hearing = 6f, TellsFor = 9f, Settled = 3f, AskedEvery = 12f, Asks = 5f;
    public const float Wakes = 5.3f, Works = 8f, Dusks = 17f, ChildrenIn = 19.8f, GrownIn = 20.7f, LatestHome = 0.6f, DownWithin = 380f;
    static readonly float[] looks = { 6.5f, 10f, 14f, 18.9f };

    public readonly HomesLaid laid;
    public readonly Vector2 at;
    public readonly HomesReason reason;
    public readonly List<int> greeters = new();
    readonly HomesWalks walks;
    readonly List<LiveStay>[] days;
    readonly int day;
    readonly List<HomesCast.One> cast;
    IReadOnlyDictionary<int, HomeBed> beds = new Dictionary<int, HomeBed>();
    bool cool;
    readonly LivePost[] meets;
    readonly List<HomesHouse> homes = new();
    float from = float.NaN, until = float.NaN;
    bool landed, waiting, told, looked;

    public int Teller { get; } = -1;

    public bool TooFar { get; private set; }

    public bool Greets => !float.IsNaN(from);

    public HomesAlive(HomesLaid laid, Vector2 at, PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, float secondsAnHour, HomesWalks walks = null, int day = 0)
    {
        this.day = day;
        this.laid = laid;
        this.at = at;
        this.secondsAnHour = secondsAnHour;
        this.walks = walks ?? new HomesWalks(laid);
        reason = HomesReason.Of(laid);
        middle = laid.middle + at;
        cast = HomesCast.Of(laid, rows);
        var wear = new List<bool>();
        foreach (var c in cast) wear.Add(c.hat);
        hats = wear;
        var phases = new Dictionary<int, HomesOne>[looks.Length];
        for (int k = 0; k < looks.Length; k++)
        {
            phases[k] = new Dictionary<int, HomesOne>();
            foreach (var r in HomesFolk.Rows(laid, looks[k], false)) phases[k][r.who] = r;
        }
        var people = new List<LivePerson>();
        days = new List<LiveStay>[cast.Count];
        meets = new LivePost[cast.Count];
        foreach (var c in cast)
        {
            var one = new LivePerson { index = c.index, name = $"{c.home.lot.called}, {c.index}", row = c.row, frame = frames[c.row.model] };
            days[c.index] = Day(c, phases);
            homes.Add(c.home);
            one.stays.AddRange(days[c.index]);
            people.Add(one);
        }
        foreach (var r in HomesFolk.Rows(laid, looks[1], true))
        {
            if (r.what != HomesFolk.Landing) continue;
            meets[r.who] = Post(r, "landing");
            greeters.Add(r.who);
            if (r.age == 0) Teller = r.who;
        }
        life = new VillageLife(laid.home.Seed, people);
    }

    public override WayGround WaysGround()
    {
        var lines = new List<(Vector2[] line, float half)>();
        foreach (var (line, half) in laid.ways) lines.Add((System.Array.ConvertAll(line, p => p + at), half));
        foreach (var h in laid.houses) lines.Add((new[] { h.Door(laid.hand) + h.front * 0.6f + at, h.Door(laid.hand) + h.front * 2.4f + at }, 1f));
        return TownWayGround.Of(laid.Plan(), (x, z) => laid.level(new Vector2(x, z)), lines, (x, z) => laid.level(new Vector2(x, z) - at), 0f, at);
    }

    public override IReadOnlyList<Vector2> Line(Vector2 a, Vector2 b)
    {
        if ((b - a).magnitude < 1.5f) return new[] { a, b };
        var line = new List<Vector2>(walks.Line(a - at, b - at));
        for (int k = 0; k < line.Count; k++) line[k] += at;
        return line;
    }

    public override float High(Vector2 p) => laid.level(p - at) + Lifted;

    public override Vector2 DoorOf(int who) => homes[who].Door(laid.hand) - homes[who].front * 0.3f + at;

    public override bool Walled(Vector2 p) => laid.houses.Exists(h => h.Outside(p - at) < 0.35f);

    public override IEnumerable<VillageRain.Roof> Roofs()
    {
        foreach (var (recipe, corner, turn) in laid.Plan().pieces)
            foreach (var c in recipe.canopies) yield return new VillageRain.Roof(corner + new Vector3(at.x, 0f, at.y) + Quaternion.Euler(0f, turn, 0f) * c.at, c.reach * HomeVillageRoofs.Drier);
    }

    public override VillageWatch FogWatch => Teller < 0 ? null : new VillageWatch { who = new[] { Teller }, at = Before(meets[Teller]) + at, heading = meets[Teller].heading };

    public override void WeatherLaid()
    {
        for (int i = 0; i < days.Length; i++) days[i] = new List<LiveStay>(life.people[i].stays);
    }

    public IReadOnlyDictionary<int, HomeBed> Beds => beds;

    public int UpLate => laid.home.kind switch { HomesKind.Farmstead => 0, HomesKind.Hamlet => 2, _ => 3 };

    public override void NightLaid()
    {
        bool wet = WetEvening;
        int seed = laid.home.Seed;
        cool = wet || Nights.Cool(seed, day);
        if (!wet) Nights.StayUp(life.people, life.people.FindAll(p => cast[p.index].age >= 0 && p.stays.Count > 1 && p.stays[^2].post is { circle: HomesFolk.Fire or HomesFolk.Bench }).ConvertAll(p => p.index), UpLate, seed, day, secondsAnHour);
        WeatherLaid();
        beds = HomesNights.Beds(laid, cast, at);
        for (int i = 0; i < days.Length; i++) life.Instead(life.people[i], Slept(i, days[i]));
    }

    List<LiveStay> Slept(int who, IReadOnlyList<LiveStay> stays) => beds.TryGetValue(who, out var bed) ? Nights.With(stays, bed, Nights.Cool(laid.home.Seed, day - 1), cool, (a, b) => Way(a - at, b - at, 0f, Ambles, "walking").path, secondsAnHour) : new List<LiveStay>(stays);

    Vector3 Put(Vector2 p, float up) => new(p.x + at.x, up, p.y + at.y);

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    float Local(Vector2 p) => laid.level(p) + Lifted;

    LivePost Post(HomesOne r, string where)
    {
        var (posture, seat, circle, steady, acts) = Does(r);
        var way = r.faces - new Vector2(r.at.at.x, r.at.at.z);
        return new LivePost { at = Put(new Vector2(r.at.at.x, r.at.at.z), posture == Posture.Seat ? r.at.at.y - PersonActing.SeatHigh : r.at.at.y), heading = way.sqrMagnitude < 0.01f ? Vector2.up : way.normalized, posture = posture, seat = seat, circle = circle, steady = steady, acts = acts, place = $"{r.what} {where}", speaks = circle != null };
    }

    static (Posture posture, float seat, string circle, float steady, string[] acts) Does(HomesOne r)
    {
        const float high = PersonActing.SeatHigh;
        (Posture, float, string, float, string[]) As(Posture p, string circle, float steady, params string[] acts) => (p, high, circle, steady, acts);
        switch (r.what)
        {
            case HomesFolk.Landing: return r.age < 0 ? As(Posture.Stand, null, 0.3f, "hailing", "cheering", "clapping", "hopping") : As(Posture.Stand, null, 0.6f, "hailing", "shading the eyes", "beckoning");
            case HomesFolk.Bench: return r.age > 0 ? As(Posture.Seat, HomesFolk.Bench, 0.6f, "twisting cord", "hands in the lap", "nodding", "dozing") : As(Posture.Seat, HomesFolk.Bench, 0f, "drinking", "eating", "elbows on the knees", "whittling");
            case HomesFolk.Fire: return r.age < 0 ? As(Posture.Floor, HomesFolk.Fire, 0f, "eating", "leaning back", "clapping", "hands on the knees") : As(Posture.Stand, HomesFolk.Fire, 0f, "warming the hands", "drinking", "nodding");
            case HomesFolk.Goose: return As(Posture.Stand, null, 0f, "clapping", "hopping", "listening");
            case HomesFolk.Play: return r.at.pose == PlacePose.Play ? As(Posture.Stand, HomesFolk.Play, 0f, "hopping", "skipping a stone", "clapping") : As(Posture.Squat, HomesFolk.Play, 0.5f, "playing with a canoe", "digging", "hands on the knees");
            case "the well": return r.at.pose == PlacePose.Carry ? As(Posture.Stand, null, 0.6f, "a jar on the head", "hands on the hips") : As(Posture.Squat, null, 0.7f, "filling a gourd", "rubbing the hands");
            case "a boat": return As(Posture.Stand, null, 0.7f, "scraping a hull", "hammering", "hands on the hips");
            case "a boat being made": return As(Posture.Stand, null, 0.75f, "hammering", "scraping a hull", "hands on the hips");
            case "hides": return As(Posture.Stand, null, 0.7f, "scraping a hull", "hands on the hips");
            case "nets": return As(Posture.Floor, null, 0.8f, "twisting cord", "hands on the knees");
            case "a fish rack": return As(Posture.Stand, null, 0.8f, "hanging fish", "hands on the hips");
            case "a kelp rack" or "a drying line": return As(Posture.Stand, null, 0.75f, "hanging mats", "hands on the hips");
            case "a peat stack" or HomesFolk.Bed: return As(Posture.Squat, null, 0.75f, "digging", "hands on the knees", "rubbing the hands");
            case "the stall": return As(Posture.Stand, null, 0.3f, "hands on the hips", "shading the eyes", "a cup in the hand");
            case HomesFolk.Door: return r.at.pose == PlacePose.Work ? As(Posture.Stand, null, 0.8f, "sweeping", "hands on the hips") : As(Posture.Stand, null, 0f, "hands on the hips", "shading the eyes", "drinking");
            default: return As(Posture.Stand, null, 0.3f, "hands on the hips", "listening", "shading the eyes");
        }
    }

    static string Going(HomesOne r, bool after) => after || r.age < 0 ? "walking" : r.what switch { "the well" => "a jar on the head, going", "a peat stack" => "carrying a basket", "a boat being made" => "carrying a log", _ => "walking" };

    const float LeavesTheGround = 0.2f;
    const int Finest = 3;

    void OnTheGround(List<Vector3> path, Vector3 to, int finer)
    {
        var from = path[path.Count - 1];
        var half = Flat(from + to) * 0.5f - at;
        if (finer > 0 && Put(half, Local(half)) is var middle && Mathf.Abs(middle.y - (from.y + to.y) * 0.5f) > LeavesTheGround)
        {
            OnTheGround(path, middle, finer - 1);
            OnTheGround(path, to, finer - 1);
        }
        else path.Add(to);
    }

    LiveStay Along(IReadOnlyList<Vector2> line, float begins, float pace, string going)
    {
        var path = new List<Vector3> { Put(line[0], Local(line[0])) };
        for (int i = 1; i < line.Count; i++)
        {
            int parts = Mathf.Max(1, Mathf.CeilToInt((line[i] - line[i - 1]).magnitude / StepLong));
            for (int k = 1; k <= parts; k++)
            {
                var p = Vector2.Lerp(line[i - 1], line[i], (float)k / parts);
                OnTheGround(path, Put(p, Local(p)), Finest);
            }
        }
        var along = new float[path.Count];
        for (int i = 1; i < along.Length; i++) along[i] = along[i - 1] + (Flat(path[i]) - Flat(path[i - 1])).magnitude;
        return new LiveStay { from = begins, to = begins + Mathf.Max(0.5f, along[^1] / pace), path = path.ToArray(), along = along, going = going };
    }

    LiveStay Way(Vector2 a, Vector2 b, float begins, float pace, string going) => Along((b - a).magnitude < 1.5f ? new List<Vector2> { a, b } : walks.Line(a, b), begins, pace, going);

    Vector2 Before(LivePost p) => Flat(p.Approach) - at;

    List<LiveStay> Day(HomesCast.One c, Dictionary<int, HomesOne>[] phases)
    {
        var stays = new List<LiveStay>();
        var hand = laid.hand;
        Vector2 door = c.home.Door(hand) - c.home.front * 0.3f, here = door;
        float U(int k) => HomesHands.U(laid.home.Seed + c.index, k, 9983);
        float[] starts = { Wakes + (c.age < 0 ? 1.1f : 0.5f) * U(1), Works - 0.3f + 0.7f * U(2), HomesFolk.Turned - 0.4f + 0.8f * U(3), Dusks - 0.2f + 0.8f * U(4) };
        float ends = (c.age < 0 ? ChildrenIn : GrownIn) + 0.5f * U(5), free = starts[0] * secondsAnHour;
        string where = null;
        for (int k = 0; k < looks.Length; k++)
        {
            float to = (k + 1 < looks.Length ? starts[k + 1] : ends) * secondsAnHour;
            if (!phases[k].TryGetValue(c.index, out var r)) continue;
            string spot = $"{r.what} {r.at.at}";
            if (spot == where)
            {
                stays[^1].to = to;
                free = to;
                continue;
            }
            var post = Post(r, "of " + laid.key);
            var next = Before(post);
            var way = Way(here, next, free, Ambles, Going(r, false));
            if (stays.Count > 0 && Way(next, door, way.to + Settled, Ambles, "walking").to > (ends + LatestHome) * secondsAnHour)
            {
                stays[^1].to = to;
                free = to;
                continue;
            }
            where = spot;
            stays.Add(way);
            stays.Add(new LiveStay { from = way.to, to = Mathf.Max(way.to + Settled, to), post = post });
            free = stays[^1].to;
            here = next;
        }
        if (stays.Count == 0) return stays;
        float back = Way(here, door, free, Ambles, "walking").to - free, late = free + back - (ends + LatestHome) * secondsAnHour;
        if (late > 0f)
        {
            stays[^1].to = Mathf.Max(stays[^1].from + Settled, stays[^1].to - late);
            free = stays[^1].to;
        }
        stays.Add(Way(here, door, free, Ambles, "walking"));
        return stays;
    }

    public static float Told(float seconds) => Mathf.Ceil(seconds / Beat) * Beat;

    public bool Boat(float t, float metres)
    {
        if (Greets)
        {
            float was = until;
            if (!landed && metres < Lands)
            {
                landed = true;
                until = Told(Mathf.Max(t, Latest())) + Stays;
            }
            else if (!landed && metres > FarOff) until = Mathf.Min(until, Told(t) + Beat);
            if (t > until) from = float.NaN;
            else if (until != was) Down();
            return false;
        }
        if (!looked) waiting = true;
        looked = true;
        if (metres > FarOff) waiting = told = false;
        if (waiting || metres > HailsFrom || greeters.Count == 0 || t < (Wakes + 1.2f) * secondsAnHour || t > (ChildrenIn - 0.4f) * secondsAnHour) return false;
        waiting = true;
        landed = false;
        from = Told(t);
        until = from + WaitsMost;
        Down();
        if (Latest() <= from + WaitsMost) return true;
        foreach (int who in greeters) life.Instead(life.people[who], days[who]);
        from = float.NaN;
        TooFar = true;
        return false;
    }

    float Latest()
    {
        float last = 0f;
        foreach (int who in greeters)
            foreach (var s in life.people[who].stays)
                if (s.post == meets[who]) last = Mathf.Max(last, s.from);
        return last;
    }

    void Down()
    {
        foreach (int who in greeters) life.Instead(life.people[who], Slept(who, Down(who)));
    }

    List<LiveStay> Down(int who)
    {
        var day = days[who];
        var stays = new List<LiveStay>();
        var here = laid.middle;
        bool child = who != Teller;
        foreach (var s in day)
        {
            if (s.to <= from)
            {
                stays.Add(s);
                here = s.Walks ? Flat(s.path[^1]) - at : Before(s.post);
                continue;
            }
            if (s.from >= from) break;
            if (s.Walks)
            {
                var cut = Cut(s, from);
                here = Flat(cut.path[^1]) - at;
                stays.Add(cut);
            }
            else
            {
                here = Before(s.post);
                stays.Add(new LiveStay { from = s.from, to = from, post = s.post });
            }
            break;
        }
        var post = meets[who];
        float pace = child ? Runs : laid.road != null ? Hastes : Ambles * 1.25f;
        var down = Way(here, Before(post), from, pace, child ? "chasing" : "walking");
        if (down.to - from > DownWithin) down = Way(here, Before(post), from, Mathf.Clamp(pace * (down.to - from) / DownWithin, pace, Mathf.Max(pace, Runs)), child ? "chasing" : "walking");
        stays.Add(down);
        float leaves = Mathf.Max(until, down.to + Settled);
        stays.Add(new LiveStay { from = down.to, to = leaves, post = post });
        var last = day[^1];
        for (int k = 0; k < day.Count; k++)
        {
            var s = day[k];
            if (s.Walks) continue;
            var back = Way(Before(post), Before(s.post), leaves, Ambles, "walking");
            if (back.to > s.to - Settled) continue;
            stays.Add(back);
            stays.Add(new LiveStay { from = back.to, to = s.to, post = s.post });
            for (int j = k + 1; j < day.Count; j++) stays.Add(day[j]);
            return stays;
        }
        stays.Add(Way(Before(post), Flat(last.path[^1]) - at, leaves, Ambles, "walking"));
        return stays;
    }

    LiveStay Cut(LiveStay s, float t)
    {
        float gone = (t - s.from) * s.Pace;
        var path = new List<Vector3> { s.path[0] };
        var along = new List<float> { 0f };
        for (int i = 1; i < s.along.Length; i++)
        {
            bool whole = s.along[i] < gone;
            path.Add(whole ? s.path[i] : Vector3.Lerp(s.path[i - 1], s.path[i], (gone - s.along[i - 1]) / Mathf.Max(1e-4f, s.along[i] - s.along[i - 1])));
            along.Add(whole ? s.along[i] : Mathf.Max(gone, along[^1] + 1e-3f));
            if (!whole) break;
        }
        return new LiveStay { from = s.from, to = t, path = path.ToArray(), along = along.ToArray(), going = s.going };
    }

    public string Hears(float t, Vector3 ear)
    {
        if (told || Teller < 0 || !waiting) return null;
        var one = life.people[Teller];
        var now = life.Now(one, t);
        if (!now.seen || now.walks || now.stay.Walks || (now.at - ear).sqrMagnitude > Hearing * Hearing || now.stay.to < t + TellsFor + Settled || Greets && now.stay.post != meets[Teller]) return null;
        told = true;
        if (now.stay.post.posture == Posture.Stand) Telling(one, now.stay, t, ear, TellsFor, laid.key);
        lastSaid = t;
        return reason.said;
    }

    float lastSaid = float.NegativeInfinity;

    public bool Asked(float t, Vector3 ear)
    {
        if (Teller < 0 || t < lastSaid + AskedEvery) return false;
        var one = life.people[Teller];
        var now = life.Now(one, t);
        if (!now.seen || now.walks || now.stay.Walks || (now.at - ear).sqrMagnitude > Asks * Asks || now.stay.to < t + TellsFor + Settled) return false;
        if (now.stay.post.posture == Posture.Stand) Telling(one, now.stay, t, ear, TellsFor, laid.key);
        told = true;
        lastSaid = t;
        return true;
    }

    public bool IsDown(int who, float t) => life.Now(life.people[who], t) is { seen: true, walks: false } n && !n.stay.Walks && (n.stay.post == meets[who] || n.stay.post.acts[0] is SaysIt or Shows);

    public LiveNow TellerNow(float t) => Teller < 0 ? default : life.Now(life.people[Teller], t);
}
