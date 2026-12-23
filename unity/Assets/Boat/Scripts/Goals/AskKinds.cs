using System.Collections.Generic;

// What each kind of ask earns a crew played by the core (#218, PlayedCrew): a row a kind, each number by the boat in use (raft, canoe, ship), of the asks read on a board, taken, paid, given up and lapsed, the coins and the goods at their worth they paid, the worth of the crew's own goods handed over for them (a fetch's), the minutes of the world's clock the crew's own scoring said each paid ask added to its way, and what those minutes are meant to pay (AskPace: a bronze a minute, farRate times that for work only the ship can do). Two runs' rows add together. An ask given up can still be paid, when its deeds are done anyway. It only counts.
public sealed class AskKindRow
{
    public const int Boats = 3;

    public readonly int[] offered = new int[Boats], taken = new int[Boats], paid = new int[Boats], givenUp = new int[Boats], lapsed = new int[Boats];
    public readonly long[] coins = new long[Boats], goods = new long[Boats], handed = new long[Boats];
    public readonly double[] minutes = new double[Boats], meant = new double[Boats];

    public long Earned(AskBoat boat) => coins[(int)boat] + goods[(int)boat];

    public long AllEarned => Sum(coins) + Sum(goods);

    public double? AnHour(AskBoat boat) => AnHour(Earned(boat), minutes[(int)boat]);

    public double? AllAnHour => AnHour(AllEarned, Sum(minutes));

    public double? AgainstMeant => Sum(meant) > 0.0 ? AllEarned / Sum(meant) : null;

    public double? KeptAgainstMeant => Sum(meant) > 0.0 ? (AllEarned - Sum(handed)) / Sum(meant) : null;

    static double? AnHour(long earned, double minutes) => minutes > 0.0 ? earned * 60.0 / minutes : null;

    public void Add(AskKindRow other)
    {
        for (int b = 0; b < Boats; b++)
        {
            offered[b] += other.offered[b];
            taken[b] += other.taken[b];
            paid[b] += other.paid[b];
            givenUp[b] += other.givenUp[b];
            lapsed[b] += other.lapsed[b];
            coins[b] += other.coins[b];
            goods[b] += other.goods[b];
            handed[b] += other.handed[b];
            minutes[b] += other.minutes[b];
            meant[b] += other.meant[b];
        }
    }

    public static int Sum(int[] of) => of[0] + of[1] + of[2];

    public static long Sum(long[] of) => of[0] + of[1] + of[2];

    public static double Sum(double[] of) => of[0] + of[1] + of[2];
}

public sealed class AskKinds
{
    public const double Over = 2.0, Under = 0.5;

    readonly SortedDictionary<string, AskKindRow> rows = new(System.StringComparer.Ordinal);

    public IReadOnlyDictionary<string, AskKindRow> Rows => rows;

    public static List<string> Known()
    {
        var known = new List<string>();
        foreach (var kinds in new[] { Archetype.All, Archetype.Near })
            foreach (var k in kinds)
                if (!known.Contains(k.Id)) known.Add(k.Id);
        known.Add(MarketRun.Kind);
        return known;
    }

    public AskKindRow Of(string kind)
    {
        if (!rows.TryGetValue(kind, out var row)) rows[kind] = row = new AskKindRow();
        return row;
    }

    public void Add(AskKinds other)
    {
        foreach (var kv in other.rows) Of(kv.Key).Add(kv.Value);
    }

    public AskKinds Copy()
    {
        var c = new AskKinds();
        c.Add(this);
        return c;
    }

    public List<string> OverMeant() => Where(r => r.AgainstMeant > Over);

    public List<string> UnderMeant() => Where(r => r.AgainstMeant < Under);

    public List<string> PaidForNoWay() => Where(r => AskKindRow.Sum(r.paid) > 0 && r.AgainstMeant == null);

    public List<string> NeverOffered() => Known().FindAll(k => !rows.TryGetValue(k, out var r) || AskKindRow.Sum(r.offered) == 0);

    public List<string> NeverTaken() => Where(r => AskKindRow.Sum(r.offered) > 0 && AskKindRow.Sum(r.taken) == 0);

    List<string> Where(System.Predicate<AskKindRow> fits)
    {
        var list = new List<string>();
        foreach (var kv in rows)
            if (fits(kv.Value)) list.Add(kv.Key);
        return list;
    }
}
