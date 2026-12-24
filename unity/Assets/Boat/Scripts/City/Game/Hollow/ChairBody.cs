// How the old one of the chair in the Light holds themself, and whoever else stands by them (-the-chair, brief 373): what the rule says of them (HollowChair) made an act on their own bones (LiveBody) and then what no act has: a hand held out to whoever is near, a hand on the sleeve that is theirs, a free hand toward where the Light will be, the face up to the sun with the lids shut and the hands turned up on the knees, a laugh into the sleeve, a hand to the chair and to you at the last seat. As the chair's page had it (tools/hollow-page/chair/chair.js, poses).
using UnityEngine;

public sealed class ChairBody
{
    public const float SeatHigh = ChairShapes.SeatHigh, Asks = 9f, PointsAfter = 0.3f, PointsFor = 7f, FaceUp = 0.42f, BacksOff = 0.16f, StoopsIn = 0.55f, SleeveHigh = 1.03f, StillUnder = 0.12f, EyesOfOthers = 1.55f, Turns = 4.5f;

    public readonly LiveBody live;
    readonly PersonAct sits = PersonActs.Of("hands in the lap, on a seat"), stands = PersonActs.Of("listening, standing"), walks = PersonActs.Of("walking"), sulks = PersonActs.Of("chin in hand, on a seat");
    readonly float[] holds = new float[2];
    readonly bool[] asked = new bool[2];
    readonly Vector3[] hand = new Vector3[2];
    readonly float[] palmUp = new float[2], shut = new float[2];
    PersonAct act, was;
    float actTime, wasTime, share = 1f, stood, lids, up, metres, clock, lean, yaw, going;
    Vector3 last;
    bool begun;

    public ChairBody(LivePerson who, PersonActing acting, int seed) => live = new LiveBody(who, acting, seed) { makesWay = true };

    PersonFrame Frame => live.who.frame;

    void Does(PersonAct next)
    {
        if (next == act) return;
        if (next == was && share < 1f)
        {
            (was, wasTime, act, actTime, share) = (act, actTime, was, wasTime, 1f - share);
            return;
        }
        (was, wasTime, share) = (act, actTime, act == null ? 1f : 0f);
        (act, actTime) = (next, 0f);
    }

    static Vector3 Ahead(float yaw) => new(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw));

    static Vector3 Right(float yaw) => new(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw));

    void Reaches(int side, Vector3 to, float palms, float closed, float dt)
    {
        hand[side] = holds[side] < 0.02f ? to : Vector3.Lerp(hand[side], to, Mathf.Min(1f, dt * 8f));
        (palmUp[side], shut[side]) = (Mathf.Lerp(palmUp[side], palms, Mathf.Min(1f, dt * 6f)), closed);
        asked[side] = true;
    }

    struct Moment
    {
        public ChairKeeping k;
        public ChairOne? you;
        public Vector3 at, ahead, right, chest;
        public Vector3? looks;
        public float far, toYou, minutes, dt, pace, up, shut, leans, feels;
        public FaceShape mood;
        public int Side => toYou < 0f ? 0 : 1;
    }

    public void Step(ChairKeeping k, ChairOne? you, float high, float minutes, float dt)
    {
        var c = k.chair;
        clock += dt;
        var at = new Vector3(c.oldX, high, c.oldZ);
        if (!begun) (last, yaw, begun) = (at, c.oldYaw, true);
        yaw += Mathf.Clamp(HollowChair.Turn(yaw, c.oldYaw), -Turns * dt, Turns * dt);
        float gone = Mathf.Sqrt((at.x - last.x) * (at.x - last.x) + (at.z - last.z) * (at.z - last.z));
        last = at;
        metres += gone;
        going = Mathf.Lerp(going, dt > 0f ? gone / dt : 0f, Mathf.Min(1f, dt * 9f));
        var m = new Moment
        {
            k = k, you = you, at = at, ahead = Ahead(yaw), right = Right(yaw), chest = at + Vector3.up * (0.76f * Frame.height), minutes = minutes, dt = dt, pace = going, mood = FaceShape.Smile, feels = 0.2f, far = 1e3f,
        };
        if (you is { } y)
        {
            (m.far, m.toYou) = (y.Off(at.x, at.z), HollowChair.Turn(yaw, Mathf.Atan2(y.at.x - at.x, y.at.z - at.z)));
            if (m.far < Asks) m.looks = y.at + Vector3.up * EyesOfOthers;
        }
        asked[0] = asked[1] = false;
        if (c.old is ChairOld.Rises or ChairOld.Lowers) Between(c, ref m);
        else
        {
            if (c.old == ChairOld.Sits) Sits(c, ref m);
            else OnTheirFeet(c, ref m);
            lean = Mathf.Lerp(lean, m.leans, Mathf.Min(1f, dt * 4f));
            share = Mathf.Min(1f, share + dt / 0.45f);
        }
        for (int s = 0; s < 2; s++) holds[s] = Mathf.MoveTowards(holds[s], asked[s] ? 1f : 0f, dt * 2.4f);
        actTime = act == walks ? metres / (VillageLife.StrideMetres * Frame.share) * walks.seconds : actTime + dt;
        up = Mathf.Lerp(up, m.up, Mathf.Min(1f, dt * 2.2f));
        lids = Mathf.Lerp(lids, m.shut, Mathf.Min(1f, dt * 3f));
        var now = new LiveNow
        {
            seen = true, at = at, turn = yaw * Mathf.Rad2Deg, act = act, actTime = actTime, seat = SeatHigh, was = was ?? act, wasTime = wasTime, wasSeat = SeatHigh, share = share, looks = m.looks, walks = act == walks, pace = m.pace,
            mood = m.mood, feels = m.feels, bends = new Vector2(lean, 0f), speaks = speaks,
        };
        live.Step(now, clock, dt);
        Lay();
    }

    public bool speaks;

    void Sits(HollowChair c, ref Moment m)
    {
        stood = 0f;
        Does(c.mood == ChairMood.Still ? sulks : sits);
        float warm = PersonTurns.Soft(c.warm);
        if (warm > 0.02f) Basks(warm, ref m);
        else if (m.k.Borne)
        {
            for (int s = 0; s < 2; s++) Reaches(s, m.at + m.right * ((s == 0 ? -1f : 1f) * 0.25f) + m.ahead * 0.12f + Vector3.up * SeatHigh, -1f, 1f, m.dt);
            (m.mood, m.feels) = m.k.two.sway > 0.3f ? (FaceShape.Surprise, m.k.two.sway) : (FaceShape.Smile, 0.6f);
        }
        else if (c.mood == ChairMood.Laughs) Laughs(c, ref m);
        else if (c.mood is ChairMood.Gone or ChairMood.Dark && m.far < Asks && !c.seated) HoldsOutAHand(c, ref m);
        else if (c.mood == ChairMood.Still) m.looks = m.at + m.ahead * 2f + m.right * (m.toYou < 0f ? 2.5f : -2.5f) + Vector3.up * 0.4f;
        else if (c.mood == ChairMood.Coming) m.looks = Spot(m.minutes);
        else if (c.mood == ChairMood.Rests && m.far < 3.4f)
        {
            float thanks = PersonTurns.Soft((c.since - 0.6f) / 0.9f);
            if (thanks > 0f) Reaches(1, m.chest + m.ahead * (0.13f + 0.1f * (1f - thanks)) + m.right * 0.03f, -1f, 0.2f, m.dt);
            (m.leans, m.feels) = (0.12f * thanks * Mathf.Max(0f, Mathf.Sin(c.since * 1.3f)), 0.6f);
        }
    }

    void Basks(float warm, ref Moment m)
    {
        (m.up, m.shut, m.leans, m.feels) = (warm, warm > 0.45f ? 1f : 0f, -BacksOff * warm, 0.45f + 0.2f * warm);
        m.looks = m.at + Vector3.up * 1.1f + HollowSun.Toward(m.minutes) * 20f;
        for (int s = 0; s < 2; s++) Reaches(s, m.at + m.right * ((s == 0 ? -1f : 1f) * 0.19f) + m.ahead * 0.4f + Vector3.up * (0.62f + 0.03f * warm), 1f, 0.16f, m.dt);
    }

    void Laughs(HollowChair c, ref Moment m)
    {
        float shakes = Mathf.Sin(clock * 15f) * PersonTurns.Soft(c.dark) * (1f - PersonTurns.Soft((c.dark - HollowChair.Laughing + 1.4f) / 1.4f));
        Reaches(1, m.at + m.ahead * 0.27f + m.right * 0.07f + Vector3.up * (1.1f + 0.012f * shakes), -1f, 0.5f, m.dt);
        (m.mood, m.feels, m.leans) = (FaceShape.Laugh, 0.9f, 0.14f + 0.05f * shakes);
    }

    void HoldsOutAHand(HollowChair c, ref Moment m)
    {
        float u = PersonTurns.Soft((Asks - m.far) / 1.2f) * (c.mood == ChairMood.Gone ? PersonTurns.Soft((c.dark - HollowChair.Notices) / 0.8f) : 1f);
        if (u <= 0.02f) return;
        float a = yaw + Mathf.Clamp(m.toYou, -1.2f, 1.2f);
        Reaches(m.Side, m.at + Ahead(a) * (0.34f + 0.32f * u) + Vector3.up * (0.7f + (0.33f + 0.03f * Mathf.Sin(clock * 2.4f)) * u), 1f, 0.12f, m.dt);
        if (c.mood != ChairMood.Gone || Mathf.Sin(clock * 1.1f) <= 0.35f) return;
        m.looks = m.minutes > HollowChair.WantsFrom ? new Vector3(HollowChair.SeatX, HollowChair.Floor + 1f, HollowChair.SeatZ) : Spot(m.minutes);
    }

    void Between(HollowChair c, ref Moment m)
    {
        bool rises = c.old == ChairOld.Rises;
        float u = PersonTurns.Soft(c.since / (rises ? HollowChair.RiseTakes : HollowChair.LowerTakes));
        var to = rises ? stands : sits;
        if (act != to) (was, wasTime, act, actTime) = (act ?? to, actTime, to, 0f);
        (share, stood) = (u, 0f);
        lean = StoopsIn * Mathf.Sin(Mathf.PI * Mathf.Min(1f, u * 1.1f));
        if (rises && m.far < 2f && m.you is { } arm) Reaches(m.Side, Sleeve(arm, m.Side), -1f, 0.7f, m.dt);
        (m.mood, m.feels) = (FaceShape.Effort, 0.35f);
    }

    void OnTheirFeet(HollowChair c, ref Moment m)
    {
        Does(m.pace > StillUnder ? walks : stands);
        stood = m.pace > StillUnder ? 0f : stood + m.dt;
        m.leans = 0.1f;
        if (c.old == ChairOld.Shows) ShowsTheSeat(c, ref m);
        else if (c.old != ChairOld.Stands) return;
        else if (m.k.Held(out var held))
        {
            Reaches(0, Sleeve(held, 0), -1f, 0.75f, m.dt);
            if (m.minutes >= 14f || stood <= PointsAfter || stood >= PointsFor) return;
            var to = Spot(m.minutes) - m.chest;
            float turn = Mathf.Clamp(HollowChair.Turn(yaw, Mathf.Atan2(to.x, to.z)), -0.6f, 1.3f);
            Reaches(1, m.at + Ahead(yaw + turn) * 0.62f + Vector3.up * 1.22f, 0f, 0.1f, m.dt);
            if (Mathf.Sin(clock * 1.6f) < 0.4f) m.looks = Spot(m.minutes);
        }
        else if (m.far < Asks) Reaches(1, m.at + Ahead(yaw + Mathf.Clamp(m.toYou, -0.8f, 0.8f)) * 0.5f + Vector3.up * 1.1f, 1f, 0.12f, m.dt);
    }

    void ShowsTheSeat(HollowChair c, ref Moment m)
    {
        if (m.you is not { } you) return;
        bool chair = !c.seated && Mathf.Sin(clock * 1.9f) > 0f;
        Vector3 from = m.at + Vector3.up * 1.2f, on = c.seated ? new Vector3(you.at.x, m.at.y + 1.05f, you.at.z) : chair ? new Vector3(c.x, m.at.y + 0.55f, c.z) : you.at + Vector3.up * 1.25f;
        int side = HollowChair.Turn(yaw, Mathf.Atan2(on.x - m.at.x, on.z - m.at.z)) < 0f ? 0 : 1;
        if (!c.seated || HollowChair.Open(m.minutes) <= 0f) Reaches(side, from + Vector3.ClampMagnitude(on - from, 0.62f), c.seated ? -1f : 1f, 0.12f, m.dt);
        (m.mood, m.feels) = (FaceShape.Smile, 0.7f);
    }

    static Vector3 Spot(float minutes)
    {
        var s = HollowSun.Spot(Mathf.Clamp(minutes, HollowChair.From + 1f, HollowChair.To), HollowChair.Floor);
        return new Vector3(Mathf.Max(-8f, s.x), HollowChair.Floor + 0.4f, s.z);
    }

    static Vector3 Sleeve(in ChairOne you, int side) => you.at + Right(you.yaw) * (side == 0 ? 0.27f : -0.27f) + Ahead(you.yaw) * 0.12f + Vector3.up * SleeveHigh;

    void Lay()
    {
        var p = live.pose;
        if (up > 0.01f)
        {
            p.Turn(PersonBones.Head, PersonTurns.About(Vector3.right, -FaceUp * 0.65f * up));
            p.Turn(PersonBones.Neck, PersonTurns.About(Vector3.right, -FaceUp * 0.35f * up));
            p.Solve();
        }
        var into = Quaternion.Inverse(live.Now.Turned);
        for (int s = 0; s < 2; s++)
        {
            float w = PersonTurns.Soft(holds[s]);
            if (w <= 0.01f) continue;
            float x = s == 0 ? -1f : 1f, turned = Mathf.Clamp01(palmUp[s]), over = Mathf.Clamp01(-palmUp[s]);
            Vector3 was = p.PalmAt(s), to = Vector3.Lerp(was, into * (hand[s] - live.Now.at), w), shoulder = p.at[PersonBones.UpperArm(s)], way = (to - shoulder).normalized;
            var fingers = new Vector3(way.x * 0.5f - x * 0.12f, way.y * 0.35f - 0.05f, Mathf.Max(0.35f, way.z)).normalized;
            var palm = Vector3.Lerp(Vector3.Lerp(new Vector3(-x, -0.25f, 0.1f), new Vector3(-x * 0.2f, 1f, 0.12f), turned), new Vector3(-x * 0.25f, -1f, 0.05f), over);
            PersonHands.Put(p, s, to, fingers, palm, Mathf.Lerp(0.3f, shut[s], w));
        }
        live.face[(int)FaceShape.Blink] = Mathf.Lerp(live.face[(int)FaceShape.Blink], 1f, PersonTurns.Soft(lids));
    }
}
