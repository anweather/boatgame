// The village's whole way (#1627, #1631), one telling of it: the great storm over the home island, the people on the beach after it, called aboard household by household, carried over the sea and in under the Evening Door's arch, landed, walked up the beach to the camp's fire and handed over, once, to the new home; by the machine that decides, by a friend's and by one who joins after it
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class TheWholeWayTests
{
    const int World1 = 1;
    const float Hour = 50f, Day = 1200f, Tick = 0.2f;

    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static NewHomeLaid laid;

    static string Under(params string[] path)
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(new[] { d.FullName, "unity", "Assets" }.Concat(path).ToArray());
            if (File.Exists(at) || Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(string.Join("/", path));
    }

    [OneTimeSetUp]
    public void Read()
    {
        rows = new PeopleRows(File.ReadAllText(Under("Boat", "People", "people.txt")), File.ReadAllText(Under("Boat", "People", "parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(Under("Boat", "People", "bodies.txt")));
        string folder = Under("StreamingAssets", EveningDoorHanded.FolderName);
        var isle = EveningDoorHanded.Read(folder, DoorRock.Read(folder));
        laid = NewHomeLaid.HandIn(isle, EveningDoorHanded.Ground(isle));
    }

    static string Name(int who) => HomeCast.All[who].is_;

    static Vector2 Centre => EveningDoorPlace.Centre;

    static float AtTheDoor(Vector2 p) => laid.Ground(p - Centre);

    sealed class Machine
    {
        public readonly AboardAlive alive = new(rows, frames, null, 7);
        public PeopleCarried told = new();
        public RisingDeeds deeds = new();
        public CarryGround ground;
        public ShipNow ship;
        public readonly LiveNow[] now = new LiveNow[CarryPlan.People];
        public readonly bool[] atTheCamp = new bool[CarryPlan.People];
        NewHomeAlive camp;
        string made;

        public NewHomeAlive Camp(double world)
        {
            double dawn = Math.Floor(world / Day) * Day;
            string wanted = dawn + deeds.Text;
            if (made != wanted) (camp, made) = (new NewHomeAlive(laid.Plan, deeds, dawn, Centre, rows, frames, Hour, true), wanted);
            return camp;
        }

        public LiveNow Aboard(int who, double world) => alive.Now(who, told, ship, ground, world, HourOf(world));

        public LiveNow AtTheCamp(int who, double world) => Camp(world).life.Now(camp.life.people[who], (float)(world - camp.dawn));

        public void Look(double world)
        {
            for (int i = 0; i < now.Length; i++)
            {
                atTheCamp[i] = told.people[i].where == CarriedAt.Home && deeds.LandedAt(HomeCast.All[i].hut) <= world;
                now[i] = atTheCamp[i] ? AtTheCamp(i, world) : Aboard(i, world);
            }
        }
    }

    static float HourOf(double world) => (float)(world % Day) / Hour;

    static void Hears(Machine host, Machine other)
    {
        Assert.IsTrue(PeopleCarried.TryRead(host.told.Text(), out other.told));
        Assert.IsTrue(RisingDeeds.TryRead(host.deeds.Text, out other.deeds));
        other.ship = host.ship;
    }

    static CarrySeen Seen(Machine m, double world) => new()
    {
        world = world, hour = HourOf(world), day = (int)(world / Day), raisedTo = new List<int>(),
        toTheGangway = i => m.alive.GangwayMetres(i, m.ground), toTheirPlace = i => m.alive.DeckMetres(i, m.ground.gangwaySide, m.told.now),
        toTheSide = i => m.alive.DeckMetres(i, m.told.land.side, m.told.now), toTheShore = i => m.alive.ShoreSeconds(i, m.told, m.ship, m.ground),
        upToTheFire = m.ground.roundTheFire == null ? null : i => AboardAlive.UpToTheFireMetres(i, m.ground), roundTheFire = i => AboardAlive.RoundTheFireMetres(i, m.ground),
    };

    static ShipNow Afloat(Vector2 at, float heading) => new() { there = true, at = new Vector3(at.x, -ShipPlan.Waterline, at.y), turn = Quaternion.Euler(0f, heading, 0f) };

    static CarryGround ToTheCamp(CarryGround g, LandedBy land)
    {
        AshoreWay.Places(land, AtTheDoor, g.landed = new Vector3[24], g.landedTurn = new float[24]);
        var fire = Centre + laid.Plan.camp.fire;
        g.fire = new Vector3(fire.x, AtTheDoor(fire), fire.y);
        g.upTheBeach = AshoreWay.UpTheBeach(land, fire, AtTheDoor);
        g.roundTheFire = NewHomeAlive.RoundTheCampFire(laid.Plan, Centre);
        return g;
    }

    [Test]
    public void TheStormTheBoardingTheSailTheArchTheLandingAndTheFirstFire()
    {
        var pace = RuiningStorm.Begin(PaceSettings.Default, 3000.0);
        double past = RuiningStorm.PastAt(pace), t = 3000.0;
        Machine host = new(), friend = new();

        var island = IslandPlan.Home(World1);
        var plan = HomeVillageLaid.PlanOf(island);
        var ruin = HomeVillageRuin.Of(plan, new HomeRuinStorm { way = -plan.site.toSea, wind = RuiningStorm.WindSpeed });
        var pier = OwnRaftPlan.ShipPier(plan.site.dockFrom, plan.site.toSea, plan.site.dockLength, 2.6f, ShipPlan.Length, ShipPlan.Breadth, ShipPlan.Draft, island.Height, 0f);
        var foot = new Vector3(pier.gangwayFoot.x, OwnRaftPlan.PierHigh, pier.gangwayFoot.y);
        var atHome = new CarryGround { beach = new Vector3[24], beachTurn = new float[24], landed = new Vector3[24], landedTurn = new float[24], height = island.Height, toTheGangway = AshoreWay.ToTheGangway(plan, pier.from, pier.way, pier.length, foot), gangwayHead = foot };
        AshoreWay.Beach(plan, ruin.people, atHome.beach, atHome.beachTurn);
        host.ground = friend.ground = atHome;
        for (; t < past + 1.0; t += 30.0)
        {
            if (RuiningStorm.StageAt(pace, t) == RuinStage.Past) break;
            Assert.IsFalse(host.told.Step(Seen(host, t)), "nobody goes while the storm is not past");
        }
        Assert.AreEqual(RuinStage.Past, RuiningStorm.StageAt(pace, t));
        host.told.AllOf(CarriedAt.Ashore, t);
        host.told.BeginsAgain();
        host.Look(t);
        Assert.IsTrue(host.now.All(n => n.seen && island.Height(new Vector2(n.at.x, n.at.z)) > 0f), "on the beach, dry");

        double from = t;
        int asked = 0, landings = 0;
        host.ship = Afloat(pier.gangwayFoot + pier.way * -2.5f, 0f);
        for (; host.told.Count(CarriedAt.Aboard) < 24; t += Tick)
        {
            var s = Seen(host, t);
            s.gangway = -1;
            if (asked < 8 && t > from + asked * 25.0) s.raisedTo.Add(CarryPlan.Households[asked++][0]);
            host.told.Step(s);
            Assert.Less(t, from + 900.0, host.told.Text());
        }
        TestContext.Out.WriteLine($"the storm past at {past:0} s; everybody aboard {t - from:0} s after the first hand");

        var way = new[] { Centre + new Vector2(-6000f, EveningDoorIsle.SeawayNorth), Centre + EveningDoorIsle.Anchorage, Centre + new Vector2(140f, 6f) };
        var shoal = Vector2.zero;
        float roomy = float.PositiveInfinity, deep = float.PositiveInfinity, top = ShipPlan.Masts.Max(m => m.truck) - ShipPlan.Waterline;
        for (int leg = 1; leg < way.Length; leg++)
            for (float on = 0f, far = (way[leg] - way[leg - 1]).magnitude; on < far; on += 7f)
            {
                var at = Vector2.Lerp(way[leg - 1], way[leg], on / far);
                host.ship = Afloat(at, 90f);
                var s = Seen(host, t);
                host.told.Step(s);
                if (EveningDoorPlace.Off(at) < 560f)
                {
                    roomy = Mathf.Min(roomy, laid.isle.RoomOver(at - Centre) - top);
                    float under = -AtTheDoor(at) - ShipPlan.Draft;
                    if (under < deep) (deep, shoal) = (under, at - Centre);
                }
                t += 1.0;
            }
        TestContext.Out.WriteLine($"in under the arch with {roomy:0} m over her masts and {deep:0.0} m under her keel at the least, at {shoal}");
        Assert.Greater(roomy, 3f);
        Assert.Greater(deep, 0.3f);
        Assert.AreEqual(24, host.told.Count(CarriedAt.Aboard));

        host.ship = Afloat(way[2], 0f);
        Assert.IsTrue(AshoreWay.Find(host.ship.at, 0f, AtTheDoor, out var land));
        host.ground = friend.ground = ToTheCamp(new CarryGround { height = AtTheDoor, beach = atHome.beach, beachTurn = atHome.beachTurn, toTheGangway = atHome.toTheGangway }, land);
        float walks = DeckWays.Length(host.ground.upTheBeach), driest = host.ground.upTheBeach.Min(p => p.y);
        double lands = t, lit = double.NaN, home = double.NaN;
        var was = new LiveNow[24];
        float apart = 0f, nearest = float.PositiveInfinity, jump = 0f;
        string near = "", jumped = "";
        asked = 0;
        for (; double.IsNaN(home) || t < home + 260.0; t += Tick)
        {
            Assert.Less(t, lands + 1500.0, host.told.Text());
            var s = Seen(host, t);
            s.land = land;
            if (asked < 8 && t > lands + 40.0 + asked * 25.0) s.raisedTo.Add(CarryPlan.Households[asked++][0]);
            host.told.Step(s);
            if (host.told.comesHome != 0)
            {
                landings++;
                home = t;
                var before = Enumerable.Range(0, 24).Select(i => host.Aboard(i, t)).ToArray();
                host.deeds.Land(t, host.told.comesHome);
                for (int i = 0; i < 24; i++)
                {
                    var after = host.AtTheCamp(i, t);
                    Assert.IsTrue(after.seen, Name(i));
                    Assert.Less((after.at - before[i].at).magnitude, 0.05f, Name(i));
                    Assert.Less(Mathf.Abs(Mathf.DeltaAngle(after.turn, before[i].turn)), 1f, Name(i));
                    Assert.AreEqual(after.act.posture, before[i].act.posture, Name(i));
                }
                Assert.AreEqual(HomeCast.All.Select(p => 1 << p.hut).Distinct().Sum(), host.told.comesHome, "every household that came");
            }
            Hears(host, friend);
            host.Look(t);
            friend.Look(t);
            for (int i = 0; i < 24; i++)
            {
                var n = host.now[i];
                Assert.IsTrue(n.seen, $"{Name(i)} is nowhere {t - lands:0.0} s in, {host.told.people[i].where}");
                apart = Mathf.Max(apart, (n.at - friend.now[i].at).magnitude);
                float moved = was[i].seen ? (n.at - was[i].at).magnitude : 0f;
                if (moved > jump) (jump, jumped) = (moved, $"{Name(i)} {t - lands:0.0} s in, {host.told.people[i].where}, {n.act.name}");
                for (int k = 0; k < i; k++)
                {
                    if (host.told.people[i].where != CarriedAt.GoingUp || host.told.people[k].where != CarriedAt.GoingUp) continue;
                    float off = (n.at - host.now[k].at).magnitude;
                    if (off < nearest) (nearest, near) = (off, $"{Name(i)} and {Name(k)} {t - lands:0.0} s in, {n.act.name}, {host.now[k].act.name}");
                }
                was[i] = n;
            }
            var rising = host.deeds.ashore.Count > 0 ? VillageRising.At(t, host.deeds, null, laid.Plan.places) : null;
            if (rising is { FireLit: true } && double.IsNaN(lit)) lit = t;
        }
        TestContext.Out.WriteLine($"{walks:0} m up the beach, the lowest of it {driest:0.0} m; everybody at the camp {home - lands:0} s after she lay still, the first fire {lit - home:0} s later");
        TestContext.Out.WriteLine($"two machines {apart:0.000} m apart at the most; nearest two on the way up {nearest:0.00} m ({near}); the longest step in {Tick} s {jump:0.00} m ({jumped})");
        Assert.AreEqual(1, landings, "once");
        Assert.Less(apart, 0.03f);
        Assert.Less(jump, 0.6f, jumped);
        Assert.Greater(nearest, 0.25f, near);
        Assert.Greater(driest, 0f);
        Assert.That(lit - home, Is.InRange(0.0, 60.0));

        var late = new Machine { ground = host.ground };
        Hears(host, late);
        late.told.BeginsAgain();
        late.Look(t);
        host.Look(t);
        for (int i = 0; i < 24; i++)
        {
            Assert.IsTrue(late.atTheCamp[i] && late.now[i].seen, $"{Name(i)}, for who joins after");
            Assert.Less((late.now[i].at - host.now[i].at).magnitude, 0.01f, Name(i));
            Assert.Less(new Vector2(late.now[i].at.x - host.ground.fire.x, late.now[i].at.z - host.ground.fire.z).magnitude, 150f, Name(i));
        }
        Assert.AreEqual(0, CarryPlan.Loads(late.told.InTheShip, late.told.now).Count(), "she is empty");
        var again = Seen(late, t + 1.0);
        again.land = land;
        again.raisedTo.AddRange(Enumerable.Range(0, 24));
        late.told.Step(again);
        Assert.AreEqual(0, late.told.comesHome, "loaded again it is not told again");
    }

    [Test]
    public void AHouseholdLeftBehindComesWithTheNextCrossing()
    {
        var m = new Machine();
        AshoreWay.Find(new Vector3(Centre.x + 150f, 0f, Centre.y + 6f), 0f, AtTheDoor, out var land);
        m.ground = ToTheCamp(new CarryGround { height = AtTheDoor }, land);
        m.ship = Afloat(Centre + new Vector2(150f, 6f), 0f);
        double t = 6300.0;
        m.told.AllOf(CarriedAt.Landed, t);
        foreach (int i in CarryPlan.Households[2]) m.told.people[i] = default;
        int split = CarryPlan.Households[4][0];
        m.told.people[split] = default;
        int told = 0, masks = 0;
        for (; t < 6900.0; t += Tick)
        {
            m.told.Step(Seen(m, t));
            if (m.told.comesHome == 0) continue;
            told++;
            masks = m.told.comesHome;
        }
        Assert.AreEqual(1, told);
        Assert.AreEqual(0, masks & (1 << HomeCast.All[split].hut), "a household waits for its own");
        Assert.AreEqual(6, CarryPlan.Households.Count(h => (masks & 1 << HomeCast.All[h[0]].hut) != 0));
        foreach (int i in CarryPlan.Households[2].Append(split)) m.told.people[i] = new CarriedOne { where = CarriedAt.Landed, at = t };
        for (; t < 7500.0; t += Tick)
        {
            m.told.Step(Seen(m, t));
            masks |= m.told.comesHome;
            told += m.told.comesHome != 0 ? 1 : 0;
        }
        Assert.AreEqual(2, told);
        Assert.AreEqual(24, m.told.Count(CarriedAt.Home));
    }

    [Test]
    public void WithNoNewHomeToGoToTheyStayOnTheSand()
    {
        var m = new Machine { ground = new CarryGround { height = AtTheDoor, landed = new Vector3[24], landedTurn = new float[24] } };
        m.told.AllOf(CarriedAt.Landed, 0.0);
        for (double t = 0.0; t < 600.0; t += 1.0) m.told.Step(Seen(m, t));
        Assert.AreEqual(24, m.told.Count(CarriedAt.Landed));
    }

    [Test]
    public void RoundTheWaterAndNotThroughIt()
    {
        float Bay(Vector2 p) => p.x is > 20f and < 40f && p.y < 30f ? -2f : 1f;
        var way = AshoreWay.UpTheBeach(new LandedBy { there = true, shore = new Vector2(-5.5f, 0f), inland = new Vector2(1f, 0f) }, new Vector2(80f, 0f), Bay);
        Assert.IsTrue(way.All(p => p.y > 0f));
        Assert.Less(DeckWays.Length(way), 130f);
        Assert.AreEqual(AboardAlive.GathersAt, (new Vector2(way[^1].x, way[^1].z) - new Vector2(80f, 0f)).magnitude, 0.01f);
    }
}
