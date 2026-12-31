// The village's canoe with its people in it (-somebody-comes; CanoeFinds, PassengerInCanoe), over the two villages of worlds 1 to 6: from the beach of each there is a way for her out of sight and out to a ship that lies off the near village as near as her draught lets her, over water deep enough and past every house and the dock; and whoever paddles and whoever rides is seen from the first step to the last with no jump, sits in her and not beside her, and nobody sits in anybody.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PassengerCanoeTests
{
    const float Tick = 0.1f, Hour = 9.5f;

    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static readonly Dictionary<int, HomeVillageAlive> homes = new();
    static NearVillageAlive near;
    static readonly Vector2 Isle = new(4200f, 900f);

    static string People(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file);
    }

    [OneTimeSetUp]
    public void Made()
    {
        PassengerDecks.Fill();
        rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(People("bodies.txt")));
        near = new NearVillageAlive(new NearIsleLaid().Plan, Isle, rows, frames, 50f, 1);
    }

    static HomeVillageAlive Home(int world)
    {
        lock (homes)
        {
            if (!homes.TryGetValue(world, out var home)) homes[world] = home = HomeVillageAlive.Of(IslandPlan.Home(world), rows, frames, 1);
            return home;
        }
    }

    static (LiveVillage village, HomeVillagePlan plan, Vector2 off) At(int shore, int world) => shore == PassengerShores.Home ? (Home(world), Home(world).plan, Vector2.zero) : (near, near.Plan, near.Isle);

    static CanoeFinds.Beach Beach(int shore, int world)
    {
        var (village, plan, off) = At(shore, world);
        return CanoeFinds.On(plan, shore, off, village.High, p => village.Walled(p) ? -1f : RoomAshore.Most, 0f);
    }

    static ShipNow Ship(int shore, int world)
    {
        var (village, plan, off) = At(shore, world);
        var asks = PassengerPlaces.AsksAt(shore, plan, plan, off);
        var ask = new Vector2(asks.x, asks.z);
        var sea = plan.site.toSea.normalized;
        var along = new Vector2(sea.y, -sea.x);
        for (float d = 20f; d < 300f; d += 2f)
            if (OwnRaftPlan.DeepAlongside(ask + sea * d, along, sea, ShipPlan.Length, ShipPlan.Breadth, village.High, -OwnRaftPlan.ShipDeep(ShipPlan.Draft)))
                return new ShipNow { there = true, at = new Vector3((ask + sea * d).x, -ShipPlan.Waterline, (ask + sea * d).y), turn = Quaternion.LookRotation(new Vector3(along.x, 0f, along.y), Vector3.up) };
        return default;
    }

    static PassengerCanoe Found(int shore, int world, int who, bool far)
    {
        var (village, plan, off) = At(shore, world);
        var canoe = CanoeFinds.Canoe(plan, shore);
        Assert.IsNotNull(canoe, "the village has one");
        float t = village.SecondsAt(Hour);
        int paddler = CanoeFinds.Paddler(village, shore, canoe.hut, PassengersKept.MeetsThem(who, shore), t);
        Assert.GreaterOrEqual(paddler, 0);
        Assert.AreNotEqual(PassengersKept.MeetsThem(who, shore), paddler);
        float walk = CanoeFinds.Walk(village, paddler, canoe.at + off, t);
        return far ? CanoeFinds.OverTheWater(Beach(shore, world), canoe, shore, paddler, walk) : CanoeFinds.ToTheShip(Beach(shore, world), canoe, shore, paddler, walk, Ship(shore, world));
    }

    static void IsAWay(PassengerCanoe c, int shore, int world, string what)
    {
        var (village, _, _) = At(shore, world);
        Assert.IsNotNull(c, $"{what}: no way");
        var on = Beach(shore, world);
        for (float m = 0f; m < c.Sand; m += 0.5f) Assert.IsFalse(village.Walled(c.Along(m).at) || on.ByTheDock(c.Along(m).at), $"{what}: through a house or the dock");
        for (float m = c.Sand; m < c.Sand + c.Water; m += 1f)
        {
            var p = c.Along(m).at;
            Assert.Less(village.High(p), -PassengerAlive.CanoeDraws, $"{what}: aground {m - c.Sand:0} m out");
            Assert.IsFalse(on.ByTheDock(p), $"{what}: under the dock");
        }
        Assert.Less(c.AfloatAfter, 220f, what);
        TestContext.Out?.WriteLine($"{what}: '{c.name}', {c.walk:0} s to her, {c.Sand:0} m of sand, {c.Water:0} m of water, {c.Reaches:0} s");
    }

    [Test]
    public void FromEitherBeachThereIsAWayOutOfSight([NUnit.Framework.Range(1, 6)] int world)
    {
        IsAWay(Found(PassengerShores.Home, world, PassengerWords.Keo, true), PassengerShores.Home, world, $"world {world}, home");
        if (world == 1) IsAWay(Found(PassengerShores.Near, world, PassengerWords.NetMender, true), PassengerShores.Near, world, "the near village");
        Assert.Less(Found(PassengerShores.Home, world, PassengerWords.Keo, true).Reaches, PassengerVoyage.CrossesFor * 0.9f);
    }

    [Test]
    public void AndOutToAShipThatLiesAsNearAsSheCan([NUnit.Framework.Range(1, 6)] int world)
    {
        IsAWay(Found(PassengerShores.Home, world, PassengerWords.Keo, false), PassengerShores.Home, world, $"world {world}, home");
        if (world == 1) IsAWay(Found(PassengerShores.Near, world, PassengerWords.Keo, false), PassengerShores.Near, world, "the near village");
        Assert.AreEqual((HomeVillageLaid.HasAFloat, HomeVillageLaid.FloatOut), (PassengerCanoe.FloatFrom, PassengerCanoe.FloatOut));
        var c = Found(PassengerShores.Home, world, PassengerWords.Keo, false).SetsOut(PassengerWords.Keo, 0.0, PassengerCanoe.NotYet);
        Assert.IsTrue(c.HasAFloat);
        var ship = Ship(PassengerShores.Home, world);
        var g = new PassengerScene { railed = true, raft = ship };
        foreach (double before in new[] { 0.0, 1.0, 2.0 })
        {
            var lies = new PassengerAlive(rows, frames, 1).CanoeAt(c, g, Home(world), c.Reaches - before);
            foreach (float z in new[] { -0.36f, 0f, 0.36f })
                foreach (float x in new[] { -0.45f, PassengerCanoe.FloatOut })
                    Assert.Greater(Mathf.Abs(ship.Local(lies.at + lies.turn * new Vector3(x, 0f, z * c.length)).x), PassengerSeats.ShipHalfWide, $"world {world}: {before} s before she is there, {x} {z}");
        }
    }

    sealed class Scene
    {
        public readonly PassengerAlive alive = new(rows, frames, 1);
        readonly PassengerAlive friends = new(rows, frames, 1);
        public readonly PassengerScene g = new();
        public readonly PassengerSeen s = new() { day = 1, hour = Hour };
        public readonly PassengerVoyage rule;
        public readonly int shore, who, world;
        readonly LiveVillage village;
        Vector3? wasRider, wasPaddler;
        PassengerIs was;
        bool wasOut;
        public readonly HashSet<string> did = new();

        public Scene(int shore, int who, int world, PassengerTold told)
        {
            (this.shore, this.who, this.world) = (shore, who, world);
            rule = new PassengerVoyage(told, 1);
            village = At(shore, world).village;
            for (int k = 0; k < 2; k++)
            {
                var (v, plan, off) = At(k, world);
                g.villages[k] = v;
                g.asks[k] = PassengerPlaces.AsksAt(k, plan, plan, off);
                s.asks[k] = new Vector2(g.asks[k].x, g.asks[k].z);
            }
            g.seaAt = p => 0.06f * Mathf.Sin(p.x * 0.4f + (float)s.world);
            s.crew.Add(new PassengerCrew { id = 0, at = s.asks[shore] + Vector2.one });
        }

        public PassengerOne One => rule.told.all[who];

        public void HasAShip()
        {
            (g.railed, g.raft) = (true, Ship(shore, world));
            (s.raft, s.railed, s.atShore, s.seat, s.at) = (true, true, shore, PassengerSeats.OnTheShip[1], new Vector2(g.raft.at.x, g.raft.at.z));
            (s.boat, s.no, s.noWayToHer, s.canoe) = ("Ship", ShoreNo.Far, true, Found(shore, world, who, false));
        }

        void NoJump(ref Vector3? before, LiveNow n, bool may, float most, string what)
        {
            if (!n.seen)
            {
                before = null;
                return;
            }
            var middle = n.at + n.Turned * Vector3.up * 0.6f;
            if (before is { } w && !may) Assert.Less((middle - w).magnitude, most, $"{what} {One.at} {n.act.name} at {s.world - One.since:0.0}");
            before = middle;
        }

        void IsTheSameForAFriend(LiveNow rider)
        {
            Assert.IsTrue(PassengerTold.TryRead(rule.told.Text(false), out var told));
            friends.sway.Step(g.raft.there ? g.raft.turn : Quaternion.identity, Tick);
            var theirs = friends.Now(who, told, g, s.world);
            Assert.AreEqual(rider.seen, theirs.seen, $"{One.at}");
            if (rider.seen) Assert.Less((rider.at - theirs.at).magnitude, 0.12f, $"{One.at} {rider.act.name}: a friend has them elsewhere");
            if (rule.told.canoes[shore] is not { } mine || told.canoes[shore] is not { } same) return;
            var (a, b) = (alive.CanoeAt(mine, g, village, s.world), friends.CanoeAt(same, g, village, s.world));
            Assert.Less((a.at - b.at).magnitude, 0.05f);
            Assert.Less(Vector3.Angle(a.turn * Vector3.forward, b.turn * Vector3.forward), 0.5f);
        }

        public void Step()
        {
            s.world += Tick;
            s.hour += Tick / 50f;
            s.real = Tick;
            for (int k = 0; k < 2; k++) g.t[k] = g.villages[k].SecondsAt(s.hour);
            PassengerPlaces.Metres(s, rule.told, g);
            rule.Step(s);
            alive.sway.Step(g.raft.there ? g.raft.turn : Quaternion.identity, Tick);
            var rider = alive.Now(who, rule.told, g, s.world);
            NoJump(ref wasRider, rider, One.at is PassengerIs.Stays or PassengerIs.IsMet or PassengerIs.GoesHome || was != One.at && One.at is PassengerIs.Asks or PassengerIs.ByCanoe, 0.62f, "the rider");
            was = One.at;
            if (rider.seen) did.Add(rider.act.name);
            if (Mathf.RoundToInt((float)s.world / Tick) % 10 == 0) IsTheSameForAFriend(rider);
            if (rule.told.canoes[shore] is not { } c || s.world < c.began || c.Over(s.world))
            {
                wasPaddler = null;
                return;
            }
            var paddler = alive.Paddler(c, g, s.world);
            NoJump(ref wasPaddler, paddler, c.GoesBack(s.world) != wasOut && c.StageAt(s.world) != CanoeStage.AtTheEnd, 0.62f, "the paddler");
            wasOut = c.GoesBack(s.world);
            if (!paddler.seen) return;
            did.Add("paddler " + paddler.act.name);
            if (c.StageAt(s.world) is not (CanoeStage.Paddles or CanoeStage.AtTheEnd)) return;
            var lies = alive.CanoeAt(c, g, village, s.world);
            foreach (var n in rider.act != null && rider.act.name == "hands on the knees, on a seat" && rider.seen && rider.share >= 1f ? new[] { paddler, rider } : new[] { paddler })
            {
                var on = Quaternion.Inverse(lies.turn) * (n.at - lies.at);
                Assert.Less(Mathf.Abs(on.x), 0.05f);
                Assert.Less(Mathf.Abs(on.z), c.length * 0.5f - 0.3f);
                Assert.That(on.y, Is.InRange(0f, 0.12f));
            }
            if (rider.seen && rider.act.name == "hands on the knees, on a seat") Assert.Greater((rider.at - paddler.at).magnitude, 1f, "one before the other");
            Assert.That(lies.at.y, Is.InRange(-0.35f, 0.1f), "she floats");
        }
    }

    static PassengerTold Visiting()
    {
        var told = PassengerTold.Fresh();
        told.all[PassengerWords.Keo].voyages = 1;
        return told;
    }

    [TestCase(PassengerShores.Near, PassengerWords.Keo)]
    [TestCase(PassengerShores.Home, PassengerWords.NetMender)]
    public void OutToTheShipAndUpHerSideWithNoJump(int shore, int who)
    {
        var scene = new Scene(shore, who, 1, Visiting());
        scene.HasAShip();
        for (int k = 0; k < 9000 && !(scene.One.at == PassengerIs.Aboard && scene.rule.told.canoes[shore] == null); k++)
        {
            var c = scene.s.crew[0];
            c.raised = scene.One.at == PassengerIs.Asks && scene.s.world - scene.One.since > scene.One.takes + 3f;
            scene.s.crew[0] = c;
            scene.Step();
        }
        Assert.AreEqual(PassengerIs.Aboard, scene.One.at);
        Assert.IsNull(scene.rule.told.canoes[shore], "and she lies on the beach again");
        CollectionAssert.IsSubsetOf(new[] { "hands on the knees, on a seat", "down the side, going", "paddler " + PaddlingHands.Paddling, "paddler walking" }, scene.did);
        Assert.IsTrue(scene.did.Any(d => d.StartsWith("paddler pushing a boat")));
        var on = scene.g.raft.Local(scene.alive.Now(who, scene.rule.told, scene.g, scene.s.world).at);
        Assert.Less((new Vector2(on.x, on.z) - scene.rule.told.seat).magnitude, 0.3f);
    }

    [TestCase(PassengerShores.Near, PassengerWords.NetMender)]
    [TestCase(PassengerShores.Near, PassengerWords.Keo)]
    [TestCase(PassengerShores.Home, PassengerWords.Keo)]
    public void FetchedInFromTheShipWithNoJump(int shore, int who)
    {
        var told = Visiting();
        var one = told.all[who];
        (one.at, one.voyages, one.shore) = (PassengerIs.Aboard, 1, PassengerTold.OwnShore(who) == shore ? PassengerTold.KinShore(who) : PassengerTold.OwnShore(who));
        (told.railed, told.boat, told.seat, told.voyage) = (true, "Ship", PassengerSeats.OnTheShip[0], 1);
        var scene = new Scene(shore, who, 1, told);
        scene.HasAShip();
        for (int k = 0; k < 9000 && !(scene.One.at is PassengerIs.Stays or PassengerIs.Home && told.canoes[shore] == null); k++) scene.Step();
        Assert.AreEqual(shore, one.shore);
        Assert.That(one.at, Is.EqualTo(told.Rests(who)));
        Assert.IsNull(told.canoes[shore]);
        CollectionAssert.IsSubsetOf(new[] { "hands on the knees, on a seat", "down the side, going", "paddler " + PaddlingHands.Paddling }, scene.did);
    }

    [TestCase(PassengerShores.Home, PassengerWords.Keo)]
    [TestCase(PassengerShores.Near, PassengerWords.NetMender)]
    public void HomeOverTheWaterNextMorningWithNoJump(int shore, int who)
    {
        var told = Visiting();
        var one = told.all[who];
        (one.at, one.shore, one.canoeOn) = (PassengerIs.Stays, shore, 1);
        var scene = new Scene(shore, who, 1, told);
        scene.s.away[who] = Found(shore, 1, who, true);
        scene.s.crew.Clear();
        bool gone = false;
        for (int k = 0; k < 14000 && one.at != PassengerIs.Home; k++)
        {
            scene.Step();
            gone |= told.canoes[shore] is { } c && c.OutOfSight(scene.s.world);
        }
        Assert.IsTrue(gone);
        Assert.AreEqual((PassengerIs.Home, PassengerTold.OwnShore(who)), (one.at, one.shore));
        CollectionAssert.IsSubsetOf(new[] { "hands on the knees, on a seat", "walking", "paddler " + PaddlingHands.Paddling }, scene.did);
        for (int k = 0; k < 14000 && told.canoes[shore] != null; k++) scene.Step();
        Assert.IsNull(told.canoes[shore], "whoever paddled is home too");
    }

    [Test]
    public void WhoeverPaddlesIsUpInGoodTime([NUnit.Framework.Range(1, 6)] int world)
    {
        foreach (int shore in new[] { PassengerShores.Home, PassengerShores.Near })
        {
            var (village, plan, _) = At(shore, world);
            int hut = CanoeFinds.Canoe(plan, shore).hut, meets = PassengersKept.MeetsThem(shore == PassengerShores.Home ? PassengerWords.Keo : PassengerWords.NetMender, shore);
            Assert.GreaterOrEqual(CanoeFinds.Paddler(village, shore, hut, meets, village.SecondsAt(PassengerVoyage.WaitsTill - 1f)), 0, $"world {world}, {shore}");
        }
    }

    [Test]
    public void WhoPaddlesIsDrawnByTheirOwnVillageAndNobodyElseIs()
    {
        var kept = new PassengersKept { on = true };
        var c = Found(PassengerShores.Near, 1, PassengerWords.Keo, false);
        kept.paddles[PassengerShores.Near] = (c.paddler, new LiveNow { seen = true });
        Assert.IsNotNull(kept.MetBy(near, c.paddler));
        Assert.IsNull(kept.MetBy(near, NearVillageFolk.Hano));
        Assert.IsNull(kept.MetBy(Home(1), c.paddler), "home's of the same number is somebody else");
    }
}
