// People as a player meets them (D50, K31, K32), where no other test looks: nodded to once however late the day, left with a word, an ask not offered twice, the one talked to kept, a hand pointing past what is too near; who goes hungry and what they want for it, what a debt and a shortage pay; who gives an ask; what is nearest in a town; and a murmur's words counted and spaced as said.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TalkAsLivedTests
{
    static readonly TalkSettings S = TalkSettings.Default;
    const double Late = 50000.0;

    static Talker Someone(out Hearer near, string voice = "chalk")
    {
        near = new Hearer { id = 0, at = new Vector2(0f, 28f), facing = Vector2.up };
        return new Talker(Townsfolk.Of(TalkTests.Little(voice))[7], new Vector2(0f, 30f));
    }

    static List<TalkSaid> Over(Talker talker, double from, double seconds, params Hearer[] all)
    {
        var said = new List<TalkSaid>();
        for (double t = from; t < from + seconds; t += 0.5) said.AddRange(talker.Step(t, all, S));
        return said;
    }

    static List<TalkSaid> Wave(Talker talker, Hearer who, double now, params Hearer[] all)
    {
        who.waving = true;
        var said = talker.Step(now, all, S);
        who.waving = false;
        return said;
    }

    [Test]
    public void SomeoneLookedAtNodsOnceAndAgainOnlyAfterTenMinutes()
    {
        var talker = Someone(out var a);
        Assert.AreEqual(1, Over(talker, Late, 590.0, a).Count(x => x.line.kind == TalkKind.Nod));
        Assert.AreEqual(1, Over(talker, Late + 590.0, 60.0, a).Count(x => x.line.kind == TalkKind.Nod));
    }

    [Test]
    public void WalkingOffTheFirstTimeIsMetWithALeaveTaking()
    {
        var talker = Someone(out var a);
        Wave(talker, a, Late, a);
        Assert.AreEqual(0, talker.talkingTo);
        a.at = new Vector2(0f, 22f);
        var said = talker.Step(Late + 2.0, new List<Hearer> { a }, S);
        Assert.AreEqual(1, said.Count);
        Assert.AreEqual(TalkKind.LeaveTaking, said[0].line.kind);
        Assert.AreEqual(-1, talker.talkingTo);
    }

    [Test]
    public void AnotherPlayersWaveDoesNotTakeThePersonFromTheOneTheyTalkTo()
    {
        var talker = Someone(out var a);
        var b = new Hearer { id = 1, at = new Vector2(0f, 32f), facing = Vector2.down };
        Wave(talker, a, Late, a, b);
        Wave(talker, b, Late + 1.0, a, b);
        Assert.AreEqual(0, talker.talkingTo);
    }

    [Test]
    public void AnAskAlreadyTakenIsNotOfferedAgain()
    {
        var talker = Someone(out var a);
        talker.ask = new Ask { id = "4242:1:0", archetype = "weather", giver = 4242, state = AskState.Taken };
        Wave(talker, a, Late, a);
        Assert.IsFalse(Over(talker, Late + 0.5, 30.0, a).Any(x => x.line.kind == TalkKind.Ask));
        Assert.IsFalse(talker.tokenOut);
    }

    [Test]
    public void SomeoneWithAReasonAndNobodyPassingKeepsItToThemselves()
    {
        var talker = Someone(out var a);
        talker.reason = "The nets want mending.";
        a.at = new Vector2(0f, -200f);
        Assert.IsEmpty(Over(talker, Late, 5.0, a));
    }

    [Test]
    public void AHandPointsAtThePlaceItPointsToFromWhereverThePlayerStandsAndPastOneRightBesideThem()
    {
        var talker = Someone(out var a);
        var town = talker.who.town;
        a.at = new Vector2(38f, 60f);
        a.facing = Vector2.left;
        Assert.AreSame(town.Spot(TalkSpotKind.Inn), talker.Pointed(a, S));
        a.at = new Vector2(8f, 57f);
        a.facing = Vector2.up;
        Assert.AreSame(town.Spot(TalkSpotKind.Great), talker.Pointed(a, S), "the inn is three metres off: the hall beyond it");
        a.facing = Vector2.right;
        Assert.AreSame(town.Spot(TalkSpotKind.Market), talker.Pointed(a, S), "at nothing: the market");
    }

    static Settlement Stocked(int coconuts, int mackerel, int flax = 1000, int salt = 1000)
    {
        var s = new Settlement(4242, SettlementKind.Village, 60, new[] { "coconut", "flax" }, new[] { "mackerel" });
        foreach (var g in s.chest.goods.Keys.ToList()) s.chest.Take(g, s.Stock(g));
        s.chest.Add("coconut", coconuts);
        s.chest.Add("mackerel", mackerel);
        s.chest.Add("flax", flax);
        s.chest.Add("salt", salt);
        s.chest.Add("resin", 1000);
        s.chest.Add("timber", 1000);
        return s;
    }

    static Folk Townspeople()
    {
        var town = TalkTests.Little("chalk");
        for (int k = 0; k < town.homes.Count; k += 2) town.homes[k].poor = true;
        return new Folk(town);
    }

    static Need Hunger(Folk folk, Person p, Settlement s) => Needs.Of(folk, p, 3, DaySky.Fair(), s).Find(n => n.kind == NeedKind.Hungry);

    [Test]
    public void UnderADaysFoodThePoorGoHungryFirstAndUnderHalfOfItEveryone()
    {
        var folk = Townspeople();
        var housed = folk.people.Where(p => p.home != null).ToList();
        Assert.IsTrue(housed.All(p => Hunger(folk, p, Stocked(50, 10)) == null), "sixty people, sixty to eat");
        Assert.IsTrue(housed.All(p => (Hunger(folk, p, Stocked(40, 10)) != null) == p.home.poor), "fifty to eat");
        Assert.IsTrue(housed.All(p => Hunger(folk, p, Stocked(20, 5)) != null), "twenty-five to eat");
    }

    [Test]
    public void TheHungryWantTwoForEachOfTheirHousehold()
    {
        var folk = Townspeople();
        var p = folk.people.First(x => x.home != null && folk.HouseholdOf(x).Count > 1);
        var hunger = Hunger(folk, p, Stocked(10, 10));
        Assert.AreEqual(2 * folk.HouseholdOf(p).Count, hunger.count);
        Assert.IsTrue(Goods.Food(hunger.good) || hunger.good == "mackerel", hunger.good);
    }

    [Test]
    public void AWorkerShortOfWhatTheirTradeUsesAsksForWhatIsMissingAndNeverMoreThanTen()
    {
        var folk = Townspeople();
        var weaver = folk.people.First(p => p.job == Job.Weaver && p.age != AgeBand.Child);
        Need Short(int flax) => Needs.Of(folk, weaver, 3, DaySky.Fair(), Stocked(500, 500, flax)).Find(n => n.kind == NeedKind.Short);
        int week = Market.NeedAWeek(Stocked(0, 0), "flax");
        Assert.Greater(week, 20);
        Assert.IsNull(Short(week / 2 + 1), "over half a week's flax: they manage");
        Assert.AreEqual(10, Short(0).count);
        Assert.AreEqual("flax", Short(0).good);
    }

    [Test]
    public void AnAskForGoodsPaysHalfAgainTheirWorthAndADebtFetchedPaysHalfOfIt()
    {
        var folk = Townspeople();
        var ps = folk.settings;
        var p = folk.people[3];
        var flax = Needs.AskOf(p, new Need { kind = NeedKind.Short, good = "flax", count = 6 }, 5, ps);
        Assert.AreEqual(27, flax.reward.coins, "six flax at three, and half again");
        Assert.AreEqual(1, flax.reward.standing);
        Assert.AreEqual(7 * GameDay.Seconds, flax.until, 1e-6, "two days to bring it");
        var debt = Needs.AskOf(p, new Need { kind = NeedKind.Owed, debtor = folk.people[4], count = 24 }, 5, ps);
        Assert.AreEqual(12, debt.reward.coins);
        Assert.IsTrue(double.IsPositiveInfinity(debt.until), "a debt waits");
        var journal = new Journal();
        journal.Take(debt, 0);
        string what = Needs.DebtOf(folk.people[4]);
        journal.Record(new Deed(DeedKind.Got, what, 4242, 1, 1.0));
        journal.Record(new Deed(DeedKind.Gave, what, 4242, 1, 2.0));
        Assert.AreEqual(AskState.Done, debt.state, "got from the one, given to the other");
    }

    [Test]
    public void ATownsBoardAsksForEachMissingGoodOnce()
    {
        var folk = Townspeople();
        var board = Needs.Board(folk, 3, DaySky.Fair(), Stocked(20, 0, 0, 0));
        Assert.AreEqual(folk.settings.asksADay, board.Count);
        Assert.AreEqual(1, board.Count(a => a.need.kind == NeedKind.Hungry), "one asks for food, not everyone hungry");
        Assert.AreEqual(board.Count, board.Select(a => a.ask.id).Distinct().Count());
        Assert.IsTrue(board.All(a => a.who.age != AgeBand.Child));
    }

    static Ask Wanting(string kind, string what, int n)
    {
        var a = new Ask { id = $"4242:{n}:{kind}", archetype = kind, giver = 4242 };
        a.steps.Add(new AskStep { kind = DeedKind.Gave, what = what, where = 4242 });
        return a;
    }

    [Test]
    public void ACookAsksForFoodAndNotAlwaysTheSamePersonAsksForAThing()
    {
        var folk = Townspeople();
        var cooks = new HashSet<Person>();
        var weavers = new HashSet<Person>();
        for (int n = 0; n < 40; n++)
        {
            var cook = AskGivers.GiverOf(folk.people, Wanting("fetch", "tuna", n), folk.settings);
            Assert.AreEqual(Job.Cook, cook.job);
            cooks.Add(cook);
            weavers.Add(AskGivers.GiverOf(folk.people, Wanting("fetch", "flax", n), folk.settings));
        }
        Assert.IsTrue(weavers.All(w => w.job == Job.Weaver && w.age != AgeBand.Child));
        int all = folk.people.Count(p => p.job == Job.Weaver && p.age != AgeBand.Child);
        Assert.Greater(all, 2);
        Assert.Greater(weavers.Count, all / 2, "the ask picks among them");
    }

    [Test]
    public void ABeastIsDrivenOffForOneWhoseGroundItTroubles()
    {
        var town = TalkTests.Little("chalk");
        town.spots.Add(new TalkSpot { kind = TalkSpotKind.Works, zone = TalkZone.Waterfront, name = "the net loft", at = new Vector2(10f, -90f) });
        var people = Townsfolk.Of(town);
        bool Troubled(Person p) => p.work != null && p.work.zone == TalkZone.Waterfront && (p.job == Job.Fisher || p.job == Job.Gatherer);
        Assert.IsTrue(people.Any(Troubled));
        Assert.IsTrue(people.Any(p => p.job == Job.Fisher && !Troubled(p)), "and others who fish and are not troubled");
        for (int n = 0; n < 30; n++) Assert.IsTrue(Troubled(AskGivers.GiverOf(people, Wanting("hunt", "wolf", n))));
    }

    [Test]
    public void TheNearestPlaceStreetAndQuarterAreTheNearest()
    {
        var town = TalkTests.Little("chalk");
        Assert.AreEqual("Ker's inn", town.NearestSpot(new Vector2(6f, 50f)).name);
        Assert.AreEqual("Fal's smithy", town.NearestSpot(new Vector2(-60f, -20f)).name);
        Assert.AreEqual("the quay", town.NearestSpot(new Vector2(6f, 50f), fits: s => s.kind == TalkSpotKind.Quay).name);
        Assert.IsNull(town.NearestSpot(new Vector2(500f, 500f), 100f));
        Assert.AreEqual("the lane", town.NearestStreet(new Vector2(56f, -60f)).TalkSaid);
        Assert.AreEqual("High Street", town.NearestStreet(new Vector2(56f, -60f), named: true).TalkSaid, "of those with a name");
        Assert.AreEqual("Cross Street", town.NearestStreet(new Vector2(-70f, 20f)).TalkSaid);
        Assert.AreEqual("Lomu Rows", town.QuarterAt(new Vector2(40f, -30f)));
        Assert.AreEqual("Tavar Hill", town.QuarterAt(new Vector2(10f, 60f)));
        Assert.AreEqual(20f, town.streets[1].Distance(new Vector2(-70f, 20f)), 1e-3f);
        Assert.AreEqual(50f, town.streets[0].Distance(new Vector2(30f, 140f)), 1e-3f, "from its end");
    }

    [Test]
    public void AnIslandNobodyHereHasANameForIsTheIslandOverThere()
    {
        var town = TalkTests.Little("chalk");
        Assert.AreEqual("Tavik", town.NameOf(4242));
        Assert.AreEqual("Eastisle", town.NameOf(2));
        Assert.AreEqual("the island over there", town.NameOf(77));
        town.names.Clear();
        Assert.AreEqual("Eastisle", town.NameOf(2), "a neighbour's own name");
    }

    [Test]
    public void AWordIsMurmuredInItsSyllables()
    {
        foreach (var (word, count) in new[] { ("sea", 1), ("stone", 1), ("harbour", 2), ("little", 2), ("quayside", 2), ("thirty-two", 3), ("--", 0) })
            Assert.AreEqual(count, Murmur.Syllables(word), word);
    }

    [Test]
    public void AMurmurPausesBetweenItsWordsAndLongerBetweenItsSentences()
    {
        var p = Townsfolk.Of(TalkTests.Little("chalk"))[7];
        var m = p.CityVoice.murmur;
        Assert.AreEqual(0f, m.lead);
        var beats = Murmur.Of(new TalkLine { who = p, words = "Good sea. Come back.", moment = 9 });
        Assert.AreEqual(4, beats.Count);
        Assert.AreEqual(m.before, beats[0].at, 1e-4f);
        Assert.AreEqual(m.wordGap, beats[1].at - beats[0].End, 1e-4f);
        Assert.AreEqual(m.sentenceGap, beats[2].at - beats[1].End, 1e-4f);
        Assert.AreEqual(m.wordGap, beats[3].at - beats[2].End, 1e-4f);
    }

    [Test]
    public void ChildrenSpeakHighTheOldLowAndNoTwoSyllablesAreQuiteAsLong()
    {
        var people = Townsfolk.Of(TalkTests.Little("chalk"));
        foreach (var p in people)
        {
            float middle = p.age == AgeBand.Child ? 5f : p.age == AgeBand.Old ? -2f : 0f;
            Assert.AreEqual(middle, Murmur.PitchOf(p), 1.5f, p.ToString());
        }
        var m = people[7].CityVoice.murmur;
        var lengths = Enumerable.Range(0, 60).SelectMany(k => Murmur.Of(new TalkLine { who = people[7], words = "Good sea come back", moment = k })).Select(b => b.seconds / m.syllable).ToList();
        Assert.That(lengths.Min(), Is.InRange(1f - m.spread, 1f - 0.8f * m.spread));
        Assert.That(lengths.Max(), Is.InRange(1f + 0.8f * m.spread, 1f + m.spread));
    }

    [Test]
    public void ASailIsSaidAsAMorningsHalfADaysADaysOrSomeDays()
    {
        StringAssert.StartsWith("a morning's sail", Directions.Sail(0.7f, S));
        StringAssert.StartsWith("half a day", Directions.Sail(1f, S));
        StringAssert.StartsWith("a day", Directions.Sail(2f, S));
        StringAssert.StartsWith("two days", Directions.Sail(4f, S));
        StringAssert.StartsWith("six days", Directions.Sail(20f, S));
    }

    [Test]
    public void ARisingWindIsDangerAsAStormIsAndRainAndCalmAreNot()
    {
        foreach (var (sign, danger) in new[] { (TalkSign.Storm, true), (TalkSign.WindRising, true), (TalkSign.Fair, false), (TalkSign.Rain, false), (TalkSign.Calm, false) })
        {
            var sky = DaySky.Fair();
            Assert.IsTrue(float.IsPositiveInfinity(sky.FirstDanger()));
            sky.signs[14] = sign;
            Assert.AreEqual(danger ? 14f : float.PositiveInfinity, sky.FirstDanger(), sign.ToString());
            Assert.AreEqual(sign, sky.At(14.9f));
        }
        var night = DaySky.Fair();
        night.creature[23] = true;
        Assert.IsTrue(night.CreatureAt(24f), "midnight is the day's last hour");
    }

    [Test]
    public void ADaysWalkIsTheSumOfItsWalks()
    {
        var folk = Townspeople();
        var day = folk.Day(folk.people.First(p => p.home != null && p.work != null && !p.atDoor && p.age == AgeBand.Grown), 2);
        var walks = day.parts.Where(p => p.Walking).ToList();
        Assert.Greater(walks.Count, 1);
        float sum = 0f;
        foreach (var w in walks)
            for (int k = 1; k < w.path.Count; k++) sum += (w.path[k] - w.path[k - 1]).magnitude;
        Assert.Greater(sum, 10f);
        Assert.AreEqual(sum, day.WalkMetres, 0.5f);
    }
}
