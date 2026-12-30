using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

// The island maker's islands made off the asker's thread (I12): asked for, an island not yet made is given at once as its recipe's outline, and made by the source's workers, nearest the focus first; then the plan gives the coarse island (I14), and the whole made island within its reach of the focus. The asker's own work is counted, not timed (T125, as ForestTreeTests counts the placing's): no island made on its thread, only the stand-ins handed out, each its peak sampled on its recipe's shape at OutlineSamples squared points (I16); the made island comes after its outline. The wait for it is counted too (T109): the city is whole within MostJobs jobs begun on the worker, however long a busy machine takes over them; HungSeconds only ends a worker that has stopped, inside the ten quiet minutes the Editor's runner gives a class.
[Category("Long")]
[NonParallelizable, NUnit.Framework.Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class MadeIslandsBackgroundTests
{
    static readonly ManualResetEventSlim outlinesSeen = new(false);
    const double HungSeconds = 540;
    const int CityJobs = 2, MostJobs = MadeIslands.Workers + CityJobs;

    [TearDown]
    public void Stop()
    {
        outlinesSeen.Set();
        MadeIslands.Making = null;
        MadeIslands.Stop();
    }

    [Test]
    public void AnOutlineAtOnceThenTheMadeIsland()
    {
        outlinesSeen.Reset();
        int asker = Thread.CurrentThread.ManagedThreadId;
        int madeHere = 0, begunBeforeSeen = 0;
        var begun = new ConcurrentQueue<int>();
        MadeIslands.Making = key =>
        {
            begun.Enqueue(key);
            if (Thread.CurrentThread.ManagedThreadId == asker) Interlocked.Increment(ref madeHere);
            if (!outlinesSeen.IsSet) Interlocked.Increment(ref begunBeforeSeen);
            outlinesSeen.Wait(System.TimeSpan.FromSeconds(120));
        };
        var source = MadeIslands.Use(true);
        var city = new Vector2(-11471f, 18858f);
        IslandPlan.Focus = city;
        var near = new List<IslandPlan>();
        IslandPlan.Near(1, city, 3000f, near);
        var all = new List<IslandPlan>();
        IslandPlan.Near(1, city + new Vector2(30000f, 0f), 40000f, all);
        var handMade = new[] { IslandPlan.Home(1).seed, IslandPlan.Wreck(1).seed, IslandPlan.Forest(1).seed, IslandPlan.Valley(1)?.seed ?? IslandPlan.Home(1).seed };
        var sourced = all.FindAll(p => System.Array.IndexOf(handMade, p.seed) < 0);
        int standIns = sourced.FindAll(p => p.outline).Count;
        var first = near.Find(p => (p.centre - city).magnitude < 1f);
        Assert.That(first, Is.Not.Null);
        Assert.That(first.outline, Is.True, "the city handed out as its outline at once");
        Assert.That(first.made, Is.Null);
        Assert.That(madeHere, Is.EqualTo(0), "asking for every island within 40 km makes none on the asker's thread");
        Assert.That(standIns, Is.EqualTo(sourced.Count).And.GreaterThan(0), "every made island asked for a stand-in, none made by the ask");
        Assert.That((source.Made, source.Coarsened), Is.EqualTo((0, 0)), "nothing made before the outlines were handed out");
        Assert.That(begunBeforeSeen, Is.LessThanOrEqualTo(MadeIslands.Workers + MadeIslands.Helpers), "at most a worker's first island begun, and its helper's, and held");
        long samples = (long)standIns * MadeIslands.OutlineSamples * MadeIslands.OutlineSamples;
        outlinesSeen.Set();
        var clock = Stopwatch.StartNew();
        int changes = IslandPlan.Changes;
        double coarseAt = -1;
        int CityBegun() => begun.Take(MostJobs).Count(key => (source.CentreOf(1, key) - city).magnitude < 1f);
        while (clock.Elapsed.TotalSeconds < HungSeconds)
        {
            if (begun.Count >= MostJobs) Assert.That(CityBegun(), Is.EqualTo(CityJobs), $"the city nearest the focus made coarse and whole within the worker's first {MostJobs} jobs");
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
                Assert.That(now.half, Is.EqualTo(2248f).Within(8f));
                Assert.That(IslandPlan.Changes, Is.GreaterThan(changes));
                Assert.That(source.Failed, Is.Null);
                Assert.That(madeHere, Is.EqualTo(0), "every island made on the island maker's worker");
                TestContext.Out?.WriteLine($"asked {all.Count} islands: {standIns} stand-ins (and {all.Count - sourced.Count} hand-made), {samples} peak samples, none made on the asker's thread; coarse in {coarseAt:0.0} s, whole in {clock.Elapsed.TotalSeconds:0.0} s, {source.Made} made, {source.Waiting} waiting, {begun.Count} jobs begun");
                return;
            }
            System.Threading.Thread.Sleep(100);
        }
        Assert.Fail($"the island maker's worker hung: the city not made in {HungSeconds:0} s ({begun.Count} jobs begun, {source.Made} made, {source.Waiting} waiting, failed: {source.Failed?.Message})");
    }
}
