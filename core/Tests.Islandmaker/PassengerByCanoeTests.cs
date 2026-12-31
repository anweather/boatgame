// The village's own canoe with those who sail along (-somebody-comes; PassengerByCanoe, PassengerCanoe): a crew that comes with no boat that can take whoever is visiting is told so once and they are home a day after they set out at first light; out to a ship too far off to swim to and in from her, with whoever is in it brought back when she sails off first; a call over the water to a crew that casts off after dark; and all of it the same on a friend's machine, out of a save and with a visitor left on an island in between.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PassengerByCanoeTests
{
    const float Tick = 0.2f, HourLong = 50f;
    static readonly Vector2 AtHome = Vector2.zero, AtNear = new(4000f, 0f);

    sealed class Crew
    {
        public PassengerVoyage rule;
        public readonly PassengerSeen s = new() { hour = 10f, day = 1, seat = PassengerSeats.OnTheShip[0], comesFrom = 40f, toTheRaft = 12f, toTheirs = 60f, onHer = 4f, fromTheCanoe = 50f, boat = "Raft" };
        public readonly List<PassengerSaid> heard = new();

        public Crew(PassengerTold told = null)
        {
            rule = new PassengerVoyage(told ?? PassengerTold.Fresh(), 1);
            s.asks[PassengerShores.Near] = AtNear;
        }

        public PassengerTold Told => rule.told;
        public PassengerOne Keo => Told.all[PassengerWords.Keo];
        public PassengerOne Mender => Told.all[PassengerWords.NetMender];

        public Crew Visiting()
        {
            (Keo.at, Keo.shore, Keo.voyages, Mender.at, Mender.shore, Mender.voyages) = (PassengerIs.Stays, PassengerShores.Home, 1, PassengerIs.Stays, PassengerShores.Near, 1);
            return this;
        }

        public void Lies(int shore, Vector2 off, bool ship = false)
        {
            (s.raft, s.atShore, s.railed, s.speed) = (true, shore, ship, 0f);
            s.at = s.asks[shore] + off;
            Ashore(shore);
        }

        public void ByCanoe(int shore)
        {
            (s.raft, s.atShore, s.tooSmallAt) = (false, PassengerShores.Nowhere, shore);
            Ashore(shore);
        }

        void Ashore(int shore)
        {
            s.crew.Clear();
            for (int i = 0; i < 2; i++) s.crew.Add(new PassengerCrew { id = i, at = s.asks[shore] + new Vector2(5f + i, 0f), looks = -90f });
        }

        public void Aboard()
        {
            s.crew.Clear();
            for (int i = 0; i < 2; i++) s.crew.Add(new PassengerCrew { id = i, aboard = true, at = s.at, looks = -90f });
        }

        public void Gone()
        {
            (s.raft, s.atShore, s.tooSmallAt) = (false, PassengerShores.Nowhere, PassengerShores.Nowhere);
            s.crew.Clear();
            s.crew.Add(new PassengerCrew { id = 0, at = new Vector2(2000f, 3000f) });
        }

        public void Hand(bool up)
        {
            for (int i = 0; i < s.crew.Count; i++)
            {
                var c = s.crew[i];
                c.raised = up && i == 0;
                s.crew[i] = c;
            }
        }

        public void Passes(double seconds, System.Action each = null)
        {
            for (double t = 0.0; t < seconds; t += Tick)
            {
                s.world += Tick;
                s.real = Tick;
                s.hour += Tick / HourLong;
                if (s.hour >= 24f) (s.hour, s.day) = (s.hour - 24f, s.day + 1);
                int before = Told.next;
                rule.Step(s);
                heard.AddRange(Told.said.Where(x => x.number > before));
                each?.Invoke();
            }
        }

        public void PassesTill(float hour)
        {
            for (int k = 0; k < 20000 && !(s.hour >= hour && s.hour < hour + 1f); k++) Passes(Tick);
        }

        public IEnumerable<PassengerSays> Said => heard.Select(h => PassengerWords.Named(h.line).when);
    }

    static PassengerCanoe Canoe(int shore, float water, bool far = false)
    {
        var from = shore == PassengerShores.Home ? AtHome : AtNear;
        var c = new PassengerCanoe { shore = shore, paddler = 3, name = "the salters' small canoe", walk = 20f, wet = 1, far = far };
        c.points.AddRange(new[] { from, from + new Vector2(14f, 0f), from + new Vector2(14f + water, 0f) });
        return c;
    }

    [TestCase(PassengerWords.Keo, PassengerShores.Home)]
    [TestCase(PassengerWords.NetMender, PassengerShores.Near)]
    public void ACrewWithACanoeIsToldOnceAndTheyAreHomeTheDayAfterTheySetOut(int who, int shore)
    {
        var crew = new Crew().Visiting();
        var one = crew.Told.all[who];
        crew.s.away[who] = Canoe(shore, 900f, true);
        crew.ByCanoe(shore);
        crew.Passes(120.0);
        Assert.AreEqual(1, crew.heard.Count, "said once");
        Assert.AreEqual((PassengerSays.TooSmall, who), (crew.Said.First(), PassengerWords.Named(crew.heard[0].line).who));
        Assert.AreEqual((PassengerIs.Stays, 2), (one.at, one.canoeOn));
        Assert.IsFalse(crew.rule.Found(who, 0, crew.s.world), "who goes home in the morning does not say they stay");
        crew.PassesTill(4f);
        Assert.AreEqual(PassengerIs.Stays, one.at, "not by night");
        crew.s.awaySoon[who] = true;
        crew.PassesTill(7f);
        Assert.AreEqual(PassengerIs.Stays, one.at, "whoever paddles sleeps longer");
        crew.s.awaySoon[who] = false;
        crew.Passes(1.0);
        Assert.AreEqual(PassengerIs.ByCanoe, one.at);
        Assert.AreEqual(who, crew.Told.canoes[shore].rider);
        Assert.Less(crew.Told.OnTheirWay, 0, "meanwhile somebody else may ask");
        Assert.IsTrue(crew.Told.AwayFromHome(who));
        crew.Passes(PassengerVoyage.CrossesFor + 1.0);
        Assert.AreEqual((PassengerIs.Home, PassengerTold.OwnShore(who)), (one.at, one.shore));
        Assert.IsNotNull(crew.Told.canoes[shore], "whoever paddled them is still on the way back");
        crew.Passes(PassengerVoyage.CrossesFor + 1.0);
        Assert.IsNull(crew.Told.canoes[shore]);
        Assert.AreEqual(1, crew.heard.Count, "and nothing more is said of it");
    }

    [Test]
    public void ByAStormTheyWaitAndACrewThatComesBackWithTheRaftTakesThemAfterAll()
    {
        var crew = new Crew().Visiting();
        crew.ByCanoe(PassengerShores.Home);
        crew.Passes(120.0);
        crew.Gone();
        crew.s.storm = true;
        crew.PassesTill(12f);
        crew.PassesTill(9f);
        Assert.AreEqual(PassengerIs.Stays, crew.Keo.at, "nobody paddles in a storm");
        crew.s.storm = false;
        crew.Lies(PassengerShores.Home, new Vector2(8f, 0f));
        crew.Passes(1.0);
        Assert.AreEqual(-1, crew.Keo.canoeOn);
        crew.Passes(60.0);
        CollectionAssert.Contains(crew.Said.ToList(), PassengerSays.AsksHome);
        crew.Hand(true);
        crew.Passes(60.0);
        Assert.AreEqual(PassengerIs.Aboard, crew.Keo.at);
    }

    [Test]
    public void WithNobodyToSeeItTheyGetHomeAllTheSame()
    {
        var crew = new Crew().Visiting();
        crew.ByCanoe(PassengerShores.Home);
        crew.Passes(120.0);
        crew.Gone();
        crew.PassesTill(6f);
        Assert.AreEqual(PassengerIs.ByCanoe, crew.Keo.at);
        Assert.IsNull(crew.Told.canoes[PassengerShores.Home]);
        crew.Passes(PassengerVoyage.CrossesFor + 1.0);
        Assert.AreEqual((PassengerIs.Home, PassengerShores.Near), (crew.Keo.at, crew.Keo.shore));
    }

    static Crew OffTheNearVillage(bool aboard)
    {
        var crew = new Crew();
        if (aboard) (crew.Mender.at, crew.Mender.voyages, crew.Told.railed, crew.Told.voyage, crew.Told.seat) = (PassengerIs.Aboard, 1, true, 1, PassengerSeats.OnTheShip[0]);
        crew.Lies(PassengerShores.Near, new Vector2(150f, 0f), true);
        (crew.s.noWayToHer, crew.s.no, crew.s.canoe, crew.s.boat) = (true, ShoreNo.Far, Canoe(PassengerShores.Near, 130f), "Ship");
        return crew;
    }

    [Test]
    public void ToAShipTooFarOffToSwimToTheyArePaddledOut()
    {
        var crew = OffTheNearVillage(false);
        crew.Passes(30.0);
        Assert.AreEqual(PassengerIs.Asks, crew.Keo.at);
        crew.Hand(true);
        crew.Passes(1.0);
        Assert.AreEqual(PassengerIs.Boards, crew.Keo.at);
        var canoe = crew.Told.CanoeOf(PassengerWords.Keo);
        Assert.IsNotNull(canoe);
        crew.Aboard();
        crew.Passes(canoe.Reaches);
        Assert.AreEqual(PassengerIs.Boards, crew.Keo.at, "still climbing");
        crew.Passes(PassengerCanoe.ClimbsFor + 6.0);
        Assert.AreEqual(PassengerIs.Aboard, crew.Keo.at);
        Assert.IsTrue(canoe.GoesBack(crew.s.world));
        crew.s.canoe = null;
        crew.s.atShore = PassengerShores.Nowhere;
        crew.Passes(canoe.Reaches + 5.0);
        Assert.IsNull(crew.Told.canoes[PassengerShores.Near], "she lies on the beach again");
        Assert.AreEqual(PassengerIs.Aboard, crew.Keo.at);
    }

    [TestCase(5.0, PassengerIs.GoesHome)]
    [TestCase(60.0, PassengerIs.ComesAshore)]
    public void AShipThatSailsOffFirstLeavesNobodyOnTheWater(double after, PassengerIs then)
    {
        var crew = OffTheNearVillage(false);
        crew.Passes(30.0);
        crew.Hand(true);
        crew.Passes(after);
        crew.s.atShore = PassengerShores.Nowhere;
        crew.Passes(0.4);
        Assert.AreEqual(then, crew.Keo.at);
        crew.Passes(200.0);
        Assert.AreEqual((PassengerIs.Home, PassengerShores.Near), (crew.Keo.at, crew.Keo.shore));
        Assert.IsNull(crew.Told.canoes[PassengerShores.Near]);
    }

    [Test]
    public void WhoeverTheShipHasBroughtIsFetchedInAndSaysSoOnce()
    {
        var crew = OffTheNearVillage(true);
        crew.Aboard();
        crew.Passes(4.0);
        Assert.AreEqual(PassengerIs.Aboard, crew.Mender.at);
        Assert.AreEqual(1, crew.Said.Count(w => w == PassengerSays.CanoeComes));
        var canoe = crew.Told.CanoeOf(PassengerWords.NetMender);
        crew.Passes(canoe.Reaches);
        Assert.AreEqual(PassengerIs.ComesAshore, crew.Mender.at);
        Assert.AreEqual(PassengerShores.Near, crew.Mender.shore);
        crew.Passes(200.0);
        Assert.AreEqual(PassengerIs.Stays, crew.Mender.at);
        Assert.IsNull(crew.Told.canoes[PassengerShores.Near]);
        Assert.AreEqual(1, crew.Said.Count(w => w == PassengerSays.CanoeComes));
        CollectionAssert.DoesNotContain(crew.Said.ToList(), PassengerSays.TooFar);
    }

    [Test]
    public void WhereSheSailsOnTheCanoeTurnsRoundAndTheyStayAboard()
    {
        var crew = OffTheNearVillage(true);
        crew.Aboard();
        crew.Passes(40.0);
        (crew.s.speed, crew.s.atShore) = (4f, PassengerShores.Nowhere);
        crew.Passes(0.4);
        Assert.AreEqual(PassengerIs.Aboard, crew.Mender.at);
        Assert.IsTrue(crew.Told.canoes[PassengerShores.Near].GoesBack(crew.s.world));
        crew.Passes(60.0);
        Assert.IsNull(crew.Told.canoes[PassengerShores.Near]);
        Assert.AreEqual(PassengerIs.Aboard, crew.Mender.at);
    }

    [Test]
    public void AFriendsMachineAndALateFriendHaveTheCanoeInTheSamePlace()
    {
        var crew = OffTheNearVillage(false);
        crew.Passes(30.0);
        crew.Hand(true);
        crew.Passes(1.0);
        crew.Aboard();
        for (int k = 0; k < 40; k++)
        {
            crew.Passes(5.0);
            Assert.IsTrue(PassengerTold.TryRead(crew.Told.Text(false), out var friends));
            Assert.AreEqual(crew.Told.Text(false), friends.Text(false));
            if (crew.Told.canoes[PassengerShores.Near] is not { } mine) continue;
            var theirs = friends.canoes[PassengerShores.Near];
            Assert.AreEqual((mine.StageAt(crew.s.world), mine.name, mine.paddler), (theirs.StageAt(crew.s.world), theirs.name, theirs.paddler));
            Assert.AreEqual(mine.MetresGone(crew.s.world), theirs.MetresGone(crew.s.world), 0.1f);
        }
    }

    [Test]
    public void ASaveMadeAtAnySecondOfTheWayLosesNobody()
    {
        void Opens(Crew crew, int who, PassengerIs[] may)
        {
            Assert.IsTrue(PassengerTold.TryRead(crew.Told.Text(), out var saved));
            saved.BeginsAgain(crew.s.world);
            var one = saved.all[who];
            CollectionAssert.Contains(may, one.at);
            if (one.at == PassengerIs.Home) Assert.AreEqual(PassengerTold.OwnShore(who), one.shore);
            Assert.IsTrue(saved.canoes.All(c => c == null));
            var again = new Crew(saved);
            again.s.world = crew.s.world;
            again.Gone();
            again.Passes(PassengerVoyage.LeftFor + 400.0);
            CollectionAssert.Contains(new[] { PassengerIs.Home, PassengerIs.Stays }, one.at);
        }
        var ship = OffTheNearVillage(false);
        ship.Passes(30.0);
        ship.Hand(true);
        for (int k = 0; k < 30; k++)
        {
            Opens(ship, PassengerWords.Keo, new[] { PassengerIs.Home, PassengerIs.Aboard });
            ship.Passes(7.0);
        }
        var home = new Crew().Visiting();
        home.ByCanoe(PassengerShores.Home);
        home.Passes(20.0);
        int promised = home.Keo.canoeOn;
        Assert.AreEqual(2, promised);
        for (int k = 0; k < 40; k++)
        {
            Opens(home, PassengerWords.Keo, new[] { PassengerIs.Home, PassengerIs.Stays });
            Assert.IsTrue(PassengerTold.TryRead(home.Told.Text(), out var kept));
            Assert.AreEqual(home.Keo.canoeOn, kept.all[PassengerWords.Keo].canoeOn);
            home.Passes(50.0);
        }
    }

    [Test]
    public void ASaveOfTheRoundBeforeIsStillRead()
    {
        const string old = "along 3\none 0 6 100 0 1 1 1 0 0 -1 0 0 0\none 1 0 0 0 0 -1 -1 0 0 -1 0 0 0\nvoyage 1 0 0 0 0 0 0 0 0\n";
        Assert.IsTrue(PassengerTold.TryRead(old, out var told));
        Assert.AreEqual((PassengerIs.Stays, -1), (told.all[0].at, told.all[0].canoeOn));
        Assert.IsFalse(PassengerTold.TryRead("along 4\ncanoe 0 3 0 1 - 1 1 1 1 0 1 9 0 0\n", out _), "half a line is not a canoe");
    }

    [Test]
    public void AVisitorLeftOnAnIslandInBetweenIsFetchedAndSaysSoTheNextTimeAndOnlyThen()
    {
        var crew = new Crew();
        (crew.Keo.at, crew.Keo.voyages, crew.Told.voyage) = (PassengerIs.Aboard, 1, 1);
        (crew.s.raft, crew.s.at, crew.s.otherLand) = (true, new Vector2(3000f, 900f), true);
        crew.s.crew.Add(new PassengerCrew { id = 0, at = crew.s.at + Vector2.right * 20f });
        crew.Passes(120.0);
        Assert.AreEqual(PassengerIs.Aboard, crew.Keo.at, "while the crew looks round they sit in her");
        crew.s.crew[0] = new PassengerCrew { id = 0, at = new Vector2(6000f, 3000f) };
        crew.Passes(PassengerVoyage.LeftFor + 5.0);
        Assert.AreEqual((PassengerIs.Home, PassengerShores.Near, true), (crew.Keo.at, crew.Keo.shore, crew.Keo.left));
        crew.heard.Clear();
        crew.s.otherLand = false;
        (crew.s.day, crew.s.hour) = (3, 10f);
        crew.Lies(PassengerShores.Near, new Vector2(8f, 0f));
        crew.Passes(60.0);
        CollectionAssert.AreEqual(new[] { PassengerSays.WasLeft, PassengerSays.Asks }, crew.Said.Take(2).ToArray());
        crew.heard.Clear();
        (crew.s.day, crew.s.hour) = (4, 10f);
        crew.Passes(200.0);
        CollectionAssert.DoesNotContain(crew.Said.ToList(), PassengerSays.WasLeft);
    }

    static Crew CastsOff(float hour, float faster, bool up = true)
    {
        var crew = new Crew();
        crew.s.hour = hour;
        crew.s.up[PassengerWords.Keo] = up;
        crew.Lies(PassengerShores.Near, new Vector2(6f, 0f));
        crew.Aboard();
        for (int k = 0; k < 90; k++)
        {
            crew.s.at += Vector2.right * faster;
            crew.s.atShore = (crew.s.at - AtNear).magnitude < 46f ? PassengerShores.Near : PassengerShores.Nowhere;
            crew.s.speed = faster;
            for (int i = 0; i < 2; i++)
            {
                var c = crew.s.crew[i];
                c.at = crew.s.at;
                crew.s.crew[i] = c;
            }
            crew.Passes(1.0);
        }
        return crew;
    }

    [Test]
    public void WhoCastsOffAfterDarkIsCalledToOnceByWhoeverIsStillUp([Values(19f, 20.5f, 22.4f)] float hour, [Values(0.8f, 1.6f)] float speed)
    {
        var crew = CastsOff(hour, speed);
        CollectionAssert.AreEqual(new[] { PassengerSays.InTheMorning }, crew.Said.ToArray());
        Assert.AreEqual(2, crew.Keo.promised);
        Assert.AreEqual(PassengerIs.Home, crew.Keo.at, "and goes back to bed");
        Assert.AreEqual(0, CastsOff(hour, speed, false).heard.Count, "who sleeps calls nobody");
    }

    [Test]
    public void ACrewThatTurnsBackFindsThemThereAtFirstLight()
    {
        var crew = CastsOff(19f, 0.8f);
        crew.Lies(PassengerShores.Near, new Vector2(8f, 0f));
        crew.PassesTill(5.4f);
        Assert.AreEqual(PassengerIs.Asks, crew.Keo.at);
        Assert.IsTrue(crew.Keo.Bundle);
    }

    [Test]
    public void ByDayNobodyCallsAfterACrewThatSails()
    {
        Assert.AreEqual(0, CastsOff(12f, 1f).heard.Count);
    }

    [Test]
    public void AHandRaisedOutOnTheWaterIsAnswered()
    {
        var crew = new Crew();
        crew.s.hour = 19f;
        crew.Lies(PassengerShores.Near, new Vector2(30f, 0f));
        crew.Aboard();
        crew.Hand(true);
        crew.Passes(40.0);
        CollectionAssert.AreEqual(new[] { PassengerSays.InTheMorning, PassengerSays.Agreed }, crew.Said.ToArray());
    }
}
