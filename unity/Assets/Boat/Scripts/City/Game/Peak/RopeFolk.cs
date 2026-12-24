// Everybody of hold the rope as living bodies (-hold-the-rope, brief 389): who of the Tied is who (the one who ties herself on, three children), and each frame what each is seen doing, from the rule (RopeKeeping, RopeRound) to an act on their bones: she knots, looks out, holds out the end, walks the beam with her arms out, tugs, crouches at the gust, leans out on the rope and fishes with the pole, falls and hangs, climbs, sits a while and looks at you, hangs the gutter, comes and ties the thread, goes after the water; or coils the rope and looks at you, and sits with her back to you. As the page had it (tools/walk-page/page/tied.js, poses). Plain sums, so a picture made with no Unity shows what the game does.
using System.Collections.Generic;
using UnityEngine;

public sealed class RopeFolk
{
    public const int Hers = 0, Child = 1, Kids = 3, Seed = 389;
    public const float LeansBy = 0.72f, Tugs = 0.45f, KidsPace = 2.5f, Pause = 3.2f, HerPace = 0.95f, OneHandFor = 2.5f;
    public const string First = "One, wait. Two, more.", Asks = "Or you?", Fish = "Both hands. Fish it up.", Next = "Tomorrow.";

    static readonly string[] names = { "peak 3 kite maker", "peak 4 child", "peak 10 child", "peak 4 child" };
    static readonly Vector3[] kidsAt = { new(121.7f, 12.04f, 93.6f), new(122.6f, 12.04f, 92.3f), new(120.9f, 12.04f, 94f) };
    static readonly PersonAct stands = PersonActs.Of("listening, standing"), walks = PersonActs.Of("walking"), climbs = PersonActs.Of("climbing"), hugs = PersonActs.Of("arms round the knees, knees up"), heels = PersonActs.Of("hands on the knees, on the heels"), hips = PersonActs.Of("hands on the hips, standing"), points = PersonActs.Of("pointing the way, standing"), runs = PersonActs.Of("chasing"), cheers = PersonActs.Of("cheering, standing");

    public readonly List<LivePerson> people = new();
    public readonly LiveNow[] now;
    public readonly RopeBody her;
    public readonly RopeBody[] kids = new RopeBody[Kids];
    public (Vector3 from, Vector3 to)? pole, strand;
    public (Vector3 at, float yaw, float leans)? loop;
    public string says;
    readonly float[] kidX = new float[Kids], kidZ = new float[Kids], kidY = new float[Kids];
    readonly RopeSpeaks speaks = new();
    Vector3 stood, tyingFrom, comesTo;
    bool begun, comes, wasTying;
    float clock, tuggedAt = -9f, last, oneHand;
    int tugs;

    public static IEnumerable<PersonAct> Every() => new[] { stands, walks, climbs, hugs, heels, hips, points, runs, cheers };

    public RopeFolk(PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, PersonActing acting)
    {
        foreach (string name in names)
        {
            PersonRow row = null;
            foreach (var r in rows.All)
                if (r.name == name) row = r;
            people.Add(new LivePerson { index = people.Count, name = name, row = row, frame = frames[row.model] });
        }
        now = new LiveNow[people.Count];
        her = new RopeBody(people[Hers], acting, Seed);
        for (int i = 0; i < Kids; i++)
        {
            kids[i] = new RopeBody(people[Child + i], acting, Seed + 1 + i);
            (kidX[i], kidZ[i], kidY[i]) = (kidsAt[i].x, kidsAt[i].z, kidsAt[i].y);
        }
    }

    struct Moment
    {
        public RopeKeeping k;
        public RopeRound r;
        public float dt, moved;
        public Vector3 whom, eyes, water;
        public Vector3? friend;
    }

    static Vector3 Unit(Vector3 v) => v.sqrMagnitude > 1e-9f ? v.normalized : Vector3.forward;

    static float Toward(Vector3 from, Vector3 to) => Mathf.Atan2(to.x - from.x, to.z - from.z);

    Vector3 Chest(Vector3 at, float up, float on, float side = 0f)
    {
        float s = Mathf.Sin(her.yaw), c = Mathf.Cos(her.yaw), tall = people[Hers].frame.height / 1.6f;
        return at + new Vector3(s * on + c * side, up * tall, c * on - s * side);
    }

    static Vector3 WhomOf(RopeKeeping k, IReadOnlyList<RopeOne> crew)
    {
        RopeOne? best = null;
        foreach (var o in crew)
        {
            if (k.round.First is { } h && h.id == o.who) return RopeGround.Town(o.aside, o.high, o.back);
            if (best is not { } b || o.Off(0f, 1f) < b.Off(0f, 1f)) best = o;
        }
        return best is { } near ? RopeGround.Town(near.aside, near.high, near.back) : RopeGround.Town(0.4f, 0f, 3f);
    }

    static Vector3? OutThere(RopeKeeping k, IReadOnlyList<RopeOne> crew)
    {
        if (k.round.outer < 0) return null;
        if (k.Ties)
            foreach (var o in crew)
                if (o.who == k.round.outer) return RopeGround.Town(o.aside, o.high, o.back);
        return RopeGround.Feet(k);
    }

    public void Step(float dt, RopeKeeping k, IReadOnlyList<RopeOne> crew)
    {
        clock += dt;
        var r = k.round;
        if (r.tugs != tugs) (tugs, tuggedAt) = (r.tugs, r.tugs > tugs ? clock : tuggedAt);
        var whom = WhomOf(k, crew);
        var m = new Moment { k = k, r = r, dt = dt, whom = whom, eyes = whom + Vector3.up * 1.5f, water = new Vector3(RopeGround.Edge.x, RopeGround.Edge.y + 3f + 2f * Mathf.Sin(clock * 0.4f), PeakHanging.RopeHook.z), friend = OutThere(k, crew), moved = begun ? Mathf.Abs(r.outBy - last) : 0f };
        if (!begun) stood = RopeGround.Feet(k);
        begun = true;
        last = r.outBy;
        bool one = r.stage == RopeStage.Leans && r.holders.Count > 0 && r.holders.TrueForAll(h => h.Closed < 2) && r.holders.Exists(h => h.Closed == 1);
        oneHand = one ? oneHand + dt : 0f;
        pole = strand = null;
        loop = null;
        her.Step(Hold(m), dt);
        now[Hers] = her.live.Now;
        if (r.stage < RopeStage.Hooked && r.outer < 0 && r.drop <= 0f && pole == null) Upright();
        for (int i = 0; i < Kids; i++) Kid(i, m);
        says = speaks.Step(k, r, crew, dt);
    }

    void Upright()
    {
        Vector3 held = her.Palm(0), tips = new(0.1f * Mathf.Sin(her.yaw), 1f, 0.1f * Mathf.Cos(her.yaw));
        float low = Mathf.Min(0.95f, held.y - now[Hers].at.y - 0.03f);
        pole = (held - tips * low, held + tips * (1.75f - low));
    }

    RopeBody.Asked Hold(in Moment m)
    {
        var st = m.r.stage;
        var at = m.friend.HasValue || st == RopeStage.Sits ? Beside(m) : RopeGround.Feet(m.k);
        bool grave = st >= RopeStage.Looks && st < RopeStage.Hooked || m.k.round.Lost;
        var a = new RopeBody.Asked { at = at, yaw = Toward(at, m.whom), turns = 5f, looks = m.eyes, act = stands, shut = 0.3f, mood = grave ? FaceShape.Stern : FaceShape.Smile, feels = grave ? 0.22f : 0.35f, speaks = speaks.Speaking };
        if (st == RopeStage.Ties) Knots(m, ref a);
        else if (m.friend.HasValue && st is >= RopeStage.Goes and <= RopeStage.Alone and not RopeStage.Thread and not RopeStage.Done) Watches(m, ref a);
        else if (st is RopeStage.Offers or RopeStage.Looks) Offers(m, ref a);
        else if (st <= RopeStage.Returns) OutOnTheBeam(m, ref a);
        else if (st is RopeStage.Thread or RopeStage.Done) Gives(m, ref a);
        else LetGo(m, ref a);
        if (st is not RopeStage.Thread and not RopeStage.Done) comes = false;
        return a;
    }

    Vector3 Beside(in Moment m)
    {
        var (x, z) = m.k.Her;
        return RopeGround.Town(x, 0f, z);
    }

    void Knots(in Moment m, ref RopeBody.Asked a)
    {
        float u = m.r.since, w = u * 3.4f;
        a.looks = u < 2.6f ? m.water : u < 6f ? Chest(a.at, 0.9f, 0.5f) : m.eyes;
        if (u < 5.4f) a.yaw = Mathf.PI + 0.5f;
        if (u is <= 2.2f or >= 7f) return;
        (a.left, a.right, a.shut) = (Chest(a.at, 0.98f + 0.05f * Mathf.Sin(w), 0.22f, -0.12f + 0.08f * Mathf.Cos(w)), Chest(a.at, 0.98f - 0.05f * Mathf.Sin(w), 0.22f, 0.12f + 0.08f * Mathf.Cos(w)), 0.9f);
    }

    void Offers(in Moment m, ref RopeBody.Asked a)
    {
        var r = m.r;
        a.shut = 0.95f;
        if (r.stage == RopeStage.Offers) a.right = Chest(a.at, 1.12f, 0.48f, 0.08f);
        else if (r.since is > 4.4f and < 6f) a.right = Chest(a.at, 1f, 0.3f - 0.12f * Mathf.Abs(Mathf.Sin(r.since * 4f)), 0.05f);
        if (!m.k.HoldsOutTheLoop && !(r.holders.Count == 1 && r.friends > 0 && r.since > RopeKeeping.LoopFrom && r.stage == RopeStage.Looks)) return;
        float off = RopeGround.Soft((r.since - RopeKeeping.LoopFrom) / 1.1f), up = 0.98f + 0.14f * off, on = 0.04f + 0.44f * off;
        (a.left, a.right) = (Chest(a.at, up, on, -0.21f), Chest(a.at, up, on, 0.21f));
        loop = (Chest(a.at, up, on), her.yaw, off);
        if (speaks.free is not { } free) return;
        var to = RopeGround.Town(free.aside, free.high, free.back);
        (a.yaw, a.looks) = (Toward(a.at, to), to + Vector3.up * 1.5f);
    }

    void Watches(in Moment m, ref RopeBody.Asked a)
    {
        var r = m.r;
        var tied = m.friend.Value;
        a.yaw = Mathf.PI;
        a.looks = tied + Vector3.up;
        a.act = r.stage is RopeStage.Slips or RopeStage.Hangs ? hips : speaks.Shows ? points : stands;
        bool tying = m.k.Ties;
        if (tying && !wasTying) tyingFrom = now[Hers].at;
        wasTying = tying;
        if (!tying) return;
        Vector3 d = Unit(new Vector3(tyingFrom.x - tied.x, 0f, tyingFrom.z - tied.z)), by = new(tied.x + d.x * 0.62f, a.at.y, tied.z + d.z * 0.62f);
        a.at = Vector3.Lerp(Vector3.Lerp(tyingFrom, by, RopeGround.Soft(r.since / 0.9f)), a.at, RopeGround.Soft((r.since - 2.9f) / 1.1f));
        if (r.since >= 2.9f) return;
        (a.yaw, a.turns, a.looks, a.act, a.shut) = (Toward(a.at, tied), 9f, tied + Vector3.up * 0.95f, stands, 0.9f);
        float w = r.since * 6f, s = Mathf.Sin(a.yaw), c = Mathf.Cos(a.yaw);
        a.left = tied + new Vector3(-s * 0.18f - c * 0.17f * Mathf.Cos(w), 1f - 0.05f * Mathf.Sin(w), -c * 0.18f + s * 0.17f * Mathf.Cos(w));
        a.right = tied + new Vector3(-s * 0.18f + c * 0.17f * Mathf.Cos(w), 1f + 0.05f * Mathf.Sin(w), -c * 0.18f - s * 0.17f * Mathf.Cos(w));
    }

    void OutOnTheBeam(in Moment m, ref RopeBody.Asked a)
    {
        var r = m.r;
        bool back = r.stage == RopeStage.Returns;
        a.yaw = back ? 0f : Mathf.PI;
        a.looks = back ? m.eyes : r.stage == RopeStage.Goes ? a.at + new Vector3(0f, 0.9f, -2.2f) : m.water;
        if (m.moved > 1e-5f && m.moved < 0.3f) (a.act, a.gone) = (walks, m.moved);
        if (r.shaken > 0f && r.stage != RopeStage.Rests) (a.yaw, a.looks) = (0f, m.eyes);
        if (r.stage == RopeStage.Goes || back) Balances(m, ref a);
        if (r.low > 0.4f || r.blown > 0f)
        {
            a.act = r.blown > 0f ? hugs : heels;
            (a.left, a.right, a.shut) = (a.at + new Vector3(0.14f, 0.03f, -0.32f), a.at + new Vector3(-0.14f, 0.03f, -0.3f), 0.7f);
            a.looks = new Vector3(RopeGround.Edge.x - 14f, a.at.y + 1f, a.at.z - 3f);
            return;
        }
        switch (r.stage)
        {
            case RopeStage.Leans when r.shaken <= 0f:
                Fishes(m, ref a);
                break;
            case RopeStage.Slips or RopeStage.Hangs:
                Falls(m, ref a);
                break;
            case RopeStage.Climbs:
                (a.act, a.looks, a.yaw) = (climbs, null, -Mathf.PI * 0.5f * m.k.falls);
                (a.gone, a.turns) = (0.35f * m.dt, 3f);
                if (r.drop > 0.15f) OnTheRope(m, ref a, 1f);
                (a.mood, a.feels) = (FaceShape.Effort, 0.7f);
                break;
            case RopeStage.Rests:
                (a.act, a.yaw, a.looks) = (hugs, 0.3f, r.since > 2f ? m.eyes : a.at + new Vector3(0f, 0f, 1f));
                (a.mood, a.feels) = (FaceShape.Moved, 0.4f);
                break;
            case RopeStage.Hooked:
                float run = Mathf.Clamp01(r.water / 34f);
                (a.act, a.yaw) = (r.since > 2.4f ? hips : stands, r.since < 2f ? Mathf.PI : 0.7f);
                a.looks = run < 0.16f ? PeakHanging.RopeHook : new Vector3(Mathf.Lerp(120f, 150f, run), 9f, 94.4f);
                break;
        }
    }

    void Balances(in Moment m, ref RopeBody.Asked a)
    {
        var r = m.r;
        float wide = 0.5f + 0.1f * Mathf.Sin(clock * 1.7f), dips = 0.12f * Mathf.Sin(clock * 1.3f), u = clock - tuggedAt;
        (a.left, a.right) = (Chest(a.at, 1.12f + dips, 0.1f, -wide), Chest(a.at, 1.12f - dips, 0.1f, wide));
        if (u >= Tugs && !(r.stage == RopeStage.Goes && r.Slack < 0.25f && r.word == 2)) return;
        a.right = Chest(a.at, 0.96f, -0.24f + (u < Tugs ? 0.2f * Mathf.Sin(u / Tugs * Mathf.PI) : 0f), 0.2f);
        if (r.stage == RopeStage.Goes && u > Tugs) a.looks = m.eyes;
    }

    void Fishes(in Moment m, ref RopeBody.Asked a)
    {
        if (oneHand > OneHandFor)
        {
            float lifts = 0.06f * Mathf.Sin(clock * 5f);
            (a.yaw, a.looks, a.shut) = (0f, m.eyes, 0.05f);
            (a.left, a.right) = (Chest(a.at, 1.24f + lifts, 0.3f, -0.13f), Chest(a.at, 1.24f + lifts, 0.3f, 0.13f));
            return;
        }
        float by = LeansBy * RopeGround.Soft(m.r.lean / RopeRound.LeanMost * 1.25f);
        (a.pivot, a.tips) = (a.at, -by);
        by = -her.tips;
        Vector3 to = RopeGround.GutterEnd(m.r.hung, clock), chest = Chest(a.at, 1.25f, 0.34f), grip = a.at + Quaternion.AngleAxis(by * Mathf.Rad2Deg, Vector3.left) * (chest - a.at), way = Unit(to - grip);
        pole = (grip - way * 0.55f, to - Vector3.up * 0.1f);
        (a.left, a.right, a.along, a.looks) = (grip + way * 0.22f, grip - way * 0.2f, way, to);
        (a.mood, a.feels) = (FaceShape.Effort, 0.2f + 0.4f * Mathf.Clamp01(m.r.lean));
    }

    void OnTheRope(in Moment m, ref RopeBody.Asked a, float climbs)
    {
        Vector3 waist = her.Waist(), rope = Unit(RopeGround.Bend(m.k) - waist);
        float over = climbs * 0.1f * Mathf.Sin(m.r.since * 2.4f);
        (a.left, a.right, a.along) = (waist + rope * (0.6f + over), waist + rope * (0.42f - over), rope);
    }

    void Falls(in Moment m, ref RopeBody.Asked a)
    {
        var r = m.r;
        if (r.drop <= 0.02f)
        {
            (a.left, a.right, a.shut) = (Chest(a.at, 1.05f, 0.1f, -0.6f), Chest(a.at, 1.05f, 0.1f, 0.6f), 0.05f);
            (a.looks, a.mood, a.feels) = (a.at + new Vector3(0f, 0f, -0.5f), FaceShape.Surprise, Mathf.Clamp01(r.since));
            return;
        }
        float u = RopeGround.Soft(r.drop);
        bool hangs = r.stage == RopeStage.Hangs;
        (a.act, a.still, a.yaw) = (walks, true, Mathf.PI + 2.4f * u);
        (a.pivot, a.tips) = (Chest(a.at, 0.98f, 0f), -0.55f * u + 0.12f * Mathf.Sin(clock * 2.1f));
        if (hangs) OnTheRope(m, ref a, 0f);
        else (a.left, a.right, a.shut) = (a.pivot + new Vector3(0.5f, 0.7f, 0f), a.pivot + new Vector3(-0.4f, 0.8f, 0.3f), 0.05f);
        a.looks = hangs ? m.eyes : null;
        (a.mood, a.feels) = (hangs ? FaceShape.Worry : FaceShape.Afraid, hangs ? 0.5f : 0.9f);
    }

    void LetGo(in Moment m, ref RopeBody.Asked a)
    {
        var r = m.r;
        a.feels = 0.12f;
        switch (r.stage)
        {
            case RopeStage.Caught or RopeStage.Alone when r.drop > 0.05f:
                bool climbing = r.stage == RopeStage.Alone;
                (a.act, a.still, a.yaw, a.looks) = (climbing ? climbs : walks, !climbing, climbing ? -Mathf.PI * 0.5f * m.k.falls : 0.6f, climbing ? null : m.eyes);
                (a.gone, a.turns) = (climbing ? 0.35f * m.dt : 0f, 3f);
                OnTheRope(m, ref a, climbing ? 1f : 0f);
                break;
            case RopeStage.Caught or RopeStage.Alone:
                (a.yaw, a.looks) = (0f, a.at + new Vector3(0f, 0.8f, 2f));
                if (m.moved is > 1e-5f and < 0.3f) (a.act, a.gone) = (walks, m.moved);
                break;
            case RopeStage.Coils:
                float w = clock * 4.2f;
                (a.yaw, a.shut) = (0.9f, 0.9f);
                (a.left, a.right) = (Chest(a.at, 1.02f, 0.3f, -0.2f), Chest(a.at, 0.98f + 0.24f * Mathf.Sin(w), 0.34f + 0.1f * Mathf.Cos(w), 0.16f + 0.12f * Mathf.Cos(w)));
                a.looks = r.since > 5f ? m.eyes : Chest(a.at, 0.95f, 0.5f);
                break;
            case RopeStage.Sits:
                Vector3 from = now[Hers].at, way = a.at - from;
                if (way.magnitude is > 0.02f and < 4f)
                {
                    a.gone = Mathf.Min(way.magnitude, HerPace * 0.8f * m.dt);
                    (a.at, a.yaw, a.act, a.looks) = (from + way.normalized * a.gone, Mathf.Atan2(way.x, way.z), walks, null);
                    return;
                }
                (a.act, a.yaw, a.looks) = (hugs, Mathf.PI - 0.35f, m.whom.z - a.at.z < 0.4f && (m.whom - a.at).magnitude < 2.6f ? m.eyes : m.water);
                break;
            default:
                (a.left, a.shut) = (Chest(a.at, 1f, 0.24f, -0.16f), 0.9f);
                break;
        }
    }

    Vector3 StandsBy(Vector3 whom)
    {
        var from = RopeGround.Edge;
        foreach (float turn in new[] { 0f, 0.5f, -0.5f, 0.9f, -0.9f, 1.3f, -1.3f, 1.7f, -1.7f, 2.2f, -2.2f })
        {
            float a = Mathf.PI + turn;
            var p = new Vector3(whom.x + Mathf.Sin(a) * 0.74f, from.y, whom.z + Mathf.Cos(a) * 0.74f);
            var post = PeakHanging.RopePost - p;
            if (p.z > from.z + 0.4f && Mathf.Abs(p.x - from.x) < 6f && post.x * post.x + post.z * post.z > 0.13f) return p;
        }
        return new Vector3(whom.x, from.y, whom.z + 0.74f);
    }

    void Gives(in Moment m, ref RopeBody.Asked a)
    {
        var r = m.r;
        if (!comes) (comes, comesTo) = (true, r.since > RopeKeeping.GoesHome ? RopeGround.Town(0.2f, 0f, 1.4f) : StandsBy(m.whom));
        float gone = r.stage == RopeStage.Done ? Mathf.Max(0f, r.since - Pause) * HerPace : 0f;
        var (at, ended) = gone > 0f ? RopeGround.Along(comesTo, gone) : (r.stage == RopeStage.Done ? comesTo : Vector3.Lerp(a.at, comesTo, RopeGround.Soft((r.since - 0.4f) / 2.6f)), false);
        at.y = gone > 0f ? Mathf.Lerp(ended && r.since > 60f ? RopeGround.Home[^1].y : stood.y, RopeGround.Street(at.x, at.z, stood.y), 0.3f) : RopeGround.Edge.y;
        float dx = at.x - stood.x, dz = at.z - stood.z, moved = Mathf.Sqrt(dx * dx + dz * dz);
        bool goes = moved is > 0.0005f and < 0.4f;
        float from = Mathf.Atan2(dx, dz);
        stood = at;
        a.at = at;
        a.yaw = goes ? from : ended ? 0.3f : Toward(at, m.whom);
        a.looks = ended ? at + new Vector3(0.6f, 1.2f, 1.4f) : gone is > 3f and < 5.5f || !goes ? m.eyes : at + new Vector3(3f, 1f, 0f);
        if (goes) (a.act, a.gone) = (walks, moved);
        if (r.stage == RopeStage.Done && gone <= 0f && r.since is > 0.3f and < 2.6f)
        {
            float taps = r.since is > 0.7f and < 2.2f ? 0.07f * Mathf.Abs(Mathf.Cos((r.since - 0.7f) * Mathf.PI * 1.35f)) : 0.2f;
            (a.right, a.shut) = (Chest(at, 1.2f, 0.13f + taps, 0.02f), 0.5f);
        }
        if (r.stage != RopeStage.Thread || r.since < 3f || wrist is not { } on) return;
        float w = r.since * 4.5f, pull = 0.09f + 0.05f * Mathf.Sin(w * 0.5f), s = Mathf.Sin(her.yaw), c = Mathf.Cos(her.yaw);
        Vector3 By(float side, float up, float ahead) => on + new Vector3(c * side + s * ahead, up, -s * side + c * ahead);
        a.looks = on;
        if (r.since > 7.4f) return;
        (a.left, a.right, a.shut) = (By(-0.07f, -0.04f, -0.05f), By(0.05f + (0.05f + pull) * (0.5f + 0.5f * Mathf.Cos(w)), 0.05f + 0.04f * Mathf.Sin(w) + pull * 0.5f, -0.05f), 0.7f);
        if (r.since > 3.5f) strand = (a.right.Value, on);
    }

    public Vector3? wrist;

    void Kid(int i, in Moment m)
    {
        var r = m.r;
        float late = i * 0.55f, front = 119.5f + Mathf.Max(0f, r.water - 10.8f - late * 2f), gone = 0f;
        bool wet = r.water > 11f, goes = wet && kidX[i] < 149.4f && front > kidX[i] - 0.5f;
        if (r.water <= 0f && kidX[i] != kidsAt[i].x) (kidX[i], kidZ[i], kidY[i]) = (kidsAt[i].x, kidsAt[i].z, kidsAt[i].y);
        if (goes && front - kidX[i] > 60f) (kidX[i], kidZ[i], kidY[i]) = (149.5f - i, 92.2f + late, 4.04f);
        else if (goes)
        {
            gone = Mathf.Min(KidsPace * m.dt, Mathf.Max(0f, front - kidX[i] + 0.4f));
            kidX[i] += gone;
            kidZ[i] += (92.2f + late - kidZ[i]) * Mathf.Min(1f, m.dt);
        }
        kidY[i] = Mathf.Lerp(kidY[i], RopeGround.Street(kidX[i], kidZ[i], kidY[i]), 1f - Mathf.Exp(-m.dt * 12f));
        var at = new Vector3(kidX[i], kidY[i], kidZ[i]);
        Vector3 to = goes ? at + new Vector3(2f, 1.2f, 0f) : wet ? at + new Vector3(1f, 1.4f, 1.6f) : m.friend ?? now[Hers].at + Vector3.up;
        bool frightened = r.stage is RopeStage.Slips or RopeStage.Hangs;
        kids[i].Step(new RopeBody.Asked
        {
            at = at, yaw = goes ? Mathf.PI * 0.5f : Toward(at, to), turns = goes ? 7f : 4f, act = goes ? runs : wet && r.stage != RopeStage.Done ? cheers : !wet && !frightened && i == 2 ? points : stands, gone = gone * 0.7f, looks = to, mood = frightened ? FaceShape.Afraid : FaceShape.Smile, feels = frightened ? 0.7f : 0.3f,
        }, m.dt);
        now[Child + i] = kids[i].live.Now;
    }
}

public sealed class RopeSpeaks
{
    public const float SpeaksFor = 2.2f, Idle = 1.5f, Calls = 2f, Again = 11f;

    public RopeOne? free;
    string line;
    float since = 99f, idles;
    bool first, asked, next;

    public bool Speaking => line != null && since < SpeaksFor;

    public bool Shows => idles > Idle;

    string Says(string words)
    {
        (line, since) = (words, 0f);
        return words;
    }

    public string Step(RopeKeeping k, RopeRound r, IReadOnlyList<RopeOne> crew, float dt)
    {
        since += dt;
        free = k.Free(crew);
        if (r.stage < RopeStage.Looks) first = asked = next = false;
        bool waits = r.outer >= 0 && r.stage is RopeStage.Goes or RopeStage.Leans && r.outBy > 3.6f && r.lean < 0.02f && r.low < 0.6f && r.lifts == 0;
        idles = waits ? idles + dt : Mathf.Min(idles, 0f);
        if (r.stage == RopeStage.Looks && !first && r.since is > 1.1f and < 4f && (first = true)) return Says(RopeFolk.First);
        if (k.offered && !asked && (asked = true)) return Says(RopeFolk.Asks);
        if (r.stage == RopeStage.Tomorrow && !next && r.since is > 0.3f and < 3f && (next = true)) return Says(RopeFolk.Next);
        if (idles <= Calls) return null;
        idles = -Again;
        return Says(RopeFolk.Fish);
    }
}
