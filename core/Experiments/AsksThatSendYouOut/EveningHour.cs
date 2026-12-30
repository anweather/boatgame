// One hour of an evening by its numbers (#1568): it begins when the two are home from their first voyage over the water, since before that they build, cross and carry the first parcel whatever the board says; the minutes under sail and how many of them over water they had crossed before, the shores stood on for the first time, the sights and the people new to them, the longest stretch with nothing new, what the board and the hands paid, how many of the shores were a kind of land the crew had stood on before (home, the wreck and the near isle are palms), and how far off and how many minutes under sail a voyage was.
using System;
using System.Collections.Generic;
using System.Linq;

public static class EveningHour
{
    public const double Hour = 3600.0;

    public static double Begins(PlayedVoyage v) => v.log.Where(l => l.Contains("Raft home:")).Select(l => double.Parse(l.Substring(0, 6)) * Hour).DefaultIfEmpty(Hour).First();

    static string LandOf(string shore) => shore.StartsWith("the ") && shore.Contains(" isle ") ? shore.Split(' ')[1] : "palms";

    public static List<string> Lands(PlayedVoyage v, double from, double to) => v.news.Firsts.Where(f => f.kind == NewKind.Place && f.what.Contains(" isle") && f.at > from && f.at <= to).Select(f => LandOf(f.what)).ToList();

    static int Again(PlayedVoyage v, double from, double to)
    {
        var stood = new HashSet<string>(Lands(v, 0.0, from)) { "palms" };
        return Lands(v, from, to).Count(land => !stood.Add(land));
    }

    static double KmOff(string trip) => trip.Contains(" km off") ? double.Parse(trip.Split(" km off")[0].Split(' ')[^1]) : trip.Contains("the near isle") ? World.Distance(IslandPlan.NearIsleCentre, World.HomeCentre) / 1000.0 : 0.0;

    static double[] Numbers(PlayedVoyage v)
    {
        double from = Begins(v), to = from + Hour;
        var news = v.news.Firsts.Where(f => f.at > from && f.at <= to).ToList();
        int Of(NewKind kind) => news.Count(f => f.kind == kind);
        var trips = v.trips.Where(t => t.at > from && t.at <= to).ToList();
        double last = from, longest = 0.0;
        foreach (var f in news)
        {
            longest = Math.Max(longest, f.at - last);
            last = f.at;
        }
        longest = Math.Max(longest, to - last);
        return new[] { v.news.SailedIn(from, to) / 60.0, v.news.AgainIn(from, to) / 60.0, Of(NewKind.Place), Of(NewKind.Sight), Of(NewKind.Person), longest / 60.0, v.paidAt.Where(p => p.at > from && p.at <= to).Sum(p => p.coins), Again(v, from, to), trips.Select(t => KmOff(t.what)).DefaultIfEmpty(0.0).Average(), v.news.SailedIn(from, to) / 60.0 / Math.Max(1, trips.Count), trips.Count };
    }

    static string Said(double[] n) => $"sailed {n[0]:0} min, {n[1]:0} of them over water crossed before; {n[2]:0.0} new shores, {n[3]:0.0} new sights, {n[4]:0.0} new people; {n[5]:0} min at most with nothing new; {n[6]:0} bronze; {n[7]:0.0} of the shores a kind stood on before; {n[10]:0.0} voyages, {n[8]:0.0} km off, {n[9]:0} min under sail each";

    public static string Of(PlayedVoyage v) => $"from {Begins(v) / Hour:0.00} h: {Said(Numbers(v))}";

    public static string Mean(IReadOnlyList<PlayedVoyage> all)
    {
        var each = all.Select(Numbers).ToList();
        return Said(Enumerable.Range(0, each[0].Length).Select(k => each.Average(n => n[k])).ToArray());
    }
}
