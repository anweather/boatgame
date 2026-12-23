// Where the near isle stands (#1571, D61): one bearing and distance from home's middle in every world, 250 m or more clear of every other island (home as it is grown, the hand-made ones, the plan's own squares, the island maker's with the great cities' grown land) over seeds 1 to 20 here and 1 to 60 long, no island dropped or moved by it, off the lane to the first city, a reach out and back in the home waters' wind, its beach out of that wind, within a raft's reach; and handed in as the valley isle is, its village's ground kept in the plan's own heights.
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class NearIslePlaceTests
{
    static List<Vector3> WithoutIt(IslandWorld world, int seed)
    {
        var avoid = world.HandMade(seed);
        avoid.RemoveAll(a => new Vector2(a.x, a.y) == IslandPlan.NearIsleCentre);
        return avoid;
    }

    static (float clear, string by, float lane, string moved) Look(int seed)
    {
        var world = new IslandWorld(new IslandOptions(homeGrown: true));
        var at = IslandPlan.NearIsleCentre;
        float nearest = float.MaxValue;
        string by = "", moved = "";
        void Keep(Vector2 centre, float reach, string what)
        {
            float clear = World.Distance(centre, at) - reach - IslandPlan.NearIsleReach;
            if (clear >= nearest) return;
            nearest = clear;
            by = what;
        }
        foreach (var (p, what) in new[] { (world.Home(seed), "home"), (world.Wreck(seed), "the wreck cay"), (world.Forest(seed), "the forest island") }) Keep(p.centre, p.half, what);
        Keep(IslandPlan.ValleyCentre, IslandPlan.ValleyReach, "the valley isle");
        for (int j = -5; j <= 5; j++)
            for (int i = -5; i <= 5; i++)
            {
                if (i == 0 && j == 0) continue;
                var p = IslandPlan.OfSquare(seed, i, j);
                if (p == null || IslandPlan.Crowds(world.ForestCentre(seed), p) || IslandPlan.CrowdsValley(p) || IslandPlan.CrowdsEveningDoor(p)) continue;
                Keep(p.centre, p.half, $"the plan's square {i},{j}");
                if (world.For(seed, i, j) == null) moved += $" the plan's square {i},{j} dropped;";
            }
        var before = IslandLayout.All(seed, WithoutIt(world, seed));
        var after = IslandLayout.All(seed, world.HandMade(seed));
        if (before.Count != after.Count) moved += $" {before.Count - after.Count} of the maker's dropped;";
        else
            for (int k = 0; k < before.Count; k++)
                if (before[k].centre != after[k].centre) moved += $" the maker's {before[k].key} moved;";
        var sites = WorldSites.Make(seed, after);
        foreach (var p in after) Keep(p.centre, p.recipe.LandReach, $"the maker's island {p.key}{(p.recipe.Grown ? ", grown" : "")}");
        float lane = float.PositiveInfinity, best = float.MaxValue;
        foreach (var key in sites.cityKeys)
        {
            var city = sites.CentreOf(key);
            if (World.Distance(city, World.HomeCentre) >= best) continue;
            best = World.Distance(city, World.HomeCentre);
            lane = new HomeLaneEnds(World.HomeCentre, city, true).Off(at);
        }
        return (nearest, by, lane, moved);
    }

    static void Clear(int seeds)
    {
        var seen = new (float clear, string by, float lane, string moved)[seeds];
        Parallel.For(0, seeds, k => seen[k] = Look(k + 1));
        for (int k = 0; k < seeds; k++)
        {
            TestContext.Out?.WriteLine($"seed {k + 1}: {seen[k].clear:0} m clear, nearest {seen[k].by}; {seen[k].lane:0} m off the lane to the first city;{(seen[k].moved == "" ? " no island moved" : seen[k].moved)}");
            Assert.GreaterOrEqual(seen[k].clear, IslandPlan.NearIsleClear, $"seed {k + 1}: {seen[k].by}");
            Assert.AreEqual("", seen[k].moved, $"seed {k + 1}");
            Assert.Greater(seen[k].lane, IslandPlan.NearIsleReach, $"seed {k + 1}: the lane to the first city runs onto it");
        }
    }

    [Test]
    public void ItIsClearOfEveryOtherIslandAndMovesNoneOverTwentySeeds() => Clear(20);

    [Test, Category("Long")]
    public void ItIsClearOfEveryOtherIslandAndMovesNoneOverSixtySeeds() => Clear(60);

    [Test]
    public void ItStandsAtOnePlaceWithinARaftsReachInEverySeed()
    {
        var world = new IslandWorld();
        var ground = NearIsleHanded.HandIn(world);
        for (int seed = 1; seed <= 20; seed++)
        {
            var isle = world.NearIsle(seed);
            Assert.AreEqual(IslandPlan.NearIsleCentre, isle.centre, $"seed {seed}");
            Assert.AreSame(ground, isle.made);
            Assert.AreSame(isle, world.NearIsle(seed), "kept");
            var near = new List<IslandPlan>();
            world.Near(seed, world.Home(seed).DockHead, 8000f, near);
            Assert.AreEqual(1, near.FindAll(p => p.made == ground).Count, $"seed {seed}: once within 8 km of the dock");
            Assert.Less((isle.centre - world.Home(seed).DockHead).magnitude, 8000f, $"seed {seed}");
        }
        Assert.IsNull(new IslandWorld().NearIsle(1), "no isle without its ground");
        Assert.AreEqual(IslandPlan.NearIsleAway, (IslandPlan.NearIsleCentre - World.HomeCentre).magnitude, 0.5f);
        Assert.AreEqual(IslandPlan.NearIsleBearing, IslandPlan.BearingOf(IslandPlan.NearIsleCentre - World.HomeCentre), 0.01f);
    }

    [Test]
    public void HandedInItsPlanHasTheVillagesGroundAtEveryPointOfItsGrid()
    {
        var world = new IslandWorld();
        NearIsleHanded.HandIn(world);
        var plan = world.NearIsle(1);
        var site = NearIsle.Isle.site;
        int n = plan.GridPoints(out float step), held = 0;
        float worst = 0f;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var local = new Vector2(-plan.half + i * step, -plan.half + j * step);
                if (site.Outside(site.ToSite(local)) > -0.1f) continue;
                var s = site.ToSite(local);
                held++;
                worst = Mathf.Max(worst, Mathf.Abs(plan.Height(plan.centre + local) - NearVillageGround.Height(s.x, s.y)));
            }
        TestContext.Out?.WriteLine($"{held} points of the plan's grid ({step:0.00} m) in the kept ground, the worst {worst * 1000f:0.0} mm off");
        Assert.Greater(held, 200);
        Assert.Less(worst, 0.01f);
    }
}
