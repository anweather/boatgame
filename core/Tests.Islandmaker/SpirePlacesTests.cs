// Where the islands of spires stand (brief 406): in every world tried the great one finds a free square near where it is asked, far out and out of home's sight as it is now, and just as well at a near place, so that moving it in is one line; clear of every island, of one another and of the Evening Door's quiet water; and the islands' plan is handed them as islands like any other.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SpirePlacesTests
{
    static (List<PlacedIsland> placed, WorldSites sites, List<Vector3> kept) World_(int seed)
    {
        var kept = new IslandWorld().HandMade(seed);
        var placed = IslandLayout.All(seed, kept);
        return (placed, WorldSites.Make(seed, placed), kept);
    }

    static void Clear(int seed, List<SpirePlace> all, List<PlacedIsland> placed)
    {
        foreach (var s in all)
        {
            float land = SpireNumbers.Of(s.size).Reach(SpireNumbers.Of(s.size).highest);
            foreach (var p in placed) Assert.Greater(World.Distance(s.centre, p.centre), land + p.recipe.LandReach + 300f, $"world {seed}, {s.size}");
            foreach (var o in all.Where(o => o.centre != s.centre)) Assert.GreaterOrEqual(World.Distance(s.centre, o.centre), SpirePlaces.Apart - 1f);
            Assert.Greater(EveningDoorPlace.Off(s.centre), EveningDoorPlace.Quiet);
        }
    }

    [Test]
    public void EveryWorldHasItsGreatOneFarOutAndSomeOfTheRest([Values(1, 2, 3, 4, 5, 6)] int seed)
    {
        var (placed, sites, kept) = World_(seed);
        var all = SpirePlaces.Of(seed, placed, sites, kept);
        CollectionAssert.AreEqual(all, SpirePlaces.Of(seed, placed, sites, kept));
        var great = all.Single(s => s.size == SpireSize.Great);
        Assert.Greater(World.Distance(great.centre, World.HomeCentre), 90000f);
        Assert.GreaterOrEqual(all.Count(s => s.size == SpireSize.Middle), 2);
        Assert.GreaterOrEqual(all.Count(s => s.size == SpireSize.Small), 4);
        foreach (var s in all.Where(s => s.size != SpireSize.Great)) Assert.Greater(World.Distance(s.centre, World.HomeCentre), 15000f, "in the first evening's waters");
        Clear(seed, all, placed);
    }

    [Test]
    public void ItCanBeMovedNearHomeByOneLine([Values(1, 2, 3)] int seed, [Values(30f, 60f)] float km)
    {
        var (placed, sites, kept) = World_(seed);
        var asked = new SpireAsked(SpireSize.Great, 254f, km);
        var great = SpirePlaces.Of(seed, placed, sites, kept, asked)[0];
        Assert.AreEqual(SpireSize.Great, great.size);
        Assert.Less(World.Distance(great.centre, asked.At), 30000f);
        Clear(seed, new List<SpirePlace> { great }, placed);
    }

    [Test]
    public void TheIslandsPlanHoldsThemWithTheirRock()
    {
        var world = new IslandWorld();
        var isles = new SpireIslesHanded(world);
        try
        {
            isles.HandIn();
            var small = isles.Nearest(1, SpireSize.Small, World.HomeCentre);
            var near = new List<IslandPlan>();
            world.NearInWorld(1, small.place.centre, 500f, near);
            var plan = near.Single(p => ReferenceEquals(p.made, small.Ground));
            Assert.AreEqual(small.Shape.half, plan.half);
            Assert.IsNotNull(RockHanded.Of(plan));
            Assert.Greater(plan.Shape(plan.centre + small.Shape.middle * 0.5f, out _, out _, out _), 5f);
            Assert.IsNull(RockHanded.Of(world.Wreck(1)));
        }
        finally
        {
            RockHanded.Beside(null);
        }
    }
}
