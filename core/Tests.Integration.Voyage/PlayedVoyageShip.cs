// The first half of the played voyage (PlayedVoyage): the waking island and its raft (RaftBuilding), the crossing, then the village's jobs and the ship a piece at a time, all on the crew's one book as play keeps it (CrewBook, CrewAsks, TradeRound, SlipPay): the day's board, the jobs from people's own hands, what is laid on the stalls' mats, the coins on the wright's bench, and she stands on the slip by the yard's own days (SlipDays) and is launched by a raised hand (SlipGrowth, ShipStory).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class PlayedVoyage
{
    public const float Picks = 9f, Lays = 3f, Reads = 25f, CastsOff = 90f, AFish = 360f, Cuts = 45f, Carries = 40f;
    public const float LogsMinutes = 14f;
    public const int WorthACall = 40, ToSell = 8;
    public const double DryAfter = 5400.0;

    public bool asBefore;
    public readonly CrewBook book = new();
    public ShipStory ship = new();
    public PlayedSea sea;
    public Folk folk;
    public string yardTheme = "";
    HomeSea near;
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<IslandWorld, object> nearIsles = new();
    List<AskPlace> places;
    int nuts, laid = 1000, nextNut;
    readonly Dictionary<string, int> hold = new(StringComparer.Ordinal);

    CrewAsks Asks => book.Asks;

    int Held => Asks.hoards.purses.Values.Sum(p => p.coins);

    void Advances()
    {
        Asks?.Advance(world);
        Sings();
    }

    public void Wakes()
    {
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        PassingTime.ForgetTold();
        lock (nearIsles) nearIsles.GetValue(IslandWorld.Current, w => NearIsleHanded.HandInLaid(w));
        sea = PlayedSea.Of(seed);
        var yard = sea.Yard();
        yardTheme = yard.theme;
        book.Found(seed, yard.city, yard.theme);
        if (yard.city == null) Fault("no city of this world builds ships");
        places = PlayedSea.PlacesOf(seed);
        near = HomeSea.Of(places);
        LaysTheFarSea();
        nuts = Coconuts.Lying(sea.home, seed).Count;
        folk = new Folk(TalkTowns.Home(sea.home));
        Begins("the raft");
        Hands("looking about", pace.looksAbout);
        while (!raft.LogsAllIn)
        {
            Shared("building the raft", LogsMinutes * 60.0 / (RaftBuilding.Logs - RaftBuilding.AtStart + 1));
            if (!raft.Lay(LooseKind.Log)) Fault("the raft takes no log");
            if (raft.LogsPlaced == RaftBuilding.AtStart + 2) SavesHere();
        }
        Shared("building the raft", LogsMinutes * 60.0 / (RaftBuilding.Logs - RaftBuilding.AtStart + 1));
        if (!raft.Lay(LooseKind.Mast) || !raft.Whole) Fault("the raft is never whole");
        Begins("the crossing");
        Hands("casting off", 10f);
        SavesHere();
        Sails(new[] { IslandPlan.Wreck(seed).centre, sea.home.DockHead }, AskBoat.Raft, "to the village");
    }

    public bool Sails(IEnumerable<Vector2> way, AskBoat boat, string to)
    {
        Hands("casting off", CastsOff);
        var points = way.ToList();
        var s = sea.Sail(points, boat, world, weather);
        if (!s.arrived) Fault($"{boat} never comes {to}");
        mostWind = s.levelMost;
        double left = world;
        double real = pace.sits ? s.hurriedMinutes * 60.0 : s.plainMinutes * 60.0;
        Runs("sailing", real, s.worldSeconds);
        Passed(to, real / 60.0, left);
        Say($"{boat} {to}: {Passage.LengthOf(points) / 1000f:0.0} km in {real / 60.0:0} min, wind {s.levelLeast:0.0} to {s.levelMost:0.0}");
        return s.arrived;
    }

    float mostWind;

    static string Player(int who) => Names[who];

    int turn;

    TradeDone Do(TradeAct act, int place, string what, int count = 0, int coins = 0, int trade = 0)
    {
        Hands("trading", 2f);
        return TradeRound.Do(Asks, new TradeDeed(act, place, what, count, coins, trade, 0), Player(turn++ % players), world);
    }

    int together = 1;

    bool KnownFor(int pieces) => Asks.yard.Left == 0 || Asks.yard.Stands(Asks.journal) >= Asks.yard.pieces[Asks.yard.paidAt.Count + Math.Min(pieces, Asks.yard.Left) - 1].standing;

    bool Known => KnownFor(together);

    public void Earns(int wanted)
    {
        int idle = 0;
        double earned = played;
        while (Held < wanted || !Known)
        {
            int before = Held;
            bool did = ADay();
            SavesHere();
            idle = Held > before || did ? 0 : idle + 1;
            if (Held > before) earned = played;
            if (Held >= wanted && Known) break;
            if (idle > 12 || played - earned > DryAfter)
            {
                if (KnownFor(1) && Held >= Asks.Quote(Player(0)).Total) return;
                Fault($"the money runs dry: {Held} in the purses of {wanted} wanted, home's chest {Asks.Home.chest.coins}, the near village's {Asks.economy.At(NearStall.Place)?.chest.coins ?? 0}, and for {(played - earned) / 3600.0:0.0} hours nobody pays anything");
                return;
            }
            Say($"evening: {Held} held of {wanted}; {Asks.jobs} jobs, home stands {Asks.journal.Standing(HomeSea.Home)}, its chest {Asks.Home.chest.coins}, its stock {string.Join(" ", Asks.Home.chest.goods.Where(g => g.Value > 0).Select(g => $"{g.Value} {g.Key}"))}, shore {Asks.shore.today}, the city's {Asks.economy.At(Asks.yard.city).chest.coins - Asks.economy.At(Asks.yard.city).StartCoins:+0;-0}; board {string.Join(", ", Asks.board.Select(a => $"{a.archetype} {a.steps[^1].need} {a.steps[^1].what} {a.state}"))}; hands {string.Join(", ", Asks.hands.all.Select(a => $"{a.steps[^1].need} {a.steps[^1].what} {a.state}"))}");
            double dawn = (Asks.day + 1) * GameDay.Seconds;
            SitsUntil(dawn + 1.0, "the next day's board");
        }
    }

    bool ADay()
    {
        var board = Asks.board.Where(a => a.state == AskState.Offered).ToList();
        var jobs = Asks.hands.Lay(Asks.day, Errands.Of(folk, Asks.day, world, GameDay.Seconds, Asks.NotFromAHand(), p => Asks.hands.Of(p) is { state: not AskState.Offered })) ? Asks.hands.all.ToList() : new List<Ask>();
        bool did = CarriesAParcel(board, jobs) | FetchesAll(AskPlaces.FlaxGood, board, jobs) | FetchesAll(AskPlaces.ResinGood, board, jobs);
        Say($"day {Asks.day}: stock {string.Join(" ", Asks.Home.chest.goods.Where(g => g.Value > 0).Select(g => $"{g.Value} {g.Key}"))}, home {Asks.Home.chest.coins}, city {Asks.economy.At(Asks.yard.city).chest.coins - Asks.economy.At(Asks.yard.city).StartCoins}, held {Held}, shore {Asks.shore.today}; {jobs.Count} asked by hand of {Errands.Of(folk, Asks.day, world, GameDay.Seconds, new HashSet<string>()).Count}: {string.Join(", ", jobs.Select(j => $"{j.steps[0].need} {j.steps[0].what} at {j.steps[0].where}"))}");
        foreach (var ask in board.OrderBy(a => a.archetype == "fetch" ? 1 : 0).ThenByDescending(a => a.reward.coins))
        {
            var step = ask.steps[^1];
            if (ask.state != AskState.Offered || !Can(step.what, step.need)) continue;
            Hands("reading the board", Reads);
            if (!Do(TradeAct.Token, HomeSea.Home, ask.id).done) continue;
            if (!Brings(step.what, step.need)) continue;
            Hands("laying it down", Lays * step.need);
            for (int k = 0; k < step.need; k++) Asks.Give(step.what, world, world, Vector3.zero, 0f);
            if (ask.state != AskState.Done) Fault($"an ask that is never done: {ask.archetype} {step.need} {step.what}, {ask.state}");
            var paid = Do(TradeAct.Token, HomeSea.Home, ask.id);
            if (ask.state == AskState.Done || !paid.done) Fault($"an ask done and never paid: {ask.archetype} {step.need} {step.what}");
            if (paid.handed != null) Asks.raft.Fit(RaftEarned.Mat);
            did = true;
        }
        foreach (var job in jobs)
        {
            var step = job.steps[^1];
            if (job.state != AskState.Offered || !Can(step.what, step.need)) continue;
            if (!Do(TradeAct.Hand, HomeSea.Home, job.id).done || !Brings(step.what, step.need)) continue;
            int person = HandAsks.PersonOf(job);
            for (int k = 0; k < step.need; k++) Asks.hands.Give(person, step.what, world, world);
            if (!Do(TradeAct.Hand, HomeSea.Home, job.id).done) Fault($"a job from a hand never paid: {step.need} {step.what}, {job.state}");
            did = true;
        }
        return did | CallsAtTheNearIsle() | SellsAFew();
    }

    bool CarriesAParcel(List<Ask> board, List<Ask> jobs)
    {
        if (board.Find(Parcels.Is) is not { } parcel || !Do(TradeAct.Token, HomeSea.Home, parcel.id).done) return false;
        var flaxes = board.Concat(jobs).Where(a => a.state == AskState.Offered && a.steps[^1].what == AskPlaces.FlaxGood).ToList();
        flaxes.RemoveAll(a => !Do(a.archetype == "hand" ? TradeAct.Hand : TradeAct.Token, HomeSea.Home, a.id).done);
        var isle = places.Find(p => p.key == NearStall.Place).at;
        Sails(new[] { sea.home.DockHead, isle }, AskBoat.Raft, $"to the near isle with a parcel{(flaxes.Count > 0 ? " and for flax" : "")}");
        Asks.OpenNear();
        Asks.Advance(world);
        Asks.shore.Been(NearStall.Place);
        GivesTheParcel(parcel, NearStall.Place);
        Shared("cutting and carrying", flaxes.Sum(a => a.steps[^1].need) * (Cuts + Carries));
        if (Asks.AsksOf(NearStall.Place).board.Find(a => Parcels.Is(a) && a.state == AskState.Offered) is { } back) Do(TradeAct.Token, NearStall.Place, back.id);
        Sails(new[] { isle, sea.home.DockHead }, AskBoat.Raft, "home from the near isle");
        GivesAll(flaxes);
        if (Asks.HomesAsks.ParcelComing(world) is { } theirs) GivesTheParcel(theirs, HomeSea.Home);
        return true;
    }

    bool FetchesAll(string good, List<Ask> board, List<Ask> jobs)
    {
        var all = board.Concat(jobs).Where(a => a.state == AskState.Offered && a.steps[^1].what == good).ToList();
        if (all.Count == 0 || !Can(good, 1)) return false;
        all.RemoveAll(a => !Do(a.archetype == "hand" ? TradeAct.Hand : TradeAct.Token, HomeSea.Home, a.id).done);
        if (all.Count == 0 || !Brings(good, all.Sum(a => a.steps[^1].need))) return false;
        GivesAll(all);
        return true;
    }

    void GivesAll(List<Ask> asks)
    {
        foreach (var a in asks.Where(a => a.state == AskState.Taken))
        {
            var step = a.steps[^1];
            Hands("laying it down", Lays * step.need);
            for (int k = 0; k < step.need; k++)
                if (a.archetype == "hand") Asks.hands.Give(HandAsks.PersonOf(a), step.what, world, world);
                else Asks.Give(step.what, world, world, Vector3.zero, 0f);
            if (!Do(a.archetype == "hand" ? TradeAct.Hand : TradeAct.Token, HomeSea.Home, a.id).done) Fault($"{step.what} brought and never paid");
        }
    }

    void GivesTheParcel(Ask parcel, int at)
    {
        Hands("laying it down", Lays);
        if (parcel.state != AskState.Taken) return;
        Asks.AsksOf(at).Give(Parcels.Good, world, world, Vector3.zero, 0f);
        if (!Do(TradeAct.Token, at, parcel.id).done) Fault($"a parcel carried and never paid, {parcel.state}");
    }

    bool CallsAtTheNearIsle()
    {
        if (!places.Exists(p => p.key == NearStall.Place) || PlaceOf(AskPlaces.ResinGood) is not { } woods) return false;
        var stall = Asks.OpenNear();
        if (Asks.economy.Spare(Asks.economy.At(NearStall.Place)) < WorthACall) return false;
        var isle = places.Find(p => p.key == NearStall.Place).at;
        Sails(new[] { sea.home.DockHead, woods.at }, AskBoat.Raft, "for resin and timber to sell");
        Shared("cutting and carrying", ToSell * (Cuts + Carries) + 2 * 180f);
        Asks.shore.Been(near.PlaceAt(woods.at));
        Sails(new[] { woods.at, isle }, AskBoat.Raft, "to the near isle");
        Asks.shore.Been(NearStall.Place);
        for (int k = 0; k < ToSell; k++) stall.Mat.Lay(laid++, AskPlaces.ResinGood, world);
        for (int k = 0; k < 2; k++) stall.Mat.Lay(laid++, "timber", world);
        Hands("laying it down", Lays * (ToSell + 2));
        int before = Held;
        while (stall.Answers(world) is { Count: > 0 } answers && Do(TradeAct.Sell, NearStall.Place, answers[0].good, answers[0].count, answers[0].coins, answers[0].trade).done) { }
        for (int left = stall.Mat.Count; left > 0 && stall.Answers(world).Count == 0; left--) stall.Mat.TakeBack(stall.Mat.Things.First().Key);
        while (stall.Answers(world) is { Count: > 0 } answers && Do(TradeAct.Sell, NearStall.Place, answers[0].good, answers[0].count, answers[0].coins, answers[0].trade).done) { }
        stall.Mat.Clear();
        Sails(new[] { isle, sea.home.DockHead }, AskBoat.Raft, $"home from the near isle with {Held - before} bronze");
        return Held > before;
    }

    bool Can(string good, int count) => good switch
    {
        AskPlaces.CoconutGood => nuts - nextNut >= count,
        AskPlaces.FishGood or Errands.TorchGood => true,
        AskPlaces.FlaxGood or AskPlaces.ResinGood or "timber" => PlaceOf(good) != null,
        _ => false,
    };

    AskPlace? PlaceOf(string good)
    {
        if (good == "timber") good = AskPlaces.ResinGood;
        var has = places.Where(p => p.key != HomeSea.Home && p.goods.Contains(good)).OrderBy(p => World.Distance(p.at, sea.home.DockHead)).ToList();
        return has.Count > 0 ? has[0] : null;
    }

    bool Brings(string good, int count)
    {
        switch (good)
        {
            case AskPlaces.CoconutGood:
                nextNut += count;
                Shared("gathering", count * (Picks + Carries));
                return true;
            case Errands.TorchGood:
                Shared("gathering", count * Carries * 2f);
                return true;
            case AskPlaces.FishGood:
                Hands("casting off", CastsOff);
                Shared("fishing", count * AFish);
                return true;
            default:
                if (PlaceOf(good) is not { } place) return false;
                var way = new[] { sea.home.DockHead, place.at };
                if (!Sails(way, AskBoat.Raft, $"for {good}")) return false;
                Asks.shore.Been(near.PlaceAt(place.at));
                Shared("cutting and carrying", count * (good == "timber" ? 180f : Cuts + Carries));
                if (good == AskPlaces.ResinGood) Loads(2);
                return Sails(way.Reverse(), AskBoat.Raft, $"home with {count} {good}");
        }
    }

    int logs;

    void Loads(int most)
    {
        logs += most;
        Shared("cutting and carrying", most * 180f);
    }

    bool SellsAFew()
    {
        bool did = false;
        if (logs > 0) did |= Sells("timber", logs);
        logs = 0;
        if (did) return true;
        foreach (string good in new[] { "timber", AskPlaces.FishGood })
        {
            int count = good == "timber" ? 2 : 4;
            if (Asks.economy.PaysFor(HomeSea.Home, good, count) < 8 || Asks.economy.PaysFor(HomeSea.Home, good, count) > Asks.Unpromised || !Can(good, count) || !Brings(good, count)) continue;
            did |= Sells(good, count);
        }
        return did;
    }

    bool Sells(string good, int count)
    {
        for (int k = 0; k < count; k++) Asks.stall.Lay(laid++, good, world);
        var answer = Asks.stall.Answers(world).Find(a => a.good == good);
        return answer.good != null && Do(TradeAct.Sell, HomeSea.Home, good, answer.count, answer.coins, answer.trade).done;
    }

    public void EarnsTheShip()
    {
        EarnsTheKeel();
        PaysForHer();
    }

    public void EarnsTheKeel()
    {
        Begins("the village");
        book.Begun(seed, near);
        Asks.givesTheRaft = true;
        Asks.eachToAnotherShore = !asBefore;
        Asks.Advance(world);
        Hands("looking about", pace.looksAbout);
        int first = Asks.yard.Next.coins + Asks.yard.Next.timber * Asks.yard.price.YardAsks("timber");
        Earns(first);
    }

    void PaysForHer()
    {
        Begins("the ship, a piece at a time");
        int city = Asks.yard.city;
        var way = sea.ToCity(city).wayFromDock;
        while (Asks.yard.Left > 0 && faults.Count == 0)
        {
            together = Asks.yard.paidAt.Count == 0 ? 1 : 2;
            Earns(Asks.Quote(Player(0), together).Total);
            if (faults.Count > 0) return;
            if (!Sails(way, AskBoat.Raft, $"to {sea.Name(city)}")) return;
            PaysForWhatTheyCan(city);
            if (Asks.yard.Left == 0) break;
            if (!HomeByTheHollow(Enumerable.Reverse(way).ToList())) return;
        }
        Launches();
    }

    void PaysForWhatTheyCan(int city)
    {
        SitsUntil(SlipGrowth.AtWork(Hour) ? world : Next(SlipFolk.From + 0.3f), "the yard's morning");
        var bench = new SlipPay(Asks);
        while (Asks.yard.Left > 0 && KnownFor(1) && Held >= bench.Price)
        {
            string piece = Asks.yard.Next.name;
            int price = bench.Price;
            var said = SlipPay.Answer.None;
            for (int who = 0; who < players && bench.Laid < price; who++)
            {
                Hands("paying the wright", 4f);
                said = bench.Lay(Player(who), price - bench.Laid, world);
            }
            if (said != SlipPay.Answer.Taken)
            {
                Fault($"the wright never takes the coins for {piece}: {said}, standing {Asks.yard.Stands(Asks.journal)} of {Asks.yard.Next.standing} wanted there");
                bench.GiveBack();
                return;
            }
            while (bench.Bargained) if (Tick(bench) == SlipPay.Answer.Cut) Say($"{piece} paid for, {price} bronze");
        }
        bench.GiveBack();
    }

    SlipPay.Answer Tick(SlipPay bench)
    {
        Runs("paying the wright", 0.5, 0.5);
        return bench.Step(world);
    }

    void Launches()
    {
        if (faults.Count > 0) return;
        Begins("the launch");
        while (!SlipGrowth.MayLaunch(ship, new SlipDays(Asks.yard.paidAt, world).Whole, Hour))
        {
            double whole = Asks.yard.ReadyAt;
            SitsUntil(whole > world ? whole : Next(SlipFolk.From + 0.3f), "her to be whole, by day");
            if (faults.Count > 0) return;
        }
        var rests = sea.ToCity(Asks.yard.city).quayEnd;
        if (!ship.Launch(world, new Vector3(rests.x, 0f, rests.y), 0f) || !Asks.yard.Launch(Asks.yard.city, world)) Fault("a hand raised by her, whole and by day, and she is not launched");
        Hands("the launch", SlipLaunch.Lasts * 0.5f);
        SavesHere();
        Hands("the launch", SlipLaunch.Lasts * 0.5f);
        if (!ship.TakeTheWedge()) Fault("the wedge cannot be taken");
        Say("she is launched");
    }
}
