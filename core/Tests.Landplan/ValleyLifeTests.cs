// The Valley Island as one place (#1770, -worn-valley with -river-to-follow): its floor only ever raised, and never by the river, the shore or a place; the river where it was; every kind of growth, none of it standing in water or on the sand; the deer's tracks dry and no steeper than feet can go; the sand's edge without teeth; what the walls grow on the rock itself; the ground whole beside the broken rock; the fire's ground the one walked on; and nothing of it without both switches.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ValleyLifeTests
{
    static IslandPlan plan;
    static RiverGround ground;
    static IsleFileGround file, unfloored;
    static ValleyLife life;
    static ValleyIsleDress dress;
    static BrokenCliffs cliffs;
    static RockWorked worked;
    static CliffsAsked asked;

    [OneTimeSetUp]
    public void Made()
    {
        var world = new IslandWorld();
        dress = ValleyIsleDress.HandIn(world, IsleFileGroundTests.Folder(), true, true);
        plan = world.Valley(1);
        ground = (RiverGround)plan.made;
        file = (IsleFileGround)ground.before;
        life = (ValleyLife)plan.planted.living;
        var bare = ValleyIsleDress.Of(IsleFileGroundTests.Isle().Eased(true));
        bare.Wear();
        unfloored = bare.Ground;
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = ground.HeightAt(new Vector2(i * step - plan.half, j * step - plan.half));
        });
        asked = WornValleyCliffs.For(plan, new List<Vector2>(), new List<Vector2>(), heights, n, step);
        cliffs = new BrokenCliffs(heights, n, step, plan.half, asked.seed, WallSets.Of(Path.Combine(IsleFileGroundTests.Folder(), "../Cliffs"), asked.rock), asked.kept, default, asked.page, asked.wet, null, asked.leaves, closes: asked.closes, choked: asked.choked, aslant: asked.aslant);
        worked = cliffs.Worked();
    }

    [Test]
    public void WithoutBothSwitchesNothingIsPlanted()
    {
        foreach (var (river, worn) in new[] { (false, false), (true, false), (false, true) })
        {
            var world = new IslandWorld();
            ValleyIsleDress.HandIn(world, IsleFileGroundTests.Folder(), river, worn);
            Assert.That(world.Valley(1).planted, Is.Null, $"river {river}, worn {worn}");
        }
        Assert.That(plan.planted.walls && plan.planted.lakes, Is.True);
    }

    [Test]
    public void TheFloorIsOnlyRaisedAndNeverByTheRiverOrTheShore()
    {
        int raised = 0;
        for (int k = 0; k < file.w * file.h; k++)
        {
            int x = k % file.w, y = k / file.w;
            float was = unfloored.HeightOf(x, y), now = file.HeightOf(x, y);
            if (now == was) continue;
            var p = file.Middle(x, y);
            raised++;
            Assert.That(now, Is.GreaterThan(was - 0.02f), $"lowered at {p}");
            Assert.That(ground.land.WaterNear(p, 0f, 5f), Is.False, $"raised by the river at {p}");
            Assert.That(ValleyIsleDress.InTheValley(p), Is.True, $"raised at {p}, {was:0.0} m high");
            Assert.That(file.LookOf(x, y), Is.Not.EqualTo(MadeLook.Beach).And.Not.EqualTo(MadeLook.Lake).And.Not.EqualTo(MadeLook.River));
        }
        Assert.That(raised, Is.GreaterThan(30000));
    }

    [Test]
    public void TheRiverRunsWhereItRan()
    {
        var before = ValleyIsleDress.Rivered(unfloored).land;
        int near = 0;
        foreach (var course in before.courses)
            foreach (var s in course.steps)
                for (float aside = -8f; aside <= 8f; aside += 4f)
                {
                    var p = s.at + new Vector2(-s.way.y, s.way.x) * aside;
                    var (a, b) = (before.At(p), ground.land.At(p));
                    Assert.That(b.level, Is.EqualTo(a.level));
                    Assert.That(b.ground, Is.EqualTo(a.ground).Within(0.002f), $"the {course.name} at {p}");
                    near++;
                }
        Assert.That(near, Is.GreaterThan(5000));
    }

    [Test]
    public void EveryKindGrowsAndTheMeadowStaysOpen()
    {
        var share = new int[8];
        int all = 0;
        for (int c = 0; c < life.grows.Length; c++)
            if (ValleyIsleDress.InTheValley(life.land.At(c)) && life.land.v[c] > 0.3f && life.grows[c] != Grows.Bare) (share[(int)life.grows[c]], all) = (share[(int)life.grows[c]] + 1, all + 1);
        float Of(Grows g) => share[(int)g] / (float)all;
        TestContext.Out.WriteLine(string.Join(", ", System.Enum.GetValues<Grows>().Select(g => $"{g} {Of(g):0.00}")));
        Assert.That(Of(Grows.Wood), Is.InRange(0.15f, 0.5f));
        Assert.That(Of(Grows.Meadow), Is.GreaterThan(0.3f));
        Assert.That(Of(Grows.Reed), Is.InRange(0.01f, 0.1f));
        Assert.That(Of(Grows.Scrub), Is.GreaterThan(0.03f));
    }

    [Test]
    public void TheRiversTreesStandDryAndOffTheSand()
    {
        var trees = life.Stood.Where(t => t.kind is IslandPlant.Alder or IslandPlant.Willow).ToList();
        Assert.That(trees.Count(t => t.kind == IslandPlant.Alder), Is.GreaterThan(60));
        Assert.That(trees.Count(t => t.kind == IslandPlant.Willow), Is.GreaterThan(8));
        foreach (var t in trees)
        {
            var here = ground.land.At(t.at);
            Assert.That(here.Deep, Is.LessThan(-0.15f), $"a {t.kind} in the water at {t.at}");
            Assert.That(t.foot, Is.EqualTo(here.ground), $"a {t.kind} off the ground at {t.at}");
            Assert.That(here.sand, Is.LessThan(0.3f));
        }
    }

    [Test]
    public void NothingStandsInOrOverTheRiversWaterButWhatGrowsThere()
    {
        int near = 0;
        foreach (var s in life.Stood.Where(s => s.kind is not (IslandPlant.WaterLily or IslandPlant.SwordGrass)))
        {
            float reaches = Mathf.Max(s.stem, s.kind == IslandPlant.MossBoulder ? s.size * 0.65f : 0f);
            if (ground.land.WaterNear(s.at, 0f, 12f)) near++;
            Assert.That(ground.land.WaterNear(s.at, 0f, reaches), Is.False, $"a {s.kind} over the water at {s.at}");
        }
        Assert.That(near, Is.GreaterThan(100));
    }

    [Test]
    public void TheCragIsTheCliffsOwnRockAndNoneOfItLiesInTheWater()
    {
        var crag = ground.land.walls.Single(w => w.crag);
        Assert.That(crag.line.Count(p => cliffs.Changed(p.x, p.y + 6f)), Is.GreaterThan(crag.line.Count / 2));
        foreach (var course in ground.land.courses)
            foreach (var s in course.steps) Assert.That(cliffs.Changed(s.at.x, s.at.y), Is.False, $"rock in the {course.name} at {s.at}");
        var spring = ground.land.stills.Single(s => s.kind == RiverStill.Kind.Spring);
        for (float x = -12f; x <= 12f; x += 1f)
            for (float y = -12f; y <= 12f; y += 1f)
                if (spring.Out(spring.at + new Vector2(x, y)) < -0.5f) Assert.That(cliffs.Changed(spring.at.x + x, spring.at.y + y), Is.False, $"rock in the spring at {x}, {y}");
    }

    [Test]
    public void TheTracksAreDryAndGentle()
    {
        Assert.That(life.grown.tracks.Count, Is.GreaterThan(5));
        foreach (var track in life.grown.tracks)
            for (int k = 0; k < track.line.Count; k++)
            {
                Assert.That(ground.InWater(track.line[k]), Is.False, $"a track in the water at {track.line[k]}");
                if (k == 0 || (track.line[k] - track.line[k - 1]).magnitude > 6f) continue;
                float rises = Mathf.Abs(ground.HeightAt(track.line[k]) - ground.HeightAt(track.line[k - 1])) / Mathf.Max((track.line[k] - track.line[k - 1]).magnitude, 1f);
                Assert.That(rises, Is.LessThan(0.75f), $"a track too steep at {track.line[k]}");
            }
    }

    [Test]
    public void TheSandEndsWithoutTeeth()
    {
        int edges = 0;
        for (float y = -420f; y < 420f; y += 4f)
            for (float x = -420f; x < 420f; x += 4f)
            {
                var p = new Vector2(x, y);
                float here = file.SandIn(p);
                if (Mathf.Abs(here) > 3f) continue;
                edges++;
                Assert.That(Mathf.Abs(file.SandIn(p + new Vector2(0.5f, 0f)) - here), Is.LessThan(1.1f), $"the sand's edge jumps at {p}");
            }
        Assert.That(edges, Is.GreaterThan(200));
    }

    [Test]
    public void TheWallsGrowOnTheRockItself()
    {
        var on = WallGrowth.On(cliffs);
        TestContext.Out.WriteLine(string.Join(", ", on.GroupBy(p => p.kind).Select(g => $"{g.Key} {g.Count()}")));
        Assert.That(on.Count, Is.GreaterThan(1500));
        Assert.That(on.Count(p => p.stem > 0f), Is.GreaterThan(60));
        foreach (var p in on.Where((p, k) => k % 7 == 0 && p.up == Vector3.up)) Assert.That(Mathf.Abs(cliffs.TopAt(p.at.x, p.at.z) - p.at.y), Is.LessThan(0.2f), $"{p.kind} in the air at {p.at}");
        Assert.That(WallGrowth.On(cliffs).Select(p => p.at), Is.EqualTo(on.Select(p => p.at)));
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void WhereTheGroundIsTakenOutRockStandsInItsPlace(int level)
    {
        var whole = GroundWhole.Of(cliffs, level);
        TestContext.Out.WriteLine($"{CliffKey.CellOf(level)} m: {whole}");
        Assert.That(whole.bare, Is.Zero, whole.ToString());
    }

    [Test]
    public void NobodyLooksInUnderTheEdgeOfTheTurf()
    {
        var more = new List<int>();
        var hole = (bool[])cliffs.hole.Clone();
        HoleEdges.Close(cliffs, asked.closes, more);
        hole.CopyTo(cliffs.hole, 0);
        Assert.That(more, Is.Empty);
    }

    [Test]
    public void TheRocksFileIsTheRockAsItIsMadeNow()
    {
        const string Again = "rock.bin is old: dotnet run --project core/Experiments/E1770 -c Release -- worn-rock unity/Assets/StreamingAssets/ValleyIsle";
        string file = System.IO.Path.Combine(IsleFileGroundTests.Folder(), WornRockKept.Name);
        var kept = WornRockKept.Read(file, cliffs.heights, asked.kept.Count);
        Assert.That(kept, Is.Not.Null, Again);
        var read = new BrokenCliffs(cliffs.heights, cliffs.n, cliffs.step, cliffs.half, cliffs.seed, WallSets.Of(Path.Combine(IsleFileGroundTests.Folder(), "../Cliffs"), asked.rock), asked.kept, default, asked.page, asked.wet, kept, aslant: asked.aslant);
        Assert.That(read.hole, Is.EqualTo(cliffs.hole), Again);
        for (int k = 0; k < cliffs.heights.Length; k++)
            if (read.HeapAt(k) != cliffs.HeapAt(k)) Assert.Fail(Again);
        Assert.That(kept.fell, Is.EqualTo(worked.fell), Again);
        Assert.That(kept.blocks, Is.EqualTo(worked.blocks), Again);
        var higher = (float[])cliffs.heights.Clone();
        higher[WornRockKept.Every * 100] += 1f;
        Assert.That(WornRockKept.Read(file, higher, asked.kept.Count), Is.Null);
        Assert.That(WornRockKept.Read(file, cliffs.heights, asked.kept.Count + 1), Is.Null);
    }

    static (float x0, float y0, int wide, float[] high) Stepped(float x0, float x1, float y0, float y1)
    {
        int wide = (int)((x1 - x0) * 2f) + 1, deep = (int)((y1 - y0) * 2f) + 1;
        var high = new float[wide * deep];
        GridRows.Each(deep, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var p = new Vector2(x0 + i * 0.5f, y0 + j * 0.5f);
                high[j * wide + i] = cliffs.InHole(p.x, p.y) ? cliffs.TopAt(p.x, p.y) : ground.HeightAt(p);
            }
        });
        return (x0, y0, wide, high);
    }

    static bool[] WaysOut(int wide, float[] high, float jump)
    {
        var leaves = new bool[high.Length];
        var next = new Queue<int>();
        void Take(int k)
        {
            if (leaves[k]) return;
            leaves[k] = true;
            next.Enqueue(k);
        }
        for (int k = 0; k < high.Length; k++)
            if (k % wide == 0 || k % wide == wide - 1 || k < wide || k >= high.Length - wide) Take(k);
        while (next.TryDequeue(out int k))
            for (int c = 0; c < 9; c++)
            {
                int i = k % wide + c % 3 - 1, j = k / wide + c / 3 - 1, o = j * wide + i;
                if (i >= 0 && i < wide && o >= 0 && o < high.Length && high[k] - high[o] <= jump) Take(o);
            }
        return leaves;
    }

    [TestCase(-260f, 100f, -60f, 360f)]
    [TestCase(90f, 430f, -170f, 360f)]
    public void NobodyGetsStuckInACleftOfTheMountains(float x0, float x1, float y0, float y1)
    {
        var (_, _, wide, high) = Stepped(x0, x1, y0, y1);
        var leaves = WaysOut(wide, high, 1f);
        var stuck = new List<string>();
        for (int k = 0; k < high.Length - wide - 1; k++)
            if (!leaves[k] && !leaves[k + 1] && !leaves[k + wide] && !leaves[k + wide + 1]) stuck.Add($"({x0 + k % wide * 0.5f}, {y0 + k / wide * 0.5f})");
        Assert.That(stuck, Is.Empty);
    }

    [TestCase(-10f, 170f)]
    [TestCase(120f, 258f)]
    [TestCase(300f, 180f)]
    [TestCase(384f, -22f)]
    [TestCase(-150f, 200f)]
    public void NoneOfItsRockHangsInTheAir(float x, float z)
    {
        var s = new IsleStanding(cliffs, new Vector3(x, cliffs.Drawn(x, z), z), 64f);
        TestContext.Out.WriteLine(s.Said);
        Assert.That(s.fell.Concat(s.seen).Where(f => f.cubes >= 8).Select(f => $"{f.cubes * 0.125f:0.0} m3 at {f.at}"), Is.Empty);
    }

    [Test]
    public void TheRockReadBackIsTheRockThatWasMade()
    {
        var told = cliffs.Worked();
        var again = new BrokenCliffs(cliffs.heights, cliffs.n, cliffs.step, cliffs.half, cliffs.seed, WallSets.Of(Path.Combine(IsleFileGroundTests.Folder(), "../Cliffs"), asked.rock), asked.kept, default, asked.page, asked.wet, told, shut: true, aslant: asked.aslant);
        Assert.That(again.shut, Is.False);
        Assert.That(again.hole, Is.EqualTo(cliffs.hole));
        Assert.That(again.holes, Is.EqualTo(cliffs.holes));
        var twice = again.Worked();
        Assert.That(twice.bare, Is.EqualTo(told.bare));
        Assert.That(twice.hollow, Is.EqualTo(told.hollow));
        Assert.That(twice.left, Is.EqualTo(told.left));
        Assert.That(twice.filled, Is.EqualTo(told.filled));
        Assert.That(twice.fills, Is.EqualTo(told.fills));
        Assert.That(twice.opened, Is.EqualTo(told.opened));
        Assert.That(twice.fallen, Is.EqualTo(told.fallen));
        Assert.That(twice.choked, Is.EqualTo(told.choked));
        Assert.That(twice.fell, Is.EqualTo(told.fell));
        Assert.That(twice.blocks, Is.EqualTo(told.blocks));
    }

    [Test]
    public void TheFiresGroundIsTheOneWalkedOn()
    {
        var fire = OneGround.Of(ground);
        int water = 0;
        for (int k = 0; k < fire.w * fire.h; k += 37)
        {
            int x = k % fire.w, y = k / fire.w;
            var p = fire.Middle(x, y);
            Assert.That(fire.HeightOf(x, y), Is.EqualTo(ground.HeightAt(p)).Within(0.02f), $"a flame off the ground at {p}");
            if (ground.land.At(p) is { near: true, Deep: > 0.15f }) Assert.That(MadeLooks.Water(fire.LookOf(x, y)) || fire.LookOf(x, y) == MadeLook.Sea, Is.True, $"fire on the water at {p}");
            if (MadeLooks.Water(fire.LookOf(x, y))) water++;
        }
        Assert.That(water, Is.GreaterThan(100));
        Assert.That(OneGround.Of(IsleFileGroundTests.Isle()), Is.Null);
    }

    [Test]
    public void TheLakeIsSheetedAndItsLiliesFloat()
    {
        var sheet = LakeSheet.Of(ground.land);
        Assert.That(sheet.tris.Count, Is.GreaterThan(3000));
        Assert.That(sheet.tris.Max(), Is.LessThan(sheet.at.Count));
        Assert.That(sheet.at.Count, Is.LessThan(65000));
        var lilies = life.Stood.Where(s => s.kind == IslandPlant.WaterLily).ToList();
        Assert.That(lilies.Count, Is.GreaterThan(20));
        foreach (var l in lilies) Assert.That(ground.land.At(l.at).Deep, Is.GreaterThan(0.2f), $"a lily ashore at {l.at}");
    }
}
