// Where two islands' squares overlap (the grown home island's reaches the wreck cay's, C156), the lookups take the island whose ground is under the place, not whichever comes first; and the -home-grown flag.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class OverlappingIslandsTests
{
    const int Seed = 1;

    static (IslandPlan grown, IslandPlan wreck) Pair()
    {
        var world = new IslandWorld(new IslandOptions(homeGrown: true));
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
    public void TheFlagGrowsTheHomeAndForgetsTheOldShape()
    {
        Assert.IsTrue(HomeGrownSwitch.On(new[] { "game", "-home-grown" }));
        Assert.IsTrue(HomeGrownSwitch.On(new[] { "game", "-made-islands" }), "grown by default (C174)");
        Assert.IsFalse(HomeGrownSwitch.On(new[] { "game", "-home-today" }), "today's island only when asked");
        var world = new IslandWorld();
        var today = world.Home(Seed);
        Assert.IsTrue(world.GrowHome(true));
        var grown = world.Home(Seed);
        Assert.AreNotSame(today, grown);
        Assert.Greater(grown.half, today.half, "the grown island's square is the larger");
        Assert.IsFalse(world.GrowHome(true), "asked twice, nothing more changes");
    }

    [Test]
    public void WithoutTheFlagTheHomeAndCaySquaresDoNotOverlap()
    {
        var world = new IslandWorld();
        var home = world.Home(Seed);
        var wreck = world.Wreck(Seed);
        var d = home.centre - wreck.centre;
        Assert.IsTrue(Mathf.Abs(d.x) >= home.half + wreck.half || Mathf.Abs(d.y) >= home.half + wreck.half, "today's squares stand apart, so the first-found choice was never asked to choose");
    }
}
