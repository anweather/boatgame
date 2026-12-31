// Home's weaver on a shore the crew was told of, the promise made of an evening, and the ship (-somebody-comes, PassengerAshore): which shore they choose, that they do there what they came for and are home again however the crew behaves, that a crew bound for one place is asked by whoever wants to go there, and that whoever says "in the morning" stands there at first light.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PassengerAshoreTests
{
    const float Tick = 0.2f;
    const long Trees = 71, Hills = 72;
    static readonly Vector2 AtHome = new(0f, 0f), AtNear = new(4000f, 0f), AtTheTrees = new(0f, 6000f), AtTheHills = new(-7000f, 0f);

    sealed class Sea
    {
        public readonly PassengerVoyage rule;
        public readonly PassengerSeen s = new() { raft = true, hour = 10f, day = 1, seat = PassengerSeats.Rather, atShore = PassengerShores.Home, toTheirs = 12f, boat = "Raft" };
        public readonly List<PassengerSaid> heard = new();

        public Sea(PassengerTold told = null)
        {
            rule = new PassengerVoyage(told ?? PassengerTold.Fresh(), 1);
            s.asks[PassengerShores.Near] = AtNear;
            s.told.Add(new ShoreHeardOf { key = Trees, land = "mangrove", at = AtTheTrees, half = 400f });
            s.told.Add(new ShoreHeardOf { key = Hills, land = "downs", at = AtTheHills, half = 400f });
            Ashore(AtHome);
        }

        public PassengerTold Told => rule.told;

        public PassengerOne Weaver => Told.all[PassengerWords.Weaver];

        public void Ashore(Vector2 at)
        {
            s.at = at + Vector2.right * 6f;
            s.speed = 0f;
            s.crew.Clear();
            for (int i = 0; i < 2; i++) s.crew.Add(new PassengerCrew { id = i, at = at + Vector2.up * (12f + 4f * i), looks = 180f });
        }

        public void Aboard()
        {
            s.crew.Clear();
            s.crew.Add(new PassengerCrew { id = 0, aboard = true, at = s.at, on = new Vector2(0f, -1.3f), steers = true });
            s.crew.Add(new PassengerCrew { id = 1, aboard = true, at = s.at, on = new Vector2(0.8f, 0.9f) });
        }

        public void Passes(double seconds, Action each = null)
        {
            for (double t = 0.0; t < seconds - 1e-6; t += Tick)
            {
                s.real = Tick;
                s.world += Tick;
                each?.Invoke();
                rule.Step(s);
                foreach (var x in Told.said)
                    if (heard.Count == 0 || x.number > heard[^1].number) heard.Add(x);
            }
        }

        public void Hand(bool up)
        {
            var c = s.crew[0];
            (c.raised, c.at) = (up, up ? s.asks[s.atShore] + Vector2.up * 5f : c.at);
            s.crew[0] = c;
        }

        public void TakesThem()
        {
            Passes(2.0);
            Hand(true);
            Passes(0.4);
            Hand(false);
            Passes(14.0);
        }

        public void AtSea()
        {
            Aboard();
            (s.atShore, s.toldHere, s.speed, s.at) = (PassengerShores.Nowhere, 0L, 2f, new Vector2(0f, 2000f));
        }

        public void LiesAt(long shore, Vector2 at)
        {
            (s.toldHere, s.atShore) = (shore, PassengerShores.Nowhere);
            Ashore(at);
        }

        public void LiesAtHome()
        {
            (s.toldHere, s.atShore) = (0L, PassengerShores.Home);
            Ashore(AtHome);
        }

        public PassengerLine Line(int back = 1) => PassengerWords.Named(heard[^back].line);

        public IEnumerable<PassengerSays> Said => heard.Select(h => PassengerWords.Named(h.line).when);
    }

    static Sea OnTheWayThere()
    {
        var sea = new Sea();
        sea.TakesThem();
        Assert.AreEqual(PassengerIs.Aboard, sea.Weaver.at);
        sea.AtSea();
        sea.Passes(20.0);
        return sea;
    }

    [Test]
    public void TheWeaverAsksForAShoreTheCrewWasToldOfAndHasNotWalked()
    {
        var sea = new Sea();
        sea.Passes(1.0);
        Assert.AreEqual(PassengerIs.Asks, sea.Weaver.at);
        Assert.AreEqual(Trees, sea.Told.goal, "the nearer of two never asked of");
        StringAssert.StartsWith("mangrove", sea.Told.want);
        Assert.AreEqual(sea.Told.Want.asks.words, sea.Line().words);
        var walked = new Sea();
        for (int k = 0; k < 2; k++)
        {
            var t = walked.s.told[k];
            t.walked = true;
            walked.s.told[k] = t;
        }
        walked.Passes(300.0);
        Assert.AreEqual(0, walked.heard.Count, "with nothing told of that is new, nobody asks");
    }

    [Test]
    public void TheyGoAshoreDoWhatTheyCameForWaitAndComeHome()
    {
        var sea = OnTheWayThere();
        var want = sea.Told.Want;
        sea.LiesAt(Trees, AtTheTrees);
        sea.Passes(4.0);
        Assert.AreEqual(PassengerIs.ComesAshore, sea.Weaver.at);
        sea.Passes(25.0);
        Assert.AreEqual(PassengerIs.Looks, sea.Weaver.at);
        Assert.AreEqual(want.there.words, sea.Line().words);
        sea.Passes(40.0);
        Assert.AreEqual(PassengerIs.WaitsByHer, sea.Weaver.at);
        sea.Passes(600.0);
        Assert.AreEqual(PassengerIs.WaitsByHer, sea.Weaver.at, "they wait as long as the crew is ashore");
        Assert.AreEqual(1, sea.Said.Count(w => w == PassengerSays.Waits));
        sea.Aboard();
        sea.Passes(20.0);
        Assert.AreEqual(PassengerIs.Aboard, sea.Weaver.at);
        sea.AtSea();
        sea.Passes(30.0);
        sea.Passes(1500.0);
        sea.LiesAtHome();
        sea.Passes(90.0);
        CollectionAssert.AllItemsAreUnique(sea.heard.Select(h => h.line), "there and back nothing is said twice");
        Assert.AreEqual((PassengerIs.Home, PassengerShores.Home), (sea.Weaver.at, sea.Weaver.shore));
        Assert.AreEqual(want.glad ? PassengerSays.MetGlad : PassengerSays.MetNot, sea.Line(2).when);
        Assert.AreEqual(want.after.words, sea.Line().words);
    }

    [Test]
    public void OnTheOtherShoreToldOfTheyFindSomethingToWantAsWell()
    {
        var sea = OnTheWayThere();
        sea.LiesAt(Hills, AtTheHills);
        sea.Passes(4.0);
        Assert.AreEqual(PassengerSays.ThisWillDo, sea.Line().when);
        Assert.AreEqual(Hills, sea.Told.goal);
        StringAssert.StartsWith("downs", sea.Told.want);
        sea.Passes(30.0);
        Assert.AreEqual(sea.Told.Want.there.words, sea.Line().words);
    }

    [Test]
    public void OnTheNearVillagesBeachTheyStayAboardAndSayItOnce()
    {
        var sea = OnTheWayThere();
        (sea.s.atShore, sea.s.speed) = (PassengerShores.Near, 0f);
        sea.Passes(400.0);
        Assert.AreEqual(PassengerIs.Aboard, sea.Weaver.at);
        Assert.AreEqual(1, sea.Said.Count(w => w == PassengerSays.WrongShore));
    }

    [Test]
    public void InTheDarkTheyWaitForTheLightToGoAshore()
    {
        var sea = OnTheWayThere();
        sea.s.hour = 22f;
        sea.LiesAt(Trees, AtTheTrees);
        sea.Passes(100.0);
        Assert.AreEqual(PassengerIs.Aboard, sea.Weaver.at);
        sea.s.hour = 6f;
        sea.Passes(4.0);
        Assert.AreEqual(PassengerIs.ComesAshore, sea.Weaver.at);
    }

    [Test]
    public void WhoeverComesHomeWithTheCrewIsSaidOnceAndFromWhichShore()
    {
        var sea = OnTheWayThere();
        CollectionAssert.IsEmpty(sea.rule.homeAgain);
        sea.LiesAt(Trees, AtTheTrees);
        sea.Passes(120.0);
        sea.Aboard();
        sea.Passes(20.0);
        Assert.AreEqual(PassengerIs.Aboard, sea.Weaver.at);
        sea.AtSea();
        sea.Passes(20.0);
        CollectionAssert.IsEmpty(sea.rule.homeAgain, "not before they are home");
        sea.LiesAtHome();
        sea.Passes(60.0);
        Assert.AreEqual(PassengerIs.Home, sea.Weaver.at);
        CollectionAssert.AreEqual(new[] { (PassengerWords.Weaver, AtTheTrees) }, sea.rule.homeAgain);
    }

    [Test]
    public void ACrewThatLeavesWithoutThemIsCalledAfterAndTheyAreFetchedHome()
    {
        var sea = OnTheWayThere();
        sea.LiesAt(Trees, AtTheTrees);
        sea.Passes(60.0);
        sea.AtSea();
        sea.Passes(5.0);
        Assert.AreEqual(PassengerSays.CallsAfter, sea.Line().when);
        sea.Passes(PassengerVoyage.FetchedAfter);
        Assert.AreEqual((PassengerIs.Home, PassengerShores.Home), (sea.Weaver.at, sea.Weaver.shore));
        CollectionAssert.AreEqual(new[] { (PassengerWords.Weaver, AtTheTrees) }, sea.rule.homeAgain, "home again, with something from there for the wall");
        sea.s.day++;
        sea.LiesAtHome();
        sea.Passes(1.0);
        Assert.AreEqual(PassengerSays.WasLeft, sea.Line().when);
        sea.Passes(8.0);
        Assert.AreEqual(PassengerSays.Asks, sea.Line().when, "and then where to");
    }

    [Test]
    public void ACrewThatComesBackForThemHasThemAboard()
    {
        var sea = OnTheWayThere();
        sea.LiesAt(Trees, AtTheTrees);
        sea.Passes(60.0);
        sea.AtSea();
        sea.Passes(60.0);
        sea.LiesAt(Trees, AtTheTrees);
        sea.Aboard();
        sea.Passes(20.0);
        Assert.AreEqual(PassengerIs.Aboard, sea.Weaver.at);
    }

    [Test]
    public void ALostRaftHasThemHomeWhereverTheyAre()
    {
        var aboard = OnTheWayThere();
        aboard.s.raft = false;
        aboard.Passes(1.0);
        Assert.AreEqual((PassengerIs.Home, PassengerShores.Home), (aboard.Weaver.at, aboard.Weaver.shore));
        var ashore = OnTheWayThere();
        ashore.LiesAt(Trees, AtTheTrees);
        ashore.Passes(60.0);
        ashore.s.raft = false;
        ashore.Passes(PassengerVoyage.FetchedAfter + 2.0);
        Assert.AreEqual((PassengerIs.Home, PassengerShores.Home), (ashore.Weaver.at, ashore.Weaver.shore));
    }

    [Test]
    public void WhoeverWantsToGoWhereTheCrewsParcelGoesAsksFirst()
    {
        var sea = new Sea();
        sea.Told.all[PassengerWords.Keo].voyages = 1;
        sea.s.carriesFor = PassengerShores.Near;
        sea.Passes(1.0);
        Assert.AreEqual(PassengerIs.Asks, sea.Told.all[PassengerWords.NetMender].at);
        var free = new Sea();
        free.Told.all[PassengerWords.Keo].voyages = 1;
        free.Passes(1.0);
        Assert.AreEqual(PassengerIs.Asks, free.Weaver.at);
    }

    [Test]
    public void WithNoHandLiftedOneStandsAsideForTheNext()
    {
        var sea = new Sea();
        sea.Told.all[PassengerWords.Keo].voyages = 1;
        sea.s.comesFrom = 20f;
        sea.Passes(20.0 / PassengerPaces.Runs(PassengerWords.Weaver) + PassengerVoyage.StandsAsideAfter + 2.0);
        Assert.AreEqual(PassengerIs.GoesHome, sea.Weaver.at);
        Assert.AreEqual(PassengerIs.Asks, sea.Told.all[PassengerWords.NetMender].at);
        sea.Passes(60.0);
        Assert.AreEqual(PassengerIs.Home, sea.Weaver.at);
        Assert.AreEqual(PassengerIs.Asks, sea.Told.all[PassengerWords.NetMender].at, "nobody is left to stand aside for");
    }

    [Test]
    public void AnAskBegunAtDuskIsAPromiseHoweverLongTheWayDown()
    {
        var sea = new Sea();
        (sea.s.hour, sea.s.comesFrom) = (21.3f, 45f);
        sea.Passes(1.0);
        sea.s.hour = 22.5f;
        sea.Passes(60.0);
        CollectionAssert.AreEqual(new[] { PassengerSays.InTheMorning }, sea.Said.ToArray());
    }

    [Test]
    public void InTheEveningTheyPromiseTheMorningAndStandThereAtFirstLight()
    {
        var sea = new Sea();
        sea.s.hour = 19.5f;
        sea.Passes(60.0);
        CollectionAssert.AreEqual(new[] { PassengerSays.InTheMorning }, sea.Said.ToArray());
        Assert.AreEqual(PassengerIs.Home, sea.Weaver.at);
        sea.s.crew.Clear();
        (sea.s.hour, sea.s.day) = (4.5f, 2);
        sea.Passes(5.0);
        Assert.AreEqual(PassengerIs.Home, sea.Weaver.at);
        sea.s.hour = 5.3f;
        sea.Passes(300.0);
        Assert.AreEqual(PassengerIs.Asks, sea.Weaver.at, "there before anybody else");
        Assert.IsTrue(sea.Weaver.Bundle);
        Assert.AreEqual(1, sea.heard.Count, "and says nothing to an empty dock");
        sea.Ashore(AtHome);
        sea.Passes(2.0);
        Assert.AreEqual(PassengerSays.Morning, sea.Line().when);
        sea.Passes(10.0);
        Assert.AreEqual(PassengerSays.Asks, sea.Line().when, "and which shore it is");
        sea.TakesThem();
        Assert.AreEqual(PassengerIs.Aboard, sea.Weaver.at);
        Assert.IsFalse(sea.Weaver.Bundle);
    }

    [Test]
    public void NobodyComesDownToAskWhileTheEveningBelongsToSomethingElse()
    {
        var sea = new Sea();
        (sea.s.hour, sea.s.eveningTaken) = (19.5f, true);
        sea.Passes(60.0);
        CollectionAssert.IsEmpty(sea.Said);
        sea.s.eveningTaken = false;
        sea.Passes(60.0);
        CollectionAssert.AreEqual(new[] { PassengerSays.InTheMorning }, sea.Said.ToArray());
    }

    [Test]
    public void WhoeverAskedByDayGoesHomeWhenTheEveningBeginsAndDoesNotTurnRoundAtOnce()
    {
        var sea = new Sea();
        sea.s.hour = PassengerVoyage.AsksTo - 0.1f;
        sea.Passes(5.0);
        Assert.AreEqual(PassengerIs.Asks, sea.Weaver.at);
        int said = sea.Said.Count();
        sea.s.hour = PassengerVoyage.AsksUntil;
        sea.Passes(60.0);
        Assert.AreEqual(PassengerIs.Home, sea.Weaver.at);
        Assert.AreEqual(said, sea.Said.Count());
    }

    [Test]
    public void AHandThatSaidYesInTheEveningNeedsNoSecondOne()
    {
        var sea = new Sea();
        sea.s.hour = 19.5f;
        sea.Passes(2.0);
        sea.Hand(true);
        sea.Passes(0.4);
        sea.Hand(false);
        sea.Passes(30.0);
        CollectionAssert.AreEqual(new[] { PassengerSays.InTheMorning, PassengerSays.Agreed }, sea.Said.ToArray());
        Assert.AreEqual(PassengerIs.Home, sea.Weaver.at);
        (sea.s.hour, sea.s.day) = (5.6f, 2);
        sea.Passes(30.0);
        Assert.AreEqual(PassengerIs.Asks, sea.Weaver.at, "not before anybody goes to the raft");
        sea.Aboard();
        var c = sea.s.crew[0];
        c.at = sea.s.at;
        sea.s.crew[0] = c;
        sea.Passes(20.0);
        Assert.AreEqual(PassengerIs.Aboard, sea.Weaver.at);
    }

    [Test]
    public void APromiseIsKeptThroughASaveAndLapsesWithTheMorning()
    {
        var sea = new Sea();
        sea.s.hour = 19.5f;
        sea.Passes(60.0);
        Assert.IsTrue(PassengerTold.TryRead(sea.Told.Text(), out var told));
        told.BeginsAgain(900.0);
        var again = new Sea(told);
        (again.s.hour, again.s.day, again.s.world) = (5.3f, 2, 900.0);
        again.Passes(1.0);
        Assert.AreEqual(PassengerIs.Asks, again.Weaver.at);
        again.s.hour = PassengerVoyage.PromisedTo + 0.1f;
        again.Passes(1.0);
        Assert.AreEqual(PassengerIs.Home, again.Weaver.at);
    }

    [Test]
    public void ASaveOpenedAtAnySecondOnAToldShoreEndsAtHome()
    {
        var sea = OnTheWayThere();
        var texts = new HashSet<string>();
        void Keeps() => texts.Add(sea.Told.Text());
        sea.LiesAt(Trees, AtTheTrees);
        sea.Passes(80.0, Keeps);
        sea.Aboard();
        sea.Passes(20.0, Keeps);
        foreach (string text in texts)
        {
            Assert.IsTrue(PassengerTold.TryRead(text, out var told), text);
            Assert.AreEqual(text, told.Text());
            told.BeginsAgain(5000.0);
            foreach (bool there in new[] { true, false })
            {
                Assert.IsTrue(PassengerTold.TryRead(told.Text(), out var one));
                var again = new Sea(one);
                again.s.world = 5000.0;
                again.LiesAt(there ? Trees : 0L, AtTheTrees);
                again.Passes(5.0);
                again.Aboard();
                again.Passes(30.0);
                again.AtSea();
                again.Passes(PassengerVoyage.FetchedAfter + 5.0);
                again.LiesAtHome();
                again.Passes(100.0);
                if (one.Toward(PassengerWords.Weaver) == PassengerShores.Told && again.Weaver.at == PassengerIs.Aboard) continue;
                Assert.AreEqual((PassengerIs.Home, PassengerShores.Home), (again.Weaver.at, again.Weaver.shore), text);
            }
        }
    }

    [Test]
    public void OnTheShipNobodyFallsInAndNoChildHasTheWheel()
    {
        var told = PassengerTold.Fresh();
        var sea = new Sea(told);
        sea.s.told.Clear();
        (told.all[PassengerWords.Keo].at, told.all[PassengerWords.Keo].shore, sea.s.railed) = (PassengerIs.Stays, PassengerShores.Home, true);
        sea.TakesThem();
        Assert.AreEqual(PassengerIs.Aboard, told.all[PassengerWords.Keo].at);
        Assert.IsTrue(told.railed);
        sea.AtSea();
        sea.Passes(900.0, () => Assert.That(told.does, Is.Not.EqualTo(PassengerDoes.AtTheRudder)));
        for (int k = 0; k < 2000 && told.does != PassengerDoes.Stands; k++) sea.Passes(Tick);
        sea.s.heel = 32f;
        sea.Passes(5.0);
        Assert.AreEqual(PassengerIs.Aboard, told.all[PassengerWords.Keo].at);
        CollectionAssert.DoesNotContain(sea.Said.ToList(), PassengerSays.Rudder);
    }

    [Test]
    public void OnTheShipTheySitWhereNobodyElseDoes()
    {
        var taken = new List<(Vector2, float)>();
        foreach (var _ in PassengerSeats.OnTheShip)
        {
            var seat = PassengerSeats.FreeOnTheShip(taken);
            foreach (var (at, _) in taken) Assert.Greater((at - seat).magnitude, 0.5f);
            taken.Add((seat, 0.1f));
        }
    }

    [Test]
    public void EveryLandHasSomethingToWantAndEveryWantItsThreeLines()
    {
        foreach (string land in new[] { "palms", "downs", "jungle", "thorn", "mangrove", "pines", "moor", "ice", "cone", "organ", "bamboo", "fungus", "salt", "whalefall", "glass", "rust", "dryreef", "geode", "ashgarden", "birdmount", PassengerWants.AnyLand })
            Assert.Greater(PassengerWants.Of(land).Count, 0, land);
        Assert.IsTrue(PassengerWants.All.Any(w => !w.glad) && PassengerWants.All.Count(w => w.glad) > PassengerWants.All.Count(w => !w.glad));
        foreach (var want in PassengerWants.All)
            foreach (var line in new[] { want.asks, want.there, want.after })
                Assert.AreSame(line, PassengerWords.Named(line.name));
    }

    static Sea AskedFor(string good)
    {
        var sea = new Sea();
        sea.s.told.Clear();
        sea.s.told.Add(new ShoreHeardOf { key = Trees, land = good, good = good, at = AtTheTrees, half = 400f, walked = true });
        return sea;
    }

    [TestCase(PassengerWants.Flax, PassengerWords.Weaver)]
    [TestCase(PassengerWants.Resin, PassengerWords.Wright)]
    public void WhoeverAskedTheBoardForItComesAndChoosesItEvenWhereTheCrewHasBeen(string good, int who)
    {
        var sea = AskedFor(good);
        sea.Passes(1.0);
        Assert.AreEqual(PassengerIs.Asks, sea.Told.all[who].at);
        Assert.AreEqual(good, sea.Told.Want.good);
        sea.TakesThem();
        Assert.AreEqual(PassengerIs.Aboard, sea.Told.all[who].at);
        sea.AtSea();
        sea.Passes(20.0);
        sea.LiesAt(Trees, AtTheTrees);
        sea.Passes(120.0);
        CollectionAssert.Contains(sea.Said.ToList(), PassengerSays.There);
        Assert.AreEqual(PassengerIs.WaitsByHer, sea.Told.all[who].at);
        Assert.IsTrue(sea.Told.brings);
    }

    [Test]
    public void NobodyAsksForWhatTheBoardWasNotPromised()
    {
        var sea = new Sea();
        sea.Passes(300.0);
        Assert.AreEqual(PassengerIs.Home, sea.Told.all[PassengerWords.Wright].at);
        Assert.IsNull(sea.Told.Want?.good);
    }
}
