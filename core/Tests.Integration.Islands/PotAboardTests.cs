using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The village's fire in the crew's hands on the way over the sea (PotAboard, #1744), stepped on her decks as the machine that decides steps it: given and taken by two hands held out, handed on, set down, given back; held out at a change of watch; kept by the villagers alone; out in the sea and never lit again; the child who looks in; the old one who asks; and what lights the first fire. Told in the text and read back the same.
public class PotAboardTests
{
    const double Begins = 20 * 1200.0 + 480.0;

    sealed class Deck
    {
        public readonly PeopleCarried told = new();
        public readonly List<PotHand> crew = new();
        public double world = Begins;
        public float rain, spray;
        public bool over;

        public Deck()
        {
            told.AllOf(CarriedAt.Aboard, Begins);
            told.pot = new PotAboard();
            told.gathered = Begins - 2000.0;
            told.sailedOn = 19;
        }

        public float Hour => (float)(world % 1200.0) / 50f;

        public void Step(double seconds)
        {
            for (double to = world + seconds; world < to - 1e-6;)
            {
                world += 0.2;
                var s = new CarrySeen { world = world, hour = Hour, day = 20, raisedTo = new List<int>(), pot = new PotSeen { world = world, seconds = 0.2f, hour = Hour, rain = rain, spray = spray, over = over } };
                s.pot.crew.AddRange(crew);
                told.Step(s);
            }
        }

        public void Stands(int id, Vector3 at, bool both = true, bool close = false, bool inTheSea = false)
        {
            crew.RemoveAll(h => h.id == id);
            crew.Add(new PotHand { id = id, at = at, aboard = true, both = both, close = close, sheltered = PotAboard.Sheltered(at), inTheSea = inTheSea });
        }

        public Vector3 ByTheKeeper => CarryPlan.SeatOf(told.fire, told.now).at + new Vector3(0.3f, 0f, -0.9f);

        public Deck Taken(int id = 1)
        {
            Stands(id, ByTheKeeper);
            Step(0.4);
            Assert.AreEqual(id, told.pot.crew);
            return this;
        }
    }

    [Test]
    public void WithoutItsSwitchNothingOfItIsToldOrRead()
    {
        var c = new PeopleCarried();
        Assert.IsNull(c.pot);
        c.AllOf(CarriedAt.Aboard, 1000.0);
        Assert.IsFalse(c.Text().Contains("pot"));
        Assert.IsTrue(PeopleCarried.TryRead(c.Text(), out var read));
        Assert.IsNull(read.pot);
    }

    [Test]
    public void TwoHandsHeldOutTakeItAndOneTakesNothing()
    {
        var d = new Deck();
        d.Stands(1, d.ByTheKeeper, false);
        d.Step(2.0);
        Assert.IsFalse(d.told.pot.WithTheCrew);
        int gave = d.told.fire;
        d.Taken();
        Assert.AreEqual(-1, d.told.fire);
        Assert.AreEqual(gave, d.told.fireFrom);
        Assert.IsFalse(Enumerable.Range(0, CarryPlan.People).Any(d.told.Bears));
    }

    [Test]
    public void OpenedOverAMatesHandsItIsTheirs()
    {
        var d = new Deck().Taken();
        var at = d.crew[0].at;
        d.Stands(2, at + Vector3.right * 0.8f);
        d.Step(1.0);
        Assert.AreEqual(1, d.told.pot.crew, "two pairs of hands under it, the first still holds");
        d.Stands(1, at, false);
        d.Step(0.4);
        Assert.AreEqual(2, d.told.pot.crew);
    }

    [Test]
    public void LetGoBesideSomebodyTheyHaveItAndElsewhereNelComes()
    {
        var beside = new Deck().Taken();
        beside.Stands(1, beside.crew[0].at, false);
        beside.Step(1.0);
        Assert.GreaterOrEqual(beside.told.fire, 0);
        Assert.IsTrue(PotAboard.Holds(beside.told.fire, DeckHours.Day));
        var alone = new Deck().Taken();
        alone.Stands(1, new Vector3(0f, ShipPlan.MainDeck, -6f));
        alone.Step(1.0);
        alone.Stands(1, new Vector3(0f, ShipPlan.MainDeck, -6f), false);
        alone.Step(1.0);
        Assert.IsTrue(alone.told.pot.stands);
        Assert.AreEqual(-1, alone.told.fire);
        alone.Step(PotAboard.StandsFor + 1.0);
        Assert.AreEqual(CarryPlan.BringsTheFire, alone.told.fire);
        Assert.IsFalse(alone.told.pot.embers.Out);
    }

    [Test]
    public void OneAtTheWheelNeedsNobodyForTheVillagersKeepItOverDaysAndSqualls()
    {
        var d = new Deck();
        d.Stands(1, new Vector3(0f, ShipPlan.WheelDeck, -9.6f), false);
        for (int k = 0; k < 40; k++)
        {
            (d.rain, d.spray) = k % 4 == 1 ? (1f, 1f) : (0f, 0f);
            d.Step(60.0);
        }
        Assert.IsFalse(d.told.pot.embers.Out);
        Assert.GreaterOrEqual(d.told.fire, 0);
    }

    [Test]
    public void HeldByAPlayerWhoNeverBreathesItGoesOutAndStaysOut()
    {
        var d = new Deck().Taken();
        d.Step(500.0);
        Assert.IsFalse(d.told.pot.embers.Out);
        Assert.Less(d.told.pot.embers.life, 0.25f);
        d.Step(140.0);
        Assert.IsTrue(d.told.pot.embers.Out);
        Assert.AreEqual(PotSays.WentOut, d.told.pot.Says);
        d.Stands(1, d.crew[0].at, false);
        d.Step(30.0);
        Assert.IsTrue(d.told.pot.embers.Out);
        Assert.IsFalse(Enumerable.Range(0, CarryPlan.People).Any(d.told.Bears), "nobody goes on nursing a cold pot");
    }

    [Test]
    public void SomebodyNearSaysOnceThatItGoesGreyAndAgainOnlyAfterABreath()
    {
        var d = new Deck().Taken();
        int said = 0;
        double last = double.NaN;
        void Watch(int seconds)
        {
            for (int k = 0; k < seconds * 5; k++)
            {
                d.Step(0.2);
                if (d.told.pot.Says != PotSays.Grey || d.told.pot.saidAt == last) continue;
                (last, said) = (d.told.pot.saidAt, said + 1);
                Assert.That(d.told.pot.embers.life, Is.InRange(0.25f, EmberPot.Grey), "in good time");
                Assert.GreaterOrEqual(d.told.pot.Speaker(d.told), 0);
            }
        }
        Watch(500);
        Assert.AreEqual(1, said);
        d.Stands(1, d.crew[0].at, true, true);
        d.Step(8.0);
        d.Stands(1, d.crew[0].at);
        Watch(440);
        Assert.AreEqual(2, said);
    }

    [Test]
    public void AFallIntoTheSeaPutsItOut()
    {
        var d = new Deck().Taken();
        d.Stands(1, new Vector3(6f, ShipPlan.Waterline - 0.5f, 0f), true, false, true);
        d.Step(0.4);
        Assert.IsTrue(d.told.pot.embers.Out);
    }

    [Test]
    public void AtAChangeOfWatchItIsHeldOutToWhoeverStandsNearWithEmptyHands()
    {
        var d = new Deck();
        d.Stands(1, d.ByTheKeeper + Vector3.back, false);
        bool offered = false;
        for (int k = 0; k < 4000 && !offered; k++)
        {
            d.Step(0.2);
            offered = d.told.pot.offeredTo == 1;
        }
        Assert.IsTrue(offered);
        int keeper = d.told.fire;
        Assert.AreEqual(PotSays.Offers, d.told.pot.Says);
        d.Step(PotAboard.OffersFor + 1.0);
        Assert.AreNotEqual(keeper, d.told.fire, "not taken, the watch goes round as ever");
    }

    [Test]
    public void AChildComesToLookInAndGoesBack()
    {
        var d = new Deck();
        d.Step(30.0);
        int who = d.told.pot.curious;
        Assert.Contains(who, PotAboard.Curious);
        var alive = new AboardAlive(new PeopleRows(File.ReadAllText(Path.Combine(People, "people.txt")), File.ReadAllText(Path.Combine(People, "parts.txt"))), PersonFrame.Read(File.ReadAllText(Path.Combine(People, "bodies.txt"))), null, 5);
        var ship = new ShipNow { there = true, turn = Quaternion.identity };
        var seat = CarryPlan.SeatOf(who, DeckHours.Day).at;
        var pot = d.told.pot.Where(d.told).Value;
        float nearest = 99f, leap = 0f;
        bool looked = false;
        var was = seat;
        for (double t = d.told.pot.looksAt; t < d.told.pot.looksAt + 40.0; t += 0.1)
        {
            var n = alive.Now(who, d.told, ship, new CarryGround(), t, 10f);
            leap = Mathf.Max(leap, (n.at - was).magnitude);
            was = n.at;
            nearest = Mathf.Min(nearest, new Vector2(n.at.x - pot.x, n.at.z - pot.z).magnitude);
            looked |= n.looks is { } at && (at - pot).magnitude < 1f && n.act.posture == Posture.Squat;
        }
        Assert.IsTrue(looked);
        Assert.Less(nearest, 0.75f);
        Assert.Less(leap, 0.35f);
        Assert.AreEqual(0f, (was - seat).magnitude, 0.05f, "back in their place");
    }

    [Test]
    public void OnceANightTheOldOneAsksWhetherItGlows()
    {
        var d = new Deck();
        int asked = 0, glows = 0;
        var last = PotSays.Nothing;
        for (int k = 0; k < 2 * 1200 * 5; k++)
        {
            d.Step(0.2);
            if (d.told.pot.Says != last && d.told.pot.Says == PotSays.Asks) asked++;
            if (d.told.pot.Says != last && d.told.pot.Says == PotSays.Glows) glows++;
            last = d.told.pot.Says;
        }
        Assert.AreEqual(2, asked);
        Assert.AreEqual(2, glows);
    }

    [Test]
    public void WhatIsToldIsReadBackAtEveryMoment()
    {
        var d = new Deck();
        for (int k = 0; k < 300; k++)
        {
            if (k == 40) d.Taken();
            if (k == 120) d.Stands(1, new Vector3(0f, ShipPlan.MainDeck, -6f), false);
            d.Step(1.0);
            string text = d.told.Text();
            Assert.IsTrue(PeopleCarried.TryRead(text, out var read), text);
            Assert.AreEqual(text, read.Text());
            Assert.AreEqual(d.told.fire, read.fire);
        }
        Assert.IsFalse(PeopleCarried.TryRead(d.told.Text().Replace(";pot:", ";pot:x"), out _));
    }

    static string People
    {
        get
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
            return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People");
        }
    }

    static (RisingDeeds deeds, Deck deck) Ashore(Action<Deck> before, Action<Deck, double> then = null)
    {
        var d = new Deck();
        before(d);
        for (int i = 0; i < CarryPlan.People; i++) d.told.people[i].where = CarriedAt.Home;
        var deeds = new RisingDeeds().Land(d.world);
        for (int k = 0; k < 400 * 5; k++)
        {
            then?.Invoke(d, d.world - deeds.FirstLanding);
            d.Step(0.2);
            var s = new PotSeen { world = d.world, seconds = 0.2f };
            s.crew.AddRange(d.crew);
            if (d.told.pot.Kindles(deeds.FirstLanding, deeds.fireBy, deeds.fireAt, d.told, s) is { } lit) deeds.Lights(lit.at, lit.by);
        }
        Assert.IsTrue(RisingDeeds.TryRead(deeds.Text, out var read));
        Assert.AreEqual(deeds.Text, read.Text);
        return (deeds, d);
    }

    [Test]
    public void TheFirstFireIsWokenByWhoeverBringsItAndMadeWithSticksIfNobodyDoes()
    {
        var hers = Ashore(d => d.Step(1.0)).deeds;
        Assert.AreEqual(FireBy.Embers, hers.fireBy);
        Assert.AreEqual(80.0, hers.fireAt - hers.FirstLanding, 0.01, "as it always was");
        var ours = Ashore(d => d.Taken(), (d, t) =>
        {
            var h = d.crew[0];
            (h.atTheHearth, h.close) = (t > 100.0, true);
            d.crew[0] = h;
        }).deeds;
        Assert.AreEqual(FireBy.Embers, ours.fireBy);
        Assert.AreEqual(100.0, ours.fireAt - ours.FirstLanding, 1.0);
        var late = Ashore(d => d.Taken(), null).deeds;
        Assert.AreEqual(FireBy.Sticks, late.fireBy, "they do not wait for ever");
        var cold = Ashore(d =>
        {
            d.Taken();
            d.told.pot.embers = default;
        }).deeds;
        Assert.AreEqual(FireBy.Sticks, cold.fireBy);
        Assert.AreEqual(80.0, cold.fireAt - cold.FirstLanding, 0.5);
        var r = VillageRising.At(ours.fireAt + 26.0, ours);
        Assert.AreEqual(FireStep.Finger, r.Fire.step);
        Assert.AreEqual(FireStep.Whole, VillageRising.At(ours.fireAt + 95.0, ours).Fire.step);
        CollectionAssert.AreEqual(VillageRising.At(1e7, hers).sails.Select(s => s.upAt - hers.FirstLanding), VillageRising.At(1e7, late).sails.Select(s => s.upAt - late.FirstLanding), "no roof waits for the fire");
        var old = VillageRising.At(5000.0 + 81.0, new RisingDeeds().Land(5000.0));
        Assert.AreEqual(FireStep.Whole, old.Fire.step, "without the pot it is whole at once");
    }
}
