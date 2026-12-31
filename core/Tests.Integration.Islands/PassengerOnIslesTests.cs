// Whoever sails along put ashore on true islands of world 1 (StepsAshore, PassengerAlive), made as the game makes them with their rocks and trees: from the raft at each landing the weaver's own body goes up the beach, does what they came for, goes back to wait and comes aboard again, and is never in a rock or a trunk, never makes a jump nobody could, and never stands in the water or waits in it; a program walks the same over six worlds (three-hours ashore).
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "turns the island plants' and the cliffs' switches and puts its own islands' world in place, which every island fixture reads")]
public class PassengerOnIslesTests
{
    const float Tick = 0.1f, Draws = 0.42f;

    IslandWorld before;
    (bool plants, bool cliffs, string folder) was;
    PassengerAlive alive;

    static string Within(params string[] path)
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
            if (Path.Combine(new[] { d.FullName, "unity", "Assets" }.Concat(path).ToArray()) is var at && (Directory.Exists(at) || File.Exists(at))) return at;
        throw new DirectoryNotFoundException(string.Join("/", path));
    }

    [SetUp]
    public void Mine()
    {
        was = (IslandPlantsSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder);
        before = IslandWorld.Use(new IslandWorld());
        IslandPlantsSwitch.On = BrokenCliffsStep.On = true;
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Within("StreamingAssets", WallSets.FolderName);
        var rows = new PeopleRows(File.ReadAllText(Within("Boat", "People", "people.txt")), File.ReadAllText(Within("Boat", "People", "parts.txt")));
        alive = new PassengerAlive(rows, PersonFrame.Read(File.ReadAllText(Within("Boat", "People", "bodies.txt"))), 1);
    }

    [TearDown]
    public void PutBack()
    {
        MadeIslands.Stop();
        IslandWorld.Use(before);
        (IslandPlantsSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder) = was;
    }

    static RaisedIsland Nearest(string biome)
    {
        var home = IslandPlan.Home(1).centre;
        var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1)).Where(p => p.recipe.biome.id == biome).OrderBy(p => World.Distance(home, p.centre)).First();
        var source = MadeIslands.Use(IslandWorld.Current);
        source.Only = placed.key;
        var found = new List<IslandPlan>();
        source.In(1, placed.i, placed.j, found);
        var island = new RaisedIsland(found[0], 1);
        foreach (var step in RaisingStep.ByMake)
            if (step is GroundStep or BrokenCliffsStep or PalmsStep or FlaxStep or RocksStep or IslandPlantsStep) step.Make(island);
        return island;
    }

    static Vector2 RunsIn(RaisedIsland island, RoomAshore room, Vector2 way)
    {
        for (float d = island.plan.half * 1.45f; ; d -= 0.5f)
        {
            var at = island.plan.centre + way * d;
            for (int k = -2; k <= 2; k++)
                if (island.plan.Standing(at - way * 2f + new Vector2(way.y, -way.x) * (k * 0.6f)) > -Draws || room.At(at) < 1.4f) return at + way * 0.5f;
        }
    }

    [TestCase("mangrove")]
    [TestCase("jungle")]
    [TestCase("pines")]
    [TestCase("birdmount")]
    public void AtEveryLandingTheyGoAshoreThroughNothingAndComeBack(string biome)
    {
        var island = Nearest(biome);
        var room = new RoomAshore(island);
        int landed = 0, stayed = 0;
        for (int bearing = 0; bearing < 360; bearing += 30)
        {
            var way = new Vector2(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));
            var at = RunsIn(island, room, way);
            var steps = new StepsAshore(island.plan.Standing, room.At, 0f, 1.5f, at);
            if (!steps.Find(-way, PassengerSeats.HalfWide, PassengerSeats.HalfLong, PassengerAlive.RaftHigh, -way))
            {
                Assert.AreEqual(ShoreNo.Steep, steps.Why, $"{biome} at {bearing}");
                stayed++;
                continue;
            }
            foreach (var kind in new[] { WantKind.Fetch, WantKind.See, WantKind.Stand }) GoesAndComes(island, room, steps, at, way, kind, $"{biome} at {bearing}, {kind}");
            landed++;
        }
        TestContext.Out?.WriteLine($"{biome}: ashore at {landed} of 12, aboard at {stayed}");
        Assert.Greater(landed, 6);
    }

    void GoesAndComes(RaisedIsland island, RoomAshore room, StepsAshore steps, Vector2 at, Vector2 way, WantKind kind, string where)
    {
        var told = PassengerTold.Fresh();
        var one = told.all[PassengerWords.Weaver];
        (one.at, told.goal, told.goalAt, told.goalHalf, told.want, told.seat) = (PassengerIs.Aboard, 7, island.plan.centre, island.plan.half, PassengerWants.All.First(w => w.kind == kind).name, PassengerSeats.Rather);
        var g = new PassengerScene { raft = new ShipNow { there = true, at = new Vector3(at.x, 0f, at.y), turn = Quaternion.LookRotation(new Vector3(-way.x, 0f, -way.y), Vector3.up) }, sea = 0f };
        g.villages[PassengerShores.Told] = new BareShore(island.plan.Standing);
        var s = new PassengerSeen { raft = true, day = 1, hour = 10f, toldHere = 7, seat = told.seat, at = at };
        s.told.Add(new ShoreHeardOf { key = 7, land = "any", at = told.goalAt, half = told.goalHalf });
        var rule = new PassengerVoyage(told, 1);
        bool been = false;
        Vector3? last = null;
        for (int k = 0; k < 3000 && !(been && one.at == PassengerIs.Aboard); k++)
        {
            (s.world, s.real) = (s.world + Tick, Tick);
            s.crew.Clear();
            s.crew.Add(new PassengerCrew { id = 0, aboard = been, at = at });
            if (told.on != null) (g.asks[PassengerShores.Told], g.looksAt) = (On(island, told.on.From), On(island, told.on.To));
            if (one.at == PassengerIs.WaitsByHer) PassengerPlaces.Known(s, steps, true, p => p);
            else PassengerPlaces.Known(s, steps, false, p => p);
            PassengerPlaces.Metres(s, told, g);
            rule.Step(s);
            been |= one.at == PassengerIs.WaitsByHer;
            string Told(ShoreWay w) => w == null ? "" : string.Concat(w.points.Select(p => $", {p.how} {(p.at - at).x:0.0} {(p.at - at).y:0.0} ({island.plan.Standing(p.at):0.0})"));
            var n = alive.Now(PassengerWords.Weaver, told, g, s.world);
            Assert.IsTrue(n.seen, where);
            var feet = new Vector2(n.at.x, n.at.z);
            var middle = n.at + n.Turned * Vector3.up * 0.8f;
            float high = island.plan.Standing(feet);
            if (last is { } was) Assert.Less((middle - was).magnitude, 0.45f, $"{where}: {one.at} {n.act.name} at {s.world - one.since:0.0}, {last} to {middle}, ground {string.Join(" ", Enumerable.Range(-8, 17).Select(j => island.plan.Standing(feet + ((told.on?.From ?? feet + Vector2.one) - feet).normalized * (j * 0.1f)).ToString("0.00")))}{Told(told.way)}, on{Told(told.on)}");
            last = middle;
            if (one.at == PassengerIs.Aboard) continue;
            bool byHer = (feet - at).magnitude < 3.2f;
            if (!byHer && !n.act.name.StartsWith("swimming")) Assert.Greater(room.At(feet), 0.1f, $"{where}: {one.at} in what stands there");
            if (!n.act.name.StartsWith("swimming")) Assert.Greater((n.at + n.Turned * Vector3.up * 1.35f).y, -0.1f, $"{where}: {one.at} {n.act.name}, the chin is over the sea");
            if (!n.walks && one.at is PassengerIs.Looks or PassengerIs.WaitsByHer) Assert.Greater(high, 0.15f, $"{where}: {one.at} on dry ground");
        }
        Assert.AreEqual(PassengerIs.Aboard, one.at, where);
    }

    static Vector3 On(RaisedIsland island, Vector2 p) => new(p.x, island.plan.Standing(p), p.y);
}
