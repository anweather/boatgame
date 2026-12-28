// The whole story played through without Unity, from the morning on the wreck cay to the last evening at the new home (docs/design/studies/the-whole-voyage.md): one crew, alone or two, at an ordinary pace or a slow one, on the game's own rules and nothing else: the board, the hands and the stall (CrewAsks), the shores somebody knows and what lies half way (KnownIsles, KnownShores), the wright's bench (SlipPay), the old song (SongKeeping), the great storm (RuiningStorm, StormOverHome), the crossing and the landing (WholeWay) and the village that rises (VillageRising, NewHomeAlive). What is the program's own is only what the crew chooses and how long its hands and feet take. It saves and loads at every border and once inside each chapter (SaveGame, by the game's own text), has a friend join late in each and hear what the others are told, and writes what broke into the book (VoyageBook). This file: the crew, its clock, the first four chapters.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class TheVoyage
{
    public const string Beach = "The morning on the beach", Village = "The village and its asks", Shores = "A shore somebody knows", Slip = "The ship on the slip", Song = "The song in pieces", Door = "The Evening Door", Storm = "The great storm", Aboard = "Everybody aboard", Landing = "They land", Home = "The new home";
    public static readonly string[] All = { Beach, Village, Shores, Slip, Song, Door, Storm, Aboard, Landing, Home };

    public const double Day = GameDay.Seconds;
    const string Ann = "ann", Bo = "bo";
    const float ACoconut = 10f, AFish = 360f, AFlax = 12f, AResin = 15f, ATorch = 45f, Reads = 30f, Lays = 6f, ToTheBoard = 45f, CastsOff = 60f, Lands = 60f, RestTimes = 4f, SitStep = 0.5f, SitsDown = 5f, HeavesUp = 12f, SetsOff = 10f, SteersBy = 2.5f, Unsure = 20f;

    public readonly int seed, players;
    public readonly bool slow;
    public readonly VoyageBook book = new();
    readonly VoyageSea sea;
    readonly HomeSea board;
    readonly ShipCity city;
    readonly KnownIsles.Isle cityIsle, homeIsle;
    readonly HashSet<long> walked = new();
    readonly List<SongCity> cities;
    CrewAsks asks;
    KnownShores shores = new();
    ShipStory ship = new();
    SlipPay pay;
    AskBoat boat = AskBoat.Raft;
    double now, played;
    Vector2 at;
    bool toldOfTheYard;

    public PaceSettings pace;

    float Slowly => slow ? 1.7f : 1f;

    float Seated => slow ? 0.55f : 0.9f;

    public double Played => played;

    public string Crew => $"{(players == 1 ? "a crew alone" : "a crew of two")}, {(slow ? "slow" : "ordinary")}";

    public TheVoyage(int seed, int players, bool slow, PeopleFiles files, CitiesAside aside = CitiesAside.None, bool far = false)
    {
        (this.seed, this.players, this.slow, this.files, this.aside) = (seed, players, slow, files, aside);
        pace = InPlay();
        sea = new VoyageSea(seed, pace);
        board = HomeSea.Of(AskPlaces.Of(seed, p => Flax.Stands(p).Count > 0));
        cities = SongCities.Of(seed);
        homeIsle = sea.isles.Of(Chart.KeyOf(IslandPlan.Home(seed).centre));
        foreach (var c in cities)
        {
            var offer = CityKinds.Yard(CityKinds.Find(c.kind));
            var isle = sea.isles.isles.Find(i => i.placed != null && i.placed.key == c.place);
            if (isle == null || !offer.Offers(YardWork.Order)) continue;
            (city, cityIsle) = (new ShipCity(c.place, isle.placed.recipe.biome.goods, isle.placed.recipe.biome.fish, offer, isle.centre), isle);
            break;
        }
        if (aside != CitiesAside.None) places = ThreeCitiesPlaced.Of(seed, far);
        Begin(null);
    }

    static PaceSettings InPlay()
    {
        var p = PaceSettings.Default;
        p[StormsAtHome.On] = 1f;
        p[SunPace.Slow] = SlowSun.Asked;
        return p;
    }

    void Begin(string text)
    {
        var read = AsksSaved.Parse(text, seed, board, out asks, null, city);
        if (read is not (AsksSaved.Read.Read or AsksSaved.Read.Empty)) book.Wrong(played, $"the asks would not read: {read}");
        asks.givesTheRaft = true;
        pay = new SlipPay(asks);
    }

    float Hour => sea.HourAt(now);

    void Pass(double seconds, string what, bool chosen = true, double times = 1.0)
    {
        while (seconds > 1e-6)
        {
            double step = Math.Min(seconds, 20.0);
            seconds -= step;
            now += step;
            played += step / times;
            asks.Advance(now);
            if (boat != AskBoat.Ship) LayTheHands();
            book.Did(played, step / times, what, chosen);
            Ticks();
        }
    }

    void Hands(double seconds, string what) => Pass(seconds * Slowly, what);

    void Rests(double seconds, string what)
    {
        double until = now + seconds, looks = now;
        var seats = new SitTogether();
        while (now < until)
        {
            seats.Seats(players, players, 0, SitStep);
            bool looksNow = now >= looks;
            if (looksNow) looks = now + PassingTime.LooksEvery;
            var stops = looksNow && PassingTime.StormSigns(seed, at, now, pace, 0f) ? PassingTime.Why.Sign : PassingTime.Why.None;
            double to = seats.StepAshore(players, players, Hour is >= 21f or < 5.5f ? players : 0, 0, stops, SitStep, PassingTime.FastestByDefault, now, Math.Min(until, PassingTime.NextLight(now, pace, 0f)));
            double step = Math.Max(to - now, Math.Min(SitStep, until - now));
            Pass(step, what, false, 1.0 + (Math.Max(1.0, step / SitStep) - 1.0) * Seated);
            if (!seats.passing.Held) continue;
            Pass(SitsDown, "getting up to look about");
            seats = new SitTogether();
        }
    }

    double Next(float hour)
    {
        double when = now;
        for (int k = 0; k < 4000 && (sea.HourAt(when) - hour + 24f) % 24f > 0.2f; k++) when += 5.0;
        return when;
    }

    void UntilHour(float hour, string what) => Rests(Next(hour) - now, what);

    void Shelters()
    {
        if (!sea.StormOver(at, now)) return;
        book.Met(played, "a storm over home, and the crew sits it out in the sail house");
        while (sea.StormOver(at, now)) Rests(VoyageSea.StormWaits, "sitting out a storm at home");
    }

    partial void Ticks();

    void Sails(Vector2 to, float landAt, string where, Func<float, bool> passes = null)
    {
        var way = World.Offset(at, to);
        float metres = Mathf.Max(0f, way.magnitude - landAt), gone = 0f;
        var from = at;
        double castsOff = now;
        var near = sea.Along(at, way);
        bool stormed = false, sure = true;
        double knewAt = now;
        float astray = 0f;
        while (gone < metres)
        {
            if (!stormed && sea.StormOver(at, now))
            {
                stormed = true;
                book.Met(played, "a storm overhead");
            }
            bool over = stormed && sea.StormOver(at, now);
            if (over && boat != AskBoat.Ship)
            {
                Pass(VoyageSea.StormWaits, "riding out a storm", false);
                continue;
            }
            stormed &= over;
            var (speed, _) = sea.Speed(boat, at, way.normalized, now);
            if (over) speed = Mathf.Max(speed * InAGale, 1.5f);
            if (speed < 0.3f)
            {
                Pass(60.0, "holding on in a gale");
                continue;
            }
            float shore = sea.Shore(at, near);
            double times = 1.0 + (Hurry.TopFor(shore, float.PositiveInfinity, speed) - 1.0) * Seated;
            double step = Math.Min(30.0, (metres - gone) / speed + 0.01);
            gone += (float)(speed * step);
            at = World.Wrap(from + way.normalized * Mathf.Min(gone, metres));
            Pass(step, $"sailing to {where}", true, times);
            Sights(near);
            if (boat == AskBoat.Ship)
            {
                if (KnownInView(near)) knewAt = now;
                else if (now - knewAt > Unsure) astray += (float)(speed * step) * Mathf.Tan(SteersBy * Mathf.Deg2Rad);
                bool knows = now - knewAt <= Unsure;
                if (knows != sure) book.Met(played, knows ? "land they know: the chart has its arrow again" : "no land they know in sight, and no arrow on the chart");
                sure = knows;
            }
            passes?.Invoke(gone / metres);
        }
        if (astray > 0f) Pass(astray / sea.Speed(boat, at, way.normalized, now).metres, "looking for the island after a way with no arrow");
        NightsAtSea(castsOff, now);
    }

    const float InAGale = 0.5f;

    bool KnownInView(List<KnownIsles.Isle> near)
    {
        foreach (var i in near)
            if ((sighted.Contains(i.key) || walked.Contains(i.key)) && i.placed != null && KnownIsles.FromShore(i, at) < InViewFrom(i, 20f)) return true;
        return false;
    }

    static float InViewFrom(KnownIsles.Isle i, float eye)
    {
        var s = ChartSettings.Default;
        return Mathf.Min(Mathf.Sqrt(2f * s.curveRadius * eye) + Mathf.Sqrt(2f * s.curveRadius * (i.placed.recipe.peak + s.trees)), 2f * i.half / s.narrowestNoticed);
    }

    readonly HashSet<long> sighted = new();

    void Sights(List<KnownIsles.Isle> near)
    {
        float eye = boat == AskBoat.Ship ? 20f : 2.5f;
        foreach (var i in near)
        {
            if (sighted.Contains(i.key) || i.placed == null) continue;
            if (KnownIsles.FromShore(i, at) > Mathf.Min(InViewFrom(i, eye), SeesNoFarther) || Hour is < 5.5f or > 19f) continue;
            sighted.Add(i.key);
            book.Met(played, $"a new island comes up: {i.biome}");
        }
    }

    const float SeesNoFarther = 12000f;

    void Lies(KnownIsles.Isle isle, string where)
    {
        if (boat != AskBoat.Ship && NearestTo(at) != homeIsle) Hands(SetsOff / players, "taking the raft down the sand");
        var told = shores.Told.FirstOrDefault(t => t.to == isle.key && t.from == Chart.KeyOf(NearestTo(at)?.centre ?? at));
        var thing = told != null && told.thing >= 0 ? shores.Thing(told.thing) : null;
        Sails(isle.centre, isle.half, where, share =>
        {
            if (thing is not { stage: ThingMet.Lies } || share < 0.5f) return false;
            shores.Comes(thing, ThingMet.Met);
            book.Met(played, $"half way: {HalfWay.Things[thing.thing]}");
            Hands(90.0, "half way, looking at what lies there");
            if (HalfWay.Things[thing.thing] is not (HalfWay.Whale or HalfWay.Seals)) shores.Comes(thing, ThingMet.Used);
            return true;
        });
        Pass(Lands, "landing");
        if (boat != AskBoat.Ship && isle != homeIsle) Hands(HeavesUp / players, "heaving the raft up the sand, so that no tide takes her");
        bool first = walked.Add(isle.key);
        if (first) book.Met(played, $"first ashore on {where}");
        asks.raft.Landed(PlaceOf(isle), Hour is > 18f or < 6f);
        HearsOfAShore(isle);
    }

    KnownIsles.Isle NearestTo(Vector2 p) => sea.isles.Nearest(p, 900f);

    int PlaceOf(KnownIsles.Isle isle) => isle == homeIsle ? HomeSea.Home : isle.placed?.key ?? (int)(isle.key % 1000003);

    void HearsOfAShore(KnownIsles.Isle isle)
    {
        var known = shores.From(isle.key);
        if (known != null && !walked.Contains(known.to)) return;
        if (sea.isles.Next(isle, walked, boat, boat == AskBoat.Ship ? 60f : 25f, Hour, TalkSettings.Default) is not { } told) return;
        shores.Hears(told);
        var (thing, where, turn) = sea.isles.Way(told, shores.Given(), true);
        if (thing != null) shores.Lays(told, Array.IndexOf(HalfWay.Things, thing), where, turn);
        if (!sea.isles.Lived(isle)) return;
        book.Says(played, "somebody who lives there", Name(isle), KnownHere.Words(TaleWords.Home, told));
        book.Met(played, $"told of a shore: {told.sign}");
        Hands(40.0, "listening to somebody");
    }

    string Name(KnownIsles.Isle isle) => isle == homeIsle ? "home" : cities.Exists(c => c.place == isle.placed?.key) ? cities.Find(c => c.place == isle.placed.key).name : isle.byHand ? "a near island" : "a " + isle.biome + " island";

    public void Play()
    {
        TheMorning();
        TheVillage();
        TheShores();
        TheSlip();
        TheSong();
        TheDoor();
        TheStorm();
        TheCrossing();
        TheNewHome();
        book.Ends(played, now);
    }

    void Opens(string chapter, string doing)
    {
        if (book.Now != null) Saves("at the border");
        book.Chapter(chapter, played, now);
        book.Now.doing = doing;
    }

    void Inside()
    {
        Saves("inside");
        Joins();
    }

    void TheMorning()
    {
        Opens(Beach, "waking on the wreck cay, laying the raft out of what washed up, crossing to the smoke");
        var cay = IslandPlan.Wreck(seed);
        at = cay.centre;
        walked.Add(Chart.KeyOf(cay.centre));
        book.Met(played, "waking on the sand of a small cay with the wreck in the shallows");
        Hands(240.0, "looking round the cay");
        book.Met(played, "a thin smoke over the next island");
        Hands((players == 1 ? 14 : 8) * 60.0, "gathering planks and laying the raft");
        book.Met(played, "the raft floats");
        Hands(180.0, "stepping the mast");
        Inside();
        Sails(IslandPlan.Home(seed).DockHead, 0f, "the smoke");
        walked.Add(homeIsle.key);
        Pass(Lands, "landing");
        book.Met(played, "the dock, and the first people");
    }

    void TheVillage()
    {
        Opens(Village, "doing what the board and the people ask, buying the raft's first things");
        asks.Advance(now);
        LayTheHands();
        if (asks.Hanging().Count == 0) book.Wrong(played, "the board is bare on the first day");
        int guard = 0;
        while ((asks.jobs < 4 || !asks.raft.Has(RaftEarned.Rack)) && guard++ < 12)
        {
            EarnsADay();
            Shops();
            if (guard == 1) Inside();
        }
        if (!asks.raft.Has(RaftEarned.Rack)) book.Wrong(played, "no rack for the raft after twelve days of jobs");
        HearsOfTheYard();
        HearsOfAShore(homeIsle);
    }

    void HearsOfTheYard()
    {
        if (toldOfTheYard || boat == AskBoat.Ship) return;
        string words = YardTold.Words(city, city == null ? null : cities.Find(c => c.place == city.place).name, asks);
        if (words == null) return;
        toldOfTheYard = true;
        book.Says(played, "somebody at home", "home", words);
        book.Met(played, "told where a ship is built");
    }

    void LayTheHands()
    {
        if (asks.hands.day >= asks.day || !VillageIsHome) return;
        var wanted = new HashSet<string>(asks.Hanging().SelectMany(a => a.steps).Select(s => s.what));
        asks.hands.Lay(asks.day, Errands.Of(Folk, asks.day, now, asks.pace.DaySeconds, wanted, p => asks.hands.Of(p) is { state: not AskState.Offered }));
    }

    string Purse => players == 2 && asks.jobs % 2 == 1 ? Bo : Ann;

    int Coins => asks.Purse(Ann).coins + asks.Purse(Bo).coins;

    bool Gets(string good, int count, double until, out double gotAt)
    {
        gotAt = now;
        switch (good)
        {
            case AskPlaces.CoconutGood:
                Hands(ToTheBoard + count * ACoconut, "gathering coconuts");
                break;
            case Errands.TorchGood:
                Hands(ATorch * count, "making a torch at the fire");
                break;
            case AskPlaces.FishGood:
                Shelters();
                Hands(CastsOff, "pushing off to fish");
                for (int k = 0; k < count; k++)
                {
                    Hands(AFish / (players == 2 ? 1.6f : 1f), "fishing off the reef");
                    book.Met(played, "a fish on the line");
                }
                Hands(CastsOff, "coming in with the fish");
                gotAt = now - 120.0;
                break;
            default:
                if (!Fetches(good, count, until)) return false;
                gotAt = now - 60.0;
                break;
        }
        return now <= until;
    }

    bool Fetches(string good, int count, double until)
    {
        var from = board.Places.Where(p => p.key != HomeSea.Home && p.goods.Contains(good)).OrderBy(p => World.Distance(p.at, homeIsle.centre)).ToList();
        if (from.Count == 0) return false;
        var isle = NearestTo(from[0].at);
        if (isle == null)
        {
            book.Wrong(played, $"{good} is said to grow where there is no island");
            return false;
        }
        if (now + 2.0 * World.Distance(from[0].at, homeIsle.centre) / 2.0 > until) return false;
        Lies(isle, "the island of the " + good);
        Hands(120.0 + count * (good == AskPlaces.ResinGood ? AResin : AFlax), "gathering " + good);
        Lies(homeIsle, "home");
        return true;
    }

    bool CanBeHad(string good) => good is AskPlaces.CoconutGood or AskPlaces.FishGood or Errands.TorchGood || board.Places.Any(p => p.key != HomeSea.Home && p.goods.Contains(good));

    void EarnsADay()
    {
        Shelters();
        int day = asks.day;
        Hands(ToTheBoard + Reads, "reading the board");
        foreach (var ask in asks.Hanging().Where(a => a.state == AskState.Offered).ToList())
        {
            var step = ask.steps[^1];
            if (!CanBeHad(step.what))
            {
                book.Wrong(played, $"{ask.words} can never be done: nobody can get {step.what}");
                continue;
            }
            if (!asks.board.Contains(ask) || !asks.Take(ask, Purse, now)) continue;
            Hands(Lays, "taking a token");
            if (!Gets(step.what, step.need - step.done, ask.until, out double gotAt) || Enumerable.Range(0, step.need - step.done).Count(_ => asks.Give(step.what, gotAt, now, Vector3.zero, 0f)) == 0)
            {
                asks.GiveUp(ask);
                continue;
            }
            Hands(ToTheBoard + Lays, "laying it on the mat");
            int paid = asks.Collect(ask, Purse);
            if (paid < 0) book.Wrong(played, $"{ask.words} was done and not paid");
            else book.Met(played, $"paid {paid} for {step.need} {step.what}");
        }
        foreach (var job in asks.hands.all.Where(a => a.state == AskState.Offered).ToList())
        {
            var step = job.steps[^1];
            int person = HandAsks.PersonOf(job);
            if (!CanBeHad(step.what)) continue;
            if (!VillageIsHome) book.Wrong(played, $"{job.by} asks from their own hand and is not there");
            book.Says(played, job.by, "home", job.words);
            if (!asks.hands.Take(job, Purse, now) || !Gets(step.what, step.need, job.until, out double gotAt)) continue;
            for (int k = 0; k < step.need; k++) asks.hands.Give(person, step.what, gotAt, now);
            if (asks.hands.Pay(job, Purse) > 0) book.Met(played, $"{job.by} pays from their own purse");
        }
        SellsAtHome();
        HearsOfTheYard();
        if (asks.day > day) return;
        double left = (day + 1) * Day + 5.0 - now;
        if (left > 5.0 * 60.0 && !slow)
        {
            Gets(AskPlaces.FishGood, 2, double.PositiveInfinity, out _);
            Sell(asks.stall, AskPlaces.FishGood, 2);
            left = (day + 1) * Day + 5.0 - now;
        }
        if (left > 0.0) Rests(left, "sitting by the fire till the board is laid again");
    }

    int things = 1;

    void SellsAtHome()
    {
        Sell(asks.stall, AskPlaces.CoconutGood, 3);
    }

    void Sell(IStall stall, string good, int count)
    {
        for (int k = 0; k < count; k++) stall.Mat.Lay(things++, good, now - 60.0);
        foreach (var answer in stall.Answers(now).ToList())
            if (answer.good == good) stall.Sell(answer, Purse, now);
        stall.Mat.Clear();
        Hands(Lays * count + 20f, "selling at the stall");
    }

    void Shops()
    {
        foreach (string wanted in new[] { RaftEarned.RackGood, RaftEarned.ShelterGood })
        {
            var offer = asks.stall.ForSale().Find(o => o.good == wanted);
            string purse = asks.Purse(Ann).coins >= asks.Purse(Bo).coins ? Ann : Bo;
            if (offer.good == null || Coins < offer.coins) continue;
            asks.Purse(purse == Ann ? Bo : Ann).MoveCoins(asks.Purse(purse), asks.Purse(purse == Ann ? Bo : Ann).coins);
            if (offer.with != null)
            {
                if (!CanBeHad(offer.with) || !Fetches(offer.with, offer.withCount, double.PositiveInfinity)) continue;
                for (int k = 0; k < offer.withCount; k++) asks.stall.Mat.Lay(things++, offer.with, now);
                offer = asks.stall.ForSale().Find(o => o.good == wanted);
            }
            if (!asks.stall.Buy(offer, purse)) continue;
            asks.raft.Fit(RaftEarned.StepOf(wanted));
            book.Met(played, $"the raft has a {wanted}");
        }
    }

    void TheShores()
    {
        Opens(Shores, "sailing the raft to the shores people tell of, and home again for coins");
        for (int k = 0; k < (slow ? 2 : 3); k++)
        {
            HearsOfAShore(homeIsle);
            for (int leg = 0; leg < 2; leg++)
            {
                var here = NearestTo(at) ?? homeIsle;
                if (shores.From(here.key) is not { } told || walked.Contains(told.to) || sea.isles.Of(told.to) is not { } next || World.Distance(next.centre, homeIsle.centre) > 25000f) break;
                Lies(next, Name(next));
                Hands(480.0, "walking the new island to its view");
                book.Met(played, $"the view from {Name(next)}");
                if (k == 0 && leg == 0) Inside();
            }
            Lies(homeIsle, "home");
            EarnsADay();
            Shops();
        }
    }

    void TheSlip()
    {
        Opens(Slip, "earning the price of her pieces, carrying it to the wright, watching her grow");
        if (city == null)
        {
            book.Wrong(played, "no great city builds ships in this world");
            return;
        }
        if (!toldOfTheYard) book.Wrong(played, "nobody has told the crew where a ship is built");
        int trips = 0, guard = 0;
        while (asks.yard.Left > 0 && guard++ < 90)
        {
            int next = asks.Quote(Ann).Total + asks.yard.owed, rest = asks.yard.Quote(asks.economy, city.place, asks.journal, null, asks.yard.Left).Total;
            if (Coins < Math.Min(rest, Math.Max(next, trips == 0 ? 420 : 560)))
            {
                if (NearestTo(at) != homeIsle) ByAToldShore();
                EarnsADay();
                continue;
            }
            trips++;
            LadesForTheHollow();
            Lies(cityIsle, Name(cityIsle));
            if (trips == 1) book.Met(played, "the wright's bench and her five tallies");
            while (asks.yard.Left > 0 && PaysAPiece()) { }
            if (trips == 1) Inside();
        }
        if (asks.yard.Left > 0)
        {
            book.Wrong(played, $"{asks.yard.Left} of her five pieces unpaid after {guard} tries, {Coins} coins in hand, home's chest {asks.Home.chest.coins}");
            return;
        }
        Rests(Math.Max(0.0, asks.yard.ReadyAt - now), "watching her finished on the slip");
        if (!asks.yard.Launch(city.place, now) || !ship.Launch(now, Vector3.zero, 0f)) book.Wrong(played, "she would not be launched");
        Pass(SlipLaunch.Lasts, "knocking the props out");
        boat = AskBoat.Ship;
        book.Met(played, "she goes down the slip and floats");
    }

    const float WorthTheWay = 1.6f;

    void ByAToldShore()
    {
        var here = NearestTo(at);
        if (PeakLiesOnTheWay) Peak();
        else if (here != null && shores.From(here.key) is { } told && !walked.Contains(told.to) && sea.isles.Of(told.to) is { } next && World.Distance(at, next.centre) + World.Distance(next.centre, homeIsle.centre) < WorthTheWay * World.Distance(at, homeIsle.centre))
        {
            Lies(next, Name(next));
            Hands(480.0, "walking the new island to its view");
            book.Met(played, $"the view from {Name(next)}");
        }
        else TheHollowByTheWay();
        Lies(homeIsle, "home");
    }

    bool PaysAPiece()
    {
        int standing = asks.yard.paidAt.Count, price = pay.Price;
        if (Coins < price)
        {
            pay.GiveBack();
            return false;
        }
        foreach (string who in new[] { Ann, Bo })
        {
            int coins = Math.Min(asks.Purse(who).coins, pay.Price - pay.Laid);
            if (coins <= 0) continue;
            var said = pay.Lay(who, coins, now);
            Hands(12.0, "laying coins on the bench");
            if (said is SlipPay.Answer.StandingLow or SlipPay.Answer.Refused)
            {
                book.Wrong(played, $"the wright will not take the price of {asks.yard.Next.name}: {said}, {asks.yard.Stands(asks.journal)} of {asks.yard.Next.standing} standing");
                pay.GiveBack();
                return false;
            }
        }
        double cut = now + SlipPay.Takes + SlipPay.Cuts + 0.1;
        Pass(cut - now, "watching her cut the tally");
        if (pay.Step(now) != SlipPay.Answer.Cut || asks.yard.paidAt.Count != standing + 1)
        {
            book.Wrong(played, "coins on the bench and no piece begun");
            return false;
        }
        book.Met(played, $"paid for {asks.yard.pieces[standing].name}");
        Rests(Math.Max(0.0, asks.yard.DoneAt(standing) - now), "watching the yard at work");
        book.Met(played, asks.yard.pieces[standing].seen);
        return true;
    }
}
