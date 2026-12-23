// The people's days (K31) on a small town laid by hand and on every city's words: the same seed and hour put everyone in the same place; nobody is in two places (a day's parts run end to end from midnight to midnight, each starting where the last ended, and a day ends where the next begins); everyone sleeps; a walk is by the streets; rain empties the market, a storm's first sign sends the fishers home, a creature's sign keeps the children in; a need changes the day and an ask's reason is a real unmet need; every reason line is short, in the world and never what its voice never says; every custom's reason is written; a nocturnal town (C111) works across midnight, at work and at its market through the night and asleep by day.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PeopleTests
{
    static readonly TalkSettings S = TalkSettings.Default;
    const float Close = 0.01f;

    public static void Holds(Folk f, PersonDay d, string what)
    {
        Assert.IsNotEmpty(d.parts, what);
        Assert.AreEqual(0f, d.parts[0].from, 1e-4f, $"{what}: the day starts at midnight");
        Assert.AreEqual(24f, d.parts[d.parts.Count - 1].to, 1e-4f, $"{what}: the day ends at midnight");
        for (int k = 0; k < d.parts.Count; k++)
        {
            var p = d.parts[k];
            Assert.That(p.to, Is.GreaterThan(p.from), $"{what}: part {k} ({p.doing}) has no length");
            if (k == 0) continue;
            var before = d.parts[k - 1];
            Assert.AreEqual(before.to, p.from, 1e-4f, $"{what}: part {k} starts when {k - 1} ends");
            Assert.That((before.At(before.to) - p.At(p.from)).magnitude, Is.LessThan(Close), $"{what}: part {k} ({p.doing}) starts where {before.doing} ended");
        }
        Assert.That(d.Hours(Doing.Asleep), Is.GreaterThanOrEqualTo(f.settings.leastSleepHours), $"{what}: asleep {d.Hours(Doing.Asleep)} hours: " + string.Join("; ", d.parts.Select(x => $"{x.from:0.00}-{x.to:0.00} {x.doing} {x.why}")));
        foreach (var p in d.parts)
        {
            if (!p.Walking) continue;
            Assert.That((p.path[0] - p.at).magnitude, Is.LessThan(Close), $"{what}: a walk starts where its stay was");
            Assert.That((p.path[p.path.Count - 1] - p.end).magnitude, Is.LessThan(Close), $"{what}: a walk ends at its next stay");
            for (int j = 1; j < p.path.Count - 1; j++)
                Assert.That(f.routes.graph.nodes.Contains(p.path[j]), $"{what}: a walk's point {j} is not on the town's streets");
            Assert.That((p.path[1] - p.path[0]).magnitude, Is.LessThanOrEqualTo(f.settings.doorMetres), $"{what}: from the door to the street");
            Assert.That((p.path[p.path.Count - 1] - p.path[p.path.Count - 2]).magnitude, Is.LessThanOrEqualTo(f.settings.doorMetres), $"{what}: from the street to the door");
        }
    }

    static Folk Little(string voice, int seed = 1) => new Folk(TalkTests.Little(voice, seed));

    static Settlement Stock(TalkTown t, bool shortOfResin, bool hungry)
    {
        var s = new Settlement(t.place, SettlementKind.Village, t.people, new[] { "grain", "flax" }, new[] { "mackerel" });
        if (shortOfResin) s.chest.Take("resin", s.chest.Has("resin"));
        if (hungry)
        {
            s.chest.Take("grain", s.chest.Has("grain"));
            s.chest.Take("mackerel", s.chest.Has("mackerel"));
        }
        return s;
    }

    [Test]
    public void TheSameSeedAndHourPutEveryoneInTheSamePlace()
    {
        foreach (var v in CityVoices.All)
        {
            var a = Little(v.id);
            var b = Little(v.id);
            var sky = DaySky.Fair();
            sky.signs[15] = TalkSign.Rain;
            int seen = 0;
            for (float h = 0f; h < 24f; h += 0.75f)
            {
                var wa = a.Whereabouts(4, h, sky);
                var wb = b.Whereabouts(4, h, sky);
                Assert.AreEqual(wa.Count, wb.Count, $"{v.id} at {h}: as many people out");
                seen += wa.Count;
                for (int k = 0; k < wa.Count; k++)
                {
                    Assert.AreEqual(wa[k].at, wb[k].at, $"{v.id} {wa[k].who.name} at {h}");
                    Assert.AreEqual(wa[k].doing, wb[k].doing, $"{v.id} {wa[k].who.name} at {h}");
                }
            }
            Assert.Greater(seen, 0, $"{v.id}: someone is out in the day");
            var c = Little(v.id);
            foreach (var p in c.people.AsEnumerable().Reverse()) c.Day(p, 4, sky);
            Assert.AreEqual(a.people.Count, c.people.Count, $"{v.id}: as many people");
            for (int k = 0; k < a.people.Count; k++) Assert.AreEqual(a.At(a.people[k], 4, 9.3f, sky), c.At(c.people[k], 4, 9.3f, sky), $"{v.id}: any order the same");
            var other = Little(v.id, 2);
            Assert.IsTrue(a.people.Any(p => a.At(p, 4, 9.3f) != other.At(other.people[p.index], 4, 9.3f)), $"{v.id}: another seed, other days");
        }
    }

    [Test]
    public void NobodyIsInTwoPlacesAndEveryoneSleeps()
    {
        foreach (var v in CityVoices.All)
        {
            var f = Little(v.id);
            var stormy = DaySky.Fair();
            for (int h = 13; h < 24; h++) stormy.signs[h] = h < 15 ? TalkSign.WindRising : TalkSign.Storm;
            foreach (var sky in new[] { DaySky.Fair(), stormy })
                foreach (var p in f.people)
                    for (int day = 3; day < 6; day++)
                    {
                        var d = f.Day(p, day, sky);
                        Holds(f, d, $"{v.id} {p.name} ({p.trade}) day {day}");
                        var next = f.Day(p, day + 1, sky);
                        Assert.That((d.At(24f) - next.At(0f)).magnitude, Is.LessThan(Close), $"{v.id} {p.name}: a day ends where the next begins");
                    }
        }
    }

    [Test]
    public void EveryoneHasTheirPeople()
    {
        var f = Little("chalk");
        foreach (var p in f.people)
        {
            f.Household(p.household);
            Assert.IsNotNull(p.home, p.name);
            Assert.IsTrue(p.kin.All(k => k.household == p.household && k != p), p.name);
            Assert.AreEqual(f.HouseholdOf(p).Count - 1, p.kin.Count, p.name);
            Assert.That(p.friends.Count, Is.InRange(f.settings.friendsLeast, f.settings.friendsMost), p.name);
            Assert.IsTrue(p.friends.All(q => q.household != p.household), p.name);
            Assert.That(p.cares.Length, Is.InRange(f.settings.caresLeast, f.settings.caresMost), p.name);
            Assert.IsTrue(p.cares.All(c => f.town.CityVoice.cares.Contains(c)), p.name);
            Assert.AreEqual(p.job == Job.Child ? AgeBand.Child : p.job == Job.Elder ? AgeBand.Old : AgeBand.Grown, p.age, p.name);
        }
        var again = Little("chalk");
        foreach (var p in again.people.AsEnumerable().Reverse()) again.Household(p.household);
        for (int k = 0; k < f.people.Count; k++)
        {
            CollectionAssert.AreEqual(f.people[k].friends.Select(x => x.index), again.people[k].friends.Select(x => x.index), "made on demand, the same every time");
            CollectionAssert.AreEqual(f.people[k].cares, again.people[k].cares);
        }
    }

    [Test]
    public void RainEmptiesTheMarketAndAStormsFirstSignSendsTheFishersHome()
    {
        foreach (var v in CityVoices.All)
        {
            var f = Little(v.id);
            var c = f.customs;
            var wet = DaySky.Fair();
            foreach (var m in c.market)
                for (int h = (int)m.from; h < Mathf.CeilToInt(m.to) && h < 24; h++) wet.signs[h] = TalkSign.Rain;
            int dry = 0;
            for (int day = 2; day < 6; day++)
                foreach (var p in f.people)
                {
                    dry += f.Day(p, day, DaySky.Fair()).parts.Count(x => x.doing == Doing.Market);
                    var d = f.Day(p, day, wet);
                    foreach (var x in d.parts)
                        if (x.doing == Doing.Market || x.doing == Doing.Play || x.doing == Doing.Errand)
                            Assert.IsFalse(Overlaps(x, wet, TalkSign.Rain), $"{v.id} {p.name}: {x.doing} in the rain at {x.from:0.00}");
                }
            Assert.That(dry, Is.GreaterThan(0), $"{v.id}: on dry days someone goes to market");
            var storm = DaySky.Fair();
            for (int h = 10; h < 24; h++) storm.signs[h] = TalkSign.WindRising;
            foreach (var p in f.people.Where(p => p.job == Job.Fisher && p.work != null && p.work.zone == TalkZone.Waterfront && !p.keeper))
            {
                var d = f.Day(p, 3, storm);
                foreach (var x in d.parts)
                    if (x.doing == Doing.Work) Assert.That(x.to, Is.LessThanOrEqualTo(10f + 1e-3f), $"{v.id} {p.name}: at work past the first sign");
                var at = d.PartAt(10.1f);
                Assert.IsTrue(at.Walking && at.why == "storm" || at.doing == Doing.Shelter || at.doing == Doing.Asleep || at.doing == Doing.Home || at.doing == Doing.Rest, $"{v.id} {p.name}: {at.doing} at the first sign");
            }
        }
    }

    static bool Overlaps(DayPart x, DaySky sky, TalkSign sign)
    {
        for (int h = Mathf.FloorToInt(x.from); h < Mathf.CeilToInt(x.to) && h < 24; h++)
            if (sky.signs[h] == sign && h + 1 > x.from + 1e-3f && h < x.to - 1e-3f) return true;
        return false;
    }

    [Test]
    public void ACreaturesSignKeepsTheChildrenIn()
    {
        var f = Little("stilt");
        var sky = DaySky.Fair();
        sky.creature[6] = true;
        foreach (var p in f.people.Where(p => p.age == AgeBand.Child))
        {
            var d = f.Day(p, 3, sky);
            Assert.IsFalse(d.parts.Any(x => x.doing == Doing.Play), p.name);
            Assert.IsTrue(d.needs.Any(n => n.kind == NeedKind.Worried), p.name);
        }
    }

    [Test]
    public void AHungryTownAsksForTheFoodItIsShortOf([Values(1, 2, 3, 4, 5)] int seed, [Values("grain", "coconut", "mackerel")] string lacking)
    {
        var f = Little("chalk", seed);
        var s = new Settlement(f.town.place, SettlementKind.Village, f.town.people, new[] { "grain", "coconut", "flax" }, new[] { "mackerel" });
        foreach (var food in new[] { "grain", "coconut", "mackerel" })
        {
            s.chest.Take(food, s.chest.Has(food));
            if (food != lacking) s.chest.Add(food, 5);
        }
        var hungry = f.Asks(3, DaySky.Fair(), s).Where(a => a.need.kind == NeedKind.Hungry).ToList();
        Assert.IsNotEmpty(hungry, "a town with ten things to eat goes hungry");
        foreach (var a in hungry)
        {
            Assert.AreEqual(lacking, a.need.good, a.who.name);
            Assert.AreEqual(lacking, a.ask.steps[0].what, a.ask.words);
        }
    }

    [Test]
    public void AnAsksReasonIsARealUnmetNeed()
    {
        var f = Little("chalk");
        var plenty = Stock(f.town, false, false);
        Assert.IsFalse(f.Asks(3, DaySky.Fair(), plenty).Any(a => a.need.kind == NeedKind.Short || a.need.kind == NeedKind.Hungry), "nothing short, no ask for it");
        var lean = Stock(f.town, true, true);
        var asks = f.Asks(3, DaySky.Fair(), lean);
        Assert.IsTrue(asks.Any(), "a lean town asks");
        Assert.That(asks.Count, Is.LessThanOrEqualTo(f.settings.asksADay));
        foreach (var a in asks)
        {
            var d = f.Day(a.who, 3, DaySky.Fair(), lean);
            Assert.IsTrue(d.needs.Any(n => n.kind == a.need.kind && n.good == a.need.good), $"{a.who.name}'s day holds the need");
            Assert.AreEqual(f.town.place, a.ask.giver);
            switch (a.need.kind)
            {
                case NeedKind.Short:
                    Assert.IsTrue(Needs.Short(lean, a.need.good, f.settings), a.need.ToString());
                    CollectionAssert.Contains(f.settings.Uses(a.who.job), a.need.good);
                    Assert.AreEqual(a.need.good, a.ask.steps[0].what);
                    if (a.who.work != null && DayPlanner.WalkHours(f, a.who.work.at, f.town.Spot(TalkSpotKind.Market).at) <= f.settings.duskWalkMostHours)
                        Assert.IsTrue(d.parts.Any(x => x.why == "short" && x.good == a.need.good), $"{a.who.name} goes looking for {a.need.good}");
                    break;
                case NeedKind.Hungry:
                    Assert.That(Needs.Food(lean), Is.LessThan(lean.people * f.settings.foodDays));
                    break;
                case NeedKind.Owed:
                    Assert.AreSame(a.who.owedBy, a.need.debtor);
                    break;
            }
            string why = Reasons.Line(a.who, new DayPart { why = a.need.kind.ToString().ToLowerInvariant(), good = a.need.good, name = a.need.debtor?.name }, 3);
            Assert.IsNotEmpty(why);
            if (a.need.kind == NeedKind.Short) StringAssert.Contains(a.need.good, why);
        }
        f.settled = id => true;
        f.Forget();
        Assert.IsFalse(f.Asks(3, DaySky.Fair(), lean).Any(a => a.need.kind == NeedKind.Owed), "an owed ask paid is a need met");
    }

    [Test]
    public void EveryReasonIsShortInTheWorldAndWritten()
    {
        foreach (var v in CityVoices.All)
        {
            var d = CityDays.Of(v.id);
            Assert.AreEqual(v.id, d.id, $"{v.id} has its day");
            var keys = new List<string> { "asleep", "home", "work", "market", "well", "great", "gather", "fire", "rest", "watch", "shelter", "storm", "play", "errand", "hold", "visit", "hungry", "short", "owed", "worried" };
            keys.AddRange(d.customs.Select(c => c.why));
            keys.AddRange(d.watches.Select(w => w.why));
            foreach (var k in keys) Assert.IsTrue(v.reasons.ContainsKey(k), $"{v.id} gives no reason for {k}");
            foreach (var j in System.Enum.GetValues(typeof(Job)).Cast<Job>()) Assert.IsTrue(v.trades.ContainsKey(j.ToString()), $"{v.id} has no trades for {j}");
            Assert.That(v.cares.Length, Is.GreaterThanOrEqualTo(3), v.id);
            var lines = v.reasons.Values.SelectMany(x => x).Concat(v.work.Values.SelectMany(x => x)).ToList();
            foreach (var raw in lines)
            {
                var line = TalkWords.Fill(raw, new Dictionary<string, string> { ["good"] = "resin", ["name"] = "Fal", ["trade"] = "smith" });
                Assert.That(TalkWords.Sentences(line), Is.LessThanOrEqualTo(S.mostSentences), $"{v.id}: \"{line}\"");
                Assert.IsFalse(line.Contains("{"), $"{v.id}: \"{line}\" has a slot not filled");
                foreach (var w in TalkTests.Interface) Assert.IsFalse(TalkWords.HasWord(line, w), $"{v.id} says \"{w}\": \"{line}\"");
                foreach (var w in v.never) Assert.IsFalse(TalkWords.HasWord(line, w), $"{v.id} says \"{w}\", which it never says: \"{line}\"");
            }
            var lf = Little(v.id);
            foreach (var p in lf.people)
                foreach (var part in lf.Day(p, 3).parts)
                {
                    string said = Reasons.Line(p, part, 3);
                    Assert.IsNotEmpty(said, $"{v.id} {p.name} {part.doing}");
                    foreach (var where in new[] { p.home?.street, p.home?.quarter }.Where(x => x != null && !x.StartsWith("the ")))
                        if (!string.IsNullOrEmpty(where)) StringAssert.DoesNotContain(where, said, $"{v.id}: where they live is said only when talked to");
                }
        }
    }

    [Test]
    public void TheyStrollAtTwoThirdsOfThePlayersPace()
    {
        var ps = PeopleSettings.Default;
        Assert.AreEqual(3.2f, ps.playerMetresASecond, 1e-4f);
        Assert.AreEqual(3.2f * 2f / 3f, ps.WalkMetresASecond, 1e-4f);
        Assert.AreEqual(ps.WalkMetresASecond * GameDay.Seconds / 24f, ps.MetresAnHour, 0.01f);
        var f = Little("chalk");
        foreach (var p in f.people)
        {
            var d = f.Day(p, 3);
            foreach (var x in d.parts)
                if (x.Walking && x.Metres > 1f && !x.reacts) Assert.That(x.Metres / x.Hours, Is.LessThanOrEqualTo(ps.MetresAnHour * 1.01f), $"{p.name}: a walk no faster than the stroll");
            Assert.That(d.WalkHours, Is.LessThanOrEqualTo(DayPlanner.MostWalkHours(f, p) + 1e-3f), $"{p.name} walks {d.WalkHours:0.00} h");
        }
    }

    [Test]
    public void AFarWorkerWorksAtTheirDoorAndAShortHopIsWalkedStraight()
    {
        var ps = new PeopleSettings { mostWalkHours = 0.05f };
        var f = new Folk(TalkTests.Little("chalk"), ps);
        var p = f.people.First(x => x.work != null && x.age == AgeBand.Grown && (x.work.at - x.home.at).magnitude > 30f);
        var d = f.Day(p, 3);
        Assert.AreEqual(DayPlanner.DoorWork, d.thrift, "the thriftiest day, the work done at home");
        Assert.That(d.Hours(Doing.Work), Is.GreaterThan(4f), "still a day's work");
        Assert.That((d.parts.First(x => x.doing == Doing.Work).at - p.home.at).magnitude, Is.LessThanOrEqualTo(ps.homeSpreadMetres + 0.01f), "at their own door");
        var hop = f.routes.Walk(new Vector2(54f, -10f), new Vector2(54f, -28f), true);
        Assert.AreEqual(2, hop.Count, "next door, walked straight");
    }

    [Test]
    public void TheGiantsHourIsTheSameHourEveryDayForAWorldAndAWatchKeepsEachCityItsOwnWay()
    {
        var giant = CityDays.Of("giant");
        var f = Little("giant", 7);
        float still = giant.StillFrom(7, f.settings.slotHours);
        Assert.AreEqual(still, giant.StillFrom(7, f.settings.slotHours));
        Assert.That(still, Is.InRange(giant.stillEarliest, giant.stillLatest));
        foreach (var p in f.people.Take(40))
            for (int day = 1; day <= 4; day++)
            {
                var doing = f.Day(p, day).DoingAt(still + 0.5f);
                Assert.IsTrue(doing == Doing.Hold || doing == Doing.Asleep, $"{p.name} on day {day} at {still + 0.5f}: {doing}");
            }
        Assert.AreNotEqual(still, giant.StillFrom(8, f.settings.slotHours) == still && giant.StillFrom(9, f.settings.slotHours) == still ? still : float.NaN, "another world, another hour (most seeds)");
        foreach (var id in new[] { "salt", "hulks" })
        {
            var c = CityDays.Of(id);
            Assert.IsNotEmpty(c.watches, id);
            var lf = Little(id);
            int up = lf.people.Count(p => lf.Day(p, 3).DoingAt(1f) == Doing.Watch), asleep = lf.people.Count(p => lf.Day(p, 3).DoingAt(1f) == Doing.Asleep);
            TestContext.Out?.WriteLine($"{id}: at 01:00 {up} keep watch, {asleep} asleep of {lf.people.Count}");
            Assert.That(up, Is.GreaterThan(0), id);
            Assert.That(asleep, Is.GreaterThan(lf.people.Count / 2), id);
        }
        Assert.IsEmpty(CityDays.Of("chalk").watches, "the chalk city all sleeps");
    }

    static readonly CityDay Nocturnal = new CityDay
    {
        id = "nocturnal",
        wake = 17f,
        sleep = 8f,
        work = new[] { new DaySpan(19f, 3f) },
        market = new[] { new DaySpan(23.5f, 1.5f) },
        oldWorkTo = 23f,
        duskFrom = 3.5f,
        duskTo = 7f,
        duskShare = 0.3f,
    };

    [Test]
    public void ANocturnalTownWorksAcrossMidnightAndSleepsByDay()
    {
        var f = new Folk(TalkTests.Little("chalk"), day: Nocturnal);
        var wet = DaySky.Fair();
        wet.signs[0] = TalkSign.Rain;
        int workers = 0, atWorkAfterMidnight = 0, atWorkBeforeMidnight = 0, atMarket = 0;
        foreach (var sky in new[] { DaySky.Fair(), wet })
            foreach (var p in f.people)
                for (int day = 3; day < 6; day++)
                {
                    var d = f.Day(p, day, sky);
                    Holds(f, d, $"{p.name} ({p.trade}) day {day}");
                    var next = f.Day(p, day + 1, sky);
                    Assert.That((d.At(24f) - next.At(0f)).magnitude, Is.LessThan(Close), $"{p.name}: a day ends where the next begins");
                    Assert.AreNotEqual(Doing.Work, d.DoingAt(12f), $"{p.name} works at noon");
                    Assert.That(d.DoingAt(12f), Is.EqualTo(Doing.Asleep).Or.EqualTo(Doing.Home).Or.EqualTo(Doing.Linger), $"{p.name} is up at noon: {d.DoingAt(12f)}");
                    if (d.parts.Any(x => x.doing == Doing.Market && (x.from >= 23f || x.to <= 2f))) atMarket++;
                    if (sky == wet || p.work == null || p.age != AgeBand.Grown) continue;
                    workers++;
                    if (d.DoingAt(1f) == Doing.Work) atWorkAfterMidnight++;
                    if (d.DoingAt(21f) == Doing.Work) atWorkBeforeMidnight++;
                }
        TestContext.Out?.WriteLine($"a nocturnal town: of {workers} grown workers' days {atWorkBeforeMidnight} at work at 21:00 and {atWorkAfterMidnight} at 01:00, under a fair sky; {atMarket} days at the midnight market");
        Assert.That(atWorkBeforeMidnight, Is.GreaterThan(workers / 2), "at work before midnight");
        Assert.That(atWorkAfterMidnight, Is.GreaterThan(workers / 2), "and on after it");
        Assert.That(atMarket, Is.GreaterThan(0), "someone shops at the midnight market");
    }
}
