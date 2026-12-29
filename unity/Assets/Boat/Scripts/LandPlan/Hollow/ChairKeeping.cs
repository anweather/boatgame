// The chair in the hollow's Light kept for a whole crew (brief 373): whose sleeve the old one holds, who has the chair in both hands, who two lift it with them in it, who sits in the last seat; what a hand that closes or opens means; what happens when somebody lets go, goes away or was never there; and that the old one is at the quay again for the next day. The machine that decides steps it and tells it as a line of numbers; the others step it between two lines, so that what is in their own hands does not lag. In the save the day is kept as it stands, with nothing in anybody's hands (Saved). HollowChair and ChairForTwo are the rule of one and of two.
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

public struct ChairOne
{
    public int who;
    public Vector3 at;
    public float yaw;
    public bool sits;

    public float Off(float x, float z) => Mathf.Sqrt((at.x - x) * (at.x - x) + (at.z - z) * (at.z - z));
}

public sealed class ChairKeeping
{
    public const int Nobody = -1, Neighbour = -2, NoneOfUs = -3, Format = 1;
    public const float QuayX = -31.3f, QuayZ = 27.7f, QuayFaces = -1.36f, AtHome = 1.2f;
    public const float LiftsWithin = 1f, NearChair = 1.8f, SlipsApart = 3.2f, WaitsFrom = 1.8f, WaitsMost = 2.5f, LeastPace = 0.25f, CarriesFrom = 0.86f, Between = 1.52f, FallsIn = 1.2f, SmoothsOver = 0.15f, Rocks = 0.16f;
    public const float LongStep = 0.05f, MostSteps = 200f, Seen = 45f, Ready = 30f, SeatWithin = 0.7f, Seated = 0.25f, StepsUp = 0.4f, Dry = 0.4f, Far = 1e4f;

    public HollowChair chair;
    public ChairForTwo two;
    public ChairNeighbour neighbour = new();
    public int day, sleeve = Nobody, bearer = Nobody, other = Nobody, sitter = Nobody, asked = Nobody, letDown;
    public float askedSince;
    Vector3 clear, goesA, goesB, wasA, wasB;
    float clearYaw, rocked;
    bool cleared, measured;
    readonly List<ChairOne> all = new();

    public System.Func<Vector3, float?> ground = _ => HollowChair.Floor;

    public ChairKeeping(int day)
    {
        this.day = day;
        chair = Fresh();
    }

    static HollowChair Fresh() => new(QuayX, QuayZ, QuayFaces);

    public bool Borne => two != null;

    public bool Home => !chair.carried && !Borne && Mathf.Abs(chair.x - QuayX) + Mathf.Abs(chair.z - QuayZ) < AtHome && chair.old == ChairOld.Sits;

    public bool Free => bearer == Nobody && !Borne && sitter == Nobody;

    public bool Has(int who) => who != Nobody && (bearer == who || Borne && other == who);

    public ChairHand Would(in ChairOne one)
    {
        if (chair.seated || Borne) return Has(one.who) ? ChairHand.Down : ChairHand.Nothing;
        if (!chair.carried) return chair.Would(one.at.x, one.at.z, one.yaw);
        if (bearer == one.who) return ChairHand.Down;
        return chair.old == ChairOld.Stands && sleeve != one.who && one.Off(chair.oldX, chair.oldZ) < HollowChair.ArmLong ? ChairHand.Arm : ChairHand.Nothing;
    }

    bool Lifts(in ChairOne one) => asked != Nobody && asked != one.who && askedSince < LiftsWithin && chair.old == ChairOld.Rises && one.Off(chair.x, chair.z) < NearChair && Of(asked) is { } first && first.Off(chair.x, chair.z) < NearChair;

    public ChairHand Closes(in ChairOne one)
    {
        if (Lifts(one))
        {
            chair.old = ChairOld.Sits;
            chair.since = 0f;
            chair.holds = false;
            two = new ChairForTwo();
            (bearer, other, asked, sleeve) = (asked, one.who, Nobody, Nobody);
            measured = false;
            Clear(new Vector3(chair.x, one.at.y, chair.z), chair.yaw);
            return ChairHand.Chair;
        }
        var hand = Would(one);
        if (hand is ChairHand.Down or ChairHand.Seat or ChairHand.Nothing) return hand;
        if (hand == ChairHand.Arm)
        {
            sleeve = one.who;
            if (!chair.carried)
            {
                bool sat = chair.old == ChairOld.Sits;
                chair.Takes(one.at.x, one.at.z, one.yaw);
                if (sat) (asked, askedSince) = (one.who, 0f);
            }
            else chair.holds = true;
            return hand;
        }
        chair.Takes(one.at.x, one.at.z, one.yaw);
        bearer = one.who;
        Clear(new Vector3(chair.x, one.at.y, chair.z), chair.yaw);
        return hand;
    }

    void Clear(Vector3 at, float yaw) => (clear, clearYaw, cleared) = (at, yaw, true);

    public void Opens(int who)
    {
        if (asked == who) asked = Nobody;
        if (Has(who)) PutDown();
    }

    static bool Another(int who, int me) => who >= 0 && who != me;

    public void Becomes(int me, int now)
    {
        if (Another(bearer, me) || Another(other, me)) PutDown();
        if (Another(sleeve, me)) (sleeve, chair.holds) = (Nobody, false);
        if (Another(asked, me)) asked = Nobody;
        if (Another(sitter, me))
        {
            sitter = Nobody;
            chair.StandsUp();
        }
        int Mine(int who) => who == me ? now : who;
        (bearer, other, sleeve, asked, sitter) = (Mine(bearer), Mine(other), Mine(sleeve), Mine(asked), Mine(sitter));
    }

    public string Saved()
    {
        var left = new ChairKeeping(day);
        left.Read(Text());
        left.Becomes(NoneOfUs, NoneOfUs);
        return left.Text();
    }

    public void Opens(string saved, int today)
    {
        Begins(today);
        if (!string.IsNullOrEmpty(saved)) Read(saved);
    }

    void PutDown()
    {
        if (cleared) (chair.x, chair.z, chair.yaw) = (clear.x, clear.z, clearYaw);
        if (Borne)
        {
            two = null;
            chair.LetDown();
        }
        else chair.Down(chair.x, chair.z, chair.yaw);
        bearer = other = Nobody;
        cleared = false;
        letDown++;
    }

    public void SetHome()
    {
        Clear(new Vector3(QuayX, HollowPlan.Quay, QuayZ), QuayFaces);
        PutDown();
    }

    bool Stands(Vector3 at, float from) => ground(new Vector3(at.x, from, at.z)) is { } y && Mathf.Abs(y - from) < StepsUp && y > Dry;

    ChairOne? Of(int who)
    {
        foreach (var o in all)
            if (o.who == who) return o;
        return null;
    }

    public bool Held(out ChairOne one)
    {
        var held = chair.holds ? Of(sleeve) : null;
        one = held ?? default;
        return held != null;
    }

    public bool InTheSeat(Vector3 at) => chair.old == ChairOld.Shows && Mathf.Abs(at.x - chair.x) + Mathf.Abs(at.z - chair.z) < Seated;

    public Vector3? Reaches(in ChairOne one)
    {
        if (Lifts(one)) return new Vector3(chair.x, one.at.y + 0.6f, chair.z);
        return Would(one) switch
        {
            ChairHand.Arm => new Vector3(chair.oldX, one.at.y + 1.05f, chair.oldZ),
            ChairHand.Chair => new Vector3(chair.x, one.at.y + 0.6f, chair.z),
            _ => null,
        };
    }

    ChairOne Beside()
    {
        if (chair.holds && Of(sleeve) is { } held) return held;
        var best = new ChairOne { who = Nobody, at = new Vector3(Far, 0f, Far) };
        foreach (var o in all)
            if (o.Off(chair.oldX, chair.oldZ) < best.Off(chair.oldX, chair.oldZ)) best = o;
        return best;
    }

    bool Watched()
    {
        foreach (var o in all)
            if (o.who != Neighbour && (o.Off(chair.x, chair.z) < Seen || o.Off(chair.oldX, chair.oldZ) < Seen || o.Off(QuayX, QuayZ) < Seen)) return true;
        return false;
    }

    void Begins(int today)
    {
        day = today;
        chair = Fresh();
        two = null;
        neighbour = new ChairNeighbour();
        sleeve = bearer = other = sitter = asked = Nobody;
        cleared = false;
    }

    public void Step(float dt, int today, float seconds, IReadOnlyList<ChairOne> crew)
    {
        if (today != day && (Home || !Watched() || seconds > -Ready))
            Begins(today);
        float minutes = HollowChair.Minutes(seconds);
        int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Min(dt / LongStep, MostSteps)));
        dt = Mathf.Min(dt, LongStep * MostSteps) / steps;
        for (int i = 0; i < steps && dt > 0f; i++) One(dt, seconds, minutes, crew);
    }

    void One(float dt, float seconds, float minutes, IReadOnlyList<ChairOne> crew)
    {
        all.Clear();
        for (int i = 0; i < crew.Count; i++) all.Add(crew[i]);
        neighbour.Step(this, dt, seconds, all);
        if (neighbour.here) all.Add(neighbour.One);
        askedSince += dt;
        if (Of(asked) == null) asked = Nobody;
        if (bearer != Nobody && Of(bearer) == null || other != Nobody && Of(other) == null) PutDown();
        if (Of(sleeve) == null && sleeve != Nobody)
        {
            chair.holds = false;
            sleeve = Nobody;
        }
        Sits();
        if (Borne && Of(bearer) is { } a && Of(other) is { } b) Both(dt, a, b);
        var by = chair.seated && Of(sitter) is { } sits ? sits : Beside();
        chair.Step(dt, by.at.x, by.at.z, by.yaw, minutes);
        if (chair.holds) sleeve = by.who;
        else if (chair.old != ChairOld.Rises) sleeve = Nobody;
        if (!chair.carried || Of(bearer) is not { } has) return;
        float s = Mathf.Sin(has.yaw), c = Mathf.Cos(has.yaw);
        chair.x = has.at.x + s * HollowChair.HoldsAhead;
        chair.z = has.at.z + c * HollowChair.HoldsAhead;
        chair.yaw = has.yaw + Mathf.PI;
        var ahead = new Vector3(has.at.x + s * HollowChair.SetsAhead, has.at.y, has.at.z + c * HollowChair.SetsAhead);
        if (Stands(ahead, has.at.y)) Clear(ahead, chair.yaw);
    }

    void Sits()
    {
        if (sitter != Nobody && !(Of(sitter) is { } was && was.sits && was.Off(chair.x, chair.z) < SeatWithin))
        {
            sitter = Nobody;
            chair.StandsUp();
        }
        if (sitter != Nobody || chair.old != ChairOld.Shows) return;
        foreach (var o in all)
            if (o.sits && o.Off(chair.x, chair.z) < SeatWithin)
            {
                sitter = o.who;
                chair.seated = chair.given = true;
                return;
            }
    }

    static Vector2 Held(Vector3 v) => Vector2.ClampMagnitude(new Vector2(v.x, v.z) / ChairForTwo.Pace, 1f);

    void Both(float dt, in ChairOne a, in ChairOne b)
    {
        if (!measured) (wasA, wasB, goesA, goesB, measured) = (a.at, b.at, Vector3.zero, Vector3.zero, true);
        float by = Mathf.Min(1f, dt / SmoothsOver);
        goesA = Vector3.Lerp(goesA, (a.at - wasA) / dt, by);
        goesB = Vector3.Lerp(goesB, (b.at - wasB) / dt, by);
        (wasA, wasB) = (a.at, b.at);
        Vector2 ga = Held(goesA), gb = Held(goesB);
        float d = two.mine - two.theirs;
        if (two.mine > 0f && two.theirs > 0f) two.theirs += (d - Mathf.Round(d)) * Mathf.Min(1f, dt * FallsIn);
        rocked += dt * 6.5f;
        bool falls = two.Step(dt, ga.x, ga.y, gb.x, gb.y);
        Vector3 to = b.at - a.at, at = a.at + to * (CarriesFrom / Between);
        float apart = Mathf.Sqrt(to.x * to.x + to.z * to.z), faces = apart > 0.05f ? Mathf.Atan2(-to.x, -to.z) : chair.yaw;
        chair.Borne(at.x, at.z, faces + two.sway * Rocks * Mathf.Sin(rocked));
        if (Stands(at, (a.at.y + b.at.y) * 0.5f)) Clear(at, faces);
        if (falls || apart > SlipsApart) PutDown();
    }

    public float Pace(int who, Vector3 going)
    {
        if (!Has(who)) return float.PositiveInfinity;
        if (!Borne) return HollowChair.CarryPace;
        if (Of(bearer) is not { } a || Of(other) is not { } b) return ChairForTwo.Pace;
        Vector3 to = who == bearer ? b.at - a.at : a.at - b.at;
        float apart = Mathf.Sqrt(to.x * to.x + to.z * to.z);
        return to.x * going.x + to.z * going.z >= 0f ? ChairForTwo.Pace : ChairForTwo.Pace * Mathf.Lerp(1f, LeastPace, (apart - WaitsFrom) / (WaitsMost - WaitsFrom));
    }

    public string Text()
    {
        var to = new StringBuilder();
        void N(float v) => to.Append(v.ToString("0.###", CultureInfo.InvariantCulture)).Append(' ');
        void B(bool v) => to.Append(v ? '1' : '0').Append(' ');
        void I(int v) => to.Append(v.ToString(CultureInfo.InvariantCulture)).Append(' ');
        var c = chair;
        foreach (int v in new[] { Format, day, sleeve, bearer, other, sitter, asked, letDown, (int)c.old, (int)c.mood, c.times, c.late }) I(v);
        foreach (bool v in new[] { c.carried, c.borne, c.holds, c.moved, c.seated, c.atWall, c.given, c.first, c.over, c.wasWarm, c.counted, c.judged, two != null, cleared }) B(v);
        foreach (float v in new[] { c.x, c.z, c.yaw, c.oldX, c.oldZ, c.oldYaw, c.since, c.warm, c.basked, c.dark, c.idle, c.turned, askedSince, clear.x, clear.y, clear.z, clearYaw }) N(v);
        foreach (float v in new[] { two?.sway ?? 0f, two?.mine ?? 0f, two?.theirs ?? 0f, two?.still ?? 0f, two?.stillToo ?? 0f }) N(v);
        neighbour.Tell(I, N);
        return to.ToString().TrimEnd();
    }

    public bool Read(string text)
    {
        var w = (text ?? "").Split(' ');
        int at = 0;
        var numbers = new float[w.Length];
        for (int i = 0; i < w.Length; i++)
            if (!float.TryParse(w[i], NumberStyles.Float, CultureInfo.InvariantCulture, out numbers[i]) || float.IsNaN(numbers[i]) || float.IsInfinity(numbers[i])) return false;
        if (w.Length != 48 + ChairNeighbour.Told || (int)numbers[0] != Format) return false;
        int I() => (int)numbers[at++];
        bool B() => numbers[at++] > 0.5f;
        float N() => numbers[at++];
        at = 1;
        (day, sleeve, bearer, other, sitter, asked, letDown) = (I(), I(), I(), I(), I(), I(), I());
        var c = Fresh();
        (c.old, c.mood, c.times, c.late) = ((ChairOld)Mathf.Clamp(I(), 0, (int)ChairOld.Shows), (ChairMood)Mathf.Clamp(I(), 0, (int)ChairMood.Rests), I(), I());
        (c.carried, c.borne, c.holds, c.moved, c.seated, c.atWall, c.given) = (B(), B(), B(), B(), B(), B(), B());
        (c.first, c.over, c.wasWarm, c.counted, c.judged) = (B(), B(), B(), B(), B());
        two = B() ? two ?? new ChairForTwo() : null;
        cleared = B();
        (c.x, c.z, c.yaw, c.oldX, c.oldZ, c.oldYaw) = (N(), N(), N(), N(), N(), N());
        (c.since, c.warm, c.basked, c.dark, c.idle, c.turned, askedSince) = (N(), N(), N(), N(), N(), N(), N());
        clear = new Vector3(N(), N(), N());
        clearYaw = N();
        float sway = N(), mine = N(), theirs = N(), still = N(), stillToo = N();
        if (two != null) (two.sway, two.mine, two.theirs, two.still, two.stillToo) = (sway, mine, theirs, still, stillToo);
        else measured = false;
        neighbour.Read(I, N);
        chair = c;
        return true;
    }
}
