// The sea round the grown home island (C154): the swell's lee is as wide as the whole island from every way the swell comes and lies behind its true middle, the whirlpools keep outside all its land and reef, and the sea cliffs' rays start out at sea beyond its west end and find a foot wherever a steep shore stands; today's home gives the numbers it always did.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GrownHomeSeaTests
{
    static readonly int[] Seeds = { 1, 6 };
    static readonly Dictionary<int, IslandPlan> grown = new();

    static IslandPlan Grown(int seed)
    {
        lock (grown)
        {
            if (!grown.TryGetValue(seed, out var plan)) grown[seed] = plan = IslandPlan.MakeHome(seed);
            return plan;
        }
    }

    static IEnumerable<(Vector2 at, float h)> Ground(IslandPlan p, float step)
    {
        for (float x = -p.half; x <= p.half; x += step)
            for (float z = -p.half; z <= p.half; z += step)
            {
                var at = p.centre + new Vector2(x, z);
                yield return (at, p.Height(at));
            }
    }

    [Test]
    public void TheSwellsLeeWrapsTheWholeIsland()
    {
        foreach (int seed in Seeds)
        {
            var p = Grown(seed);
            var land = new List<Vector2>();
            foreach (var (at, h) in Ground(p, 16f))
                if (h > 0f) land.Add(at);
            for (int k = 0; k < 12; k++)
            {
                float a = k * Mathf.PI / 6f;
                var toward = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var island = SwellBend.Of(new IslandSeen(p), toward);
                Assert.AreEqual(p.Extent.centre, island.centre);
                float widest = 0f, middle = 0f;
                foreach (var at in land)
                {
                    var d = at - island.centre;
                    widest = Mathf.Max(widest, Mathf.Abs(toward.x * d.y - toward.y * d.x));
                    middle += Vector2.Dot(d, toward);
                }
                middle /= land.Count;
                TestContext.Out?.WriteLine($"LEE seed {seed}, swell toward {a * Mathf.Rad2Deg:0}: the land {widest:0} m to either side, the lee {island.width:0} m and {island.lee:0} m long");
                Assert.GreaterOrEqual(island.width, widest, $"seed {seed}: the lee as wide as the island across the swell toward {a * Mathf.Rad2Deg:0}");
                Assert.Less(island.width, widest * 1.6f, $"seed {seed}: and not much wider");
                Assert.Less(Mathf.Abs(middle), 120f, $"seed {seed}: the lee behind the island's middle");
                Assert.Less(SwellBend.Lee(island, toward, island.centre + toward * (widest + 600f)), 0.4f, $"seed {seed}: calm water behind the island");
            }
            var today = IslandPlan.MakeKeptHome(seed);
            var old = SwellBend.Of(new IslandSeen(today), Vector2.right);
            Assert.AreEqual(today.centre, old.centre);
            Assert.AreEqual(Mathf.Max(today.radius * (1f + today.rough * 0.5f), today.reefAt), SwellBend.HalfWidth(new IslandSeen(today), new Vector2(0f, 1f)), 1e-3f, "today's home as it was");
        }
    }

    [Test]
    public void TheWhirlpoolsKeepOutsideTheLandAndTheReef()
    {
        foreach (int seed in Seeds)
        {
            var p = Grown(seed);
            float edge = Whirlpools.Edge(new IslandSeen(p)), furthest = 0f;
            foreach (var (at, h) in Ground(p, 12f))
                if (h > -3f && (at - p.Grown.wreckCentre).magnitude > GrownHome.WreckHalf) furthest = Mathf.Max(furthest, (at - p.Extent.centre).magnitude);
            TestContext.Out?.WriteLine($"WHIRLPOOLS seed {seed}: the island's edge {edge:0} m, its land and reef out to {furthest:0} m");
            Assert.Greater(edge, furthest, $"seed {seed}: no whirlpool on the island's land or reef");
            Assert.Less(edge, furthest * 2f, $"seed {seed}: nor kept far off");
            var today = IslandPlan.MakeKeptHome(seed);
            Assert.AreEqual((today.reefAt * 1.25f + 68f) * Mathf.Max(1f, today.stretch), Whirlpools.Edge(new IslandSeen(today)), 0f, "today's home as it was");
        }
    }

    [Test]
    public void TheSeaCliffsRaysStartAtSeaBeyondTheWholeIsland()
    {
        foreach (int seed in Seeds)
        {
            var p = Grown(seed);
            float furthest = 0f;
            foreach (var (at, h) in Ground(p, 12f))
                if (h >= 0f && (at - p.Grown.wreckCentre).magnitude > GrownHome.WreckHalf) furthest = Mathf.Max(furthest, (at - p.centre).magnitude);
            float rays = p.Extent.LandReach;
            var feet = SeaCliffs.Of(new IslandSeen(p));
            foreach (var foot in feet)
            {
                Assert.Less(p.Height(foot.at), 0f, $"seed {seed}: a cliff's foot in the water at {foot.at}");
                Assert.GreaterOrEqual(foot.high, SeaCliffs.RisesAtLeast);
            }
            TestContext.Out?.WriteLine($"CLIFFS seed {seed}: the rays from {rays * 1.25f + 60f:0} m in, the land out to {furthest:0} m, {feet.Length} feet (the grown shores are beaches)");
            Assert.Greater(rays, furthest, $"seed {seed}: every ray starts beyond the land");
            Assert.Less(rays, p.half, $"seed {seed}: and no further out than it needs");
        }
    }
}
