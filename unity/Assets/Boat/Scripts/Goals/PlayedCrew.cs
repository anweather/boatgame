using System.Collections.Generic;

// A crew played by the core (K09; the loop prototype's computer crew, tools/loop/crew.js, its model) on the closed economy, spending real minutes: it sails between places at its boat's speed (AskPace) by ways its boat can make (ICrewSea), hurrying the passage (time eased up while all sit aboard, CrewPace.hurryTimes) and resting ashore the same way while it waits; waits ashore while a storm is signed on its course, turns back from one signed at sea when it can, and rides one out when it cannot (the canoe bails and parts a line, the raft is holed and its cargo washed over the side, the ship sails through); lands, loads and works ashore for so many minutes (CrewPace); and every 20 minutes of the world's clock the economy has its day (spoiling, making, trade ships), the crew eats and its boat wears. It takes the asks its boat can do that pay best for the minutes they add to its voyage (two lying the same way cost little more than one), fetches, carries, ferries, races, sounds, takes water and fishes a feast's fish at the day's catch of a fisher who reads the signs, sells what it was paid in goods, in the ship takes home's spare goods to market for a quarter of what they fetch (K23), carries cargo that pays to where it goes next, remembers what each board paid, pays its hands, its boat's upkeep, its repairs and its stores, and saves for the canoe, then works for standing at the city and orders the ship there, then the village's works and a second ship. Two crews beside it for comparison: one that only does asks, one that only trades once it has the canoe. Nothing random but the seed's (the boards, the hirelings, the weather); every coin it moves stays in the world.
public sealed class CrewTally
{
    public double[] time = new double[4], eraSeconds = new double[3];
    public double world;
    public long[] eraEarned = new long[3];
    public int[] eraJobs = new int[3];
    public SortedDictionary<string, double> reached = new(System.StringComparer.Ordinal);
    public SortedDictionary<string, int> spent = new(System.StringComparer.Ordinal);
    public long askCoins, inKind, inKindSold, cargoSold, cargoBought, worth, unbacked, owedClaimed, shortPaid;
    public int jobs, taken, dropped, strung, feasts, stormWaits, turnedBack, riddenOut, cargoLost, hired, walkedOff, marketRuns, swapRuns;
    public long marketFetched, marketHomeKept, swapGain;
    public AskKinds kinds = new();

    public long Earned => askCoins + inKind + cargoSold - cargoBought;

    public double Seconds => time[0] + time[1] + time[2] + time[3];

    public CrewTally Copy()
    {
        var c = (CrewTally)MemberwiseClone();
        c.time = (double[])time.Clone();
        c.eraSeconds = (double[])eraSeconds.Clone();
        c.eraEarned = (long[])eraEarned.Clone();
        c.eraJobs = (int[])eraJobs.Clone();
        c.reached = new SortedDictionary<string, double>(reached, System.StringComparer.Ordinal);
        c.spent = new SortedDictionary<string, int>(spent, System.StringComparer.Ordinal);
        c.kinds = kinds.Copy();
        return c;
    }
}

public sealed class PlayedCrew
{
    public const string Canoe = "the canoe", ShipOrdered = "the ship ordered", ShipLaunched = "the ship launched", SecondOrdered = "the second ship ordered", SecondLaunched = "the second ship launched";
    const string Parcel = "parcel", Passenger = "passenger", Water = "fresh water";
    const int MostWorkPasses = 6, SwapLeast = 60;

    public readonly Economy economy;
    public readonly ICrewSea sea;
    public readonly AskPace pace;
    public readonly CrewPace crew;
    public readonly CrewPlays plays;
    public readonly int seed, home, city;
    public readonly Hoard strongbox = new(HoardKind.Strongbox), cargo = new(HoardKind.Strongbox), kit = new(HoardKind.Strongbox), spares = new(HoardKind.Strongbox), pile = new(HoardKind.Chest);
    public readonly Provisions provisions = new();
    public readonly Journal journal = new();
    public readonly Crewing hands = new();
    public readonly List<Harm> harm = new();
    public readonly List<Wear> wear = new();
    public readonly Shipyard yard;
    public readonly CrewTally tally = new();
    public System.Action check;
    public System.Action<PlayedCrew> eachDay;
    public System.Action<string> says;
    public double now, played;
    public int at, day, cargoTo = -1;
    public AskBoat boat = AskBoat.Raft;
    public MarketTerms marketTerms = MarketTerms.Default;
    public readonly List<MarketRun> marketRuns = new();
    public bool told;
    string swapGood;
    int swapCost;

    readonly HashSet<string> dropped = new(), read = new();
    readonly Dictionary<string, (double minutes, double meant)> added = new();
    readonly Dictionary<string, double> takenAt = new();
    readonly Dictionary<string, int> owed = new();
    readonly Dictionary<int, int> lookedOn = new();
    readonly Dictionary<int, double> rates = new();
    readonly Dictionary<(int, int, AskBoat), double> ways = new();
    double sailedSinceHarm, costClock;
    int sailingDays, slot, ships, idleSince, costDays;

    public PlayedCrew(Economy economy, ICrewSea sea, int home, int city, CrewPlays plays = CrewPlays.Everything, AskPace pace = null, CrewPace crew = null, ShipPrice price = null)
    {
        this.economy = economy;
        this.sea = sea;
        this.home = home;
        this.city = city;
        this.plays = plays;
        this.pace = pace ?? AskPace.Default;
        this.crew = crew ?? CrewPace.Default;
        seed = economy.worldSeed;
        at = home;
        yard = new Shipyard(city, price);
        journal.deliveredStanding = this.pace.deliveredStanding;
        SetBoat(AskBoat.Raft);
        var works = economy.At(home)?.works;
        if (works != null && this.crew.costs != CrewCosts.ByWorldDay) works.wornInDay = false;
    }

    void SetBoat(AskBoat b)
    {
        boat = b;
        journal.standingTimes = b == AskBoat.Canoe ? pace.canoeStandingTimes : 1f;
    }

    public double CostNow => crew.costs == CrewCosts.ByWorldDay ? now : costClock;

    public Hoard[] Hoards => new[] { strongbox, cargo, kit, spares, provisions.stores, pile };

    Hoard[] Aboard => new[] { strongbox, cargo, kit, spares, provisions.stores };

    public int Mouths => crew.players + hands.hands.Count;

    public int Float => crew.floatCoins + crew.floatAHand * hands.hands.Count;

    public int Size => boat == AskBoat.Ship ? Shipyard.ShipSize : boat == AskBoat.Canoe ? Shipyard.CanoeSize : Shipyard.RaftSize;

    public float ReachKm => boat == AskBoat.Raft ? pace.raftReachKm : boat == AskBoat.Canoe ? pace.canoeReachKm : float.PositiveInfinity;

    public float Kg => boat == AskBoat.Raft ? crew.raftKg : boat == AskBoat.Canoe ? crew.canoeKg : crew.shipKg;

    public float Hour => (float)((now / pace.DaySeconds * 24.0 + crew.startHour) % 24.0);

    public int Standing => journal.Standing(city);

    public bool Settled(int place)
    {
        var s = economy.At(place);
        return s != null && (!s.barters || told);
    }

    public long HeldCoins
    {
        get
        {
            long n = 0;
            foreach (var h in Hoards) n += h.coins;
            return n;
        }
    }

    public long HeldGoodsWorth
    {
        get
        {
            long n = 0;
            foreach (var h in Hoards)
                foreach (var g in h.goods) n += (long)g.Value * Goods.Value(g.Key);
            return n;
        }
    }

    public float HoldKg
    {
        get
        {
            float kg = 0f;
            foreach (var h in Aboard)
                foreach (var g in h.goods) kg += g.Value * Goods.Of(g.Key).kg;
            return kg;
        }
    }

    public void Play(double until, int mostTurns = 1000000)
    {
        for (int n = 0; n < mostTurns && played < until; n++)
        {
            double was = now;
            Turn();
            if (now <= was) Pass(60.0, CrewTime.Waiting, crew.hurryTimes);
        }
    }

    void Turn()
    {
        Call();
        int next = Next();
        if (next < 0 || next == at)
        {
            Pass(System.Math.Max(60.0, (day + 1) * pace.DaySeconds - now), CrewTime.Waiting, crew.hurryTimes);
            return;
        }
        if (plays != CrewPlays.AsksOnly) BuyCargo(next);
        Sail(next);
    }

    public void Pass(double seconds, CrewTime what, double hurry = 1.0)
    {
        hurry = System.Math.Max(1.0, hurry);
        for (int guard = 0; seconds > 1e-9 && guard < 100000; guard++)
        {
            double boundary = (day + 1) * pace.DaySeconds;
            double step = System.Math.Min(seconds, boundary - now);
            now += step;
            seconds -= step;
            played += step / hurry;
            tally.world += step;
            tally.time[(int)what] += step / hurry;
            tally.eraSeconds[(int)boat] += step / hurry;
            if (what == CrewTime.Sailing) sailedSinceHarm += step;
            if (crew.costs != CrewCosts.ByWorldDay) CostsFor(crew.costs == CrewCosts.ByPlayedMinutes ? step / hurry : step / System.Math.Max(1f, crew.lighterTimes));
            if (now >= boundary - 1e-6)
            {
                now = System.Math.Max(now, boundary);
                NewDay();
            }
        }
    }

    void CostsFor(double seconds)
    {
        costClock += seconds;
        for (int guard = 0; costClock >= (costDays + 1) * pace.DaySeconds && guard < 1000; guard++)
        {
            costDays++;
            WearADay();
            provisions.Eat(Mouths);
            economy.At(home)?.works?.Wear();
        }
    }

    void WearADay()
    {
        foreach (var w in wear)
            if (w.Day()) harm.Add(Harm.Holed);
    }

    void NewDay()
    {
        day++;
        economy.Day();
        check?.Invoke();
        if (crew.costs == CrewCosts.ByWorldDay) WearADay();
        while (sailedSinceHarm >= pace.DaySeconds)
        {
            sailedSinceHarm -= pace.DaySeconds;
            sailingDays++;
            if (Every(crew.lineEveryDays)) harm.Add(Harm.PartedLine);
            if (Every(crew.holeEveryDays)) harm.Add(Harm.Holed);
            if (Every(crew.sailEveryDays)) harm.Add(Harm.BurntSail);
            if (Every(crew.mastEveryDays)) harm.Add(Harm.BrokenMast);
        }
        if (crew.costs == CrewCosts.ByWorldDay) provisions.Eat(Mouths);
        CountLapsed(journal.Lapse(now));
        foreach (var a in Active())
            if (now - takenAt[a.id] > crew.dropAfterDays * pace.DaySeconds) Drop(a);
        eachDay?.Invoke(this);
    }

    bool Every(int days) => days > 0 && sailingDays % days == 0;

    void Record(DeedKind kind, string what, int where, int count) => CountLapsed(journal.Record(new Deed(kind, what, where, count, now)));

    void CountLapsed(List<Ask> moved)
    {
        foreach (var a in moved)
            if (a.state == AskState.Failed && !dropped.Contains(a.id)) tally.kinds.Of(a.archetype).lapsed[(int)boat]++;
    }

    void Spent(string kind, int coins)
    {
        if (coins > 0) tally.spent[kind] = (tally.spent.TryGetValue(kind, out var n) ? n : 0) + coins;
    }

    List<Ask> Active()
    {
        var list = new List<Ask>();
        foreach (var a in journal.asks)
            if (a.state == AskState.Taken && !dropped.Contains(a.id)) list.Add(a);
        return list;
    }

    void Drop(Ask a)
    {
        if (!dropped.Add(a.id)) return;
        RunOf(a)?.GiveBack(economy);
        tally.dropped++;
        tally.kinds.Of(a.archetype).givenUp[(int)boat]++;
        says?.Invoke($"  dropped {a.archetype} {a.id}: {a}");
    }

    double Landing(int to)
    {
        if (boat != AskBoat.Ship) return crew.landMinutes * 60.0;
        bool quay = to == city || to == home && economy.At(home)?.Has(VillageWork.DredgedQuay) == true;
        return (quay ? crew.landMinutes : crew.shipLandMinutes) * 60.0;
    }

    public double WaySeconds(int from, int to)
    {
        if (from == to) return 0.0;
        var key = (from, to, boat);
        if (ways.TryGetValue(key, out var s)) return s;
        float km = sea.WayKm(from, to, ReachKm);
        s = float.IsInfinity(km) || float.IsNaN(km) ? double.PositiveInfinity : km * 1000.0 / pace.MetresASecond(boat) + Landing(to);
        ways[key] = s;
        return s;
    }

    void Pile()
    {
        if (at != home || !crew.pileAtHome) return;
        var (from, to) = boat == AskBoat.Raft ? (kit, pile) : (pile, kit);
        foreach (var g in new List<string>(from.goods.Keys)) from.MoveGood(to, g, from.Has(g));
    }

    void Call()
    {
        Record(DeedKind.Reached, "", at, 1);
        Pile();
        Work();
        Claim();
        var s = economy.At(at);
        if (!told && Barter.Tells(boat == AskBoat.Ship, at == home))
        {
            told = true;
            foreach (var t in Barter.Tale(economy, sea, home)) says?.Invoke($"  the elders tell of {t.place}, {t.km:0} km off, where they barter {t.good}");
        }
        if (s != null && s.barters)
        {
            Pass(crew.callMinutes * 60.0, CrewTime.Ashore);
            SwapCargo(s);
            if (cargo.goods.Count == 0) Board();
            Work();
        }
        else if (s != null)
        {
            Pass(crew.callMinutes * 60.0, CrewTime.Ashore);
            Upkeep(s);
            Wages();
            Repairs();
            economy.ledger.why = "provisions";
            Spent("provisions", provisions.Stock(economy, strongbox, at, Mouths, crew.storesDays));
            SellSwapped();
            SellCargo();
            SellHold();
            Goals();
            if (plays != CrewPlays.TradeOnly || boat == AskBoat.Raft) Board();
            Work();
            Hire();
        }
        else
        {
            GatherKit();
            Work();
        }
        check?.Invoke();
    }

    void Upkeep(Settlement s)
    {
        economy.ledger.why = "upkeep";
        if (Shipyard.CanMend(s))
            foreach (var w in wear) Spent("upkeep", System.Math.Max(0, w.Mend(economy, strongbox, at)));
        if (at == home && s.works != null) Spent("upkeep", s.works.KeepUp(strongbox, s, System.Math.Max(0, strongbox.coins - Float)));
    }

    void Wages()
    {
        Spent("wages", economy.PayWages(hands, strongbox, at, CostNow).paid);
        tally.walkedOff += provisions.LeaveIfHungry(hands).Count;
    }

    void Repairs()
    {
        economy.ledger.why = "repairs";
        for (int k = harm.Count - 1; k >= 0; k--)
        {
            int cost = Shipyard.CostOf(economy, spares, at, harm[k], Size);
            if (cost < 0 || strongbox.coins - cost < Float) continue;
            int paid = Shipyard.Mend(economy, strongbox, spares, at, harm[k], Size);
            if (paid < 0) continue;
            Spent("repairs", paid);
            harm.RemoveAt(k);
        }
    }

    void Hire()
    {
        int wanted = boat == AskBoat.Ship ? crew.shipHands * System.Math.Max(1, ships) : boat == AskBoat.Canoe ? crew.canoeHands : 0;
        for (int n = 0; n < crew.shipHands * 2 && hands.hands.Count < wanted; n++)
        {
            hands.Hire(Crewing.ForHire(seed, at, day, slot++ % 16), CostNow);
            tally.hired++;
        }
    }

    HashSet<string> Needed()
    {
        var need = new HashSet<string>(System.StringComparer.Ordinal);
        foreach (var a in Active())
            foreach (var st in a.steps)
                if (st.kind == DeedKind.Gave && !st.Done) need.Add(st.what);
        return need;
    }

    int KitWanted(string good) => System.Math.Max(0, KitNeed(good) - kit.Has(good) - pile.Has(good));

    bool CityLacks(string good, int count)
    {
        var c = economy.At(city);
        return c == null || c.Stock(good) - Trader.LeavesStock < count;
    }

    int KitNeed(string good)
    {
        int want = 0;
        if (boat == AskBoat.Raft)
            foreach (var g in Shipyard.GoodsFor(Build.Canoe))
                if (g.good == good) want = g.count;
        if (boat == AskBoat.Canoe && yard.state == ShipOrderState.None)
            foreach (var g in Shipyard.GoodsFor(Build.Ship))
                if (g.good == good && (crew.shipKitAtCity ? CityLacks(good, g.count) : good != ShipPrice.Sailcloth)) want = g.count;
        if (boat == AskBoat.Ship)
        {
            var w = economy.At(home)?.works;
            int k = w == null ? -1 : w.Next;
            if (k >= 0) want = w.GoodsWanted(k, good);
        }
        return want;
    }

    void SellHold()
    {
        var s = economy.At(at);
        var need = Needed();
        if (crew.shipKitAtCity && boat == AskBoat.Canoe && HoldKg > Kg * crew.kitShareOfHold)
            foreach (var g in new List<string>(kit.goods.Keys))
            {
                int over = kit.Has(g) - KitNeed(g);
                if (over > 0) kit.MoveGood(strongbox, g, over);
            }
        foreach (var g in new List<string>(strongbox.goods.Keys))
        {
            if (need.Contains(g) || !Traded(g)) continue;
            if (g == Water)
            {
                strongbox.Take(g, strongbox.Has(g));
                continue;
            }
            int toKit = System.Math.Min(strongbox.Has(g), KitWanted(g));
            if (toKit > 0) strongbox.MoveGood(kit, g, toKit);
            int n = strongbox.Has(g);
            if (n <= 0) continue;
            economy.ledger.why = "the crew sells what it was paid in";
            tally.inKindSold += economy.Sell(strongbox, at, g, n);
            if ((at == home || crew.leaveUnsold && HoldKg > Kg * crew.kitShareOfHold) && strongbox.Has(g) > 0) strongbox.MoveGood(s.chest, g, strongbox.Has(g));
        }
    }

    void SellCargo()
    {
        if (cargo.goods.Count == 0 || cargoTo >= 0 && cargoTo != at) return;
        economy.ledger.why = "the crew sells its cargo";
        foreach (var g in new List<string>(cargo.goods.Keys))
        {
            int paid = economy.Sell(cargo, at, g, cargo.Has(g));
            tally.cargoSold += paid;
            tally.eraEarned[(int)boat] += paid;
        }
        if (cargo.coins > 0) cargo.MoveCoins(strongbox, cargo.coins, "the crew's own");
        cargoTo = -1;
    }

    (string good, int units, int cost, int gain) BestCargo(int from, int to)
    {
        var here = economy.At(from);
        var there = economy.At(to);
        if (here == null || there == null || from == to) return (null, 0, 0, 0);
        string best = null;
        int bestUnits = 0, bestCost = 0, bestGain = 0;
        int purse = strongbox.coins - Float, spare = economy.Spare(there);
        float room = Kg - HoldKg;
        foreach (var g in here.chest.goods)
        {
            if (Goods.Spoils(g.Key) || Goods.Value(g.Key) <= 0) continue;
            float kg = System.Math.Max(0.01f, Goods.Of(g.Key).kg);
            int units = 0, cost = 0, sell = 0;
            for (int k = 0; k < crew.cargoMost && g.Value - k > Trader.LeavesStock && (units + 1) * kg <= room; k++)
            {
                int buy = Market.PriceAt(here, g.Key, g.Value - 1 - k);
                int pays = Market.PriceAt(there, g.Key, there.Stock(g.Key) + 1 + k);
                if (pays <= buy || cost + buy > purse || sell + pays > spare) break;
                units++;
                cost += buy;
                sell += pays;
            }
            if (sell - cost > bestGain)
            {
                best = g.Key;
                bestUnits = units;
                bestCost = cost;
                bestGain = sell - cost;
            }
        }
        return (best, bestUnits, bestCost, bestGain);
    }

    void BuyCargo(int next)
    {
        if (cargo.goods.Count > 0 || !Settled(at) || !Settled(next)) return;
        if (economy.At(next).barters)
        {
            BuyForSwap(next);
            return;
        }
        var b = BestCargo(at, next);
        if (b.good == null || b.gain <= 0) return;
        economy.ledger.why = "the crew buys cargo";
        int before = strongbox.coins;
        economy.Buy(strongbox, cargo, at, b.good, b.units);
        int paid = before - strongbox.coins;
        tally.cargoBought += paid;
        tally.eraEarned[(int)boat] -= paid;
        if (cargo.goods.Count > 0) cargoTo = next;
        Pass(crew.loadMinutes * 60.0, CrewTime.Ashore);
    }

    (string give, int units, int cost, string get, int got, int market, int sale, double seconds) SwapPlan(int from, int to)
    {
        var none = ((string)null, 0, 0, (string)null, 0, -1, 0, double.PositiveInfinity);
        var here = economy.At(from);
        var far = economy.At(to);
        if (here == null || here.barters || far == null || !far.barters || far.special == null) return none;
        string get = far.special;
        float room = Kg - HoldKg, getKg = System.Math.Max(0.01f, Goods.Of(get).kg);
        int purse = strongbox.coins - Float;
        var best = none;
        double bestRate = 0.0;
        foreach (var g in here.chest.goods)
        {
            if (g.Key == get || Goods.Spoils(g.Key) || Goods.Value(g.Key) <= 0) continue;
            float kg = System.Math.Max(0.01f, Goods.Of(g.Key).kg);
            int units = 0, cost = 0;
            for (int k = 0; k < crew.cargoMost && g.Value - k > Trader.LeavesStock && (units + 1) * kg <= room; k++)
            {
                int buy = Market.PriceAt(here, g.Key, g.Value - 1 - k);
                if (Market.PriceAt(far, g.Key, far.Stock(g.Key) + 1 + k) <= buy || cost + buy > purse) break;
                units++;
                cost += buy;
            }
            if (units == 0) continue;
            int got = System.Math.Min(Barter.Quote(far, g.Key, units, get), (int)(room / getKg));
            if (got <= 0) continue;
            var (market, sale) = SwapMarket(to, get, got);
            if (market < 0) continue;
            double seconds = WaySeconds(from, to) + WaySeconds(to, market);
            double rate = (sale - cost) / System.Math.Max(crew.leastMinutes * 60.0, seconds);
            if (sale - cost >= SwapLeast && rate > bestRate)
            {
                bestRate = rate;
                best = (g.Key, units, cost, get, got, market, sale, seconds);
            }
        }
        return best;
    }

    (int market, int sale) SwapMarket(int from, string good, int count)
    {
        int best = -1, bestSale = 0;
        double bestRate = 0.0;
        foreach (var p in sea.Places)
        {
            var m = economy.At(p);
            if (m == null || m.barters || p == from) continue;
            double s = WaySeconds(from, p);
            if (double.IsInfinity(s)) continue;
            int sale = 0, spare = economy.Spare(m);
            for (int k = 0; k < count; k++)
            {
                int pays = Market.PriceAt(m, good, m.Stock(good) + 1 + k);
                if (sale + pays > spare) break;
                sale += pays;
            }
            double rate = sale / System.Math.Max(crew.leastMinutes * 60.0, s);
            if (sale > 0 && rate > bestRate)
            {
                bestRate = rate;
                best = p;
                bestSale = sale;
            }
        }
        return (best, bestSale);
    }

    int SwapStop()
    {
        if (!told || boat != AskBoat.Ship || plays == CrewPlays.AsksOnly || cargo.goods.Count > 0 || !Settled(at) || economy.At(at).barters) return -1;
        int best = -1;
        double bestRate = 0.0;
        foreach (var s in economy.settlements.Values)
        {
            if (!s.barters) continue;
            var plan = SwapPlan(at, s.place);
            if (plan.give == null) continue;
            double rate = (plan.sale - plan.cost) / System.Math.Max(crew.leastMinutes * 60.0, plan.seconds);
            if (rate > bestRate)
            {
                bestRate = rate;
                best = s.place;
            }
        }
        return best;
    }

    void BuyForSwap(int next)
    {
        var plan = SwapPlan(at, next);
        if (plan.give == null) return;
        economy.ledger.why = "the crew buys goods to swap";
        int before = strongbox.coins;
        economy.Buy(strongbox, cargo, at, plan.give, plan.units);
        int paid = before - strongbox.coins;
        tally.cargoBought += paid;
        tally.eraEarned[(int)boat] -= paid;
        if (cargo.goods.Count == 0) return;
        swapGood = plan.get;
        swapCost = paid;
        cargoTo = next;
        says?.Invoke($"  bought {cargo.Has(plan.give)} {plan.give} for {paid} to swap at {next} for {plan.get}");
        Pass(crew.loadMinutes * 60.0, CrewTime.Ashore);
    }

    void SwapCargo(Settlement s)
    {
        if (cargoTo != at || swapGood == null) return;
        foreach (var g in new List<string>(cargo.goods.Keys))
        {
            if (g == swapGood) continue;
            var (got, gave) = Barter.Swap(s, cargo, g, swapGood);
            if (got > 0) says?.Invoke($"  swapped {gave} {g} for {got} {swapGood}");
        }
        cargoTo = cargo.Has(swapGood) > 0 ? SwapMarket(at, swapGood, cargo.Has(swapGood)).market : -1;
        says?.Invoke($"  the swapped goods go to {cargoTo}");
        Pass(crew.loadMinutes * 60.0, CrewTime.Ashore);
    }

    void SellSwapped()
    {
        if (swapGood == null || cargoTo >= 0 && cargoTo != at || cargo.Has(swapGood) == 0) return;
        economy.ledger.why = "the crew sells what it swapped for";
        int sold = economy.Sell(cargo, at, swapGood, cargo.Has(swapGood));
        tally.cargoSold += sold;
        tally.eraEarned[(int)boat] += sold;
        if (sold > swapCost)
        {
            tally.swapRuns++;
            tally.swapGain += sold - swapCost;
        }
        says?.Invoke($"  sold {swapGood} for {sold}, the goods swapped for it cost {swapCost}");
        swapGood = null;
        swapCost = 0;
    }

    int BestTrade()
    {
        int best = -1;
        double rate = 0.0;
        foreach (var p in sea.Places)
        {
            if (p == at || !Settled(p)) continue;
            double s = WaySeconds(at, p);
            if (double.IsInfinity(s)) continue;
            var b = BestCargo(at, p);
            double r = b.gain / System.Math.Max(crew.leastMinutes * 60.0, s);
            if (b.good != null && r > rate)
            {
                rate = r;
                best = p;
            }
        }
        return best;
    }

    void GatherKit()
    {
        if (!Saving) return;
        var here = sea.GoodsOf(at);
        foreach (var g in here)
        {
            int want = KitWanted(g);
            if (want <= 0) continue;
            float kg = System.Math.Max(0.01f, Goods.Of(g).kg);
            int n = System.Math.Min(want, (int)(KitRoom / kg));
            if (n <= 0) continue;
            Pass(n * GatherMinutes(g) * 60.0, CrewTime.Ashore);
            kit.Add(g, n);
        }
    }

    float KitRoom
    {
        get
        {
            float kg = 0f;
            foreach (var g in kit.goods) kg += g.Value * Goods.Of(g.Key).kg;
            return boat == AskBoat.Raft ? Kg - HoldKg : System.Math.Min(Kg - HoldKg, Kg * crew.kitShareOfHold - kg);
        }
    }

    static bool Traded(string good) => good != Parcel && good != Passenger && good != MarketRun.Load;

    MarketRun RunOf(Ask a) => a.archetype == MarketRun.Kind ? marketRuns.Find(r => r.ask == a) : null;

    float GatherMinutes(string good) => good == ShipPrice.Timber ? crew.timberMinutes : good == ShipPrice.Resin ? crew.resinMinutes : crew.gatherMinutes;

    void Goals()
    {
        var hereS = economy.At(at);
        if (boat == AskBoat.Raft)
        {
            if (at != home) return;
            economy.ledger.why = "boats";
            foreach (var g in new List<string>(pile.goods.Keys)) pile.MoveGood(kit, g, pile.Has(g));
            int cost = Shipyard.CostOfCanoe(economy, kit, at);
            if (cost < 0 || strongbox.coins - cost < Float)
            {
                Pile();
                return;
            }
            int paid = Shipyard.BuildCanoe(economy, strongbox, kit, at);
            if (paid < 0) return;
            Spent("boats", paid);
            SetBoat(AskBoat.Canoe);
            wear.Add(new Wear(Shipyard.CanoeSize) { hoursADay = crew.wearHoursADay });
            tally.reached[Canoe] = played;
            return;
        }
        if (BuildingTheShip)
        {
            if (crew.shipKitAtCity && boat == AskBoat.Canoe && at != city && hereS != null && yard.state == ShipOrderState.None && Saving) BuyKit(hereS);
            if (at != city) return;
            if (yard.Launch(at, now))
            {
                ships++;
                SetBoat(AskBoat.Ship);
                wear.Add(new Wear(Shipyard.ShipSize) { hoursADay = crew.wearHoursADay });
                tally.reached[ships == 1 ? ShipLaunched : SecondLaunched] = played;
                return;
            }
            if (yard.state == ShipOrderState.Building || boat == AskBoat.Canoe && yard.state == ShipOrderState.Launched) return;
            economy.ledger.why = "boats";
            int cost = yard.CostOf(economy, at, journal, kit);
            if (cost < 0 || strongbox.coins - cost < Float) return;
            int paid = yard.Order(economy, at, journal, strongbox, kit, now);
            if (paid < 0) return;
            Spent("boats", paid);
            tally.reached[ships == 0 ? ShipOrdered : SecondOrdered] = played;
            return;
        }
        if (boat != AskBoat.Ship) return;
        var village = economy.At(home);
        var w = village?.works;
        int k = w == null ? -1 : w.Next;
        if (k < 0) return;
        if (at != home)
        {
            if (hereS == null) return;
            economy.ledger.why = "works";
            foreach (var g in VillageWorks.Ladder[k].goods)
                for (int n = 0; n < g.count && KitWanted(g.good) > 0; n++)
                {
                    int price = Market.AsksFor(hereS, g.good);
                    if (price <= 0 || price > Goods.Value(g.good) * crew.kitDearest || strongbox.coins - price < Float) break;
                    int before = strongbox.coins;
                    if (economy.Buy(strongbox, kit, at, g.good, 1) == 0) break;
                    Spent("works", before - strongbox.coins);
                }
            return;
        }
        foreach (var g in VillageWorks.Ladder[k].goods) w.GiveIn(kit, g.good, kit.Has(g.good));
        economy.ledger.why = "works";
        Spent("works", w.PayIn(strongbox, village, strongbox.coins - Float));
        var raised = w.Raise(economy, village);
        if (raised != null) tally.reached[raised.ToString()] = played;
    }

    void BuyKit(Settlement here)
    {
        economy.ledger.why = "boats";
        foreach (var g in Shipyard.GoodsFor(Build.Ship))
            for (int n = 0; n < g.count && KitWanted(g.good) > 0 && KitRoom >= Goods.Of(g.good).kg; n++)
            {
                if (here.Stock(g.good) <= Trader.LeavesStock) break;
                int price = Market.AsksFor(here, g.good);
                if (price <= 0 || price > Goods.Value(g.good) * crew.kitDearest || strongbox.coins - price < Float) break;
                int before = strongbox.coins;
                if (economy.Buy(strongbox, kit, at, g.good, 1) == 0) break;
                Spent("boats", before - strongbox.coins);
            }
    }

    bool CanoeKitWanted
    {
        get
        {
            if (boat != AskBoat.Raft || !Saving) return false;
            foreach (var g in Shipyard.GoodsFor(Build.Canoe))
                if (KitWanted(g.good) > 0) return true;
            return false;
        }
    }

    bool ShipKitWanted
    {
        get
        {
            if (boat != AskBoat.Canoe || yard.state != ShipOrderState.None || Standing < yard.price.standing || strongbox.coins < (yard.price.coins + Float) * crew.startKitShare) return false;
            foreach (var g in Shipyard.GoodsFor(Build.Ship))
                if (KitWanted(g.good) > 0) return true;
            return false;
        }
    }

    bool WorksDone
    {
        get
        {
            var w = economy.At(home)?.works;
            return w == null || w.Next < 0;
        }
    }

    double RateOf(int place) => rates.TryGetValue(place, out var r) && (crew.forgetDays <= 0 || !lookedOn.TryGetValue(place, out var d) || day - d < crew.forgetDays) ? r : crew.guessBronzeAMinute;

    bool ForStanding => plays != CrewPlays.TradeOnly && boat == AskBoat.Canoe && yard.state == ShipOrderState.None && Standing < yard.price.standing && Saving;

    bool BuildingTheShip => boat == AskBoat.Canoe || ships == 1 && WorksDone;

    bool Saving
    {
        get
        {
            if (boat == AskBoat.Raft) return strongbox.coins >= (Shipyard.CoinsFor(Build.Canoe) + Float) * crew.startKitShare;
            if (BuildingTheShip) return yard.state != ShipOrderState.Building && strongbox.coins >= (yard.price.coins + Float) * crew.startKitShare;
            var w = economy.At(home)?.works;
            int k = w == null ? -1 : w.Next;
            return k >= 0 && strongbox.coins - Float >= w.CoinsWanted(k);
        }
    }

    int GoalStop()
    {
        if (boat == AskBoat.Raft)
        {
            if (!Saving) return -1;
            int src = KitSource();
            if (src >= 0) return src;
            return strongbox.coins >= Shipyard.CoinsFor(Build.Canoe) + Float ? home : -1;
        }
        if (BuildingTheShip)
        {
            if (yard.state == ShipOrderState.Building) return now >= yard.ReadyAt ? city : -1;
            if (boat == AskBoat.Ship && yard.state == ShipOrderState.Launched && ships >= 2) return -1;
            if (yard.state == ShipOrderState.Launched && boat == AskBoat.Canoe) return -1;
            int coins = yard.price.coins + Float;
            if (strongbox.coins < coins * crew.startKitShare) return -1;
            int src = KitSource();
            if (src >= 0) return src;
            if (crew.shipKitAtCity && boat == AskBoat.Canoe)
            {
                int market = KitMarket();
                if (market >= 0) return market;
            }
            return Standing >= yard.price.standing && strongbox.coins < coins ? -1 : city;
        }
        if (boat != AskBoat.Ship) return -1;
        var w = economy.At(home)?.works;
        int k = w == null ? -1 : w.Next;
        if (k < 0) return -1;
        if (strongbox.coins - Float < w.CoinsWanted(k)) return -1;
        int from = KitSource();
        if (from >= 0) return from;
        return home;
    }

    int KitMarket()
    {
        int best = -1;
        double bestS = double.PositiveInfinity;
        foreach (var p in sea.Places)
        {
            var s = economy.At(p);
            if (s == null || p == city) continue;
            bool sells = false;
            foreach (var g in Shipyard.GoodsFor(Build.Ship))
                if (KitWanted(g.good) > 0 && s.Stock(g.good) > Trader.LeavesStock && Market.AsksFor(s, g.good) <= Goods.Value(g.good) * crew.kitDearest && KitRoom >= Goods.Of(g.good).kg) sells = true;
            if (!sells) continue;
            if (p == at) return -1;
            double w = WaySeconds(at, p);
            if (w < bestS)
            {
                bestS = w;
                best = p;
            }
        }
        return double.IsInfinity(bestS) ? -1 : best;
    }

    int KitSource()
    {
        int best = -1;
        double bestS = double.PositiveInfinity;
        foreach (var p in sea.Places)
        {
            if (Settled(p)) continue;
            bool gives = false;
            foreach (var g in sea.GoodsOf(p))
                if (KitWanted(g) > 0 && KitRoom >= Goods.Of(g).kg) gives = true;
            if (!gives) continue;
            double s = WaySeconds(at, p);
            if (p == at) return -1;
            if (s < bestS)
            {
                bestS = s;
                best = p;
            }
        }
        return best;
    }

    void Board()
    {
        lookedOn[at] = day;
        var board = AskBoard.For(seed, at, day, sea, AskBoard.Slots, pace, economy.BoardTerms(at, boat));
        var run = at == home && plays != CrewPlays.TradeOnly && marketTerms != null && !marketRuns.Exists(r => !r.sold && !dropped.Contains(r.ask.id)) ? MarketRun.Offer(economy, home, day, sea, boat, pace, marketTerms) : null;
        if (run != null) board.Add(run.ask);
        var scored = new List<(Ask ask, double score, int worth, int unbacked, bool strung, double minutes, double meant)>();
        var current = CurrentStops();
        int goal = crew.onTheWayToTheShip && (ShipKitWanted || CanoeKitWanted) ? GoalStop() : -1;
        if (goal >= 0 && goal != at && !current.Contains(goal)) current.Add(goal);
        double tour = Tour(current);
        foreach (var a in board)
        {
            if (economy.SellsItself(a)) continue;
            if (read.Add(a.id)) tally.kinds.Of(a.archetype).offered[(int)boat]++;
            if (journal.asks.Exists(x => x.id == a.id)) continue;
            int worth = a.reward.coins;
            int unbacked = run != null && a == run.ask ? 0 : economy.Offer(a);
            var est = Estimate(a);
            if (!est.can) continue;
            var with = new List<int>(current);
            foreach (var p in est.stops)
                if (!with.Contains(p)) with.Add(p);
            double marginal = System.Math.Max(0.0, Tour(with) - tour) + est.actions;
            int pay = a.reward.coins + Carried(a.reward.goods, Kg - HoldKg);
            double score = (pay - est.cost) / System.Math.Max(crew.leastMinutes, marginal / 60.0);
            if (ForStanding) score = GivesStanding(a) ? System.Math.Max(score * crew.yardAsksTimes, crew.leastBronzeAMinute) : 0.0;
            scored.Add((a, score, worth, unbacked, current.Count > 0 && marginal < 0.6 * est.alone, marginal / 60.0, marginal / 60.0 * MeantRate(a, est.stops)));
        }
        scored.Sort((x, y) => y.score.CompareTo(x.score));
        rates[at] = scored.Count > 0 ? System.Math.Max(0.0, scored[0].score) : 0.0;
        foreach (var x in scored)
        {
            if (Active().Count >= crew.mostAsks || x.score < crew.leastBronzeAMinute) break;
            if (goal >= 0 && !x.strung) continue;
            if (!journal.Take(x.ask, now)) continue;
            if (run != null && x.ask == run.ask) marketRuns.Add(run);
            takenAt[x.ask.id] = now;
            tally.taken++;
            tally.kinds.Of(x.ask.archetype).taken[(int)boat]++;
            added[x.ask.id] = (x.minutes, x.meant);
            says?.Invoke($"  took {x.ask.archetype} {x.ask.id} ({x.score:0.0} a minute): {x.ask}");
            if (x.strung) tally.strung++;
            tally.worth += x.worth;
            tally.unbacked += x.unbacked;
            int offered = x.ask.reward.coins;
            foreach (var g in x.ask.reward.goods) offered += g.Value * Goods.Value(g.Key);
            owed[x.ask.id] = offered;
        }
    }

    float MeantRate(Ask a, List<int> stops)
    {
        if (a.archetype == MarketRun.Kind || a.steps.Exists(x => x.kind == DeedKind.Weathered)) return pace.bronzeAMinute * pace.farRate;
        float km = 0f;
        foreach (var p in stops) km = System.Math.Max(km, sea.KmBetween(a.giver, p));
        return pace.Rate(km);
    }

    bool GivesStanding(Ask a) => a.giver == city && a.reward.standing > 0 || a.PaysAt == city && a.PaysAt != a.giver && journal.deliveredStanding > 0;

    List<int> CurrentStops()
    {
        var list = new List<int>();
        foreach (var a in Active())
        {
            int p = NextStop(a);
            if (p >= 0 && p != at && !list.Contains(p)) list.Add(p);
            if (a.PaysAt != at && !list.Contains(a.PaysAt)) list.Add(a.PaysAt);
        }
        if (cargoTo >= 0 && cargoTo != at && !list.Contains(cargoTo)) list.Add(cargoTo);
        return list;
    }

    double Tour(List<int> places)
    {
        var left = new List<int>(places);
        int from = at;
        double sum = 0.0;
        for (int guard = 0; left.Count > 0 && guard < 64; guard++)
        {
            int best = 0;
            for (int k = 1; k < left.Count; k++)
                if (WaySeconds(from, left[k]) < WaySeconds(from, left[best])) best = k;
            sum += WaySeconds(from, left[best]);
            from = left[best];
            left.RemoveAt(best);
        }
        return sum;
    }

    (bool can, List<int> stops, double alone, double actions, int cost) Estimate(Ask a)
    {
        var stops = new List<int>();
        double actions = 0.0;
        int cost = 0;
        float kg = 0f;
        foreach (var st in a.steps)
        {
            switch (st.kind)
            {
                case DeedKind.Got:
                    stops.Add(st.where);
                    actions += Traded(st.what) ? st.need * GatherMinutes(st.what) * 60.0 : crew.loadMinutes * 60.0;
                    break;
                case DeedKind.Gave:
                    kg += st.need * Goods.Of(st.what).kg;
                    if (st.what == Water)
                    {
                        if (!Settled(at)) return (false, null, 0, 0, 0);
                        actions += crew.waterMinutes * 60.0;
                    }
                    else if (Traded(st.what) && !a.steps.Exists(x => (x.kind == DeedKind.Caught || x.kind == DeedKind.Got) && x.what == st.what) && strongbox.Has(st.what) < st.need)
                    {
                        int src = GoodSource(st.what, st.need);
                        if (src < 0) return (false, null, 0, 0, 0);
                        stops.Add(src);
                        if (Settled(src)) cost += economy.CostOf(src, st.what, st.need);
                        else actions += st.need * GatherMinutes(st.what) * 60.0;
                    }
                    stops.Add(st.where);
                    actions += crew.loadMinutes * 60.0;
                    break;
                case DeedKind.Reached:
                    stops.Add(st.where);
                    break;
                case DeedKind.Sounded:
                    if (boat == AskBoat.Raft) return (false, null, 0, 0, 0);
                    stops.Add(st.where);
                    actions += st.need * crew.soundMinutes * 60.0;
                    break;
                case DeedKind.Caught:
                    stops.Add(a.giver);
                    actions += st.need * crew.FishEachMinutes(pace.dayMinutes) * 60.0;
                    break;
                case DeedKind.Weathered:
                    if (boat != AskBoat.Ship) return (false, null, 0, 0, 0);
                    break;
                default:
                    return (false, null, 0, 0, 0);
            }
        }
        if (stops.Count == 0 || stops[stops.Count - 1] != a.PaysAt) stops.Add(a.PaysAt);
        if (kg > Kg - HoldKg) return (false, null, 0, 0, 0);
        double alone = actions;
        int from = at;
        foreach (var p in stops)
        {
            alone += WaySeconds(from, p);
            from = p;
        }
        if (double.IsInfinity(alone) || now + alone > a.DueBy(now)) return (false, null, 0, 0, 0);
        return (true, stops, alone, actions, cost);
    }

    int GoodSource(string good, int need)
    {
        int best = -1;
        double bestS = double.PositiveInfinity;
        foreach (var p in sea.Places)
        {
            bool has = System.Array.IndexOf(sea.GoodsOf(p), good) >= 0;
            var s = economy.At(p);
            if (s != null) has = s.Stock(good) - Trader.LeavesStock >= need;
            if (!has) continue;
            double w = WaySeconds(at, p);
            if (w < bestS)
            {
                bestS = w;
                best = p;
            }
        }
        return double.IsInfinity(bestS) ? -1 : best;
    }

    int NextStop(Ask a)
    {
        int k = a.Current;
        if (k >= a.steps.Count) return a.PaysAt;
        var st = a.steps[k];
        switch (st.kind)
        {
            case DeedKind.Got:
            case DeedKind.Reached:
            case DeedKind.Sounded:
                return st.where;
            case DeedKind.Caught:
                return a.giver;
            case DeedKind.Gave:
                if (strongbox.Has(st.what) >= st.need - st.done) return st.where;
                if (st.what == Water) return Settled(at) ? at : NearestSettled();
                if (!Traded(st.what)) return -1;
                return GoodSource(st.what, st.need - st.done);
            case DeedKind.Weathered:
                return boat == AskBoat.Ship ? -2 : -1;
        }
        return -1;
    }

    int NearestSettled()
    {
        int best = -1;
        double bestS = double.PositiveInfinity;
        foreach (var p in sea.Places)
        {
            if (!Settled(p) || p == at) continue;
            double s = WaySeconds(at, p);
            if (s < bestS)
            {
                bestS = s;
                best = p;
            }
        }
        return best;
    }

    void Work()
    {
        for (int pass = 0; pass < MostWorkPasses; pass++)
        {
            bool moved = false;
            foreach (var a in Active()) moved |= WorkOn(a);
            Claim();
            if (!moved) break;
        }
    }

    bool WorkOn(Ask a)
    {
        int k = a.Current;
        if (k >= a.steps.Count) return false;
        var st = a.steps[k];
        int left = st.need - st.done;
        switch (st.kind)
        {
            case DeedKind.Got:
                if (st.where != at) return false;
                strongbox.Add(st.what, left);
                if (st.what == MarketRun.Load) RunOf(a)?.Take(economy);
                Pass((Traded(st.what) ? left * GatherMinutes(st.what) : crew.loadMinutes) * 60.0, CrewTime.Ashore);
                Record(DeedKind.Got, st.what, at, left);
                return true;
            case DeedKind.Gave:
                if (strongbox.Has(st.what) >= left)
                {
                    if (st.where != at) return false;
                    strongbox.Take(st.what, left);
                    Pass(crew.loadMinutes * 60.0, CrewTime.Ashore);
                    Record(DeedKind.Gave, st.what, at, left);
                    return true;
                }
                if (st.what == Water)
                {
                    if (!Settled(at)) return false;
                    strongbox.Add(Water, left - strongbox.Has(Water));
                    Pass(crew.waterMinutes * 60.0, CrewTime.Ashore);
                    return true;
                }
                if (!Traded(st.what)) return false;
                int lack = left - strongbox.Has(st.what);
                var s = economy.At(at);
                if (s != null)
                {
                    if (s.Stock(st.what) - Trader.LeavesStock < lack) return false;
                    economy.ledger.why = "goods for an ask";
                    int before = strongbox.coins;
                    int got = economy.Buy(strongbox, at, st.what, lack);
                    Spent("goods for asks", before - strongbox.coins);
                    if (got == 0) return false;
                    Pass(crew.loadMinutes * 60.0, CrewTime.Ashore);
                    return true;
                }
                if (System.Array.IndexOf(sea.GoodsOf(at), st.what) < 0) return false;
                Pass(lack * GatherMinutes(st.what) * 60.0, CrewTime.Ashore);
                strongbox.Add(st.what, lack);
                return true;
            case DeedKind.Caught:
                if (at != a.giver) return false;
                float hour = Hour;
                if (hour < crew.fishFromHour || hour >= crew.fishToHour)
                {
                    double wait = ((crew.fishFromHour - hour + 24f) % 24f) / 24.0 * pace.DaySeconds;
                    Pass(wait, CrewTime.Waiting);
                }
                Pass(left * crew.FishEachMinutes(pace.dayMinutes) * 60.0, CrewTime.Fishing);
                strongbox.Add(st.what, left);
                Record(DeedKind.Caught, st.what, at, left);
                tally.feasts++;
                return true;
            case DeedKind.Sounded:
                if (st.where != at || boat == AskBoat.Raft) return false;
                Pass(left * crew.soundMinutes * 60.0, CrewTime.Ashore);
                Record(DeedKind.Sounded, st.what, at, left);
                return true;
            case DeedKind.Reached:
                if (st.where != at) return false;
                Record(DeedKind.Reached, "", at, 1);
                return a.Current != k;
        }
        return false;
    }

    void Claim()
    {
        foreach (var a in journal.asks)
        {
            if (a.state != AskState.Done || a.PaysAt != at && !crew.paidWhereDone || economy.At(a.giver) == null) continue;
            var had = new List<int>();
            foreach (var g in a.reward.goods) had.Add(strongbox.Has(g.Key));
            var run = RunOf(a);
            int paid = run != null ? run.Sell(economy, journal, a.PaysAt, strongbox) : economy.Claim(journal, a, a.PaysAt, strongbox);
            if (paid < 0) continue;
            if (run != null)
            {
                tally.marketRuns++;
                tally.marketFetched += run.fetched;
                tally.marketHomeKept += run.homeKept;
                owed[a.id] = paid;
            }
            int given = InKind(a, had);
            Shed(a.reward.goods, economy.At(a.giver).chest);
            int kind = InKind(a, had);
            tally.askCoins += paid;
            tally.inKind += kind;
            tally.jobs++;
            CountPaid(a, paid, kind);
            says?.Invoke($"  paid {a.archetype} {a.id}: {paid} coins and {kind} in goods");
            tally.eraJobs[(int)boat]++;
            tally.eraEarned[(int)boat] += paid + kind;
            int due = owed.TryGetValue(a.id, out var o) ? o : a.reward.coins;
            tally.owedClaimed += due;
            tally.shortPaid += due - paid - given;
        }
        check?.Invoke();
    }

    void CountPaid(Ask a, int coins, int goods)
    {
        var row = tally.kinds.Of(a.archetype);
        int b = (int)boat;
        row.paid[b]++;
        row.coins[b] += coins;
        row.goods[b] += goods;
        row.handed[b] += OwnGoodsWorth(a);
        row.minutes[b] += added[a.id].minutes;
        row.meant[b] += added[a.id].meant;
    }

    static bool OwnGoods(Ask a, AskStep st) => st.kind == DeedKind.Gave && st.what != Water && Traded(st.what) && !a.steps.Exists(x => (x.kind == DeedKind.Caught || x.kind == DeedKind.Got) && x.what == st.what);

    static int OwnGoodsWorth(Ask a)
    {
        int worth = 0;
        foreach (var st in a.steps)
            if (OwnGoods(a, st)) worth += st.need * Goods.Value(st.what);
        return worth;
    }

    int InKind(Ask a, List<int> had)
    {
        int kind = 0;
        for (int k = 0; k < a.reward.goods.Count; k++) kind += (strongbox.Has(a.reward.goods[k].Key) - had[k]) * Goods.Value(a.reward.goods[k].Key);
        return kind;
    }

    static int Carried(List<KeyValuePair<string, int>> goods, float room)
    {
        int worth = 0;
        foreach (var g in goods)
        {
            float kg = System.Math.Max(0.01f, Goods.Of(g.Key).kg);
            int n = System.Math.Min(g.Value, (int)(System.Math.Max(0f, room) / kg));
            worth += n * Goods.Value(g.Key);
            room -= n * kg;
        }
        return worth;
    }

    void Shed(List<KeyValuePair<string, int>> goods, Hoard back)
    {
        for (int guard = 0; HoldKg > Kg && guard < goods.Count * 2; guard++)
        {
            string worst = null;
            float least = float.MaxValue;
            foreach (var g in goods)
            {
                float kg = System.Math.Max(0.01f, Goods.Of(g.Key).kg);
                float per = Goods.Value(g.Key) / kg;
                if (strongbox.Has(g.Key) > 0 && per < least)
                {
                    least = per;
                    worst = g.Key;
                }
            }
            if (worst == null) return;
            float each = System.Math.Max(0.01f, Goods.Of(worst).kg);
            int n = System.Math.Min(strongbox.Has(worst), (int)System.Math.Ceiling((HoldKg - Kg) / each));
            strongbox.MoveGood(back, worst, n);
        }
    }

    int Next()
    {
        int best = -1;
        double bestUntil = double.PositiveInfinity, bestS = double.PositiveInfinity;
        void Want(int p, double until)
        {
            if (p < 0 || p == at) return;
            double s = WaySeconds(at, p);
            if (double.IsInfinity(s)) return;
            if (until < bestUntil || until == bestUntil && s < bestS)
            {
                best = p;
                bestUntil = until;
                bestS = s;
            }
        }
        foreach (var a in Active())
        {
            int p = NextStop(a);
            if (p == -1 || p >= 0 && p != at && double.IsInfinity(WaySeconds(at, p)))
            {
                Drop(a);
                continue;
            }
            Want(p, crew.oldestFirst && double.IsInfinity(a.until) && takenAt.TryGetValue(a.id, out var took) ? took + crew.dropAfterDays * pace.DaySeconds : a.until);
        }
        Want(GoalStop(), double.PositiveInfinity);
        Want(SwapStop(), double.PositiveInfinity);
        if (cargo.goods.Count > 0) Want(cargoTo, double.PositiveInfinity);
        if (best >= 0) return best;
        if (plays == CrewPlays.TradeOnly && boat != AskBoat.Raft) return BestTrade();
        if (ForStanding && at == city) return -1;
        if (boat == AskBoat.Canoe && Standing < yard.price.standing && (!lookedOn.TryGetValue(city, out var d) || day - d >= crew.cityEveryDays) && !double.IsInfinity(WaySeconds(at, city))) return city;
        double hour = 3600.0, most = Settled(at) && day - idleSince < crew.idleMostDays ? RateOf(at) * hour / (hour + pace.DaySeconds / crew.hurryTimes) : 0.0;
        foreach (var p in sea.Places)
        {
            if (p == at || !Settled(p) || lookedOn.TryGetValue(p, out var seen) && day - seen < crew.lookAgainDays) continue;
            double s = WaySeconds(at, p);
            if (double.IsInfinity(s)) continue;
            double v = RateOf(p) * hour / (hour + s / crew.hurryTimes);
            if (v > most)
            {
                most = v;
                best = p;
            }
        }
        return best;
    }

    void Sail(int to)
    {
        idleSince = day;
        float reach = ReachKm, speed = pace.MetresASecond(boat);
        float km = sea.WayKm(at, to, reach);
        if (float.IsInfinity(km) || float.IsNaN(km)) return;
        double seconds = km * 1000.0 / speed, lead = crew.signMinutes * 60.0;
        says?.Invoke($"{played / 60.0:0} min ({now / 60.0:0} on the world's clock), {boat}, {strongbox.coins} coins, standing {Standing}, asks {Active().Count}: {at} to {to}, {km:0.0} km, {seconds / 60.0:0} min");
        var storm = sea.Ahead(at, to, reach, now, speed);
        for (int w = 0; w < crew.mostWaits && boat != AskBoat.Ship && storm.met && storm.after <= lead; w++)
        {
            Pass(crew.waitMinutes * 60.0, CrewTime.Waiting);
            tally.stormWaits++;
            storm = sea.Ahead(at, to, reach, now, speed);
        }
        if (!storm.met || storm.after >= seconds)
        {
            Pass(seconds, CrewTime.Sailing, crew.hurryTimes);
            Arrive(to);
            return;
        }
        if (boat == AskBoat.Ship)
        {
            Pass(System.Math.Max(0.0, storm.after - lead), CrewTime.Sailing, crew.hurryTimes);
            Pass(seconds - System.Math.Max(0.0, storm.after - lead) + storm.lasts * crew.shipRideOutTimes, CrewTime.Sailing);
            Record(DeedKind.Weathered, "storm", Deed.AtSea, 1);
            tally.riddenOut++;
            Arrive(to);
            return;
        }
        double seen = System.Math.Max(0.0, storm.after - lead);
        if (seen <= lead)
        {
            Pass(seen, CrewTime.Sailing, crew.hurryTimes);
            Pass(seen, CrewTime.Sailing);
            tally.turnedBack++;
            return;
        }
        bool canoe = boat == AskBoat.Canoe;
        Pass(seen, CrewTime.Sailing, crew.hurryTimes);
        Pass(seconds - seen + storm.lasts * (canoe ? crew.canoeRideOutTimes : crew.raftRideOutTimes), CrewTime.Sailing);
        harm.Add(canoe ? Harm.PartedLine : Harm.Holed);
        if (!canoe)
        {
            cargo.goods.Clear();
            cargoTo = -1;
            tally.cargoLost++;
        }
        Record(DeedKind.Weathered, "storm", Deed.AtSea, 1);
        tally.riddenOut++;
        says?.Invoke($"  rode out a storm of {storm.lasts / 60.0:0} min {storm.after / 60.0:0} min out");
        Arrive(to);
    }

    void Arrive(int to)
    {
        Pass(Landing(to), CrewTime.Ashore);
        at = to;
    }
}
