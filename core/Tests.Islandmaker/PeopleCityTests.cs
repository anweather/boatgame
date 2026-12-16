// The people's days (K31) in seed 1's five great cities, laid by the island maker: every workplace fits its trade's zone of the plan; every person's day runs end to end, each walk by the plan's streets from door to door, everyone asleep five hours or more, on a fair day and on a day a storm comes; on the giant's back nobody walks through the giant's hour; the same seed and hour put everyone in the same place; the asks of the people of the city nearest home (Rik, chalk before C67, bone since), its stock after four days alone, are their real unmet needs; and the whole city's whereabouts at a moment cost little once the day is made; nobody walks more than about three game hours on a fair day, at a stroll of two thirds of the player's pace, and with the landings and the workshop rows (C37) no more than a tenth of those who work do it at their own door; and (K35) no workplace holds more than its crew (the big works by the water 15 to 20, the rest 8), every workplace is worked, and at most a fifth of the working work at home, each with their job's home craft; and (K37, the owner: "let them walk farther") the big works by the water draw their crews from farther, and a crew's day fits the longer walk; and (K39) everyone who works away from home reaches work on time (but one whose day has the market in it: the household's shopping or a good their trade lacks), far walkers rising before the city with their sleep kept, no one at a big works could even out the one with the lowest share of its crew within their walk, and the yard takes the working people of its homes first.
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class PeopleCityTests
{
    static readonly TalkSettings S = TalkSettings.Default;
    static List<(string theme, TalkTown town)> cities;

    static List<(string theme, TalkTown town)> Cities()
    {
        if (cities != null) return cities;
        cities = new List<(string, TalkTown)>();
        var (placed, ws) = CityThemesTests.World1(1);
        for (int k = 1; k <= 5; k++)
        {
            if (!CityPlanTests.InPlay(1, k.ToString())) continue;
            var (shape, sites) = CityPlanTests.Settle(1, k.ToString());
            cities.Add((sites.city.theme.id, TalkTowns.From(1, ws.cityKeys[k - 1], sites.city)));
        }
        return cities;
    }

    static double Ms(System.Action work)
    {
        var self = Process.GetCurrentProcess();
        var before = self.TotalProcessorTime;
        work();
        self.Refresh();
        return (self.TotalProcessorTime - before).TotalMilliseconds;
    }

    static DaySky Stormy()
    {
        var sky = DaySky.Fair();
        for (int h = 11; h < 24; h++) sky.signs[h] = h < 13 ? TalkSign.WindRising : TalkSign.Storm;
        return sky;
    }

    [Test]
    public void EveryWorkplaceFitsItsTradesZone()
    {
        var ps = PeopleSettings.Default;
        foreach (var (theme, town) in Cities())
        {
            var f = new Folk(town);
            int working = 0, grown = 0;
            foreach (var p in f.people)
            {
                if (p.age == AgeBand.Child)
                {
                    Assert.IsNull(p.work, $"{theme}: {p.name}, a child, has no workplace");
                    continue;
                }
                if (p.lodger)
                {
                    Assert.IsNull(p.work, $"{theme}: {p.name}, a traveller lodging at the inn, works nowhere in the city");
                    continue;
                }
                grown++;
                if (p.work == null) continue;
                working++;
                if (p.keeper) continue;
                Assert.IsTrue(ps.Fits(p.job, p.work.zone), $"{theme}: {p.name}, {p.trade} ({p.job}), works at {p.work.name} in the {p.work.zone} zone");
            }
            var trades = f.people.Where(p => p.age != AgeBand.Child).GroupBy(p => p.trade).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}");
            TestContext.Out?.WriteLine($"{theme}: {f.people.Count} people, {working} of {grown} grown and old at work; trades: {string.Join(", ", trades)}");
            Assert.That(working, Is.EqualTo(grown), $"{theme}: everyone grown has a workplace");
        }
    }

    [Test]
    public void EveryDayRunsEndToEndByTheStreetsAndEveryoneSleeps()
    {
        var failed = new List<string>();
        foreach (var (theme, town) in Cities())
        {
            var f = new Folk(town);
            var c = f.customs;
            float still = c.still ? c.StillFrom(town.seed, f.settings.slotHours) : float.NaN;
            float walked = 0f, straight = 0f, metres = 0f;
            int walks = 0;
            var short_ = new List<string>();
            foreach (var sky in new[] { DaySky.Fair(), Stormy() })
                foreach (var p in f.people)
                {
                    var d = f.Day(p, 3, sky);
                    if (d.Hours(Doing.Asleep) < f.settings.leastSleepHours) short_.Add($"{theme} {p.name} ({p.trade}) {d.Hours(Doing.Asleep):0.0} h");
                    else PeopleTests.Holds(f, d, $"{theme} {p.name} ({p.trade})");
                    Assert.That((d.At(24f) - f.Day(p, 4, sky).At(0f)).magnitude, Is.LessThan(0.01f), $"{theme} {p.name}: a day ends where the next begins");
                    foreach (var x in d.parts)
                    {
                        if (!x.Walking) continue;
                        walks++;
                        walked += x.Hours;
                        metres += x.Metres;
                        straight += (x.end - x.at).magnitude;
                        if (!float.IsNaN(still)) Assert.IsFalse(x.from < still + c.stillHours - 1e-3f && x.to > still + 1e-3f, $"{theme} {p.name} walks through the giant's hour ({x.from:0.00} to {x.to:0.00})");
                    }
                    if (!float.IsNaN(still)) Assert.AreEqual(Doing.Hold, d.DoingAt(still + c.stillHours * 0.5f) == Doing.Asleep ? Doing.Hold : d.DoingAt(still + c.stillHours * 0.5f), $"{theme} {p.name} holds still at the giant's hour");
                }
            TestContext.Out?.WriteLine($"{theme}: {walks} walks, {walked / (2 * f.people.Count):0.0} game hours a person a day walking, {metres / walks:0} m a walk, {metres / straight:0.00} times the straight line; {short_.Count} days with too little sleep{(short_.Count > 0 ? ": " + string.Join(", ", short_.Take(5)) : "")}");
            failed.AddRange(short_);
        }
        Assert.IsEmpty(failed, "everyone sleeps");
    }

    [Test]
    public void TheSameSeedAndHourPutEveryoneInTheSamePlaceAndItCostsLittle()
    {
        var (theme, town) = Cities()[0];
        var a = new Folk(town);
        var b = new Folk(town);
        var sky = Stormy();
        double make = Ms(() =>
        {
            foreach (var p in a.people) a.Day(p, 5, sky);
        });
        int moments = 0, seen = 0;
        for (float h = 0f; h < 24f; h += 0.5f, moments++)
        {
            var wa = a.Whereabouts(5, h, sky);
            var wb = b.Whereabouts(5, h, sky);
            Assert.AreEqual(wa.Count, wb.Count, $"{theme} at {h}: as many people out");
            seen += wa.Count;
            for (int k = 0; k < wa.Count; k++) Assert.AreEqual(wa[k].at, wb[k].at, $"{theme} {wa[k].who.name} at {h}");
        }
        Assert.Greater(seen, 0, $"{theme}: someone is out in the day");
        double moment = Ms(() =>
        {
            for (float h = 0f; h < 24f; h += 0.5f) a.Whereabouts(5, h, sky);
        }) / moments;
        var market = town.Spot(TalkSpotKind.Market).at;
        var near = a.Near(market, 40f, 5, 10f, sky);
        Assert.IsTrue(near.All(x => (x.at - market).magnitude <= 40f));
        Assert.AreEqual(a.Whereabouts(5, 10f, sky).Count(x => (x.at - market).magnitude <= 40f), near.Count);
        TestContext.Out?.WriteLine($"{theme}: {a.people.Count} people's days made in {make:0} ms; the whole city's whereabouts at a moment {moment:0.00} ms; {near.Count} within 40 m of the market at 10:00");
        Assert.That(moment, Is.LessThan(50.0), "the whole city at a moment, once its days are made");
    }

    [Test]
    public void TheNearestCitysAsksAreItsPeoplesUnmetNeeds()
    {
        var (theme, town) = Cities().First(x => x.theme == WorldSites.GameSeedsNearestCity);
        var f = new Folk(town);
        var (placed, ws) = CityThemesTests.World1(1);
        var biome = placed.First(x => x.key == town.place).recipe.biome;
        var economy = new Economy(1);
        var stock = economy.Add(new Settlement(town.place, SettlementKind.City, town.people, biome.goods, biome.fish));
        for (int d = 0; d < 4; d++) economy.Day();
        var asks = f.Asks(5, DaySky.Fair(), stock);
        Assert.That(asks.Count, Is.InRange(1, f.settings.asksADay));
        foreach (var a in asks)
        {
            var day = f.Day(a.who, 5, DaySky.Fair(), stock);
            Assert.IsTrue(day.needs.Any(n => n.kind == a.need.kind && n.good == a.need.good), $"{a.who.name}: {a.need}");
            if (a.need.kind == NeedKind.Short)
            {
                Assert.That(stock.Stock(a.need.good) * 1000L, Is.LessThan((long)Market.NeedAWeek(stock, a.need.good) * f.settings.shortMilli), a.need.ToString());
                CollectionAssert.Contains(f.settings.Uses(a.who.job), a.need.good);
            }
            var at = day.At(10f);
            Assert.AreEqual(at, f.At(a.who, 5, 10f, DaySky.Fair(), stock), "the asker is where their day puts them");
            TestContext.Out?.WriteLine($"{a.who.name}, {a.who.trade}: {a.need}; \"{a.ask.words}\"; at 10:00 {day.PartAt(10f).doing}: \"{f.ReasonOf(a.who, day.PartAt(10f), 5)}\"");
        }
    }

    public const float MostAtTheirDoor = 0.1f;

    [Test]
    public void NobodyWalksMoreThanAboutThreeHoursADay()
    {
        var failed = new List<string>();
        foreach (var (theme, town) in Cities())
        {
            var f = new Folk(town);
            var ps = f.settings;
            var hours = new List<float>();
            int door = 0;
            foreach (var p in f.people)
            {
                var d = f.Day(p, 3);
                hours.Add(d.WalkHours);
                if (d.thrift >= DayPlanner.DoorWork && p.work != null && p.age != AgeBand.Child) door++;
                if (d.WalkHours > DayPlanner.MostWalkHours(f, p) + 1e-3f) failed.Add($"{theme} {p.name} ({p.trade}) walks {d.WalkHours:0.00} h");
            }
            hours.Sort();
            int watch = f.people.Count(p => f.Day(p, 3).DoingAt(1f) == Doing.Watch), asleep = f.people.Count(p => f.Day(p, 3).DoingAt(1f) == Doing.Asleep);
            if (f.customs.watches.Length > 0) Assert.That(watch, Is.GreaterThan(0), $"{theme} keeps its watch");
            TestContext.Out?.WriteLine($"{theme}: at 01:00 {watch} keep watch, {asleep} asleep");
            var commute = f.people.Where(p => p.work != null && p.home != null).Select(p => DayPlanner.WalkHours(f, p.home.at, p.work.at)).OrderBy(x => x).ToList();
            int grown = f.people.Count(p => p.work != null && p.age != AgeBand.Child);
            TestContext.Out?.WriteLine($"{theme}: {f.people.Count} people at {ps.WalkMetresASecond:0.00} m/s ({ps.MetresAnHour:0} m a game hour): {hours.Average():0.00} game hours a person a day walking, the 95th {hours[(int)(hours.Count * 0.95f)]:0.00}, the most {hours[hours.Count - 1]:0.00}, {hours.Count(h => h > ps.mostWalkHours + 1e-3f)} over {ps.mostWalkHours:0} ({f.people.Count(p => DayPlanner.WalksFar(f, p))} may walk {ps.mostWalkHours * ps.farWalkShare:0}: a crew at the big works by the water, at the inn of an evening, a child on a green); home to work {commute[commute.Count / 2]:0.00} h at the middle, {commute[(int)(commute.Count * 0.9f)]:0.00} the 90th; {door} of {grown} who work do it at their own door ({100f * door / grown:0}%)");
            if (door > grown * MostAtTheirDoor) failed.Add($"{theme}: {door} of {grown} work at their own door");
        }
        Assert.IsEmpty(failed, "nobody walks more than about three game hours on a fair day, or six to the big works by the water, the inn or a green");
    }

    [Test]
    public void TheBigWorksTakeCrewsTheRestEightAndAFifthAtMostWorkAtHome()
    {
        var ps = PeopleSettings.Default;
        foreach (var (theme, town) in Cities())
        {
            var folk = Townsfolk.Of(town);
            int working = folk.Count(p => p.work != null && p.age != AgeBand.Child), home = folk.Count(p => p.atDoor);
            var crews = new List<string>();
            foreach (var s in town.spots.Where(Townsfolk.Capped))
            {
                int at = folk.Count(p => p.work == s && !p.atDoor && p.age != AgeBand.Child), crew = Townsfolk.CrewOf(town, s, ps);
                Assert.LessOrEqual(at, crew, $"{theme}: {s.name}");
                if (Townsfolk.BigWorks(s))
                {
                    Assert.That(crew, Is.InRange(ps.crewFrom, ps.crewTo), $"{theme}: {s.name}'s crew");
                    crews.Add($"{s.name} {at} of {crew}");
                }
                if (System.Array.IndexOf(Townsfolk.Workplaces, s.kind) >= 0) Assert.Greater(at, 0, $"{theme}: nobody works at {s.name}");
            }
            Assert.LessOrEqual(home, (int)(working * ps.homeShareMost), $"{theme}: at home");
            foreach (var p in folk.Where(p => p.atDoor)) Assert.IsNotNull(Townsfolk.HomeCraftOf(p, ps), $"{theme}: {p.name} has no home craft");
            TestContext.Out?.WriteLine($"{theme}: {working} working, {home} at home ({100f * home / working:0}%); the big works {string.Join(", ", crews)}");
        }
    }

    [Test]
    public void TheBigWorksByTheWaterDrawTheirCrewsFromFartherAndTheCrewsDaysFitTheWalk()
    {
        var ps = PeopleSettings.Default;
        var near = new PeopleSettings { crewWalkMetres = ps.spreadMetres, hireWalkMetres = ps.spreadMetres };
        int before = 0, after = 0, full = 0, crews = 0, door = 0, far = 0;
        foreach (var (theme, town) in Cities())
        {
            var f = new Folk(town);
            var old = Townsfolk.Of(town, near, f.routes.graph);
            var big = town.spots.Where(s => System.Array.IndexOf(Townsfolk.Workplaces, s.kind) >= 0 && Townsfolk.BigWorks(s)).ToList();
            int Crew(List<Person> folk, TalkSpot s) => folk.Count(p => p.work == s && !p.atDoor && p.age != AgeBand.Child);
            int was = big.Sum(s => Crew(old, s)), now = big.Sum(s => Crew(f.people, s));
            Assert.GreaterOrEqual(now, was, $"{theme}: the big works' crews");
            before += was;
            after += now;
            full += big.Sum(s => Townsfolk.CrewOf(town, s, ps));
            var ways = new TownWays(f.routes.graph);
            foreach (var p in f.people.Where(p => p.work != null && !p.atDoor && p.age != AgeBand.Child && Townsfolk.BigWorks(p.work)))
            {
                crews++;
                Assert.IsTrue(DayPlanner.WalksFar(f, p), $"{theme}: {p.name} at {p.work.name} walks no farther");
                var d = f.Day(p, 3);
                Assert.LessOrEqual(d.WalkHours, DayPlanner.MostWalkHours(f, p) + 1e-3f, $"{theme}: {p.name}");
                if (d.thrift >= DayPlanner.DoorWork) door++;
                else if (ways.Metres(p.work, p.home.at) > ps.spreadMetres && d.Hours(Doing.Work) > 4f) far++;
            }
            TestContext.Out?.WriteLine($"{theme}: the big works' crews {was} before (a walk of {ps.spreadMetres:0} m), {now} now ({ps.crewWalkMetres:0} m) of {big.Sum(s => Townsfolk.CrewOf(town, s, ps))}");
        }
        TestContext.Out?.WriteLine($"seed 1's five cities: crews {before} to {after} of {full}; {far} of the {crews} at the big works live beyond {ps.spreadMetres:0} m and work there a fair day, {door} work at their door");
        Assert.Greater(after, before, "the big works draw from farther");
        Assert.Greater(far, 0, "some walk farther than before to the water and work there");
        Assert.LessOrEqual(door, crews * MostAtTheirDoor, "a crew's day fits its walk");
    }

    [Test]
    public void FarWalkersRiseForWorkTheBigWorksShareTheirCrewsAndTheShipwrightsLiveByTheYard()
    {
        var ps = PeopleSettings.Default;
        int away = 0, late = 0, early = 0, byYard = 0, yardCrew = 0;
        foreach (var (theme, town) in Cities())
        {
            var f = new Folk(town);
            var c = f.customs;
            float begins = c.work[0].from;
            foreach (var p in f.people.Where(p => p.work != null && !p.atDoor && p.age != AgeBand.Child && p.home != null))
            {
                var d = f.Day(p, 0);
                int first = d.parts.FindIndex(x => x.doing == Doing.Work && !x.Walking);
                if (d.thrift >= DayPlanner.DoorWork || first < 1) continue;
                away++;
                bool errandFirst = DayPlanner.MarketInTheDay(f, p, 0);
                if (d.parts[first].from > begins + 0.25f && !errandFirst)
                {
                    late++;
                    TestContext.Out?.WriteLine($"{theme}: {p.name} late: " + string.Join("; ", d.parts.Take(6).Select(x => $"{x.doing} {x.from:0.00}-{x.to:0.00} {x.why}")));
                }
                if (d.parts[0].doing == Doing.Asleep && d.parts[0].to < c.wake - 1e-3f) early++;
                Assert.GreaterOrEqual(d.Hours(Doing.Asleep), ps.leastSleepHours - 1e-3f, $"{theme}: {p.name} sleeps");
            }
            var big = town.spots.Where(s => System.Array.IndexOf(Townsfolk.Workplaces, s.kind) >= 0 && Townsfolk.BigWorks(s)).ToList();
            int Crew(TalkSpot s) => f.people.Count(p => p.work == s && !p.atDoor && p.age != AgeBand.Child);
            var ways = new TownWays(f.routes.graph);
            var lowest = big.Where(s => Crew(s) < Townsfolk.CrewOf(town, s, ps)).OrderBy(s => Townsfolk.ShareOf(Crew(s), Townsfolk.CrewOf(town, s, ps))).FirstOrDefault();
            if (lowest != null)
            {
                float after = Townsfolk.ShareOf(Crew(lowest) + 1, Townsfolk.CrewOf(town, lowest, ps));
                foreach (var p in f.people.Where(p => !p.keeper && p.work != null && !p.atDoor && p.age != AgeBand.Child && Townsfolk.BigWorks(p.work) && p.work != lowest && !(p.home.byYard && p.work.kind == TalkSpotKind.Yard)))
                {
                    if (!ps.Fits(p.job, lowest.zone) || Townsfolk.WorkAs(town, p.job, lowest, ps) == null || ways.Metres(lowest, p.home.at) > System.Math.Max(ps.crewWalkMetres, ways.Metres(p.work, p.home.at))) continue;
                    Assert.LessOrEqual(Townsfolk.ShareOf(Crew(p.work) - 1, Townsfolk.CrewOf(town, p.work, ps)), after + 1e-4f, $"{theme}: {p.name} at {p.work.name} ({Crew(p.work)}) could even out {lowest.name} ({Crew(lowest)})");
                }
            }
            var yard = town.spots.Find(s => s.kind == TalkSpotKind.Yard);
            if (yard == null) continue;
            Assert.Greater(town.homes.Count(h => h.byYard), 0, $"{theme}: homes by the yard");
            yardCrew += Crew(yard);
            byYard += f.people.Count(p => p.work == yard && !p.atDoor && p.home.byYard);
            if (Crew(yard) < Townsfolk.CrewOf(town, yard, ps))
                foreach (var p in f.people.Where(p => !p.keeper && p.home != null && p.home.byYard && p.work != null && p.age != AgeBand.Child && p.work != yard && ps.Fits(p.job, yard.zone) && Townsfolk.WorkAs(town, p.job, yard, ps) != null))
                    Assert.Fail($"{theme}: {p.name} lives by the yard and works at {p.work.name} while the yard is short");
        }
        TestContext.Out?.WriteLine($"seed 1's five cities: {late} of {away} who work away from home arrive over a quarter hour late (but those with the market in their day), {early} rise before the city wakes; the yards' crews {yardCrew}, {byYard} of them living by the yard");
        Assert.AreEqual(0, late, "everyone reaches work on time");
        Assert.Greater(early, 0, "far walkers rise before the city");
        Assert.Greater(byYard, 0, "shipwrights live by the yard");
    }

    [Test]
    public void AWorkStillShortAfterTheCrewsWalkHiresFromFartherNearestFirstAndTheHiredReachIt()
    {
        var ps = PeopleSettings.Default;
        var before = new PeopleSettings { hireWalkMetres = ps.crewWalkMetres };
        int shortBefore = 0, shortAfter = 0, lackBefore = 0, lackAfter = 0, hired = 0, door = 0;
        foreach (var (theme, town) in Cities())
        {
            var f = new Folk(town);
            var was = new Folk(town, before);
            var ways = new TownWays(f.routes.graph);
            var big = town.spots.Where(s => System.Array.IndexOf(Townsfolk.Workplaces, s.kind) >= 0 && Townsfolk.BigWorks(s)).ToList();
            int Crew(Folk x, TalkSpot s) => x.people.Count(p => p.work == s && !p.atDoor && p.age != AgeBand.Child);
            foreach (var s in big)
            {
                int full = Townsfolk.CrewOf(town, s, ps), a = Crew(f, s), b = Crew(was, s);
                if (b < full) { shortBefore++; lackBefore += full - b; }
                if (a < full) { shortAfter++; lackAfter += full - a; }
                var far = f.people.Where(p => p.work == s && !p.atDoor && p.age != AgeBand.Child && ways.Metres(s, p.home.at) > System.Math.Max(ps.crewWalkMetres, ways.Metres(was.people[p.index].work ?? s, p.home.at))).ToList();
                foreach (var p in far)
                {
                    hired++;
                    Assert.LessOrEqual(ways.Metres(s, p.home.at), ps.hireWalkMetres + 1e-3f, $"{theme}: {p.name} hired from beyond the walk");
                    if (f.Day(p, 0).thrift >= DayPlanner.DoorWork) door++;
                }
            }
        }
        TestContext.Out?.WriteLine($"seed 1's five cities: big works short {shortBefore} to {shortAfter}, by {lackBefore} to {lackAfter} hands; {hired} hired from beyond {ps.crewWalkMetres:0} m, {door} of them at their door on day 0");
        Assert.Less(lackAfter, lackBefore, "the longer walk fills short works");
        Assert.LessOrEqual(door, hired * MostAtTheirDoor, "the hired reach the works");
    }
}
