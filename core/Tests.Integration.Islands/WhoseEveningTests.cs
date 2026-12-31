// Whose evening it is at home (WhoseEvening; brief 598), with the rules, the village, the pole and the reef the game has, in worlds 1 to 6: a crew at home has the hens first, the last boat next and somebody put ashore by the raft with an evening of their own, never two in one and none empty while one still waits, wherever by the fire or the pole the crew sits; and the two who stand at the dock on the first afternoon are gone before the hens are out.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class WhoseEveningTests
{
    const double World0 = 50000.0;
    static bool madeWas;

    [OneTimeSetUp]
    public void Made() => (madeWas, HomeVillageLaid.Made) = (HomeVillageLaid.Made, true);

    [OneTimeTearDown]
    public void AsItWas() => HomeVillageLaid.Made = madeWas;

    public enum Sits { ByTheFire, ByThePole, Between }

    sealed class Home
    {
        public readonly HensOut hens;
        public readonly LastBoat boat;
        public readonly PassengerTold along = PassengerTold.Fresh();
        readonly Vector2 fire;
        readonly float hourLong;

        public Home(int seed)
        {
            var alive = Evenings.Village(seed, 0);
            hens = new VillageBeasts(alive, true).HensOut;
            boat = LastBoatHome.Of(Evenings.Village(seed, 1), new LastBoatSaid()).rule;
            (fire, hourLong) = (alive.plan.site.middle, alive.secondsAnHour);
        }

        Vector2 At(Sits sits) => sits switch { Sits.ByTheFire => fire + (fire - hens.foot).normalized * 6f, Sits.ByThePole => hens.foot + (hens.foot - fire).normalized * 6f, _ => (fire + hens.foot) * 0.5f };

        public double WorldAt(int day, float hour) => World0 + (24.0 * day + hour) * hourLong;

        public List<EveningOf> Had(int day, Sits sits, bool helps = true, float ashoreAt = float.NaN)
        {
            var all = new List<EveningOf>();
            var crew = new[] { new HenCrew { who = 1, at = At(sits), able = true } };
            bool near = (At(sits) - fire).magnitude < LastBoat.NoticesWithin;
            double dawn = WorldAt(day + 1, 5.4f);
            var one = along.all[PassengerWords.Keo];
            for (double world = WorldAt(day, 17f); world < WorldAt(day, 23.9f); world += LastBoat.Tick)
            {
                float hour = (float)((world - WorldAt(day, 0f)) / hourLong);
                if (hour >= ashoreAt && one.cameOn != day)
                {
                    (one.at, one.since, one.shore, one.cameOn) = (PassengerIs.Stays, world, PassengerShores.Home, day);
                    all.Add(EveningOf.Ashore);
                }
                bool May(EveningOf who) => WhoseEvening.May(who, day, hour, 1.0 / hourLong, world, hens.said, boat.said, along);
                if (hens.said.evening is HensEvening.Not or HensEvening.Over && hens.Step(world, day, hour, May(EveningOf.Hens), dawn, crew, new HenLight[0])) all.Add(EveningOf.Hens);
                if (boat.said.evening is LastEvening.Not or LastEvening.Over && boat.Step(world, day, hour, !hens.said.Shown && May(EveningOf.Boat), dawn, near, new BoatLamp[0])) all.Add(EveningOf.Boat);
                if (hens.said.Shown && world - hens.said.since > 120.0) (hens.said.evening, hens.said.brought) = (HensEvening.Over, helps ? 3 : 0);
                if (boat.said.Out && world - boat.said.since > 120.0) (boat.said.evening, boat.said.helped) = (LastEvening.Over, helps);
            }
            return all;
        }
    }

    static void Are(IEnumerable<EveningOf> had, params EveningOf[] wanted) => CollectionAssert.AreEqual(wanted, had.ToArray(), string.Join(" ", had));

    [Test]
    public void TheHensHaveTheFirstEveningTheBoatTheNextAndWhoeverIsPutAshoreTheThird([NUnit.Framework.Range(1, 6)] int seed, [Values] Sits sits)
    {
        var home = new Home(seed);
        Are(home.Had(0, sits), EveningOf.Hens);
        Are(home.Had(1, sits), EveningOf.Boat);
        Are(home.Had(2, sits, true, 18.6f), EveningOf.Ashore);
    }

    [Test]
    public void AnEveningSomebodyComesAshoreIsTheirsAndTheOtherWaitsForTheNext([NUnit.Framework.Range(1, 6)] int seed, [Values(18.2f, 19.2f)] float ashore)
    {
        var home = new Home(seed);
        Are(home.Had(0, Sits.Between), EveningOf.Hens);
        if (ashore < HensOut.From) Are(home.Had(1, Sits.Between, true, ashore), EveningOf.Ashore);
        else
        {
            var one = home.along.all[PassengerWords.Keo];
            one.at = PassengerIs.Aboard;
            Are(home.Had(1, Sits.Between, true, ashore), EveningOf.Ashore);
        }
        Are(home.Had(2, Sits.Between), EveningOf.Boat);
    }

    [Test]
    public void ACrewThatWasAwayAtFirstHasOneAnEveningAllTheSame([NUnit.Framework.Range(1, 6)] int seed, [Values] Sits sits)
    {
        var home = new Home(seed);
        Are(home.Had(4, sits), EveningOf.Hens);
        Are(home.Had(5, sits), EveningOf.Boat);
    }

    [Test]
    public void WhereNobodyHelpsTheyTakeTurnsAndNoEveningIsEmpty([NUnit.Framework.Range(1, 6)] int seed)
    {
        var home = new Home(seed);
        var had = Enumerable.Range(0, 6).Select(day => home.Had(day, Sits.Between, false)).ToList();
        Assert.IsTrue(had.All(h => h.Count == 1), string.Join(" | ", had.Select(h => string.Join(" ", h))));
        Assert.AreEqual((EveningOf.Hens, EveningOf.Boat, EveningOf.Hens), (had[0][0], had[1][0], had[2][0]));
        Assert.GreaterOrEqual(had.Count(h => h[0] == EveningOf.Boat), 2);
    }

    [Test]
    public void SomebodyPutAshoreByDayTakesNobodysEvening()
    {
        var home = new Home(1);
        Are(home.Had(0, Sits.Between), EveningOf.Hens);
        var one = home.along.all[PassengerWords.Keo];
        (one.at, one.since, one.shore, one.cameOn) = (PassengerIs.Stays, home.WorldAt(1, 12f), PassengerShores.Home, 1);
        Are(home.Had(1, Sits.Between), EveningOf.Boat);
    }

    [Test]
    public void TheEveningGoesToTheBoatWhenWhoeverIsOnTheWayHomeDoesNotCome()
    {
        var home = new Home(1);
        Are(home.Had(0, Sits.Between), EveningOf.Hens);
        home.along.all[PassengerWords.Keo].at = PassengerIs.Aboard;
        Are(home.Had(1, Sits.Between), EveningOf.Boat);
    }

    const int ThirdDay = 2;

    static LastBoatHome Neths(int seed, bool his) => LastBoatHome.Of(Evenings.Village(seed, ThirdDay), new LastBoatSaid(), null, his);

    static LiveNow Neth(HomeVillageAlive of, float hour) => of.life.Now(of.life.people[HomeCast.Neth], of.SecondsAt(hour));

    static void Goes(LastBoatHome home, EveningOf whose, float from, float comes, float to)
    {
        var alive = home.alive;
        var hens = new HensOutSaid();
        var along = PassengerTold.Fresh();
        var one = along.all[PassengerWords.Keo];
        double zero = World0 - alive.SecondsAt(0f), begins = zero + alive.SecondsAt(comes);
        for (float t = alive.SecondsAt(from); t < alive.SecondsAt(to); t += LastBoat.Tick)
        {
            double world = zero + t;
            if (whose == EveningOf.Hens && world >= begins && hens.evening == HensEvening.Not) (hens.evening, hens.day, hens.since) = (HensEvening.Out, alive.day, begins);
            if (whose == EveningOf.Ashore && world >= begins && one.cameOn != alive.day) (one.at, one.since, one.shore, one.cameOn) = (PassengerIs.Stays, begins, PassengerShores.Home, alive.day);
            home.NotTonight(world, t, WhoseEvening.OthersSince(alive.day, alive.HourAt(t), 1.0 / alive.secondsAnHour, world, hens, home.rule.said, along));
            home.Step(world, t);
        }
    }

    [Test]
    public void OnTheHensEveningOldNethIsAtTheFireAsEver([Values(1, 2, 3, 4, 5, 9)] int seed)
    {
        var usual = Evenings.Village(seed, ThirdDay);
        Assert.AreEqual("fire", Neth(usual, 18.8f).stay.post.place);
        var home = Neths(seed, false);
        Goes(home, EveningOf.Hens, 17.5f, HensOut.From + 0.07f, 21f);
        for (float hour = 13f; hour < 23.9f; hour += 0.1f) Assert.Less((Neth(home.alive, hour).at - Neth(usual, hour).at).magnitude, 0.01f, $"at {hour:0.0} h");
    }

    [Test]
    public void OnAnEveningSomebodyComesAshoreOldNethComesInAndDoesAsEver([Values(1, 2, 3, 4, 5, 9)] int seed)
    {
        const float Lands = 18.1f, In = 20.2f;
        var usual = Evenings.Village(seed, ThirdDay);
        LastBoatHome home = Neths(seed, true), late = Neths(seed, true);
        Assert.IsFalse(Neth(home.alive, Lands).seen, "his turn, and he is out");
        Goes(home, EveningOf.Ashore, 17.5f, Lands, 21f);
        Goes(late, EveningOf.Ashore, 20f, Lands, 21f);
        Assert.IsTrue(home.CameInEarly && Neth(home.alive, Lands + 0.2f).seen);
        for (float hour = In; hour < 23.9f; hour += 0.1f)
        {
            Assert.Less((Neth(home.alive, hour).at - Neth(usual, hour).at).magnitude, 0.01f, $"at {hour:0.0} h");
            Assert.Less((Neth(home.alive, hour).at - Neth(late.alive, hour).at).magnitude, 0.01f, "a friend who came late sees him there too");
        }
    }

    [Test]
    public void WhoseTurnItIsSaysWhenHeGoesOutAndByDayNobodyCallsHimIn()
    {
        Assert.IsFalse(WhoseEvening.Boats(ThirdDay, new HensOutSaid(), new LastBoatSaid()));
        Assert.IsTrue(WhoseEvening.Boats(ThirdDay, new HensOutSaid { evening = HensEvening.Over, day = 1, brought = 3 }, new LastBoatSaid()));
        Assert.IsFalse(WhoseEvening.Boats(ThirdDay, new HensOutSaid { evening = HensEvening.Out, day = ThirdDay }, new LastBoatSaid()), "opened again while the hens are out");
        Assert.IsTrue(WhoseEvening.Boats(ThirdDay, null, new LastBoatSaid()));
        var home = Neths(1, true);
        var along = PassengerTold.Fresh();
        var one = along.all[PassengerWords.Keo];
        (one.at, one.since, one.shore, one.cameOn) = (PassengerIs.ComesAshore, World0, PassengerShores.Home, ThirdDay);
        Assert.IsNull(WhoseEvening.OthersSince(ThirdDay, 15f, 1.0 / home.alive.secondsAnHour, World0, null, home.rule.said, along));
        home.NotTonight(World0, home.alive.SecondsAt(20f), null);
        Assert.IsFalse(home.CameInEarly || Neth(home.alive, 20f).seen);
        home.NotTonight(World0, home.alive.SecondsAt(LastBoat.Latest + 0.1f), null);
        Assert.IsTrue(home.CameInEarly, "nobody's evening in the end");
        var slips = Neths(1, false);
        Assert.IsFalse(slips.MayBeLate(slips.alive.SecondsAt(LastBoatHome.SlipsOff + 0.1f)), "still on his way down");
        Assert.IsTrue(slips.MayBeLate(slips.alive.SecondsAt(LastBoat.Latest - 0.8f)), $"gone at {slips.alive.HourAt(slips.alive.life.people[HomeCast.Neth].stays[^1].to):0.0} h: where the hens have not come he is out while he may still be late");
    }

    [Test]
    public void TheTwoAtTheDockAreAtTheFireBeforeTheHensAreOutAndNobodyAsksAlongThatLate()
    {
        Assert.Less(HomeFirstLanding.StandsUntil, HensOut.From);
        Assert.LessOrEqual(PassengerVoyage.AsksUntil, HensOut.From);
        Assert.Less(HensOut.From, LastBoat.From);
        Assert.Less(WhoseEvening.Others, Mathf.Min(HensOut.Latest, LastBoat.Latest));
    }
}
