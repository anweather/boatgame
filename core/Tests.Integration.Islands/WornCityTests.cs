using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A great city with worn ground laid on its raised island as play lays it (-paved-streets, #1790, brief 503): at two thousand places of its streets, squares and market the feet stand on what is drawn, no street wall stands, no cut holds nothing, no house lies under the street beside it, and the steps at a stair's foot can be taken.
[NonParallelizable, Property("Alone", "gives the game a command line of its own and turns the broken cliffs on while it runs")]
public class WornCityTests
{
    const int Places = 1850;

    static readonly (int seed, int key, string city, int stairs, int low)[] Cities =
    {
        (26, 536018928, "stilt", 1, 2), (6, 538771344, "hulks", 0, 0),
        (6, 536543248, "chalk", 16, 7), (13, 535887840, "cliff", 8, 16), (13, 539164736, "bone", 0, 0), (13, 537198640, "cone", 17, 6), (13, 534970512, "giant", 1, 1), (6, 539295824, "caps", 1, 1), (9, 538116016, "grid", 1, 0),
    };

    string[] given;
    bool cliffs, trodden;
    string folder;

    static System.Reflection.FieldInfo Given => typeof(CommandLine).GetField("given", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

    [SetUp]
    public void On()
    {
        given = (string[])Given.GetValue(null);
        Given.SetValue(null, new[] { "-paved-streets", "-squares-lived-in", "-chalk-houses", "-city-houses-whole" });
        (cliffs, trodden, folder) = (BrokenCliffsStep.On, TroddenLook.Shown, BrokenCliffsStep.Folder);
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Folder();
        (BrokenCliffsStep.On, TroddenLook.Shown) = (true, true);
    }

    [TearDown]
    public void AsItWas()
    {
        (BrokenCliffsStep.On, TroddenLook.Shown, BrokenCliffsStep.Folder) = (cliffs, trodden, folder);
        CliffsHanded.AnsweredBy(null);
        MadeIslands.Stop();
        Given.SetValue(null, given);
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

    static IEnumerable<TestCaseData> Asked => Cities.Select(c => c.city is "stilt" ? new TestCaseData(c.seed, c.key, c.stairs, c.low).SetArgDisplayNames(c.city) : new TestCaseData(c.seed, c.key, c.stairs, c.low).SetArgDisplayNames(c.city).SetCategory("Long"));

    [TestCaseSource(nameof(Asked))]
    public void FeetStandOnWhatIsDrawnAtTwoThousandPlaces(int seed, int key, int stairs, int low)
    {
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == key);
        var source = MadeIslands.Use();
        source.Only = key;
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        var island = new RaisedIsland(into[0], seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        var plan = source.SitesOf(seed, key).city;
        var laid = new LaidCity(plan, ((MadeGround)into[0].made).shape, into[0]);
        var found = laid.Faults(island);
        TestContext.Out?.WriteLine(found.Said);
        foreach (var step in found.tooHigh) TestContext.Out?.WriteLine("  " + step);
        foreach (var house in found.low) TestContext.Out?.WriteLine("  " + house);
        Assert.That(found.asked, Is.GreaterThan(Places), "places asked");
        Assert.That(found.off, Is.Zero, "feet more than two centimetres in or over what is drawn");
        Assert.That(found.walls, Is.Zero, "metres of wall under a street");
        Assert.That(found.empty, Is.Zero, "cuts that hold nothing");
        Assert.That(found.sunk, Is.LessThanOrEqualTo(low), "houses under the street beside them");
        Assert.That(found.high, Is.LessThanOrEqualTo(stairs), "stairs whose foot asks a step over 24 cm");
        Assert.That(laid.boards.Said(), Is.Not.Empty);
        Assert.That(laid.sides.things.Exists(t => laid.squaresHold(t.at)), Is.False, "nothing lies in the market");
    }

    const int SightMost = 60000, MarketLooksMost = 0;

    [TestCase(26, 536018928), TestCase(6, 538771344)]
    public void ACitysLooseBitsStayFewNearAnEyeAndItsMarketAddsNoLook(int seed, int key)
    {
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == key);
        var source = MadeIslands.Use();
        source.Only = key;
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        var plan = source.SitesOf(seed, key).city;
        var made = (MadeGround)into[0].made;
        var map = TroddenGiven.City(plan, made);
        var bits = map.loose(p => made.Shape(p, out _, out _, out _));
        var tiles = TroddenShapes.Tiles(bits, p => made.Shape(p, out _, out _, out _));
        int sight = tiles.Max(e => tiles.Where(t => Vector2.Distance(t.middle, e.middle) < TroddenShapes.SeenTo).Sum(t => t.tris.Count / 3));
        var laid = new LaidCity(plan, made.shape, into[0]);
        var (triangles, looks) = laid.Decks();
        TestContext.Out?.WriteLine($"{plan.name}: a map of {map.trodden.wide} by {map.trodden.deep}, {map.trodden.rgba.Length / 1048576f:0.0} MB; {bits.all.Count} loose bits in {tiles.Count} tiles, {sight} triangles at the worst sight; {laid.sides.Said()}; the market's decks {triangles} triangles, {looks} looks no hull has");
        Assert.That(sight, Is.LessThan(SightMost));
        Assert.That(looks, Is.LessThanOrEqualTo(MarketLooksMost));
    }

    sealed class LaidCity
    {
        public readonly CityBoardwalks.Laid boards;
        public readonly StreetSides sides;
        public readonly System.Func<Vector2, bool> squaresHold;
        readonly CityPlan plan;
        readonly CityBlocks blocks = new();
        readonly CityPaving paving;
        readonly CityUnderfoot underfoot;
        readonly EarthworksLaid works;
        readonly StreetSteps steps;
        readonly PavedStreets paved;

        public LaidCity(CityPlan plan, IslandShape shape, IslandPlan isle)
        {
            const float sea = 0f;
            this.plan = plan;
            squaresHold = p => (p - plan.market).magnitude < plan.marketRadius;
            float Ground(Vector2 p) => Mathf.Max(isle.made.Shape(p, out _, out _, out _), shape.banks.Masonry(p));
            paving = new CityPaving(plan);
            float line = (plan.reach > float.NegativeInfinity ? plan.reach : sea) + CityShore.Margin - 0.3f;
            foreach (var s in plan.streets) paving.Street(s, Ground, line);
            foreach (var a in plan.areas)
                if (a.kind == "market") continue;
                else if (CityJoins.IsJoint(a)) paving.Joint(a, Ground);
                else paving.Square(a, Ground);
            foreach (var p in plan.plots) blocks.Add(p, Ground, sea, plan.slip);
            underfoot = new CityUnderfoot(Ground);
            blocks.Market(plan, Ground);
            blocks.Walkways(plan, Ground, sea, underfoot);
            CityDecks.Lay(plan, blocks, underfoot, Ground, sea);
            paving.DoorPaths(plan, blocks.Doors(undressed: true), Ground);
            paving.DoorPaths(plan, blocks, Ground);
            if (PavedStreets.PavingOf(plan) != null) underfoot.Paved(paved = new PavedStreets(plan, Ground, blocks.StopPaving(), paving.paths));
            works = EarthworksLaid.Lay(plan, blocks, shape.beds.runs, Ground);
            steps = StreetSteps.Lay(plan, blocks, underfoot.At);
            boards = CityBoardwalks.Lay(plan, blocks, underfoot, Ground, sea);
            sides = StreetSides.Lay(plan, blocks, underfoot, Ground, sea);
        }

        public (int triangles, int looks) Decks()
        {
            KitMesh decks = KitMesh.Made(), others = KitMesh.Made();
            foreach (var k in blocks.kits)
            {
                bool deck = k.recipe.type is HulkDecks.Raft or HulkDecks.Hatch or HulkDecks.OldHull or HulkDecks.Lashing;
                if (deck && !squaresHold(new Vector2(k.corner.x, k.corner.z))) continue;
                (deck ? decks : others).Add(k.recipe, k.corner, k.turn, k.mirrored);
            }
            return (decks.Triangles, decks.skins.Select(s => s.look).Except(others.skins.Select(s => s.look)).Count());
        }

        public CityFaults Faults(RaisedIsland island) => CityFaults.Of(plan, island, blocks, paving, CityFloors.Earthen(plan), paved, true, works, steps, underfoot.OnBoards, underfoot.At);
    }
}
