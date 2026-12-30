// The lines of an ordinary island's streams (#1819), from which its brooks are looked for (IslandBrooks): its river works', and one that falls over a lip is two.
using NUnit.Framework;
using UnityEngine;

public sealed class StreamsOnOrdinaryIslandsTests
{
    [Test]
    public void AStreamThatFallsOverALipIsTwo()
    {
        var plan = new GorgePlan { falls = 1 };
        foreach (var (x, bed) in new[] { (0f, 30f), (20f, 29f), (21f, 10f), (60f, 9f) }) plan.river.Add(new RiverPoint { at = new Vector2(x, 0f), bed = bed, ground = bed + 1f, halfWidth = 2.5f, wall = 1f });
        var runs = StreamRuns.On(new[] { new RiverWork(plan) });
        Assert.AreEqual(2, runs.first.Length);
        Assert.AreEqual(20f, runs.x[runs.first[1] - 1]);
        Assert.AreEqual(21f, runs.x[runs.first[1]]);
        Assert.IsNull(StreamRuns.On(new RiverWork[0]));
    }
}
