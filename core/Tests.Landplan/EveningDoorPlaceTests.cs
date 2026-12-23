// Where the Evening Door stands (#1625, D64): one place in every world, due east of home's middle; no other island within its empty water nor in its fairway from the west, and within its quiet water no great city, no sea lane and nobody living, over seeds 1 to 12 here and 1 to 60 long, in a world it is handed to, the lanes that bend round it hardly longer; and handed in it is an island of the plan's with the file's own heights.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class EveningDoorPlaceTests
{
    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(EveningDoorHanded.FolderName);
    }

    static (float island, float city, float lane, float longer, int quiet) Look(int seed)
    {
        var world = new IslandWorld(new IslandOptions(homeGrown: true, eveningDoor: true));
        var handMade = world.HandMade(seed);
        var placed = IslandLayout.All(seed, handMade);
        var sites = WorldSites.Make(seed, placed, eveningDoor: true);
        sites.LayWays(handMade);
        float island = placed.Min(p => EveningDoorPlace.Off(p.centre) - p.recipe.LandReach);
        for (int j = -2; j <= 2; j++)
            for (int i = 5; i <= 9; i++)
            {
                var p = world.For(seed, i, j);
                if (p != null) island = Mathf.Min(island, EveningDoorPlace.Off(p.centre) - p.half);
            }
        var west = EveningDoorPlace.Centre + new Vector2(-EveningDoorPlace.FairwayTo, 0f);
        foreach (var p in placed)
        {
            var o = World.Offset(west, p.centre);
            float off = (o - new Vector2(Mathf.Clamp(o.x, 0f, EveningDoorPlace.FairwayTo), 0f)).magnitude;
            Assert.Greater(off - p.recipe.LandReach, 900f, $"seed {seed}: {p.key} stands in the fairway");
        }
        float city = sites.cityKeys.Min(k => EveningDoorPlace.Off(sites.CentreOf(k))), lane = float.MaxValue, longer = 1f;
        foreach (var l in sites.lanes)
        {
            for (float m = 0f; m <= l.way.length; m += 100f) lane = Mathf.Min(lane, EveningDoorPlace.Off(l.way.At(m, out _)));
            longer = Mathf.Max(longer, l.way.length / (l.way.At(l.way.length, out _) - l.way.At(0f, out _)).magnitude);
        }
        foreach (var p in placed.Where(WorldSites.Quiet))
        {
            Assert.AreEqual(SiteGrant.None, sites.GrantOf(p), $"seed {seed}: a great site on {p.key}");
            Assert.IsNotNull(WorldSites.NobodyLivesOn(p));
        }
        return (island, city, lane, longer, placed.Count(WorldSites.Quiet));
    }

    static void Clear(int seeds)
    {
        var seen = new (float island, float city, float lane, float longer, int quiet)[seeds];
        Parallel.For(0, seeds, k => seen[k] = Look(k + 1));
        for (int k = 0; k < seeds; k++)
        {
            var s = seen[k];
            TestContext.Out?.WriteLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "seed {0}: the nearest island's land {1:0.0} km off, the nearest city {2:0.0}, the nearest lane {3:0.0}; {4} islands with nobody on them; no lane over {5:0.000} times its line", k + 1, s.island / 1000f, s.city / 1000f, s.lane / 1000f, s.quiet, s.longer));
            Assert.GreaterOrEqual(s.island, EveningDoorPlace.Alone, $"seed {k + 1}");
            Assert.GreaterOrEqual(s.city, EveningDoorPlace.Quiet, $"seed {k + 1}");
            Assert.GreaterOrEqual(s.lane, EveningDoorPlace.Quiet, $"seed {k + 1}");
            Assert.LessOrEqual(s.longer, 1.25f, $"seed {k + 1}");
        }
    }

    [Test]
    public void ItLiesAloneInQuietWaterOverTwelveSeeds() => Clear(12);

    [Test, Category("Long")]
    public void ItLiesAloneInQuietWaterOverSixtySeeds() => Clear(60);

    [Test]
    public void NobodyLivesOnTheIslandsOfItsQuietWater()
    {
        const int seed = 1;
        var world = new IslandWorld(new IslandOptions(eveningDoor: true));
        var placed = IslandLayout.All(seed, world.HandMade(seed));
        var sites = WorldSites.Make(seed, placed, eveningDoor: true);
        var quiet = placed.Where(WorldSites.Quiet).OrderBy(p => p.recipe.EstimatedLand).ToList();
        Assert.IsNotEmpty(quiet);
        int settled = 0;
        Parallel.ForEach(quiet, p =>
        {
            var shape = IslandMaker.Fitted(p.recipe, out _);
            int before = SitePlanner.Plan(shape, sites.GrantOf(p)).sites.Count(s => s.type.kind == SiteKind.Settlement);
            shape = IslandMaker.Fitted(p.recipe, out _);
            shape.kept = WorldSites.NobodyLivesOn(p);
            Assert.IsEmpty(SitePlanner.Plan(shape, sites.GrantOf(p)).sites.Where(s => s.type.kind == SiteKind.Settlement));
            if (before > 0) System.Threading.Interlocked.Increment(ref settled);
        });
        TestContext.Out?.WriteLine($"seed {seed}: {quiet.Count} islands in the quiet water, {settled} of them would have had someone living there");
        var made = MadeIslands.Use(world);
        var near = new List<IslandPlan>();
        world.NearInWorld(seed, quiet[0].centre, 10f, near);
        Assert.IsEmpty(made.SitesOf(seed, quiet[0].key).sites.Where(s => s.type.kind == SiteKind.Settlement), "and so it is made in play");
        MadeIslands.Stop(world);
    }

    [Test]
    public void ItStandsAtOnePlaceAndHasItsFilesOwnHeights()
    {
        Assert.AreEqual(EveningDoorPlace.Away, (EveningDoorPlace.Centre - World.HomeCentre).magnitude, 0.5f);
        Assert.AreEqual(EveningDoorPlace.Bearing, IslandPlan.BearingOf(EveningDoorPlace.Centre - World.HomeCentre), 0.01f);
        var world = new IslandWorld();
        Assert.IsNull(world.EveningDoor(1), "no island without its ground");
        var without = world.HandMade(1);
        var isle = EveningDoorHanded.Read(Folder());
        var ground = EveningDoorHanded.HandIn(world, isle);
        var kept = world.HandMade(1);
        CollectionAssert.AreEqual(without, kept.GetRange(0, without.Count), "nothing else moves");
        CollectionAssert.AreEqual(EveningDoorPlace.Kept, kept.GetRange(without.Count, kept.Count - without.Count), "its place is kept once it is handed in, and not before");
        foreach (int seed in new[] { 1, 2, 60 })
        {
            var plan = world.EveningDoor(seed);
            Assert.AreEqual(EveningDoorPlace.Centre, plan.centre);
            Assert.AreSame(ground, plan.made);
            Assert.AreSame(plan, world.EveningDoor(seed), "kept");
            var near = new List<IslandPlan>();
            world.Near(seed, EveningDoorPlace.Centre + new Vector2(-2000f, 0f), 2500f, near);
            Assert.AreEqual(1, near.Count, "it and nothing else");
        }
        var end = EveningDoorHanded.EndOf(world, 7, isle);
        Assert.AreSame(isle.shape, end.shape, "the story ends on it");
        Assert.AreEqual(7, end.worldSeed);
        var file = IsleFileGround.Read(Folder());
        var door = world.EveningDoor(1);
        int n = door.GridPoints(out float step);
        float worst = 0f;
        for (int j = 4; j < n - 4; j += 3)
            for (int i = 4; i < n - 4; i += 3)
            {
                var local = new Vector2(-door.half + i * step, -door.half + j * step);
                worst = Mathf.Max(worst, Mathf.Abs(door.Height(door.centre + local) - file.HeightAt(local)));
            }
        Assert.Less(worst, 0.02f, "the plan's ground at its own grid's points is the file's");
    }
}
