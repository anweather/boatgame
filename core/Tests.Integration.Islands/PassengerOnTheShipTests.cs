// Whoever sails along on the ship (-somebody-comes; PassengerSeats, PassengerWays, PassengerAlive): their places are clear of her ropes, ladders, hatch, gangway and all that lies on her deck and hide nothing from whoever is at the wheel, they cross her deck round her masts and never through anything, stand at her rail with their hands on it, and never jump on the way there or back.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PassengerOnTheShipTests
{
    const float Person = 0.3f, Works = 0.35f, Tick = 0.05f;

    static PassengerAlive alive;

    static string People(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file);
    }

    [OneTimeSetUp]
    public void Made()
    {
        PassengerDecks.Prepare();
        alive = new PassengerAlive(new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt"))), PersonFrame.Read(File.ReadAllText(People("bodies.txt"))), 1);
    }

    static Vector3 On(Vector2 p) => new(p.x, ShipPlan.MainDeck, p.y);

    static IEnumerable<(string what, Vector2 at)> WhereSomebodyWorks()
    {
        foreach (var l in ShipPlan.Ladders) yield return ($"the {l.mast.name}'s rope ladder", new Vector2(l.stand.x, l.stand.z));
        for (int m = 0; m < ShipPlan.Masts.Length; m++)
        {
            float half = HullPlan.HalfWidth(ShipPlan.Lines, 0f) * 0.5f, z = ShipPlan.Masts[m].z;
            yield return ($"the {ShipPlan.Masts[m].name}'s halyard", new Vector2(0.12f, z - 1f));
            if (m > 0) yield return ($"the {ShipPlan.Masts[m].name}'s sheet", new Vector2(m % 2 == 1 ? half : -half, z - 1.6f));
        }
        foreach (float side in new[] { -1f, 1f }) yield return ("the gangway", new Vector2(side * PassengerWays.PortInboard, ShipPlan.GangwayPort));
        yield return ("the hatch's foot", new Vector2(0f, ShipPlan.HatchAft - 0.4f));
    }

    static IEnumerable<Vector2> Places => PassengerSeats.OnTheShip.Concat(PassengerSeats.AtTheRail);

    [Test]
    public void TheirPlacesAreFreeAndInNobodysWay()
    {
        foreach (var p in Places)
        {
            Assert.IsTrue(DeckWays.Free(On(p)), $"{p} stands in something");
            foreach (var (what, at) in WhereSomebodyWorks()) Assert.Greater((p - at).magnitude, Person + Works, $"{p}: {what} at {at}");
        }
        foreach (var a in PassengerSeats.OnTheShip)
            foreach (var b in PassengerSeats.OnTheShip)
                if (a != b) Assert.Greater((a - b).magnitude, 2f * Person);
    }

    [Test]
    public void WhoeverHasTheWheelLooksOverThemAtTheSea()
    {
        var eye = ShipPlan.HelmEye;
        const float tall = 1.75f;
        foreach (var p in Places.Append(PassengerSeats.RailOf(PassengerSeats.OnTheShip[0])))
        {
            var crown = On(p) + Vector3.up * tall;
            float down = (eye.y - crown.y) / (new Vector2(crown.x - eye.x, crown.z - eye.z).magnitude), sea = (eye.y - ShipPlan.Waterline) / ShipPlan.SeaAhead;
            Assert.Greater(down, sea, $"{p} stands before the sea she is steered over");
        }
    }

    static PersonActing Acting()
    {
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(People("Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        return new PersonActing(moves);
    }

    [Test]
    public void AtTheRailTheirHandsLieOnIt([Values] bool holds)
    {
        var acting = Acting();
        for (int who = 0; who < PassengerWords.Many; who++)
            foreach (var seat in PassengerSeats.OnTheShip)
            {
                var told = PassengerTold.Fresh();
                (told.all[who].at, told.railed, told.seat, told.atTheRail, told.walkedAt, told.does, told.doesSince) = (PassengerIs.Aboard, true, seat, true, 1.0, holds ? PassengerDoes.HoldsOn : PassengerDoes.Stands, 100.0);
                var n = alive.Now(who, told, new PassengerScene { railed = true, raft = new ShipNow { there = true, turn = Quaternion.identity } }, 200.0);
                var pose = acting.Lay(new PersonPose(alive.life.people[who].frame), n.act, n.actTime, n.seat);
                for (int i = 0; i < 2; i++)
                {
                    var hand = n.at + n.Turned * pose.at[PersonBones.Hand(i)];
                    Assert.AreEqual(ShipParts.Half(hand.z) - 0.05f, hand.x, 0.14f, $"{PassengerWords.Names[who]} from {seat}: hand {i} at {hand}, the rail's middle at {ShipParts.Half(hand.z) - 0.05f:0.00}");
                    Assert.AreEqual(ShipParts.RailTop(hand.z), hand.y, 0.13f, $"{PassengerWords.Names[who]} from {seat}: hand {i} at {hand}, the rail {ShipParts.RailTop(hand.z):0.00} high");
                }
            }
    }

    static void IsWalked(Vector3[] way, string what)
    {
        Assert.Less(DeckWays.Length(way), 14f, what);
        for (int i = 1; i < way.Length; i++)
            for (int k = 0; k <= 4; k++)
            {
                var p = Vector3.Lerp(way[i - 1], way[i], k / 4f);
                Assert.IsTrue(DeckWays.Free(p, 0.05f), $"{what}: through something at {p}");
            }
    }

    [Test]
    public void TheyCrossTheDeckRoundAllThatStandsThere()
    {
        foreach (var seat in Places)
            foreach (float side in new[] { -1f, 1f }) IsWalked(PassengerWays.FromThePort(side, seat), $"from the port {side} to {seat}");
        foreach (var seat in PassengerSeats.OnTheShip) IsWalked(PassengerWays.OverTheDeck(seat, PassengerSeats.RailOf(seat)), $"from {seat} to the rail");
    }

    static PassengerScene AtSea(Quaternion turn) => new() { railed = true, raft = new ShipNow { there = true, at = new Vector3(100f, 2.9f, 200f), turn = turn }, sea = 0f };

    [Test]
    public void TheyGetUpWalkToTheRailHoldItAndSitDownAgainWithNoJump([Values(0, 1, 2, 3, 4)] int seat, [Values(PassengerWords.Keo, PassengerWords.NetMender)] int who)
    {
        var told = PassengerTold.Fresh();
        var one = told.all[who];
        (one.at, told.railed, told.boat, told.seat) = (PassengerIs.Aboard, true, "Ship", PassengerSeats.OnTheShip[seat]);
        if (who == PassengerWords.NetMender) told.all[PassengerWords.Keo].voyages = 1;
        var rule = new PassengerVoyage(told, 1);
        var s = new PassengerSeen { raft = true, railed = true, boat = "Ship", day = 1, hour = 10f, speed = 5f, seat = told.seat };
        s.crew.Add(new PassengerCrew { id = 0, aboard = true, on = new Vector2(0f, -11f) });
        Vector3? was = null;
        var acts = new HashSet<string>();
        bool stood = false, back = false, held = false;
        for (int k = 0; k < 9000 && !back; k++)
        {
            s.world += Tick;
            s.real = Tick;
            float t = (float)s.world;
            s.leans = stood && s.world - told.doesSince > 25.0 && !held ? 16f * Mathf.Sin(t * 2f) : 2f + Mathf.Sin(t);
            s.heel = Mathf.Abs(s.leans);
            var g = AtSea(Quaternion.Euler(0f, 0f, -s.leans));
            s.at = new Vector2(100f, 200f);
            rule.Step(s);
            alive.sway.Step(g.raft.turn, Tick);
            var n = alive.Now(who, told, g, s.world);
            var on = g.raft.Local(n.at);
            Assert.That(on.y, Is.InRange(ShipPlan.MainDeck - 0.02f, ShipPlan.MainDeck + 0.02f));
            if (was is { } w) Assert.Less((on - w).magnitude, 1.6f * Tick, $"{told.does} {n.act.name} at {t:0.0}");
            was = on;
            acts.Add(n.act.name);
            stood |= told.does == PassengerDoes.Stands;
            held |= told.atTheRail && told.does == PassengerDoes.HoldsOn;
            back = held && !told.atTheRail && s.world - told.walkedAt > 12.0;
        }
        Assert.IsTrue(stood && held && back, $"stood {stood}, held {held}, sat down again {back}");
        CollectionAssert.IsSubsetOf(new[] { "walking", "at the rail, standing", "holding on, standing" }, acts);
    }

    [Test]
    public void AShipThatLiesOverSteadilyIsSatOnAndOneThatRollsIsHeldOnTo()
    {
        PassengerTold Sailed(Func<float, float> leans, out int holds)
        {
            var told = PassengerTold.Fresh();
            (told.all[0].at, told.railed, told.seat) = (PassengerIs.Aboard, true, PassengerSeats.OnTheShip[0]);
            var rule = new PassengerVoyage(told, 1);
            var s = new PassengerSeen { raft = true, railed = true, day = 1, hour = 10f, speed = 6f };
            s.crew.Add(new PassengerCrew { id = 0, aboard = true });
            holds = 0;
            for (int k = 0; k < 3000; k++)
            {
                (s.world, s.real) = (s.world + 0.2, 0.2f);
                s.leans = leans((float)s.world);
                s.heel = Mathf.Abs(s.leans);
                rule.Step(s);
                if (k > 600 && told.does is PassengerDoes.HoldsOn or PassengerDoes.Sick) holds++;
            }
            return told;
        }
        Sailed(t => 3f + 5f * 1.41f * Mathf.Sin(t), out int fresh);
        Assert.Less(fresh, 480, "a fresh wind across her, as she was measured: she is sailed in it all day");
        Sailed(t => 8f + 5.3f * 1.41f * Mathf.Sin(t), out int strong);
        Assert.Less(strong, 480, "a strong one lays her over eight degrees, and she moves no more than before");
        Sailed(t => 13f + 8.4f * 1.41f * Mathf.Sin(t), out int gale);
        Assert.Greater(gale, 2200);
    }
}
