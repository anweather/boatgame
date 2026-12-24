// The first study's crew played on, evening after evening, with a raft and no canoe, until the ship is paid for and ordered at the city or ten evenings have passed (EveningCrew's third half, in the places it leaves open): when the crew leaves the village for the city, how it finds a way there (island by island within the raft's reach, looking from each hilltop, and across the open water when no island is left to try), the ship's timber, resin and cloth bought or fetched a hold at a time, what the village sells for the raft, the load for the city's market, and what still held the ship up at every minute.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class EveningCrew
{
    public const int MostEvenings = 10, DaresToKm = 40;
    const double DaredPassage = 14 * 3600.0, ThinPay = 60.0, FarChestMinutes = 20.0, HomeFirstMinutes = 25.0;
    static readonly string[] ShipGoods = { ShipPrice.Timber, ShipPrice.Resin, ShipPrice.Sailcloth };

    public WayRules way;
    public WayTold told_;
    readonly Hoard pile = new(HoardKind.Chest), slip = new(HoardKind.Chest);
    readonly HashSet<string> owned = new();
    readonly RaftFit raft = new();
    readonly HashSet<int> climbed = new(), nights = new();
    int piece, homeAsks, homeWords, homeJobs;
    bool shipPaid;

    partial void OnTheWay(int to);
    partial void AtSea();
    partial void AtLast(int to);
    partial void Next(ref bool gone);
    partial void Snapped(Cut cut);
    partial void OnTheirWord();
    partial void Evenings();
    partial void BringsToTheYard();

    bool noTimberYet = true;
    bool sailing, setOut, provided;
    double loomReady = double.NaN, lastRunRate = -1.0;
    MarketRun run;
    (double played, double world, double km, int nights, int storms, int turned, int landed)? leftHome;

    int City => world.city;

    bool CityKnown => sea.visited.Contains(City);

    TriedPiece Piece => way.pieces[Math.Min(piece, way.pieces.Length - 1)];

    public WayTold PlayToTheShip(WayRules rules)
    {
        way = rules;
        told_ = new WayTold { seed = e.seed, crew = temper.name, players = players, cityKm = e.cityKm, theme = sea.Of(City).theme };
        e.length = MostEvenings * Evening.Length;
        raftReach = this.rules.pace.raftReachKm;
        if (way.yardKeeps)
            foreach (var g in ShipGoods) economy.At(City).chest.MoveGood(slip, g, Math.Min(NeedInAll(g), economy.At(City).Stock(g)));
        Play();
        told_.Close(e, Snap());
        return told_;
    }

    int NeedInAll(string good) => way.pieces.Sum(p => p.Of(good));

    int NeedLeft(string good) => way.game ? yard.StillWanted(good) : way.pieces.Skip(piece).Sum(p => p.Of(good));

    int CoinsLeft => way.game ? yard.owed + yard.pieces.Skip(yard.paidAt.Count).Sum(p => p.coins) : way.pieces.Skip(piece).Sum(p => p.coins);

    int StandingWanted => way.pieces[^1].standing;

    static int ClothOfASail => ShipPrice.Default.clothASail;

    int Has(Hoard h, string good) => h.Has(good) + (good == ShipPrice.Sailcloth ? ClothOfASail * h.Has(ShipPrice.WovenSail) : 0);

    int Lack(string good) => Math.Max(0, NeedLeft(good) - Has(pile, good) - Has(kit, good));

    int CitySells(string good) => way.game ? NeedInAll(good) : way.yardKeeps ? slip.Has(good) : CityKnown ? Math.Max(0, economy.At(City).Stock(good)) : 0;

    int ToFetch(string good) => Math.Max(0, Lack(good) - CitySells(good));

    int ToBuyCost()
    {
        int sum = 0;
        foreach (var g in ShipGoods)
        {
            int n = Math.Min(Lack(g), CitySells(g));
            if (n > 0) sum += way.game ? n * yard.price.YardAsks(g) : way.yardKeeps ? n * Goods.Value(g) : Math.Max(0, economy.CostOf(City, g, n));
        }
        return sum;
    }

    bool NextPieceReady => way.backForThePiece && CityKnown && yard.Next != null && journal.Standing(City) >= yard.Next.standing && Held >= yard.Quote(economy, City, journal, kit).Total;

    bool CoinsReady => Held >= CoinsLeft + ToBuyCost();

    bool StandingReady => journal.Standing(City) >= StandingWanted;

    bool GoodsReady => ShipGoods.All(g => ToFetch(g) == 0);

    partial void Holds(ref float kg)
    {
        if (way == null) return;
        if (boat == AskBoat.Raft) kg = raft.HoldKg();
        foreach (var t in way.things)
            if (t.holdKg > 0f && owned.Contains(t.name)) kg = t.holdKg;
        if (run != null) kg -= run.load.goods.Sum(g => g.Value * Goods.Of(g.Key).kg);
    }

    partial void Rigged(ref float v, SeaNow s, Vector2 heading)
    {
        if (way == null || way.slowRaft || boat != AskBoat.Raft || v <= 0f) return;
        bool Owns(Func<TriedThing, bool> of) => way.things.Any(t => of(t) && owned.Contains(t.name));
        v = Mathf.Max(RaftSpeeds.Rowed(s.level), RaftSpeeds.MetresASecond(Owns(t => t.sail), Owns(t => t.board), Owns(t => t.oar), Carried > RaftSpeeds.LadenFromKg, s.level, Vector2.Angle(heading, -s.toward)));
    }

    partial void Ticked(double worldStep, double real, string what)
    {
        if (way == null) return;
        sailing = what == "sailing";
        Evenings();
        if (sailing) AtSea();
        if (sailing && weather.At(pos, now).sun < NightSun)
        {
            int night = (int)Math.Floor(now / GameDay.Seconds + PaceSettings.NewWorldHour / 24.0 + 0.5);
            if (nights.Add(night) && nights.Count == 1) New("weather", "a night at sea");
        }
        double minutes = real / 60.0;
        bool coins = CoinsReady, standing = StandingReady, goods = GoodsReady;
        if (!coins) told_.Missing("coins", played, minutes);
        if (!standing) told_.Missing("standing", played, minutes);
        foreach (var g in ShipGoods)
            if (CityKnown && ToFetch(g) > 0) told_.Missing(g, played, minutes);
        if (!CityKnown) told_.Missing("the city not reached", played, minutes);
        else if (coins && standing && goods) told_.Missing("the way to the city", played, minutes);
        if (coins && !(standing && goods && CityKnown)) told_.coinsWaited += minutes;
        if (double.IsNaN(told_.citySeen) && sea.sighted.Contains(City)) told_.citySeen = played;
        if (double.IsNaN(told_.wayKnown) && !float.IsInfinity(sea.WayKm(Home, City, rules.pace.raftReachKm))) told_.wayKnown = played;
        while (played >= (told_.cuts.Count + 1) * Evening.Length - 1e-6 && told_.cuts.Count < MostEvenings) told_.cuts.Add(Snap());
    }

    Cut Snap()
    {
        var cut = Counted();
        Snapped(cut);
        return cut;
    }

    Cut Counted() => new()
    {
        played = played, world = now, km = e.km, coins = Held, standing = City >= 0 ? journal.Standing(City) : 0, earned = e.Earned, jobs = e.paid.Count(p => p.kind != "cargo"), landed = e.landed,
        places = sea.visited.Count, sighted = sea.sighted.Count, nights = nights.Count, storms = e.dangers.Count(d => d.storm), harms = e.dangers.Count(d => d.storm && d.size >= Harms), gales = e.dangers.Count(d => !d.storm),
        waits = e.stormsWaited, turned = e.turnedBack, works = VillageWorks.Ladder.Count(w => economy.At(Home).works.Built(w.work)), villageCoins = economy.At(Home).chest.coins, pieces = piece,
        timber = Has(pile, ShipPrice.Timber) + NeedInAll(ShipPrice.Timber) - NeedLeft(ShipPrice.Timber), resin = Has(pile, ShipPrice.Resin) + NeedInAll(ShipPrice.Resin) - NeedLeft(ShipPrice.Resin), cloth = Has(pile, ShipPrice.Sailcloth) + NeedInAll(ShipPrice.Sailcloth) - NeedLeft(ShipPrice.Sailcloth),
        at = at == Home ? "the village" : at == City ? "the city" : sea.Of(at).name, spent = new SortedDictionary<string, int>(e.spent, StringComparer.Ordinal), time = new SortedDictionary<string, double>(e.time, StringComparer.Ordinal),
    };

    partial void ShipHeld(ref bool blocked) => blocked = way != null && !shipPaid && CoinsReady && !(CityKnown && StandingReady && GoodsReady);

    partial void ShipKit(string good, ref int count)
    {
        if (way == null || shipPaid) return;
        if (good is ShipPrice.Resin or ShipPrice.Sailcloth) count = Math.Max(0, NeedLeft(good) - Has(pile, good));
        if (good == ShipPrice.Timber && at == City) count = Math.Max(0, NeedLeft(good) - Has(pile, good));
        var works = economy.At(Home).works;
        if (temper.works && !setOut && works.Next >= 0) count = Math.Max(count, works.GoodsWanted(works.Next, good));
    }

    partial void TakesNone(ref bool none)
    {
        if (way == null || shipPaid) return;
        none = CoinsReady && StandingReady || at != City && NextPieceReady || setOut && !CityKnown || at != City && kit.Has(ShipPrice.Timber) > 0;
    }

    partial void Began(int to)
    {
        OnTheWay(to);
        if (way == null || at != Home || CityKnown) return;
        leftHome = (played, now, e.km, nights.Count, e.dangers.Count(d => d.storm), e.turnedBack, e.landed);
    }

    partial void Came(int to)
    {
        AtLast(to);
        if (way == null || to != City || CityKnown || leftHome == null) return;
        var l = leftHome.Value;
        told_.cityAt = played;
        told_.voyageMinutes = (played - l.played) / 60.0;
        told_.voyageWorldHours = (now - l.world) / 3600.0;
        told_.voyageKm = e.km - l.km;
        told_.voyageNights = nights.Count - l.nights;
        told_.voyageStorms = e.dangers.Count(d => d.storm) - l.storms;
        told_.voyageTurned = e.turnedBack - l.turned;
        told_.voyageLandings = e.landed - l.landed - 1;
        New("city", sea.Of(City).name);
    }

    partial void Hung(List<Ask> board)
    {
        if (way == null) return;
        if (way.notTheirOwn) board.RemoveAll(a => a.state == AskState.Offered && economy.SellsItself(a));
        if (at == Home && way.villageBuilds) board.Insert(0, ForTheNextWork());
        if (at == Home && way.cityCalls && !CityKnown) board.Insert(0, ParcelForTheCity());
        board.RemoveAll(a => a == null);
    }

    readonly SortedDictionary<string, Ask> hung = new(StringComparer.Ordinal);

    Ask Kept(string id, Func<Ask> made)
    {
        if (hung.TryGetValue(id, out var a)) return a.state == AskState.Offered || a.state == AskState.Taken ? a : null;
        a = made();
        if (a != null) hung[id] = a;
        return a;
    }

    int Wants(VillageWorks works, string good) => way.saltless && good == "salt" ? 0 : works.GoodsWanted(works.Next, good);

    Ask ForTheNextWork()
    {
        var works = economy.At(Home).works;
        if (works.Next < 0) return null;
        foreach (var (good, _) in VillageWorks.Ladder[works.Next].goods)
        {
            int n = Math.Min(Wants(works, good), Math.Max(1, (int)(0.8f * Hold / Goods.Of(good).kg)));
            if (n <= 0 || SourceOf(good, n) is var from && from < 0) continue;
            return Kept($"work {works.Next} {good} {Wants(works, good)} {day / 4}", () =>
            {
                var a = new Ask { id = $"work {works.Next} {good} {Wants(works, good)} {day / 4}", archetype = FetchAsk.Kind, giver = Home, offered = now };
                a.steps.Add(new AskStep { kind = DeedKind.Gave, what = good, where = Home, need = n });
                a.reward.coins = FetchAsk.ForGoods(good, n) + rules.pace.Pays(sea.KmBetween(Home, from));
                a.reward.standing = 1;
                economy.Offer(a);
                return a;
            });
        }
        return null;
    }

    Ask ParcelForTheCity() => Kept($"to the city {day}", () =>
    {
        var a = new Ask { id = $"to the city {day}", archetype = "carry", giver = Home, offered = now, onDelivery = true };
        a.steps.Add(new AskStep { kind = DeedKind.Got, what = Parcel, where = Home, need = 1 });
        a.steps.Add(new AskStep { kind = DeedKind.Gave, what = Parcel, where = City, need = 1 });
        a.reward.coins = rules.pace.Pays(sea.KmBetween(Home, City)) + 10;
        a.reward.standing = 1;
        economy.Offer(a);
        return a;
    });

    void RaisesTheNext()
    {
        var s = economy.At(Home);
        int k = s.works.Next;
        if (k < 0) return;
        foreach (var (good, count) in VillageWorks.Ladder[k].goods) s.works.goodsIn[k][good] = count;
        s.works.coinsIn[k] = VillageWorks.Ladder[k].coins;
        var raised = s.works.Raise(economy, s);
        New("work", raised.ToString());
        Say($"For all you have done for it the village raised its {raised.ToString().ToLowerInvariant()}.");
    }

    void BuildsWith(Ask a)
    {
        var s = economy.At(Home);
        int k = s.works.Next;
        var given = new Hoard(HoardKind.Chest);
        given.Add(a.steps[0].what, a.steps[0].need);
        s.works.GiveIn(given, a.steps[0].what, a.steps[0].need);
        if (VillageWorks.Ladder[k].goods.Any(g => Wants(s.works, g.good) > 0)) return;
        foreach (var (good, count) in VillageWorks.Ladder[k].goods) s.works.goodsIn[k][good] = count;
        s.works.coinsIn[k] = VillageWorks.Ladder[k].coins;
        var raised = s.works.Raise(economy, s);
        New("work", raised.ToString());
        Say($"With that the village raised its {raised.ToString().ToLowerInvariant()}.");
    }

    partial void WorkedOn(Ask a)
    {
        if (way == null) return;
        if (a.id.StartsWith("work ")) BuildsWith(a);
        if (way.jobsAWork > 0 && a.giver == Home && ++homeJobs % way.jobsAWork == 0) RaisesTheNext();
        told_.coinsFromAsks += a.reward.coins;
        if (noted.TryGetValue(a.id, out var o) && o.ownMarket) told_.coinsForTheirOwn += a.reward.coins;
        if (way.homeAsksAStanding <= 0 || a.giver != Home || homeWords >= way.homeStandingMost) return;
        if (++homeAsks % way.homeAsksAStanding != 0) return;
        journal.asks.Add(new Ask { id = $"word {++homeWords}", giver = City, state = AskState.Paid, standingGot = 1 });
        Say("The village sends word to the city of the work you do: one more standing there.");
    }

    partial void AtPort(Settlement s)
    {
        if (way == null) return;
        if (at == Home) ForTheRaft(s);
        if (at != City) return;
        UnloadRun();
        if (way.game)
        {
            if (shipPaid) SettleUp();
            if (shipPaid) Launched();
            else AtTheYard();
            return;
        }
        foreach (var g in kit.goods.Keys.ToList())
        {
            if (pile.Has(g) == 0 && g == ShipPrice.Timber) New("ship", "the first timber for the ship");
            kit.MoveGood(pile, g, kit.Has(g));
        }
        BuyForTheShip(s);
        Lay(s);
    }

    void AtTheYard()
    {
        foreach (var g in kit.goods.Keys.ToList())
            if (yard.LayByTheSlip(City, kit, g, kit.Has(g)) > 0 && yard.slip.Has(g) > 0 && g == ShipPrice.Timber && noTimberYet)
            {
                noTimberYet = false;
                New("ship", "the first timber for the ship");
            }
        BringsToTheYard();
        SettleUp();
        while (yard.Left > 0)
        {
            var q = yard.Quote(economy, City, journal, kit, way.inPieces ? 1 : yard.Left);
            int paid = yard.Pay(economy, City, journal, purse, kit, now, q.pieces.Count);
            if (paid < 0)
            {
                OnTheirWord();
                if (yard.Left == 0) break;
                return;
            }
            Spent("the ship's goods", q.ForGoods);
            Spent("the ship", q.building);
            piece = yard.paidAt.Count;
            if (way.inPieces) New("ship", q.pieces[0].name);
            Say($"Paid the yard: {string.Join("; ", q.Said())}.");
        }
        e.orderedAt = played;
        finished = !way.playsOn;
        shipPaid = way.playsOn;
    }

    void SettleUp()
    {
        if (yard.owed > 0 && purse.coins < yard.owed) told_.stillOwed = yard.owed;
        int coins = yard.Settle(economy, City, purse);
        if (coins <= 0) return;
        told_.stillOwed = 0;
        Spent("the ship", coins);
        Say($"Paid the wright the {Coins_(coins)} owed her.");
    }

    void Launched()
    {
        if (boat == AskBoat.Ship || !yard.Launch(City, now)) return;
        boat = AskBoat.Ship;
        harm.Clear();
        e.shipAt = played;
        New("ship", "the ship afloat");
        Say("The ship is launched at the city's quay, and she is yours.");
    }

    void ForTheGamesRaft(Settlement s)
    {
        foreach (var t in RaftThings.All)
        {
            if (!raft.Offered(t, journal.Standing(Home))) continue;
            if (purse.coins - t.coins < temper.floatCoins) return;
            if (t.flax > 0) Pass(Ashore.Gather("flax", t.flax, players), 1.0, "ashore");
            purse.MoveCoins(s.chest, t.coins);
            Spent("things for the raft", t.coins);
            raft.Add(t);
            raftReach = Mathf.Max(raftReach, raft.ReachKm(rules.pace));
            told_.things.Add((played, t.name));
            New("raft", t.name);
            Say($"The raft has a {t.name}, for {Coins_(t.coins)}{(t.flax > 0 ? $" and {t.flax} flax" : "")}.");
        }
    }

    void ForTheRaft(Settlement s)
    {
        if (way.soldForTheRaft)
        {
            ForTheGamesRaft(s);
            return;
        }
        if (!double.IsNaN(loomReady) && now >= loomReady)
        {
            var sail = way.things.First(t => t.sail);
            loomReady = double.NaN;
            Own(sail);
        }
        foreach (var t in way.things)
        {
            if (owned.Contains(t.name) || t.sail && !double.IsNaN(loomReady)) continue;
            if (purse.coins - t.coins < temper.floatCoins && t.coins > 0) return;
            if (t.flax > 0) Pass(Ashore.Gather("flax", t.flax, players), 1.0, "ashore");
            if (t.coins > 0 && !purse.MoveCoins(s.chest, t.coins)) return;
            Spent("things for the raft", t.coins);
            if (t.sail)
            {
                loomReady = now + t.flax * GameDay.Seconds / 24.0;
                Say($"Cut {t.flax} flax and hung it on the loom's rack: a woven sail in half a day.");
                continue;
            }
            Own(t);
        }
    }

    void Own(TriedThing t)
    {
        owned.Add(t.name);
        if (t.reachKm > raftReach) raftReach = t.reachKm;
        told_.things.Add((played, t.name));
        New("raft", t.name);
        Say($"The raft has {t.name}{(t.coins > 0 ? $", for {Coins_(t.coins)}" : "")}.");
    }

    void BuyForTheShip(Settlement s)
    {
        foreach (var g in ShipGoods)
        {
            int n = Math.Min(way.yardKeeps && way.pieces.Length > 1 ? Math.Max(0, Piece.Of(g) - Has(pile, g)) : Lack(g), CitySells(g)), before = purse.coins;
            for (; n > 0 && purse.coins - temper.floatCoins >= (way.yardKeeps ? Goods.Value(g) : Market.AsksFor(s, g)); n--)
            {
                if (!way.yardKeeps)
                {
                    if (economy.Buy(purse, pile, City, g, 1) == 0) break;
                    continue;
                }
                purse.MoveCoins(s.chest, Goods.Value(g));
                slip.MoveGood(pile, g, 1);
            }
            Spent("the ship's goods", before - purse.coins);
            if (before > purse.coins) Say($"Bought {g} for the ship, for {Coins_(before - purse.coins)}; {Has(pile, g)} of {NeedLeft(g)} lie by the slip.");
        }
    }

    void Lay(Settlement s)
    {
        while (piece < way.pieces.Length)
        {
            var p = Piece;
            if (journal.Standing(City) < p.standing || purse.coins < p.coins || ShipGoods.Any(g => Has(pile, g) < p.Of(g))) return;
            foreach (var g in ShipGoods)
            {
                int plain = Math.Min(p.Of(g), pile.Has(g));
                pile.Take(g, plain);
                if (p.Of(g) > plain) pile.Take(ShipPrice.WovenSail, (p.Of(g) - plain + ClothOfASail - 1) / ClothOfASail);
            }
            purse.MoveCoins(s.chest, p.coins);
            Spent("the ship", p.coins);
            piece++;
            if (way.pieces.Length > 1) New("ship", p.name);
            if (piece < way.pieces.Length)
            {
                Say($"The yard laid {p.name}, for {Coins_(p.coins)}.");
                continue;
            }
            Say(way.pieces.Length > 1 ? $"The yard set {p.name}, for {Coins_(p.coins)}: the ship is whole." : $"The ship is ordered at the city's yard, for {Coins_(p.coins)}.");
            e.orderedAt = played;
            finished = true;
            return;
        }
    }

    bool TimeForTheCity()
    {
        if (setOut) return true;
        bool things = way.things.Any(t => !owned.Contains(t.name)) || way.soldForTheRaft && RaftThings.All.Any(t => !raft.Has(t));
        int before = e.purse.FindLastIndex(p => p.played <= played - Evening.Hour);
        bool thin = played >= Evening.Length && before >= 0 && Held - e.purse[before].coins < ThinPay;
        setOut = thin || Held >= WayTemper.SetsOutWith(temper) && !things || played >= 2 * Evening.Length;
        if (setOut) Say($"With {Coins_(Held)} put by, {Crew.ToLowerInvariant()} {(thin ? "find little left to earn here and " : "")}turn to the city, where the ship is built.");
        carriesAll = setOut;
        return setOut;
    }

    partial void ToTheShip(ref bool gone)
    {
        if (way != null) Next(ref gone);
        if (gone) return;
        if (shipPaid)
        {
            gone = boat != AskBoat.Ship && at != City && now >= yard.ReadyAt && Set(City);
            return;
        }
        if (way == null || City < 0 || !TimeForTheCity()) return;
        gone = Further();
    }

    bool Further()
    {
        if (!provided && at != Home && WayMinutes(at, Home) < HomeFirstMinutes) return Set(Home);
        if (at == Home)
        {
            chest.MoveCoins(purse, chest.coins);
            TakeFromHome();
        }
        if (!CityKnown) return ToTheCity();
        bool paid = CoinsReady && StandingReady;
        if (at != City && NextPieceReady) return ToTheCity();
        if (GatherForTheShip()) return true;
        if (at != City && (HoldsShipGoods() || paid && GoodsReady || !StandingReady)) return ToTheCity();
        if (!paid && (at != City || rates.GetValueOrDefault(City) >= temper.leastRate))
        {
            if (at == City && run == null && lastRunRate > rates.GetValueOrDefault(City)) return Set(Home);
            return at == Home && way.runShareMilli > 0 && ToTheCity();
        }
        var (to, _) = Source();
        if (to >= 0 && to != at)
        {
            Say($"The city has no {string.Join(" or ", ShipGoods.Where(g => ToFetch(g) > 0))} to sell; {Crew.ToLowerInvariant()} set out for {Called(to)} to fetch it.");
            return Set(to);
        }
        return to < 0 && !GoodsReady && Look_(i => true);
    }

    bool Set(int to)
    {
        if (at == Home) chest.MoveCoins(purse, chest.coins);
        return Go(to) || at != to;
    }

    bool HoldsShipGoods() => ShipGoods.Any(g => Has(kit, g) > 0 && NeedLeft(g) > 0);

    int Fits(string good, int lack) => Math.Min(lack, Math.Max(0, (int)((Hold - provisions.stores.goods.Sum(g => g.Value * Goods.Of(g.Key).kg) - kit.goods.Sum(g => g.Value * Goods.Of(g.Key).kg)) / Goods.Of(good).kg)));

    bool Grows(Isle i, string good) => i.people == null && i.Goods.Contains(good);

    bool Sells(Isle i, string good) => i.key != City && i.people != null && sea.visited.Contains(i.key) && economy.At(i.key).Stock(good) > Trader.LeavesStock;

    (int to, string good) Source()
    {
        var best = (-1, (string)null);
        double least = double.PositiveInfinity;
        foreach (var g in ShipGoods)
        {
            int lack = ToFetch(g);
            if (lack == 0) continue;
            foreach (var i in world.isles)
            {
                if (!sea.sighted.Contains(i.key)) continue;
                bool woven = g == ShipPrice.Sailcloth && i.key == Home;
                if (!Grows(i, g) && !Sells(i, g) && !woven) continue;
                double m = WayMinutes(at, i.key) + WayMinutes(i.key, City);
                if (g == ShipPrice.Timber) m *= Math.Ceiling(lack / (double)Math.Max(1, Fits(g, lack)));
                if (woven && !Sells(i, g)) m += Ashore.Gather("flax", Loom_ * lack / ClothOfASail, players) / 60.0;
                if (m >= least) continue;
                least = m;
                best = (i.key, g);
            }
            if (best.Item1 >= 0) return best;
        }
        return best;
    }

    const int Loom_ = 12;

    bool GatherForTheShip()
    {
        if (at == City) return false;
        var i = sea.Of(at);
        bool any = false;
        foreach (var g in ShipGoods)
        {
            int lack = ToFetch(g);
            if (lack == 0) continue;
            LeaveGoods(Math.Min(lack * Goods.Of(g).kg, Hold));
            int n = Fits(g, lack);
            if (n == 0) continue;
            if (Sells(i, g))
            {
                int before = purse.coins, got = economy.Buy(purse, kit, at, g, Math.Min(n, economy.At(at).Stock(g) - Trader.LeavesStock));
                Spent("the ship's goods", before - purse.coins);
                if (got > 0) Say($"Bought {got} {g} for the ship, for {Coins_(before - purse.coins)}.");
                any |= got > 0;
            }
            else if (Grows(i, g))
            {
                Pass(Ashore.Gather(g, n, players), 1.0, "ashore");
                kit.Add(g, n);
                Say($"{(g == ShipPrice.Timber ? "Felled" : "Gathered")} {n} {g} for the ship: all the raft can carry.".Replace(n == lack ? ": all the raft can carry" : "\0", ""));
                any = true;
            }
            else if (at == Home && g == ShipPrice.Sailcloth)
            {
                Weave();
                any = true;
            }
        }
        if (!any) return false;
        return ToTheCity();
    }

    bool ToTheCity()
    {
        if (at == City) return false;
        if (at == Home)
        {
            chest.MoveCoins(purse, chest.coins);
            LoadRun();
        }
        else if (CityKnown && StandingReady && GoodsReady && purse.coins < CoinsLeft && chest.coins > 0 && WayMinutes(at, Home) < FarChestMinutes) return Set(Home);
        if (!float.IsInfinity(sea.WayKm(at, City, raftReach))) return Set(City);
        if (!CityKnown && Look_(i => sea.KmBetween(i.key, City) < sea.visited.Min(v => sea.KmBetween(v, City)))) return true;
        for (float r = Mathf.Floor(raftReach) + 1f; r <= DaresToKm; r += 1f)
        {
            if (float.IsInfinity(sea.WayKm(at, City, r))) continue;
            told_.dared = Math.Max(told_.dared, r);
            Say($"No island is left to try on the way to the city; {Crew.ToLowerInvariant()} stock the raft and dare {r:0} km of open water.");
            if (e.seen.TrueForAll(x => x.kind != "sea")) New("sea", "the open crossing");
            reachNow = r;
            mostPassage = DaredPassage;
            bool there = Go(City);
            reachNow = 0f;
            mostPassage = MostPassage;
            if (at == City) raftReach = Mathf.Max(raftReach, r);
            return there || at != Home;
        }
        return false;
    }

    void TakeFromHome()
    {
        provided = true;
        foreach (var g in new[] { ShipPrice.Resin, ShipPrice.Sailcloth })
        {
            int before = purse.coins, n = Math.Min(Math.Min(Lack(g), Fits(g, Lack(g))), economy.At(Home).Stock(g) - Trader.LeavesStock);
            for (; n > 0 && purse.coins - temper.floatCoins >= Market.AsksFor(economy.At(Home), g) && Market.AsksFor(economy.At(Home), g) <= CrewPace.Default.kitDearest * Goods.Value(g) / 2; n--)
                if (economy.Buy(purse, kit, Home, g, 1) == 0) break;
            Spent("the ship's goods", before - purse.coins);
            if (before > purse.coins) Say($"Bought the ship's {g} from the village before leaving, {Has(kit, g)} in all, for {Coins_(before - purse.coins)}.");
        }
        Weave();
    }

    void Weave()
    {
        int lack = Math.Max(0, NeedLeft(ShipPrice.Sailcloth) - Has(pile, ShipPrice.Sailcloth) - Has(kit, ShipPrice.Sailcloth)), sails = (lack + ClothOfASail - 1) / ClothOfASail;
        if (sails == 0 || CityKnown && ToFetch(ShipPrice.Sailcloth) == 0) return;
        Pass(Ashore.Gather("flax", Loom_ * sails, players), 1.0, "ashore");
        Pass(Loom_ * sails * GameDay.Seconds / 24.0, Ashore.RestTimes, "waiting");
        kit.Add(ShipPrice.WovenSail, sails);
        New("ship", "the ship's sails woven at home");
        Say($"Cut {Loom_ * sails} flax; the village's loom wove {sails} {(sails == 1 ? "sail" : "sails")} for the ship.");
    }

    bool Look_(Func<Isle, bool> fits)
    {
        if (climbed.Add(at) && !temper.climbs && at != Home)
        {
            Pass(Ashore.Hilltop * 60.0, 1.0, "ashore");
            int had = sea.sighted.Count;
            LookRound(sea.Of(at).peak + BeachEye, $"from the top of {sea.Of(at).name}");
            if (sea.sighted.Count > had) return true;
        }
        var next = world.isles.Where(i => sea.sighted.Contains(i.key) && !sea.visited.Contains(i.key) && i.key != City && fits(i) && !float.IsInfinity(sea.WayKm(at, i.key, Reach)))
            .OrderBy(i => sea.WayKm(at, i.key, Reach) + (CityKnown ? 0f : sea.KmBetween(i.key, City))).FirstOrDefault();
        if (next == null) return false;
        Say($"{Crew} sailed for {Called(next.key)}, to look for {(CityKnown ? "timber" : "a way on to the city")}.");
        return Set(next.key);
    }

    void LoadRun()
    {
        if (way.runShareMilli <= 0 || run != null) return;
        MarketRun best = null;
        for (int each = 20; each >= 1 && best == null; each--)
        {
            var o = MarketRun.Offer(economy, Home, day, sea, AskBoat.Ship, rules.pace, new MarketTerms { mostEach = each, crewShareMilli = way.runShareMilli });
            if (o != null && o.market == City && o.goods.Sum(g => g.Value * Goods.Of(g.Key).kg) <= Room) best = o;
        }
        if (best == null || !journal.Take(best.ask, now)) return;
        run = best;
        takenAt[run.ask.id] = now;
        dropped.Add(run.ask.id);
        run.Take(economy);
        Record(DeedKind.Got, MarketRun.Load, Home, 1);
        Pass(Ashore.Load, 1.0, "ashore");
        Say($"Loaded the village's {string.Join(", ", run.goods.Select(g => $"{g.Value} {g.Key}"))} to sell at the city, for about {Coins_(run.ask.reward.coins)}.");
    }

    void UnloadRun()
    {
        if (run == null) return;
        Record(DeedKind.Gave, MarketRun.Load, City, 1);
        int paid = run.Sell(economy, journal, City, purse);
        if (paid >= 0)
        {
            e.paid.Add((played, "market", paid));
            if (done.Add("market")) New("ask", "market");
            lastRunRate = paid / Math.Max(1.0, 2.0 * WayMinutes(Home, City));
            Say($"Sold the village's load for {Coins_(run.fetched)}; {Coins_(paid)} of it is yours.");
        }
        run = null;
    }
}
