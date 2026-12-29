// Hold the rope kept for a whole crew (brief 389): RopeRound is the rule of the rope; here is who of the crew has it in the hands, who is tied on in her stead, what a hand that closes means where it closes, how one's feet go with a rope in the hands, who wears the thread, what happens when somebody goes away or nobody comes, and what the next days are. A thread is a player's for good and is known again by the player's lasting key; it and the day the gutter was hung are in the save (Saved), a rope in the hands is not. Metres are counted from the kerb where the beam begins: aside along the street, back away from the drop. The machine that decides steps it and tells it as numbers; the others go by what they are told and step only what cannot wait: their own feet, and a fall under way.
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public struct RopeOne
{
    public int who;
    public float aside, back, high, yaw;

    public readonly float Off(float x, float z) => Mathf.Sqrt((aside - x) * (aside - x) + (back - z) * (back - z));

    public readonly bool Faces(float x, float z)
    {
        float off = Off(x, z);
        return off < 0.3f || (Mathf.Sin(yaw) * (x - aside) + Mathf.Cos(yaw) * (z - back)) / off > RopeKeeping.Before;
    }
}

[System.Flags]
public enum RopeHands { None = 0, Left = 1, Right = 2, Leans = 4, Sits = 8, Crouches = 16, Out = 32, In = 64 }

public sealed class RopeKeeping
{
    public const int Format = 1, Runs = 3, Nobody = -1;
    const string BetweenWords = "|";
    const string NeverHung = "-";
    public const float Near = 5.5f, Comes = 9f, HandsTo = 2.7f, ByAHolder = 2.2f, ToHer = 2.4f, ToTheLoop = 2.2f, Before = 0.55f, LetsGoAt = 8f, From = 6.5f, To = 18.5f, LoopFrom = 6.2f, AsksFrom = 7.2f, TiesFor = 4f, GoesHome = 30f, RunsOn = 400f, LongStep = 0.05f, MostSteps = 40f;
    public const float Taut = 0.05f, Pulls = 25f, StaysDown = 60f, WithIt = 0.7f, BackWithIt = 0.55f, Backs = 0.25f, RoomBehind = 3.2f, Kerb = 0.38f, TugsTo = 3.8f;

    public RopeRound round = new();
    public int day, hungOn = int.MinValue;
    public bool offered;
    public float falls = 1f;
    public readonly HashSet<int> threads = new();
    readonly HashSet<int> had = new();
    readonly SortedSet<string> wear = new(System.StringComparer.Ordinal);
    readonly Dictionary<int, RopeHands> hands = new(), was = new();
    readonly RopeHolder feet = new();
    readonly List<int> gone = new();
    float unseen;

    public RopeKeeping(int day) => this.day = day;

    public bool Hung => hungOn != int.MinValue;

    public bool Works(float hour) => Hung || round.stage > RopeStage.Offers || round.holders.Count > 0 || hour >= From && hour <= To;

    public bool Out(int who) => who != Nobody && round.outer == who && (round.stage < RopeStage.Thread || round.stage is RopeStage.Caught or RopeStage.Alone);

    public bool Holds(int who) => !round.lies && round.stage < RopeStage.Thread && round.Holder(who) is { } h && h.Closed > 0;

    public bool Tied(int who) => Out(who) || round.stage <= RopeStage.Returns && round.Holder(who) != null;

    public bool Ties => round.outer >= 0 && round.stage == RopeStage.Goes && round.gust.many == 0 && round.since < TiesFor;

    public float Slides(int who) => round.Holder(who) != null && Holds(who) ? feet.slides : 0f;

    public (float aside, float back) Her => round.stage switch
    {
        RopeStage.Sits => (-1.1f, 0.42f),
        _ when round.outer >= 0 && round.stage >= RopeStage.Goes => (-1.35f, 0.55f),
        _ => (0f, -round.outBy),
    };

    static int Many(RopeHands h) => ((h & RopeHands.Left) != 0 ? 1 : 0) + ((h & RopeHands.Right) != 0 ? 1 : 0);

    public RopeOne? Free(IReadOnlyList<RopeOne> crew)
    {
        RopeOne? first = null;
        foreach (var o in crew)
            if (o.Off(0f, 0f) < Near && round.Holder(o.who) == null && (first is not { } f || o.who < f.who)) first = o;
        return first;
    }

    public bool HoldsOutTheLoop => offered && round.outer < 0 && round.holders.Count == 1 && (round.stage == RopeStage.Looks || round.StillOnTheBoards);

    bool WouldGo(in RopeOne o)
    {
        var (x, z) = Her;
        return HoldsOutTheLoop && round.Holder(o.who) == null && o.Off(x, z) < ToTheLoop && o.Faces(x, z);
    }

    bool WouldAsk(in RopeOne o)
    {
        var (x, z) = Her;
        return round.stage == RopeStage.Sits && o.Off(x, z) < ToHer;
    }

    bool WouldTake(in RopeOne o)
    {
        if (round.stage < RopeStage.Offers || round.stage > RopeStage.Returns || round.Holder(o.who) != null || round.outer == o.who) return false;
        var (x, z) = Her;
        if (Mathf.Min(o.Off(x, z), o.Off(0f, 1f)) < HandsTo) return true;
        foreach (var h in round.holders)
            if (o.Off(h.aside, h.back) < ByAHolder) return true;
        return false;
    }

    public Vector3? Reaches(in RopeOne o)
    {
        var (x, z) = Her;
        if (WouldAsk(o)) return new Vector3(x, 0.7f, z);
        if (WouldGo(o)) return new Vector3(x + Mathf.Sin(o.yaw) * -0.3f, 1.1f, z - Mathf.Cos(o.yaw) * 0.3f);
        if (!WouldTake(o)) return null;
        if (round.holders.Count == 0 || round.lies) return round.stage == RopeStage.Offers ? new Vector3(x, 1.1f, z) : new Vector3(0.3f, 0.1f, 0.6f);
        var h = round.First;
        return new Vector3(h.aside, 1f, h.back + 0.35f);
    }

    public void Hand(int who, RopeHands now) => hands[who] = now;

    void Asks(in RopeOne o)
    {
        var now = hands.TryGetValue(o.who, out var h) ? h : RopeHands.None;
        bool pressed = Many(now) > Many(was.TryGetValue(o.who, out var before) ? before : RopeHands.None);
        was[o.who] = now;
        if (round.outer == o.who)
        {
            round.go = (now & RopeHands.Out) != 0 ? 1f : (now & RopeHands.In) != 0 ? -1f : 0f;
            (round.crouches, round.handsOn) = ((now & RopeHands.Crouches) != 0, Many(now) == 2);
            if (pressed && round.stage == RopeStage.Goes && round.outBy < TugsTo) round.tugs++;
            return;
        }
        if (round.Holder(o.who) is { } has)
        {
            bool over = round.stage >= RopeStage.Thread && round.stage != RopeStage.Caught;
            if (over && Many(now) == 0 || o.Off(0f, 0f) > LetsGoAt) round.Leaves(o.who);
            else Given(has, o, now);
            return;
        }
        if (pressed && WouldAsk(o)) round.Asks();
        else if (pressed && WouldGo(o)) round.GoesOut(o.who);
        else if ((pressed || round.stage == RopeStage.Offers && round.since < 0.4f && Many(now) > 0) && WouldTake(o) && round.Takes(o.who) is { } takes) Given(takes, o, now);
    }

    static void Given(RopeHolder h, in RopeOne o, RopeHands now)
    {
        (h.aside, h.back) = (o.aside, o.back);
        (h.left, h.right, h.leans, h.sits) = ((now & RopeHands.Left) != 0, (now & RopeHands.Right) != 0, (now & RopeHands.Leans) != 0, (now & RopeHands.Sits) != 0);
    }

    static bool Here(IReadOnlyList<RopeOne> crew, int who)
    {
        for (int i = 0; i < crew.Count; i++)
            if (crew[i].who == who) return true;
        return false;
    }

    void Forgets(IReadOnlyList<RopeOne> crew)
    {
        gone.Clear();
        foreach (var h in round.holders)
            if (!Here(crew, h.id)) gone.Add(h.id);
        if (round.outer >= 0 && !Here(crew, round.outer)) gone.Add(round.outer);
        foreach (int who in gone)
        {
            round.Leaves(who);
            hands.Remove(who);
            was.Remove(who);
        }
    }

    public void Becomes(int me, int now)
    {
        gone.Clear();
        foreach (var h in round.holders)
            if (h.id != me) gone.Add(h.id);
        if (round.outer >= 0 && round.outer != me) gone.Add(round.outer);
        foreach (int who in gone) round.Leaves(who);
        if (round.Holder(me) is { } mine) mine.id = now;
        if (round.outer == me) round.outer = now;
        Only(threads, me, now);
        Only(had, me, now);
        bool held = hands.TryGetValue(me, out var closed);
        hands.Clear();
        was.Clear();
        if (held) hands[now] = was[now] = closed;
    }

    public void Knows(int who, string key)
    {
        if (string.IsNullOrEmpty(key)) return;
        if (threads.Contains(who)) wear.Add(key);
        else if (wear.Contains(key)) threads.Add(who);
    }

    public void GoesOnFrom(RopeKeeping before)
    {
        Hears(before.Told());
        foreach (string key in before.wear) wear.Add(key);
    }

    public string Saved()
    {
        if (!Hung && wear.Count == 0) return "";
        var words = new List<string> { Hung ? hungOn.ToString(CultureInfo.InvariantCulture) : NeverHung };
        foreach (string key in wear) words.Add(key);
        return string.Join(BetweenWords, words.ToArray());
    }

    public void Opens(string saved, int today)
    {
        threads.Clear();
        wear.Clear();
        hands.Clear();
        hungOn = int.MinValue;
        Anew();
        day = today;
        if (string.IsNullOrEmpty(saved)) return;
        var words = saved.Split('|');
        for (int i = 1; i < words.Length; i++) wear.Add(words[i]);
        if (!int.TryParse(words[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int hung)) return;
        hungOn = hung;
        Morning(today);
    }

    static void Only(HashSet<int> of, int me, int now)
    {
        bool mine = of.Contains(me);
        of.Clear();
        if (mine) of.Add(now);
    }

    bool AtRest => Hung && round.stage == RopeStage.Done || round.stage is RopeStage.Ties or RopeStage.Sits or RopeStage.Tomorrow || round.stage == RopeStage.Offers && round.holders.Count == 0;

    void Morning(int today)
    {
        day = today;
        if (Hung && today - hungOn < Runs && today >= hungOn)
        {
            round = Running();
            return;
        }
        hungOn = int.MinValue;
        Anew();
    }

    void Anew()
    {
        round = new RopeRound();
        offered = false;
        falls = 1f;
        had.Clear();
        was.Clear();
    }

    static RopeRound Running() => new() { stage = RopeStage.Done, since = RunsOn, hung = 1f, water = RunsOn, held = true, slips = 1, lifts = 3 };

    public void Step(float dt, int today, float hour, IReadOnlyList<RopeOne> crew)
    {
        bool near = false;
        int by = 0;
        foreach (var o in crew)
        {
            if (o.Off(0f, 0f) < Comes) near = true;
            if (o.Off(0f, 0f) < Near) by++;
        }
        unseen = near ? 0f : unseen + dt;
        if (today != day && (AtRest || !near)) Morning(today);
        Forgets(crew);
        if (Hung && round.stage == RopeStage.Done)
        {
            Goes(dt);
            return;
        }
        if (round.stage == RopeStage.Offers && round.holders.Count == 0 && (unseen > GoesHome || !Works(hour))) Anew();
        if (round.stage == RopeStage.Ties && (!near || !Works(hour))) return;
        round.friends = by - 1;
        foreach (var o in crew) Asks(o);
        Goes(dt);
        Marks(crew);
    }

    void Goes(float dt)
    {
        int steps = Mathf.Max(1, Mathf.CeilToInt(Mathf.Min(dt / LongStep, MostSteps)));
        dt = Mathf.Min(dt, LongStep * MostSteps) / steps;
        var before = round.stage;
        for (int i = 0; i < steps && dt > 0f; i++) round.Step(dt);
        if (before != RopeStage.Slips && round.stage == RopeStage.Slips) falls = (round.First?.aside ?? 1f) < 0f ? -1f : 1f;
    }

    void Marks(IReadOnlyList<RopeOne> crew)
    {
        if (round.stage == RopeStage.Offers) offered = false;
        if (round.stage == RopeStage.Looks && round.since > AsksFrom && round.holders.Count == 1 && Free(crew) != null) offered = true;
        if (round.stage is >= RopeStage.Slips and <= RopeStage.Hooked)
        {
            foreach (var h in round.holders)
                if (h.Closed > 0) had.Add(h.id);
            if (round.outer >= 0) had.Add(round.outer);
        }
        if (round.stage != RopeStage.Done || Hung) return;
        hungOn = day;
        foreach (int who in had) threads.Add(who);
    }

    public bool Has(int who) => had.Contains(who);

    public Vector2 Walks(in RopeOne o, Vector2 goes, bool sits, float dt, out bool leans)
    {
        leans = false;
        var mine = round.Holder(o.who);
        if (mine == null || !Holds(o.who))
        {
            feet.slides = 0f;
            return goes;
        }
        bool taut = round.Slack < Taut || mine.pull > Pulls, away = goes.y > Backs;
        leans = away && taut && !sits;
        (feet.back, feet.aside, feet.left, feet.right, feet.leans, feet.sits, feet.pull) = (o.back, o.aside, mine.left, mine.right, leans, sits, mine.pull);
        feet.Slides(dt, round.gust.Here);
        float x = sits || leans ? 0f : goes.x * WithIt, z = sits ? 0f : goes.y * WithIt;
        if (z > 0f) z = taut || o.back > RoomBehind ? 0f : z * BackWithIt;
        if (round.Slack < Taut && x != 0f)
        {
            float to = Away(o.aside + x * dt, o.back + z * dt);
            if (to > Away(o.aside, o.back)) x = 0f;
        }
        z -= feet.slides;
        if (feet.slides > 0f && !sits) x -= Mathf.Sign(o.aside) * Mathf.Min(0.3f, Mathf.Abs(o.aside)) * feet.slides * 0.6f;
        if (o.back < Kerb && z < 0f) z = 0f;
        return new Vector2(x, z);
    }

    float Away(float aside, float back) => HeldRope.Away(back, aside, round.outBy);

    public bool DraggedDown(int who) => Holds(who) && feet.sits;

    public bool StaysSeated(int who, bool away) => Holds(who) && (away || round.Holder(who).pull >= StaysDown);

    public float[] Told()
    {
        var all = new List<float> { Format, day, Hung ? hungOn : -1f, offered ? 1f : 0f, falls, threads.Count, had.Count, round.holders.Count };
        foreach (int who in threads) all.Add(who);
        foreach (int who in had) all.Add(who);
        foreach (var h in round.holders) all.AddRange(new[] { h.id, h.back, h.aside, (h.left ? 1 : 0) + (h.right ? 2 : 0) + (h.leans ? 4 : 0) + (h.sits ? 8 : 0), h.pull, h.heat });
        all.AddRange(round.Told());
        return all.ToArray();
    }

    const int Head = 8, OfAHolder = 6;
    static readonly int ofARound = new RopeRound().Told().Length;

    public bool Hears(float[] t)
    {
        if (t == null || t.Length < Head || (int)t[0] != Format) return false;
        foreach (float v in t)
            if (float.IsNaN(v)) return false;
        int wear = (int)t[5], held = (int)t[6], holds = (int)t[7];
        if (wear < 0 || held < 0 || holds < 0 || t.Length != Head + wear + held + holds * OfAHolder + ofARound) return false;
        (day, hungOn, offered, falls) = ((int)t[1], t[2] < 0f ? int.MinValue : (int)t[2], t[3] > 0.5f, t[4]);
        int at = Head;
        threads.Clear();
        had.Clear();
        for (int i = 0; i < wear; i++) threads.Add((int)t[at++]);
        for (int i = 0; i < held; i++) had.Add((int)t[at++]);
        round.holders.Clear();
        for (int i = 0; i < holds; i++, at += OfAHolder)
        {
            int bits = (int)t[at + 3];
            round.holders.Add(new RopeHolder { id = (int)t[at], back = t[at + 1], aside = t[at + 2], left = (bits & 1) != 0, right = (bits & 2) != 0, leans = (bits & 4) != 0, sits = (bits & 8) != 0, pull = t[at + 4], heat = t[at + 5] });
        }
        var told = new float[ofARound];
        System.Array.Copy(t, at, told, 0, ofARound);
        round.Hears(told);
        return true;
    }

    public void Follows(float dt, int me)
    {
        round.since += dt;
        round.now += dt;
        round.gust.Step(dt);
        if (round.water > 0f) round.water += RopeRound.WaterRuns * dt;
        if (round.stage is RopeStage.Slips or RopeStage.Hangs && round.drop > 0f) round.drop = Mathf.Clamp(round.drop + round.falling * dt, 0.01f, RopeRound.Second);
        if (round.Holder(me) is not { } mine || !hands.TryGetValue(me, out var now)) return;
        (mine.left, mine.right) = ((now & RopeHands.Left) != 0, (now & RopeHands.Right) != 0);
    }
}
