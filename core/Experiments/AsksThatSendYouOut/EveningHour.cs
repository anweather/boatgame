// One hour of an evening by its numbers (#1568): it begins when the two are home from their first voyage over the water, since before that they build, cross and carry the first parcel whatever the board says; the minutes under sail and how many of them over water they had crossed before, the shores stood on for the first time, the sights and the people new to them, the longest stretch with nothing new, and what the board and the hands paid.
using System;
using System.Collections.Generic;
using System.Linq;

public static class EveningHour
{
    public const double Hour = 3600.0;

    public static double Begins(PlayedVoyage v) => v.log.Where(l => l.Contains("Raft home:")).Select(l => double.Parse(l.Substring(0, 6)) * Hour).DefaultIfEmpty(Hour).First();

    static double[] Numbers(PlayedVoyage v)
    {
        double from = Begins(v), to = from + Hour;
        var news = v.news.Firsts.Where(f => f.at > from && f.at <= to).ToList();
        int Of(NewKind kind) => news.Count(f => f.kind == kind);
        double last = from, longest = 0.0;
        foreach (var f in news)
        {
            longest = Math.Max(longest, f.at - last);
            last = f.at;
        }
        longest = Math.Max(longest, to - last);
        return new[] { v.news.SailedIn(from, to) / 60.0, v.news.AgainIn(from, to) / 60.0, Of(NewKind.Place), Of(NewKind.Sight), Of(NewKind.Person), longest / 60.0, v.paidAt.Where(p => p.at > from && p.at <= to).Sum(p => p.coins) };
    }

    static string Said(double[] n) => $"sailed {n[0]:0} min, {n[1]:0} of them over water crossed before; {n[2]:0.0} new shores, {n[3]:0.0} new sights, {n[4]:0.0} new people; {n[5]:0} min at most with nothing new; {n[6]:0} bronze";

    public static string Of(PlayedVoyage v) => $"from {Begins(v) / Hour:0.00} h: {Said(Numbers(v))}";

    public static string Mean(IReadOnlyList<PlayedVoyage> all)
    {
        var each = all.Select(Numbers).ToList();
        return Said(Enumerable.Range(0, each[0].Length).Select(k => each.Average(n => n[k])).ToArray());
    }
}
