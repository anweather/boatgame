using System;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

// What the chunks of broken cliffs are made with is used anew for the next one (SkinBench): a chunk made after others on a thread is the same to the bit as one made first on a thread of its own, and a chunk throws away little more than it hands over, so that the finer rock coming in at a start gives the collector little to sweep.
public sealed class SkinBenchTests
{
    static (Vector3[] at, int[] tris, StoneFace[] faces) Alone(BrokenCliffs of, CliffKey key)
    {
        (Vector3[], int[], StoneFace[]) made = default;
        var thread = new Thread(() => made = CliffPiece.Skin(of, key, out _));
        thread.Start();
        thread.Join();
        return made;
    }

    [TestCase(false), TestCase(true)]
    public void AChunkAfterOthersIsTheSameAsOneMadeFirst(bool worn)
    {
        var of = CliffHeadland.Made(worn: worn);
        foreach (int level in new[] { CliffKey.Feet, CliffKey.Near })
            foreach (var key in CliffHeadland.Leaves(of, level).Where((_, k) => level < CliffKey.Near || k % 3 == 0))
            {
                var (at, tris, faces) = CliffPiece.Skin(of, key, out _);
                var alone = Alone(of, key);
                Assert.That(at, Is.EqualTo(alone.at), $"{key.level} {key.x} {key.y} {key.z}");
                Assert.That(tris, Is.EqualTo(alone.tris));
                Assert.That(faces, Is.EqualTo(alone.faces));
            }
    }

    [Test]
    public void AChunkThrowsAwayLittleMoreThanItHandsOver()
    {
        var of = CliffHeadland.Made();
        var keys = CliffHeadland.Leaves(of, CliffKey.Near).Where((_, k) => k % 3 == 0).ToList();
        foreach (var key in keys) CliffPiece.Skin(of, key, out _);
        long handed = 0, from = GC.GetAllocatedBytesForCurrentThread();
        foreach (var key in keys)
        {
            var (at, tris, faces) = CliffPiece.Skin(of, key, out _);
            handed += at.Length * 12L + tris.Length * 4L + faces.Length * 12L;
        }
        long asked = GC.GetAllocatedBytesForCurrentThread() - from;
        TestContext.Out.WriteLine($"{keys.Count} chunks: {asked / 1024} KB asked for, {handed / 1024} KB handed over");
        Assert.That(asked, Is.LessThan(handed * 4));
    }
}
