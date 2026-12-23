// The streams whose beds fall in steps (experiment #1151, SteppedStream, SteppedStreams): an even valley gathered into drops of 0.5 to 1.5 m with nearly level runs between, more often where it is steep and not at all where it is too steep to hold a run; the water never rising, never higher than today's, under a low bank; its speed the slower the wider it lies; the forest's and home's streams met at the falls and the sea where they are today; and with the switch off everything handed back as it was handed in.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "turns the stepped streams on, which every island's ground and ribbon reads")]
public class SteppedStreamsTests
{
    [TearDown]
    public void SwitchedOffAgain() => SteppedStreams.On = false;

    static SteppedStream Straight(float fall, float bank = 0.3f, int seed = 1, float length = 120f)
    {
        var at = new List<Vector2>();
        for (float s = 0f; s <= length; s += 4f) at.Add(new Vector2(s, 0f));
        float Level(float x) => 5f + (length - x) * fall;
        return new SteppedStream(at, k => Level(at[k].x), 0, at.Count - 1, 0f, 0f, length, xz => Level(xz.x) + bank, (drop, run) => Mathf.Clamp01(drop / run * 6f), seed);
    }

    static void Holds(SteppedStream s, string what)
    {
        Assert.That(s.points[0].level, Is.EqualTo(s.Today(s.From)).Within(1e-4f), $"{what}: it begins where it does today");
        for (int i = 1; i < s.points.Count; i++)
        {
            Assert.That(s.points[i].along, Is.GreaterThan(s.points[i - 1].along), $"{what}: down its length");
            Assert.That(s.points[i].level, Is.LessThanOrEqualTo(s.points[i - 1].level), $"{what}: the water never rises");
            Assert.That(s.points[i].level, Is.LessThanOrEqualTo(s.Today(s.points[i].along) + 1e-3f), $"{what}: nor lies higher than today's at {s.points[i].along:0.0} m");
        }
        for (int i = 0; i < s.drops.Count; i++)
        {
            Assert.That(s.drops[i].height, Is.InRange(SteppedStream.DropLeast - 1e-3f, SteppedStream.DropMost + 0.01f), $"{what}: the drop at {s.drops[i].lip:0.0} m");
            Assert.That(s.runs[i].slope, Is.InRange(0f, SteppedStream.RunSteepest), $"{what}: the run below it is nearly level");
            Assert.That(s.runs[i].Long, Is.GreaterThanOrEqualTo(SteppedStream.RunLeast - 0.01f), $"{what}: and at least as long as the water is wide");
        }
    }

    [TestCase(0.16f, 9, 17), TestCase(0.06f, 4, 9), TestCase(0.02f, 1, 4)]
    public void AValleysFallIsGatheredIntoDropsWithLevelRunsBetween(float fall, int least, int most)
    {
        var s = Straight(fall);
        Holds(s, $"a valley falling {fall}");
        TestContext.Out?.WriteLine($"falling {fall}: {s.drops.Count} drops, {string.Join(", ", s.drops.Select(d => d.height.ToString("0.00")))}");
        Assert.That(s.drops.Count, Is.InRange(least, most), "more often where the valley is steeper");
        Assert.That(s.drops.Max(d => d.height) - s.drops.Min(d => d.height), s.drops.Count > 3 ? Is.GreaterThan(0.05f) : Is.GreaterThanOrEqualTo(0f), "no two alike");
        Assert.That(s.points[^1].level, Is.EqualTo(s.Today(s.To)).Within(0.02f), "and it ends at today's level");
    }

    [Test]
    public void AValleyTooSteepForALevelRunIsLeftAsItIs()
    {
        var s = Straight(0.9f);
        Assert.That(s.Any, Is.False);
        foreach (var p in s.points) Assert.That(p.level, Is.EqualTo(s.Today(p.along)).Within(1e-3f));
        Assert.That(s.Bed(new Vector2(40f, 0f), 7f), Is.EqualTo(7f), "nor is its ground dug");
    }

    [Test]
    public void TheWaterLiesUnderALowBank()
    {
        const float bank = -0.2f;
        var s = Straight(0.05f, bank);
        Holds(s, "a low bank");
        foreach (var p in s.points.Where(p => p.stepped && p.along > s.drops[0].foot))
            Assert.That(p.level, Is.LessThanOrEqualTo(s.Today(p.along) + bank), $"at {p.along:0.0} m");
        var lip = s.Here(s.drops[0].lip);
        float ground = lip.level + bank;
        Assert.That(s.Bed(lip.at + (lip.side + new Vector2(lip.side.y, -lip.side.x) * lip.slant) * (lip.half + 0.25f), ground), Is.GreaterThan(lip.level), "and a sill holds it where it cannot lie lower");
        Assert.That(s.Bed(lip.at + lip.side * (lip.half + 2f), ground), Is.EqualTo(ground), "a sill as wide as a stone, no more");
    }

    [Test]
    public void TheGroundIsDugUnderTheWaterAndItsBanksStandOverIt()
    {
        var s = Straight(0.16f);
        foreach (var p in s.points.Where(p => p.stepped && p.along > s.drops[0].foot && p.along < s.runs[^1].to - 1f))
        {
            float ground = s.Today(p.along) + 0.3f;
            var middle = new Vector2(p.along, 0f);
            Assert.That(s.Bed(middle, ground), Is.LessThan(p.level - 0.15f), $"under the water at {p.along:0.0} m");
            foreach (float side in new[] { -1f, 1f })
                Assert.That(s.Bed(middle + (p.side + new Vector2(p.side.y, -p.side.x) * p.slant) * (side * (p.half + 0.25f)), ground), Is.GreaterThan(p.level), $"beside it at {p.along:0.0} m");
        }
        Assert.That(s.Bed(new Vector2(40f, 9f), 7f), Is.EqualTo(7f), "and nothing is dug away from it");
    }

    [Test]
    public void ARunIsWiderAndSlowerThanItsLipAndAStreakIsCarriedAtTheWatersSpeed()
    {
        var s = Straight(0.08f);
        int seen = 0;
        for (int i = 0; i + 1 < s.drops.Count; i++)
        {
            var run = s.runs[i];
            if (run.Long < 7f) continue;
            seen++;
            var still = s.Here(run.from + run.Long * 0.6f);
            var lip = s.Here(s.drops[i + 1].lip);
            Assert.That(still.half, Is.GreaterThan(lip.half + 0.4f), "wider on the run");
            Assert.That(still.speed, Is.LessThan(lip.speed * 0.45f), "and slower");
            Assert.That(s.Here(s.drops[i].foot).speed, Is.GreaterThan(lip.speed), "fastest where it has fallen");
            Assert.That(still.white, Is.LessThan(0.1f), "calm");
            Assert.That(s.Here(Mathf.Lerp(s.drops[i].lip, s.drops[i].foot, 0.75f)).white, Is.EqualTo(1f).Within(1e-3f), "white on the drop");
        }
        Assert.That(seen, Is.GreaterThan(2));
        for (int i = 1; i < s.points.Count; i++)
        {
            float took = (s.points[i].travel - s.points[i - 1].travel) / SteppedStream.EvenSpeed, metres = s.points[i].along - s.points[i - 1].along;
            Assert.That(metres / took, Is.InRange(Mathf.Min(s.points[i].speed, s.points[i - 1].speed) - 1e-2f, Mathf.Max(s.points[i].speed, s.points[i - 1].speed) + 1e-2f), $"at {s.points[i].along:0.0} m");
        }
        Assert.That(SteppedStream.EvenSpeedOf(SteppedStream.EvenFall), Is.EqualTo(SteppedStream.EvenSpeed), "today's speed on the fall it was made for");
    }

    [Test]
    public void TheSameSeedGivesTheSameStepsAndAnotherOthers()
    {
        var a = Straight(0.12f).drops.Select(d => d.lip).ToList();
        Assert.That(Straight(0.12f).drops.Select(d => d.lip), Is.EqualTo(a));
        Assert.That(Straight(0.12f, seed: 2).drops.Select(d => d.lip), Is.Not.EqualTo(a));
    }

    [Test]
    public void TheForestsStreamStepsBelowItsFallsAloneOnSeeds1To20()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            var plan = IslandPlan.MakeForest(seed, IslandPlan.MakeHome(seed));
            var streams = SteppedStreams.Of(plan);
            Assert.That(streams.Count, Is.EqualTo(2), $"seed {seed}: above its falls and below them");
            foreach (var s in streams) Holds(s, $"seed {seed}");
            Assert.That(streams[0].Any, Is.False, $"seed {seed}: the chute above the falls holds no level run");
            Assert.That(streams[1].drops.Count, Is.InRange(3, 7), $"seed {seed}");
            foreach (var d in streams[1].drops) Assert.That((streams[1].At(d.lip) - plan.tall.Pool).magnitude, Is.GreaterThan(SteppedStreams.FromThePool - 0.01f), $"seed {seed}: clear of the cut rock round the pool");
            Assert.That(streams[1].points[^1].level, Is.EqualTo(plan.tall.streamLevel[^1]).Within(1e-3f), $"seed {seed}: it meets the cove where it does today");
        }
    }

    [Test]
    public void HomesStreamsStepWhereTheirValleysHoldARun()
    {
        var plan = IslandPlan.MakeGrownHome(1);
        var streams = SteppedStreams.Of(plan);
        Assert.That(streams.Count, Is.EqualTo(plan.Grown.streams.Count + 1), "the one with the falls in two");
        foreach (var s in streams) Holds(s, "home");
        Assert.That(streams.Sum(s => s.drops.Count), Is.GreaterThan(40));
        foreach (var s in streams)
            foreach (var r in s.runs) Assert.That(s.Today(r.to), Is.GreaterThanOrEqualTo(SteppedStreams.Shore - 0.05f), "none on the beach");
    }

    [Test]
    public void OffEverythingIsHandedBackAsItWasHandedIn()
    {
        Assert.That(SteppedStreams.On, Is.False, "off by default");
        var plan = IslandPlan.MakeForest(1, IslandPlan.MakeHome(1));
        var areas = new List<FineArea> { new FineArea(plan.centre, 4f, 4f, 0f) };
        Assert.That(SteppedStreams.Areas(plan, areas), Is.SameAs(areas));
        Assert.That(SteppedStreams.Areas(plan, null), Is.Null);
        var truth = SteppedStreams.Ground(plan);
        foreach (var at in plan.tall.stream) Assert.That(truth(at, out _, out _), Is.EqualTo(plan.Height(at)));
        var shape = FallsShape.Of(plan, plan.Height);
        var again = FallsShape.Of(plan, plan.Height);
        SteppedStreams.Ribbon(shape, plan, plan.Height);
        Assert.That(shape.stream.at, Is.EqualTo(again.stream.at));
        Assert.That(shape.stream.uv, Is.EqualTo(again.stream.uv));
        Assert.That(shape.stream.more, Is.EqualTo(again.stream.more));
        Assert.That(shape.stream.tint, Is.EqualTo(again.stream.tint));
        Assert.That(shape.stream.tris, Is.EqualTo(again.stream.tris));
        Assert.That(shape.stream.more.All(m => m.w == 0f), Is.True, "and nothing tells the shader of steps");
    }

    [Test]
    public void OnTheRibbonIsAsWideAsTheStreamAndCarriesItsSpeed()
    {
        var plan = IslandPlan.MakeForest(1, IslandPlan.MakeHome(1));
        SteppedStreams.On = true;
        var shape = FallsShape.Of(plan, plan.Height);
        SteppedStreams.Ribbon(shape, plan, plan.Height);
        var stream = SteppedStreams.Of(plan)[1];
        int row = SteppedStreams.Of(plan)[0].points.Count, across = 5;
        Assert.That(shape.stream.at.Count, Is.EqualTo((row + stream.points.Count) * across));
        for (int k = 0; k < stream.points.Count; k++)
        {
            var p = stream.points[k];
            int first = (row + k) * across;
            Assert.That(shape.stream.more[first + 2], Is.EqualTo(new Vector4(p.white, p.travel, p.speed, 1f)));
            if (!p.stepped) continue;
            Assert.That(shape.stream.uv[first + 4].x, Is.EqualTo(p.half + SteppedStreams.OverTheBank).Within(1e-3f));
            Assert.That(shape.stream.at[first + 2].y, Is.EqualTo(p.level));
        }
        for (int t = 0; t < shape.stream.tris.Count; t += 3)
        {
            Vector3 a = shape.stream.at[shape.stream.tris[t]], b = shape.stream.at[shape.stream.tris[t + 1]], c = shape.stream.at[shape.stream.tris[t + 2]];
            Assert.That(Vector3.Cross(b - a, c - a).y, Is.GreaterThanOrEqualTo(0f), "its faces look up, so its normals can be used");
        }
    }

    [Test]
    public void TheFineGroundsHoleIsEveryCellWithinTheMarginOfAnArea()
    {
        const int n = 81;
        const float step = 3f, half = 120f;
        var centre = new Vector2(700f, -300f);
        for (int round = 0; round < 12; round++)
        {
            var areas = new List<FineArea>();
            for (int k = 0; k <= round % 4; k++)
            {
                float U(int salt) => Seeded.Unit(round, k, salt);
                areas.Add(new FineArea(centre + new Vector2(Mathf.Lerp(-125f, 125f, U(1)), Mathf.Lerp(-125f, 125f, U(2))), Mathf.Lerp(0.5f, 30f, U(3)), Mathf.Lerp(0.5f, 60f, U(4)), U(5) * 360f));
            }
            var skin = FineGround.Of(areas, new float[n * n], new Color[n * n], n, step, half, centre, (Vector2 xz, out float coral, out float rock) => coral = rock = 0f);
            var every = new HashSet<int>();
            for (int j = 0; j < n - 1; j++)
                for (int i = 0; i < n - 1; i++)
                    if (areas.Any(a => a.Outside(centre + new Vector2(-half + (i + 0.5f) * step, -half + (j + 0.5f) * step)) - step * 0.70711f <= FineGround.Margin)) every.Add(j * n + i);
            Assert.That(skin.cells.SetEquals(every), Is.True, $"round {round}: {skin.cells.Count} cells of {every.Count}");
        }
    }

    [Test]
    public void TheGrassTakesOnlyTheSkinNearTheEye()
    {
        SteppedStreams.On = true;
        var plan = IslandPlan.MakeForest(1, IslandPlan.MakeHome(1));
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        for (int k = 0; k < heights.Length; k++) heights[k] = plan.Height(plan.centre + new Vector2(-plan.half + k % n * step, -plan.half + k / n * step));
        var skin = FineGround.Of(SteppedStreams.Areas(plan, null), heights, new Color[n * n], n, step, plan.half, plan.centre, SteppedStreams.Ground(plan));
        var eye = SteppedStreams.Of(plan)[1].At(SteppedStreams.Of(plan)[1].drops[0].lip) - plan.centre;
        var near = skin.Near(eye, 12f);
        Assert.That(near.tris.Length, Is.InRange(3, skin.tris.Length - 3));
        Assert.That(near.verts.All(v => (new Vector2(v.x, v.z) - eye).magnitude < 12f + 2f * FineGround.Step), Is.True);
        Assert.That(near.grassless.Length, Is.EqualTo(near.verts.Length));
        Assert.That(skin.Near(eye, 1e4f).tris.Length, Is.EqualTo(skin.tris.Length), "all of it from far enough");
        Assert.That(skin.Near(eye + new Vector2(400f, 0f), 12f).verts, Is.Empty);
    }
}
