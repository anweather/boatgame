using System.Collections.Generic;
using UnityEngine;

// The third note kept for a whole crew (brief 390, the study docs/design/cities/deep/third-note.md): a child who leaves a note free for anybody, one who hauls a net in time, one before a shut door, and the town at the hour its lamps are fed. Every machine steps it by the world's own clock, so that all of them hum the same at the same moment; what turns one of them is decided by the host alone and begins a little ahead, when a friend's machine has heard of it too. A new day finds them as they were the day before, changed only while nobody is near.
public struct ThirdOne
{
    public int who;
    public Vector3 at;
    public float ratio, loud, pace;
    public double since;
}

public enum ThirdState { Asks, Laughs, Hushed, Hauls, Full, Filled, Kept, Asleep }

public sealed partial class ThirdKeeping : IRemembersTime
{
    public const int Child = 0, Net = 1, Alone = 2, Three = 3, Nobody = -1, Format = 1, Wells = 4;
    public const float Ahead = 0.35f, SeenTo = 28f, Laughs = 3.8f, FullFor = 14f, NetDown = 7f, HushAfter = 5f, Judges = 0.5f, SungFor = 0.16f, SingsWithin = 9f, AskAgain = 1.2f, OpensAfter = 2f;
    const float Swims = 2.1f, SlowsAt = 0.9375f, SlowBy = 0.3125f, SlowRate = 1.68f;

    public static readonly Vector3[] Stations = { new(-16.55f, -16.95f, 8.52f), new(-21.6f, -17.6f, 9.4f), new(-24.6f, -18.4f, 9.9f), new(-16.8f, -22.6f, 11.6f) };
    public static readonly Vector3 NetAt = new(-27.2f, -18.7f, 8.3f), AloneAt = new(-13.2f, -24.45f, 8.85f), Door = new(-13.1f, -24.5f, 7.8f), Begins = new(-15.4f, -16.9f, 9.6f);
    static readonly int[] families = { 8, 0, ReefChord.Lacking }, places = { 2, 1, 0 };

    public sealed class Waiting
    {
        public ThirdState state, next;
        public double began, turns = double.MaxValue;
        public int day;

        public void Moves(double by) => (began, turns) = (began + by, Waits ? turns + by : turns);

        public void Goes(ThirdState to, double at) => (next, turns) = (to, at);

        public void Now(ThirdState to, double at) => (state, next, began, turns) = (to, to, at, double.MaxValue);

        public bool Turned(double clock)
        {
            if (clock < turns) return false;
            Now(next, turns);
            return true;
        }

        public bool Waits => turns < double.MaxValue;
    }

    sealed class Sings
    {
        public ThirdOne one;
        public readonly ThirdNoteLeft[] left = { new(), new(), new(), new() };
        public readonly float[] waits = new float[Wells];
        public int near;
        public bool here;
    }

    public readonly Waiting[] all = { new(), new(), new() };
    readonly Dictionary<int, Sings> sings = new();
    readonly List<int> gone = new();
    public int came, station, round, judged = -1;
    public float net, light;
    public double clock, townIn;
    public float? town;
    public bool changed;

    public ThirdKeeping(double clock, int day, bool night)
    {
        this.clock = clock;
        for (int i = 0; i < Three; i++) Fresh(i, day, night);
        WentBack.Tells(this);
    }

    public void ClockWentBack(double was, double now)
    {
        clock = now;
        townIn = 0.0;
        foreach (var one in all) one.Moves(now - was);
        changed = true;
    }

    public static float? TownSince(float hour, float hourSeconds)
    {
        float since = SlowSun.Now.ClockHoursBetween(DeepHearing.TownAt, Mathf.Repeat(hour, 24f)) * hourSeconds;
        return since >= 0f && since < ReefChord.TownSeconds ? since : null;
    }

    public static int Family(int i) => families[i];

    void Fresh(int i, int day, bool night)
    {
        all[i].day = day;
        all[i].Now(night ? ThirdState.Asleep : i == Net ? ThirdState.Hauls : ThirdState.Asks, clock);
        if (i == Child) came = station = round = 0;
        if (i == Net) (net, light, judged) = (0f, 0f, -1);
        Again(i);
        changed = true;
    }

    public int Free(int i) => i == Child ? places[round % Three] : 2;

    void Again(int i)
    {
        foreach (var s in sings.Values) Again(s, i);
    }

    void Again(Sings s, int i)
    {
        s.waits[i] = 0f;
        s.left[i].Begins(i < Three ? families[i] : ReefChord.Lacking, i < Three ? Free(i) : 2, i == Child && round == 0);
    }

    public float Since(int i) => (float)(clock - all[i].began);

    public ThirdState State(int i) => all[i].state;

    public Vector3 At(int i) => i == Net ? NetAt : i == Alone ? AloneAt : ChildAt(Since(Child), out _);

    static float Left(float whole, float t)
    {
        float far = Mathf.Max(whole - SlowsAt, 0f), slows = far / Swims;
        if (t < slows) return whole - Swims * t;
        return Mathf.Max(0f, (Mathf.Min(whole, SlowsAt) + SlowBy) * Mathf.Exp(-SlowRate * (t - slows)) - SlowBy);
    }

    public Vector3 ChildAt(float t, out Vector3 way)
    {
        way = Vector3.zero;
        var to = Stations[station];
        if (came == station) return to;
        var from = Stations[came];
        float whole = Vector3.Distance(from, to), off = Left(whole, t);
        if (off > 0.12f) way = (to - from) / whole;
        return to - (to - from) * (off / whole);
    }

    public bool ChildSwims
    {
        get
        {
            ChildAt(Since(Child), out var way);
            return way != Vector3.zero;
        }
    }

    public void Step(float dt, double now, int day, bool night, float? townHums, bool decides, List<ThirdOne> crew)
    {
        (clock, town) = (now, townHums);
        if (town == null) townIn = 0.0;
        Crew(crew);
        for (int i = 0; i < Three; i++)
        {
            if (decides && !Near(i)) Rests(i, day, night);
            if (all[i].Turned(clock)) Turned(i);
        }
        TimesOut();
        foreach (var s in sings.Values) Hears(s, dt, decides);
        if (!decides) return;
        Hauls();
        Hushes();
        Neighbours();
    }

    void Crew(List<ThirdOne> crew)
    {
        foreach (var s in sings.Values) s.here = false;
        foreach (var one in crew)
        {
            if (!sings.TryGetValue(one.who, out var s))
            {
                sings[one.who] = s = new Sings();
                for (int i = 0; i < Wells; i++) Again(s, i);
            }
            (s.one, s.here) = (one, true);
            s.near = 0;
            for (int i = 1; i < Three; i++) if (Metres(one, i) < Metres(one, s.near)) s.near = i;
        }
        gone.Clear();
        foreach (var (who, s) in sings) if (!s.here) gone.Add(who);
        foreach (int who in gone) sings.Remove(who);
    }

    float Metres(in ThirdOne one, int i) => Vector3.Distance(one.at, At(i));

    bool Near(int i)
    {
        foreach (var s in sings.Values) if (Metres(s.one, i) < SeenTo) return true;
        return false;
    }

    void Rests(int i, int day, bool night)
    {
        if (night == (all[i].state == ThirdState.Asleep) && (night || all[i].day == day)) return;
        Fresh(i, day, night);
    }

    void Turned(int i)
    {
        Again(i);
        changed = true;
        if (all[i].state == ThirdState.Laughs) came = station;
        if (i == Net && all[i].state == ThirdState.Hauls) (net, light, judged) = (0f, 0f, -1);
    }

    void TimesOut()
    {
        var c = all[Child];
        if (c.state == ThirdState.Laughs && Since(Child) > Laughs)
        {
            double at = c.began + Laughs;
            round++;
            came = station;
            if (station < 2) station++;
            c.Now(ThirdState.Asks, at);
            Turned(Child);
        }
        if (all[Net].state != ThirdState.Full || Since(Net) <= FullFor) return;
        all[Net].Now(ThirdState.Hauls, all[Net].began + FullFor);
        Turned(Net);
    }

    bool Answers(int i) => all[i].state is ThirdState.Asks or ThirdState.Kept && !(i == Child && ChildSwims);

    void Hears(Sings s, float dt, bool decides)
    {
        for (int i = 0; i < Three; i += 2)
        {
            if (!Answers(i)) continue;
            var l = s.left[i];
            bool kept = l.kept, filled = l.Step(dt, s.one.ratio, i == s.near && town == null ? s.one.loud : 0f, Metres(s.one, i), s.one.pace);
            if (l.filled && !all[i].Waits && (s.waits[i] += dt) > AskAgain) Again(s, i);
            if (!decides || all[i].Waits) continue;
            if (filled) Goes(i, i == Child ? ThirdState.Laughs : ThirdState.Filled);
            else if (i == Alone && l.kept && !kept && all[i].state == ThirdState.Asks) Goes(i, ThirdState.Kept);
        }
        if (town is not { } t)
        {
            if (s.left[Three].filled) Again(s, Three);
        }
        else if (ThirdNote.TownLacks(t) && townIn <= 0.0 && s.left[Three].Step(dt, s.one.ratio, s.one.loud, 0f, OpensAfter) && decides) (townIn, changed) = (clock + Ahead, true);
    }

    void Goes(int i, ThirdState to)
    {
        all[i].Goes(to, clock + Ahead);
        changed = true;
    }

    public (int turn, float t) Pull
    {
        get
        {
            float t = Mathf.Max(0f, Since(Net));
            int turn = Mathf.FloorToInt(t / ThirdNote.PullEvery);
            return (turn, t - turn * ThirdNote.PullEvery);
        }
    }

    void Hauls()
    {
        if (all[Net].state != ThirdState.Hauls || all[Net].Waits || !Near(Net)) return;
        var (turn, t) = Pull;
        if (turn == judged || t < ThirdNote.PullAt + Judges) return;
        (judged, light, changed) = (turn, 0f, true);
        if (town == null)
            foreach (var s in sings.Values) light = Mathf.Max(light, Pulls(s.one, turn));
        net = ThirdNote.Risen(net, light);
        if (net >= ThirdNote.NetDeep) Goes(Net, ThirdState.Full);
    }

    float Pulls(in ThirdOne one, int turn)
    {
        float since = (float)(one.since - all[Net].began) - turn * ThirdNote.PullEvery;
        if (since < 0f || !ThirdNote.Heard(1f, Metres(one, Net)) || clock - one.since < SungFor) return ThirdNote.Heard(one.loud, Metres(one, Net)) ? 0.2f : 0f;
        return ThirdNote.PullsWith(since, ThirdNote.Cents(one.ratio, ReefChord.Of(families[Net], 2)));
    }

    void Hushes()
    {
        var c = all[Child];
        if (all[Net].state != ThirdState.Full || Since(Net) < HushAfter || c.state != ThirdState.Asks || c.Waits || !Near(Child) || SungTo(Child)) return;
        came = station;
        station = Three;
        c.Now(ThirdState.Hushed, clock);
        changed = true;
    }

    void Neighbours()
    {
        if (town is not { } t || t < ReefChord.GapFilled || all[Alone].state is not (ThirdState.Asks or ThirdState.Kept) || all[Alone].Waits) return;
        Goes(Alone, ThirdState.Filled);
    }

    public bool SungTo(int i)
    {
        var best = Best(i);
        return best != null && best.own > 0f;
    }

    public ThirdNoteLeft Best(int i)
    {
        ThirdNoteLeft best = null;
        foreach (var s in sings.Values)
            if (best == null || Much(s.left[i]) > Much(best)) best = s.left[i];
        return best;
    }

    static float Much(ThirdNoteLeft l) => l.own > 0f ? 2f + l.gives : l.beside / ThirdNote.BesideLong;

    public Vector3? SingsTo(int i)
    {
        Sings best = null;
        foreach (var s in sings.Values)
            if (Metres(s.one, i) < SingsWithin && (best == null || Much(s.left[i]) - 0.1f * Metres(s.one, i) > Much(best.left[i]) - 0.1f * Metres(best.one, i))) best = s;
        return best?.one.at;
    }

    public float Drawn(int who, float ratio)
    {
        if (!sings.TryGetValue(who, out var s)) return ratio;
        if (town is { } t && ThirdNote.TownLacks(t)) return s.left[Three].Answers(ratio);
        return s.near != Net && Metres(s.one, s.near) < SingsWithin && Answers(s.near) ? s.left[s.near].Answers(ratio) : ratio;
    }

    public float TownTakes()
    {
        if (town is not { } t) return 0f;
        if (townIn > 0.0 && clock >= townIn && t < ReefChord.GapFilled + 6f) return 1f;
        float most = 0f;
        foreach (var s in sings.Values) if (s.one.loud > 0.2f) most = Mathf.Max(most, 0.8f * ThirdNote.InTown(s.one.ratio, t));
        return most;
    }
}
