// The sea lanes' ways and their ships (#1558, D29): on seeds 1 to 20 every lane has a way that keeps off every other island's reach and its own two cities', each no more than 1.25 times the line between its ends, its heading never jumping, and on the grown home too; the way goes round a circle by its shorter side, across the world's seam, and between circles that overlap; a ship's place is the same asked in any order, on her way, and never moves faster than her pace, a ship leaves each end every two game days and lies in port six hours or more; TradersNear hands out the ships a look at every one would.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SeaLanesTests
{
    const float LongestTimes = 1.25f, Rounding = 0.1f;

    static readonly Dictionary<int, (List<PlacedIsland> placed, List<Vector3> handMade, WorldSites sites)> worlds = new();

    static (List<PlacedIsland> placed, List<Vector3> handMade, WorldSites sites) WorldOf(int seed)
    {
        lock (worlds)
        {
            if (worlds.TryGetValue(seed, out var known)) return known;
            return worlds[seed] = Laid(seed, IslandWorld.Current.HandMade(seed));
        }
    }

    static (List<PlacedIsland>, List<Vector3>, WorldSites) Laid(int seed, List<Vector3> handMade)
    {
        var placed = IslandLayout.All(seed, handMade);
        var sites = WorldSites.Make(seed, placed);
        sites.LayWays(handMade);
        return (placed, handMade, sites);
    }

    static float Times(SeaWay way) => way.length / (way.At(way.length, out _) - way.At(0f, out _)).magnitude;

    static void ClearOfEveryIsland(int seed, List<PlacedIsland> placed, List<Vector3> handMade, WorldSites sites)
    {
        Assert.GreaterOrEqual(sites.lanes.Count, 5);
        var circles = placed.Select(p => (centre: p.centre, reach: p.recipe.Reach)).Concat(handMade.Select(h => (centre: new Vector2(h.x, h.y), reach: h.z))).ToArray();
        foreach (var lane in sites.lanes)
        {
            string name = $"seed {seed}: {sites.NameOf(lane.fromKey)} to {sites.NameOf(lane.toKey)}";
            Assert.IsNotNull(lane.way, name);
            Assert.LessOrEqual(Times(lane.way), LongestTimes, name);
            TestContext.Out?.WriteLine($"{name}: straight {lane.km:0.0} km middle to middle, way {lane.way.length / 1000f:0.0} km, {Times(lane.way):0.000} times the line between its ends, {lane.way.Turns} turns, {lane.way.clear:0} m clear, {lane.traders} ships");
            Vector2 before = default;
            for (float m = 0f; m <= lane.way.length; m += 25f)
            {
                var at = lane.way.At(m, out var heading);
                Assert.Less(Mathf.Abs(at.y - 0.5f * (World.South + World.North)), World.NorthSouth * 0.5f, $"{name} leaves the world");
                foreach (var (centre, reach) in circles)
                    if (World.Distance(centre, at) <= reach + lane.way.clear - 1f) Assert.Fail($"{name}, {m:0} m on, comes by the island at {centre}");
                if (m > 0f && Vector2.Angle(before, heading) > 6f) Assert.Fail($"{name} turns sharply {m:0} m on");
                before = heading;
            }
            Assert.AreEqual(placed.First(p => p.key == lane.fromKey).recipe.Reach + lane.way.clear, World.Distance(lane.a, lane.way.At(0f, out _)), 1f, name);
            Assert.AreEqual(placed.First(p => p.key == lane.toKey).recipe.Reach + lane.way.clear, World.Distance(lane.b, lane.way.At(lane.way.length, out _)), 1f, name);
        }
    }

    [Test]
    public void EveryWayKeepsOffEveryIslandAndIsHardlyLongerThanTheLine([NUnit.Framework.Range(1, 20)] int seed)
    {
        var (placed, handMade, sites) = WorldOf(seed);
        ClearOfEveryIsland(seed, placed, handMade, sites);
    }

    [Test]
    public void TheWaysKeepOffTheGrownHomeToo([NUnit.Framework.Range(1, 5)] int seed)
    {
        var (placed, handMade, sites) = Laid(seed, new IslandWorld(new IslandOptions(homeGrown: true)).HandMade(seed));
        ClearOfEveryIsland(seed, placed, handMade, sites);
    }

    static SeaWay Way(Vector2 from, Vector2 to, params SeaCircle[] others) => SeaWays.Lay(new SeaCircle(from, 1000f), new SeaCircle(to, 1000f), others);

    [Test]
    public void AWayWithNothingInItIsTheLine()
    {
        var way = Way(Vector2.zero, new Vector2(50000f, 0f), new SeaCircle(new Vector2(25000f, 3000f), 2000f));
        Assert.AreEqual(0, way.Turns);
        Assert.AreEqual(50000f - 2f * (1000f + SeaWays.Clear), way.length, 1f);
    }

    [Test]
    public void AnIslandIsPassedByItsShorterSide([Values(1f, -1f)] float side)
    {
        var way = Way(Vector2.zero, new Vector2(50000f, 0f), new SeaCircle(new Vector2(25000f, 600f * side), 2000f));
        Assert.AreEqual(1, way.Turns);
        Assert.AreEqual(2000f + SeaWays.Clear, way.TightestTurn, 1f);
        Assert.Less(way.At(way.length * 0.5f, out _).y * side, -1700f);
    }

    [Test]
    public void OverlappingIslandsAreRoundedAsOne()
    {
        var chain = Enumerable.Range(-3, 5).Select(k => new SeaCircle(new Vector2(25000f, k * 2500f), 1200f)).ToArray();
        var way = Way(Vector2.zero, new Vector2(50000f, 0f), chain);
        for (float m = 0f; m <= way.length; m += 20f)
            foreach (var c in chain) Assert.Greater((way.At(m, out _) - c.at).magnitude, c.reach + SeaWays.Clear - 1f);
        Assert.AreEqual(4100f, way.At(way.length * 0.5f, out _).y, 5f, "round the nearer end of the chain");
    }

    [Test]
    public void AWayCrossesTheWorldsSeam()
    {
        var from = new Vector2(World.East - 20000f, 5000f);
        var to = new Vector2(World.West + 20000f, 5000f);
        var island = new SeaCircle(new Vector2(World.West + 500f, 5100f), 2000f);
        var way = Way(from, to, island);
        Assert.AreEqual(1, way.Turns);
        Assert.Less(way.length, 41000f);
        for (float m = 0f; m <= way.length; m += 20f) Assert.Greater(World.Distance(way.At(m, out _), island.at), 2399f);
        Assert.IsTrue(way.Within(island.at, 2500f, out float first, out float last));
        Assert.Greater(last, first);
    }

    [Test]
    public void AShipsPlaceIsASumOfTheTimeAndNeverFasterThanHerPace([NUnit.Framework.Range(1, 5)] int seed)
    {
        var sites = WorldOf(seed).sites;
        const double step = 7.0;
        foreach (var lane in sites.lanes)
            foreach (int trader in new[] { 0, lane.traders - 1 })
            {
                var kept = new List<(double t, TraderPlace p)>();
                for (double t = -3000.0; t < lane.Round + 3000.0; t += step) kept.Add((t, sites.TraderAt(lane, trader, t)));
                for (int k = kept.Count - 1; k > 0; k--)
                {
                    var (t, p) = kept[k];
                    var again = sites.TraderAt(lane, trader, t);
                    Assert.AreEqual(p.at, again.at);
                    Assert.AreEqual(p.docked, again.docked);
                    var moved = World.Offset(kept[k - 1].p.at, p.at);
                    Assert.LessOrEqual(moved.magnitude, SeaLane.Pace * step + Rounding, $"at {t}");
                    if (moved.magnitude > SeaLane.Pace * step * 0.99f && !p.docked) Assert.Less(Vector2.Angle(moved, p.heading), 5f, $"her heading at {t}");
                    Assert.IsTrue(lane.way.Within(p.at, 1f, out _, out _), "on the way");
                }
                Assert.IsTrue(kept.Any(x => x.p.docked) && kept.Any(x => !x.p.docked));
            }
    }

    [Test]
    public void AShipLeavesEachEndEveryTwoDaysAndLiesSixHoursInPort()
    {
        var sites = WorldOf(1).sites;
        foreach (var lane in sites.lanes)
        {
            Assert.GreaterOrEqual(lane.Port, SeaLane.InPort);
            Assert.Less(lane.Port, SeaLane.InPort + 0.5 * SeaLane.LeavesEvery);
            foreach (int end in new[] { lane.fromKey, lane.toKey })
            {
                var left = new SortedSet<double>();
                for (double t = 0.0; t < lane.Round; t += 60.0)
                    for (int n = 0; n < lane.traders; n++)
                    {
                        var p = sites.TraderAt(lane, n, t);
                        if (p.from == end) left.Add(System.Math.Round(p.sailed, 1));
                    }
                var times = left.ToList();
                for (int k = 1; k < times.Count; k++) Assert.AreEqual(SeaLane.LeavesEvery, times[k] - times[k - 1], 0.3, sites.NameOf(end));
                Assert.GreaterOrEqual(times.Count, lane.traders);
            }
        }
    }

    [Test]
    public void TheShipsNearAreTheOnesALookAtEveryOneFinds([NUnit.Framework.Range(1, 5)] int seed)
    {
        var sites = WorldOf(seed).sites;
        var near = new List<TraderPlace>();
        int found = 0;
        for (int k = 0; k < 400; k++)
        {
            float U(int i) => Seeded.Unit(seed, k, i);
            var lane = sites.lanes[(int)(U(0) * sites.lanes.Count)];
            float within = k % 2 == 0 ? 15000f : 2500f;
            var at = World.Wrap(lane.way.At(U(1) * lane.way.length, out _) + SeaLeg.Toward(U(2) * 6.283f) * U(3) * within * 1.2f);
            double time = U(4) * 500000.0;
            sites.TradersNear(at, within, time, near);
            var all = new HashSet<(SeaLane, int)>();
            foreach (var l in sites.lanes)
                for (int n = 0; n < l.traders; n++)
                {
                    float off = World.Distance(sites.TraderAt(l, n, time).at, at);
                    if (Mathf.Abs(off - within) < 1f) near.RemoveAll(p => p.lane == l && p.trader == n);
                    else if (off < within) all.Add((l, n));
                }
            CollectionAssert.AreEquivalent(all, near.Select(p => (p.lane, p.trader)).ToList(), $"look {k}");
            foreach (var p in near) Assert.Less(World.Distance(p.at, sites.TraderAt(p.lane, p.trader, time).at), Rounding);
            found += near.Count;
        }
        Assert.Greater(found, 200);
    }
}
