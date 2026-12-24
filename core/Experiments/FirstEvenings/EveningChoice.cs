// What a crew does at each place and where it goes next (EveningCrew's other half): every ask on the board reckoned as the rules stand (what it takes, how long in this wind, whether its boat, its reach, its hold, its deadline or a missing rule forbids it), the best taken by pay for the player's minutes, the work done, the pay claimed, the boat or a work bought, and the next place chosen: an ask's, the boat's goods, another board, a place not seen yet, or the wait for tomorrow's board, which is nothing worth doing when nothing else is.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class EveningCrew
{
    const double HurryGuess = 5.0, InKindShare = 0.7, LeastMinutes = 3.0, BoardGuess = 2.0, StayFor = 30.0;
    const int CargoMost = 10, StoresDays = 4, Unvisited = 1;

    readonly Dictionary<int, double> rates = new();
    readonly Dictionary<int, int> lookedOn = new();

    sealed class Reckoned
    {
        public Why why;
        public double seconds, minutes, work;
        public int cost;
        public bool ownMarket;
        public readonly List<int> stops = new();
    }

    void Call()
    {
        e.calls++;
        Record(DeedKind.Reached, "", at, 1);
        Work();
        var s = economy.At(at);
        if (s != null)
        {
            if (Asleep()) e.callsAsleep++;
            Pass(Ashore.Call, 1.0, "ashore");
            if (at == Home) chest.MoveCoins(purse, chest.coins);
            SellCargo();
            SellPaidInKind();
            Buy(s);
            if (!lookedOn.TryGetValue(at, out var on) || on != day) Look();
            Spent("food", provisions.Stock(economy, purse, at, players, StoresDays));
        }
        Work();
        GatherKit();
    }

    bool Asleep()
    {
        var theme = sea.Of(at).theme;
        if (theme.Length == 0 && world.city >= 0) theme = sea.Of(world.city).theme;
        var d = CityDays.Of(theme);
        if (d == null) return false;
        float h = Hour;
        return d.SleepsByDay ? h >= d.sleep && h < d.wake : h < d.wake && h >= d.sleep - 24f || h >= d.sleep;
    }

    void SellCargo()
    {
        if (cargo.goods.Count == 0 || cargoTo >= 0 && cargoTo != at) return;
        int got = 0;
        foreach (var g in cargo.goods.Keys.ToList()) got += economy.Sell(cargo, at, g, cargo.Has(g));
        foreach (var g in cargo.goods.Keys.ToList()) cargo.MoveGood(economy.At(at).chest, g, cargo.Has(g));
        cargo.MoveCoins(purse, cargo.coins);
        if (got > 0)
        {
            e.paid.Add((played, "cargo", got));
            Say($"Sold the cargo for {Coins_(got)}.");
        }
        cargoTo = -1;
    }

    static string Coins_(int n) => global::Coins.Say(n);

    void SellPaidInKind()
    {
        if (at == Home)
            foreach (var g in chest.goods.Keys.ToList()) chest.MoveGood(purse, g, chest.Has(g));
        var need = Needed();
        int got = 0;
        foreach (var g in purse.goods.Keys.ToList())
        {
            if (need.Contains(g) || g == Parcel || g == Passenger) continue;
            if (g == Water)
            {
                purse.Take(g, purse.Has(g));
                continue;
            }
            int keep = Math.Min(purse.Has(g), Math.Max(0, KitNeed(g) - kit.Has(g)));
            if (keep > 0) purse.MoveGood(kit, g, keep);
            got += economy.Sell(purse, at, g, purse.Has(g));
            if (purse.Has(g) == 0) continue;
            bool cut = false;
            OnTheStick(g, ref cut);
            if (at == Home && !cut) purse.MoveGood(chest, g, purse.Has(g));
            else if (cut || Room < Hold * CrewPace.Default.kitShareOfHold)
            {
                LeftBehind(g, purse.Has(g));
                purse.MoveGood(economy.At(at).chest, g, purse.Has(g));
            }
        }
        if (got > 0) Say($"Sold goods we were paid in for {Coins_(got)}.".Replace("we were", players == 1 ? "you were" : "you were"));
    }

    int KitNeed(string good)
    {
        int count = rules.shipOnly ? 0 : BoatKit(good);
        ShipKit(good, ref count);
        return count;
    }

    int BoatKit(string good) => boat == AskBoat.Raft ? Shipyard.GoodsFor(Build.Canoe).Where(g => g.good == good).Sum(g => g.count) : boat == AskBoat.Canoe ? Shipyard.GoodsFor(Build.Ship).Where(g => g.good == good).Sum(g => g.count) : 0;

    void Buy(Settlement s)
    {
        foreach (var h in harm.ToList())
        {
            int cost = Shipyard.CostOf(economy, kit, at, h, 1);
            if (cost < 0 || purse.coins < cost) continue;
            Spent("mending", Shipyard.Mend(economy, purse, kit, at, h, 1));
            harm.Remove(h);
            Say("The boat was mended.");
        }
        if (boat == AskBoat.Raft && at == Home && !rules.shipOnly)
        {
            int worth = kept.goods.Sum(g => g.Value * Goods.Value(g.Key));
            if (worth > 0 && purse.coins >= worth + Shipyard.CoinsFor(Build.Canoe) + temper.floatCoins)
            {
                purse.MoveCoins(s.chest, worth);
                Spent("the canoe", worth);
                foreach (var g in kept.goods.Keys.ToList()) kept.MoveGood(kit, g, kept.Has(g));
            }
            int cost = Shipyard.CostOfCanoe(economy, kit, at);
            if (cost >= 0 && purse.coins - cost >= temper.floatCoins)
            {
                Spent("the canoe", Shipyard.BuildCanoe(economy, purse, kit, at));
                boat = AskBoat.Canoe;
                journal.standingTimes = rules.pace.canoeStandingTimes;
                e.canoeAt = played;
                New("boat", "the canoe");
                Say($"The village built {(players == 1 ? "you" : "the two of you")} a canoe, for {Coins_(cost)}.");
            }
        }
        if (at == world.city && boat == AskBoat.Canoe) ShipAt();
        AtPort(s);
        if (temper.works && at == Home && (rules.shipOnly || boat != AskBoat.Raft)) Raise(s);
    }

    void ShipAt()
    {
        if (yard.state == ShipOrderState.None)
        {
            int cost = yard.CostOf(economy, at, journal, kit);
            if (cost < 0 || purse.coins < cost) return;
            Spent("the ship", yard.Order(economy, at, journal, purse, kit, now));
            e.orderedAt = played;
            Say("The ship is ordered at the city's yard.");
            return;
        }
        if (!yard.Launch(at, now)) return;
        boat = AskBoat.Ship;
        journal.standingTimes = 1f;
        e.shipAt = played;
        New("boat", "the ship");
        Say("The ship is launched at the city's quay.");
    }

    void Raise(Settlement s)
    {
        int k = s.works.Next;
        if (k < 0 || purse.coins - temper.floatCoins < s.works.CoinsWanted(k)) return;
        foreach (var g in VillageWorks.Ladder[k].goods)
        {
            s.works.GiveIn(kit, g.good, kit.Has(g.good));
            int want = s.works.GoodsWanted(k, g.good), before = purse.coins;
            if (want > 0 && economy.CostOf(at, g.good, want) is var c && c >= 0 && purse.coins - c >= s.works.CoinsWanted(k)) economy.Buy(purse, kit, at, g.good, want);
            Spent("the village's works", before - purse.coins);
            s.works.GiveIn(kit, g.good, kit.Has(g.good));
        }
        Spent("the village's works", s.works.PayIn(purse, s, purse.coins - temper.floatCoins));
        var raised = s.works.Raise(economy, s);
        if (raised == null) return;
        New("work", raised.ToString());
        Say($"The village raised its {raised.ToString().ToLowerInvariant()} with your coins.");
    }

    bool Blocked
    {
        get
        {
            var home = economy.At(Home);
            if (rules.shipOnly)
            {
                bool blocked = false;
                ShipHeld(ref blocked);
                return blocked;
            }
            if (boat == AskBoat.Raft)
            {
                if (Held < Shipyard.CoinsFor(Build.Canoe) + temper.floatCoins) return false;
                if (kept.goods.Count > 0) return false;
                int cost = Shipyard.CostOfCanoe(economy, kit, Home);
                return cost < 0 || cost > Held;
            }
            if (boat == AskBoat.Ship || yard.state != ShipOrderState.None) return false;
            if (Held >= rules.price.coins && journal.Standing(world.city) < rules.price.standing) return true;
            int k = home.works.Next;
            return k >= 0 && Held >= home.works.CoinsWanted(k) && VillageWorks.Ladder[k].goods.Any(g => economy.CostOf(Home, g.good, Math.Max(0, home.works.GoodsWanted(k, g.good) - kit.Has(g.good))) < 0);
        }
    }

    List<Ask> Board()
    {
        var board = BoardTrial.For(e.seed, at, day, sea, economy.BoardTerms(at, boat), rules);
        var asks = new List<Ask>();
        foreach (var a in board)
        {
            if (!known.TryGetValue(a.id, out var kept))
            {
                economy.Offer(a);
                if (rules.choreShare < 1f && a.steps.TrueForAll(st => st.where == a.giver || st.where == Deed.Anywhere)) Cut(a);
                known[a.id] = kept = a;
            }
            asks.Add(kept);
        }
        Hung(asks);
        return asks;
    }

    void Cut(Ask a)
    {
        a.reward.coins = (int)(a.reward.coins * rules.choreShare);
        for (int k = 0; k < a.reward.goods.Count; k++) a.reward.goods[k] = new KeyValuePair<string, int>(a.reward.goods[k].Key, (int)Math.Ceiling(a.reward.goods[k].Value * rules.choreShare));
    }

    float ForCoins
    {
        get
        {
            float coins = 1f;
            int fresh = temper.novelty;
            Cares(ref coins, ref fresh);
            return coins;
        }
    }

    int ForNew
    {
        get
        {
            float coins = 1f;
            int fresh = temper.novelty;
            Cares(ref coins, ref fresh);
            return fresh;
        }
    }

    float FarKm
    {
        get
        {
            float km = temper.farKm;
            Dares(ref km);
            return km;
        }
    }

    int Pay(Ask a) => a.reward.coins + (int)(InKindShare * a.reward.goods.Sum(g => Math.Min(g.Value, (int)(Mathf.Max(0f, Room) / Mathf.Max(0.01f, Goods.Of(g.Key).kg))) * Goods.Value(g.Key)));

    void Look()
    {
        lookedOn[at] = day;
        e.boardsLooked++;
        var takeable = new List<(Ask ask, Reckoned r, double score)>();
        double best = 0.0;
        var board = Board();
        foreach (var a in board)
        {
            var r = Reckon(a);
            double rate = (Pay(a) - r.cost) / Math.Max(LeastMinutes, r.minutes);
            double score = rate * ForCoins + ForNew * r.stops.Count(p => !sea.visited.Contains(p)) / Math.Max(StayFor, r.minutes);
            if (r.minutes > 0 && r.stops.Any(p => sea.KmBetween(at, p) > FarKm)) score *= 0.5;
            if (!noted.ContainsKey(a.id))
            {
                var o = noted[a.id] = new Offered { id = a.id, kind = a.archetype, what = What(a), giver = a.giver, to = a.steps[^1].where == a.giver ? a.steps[0].where : a.steps[^1].where, why = r.why, played = played, rate = rate, score = score, pay = Pay(a), coins = a.reward.coins, ownMarket = r.ownMarket };
                o.worth = r.why == Why.Can && score >= temper.leastRate;
                e.offered.Add(o);
            }
            if (a.state != AskState.Offered || r.why != Why.Can || purse.coins < r.cost || now + r.seconds * temper.slack > a.DueBy(now)) continue;
            best = Math.Max(best, score);
            if (score >= temper.leastRate) takeable.Add((a, r, score));
        }
        rates[at] = best;
        if (board.Count > 0) Say($"{Called(at)[..1].ToUpperInvariant()}{Called(at)[1..]}'s board: {string.Join("; ", board.Select(a => Short(a) + (noted[a.id].why == Why.Can ? "" : $" ({Saying(noted[a.id].why)})")))}.");
        bool none = false;
        TakesNone(ref none);
        Restless(ref none);
        if (none) takeable.Clear();
        foreach (var (a, r, score) in takeable.OrderByDescending(t => t.score).ThenBy(t => t.ask.id, StringComparer.Ordinal))
        {
            if (Active().Count >= temper.mostAsks) break;
            var stops = Stops();
            if (stops.Count > 0)
            {
                double marginal = Tour(stops.Union(r.stops).ToList()) - Tour(stops) + r.work;
                if ((Pay(a) - r.cost) * ForCoins / Math.Max(LeastMinutes, marginal) < temper.leastRate || now + (Tour(stops) * HurryGuess * 60.0 + r.seconds) * temper.slack > a.DueBy(now)) continue;
            }
            if (Reckon(a).why != Why.Can || !journal.Take(a, now)) continue;
            takenAt[a.id] = now;
            noted[a.id].taken = true;
            Say($"Took it on: {Short(a)}, for {Coins_(a.reward.coins)}{string.Concat(a.reward.goods.Select(g => $" and {g.Value} {g.Key}"))}.");
        }
        if (Active().Count == 0) e.boardsBare++;
    }

    List<int> Stops() => Active().Select(NextStop).Where(p => p.HasValue && p.Value != at).Select(p => p.Value).Distinct().ToList();

    double Tour(List<int> places)
    {
        var left = new List<int>(places);
        int from = at;
        double sum = 0.0;
        while (left.Count > 0)
        {
            int next = left.OrderBy(p => sea.WayKm(from, p, Reach)).First();
            sum += WayMinutes(from, next);
            from = next;
            left.Remove(next);
        }
        return sum;
    }

    double WaySeconds(int from, int to)
    {
        if (from == to) return 0.0;
        float km = sea.WayKm(from, to, Reach);
        if (float.IsInfinity(km)) return double.PositiveInfinity;
        float v = Mathf.Max(0.3f, SpeedFor(sea.Of(from).centre, sea.Of(to).centre));
        return km * 1000.0 / v + Ashore.Land(boat);
    }

    double WayMinutes(int from, int to) => from == to ? 0.0 : (WaySeconds(from, to) - Ashore.Land(boat)) / 60.0 / HurryGuess + Ashore.Land(boat) / 60.0;

    string What(Ask a) => a.steps.Select(s => s.what).FirstOrDefault(w => w != AskStep.AnyThing) ?? "";

    int SourceOf(string good, int need)
    {
        int best = -1;
        double bestS = double.PositiveInfinity;
        foreach (var i in world.isles)
        {
            if (!sea.sighted.Contains(i.key)) continue;
            var s = economy.At(i.key);
            bool has = s == null ? i.Goods.Contains(good) : sea.visited.Contains(i.key) && s.Stock(good) - Trader.LeavesStock >= need;
            if (!has) continue;
            double w = WaySeconds(at, i.key);
            if (w >= bestS) continue;
            bestS = w;
            best = i.key;
        }
        return best;
    }

    bool KnownSomewhere(string good) => world.isles.Any(i => sea.sighted.Contains(i.key) && i.Goods.Contains(good));

    double SightingKm(int from, int isle)
    {
        var i = sea.Of(isle);
        return Math.Max(0.5, sea.KmBetween(from, isle) - (sea.Of(from).land + i.land + EveningSea.Reaches(i, DeckEye)) / 1000f + 0.5);
    }

    Reckoned Reckon(Ask a)
    {
        var r = new Reckoned();
        int from = at;
        float kg = 0f;
        bool To(int place)
        {
            if (place == from) return true;
            double s = WaySeconds(from, place);
            if (double.IsInfinity(s)) return Not(Why.NoWay);
            r.seconds += s;
            r.minutes += WayMinutes(from, place);
            r.stops.Add(place);
            from = place;
            return true;
        }
        bool Not(Why why)
        {
            if (r.why == Why.Can) r.why = why;
            return false;
        }
        void Doing(double seconds)
        {
            r.seconds += seconds;
            r.minutes += seconds / 60.0;
            r.work += seconds / 60.0;
        }
        foreach (var st in a.steps)
        {
            if (st.Done) continue;
            int left = st.need - st.done;
            switch (st.kind)
            {
                case DeedKind.Raised:
                case DeedKind.Hunted:
                    Not(Why.NoRule);
                    break;
                case DeedKind.Weathered:
                    if (boat != AskBoat.Ship) Not(Why.Boat);
                    break;
                case DeedKind.Sounded:
                    if (boat == AskBoat.Raft) Not(Why.Boat);
                    if (To(st.where)) Doing(Ashore.Sound(left));
                    break;
                case DeedKind.Got:
                    if (To(st.where)) Doing(Shops(st.what) ? Ashore.Gather(st.what, left, players) : Ashore.Load);
                    break;
                case DeedKind.Reached:
                    To(st.where);
                    break;
                case DeedKind.Caught:
                    To(a.giver);
                    Doing(Ashore.Fish(left, players));
                    break;
                case DeedKind.Charted:
                    if (To(st.where)) Doing(Coasting(st.where, left));
                    break;
                case DeedKind.Sighted:
                    if (sea.sighted.Contains(st.where)) break;
                    double out_ = SightingKm(from, st.where);
                    if (out_ > Reach) Not(Why.NoWay);
                    double there = 2.0 * out_ * 1000.0 / Math.Max(0.3f, SpeedFor(sea.Of(from).centre, sea.Of(st.where).centre));
                    r.seconds += there;
                    r.minutes += there / 60.0 / HurryGuess;
                    break;
                case DeedKind.Gave:
                    if (Shops(st.what) || st.what == Passenger || st.what == Parcel || st.what == Water) kg = Math.Max(kg, left * Goods.Of(st.what).kg);
                    if (Shops(st.what) && purse.Has(st.what) < left && !a.steps.Exists(x => (x.kind == DeedKind.Caught || x.kind == DeedKind.Got) && x.what == st.what))
                    {
                        int src = SourceOf(st.what, left);
                        if (src < 0)
                        {
                            Not(KnownSomewhere(st.what) ? Why.NoWay : Why.Nowhere);
                            break;
                        }
                        r.ownMarket = src == a.giver;
                        if (!To(src)) break;
                        if (economy.At(src) != null) r.cost += Math.Max(0, economy.CostOf(src, st.what, left));
                        else Doing(Ashore.Gather(st.what, left, players));
                    }
                    if (st.what == Water) Doing(Ashore.Water);
                    To(st.where);
                    Doing(Ashore.Load);
                    break;
            }
        }
        To(a.PaysAt);
        if (kg > Hold) Not(Why.TooHeavy);
        if (now + r.seconds > a.DueBy(now)) Not(Why.TooLate);
        return r;
    }

    static bool Shops(string good) => good != Parcel && good != Passenger && good != Water && good != "chart";

    double Coasting(int place, int share)
    {
        var i = sea.Of(place);
        return 2.0 * Math.PI * i.land * share / 100.0 / (BoatPace.MetresASecond(boat) * Ashore.CoastingShare);
    }

    int? NextStop(Ask a)
    {
        int k = a.Current;
        if (k >= a.steps.Count) return a.PaysAt;
        var st = a.steps[k];
        switch (st.kind)
        {
            case DeedKind.Caught: return a.giver;
            case DeedKind.Sighted: return a.giver;
            case DeedKind.Gave:
                if (!Shops(st.what) || purse.Has(st.what) >= st.need - st.done) return st.where;
                int src = SourceOf(st.what, st.need - st.done);
                return src < 0 ? null : src;
            default: return st.where;
        }
    }

    void Work()
    {
        for (int pass = 0; pass < 6 && !Over; pass++)
        {
            bool moved = false;
            foreach (var a in Active()) moved |= a.state == AskState.Taken && WorkOn(a);
            Claim();
            if (!moved) return;
        }
    }

    bool WorkOn(Ask a)
    {
        int k = a.Current;
        var st = a.steps[k];
        int left = st.need - st.done;
        switch (st.kind)
        {
            case DeedKind.Got when st.where == at:
                Pass(Shops(st.what) ? Ashore.Gather(st.what, left, players) : Ashore.Load, 1.0, "ashore");
                purse.Add(st.what, left);
                Record(DeedKind.Got, st.what, at, left);
                Say(st.what == Parcel ? "The parcel is stowed." : st.what == Passenger ? "The passenger steps aboard." : $"Gathered {left} {st.what}.");
                return true;
            case DeedKind.Reached when st.where == at:
                Record(DeedKind.Reached, "", at, 1);
                return a.Current != k;
            case DeedKind.Caught when at == a.giver:
                if (!Ashore.FishBite(Hour)) Pass(Ashore.UntilFishBite(Hour), Ashore.RestTimes, "waiting");
                Pass(Ashore.Fish(left, players), 1.0, "ashore");
                purse.Add(st.what, left);
                Record(DeedKind.Caught, st.what, at, left);
                Say($"Fished off the shore until there were {left} {st.what}.");
                return true;
            case DeedKind.Sounded when st.where == at && boat != AskBoat.Raft:
                Pass(Ashore.Sound(left), 1.0, "ashore");
                Record(DeedKind.Sounded, st.what, at, left);
                Say("Sounded the gap in the reef with the lead line.");
                return true;
            case DeedKind.Charted when st.where == at:
                Pass(Coasting(at, left), 1.0, "sailing");
                Record(DeedKind.Charted, "", at, left);
                sea.charted.Add(at);
                purse.Add("chart", 1);
                Say($"Sailed along the shore of {Called(at)} and drew {(left >= 100 ? "all of it" : "half of it")}.");
                return true;
            case DeedKind.Sighted when at == a.giver && sea.sighted.Contains(st.where):
                Record(DeedKind.Sighted, "", st.where, 1);
                return true;
            case DeedKind.Gave:
                return Give(st, left);
        }
        return false;
    }

    bool Give(AskStep st, int left)
    {
        if (purse.Has(st.what) >= left)
        {
            if (st.where != at) return false;
            Pass(Ashore.Load, 1.0, "ashore");
            purse.Take(st.what, left);
            Record(DeedKind.Gave, st.what, at, left);
            return true;
        }
        int lack = left - purse.Has(st.what);
        var s = economy.At(at);
        if (st.what == Water)
        {
            if (s == null) return false;
            Pass(Ashore.Water, 1.0, "ashore");
            purse.Add(Water, lack);
            return true;
        }
        if (!Shops(st.what)) return false;
        if (s != null)
        {
            if (s.Stock(st.what) - Trader.LeavesStock < lack) return false;
            int before = purse.coins, got = economy.Buy(purse, at, st.what, lack);
            Spent("goods for asks", before - purse.coins);
            if (got > 0) Say($"Bought {got} {st.what} for {Coins_(before - purse.coins)}.");
            return got > 0;
        }
        if (!sea.Of(at).Goods.Contains(st.what)) return false;
        Pass(Ashore.Gather(st.what, lack, players), 1.0, "ashore");
        purse.Add(st.what, lack);
        Say($"Gathered {lack} {st.what} on {Called(at)}.");
        return true;
    }

    void Claim()
    {
        foreach (var a in journal.asks.Where(x => x.state == AskState.Done && x.PaysAt == at).ToList())
        {
            var had = a.reward.goods.Select(g => purse.Has(g.Key)).ToList();
            int coins = economy.Claim(journal, a, at, purse);
            if (coins < 0) continue;
            int kind = 0;
            for (int k = 0; k < had.Count; k++)
            {
                string g = a.reward.goods[k].Key;
                int over = (int)Math.Ceiling(Math.Max(0f, -Room) / Mathf.Max(0.01f, Goods.Of(g).kg));
                if (over > 0)
                {
                    LeftBehind(g, Math.Min(over, purse.Has(g)));
                    purse.MoveGood(economy.At(a.giver).chest, g, Math.Min(over, purse.Has(g)));
                }
                kind += Math.Max(0, purse.Has(g) - had[k]) * Goods.Value(g);
            }
            e.paid.Add((played, a.archetype, coins + kind));
            WorkedOn(a);
            if (done.Add(a.archetype)) New("ask", a.archetype);
            Say($"Paid for {Short(a)}: {Coins_(coins)}{(kind > 0 ? $" and goods worth {Coins_(kind)}" : "")}. {(players == 1 ? "You hold" : "The purse holds")} {Coins_(Held)}.");
        }
    }

    bool WantsKit => !rules.shipOnly && kept.goods.Count == 0 && boat == AskBoat.Raft && Held >= Shipyard.CoinsFor(Build.Canoe) + temper.floatCoins && Shipyard.GoodsFor(Build.Canoe).Any(g => kit.Has(g.good) < g.count);

    void GatherKit()
    {
        if (!WantsKit || economy.At(at) != null) return;
        foreach (var g in Shipyard.GoodsFor(Build.Canoe))
        {
            int want = g.count - kit.Has(g.good);
            if (want <= 0 || !sea.Of(at).Goods.Contains(g.good)) continue;
            LeaveGoods(want * Goods.Of(g.good).kg);
            int n = Math.Min(want, (int)(Room / Goods.Of(g.good).kg));
            if (n <= 0) continue;
            Pass(Ashore.Gather(g.good, n, players), 1.0, "ashore");
            kit.Add(g.good, n);
            Say($"{(g.good == ShipPrice.Timber ? "Felled" : "Tapped")} {n} {g.good} for the canoe.");
        }
    }

    void LeaveGoods(float forKg)
    {
        var need = Needed();
        var left = new List<string>();
        foreach (var g in purse.goods.Keys.Where(g => !need.Contains(g) && Shops(g)).OrderBy(g => Goods.Value(g) / Goods.Of(g).kg).ToList())
        {
            int n = Math.Min(purse.Has(g), (int)Math.Ceiling(Math.Max(0f, forKg - Room) / Goods.Of(g).kg));
            if (n <= 0) continue;
            purse.Take(g, n);
            left.Add($"{n} {g}");
        }
        if (left.Count > 0) Say($"Left {string.Join(" and ", left)} on the beach to make room.");
    }

    HashSet<string> Needed() => new(Active().SelectMany(a => a.steps).Where(st => st.kind == DeedKind.Gave && !st.Done).Select(st => st.what));

    int KitPlace()
    {
        bool saved = !rules.shipOnly && boat == AskBoat.Raft && Held >= Shipyard.CoinsFor(Build.Canoe) + temper.floatCoins;
        if (!WantsKit) return kit.goods.Count > 0 && saved && at != Home ? Home : -1;
        int nearest = world.isles.Where(i => i.people == null && sea.sighted.Contains(i.key) && Shipyard.GoodsFor(Build.Canoe).Any(g => kit.Has(g.good) < g.count && i.Goods.Contains(g.good)) && !double.IsInfinity(WaySeconds(at, i.key)))
            .OrderBy(i => WaySeconds(at, i.key)).Select(i => i.key).DefaultIfEmpty(-1).First();
        return nearest == at ? Home : nearest;
    }

    void Onward()
    {
        if (at == Home && temper.banks && !carriesAll && purse.coins > temper.floatCoins) purse.MoveCoins(chest, purse.coins - temper.floatCoins);
        foreach (var a in Active().OrderBy(a => a.until).ThenBy(a => takenAt[a.id]))
        {
            if (double.IsInfinity(a.until) && ForTheCanoe()) return;
            var stop = NextStop(a);
            if (a.state == AskState.Taken && a.steps[a.Current].kind == DeedKind.Sighted && at == a.giver)
            {
                Seek(a.steps[a.Current].where);
                return;
            }
            if (stop == null || stop != at && double.IsInfinity(WaySeconds(at, stop.Value)))
            {
                dropped.Add(a.id);
                Say($"Gave up on {Short(a)}: no way to do it from here.");
                continue;
            }
            if (stop == at) continue;
            Go(stop.Value);
            return;
        }
        if (ForTheCanoe()) return;
        bool gone = false;
        ToTheShip(ref gone);
        if (gone) return;
        Wander();
    }

    bool ForTheCanoe()
    {
        int kitAt = KitPlace();
        if (kitAt < 0 || kitAt == at) return false;
        Say(kitAt == Home ? $"With timber and resin for the canoe aboard, {Crew.ToLowerInvariant()} set out for home." : $"The coins for a canoe are in hand but the village has no timber or resin to spare; {Crew.ToLowerInvariant()} set out for {Called(kitAt)}.");
        Go(kitAt);
        return true;
    }

    void Seek(int isle)
    {
        WaitOutWeather();
        var from = sea.Of(at);
        var way = (sea.Of(isle).centre - from.centre).normalized;
        pos = from.centre + way * from.land;
        var shore = pos;
        Say("Set out the way the birds fly home.");
        int home = at;
        if (!Sail(pos + way * (float)(SightingKm(at, isle) + 1.5) * 1000f, () => sea.sighted.Contains(isle), -1)) return;
        if (!Sail(shore, null, home)) return;
        Arrive(home);
        Say(sea.sighted.Contains(isle) ? "Back with the news of it." : "Back with nothing found.");
    }

    void Wander()
    {
        bool board = economy.At(at) != null;
        double untilBoard = ((day + 1) * GameDay.Seconds - now) / 60.0 / Ashore.RestTimes;
        double stay = board ? rates.GetValueOrDefault(at) * StayFor / (StayFor + untilBoard) : 0.0, best = Math.Max(stay, temper.leastRate);
        int to = -1;
        foreach (var i in world.isles)
        {
            if (i.key == at || !sea.sighted.Contains(i.key) || i.people != null && lookedOn.TryGetValue(i.key, out var on) && on == day) continue;
            double m = WayMinutes(at, i.key);
            if (double.IsInfinity(m) || sea.KmBetween(at, i.key) > FarKm && i.key != world.city) continue;
            double worth = (i.people == null ? 0.0 : rates.TryGetValue(i.key, out var r) ? r : BoardGuess) * StayFor;
            if (!sea.visited.Contains(i.key)) worth += ForNew;
            double v = worth / (StayFor + m);
            if (v <= best) continue;
            best = v;
            to = i.key;
        }
        if (to >= 0)
        {
            if (board) Say($"Nothing in hand; {Crew.ToLowerInvariant()} sailed for {Called(to)}{(sea.visited.Contains(to) ? "" : " to see what is there")}.");
            Go(to);
            return;
        }
        if (!board)
        {
            var back = world.isles.Where(i => i.people != null && sea.sighted.Contains(i.key) && i.key != at && !double.IsInfinity(WaySeconds(at, i.key))).OrderBy(i => WaySeconds(at, i.key)).FirstOrDefault();
            if (back != null)
            {
                Go(back.key);
                return;
            }
        }
        double began = played;
        Pass(Math.Max(Step, (day + 1) * GameDay.Seconds - now), Ashore.RestTimes, "nothing to do");
        e.idle.Add((began, (played - began) / 60.0));
        Say("Nothing worth doing. Sat by the fire until the next day's board.");
    }

    void BuyCargo(int to)
    {
        var here = economy.At(at);
        var there = economy.At(to);
        if (!temper.trades || here == null || there == null || cargo.goods.Count > 0 || !sea.visited.Contains(to)) return;
        string best = null;
        int units = 0, bestGain = 0;
        foreach (var g in here.chest.goods)
        {
            if (Goods.Spoils(g.Key) || Goods.Value(g.Key) <= 0) continue;
            int cost = 0, sale = 0, n = 0;
            for (; n < CargoMost && g.Value - n > Trader.LeavesStock && (n + 1) * Goods.Of(g.Key).kg <= Room; n++)
            {
                int buy = Market.PriceAt(here, g.Key, g.Value - 1 - n), pays = Market.PriceAt(there, g.Key, there.Stock(g.Key) + 1 + n);
                if (pays <= buy || cost + buy > purse.coins || sale + pays > economy.Spare(there)) break;
                cost += buy;
                sale += pays;
            }
            if (sale - cost <= bestGain) continue;
            best = g.Key;
            units = n;
            bestGain = sale - cost;
        }
        if (best == null || bestGain < 5) return;
        int before = purse.coins, got = economy.Buy(purse, cargo, at, best, units);
        Spent("cargo", before - purse.coins);
        e.paid.Add((played, "cargo", before > purse.coins ? purse.coins - before : 0));
        cargoTo = to;
        Pass(Ashore.Load, 1.0, "ashore");
        Say($"Loaded {got} {best} to sell at {Called(to)}, for {Coins_(before - purse.coins)}.");
    }

    static string Saying(Why why) => why switch
    {
        Why.NoRule => "nothing in the game does this yet",
        Why.Boat => "not in this boat",
        Why.NoWay => "too far for this boat",
        Why.TooLate => "too late to do in time",
        Why.TooHeavy => "too heavy for this boat",
        Why.Nowhere => "nobody knows where it is found",
        _ => "",
    };

    string Short(Ask a)
    {
        var last = a.steps[^1];
        string To(int p) => p == at ? "here" : Called(p);
        switch (a.archetype)
        {
            case "fetch": return $"bringing {last.need} {last.what}";
            case "gather": return $"gathering {last.need} {last.what} off their own shore";
            case "carry": return $"a parcel to {To(last.where)}";
            case "ferry": return $"a passenger to {To(last.where)}";
            case "find": return "finding where the birds go";
            case "chart": return $"drawing {(a.steps[0].need >= 100 ? "all" : "half")} the shore of {To(a.steps[0].where)}";
            case "catch": return $"{last.need} fresh {last.what} for a feast";
            case "raise": return $"raising {(a.steps[0].what == "old anchor" ? "an" : "a")} {a.steps[0].what} off {To(a.steps[0].where)}";
            case "hunt": return $"driving off the {a.steps[0].what} on {To(a.steps[0].where)}";
            case "race": return $"a race to {To(a.steps[0].where)} and back";
            case "supply": return $"{last.need} jars of water to {To(last.where)}";
            case "sound": return $"sounding the reef's gap at {To(a.steps[0].where)}";
            case "weather": return "riding out a storm";
            default: return a.archetype;
        }
    }
}
