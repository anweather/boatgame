using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Which chunks of broken cliff are drawn and solid as an eye goes round them (#1660): every place drawn once and solid once in every frame, one piece of work a frame, fine near the eye and coarse far off, and what was made given back. CliffHeadland is the made-up round headland with one cliff all round it that the tests of the broken cliffs in play share.
public sealed class CliffStreamTests
{
    BrokenCliffs of;
    List<CliffKey> finest, near;

    [OneTimeSetUp]
    public void Headland()
    {
        of = CliffHeadland.Made();
        finest = CliffHeadland.Leaves(of, CliffKey.Finest);
        near = CliffHeadland.Leaves(of, CliffKey.Near);
    }

    static Vector3 At(float around, float out_, float up) => new(Mathf.Cos(around) * out_, up, Mathf.Sin(around) * out_);

    void Whole(CliffStream s, string when)
    {
        foreach (var leaf in finest)
        {
            int shown = 0;
            for (var k = leaf; ; k = k.Coarser)
            {
                if (s.Shown(k)) shown++;
                if (k.level == 0) break;
            }
            if (shown != 1) Assert.Fail($"{when}: {leaf} is drawn {shown} times");
        }
        foreach (var leaf in near)
            if (s.Stood(leaf) == s.Stood(leaf.Coarser)) Assert.Fail($"{when}: {leaf} is solid {(s.Stood(leaf) ? "twice" : "nowhere")}");
    }

    [Test]
    public void EveryChunkLiesInOneOfTheNextCoarser()
    {
        var s = CliffHeadland.Stream(of);
        for (int level = 1; level < CliffKey.Levels; level++)
            foreach (var key in CliffHeadland.Leaves(of, level)) Assert.That(s.Listed(key.Coarser), $"{key} has no coarser chunk");
    }

    [Test]
    public void TheBlockStoodOnStaysAsItIsTillItIsLetGo()
    {
        var s = CliffHeadland.Stream(of);
        List<CliffKey> on = new(), off = new();
        var eye = At(0.4f, 50f, 20f);
        var held = s.Feet.OrderBy(k => k.Away(eye)).First();
        void Frames(int many, CliffKey? waits)
        {
            for (int k = 0; k < many; k++)
            {
                s.Waits(waits);
                s.Look(eye);
                while (s.Asks(out var key)) s.Made(key, false);
                var job = s.Next();
                if (job.work == CliffWork.Nothing) continue;
                s.Did(job, on, off);
                if (job.work == CliffWork.Lay) s.Baked(job.key);
            }
        }
        Frames(4000, held);
        Whole(s, "waiting");
        Assert.That(s.Stood(held) && s.Shown(held), "solid and drawn as it was");
        Assert.That(s.chunks.Under(held).All(s.IsLaid), "what comes after it is ready");
        Assert.That(near.Any(s.Stood), "the blocks beside it have gone over");
        Frames(4000, null);
        Whole(s, "let go");
        Assert.That(!s.Stood(held) && !s.Shown(held));
    }

    [Test]
    public void EveryPlaceIsDrawnOnceAndSolidOnceInEveryFrame()
    {
        var s = CliffHeadland.Stream(of);
        List<CliffKey> on = new(), off = new();
        Queue<(int ready, CliffKey key)> making = new(), baking = new();
        var work = new Dictionary<CliffWork, int>();
        int frame = 0, most = 0, looked = 0;
        void Frame(Vector3 eye)
        {
            s.Look(eye);
            looked = Mathf.Max(looked, s.Looked);
            while (s.Asks(out var key)) making.Enqueue((frame + 3 + (key.x & 3), key));
            Assert.That(making.Count, Is.LessThanOrEqualTo(CliffStream.MostMaking));
            var job = s.Next();
            if (job.work != CliffWork.Nothing) s.Did(job, on, off);
            if (job.work == CliffWork.Lay) baking.Enqueue((frame + 2, job.key));
            while (baking.Count > 0 && baking.Peek().ready <= frame) s.Baked(baking.Dequeue().key);
            work[job.work] = work.GetValueOrDefault(job.work) + 1;
            while (making.Count > 0 && making.Peek().ready <= frame) s.Made(making.Dequeue().key, (frame & 7) == 0);
            most = Mathf.Max(most, s.Held);
            if (frame % 5 == 0) Whole(s, $"frame {frame}");
            frame++;
        }
        for (int k = 0; k < 400; k++) Frame(At(0f, 700f - 1.6f * k, 3f));
        for (int k = 0; k < 900; k++) Frame(At(k * 0.004f, 62f, 3f));
        for (int k = 0; k < 60; k++) Frame(At(3f, 45f, 60f));
        for (int k = 0; k < 60; k++) Frame(At(1f, 2000f, 60f));
        for (int k = 0; k < 200; k++) Frame(At(5f, 60f, 3f));
        for (int k = 0; k < 900; k++) Frame(At(5f, 60f + 3f * k, 3f));
        TestContext.Out.WriteLine($"{frame} frames: {string.Join(", ", work.Select(w => $"{w.Key} {w.Value}"))}; at most {most} chunks held of {s.Coarsest.Count + s.Feet.Count} always there; at most {looked} looked at a frame");
        Assert.That(work[CliffWork.LetGo], Is.GreaterThan(50));
        Assert.That(s.Held, Is.EqualTo(s.Coarsest.Count + s.Feet.Count), "all given back");
        Assert.That(work[CliffWork.Nothing], Is.GreaterThan(frame / 3), "it keeps up with a walker");
    }

    [Test]
    public void WhatIsPassedByIsWhatWouldHaveAskedForNothing()
    {
        var streams = new[] { CliffHeadland.Stream(of), CliffHeadland.Stream(of) };
        var nowhere = new CliffKey(0, 9999, 9999, 9999);
        List<CliffKey> on = new(), off = new();
        var making = new Queue<(int ready, CliffKey key)>();
        var baking = new Queue<(int ready, CliffKey key)>();
        int passed = 0, still = 0;
        for (int frame = 0; frame < 3000; frame++)
        {
            int moved = frame % 500 < 300 ? frame : frame / 500 * 500 + 300;
            var eye = At(moved * 0.003f, 75f + 40f * Mathf.Sin(moved * 0.01f), 3f + (frame % 500 > 400 ? 0.002f * Mathf.Sin(frame) : 0f));
            streams[1].Baked(nowhere);
            foreach (var s in streams) s.Look(eye);
            if (streams[0].Looked == 0) passed++;
            if (frame % 500 >= 300) still++;
            while (true)
            {
                bool asks = streams[0].Asks(out var key), other = streams[1].Asks(out var otherKey);
                Assert.That((asks, key), Is.EqualTo((other, otherKey)), $"frame {frame}");
                if (!asks) break;
                making.Enqueue((frame + 3, key));
            }
            var job = streams[0].Next();
            var next = streams[1].Next();
            Assert.That((job.work, job.key, streams[0].Busy), Is.EqualTo((next.work, next.key, streams[1].Busy)), $"frame {frame}");
            foreach (var s in streams)
                if (job.work != CliffWork.Nothing) s.Did(job, on, off);
            if (job.work == CliffWork.Lay) baking.Enqueue((frame + 2, job.key));
            for (; baking.Count > 0 && baking.Peek().ready <= frame; baking.Dequeue())
                foreach (var s in streams) s.Baked(baking.Peek().key);
            for (; making.Count > 0 && making.Peek().ready <= frame; making.Dequeue())
                foreach (var s in streams) s.Made(making.Peek().key, (frame & 7) == 0);
        }
        TestContext.Out.WriteLine($"{passed} of 3000 frames passed by, {still} of them stood still");
        Assert.That(passed, Is.GreaterThan(still / 2));
    }

    [Test]
    public void FineByTheEyeAndSolidAtOneMetreWithinForty()
    {
        var s = CliffHeadland.Stream(of);
        var eye = At(0.7f, 58f, 3f);
        Assert.That(CliffHeadland.Settle(s, eye), Is.GreaterThan(0));
        foreach (var key in finest)
            if (key.Away(eye) < CliffChunks.DrawnWithin[CliffKey.Finest]) Assert.That(s.Shown(key), $"{key} is not drawn fine");
        foreach (var key in near)
            if (key.Away(eye) < CliffStream.SolidWithin) Assert.That(s.Stood(key), $"{key} is not solid");
        foreach (var key in s.Holding.Where(k => k.level == CliffKey.Finest)) Assert.That(key.Coarser.Away(eye), Is.LessThan(CliffChunks.DrawnTill[CliffKey.Finest]));
    }

    [Test]
    public void FineByTheEyeWhileTheFarRockIsStillComingIn()
    {
        var eye = At(0.7f, 58f, 3f);
        int FramesTillFine(bool waitsForAll)
        {
            var s = new CliffStream(of);
            foreach (var key in s.Coarsest) s.Standing(key);
            var coming = new Queue<CliffKey>(waitsForAll ? s.Feet : s.Feet.OrderBy(k => k.Away(eye)));
            List<CliffKey> on = new(), off = new();
            var wanted = finest.Where(k => k.Away(eye) < CliffChunks.DrawnWithin[CliffKey.Finest]).ToList();
            Assert.That(wanted, Is.Not.Empty);
            int frame = 0;
            for (; !wanted.All(s.Shown); frame++)
            {
                Assert.That(frame, Is.LessThan(5000));
                var job = default(CliffJob);
                if (!waitsForAll || coming.Count == 0)
                {
                    s.Look(eye);
                    while (s.Asks(out var key))
                    {
                        Assert.That(s.Kept(key.level), Is.False, $"{key} is made twice");
                        s.Made(key, false);
                    }
                    job = s.Next();
                }
                if (job.work != CliffWork.Nothing) s.Did(job, on, off);
                else if (coming.Count > 0) s.Standing(coming.Dequeue());
                if (job.work == CliffWork.Lay) s.Baked(job.key);
                foreach (var leaf in finest)
                {
                    int shown = 0;
                    for (var k = leaf; ; k = k.Coarser)
                    {
                        if (s.Shown(k)) shown++;
                        if (k.level == 0) break;
                    }
                    if (shown != 1) Assert.Fail($"frame {frame}: {leaf} is drawn {shown} times");
                }
                foreach (var leaf in near)
                    if (s.Stood(leaf) && s.Stood(leaf.Coarser)) Assert.Fail($"frame {frame}: {leaf} is solid twice");
            }
            return frame;
        }
        int waits = FramesTillFine(true), now = FramesTillFine(false);
        TestContext.Out.WriteLine($"fine by the eye after {now} frames, {waits} when all the 2 m rock had to be in first");
        Assert.That(now, Is.LessThan(waits));
    }

    [Test]
    public void AnEyeThatStandsStillAsksForNothingMoreAndASwayingOneSwapsNothing()
    {
        var s = CliffHeadland.Stream(of);
        CliffHeadland.Settle(s, At(0.7f, 58f, 3f));
        for (int k = 0; k < 40; k++)
        {
            s.Look(At(0.7f + 0.02f * Mathf.Sin(k), 58f + 2f * Mathf.Cos(k), 3f));
            Assert.That(s.Next().work, Is.Not.EqualTo(CliffWork.LetGo));
        }
    }
}

public static class CliffHeadland
{
    public const int N = 101;
    public const float Step = 2f, Half = 100f;

    public static string Folder
    {
        get
        {
            var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity/Assets/StreamingAssets"))) at = at.Parent;
            return Path.Combine(at.FullName, "unity/Assets/StreamingAssets", WallSets.FolderName);
        }
    }

    public static BrokenCliffs Made(string rock = "basalt", float tall = 38f, float wide = 9f, int seed = 7, bool worn = false, bool feet = false)
    {
        var h = new float[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                float x = i * Step - Half, z = j * Step - Half, inland = 60f + 6f * BrokenCliffs.Noise(x / 30f, z / 30f, 2 + seed) - Mathf.Sqrt(x * x + z * z);
                h[j * N + i] = inland < 0f ? Mathf.Max(-12f, inland * 0.12f) : 0.5f + tall * Mathf.Clamp01((inland - 6f) / wide) + 0.04f * inland;
            }
        return new BrokenCliffs(h, N, Step, Half, seed, WallSets.Of(Folder, rock), shut: worn, feet: feet);
    }

    public static CliffStream Stream(BrokenCliffs of)
    {
        var stream = new CliffStream(of);
        foreach (var key in stream.Coarsest) stream.Standing(key);
        foreach (var key in stream.Feet) stream.Standing(key);
        return stream;
    }

    public static List<CliffKey> Leaves(BrokenCliffs of, int level)
    {
        var all = new List<CliffKey>();
        foreach (var (x, y, z) in BrokenSkin.Chunks(of, CliffKey.CellOf(level))) all.Add(new CliffKey(level, x, y, z));
        return all;
    }

    public static int Settle(CliffStream stream, Vector3 eye, int most = 4000)
    {
        List<CliffKey> on = new(), off = new();
        for (int frame = 0; frame < most; frame++)
        {
            stream.Look(eye);
            bool asked = false;
            while (stream.Asks(out var key))
            {
                stream.Made(key, false);
                asked = true;
            }
            var job = stream.Next();
            if (job.work == CliffWork.Nothing && !asked) return frame;
            stream.Did(job, on, off);
            if (job.work == CliffWork.Lay) stream.Baked(job.key);
        }
        return -1;
    }
}
