// Mending boats and the one yard where the ship is ordered (K27 and K17, made one when they met; D24, D34; the owner's ruling, 2026-11-25: the ship is ordered at the nearest great city): harm shows on the boat (a holed hull, a parted line, a burnt sail, a broken mast), and a port with boatwrights mends it for goods (the crew's own, or bought from the port's stock) and a shipwright's hours, paid into the port's chest; a bigger boat's harm takes more of both, and home's shipwright's shed halves the hours. The canoe is built by any settlement with boatwrights for coins and goods. The ship (and a second one after her) is ordered only at the city's shipyard, a Shipyard for that place: with standing there and D34's one price (ShipPrice), the coins into the city's chest; the yard sells what she needs of timber, resin and sailcloth at its worth from its own store, a line each in its quote (YardQuote, #1654), and a crew that brings its own pays that much less; she is paid for in five pieces, in order, each once the crew stands well enough there for it (ShipPieces, #1655; Order pays all that are left at once), what a crew brings for the later ones lying by the slip until they are paid; the yard builds one piece after another, each for its own minutes of play, so a crew that comes back sees what its coins bought (Standing, Rising); whole, she is launched at the city's quay; one ship building at a time. Each great city's yard offers what its theme's YardOffer says (C37): an order only in the seven shipbuilding cities, a refit (new sails and lines, the wear cleared) where it refits, and at the hulks the old boat bought to break and its parts sold (YardOffers). A boat in use wears (K28): each day a shipwright's hour a size of her, paid at any port with boatwrights into its chest; left unkept, every holeAfterDays days of wear opens a hole in her (harm the crew sees and must mend).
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

public sealed class ShipPrice
{
    public int coins = Coins.Of(6, 0, 0), timber = 10, resin = 6, sails = 3, standing = 5, clothASail = 3;
    public float buildMinutes = 20f;
    public int yardWorthMilli = 1000;
    public PieceShare[] shares = ShipPieces.Five;
    public bool fromTowns, twoAlikeCount = true;
    public int partCoins = 160, partStanding = 1;

    public const string Timber = "timber", Resin = "resin", WovenSail = "woven sail", Sailcloth = "sailcloth";

    public static readonly ShipPrice Default = new(), WithTownParts = new() { fromTowns = true };

    public static ShipPrice InPlay => CommandLine.Has(TownParts.Flag) ? WithTownParts : Default;

    public int YardAsks(string good) => System.Math.Max(1, (int)((long)Goods.Value(good) * yardWorthMilli / 1000));

    public (string good, int count)[] GoodsBought => new[] { (Timber, timber), (Resin, resin), (Sailcloth, sails * clothASail) };
}

public enum ShipOrderState
{
    None,
    Building,
    Launched,
}

public sealed class Shipyard
{
    public const int AnHour = 3, LeastBoatwrights = 1, RaftSize = 1, CanoeSize = 1, ShipSize = 3;
    public const string NoShipsBuilt = "this yard builds no ships", NotOffered = "not done at this yard";

    static readonly (Harm harm, (string good, int count)[] goods, int hours)[] Mends =
    {
        (Harm.Holed, new[] { ("timber", 1), ("resin", 2) }, 4),
        (Harm.PartedLine, new[] { ("flax", 3) }, 1),
        (Harm.BurntSail, new[] { (ShipPrice.Sailcloth, 1) }, 2),
        (Harm.BrokenMast, new[] { ("timber", 2), ("resin", 1) }, 6),
    };

    static readonly (int coins, (string good, int count)[] goods) Canoe = (30, new[] { ("timber", 2), ("resin", 5) });

    public readonly int city;
    public readonly ShipPrice price;
    public readonly Hoard chest;
    public readonly YardOffer offer;
    public readonly Hoard salvage = new(HoardKind.Chest);
    public readonly ShipPiece[] pieces;
    public readonly System.Collections.Generic.List<double> paidAt = new();
    public readonly Hoard slip = new(HoardKind.Chest);
    public readonly System.Collections.Generic.List<PartBrought> parts = new();
    public int launched, stood;

    public Shipyard(int city, ShipPrice price = null, Hoard chest = null, YardOffer offer = null)
    {
        this.city = city;
        this.price = price ?? ShipPrice.Default;
        pieces = ShipPieces.Of(this.price);
        this.chest = chest ?? new Hoard(HoardKind.Chest);
        this.offer = offer ?? YardOffers.Builder;
        if (this.offer.Offers(YardWork.Salvage))
            foreach (var (good, count) in YardOffers.HulksStock) salvage.Add(good, count);
    }

    public ShipOrderState state => paidAt.Count > 0 ? ShipOrderState.Building : launched > 0 ? ShipOrderState.Launched : ShipOrderState.None;

    public int Left => pieces.Length - paidAt.Count;

    public ShipPiece Next => Left == 0 ? null : pieces[paidAt.Count];

    public int PartsWaiting => launched == 0 ? parts.Count - stood : 0;

    int PaidInCoins => paidAt.Count - stood;

    bool StandsAPart(int piece, int partsBefore) => piece > 0 && partsBefore < PartsWaiting;

    public bool Wears(string part) => parts.Exists(p => p.part == part);

    int PiecesOpenToParts => pieces.Length - System.Math.Max(1, paidAt.Count) - PartsWaiting;

    public string PartRefused(Journal journal, int place, TownPart part)
    {
        if (!price.fromTowns || part == null || !offer.Offers(YardWork.Order)) return "no part of the ship is made here";
        if (parts.Exists(p => p.place == place)) return "their part is made";
        if (Wears(part.id) && (!price.twoAlikeCount || launched > 0)) return "she has one";
        if (launched == 0 && PiecesOpenToParts <= 0) return "she wants no more before she sails";
        return journal.Standing(place) < price.partStanding ? "a job done here first" : null;
    }

    public int BuyPart(Economy e, Journal journal, Hoard payer, int place, string ground, string cityKind, double now)
    {
        var part = TownParts.Of(ground, cityKind);
        if (PartRefused(journal, place, part) != null || !payer.MoveCoins(e.At(place).chest, price.partCoins, "a part of the ship")) return -1;
        parts.Add(new PartBrought(part.id, place, ground, now));
        return price.partCoins;
    }

    public bool Offers(YardWork work) => offer.Offers(work);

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

    public static int CoinsFor(Build build) => build == Build.Canoe ? Canoe.coins : ShipPrice.Default.coins;

    public static (string good, int count)[] GoodsFor(Build build) => build == Build.Canoe ? Canoe.goods : ShipPrice.Default.GoodsBought;

    public static bool CanMend(Settlement s) => s != null && s.Of(Job.Boatwright) >= LeastBoatwrights;

    public static bool CanBuild(Settlement s, Build build) => CanMend(s) && (build == Build.Canoe || s.kind == SettlementKind.City);

    public static int CostOf(Economy e, Hoard kit, int place, Harm harm, int size)
    {
        var s = e.At(place);
        if (!CanMend(s)) return -1;
        int goods = GoodsCost(e, kit, place, GoodsFor(harm, size));
        return goods < 0 ? -1 : goods + HoursFor(s, harm, size) * AnHour;
    }

    public static int CostOfCanoe(Economy e, Hoard kit, int place)
    {
        if (!CanBuild(e.At(place), Build.Canoe)) return -1;
        int goods = GoodsCost(e, kit, place, Canoe.goods);
        return goods < 0 ? -1 : goods + Canoe.coins;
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

    public static int BuildCanoe(Economy e, Hoard payer, Hoard kit, int place)
    {
        int cost = CostOfCanoe(e, kit, place);
        if (cost < 0 || payer.coins < cost) return -1;
        int before = payer.coins;
        if (!UseGoods(e, payer, kit, place, Canoe.goods)) return -1;
        payer.MoveCoins(e.At(place).chest, Canoe.coins);
        return before - payer.coins;
    }

    string Refused(int at)
    {
        if (!offer.Offers(YardWork.Order)) return NoShipsBuilt;
        if (Left == 0) return "already ordered";
        return at != city ? "not at the city's shipyard" : null;
    }

    public string Lacks(int at, Journal journal, Hoard coins, Hoard goods)
    {
        var refused = Refused(at) ?? (paidAt.Count > 0 ? "already begun" : null);
        if (refused != null) return refused;
        var lacks = new System.Collections.Generic.List<string>();
        if (journal.Standing(city) < price.standing) lacks.Add($"standing {price.standing} here");
        if (coins.coins < price.coins) lacks.Add(Coins.Say(price.coins));
        if (goods.Has(ShipPrice.Timber) < price.timber) lacks.Add($"{price.timber} {ShipPrice.Timber}");
        if (goods.Has(ShipPrice.Resin) < price.resin) lacks.Add($"{price.resin} {ShipPrice.Resin}");
        if (goods.Has(ShipPrice.WovenSail) < price.sails) lacks.Add($"{price.sails} {ShipPrice.WovenSail}s");
        return lacks.Count == 0 ? null : string.Join(", ", lacks);
    }

    public bool Order(int at, Journal journal, Hoard coins, Hoard goods, double now)
    {
        if (Lacks(at, journal, coins, goods) != null) return false;
        coins.MoveCoins(chest, price.coins);
        goods.Take(ShipPrice.Timber, price.timber);
        goods.Take(ShipPrice.Resin, price.resin);
        goods.Take(ShipPrice.WovenSail, price.sails);
        Begin(now);
        return true;
    }

    public YardQuote Quote(Economy e, int at, Journal journal, Hoard kit, int count = 1)
    {
        count = System.Math.Clamp(count, 0, Left);
        var q = new YardQuote { stands = journal.Standing(city), refused = Refused(at) };
        if (q.refused == null && !CanBuild(e.At(city), Build.Ship)) q.refused = NoShipsBuilt;
        int timber = 0, resin = 0, sails = 0, inCoins = PaidInCoins;
        for (int k = paidAt.Count; k < paidAt.Count + count; k++)
        {
            q.pieces.Add(pieces[k]);
            if (StandsAPart(k, q.parts.Count))
            {
                q.parts.Add(parts[stood + q.parts.Count]);
                continue;
            }
            q.building += pieces[k].coins;
            q.standing = System.Math.Max(q.standing, pieces[inCoins++].standing);
            timber += pieces[k].timber;
            resin += pieces[k].resin;
            sails += pieces[k].sails;
        }
        foreach (var (good, wanted) in new[] { (ShipPrice.Timber, timber), (ShipPrice.Resin, resin), (ShipPrice.Sailcloth, sails * price.clothASail) })
            if (wanted > 0) q.lines.Add(new YardLine(good, wanted, System.Math.Min(wanted, Own(slip, good) + Own(kit, good)), price.YardAsks(good)));
        return q;
    }

    public int Pay(Economy e, int at, Journal journal, Hoard payer, Hoard kit, double now, int count = 1)
    {
        var q = Quote(e, at, journal, kit, count);
        if (!q.Open || !payer.MoveCoins(e.At(city).chest, q.Total, "the ship")) return -1;
        foreach (var line in q.lines)
        {
            int lying = System.Math.Min(line.own, Own(slip, line.good));
            Uses(slip, line.good, lying);
            Uses(kit, line.good, line.own - lying);
        }
        foreach (var _ in q.pieces) paidAt.Add(now);
        stood += q.parts.Count;
        return q.Total;
    }

    public int CostOf(Economy e, int at, Journal journal, Hoard kit)
    {
        var q = Quote(e, at, journal, kit, Left);
        return q.Open ? q.Total : -1;
    }

    public int Order(Economy e, int at, Journal journal, Hoard payer, Hoard kit, double now) => Pay(e, at, journal, payer, kit, now, Left);

    public int StillWanted(string good)
    {
        int wanted = 0;
        for (int k = paidAt.Count, covered = 0; k < pieces.Length; k++)
        {
            if (StandsAPart(k, covered))
            {
                covered++;
                continue;
            }
            wanted += good == ShipPrice.Timber ? pieces[k].timber : good == ShipPrice.Resin ? pieces[k].resin : good == ShipPrice.Sailcloth ? pieces[k].sails * price.clothASail : 0;
        }
        return System.Math.Max(0, wanted - Own(slip, good));
    }

    public int LayByTheSlip(int at, Hoard from, string good, int count)
    {
        if (Refused(at) != null) return 0;
        bool sail = good == ShipPrice.WovenSail;
        int wanted = sail ? (StillWanted(ShipPrice.Sailcloth) + price.clothASail - 1) / price.clothASail : StillWanted(good);
        int laid = System.Math.Min(System.Math.Min(count, wanted), from.Has(good));
        return from.MoveGood(slip, good, laid) ? laid : 0;
    }

    int Own(Hoard kit, string good) => kit == null ? 0 : kit.Has(good) + (good == ShipPrice.Sailcloth ? kit.Has(ShipPrice.WovenSail) * price.clothASail : 0);

    void Uses(Hoard kit, string good, int count)
    {
        if (count <= 0) return;
        if (good == ShipPrice.Sailcloth)
        {
            int sails = System.Math.Min(kit.Has(ShipPrice.WovenSail), (count + price.clothASail - 1) / price.clothASail);
            kit.Take(ShipPrice.WovenSail, sails);
            count -= sails * price.clothASail;
        }
        if (count > 0) kit.Take(good, count);
    }

    void Begin(double now)
    {
        while (Left > 0) paidAt.Add(now);
    }

    public double DoneAt(int piece)
    {
        if (piece >= paidAt.Count) return double.PositiveInfinity;
        double done = 0.0;
        for (int k = 0; k <= piece; k++) done = System.Math.Max(done, paidAt[k]) + pieces[k].seconds;
        return done;
    }

    public int Standing(double now)
    {
        int standing = 0;
        while (standing < paidAt.Count && now >= DoneAt(standing)) standing++;
        return standing;
    }

    public float Rising(double now)
    {
        int k = Standing(now);
        return k >= paidAt.Count ? 0f : (float)System.Math.Clamp(1.0 - (DoneAt(k) - now) / pieces[k].seconds, 0.0, 1.0);
    }

    public double ReadyAt => DoneAt(pieces.Length - 1);

    public bool Launch(int at, double now)
    {
        if (at != city || now < ReadyAt) return false;
        paidAt.Clear();
        stood = 0;
        launched++;
        return true;
    }

    public int MendCost(Economy e, Hoard kit, Harm harm, int size) => offer.Offers(YardWork.Mend) ? CostOf(e, kit, city, harm, size) : -1;

    public int RefitCost(Economy e, Hoard kit, int size)
    {
        if (!offer.Offers(YardWork.Refit) || !CanMend(e.At(city))) return -1;
        int goods = GoodsCost(e, kit, city, YardOffers.RefitGoods(size));
        return goods < 0 ? -1 : goods + YardOffers.RefitHours(size) * AnHour;
    }

    public int Refit(Economy e, int at, Hoard payer, Hoard kit, int size, Wear wear = null)
    {
        int cost = at == city ? RefitCost(e, kit, size) : -1;
        if (cost < 0 || payer.coins < cost) return -1;
        int before = payer.coins;
        if (!UseGoods(e, payer, kit, city, YardOffers.RefitGoods(size))) return -1;
        payer.MoveCoins(e.At(city).chest, YardOffers.RefitHours(size) * AnHour, "a refit");
        if (wear != null) wear.days = 0;
        return before - payer.coins;
    }

    public int BuyPrice(Build boat, int harms) => offer.Offers(YardWork.Buy) ? YardOffers.BuyPrice(boat, harms) : -1;

    public int BuyOld(Economy e, int at, Build boat, int harms, Hoard seller)
    {
        int price = at == city ? BuyPrice(boat, harms) : -1;
        var s = e.At(city);
        if (price < 0 || s == null || s.chest.coins < price) return -1;
        s.chest.MoveCoins(seller, price, "an old boat bought to break");
        foreach (var (good, count) in YardOffers.PartsOf(boat)) salvage.Add(good, count);
        return price;
    }

    public int SalvageCost(string good, int count) => offer.Offers(YardWork.Salvage) && count > 0 && salvage.Has(good) >= count ? count * YardOffers.SalvagePrice(good) : -1;

    public int BuySalvage(Economy e, int at, Hoard payer, Hoard into, string good, int count)
    {
        int cost = at == city ? SalvageCost(good, count) : -1;
        if (cost < 0 || payer.coins < cost) return -1;
        payer.MoveCoins(e.At(city).chest, cost, "salvaged parts");
        salvage.MoveGood(into, good, count);
        return cost;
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
            if (g.count <= 0) continue;
            int own = System.Math.Min(g.count, kit == null ? 0 : kit.Has(g.good));
            if (own > 0) kit.MoveGood(used, g.good, own);
            int buy = g.count - own;
            if (buy > 0 && e.Buy(payer, used, place, g.good, buy) < buy) return false;
        }
        return true;
    }
}

public sealed class Wear
{
    public const int HoursADay = 1, HoleAfterDays = 6;

    public readonly int size;
    public int hoursADay = HoursADay, holeAfterDays = HoleAfterDays, days;

    public Wear(int size) => this.size = System.Math.Max(1, size);

    public int Owed(Settlement port) => days * size * hoursADay * Shipyard.AnHour / (port != null && port.Has(VillageWork.ShipwrightsShed) ? VillageWorks.ShedDivides : 1);

    public bool Day()
    {
        days++;
        return holeAfterDays > 0 && days % holeAfterDays == 0;
    }

    public int Mend(Economy e, Hoard payer, int place)
    {
        var s = e.At(place);
        if (!Shipyard.CanMend(s)) return -1;
        int n = Owed(s);
        if (payer.coins < n) return -1;
        if (n > 0) payer.MoveCoins(s.chest, n, "upkeep of the boats");
        days = 0;
        return n;
    }
}
