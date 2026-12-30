// The ground of the nine great cities made land first, where people walk (#1794), each laid in the world the game hands it out in with its main streets paved: a square is one floor, a step is walled or a bank grass can keep, a street goes level over its stream, no ship yard stands in one, and a living back is not broken into rock. The cliff city's steps are cut in living rock and stay bare.
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable, Property("Alone", "gives the game a command line of its own while it runs")]
public sealed class CityGroundTests
{
    const int AtTheRim = 4, LargestPatch = 16;
    const float BareMost = 0.002f, HollowMost = 0.07f;

    static readonly object[] Nine = { new object[] { "chalk", 1 }, new object[] { "cone", 1 }, new object[] { "cliff", 1 }, new object[] { "giant", 1 }, new object[] { "hulks", 1 }, new object[] { "stilt", 26 }, new object[] { "bone", 26 }, new object[] { "grid", 8 }, new object[] { "caps", 12 } };

    static FieldInfo Given => typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static);

    string[] given;

    [SetUp]
    public void HandedIn()
    {
        given = (string[])Given.GetValue(null);
        Given.SetValue(null, new[] { CityFloors.Flag, LifeFirst.Flag });
        LandFirstStands.HandIn();
    }

    [TearDown]
    public void TakenBack()
    {
        LandFirst.By = null;
        Given.SetValue(null, given);
    }

    [TestCaseSource(nameof(Nine))]
    public void ASquareIsOneFloor(string kind, int world)
    {
        var s = new LandFirstStands(kind, world);
        var read = new SquaresRead(s.plan, s.shape);
        TestContext.Out.WriteLine(read.Said());
        Assert.That(read.squares > 0, Is.EqualTo(s.plan.wornEdges && !s.plan.uncut), "squares read");
        Assert.That(read.notFlagged.FindAll(q => q.spots > AtTheRim), Is.Empty, read.Said());
        Assert.That(read.twoFloors, Is.Empty, read.Said());
        Assert.That(read.heaped, Is.Empty, read.Said());
        Assert.That(read.sunkForNothing.FindAll(q => q.spots > AtTheRim), Is.Empty, read.Said());
    }

    [TestCaseSource(nameof(Nine))]
    public void AStepIsWalledOrABankOfTurf(string kind, int world)
    {
        var s = new LandFirstStands(kind, world);
        var read = new GroundRead(s.plan, s.shape);
        TestContext.Out.WriteLine(read.Said());
        if (s.plan.rock) return;
        Assert.That(read.dug > 0, Is.EqualTo(s.plan.wornEdges && !s.plan.uncut && s.plan.ships == null), "ground dug");
        Assert.That(read.bare, Is.LessThanOrEqualTo(read.dug * BareMost), read.Said());
        Assert.That(read.bareSteps.Select(b => b.cells).DefaultIfEmpty(0).Max(), Is.LessThanOrEqualTo(LargestPatch), read.Said());
        Assert.That(read.lonely, Is.Empty, read.Said());
        Assert.That(read.hollow.Count, Is.LessThanOrEqualTo(read.asked * HollowMost), read.Said());
    }

    static readonly object[] Paved = { new object[] { "chalk", 1, 2 }, new object[] { "cone", 1, 3 }, new object[] { "cliff", 1, 0 }, new object[] { "bone", 26, 0 }, new object[] { "grid", 8, 0 }, new object[] { "caps", 12, 1 } };

    [TestCaseSource(nameof(Paved))]
    public void AStreetGoesLevelOverItsStream(string kind, int world, int bridges)
    {
        var s = new LandFirstStands(kind, world);
        var read = new FloorsRead(s.plan, s.shape);
        TestContext.Out.WriteLine(read.Said());
        Assert.That(read.bridges, Is.EqualTo(bridges), "bridges");
        Assert.That(read.fallen, Is.Empty, read.Said());
        Assert.That(read.through, Is.Empty, read.Said());
        Assert.That(read.sills, Is.Empty, read.Said());
        Assert.That(read.raised, Is.Empty, read.Said());
        Assert.That(read.sags, Is.Empty, read.Said());
    }

    [TestCase("chalk", 1, 2), TestCase("cone", 1, 2), TestCase("bone", 26, 1)]
    public void ABridgeMeetsTheGroundAsItIsDrawn(string kind, int world, int bridges)
    {
        var s = new LandFirstStands(kind, world);
        var read = new FloorsRead(s.plan, s.shape, true);
        TestContext.Out.WriteLine(read.Said());
        Assert.That(read.bridges, Is.EqualTo(bridges), "bridges");
        Assert.That(read.through, Is.Empty, read.Said());
        Assert.That(read.sills, Is.Empty, read.Said());
        Assert.That(read.raised, Is.Empty, read.Said());
        Assert.That(read.sags, Is.Empty, read.Said());
        Assert.That(read.drowned, Is.Empty, read.Said());
    }

    [Test]
    public void OnlyTheCapsHaveABridgeBesidesTheFiveThatPave([Values("giant", "hulks", "stilt", "caps")] string kind)
    {
        int bridges = new LandFirstStands(kind, kind == "stilt" ? 26 : kind == "caps" ? 12 : 1).plan.streets.FindAll(s => s.kind == CityStreetKind.Bridge).Count;
        Assert.That(bridges, Is.EqualTo(kind == "caps" ? 1 : 0));
    }

    [TestCaseSource(nameof(Nine))]
    public void AStreamRunsRoundTheShipYardAndNotUnderIt(string kind, int world)
    {
        var s = new LandFirstStands(kind, world);
        var read = new YardStream(s.plan, s.shape);
        TestContext.Out.WriteLine(read.Said());
        Assert.That(read.underTheYard, Is.Zero, read.Said());
        if (kind is "chalk" or "cliff") Assert.That(read.comes, "a stream comes by the yard");
        if (read.comes) Assert.That(read.reaches, read.Said());
    }

    [Test]
    public void TheGravelsLineGoesRoundTheShipYardWithItsStream([Values("chalk", "cliff", "bone", "caps")] string kind)
    {
        var s = new LandFirstStands(kind, kind is "bone" ? 26 : kind is "caps" ? 12 : 1);
        var yard = new SquareOblong(s.plan.shipyard.at, s.plan.shipyard.front, s.plan.shipyard.width, s.plan.shipyard.depth);
        StreamRuns before = s.shape.worn.streams.runs, after = s.shape.Runs;
        int moved = 0, wet = 0, under = 0, dryBefore = 0;
        for (int k = 0; k < after.Many; k++)
        {
            Vector2 old = new(before.x[k], before.z[k]), at = new(after.x[k], after.z[k]);
            if (yard.Off(at) < -0.5f && s.shape.worn.Height(at) > 0.05f) under++;
            if ((old - at).sqrMagnitude < 0.01f) continue;
            moved++;
            if (!s.shape.worn.Wet(old) && s.shape.worn.Height(old) > 0.05f) dryBefore++;
            if (s.shape.worn.Wet(at) || s.shape.worn.Height(at) < 0.05f) wet++;
        }
        TestContext.Out.WriteLine($"{kind}: {moved} stations of a stream moved, {dryBefore} of them lay on dry ground, {wet} lie on the water now");
        Assert.That(under, Is.Zero);
        Assert.That(wet, Is.GreaterThanOrEqualTo(moved * 0.85f));
        if (kind is "chalk" or "cliff") Assert.That(moved, Is.GreaterThan(10));
    }

    [TestCaseSource(nameof(Nine))]
    public void OnlyALivingBackIsNeverBrokenRock(string kind, int world)
    {
        IslandWorld.Use(new IslandWorld());
        var all = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
        var sites = WorldSites.Make(world, all);
        var placed = all.First(p => sites.cityKeys.Contains(p.key) && sites.ThemeOf(p.key).id == kind);
        var source = MadeIslands.Use();
        source.Only = placed.key;
        var into = new List<IslandPlan>();
        source.In(world, placed.i, placed.j, into);
        try
        {
            var asked = CliffsAnswered.For(into[0], world, null, 2, 4f, new List<Vector2>(), new List<Vector2>());
            Assert.That(asked == null, Is.EqualTo(kind == "giant" || SeaFace.Is(placed.recipe)), "its steep ground is broken into rock");
        }
        finally
        {
            MadeIslands.Stop();
        }
    }
}
