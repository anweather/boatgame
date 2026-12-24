// The voyage played from the first morning to the last picture by the game's own rules and no others: a crew of one or two, at an ordinary pace or slowly, on two clocks, the world's and the hours of play. This file holds the clocks, the work of a pair of hands, everybody sitting so that time runs by (SitTogether, PassingTime), a boat sailed in the world's own wind (Passage), and the book of chapters: when each began and ended, what the crew was at, what it waited for. The rest of it lies beside it: PlayedVoyageShip the coins and the ship, PlayedVoyageSong the five cities, PlayedVoyageHome the storm, everybody aboard and the landing.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class PlayedPace
{
    public string name = "ordinary";
    public float hands = 1f, looksAbout = 120f, sitsDown = 6f;
    public bool sits = true;

    public static readonly PlayedPace Ordinary = new(), Slow = new() { name = "slow", hands = 1.7f, looksAbout = 420f, sitsDown = 20f };
}

public sealed class PlayedChapter
{
    public string name;
    public double began, ended = double.NaN, worldBegan, worldEnded;
    public double longestWait;
    public string waitedFor = "";
    public readonly SortedDictionary<string, double> at = new(StringComparer.Ordinal);

    public string Doing => string.Join(", ", at.OrderByDescending(a => a.Value).Take(4).Select(a => $"{a.Key} {a.Value / 60.0:0} min"));

    public string Waited => longestWait < 60.0 ? "nothing" : $"{waitedFor}, {longestWait / 60.0:0} min";
}

public sealed partial class PlayedVoyage
{
    public const double LongestWait = 1800.0;
    public const float SitStep = 0.5f;
    public static readonly string[] Names = { "ann", "bo" };

    public readonly int seed, players;
    public readonly PlayedPace pace;
    public readonly List<PlayedChapter> chapters = new();
    public readonly List<string> log = new(), faults = new();
    public PaceSettings weather = InPlay();
    public double world, played;
    public Action<PlayedVoyage, string> border;

    double waiting;

    public PlayedVoyage(int seed, int players, PlayedPace pace)
    {
        this.seed = seed;
        this.players = players;
        this.pace = pace;
    }

    static PaceSettings InPlay()
    {
        var p = PaceSettings.Default;
        p[StormsAtHome.On] = 1f;
        p[SunPace.Slow] = SlowSun.Asked;
        return p;
    }

    public PlayedChapter Now => chapters.Count > 0 ? chapters[^1] : null;

    public double Hours => played / 3600.0;

    public float Hour => weather.HourAt(world, 0f, World.HomeCentre);

    public int Day => (int)Math.Floor(world / GameDay.Seconds);

    public void Say(string what) => log.Add(string.Format(CultureInfo.InvariantCulture, "{0,6:0.00} h  day {1,3} {2:00}:{3:00}  {4}", Hours, Day, (int)Hour, (int)(Hour % 1f * 60f), what));

    public void Fault(string what)
    {
        if (faults.Contains(what)) return;
        faults.Add(what);
        Say("FAULT " + what);
    }

    void Begins(string chapter)
    {
        Ends();
        chapters.Add(new PlayedChapter { name = chapter, began = played, worldBegan = world });
        Say("-- " + chapter);
        border?.Invoke(this, chapter);
    }

    void Ends()
    {
        if (Now == null || !double.IsNaN(Now.ended)) return;
        Now.ended = played;
        Now.worldEnded = world;
    }

    void Counts(string at, double seconds)
    {
        if (Now == null) return;
        Now.at[at] = (Now.at.TryGetValue(at, out double had) ? had : 0.0) + seconds;
    }

    void Runs(string at, double seconds, double worldSeconds)
    {
        played += seconds;
        world += worldSeconds;
        Counts(at, seconds);
        waiting = 0.0;
        Advances();
    }

    void Hands(string at, double seconds) => Runs(at, seconds * pace.hands, seconds * pace.hands);

    void Shared(string at, double seconds) => Hands(at, seconds / players);

    double nextLook;

    public void SitsUntil(double until, string waitsFor, Func<bool> or = null)
    {
        if (world >= until) return;
        double from = played;
        var seats = new SitTogether();
        double gone = 0.0;
        Hands("waiting", pace.sitsDown);
        while (world < until && (or == null || !or()))
        {
            seats.Seats(players, pace.sits ? players : 0, 0, SitStep);
            bool bed = Hour is >= 21f or < 5.5f;
            var stops = world >= nextLook && PassingTime.StormSigns(seed, World.HomeCentre, world, weather, 0f) ? PassingTime.Why.Sign : PassingTime.Why.None;
            if (world >= nextLook) nextLook = world + PassingTime.LooksEvery;
            double was = world, to = seats.StepAshore(players, pace.sits ? players : 0, bed && pace.sits ? players : 0, 0, stops, SitStep, PassingTime.FastestByDefault, world, Math.Min(until, PassingTime.NextLight(world, weather, 0f)));
            world = Math.Max(to, was + SitStep);
            played += SitStep;
            Counts("waiting", SitStep);
            Advances();
            gone += SitStep;
            if (!seats.passing.Held) continue;
            Hands("waiting", pace.sitsDown);
            seats = new SitTogether();
        }
        waiting += played - from;
        if (waiting > Now.longestWait) (Now.longestWait, Now.waitedFor) = (waiting, waitsFor);
        if (waiting > LongestWait) Fault($"{Now.name}: {waiting / 60.0:0} min with nothing to do but wait for {waitsFor}");
    }

    public double Next(float hour)
    {
        double at = world;
        for (int k = 0; k < 4000; k++, at += 5.0)
            if (Mathf.Abs(Mathf.DeltaAngle(weather.HourAt(at, 0f, World.HomeCentre) * 15f, hour * 15f)) < 1.6f) return at;
        throw new InvalidOperationException($"it is never {hour}");
    }
}
