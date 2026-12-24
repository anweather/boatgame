// What one evening's crew met and did, kept as plain facts for the counts and the log: the log's lines, every ask their boards offered and whether it could be done and why not, the asks taken, done and failed, the things seen for the first time, the storms and gales with how long their signs showed before, the times nothing was worth doing, the coins held each minute and what they could have bought.
using System;
using System.Collections.Generic;
using System.Linq;

public enum Why
{
    Can,
    NoRule,
    Boat,
    NoWay,
    TooLate,
    TooHeavy,
    Nowhere,
}

public sealed class Offered
{
    public string kind, what, id;
    public int giver, to;
    public Why why;
    public double played, rate, score;
    public bool taken, failed, ownMarket, worth;
    public int pay, coins;

    public string Same => $"{kind}|{what}|{giver}|{to}";
}

public sealed class Danger
{
    public double played, warnedPlayed, warnedWorld;
    public float size;
    public double comesBefore, veilBefore, towerBefore;

    public double SignBefore => Math.Max(comesBefore, Math.Max(veilBefore, towerBefore));
    public bool storm, stopped;
}

public sealed class Evening
{
    public const double Length = 3 * 3600.0, Hour = 3600.0;

    public int seed, players;
    public double length = Length;
    public string crew;
    public readonly List<(double played, double world, string text)> log = new();
    public readonly List<Offered> offered = new();
    public readonly List<Danger> dangers = new();
    public readonly List<(double played, string kind, string what)> seen = new();
    public readonly List<(double played, string kind, int pay)> paid = new();
    public readonly List<(double played, double minutes)> idle = new();
    public readonly List<(double played, int coins, bool blocked)> purse = new();
    public readonly List<double> passages = new();
    public readonly SortedDictionary<string, int> spent = new(StringComparer.Ordinal);
    public readonly SortedDictionary<string, double> time = new(StringComparer.Ordinal);
    public int boardsLooked, boardsBare, calls, callsAsleep, stormsWaited, turnedBack, landed, standing, coins, cityKm;
    public int emptyHanded;
    public double canoeAt = double.NaN, orderedAt = double.NaN, shipAt = double.NaN, cityAt = double.NaN, lastEmpty = double.NaN, km, worldSeconds;

    public int Earned => paid.Sum(p => p.pay);

    public double IdleMinutes => idle.Sum(i => i.minutes);

    public int CannotCount => offered.Count(o => o.why != Why.Can);

    public int SameMost => offered.Count == 0 ? 0 : offered.GroupBy(o => o.Same).Max(g => g.Count());

    public IEnumerable<IGrouping<string, Offered>> ThreeTimes => offered.GroupBy(o => o.Same).Where(g => g.Count() >= 3);

    public double LongestWithoutNew(Func<string, bool> counts)
    {
        double last = 0.0, most = 0.0;
        foreach (var s in seen)
        {
            if (!counts(s.kind)) continue;
            most = Math.Max(most, s.played - last);
            last = s.played;
        }
        return Math.Max(most, length - last);
    }

    public double BlockedMinutes
    {
        get
        {
            double sum = 0.0;
            for (int k = 1; k < purse.Count; k++)
                if (purse[k - 1].blocked) sum += purse[k].played - purse[k - 1].played;
            return sum / 60.0;
        }
    }
}
