// Somebody who comes along on the raft (-somebody-comes): who asks and when, what comes of a hand and of none, what they do for what is there, the silence between two things said, the child's hand on the rudder, a fall and how it ends, and that every voyage ends well: a raft gone or left, another shore, a turn back, a friend who leaves, a save opened at any second of it.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PassengerVoyageTests
{
    const float Tick = 0.2f;
    static readonly Vector2 AtHome = new(0f, 0f), AtNear = new(4000f, 0f);

    sealed class Sea
    {
        public PassengerVoyage rule;
        public PassengerSeen s = new() { raft = true, hour = 10f, day = 1, heading = 270f, seat = PassengerSeats.Rather };
        public readonly List<(double at, PassengerSaid said)> heard = new();
        int number;

        public Sea(PassengerTold told = null)
        {
            rule = new PassengerVoyage(told ?? PassengerTold.Fresh(), 1);
            s.asks[PassengerShores.Home] = AtHome;
            s.asks[PassengerShores.Near] = AtNear;
            LiesAt(PassengerShores.Near);
            Crew(new PassengerCrew { id = 0, at = AtNear + Vector2.up * 5f }, new PassengerCrew { id = 1, at = AtNear + Vector2.up * 9f });
        }

        public PassengerTold Told => rule.told;

        public PassengerOne Keo => Told.all[PassengerWords.Keo];

        public PassengerOne Old => Told.all[PassengerWords.NetMender];

        public void LiesAt(int shore)
        {
            s.atShore = shore;
            s.speed = 0f;
            if (shore != PassengerShores.Nowhere) s.at = s.asks[shore] + Vector2.right * 6f;
        }

        public void Crew(params PassengerCrew[] crew)
        {
            s.crew.Clear();
            s.crew.AddRange(crew);
        }

        public void Change(int i, Func<PassengerCrew, PassengerCrew> to) => s.crew[i] = to(s.crew[i]);

        public void Passes(double seconds, Action each = null)
        {
            for (double t = 0.0; t < seconds - 1e-6; t += Tick)
            {
                s.real = Tick;
                s.world += Tick;
                each?.Invoke();
                rule.Step(s);
                foreach (var x in rule.told.said.Where(x => x.number > number).ToList())
                {
                    heard.Add((s.world, x));
                    number = x.number;
                }
            }
        }

        public void Boards()
        {
            Passes(2.0);
            Change(0, c => { (c.raised, c.looks) = (true, 180f); return c; });
            Passes(12.0);
            Change(0, c => { c.raised = false; return c; });
            Assert.AreEqual(PassengerIs.Aboard, Told.all[Told.Along].at);
        }

        public void SetsOut()
        {
            Boards();
            SetsOutAgain();
        }

        public void SetsOutAgain()
        {
            Crew(new PassengerCrew { id = 0, aboard = true, on = new Vector2(0f, -1.3f), steers = true }, new PassengerCrew { id = 1, aboard = true, on = new Vector2(0.8f, 0.9f) });
            (s.atShore, s.speed, s.at) = (PassengerShores.Nowhere, 2f, AtNear + Vector2.left * 400f);
        }

        public void Sails() => s.at += Vector2.left * (2f * Tick);

        public IEnumerable<PassengerSays> Said => heard.Select(h => PassengerWords.Named(h.said.line).when);
    }

    [Test]
    public void TheChildAsksOnceAndOnceMoreAndNobodyIsCross()
    {
        var sea = new Sea();
        sea.Passes(200.0);
        CollectionAssert.AreEqual(new[] { PassengerSays.Asks, PassengerSays.AsksOnce }, sea.Said.ToArray());
        Assert.AreEqual(PassengerIs.Home, sea.Keo.at);
        sea.Passes(600.0);
        Assert.AreEqual(2, sea.heard.Count, "not again that day");
        sea.s.day++;
        sea.Passes(1.0);
        Assert.AreEqual(PassengerIs.Asks, sea.Keo.at);
        Assert.AreNotEqual(sea.heard[0].said.line, sea.heard[2].said.line);
    }

    [TestCase(22f, 1, true, false)]
    [TestCase(10f, 1, false, false)]
    [TestCase(10f, -1, true, false)]
    [TestCase(10f, 1, true, true)]
    public void NobodyAsksByNightNorWithNoRaftThereNorBeforeAStorm(float hour, int shore, bool raft, bool storm)
    {
        var sea = new Sea();
        (sea.s.hour, sea.s.atShore, sea.s.raft, sea.s.storm) = (hour, shore, raft, storm);
        sea.Passes(100.0);
        Assert.AreEqual(0, sea.heard.Count);
    }

    [Test]
    public void TheOldOneAsksOnlyOnceTheChildHasBeenAcross()
    {
        var sea = new Sea();
        sea.LiesAt(PassengerShores.Home);
        sea.Crew(new PassengerCrew { id = 0, at = AtHome + Vector2.up * 4f });
        sea.Passes(60.0);
        Assert.AreEqual(0, sea.heard.Count);
        (sea.Keo.voyages, sea.Keo.shore, sea.Keo.at, sea.Keo.cameOn) = (1, PassengerShores.Home, PassengerIs.Stays, 1);
        sea.Passes(1.0);
        Assert.AreEqual(PassengerIs.Asks, sea.Old.at);
        Assert.AreEqual(PassengerIs.Stays, sea.Keo.at);
    }

    [Test]
    public void AHandRaisedToSomebodyElseTakesNobodyAboard()
    {
        var sea = new Sea();
        sea.Passes(2.0);
        sea.Change(0, c => { (c.raised, c.looks) = (true, 60f); return c; });
        sea.Passes(5.0);
        Assert.AreEqual(PassengerIs.Asks, sea.Keo.at);
        sea.Change(0, c => { c.looks = 180f; return c; });
        sea.Passes(1.0);
        Assert.AreEqual(PassengerIs.Boards, sea.Keo.at);
    }

    [Test]
    public void NobodyIsLeftBehindWhenTheWholeVillageSailsAway()
    {
        var sea = new Sea();
        (sea.Keo.at, sea.Keo.shore) = (PassengerIs.Stays, PassengerShores.Home);
        Assert.IsTrue(sea.rule.TheVillageHasGone(10.0));
        Assert.AreEqual((PassengerIs.Home, PassengerShores.Near), (sea.Keo.at, sea.Keo.shore));
        Assert.IsFalse(sea.rule.TheVillageHasGone(11.0));
        var aboard = new Sea();
        aboard.SetsOut();
        Assert.IsFalse(aboard.rule.TheVillageHasGone(100.0));
        Assert.AreEqual(PassengerIs.Aboard, aboard.Keo.at);
    }

    [Test]
    public void ARaftThatLeavesWithoutThemLeavesNobodyWaiting()
    {
        var sea = new Sea();
        sea.Passes(3.0);
        Assert.AreEqual(PassengerIs.Asks, sea.Keo.at);
        sea.s.atShore = PassengerShores.Nowhere;
        sea.Passes(1.0);
        Assert.AreEqual(PassengerSays.SheDrifts, sea.Said.Last());
        sea.Passes(PassengerVoyage.GoesAfter + 1.0);
        Assert.AreEqual(PassengerIs.Home, sea.Keo.at);
    }

    static void Drifts(Sea sea) => (sea.s.atShore, sea.s.at) = (PassengerShores.Nowhere, AtNear + Vector2.right * 60f);

    [Test]
    public void WhoeverAskedSaysSoWhenTheRaftDriftsOffLooksAfterItAndComesAgainOnceItIsBack()
    {
        var sea = new Sea();
        sea.Passes(20.0);
        CollectionAssert.AreEqual(new[] { PassengerSays.Asks }, sea.Said.ToArray());
        Drifts(sea);
        sea.Passes(2.0);
        CollectionAssert.AreEqual(new[] { PassengerSays.Asks, PassengerSays.SheDrifts }, sea.Said.ToArray());
        Assert.AreEqual(PassengerIs.Asks, sea.Keo.at, "they stand and look after it");
        sea.Passes(30.0);
        Assert.AreEqual(PassengerIs.Home, sea.Keo.at);
        Assert.AreEqual(2, sea.heard.Count, "said once");
        sea.LiesAt(PassengerShores.Near);
        sea.Passes(5.0);
        Assert.AreEqual(PassengerIs.Asks, sea.Keo.at, "the same day");
        sea.Boards();
    }

    [Test]
    public void ARaftFetchedBackAtOnceFindsThemStillThere()
    {
        var sea = new Sea();
        sea.Passes(20.0);
        Drifts(sea);
        sea.Passes(3.0);
        sea.LiesAt(PassengerShores.Near);
        sea.Passes(1.0);
        Assert.AreEqual(PassengerIs.Asks, sea.Keo.at);
        sea.Boards();
    }

    [Test]
    public void ACrewThatSailsOffIsToldNothingOfDrifting()
    {
        var sea = new Sea();
        sea.Passes(20.0);
        sea.Crew(new PassengerCrew { id = 0, aboard = true, on = new Vector2(0f, -1.3f), steers = true }, new PassengerCrew { id = 1, aboard = true, on = new Vector2(0.8f, 0.9f) });
        Drifts(sea);
        sea.Passes(30.0);
        CollectionAssert.DoesNotContain(sea.Said.ToArray(), PassengerSays.SheDrifts);
        Assert.AreEqual(PassengerIs.Home, sea.Keo.at);
    }

    [Test]
    public void OneThingIsSaidInTwoOrThreeMinutesAndNoneTwice()
    {
        var sea = new Sea();
        sea.SetsOut();
        for (int k = 0; k < 40; k++) sea.s.sights.Add(SeaSight.Of(k % 3 == 0 ? SeaSightKind.Seals : SeaSightKind.Rock, 100 + k, sea.s.at + new Vector2(-300f * (k + 1), 60f), 3f));
        sea.heard.Clear();
        sea.Passes(20 * 60.0, sea.Sails);
        var at = sea.heard.Select(h => h.at).ToList();
        Assert.That(at.Count, Is.InRange(6, 11));
        for (int k = 1; k < at.Count; k++) Assert.GreaterOrEqual(at[k] - at[k - 1], PassengerVoyage.QuietFrom - PassengerVoyage.SightsSooner - 1.0, $"{sea.heard[k - 1].said.line}, {sea.heard[k].said.line}");
        Assert.AreEqual(at.Count, sea.heard.Select(h => h.said.line).Distinct().Count());
    }

    [Test]
    public void TheyPointAtWhatIsTrulyThereAndAtNothingSomebodyHasLookedAt()
    {
        var sea = new Sea();
        sea.SetsOut();
        var rock = SeaSight.Of(SeaSightKind.Rock, 7, sea.s.at + new Vector2(-900f, 300f), 4f);
        var seals = SeaSight.Of(SeaSightKind.Seals, 8, sea.s.at + new Vector2(-950f, -150f), 2f);
        sea.s.sights.AddRange(new[] { rock, seals });
        sea.Passes(200.0, () =>
        {
            sea.Sails();
            var way = seals.at - sea.s.at;
            sea.Change(1, c => { c.looks = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg; return c; });
        });
        CollectionAssert.Contains(sea.Said.ToList(), PassengerSays.Rock);
        CollectionAssert.DoesNotContain(sea.Said.ToList(), PassengerSays.Seals);
        Assert.AreEqual(rock.at, sea.Told.sightAt);
    }

    [Test]
    public void ASightThatComesTooSoonAfterAWordIsPointedAtInSilence()
    {
        var sea = new Sea();
        sea.SetsOut();
        sea.Passes(PassengerVoyage.FirstAfter + 1.0);
        int said = sea.heard.Count;
        sea.Passes(PassengerVoyage.ArmAfter + 1.0);
        sea.s.sights.Add(SeaSight.Of(SeaSightKind.Rock, 7, sea.s.at + new Vector2(-600f, 100f), 4f));
        sea.Passes(1.0);
        Assert.AreEqual(PassengerDoes.Points, sea.Told.does);
        Assert.AreEqual(said, sea.heard.Count);
        sea.Passes(PassengerVoyage.PointsFor + 2.0);
        Assert.AreNotEqual(PassengerDoes.Points, sea.Told.does, "once");
    }

    [Test]
    public void NothingIsPointedAtByNightOrThroughAFog()
    {
        foreach (bool night in new[] { true, false })
        {
            var sea = new Sea();
            sea.SetsOut();
            if (night) sea.s.hour = 22f;
            else sea.s.seesTo = 90f;
            sea.s.sights.Add(SeaSight.Of(SeaSightKind.Rock, 7, sea.s.at + new Vector2(-600f, 100f), 4f));
            sea.Passes(150.0);
            Assert.AreNotEqual(PassengerDoes.Points, sea.Told.does);
            CollectionAssert.DoesNotContain(sea.Said.ToList(), PassengerSays.Rock);
        }
    }

    [Test]
    public void WhatTheyDoIsTheWeathers()
    {
        var sea = new Sea();
        sea.SetsOut();
        var did = new HashSet<PassengerDoes>();
        void Lives(double seconds) => sea.Passes(seconds, () => did.Add(sea.Told.does));
        Lives(300.0);
        CollectionAssert.IsSubsetOf(new[] { PassengerDoes.Sits, PassengerDoes.Stands }, did);
        sea.s.rain = 0.8f;
        Lives(2.0);
        Assert.AreEqual(PassengerDoes.Cold, sea.Told.does);
        sea.s.rain = 0f;
        sea.s.heel = 12f;
        Lives(25.0);
        Assert.AreEqual(PassengerDoes.HoldsOn, sea.Told.does);
        sea.s.heel = 7.6f;
        Lives(400.0);
        Assert.AreEqual(PassengerDoes.Sick, sea.Told.does);
        (sea.s.heel, sea.s.hour) = (0f, 22f);
        Lives(300.0);
        Assert.AreEqual(PassengerDoes.Sleeps, sea.Told.does);
    }

    Sea WithTheChildAtTheRudder()
    {
        var sea = new Sea();
        sea.SetsOut();
        for (int k = 0; k < 4000 && sea.Told.does != PassengerDoes.AtTheRudder; k++) sea.Passes(Tick, sea.Sails);
        Assert.AreEqual(PassengerDoes.AtTheRudder, sea.Told.does);
        CollectionAssert.Contains(sea.Said.ToList(), PassengerSays.Rudder);
        return sea;
    }

    [Test]
    public void TheChildsHandIsOnTheRudderWithTheirsAndHasItAloneWhenTheyLetGo()
    {
        var sea = WithTheChildAtTheRudder();
        Assert.IsFalse(sea.Keo.steered);
        sea.Change(0, c => { c.steers = false; return c; });
        sea.Passes(1.0, sea.Sails);
        Assert.AreEqual(PassengerDoes.Steers, sea.Told.does);
        Assert.IsTrue(sea.Keo.steered);
        Assert.AreEqual(PassengerSays.Alone, sea.Said.Last());
        sea.Change(0, c => { c.steers = true; return c; });
        sea.Passes(1.0, sea.Sails);
        Assert.AreEqual(PassengerDoes.AtTheRudder, sea.Told.does);
    }

    [Test]
    public void AChildAloneAtTheRudderSteersForWhatItSawAndPastIt()
    {
        var sea = WithTheChildAtTheRudder();
        (sea.Told.sight, sea.Told.sightAt, sea.Told.sightHigh) = (SeaSightKind.Rock, sea.s.at + new Vector2(-500f, 150f), 4f);
        sea.Change(0, c => { c.steers = false; return c; });
        sea.Passes(1.0);
        float to = Mathf.Atan2(-500f, 150f) * Mathf.Rad2Deg, off = Mathf.Abs(Mathf.DeltaAngle(sea.Told.steersFor, to));
        Assert.That(off, Is.InRange(2f, 6f), "beside it, not on it");
        Assert.Greater(500f * Mathf.Sin(off * Mathf.Deg2Rad), SeaOnTheWay.RockHalf * SeaOnTheWay.MostLarge);
    }

    [Test]
    public void TheOldOneNeverTakesTheRudder()
    {
        var sea = new Sea();
        sea.Keo.voyages = 1;
        sea.LiesAt(PassengerShores.Home);
        sea.Crew(new PassengerCrew { id = 0, at = AtHome });
        sea.SetsOut();
        sea.Passes(900.0, () => Assert.That(sea.Told.does, Is.Not.EqualTo(PassengerDoes.AtTheRudder).And.Not.EqualTo(PassengerDoes.Steers)));
    }

    [Test]
    public void EachOfTheTwoHearsSomethingElseOfTheOther()
    {
        var sea = new Sea();
        sea.SetsOut();
        sea.Change(1, c => { c.rows = true; return c; });
        sea.Passes(30 * 60.0);
        var of = sea.heard.Where(h => PassengerWords.Named(h.said.line).when is PassengerSays.Other or PassengerSays.OtherRowed or PassengerSays.OtherSteered or PassengerSays.OtherSat).ToList();
        CollectionAssert.AreEquivalent(new[] { 0, 1 }, of.Take(2).Select(h => h.said.to));
        Assert.AreEqual(2, of.Take(2).Select(h => h.said.line).Distinct().Count());
        Assert.AreEqual(PassengerSays.OtherRowed, PassengerWords.Named(of.First(h => h.said.to == 0).said.line).when);
    }

    [Test]
    public void AloneNobodyIsToldOfAnother()
    {
        var sea = new Sea();
        sea.SetsOut();
        sea.s.crew.RemoveAt(1);
        sea.Passes(30 * 60.0);
        Assert.IsFalse(sea.Said.Any(w => w is PassengerSays.Other or PassengerSays.OtherRowed or PassengerSays.OtherSteered or PassengerSays.OtherSat));
    }

    Sea Standing()
    {
        var sea = new Sea();
        sea.SetsOut();
        for (int k = 0; k < 4000 && sea.Told.does != PassengerDoes.Stands; k++) sea.Passes(Tick);
        Assert.AreEqual(PassengerDoes.Stands, sea.Told.does);
        return sea;
    }

    [Test]
    public void WhoIsUpAndHeldByNobodyFallsInAndIsHauledInByAHand()
    {
        var sea = Standing();
        sea.s.heel = 30f;
        sea.Passes(Tick);
        Assert.AreEqual(PassengerIs.InTheWater, sea.Keo.at);
        Assert.AreEqual(PassengerSays.Fell, sea.Said.Last());
        sea.s.heel = 3f;
        sea.Passes(3.0, sea.Sails);
        Assert.IsTrue(sea.Told.holdsHer, "the raft goes by and they have her");
        sea.Change(1, c => { c.handOut = true; c.at = sea.s.at; return c; });
        sea.Passes(1.0);
        Assert.AreEqual((PassengerIs.InTheWater, 1), (sea.Keo.at, sea.Told.hauledBy), "two hands have hold of two arms");
        sea.Change(1, c => { c.handOut = false; return c; });
        sea.Passes(PassengerVoyage.HaulsFor);
        Assert.AreEqual(PassengerIs.Aboard, sea.Keo.at);
        Assert.AreEqual(PassengerSays.Hauled, sea.Said.Last());
    }

    [Test]
    public void WithNobodyToHaulThemInTheyClimbUp()
    {
        var sea = Standing();
        sea.s.knock = 2f;
        sea.Passes(Tick);
        sea.s.knock = 0f;
        sea.Passes(PassengerVoyage.ClimbsAfter + 6.0);
        Assert.AreEqual(PassengerIs.Aboard, sea.Keo.at);
        Assert.AreEqual(PassengerSays.Climbed, sea.Said.Last());
    }

    [Test]
    public void WhoIsHeldOrHoldsOnDoesNotFall()
    {
        var held = Standing();
        held.Change(1, c => { c.on = held.rule.Place + new Vector2(0.6f, 0f); return c; });
        held.s.heel = 30f;
        held.Passes(Tick);
        Assert.AreEqual(PassengerIs.Aboard, held.Keo.at);
        var holds = new Sea();
        holds.SetsOut();
        holds.s.heel = 20f;
        holds.Passes(2.0);
        holds.s.heel = 40f;
        holds.Passes(5.0);
        Assert.AreEqual(PassengerIs.Aboard, holds.Keo.at);
    }

    [Test]
    public void ALurchMakesThemHoldOnAndOnlyWhoWasUpCanStillFall()
    {
        var up = Standing();
        up.s.heel = 20f;
        up.Passes(Tick);
        Assert.AreEqual(PassengerDoes.HoldsOn, up.Told.does);
        up.s.heel = 31f;
        up.Passes(Tick);
        Assert.AreEqual(PassengerIs.InTheWater, up.Keo.at);
        var quick = Standing();
        quick.s.heel = 20f;
        quick.Passes(1.2);
        quick.s.heel = 31f;
        quick.Passes(1.0);
        Assert.AreEqual(PassengerIs.Aboard, quick.Keo.at);
        var sat = new Sea();
        sat.SetsOut();
        sat.s.heel = 20f;
        sat.Passes(Tick);
        sat.s.heel = 31f;
        sat.Passes(1.0);
        Assert.AreEqual(PassengerIs.Aboard, sat.Keo.at);
    }

    [Test]
    public void ACapsizedRaftIsAFrightAndGoesOn()
    {
        var sea = new Sea();
        sea.SetsOut();
        sea.s.heel = 170f;
        sea.Passes(60.0);
        Assert.AreEqual(PassengerIs.InTheWater, sea.Keo.at);
        Assert.AreEqual(PassengerSays.Over, sea.Said.Last());
        sea.s.heel = 2f;
        sea.Passes(1.0);
        Assert.AreEqual(PassengerIs.Aboard, sea.Keo.at);
        Assert.AreEqual(PassengerSays.Righted, sea.Said.Last());
    }

    [TestCase(3000f, PassengerIs.Home, PassengerShores.Near)]
    [TestCase(900f, PassengerIs.Stays, PassengerShores.Home)]
    public void ARaftThatIsGonePutsThemAshoreAtTheNearerOfTheTwo(float metres, PassengerIs then, int shore)
    {
        foreach (bool inTheWater in new[] { false, true })
        {
            var sea = inTheWater ? Standing() : new Sea();
            if (!inTheWater) sea.SetsOut();
            if (inTheWater)
            {
                sea.s.heel = 30f;
                sea.Passes(Tick);
            }
            (sea.s.raft, sea.s.at) = (false, new Vector2(metres, 0f));
            sea.Passes(1.0);
            Assert.AreEqual((then, shore), (sea.Keo.at, sea.Keo.shore));
        }
    }

    [Test]
    public void ARaftEverybodyHasLeftKeepsNobodyWaitingOnHer()
    {
        var sea = new Sea();
        sea.SetsOut();
        for (int i = 0; i < 2; i++) sea.Change(i, c => { c.aboard = false; c.at = new Vector2(0f, 9000f); return c; });
        sea.Passes(PassengerVoyage.LeftFor - 10.0);
        Assert.AreEqual(PassengerIs.Aboard, sea.Keo.at);
        sea.Passes(20.0);
        Assert.AreEqual(PassengerIs.Home, sea.Keo.at);
    }

    [Test]
    public void OnAnotherShoreTheyWaitAndSayItOnce()
    {
        var sea = new Sea();
        sea.SetsOut();
        (sea.s.otherLand, sea.s.speed) = (true, 0f);
        sea.Passes(400.0);
        Assert.AreEqual(PassengerIs.Aboard, sea.Keo.at);
        Assert.AreEqual(1, sea.Said.Count(w => w == PassengerSays.WrongShore));
    }

    [Test]
    public void ACrewThatTurnsBackPutsThemAshoreWhereTheyCameFrom()
    {
        var sea = new Sea();
        sea.SetsOut();
        sea.Passes(60.0);
        sea.LiesAt(PassengerShores.Near);
        sea.Passes(PassengerVoyage.TurnedBackAfter + 1.0);
        Assert.AreEqual(PassengerSays.NotToday, sea.Said.Last());
        sea.Passes(60.0);
        Assert.AreEqual(PassengerIs.Home, sea.Keo.at);
    }

    [Test]
    public void ACrewThatHasNotCastOffYetKeepsThemAboard()
    {
        var sea = new Sea();
        sea.Boards();
        sea.Passes(300.0);
        Assert.AreEqual(PassengerIs.Aboard, sea.Keo.at);
    }

    [Test]
    public void AFriendWhoLeavesOrComesChangesNothing()
    {
        var sea = new Sea();
        sea.SetsOut();
        sea.Passes(200.0);
        var gone = sea.s.crew[1];
        sea.s.crew.RemoveAt(1);
        sea.Passes(200.0);
        sea.s.crew.Add(gone);
        sea.s.crew.Add(new PassengerCrew { id = 5, aboard = true, on = new Vector2(0.7f, -0.9f) });
        sea.Passes(200.0);
        Assert.AreEqual(PassengerIs.Aboard, sea.Keo.at);
    }

    [Test]
    public void TheyRunUpTheBeachAreMetAndAreFoundThereAndTakenHomeAnotherDay()
    {
        var sea = new Sea();
        sea.SetsOut();
        sea.s.at = new Vector2(2000f, 0f);
        sea.s.sights.Add(SeaSight.Of(SeaSightKind.Shore, PassengerShores.Home, AtHome, 12f));
        sea.Passes(60.0, sea.Sails);
        CollectionAssert.Contains(sea.Said.ToList(), PassengerSays.Shore);
        sea.LiesAt(PassengerShores.Home);
        sea.Passes(3.0);
        Assert.AreEqual(PassengerIs.ComesAshore, sea.Keo.at);
        sea.Passes(60.0);
        Assert.AreEqual(PassengerIs.Stays, sea.Keo.at);
        Assert.AreEqual(PassengerSays.Met, sea.Said.Last());
        Assert.IsTrue(sea.rule.Found(PassengerWords.Keo, 0, sea.s.world));
        sea.Crew(new PassengerCrew { id = 0, at = AtHome + Vector2.up * 4f });
        sea.Told.all[PassengerWords.NetMender].askedOn = sea.s.day;
        sea.Passes(30.0);
        Assert.AreEqual(PassengerIs.Stays, sea.Keo.at, "not on the day they came");
        sea.s.day++;
        sea.Old.askedOn = sea.s.day;
        sea.Passes(1.0);
        Assert.AreEqual(PassengerSays.AsksHome, PassengerWords.Named(sea.Told.said.Last().line).when);
        sea.SetsOut();
        sea.LiesAt(PassengerShores.Near);
        sea.Passes(60.0);
        Assert.AreEqual((PassengerIs.Home, PassengerShores.Near), (sea.Keo.at, sea.Keo.shore));
    }

    [Test]
    public void TheTextIsTheSameReadAgainAndABrokenOneIsNobodyAlong()
    {
        var sea = WithTheChildAtTheRudder();
        string text = sea.Told.Text();
        Assert.IsTrue(PassengerTold.TryRead(text, out var again));
        Assert.AreEqual(text, again.Text());
        foreach (string bad in new[] { "along 9\n", "x", text.Replace("one 0", "one 7"), text.Replace("goal 0", "goal here"), text.Replace("voyage 1", "voyage"), text + "what\n", "along 1\none 0 3 NaN 0 0 0 0 0 0" })
        {
            Assert.IsFalse(PassengerTold.TryRead(bad, out var none), bad);
            Assert.AreEqual(PassengerTold.Fresh().Text(), none.Text());
        }
        Assert.IsTrue(PassengerTold.TryRead("", out _));
        Assert.IsTrue(PassengerTold.TryRead(null, out _));
    }

    [Test]
    public void ASaveOpenedAtAnySecondOfAVoyageEndsWell()
    {
        var sea = new Sea();
        var texts = new List<string>();
        void Keeps() => texts.Add(sea.Told.Text());
        sea.Passes(3.0, Keeps);
        sea.Boards();
        Keeps();
        sea.SetsOutAgain();
        sea.Passes(150.0, Keeps);
        sea.s.heel = 80f;
        sea.Passes(3.0, Keeps);
        sea.s.heel = 0f;
        sea.Passes(3.0, Keeps);
        sea.LiesAt(PassengerShores.Home);
        sea.Passes(40.0, Keeps);
        foreach (string text in texts.Distinct())
        {
            Assert.IsTrue(PassengerTold.TryRead(text, out var told));
            told.BeginsAgain(5000.0);
            var again = new Sea(told);
            again.s.world = 5000.0;
            bool along = told.Along >= 0;
            again.s.hour = 23f;
            if (along) (again.s.atShore, again.s.speed, again.s.at) = (PassengerShores.Nowhere, 2f, new Vector2(2000f, 0f));
            again.Passes(20.0);
            again.LiesAt(PassengerShores.Home);
            again.Passes(60.0);
            Assert.That(again.Keo.at, Is.AnyOf(PassengerIs.Home, PassengerIs.Stays), text);
            Assert.AreEqual(again.Keo.at == PassengerIs.Stays ? PassengerShores.Home : PassengerShores.Near, again.Keo.shore, text);
        }
    }

    [Test]
    public void TheirSeatIsInNobodysWayHoweverFullSheIs()
    {
        var taken = new List<(Vector2, float)> { (new Vector2(0f, -1.3f), 0.3f), (new Vector2(-0.36f, -0.6f), 0.12f), (new Vector2(0.42f, -0.2f), 0.1f), (new Vector2(0.67f, 0.71f), 0.3f), (new Vector2(-0.71f, 0.7f), 0.28f) };
        Assert.IsTrue(PassengerSeats.UnderTheSail(new Vector2(-0.7f, 0.95f)) && PassengerSeats.UnderTheSail(new Vector2(0.7f, 0.95f)));
        Assert.IsFalse(PassengerSeats.InTheWay(PassengerSeats.Rather));
        for (int many = 0; many <= taken.Count; many++)
        {
            var seat = PassengerSeats.Free(taken.GetRange(0, many));
            Assert.IsFalse(PassengerSeats.InTheWay(seat), $"{many}: {seat}");
            foreach (var (at, round) in taken.GetRange(0, many)) Assert.Greater((seat - at).magnitude, round + 0.15f, $"{many}: {seat} by {at}");
        }
        Assert.AreEqual(PassengerSeats.Free(taken), PassengerSeats.Free(taken, PassengerSeats.Free(taken)));
        var home = PassengerSeats.OfTheRaftMade().Append((new Vector2(0f, -1.3f), 0.3f)).Append((new Vector2(0f, -0.2f), 0.3f)).ToList();
        var left = PassengerSeats.Free(home);
        Assert.IsFalse(PassengerSeats.InTheWay(left));
        foreach (var (at, round) in home) Assert.Greater((left - at).magnitude, round + 0.15f, $"{left} by {at}");
    }

    [Test]
    public void HoweverSheIsBuiltTheyHideNeitherTheViewAftNorTheViewAhead()
    {
        for (int built = 0; built < 8; built++)
            foreach (var crew in new[] { new Vector2[0], new[] { PassengerSeats.RowersEye }, new[] { new Vector2(0f, -1.3f) }, new[] { PassengerSeats.RowersEye, new Vector2(0f, -1.3f) } })
            {
                var taken = PassengerSeats.OfTheRaftMade((built & 1) != 0, (built & 2) != 0, (built & 4) != 0);
                foreach (var c in crew) taken.Add((c, 0.3f));
                var seat = PassengerSeats.Free(taken);
                TestContext.Out.WriteLine($"built {built}, {crew.Length} aboard: {seat}");
                Assert.IsTrue(PassengerSeats.Stays(seat, taken), $"built {built}, {crew.Length} aboard: {seat}");
                Assert.Greater(Mathf.Abs(seat.x), 0.6f, "at her side");
            }
        Assert.IsTrue(PassengerSeats.InSight(new Vector2(-0.08f, -0.98f)), "where the third build sat them");
    }

    [Test]
    public void WhenAShelterIsBuiltWhereTheySitTheyWalkToAnotherPlaceAndStayThere()
    {
        var sea = new Sea();
        sea.Boards();
        sea.Passes(5.0);
        var before = sea.Told.seat;
        sea.s.seat = PassengerSeats.Free(PassengerSeats.OfTheRaftMade());
        Assert.Greater((sea.s.seat - before).magnitude, 1f);
        sea.Passes(3.0);
        Assert.AreEqual(sea.s.seat, sea.Told.seat);
        Assert.AreEqual(before, sea.Told.leftAt);
        double left = sea.Told.leftSince;
        Assert.IsTrue(PassengerTold.TryRead(sea.Told.Text(), out var heard));
        Assert.Less((sea.Told.leftAt - heard.leftAt).magnitude + (sea.Told.seat - heard.seat).magnitude, 0.01f);
        Assert.AreEqual(left, heard.leftSince, 1e-3);
        sea.Passes(30.0);
        Assert.AreEqual(sea.s.seat, sea.Told.seat);
    }

    [Test]
    public void EveryLineIsShortSaysNothingOfTheGameAndHasAPlace()
    {
        var game = new[] { "press", "button", "marker", "player", "quest", "click", "level", "score", "passenger" };
        foreach (PassengerSays when in Enum.GetValues(typeof(PassengerSays)))
            for (int who = 0; who < PassengerWords.Many; who++)
            {
                bool childs = when is PassengerSays.Rudder or PassengerSays.Alone or PassengerSays.GivesBack or PassengerSays.StaysSteered;
                bool visits = when is PassengerSays.Asks or PassengerSays.AsksHome or PassengerSays.Stays or PassengerSays.Met or PassengerSays.MetAgain or PassengerSays.TooSmall;
                bool wants = when is PassengerSays.ThisWillDo or PassengerSays.Waits or PassengerSays.CallsAfter or PassengerSays.MetGlad or PassengerSays.MetNot;
                if (when is PassengerSays.There or PassengerSays.After || when is PassengerSays.ThisWillDo && who == PassengerWords.Wright || childs && who != PassengerWords.Keo || visits && PassengerTold.GoesToAShore(who) || wants && !PassengerTold.GoesToAShore(who)) continue;
                Assert.Greater(PassengerWords.Of(who, when).Count, 0, $"{PassengerWords.Names[who]} {when}");
            }
        foreach (var l in PassengerWords.All)
        {
            Assert.LessOrEqual(l.words.Length, 100, l.words);
            foreach (string g in game) StringAssert.DoesNotContain(g, l.words.ToLowerInvariant());
            Assert.IsFalse(l.words.Contains('!') && l.words.Count(c => c == '!') > 3, l.words);
        }
        Assert.AreEqual(PassengerWords.All.Count(), PassengerWords.All.Select(l => l.words).Distinct().Count());
    }

    static Sea OutOfWords(int who, float hour = 11f)
    {
        var sea = new Sea();
        sea.SetsOut();
        sea.s.crew.Add(new PassengerCrew { id = 2, aboard = true, on = new Vector2(0.4f, 1.6f) });
        if (who != PassengerWords.Keo)
        {
            (sea.Told.all[who].at, sea.Told.all[who].since) = (PassengerIs.Aboard, sea.s.world);
            sea.Keo.at = PassengerIs.Home;
        }
        sea.s.hour = hour;
        foreach (var l in PassengerWords.All.Where(l => l.who == who)) sea.Told.spoken[l.name] = sea.Told.voyage;
        return sea;
    }

    [TestCase(PassengerWords.Keo)]
    [TestCase(PassengerWords.NetMender)]
    [TestCase(PassengerWords.Weaver)]
    [TestCase(PassengerWords.Wright)]
    public void WhoeverHasNoMoreToSayDoesSomethingAndThenTheSilenceIsLonger(int who)
    {
        var sea = OutOfWords(who);
        sea.heard.Clear();
        var began = new List<(double at, PassengerDoes does)>();
        var was = PassengerDoes.Sits;
        sea.Passes(45 * 60.0, () =>
        {
            sea.Sails();
            if (sea.Told.does != was && PassengerVoyage.Passes(sea.Told.does)) began.Add((sea.s.world, sea.Told.does));
            was = sea.Told.does;
        });
        Assert.AreEqual(0, sea.heard.Count, "and not a word");
        Assert.That(began.Count, Is.InRange(6, 13));
        Assert.GreaterOrEqual(began.Select(b => b.does).Distinct().Count(), 3);
        for (int k = 1; k < began.Count; k++)
        {
            Assert.AreNotEqual(began[k - 1].does, began[k].does);
            Assert.Greater(began[k].at - began[k - 1].at - PassengerVoyage.PassesFor(began[k - 1].does), PassengerVoyage.QuietFrom);
        }
    }

    [Test]
    public void TheyLookWhereOneOfTheCrewHasBeenLooking()
    {
        var sea = OutOfWords(PassengerWords.Wright);
        for (int i = 0; i < sea.s.crew.Count; i++) sea.Change(i, c => { c.looks = i == 1 ? 70f : sea.s.heading; return c; });
        for (int k = 0; k < 400 && sea.Told.does != PassengerDoes.LooksAlong; k++) sea.Passes(2.0, sea.Sails);
        Assert.AreEqual(PassengerDoes.LooksAlong, sea.Told.does);
        var way = World.Offset(sea.s.at, sea.Told.sightAt);
        Assert.AreEqual(70f, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 2f);
    }

    [Test]
    public void ByNightTheOldOneSleepsAgainstTheMastUnlessSomebodySitsThere()
    {
        var sea = OutOfWords(PassengerWords.NetMender, 21f);
        for (int k = 0; k < 400 && sea.Told.does != PassengerDoes.Naps; k++) sea.Passes(2.0, sea.Sails);
        Assert.IsTrue(sea.Told.does == PassengerDoes.Naps && sea.Told.atTheMast);
        Assert.AreEqual(PassengerSeats.ByTheMast, sea.rule.Place);
        Assert.IsTrue(PassengerTold.TryRead(sea.Told.Text(), out var read) && read.atTheMast && read.does == PassengerDoes.Naps);
        sea.s.heel = PassengerVoyage.LurchesAt + 2f;
        sea.Passes(1.0);
        Assert.AreEqual(PassengerDoes.HoldsOn, sea.Told.does, "a lurch wakes anybody");
        var full = OutOfWords(PassengerWords.NetMender, 21f);
        full.Change(1, c => { c.on = PassengerSeats.ByTheMast; return c; });
        for (int k = 0; k < 400 && full.Told.does != PassengerDoes.Naps; k++) full.Passes(2.0, full.Sails);
        Assert.IsTrue(full.Told.does == PassengerDoes.Naps && !full.Told.atTheMast);
    }

    [Test]
    public void AShoreInSightWakesThem()
    {
        var sea = OutOfWords(PassengerWords.NetMender);
        sea.Told.spoken.Clear();
        (sea.Told.does, sea.Told.doesSince) = (PassengerDoes.Naps, sea.s.world);
        sea.s.sights.Add(SeaSight.Of(SeaSightKind.Shore, PassengerShores.SightOf(1), sea.s.at + Vector2.left * 200f, 12f));
        sea.Passes(1.0);
        Assert.That(sea.Told.does, Is.EqualTo(PassengerDoes.Points).Or.EqualTo(PassengerDoes.Naps));
    }

    [Test]
    public void AfterThreeThingsSaidThereComesSomethingDoneAndThenOneMoreWord()
    {
        var sea = new Sea();
        sea.SetsOut();
        sea.s.crew.Add(new PassengerCrew { id = 2, aboard = true, on = new Vector2(0.4f, 1.6f) });
        var order = new List<string>();
        var was = PassengerDoes.Sits;
        int heard = sea.heard.Count;
        sea.Passes(45 * 60.0, () =>
        {
            sea.Sails();
            for (; heard < sea.heard.Count; heard++) order.Add("says");
            if (sea.Told.does != was && PassengerVoyage.Passes(sea.Told.does)) order.Add("does");
            was = sea.Told.does;
        });
        CollectionAssert.AreEqual(new[] { "says", "says", "says", "says", "does", "says", "does", "says", "does" }, order.Take(9), string.Join(" ", order));
    }
}
