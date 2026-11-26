using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;

// The tall forest of the forest island (B150, ForestTrees) in the core and the Editor: timber trees 25 to 35 m close on the slopes and in the valley, resin trees fewer by the stream and the forest's edge, windfalls on the logs' slope above the cove reached on foot from the landing; none in the water, on the cliffs, the beach, the landing, the way up the stream, the logs' chute or round the shrine's ledge; the same every run (D2) and cheap on the island's worker thread. ForestTreeTests.Table(1) prints the numbers by kind.
public class ForestTreeTests
{
    const int Seed = 1;
    static readonly int[] Seeds = { 1, 2, 3, 4, 5 };
    static readonly Dictionary<int, (List<ForestTrees.Tree> trees, double ms)> made = new();

    static List<ForestTrees.Tree> Trees(int seed) => Made(seed).trees;

    static (List<ForestTrees.Tree> trees, double ms) Made(int seed)
    {
        if (made.TryGetValue(seed, out var m)) return m;
        var plan = IslandPlan.Forest(seed);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var trees = ForestTrees.Place(plan);
        return made[seed] = (trees, clock.Elapsed.TotalMilliseconds);
    }

    static float P(List<float> sorted, float share) => sorted.Count == 0 ? 0f : sorted[Mathf.Clamp(Mathf.RoundToInt(share * (sorted.Count - 1)), 0, sorted.Count - 1)];

    static string Spread(IEnumerable<float> values)
    {
        var s = values.OrderBy(v => v).ToList();
        return $"{P(s, 0f),5:0.0} {P(s, 0.5f),5:0.0} {P(s, 1f),5:0.0}";
    }

    public static string Table(int seed)
    {
        var plan = IslandPlan.Forest(seed);
        var t = plan.tall;
        var (trees, ms) = Made(seed);
        var text = new StringBuilder();
        text.AppendLine($"seed {seed}: the forest island's trees by kind (B150), placed in {ms:0} ms");
        text.AppendLine("kind     | count | height min/median/max m | girth min/median/max m | lean min/median/max deg | nearest trunk min/median m | in the valley (40 m of the stream) | weather side");
        var feet = trees.Where(k => k.kind != ForestTrees.Kind.Windfall).Select(k => k.Local).ToList();
        foreach (ForestTrees.Kind kind in System.Enum.GetValues(typeof(ForestTrees.Kind)))
        {
            var of = trees.Where(k => k.kind == kind).ToList();
            var nearest = new List<float>();
            if (kind != ForestTrees.Kind.Windfall)
                foreach (var k in of)
                {
                    float best = float.MaxValue;
                    foreach (var f in feet)
                    {
                        float d = (f - k.Local).magnitude;
                        if (d > 1e-3f) best = Mathf.Min(best, d);
                    }
                    nearest.Add(best);
                }
            nearest.Sort();
            int valley = of.Count(k => ForestTrees.FromPolyline(plan.centre + k.Local, t.stream) < 40f);
            int weather = of.Count(k => t.OnTheWeatherSide(plan.centre + k.Local));
            string lean = kind == ForestTrees.Kind.Windfall ? "    lying      " : Spread(of.Select(k => k.lean));
            text.AppendLine($"{kind,-8} | {of.Count,5} | {Spread(of.Select(k => k.height))} | {Spread(of.Select(k => k.girth))} | {lean} | {(nearest.Count > 0 ? $"{P(nearest, 0f),4:0.0} {P(nearest, 0.5f),4:0.0}" : "   -    -")} | {valley,5} | {weather,5}");
        }
        float land = 0f;
        int n = plan.GridPoints(out float step);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
                if (plan.Height(plan.centre + new Vector2(-plan.half + i * step, -plan.half + j * step)) > 0f) land += step * step;
        text.AppendLine($"land {land / 10000f:0.0} ha: {feet.Count / (land / 10000f):0} standing trees a hectare");
        return text.ToString();
    }

    static float Hollow(IslandPlan plan, Vector2 xz)
    {
        float round = 0f;
        for (int k = 0; k < 4; k++) round += plan.Height(xz + new Vector2(Mathf.Cos(k * Mathf.PI / 2f), Mathf.Sin(k * Mathf.PI / 2f)) * ForestTrees.HollowAcross);
        return round / 4f - plan.Height(xz);
    }

    [Test]
    public void TheTopsVaryAsAWoodsDo()
    {
        foreach (int seed in Seeds)
        {
            var plan = IslandPlan.Forest(seed);
            var standing = Trees(seed).Where(k => ForestTrees.Standing(k.kind) && k.kind != ForestTrees.Kind.Resin).ToList();
            var timber = standing.Where(k => k.kind == ForestTrees.Kind.Timber).Select(k => k.height).OrderBy(h => h).ToList();
            float spread = (P(timber, 0.9f) - P(timber, 0.1f)) / P(timber, 0.5f);
            var squares = standing.Where(k => k.kind == ForestTrees.Kind.Timber).GroupBy(k => (Mathf.FloorToInt(k.Local.x / 30f), Mathf.FloorToInt(k.Local.y / 30f))).Where(g => g.Count() >= 6).Select(g => g.Average(k => k.height)).OrderBy(h => h).ToList();
            float canopy = P(squares, 0.9f) - P(squares, 0.1f);
            int emergent = 0, counted = 0;
            foreach (var k in standing)
            {
                counted++;
                var kin = standing.Where(u => u.kind == k.kind && (u.Local - k.Local).sqrMagnitude > 0.01f && (u.Local - k.Local).sqrMagnitude < 400f).Select(u => u.height).OrderBy(h => h).ToList();
                if (kin.Count >= 3 && k.height > P(kin, 0.5f) * 1.25f) emergent++;
            }
            float hollows = standing.Where(k => k.kind == ForestTrees.Kind.Timber && Hollow(plan, plan.centre + k.Local) > 1.5f).Select(k => k.height).DefaultIfEmpty(0f).Average();
            float ridges = standing.Where(k => k.kind == ForestTrees.Kind.Timber && Hollow(plan, plan.centre + k.Local) < -1.5f).Select(k => k.height).DefaultIfEmpty(0f).Average();
            TestContext.Out?.WriteLine($"seed {seed}: timber {P(timber, 0.1f):0.0} {P(timber, 0.5f):0.0} {P(timber, 0.9f):0.0} m (spread {spread:0.00}), 30 m squares' mean timber heights {P(squares, 0.1f):0.0} to {P(squares, 0.9f):0.0} m (the middle 80%, {squares.Count} squares), emergent {emergent} of {counted}, in hollows {hollows:0.0} m against ridges {ridges:0.0}");
            Assert.Greater(spread, 0.3f, "the timber's heights spread");
            Assert.Greater(canopy, 6f, "the timber's canopy rises and falls from one stand to the next");
            Assert.That(emergent, Is.InRange(counted / 200, counted / 25), "a few emergent trees");
            Assert.Greater(hollows - ridges, 2f, "taller in the hollows than on the ridges");
        }
    }

    [Test]
    public void TheTableBySeed1()
    {
        string table = Table(Seed);
        TestContext.Out?.WriteLine(table);
        var trees = Trees(Seed);
        int timber = trees.Count(k => k.kind == ForestTrees.Kind.Timber), resin = trees.Count(k => k.kind == ForestTrees.Kind.Resin), logs = trees.Count(k => k.kind == ForestTrees.Kind.Windfall);
        Assert.Greater(timber, 1500, "a close forest");
        Assert.That(resin, Is.InRange(20, timber / 10), "resin trees, fewer");
        Assert.That(logs, Is.InRange(ForestTrees.FewestLogs, ForestTrees.MostLogs));
        foreach (var k in trees)
        {
            if (k.kind == ForestTrees.Kind.Timber) Assert.That(k.height, Is.InRange(ForestTrees.Shortest * ForestTrees.LowestTop, ForestTrees.Tallest * ForestTrees.HighestTop));
            if (k.kind == ForestTrees.Kind.Timber) Assert.Less(k.lean, 3.5f, "straight");
            if (k.kind == ForestTrees.Kind.Resin) Assert.Greater(k.girth, 3.4f, "thick");
        }
    }

    [Test]
    public void TimberIsCloseOnTheSlopesAndInTheValley()
    {
        var plan = IslandPlan.Forest(Seed);
        var t = plan.tall;
        var timber = Trees(Seed).Where(k => ForestTrees.Standing(k.kind) && k.kind != ForestTrees.Kind.Resin).ToList();
        var way = ForestTrees.Way(t);
        int valley = timber.Count(k => ForestTrees.FromPolyline(plan.centre + k.Local, t.stream) < ForestTrees.ValleyReach);
        float valleyRoom = 0f, room = 0f;
        for (float j = -plan.half; j < plan.half; j += 4f)
            for (float i = -plan.half; i < plan.half; i += 4f)
            {
                var xz = plan.centre + new Vector2(i, j);
                if (!ForestTrees.CanStand(plan, t, xz, way, out _, out _)) continue;
                if (ForestTrees.FromPolyline(xz, t.stream) < ForestTrees.ValleyReach) valleyRoom += 16f; else room += 16f;
            }
        float inValley = valley / (valleyRoom / 10000f), elsewhere = (timber.Count - valley) / (room / 10000f);
        int steep = 0;
        foreach (var k in timber)
        {
            var xz = plan.centre + k.Local;
            float dx = plan.Height(xz + new Vector2(1.5f, 0f)) - plan.Height(xz - new Vector2(1.5f, 0f));
            float dz = plan.Height(xz + new Vector2(0f, 1.5f)) - plan.Height(xz - new Vector2(0f, 1.5f));
            if (Mathf.Sqrt(dx * dx + dz * dz) / 3f > 0.3f) steep++;
        }
        TestContext.Out?.WriteLine($"timber trees {timber.Count}: {valley} within {ForestTrees.ValleyReach:0} m of the stream ({inValley:0} a hectare of the ground they can stand on there, {elsewhere:0} elsewhere), {steep} on slopes steeper than 0.3");
        Assert.Greater(inValley, elsewhere * 1.1f, "closest in the valley");
        Assert.Greater(elsewhere, 60f, "close on the slopes");
        Assert.Greater(steep, timber.Count / 5);
    }

    [Test]
    public void ResinTreesStandByTheStreamAndAtTheForestsEdge()
    {
        var plan = IslandPlan.Forest(Seed);
        var t = plan.tall;
        int stream = 0, edge = 0, other = 0;
        foreach (var k in Trees(Seed).Where(k => k.kind == ForestTrees.Kind.Resin))
        {
            var xz = plan.centre + k.Local;
            plan.Shape(xz, out _, out _, out float ashore);
            if (ForestTrees.FromPolyline(xz, t.stream) <= ForestTrees.StreamTo + ForestTrees.StreamEvery) stream++;
            else if (ashore <= ForestTrees.EdgeTo + 1f) edge++;
            else other++;
        }
        TestContext.Out?.WriteLine($"resin trees by the stream {stream}, at the forest's edge {edge}, elsewhere {other}");
        Assert.Greater(stream, 5);
        Assert.Greater(edge, 5);
        Assert.AreEqual(0, other);
    }

    [Test]
    public void NoneInTheWaterOnTheCliffsTheBeachTheWayOrTheLanding()
    {
        foreach (int seed in Seeds)
        {
            var plan = IslandPlan.Forest(seed);
            var t = plan.tall;
            var way = ForestTrees.Way(t);
            int count = 0;
            foreach (var k in Trees(seed))
            {
                if (k.kind == ForestTrees.Kind.Windfall) continue;
                count++;
                var xz = plan.centre + k.Local;
                float h = plan.Shape(xz, out _, out float rock, out float ashore);
                Assert.GreaterOrEqual(h, ForestTrees.Dry, $"seed {seed}: out of the water at {xz}");
                Assert.LessOrEqual(rock, ForestTrees.MostRock, $"seed {seed}: not on the cliffs");
                Assert.GreaterOrEqual(ashore, ForestTrees.ShoreClear);
                for (int a = 0; a < 8; a++) Assert.Greater(plan.Height(xz + IslandPlan.Compass(a * 45f) * 3f), 2f, $"seed {seed}: not on the beach at {xz}");
                Assert.GreaterOrEqual((xz - t.landing).magnitude, ForestTrees.LandingClear, "the landing kept clear");
                Assert.GreaterOrEqual(ForestTrees.FromPolyline(xz, way), ForestTrees.WayClear, "the way kept clear");
                Assert.GreaterOrEqual(ForestTrees.FromPolyline(xz, t.stream), ForestTrees.StreamClear, "not in the stream");
                Assert.GreaterOrEqual(ForestTrees.FromLine(xz, t.logFoot, t.logTop), ForestTrees.ChuteClear, "the logs' chute kept clear");
                Assert.GreaterOrEqual((xz - t.shrineLedge).magnitude, ForestTrees.LedgeClear, "the shrine's ledge kept clear");
                Assert.AreEqual(plan.DrawnAt(xz, plan.GridPoints(out float step), step, new Dictionary<int, float>()) - ForestTrees.Sink, k.foot.y, 1e-3f, "its foot on the ground as drawn");
            }
            TestContext.Out?.WriteLine($"seed {seed}: {count} standing trees, none in the water, on the cliffs, the beach, the way, the landing, the stream, the chute or the ledge");
        }
    }

    [Test]
    public void TheWindfallsLieOnTheLogsSlopeReachedFromTheLanding()
    {
        TestContext.Out?.WriteLine("seed | log | length m | girth m | foot (x, y, z) | tip (x, y, z) | off the chute's line, most m | across the slope deg");
        foreach (int seed in Seeds)
        {
            var plan = IslandPlan.Forest(seed);
            var t = plan.tall;
            var seen = Walked(plan, t.landing, out int n, out float step);
            var logs = Trees(seed).Where(k => k.kind == ForestTrees.Kind.Windfall).ToList();
            Assert.That(logs.Count, Is.InRange(ForestTrees.FewestLogs, ForestTrees.MostLogs), $"seed {seed}");
            var up = (t.logTop - t.logFoot).normalized;
            for (int i = 0; i < logs.Count; i++)
            {
                var k = logs[i];
                var a = plan.centre + new Vector2(k.foot.x, k.foot.z);
                var b = plan.centre + new Vector2(k.tip.x, k.tip.z);
                float off = Mathf.Max(ForestTrees.FromLine(a, t.logFoot, t.logTop), ForestTrees.FromLine(b, t.logFoot, t.logTop));
                float angle = Vector2.Angle(up, (b - a).normalized);
                TestContext.Out?.WriteLine($"{seed,4} | {i} | {k.height,5:0.0} | {k.girth,4:0.00} | ({k.foot.x:0.0}, {k.foot.y:0.0}, {k.foot.z:0.0}) | ({k.tip.x:0.0}, {k.tip.y:0.0}, {k.tip.z:0.0}) | {off,4:0.0} | {angle,4:0}");
                Assert.AreEqual(k.height, (k.tip - k.foot).magnitude, k.height * 0.06f, "end to end, its length");
                Assert.Less(off, TallLand.LogHalf + 1f, "on the logs' slope");
                Assert.Less((a - t.cove).magnitude, (t.logTop - t.cove).magnitude + 5f, "above the cove");
                Assert.Greater(Mathf.Min(plan.Height(a), plan.Height(b)), 1f, "on land");
                Assert.IsTrue(Near(seen, plan, (a + b) * 0.5f, n, step), $"seed {seed}: log {i} reached on foot from the landing");
                for (int j = 0; j < i; j++)
                {
                    var o = logs[j];
                    float apart = ForestTrees.SegmentsApart(a, b, plan.centre + new Vector2(o.foot.x, o.foot.z), plan.centre + new Vector2(o.tip.x, o.tip.z));
                    Assert.Greater(apart, (k.Across + o.Across) * 0.5f, "logs not through each other");
                }
                foreach (float s in new[] { 0f, 0.5f, 1f })
                {
                    var p = Vector3.Lerp(k.foot, k.tip, s);
                    float ground = plan.Height(plan.centre + new Vector2(p.x, p.z));
                    Assert.That(p.y - ground, Is.InRange(-0.6f, k.Across + 0.6f), "lying on the ground");
                }
            }
        }
    }

    [Test]
    public void TheSameEveryRun()
    {
        var a = Trees(Seed);
        var b = ForestTrees.Place(IslandPlan.Forest(Seed));
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++)
        {
            Assert.AreEqual(a[i].kind, b[i].kind);
            Assert.AreEqual(a[i].foot, b[i].foot);
            Assert.AreEqual(a[i].tip, b[i].tip);
            Assert.AreEqual(a[i].height, b[i].height);
            Assert.AreEqual(a[i].girth, b[i].girth);
            Assert.AreEqual(a[i].turn, b[i].turn);
        }
        var other = Trees(2);
        Assert.IsFalse(a.Count == other.Count && a[0].foot == other[0].foot, "another seed, another forest");
        Assert.AreEqual(0, ForestTrees.Place(IslandPlan.Home(Seed)).Count, "only the forest island");
    }

    [Test]
    public void CheapOnTheWorkerThread()
    {
        var plan = IslandPlan.Forest(Seed);
        var c = new ForestTrees.Tally();
        int count = ForestTrees.Place(plan, c).Count;
        TestContext.Out?.WriteLine($"seed 1: {count} trees from {c.placesTried} places tried, {c.groundSamples} ground samples, {c.drawnSamples} drawn samples on {c.groundSquares} squares of ground, {c.noiseSamples} noise samples, {c.segmentsMeasured} segments measured, {c.squaresVisited} squares visited and {c.treesCompared} trees compared");
        Assert.AreEqual(new[] { 10312, 127042, 220627, 10449, 17733, 2799, 1538123, 698383, 355948 }, new[] { count, c.placesTried, c.groundSamples, c.drawnSamples, c.groundSquares, c.noiseSamples, c.segmentsMeasured, c.squaresVisited, c.treesCompared }, "the placing's work, the same on every machine");

        double placing = double.MaxValue, reference = double.MaxValue;
        for (int k = 0; k < Rounds; k++)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            Assert.Greater(ReferenceLoop(), 0.0);
            reference = System.Math.Min(reference, clock.Elapsed.TotalMilliseconds);
            clock.Restart();
            ForestTrees.Place(plan);
            placing = System.Math.Min(placing, clock.Elapsed.TotalMilliseconds);
        }
        double limit = reference * PlacingToReference * Slack;
        TestContext.Out?.WriteLine($"seed 1: placed in {placing:0} ms, the reference loop in {reference:0} ms (the fastest of {Rounds} each), {placing / reference:0.00} times it; the alarm at {limit:0} ms ({PlacingToReference} times the loop, by {Slack})");
        Assert.Less(placing, limit, "the placing much slower for the same work");
    }

    const int Rounds = 5;
    const double PlacingToReference = 7.5, Slack = 2.0;
    const int ReferenceSteps = 2000000;

    static double ReferenceLoop()
    {
        var cells = new double[4096];
        double sum = 0, x = 0.5;
        for (int k = 0; k < ReferenceSteps; k++)
        {
            x = (x * 1.618034 + System.Math.Sqrt(k & 1023) * 0.01) % 97.0;
            int at = (int)(((uint)k * 2654435761u) >> 20) & 4095;
            cells[at] = System.Math.Sin(x) + cells[at] * 0.5;
            sum += cells[at];
        }
        return sum;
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
}
