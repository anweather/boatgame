// A made high island with one flank slid into the sea (experiment #1300, -slid-flank): the rule picks a few high domes and ridges and no city; the same seed slides the same flank; past the cut is sea and behind it a wall, the rest of the island its own ground bit for bit; on 20 seeds every island it slides passes its checks and keeps a landing off the scar, and its reef's gap; its ways are still laid; and what it adds to an island's making.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class SlidFlankTests
{
    const int Seeds = 20, EachSeed = 8;

    static List<(TrialIsland island, IslandShape off, IslandShape on)> some;

    static List<(TrialIsland island, IslandShape off, IslandShape on)> Some() => some ??= Enumerable.Range(1, Seeds)
        .SelectMany(seed => IslandTrialsAsked.Some(seed, EachSeed, false, true)).AsParallel().AsOrdered()
        .Select(i => (i, IslandMaker.Fitted(i.off, out _), IslandMaker.Fitted(i.on, out _))).ToList();

    [Test]
    public void TheRulePicksAFewHighIslandsAndTheSameSeedSlidesTheSameFlank()
    {
        var first = IslandTrialsAsked.Of(1, false, true);
        var again = IslandTrialsAsked.Of(1, false, true);
        TestContext.Out?.WriteLine($"seed 1: {first.Count} islands asked");
        Assert.That(first.Count, Is.InRange(5, 60));
        Assert.IsFalse(first.Any(i => i.grant == SiteGrant.City || i.on.Grown || i.on.peak < SlidFlank.LeastPeak));
        CollectionAssert.AreEqual(first.Select(i => i.placed.key), again.Select(i => i.placed.key));
        foreach (var (a, b) in first.Zip(again).Take(6))
            Assert.AreEqual(IslandTrialsAsked.Digest(IslandMaker.Fitted(a.on, out _)), IslandTrialsAsked.Digest(IslandMaker.Fitted(b.on, out _)), a.on.Line());
    }

    [Test]
    public void PastTheCutIsSeaAndBehindItAWallAndTheRestIsAsItWas()
    {
        foreach (var i in IslandTrialsAsked.Of(1, false, true).Take(8))
        {
            var off = IslandMaker.Fitted(i.off, out _);
            var on = IslandMaker.Fitted(i.on, out _);
            if (on.slide == null) continue;
            float reach = off.recipe.Reach, step = reach / 100f, wall = 0f;
            int land = 0, lost = 0;
            for (float y = -reach; y <= reach; y += step)
                for (float x = -reach; x <= reach; x += step)
                {
                    var p = new Vector2(x, y);
                    float was = off.Natural(p), now = on.Natural(p), behind = on.slide.Behind(p);
                    Assert.LessOrEqual(now, was, "a slide only takes ground away");
                    if (was > 0f) land++;
                    if (was > 0f && now <= 0f) lost++;
                    if (behind < 0f) Assert.Less(now, 0f, "past the cut is sea");
                    else if (SlidFlank.Profile(behind) > was && behind > 60f) Assert.AreEqual(BitConverter.SingleToInt32Bits(was), BitConverter.SingleToInt32Bits(now), "behind the wall the ground is its own");
                    if (behind >= 0f && behind < SlidFlank.CutZone && now < was) wall = Mathf.Max(wall, now);
                }
            TestContext.Out?.WriteLine($"{off.recipe.Line()}: the wall {wall:0} m high, {100f * lost / land:0}% of the land gone, the slide toward {on.slide.bearing:0}");
            Assert.Greater(wall, off.recipe.peak * 0.4f, off.recipe.Line());
            Assert.That(lost / (float)land, Is.InRange(0.1f, 0.5f), off.recipe.Line());
        }
    }

    [Test, Category("Long")]
    public void EverySlidIslandOfTwentySeedsPassesItsChecksAndKeepsALandingOffTheScar()
    {
        int slid = 0, before = 0, after = 0, gentle = 0;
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
                if (on.slide == null)
                {
                    if (IslandTrialsAsked.Digest(on) != IslandTrialsAsked.Digest(off)) wrong.Add(line + ": not slid, but changed");
                    return;
                }
                slid++;
                before += had.Count;
                after += has.Count;
                int off_ = has.Count(l => !on.slide.InTheScar(l.shore));
                gentle += off_;
                if (off_ == 0) wrong.Add(line + ": no landing off the scar");
                if (!IslandCheck.Fit(on)) wrong.Add(line + ": fails its checks");
                if (gap && !IslandTrials.GapIsAWayIn(on)) wrong.Add(line + ": the reef's gap blocked");
            }
        });
        TestContext.Out?.WriteLine($"{Some().Count} islands of seeds 1 to {Seeds}: {slid} slid, the rest left as they were; landings {before} before, {after} after, {gentle} of them off the scar");
        Assert.IsEmpty(wrong);
        Assert.Greater(slid, Some().Count * 8 / 10);
    }

    [Test, Category("Long")]
    public void ItsSitesAndWaysAreStillLaid()
    {
        var wrong = new List<string>();
        int waysOff = 0, waysOn = 0;
        Parallel.ForEach(Some().Where((s, k) => k % 4 == 0 && s.on.slide != null), s =>
        {
            var off = IslandMaker.Fitted(s.island.off, out _);
            var on = IslandMaker.Fitted(s.island.on, out _);
            IslandMaker.Settle(off, s.island.grant);
            var sites = IslandMaker.Settle(on, s.island.grant);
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
                if (sites.sites.Any(x => on.slide.Gone(x.at) && x.type.need != SiteNeed.Shallows)) wrong.Add(line + ": a site for land where the flank is gone");
            }
        });
        TestContext.Out?.WriteLine($"ways {waysOff} before, {waysOn} after");
        Assert.IsEmpty(wrong);
    }

    [Test, Category("Long")]
    public void WhatItAddsToAnIslandsMaking()
    {
        var islands = Some().Where(s => s.on.slide != null).Take(6).ToList();
        double Read(Func<(TrialIsland island, IslandShape off, IslandShape on), IslandShape> which) => IslandTrialsAsked.MillisecondsOf(() => { foreach (var s in islands) _ = new IslandDraft(which(s)); }) / islands.Count;
        double Made(Func<TrialIsland, IslandRecipe> which) => IslandTrialsAsked.MillisecondsOf(() => { foreach (var s in islands) IslandMaker.Settle(IslandMaker.Fitted(which(s.island), out _), s.island.grant); }) / islands.Count;
        Read(s => s.on);
        double readOff = Read(s => s.off), readOn = Read(s => s.on), madeOff = Made(i => i.off), madeOn = Made(i => i.on);
        TestContext.Out?.WriteLine($"an island's ground read once {readOff:0.0} ms before, {readOn:0.0} after ({readOn / readOff - 1:+0%;-0%}); fitted and settled {madeOff:0} ms before, {madeOn:0} after ({madeOn / madeOff - 1:+0%;-0%})");
        Assert.Less(readOn, readOff * 1.5, "the slide's own sums are a small part of the ground's");
    }
}
