using System.Collections.Generic;
using UnityEngine;

// The near village alive for a day (#1571, D61): its twelve (NearCast) at their places by the hour (NearDays), the ways between them walked, Ruma backward down the sixty metres of the rope walk and forward again, and the two gleaners poling their raft out to the reef and home; the same on every machine from the clock alone, with nothing sent. A boat that comes in by the gap is told to it (Meet): Maru leaves what is in hand and walks down to the landing, waits there while it stays near, and goes back to the day. Its twelve talk as home's do (Folk, TalkTowns.Near), the days they live handed to the talk with a reason for each place (Lived). In a shower the lid goes on the fire, the hung flax comes in and the white pans are covered, as they are every night and whenever Vaea leaves them with rain on its way (PansCovered). Everything is laid in the isle's own frame and moved to where the isle stands.
public sealed class NearVillageAlive : LiveVillage
{
    public const float Ambles = 1.15f, Backs = 0.8f, Lifted = 0.03f, RaftHigh = 0.19f, Waits = 95f, Settles = 2f, Turns = 5f, MeetsFrom = 5.6f, MeetsTo = 21.4f;
    public const string Backing = "walking";

    readonly HomeVillagePlan plan;
    readonly Vector2 at;
    readonly LivePost meets;
    readonly List<LiveStay> marusDay;
    readonly int day;
    readonly Dictionary<int, HomeBed> beds = new();
    bool cool;
    readonly Dictionary<HomePost, LivePost> posts = new();
    readonly Folk folk;
    readonly DaySky sky;
    float metFrom = float.NaN;

    public override Folk Folk => folk;

    public override int Number => NearNumber;

    public override float TalksWithin => 190f;

    public override bool WetAt(float hour) => base.WetAt(hour) || sky != null && sky.At(hour) is TalkSign.Rain or TalkSign.Storm;

    public override bool KeepsTheClock(int who) => who is NearVillageFolk.Sina or NearVillageFolk.Fetu;

    public HomeVillagePlan Plan => plan;

    public Vector2 Isle => at;

    public LivePerson Maru => life.people[NearVillageFolk.Maru];

    public NearVillageAlive(HomeVillagePlan plan, Vector2 at, PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, float secondsAnHour, int day = 0, DaySky sky = null, int world = 1, System.Func<Vector2, string> names = null)
    {
        this.day = day;
        this.sky = sky;
        this.plan = plan;
        this.at = at;
        this.secondsAnHour = secondsAnHour;
        middle = plan.site.middle + at;
        var wear = new List<bool>();
        foreach (var c in NearCast.All) wear.Add(c.hat);
        hats = wear;
        var cast = NearCast.Rows(rows);
        var people = new List<LivePerson>();
        for (int i = 0; i < NearVillageFolk.People.Length; i++)
        {
            var one = new LivePerson { index = i, name = NearVillageFolk.People[i].name, row = cast[i], frame = frames[cast[i].model] };
            one.stays.AddRange(Day(i));
            people.Add(one);
        }
        life = new VillageLife(plan.site.seed, people);
        meets = Live(NearDays.Meets);
        marusDay = new List<LiveStay>(Maru.stays);
        var town = TalkTowns.Near(plan, at);
        TalkTowns.Sea(town, world, names);
        folk = new Folk(town);
        var days = folk.people.ConvertAll(Lived);
        folk.lived = p => days[p.index];
    }

    PersonDay Lived(Person p)
    {
        var lived = new PersonDay { who = p, day = day };
        var stays = life.people[p.index].stays;
        var here = DoorOf(p.index);
        void Part(float from, float to, Doing doing, string why, Vector2 place, bool walks)
        {
            if (to > from) lived.parts.Add(new DayPart { from = from, to = to, doing = walks ? Doing.Walk : doing, toward = doing, why = why, at = place, end = place });
        }
        Part(0f, HourAt(stays[0].from), Doing.Asleep, "asleep", here, false);
        for (int i = 0; i < stays.Count; i++)
        {
            var s = stays[i];
            float from = HourAt(s.from), to = HourAt(s.to);
            if (s.backward || s.rides)
            {
                Part(from, to, Doing.Work, s.backward ? "work:rope walk" : "work:reef east", here, false);
                continue;
            }
            var next = s.Walks ? stays.Find(x => !x.Walks && x.from >= s.from) : s;
            var (doing, why) = next == null ? (Doing.Home, "home") : NearTold.Why(next.post.place, HourAt(next.to));
            if (next != null) here = Foot(next.post);
            Part(from, to, doing, why, here, s.Walks);
        }
        Part(HourAt(stays[stays.Count - 1].to), 24f, Doing.Asleep, "asleep", DoorOf(p.index), false);
        return lived;
    }

    public override WayGround WaysGround()
    {
        var lines = new List<(Vector2[] line, float half)>();
        foreach (var w in plan.ways) lines.Add((System.Array.ConvertAll(w.line, p => p + at), 1f));
        return TownWayGround.Of(NearVillageMade.Settlement(plan), plan.Ground, lines, (x, z) => plan.Ground(new Vector2(x, z) - at), 0f, at);
    }

    public override IReadOnlyList<Vector2> Line(Vector2 a, Vector2 b) => (b - a).magnitude < 5f ? new[] { a, b } : HomeVillageWalks.Line(plan, a - at, b - at).ConvertAll(p => p + at);

    public override float High(Vector2 p) => plan.Ground(p - at) + Lifted;

    public override Vector2 DoorOf(int who) => plan.huts[NearVillageFolk.People[who].hut].DoorOut + at;

    public override bool Walled(Vector2 p) => plan.huts.Exists(h => h.Outside(p - at) < 0.35f);

    public override IEnumerable<VillageRain.Roof> Roofs()
    {
        foreach (var (recipe, corner, turn) in NearVillageWorks.Of(plan))
            foreach (var c in recipe.canopies) yield return new VillageRain.Roof(corner + new Vector3(at.x, 0f, at.y) + Quaternion.Euler(0f, turn, 0f) * c.at, c.reach * HomeVillageRoofs.Drier);
    }

    public override IReadOnlyList<int> LovesRain => new[] { NearVillageFolk.Keo };

    public override List<VillageTask> RainTasks => lid ??= new List<VillageTask>
    {
        new() { who = NearVillageFolk.Maru, id = HomeStorm.Fire, at = plan.site.At(0.5f, -2.1f) + at, heading = plan.site.toSea, does = "covering the fire", posture = Posture.Squat, seconds = 7f, backSeconds = 6f, backAfter = 6f },
        new() { who = NearVillageFolk.Meri, id = HomeStorm.FlaxHung, at = plan.site.At(23.6f, -6.4f) + at, heading = HomeVillageSite.Compass(90f + plan.site.Facing), does = "taking down", carries = "carrying rolled mats" },
        new() { who = NearVillageFolk.Hano, id = FarRack, at = plan.site.At(28.8f, -5.6f) + at, heading = HomeVillageSite.Compass(270f + plan.site.Facing), does = "taking down", carries = "carrying rolled mats" },
        new() { who = NearVillageFolk.Vaea, id = NearVillageWorks.WhitePans, at = plan.site.At(NearVillageMade.PansWay, -9.6f) + at, heading = HomeVillageSite.Compass(90f + plan.site.Facing), does = "hanging mats", seconds = 8f },
        new() { who = NearVillageFolk.Lise, id = LastCover, at = plan.site.At(NearVillageMade.PansWay, -12.9f) + at, heading = HomeVillageSite.Compass(90f + plan.site.Facing), does = "hanging mats", seconds = 12f },
    };

    public const string FarRack = "the flax of the far rack", LastCover = "the last cover";
    public const float PansOpenFrom = 6.3f, PansOpenTo = 17f;

    public float PansCovered(float t)
    {
        if (HourAt(t) is < PansOpenFrom or > PansOpenTo) return 1f;
        if (weather == null) return 0f;
        foreach (var s in weather.sky.rain)
            if (weather.Put(NearVillageWorks.WhitePans, s.to) <= 0f && LeftCovered(s, t)) return 1f;
        return weather.Put(NearVillageWorks.WhitePans, t);
    }

    bool LeftCovered(VillageSky.Spell rain, float t)
    {
        float left = 0f, back = float.PositiveInfinity;
        foreach (var s in life.people[NearVillageFolk.Vaea].stays)
        {
            if (s.Walks || s.post.place != "white pans") continue;
            if (s.from < rain.drops) left = Mathf.Min(s.to, rain.drops);
            else if (s.from >= rain.to) back = Mathf.Min(back, s.from);
        }
        return t >= left && t < back;
    }

    List<VillageTask> lid;

    public override VillageWatch FogWatch => new() { who = new[] { NearVillageFolk.Tovi, NearVillageFolk.Hano }, at = plan.site.At(-0.9f, 39.4f) + at, heading = plan.site.toSea };

    public override void WeatherLaid()
    {
        marusDay.Clear();
        marusDay.AddRange(Maru.stays);
    }

    public IReadOnlyDictionary<int, HomeBed> Beds => beds;

    public const int UpLate = 2;

    static bool Child(int who) => NearCast.All[who].mother >= 0;

    public override void NightLaid()
    {
        bool wet = WetEvening;
        cool = wet || Nights.Cool(plan.site.seed, day);
        if (!wet) Nights.StayUp(life.people, life.people.FindAll(p => !Child(p.index) && p.stays.Count > 1 && p.stays[^2].post is { place: "fire" }).ConvertAll(p => p.index), UpLate, plan.site.seed, day, secondsAnHour);
        WeatherLaid();
        var laid = new List<HomeBed>();
        foreach (var hut in plan.huts)
        {
            var own = new List<int>();
            for (int i = 0; i < NearVillageFolk.People.Length; i++) if (NearVillageFolk.People[i].hut == hut.index) own.Add(i);
            var here = new List<HomeBed>();
            HomeNights.Lay(plan, hut.index, Nights.Together(own, Child, Old), here);
            var ways = new HomeIndoors(plan, hut, here, plan.Ground);
            foreach (var bed in here) bed.toTheDoor = ways.ToTheDoor(bed);
            laid.AddRange(here);
        }
        var shift = new Vector3(at.x, 0f, at.y);
        foreach (var bed in laid)
        {
            bed.at += shift;
            bed.toTheDoor = bed.toTheDoor.ConvertAll(p => p + shift);
            beds[bed.who] = bed;
            life.Instead(life.people[bed.who], Slept(bed.who, life.people[bed.who].stays));
        }
    }

    List<LiveStay> Slept(int who, IReadOnlyList<LiveStay> stays) => beds.TryGetValue(who, out var bed) ? Nights.With(stays, bed, Nights.Cool(plan.site.seed, day - 1), cool, (a, b) => Way(a - at, b - at, 0f, Ambles).path, secondsAnHour) : new List<LiveStay>(stays);

    Vector3 Put(Vector2 p, float up) => new(p.x + at.x, up, p.y + at.y);

    Vector2 At(float u, float v) => plan.site.At(u, v);

    LivePost Live(HomePost h)
    {
        if (posts.TryGetValue(h, out var known)) return known;
        var p = At(h.u, h.v);
        return posts[h] = new LivePost { at = Put(p, plan.Ground(p) + h.up), heading = HomeVillageSite.Compass(h.turn + plan.site.Facing), seat = h.seat, steady = h.steady, posture = h.posture, acts = h.acts, place = h.place, circle = h.circle, speaks = !h.quiet, teller = h.teller, stool = h.stool };
    }

    static Vector2 Foot(LivePost p) => new(p.Approach.x, p.Approach.z);

    LiveStay Way(Vector2 a, Vector2 b, float from, float pace, string going = "walking")
    {
        var line = (b - a).magnitude < 5f ? new List<Vector2> { a, b } : DryShod(HomeVillageWalks.Line(plan, a, b));
        return Along(line, from, pace, going, p => plan.Ground(p) + Lifted);
    }

    public const float DryFoot = 0.12f, WadesMost = 8f;

    List<Vector2> DryShod(List<Vector2> line)
    {
        if (!line.Exists(p => plan.Ground(p) < DryFoot)) return line;
        Vector2 first = line[0], last = line[line.Count - 1];
        var dry = line.GetRange(1, line.Count - 2);
        dry.RemoveAll(p => plan.Ground(p) < DryFoot);
        dry.Insert(0, first);
        if (Landward(first) is var a && a != first) dry.Insert(1, a);
        if (Landward(last) is var b && b != last) dry.Add(b);
        dry.Add(last);
        return dry;
    }

    Vector2 Landward(Vector2 p)
    {
        for (float back = 0f; back <= WadesMost; back += 0.25f)
            if (p - plan.site.toSea * back is var q && plan.Ground(q) >= DryFoot) return q;
        return p;
    }

    LiveStay Along(IReadOnlyList<Vector2> line, float from, float pace, string going, System.Func<Vector2, float> high)
    {
        var path = new List<Vector3> { Put(line[0], high(line[0])) };
        for (int i = 1; i < line.Count; i++)
        {
            int parts = Mathf.Max(1, Mathf.CeilToInt((line[i] - line[i - 1]).magnitude / 0.8f));
            for (int k = 1; k <= parts; k++)
            {
                var p = Vector2.Lerp(line[i - 1], line[i], (float)k / parts);
                path.Add(Put(p, high(p)));
            }
        }
        var along = new float[path.Count];
        for (int i = 1; i < along.Length; i++) along[i] = along[i - 1] + new Vector2(path[i].x - path[i - 1].x, path[i].z - path[i - 1].z).magnitude;
        return new LiveStay { from = from, to = from + Mathf.Max(0.5f, along[along.Length - 1] / pace), path = path.ToArray(), along = along, going = going };
    }

    List<LiveStay> Day(int who)
    {
        var stays = new List<LiveStay>();
        var hut = plan.huts[NearVillageFolk.People[who].hut];
        var here = hut.DoorOut;
        float free = 0f;
        void To(Vector2 next, float by)
        {
            var way = Way(here, next, 0f, Ambles);
            float takes = way.to;
            way.from = stays.Count > 0 && stays[stays.Count - 1].Walks ? free : Mathf.Max(free, by - takes);
            way.to = way.from + takes;
            if (stays.Count > 0 && !stays[stays.Count - 1].Walks) stays[stays.Count - 1].to = way.from;
            stays.Add(way);
            free = way.to;
            here = next;
        }
        void Stay(NearDays.Row row)
        {
            var post = Live(row.post);
            var foot = Foot(post) - at;
            if ((foot - here).magnitude > 0.6f) To(foot, SecondsAt(row.from));
            float to = Mathf.Max(free + Settles * 2f, SecondsAt(row.to));
            here = foot;
            stays.Add(new LiveStay { from = free, to = to, post = post });
            free = to;
        }
        var things = new List<(float hour, System.Action does)>();
        foreach (var row in NearDays.All)
            if (row.post.who == who) things.Add((row.from, () => Stay(row)));
        if (who == NearVillageFolk.Ruma)
            foreach (var (from, to) in NearDays.RopeHours) things.Add((from, () => Rope(from, to)));
        void Rope(float from, float to)
        {
            Vector2 wheel = At(NearVillageMade.WalkTo - 3f, NearVillageMade.WalkV), far = At(NearVillageMade.WalkFrom + 1.5f, NearVillageMade.WalkV);
            To(wheel, SecondsAt(from));
            while (true)
            {
                var back = Along(new[] { wheel, far }, free, Backs, Backing, p => plan.Ground(p) + Lifted);
                back.backward = true;
                var home = Along(new[] { far, wheel }, back.to, Ambles, "walking", p => plan.Ground(p) + Lifted);
                if (stays.Count > 2 && home.to > SecondsAt(to)) return;
                stays.Add(back);
                stays.Add(home);
                free = home.to;
            }
        }
        if (who is NearVillageFolk.Sina or NearVillageFolk.Fetu)
            foreach (var c in NearDays.Crossings)
                if (who == NearVillageFolk.Sina ? c.sina : c.fetu) things.Add((c.leaves, () => Rides(c)));
        void Rides(NearDays.Crossing c)
        {
            var sits = who == NearVillageFolk.Sina ? new Vector2(0.45f, 0f) : new Vector2(-0.45f, 0f);
            Vector2 a = At(c.a.x + sits.x, c.a.y), b = At(c.b.x + sits.x, c.b.y);
            float leaves = SecondsAt(c.leaves);
            if (stays.Count == 0 || !stays[stays.Count - 1].rides) To(a, leaves);
            if (leaves > free) stays.Add(Standing(a, free, leaves));
            var ride = Along(new[] { a, b }, leaves, NearDays.Poled, "listening, standing", _ => RaftHigh);
            ride.rides = true;
            stays.Add(ride);
            free = ride.to;
            here = b;
        }
        LiveStay Standing(Vector2 on, float from, float to) => new()
        {
            from = from, to = to, path = new[] { Put(on, RaftHigh), Put(on + plan.site.toSea * 0.02f, RaftHigh) }, along = new[] { 0f, 0.02f }, going = "listening, standing", rides = true,
        };
        things.Sort((a, b) => a.hour.CompareTo(b.hour));
        foreach (var (_, does) in things) does();
        To(hut.DoorOut, free);
        return stays;
    }

    public (Vector3 at, float turn) RaftAt(float t)
    {
        var where = NearDays.Beached;
        float turn = Heading(NearDays.Crossings[0]);
        foreach (var c in NearDays.Crossings)
        {
            float gone = t - SecondsAt(c.leaves);
            if (gone <= -Turns) break;
            turn = Mathf.LerpAngle(turn, Heading(c), Mathf.Clamp01(gone / Turns + 1f));
            if (gone <= 0f) break;
            where = Vector2.Lerp(c.a, c.b, gone * NearDays.Poled / (c.b - c.a).magnitude);
        }
        return (Put(At(where.x, where.y), 0f), turn + plan.site.Facing);
    }

    static float Heading(NearDays.Crossing c) => Mathf.Atan2(c.b.x - c.a.x, c.b.y - c.a.y) * Mathf.Rad2Deg;

    public bool Meeting(float t) => !float.IsNaN(metFrom) && Maru.StayAt(t) is { } s && (s.post == meets || s.from <= metFrom + 0.01f);

    public bool Meet(float t)
    {
        if (t < SecondsAt(MeetsFrom) || t > SecondsAt(MeetsTo)) return false;
        float from = Meeting(t) ? metFrom : t;
        var stood = marusDay.Find(s => from >= s.from && from < s.to);
        if (stood == null) return false;
        metFrom = from;
        var now = stood.Walks ? OnTheWay(stood, from) : Foot(stood.post) - at;
        var stays = new List<LiveStay>();
        foreach (var s in marusDay)
            if (s.to <= from) stays.Add(s);
        if (stood.Walks) stays.Add(Cut(stood, from));
        else stays.Add(new LiveStay { from = stood.from, to = from, post = stood.post });
        var down = Way(now, Foot(meets) - at, from, Ambles);
        stays.Add(down);
        float until = Mathf.Max(down.to, t) + Waits;
        stays.Add(new LiveStay { from = down.to, to = until, post = meets });
        foreach (var s in marusDay)
        {
            if (s.Walks || s.to <= until + Settles) continue;
            var back = Way(Foot(meets) - at, Foot(s.post) - at, 0f, Ambles);
            float leaves = Mathf.Max(until, s.from - back.to);
            if (leaves + back.to > s.to - Settles) continue;
            stays[stays.Count - 1].to = leaves;
            back.from = leaves;
            back.to += leaves;
            stays.Add(back);
            stays.Add(new LiveStay { from = back.to, to = s.to, post = s.post });
            foreach (var later in marusDay)
                if (later.from >= s.to - 0.01f) stays.Add(later);
            life.Instead(Maru, Slept(NearVillageFolk.Maru, stays));
            return true;
        }
        var home = Way(Foot(meets) - at, plan.huts[NearVillageFolk.People[NearVillageFolk.Maru].hut].DoorOut, until, Ambles);
        stays.Add(home);
        life.Instead(Maru, Slept(NearVillageFolk.Maru, stays));
        return true;
    }

    Vector2 OnTheWay(LiveStay s, float t)
    {
        float gone = (t - s.from) * s.Pace;
        for (int i = 1; i < s.along.Length; i++)
            if (s.along[i] >= gone)
            {
                var p = Vector3.Lerp(s.path[i - 1], s.path[i], (gone - s.along[i - 1]) / Mathf.Max(1e-4f, s.along[i] - s.along[i - 1]));
                return new Vector2(p.x, p.z) - at;
            }
        return new Vector2(s.path[s.path.Length - 1].x, s.path[s.path.Length - 1].z) - at;
    }

    LiveStay Cut(LiveStay s, float t)
    {
        float gone = (t - s.from) * s.Pace;
        var path = new List<Vector3>();
        var along = new List<float>();
        for (int i = 0; i < s.along.Length && s.along[i] < gone; i++)
        {
            path.Add(s.path[i]);
            along.Add(s.along[i]);
        }
        if (path.Count == 0)
        {
            path.Add(s.path[0]);
            along.Add(0f);
        }
        var end = OnTheWay(s, t);
        path.Add(Put(end, plan.Ground(end) + Lifted));
        along.Add(Mathf.Max(gone, along[along.Count - 1] + 1e-3f));
        return new LiveStay { from = s.from, to = t, path = path.ToArray(), along = along.ToArray(), going = s.going };
    }

    public const float TellsFor = 9f, AskedEvery = 12f, Asks = 5f, Unasked = 6f;
    float lastSaid = float.NegativeInfinity;

    public bool TellsAt(float t) => t < lastSaid + TellsFor;

    public int Telling(float t, Vector3 ear, bool asked)
    {
        if (t < lastSaid + AskedEvery) return -1;
        LivePerson best = null;
        float least = asked ? Asks : Unasked;
        foreach (var p in life.people)
        {
            if (!asked && p != Maru) continue;
            var n = life.Now(p, t);
            float far = (n.at - ear).magnitude;
            if (!n.seen || n.walks || n.stay.Walks || n.stay.post.posture != Posture.Stand || far > least || n.stay.to < t + TellsFor + Settles) continue;
            least = far;
            best = p;
        }
        if (best == null || !asked && !Meeting(t)) return -1;
        Telling(best, life.Now(best, t).stay, t, ear, TellsFor, "the near village");
        lastSaid = t;
        return best.index;
    }

    public const float HandedWithin = 2.8f;

    public bool Takes(int who, float t, Vector3 thing)
    {
        var n = life.Now(life.people[who], t);
        return n.seen && !n.walks && Awake(who, t) && (n.at + Vector3.up - thing).magnitude < HandedWithin;
    }

    public void Answers(int who, float t, Vector3 ear)
    {
        lastSaid = t;
        var one = life.people[who];
        var stay = life.Now(one, t).stay;
        if (stay.Walks || stay.post.posture != Posture.Stand || stay.to < t + TellsFor + Settles) return;
        shore = null;
        Telling(one, stay, t, ear, TellsFor, "what was brought");
    }

    public const float GapHalf = NearIsleFinds.GapHalf + 4f, ComesFrom = 175f, StaysWithin = 34f;

    public bool ComesIn(Vector2 boat)
    {
        var l = plan.site.Local(boat - at);
        return l.y > 45f && l.y < ComesFrom && Mathf.Abs(l.x) < Mathf.Max(GapHalf, 40f) || (l - new Vector2(0f, 42f)).magnitude < StaysWithin;
    }
}
