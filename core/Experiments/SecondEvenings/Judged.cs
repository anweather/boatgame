// Whether an evening was worth a friend's time, by two tests. The way's own (WayTold.WorthPlaying): two kinds of new thing and no 90 minutes without any, asked only of evenings before the ship is ordered. The mended one, asked of all ten: at least three moments worth telling (a shore, a kind of island, a people, a thing met, built or bought; what one landing shows is one moment, a job done or a hill seen far off is none), no hour without one, and never more than ten minutes with nothing to do. And why a dull one was dull, one reason each, the first that fits.
using System;
using System.Collections.Generic;
using System.Linq;

public enum Dull
{
    NothingToDo,
    TooLongASail,
    NowhereNew,
    SameAgain,
    TooFew,
}

public static class Judged
{
    public const int LeastMoments = 3;
    public const double LongestGap = 60.0, LongestIdle = 10.0, OneMoment = 300.0, LongSail = 30.0;

    static readonly HashSet<string> NotTold = new() { "sighted", "ask", "city" };

    public static bool Told(string kind) => !NotTold.Contains(kind);

    public static IEnumerable<(WayTold w, int n)> Later(IEnumerable<WayTold> all) => all.SelectMany(w => Enumerable.Range(1, w.cuts.Count - 1).Where(w.Whole).Select(n => (w, n)));

    public static bool BeforeTheShip(WayTold w, int n) => !w.Ordered || w.Ends(n) <= w.orderedAt;

    static readonly HashSet<string> OldKinds = new() { "landed", "sighted", "ask", "weather", "raft", "ship", "city", "sea", "work", "boat" };

    public static bool WorthOld(WayTold w, int n)
    {
        var fresh = w.NewIn(n).Where(s => OldKinds.Contains(s.kind)).ToList();
        return fresh.Select(s => s.kind).Distinct().Count() >= 2 && Gap(w, n, fresh.Select(s => s.played)) < 90.0;
    }

    static double Gap(WayTold w, int n, IEnumerable<double> at)
    {
        double last = w.Began(n), most = 0.0;
        foreach (var t in at.Append(w.Ends(n)))
        {
            most = Math.Max(most, t - last);
            last = t;
        }
        return most / 60.0;
    }

    public static List<double> Moments(WayTold w, int n)
    {
        var at = new List<double>();
        foreach (var s in w.NewIn(n))
            if (Told(s.kind) && (at.Count == 0 || s.played - at[^1] >= OneMoment)) at.Add(s.played);
        return at;
    }

    public static double LongestWithout(WayTold w, int n) => Gap(w, n, Moments(w, n));

    public static double Idle(WayTold w, int n)
    {
        double most = 0.0, began = double.NaN, ended = double.NaN;
        foreach (var (played, minutes) in w.idle.Where(i => i.played >= w.Began(n) && i.played < w.Ends(n)))
        {
            if (double.IsNaN(began) || played - ended > OneMoment || w.paid.Exists(p => p.played > ended && p.played <= played)) began = played;
            ended = played + minutes * 60.0;
            most = Math.Max(most, (ended - began) / 60.0);
        }
        return most;
    }

    public static bool Worth(WayTold w, int n, double longest = LongestGap) => Moments(w, n).Count >= LeastMoments && LongestWithout(w, n) <= longest && Idle(w, n) <= LongestIdle;

    static double IdleInAll(WayTold w, int n) => w.idle.Where(i => i.played >= w.Began(n) && i.played < w.Ends(n)).Sum(i => i.minutes);

    static double LongestTrip(WayTold w, int n) => w.trips.Where(t => t.ended > w.Began(n) && t.began < w.Ends(n)).Select(t => (Math.Min(t.ended, w.Ends(n)) - Math.Max(t.began, w.Began(n))) / 60.0).DefaultIfEmpty(0.0).Max();

    public static Dull Why(WayTold w, int n)
    {
        if (Idle(w, n) > LongestIdle || IdleInAll(w, n) >= 20.0) return Dull.NothingToDo;
        if (LongestTrip(w, n) >= LongSail) return Dull.TooLongASail;
        if (w.cuts[n - 1].unseen == 0) return Dull.NowhereNew;
        return Moments(w, n).Count == 0 ? Dull.SameAgain : Dull.TooFew;
    }
}
