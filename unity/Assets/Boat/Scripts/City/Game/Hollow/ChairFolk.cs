// Everybody of the chair in the Light as living bodies (-the-chair, brief 373): who of the hollow's people is who (the old one, whoever brings them home, the child who points, the crowd), and each frame what each is seen doing, from the rules (ChairKeeping, ChairCrowd) to an act on their bones (LiveNow); and where the chair itself is drawn and what holds it. Plain sums, so a picture made with no Unity shows what the game does.
using System.Collections.Generic;
using UnityEngine;

public sealed class ChairFolk
{
    public const int Old = 0, Brings = 1, Child = 2, Seed = 373;
    public const float Eases = 0.45f, ActFor = 9f;
    static readonly string[] grown = { "hollow 9 lake hand", "hollow 3 cress grower", "hollow 5 crystal cutter", "hollow 6 mushroom grower", "hollow 8 smith", "hollow 11 keeper of the Light", "hollow 2 lake hand" }, children = { "hollow 4 child", "hollow 10 child" };
    static readonly PersonAct[] standing = Acts("talking, standing", "nodding, standing", "listening, standing", "shading the eyes, standing", "talking, standing", "listening, standing"), sitting = Acts("talking, on the ground", "hands in the lap, on the ground", "hands on the knees, on the ground"), playing = Acts("hopping", "cheering, standing", "hopping");
    static readonly PersonAct walks = PersonActs.Of("walking"), runs = PersonActs.Of("chasing"), points = PersonActs.Of("pointing the way, standing"), listens = PersonActs.Of("listening, standing");

    sealed class Seen
    {
        public PersonAct act, was;
        public float time, wasTime, share = 1f, high = HollowPlan.MarketHigh;
        public bool begun;
    }

    public readonly List<LivePerson> people = new();
    public readonly LiveNow[] now;
    public readonly ChairCrowd crowd = new();
    public readonly ChairBody old, brings;
    public readonly ChairPlaced chair = new();
    readonly Seen[] seen;
    float clock, bringsMetres;
    Vector2 bringsWas;

    static PersonAct[] Acts(params string[] names) => System.Array.ConvertAll(names, PersonActs.Of);

    public static IEnumerable<PersonAct> Every()
    {
        foreach (var some in new[] { standing, sitting, playing, new[] { walks, runs, points, listens, PersonActs.Of("hands in the lap, on a seat"), PersonActs.Of("chin in hand, on a seat") } })
            foreach (var a in some) yield return a;
    }

    public ChairFolk(PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, PersonActing acting)
    {
        void Add(string name)
        {
            PersonRow row = null;
            foreach (var r in rows.All)
                if (r.name == name) row = r;
            people.Add(new LivePerson { index = people.Count, name = name, row = row, frame = frames[row.model] });
        }
        Add("hollow 7 elder");
        Add("hollow 2 lake hand");
        foreach (var o in crowd.all) Add(o.child ? children[o.number % children.Length] : grown[o.number % grown.Length]);
        now = new LiveNow[people.Count];
        seen = new Seen[people.Count];
        for (int i = 0; i < seen.Length; i++) seen[i] = new Seen();
        old = new ChairBody(people[Old], acting, Seed);
        brings = new ChairBody(people[Brings], acting, Seed + 1);
    }

    static ChairOne? Nearest(ChairKeeping k, IReadOnlyList<ChairOne> crew)
    {
        if (k.Held(out var held)) return held;
        ChairOne? best = null;
        foreach (var o in crew)
            if (best is not { } b || o.Off(k.chair.oldX, k.chair.oldZ) < b.Off(k.chair.oldX, k.chair.oldZ)) best = o;
        if (k.neighbour.here && (best is not { } c || k.neighbour.One.Off(k.chair.oldX, k.chair.oldZ) < c.Off(k.chair.oldX, k.chair.oldZ))) best = k.neighbour.One;
        return best;
    }

    public void Step(float dt, float seconds, ChairKeeping k, IReadOnlyList<ChairOne> crew)
    {
        clock += dt;
        float minutes = HollowChair.Minutes(seconds);
        chair.Step(k, crew, dt);
        old.Step(k, Nearest(k, crew), k.Borne ? chair.at.y : High(seen[Old], new Vector3(k.chair.oldX, seen[Old].high, k.chair.oldZ), k), minutes, dt);
        now[Old] = old.live.Now;
        crowd.Step(dt, seconds, k, crew);
        for (int i = 0; i < crowd.all.Count; i++) now[Child + i] = Of(crowd.all[i], Child + i, dt, minutes, k);
        var n = k.neighbour;
        now[Brings] = default;
        if (!n.here) return;
        if ((n.at - bringsWas).magnitude > 3f) bringsWas = n.at;
        float gone = (n.at - bringsWas).magnitude;
        bringsMetres += gone;
        bringsWas = n.at;
        now[Brings] = Laid(Brings, dt, gone > 0.2f * dt ? walks : listens, new Vector3(n.at.x, n.high, n.at.y), n.yaw, bringsMetres, gone / Mathf.Max(dt, 1e-3f), gone > 0.2f * dt ? null : new Vector3(k.chair.oldX, n.high + 1.4f, k.chair.oldZ));
    }

    static float High(Seen s, Vector3 at, ChairKeeping k)
    {
        float to = k.ground(at) ?? at.y;
        return s.high = s.begun ? Mathf.Lerp(s.high, to, 0.35f) : First(s, to);
    }

    static float First(Seen s, float high)
    {
        s.begun = true;
        return high;
    }

    LiveNow Laid(int i, float dt, PersonAct act, Vector3 at, float yaw, float metres, float pace, Vector3? looks)
    {
        var s = seen[i];
        if (s.act != act && s.was == act && s.share < 1f) (s.was, s.wasTime, s.share, s.act, s.time) = (s.act, s.time, 1f - s.share, act, s.wasTime);
        else if (s.act != act) (s.was, s.wasTime, s.share, s.act, s.time) = (s.act, s.time, s.act == null ? 1f : 0f, act, 0f);
        bool goes = act == walks || act == runs;
        s.share = Mathf.Min(1f, s.share + dt / Eases);
        s.time = goes ? metres / ((act == runs ? VillageLife.RunMetres : VillageLife.StrideMetres) * people[i].frame.share) * act.seconds : s.time + dt;
        return new LiveNow { seen = true, at = at, turn = yaw * Mathf.Rad2Deg, act = act, actTime = s.time, seat = PersonActing.SeatHigh, was = s.was ?? act, wasTime = s.wasTime, wasSeat = PersonActing.SeatHigh, share = s.share, looks = looks, walks = goes, pace = pace, speaks = act.speaks };
    }

    LiveNow Of(ChairCrowd.One o, int i, float dt, float minutes, ChairKeeping k)
    {
        var s = seen[i];
        if (!o.here)
        {
            s.begun = false;
            return default;
        }
        float high = High(s, new Vector3(o.at.x, s.begun ? s.high : HollowPlan.MarketHigh, o.at.y), k);
        int turn = Mathf.FloorToInt(clock / ActFor + Seeded.Unit(o.number, 9, ChairCrowd.Salt) * 9f), pick = (int)(Seeded.Unit(o.number, turn, ChairCrowd.Salt + 1) * 97f);
        bool still = Mathf.Abs(minutes) > 20f || minutes > ChairCrowd.ToTheWallFrom;
        var act = o.does switch
        {
            ChairDoes.Walks => o.child ? runs : walks,
            ChairDoes.Points => points,
            ChairDoes.Sits => still ? sitting[1] : sitting[pick % sitting.Length],
            ChairDoes.Plays => still ? listens : playing[pick % playing.Length],
            _ => o.parts || still ? listens : standing[pick % standing.Length],
        };
        if (act == points) s.time = Mathf.Repeat(s.time, 6f);
        Vector3? looks = o.does == ChairDoes.Walks ? null : o.parts ? new Vector3(k.chair.x, high + 1f, k.chair.z) : still && minutes > 0f ? new Vector3(HollowChair.SeatX, HollowChair.Floor + 1.2f + Mathf.Max(0f, HollowChair.Climbed(minutes)), HollowChair.SeatZ) : null;
        return Laid(i, dt, act, new Vector3(o.at.x, high, o.at.y), o.yaw, o.metres, o.goes ? o.pace : 0f, looks);
    }
}

public sealed class ChairPlaced
{
    public const float Lift = 0.5f, BorneLift = 0.16f, Bobs = 0.03f, Side = 0.25f, Front = 0.12f, Rail = 0.4f, FrontTwo = 0.2f, RailTwo = 0.39f, BackTwo = 0.7f, Round = 0.02f, BackAt = -0.254f;

    public Vector3 at;
    public float yaw, lifted;
    float high = HollowPlan.Quay, clock;
    bool begun;

    public Quaternion Turned => Quaternion.Euler(0f, yaw * Mathf.Rad2Deg, 0f);

    public void Step(ChairKeeping k, IReadOnlyList<ChairOne> crew, float dt)
    {
        clock += dt;
        var c = k.chair;
        bool held = c.carried || k.Borne;
        float to = k.ground(new Vector3(c.x, (begun ? high : HollowPlan.MarketHigh) + 0.4f, c.z)) ?? high;
        if (held)
            foreach (var o in crew)
                if (o.who == k.bearer) to = o.at.y;
        if (held && k.bearer == ChairKeeping.Neighbour) to = k.neighbour.high;
        high = begun ? Mathf.Lerp(high, to, Mathf.Min(1f, dt * 10f)) : to;
        lifted = Mathf.Lerp(lifted, c.carried ? Lift : k.Borne ? BorneLift + Bobs * Mathf.Sin(clock * 11f) * (0.3f + k.two.sway) : 0f, Mathf.Min(1f, dt * 9f));
        float by = held || !begun ? 1f : Mathf.Min(1f, dt * 3.5f);
        at = new Vector3(Mathf.Lerp(at.x, c.x, by), high + lifted, Mathf.Lerp(at.z, c.z, by));
        yaw += HollowChair.Turn(yaw, c.yaw) * by;
        begun = true;
    }

    public (Vector3 on, Vector3 along, float round)? Grip(ChairKeeping k, int who, int hand)
    {
        if (!k.Has(who)) return null;
        bool behind = k.Borne && who == k.other;
        float x = (hand == 0) == behind ? -Side : Side;
        var by = Turned;
        var on = !k.Borne ? new Vector3(x, Rail, Front) : behind ? new Vector3(x * 0.8f, BackTwo, BackAt) : new Vector3(x, RailTwo, FrontTwo);
        return (at + by * on, by * (behind ? Vector3.up : Vector3.forward), Round);
    }
}
