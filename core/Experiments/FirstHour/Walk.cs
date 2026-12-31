// The first hour of a new game as its rules give it, half a second at a time (docs/work/reviews/first-hour): a crew of one or two that is told nothing wakes on the made cay, lays the raft, crosses, meets the squall, lands at the made village and does what it has been shown or told to do. The sun with its first day's wait (FirstDayWaits), where each of the village's people is and what they say to a hand raised (HomeVillageAlive, VillageTalking), the board, the stall and the shores (CrewAsks, NextShore, KnownIsles), the wind and the raft's measured speeds are the game's; how fast one reads, picks and looks is written below. This file: the clock, the crew's place, the village round them and the book of what was new.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public enum Kind { Sees, Does, Told, Given, Friend, Again, Waits }

public readonly record struct Moment(double played, float hour, Kind kind, string what, string where);

public sealed partial class Walk
{
    public const float Afoot = 3.2f, Laden = 0.65f, Tick = 0.5f, Beside = 1.6f;

    public static float Hour = 3600f;

    public readonly int seed, players;
    public readonly bool mended;
    public bool sits, sleeps, waits;
    readonly EveningKind? evening;
    public readonly List<Moment> book = new();
    public readonly List<(double played, float hour, int near, int village, float sun)> minutes = new();
    readonly HashSet<string> met = new(StringComparer.Ordinal);
    readonly PaceSettings pace = InPlay();
    readonly PeopleRows rows;
    readonly Dictionary<string, PersonFrame> frames;
    readonly PersonActing acting;
    readonly SpokenBook spoken = new();
    public readonly IslandPlan home, cay;
    public readonly HomeVillagePlan plan;

    public double world, played;
    double shift;
    public bool underWay;
    public Vector2 at;
    Vector2 looks = Vector2.up;
    bool hand;
    HomeVillageAlive alive;
    VillageTalking talking;
    TalkRound round;
    public bool ashoreAtHome;
    string where = "the waking island";

    static PaceSettings InPlay()
    {
        var p = PaceSettings.Default;
        p[StormsAtHome.On] = 1f;
        p[SunPace.Slow] = SlowSun.Asked;
        return p;
    }

    public static string Repository()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return d.FullName;
    }

    public Walk(int seed, int players, bool sits, bool waits, bool mended, EveningKind? evening = null)
    {
        this.evening = evening;
        (this.seed, this.players, this.sits, this.sleeps, this.waits, this.mended) = (seed, players, sits, sits, waits, mended);
        string people = Path.Combine(Repository(), "unity", "Assets", "Boat", "People");
        rows = new PeopleRows(File.ReadAllText(Path.Combine(people, "people.txt")), File.ReadAllText(Path.Combine(people, "parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(Path.Combine(people, "bodies.txt")));
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(Path.Combine(people, "Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        acting = new PersonActing(moves);
        home = IslandPlan.Home(seed);
        cay = IslandPlan.MakeWreck(seed, home, true);
        plan = HomeVillageLaid.PlanOf(home);
        at = cay.village;
        Sun();
    }

    void Sun()
    {
        if (!underWay && world < FirstDayWaits.MostSeconds) shift = FirstDayWaits.Waits(world, pace.startHour, pace.DaySeconds);
        SlowSun.Use(new SlowSun(SlowSun.Asked, shift / 24.0, pace[SunPace.NightPace]));
    }

    public float SkyHour => TalkSettings.InPlay.HourAt(world);

    public bool Dark => SkyHour is < 5.5f or > 18.8f;

    float SunHigh => Mathf.Asin(Mathf.Clamp(Sky.SunDirection(SkyHour, Warmth.Latitude(at.y)).y, -1f, 1f)) * Mathf.Rad2Deg;

    public bool Meets(Kind kind, string what)
    {
        bool first = met.Add(what);
        book.Add(new Moment(played, SkyHour, first ? kind : Kind.Again, what, where));
        return first;
    }

    public void Notes(Kind kind, string what) => book.Add(new Moment(played, SkyHour, kind, what, where));

    double nextMinute, nextTalk;

    public bool Over => played >= Hour;

    public void Passes(double seconds, double times = 1.0)
    {
        for (double left = seconds; left > 1e-6 && !Over;)
        {
            double step = Math.Min(left, Tick);
            left -= step;
            played += step;
            world += step * times;
            Sun();
            asks?.Advance(world);
            if (ashoreAtHome) Lives();
            if (ashoreAtHome) Night();
            if (played < nextMinute) continue;
            nextMinute = (Math.Floor(played / 60.0) + 1.0) * 60.0;
            minutes.Add((played, SkyHour, ashoreAtHome ? About(20f) : 0, ashoreAtHome ? About(110f) : 0, SunHigh));
        }
    }

    public void Goes(Vector2 to, float share = 1f)
    {
        var way = to - at;
        if (way.sqrMagnitude < 0.01f) return;
        looks = way.normalized;
        var from = at;
        float metres = ashoreAtHome ? HomeVillageWalks.Walk(plan, from, to) : way.magnitude;
        double takes = metres / (Afoot * share);
        for (double gone = 0.0; gone < takes && !Over; gone += Tick)
        {
            at = Vector2.Lerp(from, to, (float)((gone + Tick) / takes));
            Passes(Math.Min(Tick, takes - gone));
            if (ashoreAtHome && !hand && talking.TalksWith(0) is >= 0 and var calls && answered.Add(calls * 64 + alive.day)) Answers(calls);
        }
        at = to;
    }

    readonly HashSet<int> answered = new();

    static int Mornings(TalkSettings s, double world) => (int)s.Day(world);

    void Village()
    {
        int day = Mornings(TalkSettings.InPlay, world);
        if (alive != null && alive.day == day) return;
        var middle = World.Of(plan.site.middle);
        crowd ??= HomeVillageAlive.Crowd(Town(), plan);
        var sky = Skies(seed, middle, day, pace);
        alive = HomeVillageAlive.Of(plan, crowd, rows, frames, day, sky, firstLanding: mended);
        VillageDay.Lay(alive, Showers(seed, middle, day, pace), null);
        alive.NightLaid();
        talking = new VillageTalking(alive, acting, spoken, who => asks?.hands.Of(who));
        round = talking.round;
        round.saysHowTimePasses = mended;
        if (evening is { } kind) Beasts(kind);
    }

    static CityCrowd crowd;

    public static Func<int, Vector2, int, PaceSettings, DaySky> Skies = (world, middle, day, pace) => TalkTowns.SkyOf(world, middle, day, TalkSettings.Default, pace);

    public static Func<int, Vector2, int, PaceSettings, VillageSky> Showers = (world, middle, day, pace) => VillageSky.Of(world, middle, day, TalkSettings.Default, pace);

    TalkTown Town()
    {
        var town = TalkTowns.Home(plan, null);
        TalkTowns.Sea(town, seed, null);
        return town;
    }

    float Seconds => alive.SecondsAt(SkyHour);

    public int About(float within)
    {
        Village();
        int many = 0;
        foreach (var p in alive.life.people)
        {
            var n = alive.life.Now(p, Seconds);
            if (n.seen && TalkShown.MoodOf(n, false, false) != TalkMood.Asleep && (new Vector2(n.at.x, n.at.z) - at).magnitude <= within) many++;
        }
        return many;
    }

    readonly HashSet<int> heardOf = new();
    public readonly HashSet<string> worthTelling = new(StringComparer.Ordinal);
    int holds;

    readonly Queue<string> wordsHeard = new();

    void Lives()
    {
        Village();
        if (world < nextTalk) return;
        nextTalk = world + 0.2;
        var hearers = new List<Hearer> { new() { id = 0, at = at, facing = looks, waving = hand, holds = holds } };
        if (players > 1) hearers.Add(new Hearer { id = 1, at = at + new Vector2(looks.y, -looks.x) * Beside, facing = looks });
        round.lacks = mended ? FirstHour.AtTheDock(!masted, CrewLacks.Wood, false) : CrewLacks.Wood;
        foreach (var s in talking.Decide(world, Seconds, hearers))
        {
            talking.Hear(s, world, Seconds);
            if (!s.IsLine || !s.read && s.to < KnownHere.Neighbour) continue;
            var line = s.Said(alive.Folk, plan.site.middle, round.settings, who => asks?.hands.Of(who));
            if (line == null || string.IsNullOrEmpty(line.words)) continue;
            string name = alive.Folk.people[s.person].name;
            wordsHeard.Enqueue(line.words);
            toldAWay |= line.kind == TalkKind.Shore;
            if (line.kind == TalkKind.Shore) heardOf.Add(line.about);
            toldOfTheMast |= line.kind == TalkKind.First && mended && !spoken.Has(FirstHour.ToldToSit) && !spoken.Has(FirstHour.ToldOfTheNight);
            sits |= spoken.Has(FirstHour.ToldToSit);
            if (spoken.Has(FirstHour.ToldOfTheNight)) sleeps = waits = true;
            if (line.kind is TalkKind.Shore or TalkKind.Wonders or TalkKind.Settles or TalkKind.Knows or TalkKind.First) worthTelling.Add($"{name}: \"{line.words}\"");
            Meets(line.kind is TalkKind.Wonders or TalkKind.Settles or TalkKind.Knows ? Kind.Friend : Kind.Told, $"{name}: \"{line.words}\"");
        }
    }

    public int Nearest(float within, bool asleepToo = false)
    {
        Village();
        int who = -1;
        foreach (var p in alive.life.people)
        {
            var n = alive.life.Now(p, Seconds);
            var mood = TalkShown.MoodOf(n, HomeCast.All[p.index].mother >= 0, false);
            if (!n.seen || !TalkRound.Answers(mood) && !(asleepToo && mood == TalkMood.Asleep) || mood == TalkMood.Child) continue;
            float far = (new Vector2(n.at.x, n.at.z) - at).magnitude;
            if (far < within) (who, within) = (p.index, far);
        }
        return who;
    }

    public Vector2 PlaceOf(int who)
    {
        var n = alive.life.Now(alive.life.people[who], Seconds);
        return new Vector2(n.at.x, n.at.z);
    }

    public bool Talks(float walks, double atMost = 45.0)
    {
        int who = Nearest(walks);
        if (who < 0) return false;
        for (int k = 0; k < 40 && (PlaceOf(who) - at).magnitude > 3f && !Over; k++)
        {
            var to = PlaceOf(who);
            if (!alive.life.Now(alive.life.people[who], Seconds).seen) return false;
            Goes(at + (to - at) * Mathf.Min(1f, 4f / (to - at).magnitude));
        }
        answered.Add(who * 64 + alive.day);
        Listens(who, atMost);
        return true;
    }

    void Answers(int who)
    {
        Meets(Kind.Friend, "somebody speaks first, and a hand is raised back");
        Listens(who, 45.0);
    }

    void Listens(int who, double atMost)
    {
        looks = (PlaceOf(who) - at).normalized;
        hand = true;
        wordsHeard.Clear();
        double from = played, last = played;
        while (played - from < atMost && played - last < 12.0 && !Over)
        {
            Passes(Tick);
            looks = (PlaceOf(who) - at).normalized;
            if (wordsHeard.Count == 0) continue;
            wordsHeard.Clear();
            last = played;
        }
        hand = false;
        Passes(3.0);
    }

    public static string Minute(double seconds) => (seconds / 60.0).ToString("0.0", CultureInfo.InvariantCulture);
}
