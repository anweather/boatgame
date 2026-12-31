// The second half of the whole voyage (TheVoyage), from the first dusk on a far quay to the last evening at the new home: the song brought home by those who sing it, the Evening Door stood on, the great storm given by what the crew has done, the village walked down to the beach and carried over the sea, and the days in which it rises.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class PeopleFiles
{
    public PeopleRows rows;
    public Dictionary<string, PersonFrame> frames;
    public NewHomeLaid laid;
}

public sealed partial class TheVoyage
{
    const double Looks = 0.5;

    readonly PeopleFiles files;
    SongKeeping song;
    StormOverHome storm;
    WholeWay way;
    HomeVillageAlive village;
    SingersAlive singers;
    HomeSea moved;
    int villageDay = int.MinValue;
    CityCrowd crowd;
    bool ashoreAtHome, atTheDoor;

    CityCrowd Crowd
    {
        get
        {
            var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
            return crowd ??= HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan);
        }
    }

    Folk Folk => Crowd.folk;

    float Since => storm == null ? float.NegativeInfinity : RuiningStorm.Since(pace, now);

    double Shift => pace.startHour / 24.0 * Day;

    double Clock => now + Shift;

    float T => (float)(Clock % Day);

    int ClockDay => (int)(Clock / Day);

    bool VillageIsHome => BoardStands.Now(storm, Since, true, way?.Rising) != BoardAt.Nowhere;

    SongKeeping Keeping => song ??= Kept(new SongStory(SongPieces.Of(cities.ConvertAll(c => (c.place, c.FromHome)))));

    SongKeeping Kept(SongStory story) => new(new SongTold(story), (a, b) => SongCities.Between(cities, a, b));

    SongStory Story => Keeping.Story;

    int Known => Story.Heard.Known;

    HomeVillageAlive VillageNow()
    {
        if (villageDay == ClockDay && village != null) return village;
        villageDay = ClockDay;
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        var sky = TalkTowns.SkyOf(seed, plan.site.middle, sea.Day(now), TalkSettings.Default, pace);
        village = HomeVillageAlive.Of(plan, Crowd, files.rows, files.frames, sea.Day(now), sky);
        singers = new SingersAlive(village, cities, files.rows, files.frames, seed, sky) { DayBegan = _ => now - T };
        if (storm != null) HomeStormLife.Lay(village, storm.morning, Hours);
        return village;
    }

    HomeStormDay Hours => HomeStormDay.Even(RuiningStorm.Since(pace, now - T), (float)Day);

    int AtTheFire => Enumerable.Range(0, HomeCast.Count).Count(i => VillageNow().life.Now(village.life.people[i], T) is { stay: { Walks: false } s } && s.post.place == "fire");

    SongSeen Seen(int quay = SongKeeping.Nowhere, BundleIs bundle = BundleIs.Nowhere, bool inEar = false)
    {
        var s = new SongSeen { world = now, hour = Hour, day = sea.Day(now), evening = sea.Day(now), quay = quay, bundle = bundle, inEar = inEar, raisedTo = SongKeeping.Nowhere, ashoreAtHome = ashoreAtHome, byTheVillage = ashoreAtHome, farFromHome = World.Distance(at, homeIsle.centre) > homeIsle.half + SongInPlayFar, atTheDoor = atTheDoor };
        if (!ashoreAtHome || way != null || Hour < SongKeeping.FireFrom - 0.1f || Hour > SongKeeping.FireTo + 0.5f) return s;
        s.atTheFire = AtTheFire;
        s.wet = village.WetAt(village.HourAt(T));
        return s;
    }

    const float SongInPlayFar = 1500f;

    readonly HashSet<string> heard = new();

    void Listens(SongSeen seen)
    {
        if (!Keeping.Step(seen)) return;
        foreach (var w in Keeping.told.said.Values)
        {
            if (!heard.Add($"{w.place} {w.at} {w.says}")) continue;
            string where = WhereIs(w.place, seen.quay);
            var c = cities.Find(x => x.place == w.place);
            book.Says(played, Singers.Of(c.kind).name, where, w.says.ToString());
            if (where == "nowhere") book.Wrong(played, $"{Singers.Of(c.kind).name} says {w.says} and is not there");
        }
    }

    string WhereIs(int place, int quay)
    {
        if (Story.LivesAtHome(place)) return way == null ? ashoreAtHome ? "home" : "nowhere" : "with the village";
        if (Story.Heard.Aboard.Values.Contains(place)) return "aboard";
        return quay == place ? "the quay" : "nowhere";
    }

    void SailsHome(string doing)
    {
        ByAToldShore();
        ashoreAtHome = true;
        int aboard = Story.Heard.Aboard.Count;
        Listens(Seen());
        if (aboard > 0) book.Met(played, "somebody from a far city comes ashore to live here");
        book.Now.doing ??= doing;
    }

    void Leaves() => ashoreAtHome = false;

    void EveningAtTheFire()
    {
        if (Hour > SongKeeping.FireTo - 0.4f || Hour < 5f) UntilHour(6f, "sleeping at home");
        if (Hour < 15f) EarnsADayTill(17.5f);
        if (Hour < SongKeeping.FireFrom) UntilHour(SongKeeping.FireFrom, "waiting for the fire");
        bool began = false;
        for (double until = now + 400.0; now < until;)
        {
            Listens(Seen());
            began |= Keeping.told.fire != null;
            Pass(1.0, "listening to the song at the fire");
            if (began && Keeping.told.fire == null || Hour > SongKeeping.FireTo && Keeping.told.fire == null) break;
        }
        if (began) book.Met(played, Story.Heard.Whole ? "the song sung to its end" : $"the fire sings {Known} of its four lines and stops");
        Listens(Seen());
    }

    void EarnsADayTill(float hour)
    {
        if (VillageIsHome && Hour < hour - 6f) EarnsADay();
        if (Hour < hour && Hour > 5f) Hands((hour - Hour) / 24.0 * Day / Slowly, "walking about the village");
    }

    void TheSong()
    {
        Opens(Song, "sailing from city to city for a line of the old song, and bringing home whoever sings it");
        ACityEach();
        int guard = 0;
        bool inside = false;
        while (!Story.Heard.SaysWhereToSail && guard++ < 8)
        {
            Leaves();
            SetsOutAgain();
            int from = NearestTo(at) == homeIsle ? SongKeeping.AtHome : PlaceOf(NearestTo(at) ?? homeIsle), next = Keeping.NextFrom(from);
            if (next < 0)
            {
                book.Wrong(played, "no city is left that anybody could name, and the crew cannot tell where to sail");
                return;
            }
            var c = cities.Find(x => x.place == next);
            Lies(sea.isles.isles.Find(i => i.placed?.key == next), c.name);
            book.Met(played, $"the {c.kind} city, {c.name}");
            if (!HearsTheLine(c)) return;
            if (!inside) Inside();
            inside = true;
            if (Story.Heard.Aboard.Count == 0) continue;
            SailsHome("bringing home whoever sings");
            for (int evening = 0; evening < 4 && Story.SingsTonight(sea.Day(now)); evening++) EveningAtTheFire();
        }
        if (!Story.Heard.SaysWhereToSail) book.Wrong(played, $"{Known} lines after {guard} cities and still nobody knows where to sail");
    }

    bool HearsTheLine(SongCity c)
    {
        Hands(480.0, "walking the city");
        if (!QuaySong.At(Hour)) UntilHour(QuaySong.From + 0.02f, "waiting for the dusk on the quay");
        int line = SongPieces.LineOf(Story.keepers, c.place), had = Known;
        for (int evening = 0; evening < 2 && Story.Waits != c.place && Known == had; evening++)
        {
            if (evening > 0) UntilHour(QuaySong.From + 0.02f, "come too late in the dusk: waiting for the next");
            for (double until = now + 500.0; now < until && Story.Waits != c.place && Known == had;)
            {
                Listens(Seen(c.place, BundleIs.OnTheQuay, true));
                Pass(Looks, "listening on the quay");
            }
        }
        if (Story.Waits != c.place && Known == had)
        {
            book.Wrong(played, $"nobody sings on {c.name}'s quay");
            return false;
        }
        book.Met(played, $"line {line + 1}: {SongPieces.Words[line]}");
        if (Known > had) return true;
        Hands(30.0, "carrying the bundle aboard");
        Listens(Seen(c.place, BundleIs.InAHand, true));
        Listens(Seen(c.place, BundleIs.Aboard, true));
        if (Story.Heard.Aboard.Count == 0) book.Wrong(played, "the bundle is aboard and the singer is not");
        book.Met(played, "somebody comes aboard with their bundle");
        Pass(10.0, "casting off");
        return true;
    }

    void TheDoor()
    {
        Opens(Door, "sailing into the sunrise, as the song says, to an island with an arch in it");
        Leaves();
        ThePeakIfUnseen();
        Sails(EveningDoorPlace.Centre, 6000f, "the sunrise");
        book.Met(played, "a stone with a hole in it stands up out of the sea");
        Sails(EveningDoorPlace.Centre, EveningDoorPlace.Half * 0.5f, "the arch");
        book.Met(played, "under the arch into a bay");
        Pass(Lands, "landing");
        atTheDoor = true;
        Listens(Seen());
        if (!Story.SeenTheDoor) book.Wrong(played, "they stand on the Evening Door and the song does not know it");
        Hands(720.0, "walking up to where the sun stands in the arch");
        book.Met(played, "nobody lives here");
        Inside();
        atTheDoor = false;
        SailsHome("home to tell of it");
        for (int evening = 0; evening < 5 && Story.StormGivenAt <= 0.0; evening++) EveningAtTheFire();
        if (Story.StormGivenAt <= 0.0) book.Wrong(played, "they have told of the Door and no swell comes");
    }

    void TheStorm()
    {
        Opens(Storm, "seeing the signs come one by one, hauling the canoes up, going up the hill with everybody");
        if (Story.StormGivenAt <= 0.0) return;
        pace = StormOverHome.Timed(RuiningStorm.BeginAfterAny(seed, pace, Story.StormGivenAt), RuiningStorm.Village(seed));
        sea.pace = pace;
        VillageNow();
        storm = StormOverHome.Of(seed, pace, null, singers.Sheltered(Story));
        (village, villageDay) = (null, int.MinValue);
        var signs = new Queue<RuinSign>(RuiningStorm.Signs.OrderBy(s => RuiningStorm.ComesAt(s, pace)));
        while (Since < storm.LeavesFrom)
        {
            while (signs.Count > 0 && now >= RuiningStorm.ComesAt(signs.Peek(), pace)) book.Met(played, RuiningStorm.Words(signs.Dequeue()));
            double left = storm.LeavesFrom - Since;
            if (left > 500.0 && Hour is > 6f and < 12f) EarnsADay();
            else if (Hour is > 21f or < 5.5f) Rests(Math.Min(left, (5.6f - Hour + 24f) % 24f / 24.0 * Day), "sleeping while the swell comes in");
            else Hands(Math.Min(left, 60.0) / Slowly, "hauling the canoes and carrying things up the hill");
        }
        book.Met(played, "everybody goes up the hill");
        var goes = new Queue<HomeRuined>(storm.ruin.buildings.Where(b => !float.IsInfinity(b.goesAt)).OrderBy(b => b.goesAt));
        var watch = new Watched();
        bool inside = false, down = false;
        while (Since < storm.Down + 30f || !storm.GoesDown(Since, Hour, true))
        {
            Seen(watch, i => Lived(i), i => Name(i));
            for (; goes.Count > 0 && Since > goes.Peek().goesAt; goes.Dequeue()) book.Met(played, "a house goes");
            if (!inside && Since > storm.ruin.storm.shape.EyeFrom)
            {
                book.Met(played, "the wind stops, and there are stars");
                Inside();
                inside = true;
            }
            bool blows = Since < storm.ruin.storm.Over;
            if (blows) Pass(1.0, "under the hill with everybody");
            else if (Since < storm.Down - 60f) Pass(1.0, "asleep in the lee till the sea has gone back", false, RestTimes);
            else Pass(1.0, "going down through what is left");
            if (!down && Since > storm.Down - 40f)
            {
                down = true;
                book.Met(played, "the morning: posts, and one fire");
            }
            if (VillageIsHome) book.Wrong(played, "the board stands while everybody is up the hill or in a ruin");
            if (Since > storm.Down + Day) break;
        }
        if (!storm.GoesDown(Since, Hour, true)) book.Wrong(played, "the ship lies at the pier and nobody comes down to the beach");
    }

    LiveNow Lived(int who)
    {
        var v = VillageNow();
        if (!CarryPlan.Guest(who)) return v.life.Now(v.life.people[who], T);
        var came = SingersAlive.InOrder(Story);
        int k = who - CarryPlan.People;
        if (k >= came.Count) return default;
        singers.Settles(Keeping.told, sea.Day(now), _ => null, storm, storm == null ? null : Hours);
        return singers.Now(singers.IndexOf(came[k]), T, now, Hour, Keeping.told, null, default, null);
    }

    static string Name(int who) => CarryPlan.Guest(who) ? $"singer {who - CarryPlan.People + 1}" : typeof(HomeCast).GetFields().First(f => f.IsLiteral && f.Name != "Count" && (int)f.GetRawConstantValue() == who).Name;

    sealed class Watched
    {
        public readonly Vector3[] was = new Vector3[CarryPlan.Everybody];
        public readonly bool[] seen = new bool[CarryPlan.Everybody];
        public double at = double.NaN;
        public ShipNow ship;
    }

    int Everybody => CarryPlan.People + Mathf.Min(CarryPlan.Singers, Story.HomeOn.Count);

    void Seen(Watched w, Func<int, LiveNow> stands, Func<int, string> name, Func<int, bool> mayBeIndoors = null)
    {
        double dt = double.IsNaN(w.at) ? 0.0 : now - w.at;
        for (int i = 0; i < Everybody; i++)
        {
            var n = stands(i);
            if (!n.seen)
            {
                if (mayBeIndoors != null && !mayBeIndoors(i)) book.Wrong(played, $"{name(i)} is nowhere at {Hour:0.0}");
                w.seen[i] = false;
                continue;
            }
            float jump = way == null ? new Vector2(n.at.x - w.was[i].x, n.at.z - w.was[i].z).magnitude : Mathf.Min((n.at - w.was[i]).magnitude, (way.ship.Local(n.at) - w.ship.Local(w.was[i])).magnitude);
            if (w.seen[i] && dt < 2.0 && jump > (n.pace > 2f ? 4.6f : 2.5f) * dt + 0.5f) book.Wrong(played, $"{name(i)} jumps {jump:0.0} m at {Hour:0.0} doing {n.act.name}, {(storm == null ? 0f : Since - storm.LeavesFrom):0} s after the first go up, from {w.was[i]:0.0} to {n.at:0.0}");
            (w.seen[i], w.was[i]) = (true, n.at);
        }
        (w.at, w.ship) = (now, way?.ship ?? default);
    }

    void TheCrossing()
    {
        Opens(Aboard, "asking each household aboard, sailing them to the sunrise through nights and days");
        if (storm == null) return;
        var stood = Enumerable.Range(0, CarryPlan.Everybody).Select(Lived).ToArray();
        var watch = new Watched { at = now };
        for (int i = 0; i < Everybody; i++) (watch.was[i], watch.seen[i]) = (stood[i].at, stood[i].seen);
        float metres = World.Distance(homeIsle.centre, EveningDoorPlace.Centre);
        way = new WholeWay(seed, files.laid, files.rows, files.frames, Clock, EveningDoorPlace.Centre) { singers = Everybody - CarryPlan.People };
        way.atSea = metres / sea.Speed(AskBoat.Ship, homeIsle.centre, Vector2.right, now).metres;
        watch.ship = way.ship;
        way.ComesDownFrom(i => stood[i], storm.morning.Way);
        for (int i = 0; i < Everybody; i++)
            if (stood[i].seen && (way.Now(i).at - stood[i].at).magnitude > 0.6f) book.Wrong(played, $"{Name(i)} is {(way.Now(i).at - stood[i].at).magnitude:0.0} m from where they stood as the crossing takes them, from {stood[i].at:0.0}, {stood[i].act?.name}, to {way.Now(i).at:0.0}");
        book.Met(played, "the whole village comes down to the beach");
        double sailed = double.NaN, lastDay = -1;
        bool sang = false, inside = false, stopped = false;
        while (way.landings == 0 && way.world < Clock + 1.0 + 3 * Day + way.atSea)
        {
            bool atSea = way.world > way.sails && double.IsInfinity(way.stills);
            double times = atSea && way.world < way.sails + way.atSea - 120.0 ? 1.0 + (Hurry.OpenSea - 1.0) * Seated : 1.0;
            double was = now;
            CrossingStep(times, atSea ? "sailing with the village aboard" : double.IsInfinity(way.stills) ? "putting up a hand to each household" : "bringing them ashore");
            if (atSea) NightsAtSea(was, now);
            Seen(watch, way.Now, Name, i => way.AtHome(i));
            if (atSea && double.IsNaN(sailed))
            {
                sailed = played;
                book.Met(played, "the pier behind them, twenty-four aboard and the fire in its pot");
            }
            if (atSea && (int)(way.world / Day) != (int)lastDay && way.HourNow > 6f)
            {
                lastDay = way.world / Day;
                book.Met(played, "a morning at sea");
            }
            if (atSea && !sang && way.HourNow is > 19f and < 20f)
            {
                sang = true;
                if (places != null) book.Met(played, "lights under the keel, moving, that keep up with her");
                book.Met(played, "somebody sings at the rail and others hum");
            }
            if (!inside && atSea && way.world > way.sails + way.atSea * 0.5)
            {
                Inside();
                inside = true;
            }
            if (!double.IsInfinity(way.stills) && !stopped)
            {
                stopped = true;
                book.Met(played, "under the arch with everybody on deck");
                Opens(Landing, "bringing the fire ashore, then the old one on a back, then the rest");
            }
        }
        if (way.landings != 1) book.Wrong(played, $"the village was handed over {way.landings} times");
        book.Met(played, "all of them on the sand");
        FirstNight(watch);
    }

    void CrossingStep(double times, string doing)
    {
        double dt = times > 1.0 ? 1.0 : 0.5;
        way.Step(dt * 0.5);
        way.Step(dt * 0.5);
        now += dt;
        played += dt / times;
        asks.Advance(now);
        book.Did(played, dt / times, doing, true);
    }

    void FirstNight(Watched watch)
    {
        bool lit = false, slept = false, inside = false;
        for (double until = way.world + 1.4 * Day; way.world < until;)
        {
            bool night = slept && way.HourNow is > 22f or < 5f;
            CrossingStep(night ? RestTimes : 1.0, night ? "asleep among them" : "making camp with them");
            Seen(watch, way.Now, Name, i => !CarryPlan.Guest(i) && way.Rising is { } r && r.Housed(HomeCast.All[i].hut));
            if (!lit && way.Rising.FireLit)
            {
                lit = true;
                book.Met(played, "the first fire, from the old one's pot");
            }
            if (lit && !inside)
            {
                Inside();
                inside = true;
            }
            if (!slept && Enumerable.Range(0, CarryPlan.People).Count(i => way.Now(i).act?.posture == Posture.Lying) == CarryPlan.People)
            {
                slept = true;
                book.Met(played, "asleep under her sails");
            }
            if (slept && way.HourNow is > 7f and < 8f) break;
        }
        if (!lit || !slept) book.Wrong(played, $"the first night: fire {lit}, all asleep {slept}");
    }

    void TheNewHome()
    {
        Opens(Home, "bringing timber, doing what the new board asks, sailing off and coming back to see what has risen");
        if (way == null || way.Rising == null) return;
        var plan = files.laid.Plan;
        at = EveningDoorPlace.Centre;
        var forest = IslandPlan.Forest(seed);
        var life = NewHomeLife.On(plan);
        int brought = 0, sailedOff = 0;
        bool inside = false, board = false;
        var told = new HashSet<string>();
        for (int guard = 0; guard < 80 && way.Rising is var r; guard++)
        {
            foreach (var t in r.things)
                if (t.Whole && told.Add(t.name)) book.Met(played, t.name + " stands");
            foreach (var l in life.Of(r))
                if (l.Whole && told.Add(l.Thing.name)) book.Met(played, l.Thing.name);
            if (!inside && r.PeopleHoused > 0)
            {
                Inside();
                inside = true;
            }
            bool stands = BoardStands.Now(storm, Since, true, r) == BoardAt.NewHome;
            if (stands && !board)
            {
                board = true;
                asks.still = false;
                ((HomeSea)asks.sea).MovesTo(EveningDoorPlace.Centre + EveningDoorIsle.Landing);
                book.Met(played, "the board and the stall are up, and somebody has hung a token");
            }
            if (r.EveryoneHoused && r.DaysSinceLanding >= LastDay) break;
            if (brought < 3)
            {
                brought++;
                if (!TimberFromTheDeep(brought)) Away(forest.centre, forest.radius, "the forest island for timber", 10 * 60.0 / players);
                way.deeds.Bring(way.world, 8);
                book.Met(played, "timber laid on the stack");
            }
            else if (sailedOff < 2 && r.DaysSinceLanding < LastDay - 8.0 && cities.Exists(NotYetSeen))
            {
                sailedOff++;
                var far = cities.Find(NotYetSeen);
                Away(far.centre, 1500f, far.name, 900.0);
                walked.Add(sea.isles.isles.Find(i => i.placed?.key == far.place).key);
            }
            else if (board && way.HourNow is > 6f and < 11f) EarnsADay();
            else if (way.HourNow is > 21f or < 5.8f) UntilHour(5.9f, "sleeping at the new home");
            else Hands(200.0, "helping raise the next house");
        }
        if (!way.Rising.EveryoneHoused) book.Wrong(played, $"day {way.Rising.DaysSinceLanding:0}: only {way.Rising.PeopleHoused} have a roof");
        for (int i = 0; i < 80 && !(way.HourNow > NewHomeEvening.Last && way.HourNow < 21f); i++) Pass(20.0, "sitting by the fire between the houses", way.HourNow is > 17f and < 21f, way.HourNow is > 17f and < 21f ? 1.0 : RestTimes);
        int lamps = HomeCast.All.Select(h => h.hut).Distinct().Count(h => way.HourNow >= NewHomeEvening.LitAt(h));
        book.Met(played, $"the last lamp is lit: {lamps} homes, one at the landing, the fire");
    }

    bool NotYetSeen(SongCity c) => !walked.Contains(sea.isles.isles.Find(i => i.placed?.key == c.place).key);

    public const double LastDay = 28.0;

    void Away(Vector2 to, float landAt, string where, double work)
    {
        Sails(to, landAt, where);
        Pass(Lands, "landing");
        book.Met(played, $"ashore at {where}");
        Hands(work, $"at {where}");
        Sails(EveningDoorPlace.Centre, EveningDoorPlace.Half, "the new home");
        Pass(Lands, "landing");
    }

    partial void Ticks()
    {
        if (storm != null || way != null) asks.still = !VillageIsHome;
        if (way == null || way.landings == 0) return;
        way.world = Clock;
        way.Step(0.0);
    }
}
