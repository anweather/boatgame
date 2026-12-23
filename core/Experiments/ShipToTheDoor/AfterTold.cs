// What one crew's second half came to, kept as plain facts: each evening since the ship (its new things, the things of a kind never met before, the longest stretch with neither, how far from home, what could be lost), when each great moment came, and the last voyage.
using System;
using System.Collections.Generic;
using System.Linq;

public sealed class AfterEvening
{
    public double from, to;
    public List<(double played, string kind, string what)> seen = new();
    public List<(double played, string kind, string what)> firsts = new();
    public float farKm, newWaterKm, km;
    public int stake, cities, works, coins, lines, jobs;
    public double sailing, idle;

    public double Minutes => (to - from) / 60.0;

    static double Longest(IEnumerable<double> at, double from, double to)
    {
        double last = from, most = 0.0;
        foreach (double p in at.OrderBy(x => x))
        {
            most = Math.Max(most, p - last);
            last = p;
        }
        return Math.Max(most, to - last) / 60.0;
    }

    public double WithoutNew => Longest(seen.Select(s => s.played), from, to);

    public double WithoutAFirst => Longest(firsts.Select(s => s.played), from, to);

    public bool Whole => Minutes >= AfterTold.WholeFromMinutes;

    public bool WorthPlaying => seen.Select(s => s.kind).Distinct().Count() >= 2 && WithoutNew < 90.0;

    public bool Fresh => firsts.Count >= 2 && WithoutAFirst < 90.0;
}

public sealed class AfterTold
{
    public const double WholeFromMinutes = 90.0;

    public int seed, players;
    public string crew;
    public double launched = double.NaN, end;
    public List<AfterEvening> evenings = new();
    public SortedDictionary<string, double> at = new(StringComparer.Ordinal);
    public List<(double played, string theme, float km)> cities = new();
    public List<string> parts = new(), things = new();
    public double voyageMinutes, voyageWorldHours, voyageKm, voyageLastHours, loadingMinutes, landingMinutes;
    public int voyageNights, voyageStorms, homeCalls, homeJobsBeforeTheStorm, worksBeforeTheStorm, eveningsStormToEnd = -1;
    public List<(double played, string text)> log = new();

    public bool Launched => !double.IsNaN(launched);

    public double When(string what) => at.TryGetValue(what, out double p) ? p : double.NaN;

    public double Hours(string what) => (When(what) - launched) / 3600.0;

    public int EveningOf(double played) => double.IsNaN(played) ? -1 : 1 + evenings.FindLastIndex(e => e.from <= played);

    public bool Ended => at.ContainsKey("the lamp at the Door");
}
