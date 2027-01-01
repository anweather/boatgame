// The plank walks of the game (703) on the rock as it is raised and drawn for a player: on every island that has one the walk is laid, its stair, niche and hollow are truly cut out of the skin one sees and stands on, everybody goes from the landing to the bell and back, whoever steps off anywhere falls clear of the rock and is soon back on the landing, and nothing of the rock comes through the boards. An island without one, and every island with the switch off, is the same as before.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts the game's words and its own islands' world in place, which every island fixture reads")]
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

    static void With(params string[] words)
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
        With(PlankRaised.AsPlayed.Append(HeapsSwitch.Asked).ToArray());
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
    public void NoLooseStoneHangsWhereTheRockFellAway()
    {
        bool was = UnderfootLook.On;
        UnderfootLook.On = true;
        var island = PlankRaised.Of(PlankPlaces.All.First(p => p.world == 1 && p.key == 537067584), true);
        UnderfootLook.On = was;
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        bool Held(Vector3 v) => new[] { Vector3.zero, Vector3.right, Vector3.left, Vector3.forward, Vector3.back }.Select(w => v + w * 0.5f).Any(p => !rock.InHole(p.x, p.z) || v.y - rock.TopAt(p.x, p.z, v.y + 0.5f) < 1f);
        var stones = new List<Vector3>();
        foreach (var eye in new[] { new Vector2(99.9f, 280.6f), new Vector2(99.9f, 290f) }) stones.AddRange(island.Of<UnderfootStep.Made>().bits.Round(eye).verts);
        Assert.Greater(stones.Count, 300);
        Assert.IsEmpty(stones.Where(v => !Held(v)).Select(v => $"{v.x:0} {v.y:0} {v.z:0} over {rock.TopAt(v.x, v.z, v.y + 0.3f):0.0}").Distinct(), "a loose stone in the air");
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

    static RaisedIsland Come(PlankPlace place)
    {
        With(PlankRaised.AsPlayed.Append(HeapsSwitch.Asked).ToArray());
        var island = PlankRaised.Of(place, true);
        island.Of<BrokenCliffsStep.Made>().later?.Begin().Wait();
        RaisingStep.TakeAllBack(island);
        WorkKept.Written();
        return island;
    }

    [Test]
    public void WhoeverComesAgainFindsTheSameWalkInTheSameRock()
    {
        string folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "plank-kept-" + System.Guid.NewGuid().ToString("N"));
        RockKept.Folder = folder;
        WorkKept.CodeFrom(() => "the tests");
        try
        {
            var place = PlankPlaces.All[0];
            RaisedIsland first = Come(place), again = Come(place);
            Assert.IsFalse(first.Of<BrokenCliffsStep.Made>().read);
            Assert.IsTrue(again.Of<BrokenCliffsStep.Made>().read, "the second time the rock is read from its file");
            var (a, b) = (first.Of<PlankWalkStep.Made>(), again.Of<PlankWalkStep.Made>());
            Assert.AreEqual(a.solid.at, b.solid.at);
            for (int k = 0; k < a.near.Length; k++) Assert.AreEqual(a.near[k].at, b.near[k].at, $"stretch {k}");
            Assert.AreEqual(a.hewn.walk.niche.along, b.hewn.walk.niche.along);
            var rock = (IslandCliffs)again.Of<BrokenCliffsStep.Made>().rock;
            Assert.IsNull(PlankRaised.InTheWay(rock, b.hewn, CliffKey.Near, out _));
        }
        finally
        {
            WorkKept.CodeFrom(null);
            RockKept.Folder = null;
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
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
        var stands = g.hewn.walk.line.Place(g.hewn.walk.length - 0.5f, g.hewn.walk.Tread(g.hewn.walk.length - 0.5f) + 1.65f, g.hewn.walk.Outer(g.hewn.walk.length - 0.5f) - 0.5f);
        Assert.Less((stands - g.rope).magnitude, 1.6f, "the bell's rope is in reach of whoever stands on the stage");
        Assert.Less((PlankWalkStep.OnTheChain(g.chain, g.chain[20] + Vector3.up * 0.4f) - g.chain[20]).magnitude, 0.45f);
    }
}
