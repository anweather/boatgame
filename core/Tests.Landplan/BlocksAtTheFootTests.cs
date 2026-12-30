// The ground at a cliff's foot (-cliff-feet, 597, 612), on two made-up headlands: asked for by its switch alone; the heap is the one it was, piled and touching, but its toe thins out and stones lie on past it, half sunk; most of them small, ten to one between the greatest and the smallest, gathered and not evenly set; no ground beside it is left as bare rock; every worn block closed and inside what a foot meets; the same made twice; and hardly more triangles than before.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public sealed class BlocksAtTheFootTests
{
    [Test]
    public void TheSwitchAloneAsksForIt()
    {
        Assert.That(CliffFeetSwitch.OnIn(null), Is.False);
        Assert.That(CliffFeetSwitch.OnIn(new[] { "Boat.exe", BrokenCliffsSwitch.Asked }), Is.False);
        Assert.That(CliffFeetSwitch.OnIn(new[] { "Boat.exe", CliffFeetSwitch.Asked }), Is.True);
    }

    static (int heap, int stones) Weighed(BrokenCliffs of, int level)
    {
        var open = new CliffOpen(of);
        int heap = 0, stones = 0;
        foreach (var key in CliffHeadland.Leaves(of, level).Where((_, k) => k % 3 == 0))
        {
            var skin = CliffPiece.Skin(of, key, out int raw);
            var piece = CliffPiece.Made(of, open, key, skin, raw);
            heap += skin.faces.Count(f => f.side == RockSide.Heap);
            foreach (var s in CliffPiece.StonesDrawn(of, key, skin.at, skin.tris)) stones += ((of.feet && level == CliffKey.Finest ? CliffBlocks.Of(s.shape, s.size)?.tris : null) ?? CliffSolid.Shape(s.shape).tris).Length / 3;
            Assert.That(piece.rock.corners.Length, Is.LessThan(65000));
            Assert.That(piece.Bytes, Is.LessThan(CliffPieceTests.MostBytes));
        }
        return (heap, stones);
    }

    [TestCase("basalt", CliffKey.Finest)]
    [TestCase("basalt", CliffKey.Near)]
    [TestCase("granite", CliffKey.Near)]
    public void TheHeapStaysPiledAndIsHardlyDearer(string rock, int level)
    {
        var was = Weighed(CliffHeadland.Made(rock), level);
        var now = Weighed(CliffHeadland.Made(rock, feet: true), level);
        TestContext.Out.WriteLine($"{rock}, {CliffKey.CellOf(level)} m: heap {was.heap}, stones {was.stones}; now {now.heap}, {now.stones}");
        Assert.That(now.heap, Is.InRange(0.6f * was.heap, 1.02f * was.heap));
        Assert.That(now.heap + now.stones, Is.LessThanOrEqualTo(1.15f * (was.heap + was.stones)));
    }

    static List<CliffStone> All(BrokenCliffs of)
    {
        var all = new List<CliffStone>();
        foreach (var key in CliffHeadland.Leaves(of, CliffKey.Finest))
        {
            var skin = CliffPiece.Skin(of, key, out _);
            all.AddRange(CliffPiece.StonesDrawn(of, key, skin.at, skin.tris));
        }
        return all;
    }

    static float Evenness(List<CliffStone> all, float square)
    {
        var some = all.Select(s => new Vector2(s.at.x, s.at.z)).ToList();
        var held = new HashSet<(int, int)>(some.Select(p => (Mathf.FloorToInt(p.x / square), Mathf.FloorToInt(p.y / square))));
        float mean = some.Average(p => some.Min(q => q == p ? float.MaxValue : (p - q).magnitude));
        return mean * 2f * Mathf.Sqrt(some.Count / (held.Count * square * square));
    }

    [Test]
    public void MostStonesAreSmallAndTheyThinOutOverTheLawn()
    {
        var of = CliffHeadland.Made(feet: true);
        List<CliffStone> all = All(of), was = All(CliffHeadland.Made());
        float Out(CliffStone s) => of.Drawn(s.at.x, s.at.z) - of.Heap(s.at.x, s.at.z);
        var past = all.Where(s => Out(s) > 0.05f && of.Drawn(s.at.x, s.at.z) > 0.6f).ToList();
        int near = past.Count(s => Out(s) < 2f), far = past.Count(s => Out(s) is >= 2f and < 4f);
        TestContext.Out.WriteLine($"{all.Count} stones where {was.Count} were, {all.Min(s => s.size):0.00} to {all.Max(s => s.size):0.0}, {all.Count(s => s.size < 0.3f)} small; past the heap {past.Count}: {near} near, {far} farther; evenness {Evenness(all, 3f):0.00} where it was {Evenness(was, 3f):0.00}");
        Assert.That(all.Max(s => s.size), Is.GreaterThan(10f * all.Min(s => s.size)));
        Assert.That(all.Count(s => s.size < 0.3f), Is.GreaterThan(all.Count / 2));
        Assert.That(near, Is.GreaterThan(Mathf.Max(20, far)));
        Assert.That(Evenness(all, 3f), Is.LessThan(Evenness(was, 3f)));
    }

    [Test]
    public void EveryBlockIsClosedAndInsideWhatAFootMeets()
    {
        for (int shape = 0; shape < CliffStones.Cut.Length; shape++)
            foreach (float size in new[] { CliffBlocks.WornFrom })
            {
                var b = CliffBlocks.Of(shape, size);
                var open = Vector3.zero;
                float holds = 0f;
                for (int t = 0; t < b.tris.Length; t += 3)
                {
                    Vector3 p = b.at[b.tris[t]], q = b.at[b.tris[t + 1]], r = b.at[b.tris[t + 2]], n = Vector3.Cross(q - p, r - p);
                    open += n * 0.5f;
                    holds += Vector3.Dot(p, n) / 6f;
                    Assert.That(Vector3.Dot(n, b.ways[b.tris[t]] + b.ways[b.tris[t + 1]] + b.ways[b.tris[t + 2]]), Is.GreaterThan(-1e-5f), $"shape {shape} is turned inside out at {p} {q} {r}, {b.ways[b.tris[t]]} {b.ways[b.tris[t + 1]]} {b.ways[b.tris[t + 2]]}, size {size}");
                }
                Assert.That(open.magnitude, Is.LessThan(0.01f), $"shape {shape} is open");
                Assert.That(holds, Is.GreaterThan(0.72f * CliffStones.Cut[shape].Volume(out _)), $"shape {shape} is worn to nothing");
                foreach (var p in b.at) Assert.That(CliffStones.Cut[shape].cuts.Max(c => c.Over(p)), Is.LessThan(1e-3f), $"shape {shape} stands out of its solid");
                Assert.That(b.ways.All(w => Mathf.Abs(w.magnitude - 1f) < 1e-3f));
            }
    }

    [Test]
    public void TheSameMadeTwice()
    {
        BrokenCliffs a = CliffHeadland.Made(feet: true), b = CliffHeadland.Made(feet: true);
        CliffOpen x = new(a), y = new(b);
        foreach (var key in CliffHeadland.Leaves(a, CliffKey.Near).Where((_, k) => k % 11 == 0))
        {
            CliffPiece p = CliffPiece.Made(a, x, key), q = CliffPiece.Made(b, y, key);
            Assert.That(p.rock.tris, Is.EqualTo(q.rock.tris));
            Assert.That(p.rock.corners.Select(c => (c.at, c.look, c.way)), Is.EqualTo(q.rock.corners.Select(c => (c.at, c.look, c.way))));
        }
    }

    [TestCase("sandstone", 2)]
    [TestCase("basalt", 7)]
    public void NothingHangsAndTheStonesLie(string rock, int seed)
    {
        var s = new IsleStanding(CliffHeadland.Made(rock, seed: seed, feet: true), Vector3.zero, 72f);
        TestContext.Out.WriteLine(s.Said);
        Assert.That(s.fell.Concat(s.seen).Where(f => f.cubes >= 8).Select(f => $"{f.cubes * 0.125f:0.0} m3 at {f.at}"), Is.Empty);
        Assert.That(s.lie.faults.Select(f => $"{f.what} {f.at}"), Is.Empty);
    }
}
