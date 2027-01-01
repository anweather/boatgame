using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// The blocks of a heap under a broken cliff (692, -real-heaps): small ones up against the wall and great ones far out, each on its flat side and sunk by about a third, none on what a way keeps clear, rounded at the sea's foot; and nothing of it without the switch.
[NonParallelizable, Property("Alone", "gives the game a command line of its own while it runs")]
public sealed class HeapBlocksTests
{
    static FieldInfo Given => typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static);

    static BrokenCliffs Made(bool heaps, string rock = "sandstone")
    {
        var given = Given.GetValue(null);
        Given.SetValue(null, heaps ? new[] { HeapsSwitch.Asked } : new string[0]);
        try { return CliffHeadland.Made(rock, seed: 2); }
        finally { Given.SetValue(null, given); }
    }

    static List<CliffStone> Middling(BrokenCliffs of, out List<CliffStone> great)
    {
        const float Half = CliffHeadland.Half;
        great = CliffStones.Near(of, -Half, -Half, Half, Half);
        return HeapBlocks.Near(of, -Half, -Half, Half, Half, great);
    }

    [Test]
    public void OffUnlessAsked()
    {
        Assert.That(HeapsSwitch.OnIn(null), Is.False);
        Assert.That(HeapsSwitch.OnIn(new[] { "game", BrokenCliffsSwitch.Asked }), Is.False);
        Assert.That(HeapsSwitch.OnIn(new[] { "game", HeapsSwitch.Asked }), Is.True);
        var of = Made(false);
        Assert.That(of.stoned, Is.False);
        foreach (var key in CliffHeadland.Leaves(of, CliffKey.Near).Take(12))
            Assert.That(CliffPiece.StonesOf(of, key).All(s => s.shape < CliffStones.BlockFrom), "a block of the new shapes without the switch");
    }

    [Test]
    public void EverybodyHasThemAndOneWordLeavesThemOut()
    {
        Assert.That(HeapsSwitch.OnIn(AllNew.Started(new[] { "Boat" }, true, false)));
        Assert.That(HeapsSwitch.OnIn(AllNew.Started(new[] { "Boat" }, true, true)));
        Assert.That(HeapsSwitch.OnIn(AllNew.Started(new[] { "Boat", AllNew.Without, "real-heaps" }, true, false)), Is.False);
        Assert.That(HeapsSwitch.OnIn(AllNew.Started(new[] { "Boat", AllNew.Nothing }, true, false)), Is.False);
        Assert.That(SameWorld.Same.Count(s => s.flag == HeapsSwitch.Asked), Is.EqualTo(1));
    }

    [Test]
    public void ABlockAsDrawnIsWholeWithNoCrackAtItsEdges()
    {
        const float Fine = 700f;
        for (int shape = CliffStones.BlockFrom; shape < CliffStones.Cut.Length; shape++)
            foreach (bool fresh in new[] { false, true })
                foreach (float size in new[] { 0.3f, 0.6f, 1.5f })
                {
                    var drawn = HeapShapes.Of(new CliffStone(Vector3.zero, Vector3.right, Vector3.up, Vector3.forward, size, shape, fresh), true);
                    var sides = new Dictionary<((int x, int y, int z), (int x, int y, int z)), int>();
                    (int x, int y, int z) Key(int v) => (Mathf.RoundToInt(drawn.at[v].x * Fine), Mathf.RoundToInt(drawn.at[v].y * Fine), Mathf.RoundToInt(drawn.at[v].z * Fine));
                    for (int t = 0; t < drawn.tris.Length; t++)
                    {
                        var a = Key(drawn.tris[t]);
                        var b = Key(drawn.tris[t - t % 3 + (t + 1) % 3]);
                        sides[(a, b)] = sides.GetValueOrDefault((a, b)) + 1;
                    }
                    float under = -0.59f * CliffStones.HalfHigh(shape);
                    var open = sides.Keys.Where(k => !sides.ContainsKey((k.Item2, k.Item1)) && Mathf.Max(k.Item1.y, k.Item2.y) / Fine > under).ToList();
                    Assert.That(open, Is.Empty, $"shape {shape}, {size} m, fresh {fresh}");
                    for (int t = 0; t < drawn.tris.Length; t += 3)
                    {
                        Vector3 p = drawn.at[drawn.tris[t]], q = drawn.at[drawn.tris[t + 1]], r = drawn.at[drawn.tris[t + 2]];
                        Assert.That(Vector3.Dot(Vector3.Cross(q - p, r - p), p + q + r), Is.GreaterThan(-1e-4f), $"shape {shape} faces inward");
                    }
                }
    }

    [Test]
    public void WhatTheShaderReadsOfABlockIsHowItLies()
    {
        foreach (float x in new[] { -0.7f, -0.2f, 0f, 0.4f })
            foreach (float z in new[] { -0.6f, 0f, 0.3f })
            {
                var up = new Vector3(x, Mathf.Sqrt(1f - x * x - z * z), z);
                var look = CliffPiece.OfBlock(new CliffStone(Vector3.zero, Vector3.right, up, Vector3.forward, 1f, CliffStones.BlockFrom, x > 0f));
                Assert.That(look.g / 255f * 2f - 1f, Is.EqualTo(up.x).Within(0.01f));
                Assert.That((look.b - CliffPiece.HeapBlock) / 63f * 2f - 1f, Is.EqualTo(up.z).Within(0.02f));
                Assert.That(look.r >= 128, Is.EqualTo(x > 0f));
                Assert.That(look.b / 255f, Is.GreaterThan(0.6f).And.LessThan(0.88f));
            }
        Assert.That(CliffPiece.Grit / 255f, Is.GreaterThan(0.88f).And.LessThan(0.95f));
    }

    [Test]
    public void BlocksLieInNestsWithGapsBetween()
    {
        const float Wide = 2f;
        var of = Made(true);
        var some = Middling(of, out _);
        var many = new Dictionary<(int, int), int>();
        for (float z = -CliffHeadland.Half; z < CliffHeadland.Half; z += Wide)
            for (float x = -CliffHeadland.Half; x < CliffHeadland.Half; x += Wide)
                if (of.InHole(x + 1f, z + 1f) && !of.Tumbled(x + 1f, z + 1f) && HeapBlocks.Lies(of, x + 1f, z + 1f, out _, out bool fan) && fan) many[(Mathf.FloorToInt(x / Wide), Mathf.FloorToInt(z / Wide))] = 0;
        foreach (var s in some)
            if ((Mathf.FloorToInt(s.at.x / Wide), Mathf.FloorToInt(s.at.z / Wide)) is var at && many.ContainsKey(at)) many[at]++;
        double mean = many.Values.Average(), spread = many.Values.Average(n => (n - mean) * (n - mean)) / mean;
        TestContext.Out.WriteLine($"{many.Count} squares of {Wide} m, {mean:0.00} blocks each, spread {spread:0.00} of what chance would give");
        Assert.That(spread, Is.GreaterThan(1.1));
    }

    [Test]
    public void GreatBlocksLieFarOutAndSmallOnesAgainstTheWall()
    {
        var of = Made(true);
        var some = Middling(of, out var great);
        float Out(CliffStone s) => HeapBlocks.Outward(of, s.at.x, s.at.z, HeapBlocks.Floor(of, s.at.x, s.at.z));
        var near = some.Where(s => Out(s) <= 0.25f).ToList();
        var far = some.Where(s => Out(s) >= 0.75f).ToList();
        TestContext.Out.WriteLine($"{great.Count} great, {some.Count} middling: {near.Count} by the wall of {near.Average(s => s.size):0.00} m, {far.Count} far out of {far.Average(s => s.size):0.00} m");
        Assert.That(great.Count, Is.GreaterThan(5));
        Assert.That(some.Count, Is.GreaterThan(5 * great.Count));
        Assert.That(far.Average(s => s.size), Is.GreaterThan(1.1f * near.Average(s => s.size)));
        Assert.That(great.Min(s => s.size), Is.GreaterThanOrEqualTo(HeapBlocks.GreatFrom));
        Assert.That(some.Max(s => s.size), Is.LessThan(HeapBlocks.GreatFrom));
    }

    [Test]
    public void EachLiesOnItsFlatSideSunkByAboutAThird()
    {
        var of = Made(true);
        int hung = 0, stood = 0, asked = 0;
        foreach (var s in Middling(of, out _))
        {
            asked++;
            var corners = CliffStones.Cut[s.shape].Corners().Select(s.Place).ToList();
            float low = corners.Min(c => c.y - HeapBlocks.Floor(of, c.x, c.z)), high = corners.Max(c => c.y - HeapBlocks.Floor(of, c.x, c.z)), sunk = -low / (high - low);
            if (sunk < 0.1f) hung++;
            if (Mathf.Abs(s.right.y) > 0.97f || Mathf.Abs(s.ahead.y) > 0.97f) stood++;
        }
        TestContext.Out.WriteLine($"{asked} blocks, {hung} hardly sunk, {stood} on end");
        Assert.That(asked, Is.GreaterThan(100));
        Assert.That(hung, Is.LessThan(asked / 50));
        Assert.That(stood, Is.Zero);
    }

    [Test]
    public void NoneLiesOnWhatAWayKeepsClearAndTheSeasAreRounded()
    {
        var of = Made(true);
        var some = Middling(of, out var great);
        Assert.That(some.Concat(great).Count(s => of.Spare(s.at.x, s.at.z).Holds(Mathf.Max(HeapBlocks.Floor(of, s.at.x, s.at.z), of.Drawn(s.at.x, s.at.z))) > 0.9f), Is.Zero);
        Assert.That(some.Where(s => HeapBlocks.Floor(of, s.at.x, s.at.z) < HeapBlocks.RoundUnder - 0.3f).All(s => s.shape >= CliffStones.RoundFrom));
        Assert.That(some.Where(s => HeapBlocks.Floor(of, s.at.x, s.at.z) > HeapBlocks.RoundUnder + 0.3f).All(s => s.shape < CliffStones.RoundFrom));
    }

    [Test]
    public void NoneShutsALedgeOrACleft()
    {
        var of = Made(true);
        var all = Middling(of, out var great).Concat(great).ToList();
        int asked = 0;
        foreach (var s in all)
        {
            float y = HeapBlocks.Floor(of, s.at.x, s.at.z), round = 0.8f * s.size + 0.7f;
            bool Wall(float dx, float dz) => of.TopAt(s.at.x + dx, s.at.z + dz, y + 2.4f) > y + 1.5f;
            if (Wall(round, 0f) && Wall(-round, 0f) || Wall(0f, round) && Wall(0f, -round)) asked++;
        }
        TestContext.Out.WriteLine($"{all.Count} blocks, {asked} between two walls");
        Assert.That(asked, Is.LessThanOrEqualTo(all.Count / 200));
    }

    [Test]
    public void TheValleysFileWithHeapsIsItsRockAsItIsMadeNow()
    {
        const string Again = "rock-heaps.bin is old: dotnet run --project core/Experiments/E1770 -c Release -- worn-rock unity/Assets/StreamingAssets/ValleyIsle -real-heaps";
        string folder = IsleFileGroundTests.Folder();
        var given = Given.GetValue(null);
        Given.SetValue(null, new[] { HeapsSwitch.Asked });
        try
        {
            var world = new IslandWorld();
            ValleyIsleDress.HandIn(world, folder, true, true, ValleyRock.Broken);
            var plan = world.Valley(1);
            int n = plan.GridPoints(out float step);
            var heights = new float[n * n];
            for (int k = 0; k < heights.Length; k++) heights[k] = plan.made.Shape(new Vector2(k % n * step - plan.half, k / n * step - plan.half), out _, out _, out _);
            var asked = WornValleyCliffs.For(plan, new(), new(), heights, n, step);
            var kept = WornRockKept.Read(Path.Combine(folder, WornRockKept.Now), heights, asked.kept.Count);
            Assert.That(kept, Is.Not.Null, Again);
            Assert.That(Path.GetFileName(asked.workedFile), Is.EqualTo(WornRockKept.WithHeaps));
            BrokenCliffs Rock(RockWorked from) => new(heights, n, step, plan.half, asked.seed, WallSets.Of(Path.Combine(folder, "../Cliffs"), asked.rock), asked.kept, default, asked.page, asked.wet, from, asked.leaves, closes: asked.closes, choked: asked.choked, aslant: asked.aslant);
            BrokenCliffs made = Rock(null), read = Rock(kept);
            RockMassesTests.StretchesAgree(made, "valley", 2, false);
            RockMassesTests.StretchesAgree(made, "valley", 4, true);
            made.LookAgain();
            var worked = made.Worked();
            Assert.That(read.hole, Is.EqualTo(made.hole), Again);
            Assert.That(kept.fell, Is.EqualTo(worked.fell), Again);
            Assert.That(kept.blocks, Is.EqualTo(worked.blocks), Again);
            for (int k = 0; k < heights.Length; k++)
                if (read.HeapAt(k) != made.HeapAt(k)) Assert.Fail(Again);
        }
        finally { Given.SetValue(null, given); }
    }

    [Test]
    public void TheSameToTheBitInAnyOrder()
    {
        BrokenCliffs a = Made(true), b = Made(true);
        var keys = CliffHeadland.Leaves(a, CliffKey.Near).Where((_, k) => k % 9 == 0).ToList();
        var first = keys.ToDictionary(k => k, k => CliffPiece.StonesOf(a, k));
        foreach (var key in Enumerable.Reverse(keys)) Assert.That(CliffPiece.StonesOf(b, key).Select(s => (s.at, s.up, s.size, s.shape)), Is.EqualTo(first[key].Select(s => (s.at, s.up, s.size, s.shape))));
    }
}
