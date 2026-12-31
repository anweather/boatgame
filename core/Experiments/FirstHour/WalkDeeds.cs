// What the crew of the first hour does (Walk), in the order somebody told nothing would: looks about, lays the raft log by log, looks at the camp, sails for the smoke, rows in after the squall, answers whoever speaks first, reads the board by the dock, does what can be done on the shore, asks round when nothing is left, steps the new mast once somebody has spoken of it or it has been walked past, and sails where a job or a told shore sends it. A crew that sits lets time run as everybody seated does; one that nobody told stays on its feet.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class Walk
{
    const float LooksAbout = 40f, Reads = 25f, Picks = 3f, SeesNut = 6f, SeesNutByNight = 15f, Lays = 3f, CastsOff = 60f, AFish = 360f, Steps = 25f, MastSeen = 7f, InSight = 4500f, DeckOnFoot = 60f;
    const string Ann = "ann";

    CrewAsks asks;
    public Action lives, atTheVillage;
    public Action<KnownIsles.Isle> hears;
    HomeSea near;
    List<Vector3> nuts;
    int taken, laid = 1000;
    KnownIsles isles;
    readonly KnownShores shores = new();
    readonly HashSet<long> walked = new();
    Vector2 board, stall, fire, mast;
    PlayedSea sea;
    List<AskPlace> places;
    bool masted = true, toldOfTheMast;

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    public IEnumerable<string> People(float from, float to, float step)
    {
        Opens();
        world = 600.0;
        underWay = true;
        Village();
        for (float hour = from; hour < to; hour += step)
        {
            var seen = alive.life.people.Select(p => (p, n: alive.life.Now(p, alive.SecondsAt(hour)))).Where(x => x.n.seen).ToList();
            yield return $"{hour:0.00}: {seen.Count(x => !x.n.Abed)} up and {seen.Count(x => x.n.Abed)} abed of {alive.life.people.Count}; at the dock {string.Join(", ", seen.Where(x => (Flat(x.n.at) - home.DockHead).magnitude < 14f || (Flat(x.n.at) - plan.site.dockFrom).magnitude < 14f).Select(x => $"{x.p.name} ({x.n.stay.post?.place ?? "walking"})"))}";
        }
    }

    public void Plays()
    {
        Morning();
        Crossing();
        AtHome();
    }

    void Morning()
    {
        Meets(Kind.Sees, "a palm overhead, a crab, a thread of smoke over the water, the frame of a raft with gaps in it");
        Passes(12.0);
        Meets(Kind.Sees, "the wreck on the bar and its rag of sail");
        Passes(LooksAbout);
        var c = cay.cay;
        var frame = cay.dockFrom;
        Vector2 Place(CayPlan.Spot s) => c.World(s);
        var logs = CayPlan.LogsLie.Take(RaftBuilding.Logs - RaftBuilding.AtStart).Select(Place).ToList();
        var each = new List<List<Vector2>> { new(), new() };
        for (int k = 0; k < logs.Count; k++) each[players == 1 ? 0 : k % 2].Add(logs[k]);
        var start = at;
        double Carries(List<Vector2> some) => some.Sum(l => (l - frame).magnitude / Afoot + (l - frame).magnitude / (Afoot * Laden) + 14.0);
        if (players == 1)
            foreach (var l in logs)
            {
                Goes(l);
                Passes(8.0);
                Meets(Kind.Does, "a log in the arms, and the gap it goes into");
                Goes(frame, Laden);
                Passes(6.0);
            }
        else
        {
            Goes(each[0][0]);
            Passes(8.0);
            Meets(Kind.Does, "a log in the arms, and the gap it goes into");
            double takes = Math.Max(Carries(each[0]), Carries(each[1])) - (each[0][0] - start).magnitude / Afoot - 8.0;
            Passes(takes);
            at = frame;
        }
        Goes(Place(CayPlan.MastLies));
        Passes(6.0);
        Goes(frame, Laden);
        Passes(8.0);
        Meets(Kind.Does, "the mast stepped: a raft with a sail");
        Goes(Place(CayPlan.FireRing));
        Meets(Kind.Sees, "somebody's old camp: a cold fire, 47 days cut in a palm, a lamp on a stick");
        Passes(30.0);
        Meets(Kind.Given, "the camp's lamp");
        Goes(frame);
        Passes(CastsOff);
    }

    double SailsOn(float metres, float speed, string what, bool shares = false)
    {
        double takes = metres / Math.Max(speed, 0.1f), from = played;
        Passes(takes);
        return played - from;
    }

    void Crossing()
    {
        underWay = true;
        where = "the first crossing";
        Meets(Kind.Does, "under way: the steering oar, the sheet, the smoke ahead");
        float far = (home.DockHead - cay.dockFrom).magnitude, speed = PlayedSea.Raft(IslandPlan.BreezeStrength, 180f), rowed = PlayedSea.Raft(4.5f, 0f);
        float toSmallGust = far - SquallSigns.GustAt, half = toSmallGust * 0.55f;
        SailsOn(half, speed, "");
        Meets(Kind.Sees, "huts and people under the smoke, a storm far off on the horizon");
        SailsOn(toSmallGust - half, speed, "");
        Meets(Kind.Sees, "a small gust runs past: dark water, the light dips");
        SailsOn(SquallSigns.GustAt - StartingWind.GustAt, speed, "");
        Meets(Kind.Sees, "the squall: dark water from behind, the mast creaks and goes");
        masted = false;
        Passes(20.0);
        Meets(Kind.Does, "rowing in, side by side");
        float row = Mathf.Max(PlayedSea.Raft(1f, 40f), 1.2f);
        at = home.DockHead + (cay.dockFrom - home.DockHead).normalized * 60f;
        SailsOn(StartingWind.GustAt - speed * 8f, row, "");
        at = home.DockHead;
        Notes(Kind.Does, $"crossed: {far:0} m at {speed:0.0} m/s, rowed at {row:0.0}");
    }

    void Opens()
    {
        near = new HomeSea(places = PlayedSea.PlacesOf(seed));
        asks = new CrewAsks(seed, near) { givesTheRaft = true, eachToAnotherShore = true };
        isles = new KnownIsles(seed, pace) { villageFirst = mended };
        sea = PlayedSea.Of(seed);
        nuts = Coconuts.Lying(home, seed);
        walked.Add(Chart.KeyOf(cay.centre));
        walked.Add(HomeIsle.key);
        HearsOf(HomeIsle);
        KnownHere.From = p => World.Distance(p, home.centre) < 200f ? shores.From(HomeIsle.key) : isles.Nearest(World.Wrap(p), 900f) is { } isle ? shores.From(isle.key) : null;
        KnownHere.Numbered = shores.Numbered;
        KnownHere.Overheard = () => shores.Overheard;
        KnownHere.Overhears = evening => shores.Overheard = evening;
        asks.shore.Told = () => shores.From(HomeIsle.key) is { } t && !walked.Contains(t.to) ? near.PlaceAt(t.toward) : NextShore.None;
        asks.Advance(world);
        board = Flat(VillageTrade.Board(plan).Point(new Vector3(0f, 0f, 1.6f)));
        stall = Flat(VillageTrade.Stall(plan).Point(new Vector3(0f, 0f, 2.6f)));
        fire = plan.site.middle;
        mast = plan.site.dockFrom;
    }

    KnownIsles.Isle HomeIsle => isles.Of(Chart.KeyOf(home.centre));

    void HearsOf(KnownIsles.Isle isle)
    {
        if (hears != null)
        {
            hears(isle);
            return;
        }
        if (shores.From(isle.key) is { } known && !walked.Contains(known.to)) return;
        if (isles.Next(isle, walked, AskBoat.Raft, SomebodyTold, SkyHour, TalkSettings.Default) is not { } next) return;
        shores.Hears(next);
        if (isles.Way(next, shores.Given(), true) is { thing: { } thing } way) shores.Lays(next, Array.IndexOf(HalfWay.Things, thing), way.at, way.turn);
    }

    const float SomebodyTold = 25f;

    void AtHome()
    {
        Opens();
        where = "home";
        ashoreAtHome = true;
        Notes(Kind.Does, $"ashore: {About(20f)} awake within 20 m, {About(110f)} in the village");
        Meets(Kind.Sees, "the dock, a village on stilts, people");
        Passes(4.0);
        if (Nearest(14f) >= 0) Talks(14f);
        if (toldOfTheMast) Mends();
        int idle = 0;
        while (!Over)
        {
            double was = played;
            if (lives != null)
            {
                lives();
                continue;
            }
            LaysTheHands();
            Goes(board);
            if (Meets(Kind.Sees, "the board with its tokens")) Passes(Reads);
            if (Hens()) continue;
            if (sleeps && Dark)
            {
                Goes(fire);
                LiesDown();
                continue;
            }
            if (ShoreJob() || HandJob() || Shops() || Mends() || Trip() || ToldShore() || Fishing()) continue;
            if (AsksRound()) idle = 0;
            else Strolls(idle++);
            if (played - was < 5.0) Passes(20.0);
        }
    }

    void LaysTheHands() => asks.hands.Lay(asks.day, Errands.Of(alive.Folk, asks.day, world, GameDay.Seconds, asks.NotFromAHand(), p => asks.hands.Of(p) is { state: not AskState.Offered }));

    static AskStep Wanted(Ask a) => a.steps[^1];

    TradeDone Do(TradeAct act, int place, string what)
    {
        Passes(2.0);
        return TradeRound.Do(asks, new TradeDeed(act, place, what, 0, 0, 0, 0), Ann, world);
    }

    bool ShoreJob()
    {
        var ask = asks.board.Find(a => Wanted(a).what == AskPlaces.CoconutGood && a.state == AskState.Offered && nuts.Count - taken >= Wanted(a).need);
        if (ask == null || !Do(TradeAct.Token, HomeSea.Home, ask.id).done) return false;
        int need = Wanted(ask).need, arms = 2 * players;
        Meets(Kind.Does, "a job from the board: coconuts");
        for (int left = need; left > 0 && !Over; left -= arms)
        {
            var far = nuts[Math.Min(taken + arms - 1, nuts.Count - 1)];
            taken += Math.Min(arms, left);
            Goes(Flat(far));
            Passes(2f * (Picks + (Dark ? SeesNutByNight : SeesNut)));
            Goes(board);
            Passes(Lays * 2f);
            for (int k = 0; k < Math.Min(arms, left); k++) asks.Give(AskPlaces.CoconutGood, world, world, Vector3.zero, 0f);
        }
        Paid(ask);
        return true;
    }

    void Paid(Ask ask)
    {
        if (ask.state != AskState.Done) return;
        bool first = asks.jobs == 0;
        var did = Do(ask.archetype == "hand" ? TradeAct.Hand : TradeAct.Token, HomeSea.Home, ask.id);
        Meets(Kind.Given, first ? "the first coins" : "coins again");
        if (did.handed != null)
        {
            asks.raft.Fit(RaftEarned.Mat);
            Meets(Kind.Given, "a woven mat for the raft");
        }
        if (first && !Dark) Talks(20f);
    }

    readonly HashSet<string> handed = new();

    bool HandJob()
    {
        var ask = asks.hands.all.Find(a => a.state == AskState.Offered && !handed.Contains(a.id) && Wanted(a).what is Errands.TorchGood && handed.Add(a.id));
        if (ask == null || HandAsks.PersonOf(ask) is not (>= 0 and var who)) return false;
        var n = alive.life.Now(alive.life.people[who], Seconds);
        if (!n.seen || TalkShown.MoodOf(n, false, false) == TalkMood.Asleep) return false;
        var asked = PlaceOf(who);
        Goes(asked);
        Passes(15.0);
        if (!Do(TradeAct.Hand, HomeSea.Home, ask.id).done) return false;
        Meets(Kind.Does, "a job out of somebody's own hand: a torch lit at the fire");
        Goes(fire);
        Passes(30.0);
        Goes(asked);
        asks.hands.Give(who, Wanted(ask).what, world, world);
        Paid(ask);
        return true;
    }

    int Purse => asks.Purse(Ann).coins;

    bool Shops()
    {
        var offer = asks.stall.ForSale().Where(o => o.good is HomeStall.Sail or RaftEarned.RackGood && o.coins <= Purse).OrderBy(o => o.coins).FirstOrDefault();
        if (offer.good == null) return false;
        Goes(stall);
        Meets(Kind.Sees, "the stall and what lies on it");
        Passes(10.0);
        if (!TradeRound.Do(asks, TradeDeed.Of(TradeAct.Buy, HomeSea.Home, offer, 0), Ann, world).done) return false;
        Meets(Kind.Given, "bought: the " + offer.good);
        if (RaftEarned.StepOf(offer.good) is >= 0 and var step) asks.raft.Fit(step);
        return true;
    }

    bool Mends()
    {
        if (masted) return false;
        Goes(mast);
        Meets(Kind.Sees, "a new mast in the sand by the dock");
        Passes(10.0);
        Goes(home.DockHead, Laden);
        Passes(Steps);
        masted = true;
        return Meets(Kind.Does, "the new mast stepped: she sails again");
    }

    bool Fishing()
    {
        var ask = asks.board.Find(a => Wanted(a).what == AskPlaces.FishGood && a.state == AskState.Offered);
        if (ask == null || !Do(TradeAct.Token, HomeSea.Home, ask.id).done) return false;
        Goes(home.DockHead);
        Meets(Kind.Does, "fishing from the raft");
        ashoreAtHome = false;
        where = "off home's reef";
        Passes(CastsOff);
        for (int k = 0; k < Wanted(ask).need && !Over; k++)
        {
            Passes(AFish / (players == 2 ? 1.6 : 1.0));
            Meets(Kind.Does, "a fish on the line");
        }
        Passes(CastsOff);
        ashoreAtHome = true;
        where = "home";
        Goes(board);
        for (int k = 0; k < Wanted(ask).need; k++) asks.Give(AskPlaces.FishGood, world - 60.0, world, Vector3.zero, 0f);
        Paid(ask);
        return true;
    }

    bool AsksRound() => (Nearest(60f) is >= 0) && listened++ < 6 && Talks(60f, 35.0);

    int listened;

    void LiesDown()
    {
        Notes(Kind.Waits, "everybody lies down till it is light");
        var seats = new SitTogether();
        while ((SkyHour > 18f || SkyHour < 5.5f) && !Over)
        {
            seats.Seats(players, players, 0, Tick);
            double to = seats.StepAshore(players, players, 0, 0, PassingTime.Why.None, Tick, PassingTime.FastestByDefault, world, PassingTime.NextLight(world, pace, (float)shift));
            Passes(Tick, Math.Max(1.0, (to - world) / Tick));
            if (seats.passing.Held) seats = new SitTogether();
        }
        Notes(Kind.Sees, "a new day");
    }

    void Strolls(int idle)
    {
        Goes(idle % 2 == 0 ? fire : stall);
        Notes(Kind.Waits, "nothing is asked, nobody is up: walking about");
        Passes(30.0);
    }

    bool Trip()
    {
        var far = asks.board.Where(a => a.state == AskState.Offered && (Parcels.Is(a) || Wanted(a).what is AskPlaces.FlaxGood or AskPlaces.ResinGood)).ToList();
        if (far.Count == 0 || waits && Dark) return false;
        far.RemoveAll(a => !Do(TradeAct.Token, HomeSea.Home, a.id).done);
        if (far.Count == 0) return false;
        round.Tells(-1, 0, TalkKind.First);
        Passes(12.0);
        Meets(Kind.Does, $"a job over the water: {string.Join(", ", far.Select(a => $"{Wanted(a).need} {Wanted(a).what}"))}");
        if (far.Exists(Parcels.Is)) Meets(Kind.Given, "a parcel for somebody on another island");
        int place = far.Exists(Parcels.Is) ? AskPlaces.Near : places.Where(p => p.key != HomeSea.Home && p.goods.Contains(Wanted(far[0]).what)).OrderBy(p => World.Distance(p.at, home.DockHead)).First().key;
        var to = places.Find(p => p.key == place).at;
        var isle = isles.Nearest(places.Find(p => p.key == place).at, InSight);
        bool towards = shores.From(HomeIsle.key) is { } told && told.to == isle.key;
        Notes(Kind.Waits, $"it lies {World.Distance(home.DockHead, isle.centre) / 1000f:0.0} km off at {Bearing(home.DockHead, isle.centre):0} degrees; {(towards ? "that is the way they were told" : shores.From(HomeIsle.key) is { } other ? $"they were told of {Bearing(home.DockHead, other.toward):0} degrees" : "nobody told them a way")}");
        Goes(home.DockHead);
        Passes(CastsOff);
        Crosses(home.DockHead, places.Find(p => p.key == place).at, isle, "the other island comes up");
        if (Over) return true;
        walked.Add(isle.key);
        HearsOf(HomeIsle);
        HearsOf(isle);
        asks.shore.Been(place);
        if (place == AskPlaces.Near) AtTheNearVillage(far);
        else
        {
            where = "another shore";
            Meets(Kind.Sees, $"a shore with nobody on it: {isle.biome}");
            foreach (var a in far) Gathers(Wanted(a));
        }
        if (sleeps && Dark) LiesDown();
        Passes(CastsOff);
        Crosses(places.Find(p => p.key == place).at, home.DockHead, HomeIsle, "home comes up");
        if (Over) return true;
        ashoreAtHome = true;
        where = "home";
        at = home.DockHead;
        Goes(board);
        foreach (var a in far.Where(a => a.state == AskState.Taken))
            for (int k = 0; k < Wanted(a).need; k++) asks.Give(Wanted(a).what, world, world, Vector3.zero, 0f);
        foreach (var a in far) Paid(a);
        if (asks.HomesAsks.ParcelComing(world) is { } back)
        {
            asks.Give(Parcels.Good, world, world, Vector3.zero, 0f);
            Paid(back);
            Meets(Kind.Friend, "a parcel brought home to whoever it is for");
        }
        return true;
    }

    bool ToldShore()
    {
        if (waits && Dark || !toldAWay || shores.From(HomeIsle.key) is not { } told || walked.Contains(told.to)) return false;
        var isle = isles.Of(told.to);
        Meets(Kind.Does, $"off to a shore somebody knows: {told.sign}, {World.Distance(home.DockHead, isle.centre) / 1000f:0.0} km");
        Goes(home.DockHead);
        Passes(CastsOff);
        Crosses(home.DockHead, isle.centre, isle, "the shore they were told of comes up");
        if (Over) return true;
        walked.Add(isle.key);
        HearsOf(HomeIsle);
        HearsOf(isle);
        where = "a shore somebody knows";
        Meets(Kind.Sees, $"ashore on it: {isle.biome}");
        Passes(LooksAbout);
        Crosses(isle.centre, home.DockHead, HomeIsle, "home comes up");
        if (Over) return true;
        ashoreAtHome = true;
        where = "home";
        at = home.DockHead;
        return true;
    }

    bool toldAWay;

    static float Bearing(Vector2 from, Vector2 to) => IslandPlan.BearingOf(World.Offset(from, to));

    public readonly record struct Sailing(Vector2 from, Vector2 to, double played, bool sits, Passage.Sailed sailed, List<Passage.Moment> way, long isle, ThingMet thing);

    public AskBoat sailsBy = AskBoat.Raft;

    public readonly List<Sailing> sailings = new();

    public KnownIsles Isles => isles;

    public PlayedSea Sea => sea;

    void Crosses(Vector2 from, Vector2 to, KnownIsles.Isle isle, string sight)
    {
        ashoreAtHome = false;
        where = "at sea";
        Meets(Kind.Does, "out on the open sea");
        var way = new List<Passage.Moment>();
        var s = sea.Sail(new[] { from, to }, sailsBy, world, pace, way.Add);
        if (sails != null) sails(from, to, way, sits, () => Sailed(from, to, isle, sight, s, way));
        else Sailed(from, to, isle, sight, s, way);
    }

    Action<Vector2, Vector2, List<Passage.Moment>, bool, Action> sails;
    Action<double, double, double> onTheWay;

    void Sailed(Vector2 from, Vector2 to, KnownIsles.Isle isle, string sight, Passage.Sailed s, List<Passage.Moment> way)
    {
        double real = (sits ? s.hurriedMinutes : s.plainMinutes) * 60.0, times = s.worldSeconds / real, metres = World.Distance(from, to), sights = Math.Max(0.0, 1.0 - InSight / metres), gone = 0.0;
        Notes(Kind.Does, $"{metres / 1000.0:0.0} km: {s.plainMinutes:0} min on one's feet, {s.hurriedMinutes:0} if everybody sits");
        void On(double share)
        {
            if (onTheWay == null) Passes(real * Math.Max(0.0, share - gone), times);
            else
                for (double at = gone; at < share && !Over; at += 1.0 / real)
                {
                    onTheWay(at, 1.0, times);
                    Passes(Math.Min(1.0, (share - at) * real), times);
                }
            gone = Math.Max(gone, share);
        }
        var thing = shores.Told.Where(t => t.to == isle.key && t.thing >= 0).Select(t => shores.Thing(t.thing)).FirstOrDefault(m => m is { stage: ThingMet.Lies });
        sailings.Add(new Sailing(from, to, played, sits, s, way, isle.key, thing));
        if (sights < 0.5) On(sights);
        if (sights < 0.5) Meets(Kind.Sees, sight);
        On(0.5);
        if (thing != null && !Over)
        {
            shores.Comes(thing, ThingMet.Met);
            Meets(Kind.Sees, $"half way: {HalfWay.Things[thing.thing]}");
            Passes(90.0);
        }
        On(1.0);
    }

    void Gathers(AskStep what)
    {
        Meets(Kind.Does, "gathering " + what.what);
        Passes(120.0 + what.need * 14.0 / players);
    }

    void AtTheNearVillage(List<Ask> brought)
    {
        where = "the near village";
        Meets(Kind.Sees, "another village: somebody walks down to the landing");
        Passes(60.0);
        asks.OpenNear();
        asks.Advance(world);
        foreach (var a in brought.Where(Parcels.Is))
        {
            asks.AsksOf(AskPlaces.Near).Give(Parcels.Good, world, world, Vector3.zero, 0f);
            Passes(10.0);
            Do(TradeAct.Token, AskPlaces.Near, a.id);
            Meets(Kind.Friend, "the parcel in the hands of whoever it is for");
        }
        Passes(Reads);
        Meets(Kind.Sees, "their board, their stall");
        var back = asks.AsksOf(AskPlaces.Near).board.Find(a => a.state == AskState.Offered && Parcels.Is(a));
        if (back != null && Do(TradeAct.Token, AskPlaces.Near, back.id).done) Meets(Kind.Given, "a parcel for somebody at home");
        foreach (var a in brought.Where(a => !Parcels.Is(a))) Gathers(Wanted(a));
        atTheVillage?.Invoke();
    }
}
