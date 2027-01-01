// The cliff city's face as broken rock (662, -city-rock), raised as the game raises it: the rock ends whole against the ground it leaves, no square of a street's own ground is taken, nothing of it stands on a way, in a doorway or in a house, nor does what grows on it, no thin pillar is left (670), and with the switch off the face is the plain ground it was.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable, Property("Alone", "gives the game a command line of its own and turns the broken cliffs on while it runs")]
public sealed class CityRockTests
{
    const float Proud = 0.05f, Nearly = 0.02f;

    static FieldInfo Given => typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static);

    string[] given;
    IslandWorld before;

    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
            if (Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName) is var at && Directory.Exists(at)) return at;
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    [SetUp]
    public void On()
    {
        given = (string[])Given.GetValue(null);
        Given.SetValue(null, new[] { CityFloors.Flag, LifeFirst.Flag, CityRockSwitch.Asked });
        LandFirstStands.HandIn();
        before = IslandWorld.Use(new IslandWorld());
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Folder();
        BrokenCliffsStep.On = CliffLayersSwitch.On = true;
    }

    [TearDown]
    public void AsItWas()
    {
        BrokenCliffsStep.On = CliffLayersSwitch.On = false;
        BrokenCliffsStep.Folder = null;
        CliffsHanded.AnsweredBy(null);
        MadeIslands.Stop();
        IslandWorld.Use(before);
        LandFirst.By = null;
        Given.SetValue(null, given);
    }

    [Test]
    public void TheStartInTheBayHasDeepWaterUnderTheShipAndAllTheWayToTheQuay()
    {
        var (plan, city) = City(1);
        var quay = plan.centre + city.quayEnd;
        Assert.IsTrue(CityApproach.Fair(quay, city.seaward, CityApproach.Bay, plan.Height, out var at, out var heading, out _));
        TestContext.Out?.WriteLine($"{city.name}: the ship at {at - plan.centre}, heading {heading}, the quay at {city.quayEnd}, {World.Distance(plan.centre, World.HomeCentre) / 1000f:0.0} km from home");
        for (int k = 0; k < 8; k++) Assert.Less(plan.Height(at + IslandPlan.Compass(45f * k) * OffAShore.Ship), -OffAShore.Deep);
    }

    [TestCase("cliff"), TestCase("giant")]
    public void TheCitiesTheDebugPageNamesStandInTheGamesWorld(string theme)
    {
        var all = IslandLayout.All(1, IslandWorld.Current.HandMade(1));
        var sites = WorldSites.Make(1, all);
        Assert.AreEqual(1, sites.cityKeys.Count(k => sites.ThemeOf(k).id == theme));
    }

    static (IslandPlan plan, CityPlan city) City(int world)
    {
        var all = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
        var sites = WorldSites.Make(world, all);
        var placed = all.First(p => sites.cityKeys.Contains(p.key) && sites.ThemeOf(p.key).id == "cliff");
        var source = MadeIslands.Use(IslandWorld.Current);
        source.Only = placed.key;
        var into = new List<IslandPlan>();
        source.In(world, placed.i, placed.j, into);
        return (into[0], source.SitesOf(world, placed.key).city);
    }

    static RaisedIsland Raised(IslandPlan plan, int world)
    {
        var island = new RaisedIsland(plan, world);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        return island;
    }

    const float PillarWide = 6f, PillarTall = 9f;
    const int PillarsMost = 34;

    const float SkyFar = 90f, SkySteep = 0.2f, SkyFalls = 12f;
    const int SkyWays = 16;

    static bool AgainstTheSky(BrokenCliffs cliffs, BrokenCliffs.Seen seen, float x, float z)
    {
        float top = cliffs.Top(x, z, seen);
        for (int k = 0; k < SkyWays; k++)
        {
            float a = k * 2f * Mathf.PI / SkyWays, dx = Mathf.Cos(a), dz = Mathf.Sin(a);
            bool Hides(float off, float most) => cliffs.Top(x + off * dx, z + off * dz, seen) > most;
            bool open = !Hides(-20f, top - SkyFalls);
            for (float off = PillarWide; off < SkyFar && open; off += 3f) open = !Hides(off, top - 2f + SkySteep * off) && !Hides(-off, top + SkySteep * off);
            if (open) return true;
        }
        return false;
    }

    static int Pillars(BrokenCliffs cliffs, BrokenCliffs.Seen seen, out List<Vector3> sky)
    {
        int q = cliffs.n - 1, pillars = 0;
        sky = new List<Vector3>();
        for (int k = 0; k < cliffs.hole.Length; k++)
        {
            float x = (k % q + 0.5f) * cliffs.step - cliffs.half, z = (k / q + 0.5f) * cliffs.step - cliffs.half;
            if (!cliffs.hole[k] || cliffs.Drawn(x, z) < 20f) continue;
            float least = cliffs.Top(x, z, seen) - PillarTall;
            bool Under(float dx, float dz) => cliffs.Top(x + dx, z + dz, seen) < least;
            if (!(Under(PillarWide, 0f) && Under(-PillarWide, 0f) && (Under(0f, PillarWide) || Under(0f, -PillarWide)) || Under(0f, PillarWide) && Under(0f, -PillarWide) && (Under(PillarWide, 0f) || Under(-PillarWide, 0f)))) continue;
            pillars++;
            if (AgainstTheSky(cliffs, seen, x, z)) sky.Add(new Vector3(x, cliffs.Top(x, z, seen), z));
        }
        return pillars;
    }

    static IEnumerable<Vector2> Inside(CityPlot p)
    {
        Vector2 deep = p.front.normalized, wide = new(deep.y, -deep.x);
        for (int k = 0; k < 25; k++) yield return p.Building + wide * (p.BuildingWidth * (k % 5 - 2) * 0.24f) + deep * (p.BuildingDepth * (k / 5 - 2) * 0.24f);
    }

    [TestCase(1), TestCase(4), TestCase(8), TestCase(1, true), TestCase(4, true)]
    public void TheRockEndsAtTheCityAndNothingOfItComesIn(int world, bool heaps = false)
    {
        if (heaps) Given.SetValue(null, new[] { CityFloors.Flag, LifeFirst.Flag, CityRockSwitch.Asked, HeapsSwitch.Asked });
        var (plan, city) = City(world);
        var island = Raised(plan, world);
        var rock = (IslandCliffs)island.Of<BrokenCliffsStep.Made>().rock;
        var cliffs = rock.cliffs;
        var seen = new BrokenCliffs.Seen();
        Assert.That(cliffs.layers.page, Is.SameAs(LayerPage.PaleBeds));
        int q = cliffs.n - 1, edges = 0, open = 0, streets = 0, taken = 0, stands = 0, ways = 0, onAWay = 0;
        foreach (bool fine in StreetsOverRock.Covered(island)) streets += fine ? 1 : 0;
        var covered = StreetsOverRock.Covered(island);
        for (int k = 0; k < covered.Length; k++) taken += covered[k] && cliffs.hole[k] ? 1 : 0;
        for (int k = q + 1; k < q * (q - 1); k++)
            foreach (int beside in new[] { k + 1, k + q })
            {
                if (cliffs.hole[k] == cliffs.hole[beside]) continue;
                bool east = beside == k + 1;
                float x = (k % q + (east ? 1f : 0.5f)) * cliffs.step - cliffs.half, z = (k / q + (east ? 0.5f : 1f)) * cliffs.step - cliffs.half, ground = cliffs.Drawn(x, z);
                if (ground < 3f) continue;
                edges++;
                if (new[] { 0.6f, 1.5f, 3f }.Any(deep => cliffs.At(new Vector3(x, ground - deep, z), seen, out _) == RockSide.Air)) open++;
            }
        bool Proudly(Vector2 at) => cliffs.InHole(at.x, at.y) && cliffs.Top(at.x, at.y, seen) > cliffs.Drawn(at.x, at.y) + Proud;
        var through = city.plots.Where(CityClear.Drawn).Where(p => Inside(p).Any(Proudly)).ToList();
        foreach (var s in city.streets)
            foreach (var p in s.way.points)
            {
                ways++;
                if (Mathf.Abs(rock.StandsAt(p.x, p.z) - cliffs.Drawn(p.x, p.z)) > Nearly || Proudly(new Vector2(p.x, p.z))) onAWay++;
            }
        foreach (var chunk in island.Of<BrokenCliffsStep.Made>().kept)
            foreach (var stone in CliffPiece.StonesOf(cliffs, chunk.key))
                if (city.streets.Any(s => s.way.Nearest(new Vector2(stone.at.x, stone.at.z), out float up) < s.way.halfWidth && Mathf.Abs(stone.at.y - up) < 2f) || city.plots.Where(CityClear.Drawn).Any(p => (p.Building - new Vector2(stone.at.x, stone.at.z)).magnitude < 0.4f * Mathf.Min(p.BuildingWidth, p.BuildingDepth))) stands++;
        bool InTheWay(Vector3 at, float room) => city.streets.Any(s => s.way.Nearest(new Vector2(at.x, at.z), out float up) < s.way.halfWidth + room && Mathf.Abs(at.y - up) < 2f) || city.plots.Where(CityClear.Drawn).Any(p => (p.Building - new Vector2(at.x, at.z)).magnitude < 0.5f * Mathf.Min(p.BuildingWidth, p.BuildingDepth));
        var trees = FaceGrowth.Trees(cliffs);
        var bushes = FaceGrowth.Bushes(cliffs);
        int grown = trees.Count(t => InTheWay(t.at, t.stem)) + bushes.Count(b => InTheWay(b.at, 0f)), pillars = Pillars(cliffs, seen, out var sky);
        TestContext.Out.WriteLine($"world {world}: {trees.Count} trees and {bushes.Count} bushes on the wall, {grown} in the way; {pillars} pillars, {sky.Count} against the sky: {string.Join(" ", sky.Select(p => $"{p.x:0}:{p.z:0}:{p.y:0}"))}");
        Assert.That(trees.Count, Is.GreaterThan(200));
        Assert.That(bushes.Count, Is.GreaterThan(1000));
        Assert.That(grown, Is.Zero, "trees or bushes on a way or in a house");
        Assert.That(pillars, Is.LessThan(PillarsMost), "thin upright pillars");
        TestContext.Out.WriteLine($"world {world}: {cliffs.holes} squares of rock, {streets} of the streets' own ground, {taken} taken; {edges} edges, {open} open; {ways} places on ways, {onAWay} changed; {city.plots.Count} houses, {through.Count} with rock in them; {stands} stones in the way");
        Assert.That(cliffs.holes, Is.GreaterThan(5000));
        Assert.That(streets, Is.GreaterThan(500));
        Assert.That(taken, Is.Zero, "squares of a street's own ground taken by the rock");
        Assert.That(open, Is.Zero, "edges one looks in under");
        Assert.That(onAWay, Is.Zero, "places on a way the rock changed");
        Assert.That(through, Is.Empty, "houses with rock in them");
        Assert.That(stands, Is.Zero, "stones on a way or in a house");
    }

    const float Tooth = 0.45f, TeethMost = 0.01f;
    const int ChunksLooked = 60;

    static (int teeth, int points) Teeth(BrokenCliffs cliffs, CliffKey key)
    {
        var skin = BrokenSkin.Made(cliffs, key.Cell, key.x, key.y, key.z, false);
        var round = new HashSet<int>[skin.at.Count];
        for (int k = 0; k < skin.tris.Count; k++)
        {
            int a = skin.tris[k], b = skin.tris[k - k % 3 + (k + 1) % 3];
            (round[a] ??= new HashSet<int>()).Add(b);
            (round[b] ??= new HashSet<int>()).Add(a);
        }
        var ends = new HashSet<int>(CliffPiece.Open(skin.tris.ToArray()).Keys.SelectMany(e => new[] { e.Item1, e.Item2 }));
        int teeth = 0;
        for (int v = 0; v < round.Length; v++)
            if (round[v] is { } some && !ends.Contains(v) && (some.Aggregate(Vector3.zero, (sum, o) => sum + skin.at[o]) / some.Count - skin.at[v]).magnitude > Tooth * key.Cell) teeth++;
        return (teeth, round.Count(r => r != null));
    }

    [Test]
    public void NoTeethStandInTheHollows()
    {
        var (plan, _) = City(1);
        var island = Raised(plan, 1);
        var cliffs = ((IslandCliffs)island.Of<BrokenCliffsStep.Made>().rock).cliffs;
        var near = BrokenSkin.Chunks(cliffs, CliffKey.CellOf(CliffKey.Near));
        int teeth = 0, points = 0;
        for (int k = 0; k < ChunksLooked; k++)
        {
            var (x, y, z) = near[(int)((long)k * near.Count / ChunksLooked)];
            var some = Teeth(cliffs, new CliffKey(CliffKey.Near, x, y, z));
            (teeth, points) = (teeth + some.teeth, points + some.points);
        }
        TestContext.Out.WriteLine($"{teeth} teeth among {points} points of {ChunksLooked} chunks");
        Assert.That(points, Is.GreaterThan(10000));
        Assert.That(teeth, Is.LessThan(TeethMost * points));
    }

    [Test]
    public void WithoutTheSwitchTheFaceIsPlainGround()
    {
        Given.SetValue(null, new[] { CityFloors.Flag, LifeFirst.Flag, NoColumnsSwitch.Asked });
        var (plan, _) = City(1);
        Assert.That(CliffsAnswered.For(plan, 1, null, 2, 4f, new List<Vector2>(), new List<Vector2>()), Is.Null);
    }
}
