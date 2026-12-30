using System;
using System.Collections.Generic;

// The game's day in minutes of play (the owner's ruling, 2026-11-25, said once here when K17's pace met K22's economy, K27's provisions and G03's fish): the world's clock counts seconds of play; one game day is 20 minutes of it (a new world's pace, a board's day, a village's day of jobs, the economy's step, a day of a hireling's wages, a day of provisions); deadlines and spoiling are minutes of play, and a fresh fish keeps 90 of them, about four and a half game days. And the one rule for a clock that goes back: opening an earlier save moves the world's time back while the scene stays, so whoever remembers a moment of it (not before such a second, last at, until) is an IRemembersTime, says so to WentBack.Tells once, and is told by the clock (GameClock) before anything of the save is read; it forgets the moment, or moves it back by as much.
public static class GameDay
{
    public const float Minutes = 20f, FreshFishMinutes = 90f;
    public const double Seconds = Minutes * 60.0;

    public static double Of(double seconds) => seconds / Seconds;
}

public interface IRemembersTime
{
    void ClockWentBack(double was, double now);
}

public static class WentBack
{
    public const double By = 1.0;

    static readonly List<WeakReference<IRemembersTime>> all = new();

    public static void Tells(IRemembersTime one)
    {
        lock (all)
            if (all.RemoveAll(r => !r.TryGetTarget(out _)) >= 0 && !all.Exists(r => r.TryGetTarget(out var o) && o == one)) all.Add(new WeakReference<IRemembersTime>(one));
    }

    public static void Tell(double was, double now, Action<IRemembersTime, double, double> tells)
    {
        if (!(now < was - By)) return;
        WeakReference<IRemembersTime>[] told;
        lock (all) told = all.ToArray();
        foreach (var r in told)
            if (r.TryGetTarget(out var one)) tells(one, was, now);
    }
}
