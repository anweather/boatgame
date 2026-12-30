// The first evenings of a played voyage (PlayedVoyage), from the raft for so many hours of play: a crew that reads the boards and the hands and does what they ask, home's own jobs first, then one trip at a time over the water to where the most pay lies, with every job that lies there; that buys the raft's rack, a second sail and the shelter as soon as it can; that hears of a shore (KnownIsles) from whoever it takes a job from or by the fire of an evening, and sails there when nothing over the water is asked of it, or once the rack is aboard. It chooses the same way whatever is offered, so two ways of offering can be laid beside each other. What is new to it goes into EveningsNew.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class PlayedVoyage
{
    public const float WalksToAView = 480f, SeesAnIsle = 4500f, LandsWithin = 200f;
    const int Near = AskPlaces.Near;

    public readonly EveningsNew news = new();
    public readonly List<(double at, string what)> trips = new();
    public readonly SortedDictionary<string, double> bought = new(StringComparer.Ordinal);
    public readonly List<(double at, int coins)> paidAt = new();
    public double toldAt = double.NaN, reached = double.NaN;

    static readonly System.Collections.Concurrent.ConcurrentDictionary<(IslandWorld, int), Lazy<KnownIsles>> isles = new();

    readonly KnownShores shores = new();
    readonly HashSet<long> walked = new();
    int flax;

    KnownIsles Isles => isles.GetOrAdd((IslandWorld.Current, seed), k => new Lazy<KnownIsles>(() => new KnownIsles(k.Item2, PaceSettings.Default))).Value;

    KnownIsles.Isle HomeIsle => Isles.Of(Chart.KeyOf(IslandPlan.Home(seed).centre));

    void Meets(NewKind kind, string what) => news.Meets(kind, what, played);

    Vector2 Dock => sea.home.DockHead;

    public void FirstEvenings(double hours, Action<CrewAsks> offers = null)
    {
        Wakes();
        foreach (string deed in new[] { "building a raft", "sailing" }) news.Meets(NewKind.Deed, deed, 0.0);
        news.Meets(NewKind.Place, "the waking island", 0.0);
        news.Meets(NewKind.Sight, "the wreck", 0.0);
        walked.Add(Chart.KeyOf(IslandPlan.Wreck(seed).centre));
        Meets(NewKind.Sight, "the squall");
        Meets(NewKind.Place, "home");
        Meets(NewKind.Sight, "the lit village");
        walked.Add(HomeIsle.key);
        Begins("the village");
        book.Begun(seed, near);
        Asks.givesTheRaft = true;
        offers?.Invoke(Asks);
        SetsTheBoard();
        Asks.shore.Told = ToldPlace;
        Asks.Advance(world);
        Hands("looking about", pace.looksAbout);
        HearsOf(HomeIsle);
        while (Hours < hours && faults.Count == 0)
        {
            LaysTheHands();
            if (AtTheFire() | Buys()) continue;
            if (Works() || ToAToldShore()) continue;
            double dawn = (Asks.day + 1) * GameDay.Seconds + 1.0;
            double dusk = Hour < TalkRound.OverhearsFrom ? NextHere(TalkRound.OverhearsFrom, TalkRound.OverhearsTo) : dawn;
            SitsUntil(Math.Min(dawn, dusk), "the next day's board");
        }
        Ends();
    }

    int laidOn = -1;

    void LaysTheHands()
    {
        if (laidOn != Asks.day) Say($"day {laidOn = Asks.day}: next shore {Asks.shore.today}, resin {Asks.Home.Stock("resin")}, flax {Asks.Home.Stock("flax")}; {string.Join(", ", Asks.board.Select(a => $"{a.steps[^1].need} {a.steps[^1].what} for {a.reward.coins} {a.state}"))}");
        Asks.hands.Lay(Asks.day, Errands.Of(folk, Asks.day, world, GameDay.Seconds, Asks.NotFromAHand(), p => Asks.hands.Of(p) is { state: not AskState.Offered }));
    }

    void HearsOf(KnownIsles.Isle isle)
    {
        if (shores.From(isle.key) is { } known && !walked.Contains(known.to)) return;
        if (Isles.Next(isle, walked, AskBoat.Raft, SomebodyTold, Hour, TalkSettings.Default, sendsOut) is not { } next) return;
        shores.Hears(next);
        if (Isles.Way(next, shores.Given(), true) is { thing: { } thing } way) shores.Lays(next, Array.IndexOf(HalfWay.Things, thing), way.at, way.turn);
    }

    const float SomebodyTold = 25f;
    readonly HashSet<int> heardOf = new();
    int evening = -1;

    void IsTold(string by)
    {
        if (shores.From(HomeIsle.key) is not { } shore || !heardOf.Add(shore.number)) return;
        if (double.IsNaN(toldAt)) toldAt = played;
        Meets(NewKind.Deed, "being told of a shore");
        Say($"{by} tells of a shore: {shore.sign}, {World.Distance(shore.at, shore.toward) / 1000f:0.0} km");
    }

    bool AtTheFire()
    {
        if (evening == Day || Hour < TalkRound.OverhearsFrom || Hour > TalkRound.OverhearsTo) return false;
        evening = Day;
        Hands("by the fire", 90f);
        Meets(NewKind.Deed, "an evening by the fire");
        IsTold("somebody by the fire");
        return true;
    }

    bool Buys()
    {
        bool any = false;
        foreach (var offer in Asks.stall.ForSale().Where(o => o.good is RaftEarned.RackGood or RaftEarned.ShelterGood or HomeStall.Sail).OrderBy(o => o.coins).ToList())
        {
            if (offer.good == HomeStall.Sail && bought.ContainsKey(offer.good) || Held < offer.coins || offer.with != null && flax < offer.withCount) continue;
            int first = Asks.Purse(Player(0)).coins >= Asks.Purse(Player(1)).coins ? 0 : 1;
            Asks.Purse(Player(1 - first)).MoveCoins(Asks.Purse(Player(first)), Asks.Purse(Player(1 - first)).coins);
            for (int k = 0; k < offer.withCount; k++) Asks.stall.Lay(laid++, offer.with, world);
            var seen = Asks.stall.ForSale().Find(o => o.good == offer.good);
            Hands("trading", 20f);
            if (!Asks.stall.Buy(seen, Player(first)))
            {
                Fault($"{offer.good} is offered and cannot be bought");
                return any;
            }
            flax -= offer.withCount;
            if (RaftEarned.StepOf(offer.good) is >= 0 and var step) Asks.raft.Fit(step);
            bought[offer.good] = played;
            Meets(NewKind.Deed, "buying " + offer.good);
            Say($"bought {offer}");
            any = true;
        }
        return any;
    }

    bool AtHome(string good) => good is AskPlaces.CoconutGood or AskPlaces.FishGood or Errands.TorchGood;

    IEnumerable<Ask> Open(int place) => (Asks.AsksOf(place)?.board ?? new List<Ask>()).Where(a => a.state == AskState.Offered);

    IEnumerable<Ask> FromHands => Asks.hands.all.Where(a => a.state == AskState.Offered);

    static AskStep Wanted(Ask a) => a.steps[^1];

    void TellsWho(Ask a)
    {
        if (a.archetype != "hand") return;
        Meets(NewKind.Person, a.by);
        Meets(NewKind.Deed, "a job from a hand");
        IsTold(a.by);
    }

    bool Take(Ask a, int at)
    {
        bool hand = a.archetype == "hand";
        Hands(hand ? "listening to somebody" : "reading the board", hand ? 20f : Reads);
        if (!Do(hand ? TradeAct.Hand : TradeAct.Token, at, a.id).done) return false;
        TellsWho(a);
        return true;
    }

    void Give(Ask a, int at)
    {
        var step = Wanted(a);
        Hands("laying it down", Lays * step.need);
        for (int k = 0; k < step.need; k++)
            if (a.archetype == "hand") Asks.hands.Give(HandAsks.PersonOf(a), step.what, world, world);
            else Asks.AsksOf(at).Give(step.what, world, world, Vector3.zero, 0f);
        int before = Held;
        bool first = Asks.jobs == 0;
        var paid = Do(a.archetype == "hand" ? TradeAct.Hand : TradeAct.Token, at, a.id);
        if (!paid.done) Fault($"a job done and never paid: {a.archetype} {step.need} {step.what}, {a.state}");
        paidAt.Add((played, Held - before));
        if (paid.handed != null) Asks.raft.Fit(RaftEarned.Mat);
        if (first && Asks.eachToAnotherShore) IsTold("whoever stands near");
        Say($"paid {Held - before} for {step.need} {step.what} at {(at == Near ? "the near village" : "home")}{(a.archetype == "hand" ? ", from " + a.by : "")}; {Held} held, home can spare {Asks.Unpromised}");
    }

    string lastAtHome = "";

    bool Works()
    {
        var next = JobsAtHome.FirstOrDefault();
        if (BestTrip.asks is { } far && far.Sum(a => a.reward.coins) >= (next?.reward.coins ?? 0)) return Trip() || JobAtHome();
        if (next == null || Wanted(next).what == lastAtHome) return Trip() || ToAToldShore() || JobAtHome();
        return JobAtHome() || Trip();
    }

    IEnumerable<Ask> JobsAtHome => Open(HomeSea.Home).Concat(FromHands).Where(a => AtHome(Wanted(a).what) && Can(Wanted(a).what, Wanted(a).need)).OrderBy(a => Wanted(a).what == lastAtHome ? 1 : 0).ThenByDescending(a => a.reward.coins);

    bool JobAtHome()
    {
        var job = JobsAtHome.FirstOrDefault();
        if (job == null || !Take(job, HomeSea.Home)) return false;
        string good = lastAtHome = Wanted(job).what;
        Brings(good, Wanted(job).need);
        Meets(NewKind.Deed, good switch { AskPlaces.FishGood => "fishing", Errands.TorchGood => "making a torch", _ => "gathering coconuts" });
        if (good == AskPlaces.FishGood) Meets(NewKind.Place, "home's reef");
        Give(job, HomeSea.Home);
        return true;
    }

    string NameOf(int place) => place == Near ? "the near isle" : Name(Isles.Of(IsleOf(place)));

    string Name(KnownIsles.Isle isle) => $"the {isle.biome} isle {World.Distance(isle.centre, Dock) / 1000f:0.0} km off";

    long IsleOf(int place) => Isles.Nearest(places.Find(p => p.key == place).at, SeesAnIsle).key;

    int ToldPlace() => shores.From(HomeIsle.key) is { } t && !walked.Contains(t.to) ? near.PlaceAt(t.toward) : NextShore.None;

    AskPlace? Told(string good) => shores.From(HomeIsle.key) is { } t && heardOf.Contains(t.number) && !walked.Contains(t.to) && places.Exists(p => IsleOf(p.key) == t.to && p.goods.Contains(good)) ? places.Find(p => IsleOf(p.key) == t.to) : null;

    List<Ask> Far => Open(HomeSea.Home).Concat(FromHands).Where(a => !AtHome(Wanted(a).what)).ToList();

    int WhereTo(Ask a) => Parcels.Is(a) ? Near : a.sends != Ask.Nowhere ? a.sends : (Told(Wanted(a).what) ?? PlaceOf(Wanted(a).what))?.key ?? -1;

    (int to, List<Ask> asks) BestTrip
    {
        get
        {
            var best = ByShore;
            var together = Far.Where(a => Parcels.Is(a) || Wanted(a).what == AskPlaces.FlaxGood).ToList();
            return together.Exists(Parcels.Is) && together.Sum(a => a.reward.coins) >= (best.asks?.Sum(a => a.reward.coins) ?? 0) ? (Near, together) : best;
        }
    }

    (int to, List<Ask> asks) ByShore => Far.Select(a => (a, to: WhereTo(a))).Where(x => x.to >= 0).GroupBy(x => x.to).Select(g => (g.Key, asks: g.Select(x => x.a).ToList())).OrderBy(g => g.asks.All(a => a.archetype == FindAsk.Kind) ? 1 : 0).ThenByDescending(g => g.asks.Sum(a => a.reward.coins)).ThenBy(g => g.Key).FirstOrDefault();

    bool Trip()
    {
        var trip = BestTrip;
        if (trip.asks == null) return false;
        if (shores.From(HomeIsle.key) is { } t && heardOf.Contains(t.number) && !walked.Contains(t.to) && Asks.raft.Has(RaftEarned.Rack) && ToldPlace() != trip.to && !Far.Exists(a => a.sends != Ask.Nowhere && a.sends == ToldPlace()) && trips.Count > 0 && !trips[^1].what.StartsWith("told") && ToAToldShore()) return true;
        var asks = trip.asks;
        if (!asks.Exists(a => a.archetype == FindAsk.Kind)) asks.AddRange(ByTheWay(trip.to).Concat(LookedForFromTheTop));
        asks.RemoveAll(a => !Take(a, HomeSea.Home));
        if (asks.Count == 0) return false;
        if (!asks.Exists(Parcels.Is)) trip.to = WhereTo(asks[0]);
        if (asks.Count == 1 && asks.Find(a => a.archetype == FindAsk.Kind) is { } find)
        {
            LooksFor(find);
            ShowsTheChart(asks);
            return true;
        }
        bool told = ToldPlace() == trip.to;
        Goes(trip.to, string.Join(" and ", asks.Select(a => $"{Wanted(a).need} {Wanted(a).what}")));
        if (told && double.IsNaN(reached)) reached = played;
        if (trip.to == Near) AtTheNearIsle(asks);
        else Gathers(asks);
        if (told || WantsTheTop(asks, trip.to))
        {
            ToTheView(NameOf(trip.to));
            ChartsTheView(IsleOf(trip.to));
        }
        ComesHomeBy(trip.to, asks.Find(a => a.archetype == ChartAsk.Kind && a.sends != trip.to));
        ShowsTheChart(asks);
        foreach (var a in asks.Where(a => a.state == AskState.Taken && !SendsOut.Is(a))) Give(a, HomeSea.Home);
        ParcelsHome();
        return true;
    }

    void Gathers(List<Ask> asks)
    {
        foreach (var a in asks.Where(a => !Parcels.Is(a) && !SendsOut.Is(a) && a.state == AskState.Taken))
        {
            Shared("cutting and carrying", Wanted(a).need * (Cuts + Carries));
            Meets(NewKind.Deed, "gathering " + Wanted(a).what);
        }
        if (asks.Exists(a => Wanted(a).what == AskPlaces.FlaxGood) && !bought.ContainsKey(RaftEarned.ShelterGood) && flax < RaftEarned.ShelterFlax)
        {
            Shared("cutting and carrying", (RaftEarned.ShelterFlax - flax) * (Cuts + Carries));
            flax = RaftEarned.ShelterFlax;
        }
    }

    void AtTheNearIsle(List<Ask> asks)
    {
        Asks.OpenNear();
        Asks.Advance(world);
        Meets(NewKind.Sight, "another village");
        foreach (var a in asks.Where(Parcels.Is).ToList())
        {
            var (from, to) = ParcelKin.Of(seed, a);
            Meets(NewKind.Person, $"home's {from}");
            Meets(NewKind.Person, $"near {to}");
            Meets(NewKind.Deed, "carrying a parcel");
            Give(a, Near);
        }
        foreach (var a in Open(Near).Where(a => Wanted(a).what is AskPlaces.FishGood or AskPlaces.FlaxGood).ToList())
        {
            if (!Take(a, Near)) continue;
            string good = Wanted(a).what;
            if (good == AskPlaces.FishGood) Brings(good, Wanted(a).need);
            else Shared("cutting and carrying", Wanted(a).need * (Cuts + Carries));
            Meets(NewKind.Deed, $"{good} for the near village");
            Give(a, Near);
        }
        Gathers(asks);
        SellsNuts();
        if (Open(Near).FirstOrDefault(Parcels.Is) is { } back) Take(back, Near);
    }

    const int NutsACall = 10;

    void SellsNuts()
    {
        if (aboard == 0) return;
        var stall = Asks.OpenNear();
        for (int k = 0; k < aboard; k++) stall.Mat.Lay(laid++, AskPlaces.CoconutGood, world);
        Hands("laying it down", Lays * aboard);
        var answer = stall.Answers(world).Find(x => x.good == AskPlaces.CoconutGood);
        if (answer.good != null && Do(TradeAct.Sell, Near, answer.good, answer.count, answer.coins, answer.trade).done) Say($"sold {answer} at the near village");
        stall.Mat.Clear();
        Meets(NewKind.Deed, "selling at the near village");
        aboard = 0;
    }

    int aboard;

    void ParcelsHome()
    {
        if (Asks.HomesAsks.ParcelComing(world) is not { } parcel) return;
        var (from, to) = ParcelKin.Of(seed, parcel);
        Meets(NewKind.Person, $"near {from}");
        Meets(NewKind.Person, $"home's {to}");
        Meets(NewKind.Deed, "bringing a parcel home");
        Give(parcel, HomeSea.Home);
    }

    void Goes(int place, string why)
    {
        trips.Add((played, $"{NameOf(place)} for {why}"));
        if (place == Near && nuts - nextNut >= NutsACall)
        {
            Brings(AskPlaces.CoconutGood, aboard = NutsACall);
        }
        Crosses(Dock, places.Find(p => p.key == place).at, IsleOf(place), why);
        Lands(IsleOf(place), NameOf(place));
    }

    void ComesHome(int place) => Crosses(places.Find(p => p.key == place).at, Dock, HomeIsle.key, "home");

    void Lands(long isle, string name)
    {
        lastAtHome = "";
        walked.Add(isle);
        Asks.shore.Been(near.PlaceAt(Isles.Of(isle).centre));
        ChartsALanding(isle);
        Meets(NewKind.Place, name);
        HearsOf(HomeIsle);
        HearsOf(Isles.Of(isle));
        if (Isles.Lived(Isles.Of(isle)) && isle != IsleOf(Near)) Meets(NewKind.Person, "somebody at " + name);
    }

    void Crosses(Vector2 from, Vector2 to, long towards, string why)
    {
        double left = played, began = world;
        var thing = shores.Told.Where(t => t.to == towards && t.thing >= 0).Select(t => shores.Thing(t.thing)).FirstOrDefault(m => m is { stage: ThingMet.Lies } && Off(m.at, from, to) < 1500f);
        Sails(new[] { from, to }, AskBoat.Raft, why);
        Charts(from, to);
        news.Sails(from, to, left + CastsOff * pace.hands, played - left - CastsOff * pace.hands);
        float middle = weather.HourAt(began + (world - began) * 0.5, 0f, World.HomeCentre);
        news.Crossing(from, to, middle is < 5.8f or > 18.5f, mostWind);
        for (float t = 0.05f; t < 1f; t += 0.05f)
        {
            float hour = weather.HourAt(began + (world - began) * t, 0f, World.HomeCentre);
            var at = from + World.Offset(from, to) * t;
            if (hour is > 5.8f and < 18.5f)
                foreach (var i in Isles.isles)
                    if (KnownIsles.FromShore(i, at) < SeesAnIsle && !walked.Contains(i.key)) news.Meets(NewKind.Sight, Name(i) + " in sight", left + (played - left) * t);
        }
        if (thing == null) return;
        shores.Comes(thing, ThingMet.Met);
        news.Meets(NewKind.Sight, HalfWay.Things[thing.thing], left + (played - left) * 0.5);
        Hands("half way, looking", 90f);
        Say($"half way: {HalfWay.Things[thing.thing]}");
        if (HalfWay.Things[thing.thing] == HalfWay.Cask) bought.TryAdd(HomeStall.Sail, played);
    }

    void ToTheView(string name)
    {
        Hands("walking to a view", WalksToAView);
        Meets(NewKind.Sight, "the view from " + name);
    }

    static float Off(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 way = World.Offset(a, b), to = World.Offset(a, p);
        float t = Mathf.Clamp01(Vector2.Dot(to, way) / Mathf.Max(1f, way.sqrMagnitude));
        return (to - way * t).magnitude;
    }

    bool ToAToldShore()
    {
        if (shores.From(HomeIsle.key) is not { } t || !heardOf.Contains(t.number) || walked.Contains(t.to)) return false;
        var isle = Isles.Of(t.to);
        string name = t.to == IsleOf(Near) ? "the near isle" : Name(isle);
        trips.Add((played, "told: " + name));
        Crosses(Dock, isle.centre, t.to, "to the shore they were told of");
        if (double.IsNaN(reached)) reached = played;
        Lands(t.to, name);
        ToTheView(name);
        ChartsTheView(t.to);
        Crosses(isle.centre, Dock, HomeIsle.key, "home");
        return true;
    }
}
