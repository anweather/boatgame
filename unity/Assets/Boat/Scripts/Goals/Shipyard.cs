
// Mending and building boats in the closed economy (K27, D24, D34): harm shows on the boat (a holed hull, a parted line, a burnt sail, a broken mast), and a port with boatwrights mends it for goods (the crew's own, or bought from the port's stock) and a shipwright's hours, paid into the port's chest; a bigger boat's harm takes more of both, and home's shipwright's shed halves the hours. The canoe is built by any settlement with boatwrights, the ship and a second ship only at a city's yard (D34), for coins and goods, the coins into that settlement's chest.
public enum Harm
{
    Holed,
    PartedLine,
    BurntSail,
    BrokenMast,
}

public enum Build
{
    Canoe,
    Ship,
    SecondShip,
}

public static class Shipyard
{
    public const int AnHour = 3, LeastBoatwrights = 1, RaftSize = 1, CanoeSize = 1, ShipSize = 3;

    static readonly (Harm harm, (string good, int count)[] goods, int hours)[] Mends =
    {
        (Harm.Holed, new[] { ("timber", 1), ("resin", 2) }, 4),
        (Harm.PartedLine, new[] { ("flax", 3) }, 1),
        (Harm.BurntSail, new[] { ("sailcloth", 1) }, 2),
        (Harm.BrokenMast, new[] { ("timber", 2), ("resin", 1) }, 6),
    };

    static readonly (Build build, int coins, (string good, int count)[] goods, bool city)[] Builds =
    {
        (Build.Canoe, 30, new[] { ("timber", 2), ("resin", 5) }, false),
        (Build.Ship, 600, new[] { ("timber", 10), ("resin", 6), ("sailcloth", 3) }, true),
        (Build.SecondShip, 600, new[] { ("timber", 10), ("resin", 6), ("sailcloth", 3) }, true),
    };

    public static (string good, int count)[] GoodsFor(Harm harm, int size)
    {
        foreach (var m in Mends)
            if (m.harm == harm)
                return System.Array.ConvertAll(m.goods, g => (g.good, g.count * System.Math.Max(1, size)));
        return new (string, int)[0];
    }

    public static int HoursFor(Settlement s, Harm harm, int size)
    {
        int hours = 0;
        foreach (var m in Mends)
            if (m.harm == harm) hours = m.hours * System.Math.Max(1, size);
        return s != null && s.Has(VillageWork.ShipwrightsShed) ? (hours + VillageWorks.ShedDivides - 1) / VillageWorks.ShedDivides : hours;
    }

    public static int CoinsFor(Build build) => Row(build).coins;

    public static (string good, int count)[] GoodsFor(Build build) => Row(build).goods;

    static (Build build, int coins, (string good, int count)[] goods, bool city) Row(Build build)
    {
        foreach (var b in Builds)
            if (b.build == build) return b;
        return Builds[0];
    }

    public static bool CanMend(Settlement s) => s != null && s.Of(Job.Boatwright) >= LeastBoatwrights;

    public static bool CanBuild(Settlement s, Build build) => CanMend(s) && (!Row(build).city || s.kind == SettlementKind.City);

    public static int CostOf(Economy e, Hoard kit, int place, Harm harm, int size)
    {
        var s = e.At(place);
        if (!CanMend(s)) return -1;
        int goods = GoodsCost(e, kit, place, GoodsFor(harm, size));
        return goods < 0 ? -1 : goods + HoursFor(s, harm, size) * AnHour;
    }

    public static int CostOf(Economy e, Hoard kit, int place, Build build)
    {
        var s = e.At(place);
        if (!CanBuild(s, build)) return -1;
        int goods = GoodsCost(e, kit, place, GoodsFor(build));
        return goods < 0 ? -1 : goods + CoinsFor(build);
    }

    public static int Mend(Economy e, Hoard payer, Hoard kit, int place, Harm harm, int size)
    {
        int cost = CostOf(e, kit, place, harm, size);
        if (cost < 0 || payer.coins < cost) return -1;
        int before = payer.coins;
        if (!UseGoods(e, payer, kit, place, GoodsFor(harm, size))) return -1;
        payer.MoveCoins(e.At(place).chest, HoursFor(e.At(place), harm, size) * AnHour);
        return before - payer.coins;
    }

    public static int Commission(Economy e, Hoard payer, Hoard kit, int place, Build build)
    {
        int cost = CostOf(e, kit, place, build);
        if (cost < 0 || payer.coins < cost) return -1;
        int before = payer.coins;
        if (!UseGoods(e, payer, kit, place, GoodsFor(build))) return -1;
        payer.MoveCoins(e.At(place).chest, CoinsFor(build));
        return before - payer.coins;
    }

    static int GoodsCost(Economy e, Hoard kit, int place, (string good, int count)[] goods)
    {
        int sum = 0;
        foreach (var g in goods)
        {
            int buy = System.Math.Max(0, g.count - (kit == null ? 0 : kit.Has(g.good)));
            if (buy == 0) continue;
            int c = e.CostOf(place, g.good, buy);
            if (c < 0) return -1;
            sum += c;
        }
        return sum;
    }

    static bool UseGoods(Economy e, Hoard payer, Hoard kit, int place, (string good, int count)[] goods)
    {
        var used = new Hoard(HoardKind.Strongbox);
        foreach (var g in goods)
        {
            int own = System.Math.Min(g.count, kit == null ? 0 : kit.Has(g.good));
            if (own > 0) kit.MoveGood(used, g.good, own);
            int buy = g.count - own;
            if (buy > 0 && e.Buy(payer, used, place, g.good, buy) < buy) return false;
        }
        return true;
    }
}
