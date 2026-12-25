// The starting village's people (#1556): on seeds 1 to 5 the 24 people of the plan's own table, home by home, the same names and days on a second making; a fair day has the fishers at the shore at dawn, work in five places at ten, the grown and the old round the fire at seven on mats with its log seats left free, and everyone in at midnight; rain empties the fire's round and a storm's first sign brings every fisher home within half a game hour; nobody stands in a wall, a thing, the sea, before a door or on a mat laid out at any quarter hour of three days, no two in one place, nobody walks over three game hours; every trade the plan hands over has its place in the voice; every kind of line in the village's own voice is short, whole and in the world; a village's day costs little.
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomePeopleTests
{
    const int DaysTimed = 20;
    static readonly int[] Seeds = { 1, 2, 3, 4, 5 };
    static readonly TalkSettings S = TalkSettings.Default;
    static readonly Dictionary<int, CityCrowd> kept = new();

    static CityCrowd Make(int seed) => new(new Folk(TalkTowns.Home(IslandPlan.Home(seed))));

    static CityCrowd Of(int seed) => kept.TryGetValue(seed, out var c) ? c : kept[seed] = Make(seed);

    static DaySky From(int hour, TalkSign sign)
    {
        var sky = DaySky.Fair();
        for (int h = hour; h < 24; h++) sky.signs[h] = sign;
        return sky;
    }

    static List<CrowdFigure> Shown(CityCrowd c, int day, float hour, DaySky sky = null) => c.Everyone(day, hour, sky).Where(f => f.Shown).ToList();

    static List<string> Said(CityCrowd c, int day, float hour, DaySky sky) => Shown(c, day, hour, sky).Select(f => $"{f.who.name}, {f.who.trade}, {f.pose}, {c.folk.Day(f.who, day, sky).PartAt(hour).why}: " + string.Join("; ", c.folk.Day(f.who, day, sky).parts.Where(x => x.to > hour - 1f && x.from < hour + 1f).Select(x => $"{x.from:0.00}-{x.to:0.00} {x.doing} {x.why}"))).ToList();

    [TestCaseSource(nameof(Seeds))]
    public void ThePeopleAreThePlansTableAndTheSameOnASecondMaking(int seed)
    {
        var c = Of(seed);
        var lived = HomeVillageData.Huts.Where(h => h.grown + h.old + h.children > 0).ToList();
        Assert.AreEqual(Settlement.HomeVillagePeople, c.folk.people.Count);
        Assert.AreEqual(lived.Count, c.folk.Households);
        for (int h = 0; h < lived.Count; h++)
        {
            var home = c.folk.Members(h);
            Assert.AreEqual(lived[h].grown, home.Count(p => p.age == AgeBand.Grown), lived[h].name);
            Assert.AreEqual(lived[h].old, home.Count(p => p.age == AgeBand.Old), lived[h].name);
            Assert.AreEqual(lived[h].children, home.Count(p => p.age == AgeBand.Child), lived[h].name);
        }
        Assert.AreEqual("cook", c.folk.Members(HomeVillageData.Kept).Single(p => p.age == AgeBand.Old).trade);
        Assert.AreEqual(24, c.folk.people.Select(p => p.name).Distinct().Count());
        var again = Make(seed);
        for (int k = 0; k < c.folk.people.Count; k++)
        {
            Assert.AreEqual(c.folk.people[k].name, again.folk.people[k].name);
            Assert.AreEqual(c.folk.people[k].trade, again.folk.people[k].trade);
            for (float h = 0f; h < 24f; h += 0.5f) Assert.AreEqual(c.Of(c.folk.people[k], 3, h).at, again.Of(again.folk.people[k], 3, h).at, $"{c.folk.people[k].name} at {h}");
        }
    }

    [TestCaseSource(nameof(Seeds))]
    public void EveryTradeHasItsPlaceInTheVillage(int seed)
    {
        var v = Of(seed).town.CityVoice;
        Assert.AreEqual("home", v.id);
        foreach (var p in Of(seed).folk.people)
        {
            var entries = v.trades[p.job.ToString()].Select(Townsfolk.Entry).Where(e => e.word == p.trade).ToList();
            Assert.AreEqual(1, entries.Count, $"{p.job} {p.trade} is in the voice");
            if (p.age == AgeBand.Child) continue;
            Assert.IsTrue(v.work.ContainsKey(p.trade), $"a line at work for {p.trade}");
            Assert.IsTrue(p.atDoor || entries[0].where.Any(w => Townsfolk.Matches(p.work, w)), $"{p.trade} works at {p.work.name}");
        }
    }

    [TestCaseSource(nameof(Seeds))]
    public void AFairDayHasItsHours(int seed)
    {
        var c = Of(seed);
        for (int day = 3; day < 6; day++)
        {
            int dawn = Shown(c, day, 6f).Count(f => f.pose == CrowdPose.AtWork && f.who.work.zone == TalkZone.Waterfront);
            var ten = Shown(c, day, 10f).Where(f => f.pose is CrowdPose.AtWork or CrowdPose.Crafting or CrowdPose.Sitting && c.folk.Day(f.who, day).DoingAt(10f) == Doing.Work).ToList();
            int places = ten.Select(f => f.who.atDoor ? f.who.home.quarter : f.who.work.name).Distinct().Count();
            var fire = c.town.Spot(TalkSpotKind.Great).at;
            var seven = Shown(c, day, 19f).Where(f => (f.at - fire).magnitude < 7f && f.pose == CrowdPose.Sitting).ToList();
            TestContext.Out?.WriteLine($"seed {seed} day {day}: {dawn} at the shore at dawn, {ten.Count} at work in {places} places at ten, {seven.Count(f => f.who.age != AgeBand.Child)} grown and old and {seven.Count(f => f.who.age == AgeBand.Child)} children at the fire at seven, {Shown(c, day, 0f).Count} out at midnight");
            Assert.That(dawn, Is.GreaterThanOrEqualTo(4), "at the shore or the dock at dawn");
            Assert.That(places, Is.GreaterThanOrEqualTo(5), "places worked at at ten");
            Assert.That(seven.Count(f => f.who.age != AgeBand.Child), Is.GreaterThanOrEqualTo(14), "the grown and old at the fire");
            Assert.IsTrue(seven.All(f => c.town.ground.mats.Any(m => (m.at - f.at).magnitude < 0.01f)), "each on a mat");
            Assert.IsEmpty(Shown(c, day, 0f), "all in at midnight");
            Assert.IsEmpty(Shown(c, day, 21.5f), "in by half past nine");
        }
    }

    [TestCaseSource(nameof(Seeds))]
    public void RainEmptiesTheFireAndAStormsFirstSignBringsTheFishersHome(int seed)
    {
        var c = Of(seed);
        var fire = c.town.Spot(TalkSpotKind.Great).at;
        var wet = From(19, TalkSign.Rain);
        Assert.That(Shown(c, 3, 18.9f, wet).Count(f => (f.at - fire).magnitude < 7f), Is.GreaterThan(10));
        Assert.IsEmpty(Said(c, 3, 19.6f, wet), "rain empties the fire's round");
        var fishers = c.folk.people.Where(p => p.job == Job.Fisher).ToList();
        Assert.AreEqual(7, fishers.Count);
        for (int sign = 6; sign < 17; sign++)
        {
            var sky = From(sign, TalkSign.WindRising);
            foreach (var p in fishers)
                for (float h = sign + 0.5f; h < 24f; h += 0.25f)
                    Assert.IsTrue(c.Of(p, 3, h, sky).pose == CrowdPose.Asleep || c.folk.Day(p, 3, sky).PartAt(h).doing != Doing.Work, $"{p.name}, {p.trade}, at work at {h} with the sign at {sign}");
            foreach (var p in fishers) Assert.IsFalse(c.Of(p, 3, sign + 0.5f, sky).Shown, $"{p.name}, {p.trade}, not in half an hour after the sign at {sign}");
        }
        var storm = From(9, TalkSign.Storm);
        Assert.IsEmpty(Said(c, 3, 10f, storm), "a storm keeps everyone in");
    }

    [TestCaseSource(nameof(Seeds))]
    public void NobodyStandsWhereTheyCannotAndNobodyWalksFar(int seed)
    {
        var c = Of(seed);
        var g = c.town.ground;
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        float most = 0f;
        for (int day = 3; day < 6; day++)
        {
            Assert.AreEqual(0, c.Day(day).stuck, "a way round everything");
            foreach (var p in c.folk.people)
            {
                most = Mathf.Max(most, c.folk.Day(p, day).WalkHours);
                PeopleTests.Holds(c.folk, c.folk.Day(p, day), $"seed {seed} {p.name} ({p.trade}) day {day}");
            }
            for (float h = 0f; h < 24f; h += 0.25f)
            {
                var all = Shown(c, day, h);
                Assert.AreEqual(0, CrowdTests.StillPairs(all), $"two in one place at {h}");
                foreach (var f in all)
                {
                    string who = $"seed {seed} day {day} {h}: {f.who.name}, {f.who.trade}, {f.pose}";
                    Assert.IsNull(g.BuildingAt(f.at), who + " in a wall");
                    foreach (var hut in plan.huts) Assert.That(hut.Outside(f.at), Is.GreaterThan(0f), who + " in " + hut.name);
                    bool deck = c.town.streets.Any(st => st.word == "the dock" && st.Distance(f.at) <= st.half);
                    Assert.IsTrue(deck || plan.Ground(f.at) > 0f, who + " in the sea");
                    foreach (var t in g.things) Assert.IsFalse(t.Holds(f.at), who + " in " + t.what);
                    if (f.pace <= 0f)
                        foreach (var k in g.clear) Assert.IsFalse(k.Holds(f.at), who + " on " + k.what);
                }
            }
        }
        TestContext.Out?.WriteLine($"seed {seed}: the most walked in a day {most:0.00} game hours");
        Assert.That(most, Is.LessThanOrEqualTo(3f));
    }

    [Test]
    public void ItsLinesAreShortWholeAndInTheWorld()
    {
        var c = Of(1);
        var v = c.town.CityVoice;
        c.town.neighbours.Add(new TalkNeighbour { place = 1, name = "Midisle", offset = new Vector2(7000f, 600f) });
        c.town.neighbours.Add(new TalkNeighbour { place = 2, name = "Eastisle", offset = new Vector2(20000f, 0f), peopled = true });
        c.town.names[3] = "Northisle";
        try
        {
            var graph = c.folk.routes.graph;
            var said = new List<string>();
            foreach (var p in c.folk.people)
                for (int m = 0; m < 6; m++)
                {
                    double now = 3000.0 + m * 7 * S.momentSeconds;
                    said.Add(Speech.Greeting(p, now, S).words);
                    said.Add(Speech.LeaveTaking(p, now, S).words);
                    said.Add(Speech.Yes(p, now, S).words);
                    said.Add(Speech.No(p, now, S).words);
                    said.Add(Speech.Thanks(p, now, S).words);
                    said.Add(Speech.WhereILive(p, now, S).words);
                    said.Add(Speech.WayFar(p, c.town.neighbours[1], now, S).words);
                    said.Add(Speech.Unknown(p, now, S).words);
                    said.Add(Speech.Taken(p, now, S).words);
                    said.Add(Speech.Refused(p, now, S).words);
                    said.Add(Speech.Heard(p, new TalkNews { kind = NewsKind.Short, good = "resin", place = 3 }, now, S).words);
                    foreach (var spot in c.town.spots) said.Add(Speech.Way(p, graph, p.home.at, spot, now, S).words);
                    foreach (TalkSign sign in System.Enum.GetValues(typeof(TalkSign))) said.Add(Speech.Weather(p, sign, now, S).words);
                    foreach (var part in c.folk.Day(p, 3 + m).parts) said.Add(c.folk.ReasonOf(p, part, 3 + m));
                }
            foreach (var words in said)
            {
                Assert.IsNotEmpty(words);
                Assert.That(TalkWords.Sentences(words), Is.LessThanOrEqualTo(S.mostSentences), words);
                Assert.IsFalse(words.Contains("{"), words);
                foreach (var w in TalkTests.Interface) Assert.IsFalse(TalkWords.HasWord(words, w), $"\"{w}\" in: {words}");
                foreach (var w in v.never) Assert.IsFalse(TalkWords.HasWord(words, w), $"\"{w}\" in: {words}");
            }
            foreach (var k in c.folk.customs.customs) Assert.IsTrue(v.reasons.ContainsKey(k.why), k.why);
        }
        finally
        {
            c.town.neighbours.Clear();
            c.town.names.Clear();
        }
    }

    [Test]
    public void TheCitiesKeepTheirOwnVoicesAndDays()
    {
        Assert.IsFalse(CityVoices.All.Any(v => v.id == "home"));
        Assert.IsFalse(CityDays.All.Any(d => d.id == "home"));
        Assert.IsTrue(CityDays.All.All(d => !d.outOfDoors && d.fetchesWater));
        Assert.AreEqual("home", CityDays.Of("home").id);
    }

    [Test]
    public void TheVillagesDayCostsLittle()
    {
        var c = Make(1);
        c.Day(2);
        using var self = Process.GetCurrentProcess();
        double before = self.TotalProcessorTime.TotalMilliseconds;
        for (int day = 3; day < 3 + DaysTimed; day++) c.Day(day);
        self.Refresh();
        double each = (self.TotalProcessorTime.TotalMilliseconds - before) / DaysTimed;
        TestContext.Out?.WriteLine($"the village's day: {each:0.0} ms of processor time each over {DaysTimed}");
        Assert.That(each, Is.LessThan(50.0));
    }
}
