// The crew of the two studies before, played on from the evening its ship is ordered until the lamp is lit at the Evening Door or thirty evenings are gone (EveningCrew's fourth part, in the places WayToTheShip leaves open once the ship is hers): the whole world round it, the ship's own speed and lookout, and what it does by the rules as built, asks and trade and the village's works and the next smoke; then what a tried rule adds (AfterRules): a next city named, a part bought and worn, a line heard or a singer brought home, the things a new home needs, the storm at home, and the last voyage with everyone aboard.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class EveningCrew
{
    public const int LastEvening = 30;
    const float NestEye = 20f, WovenNestTimes = 1.6f, WoolSailsTimes = 1.1f, InAGaleTimes = 0.5f, DoorRound = 8000f;
    const double ShipsPassage = 24 * 3600.0, SongMinutes = 4.0, SignsMinutes = 60.0, StormMinutes = 22.0, MorningMinutes = 12.0, LookAtTheDoor = 12.0;
    const double HouseholdMinutes = 3.0, SavedThingMinutes = 2.0, BoatloadMinutes = 6.0;
    const double RichShare = 0.25, RichGreedyShare = 0.6, StaysForAPart = 60.0;
    const int RichFrom = 600, WorkGoodsCost = 60;
    const int Households = 8, SavedThings = 8, Boatloads = 4, WholeSong = 4, EndLine = 0, StoneLine = 1, SailLine = 2, HomeLine = 3;

    AfterRules after;
    AfterTold second;
    AfterEvening tonight;
    WholeWorld whole;
    readonly HashSet<int> pointed = new(), citiesSeen = new(), lines = new(), aboard = new();
    readonly HashSet<string> worn = new(), met = new();
    readonly Dictionary<int, int[]> keeps = new();
    double lastPull = double.NegativeInfinity, waterWas, kmWas;
    int jobsWas, homeJobsWas;
    bool ruined, doorSeen, lastVoyage, elderSang;
    int elderKnows = -1;
    double cityAt = double.NegativeInfinity;

    static int SignFrom(Temper t) => t.name == "careful" ? 60 : t.name == "greedy" ? 90 : 20;

    static float ShipsFar(Temper t) => t.name == "careful" ? 40f : t.name == "greedy" ? 80f : 130f;

    static Temper WithAShip(Temper t) => new() { name = t.name, mostAsks = t.mostAsks, floatCoins = t.floatCoins * 2, novelty = t.novelty, slack = t.slack, farKm = ShipsFar(t), leastRate = t.leastRate, heedsSigns = t.heedsSigns && t.name == "careful", trades = t.trades, works = true, climbs = t.climbs };

    public AfterTold PlayToTheDoor(WholeWorld whole, WayRules way, AfterRules after, EveningWeather farWeather)
    {
        this.whole = whole;
        var first = PlayToTheShip(way);
        second = new AfterTold { seed = e.seed, crew = temper.name, players = players };
        if (!first.Ordered) return second;
        this.after = after;
        this.way = null;
        weather = farWeather;
        temper = WithAShip(temper);
        Widen();
        finished = false;
        carriesAll = true;
        mostPassage = ShipsPassage;
        e.length = LastEvening * Evening.Length;
        chest.MoveCoins(purse, chest.coins);
        citiesSeen.Add(City);
        long coins = Coins;
        foreach (var i in sea.visited) Firsts(i);
        foreach (var k in done) met.Add("job " + k);
        met.Add("weather a storm");
        met.Add("weather a night at sea");
        Pass(Math.Max(1.0, yard.ReadyAt - now), Ashore.RestTimes, "waiting");
        yard.Launch(City, now);
        boat = AskBoat.Ship;
        second.launched = played;
        Opens();
        New("boat", "the ship");
        First("ship", "she is launched");
        for (int guard = 0; !Over && guard < 40000; guard++)
        {
            double was = now;
            Call();
            if (Over) break;
            Onward();
            if (now <= was) Pass(Step, 1.0, "waiting");
        }
        Closes();
        second.end = played;
        second.log.AddRange(e.log.Where(l => l.played >= second.launched).Select(l => (l.played, l.text)));
        if (Coins != coins) throw new InvalidOperationException($"seed {e.seed}: {coins} coins when she was ordered, {Coins} at the end");
        return second;
    }

    public List<AfterEvening> RaftsEvenings(WayRules way)
    {
        var first = PlayToTheShip(way);
        var evenings = new List<AfterEvening>();
        var kinds = new HashSet<string>();
        for (double from = 0.0; from < first.End - 1.0; from += Evening.Length)
        {
            var n = new AfterEvening { from = from, to = Math.Min(from + Evening.Length, first.End), cities = sea.visited.Contains(City) && e.cityAt < from + Evening.Length ? 1 : 0 };
            n.seen.AddRange(e.seen.Where(s => s.played >= n.from && s.played < n.to + 1.0));
            foreach (var (at, kind, what) in n.seen)
            {
                var i = kind == "landed" ? world.isles.Find(x => x.name == what) : null;
                var met = kind == "sighted" ? Array.Empty<string>() : i == null ? new[] { kind + " " + what } : new[] { "ground " + i.biome, i.draw.Length > 0 ? "place " + i.draw : null, i.people != null ? "people " + i.people : null };
                foreach (var m in met)
                    if (m != null && kinds.Add(m)) n.firsts.Add((at, m[..m.IndexOf(' ')], m[(m.IndexOf(' ') + 1)..]));
            }
            foreach (var p in passed)
                if (p.played >= n.from && p.played < n.to) n.farKm = Mathf.Max(n.farKm, World.Distance(p.at, World.HomeCentre) / 1000f);
            evenings.Add(n);
        }
        return evenings;
    }

    void Widen()
    {
        EveningSea.never = WholeWorld.DoorKey;
        var more = whole.isles.Where(i => !world.isles.Exists(x => x.key == i.key)).ToList();
        sea.Widen(more);
        foreach (var i in more)
            if (i.people != null) economy.Add(Settlement.Make(world.seed, i.key, i.people.Value, i.Goods, i.Fish));
        var cities = whole.Cities.Select(c => c.key).ToList();
        cities.Remove(City);
        cities.Insert(0, City);
        for (int k = 0; k < cities.Count; k++) keeps[cities[k]] = after.song == SongKept.WholeInEveryCity ? new[] { EndLine, StoneLine, SailLine, HomeLine } : new[] { KeptBy(k) };
    }

    static int KeptBy(int farther) => farther == 0 ? SailLine : farther == 1 ? HomeLine : farther == 2 ? StoneLine : EndLine;

    void Opens()
    {
        tonight = new AfterEvening { from = played };
        second.evenings.Add(tonight);
        waterWas = told_.newWaterKm;
        kmWas = e.km;
        jobsWas = e.paid.Count;
        countedNew = e.seen.Count;
    }

    int countedNew;

    void Closes()
    {
        tonight.to = played;
        tonight.newWaterKm = (float)(told_.newWaterKm - waterWas);
        tonight.km = (float)(e.km - kmWas);
        tonight.jobs = e.paid.Count - jobsWas;
        tonight.cities = citiesSeen.Count;
        tonight.works = VillageWorks.Ladder.Count(w => economy.At(Home).works.Built(w.work));
        tonight.coins = Held;
        tonight.lines = lines.Count;
        tonight.seen.AddRange(e.seen.Skip(countedNew).Select(s => (s.played, s.kind, s.what)));
    }

    void SleepsOnIt()
    {
        if (played - tonight.from < 1.0) return;
        Closes();
        Opens();
    }

    void First(string kind, string what)
    {
        if (met.Add(kind + " " + what)) tonight.firsts.Add((played, kind, what));
    }

    void Firsts(int place)
    {
        var i = sea.Of(place);
        met.Add("ground " + i.biome);
        if (i.draw.Length > 0) met.Add("place " + i.draw);
        if (i.people != null) met.Add("people " + i.people);
    }

    void Mark(string what)
    {
        if (!second.at.ContainsKey(what)) second.at[what] = played;
    }

    partial void Aloft(ref float eye)
    {
        if (boat == AskBoat.Ship) eye = NestEye * (worn.Contains("nest") ? WovenNestTimes : 1f);
    }

    partial void AboardRigged(ref float v, SeaNow s, Vector2 heading)
    {
        if (after == null || boat != AskBoat.Ship) return;
        v = ShipTrial.MetresASecond(Mathf.Min(s.level, 3f), Vector2.Angle(heading, -s.toward));
        if (s.level >= BoatWay.Gale && !worn.Contains("ballast")) v *= InAGaleTimes;
        if (worn.Contains("sails")) v *= WoolSailsTimes;
    }

    partial void AboardTicked(double real, string what)
    {
        if (after == null || tonight == null) return;
        Track(what);
        float home = pos.magnitude < 1f ? 0f : World.Distance(pos, World.HomeCentre) / 1000f;
        tonight.farKm = Mathf.Max(tonight.farKm, home);
        if (what == "sailing") tonight.sailing += real / 60.0;
        if (what is "nothing to do" or "waiting") tonight.idle += real / 60.0;
        Stakes(aboard.Count > 0 ? 2 : lines.Count > 0 || worn.Count > 0 ? 1 : 0);
        if (sea.sighted.Contains(WholeWorld.DoorKey)) Mark("the Door sighted");
        if (played - tonight.from >= Evening.Length && !lastVoyage) SleepsOnIt();
    }

    partial void Worth(ref double rate)
    {
        if (after != null && Held > RichFrom) rate *= temper.name == "greedy" ? RichGreedyShare : RichShare;
    }

    partial void AboardKit(string good, ref int count)
    {
        var works = economy.At(Home).works;
        if (after != null && !ruined && works.Next >= 0) count = Math.Max(count, works.GoodsWanted(works.Next, good));
    }

    bool FetchesForTheNextWork()
    {
        var works = economy.At(Home).works;
        int k = works.Next;
        if (ruined || k < 0 || Held < works.CoinsWanted(k) + WorkGoodsCost + temper.floatCoins) return false;
        int to = -1;
        foreach (var (good, _) in VillageWorks.Ladder[k].goods)
        {
            int lack = works.GoodsWanted(k, good) - kit.Has(good);
            if (lack <= 0) continue;
            var i = sea.Of(at);
            if (i.people == null && i.Goods.Contains(good))
            {
                Pass(Ashore.Gather(good, lack, players), 1.0, "ashore", "gather " + good);
                kit.Add(good, lack);
                Say($"Gathered {lack} {good} for the village's {VillageWorks.Ladder[k].work}.");
                continue;
            }
            if (i.people != null && economy.At(at).Stock(good) - Trader.LeavesStock >= lack)
            {
                int before = purse.coins, got = economy.Buy(purse, kit, at, good, lack);
                Spent("the village's works", before - purse.coins);
                if (got >= lack) continue;
            }
            int from = SourceOf(good, lack);
            if (from >= 0 && from != at && to < 0) to = from;
            else if (from < 0) return false;
        }
        if (to < 0) to = at == Home ? -1 : Home;
        if (to < 0) return false;
        int was = at;
        Say($"For the village's {VillageWorks.Ladder[k].work}: {Crew.ToLowerInvariant()} set out for {Called(to)}.");
        Set(to);
        return at != was;
    }

    bool WantsThePartHere => after.parts && after.follows && at != City && sea.Of(at).people == SettlementKind.City && TownParts.OfCity(sea.Of(at).theme) is { } part && !worn.Contains(part.id) && purse.coins >= AfterRules.PartCoins + temper.floatCoins && journal.Standing(at) < AfterRules.PartStanding && played - cityAt < StaysForAPart * 60.0;

    void Stakes(int n) => tonight.stake = Math.Max(tonight.stake, n);

    partial void AboardTakesNone(ref bool none)
    {
        if (after != null) none = ruined || !WantsThePartHere && Due && Pull().to >= 0;
    }

    partial void AboardHung(List<Ask> board)
    {
        if (after != null && ruined && at == Home) board.Clear();
    }

    partial void AboardCame(int to)
    {
        if (after == null) return;
        var i = sea.Of(to);
        First("ground", i.biome);
        if (i.draw.Length > 0) First("place", i.draw);
        if (i.people != null) First("people", i.people.ToString());
        if (i.people == SettlementKind.City) cityAt = played;
        if (to != WholeWorld.DoorKey) return;
        First("door", "the Evening Door");
        doorSeen = true;
        Mark("the Door landed on");
        if (!lastVoyage) Pass(LookAtTheDoor * 60.0, 1.0, "ashore", "hill");
        Say("The sun stands in the arch. Nobody lives here.");
    }

    bool Needs(int city) => sea.Of(city).theme.Length > 0 && (after.song >= SongKept.ALineACity ? keeps.TryGetValue(city, out var l) && !lines.Contains(l[0]) && !aboard.Contains(l[0]) : after.parts ? !worn.Contains(TownParts.OfCity(sea.Of(city).theme)?.id ?? "") && city != City : !citiesSeen.Contains(city));

    void PointsOn()
    {
        if (!after.told) return;
        var next = keeps.Keys.Where(c => c != at && Needs(c)).OrderBy(c => sea.KmBetween(at, c)).DefaultIfEmpty(-1).First();
        if (next < 0 || !pointed.Add(next)) return;
        Say($"They tell of {sea.Of(next).name}, {sea.KmBetween(at, next):0} km off{(after.song >= SongKept.ALineACity ? ", where another line of it is sung" : after.parts ? $", where {TownParts.OfCity(sea.Of(next).theme)?.name} would be made" : "")}.");
    }

    partial void AboardAtPort(Settlement s)
    {
        if (after == null) return;
        foreach (var k in done) First("job", k);
        if (at == Home) AtHomeWithAShip();
        else if (sea.Of(at).people == SettlementKind.City) AtACity(s);
        else if (after.things) ThingFrom(sea.Of(at));
        for (int w = 0; w < VillageWorks.Ladder.Length; w++)
            if (economy.At(Home).works.Built(VillageWorks.Ladder[w].work)) First("work", VillageWorks.Ladder[w].work.ToString());
    }

    void Thing(string what)
    {
        if (second.things.Contains(what)) return;
        second.things.Add(what);
        New("for home", what);
        First("for home", what);
        Say($"Aboard for home: {what}.");
    }

    void ThingFrom(Isle i)
    {
        if (i.people == SettlementKind.Farmstead) Thing("hens");
        else if (i.people == SettlementKind.Hermit) Thing("seedlings");
    }

    void AtACity(Settlement s)
    {
        var i = sea.Of(at);
        if (citiesSeen.Add(at))
        {
            New("city", i.name);
            First("city", i.theme);
            second.cities.Add((played, i.theme, World.Distance(i.centre, World.HomeCentre) / 1000f));
        }
        if (after.follows) Hears();
        if (after.parts && after.follows) Fits(s);
        if (after.things && at != City)
        {
            if (citiesSeen.Count == 2) Thing("a bell");
            if (citiesSeen.Count == 3) Thing("a boat builder's line");
        }
        PointsOn();
    }

    void Hears()
    {
        if (after.song == SongKept.Nowhere || !keeps.TryGetValue(at, out var kept) || kept.All(l => lines.Contains(l) || aboard.Contains(l))) return;
        double toDusk = (18f - Hour + 24f) % 24f / 24.0 * GameDay.Seconds;
        if (Hour < 18f && Hour > 4f) Pass(toDusk, Ashore.RestTimes, "waiting");
        Pass(SongMinutes * 60.0, 1.0, "ashore", "song");
        bool comes = after.song == SongKept.ASingerACity && at != City;
        foreach (int l in kept)
        {
            if (comes) aboard.Add(l);
            else Learns(l);
        }
        New("song", comes ? $"the singer of {sea.Of(at).name} comes aboard" : $"line {kept[0] + 1}");
        First("song", $"line {kept[0] + 1}");
        Say(comes ? $"In the evening somebody sang line {kept[0] + 1} of the old song, and asked to come home with you." : $"In the evening they sang the old song, and line {string.Join(", ", kept.Select(l => l + 1))} had its words.");
    }

    void Learns(int line)
    {
        lines.Add(line);
        Mark($"line {lines.Count} known");
        if (lines.Contains(EndLine) && lines.Contains(StoneLine)) Mark("enough to sail east");
        if (lines.Count == WholeSong) Mark("the song whole");
    }

    void Fits(Settlement s)
    {
        var part = TownParts.OfCity(sea.Of(at).theme);
        if (part == null || at == City || worn.Contains(part.id) || journal.Standing(at) < AfterRules.PartStanding || purse.coins < AfterRules.PartCoins + temper.floatCoins) return;
        purse.MoveCoins(s.chest, AfterRules.PartCoins);
        Spent("the ship's parts", AfterRules.PartCoins);
        worn.Add(part.id);
        second.parts.Add(part.id);
        New("ship", part.name);
        First("ship", part.name);
        Say($"She wears {part.name}: {part.seen}.");
    }

    void AtHomeWithAShip()
    {
        second.homeCalls++;
        foreach (int l in aboard.OrderBy(x => x).ToList())
        {
            aboard.Remove(l);
            Learns(l);
            New("home", $"a singer lives here now, line {l + 1}");
            First("home", $"singer {l + 1}");
            Say("They have a mat and a place at the fire.");
        }
        if (after.song != SongKept.Nowhere && lines.Count != elderKnows && !ruined)
        {
            elderKnows = lines.Count;
            Pass(SongMinutes * 60.0, 1.0, "ashore", "song");
            New("song", $"the fire sings {lines.Count} lines of it");
            Say(lines.Count == WholeSong ? "At the fire the song is sung to its end." : $"At the fire they sing it. After {lines.Count} lines with words the tune stops, and they look at you.");
            if (!elderSang && after.told) PointsFromHome();
            elderSang = true;
        }
        if (!ruined && Begins()) TheStorm();
    }

    void PointsFromHome()
    {
        var next = keeps.Keys.Where(Needs).OrderBy(c => sea.KmBetween(at, c)).DefaultIfEmpty(-1).First();
        if (next >= 0) pointed.Add(next);
    }

    bool Begins() => after.storm switch
    {
        StormBegins.OnTheClock => 1 + (int)(played / Evening.Length) >= after.stormEvening,
        StormBegins.ThreeWorksOrFourCities => citiesSeen.Count >= 4 || VillageWorks.Ladder.Count(w => economy.At(Home).works.Built(w.work)) >= 3,
        StormBegins.ThreeLinesHeard => lines.Count >= 3,
        StormBegins.TheSongWhole => lines.Count >= WholeSong,
        StormBegins.TheDoorSeen => doorSeen && KnowsWhichWay,
        _ => false,
    };

    void TheStorm()
    {
        Mark("the storm");
        second.homeJobsBeforeTheStorm = e.paid.Count;
        second.worksBeforeTheStorm = VillageWorks.Ladder.Count(w => economy.At(Home).works.Built(w.work));
        void Then(string what, double minutes, double times)
        {
            New("storm", what);
            First("storm", what);
            Say(what);
            Stakes(4);
            Pass(minutes * 60.0, times, "ashore", "talk");
        }
        Then("a long swell with no wind behind it", SignsMinutes * 0.4, 2.0);
        Then("the birds go out and do not come home", SignsMinutes * 0.35, 1.5);
        Then("towers on the horizon; everyone carries what they can up the hill", SignsMinutes * 0.25, 1.0);
        Then("the wall, and the wind", StormMinutes * 0.5, 1.0);
        Then("the still eye, and the wind back from the other side", StormMinutes * 0.5, 1.0);
        Then("morning: posts and torn thatch, and all of them on the beach", MorningMinutes, 1.0);
        ruined = true;
        foreach (var a in Active()) dropped.Add(a.id);
        if (played - tonight.from > 90 * 60.0) SleepsOnIt();
    }

    bool KnowsWhichWay => lines.Contains(EndLine) && lines.Contains(StoneLine);

    bool KnowsTheWay => doorSeen || KnowsWhichWay;

    partial void AboardGoes(ref bool gone)
    {
        if (after == null) return;
        if (ruined && KnowsTheWay)
        {
            gone = true;
            if (at != Home) Set(Home);
            else TheLastVoyage();
            return;
        }
        if (WantsThePartHere) return;
        var (to, why) = Due ? Pull() : (-1, null);
        if (to >= 0)
        {
            gone = Pulled(to, why);
            return;
        }
        if (!ruined && aboard.Count == 0 && FetchesForTheNextWork()) gone = true;
    }

    bool Due => after.follows && (ruined || played - lastPull >= SignFrom(temper) * 60.0);

    (int to, string why) Pull()
    {
        var none = (-1, (string)null);
        bool song = after.song != SongKept.Nowhere;
        if (song && lines.Contains(EndLine) && lines.Contains(StoneLine) && !doorSeen && aboard.Count == 0) return (WholeWorld.DoorKey, "Sail to the morning until you see");
        int next = pointed.Where(c => c != at && Needs(c)).OrderBy(c => sea.KmBetween(at, c)).DefaultIfEmpty(-1).First();
        if (aboard.Count > 0 && (next < 0 || sea.KmBetween(at, Home) <= sea.KmBetween(at, next))) return at == Home ? none : (Home, "They ask for your fire");
        if (song && doorSeen && !ruined && after.storm == StormBegins.TheDoorSeen && KnowsWhichWay && at != Home) return (Home, "Home, to tell them");
        if (song && lines.Count > elderKnows && next < 0 && at != Home) return (Home, "Home, to sing it");
        return next < 0 ? none : (next, "To the next of them");
    }

    bool Pulled(int to, string why)
    {
        Say($"{why}: {Crew.ToLowerInvariant()} set out for {(to == WholeWorld.DoorKey ? "the east" : sea.Of(to).name)}, {sea.KmBetween(at, to):0} km.");
        int from = at;
        Set(to);
        if (at == to) lastPull = played;
        return at != from;
    }

    void TheLastVoyage()
    {
        if (played - tonight.from > 45 * 60.0) SleepsOnIt();
        lastVoyage = true;
        Mark("the last voyage");
        Stakes(5);
        New("voyage", "the lamp is lit at home for the last time");
        First("voyage", "the lamp is lit at home for the last time");
        double began = played;
        double toDusk = (17f - Hour + 24f) % 24f / 24.0 * GameDay.Seconds;
        double loading = Math.Max(Households * HouseholdMinutes / Math.Sqrt(players), 1.0) + SavedThings * SavedThingMinutes / players;
        for (int k = 0; k < 4; k++)
        {
            Pass(loading * 15.0, 1.0, "ashore");
            if (k < 3) New("voyage", $"aboard: household {2 * k + 1} and {2 * k + 2}");
        }
        second.loadingMinutes = (played - began) / 60.0;
        New("voyage", "all 24 aboard");
        double sails = played, world0 = now, km0 = e.km;
        int storms = e.dangers.Count;
        LastSail(toDusk);
        second.voyageMinutes = (played - sails) / 60.0;
        second.voyageWorldHours = (now - world0) / 3600.0;
        second.voyageNights = (int)Math.Round((now - world0) / GameDay.Seconds);
        second.voyageKm = e.km - km0;
        second.voyageStorms = e.dangers.Count - storms;
        double landing = played;
        Pass(Boatloads * BoatloadMinutes * 60.0 / Math.Sqrt(players), 1.0, "ashore");
        New("voyage", "the lamp at the Door");
        First("voyage", "the lamp at the Door");
        second.landingMinutes = (played - landing) / 60.0;
        Mark("the lamp at the Door");
        second.eveningsStormToEnd = second.EveningOf(played) - second.EveningOf(second.When("the storm"));
        finished = true;
    }

    void LastSail(double toDusk)
    {
        var home = sea.Of(Home);
        var door = sea.Of(WholeWorld.DoorKey);
        var lane = door.centre - new Vector2(DoorRound, 0f);
        bool heeded = temper.heedsSigns;
        temper.heedsSigns = false;
        pos = home.centre + Vector2.right * home.land;
        First("voyage", "the first night, everybody on deck");
        New("voyage", "the first night, everybody on deck");
        Sail(lane, null, -1);
        float DoorHour() => Mathf.Repeat(Hour + EveningDoorPlace.Away / World.Around * 24f, 24f);
        double toDawn = Mathf.Repeat(5.9f - DoorHour(), 24f) / 24.0 * GameDay.Seconds;
        Pass(toDawn, 2.0, "sailing");
        New("voyage", "the sun comes up inside the stone");
        First("voyage", "the sun comes up inside the stone");
        double toEvening = Mathf.Repeat(17.3f - DoorHour(), 24f) / 24.0 * GameDay.Seconds;
        Pass(toEvening, 1.0, "sailing");
        New("voyage", "in under the arch with the evening");
        First("voyage", "in under the arch with the evening");
        second.voyageLastHours = (toDawn + toEvening) / 60.0;
        pos = door.centre;
        at = WholeWorld.DoorKey;
        temper.heedsSigns = heeded;
    }
}
