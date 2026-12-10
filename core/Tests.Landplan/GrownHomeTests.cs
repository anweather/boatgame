// The grown home island (C151): today's ground kept to the centimetre only on the kept pieces (the village's ground and beach, the dock, the reef's gap and its sides, the first crossing, the wreck cay and every lane and place the game's own runs use), new land kept out of their water, one island with the village on its east point and today's hills its foothills, a skyline from the dock with two tops, a saddle, buttresses and a falls, the grid drawn on today's points, winding valleys with deltas, reef, lagoon and beaches at the study's sizes, and the flora's zones by height, wetness and slope; today's home is still what the islands' world makes by default.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GrownHomeTests
{
    const int Seed = 1;
    const float DockNear = 60f;
    protected virtual int[] Seeds => new[] { 1, 2, 6, 13 };
    static readonly Dictionary<int, (IslandPlan today, IslandPlan grown)> made = new();

    static (IslandPlan today, IslandPlan grown) Pair(int seed)
    {
        lock (made)
        {
            if (!made.TryGetValue(seed, out var pair)) made[seed] = pair = (IslandPlan.MakeHome(seed), IslandPlan.MakeGrownHome(seed));
            return pair;
        }
    }

    static bool DockFacesTheRidge(IslandPlan today, GrownHome g)
    {
        bool faces = (today.DockHead - g.facedFrom).magnitude < DockNear;
        if (!faces) TestContext.Out?.WriteLine($"DOCK seed {g.seed}: the dock head {(today.DockHead - g.facedFrom).magnitude:0} m from where the ridge's face looks; the view from it is not this seed's");
        return faces;
    }

    static bool Connected(IslandPlan grown, Vector2 from, Vector2 to)
    {
        const float cell = 6f;
        int n = (int)(grown.half * 2f / cell);
        int Cell(Vector2 at) => Mathf.Clamp(Mathf.RoundToInt((at.y - grown.centre.y + grown.half) / cell), 0, n - 1) * n + Mathf.Clamp(Mathf.RoundToInt((at.x - grown.centre.x + grown.half) / cell), 0, n - 1);
        bool Dry(int k) => grown.Height(grown.centre + new Vector2(-grown.half + k % n * cell, -grown.half + k / n * cell)) > 0f;
        int start = Cell(from), goal = Cell(to);
        var seen = new HashSet<int> { start };
        var stack = new Stack<int>();
        stack.Push(start);
        while (stack.Count > 0)
        {
            int q = stack.Pop();
            if (q == goal) return true;
            int qi = q % n, qj = q / n;
            foreach (var (di, dj) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                int ni = qi + di, nj = qj + dj;
                if (ni < 0 || nj < 0 || ni >= n || nj >= n) continue;
                int m = nj * n + ni;
                if (!seen.Contains(m) && Dry(m))
                {
                    seen.Add(m);
                    stack.Push(m);
                }
            }
        }
        return false;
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
    public void TheKeptGroundIsTodaysToTheCentimetre()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            var g = grown.Grown;
            int points = 0;
            float worst = 0f;
            foreach (var piece in g.kept)
            {
                float step = (piece.to - piece.from).magnitude > 200f ? 2f : 1f;
                var lo = Vector2.Min(piece.from, piece.to) - Vector2.one * piece.round;
                var hi = Vector2.Max(piece.from, piece.to) + Vector2.one * piece.round;
                for (float x = lo.x + 0.37f; x <= hi.x; x += step)
                    for (float z = lo.y + 0.61f; z <= hi.y; z += step)
                    {
                        var at = new Vector2(x, z);
                        if (piece.Outside(at) > 0f) continue;
                        worst = Mathf.Max(worst, Mathf.Abs(today.Height(at) - grown.Height(at)));
                        points++;
                    }
                foreach (var at in GrownHome.Around(piece, -0.01f)) SameAt(today, grown, at, $"seed {seed}: the edge of {piece.name}");
            }
            Assert.AreEqual(0f, worst, 0f, $"seed {seed}: {points} points on the kept pieces");
            Assert.Greater(points, 250000);
            TestContext.Out?.WriteLine($"KEPT seed {seed}: {points} points on {g.kept.Count} kept pieces, the largest difference {worst} m");
        }
    }

    [Test]
    public void TheVillagesGroundTheDockAndTheGapAreKept()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            var wreck = IslandPlan.MakeWreck(seed, today);
            var toSea = today.villageWay;
            var side = new Vector2(toSea.y, -toSea.x);
            var gap = today.centre + new Vector2(Mathf.Sin(today.gapBearing * Mathf.Deg2Rad), -Mathf.Cos(today.gapBearing * Mathf.Deg2Rad)) * today.reefAt;
            var pieces = new List<(string what, Vector2 at)>
            {
                ("the village", today.village), ("the dock's foot", today.dockFrom), ("the dock head", today.DockHead), ("the reef's gap", gap),
                ("the canoe yard", today.dockFrom + side * 14f), ("the wreck cay's camp", wreck.village), ("the raft's place on the cay", wreck.dockFrom),
            };
            for (float u = -38f; u <= 31f; u += 3f)
                for (float v = -31f; v <= 42f; v += 3f) pieces.Add(("the new village plan's footprint", today.village + side * u + toSea * v));
            for (float a = -60f; a <= 60f; a += 6f) pieces.Add(("the landing beach", today.dockFrom + side * a * 0.75f));
            int reef = 0;
            for (float r = -100f; r <= 100f; r += 10f)
            {
                var bearing = Mathf.Atan2(gap.y - today.centre.y, gap.x - today.centre.x) + r / today.reefAt;
                var ring = today.centre + new Vector2(Mathf.Cos(bearing), Mathf.Sin(bearing)) * today.reefAt;
                for (float d = -50f; d <= 50f; d += 2f)
                {
                    var at = ring + (ring - today.centre).normalized * d;
                    if (today.Shape(at, out float coral, out _, out _) > -1.5f && coral > 0.5f && grown.Grown.OldReefDistance(at) > -GrownHome.ReefHalf * 0.6f && grown.Grown.OldReefDistance(at) < GrownHome.ReefHalf * 0.6f)
                    {
                        pieces.Add(("the reef either side of the gap", at));
                        reef++;
                    }
                }
            }
            Assert.Greater(reef, 20, $"seed {seed}: the reef's crest beside the gap");
            foreach (var (what, at) in pieces)
            {
                Assert.AreEqual(0f, grown.Grown.KeptWeight(at), 0f, $"seed {seed}: {what} at {at}");
                SameAt(today, grown, at, $"seed {seed}: {what}");
            }
        }
    }

    [Test]
    public void TheGamesOwnRunsSailAndStandInKeptWater()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            var wreck = IslandPlan.MakeWreck(seed, today);
            var head = today.DockHead;
            var way = today.villageWay;
            var gap = today.centre + new Vector2(Mathf.Sin(today.gapBearing * Mathf.Deg2Rad), -Mathf.Cos(today.gapBearing * Mathf.Deg2Rad)) * today.reefAt;
            var crossingFrom = today.dockFrom + way * (today.dockLength + 60f);
            var lanes = new List<(string what, Vector2 from, Vector2 to)>
            {
                ("the first crossing, the cay's raft to the dock head", wreck.dockFrom, head),
                ("the line out (the scripted run's rows, the golden views at sea, the two-player runs)", head, head + way * 1500f),
                ("the way to the reef's gap", head, gap),
                ("out through the gap", gap, gap + (gap - today.centre).normalized * 400f),
                ("the sail out to the forest island", crossingFrom, crossingFrom + (IslandPlan.ForestCentreFrom(today) - crossingFrom).normalized * 1500f),
                ("the bench's arrival at home", World.HomeCentre + GrownHome.ArriveWay * GrownHome.ArriveFrom, World.HomeCentre + GrownHome.ArriveWay * 2600f),
            };
            foreach (var (what, from, lane) in lanes)
            {
                if (!GrownHome.Sailable(today, from, lane)) continue;
                var to = lane;
                var dir = (to - from).normalized;
                var across = new Vector2(-dir.y, dir.x);
                for (float d = 0f; d <= (to - from).magnitude; d += 2f)
                    for (float off = -35f; off <= 35f; off += 7f) SameAt(today, grown, from + dir * d + across * off, $"seed {seed}: {what}");
            }
            for (float x = -50f; x <= 50f; x += 2f)
                for (float z = -50f; z <= 50f; z += 2f)
                    if (x * x + z * z <= 2500f) SameAt(today, grown, new Vector2(x, z), $"seed {seed}: the start at sea and the bench's views at the world's middle");
            Assert.Less(grown.Height(Vector2.zero), -20f, $"seed {seed}: the start is open sea");
        }
    }

    [Test]
    public void NoNewLandOrReefInTheKeptWater()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            var g = grown.Grown;
            TestContext.Out?.WriteLine($"TURN seed {seed}: {g.turn:0} degrees off straight behind the village, {g.LaneClearance():0} m from the kept water's blend to the new reef");
            Assert.GreaterOrEqual(g.LaneClearance(), 0f, $"seed {seed}: the new reef stays outside the kept water and its blend");
            foreach (var piece in g.kept)
            {
                if (!piece.water) continue;
                foreach (float beyond in new[] { 0f, 20f, 40f, GrownHome.Blend })
                    foreach (var at in GrownHome.Around(piece, beyond))
                        if (today.Height(at) < -0.5f) Assert.Less(grown.Height(at), 0.5f, $"seed {seed}: no new land in today's water by {piece.name} at {at}");
            }
        }
    }

    [Test]
    public void TheGridIsDrawnOnTodaysPointsOnTheVillagesGround()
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
        float inside = GrownHome.VillageGround - GrownHome.Step * 2f;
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
        var summit = g.Summit;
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
                Assert.Greater(sides, 3, $"seed {seed}");
                TestContext.Out?.WriteLine($"WALLED seed {seed}: {walled} of {sides}, {s.Length:0} m");
                Assert.GreaterOrEqual(walled, sides * 0.8f, $"seed {seed}: the stream runs in a valley, ground rising on both sides ({walled} of {sides})");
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
            Assert.That(r - shoreR, Is.InRange(40f, 450f), $"ray {k}: the deep sea from the shore");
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
    public void TheSameSeedMakesTheSameIslandAndEverySeedTheSameRidge()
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
        var other = Pair(2).grown;
        Assert.AreNotEqual(other.village, b.village, "another seed, its own village");
        int ridge = 0;
        for (float x = -1200f; x <= 1200f; x += 37f)
            for (float z = -1200f; z <= 1200f; z += 37f)
            {
                var at = b.centre + new Vector2(x, z);
                if ((at - World.HomeCentre).magnitude < GrownHome.OldReach + GrownHome.Blend || b.Height(at) < 5f) continue;
                ridge++;
                Assert.AreEqual(b.Height(at), other.Height(at), GrownHome.SameRidge, $"one shape for every seed, away from today's island, at {at}");
            }
        Assert.Greater(ridge, 300);
    }

    [Test]
    public void OneIslandWithTheVillageOnItsEastPoint()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            var g = grown.Grown;
            var summit = g.Summit;
            var way = (summit - today.village).normalized;
            float lowest = float.MaxValue;
            for (float d = 0f; d <= (summit - today.village).magnitude; d += 5f) lowest = Mathf.Min(lowest, grown.Height(today.village + way * d));
            if (DockFacesTheRidge(today, g)) Assert.Greater(lowest, 0.5f, $"seed {seed}: dry land all the way from the village to the summit ({lowest:0.0} m at the lowest)");
            var side = new Vector2(-way.y, way.x);
            float narrowest = float.MaxValue;
            for (float back = 120f; back <= 600f; back += 20f)
            {
                var at = today.village + way * back;
                float left = 0f, right = 0f;
                while (left < 900f && grown.Height(at + side * left) > 0f) left += 2f;
                while (right < 900f && grown.Height(at - side * right) > 0f) right += 2f;
                narrowest = Mathf.Min(narrowest, left + right);
            }
            TestContext.Out?.WriteLine($"SHOULDER seed {seed}: the land at least {narrowest:0} m across from 120 to 600 m behind the village");
            if (DockFacesTheRidge(today, g)) Assert.Greater(narrowest, 250f, $"seed {seed}: a broad shoulder behind the village, no neck");
            const float cell = 6f;
            int n = (int)(grown.half * 2f / cell);
            var land = new bool[n * n];
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++) land[j * n + i] = grown.Height(grown.centre + new Vector2(-grown.half + i * cell, -grown.half + j * cell)) > 0f;
            var big = new List<int>();
            var seen = new bool[n * n];
            var stack = new Stack<int>();
            for (int k = 0; k < n * n; k++)
            {
                if (!land[k] || seen[k]) continue;
                int size = 0;
                stack.Push(k);
                seen[k] = true;
                while (stack.Count > 0)
                {
                    int q = stack.Pop();
                    size++;
                    int qi = q % n, qj = q / n;
                    foreach (var (di, dj) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                    {
                        int ni = qi + di, nj = qj + dj;
                        if (ni < 0 || nj < 0 || ni >= n || nj >= n) continue;
                        int m = nj * n + ni;
                        if (land[m] && !seen[m])
                        {
                            seen[m] = true;
                            stack.Push(m);
                        }
                    }
                }
                if (size * cell * cell > 20000f) big.Add(size);
            }
            Assert.IsTrue(Connected(grown, today.village, summit), $"seed {seed}: the village and the summit on one piece of land");
            Assert.AreEqual(1, big.Count, $"seed {seed}: one island, no second piece of land over 20,000 m2 ({string.Join(", ", big)} cells)");
            float east = float.MinValue, eastOfVillage = Vector2.Dot(today.village, GrownHome.Eastward);
            for (int k = 0; k < n * n; k++)
                if (land[k]) east = Mathf.Max(east, Vector2.Dot(grown.centre + new Vector2(-grown.half + k % n * cell, -grown.half + k / n * cell), GrownHome.Eastward));
            float todaysEast = float.MinValue;
            for (float x = -GrownHome.OldReach; x <= GrownHome.OldReach; x += cell)
                for (float z = -GrownHome.OldReach; z <= GrownHome.OldReach; z += cell)
                {
                    var at = World.HomeCentre + new Vector2(x, z);
                    if (today.Height(at) > 0f) todaysEast = Mathf.Max(todaysEast, Vector2.Dot(at, GrownHome.Eastward));
                }
            TestContext.Out?.WriteLine($"EAST seed {seed}: land {east - eastOfVillage:0} m east of the village, today's {todaysEast - eastOfVillage:0}");
            Assert.Less(east - todaysEast, cell * 2f, $"seed {seed}: no new land east of today's island");
            if (DockFacesTheRidge(today, g)) Assert.Less(east - eastOfVillage, 80f, $"seed {seed}: the village stands on the island's end toward the sea");
            foreach (var top in g.OldHillTops())
            {
                float was = today.Height(top), now = grown.Height(top);
                TestContext.Out?.WriteLine($"FOOTHILL seed {seed}: today's hill at {top} {was:0.0} m, grown {now:0.0} m");
                Assert.GreaterOrEqual(now, was - 0.5f, $"seed {seed}: today's hill stands");
                Assert.Less(now, 70f, $"seed {seed}: a low foothill of the ridge");
            }
        }
    }

    [Test]
    public void TheSkylineFromTheDockHasTwoTopsASaddleAndButtresses()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            var g = grown.Grown;
            if (!DockFacesTheRidge(today, g)) continue;
            var from = today.DockHead;
            const float eye = 2.7f, every = 0.5f;
            var to = g.Summit - from;
            float ahead = Mathf.Atan2(to.y, to.x);
            var sky = new List<float>();
            for (float d = -35f; d <= 35f; d += every)
            {
                var dir = new Vector2(Mathf.Cos(ahead + d * Mathf.Deg2Rad), Mathf.Sin(ahead + d * Mathf.Deg2Rad));
                float best = -1f;
                for (float z = 20f; z < 3000f; z += 4f) best = Mathf.Max(best, (grown.Height(from + dir * z) - eye) / z);
                sky.Add(Mathf.Atan(best) * Mathf.Rad2Deg);
            }
            int top = 0;
            for (int i = 1; i < sky.Count; i++)
                if (sky[i] > sky[top]) top = i;
            float bestDip = 0f, other = 0f, apart = 0f;
            for (int i = 1; i < sky.Count - 1; i++)
            {
                if (Mathf.Abs(i - top) * every < 8f || sky[i] < sky[i - 1] || sky[i] < sky[i + 1]) continue;
                float saddle = float.MaxValue;
                for (int k = Mathf.Min(i, top); k <= Mathf.Max(i, top); k++) saddle = Mathf.Min(saddle, sky[k]);
                if (sky[i] - saddle > bestDip)
                {
                    bestDip = sky[i] - saddle;
                    other = sky[i];
                    apart = Mathf.Abs(i - top) * every;
                }
            }
            TestContext.Out?.WriteLine($"SKYLINE seed {seed}: the higher top {sky[top]:0.0} degrees up at {top * every - 35f:0.0} off the summit's bearing, the other {other:0.0} up {apart:0.0} degrees away, its saddle {bestDip:0.0} degrees below it");
            Assert.Less(Mathf.Abs(top * every - 35f), 8f, $"seed {seed}: the higher top is the summit");
            Assert.Greater(bestDip, seed == Seed ? 0.7f : 0.5f, $"seed {seed}: a second top with a saddle between it and the summit");
            var toDock = (from - g.Summit).normalized;
            var arc = new List<float>();
            for (float a = -50f; a <= 50f; a += 4f)
            {
                float r = a * Mathf.Deg2Rad;
                arc.Add(grown.Height(g.Summit + new Vector2(toDock.x * Mathf.Cos(r) - toDock.y * Mathf.Sin(r), toDock.x * Mathf.Sin(r) + toDock.y * Mathf.Cos(r)) * 300f));
            }
            int spurs = 0;
            for (int i = 1; i < arc.Count - 1; i++)
            {
                if (arc[i] < arc[i - 1] || arc[i] < arc[i + 1]) continue;
                float leftLow = arc[i], rightLow = arc[i];
                for (int k = i - 1; k >= 0 && arc[k] <= arc[k + 1]; k--) leftLow = arc[k];
                for (int k = i + 1; k < arc.Count && arc[k] <= arc[k - 1]; k++) rightLow = arc[k];
                if (arc[i] - Mathf.Max(leftLow, rightLow) > 15f) spurs++;
            }
            TestContext.Out?.WriteLine($"BUTTRESS seed {seed}: {spurs} spurs standing over 15 m above their gullies on the dock's face, 300 m from the summit");
            Assert.GreaterOrEqual(spurs, seed == Seed ? 3 : 1, $"seed {seed}: buttress spurs toward the dock");
        }
    }

    [Test]
    public void AHangingValleyFallsInSightOfTheDock()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            var g = grown.Grown;
            var f = g.falls;
            Assert.IsNotNull(f, $"seed {seed}");
            int at = 1;
            for (int k = 1; k < f.at.Count; k++)
                if (f.bed[k - 1] - f.bed[k] > f.bed[at - 1] - f.bed[at]) at = k;
            float drop = f.bed[at - 1] - f.bed[at], above = (f.bed[0] - f.bed[at - 1]) / Mathf.Max(1, at - 1);
            Assert.Greater(drop, 45f, $"seed {seed}: the falls drops");
            Assert.Greater(drop, above * 6f, $"seed {seed}: from a hanging valley, its floor far gentler than the drop");
            var mid = (f.at[at - 1] + f.at[at]) * 0.5f;
            if (!DockFacesTheRidge(today, g)) continue;
            var from = today.DockHead;
            const float eye = 2.7f;
            int seen = 0, all = 0;
            for (float y = f.bed[at]; y <= f.bed[at - 1]; y += 2f)
            {
                all++;
                bool clear = true;
                for (float u = 0.02f; u < 0.98f && clear; u += 0.002f)
                    if (grown.Height(Vector2.Lerp(from, mid, u)) > Mathf.Lerp(eye, y, u) + 0.3f) clear = false;
                if (clear) seen++;
            }
            TestContext.Out?.WriteLine($"FALLS seed {seed}: {drop:0} m at {mid}, {(mid - from).magnitude:0} m from the dock head, {seen} of {all} two-metre steps of it in sight");
            Assert.GreaterOrEqual(seen, all * (seed == Seed ? 0.9f : 0.6f), $"seed {seed}: the falls is seen from the dock");
        }
    }

    [Test]
    public void TheRidgeHasPeaksAndSaddlesNotAPlateau()
    {
        foreach (int seed in Seeds)
        {
            var g = Pair(seed).grown.Grown;
            float peak = g.CrestHeight(g.peakAt), knob = g.CrestHeight(g.knobAt), saddle = float.MaxValue;
            for (float s = g.peakAt; s <= g.knobAt; s += 5f) saddle = Mathf.Min(saddle, g.CrestHeight(s));
            TestContext.Out?.WriteLine($"CREST seed {seed}: summit {peak:0} m, saddle {saddle:0} m, west peak {knob:0} m");
            Assert.Less(saddle, Mathf.Min(peak, knob) - 30f, $"seed {seed}: a saddle between the summit and the west peak");
            int high = 0, flat = 0;
            const float e = 3f;
            for (float x = -90f; x <= 90f; x += 3f)
                for (float z = -90f; z <= 90f; z += 3f)
                {
                    var at = g.World(g.peakAt, g.Spine(g.peakAt)) + new Vector2(x, z);
                    float h = g.Height(at);
                    if (h < g.TopFrom) continue;
                    high++;
                    float gx = (g.Height(at + new Vector2(e, 0f)) - g.Height(at - new Vector2(e, 0f))) / (2f * e);
                    float gz = (g.Height(at + new Vector2(0f, e)) - g.Height(at - new Vector2(0f, e))) / (2f * e);
                    if (new Vector2(gx, gz).magnitude < 0.04f) flat++;
                }
            Assert.Greater(high, 30, $"seed {seed}");
            Assert.Less(flat, high * 0.15f, $"seed {seed}: the top is a crest, not a flat ({flat} of {high} points nearly level)");
        }
    }

    [Test]
    public void TheStreamsWindAndEndInADelta()
    {
        foreach (int seed in Seeds)
        {
            var (today, grown) = Pair(seed);
            var g = grown.Grown;
            Assert.AreEqual(3, g.streams.Count, $"seed {seed}: three valleys");
            foreach (var s in g.streams)
            {
                float walked = 0f;
                int coast = 0;
                for (int i = 1; i < s.at.Count; i++)
                {
                    walked += (s.at[i] - s.at[i - 1]).magnitude;
                    if (coast == 0 && (s.axis[i] - s.mouth).sqrMagnitude < 1f) coast = i;
                }
                float onLand = 0f;
                for (int i = 1; i <= coast; i++) onLand += (s.at[i] - s.at[i - 1]).magnitude;
                float straight = (s.mouth - s.at[0]).magnitude;
                float turned = 0f;
                for (int i = 2; i <= coast; i++)
                    turned += Mathf.Abs(Vector2.SignedAngle(s.axis[i - 1] - s.axis[i - 2], s.axis[i] - s.axis[i - 1]));
                TestContext.Out?.WriteLine($"WIND seed {seed}: {onLand:0} m of stream over {straight:0} m, {onLand / straight:0.00}, its valley turning {turned:0} degrees");
                Assert.Greater(onLand / straight, 1.04f, $"seed {seed}: the stream winds");
                Assert.Greater(turned, 90f, $"seed {seed}: the valley bends");
                int sand = 0;
                for (float ahead = 8f; ahead <= GrownHome.DeltaReach * 0.6f; ahead += 4f)
                    for (float aside = -20f; aside <= 20f; aside += 4f)
                    {
                        var at = s.mouth + s.outward * ahead + new Vector2(-s.outward.y, s.outward.x) * aside;
                        if (grown.Height(at) > -0.2f) sand++;
                    }
                Assert.Greater(sand, 8, $"seed {seed}: a delta of sand off the stream's mouth");
            }
        }
    }

    [Test]
    public void TheZonesFollowWetnessAndSlopeNotHeightAlone()
    {
        var (today, grown) = Pair(Seed);
        var g = grown.Grown;
        var inBand = new Dictionary<GrownZone, int>();
        float gardenSlope = 0f, otherSlope = 0f;
        int gardens = 0, others = 0;
        for (float x = -g.half; x <= g.half; x += 12f)
            for (float z = -g.half; z <= g.half; z += 12f)
            {
                var at = grown.centre + new Vector2(x, z);
                float h = grown.Height(at);
                if (h <= 0f) continue;
                var zone = g.Zone(at);
                g.Wetness(at, out float slope);
                if (h > 60f && h < 140f) inBand[zone] = inBand.TryGetValue(zone, out int c) ? c + 1 : 1;
                if (h < GrownHome.GardensTo && (at - today.village).magnitude < GrownHome.GardensReach && g.KeptWeight(at) >= 1f)
                {
                    if (zone == GrownZone.Gardens)
                    {
                        gardenSlope += slope;
                        gardens++;
                    }
                    else if (zone == GrownZone.Lowland || zone == GrownZone.DryLee)
                    {
                        otherSlope += slope;
                        others++;
                    }
                }
            }
        int Of(GrownZone z) => inBand.TryGetValue(z, out int c) ? c : 0;
        int all = 0;
        foreach (var c in inBand.Values) all += c;
        TestContext.Out?.WriteLine($"BAND 60-140 m: dry lee {Of(GrownZone.DryLee)}, lowland {Of(GrownZone.Lowland)}, montane {Of(GrownZone.Montane)}, banks {Of(GrownZone.StreamBank)} of {all}; gardens' slope {gardenSlope / gardens:0.00} against {otherSlope / others:0.00}");
        foreach (var z in new[] { GrownZone.DryLee, GrownZone.Lowland, GrownZone.StreamBank })
            Assert.Greater(Of(z), all * 0.05f, $"{z} in the 60 to 140 m band: one height, several zones");
        Assert.Less(Of(GrownZone.DryLee), all * 0.8f);
        Assert.Greater(gardens, 10);
        Assert.Less(gardenSlope / gardens, otherSlope / others, "the gardens on the gentler ground");
    }
}

[Category("Long")]
public class GrownHomeEverySeedTests : GrownHomeTests
{
    protected override int[] Seeds => EverySeed;

    public static readonly int[] EverySeed = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
}
