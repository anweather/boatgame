// The sand the sea lays round a made island (experiment #1208, -sand-spits): asked of no city; the same seed lays the same spit; the pale water of an island with one points downwind far oftener than before; no landing, reef's gap, check or way is lost on the islands of 20 seeds; and what it adds to an island's making.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class SandSpitsTests
{
    const int Seeds = 20, EachSeed = 12;
    const float Pale = -3f;

    static List<(TrialIsland island, IslandShape off, IslandShape on)> some;

    static List<(TrialIsland island, IslandShape off, IslandShape on)> Some() => some ??= Enumerable.Range(1, Seeds)
        .SelectMany(seed => IslandTrialsAsked.Some(seed, EachSeed, true, false)).AsParallel().AsOrdered()
        .Select(i => (i, IslandMaker.Fitted(i.off, out _), IslandMaker.Fitted(i.on, out _))).ToList();

    [Test]
    public void OnNoCityIsAskedAndTheSameSeedLaysTheSameSand()
    {
        var first = IslandTrialsAsked.Of(1, true, false);
        var again = IslandTrialsAsked.Of(1, true, false);
        Assert.IsFalse(first.Any(i => i.grant == SiteGrant.City || i.on.Grown));
        CollectionAssert.AreEqual(first.Select(i => (i.placed.key, i.on.SandWind)), again.Select(i => (i.placed.key, i.on.SandWind)));
        foreach (var (a, b) in first.Zip(again).Take(8))
            Assert.AreEqual(IslandTrialsAsked.Digest(IslandMaker.Fitted(a.on, out _)), IslandTrialsAsked.Digest(IslandMaker.Fitted(b.on, out _)), a.on.Line());
    }

    [Test, Category("Long")]
    public void NoLandingGapOrCheckIsLostOnTwentySeeds()
    {
        int spits = 0, bars = 0, twins = 0, before = 0, after = 0, gaps = 0;
        var wrong = new List<string>();
        Parallel.ForEach(Some(), s =>
        {
            var (i, off, on) = s;
            string line = $"seed {i.seed} island {i.placed.key} {off.recipe.Line()}";
            var had = IslandCheck.Landings(off);
            var has = IslandCheck.Landings(on);
            bool gap = IslandTrials.GapIsAWayIn(off);
            lock (wrong)
            {
                if (on.recipe.seed != off.recipe.seed || on.recipe.Line() != off.recipe.Line()) wrong.Add(line + ": another island");
                if (on.sand == null && IslandTrialsAsked.Digest(on) != IslandTrialsAsked.Digest(off)) wrong.Add(line + ": no sand laid, but changed");
                if (!IslandTrials.KeepsEvery(had, has)) wrong.Add(line + ": a landing gone");
                if (gap && !IslandTrials.GapIsAWayIn(on)) wrong.Add(line + ": the reef's gap blocked");
                if (on.sand != null && !IslandCheck.Fit(on)) wrong.Add(line + ": fails its checks");
                if (off.recipe.form == Landform.Twins) twins++;
                if (on.sand?.spit != null) spits++;
                if (on.sand?.bar != null) bars++;
                if (gap) gaps++;
                before += had.Count;
                after += has.Count;
            }
        });
        TestContext.Out?.WriteLine($"{Some().Count} islands of seeds 1 to {Seeds}: {spits} with a spit, {bars} of {twins} twins with a bar, {Some().Count(s => s.on.sand == null)} left as they were; landings {before} before, {after} after; {gaps} reef gaps, each still a way in");
        Assert.IsEmpty(wrong);
        Assert.Greater(spits, Some().Count * 7 / 10, "most islands have a low shore downwind");
    }

    [Test, Category("Long")]
    public void ThePaleWaterPointsDownwind()
    {
        var with = Some().Where(s => s.on.sand?.spit != null).ToList();
        var off = with.AsParallel().AsOrdered().Select(s => OffDownwind(s.off, s.on.sand.wind)).ToList();
        var on = with.AsParallel().AsOrdered().Select(s => OffDownwind(s.on, s.on.sand.wind)).ToList();
        float Within(List<float> all) => all.Count(d => d <= 30f) / (float)all.Count;
        TestContext.Out?.WriteLine($"{with.Count} islands: the middle of their pale water {off.Average():0} degrees off downwind before and {on.Average():0} after, within 30 degrees on {Within(off):P0} before and {Within(on):P0} after");
        Assert.Greater(Within(on), 0.5f);
        Assert.Greater(Within(on), Within(off) * 2f);
    }

    static float OffDownwind(IslandShape shape, Vector2 wind)
    {
        float reach = shape.recipe.Reach, step = reach / 80f;
        var sum = Vector2.zero;
        for (float y = -reach; y <= reach; y += step)
            for (float x = -reach; x <= reach; x += step)
            {
                float h = shape.Height(new Vector2(x, y));
                if (h < 0f && h >= Pale) sum += new Vector2(x, y);
            }
        return Mathf.Abs(Mathf.DeltaAngle(IslandShape.Bearing(sum), IslandShape.Bearing(wind)));
    }

    [Test, Category("Long")]
    public void ItsSitesAndWaysAreStillLaid()
    {
        var wrong = new List<string>();
        int waysOff = 0, waysOn = 0;
        Parallel.ForEach(Some().Where((s, k) => k % 6 == 0 && s.on.sand != null), s =>
        {
            var off = IslandMaker.Fitted(s.island.off, out _);
            var on = IslandMaker.Fitted(s.island.on, out _);
            IslandMaker.Settle(off, s.island.grant);
            IslandMaker.Settle(on, s.island.grant);
            var was = IslandTrialsAsked.Ways(off);
            var now = IslandTrialsAsked.Ways(on);
            lock (wrong)
            {
                waysOff += was.ways;
                waysOn += now.ways;
                string line = $"seed {s.island.seed} island {s.island.placed.key}";
                if (!IslandCheck.Fit(on)) wrong.Add(line + ": fails its checks once settled");
                if (now.overGrade > now.allowed) wrong.Add(line + ": a way over its grade but where it climbs as steps");
                if (was.ways > 0 && now.ways == 0) wrong.Add(line + ": its ways gone");
            }
        });
        TestContext.Out?.WriteLine($"ways {waysOff} before, {waysOn} after");
        Assert.IsEmpty(wrong);
    }

    [Test, Category("Long")]
    public void WhatItAddsToAnIslandsMaking()
    {
        var islands = Some().Where(s => s.on.sand != null).Take(6).ToList();
        double Read(Func<(TrialIsland island, IslandShape off, IslandShape on), IslandShape> which) => IslandTrialsAsked.MillisecondsOf(() => { foreach (var s in islands) _ = new IslandDraft(which(s)); }) / islands.Count;
        double Made(Func<TrialIsland, IslandRecipe> which) => IslandTrialsAsked.MillisecondsOf(() => { foreach (var s in islands) IslandMaker.Settle(IslandMaker.Fitted(which(s.island), out _), s.island.grant); }) / islands.Count;
        Read(s => s.on);
        double readOff = Read(s => s.off), readOn = Read(s => s.on), madeOff = Made(i => i.off), madeOn = Made(i => i.on);
        TestContext.Out?.WriteLine($"an island's ground read once {readOff:0.0} ms before, {readOn:0.0} after ({readOn / readOff - 1:+0%;-0%}); fitted and settled {madeOff:0} ms before, {madeOn:0} after ({madeOn / madeOff - 1:+0%;-0%})");
        Assert.Less(readOn, readOff * 1.5, "the sand's own sums are a small part of the ground's");
    }
}
