using System.Collections.Generic;

// A crew's provisions (K27): the food in the ship's stores, bought at a port (the coins into its chest), caught or gathered, and eaten by the game's day (GameDay, 20 minutes of play), a unit a mouth, what spoils first and then the cheapest; what spoils loses each day the share a day is of its keeping (Goods.LeftAfterADay: a fresh fish keeps 90 minutes, four and a half days, and loses two ninths of the stores' fish a day). The warning is the stores seen low (fewer than two days left). Going short is never a death (D24): harm shows on the body, each hungry day a sailor's pull at the oar and the rope is a fifth weaker, to half, and comes back as they eat again; hired hands kept hungry over two days walk off at the next dock.
public sealed class Provisions
{
    public const int EatsADay = 1, WarnDays = 2, Whole = 1000, WeakensADayMilli = 200, WeakestMilli = 500, RecoversADayMilli = 500, HandsStayDaysShort = 2, MostBuys = 1000;

    public readonly Hoard stores = new(HoardKind.Strongbox);
    public int daysShort, daysHungry, unitsShort, strengthMilli = Whole;

    public int Food()
    {
        int n = 0;
        foreach (var g in stores.goods)
            if (Goods.Food(g.Key)) n += g.Value;
        return n;
    }

    public int DaysLeft(int mouths) => mouths <= 0 ? int.MaxValue : Food() / (mouths * EatsADay);

    public bool Low(int mouths) => DaysLeft(mouths) < WarnDays;

    public bool Hungry => daysShort > 0;

    public void Stow(string good, int count) => stores.Add(good, count);

    public int Eat(int mouths, float iceKg = 0f)
    {
        var foods = new List<string>();
        foreach (var g in stores.goods.Keys)
            if (Goods.Food(g)) foods.Add(g);
        foods.Sort(EatenFirst);
        int hungry = mouths * EatsADay;
        foreach (var g in foods)
        {
            int ate = System.Math.Min(hungry, stores.Has(g));
            stores.Take(g, ate);
            hungry -= ate;
        }
        foreach (var g in new List<string>(stores.goods.Keys))
            if (Goods.Spoils(g)) stores.Take(g, stores.Has(g) - LeftAfterADay(g, ref iceKg));
        if (hungry > 0)
        {
            daysShort++;
            daysHungry++;
            unitsShort += hungry;
            strengthMilli = System.Math.Max(WeakestMilli, strengthMilli - WeakensADayMilli);
        }
        else
        {
            daysShort = 0;
            strengthMilli = System.Math.Min(Whole, strengthMilli + RecoversADayMilli);
        }
        return System.Math.Max(0, hungry);
    }

    int LeftAfterADay(string good, ref float iceKg)
    {
        int count = stores.Has(good);
        float keeps = Goods.KeepsMinutes(good, false), needs = Goods.Of(good).kg * IceKeeps.IcePerKg;
        int iced = Goods.Food(good) ? System.Math.Min(count, (int)(iceKg / needs)) : 0;
        iceKg -= iced * needs;
        return Goods.LeftAfterADay(iced, keeps * IceKeeps.Times) + Goods.LeftAfterADay(count - iced, keeps);
    }

    static int EatenFirst(string x, string y)
    {
        bool sx = Goods.Spoils(x), sy = Goods.Spoils(y);
        if (sx != sy) return sx ? -1 : 1;
        int vx = Goods.Value(x), vy = Goods.Value(y);
        return vx != vy ? vx.CompareTo(vy) : string.CompareOrdinal(x, y);
    }

    public List<Hireling> LeaveIfHungry(Crewing hands)
    {
        var left = new List<Hireling>();
        if (daysShort <= HandsStayDaysShort) return left;
        left.AddRange(hands.hands);
        hands.hands.Clear();
        return left;
    }

    public int Stock(Economy e, Hoard payer, int place, int mouths, int days, int keep = 0)
    {
        var s = e.At(place);
        if (s == null || mouths <= 0) return 0;
        int before = payer.coins;
        for (int n = 0; n < MostBuys && DaysLeft(mouths) < days; n++)
        {
            string best = null;
            int price = int.MaxValue;
            foreach (var g in s.chest.goods)
            {
                if (!Goods.Food(g.Key) || Goods.Spoils(g.Key) && Goods.Of(g.Key).spoilsAfterMinutes < GameDay.Minutes * days) continue;
                int p = Market.AsksFor(s, g.Key);
                if (p > 0 && p < price)
                {
                    price = p;
                    best = g.Key;
                }
            }
            if (best == null || payer.coins - price < keep || e.Buy(payer, stores, place, best, 1) == 0) break;
        }
        return before - payer.coins;
    }
}
