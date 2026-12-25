// Where two islands' squares overlap (the grown home island's reaches the wreck cay's, C156), the lookups take the island whose ground is under the place, not whichever comes first.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class OverlappingIslandsTests
{
    const int Seed = 1;

    static (IslandPlan grown, IslandPlan wreck) Pair()
    {
        var world = new IslandWorld();
        return (world.Home(Seed), world.Wreck(Seed));
    }

    [Test]
    public void InTheOverlapTheHigherGroundIsChosenWhicheverComesFirst()
    {
        var (grown, wreck) = Pair();
        int both = 0, cays = 0;
        for (float y = -wreck.half + 2f; y < wreck.half; y += 4f)
            for (float x = -wreck.half + 2f; x < wreck.half; x += 4f)
            {
                var at = wreck.centre + new Vector2(x, y);
                if (!grown.Covers(at)) continue;
                both++;
                float higher = Mathf.Max(grown.Height(at), wreck.Height(at));
                Assert.AreEqual(higher, IslandPlan.GroundUnder(new[] { grown, wreck }, p => p, at).Height(at), 1e-4f, $"at {at}, the grown island first");
                Assert.AreEqual(higher, IslandPlan.GroundUnder(new[] { wreck, grown }, p => p, at).Height(at), 1e-4f, $"at {at}, the cay first");
                if (wreck.Height(at) > grown.Height(at) + 0.5f) cays++;
            }
        Assert.Greater(both, 100, "the grown island's square reaches the cay's");
        Assert.Greater(cays, 0, $"{cays} of {both}: somewhere in the overlap the cay's seabed stands above the grown island's floor, and is taken");
    }

    [Test]
    public void OnTheCayItselfTheCayIsChosenWhicheverComesFirst()
    {
        var (grown, wreck) = Pair();
        Assert.Greater(wreck.Height(wreck.centre), 0f);
        Assert.AreSame(wreck, IslandPlan.GroundUnder(new[] { grown, wreck }, p => p, wreck.centre));
        Assert.AreSame(wreck, IslandPlan.GroundUnder(new[] { wreck, grown }, p => p, wreck.centre));
    }

    [Test]
    public void APlaceInOneSquareTakesThatIslandAndOutsideAllNone()
    {
        var (grown, wreck) = Pair();
        Assert.AreSame(grown, IslandPlan.GroundUnder(new[] { wreck, grown }, p => p, grown.DockHead));
        Assert.IsNull(IslandPlan.GroundUnder(new[] { wreck, grown }, p => p, grown.centre + new Vector2(grown.half * 3f, 0f)));
    }

    [Test]
    public void TheIslandsThatStandAreAskedTheSameAndNothingIsLeftBehind()
    {
        var (grown, wreck) = Pair();
        var standing = new Dictionary<long, IslandPlan> { [1] = grown, [2] = wreck };
        System.Func<IslandPlan, IslandPlan> itself = p => p;
        var places = new[] { grown.centre, grown.DockHead, wreck.centre, wreck.centre - new Vector2(wreck.half * 0.6f, 0f), grown.centre + new Vector2(grown.half * 3f, 0f) };
        foreach (var at in places) Assert.AreSame(IslandPlan.GroundUnder(new[] { grown, wreck }, itself, at), IslandPlan.GroundUnder(standing.Values, itself, at), $"at {at}");
        long before = System.GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1000; i++) IslandPlan.GroundUnder(standing.Values, itself, places[4]);
        Assert.Less(System.GC.GetAllocatedBytesForCurrentThread() - before, 1000, "the ground is asked hundreds of times a frame: it makes no garbage");
    }
}
