using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The forest island (B147; GLOSSARY: forest island): 6 km from the village's dock on a bearing that makes the crossing a reach both ways, big and tall, sheer cliffs into deep water on its weather side, one cove of black sand on its lee with the valley, the stream and the waterfall's step above it; its named places on land and reachable on foot from the landing; the squares' islands kept 2 km clear; found by IslandPlan.Near as Islands asks; cheap to build on its worker thread.
public class ForestIslandTests
{
    static readonly int[] Seeds = { 1, 2, 3, 4, 5 };

    static float Off(float course, float from)
    {
        float a = Mathf.Abs(Mathf.DeltaAngle(course, from));
        return Mathf.Min(a, 180f - a);
    }

    static float From(Vector2 toward) => IslandPlan.BearingOf(-toward);

    [Test]
    public void ItLiesSixKilometresFromTheDockOnItsBearing()
    {
        TestContext.Out?.WriteLine("seed | the dock's head | the forest island's middle | distance m | bearing deg");
        foreach (int seed in Seeds)
        {
            var dock = IslandPlan.Home(seed).DockHead;
            var f = IslandPlan.Forest(seed);
            var way = f.centre - dock;
            TestContext.Out?.WriteLine($"{seed,4} | {dock} | {f.centre} | {way.magnitude,7:0.0} | {IslandPlan.BearingOf(way),5:0.0}");
            Assert.AreEqual(IslandKind.Tall, f.kind);
            Assert.AreEqual(IslandPlan.ForestAway, way.magnitude, 1f);
            Assert.AreEqual(IslandPlan.ForestBearing, IslandPlan.BearingOf(way), 0.1f);
            Assert.AreSame(f, IslandPlan.Forest(seed), "one plan a seed, kept");
        }
    }

    [Test]
    public void TheBearingIsAReachBothWaysInTheEarlyWindAndTheHomeSwell()
    {
        const int seed = 1;
        var pace = PaceSettings.Default;
        pace[FrontSqualls.GetsUp] = 0f;
        pace[FairStart.Minutes] = 0f;
        pace[Fog.FogDays] = 1f;
        var s = new WeatherCells.Systems();
        var home = IslandPlan.Home(seed);
        var dock = home.DockHead;
        var winds = new List<(float from, float level, float swellFrom)>();
        for (int m = 0; m <= 12 * 60; m += 5)
        {
            var moment = WeatherAhead.At(seed, dock, m * 60.0, pace, 0f, Sky.DefaultLatitude, s);
            winds.Add((From(moment.own), WeatherCells.Strength(moment.own.magnitude), From(SeaWaves.FarSwell(seed, m * 60.0).toward)));
        }
        float best = -1f, bestShare = 0f, bestSwell = 0f;
        TestContext.Out?.WriteLine("bearing | over land | the wind 45-135 deg off (by strength) | the swell's nearest to dead ahead or astern");
        for (float b = 0f; b < 360f; b += 5f)
        {
            bool overLand = false;
            for (float t = 0f; t <= 1000f && !overLand; t += 5f) overLand = home.Height(dock + IslandPlan.Compass(b) * t) > 0f;
            float all = 0f, across = 0f, nearestSwell = 90f;
            foreach (var (from, level, swellFrom) in winds)
            {
                nearestSwell = Mathf.Min(nearestSwell, Off(b, swellFrom));
                if (level < 0.5f) continue;
                all += level;
                if (Off(b, from) >= 45f) across += level;
            }
            float share = across / Mathf.Max(all, 1e-3f);
            if (b % 15f == 0f || b == IslandPlan.ForestBearing) TestContext.Out?.WriteLine($"{b,7:0} | {(overLand ? "yes" : "no"),4} | {share,5:0.00} | {nearestSwell,4:0}");
            if (overLand || nearestSwell < 30f) continue;
            if (share > bestShare + 1e-4f)
            {
                best = b;
                bestShare = share;
                bestSwell = nearestSwell;
            }
        }
        TestContext.Out?.WriteLine($"the best bearing {best:0}: the wind across it {bestShare:0.00} of the first 12 hours, the swell never nearer than {bestSwell:0} deg to dead ahead or astern");
        Assert.AreEqual(IslandPlan.ForestBearing, best, "the rule's bearing");
        Assert.Greater(bestShare, 0.6f);
    }

    [Test]
    public void ItIsBigAndTallWithItsPeak()
    {
        TestContext.Out?.WriteLine("seed | long m | wide m | the peak m | deep at its ground's edge (shallowest) m");
        foreach (int seed in Seeds)
        {
            var f = IslandPlan.Forest(seed);
            var t = f.tall;
            float u0 = 0f, u1 = 0f, v0 = 0f, v1 = 0f, highest = float.MinValue, edge = float.MinValue;
            for (float j = -f.half; j <= f.half; j += 8f)
                for (float i = -f.half; i <= f.half; i += 8f)
                {
                    var xz = f.centre + new Vector2(i, j);
                    float h = f.Height(xz);
                    if (Mathf.Abs(i) >= f.half - 1f || Mathf.Abs(j) >= f.half - 1f) edge = Mathf.Max(edge, h);
                    if (h <= 0f) continue;
                    highest = Mathf.Max(highest, h);
                    var l = t.Local(xz);
                    u0 = Mathf.Min(u0, l.x);
                    u1 = Mathf.Max(u1, l.x);
                    v0 = Mathf.Min(v0, l.y);
                    v1 = Mathf.Max(v1, l.y);
                }
            TestContext.Out?.WriteLine($"{seed,4} | {u1 - u0,6:0} | {v1 - v0,6:0} | {highest,5:0.0} | {edge,6:0.0}");
            Assert.That(u1 - u0, Is.InRange(800f, 1000f), "about 900 m long");
            Assert.That(v1 - v0, Is.InRange(430f, 570f), "about 500 m wide");
            Assert.That(highest, Is.InRange(135f, 165f), "a peak about 150 m high");
            Assert.AreEqual(highest, f.Height(t.top), 1f, "the top is the peak");
            Assert.Less(edge, -15f, "it stands in deep water, whole");
        }
    }

    [Test]
    public void TheWeatherSideIsSheerCliffIntoDeepWater()
    {
        TestContext.Out?.WriteLine("seed | the cliff's top, lowest m | 20 m out, shallowest m | 3 m inside the shore, lowest m");
        foreach (int seed in Seeds)
        {
            var f = IslandPlan.Forest(seed);
            var t = f.tall;
            float lowestTop = float.MaxValue, shallowest = float.MinValue, lowestIn = float.MaxValue;
            for (int k = 0; k <= 24; k++)
            {
                float u = Mathf.Lerp(-0.7f, 0.7f, k / 24f) * TallLand.Long * 0.5f;
                float v = 0f;
                while (v < f.half && f.Height(t.World(new Vector2(u, v))) > 0f) v += 0.5f;
                lowestTop = Mathf.Min(lowestTop, f.Height(t.World(new Vector2(u, v - 6f))));
                lowestIn = Mathf.Min(lowestIn, f.Height(t.World(new Vector2(u, v - 3f))));
                shallowest = Mathf.Max(shallowest, f.Height(t.World(new Vector2(u, v + 20f))));
            }
            TestContext.Out?.WriteLine($"{seed,4} | {lowestTop,6:0.0} | {shallowest,6:0.0} | {lowestIn,6:0.0}");
            Assert.Greater(lowestTop, 20f, "cliffs, not a beach, along the weather side");
            Assert.Greater(lowestIn, 10f, "the cliff stands at the water's edge");
            Assert.Less(shallowest, -20f, "deep water 20 m out from the cliff");
        }
    }

    [Test]
    public void TheCoveHasTheOneBeach()
    {
        TestContext.Out?.WriteLine("seed | gentle shores found (of 720) | furthest of them from the cove m | the beach: from the water to 2.5 m up, m | steepest on it");
        foreach (int seed in Seeds)
        {
            var f = IslandPlan.Forest(seed);
            var t = f.tall;
            int gentle = 0;
            float furthest = 0f;
            for (int k = 0; k < 720; k++)
            {
                var way = IslandPlan.Compass(k * 0.5f);
                float r = f.half;
                while (r > 0f && f.Height(f.centre + way * r) < 0f) r -= 1f;
                var shore = f.centre + way * r;
                if (f.Height(f.centre + way * (r - 10f)) < 2.5f)
                {
                    gentle++;
                    furthest = Mathf.Max(furthest, (shore - t.cove).magnitude);
                }
            }
            var up = (t.landing - t.landingWater).normalized;
            float s = 0f, steepest = 0f;
            var at = t.landingWater;
            while (f.Height(at + up * s) < 0f && s < 100f) s += 0.25f;
            float from = s;
            while (f.Height(at + up * s) < 2.5f && s < 200f)
            {
                steepest = Mathf.Max(steepest, (f.Height(at + up * (s + 1f)) - f.Height(at + up * s)));
                s += 1f;
            }
            TestContext.Out?.WriteLine($"{seed,4} | {gentle,3} | {furthest,5:0} | {s - from,5:0} | {steepest,5:0.00}");
            Assert.Greater(gentle, 0, "a beach");
            Assert.Less(furthest, TallLand.CoveRound + TallLand.CoveReach + 20f, "the one beach is the cove's");
            Assert.That(s - from, Is.InRange(12f, 60f), "a short beach");
            Assert.Less(steepest, 0.2f, "sand, gently up from the water");
            Assert.That(f.Height(t.landingWater), Is.InRange(-1.4f, -0.6f), "the boat's place floats it");
            Assert.That(f.Height(t.landing), Is.InRange(0.8f, 1.5f), "the landing is dry sand");
            Assert.Less(t.Local(t.cove).y, 0f, "the cove is on the lee");
        }
    }

    static bool[] Walked(IslandPlan f, Vector2 from, out int n, out float step)
    {
        n = f.GridPoints(out step);
        var h = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
                h[j * n + i] = f.Height(f.centre + new Vector2(-f.half + i * step, -f.half + j * step));
        var seen = new bool[n * n];
        var next = new Queue<int>();
        int start = Cell(f, from, n, step);
        seen[start] = true;
        next.Enqueue(start);
        while (next.Count > 0)
        {
            int c = next.Dequeue(), ci = c % n, cj = c / n;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    int i = ci + di, j = cj + dj;
                    if ((di == 0 && dj == 0) || i < 0 || j < 0 || i >= n || j >= n) continue;
                    int o = j * n + i;
                    if (seen[o] || h[o] < 0.2f) continue;
                    if (Mathf.Abs(h[o] - h[c]) / (step * Mathf.Sqrt(di * di + dj * dj)) > HillPath.WalkableDrawn) continue;
                    seen[o] = true;
                    next.Enqueue(o);
                }
        }
        return seen;
    }

    static int Cell(IslandPlan f, Vector2 at, int n, float step)
    {
        int i = Mathf.Clamp(Mathf.RoundToInt((at.x - f.centre.x + f.half) / step), 0, n - 1), j = Mathf.Clamp(Mathf.RoundToInt((at.y - f.centre.y + f.half) / step), 0, n - 1);
        return j * n + i;
    }

    static bool Near(bool[] seen, IslandPlan f, Vector2 at, int n, float step)
    {
        int c = Cell(f, at, n, step), ci = c % n, cj = c / n;
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                int i = ci + di, j = cj + dj;
                if (i >= 0 && j >= 0 && i < n && j < n && seen[j * n + i]) return true;
            }
        return false;
    }

    [Test]
    public void ItsNamedPlacesAreOnLandAndReachedOnFootFromTheLanding()
    {
        TestContext.Out?.WriteLine("seed | landing, stream's mouth, waterfall's foot, shrine's ledge, logs' foot, logs' top: height m (all reached on foot) | share of the land walkable from the landing");
        foreach (int seed in Seeds)
        {
            var f = IslandPlan.Forest(seed);
            var t = f.tall;
            var seen = Walked(f, t.landing, out int n, out float step);
            var places = new[] { ("the landing", t.landing), ("the stream's mouth", t.streamMouth), ("the waterfall's foot", t.waterfallFoot), ("the shrine's ledge", t.shrineLedge), ("the logs' foot", t.logFoot), ("the logs' top", t.logTop) };
            string line = $"{seed,4} |";
            foreach (var (name, at) in places)
            {
                float h = f.Height(at);
                line += $" {h,5:0.0}";
                Assert.Greater(h, 0.3f, $"seed {seed}: {name} is on land");
                Assert.IsTrue(Near(seen, f, at, n, step), $"seed {seed}: {name} is reached on foot from the landing");
            }
            int land = 0, walked = 0;
            for (int k = 0; k < n * n; k++)
            {
                if (f.Height(f.centre + new Vector2(-f.half + (k % n) * step, -f.half + (k / n) * step)) < 0.2f) continue;
                land++;
                if (seen[k]) walked++;
            }
            TestContext.Out?.WriteLine($"{line} | {(float)walked / land:0.00}");
        }
    }

    [Test]
    public void TheWaterfallFallsIntoAPoolThatHoldsItsWaterAndTheStreamRunsInItsBed()
    {
        TestContext.Out?.WriteLine("seed | the drop from the lip to the pool m | the pool's level m, its deepest m, its rim's lowest over its level m | the stream's water over its bed, least and most m | its banks over its water 4 m aside, least m");
        foreach (int seed in Seeds)
        {
            var f = IslandPlan.Forest(seed);
            var t = f.tall;
            float deepest = t.poolLevel - f.Height(t.Pool);
            float rim = float.MaxValue;
            for (int a = 0; a < 36; a++)
            {
                float r = a * 10f * Mathf.Deg2Rad;
                rim = Mathf.Min(rim, f.Height(t.Pool + new Vector2(Mathf.Cos(r), Mathf.Sin(r)) * (TallLand.PoolRound + 1f)) - t.poolLevel);
            }
            float least = float.MaxValue, most = float.MinValue, banks = float.MaxValue;
            for (int k = 0; k < t.stream.Count - 1; k++)
            {
                if (t.InPool(t.stream[k]) || k < 2 || Mathf.Abs(t.streamLevel[k] - t.streamLevel[k + 1]) > 1.5f || k > 0 && Mathf.Abs(t.streamLevel[k] - t.streamLevel[k - 1]) > 1.5f) continue;
                var down = (t.stream[k + 1] - t.stream[k]).normalized;
                if ((t.stream[k] - t.Pool).magnitude < TallLand.PoolRound + 6f || (t.stream[k] - t.streamMouth).magnitude < TallLand.StreamFrom + TallLand.StreamIn || f.Height(t.stream[k]) > t.fallsHigh - 2f && f.Height(t.stream[k + 1]) < t.fallsLow + 2f) continue;
                float over = t.streamLevel[k] - f.Height(t.stream[k]);
                least = Mathf.Min(least, over);
                most = Mathf.Max(most, over);
                var aside = new Vector2(-down.y, down.x) * 4f;
                banks = Mathf.Min(banks, Mathf.Min(f.Height(t.stream[k] + aside), f.Height(t.stream[k] - aside)) - t.streamLevel[k]);
            }
            TestContext.Out?.WriteLine($"{seed,4} | {t.FallsDrop,5:0.0} | {t.poolLevel,5:0.0} {deepest,4:0.0} {rim,5:0.00} | {least,4:0.00} {most,4:0.00} | {banks,5:0.00}");
            Assert.Greater(t.FallsDrop, TallLand.StepHigh, "the water falls the step's height and more into the pool");
            Assert.That(deepest, Is.InRange(1.5f, 3f), "a pool to wade and swim in");
            Assert.That(rim, Is.GreaterThan(-0.6f), "its rim holds its water but for the stream's way out");
            Assert.That(least, Is.InRange(0.1f, 0.5f), "the stream's water stands in its bed");
            Assert.Greater(banks, 0f, "its banks stand over its water");
        }
    }

    [Test]
    public void TheStreamRunsDownTheValleyOverTheWaterfallsStepToTheCove()
    {
        TestContext.Out?.WriteLine("seed | the spring m | the falls' top and foot m | the mouth m | rises on the way down, most m | the valley's depth below its sides 40 m off, at the falls' foot m | the slope from the logs' top to their foot");
        foreach (int seed in Seeds)
        {
            var f = IslandPlan.Forest(seed);
            var t = f.tall;
            float most = 0f;
            for (int k = 1; k < t.stream.Count; k++) most = Mathf.Max(most, t.streamLevel[k] - t.streamLevel[k - 1]);
            var way = (t.waterfallTop - t.waterfallFoot).normalized;
            var aside = new Vector2(-way.y, way.x) * 40f;
            float depth = Mathf.Min(f.Height(t.waterfallFoot + aside), f.Height(t.waterfallFoot - aside)) - f.Height(t.waterfallFoot);
            float logSlope = (f.Height(t.logTop) - f.Height(t.logFoot)) / (t.logTop - t.logFoot).magnitude;
            TestContext.Out?.WriteLine($"{seed,4} | {f.Height(t.spring),5:0.0} | {f.Height(t.waterfallTop),5:0.0} {f.Height(t.waterfallFoot),5:0.0} | {f.Height(t.streamMouth),4:0.0} | {most,4:0.00} | {depth,5:0.0} | {logSlope,4:0.00}");
            Assert.Less(most, 0.3f, "the stream's water runs down all the way");
            Assert.Greater(f.Height(t.spring), 80f, "it rises high under the peak");
            Assert.Greater(f.Height(t.waterfallTop) - f.Height(t.waterfallFoot), TallLand.StepHigh * 0.9f, "a step in the valley for the waterfall");
            Assert.Greater(depth, 8f, "in a valley");
            Assert.That(f.Height(t.streamMouth), Is.InRange(0.2f, 1.5f), "it comes out onto the cove's beach");
            Assert.That(logSlope, Is.InRange(0.15f, 0.7f), "a slope logs come down");
            Assert.Less((t.logFoot - t.cove).magnitude, TallLand.CoveRound + 30f, "the logs come down to the cove");
        }
    }

    [Test]
    public void NoOtherIslandWithinTwoKilometres()
    {
        TestContext.Out?.WriteLine("seed | the nearest island's ground (m of open sea between) | its kind");
        foreach (int seed in Seeds)
        {
            var f = IslandPlan.Forest(seed);
            float nearest = float.MaxValue;
            string kind = "";
            for (int j = -3; j <= 3; j++)
                for (int i = -3; i <= 3; i++)
                {
                    var p = IslandPlan.For(seed, i, j);
                    if (p == null) continue;
                    float between = (p.centre - f.centre).magnitude - p.half - f.half;
                    if (between < nearest)
                    {
                        nearest = between;
                        kind = p.kind.ToString();
                    }
                }
            var w = IslandPlan.Wreck(seed);
            float wreck = (w.centre - f.centre).magnitude - w.half - f.half;
            TestContext.Out?.WriteLine($"{seed,4} | {nearest,5:0} | {kind} (the wreck island {wreck:0})");
            Assert.GreaterOrEqual(nearest, IslandPlan.ForestClear);
            Assert.GreaterOrEqual(wreck, IslandPlan.ForestClear);
        }
    }

    [Test]
    public void NearFindsItAsIslandsAsksForTheWreckIsland()
    {
        var near = new List<IslandPlan>();
        foreach (int seed in Seeds)
        {
            var f = IslandPlan.Forest(seed);
            IslandPlan.Near(seed, f.centre, 100f, near);
            Assert.Contains(f, near);
            IslandPlan.Near(seed, IslandPlan.Home(seed).DockHead, 3200f, near);
            Assert.IsFalse(near.Contains(f), "not built from the village");
            IslandPlan.Near(seed, f.tall.landing, 3200f, near);
            Assert.Contains(f, near);
            IslandPlan.Near(seed, f.centre + new Vector2(World.Around, 0f), 100f, near);
            var round = near.Find(p => p.Original == f);
            Assert.NotNull(round, "found again a world round east");
            Assert.AreEqual(World.Around, round.centre.x - f.centre.x, 1f);
            Assert.AreEqual(World.Around, round.tall.landing.x - f.tall.landing.x, 1f);
            Assert.AreEqual(f.Height(f.tall.shrineLedge), round.Height(round.tall.shrineLedge), 1e-3f);
        }
    }

    [Test]
    public void TheCrossingByTheCurveOfTheWorld()
    {
        const float earth = 6371000f, eye = 1.5f;
        var home = IslandPlan.Home(1);
        var f = IslandPlan.Forest(1);
        float homeHigh = 0f;
        for (float j = -home.half; j <= home.half; j += 4f)
            for (float i = -home.half; i <= home.half; i += 4f) homeHigh = Mathf.Max(homeHigh, home.Height(home.centre + new Vector2(i, j)));
        float horizon = Mathf.Sqrt(2f * earth * eye);
        float homeSeen = horizon + Mathf.Sqrt(2f * earth * homeHigh), forestSeen = horizon + Mathf.Sqrt(2f * earth * f.tall.highest);
        var from = home.DockHead;
        float hidden = 0f;
        for (float s = 0f; s <= IslandPlan.ForestAway; s += 10f)
        {
            var at = from + IslandPlan.Compass(IslandPlan.ForestBearing) * s;
            if ((at - home.centre).magnitude > homeSeen && (at - f.tall.top).magnitude > forestSeen) hidden += 10f;
        }
        TestContext.Out?.WriteLine($"from a raft's eye {eye} m up the sea's horizon is {horizon:0} m off; the home island's top ({homeHigh:0.0} m) sinks under it {homeSeen:0} m off, the forest island's peak ({f.tall.highest:0.0} m) {forestSeen:0} m off");
        TestContext.Out?.WriteLine($"of the {IslandPlan.ForestAway:0} m crossing, {hidden:0} m is out of sight of both by the curve of the world (the world's own radius, {earth / 1000f:0} km, as Sea.shader's HorizonEarth)");
        Assert.Greater(forestSeen, IslandPlan.ForestAway, "the forest island's peak stands over the horizon from all the way across");
        Assert.Greater(homeSeen, IslandPlan.ForestAway, "and the home island's hill");
        Assert.AreEqual(0f, hidden);
    }

    [Test]
    public void ItIsCheapToBuildOnItsWorkerThread()
    {
        const int seed = 1;
        var forest = IslandPlan.Forest(seed);
        var home = IslandPlan.Home(seed);
        Build(home, seed);
        Build(forest, seed);
        double homeMs = 1e9, forestMs = 1e9;
        int homeN = 0, forestN = 0;
        for (int k = 0; k < 3; k++)
        {
            homeMs = System.Math.Min(homeMs, Build(home, seed, out homeN));
            forestMs = System.Math.Min(forestMs, Build(forest, seed, out forestN));
        }
        TestContext.Out?.WriteLine($"the ground, its layers and its palms, as Islands makes them off the main thread (the fastest of 3): the home island {homeN}x{homeN} points in {homeMs:0} ms, the forest island {forestN}x{forestN} in {forestMs:0} ms");
        Assert.Less(forestMs, System.Math.Max(3.0 * homeMs, 400.0));
    }

    static double Build(IslandPlan plan, int worldSeed) => Build(plan, worldSeed, out _);

    static double Build(IslandPlan plan, int worldSeed, out int n)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        var colors = new Color[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                heights[j * n + i] = plan.Shape(plan.centre + new Vector2(-plan.half + i * step, -plan.half + j * step), out float coral, out float rock, out _);
                colors[j * n + i] = new Color(coral, rock, 0f, 1f);
            }
        GroundLayers.Make(heights, n, step, plan.half, GroundLayers.WeatherFrom(worldSeed), plan.seed);
        PalmGroves.Place(plan, worldSeed);
        return watch.Elapsed.TotalMilliseconds;
    }
    static float Highest(TallLand t, Vector2 a, Vector2 b)
    {
        float most = float.MinValue, run = (b - a).magnitude;
        for (float d = 0f; d <= run; d += 5f) most = Mathf.Max(most, t.Shape(Vector2.Lerp(a, b, run > 0f ? d / run : 0f), out _, out _, out _));
        return most;
    }

    [Test]
    public void TheWayToTheLandingRoundsTheIslandInDeepWaterAndComesInFromTheCovesMouth()
    {
        TestContext.Out?.WriteLine("seed | the straight line's highest ground m | marks | the way's shallowest before the mouth m | from the mouth in m");
        foreach (int seed in Seeds)
        {
            var home = IslandPlan.Home(seed);
            var from = home.DockHead + home.villageWay.normalized * 60f;
            var t = IslandPlan.Forest(seed).tall;
            var way = t.Approach(from);
            float straight = Highest(t, from, t.landingWater), open = float.MinValue;
            var at = from;
            for (int i = 0; i < way.Count - 1; i++)
            {
                if (way[i] == t.Mouth) break;
                open = Mathf.Max(open, Highest(t, at, way[i]));
                at = way[i];
            }
            open = Mathf.Max(open, Highest(t, at, t.Mouth));
            float cove = Highest(t, t.Mouth, t.landingWater);
            TestContext.Out?.WriteLine($"{seed,4} | {straight,6:0.0} | {way.Count} | {-open,6:0.0} | {cove,6:0.0}");
            Assert.AreEqual(t.landingWater, way[way.Count - 1]);
            Assert.Less(open, -15f);
            Assert.Less(cove, -0.9f);
        }
    }
}
