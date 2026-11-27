using System.Collections.Generic;
using System.Diagnostics;
using NUnit.Framework;
using UnityEngine;

// The island maker's islands made off the asker's thread (I12): asked for, an island not yet made is given at once as its recipe's outline, and made by the source's workers, nearest the focus first; then the plan gives the coarse island (I14), and the whole made island within its reach of the focus. The asker's own cost is each stand-in's peak sampled on its recipe's shape (I16, about 1 ms each; T101: 220 ms for the 40 km ask, where the 100 ms held before I16 was for the outlines alone).
[Category("Long")]
[NonParallelizable, NUnit.Framework.Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class MadeIslandsBackgroundTests
{
    public const double AskedMs = 100.0, AStandInsPeakMs = 2.0;

    [TearDown]
    public void Stop() => MadeIslands.Stop();

    [Test]
    public void AnOutlineAtOnceThenTheMadeIsland()
    {
        var source = MadeIslands.Use(true);
        var city = new Vector2(-11471f, 18858f);
        IslandPlan.Focus = city;
        var near = new List<IslandPlan>();
        IslandPlan.Near(1, city, 3000f, near);
        var clock = Stopwatch.StartNew();
        var all = new List<IslandPlan>();
        IslandPlan.Near(1, city + new Vector2(30000f, 0f), 40000f, all);
        double askedMs = clock.Elapsed.TotalMilliseconds;
        int standIns = all.FindAll(p => p.outline).Count;
        var first = near.Find(p => (p.centre - city).magnitude < 1f);
        Assert.That(first, Is.Not.Null);
        Assert.That(first.outline, Is.True);
        Assert.That(first.made, Is.Null);
        Assert.That(askedMs, Is.LessThan(AskedMs + standIns * AStandInsPeakMs), $"asking for every island within 40 km makes none on the asker's thread, only {standIns} stand-ins, each with its peak sampled (I16)");
        int changes = IslandPlan.Changes;
        double coarseAt = -1;
        while (clock.Elapsed.TotalSeconds < 120)
        {
            IslandPlan.Near(1, city, 3000f, near);
            var now = near.Find(p => (p.centre - city).magnitude < 1f);
            if (now.coarse && coarseAt < 0)
            {
                coarseAt = clock.Elapsed.TotalSeconds;
                Assert.That(now.made, Is.Not.Null);
            }
            if (now.Detail == 2)
            {
                Assert.That(coarseAt, Is.GreaterThanOrEqualTo(0), "the coarse island before the whole one");
                Assert.That(now.made, Is.Not.Null);
                Assert.That(now.half, Is.EqualTo(1672f).Within(8f));
                Assert.That(IslandPlan.Changes, Is.GreaterThan(changes));
                Assert.That(source.Failed, Is.Null);
                TestContext.Out?.WriteLine($"asked in {askedMs:0} ms, coarse in {coarseAt:0.0} s, whole in {clock.Elapsed.TotalSeconds:0.0} s, {source.Made} made, {source.Waiting} waiting");
                return;
            }
            System.Threading.Thread.Sleep(100);
        }
        Assert.Fail($"the city not made in 120 s ({source.Made} made, {source.Waiting} waiting, failed: {source.Failed?.Message})");
    }
}
