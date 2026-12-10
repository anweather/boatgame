// The grown home island (C151): today's home kept to the centimetre round the village and on its sea side, the lanes of the first crossing and the sail out untouched, the grid drawn on today's points, the ridge, valleys, reef, lagoon and beaches at the study's sizes, and the flora's zones in their bands, the weather side the wet side; today's home is still what the islands' world makes by default.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GrownHomeTests
{
    const int Seed = 1;
    static readonly int[] Seeds = { 1, 2, 6, 13 };
    static readonly int[] LanesClear = { 1, 2, 13 };
    static readonly Dictionary<int, (IslandPlan today, IslandPlan grown)> made = new();

    static (IslandPlan today, IslandPlan grown) Pair(int seed)
    {
        lock (made)
        {
            if (!made.TryGetValue(seed, out var pair)) made[seed] = pair = (IslandPlan.MakeHome(seed), IslandPlan.MakeGrownHome(seed));
            return pair;
        }
    }

    static void SameAt(IslandPlan today, IslandPlan grown, Vector2 at, string what)
    {
        float a = today.Shape(at, out float ca, out float ra, out float sa);
        float b = grown.Shape(at, out float cb, out float rb, out float sb);
        Assert.AreEqual(a, b, 0f, $"{what} at {at}: height");
        Assert.AreEqual(ca, cb, 0f, $"{what} at {at}: coral");
        Assert.AreEqual(ra, rb, 0f, $"{what} at {at}: rock");
        Assert.AreEqual(sa, sb, 0f, $"{what} at {at}: ashore");
        Assert.AreEqual(today.Shape(at, out _, out _, out _, false), grown.Shape(at, out _, out _, out _, false), 0f, $"{what} at {at}: the reef over its tunnels");
    }

    [Test]
    public void TodaysHomeIsStillWhatTheWorldMakesByDefault()
    {
        var world = new IslandWorld();
        var home = world.Home(Seed);
        Assert.IsNull(home.Grown);
        Assert.AreEqual(World.HomeCentre, home.centre);
        Assert.AreEqual(0f, home.GridStep);
        var grownWorld = new IslandWorld(new IslandOptions().WithHomeGrown(true));
        Assert.IsNotNull(grownWorld.Home(Seed).Grown);
        Assert.IsTrue(new IslandOptions().WithHomeGrown(true).WithRocksHidden(true).homeGrown, "the switch survives the other options");
        var plain = IslandPlan.MakeHome(Seed);
        var grown = Pair(Seed).grown;
        Assert.AreEqual(plain.village, grown.village);
        Assert.AreEqual(plain.DockHead, grown.DockHead);
        Assert.AreEqual(IslandPlan.MakeWreck(Seed, plain).centre, IslandPlan.MakeWreck(Seed, grown).centre, "the wreck cay is laid from the same dock head");
    }

    [Test]
    public void TheKeptCircleIsTodaysGroundToTheCentimetre()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            int points = 0;
            float worst = 0f;
            for (float x = -GrownHome.Kept; x <= GrownHome.Kept; x += 1f)
                for (float z = -GrownHome.Kept; z <= GrownHome.Kept; z += 1f)
                {
                    var off = new Vector2(x + 0.37f, z + 0.61f);
                    if (off.magnitude >= GrownHome.Kept) continue;
                    var at = today.village + off;
                    worst = Mathf.Max(worst, Mathf.Abs(today.Height(at) - grown.Height(at)));
                    points++;
                }
            Assert.AreEqual(0f, worst, 0f, $"seed {seed}: {points} points within {GrownHome.Kept} m of the village");
            Assert.Greater(points, 70000);
            for (int k = 0; k < 720; k++)
            {
                float a = k * Mathf.PI / 360f;
                var at = today.village + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (GrownHome.Kept - 0.01f);
                SameAt(today, grown, at, $"seed {seed}: the kept circle's edge");
            }
            TestContext.Out?.WriteLine($"KEPT seed {seed}: {points} points every metre within {GrownHome.Kept} m of the village, the largest difference {worst} m");
        }
    }

    [Test]
    public void TheVillagesPiecesTheReefsGapAndTheHillPathAreInsideTheKeptCircle()
    {
        var (today, grown) = Pair(Seed);
        var gap = today.centre + new Vector2(Mathf.Sin(today.gapBearing * Mathf.Deg2Rad), -Mathf.Cos(today.gapBearing * Mathf.Deg2Rad)) * today.reefAt;
        var pieces = new List<(string what, Vector2 at)> { ("the village", today.village), ("the dock's foot", today.dockFrom), ("the dock head", today.DockHead), ("the reef's gap", gap) };
        foreach (var p in today.path.points) pieces.Add(("the hill path", new Vector2(p.x, p.z)));
        foreach (var (what, at) in pieces)
        {
            Assert.AreEqual(0f, grown.Grown.KeptWeight(at), 0f, what);
            for (float dx = -12f; dx <= 12f; dx += 3f)
                for (float dz = -12f; dz <= 12f; dz += 3f) SameAt(today, grown, at + new Vector2(dx, dz), what);
        }
    }

    [Test]
    public void TheSeaLanesAreUntouched()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            var wreck = IslandPlan.MakeWreck(seed, today);
            var head = today.DockHead;
            var toWreck = wreck.centre - head;
            for (float d = 0f; d <= toWreck.magnitude; d += 1f)
                for (float side = -40f; side <= 40f; side += 10f)
                {
                    var across = new Vector2(-toWreck.y, toWreck.x).normalized;
                    SameAt(today, grown, head + toWreck.normalized * d + across * side, $"seed {seed}: the first crossing");
                }
            var forest = IslandPlan.Compass(IslandPlan.ForestBearing);
            for (float d = 0f; d <= 1000f; d += 1f)
                for (float side = -40f; side <= 40f; side += 10f)
                    SameAt(today, grown, head + forest * d + new Vector2(-forest.y, forest.x) * side, $"seed {seed}: the sail out to the forest island");
            var gap = today.centre + new Vector2(Mathf.Sin(today.gapBearing * Mathf.Deg2Rad), -Mathf.Cos(today.gapBearing * Mathf.Deg2Rad)) * today.reefAt;
            var outward = (gap - today.centre).normalized;
            for (float d = -60f; d <= 400f; d += 1f) SameAt(today, grown, gap + outward * d, $"seed {seed}: through the reef's gap");
        }
    }

    [Test]
    public void TheRidgeTurnsAwayFromTheLanes()
    {
        foreach (int seed in LanesClear)
        {
            var g = Pair(seed).grown.Grown;
            TestContext.Out?.WriteLine($"TURN seed {seed}: {g.turn:0} degrees off straight behind the village, {g.LaneClearance():0} m to spare between the new reef and the kept lanes and sea side");
            if (seed == Seed) Assert.GreaterOrEqual(g.LaneClearance(), 0f, "the game's seed: the new reef stays outside the lanes' kept band and the village's sea side");
            var forest = g.dockHead + IslandPlan.Compass(IslandPlan.ForestBearing) * GrownHome.ForestLane;
            foreach (var (from, to) in new[] { (g.dockHead, g.wreckLanding), (g.dockHead, forest) })
            {
                var way = (to - from).normalized;
                var side = new Vector2(-way.y, way.x);
                for (float d = 0f; d <= (to - from).magnitude; d += 10f)
                    for (float off = -(GrownHome.LaneKept + GrownHome.Blend); off <= GrownHome.LaneKept + GrownHome.Blend; off += 10f)
                    {
                        var at = from + way * d + side * off;
                        if ((at - g.village).magnitude < GrownHome.Kept + GrownHome.Blend + GrownHome.LaneKept) continue;
                        Assert.Less(g.Grown(at, out _, out _, out _, true, true), Mathf.Max(0f, g.old.Height(at)) + 0.5f, $"seed {seed}: no new land in a lane's band at {at}");
                    }
            }
        }
    }

    [Test]
    public void NothingNewOnTheVillagesSeaSide()
    {
        var (today, grown) = Pair(Seed);
        var way = today.villageWay;
        var line = new Vector2(-way.y, way.x);
        for (float along = -1500f; along <= 1500f; along += 7f)
            for (float out_ = 0f; out_ <= 1500f; out_ += 7f) SameAt(today, grown, today.village + line * along + way * out_, "the sea side");
    }

    [Test]
    public void TheGridIsDrawnOnTodaysPointsInTheKeptCircle()
    {
        var (today, grown) = Pair(Seed);
        int nToday = today.GridPoints(out float stepToday), nGrown = grown.GridPoints(out float stepGrown);
        Assert.AreEqual(GrownHome.Step, stepGrown, 0f);
        foreach (var key in new[] { 0, nToday / 2 * nToday + nToday / 2, nToday * nToday - 1 })
        {
            var node = today.centre + new Vector2(-today.half + key % nToday * stepToday, -today.half + key / nToday * stepToday);
            var there = node - (grown.centre - grown.half * Vector2.one);
            Assert.AreEqual(0f, Mathf.Repeat(there.x, GrownHome.Step), 0f, "today's node is a node of the grown grid");
            Assert.AreEqual(0f, Mathf.Repeat(there.y, GrownHome.Step), 0f, "today's node is a node of the grown grid");
        }
        Assert.AreEqual(stepToday, stepGrown, 0f);
        Assert.AreEqual(2, GroundTiles.Across(nGrown), "its collider in four tiles, as the valley isle's");
        var shift = (grown.centre - grown.half * Vector2.one) - (today.centre - today.half * Vector2.one);
        Assert.AreEqual(0f, Mathf.Repeat(shift.x, GrownHome.Step), 0f);
        Assert.AreEqual(0f, Mathf.Repeat(shift.y, GrownHome.Step), 0f);
        var a = new Dictionary<int, float>();
        var b = new Dictionary<int, float>();
        float inside = GrownHome.Kept - GrownHome.Step * 2f;
        for (float x = -inside; x <= inside; x += 1.3f)
            for (float z = -inside; z <= inside; z += 1.3f)
            {
                if (x * x + z * z > inside * inside) continue;
                var at = today.village + new Vector2(x, z);
                Assert.AreEqual(today.DrawnAt(at, nToday, stepToday, a), grown.DrawnAt(at, nGrown, stepGrown, b), 1e-3f, $"drawn at {at}");
            }
        TestContext.Out?.WriteLine($"GRID today {nToday}^2, grown {nGrown}^2 at {stepGrown} m, half {grown.half} m, about {nGrown * (double)nGrown * 72.0 / 1048576.0:0} MB of ground mesh");
    }

    [Test]
    public void TheIslandIsAboutTheStudysSize()
    {
        foreach (int seed in Seeds)
        {
            var g = Pair(seed).grown;
            var shape = g.Grown;
            float lo = float.MaxValue, hi = float.MinValue, left = float.MaxValue, right = float.MinValue, top = float.MinValue;
            int land = 0;
            const float step = 6f;
            for (float x = -g.half; x <= g.half; x += step)
                for (float z = -g.half; z <= g.half; z += step)
                {
                    var at = g.centre + new Vector2(x, z);
                    float h = g.Height(at);
                    if (h <= 0f) continue;
                    land++;
                    top = Mathf.Max(top, h);
                    var st = shape.Local(at);
                    lo = Mathf.Min(lo, st.x);
                    hi = Mathf.Max(hi, st.x);
                    left = Mathf.Min(left, st.y);
                    right = Mathf.Max(right, st.y);
                }
            float km2 = land * step * step / 1e6f;
            TestContext.Out?.WriteLine($"SIZE seed {seed}: {hi - lo:0} by {right - left:0} m, {km2:0.00} km2, peak {top:0.0} m");
            Assert.That(hi - lo, Is.InRange(1550f, 1750f), $"seed {seed}: long");
            Assert.That(right - left, Is.InRange(1000f, 1200f), $"seed {seed}: wide");
            Assert.That(top, Is.InRange(280f, 330f), $"seed {seed}: peak");
            Assert.That(km2, Is.InRange(0.9f, 1.6f), $"seed {seed}: land");
            for (float d = -g.half; d <= g.half; d += 12f)
                foreach (var edge in new[] { new Vector2(d, -g.half), new Vector2(d, g.half), new Vector2(-g.half, d), new Vector2(g.half, d) })
                    Assert.Less(g.Height(g.centre + edge), -20f, $"seed {seed}: deep sea at the grid's edge {edge}");
        }
    }

    [Test]
    public void TheRidgeRisesWestOfTheVillage()
    {
        var (today, grown) = Pair(Seed);
        var g = grown.Grown;
        var summit = g.World(g.peakAt, g.Spine(g.peakAt));
        Assert.That((summit - today.DockHead).magnitude, Is.InRange(800f, 1200f), "the top about a kilometre from the dock");
        Assert.Less(Vector2.Dot(summit - today.village, today.villageWay), -700f, "behind the village, away from the sea");
        float best = float.MinValue;
        for (float x = -60f; x <= 60f; x += 3f)
            for (float z = -60f; z <= 60f; z += 3f) best = Mathf.Max(best, grown.Height(summit + new Vector2(x, z)));
        Assert.Greater(best, 270f);
    }

    [Test]
    public void ValleysCarryStreamsDownToTheSea()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            var g = grown.Grown;
            Assert.That(g.streams.Count, Is.InRange(2, 3), $"seed {seed}");
            Assert.IsTrue(g.streams.Exists(s => s.weatherSide), $"seed {seed}: a stream on the weather side");
            Assert.IsTrue(g.streams.Exists(s => !s.weatherSide), $"seed {seed}: a stream in the lee");
            foreach (var s in g.streams)
            {
                Assert.Greater(s.bed[0], 100f, $"seed {seed}: the stream rises high on the ridge");
                Assert.LessOrEqual(s.bed[^1], 0f, $"seed {seed}: and reaches the sea");
                Assert.Greater(s.Length, 300f, $"seed {seed}");
                float before = float.MaxValue;
                for (int i = 0; i < s.at.Count; i++)
                {
                    Assert.LessOrEqual(s.bed[i], before, $"seed {seed}: the bed falls all the way");
                    before = s.bed[i];
                    float h = grown.Height(s.at[i]);
                    if (s.bed[i] > 0f) Assert.AreEqual(s.bed[i] - GrownHome.StreamCut, h, 0.05f, $"seed {seed}: the water runs in its bed at {s.at[i]}");
                    Assert.AreEqual(1f, g.KeptWeight(s.at[i]), 0f, $"seed {seed}: no stream in the kept ground");
                }
                int sides = 0, walled = 0;
                for (int i = s.at.Count / 4; i < s.at.Count * 3 / 4; i++)
                {
                    if (s.bed[i] <= 10f) continue;
                    var along = (s.at[i] - s.at[i - 1]).normalized;
                    var side = new Vector2(-along.y, along.x);
                    float h = grown.Height(s.at[i]);
                    sides++;
                    if (grown.Height(s.at[i] + side * 30f) - h > 3f && grown.Height(s.at[i] - side * 30f) - h > 3f) walled++;
                }
                Assert.Greater(sides, 5, $"seed {seed}");
                Assert.GreaterOrEqual(walled, sides * 0.85f, $"seed {seed}: the stream runs in a valley, ground rising on both sides ({walled} of {sides})");
            }
        }
    }

    [Test]
    public void AReefRingsTheLagoonAndTheBeachesAllRound()
    {
        var (today, grown) = Pair(Seed);
        var g = grown.Grown;
        int rays = 0, reefed = 0, beached = 0;
        for (int k = 0; k < 120; k++)
        {
            float a = k * Mathf.PI * 2f / 120f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var from = g.World(g.SMiddle, 0f);
            if (g.KeptWeight(from + way * 700f) < 1f && Vector2.Dot(way, today.villageWay) > 0.5f) continue;
            rays++;
            float r = 0f;
            while (r < grown.half && grown.Height(from + way * r) > 0f) r += 2f;
            float shoreR = r;
            float beachRise = grown.Height(from + way * (shoreR - 10f));
            if (beachRise < 3f) beached++;
            bool lagoon = false, reef = false;
            for (; r < grown.half; r += 2f)
            {
                float h = grown.Shape(from + way * r, out float coral, out _, out _);
                if (h < -1.5f && h > -9f) lagoon = true;
                if (lagoon && coral > 0.5f && h > -1.5f) reef = true;
                if (h < -20f) break;
            }
            if (lagoon && reef) reefed++;
            Assert.That(r - shoreR, Is.InRange(60f, 450f), $"ray {k}: the deep sea from the shore");
        }
        TestContext.Out?.WriteLine($"REEF {reefed} of {rays} rays cross a lagoon and a reef; {beached} come ashore on a beach under 3 m");
        Assert.GreaterOrEqual(reefed, rays * 0.85f);
        Assert.GreaterOrEqual(beached, rays * 0.8f);
    }

    [Test]
    public void TheFlorasZonesAllStandOnTheIsland()
    {
        var (today, grown) = Pair(Seed);
        var g = grown.Grown;
        var count = new Dictionary<GrownZone, int>();
        float wetWeather = 0f, wetLee = 0f;
        int weather = 0, lee = 0;
        const float step = 15f;
        for (float x = -g.half; x <= g.half; x += step)
            for (float z = -g.half; z <= g.half; z += step)
            {
                var at = grown.centre + new Vector2(x, z);
                var zone = g.Zone(at);
                count[zone] = count.TryGetValue(zone, out int c) ? c + 1 : 1;
                float h = grown.Height(at);
                if (h < 30f || h > GrownHome.CapBase) continue;
                var st = g.Local(at);
                bool onWeather = (st.y - g.Spine(st.x)) * g.weatherSign > 0f;
                if (onWeather)
                {
                    wetWeather += g.Wetness(at);
                    weather++;
                }
                else
                {
                    wetLee += g.Wetness(at);
                    lee++;
                }
            }
        float Area(GrownZone z) => (count.TryGetValue(z, out int c) ? c : 0) * step * step / 1e6f;
        foreach (var zone in (GrownZone[])System.Enum.GetValues(typeof(GrownZone)))
            TestContext.Out?.WriteLine($"ZONE {zone}: {Area(zone):0.000} km2");
        Assert.Greater(Area(GrownZone.Reef), 0.05f);
        Assert.Greater(Area(GrownZone.Lagoon), 0.3f);
        Assert.Greater(Area(GrownZone.Strand), 0.03f);
        Assert.Greater(Area(GrownZone.SaltScrub), 0.05f);
        Assert.Greater(Area(GrownZone.Gardens), 0.02f);
        Assert.Greater(Area(GrownZone.Lowland), 0.2f);
        Assert.Greater(Area(GrownZone.StreamBank), 0.01f);
        Assert.Greater(Area(GrownZone.DryLee), 0.1f);
        Assert.Greater(Area(GrownZone.Montane), 0.03f);
        Assert.Greater(Area(GrownZone.CloudForest), 0.02f);
        Assert.Greater(Area(GrownZone.Top), 0.003f);
        Assert.Greater(wetWeather / weather, wetLee / lee + 0.2f, "the weather side is the wet side");
        int gardens = 0;
        for (float x = -200f; x <= 200f; x += 10f)
            for (float z = -200f; z <= 200f; z += 10f)
                if (g.Zone(today.village + new Vector2(x, z)) == GrownZone.Gardens) gardens++;
        Assert.Greater(gardens, 80, "gardens round the village");
    }

    [Test]
    public void TheDryLeeLiesAwayFromTheWeather()
    {
        foreach (int seed in Seeds)
        {
            var g = Pair(seed).grown.Grown;
            int leeDry = 0, weatherDry = 0;
            for (float s = 200f; s <= 1400f; s += 20f)
                for (float t = -600f; t <= 600f; t += 20f)
                {
                    var at = g.World(s, t);
                    if (g.Zone(at) != GrownZone.DryLee) continue;
                    if ((t - g.Spine(s)) * g.weatherSign > 0f) weatherDry++;
                    else leeDry++;
                }
            Assert.Greater(leeDry, weatherDry * 1.2f, $"seed {seed}: the dry grass is in the lee ({leeDry} against {weatherDry})");
        }
    }

    [Test]
    public void TheSameSeedMakesTheSameIsland()
    {
        var a = IslandPlan.MakeGrownHome(Seed);
        var b = Pair(Seed).grown;
        Assert.AreEqual(a.centre, b.centre);
        Assert.AreEqual(a.half, b.half);
        for (float x = -1200f; x <= 1200f; x += 37f)
            for (float z = -1200f; z <= 1200f; z += 37f)
            {
                var at = b.centre + new Vector2(x, z);
                Assert.AreEqual(a.Height(at), b.Height(at), 0f);
            }
        Assert.AreNotEqual(Pair(2).grown.Height(Pair(2).grown.centre), b.Height(b.centre), "another seed, another island");
    }
}
