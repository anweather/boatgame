// The two who sail along as living bodies (PassengerAlive), over world 1's two villages: they are seen from the first word to the last with no jump, sit in her with their hands on nothing of hers, point along the true way, hang beside her in the water, and end a step from whoever they came for; and nobody is in two places, at home and away.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PassengerAliveTests
{
    const int World1 = 1;
    const float Tick = 0.1f;

    static HomeVillageAlive home;
    static NearVillageAlive near;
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
        var rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        var frames = PersonFrame.Read(File.ReadAllText(People("bodies.txt")));
        home = HomeVillageAlive.Of(IslandPlan.Home(World1), rows, frames, 1);
        near = new NearVillageAlive(new NearIsleLaid().Plan, new Vector2(4200f, 900f), rows, frames, 50f, 1);
        alive = new PassengerAlive(rows, frames, World1);
    }

    static LiveVillage VillageOf(int shore) => shore == PassengerShores.Home ? home : near;

    static Vector3 AsksAt(int shore) => PassengerPlaces.AsksAt(shore, home.plan, near.Plan, near.Isle);

    sealed class Voyage
    {
        public readonly PassengerVoyage rule = new(PassengerTold.Fresh(), World1);
        public readonly PassengerSeen s = new() { raft = true, day = 1 };
        public readonly PassengerScene g = new() { sea = 0f };
        public readonly int who, from, to;
        public Quaternion turn = Quaternion.Euler(0f, 30f, 0f);
        public Vector3 at;
        float hour = 10.4f;
        public LiveNow now;

        public Voyage(int who)
        {
            this.who = who;
            (from, to) = (PassengerTold.OwnShore(who), PassengerTold.KinShore(who));
            if (who != PassengerWords.Keo) rule.told.all[PassengerWords.Keo].voyages = 1;
            for (int k = 0; k < 2; k++)
            {
                g.villages[k] = VillageOf(k);
                g.asks[k] = AsksAt(k);
                s.asks[k] = new Vector2(g.asks[k].x, g.asks[k].z);
            }
            Lies(from);
            s.seat = PassengerSeats.Rather;
            s.crew.Add(new PassengerCrew { id = 0, at = s.asks[from] + Vector2.one * 0.9f });
        }

        public void Lies(int shore)
        {
            var sea = VillageOf(shore) is HomeVillageAlive h ? h.plan.site.toSea : near.Plan.site.toSea;
            at = g.asks[shore] + new Vector3(sea.x, 0f, sea.y) * 5f;
            at.y = 0.2f;
            (s.atShore, s.speed) = (shore, 0f);
        }

        public PassengerOne One => rule.told.all[who];

        public void Step()
        {
            hour += Tick / 50f;
            s.world += Tick;
            (s.real, s.hour) = (Tick, hour);
            s.at = new Vector2(at.x, at.z);
            for (int k = 0; k < 2; k++) g.t[k] = VillageOf(k).SecondsAt(hour);
            g.raft = new ShipNow { there = true, at = at, turn = turn };
            PassengerPlaces.Metres(s, rule.told, g);
            rule.Step(s);
            alive.sway.Step(turn, Tick);
            now = alive.Now(who, rule.told, g, s.world);
        }
    }

    [TestCase(PassengerWords.Keo)]
    [TestCase(PassengerWords.NetMender)]
    public void FromTheFirstWordToTheLastTheyAreSeenAndNeverJump(int who)
    {
        var v = new Voyage(who);
        var was = Vector3.zero;
        var been = new HashSet<PassengerIs>();
        float most = who == PassengerWords.Keo ? 4.2f : 2.4f;
        for (int k = 0; k < 9000 && v.One.at != PassengerIs.Stays; k++)
        {
            var c = v.s.crew[0];
            c.raised = v.One.at == PassengerIs.Asks && v.s.world - v.One.since > v.One.takes + 3f;
            v.s.crew[0] = c;
            if (v.One.at == PassengerIs.Aboard && v.s.world - v.One.since > 30.0) v.Lies(v.to);
            var raftWas = v.at;
            var before = v.One.at;
            v.Step();
            been.Add(v.One.at);
            if (v.One.at == PassengerIs.Home) continue;
            Assert.IsTrue(v.now.seen, $"{v.One.at} at {v.s.world:0.0}");
            bool moored = before == PassengerIs.Aboard && (v.at - raftWas).magnitude > 1f;
            if (was != Vector3.zero && !moored && (raftWas - v.at).magnitude < 0.01f && v.s.world - v.One.since > Tick * 2f)
                Assert.Less(new Vector2(v.now.at.x - was.x, v.now.at.z - was.z).magnitude / Tick, most, $"{v.One.at} at {v.s.world:0.0}");
            was = v.now.at;
        }
        CollectionAssert.IsSubsetOf(new[] { PassengerIs.Asks, PassengerIs.Boards, PassengerIs.Aboard, PassengerIs.ComesAshore, PassengerIs.Stays }, been);
        var kin = VillageOf(v.to).life.Now(VillageOf(v.to).life.people[PassengersKept.MeetsThem(who, v.to)], v.g.t[v.to]);
        if (kin.seen) Assert.Less((v.now.at - kin.at).magnitude, 1.2f);
    }

    [Test]
    public void WhoIsAwayIsNotAtHome()
    {
        var kept = new PassengersKept { on = true };
        Assert.IsFalse(kept.Away(near, NearVillageFolk.Keo));
        kept.told.all[PassengerWords.Keo].at = PassengerIs.Aboard;
        Assert.IsTrue(kept.Away(near, NearVillageFolk.Keo));
        Assert.IsFalse(kept.Away(near, NearVillageFolk.Hano));
        Assert.IsFalse(kept.Away(home, NearVillageFolk.Keo), "home's sixth is somebody else");
        Assert.IsFalse(kept.Away(home, HomeCast.Famer));
        kept.on = false;
        Assert.IsFalse(kept.Away(near, NearVillageFolk.Keo));
        Assert.AreEqual("", kept.Saved);
        kept.loaded = "along 1\n";
        Assert.AreEqual("along 1\n", kept.Saved, "a save opened without the switch keeps who was away");
    }

    static PassengerScene AtSea(Quaternion turn) => new() { raft = new ShipNow { there = true, at = new Vector3(100f, 0.1f, 200f), turn = turn }, sea = 0f };

    static PassengerTold Doing(int who, PassengerDoes does)
    {
        var told = PassengerTold.Fresh();
        (told.all[who].at, told.all[who].since) = (PassengerIs.Aboard, 0.0);
        (told.does, told.doesSince, told.seat) = (does, 20.0, PassengerSeats.Rather);
        return told;
    }

    [Test]
    public void AboardTheyStayOnTheirPlaceHoweverSheLies()
    {
        foreach (int who in new[] { PassengerWords.Keo, PassengerWords.NetMender })
            foreach (PassengerDoes does in Enum.GetValues(typeof(PassengerDoes)))
            {
                var told = Doing(who, does);
                var g = AtSea(Quaternion.Euler(9f, 130f, -14f));
                var n = alive.Now(who, told, g, 40.0);
                Assert.IsTrue(n.seen && n.act != null, $"{who} {does}");
                var on = g.raft.Local(n.at);
                Assert.AreEqual(PassengerAlive.RaftHigh, on.y, 0.01f);
                Assert.IsTrue(Mathf.Abs(on.x) < PassengerSeats.HalfWide && Mathf.Abs(on.z) < PassengerSeats.HalfLong);
                Assert.AreEqual(does is PassengerDoes.AtTheRudder or PassengerDoes.Steers, Mathf.Abs(on.z - PassengerSeats.ByTheRudder.y) < 0.01f);
            }
    }

    [Test]
    public void TheirPlacesAreWhereTheRaftHasThem()
    {
        var d = BoatDesign.Raft;
        Assert.AreEqual(RaftCrossBeams.Middle(1, d.length), PassengerSeats.BeamAt, 0.01f);
        Assert.AreEqual(d.mastForward, PassengerSeats.MastAt, 0.01f);
        Assert.AreEqual((d.beam * 0.5f, d.length * 0.5f), (PassengerSeats.HalfWide, PassengerSeats.HalfLong));
        Assert.AreEqual(RaftCrossBeams.TopOver(new Vector3(-0.42f, 0f, -1.28f), 0f, d.beam / 6f, d.beam, d.length), PassengerSeats.BeamHigh, 0.02f);
        Assert.Less(Mathf.Sqrt(d.sailArea) * 0.5f, PassengerSeats.SailReaches);
        var hand = new Vector3(PassengerSeats.ByTheRudder.x + HandsAboard.OutToTheRudder, HandsAboard.RudderHigh, PassengerSeats.ByTheRudder.y + HandsAboard.RudderBack);
        var tiller = RaftParts.SteerPivot(new RaftParts.Raft(d.length, d.beam, d.depth));
        Assert.Less(Mathf.Abs(hand.x - tiller.x), 0.05f);
        Assert.That(hand.z, Is.InRange(tiller.z, tiller.z + 0.9f * Grips.HandleSize(d.length) - 0.03f));
    }

    [Test]
    public void TheArmLiesAlongTheWayToWhatIsTold()
    {
        foreach (int who in new[] { PassengerWords.Keo, PassengerWords.NetMender })
            for (int bearing = 0; bearing < 360; bearing += 45)
            {
                var told = Doing(who, PassengerDoes.Points);
                var g = AtSea(Quaternion.Euler(0f, 130f, 0f));
                told.sightAt = new Vector2(100f + 700f * Mathf.Sin(bearing * Mathf.Deg2Rad), 200f + 700f * Mathf.Cos(bearing * Mathf.Deg2Rad));
                var n = alive.Now(who, told, g, 23.0);
                Assert.AreEqual(0f, Mathf.DeltaAngle(bearing, n.turn), 1f);
                StringAssert.StartsWith("pointing out to sea", n.act.name);
                Assert.IsNotNull(n.looks);
            }
    }

    [Test]
    public void InTheWaterTheirHeadIsOverItAndTheyComeToHerSide()
    {
        var told = Doing(PassengerWords.Keo, PassengerDoes.HoldsOn);
        told.all[PassengerWords.Keo].at = PassengerIs.InTheWater;
        var g = AtSea(Quaternion.identity);
        told.from = new Vector2(92f, 200f);
        float far = float.PositiveInfinity;
        for (double world = 0.0; world < 12.0; world += 0.5)
        {
            var n = alive.Now(PassengerWords.Keo, told, g, world);
            float tall = alive.life.people[PassengerWords.Keo].frame.height;
            Assert.That(n.at.y + tall * 0.93f, Is.InRange(0.1f, 0.5f));
            float now = new Vector2(n.at.x - g.raft.at.x, n.at.z - g.raft.at.z).magnitude;
            Assert.LessOrEqual(now, far + 0.1f);
            far = now;
        }
        Assert.Less(far, 1.8f);
    }

    [Test]
    public void ByTheirSideTheyAreInNobody()
    {
        int close = 0, seen = 0;
        foreach (var (who, shore) in new[] { (PassengerWords.Keo, PassengerShores.Home), (PassengerWords.NetMender, PassengerShores.Near) })
        {
            var told = PassengerTold.Fresh();
            (told.all[who].at, told.all[who].shore, told.all[who].since) = (PassengerIs.Stays, shore, -1000.0);
            var village = VillageOf(shore);
            var g = new PassengerScene();
            g.villages[shore] = village;
            for (float hour = 7f; hour < 20f; hour += 0.05f)
            {
                g.t[shore] = village.SecondsAt(hour);
                var n = alive.Now(who, told, g, hour);
                if (!n.seen || n.walks) continue;
                seen++;
                foreach (var p in village.life.people)
                    if (village.life.Now(p, g.t[shore]) is { seen: true, walks: false } o && (o.at - n.at).magnitude < 0.42f) close++;
            }
        }
        Assert.Greater(seen, 200);
        Assert.LessOrEqual(close, seen / 50);
    }
}
