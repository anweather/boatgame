// The island of pools (brief 419): of many seeds it has hundreds of basins, no two at one height, none built level across; it is the same each time it is made and another from another seed; its ground lies under its stone; from the highest pool one looks over its rim onto the sea; every piece of it is one the graphics card takes, within the cost of the great island of spires; it finds its places and its rock, water and wood are handed to the game.
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using NUnit.Framework;
using UnityEngine;

public class PoolIsleTests
{
    static readonly Dictionary<int, PoolIsle> kept = new();
    static readonly Dictionary<int, PoolCliffs> raised = new();

    static PoolIsle Of(int seed)
    {
        lock (kept) return kept.TryGetValue(seed, out var isle) ? isle : kept[seed] = new PoolIsle(seed);
    }

    static PoolCliffs Raised(int seed)
    {
        lock (raised)
        {
            if (raised.TryGetValue(seed, out var known)) return known;
            var isle = Of(seed);
            int n = Mathf.CeilToInt(isle.half * 2f / PoolLand.Step(isle)) + 1;
            float step = isle.half * 2f / (n - 1);
            var high = new float[n * n];
            LowWork.For(0, n, j =>
            {
                for (int i = 0; i < n; i++) high[j * n + i] = isle.Height(new Vector2(i * step - isle.half, j * step - isle.half));
            });
            return raised[seed] = new PoolCliffs(isle, high, n, step, isle.half);
        }
    }

    [Test]
    public void ItHasHundredsOfBasinsOfManySizesAndNoTwoAtOneHeight([Values(1, 7, 419, 90210)] int seed)
    {
        var isle = Of(seed);
        var great = isle.basins.Where(b => !b.hangs).ToList();
        Assert.Greater(great.Count, 400);
        Assert.Greater(isle.basins.Count(b => b.Wet), 300);
        Assert.Greater(isle.basins.Count(b => !b.Wet), 100, "nowhere has the water left it");
        Assert.Less(great.Min(b => b.round), 4f);
        Assert.Greater(great.Max(b => b.round), 12f);
        var levels = isle.basins.Select(b => b.level).OrderBy(y => y).ToList();
        Assert.Greater(levels.Zip(levels.Skip(1), (a, b) => b > a ? 1 : 0).Sum(), levels.Count * 98 / 100, "basins at one height");
        for (int band = 0; band < 20; band++)
        {
            float from = isle.head * band / 20f;
            Assert.Less(great.Count(b => b.level > from && b.level < from + 0.25f), great.Count / 12, $"a level bench at {from:0} m");
        }
    }

    [Test]
    public void ItsLandEndsInsideItsSquareAndItsGroundLiesUnderItsStone([Values(1, 7, 419)] int seed)
    {
        var isle = Of(seed);
        Assert.LessOrEqual(isle.half, IslandRecipe.Square * 0.5f);
        for (float a = -isle.half; a <= isle.half; a += isle.half / 40f)
            foreach (var p in new[] { new Vector2(a, -isle.half), new Vector2(a, isle.half), new Vector2(-isle.half, a), new Vector2(isle.half, a) }) Assert.Less(isle.Top(p), -4f, "land at the square's edge");
        for (float x = -isle.reach; x < isle.reach; x += 13f)
            for (float z = -isle.reach; z < isle.reach; z += 13f)
            {
                var p = new Vector2(x, z);
                if (isle.Fan(p) > 8f && isle.Inland(p) > 6f && isle.Cloth(p) > isle.Land(p) + 1f) Assert.Less(isle.Height(p), isle.Cloth(p) - 0.5f, $"the ground shows through the stone at {p}");
            }
    }

    [Test]
    public void TheSameSeedMakesTheSameIslandAndAnotherAnother()
    {
        PoolIsle a = new(7), b = new(7), c = Of(419);
        for (float x = -500f; x < 500f; x += 47f)
            for (float z = -500f; z < 500f; z += 47f) Assert.AreEqual(a.Top(new Vector2(x, z)), b.Top(new Vector2(x, z)));
        CollectionAssert.AreEqual(a.basins.Select(o => o.at), b.basins.Select(o => o.at));
        CollectionAssert.AreNotEqual(a.basins.Take(50).Select(o => o.at), c.basins.Take(50).Select(o => o.at));
        Assert.Greater(Enumerable.Range(1, 12).Select(s => Of(s).peak).Max(), 1.3f * Enumerable.Range(1, 12).Select(s => Of(s).peak).Min());
        Assert.Greater(Enumerable.Range(1, 12).Select(s => Of(s).spread).Max(), 1.4f * Enumerable.Range(1, 12).Select(s => Of(s).spread).Min());
    }

    [Test]
    public void FromTheHighestPoolOneLooksOverItsRimOntoTheSea([Values(1, 7, 12, 419, 90210)] int seed)
    {
        var isle = Of(seed);
        Assert.IsTrue(isle.last.Wet);
        Assert.IsTrue(isle.Water(isle.last.at, out float level));
        Assert.AreEqual(isle.head, level, 0.01f);
        for (float turned = -14f; turned <= 14f; turned += 2f)
        {
            var to = IslandShape.Compass(isle.facing + turned);
            for (float d = 2f; d < isle.reach * 1.2f; d += 1.5f) Assert.Less(isle.Top(isle.last.at + to * d), isle.head + 0.3f, $"the sea is hidden {turned} degrees aside, {d} m off");
        }
    }

    [Test]
    public void EveryPieceIsTakenByTheCardAndSolidNearBy([Values(1, 419)] int seed)
    {
        var rock = Raised(seed);
        var all = new long[CliffKey.Levels];
        for (int level = 0; level < CliffKey.Finest; level++)
        {
            var keys = rock.Chunks.At(level);
            int at = level;
            LowWork.For(0, keys.Count, k =>
            {
                var piece = rock.Piece(keys[k], out var met);
                Assert.Less(piece.rock.corners.Length, CliffPacked.MostCorners);
                Assert.AreEqual(at > 0, met != null);
                if (met != null) Assert.AreEqual(piece.rock.tris.Length, met.tris.Length);
                foreach (var c in piece.rock.corners) if (!float.IsFinite(c.at.x + c.at.y + c.at.z)) Assert.Fail("a corner nowhere");
                System.Threading.Interlocked.Add(ref all[at], piece.Triangles);
            });
            foreach (var key in level > 0 ? keys : new List<CliffKey>()) Assert.IsTrue(rock.Chunks.Listed(key.Coarser), "a finer piece with no coarser one over it");
        }
        TestContext.Out?.WriteLine($"seed {seed}: {all[0]} triangles whole, {all[1]} at 2 m, {all[2]} at 1 m; far {PoolFar.Of(rock.isle).tris.Length / 3}");
        Assert.Less(all[0], 1000000);
        Assert.Less(PoolFar.Of(rock.isle).tris.Length / 3, 60000);
    }

    [Test]
    public void ItsWaterStandsInItsBasins()
    {
        var rock = Raised(419);
        Assert.AreEqual(28, Marshal.SizeOf<PoolWaterCorner>());
        var waters = rock.Waters();
        Assert.Greater(waters.Count, 10);
        foreach (var piece in waters)
        {
            Assert.AreEqual(0, piece.tris.Count(t => t < 0 || t >= piece.corners.Length));
            foreach (var c in piece.corners) Assert.That(c.fallen < 0f ? c.deep : 0f, Is.InRange(-0.1f, 2.6f));
        }
        Assert.Greater(waters.Where(w => w.runs).Sum(w => w.tris.Length), 30000, "no water runs over the rims");
        TestContext.Out?.WriteLine($"water {waters.Where(w => !w.runs).Sum(w => w.tris.Length) / 3} faces, running {waters.Where(w => w.runs).Sum(w => w.tris.Length) / 3}");
        var pool = rock.isle.last;
        Assert.IsTrue(rock.WaterAt(new Vector3(pool.at.x, pool.level - 0.5f, pool.at.y), out float level));
        Assert.AreEqual(pool.level, level, 0.01f);
        Assert.IsFalse(rock.WaterAt(new Vector3(rock.isle.landing.x, 1f, rock.isle.landing.y), out _));
    }

    [Test]
    public void EveryWorldHasSomeClearOfItsIslands([Values(1, 2, 3, 4, 5, 6)] int seed)
    {
        var hand = new IslandWorld().HandMade(seed);
        var placed = IslandLayout.All(seed, hand);
        var all = PoolPlaces.Of(seed, placed, hand);
        CollectionAssert.AreEqual(all.Select(p => p.centre), PoolPlaces.Of(seed, placed, hand).Select(p => p.centre));
        Assert.GreaterOrEqual(all.Count, 2);
        foreach (var s in all)
        {
            Assert.Greater(World.Distance(s.centre, World.HomeCentre), PoolPlaces.FromHome);
            foreach (var p in placed) Assert.Greater(World.Distance(s.centre, p.centre), 780f + p.recipe.LandReach + 300f);
        }
    }

    [Test]
    public void TheIslandsPlanHoldsThemWithTheirStoneAndTheirWood()
    {
        var world = new IslandWorld();
        var isles = new PoolIslesHanded(world);
        try
        {
            isles.HandIn();
            var isle = isles.Nearest(1, World.HomeCentre);
            var near = new List<IslandPlan>();
            world.NearInWorld(1, isle.place.centre, 500f, near);
            var plan = near.Single(p => ReferenceEquals(p.made, isle.Ground));
            Assert.AreEqual(isle.Shape.half, plan.half);
            Assert.IsNotNull(RockHanded.Of(plan));
            Assert.IsNull(RockHanded.Of(world.Wreck(1)));
            int n = plan.GridPoints(out float step);
            var high = new float[n * n];
            LowWork.For(0, n, j =>
            {
                for (int i = 0; i < n; i++) high[j * n + i] = isle.Ground.Shape(new Vector2(i * step - plan.half, j * step - plan.half), out _, out _, out _);
            });
            var rock = new PoolCliffs(isle.Shape, high, n, step, plan.half);
            var trees = IslandPlanting.Lay(isle.Wood(1), isle.Ground, high, n, step, plan.half, new List<Vector3>(), true).pieces.Where(p => p.stem > 0f && !rock.Changed(p.at.x, p.at.z)).ToList();
            TestContext.Out?.WriteLine($"{trees.Count} trees, the highest {trees.Max(p => p.at.y):0} m up");
            Assert.Greater(trees.Count, 1000);
            Assert.AreEqual(0, trees.Count(p => isle.Shape.Fan(p.Local) > 0f), "a tree in a pool");
        }
        finally
        {
            RockHanded.Pooled(null);
        }
    }

    [TestCase(1)]
    [TestCase(419)]
    public void NoWallStopsInTheAir(int seed)
    {
        var isle = Of(seed);
        int walls = 0, stops = 0;
        foreach (var b in isle.basins)
            for (int k = -4; k <= 4; k++)
            {
                float turned = 0.45f * k, steep = b.Steep(turned);
                var to = b.Way(turned);
                var lip = b.at + to * b.Edge(turned);
                float off = PoolStone.Foot(isle, b, lip, to, steep) / steep + 0.3f;
                walls++;
                if (isle.Top(lip + to * off, b) < b.Rim - off * steep - 0.6f && off < b.wall) stops++;
            }
        Assert.Less(stops, walls / 500, $"{stops} of {walls} walls end over nothing");
    }

    [TestCase(1)]
    [TestCase(419)]
    public void WhereNoStoneLiesOneStandsOnTheGroundThatIsDrawn(int seed)
    {
        var isle = Of(seed);
        for (float x = -isle.reach; x < isle.reach; x += 3.7f)
            for (float z = -isle.reach; z < isle.reach; z += 3.7f)
            {
                var p = new Vector2(x, z);
                if (isle.Inland(p) < 2f || isle.AnyCrag(p) || isle.Cloth(p) > isle.Land(p) - 0.1f || isle.NearTo(p).Exists(b => b.High(p) > isle.Land(p))) continue;
                Assert.AreEqual(isle.Top(p), isle.Height(p), 0.05f, $"at {p}, {isle.Fan(p):0} m inside the stone's edge");
            }
    }

    [TestCase(1)]
    [TestCase(419)]
    public void TheWayUpLiesOnStoneThatIsDrawnNearBy(int seed)
    {
        var rock = Raised(seed);
        var way = Of(seed).climb;
        var drawn = new float[way.Count];
        for (int k = 0; k < drawn.Length; k++) drawn[k] = rock.isle.Height(way[k]);
        var keys = new List<CliffKey>();
        foreach (var key in rock.Chunks.At(CliffKey.Finest))
            if (way.Exists(p => key.Away(new Vector3(p.x, rock.isle.Top(p), p.y)) < 40f)) keys.Add(key);
        LowWork.For(0, keys.Count, k => Under(rock.Piece(keys[k], out _).rock, rock.isle, way, drawn));
        float worst = 0f;
        for (int k = 0; k < drawn.Length; k++) worst = Mathf.Max(worst, rock.isle.Top(way[k]) - drawn[k]);
        Assert.Less(worst, 1.4f, "a step of the way over nothing");
    }

    static void Under(CliffPiece.Part piece, PoolIsle isle, List<Vector2> way, float[] drawn)
    {
        for (int t = 0; t < piece.tris.Length; t += 3)
        {
            Vector3 a = piece.corners[piece.tris[t]].at, b = piece.corners[piece.tris[t + 1]].at, c = piece.corners[piece.tris[t + 2]].at;
            float across = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z);
            if (Mathf.Abs(across) < 1e-7f) continue;
            for (int k = 0; k < way.Count; k++)
            {
                float u = ((b.z - c.z) * (way[k].x - c.x) + (c.x - b.x) * (way[k].y - c.z)) / across, v = ((c.z - a.z) * (way[k].x - c.x) + (a.x - c.x) * (way[k].y - c.z)) / across;
                if (u < 0f || v < 0f || u + v > 1f) continue;
                float y = u * a.y + v * b.y + (1f - u - v) * c.y;
                if (y < isle.Top(way[k]) + 0.7f)
                    lock (drawn) drawn[k] = Mathf.Max(drawn[k], y);
            }
        }
    }
}
