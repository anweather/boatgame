// A settlement's prices in the closed economy (K22), and what its people use up a day of what they don't eat (timber a fiftieth of a log a person since K27, a tenth before, when the world ran out of it by day 40): a good's worth times its stock against a week's need (a food's need is the people's eating shared over the foods the island gives), the ratio to the power 1.5 and held between a quarter and four times, all in integers (D9). Buying a unit is priced as the stock will be without it and selling one as the stock will be with it, so the last of a stock is the dearest and a crew can't buy and sell back for nothing.
public static class Market
{
    public const int One = 1024, Least = One / 4, Most = One * 4, DaysOfNeed = 7, Milli = 1000, LuxuryMilli = 10, EatsMilli = 1000;

    public const int TimberUsedMilli = 20, TimberUsedBeforeK27Milli = 100;

    public static (string good, int milli)[] Wants = UsesWith(TimberUsedMilli);

    public static (string good, int milli)[] UsesWith(int timberMilli) => new[] { ("timber", timberMilli), ("resin", 50), ("salt", 30), ("sailcloth", 20), ("flax", 50), ("whale oil", LuxuryMilli) };

    public static int WantedCount => Wants.Length;

    public static string Wanted(int k) => Wants[k].good;

    public static int UsesMilli(string good)
    {
        foreach (var w in Wants)
            if (w.good == good) return w.milli;
        return good == IceTrade.Good ? IceTrade.UsedMilli : Barter.IsSpecial(good) ? LuxuryMilli : 0;
    }

    public static int NeedADayMilli(Settlement s, string good)
    {
        if (s.Eats(good)) return s.Counted * EatsMilli / System.Math.Max(1, s.fish.Length + s.crops.Length);
        int uses = UsesMilli(good);
        return s.Counted * (uses > 0 ? uses : LuxuryMilli);
    }

    public static int NeedAWeek(Settlement s, string good) => (int)(((long)NeedADayMilli(s, good) * DaysOfNeed + Milli - 1) / Milli);

    public static long Ratio(Settlement s, string good, int stock)
    {
        long need = (long)NeedADayMilli(s, good) * DaysOfNeed + Milli;
        return need * One / ((System.Math.Max(0, stock) + 1L) * Milli);
    }

    public static long Shape(long ratio) => ratio * Root(ratio * One) / One;

    public static long Root(long n)
    {
        if (n <= 0) return 0;
        long x = (long)System.Math.Sqrt(n);
        while (x * x > n) x--;
        while ((x + 1) * (x + 1) <= n) x++;
        return x;
    }

    public static int PriceAt(Settlement s, string good, int stock)
    {
        int worth = Goods.Value(good);
        if (worth <= 0 || good == IceTrade.Good && s.iceHeatMilli <= 0) return 0;
        long times = System.Math.Clamp(Shape(Ratio(s, good, stock)), Least, Most);
        if (good == IceTrade.Good) times = times * s.iceHeatMilli / Milli;
        return (int)System.Math.Max(1, (worth * times + One / 2) / One);
    }

    public static int Price(Settlement s, string good) => PriceAt(s, good, s.Stock(good));

    public static int AsksFor(Settlement s, string good) => s.Stock(good) > 0 ? PriceAt(s, good, s.Stock(good) - 1) : 0;

    public static int Pays(Settlement s, string good) => PriceAt(s, good, s.Stock(good) + 1);
}
