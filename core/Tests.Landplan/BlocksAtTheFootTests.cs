// The ground at a cliff's foot as whole fallen blocks on a soft heap (-cliff-feet, 597), on two made-up headlands: asked for by its switch alone; no plate of the old heap left, its faces turning gently one to the next; more stones than before, the great ones out at the toe and in the surf; every block closed, the plain one a foot meets no smaller than the worn one drawn; the same made twice; and no more triangles than the shards had.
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

    static (int heap, int stones, float turns) Weighed(BrokenCliffs of, int level)
    {
        var open = new CliffOpen(of);
        int heap = 0, stones = 0, asked = 0;
        float turns = 0f;
        foreach (var key in CliffHeadland.Leaves(of, level).Where((_, k) => k % 3 == 0))
        {
            var skin = CliffPiece.Skin(of, key, out int raw);
            var piece = CliffPiece.Made(of, open, key, skin, raw);
            var way = new Dictionary<(int, int), Vector3>();
            for (int t = 0; t < skin.tris.Length; t += 3)
            {
                if (skin.faces[t / 3].side != RockSide.Heap) continue;
                heap++;
                var n = Vector3.Cross(skin.at[skin.tris[t + 1]] - skin.at[skin.tris[t]], skin.at[skin.tris[t + 2]] - skin.at[skin.tris[t]]).normalized;
                for (int c = 0; c < 3; c++)
                {
                    int a = skin.tris[t + c], b = skin.tris[t + (c + 1) % 3];
                    if (way.TryGetValue((b, a), out var other))
                    {
                        asked++;
                        turns += 1f - Vector3.Dot(n, other);
                    }
                    way[(a, b)] = n;
                }
            }
            foreach (var s in CliffPiece.StonesDrawn(of, key, skin.at, skin.tris)) stones += (of.feet ? CliffBlocks.Of(s.shape, s.size, level == CliffKey.Finest).tris.Length : CliffSolid.Shape(s.shape).tris.Length) / 3;
            Assert.That(piece.rock.corners.Length, Is.LessThan(65000));
            Assert.That(piece.Bytes, Is.LessThan(CliffPieceTests.MostBytes));
        }
        return (heap, stones, turns / Mathf.Max(1, asked));
    }

    [TestCase("basalt", CliffKey.Finest)]
    [TestCase("basalt", CliffKey.Near)]
    [TestCase("granite", CliffKey.Near)]
    public void TheHeapIsSoftAndNoDearerThanTheShards(string rock, int level)
    {
        var was = Weighed(CliffHeadland.Made(rock), level);
        var now = Weighed(CliffHeadland.Made(rock, feet: true), level);
        TestContext.Out.WriteLine($"{rock}, {CliffKey.CellOf(level)} m: heap {was.heap}, stones {was.stones}, turning {was.turns:0.000}; now {now.heap}, {now.stones}, {now.turns:0.000}");
        Assert.That(now.turns, Is.LessThan(was.turns * 0.5f), "still plates");
        Assert.That(now.heap + now.stones, Is.LessThanOrEqualTo(was.heap + was.stones));
    }

    [Test]
    public void TheGreatOnesLieFarthestOutAndInTheSurf()
    {
        var of = CliffHeadland.Made(feet: true);
        var all = CliffStones.Near(of, -100f, -100f, 100f, 100f);
        var before = CliffStones.Near(CliffHeadland.Made(), -100f, -100f, 100f, 100f);
        float Share(CliffStone s) => of.HeapShare(s.at.x, s.at.z);
        var toe = all.Where(s => Share(s) < 0.25f).ToList();
        var head = all.Where(s => Share(s) > 0.6f && of.Heap(s.at.x, s.at.z) > 4f).ToList();
        TestContext.Out.WriteLine($"{all.Count} blocks where {before.Count} were; {toe.Count} at the toe, {head.Count} up the heap, {all.Count(s => Mathf.Abs(s.at.y) < 1f)} in the surf");
        Assert.That(all.Count, Is.GreaterThan(before.Count));
        Assert.That(toe.Average(s => s.size), Is.GreaterThan(head.Average(s => s.size) * 1.3f));
        Assert.That(all.Count(s => Mathf.Abs(s.at.y) < 1f && s.size > 1.2f), Is.GreaterThan(5));
    }

    [Test]
    public void EveryBlockIsClosedAndInsideWhatAFootMeets()
    {
        for (int shape = 0; shape < CliffStones.Cut.Length; shape++)
            foreach (float size in new[] { 0.3f, 2f })
            {
                var b = CliffBlocks.Of(shape, size, true);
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
