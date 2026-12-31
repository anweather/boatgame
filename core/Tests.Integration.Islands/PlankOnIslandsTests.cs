// The plank walks of the game (703) on the rock as it is raised and drawn for a player: on every island that has one the walk is laid, its stair, niche and hollow are truly cut out of the skin one sees and stands on, everybody goes from the landing to the bell and back, whoever steps off anywhere falls clear of the rock and is soon back on the landing, and nothing of the rock comes through the boards. An island without one, and every island with the switch off, is the same as before.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class PlankOnIslandsTests
{
    static readonly int[] Which = Enumerable.Range(0, PlankPlaces.All.Length).ToArray();

    static FieldInfo Given => typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static);

    string[] given;
    IslandWorld before;

    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
            if (Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName) is var at && Directory.Exists(at)) return at;
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    void With(params string[] words)
    {
        Given.SetValue(null, words);
        IslandWorld.Use(new IslandWorld());
        BrokenCliffsStep.On = CliffLayersSwitch.On = true;
    }

    [SetUp]
    public void AsPlayed()
    {
        given = (string[])Given.GetValue(null);
        before = IslandWorld.Current;
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Folder();
        With(PlankRaised.AsPlayed);
    }

    [TearDown]
    public void AsItWas()
    {
        BrokenCliffsStep.On = CliffLayersSwitch.On = false;
        BrokenCliffsStep.Folder = null;
        CliffsHanded.AnsweredBy(null);
        MadeIslands.Stop();
        IslandWorld.Use(before);
        Given.SetValue(null, given);
    }

    [TestCaseSource(nameof(Which))]
    public void EachHoldsOneOnItsDrawnRock(int k)
    {
        var place = PlankPlaces.All[k];
        var island = PlankRaised.Of(place);
        var rock = (IslandCliffs)island.Of<BrokenCliffsStep.Made>().rock;
        var hewn = island.Of<PlankWalkStep.Made>().hewn;
        Assert.IsNotNull(hewn?.walk, "the walk is laid as the rock is worked out");
        Assert.IsNull(PlankTried.Of(hewn, PlankRaised.Solid(rock.cliffs), out string said));
        TestContext.Out?.WriteLine($"{place.world}:{place.key} {said}");
        foreach (int level in new[] { CliffKey.Near, CliffKey.Finest })
        {
            Assert.IsNull(PlankRaised.InTheWay(rock, hewn, level, out int asked), $"at {CliffKey.CellOf(level)} m a cube");
            Assert.Greater(asked, 1000);
        }
    }

    [Test]
    public void WithTheSwitchOffTheIslandIsAsBefore()
    {
        var place = PlankPlaces.All[0];
        With(PlankRaised.AsPlayed.Where(w => w != PlankPlaces.Asked).ToArray());
        var island = PlankRaised.Of(place);
        Assert.IsNull(island.Of<PlankWalkStep.Made>().hewn);
        Assert.IsNull(((IslandCliffs)island.Of<BrokenCliffsStep.Made>().rock).cliffs.cuts);
    }

    [Test]
    public void ThePiecesOfAWalkAreMadeInThreeForms()
    {
        var island = PlankRaised.Of(PlankPlaces.All[0]);
        RaisingStep.ByMake.First(s => s is PlankWalkStep).Make(island);
        var g = island.Of<PlankWalkStep.Made>();
        int near = g.near.Sum(p => p.tris.Count) / 3, middle = g.middle.Sum(p => p.tris.Count) / 3, far = g.far.tris.Count / 3;
        TestContext.Out?.WriteLine($"triangles: {near} near, {middle} farther, {far} from the sea; the stair {g.near[^3..].Sum(p => p.tris.Count) / 3}; one stands on {g.solid.tris.Count / 3}");
        Assert.Less(far, 900);
        Assert.Less(middle, 16000);
        Assert.Less(near, 110000);
        Assert.LessOrEqual(g.hewn.walk.beams.Count, 64, "the shader is told how far 64 beams sink");
        Assert.IsTrue(g.solid.at.All(p => p.y > PlankStair.LandingUp - 1f));
        Assert.Less((PlankWalkStep.OnTheChain(g.chain, g.chain[20] + Vector3.up * 0.4f) - g.chain[20]).magnitude, 0.45f);
    }
}
