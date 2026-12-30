using System.Collections.Generic;
using UnityEngine;

// An ask from the board said aloud (D50): what is wanted and where, made from the ask's own steps (how many of what, given or got at which place, by its kind), by when in the world's own terms under the town's own sky (by noon, by dusk, before the next market, within so many days: the latest such moment that is not past the ask's deadline, so the words never promise more time than the board gives), and what it pays in coins and goods, said as words. The asker holds out their city's token while they say it; a hand that takes the token takes the ask.
public sealed class SpokenAsk
{
    public Ask ask;
    public string want, pays, byKey;
    public int days;
    public double byTime = double.PositiveInfinity;
    public readonly List<int> places = new();
    public readonly List<int> numbers = new();

    public string By(CityVoice v)
    {
        string f = v.by.TryGetValue(byKey, out var w) ? w : byKey;
        return days == 1 && f.StartsWith("within {n} ") ? $"within a {f.Substring("within {n} ".Length).TrimEnd('s')}" : f.Replace("{n}", TalkWords.Number(days));
    }

    public static SpokenAsk Of(Ask ask, TalkTown town, double now, TalkSettings s)
    {
        var a = new SpokenAsk { ask = ask, pays = TalkWords.Reward(ask.reward) };
        a.want = Want(ask, town, a);
        When(a, ask.DueBy(now), now, town.centre, s);
        return a;
    }

    static string Where(TalkTown town, int place, SpokenAsk a)
    {
        if (place == Deed.Anywhere || place == Deed.AtSea) return null;
        if (!a.places.Contains(place)) a.places.Add(place);
        return town.NameOf(place);
    }

    static string Count(int n, SpokenAsk a)
    {
        a.numbers.Add(n);
        return TalkWords.Number(n);
    }

    static string Want(Ask ask, TalkTown town, SpokenAsk a)
    {
        AskStep Step(int k) => k < ask.steps.Count ? ask.steps[k] : null;
        var s0 = Step(0);
        var s1 = Step(1);
        string To(AskStep st) => st != null && st.where != ask.giver ? Where(town, st.where, a) : null;
        switch (ask.archetype)
        {
            case "fetch":
                return $"{Count(s0.need, a)} {s0.what} brought here";
            case "gather":
                return $"{Count(s0.need, a)} {s0.what} gathered off our own shore";
            case "carry":
                return $"a parcel taken to {To(s1) ?? "them over the water"}";
            case "ferry":
                return $"me taken across to {To(s1) ?? "the next island"}";
            case "find":
                return $"where the birds go at dusk found, out past {Where(town, s0.where, a)}";
            case "chart":
                return s0.need >= 100 ? $"the shore of {Where(town, s0.where, a)} drawn, every cove" : $"the shore of {Where(town, s0.where, a)} drawn as far as its landing";
            case "catch":
                return $"{Count(s0.need, a)} {s0.what} caught fresh for the feast";
            case "raise":
                return $"the {s0.what} raised off the wreck at {Where(town, s0.where, a)}";
            case "hunt":
                return $"the {s0.what} on {Where(town, s0.where, a)} driven off";
            case "race":
                return $"a race to {Where(town, s0.where, a)} and back";
            case "supply":
                return $"{Count(s0.need, a)} jars of water taken out to {Where(town, s0.where, a)}";
            case "sound":
                return $"the gap in the reef at {Where(town, s0.where, a)} sounded";
            case "weather":
                return "a storm ridden out at sea";
        }
        return (ask.words ?? "a hand with something").TrimEnd('.');
    }

    static void When(SpokenAsk a, double until, double now, Vector2 centre, TalkSettings s)
    {
        if (double.IsPositiveInfinity(until) || until > now + 1000.0 * s.daySeconds)
        {
            a.byKey = "none";
            return;
        }
        double ahead = s.Here(now, centre) - now;
        double here = now + ahead, hereUntil = until + ahead;
        double today = s.Day(here);
        double noon = s.TimeOf(today, s.noonHour), dusk = s.TimeOf(today, s.duskHour);
        double market = s.TimeOf(today, s.marketHour);
        if (market <= here) market = s.TimeOf(today + 1, s.marketHour);
        int days = (int)System.Math.Floor((until - now) / s.daySeconds);
        var marks = new List<(double t, string key)>();
        if (noon > here) marks.Add((noon, "noon"));
        if (dusk > here) marks.Add((dusk, "dusk"));
        marks.Add((market, "market"));
        if (days >= 1) marks.Add((here + days * s.daySeconds, "days"));
        (double t, string key) best = (double.NegativeInfinity, null);
        foreach (var m in marks)
            if (m.t <= hereUntil && m.t > best.t) best = m;
        a.byKey = best.key ?? "soon";
        a.byTime = best.key != null ? System.Math.Min(best.t - ahead, until) : until;
        a.days = days;
    }
}
