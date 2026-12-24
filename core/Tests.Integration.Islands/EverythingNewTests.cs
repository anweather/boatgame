using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Islands raised with every new part of the land on at once (-all-new): the home village as made keeps its houses and ways clear of the broken rock, and an island planted as a place of its own has its trees and plants on the rock's new top; an island somebody lives on keeps its broken cliffs, off every house and way, and no tree grows in a yard, never in the air or inside a stone.
[NonParallelizable, Property("Alone", "turns the broken cliffs, the made village and the islands' own plants on for every island made while it runs, and puts its own islands' world in place")]
public class EverythingNewTests
{
    const int UnderfootMost = 20000;

    IslandWorld before;
    System.Action asWere;

    [SetUp]
    public void On()
    {
        var (works, ground, areas, fine, reach, stands) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn);
        var (made, plants, homes, trodden) = (HomeVillageLaid.Made, IslandPlantsSwitch.On, HomesLand.On, TroddenLook.Shown);
        asWere = () =>
        {
            (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn) = (works, ground, areas, fine, reach, stands);
            (HomeVillageLaid.Made, IslandPlantsSwitch.On, HomesLand.On, TroddenLook.Shown) = (made, plants, homes, trodden);
        };
        before = IslandWorld.Use(new IslandWorld(new IslandOptions(homePlanted: true)));
        HomeVillageLaid.Made = true;
        HomeVillageLaid.Fill();
        IslandPlantsSwitch.On = true;
        TroddenLook.Shown = true;
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Folder();
        BrokenCliffsStep.On = true;
    }

    [TearDown]
    public void AsItWas()
    {
        BrokenCliffsStep.On = false;
        BrokenCliffsStep.Folder = null;
        CliffsHanded.AnsweredBy(null);
        MadeIslands.Stop();
        IslandWorld.Use(before);
        asWere();
    }

    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    static RaisedIsland Raised(IslandPlan plan)
    {
        var island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        return island;
    }

    static RaisedIsland firstHome;

    static RaisedIsland Home(int seed) => seed == 1 ? firstHome ??= Raised(IslandPlan.Home(1)) : Raised(IslandPlan.Home(seed));

    [OneTimeTearDown]
    public void LetGo() => firstHome = null;

    static BrokenCliffs Cliffs(RaisedIsland island) => ((IslandCliffs)island.Of<BrokenCliffsStep.Made>().rock).cliffs;

    [Test]
    public void TheVillageAsMadeStandsClearOfTheBrokenRock()
    {
        var home = Home(1);
        var cliffs = Cliffs(home);
        var plan = HomeVillageLaid.PlanOf(home.plan);
        Assert.IsTrue(plan.layout.made);
        Assert.Greater(cliffs.holes, 1000);
        foreach (var h in plan.huts)
            for (int k = 0; k < 16; k++)
            {
                var at = h.at + 0.5f * Mathf.Max(h.wide, h.deep) * (k == 0 ? Vector2.zero : new Vector2(Mathf.Cos(k * 0.42f), Mathf.Sin(k * 0.42f))) - home.plan.centre;
                Assert.IsFalse(cliffs.Changed(at.x, at.y), $"{h.name} on broken ground");
            }
        foreach (var w in plan.ways)
            foreach (var p in w.line) Assert.IsFalse(cliffs.Changed(p.x - home.plan.centre.x, p.y - home.plan.centre.y), $"{w.name} on broken ground at {p}");
    }

    [Test]
    public void HomesPlantedHillKeepsItsGreatTreesAndItsSeatOnWholeGround()
    {
        var home = Home(1);
        var cliffs = Cliffs(home);
        var planting = home.Of<IslandPlantsStep.Made>().planting;
        TestContext.Out.WriteLine($"home planted: {planting.pieces.Count} pieces, {cliffs.holes} holes, {planting.pieces.Count(p => cliffs.Changed(p.at.x, p.at.z))} on broken ground");
        foreach (var kind in new[] { IslandPlant.TallBreadfruit, IslandPlant.UncutTree, IslandPlant.SeatStone, IslandPlant.PickingPole })
            Assert.AreEqual(1, planting.pieces.Count(p => p.kind == kind), $"{kind}");
        foreach (var p in planting.pieces)
            if (cliffs.Changed(p.at.x, p.at.z))
            {
                Assert.LessOrEqual(p.stem, 0f, $"a {p.kind} stands on broken ground at {p.at}");
                Assert.Less(p.at.y - cliffs.TopAt(p.at.x, p.at.z), 1.2f, $"a {p.kind} hangs at {p.at}");
            }
    }

    [Test]
    public void WhoComesHomeWithTheSongStandsInNoTreeOfTheHomePlanted([Values(1, 5)] int seed)
    {
        var home = Home(seed);
        var people = Path.Combine(Folder(), "..", "..", "Boat", "People");
        string Read(string name) => File.ReadAllText(Path.Combine(people, name));
        var alive = HomeVillageAlive.Of(home.plan, new PeopleRows(Read("people.txt"), Read("parts.txt")), PersonFrame.Read(Read("bodies.txt")), 3);
        var stems = home.Of<IslandPlantsStep.Made>().planting.pieces.Where(p => p.stem > 0f).Select(p => (p.Local, p.stem, what: p.kind.ToString())).ToList();
        stems.AddRange(home.Of<PalmsStep.Made>().palms.Select(p => (p.Foot, 0.25f, "palm")));
        foreach (var kinds in new[] { new[] { "stilt", "hulks", "cone", "giant" }, new[] { "cliff", "grid", "chalk", "caps" }, new[] { "bone" } })
            foreach (var g in HomeGuests.Places(alive, kinds))
                foreach (var (at, round) in new[] { (g.fire, 0.3f), (g.work, 0.35f), (g.thing, 0.5f) })
                    foreach (var (foot, stem, what) in stems)
                        Assert.Greater((home.plan.centre + foot - at).magnitude, stem + round, $"world {seed}: {g.kind} and a {what} at {foot}");
    }

    [Test]
    public void ACoconutLiesUnderAPalmThatStillStandsAndTheCaysAreOnDryLand()
    {
        var home = Home(1);
        var palms = home.Of<PalmsStep.Made>().palms;
        var nuts = Coconuts.Lying(home.plan, 1);
        Assert.Greater(nuts.Count, 40);
        foreach (var nut in nuts)
        {
            var at = new Vector2(nut.x, nut.z) - home.plan.centre;
            Assert.IsTrue(palms.Any(p => (p.Foot - at).magnitude <= Coconuts.Farthest + 0.01f), $"a coconut under no palm at {at}");
        }
        IslandWorld.Current.MakeTheCay(true);
        var cay = IslandPlan.Wreck(1);
        var own = Coconuts.OfTheCay(cay);
        Assert.AreEqual(Coconuts.OnTheCay, own.Count);
        foreach (var nut in own) Assert.Greater(nut.y, 0.3f, $"a coconut of the cay in the sea at {nut}");
        TestContext.Out.WriteLine($"{nuts.Count} coconuts at home, {own.Count} on the cay");
    }

    [Test]
    public void APlantedIslandsPlantsStandOnTheBrokenRock()
    {
        const int jungle = 537591792;
        var source = MadeIslands.Use(IslandWorld.Current);
        source.Only = jungle;
        var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1)).First(q => q.key == jungle);
        var found = new List<IslandPlan>();
        source.In(1, placed.i, placed.j, found);
        var island = Raised(found[0]);
        var cliffs = Cliffs(island);
        var pieces = island.Of<IslandPlantsStep.Made>().planting.pieces;
        int trees = 0, moved = 0;
        foreach (var p in pieces)
        {
            if (p.stem > 0f) trees++;
            if (!cliffs.Changed(p.at.x, p.at.z)) continue;
            moved++;
            Assert.LessOrEqual(p.stem, 0f, $"a {p.kind} stands on broken ground at {p.at}");
            Assert.Less(p.at.y - cliffs.TopAt(p.at.x, p.at.z), 1.2f, $"a {p.kind} hangs at {p.at}");
        }
        TestContext.Out.WriteLine($"{pieces.Count} pieces, {trees} with a stem, {moved} on broken ground");
        Assert.Greater(trees, 500);
    }

    [TestCase(1, 537329712)]
    [TestCase(3, 536543280)]
    [TestCase(4, 537067536)]
    public void ALivedOnIslandKeepsItsCliffsAndNothingStandsInItsHomes(int world, int key)
    {
        IslandHomesHanded.Fill();
        HomesLand.On = true;
        var source = MadeIslands.Use(IslandWorld.Current);
        source.Only = key;
        var placed = IslandLayout.All(world, IslandWorld.Current.HandMade(world)).First(q => q.key == key);
        var found = new List<IslandPlan>();
        source.In(world, placed.i, placed.j, found);
        var plan = found[0];
        var homes = (HomesLand)plan.made;
        var island = new RaisedIsland(plan, world);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        Assert.IsNotNull(CliffsHanded.Of(plan, world, island.heights, island.n, island.step, new List<Vector2>(), new List<Vector2>()), "its cliffs were asked for no rock");
        var cliffs = (island.Of<BrokenCliffsStep.Made>().rock as IslandCliffs)?.cliffs;
        var clear = homes.places.SelectMany(l => l.houses.Select(h => (h.lot.called, h.at)).Concat(l.ways.SelectMany(w => w.line.Select(p => ("a way", p)))));
        foreach (var (what, at) in clear)
            Assert.IsFalse(cliffs != null && cliffs.Changed(at.x + homes.corner.x, at.y + homes.corner.y), $"{what} on broken ground");
        var pieces = island.Of<IslandPlantsStep.Made>().planting?.pieces;
        TestContext.Out.WriteLine($"{homes.places[0].home.name}: {cliffs?.holes ?? 0} holes, {pieces?.Count ?? 0} plants, {pieces?.Count(p => homes.Bare(p.Local)) ?? 0} on the homes' ground");
        Assert.IsNotNull(plan.VillageGround.trodden, "the ground tells nothing");
        LightUnderfoot(island, homes.places[0].home.name);
        AnimalsKeepOut(island, homes);
        if (pieces != null) Assert.IsEmpty(pieces.Where(p => p.kind is IslandPlant.Hearth or IslandPlant.WindWall or IslandPlant.Seat && homes.Bare(p.Local)).Select(p => $"a {p.kind} in a yard at {p.at}"));
        if (pieces != null) Assert.IsEmpty(pieces.Where(p => p.stem > 0f && homes.Bare(p.Local)).Select(p => $"a {p.kind} at {p.at}"));
    }

    [TestCase(5, 536543184)]
    [TestCase(4, 536674384)]
    public void AStrangeIslandStandsWithEverythingNew(int world, int key)
    {
        IslandHomesHanded.Fill();
        HomesLand.On = true;
        var source = MadeIslands.Use(IslandWorld.Current);
        source.Only = key;
        var placed = IslandLayout.All(world, IslandWorld.Current.HandMade(world)).First(q => q.key == key);
        var found = new List<IslandPlan>();
        source.In(world, placed.i, placed.j, found);
        var plan = found[0];
        var island = new RaisedIsland(plan, world);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        var g = island.Of<IslandPlantsStep.Made>();
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        var life = new AshoreLife(new AshoreGround(plan.planted, plan.made, island.heights, island.n, island.step, plan.half, plan.radius, g.tall, g.solid, rock), 50f, p => 4f * p.high, null, null);
        TestContext.Out.WriteLine($"{plan.planted.biome}: {g.planting.pieces.Count} pieces, {(rock as IslandCliffs)?.cliffs.holes ?? 0} holes, {life.herds.Count} kinds of animal");
        foreach (var p in g.planting.pieces)
            if (p.stem > 0f) Assert.IsFalse(rock != null && rock.Changed(p.at.x, p.at.z), $"a {p.kind} stands on broken ground at {p.at}");
    }

    [TestCase(1)]
    [TestCase(18)]
    public void TheHerdsOfTheIslandOfDinosaursWalkOnWholeGround(int world)
    {
        var (on, settles) = (DinosaurSwitch.On, WildWoods.Settles);
        try
        {
            DinosaurSwitch.On = true;
            WildWoods.Settles = DinosaurIsle.Settle;
            var source = MadeIslands.Use(IslandWorld.Current);
            var placed = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
            var there = placed.First(q => q.key == WorldSites.Make(world, placed).dinosaurKey);
            source.Only = there.key;
            var found = new List<IslandPlan>();
            source.In(world, there.i, there.j, found);
            var island = Raised(found[0]);
            var g = island.Of<IslandPlantsStep.Made>();
            var isle = (DinosaurIsle)g.wild;
            var cliffs = Cliffs(island);
            var broken = new List<string>();
            void On(string what, Vector2 at)
            {
                if (cliffs.Changed(at.x, at.y)) broken.Add($"{what} at {at:0}");
            }
            foreach (var s in found[0].planted.streets)
                foreach (var p in s.line) On("a street", p);
            for (int h = 0; h < isle.herds.Herds; h++)
                foreach (var spot in isle.herds.Ways(h).places.SelectMany(p => p.spots)) On("a stand", spot.at);
            On("the nest", isle.nest);
            if (isle.camp is { } camp) On("the camp", camp);
            foreach (var p in g.planting.pieces)
                if (p.stem > 0f) On($"a {p.kind}", p.Local);
            TestContext.Out.WriteLine($"world {world}: {found[0].planted.streets.Count} streets, {cliffs.holes} holes, {g.planting.pieces.Count} pieces; on broken ground {broken.Count}: {string.Join(", ", broken.Take(12))}");
            Assert.IsEmpty(broken);
        }
        finally
        {
            (DinosaurSwitch.On, WildWoods.Settles) = (on, settles);
        }
    }

    [TestCase(1, 538116080)]
    [TestCase(1, 538116176)]
    public void WhatALegendLeavesLiesOnTheBrokenRock(int world, int key)
    {
        var source = MadeIslands.Use(IslandWorld.Current);
        MadeIslands.Planted = LegendIsle.KeepTheLedge;
        try
        {
            source.Only = key;
            var placed = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
            var there = placed.First(q => q.key == key);
            var found = new List<IslandPlan>();
            source.In(world, there.i, there.j, found);
            var island = Raised(found[0]);
            var cliffs = Cliffs(island);
            var isle = LegendIsle.Of(world, there, ((MadeGround)found[0].made).shape, source.SitesOf(world, key), island, PaceSettings.Default, 0f, LegendSettings.Default);
            var drawn = LegendIsle.Drawn(island);
            if (isle.signs != null)
            {
                var streak = GroundMarks.Of(isle.signs, drawn);
                float off = streak.verts.Max(v => Mathf.Abs(v.y - cliffs.TopAt(v.x, v.z)));
                TestContext.Out.WriteLine($"the streak: {streak.verts.Count} points, {streak.verts.Count(v => cliffs.Changed(v.x, v.z))} on broken rock, at most {off:0.00} m off it; the ledge {(cliffs.Changed(isle.signs.ledge.x, isle.signs.ledge.y) ? "broken" : "whole")}");
                Assert.IsNotEmpty(streak.verts);
            }
            if (isle.unicorn == null) return;
            var tracks = Enumerable.Range(1, 9).Select(k => isle.unicorn.On(k)).Where(t => t != null).ToList();
            Assert.IsNotEmpty(tracks);
            foreach (var t in tracks) Assert.IsEmpty(t.prints.Where(q => cliffs.Changed(q.at.x, q.at.y)).Select(q => $"a hoofprint at {q.at}"));
            TestContext.Out.WriteLine($"{tracks.Sum(t => t.prints.Count)} hoofprints in {tracks.Count} nights, none on broken rock");
        }
        finally
        {
            MadeIslands.Planted = null;
        }
    }

    static void AnimalsKeepOut(RaisedIsland island, HomesLand homes)
    {
        var plan = island.plan;
        var g = island.Of<IslandPlantsStep.Made>();
        if (g.tall == null) return;
        var ground = new AshoreGround(plan.planted, plan.made, island.heights, island.n, island.step, plan.half, plan.radius, g.tall, g.solid, island.Of<BrokenCliffsStep.Made>().rock);
        var life = new AshoreLife(ground, 50f, p => 4f * p.high, null, null);
        int stood = 0;
        var inside = new List<string>();
        for (float hour = 0.5f; hour < 24f; hour += 1f)
        {
            var now = new AshoreNow { clock = hour * 50.0, hour = hour, hourSeconds = 50f, wind = Vector2.right };
            foreach (var herd in life.herds)
                for (int k = 0; k < herd.count; k++)
                {
                    var pose = herd.Pose(k, now);
                    var at = new Vector2(pose.at.x, pose.at.z);
                    if (pose.gone || pose.at.y > ground.Height(at) + 1.5f) continue;
                    stood++;
                    foreach (var h in homes.places.SelectMany(l => l.houses))
                    {
                        var off = at - h.at - homes.corner;
                        if (Mathf.Abs(Vector2.Dot(off, h.Across)) < h.lot.wide * 0.5f && Mathf.Abs(Vector2.Dot(off, h.front)) < h.lot.deep * 0.5f) inside.Add($"a {herd.kind} in {h.lot.called} at {hour}");
                    }
                }
        }
        TestContext.Out.WriteLine($"{string.Join(", ", life.herds.Select(h => $"{h.count} {h.kind}"))}; {stood} stands looked at, {inside.Count} in a house");
        Assert.IsEmpty(inside);
    }

    static void LightUnderfoot(RaisedIsland island, string name)
    {
        var tiles = island.Of<TroddenBitsStep.Made>().tiles;
        Assert.IsNotEmpty(tiles, name);
        int most = tiles.Max(e => tiles.Where(t => Vector2.Distance(t.middle, e.middle) < TroddenShapes.SeenTo).Sum(t => t.tris.Count / 3));
        TestContext.Out.WriteLine($"{name}: {tiles.Count} tiles lie on the trodden ground, {most} triangles at most in sight");
        Assert.Less(most, UnderfootMost, name);
    }

    [Test]
    public void TheNearIslesGroundTellsWhatIsDoneThereToo()
    {
        var laid = new NearIsleLaid();
        var isle = Raised(IslandPlan.MakeNearIsle(1, laid));
        Assert.IsNotNull(isle.plan.VillageGround.trodden);
        LightUnderfoot(isle, "the near isle");
        LightUnderfoot(Home(1), "home");
    }
}
