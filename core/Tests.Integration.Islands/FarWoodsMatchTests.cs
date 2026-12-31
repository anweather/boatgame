// An island's far shape against the island it stands for (643): no more trees than the raised island has where the count can be known, and those where the island's are; no crown far taller than its tree; the broken rock's own heights from the start; the rock laid with what the far shape had already found is the rock laid without it, bit for bit; the great stones of a ridge there from afar.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source) and turns the broken cliffs on, which every island fixture reads")]
public class FarWoodsMatchTests
{
    const int Seed = 1, Jungle = 536936432, Pines = 537460770, Thorn = 537329568;
    const float NearTo = 3f, KnownBefore = 1.5f, MassesLeft = 0.85f;

    (bool cut, bool planted, bool broken, bool layers, bool old, string folder) was;
    MadeIslands source;
    readonly Dictionary<int, (PlacedIsland placed, RaisedIsland raised, IslandPlan first)> all = new();

    static string Walls()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
            if (Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName) is var at && Directory.Exists(at)) return at;
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    [OneTimeSetUp]
    public void AsPlayed()
    {
        was = (CutLeaves.On, IslandPlantsSwitch.On, BrokenCliffsStep.On, CliffLayersSwitch.On, IslandWorld.Current.OldLand, BrokenCliffsStep.Folder);
        CutLeaves.On = IslandPlantsSwitch.On = BrokenCliffsStep.On = CliffLayersSwitch.On = IslandWorld.Current.OldLand = true;
        BrokenCliffsStep.Folder = Walls();
        CliffsAnswered.Fill();
        CliffsHanded.SeenBy(BrokenCliffsStep.FromAfar);
        PlanFacesFilled.Fill();
        source = MadeIslands.Use();
        foreach (int key in new[] { Jungle, Pines, Thorn })
        {
            var p = IslandLayout.All(Seed, IslandWorld.Current.HandMade(Seed)).First(i => i.key == key);
            var raised = new RaisedIsland(source.WholeOf(Seed, p), Seed);
            CliffsHanded.LookedAtFromAfar(raised.plan, Seed);
            foreach (var step in RaisingStep.ByMake) step.Make(raised);
            var (shape, sites) = source.SettledOf(Seed, p);
            var first = MadeIslands.CoarseOf(p, shape);
            IslandPlantsHanded.FillFromAfar(first, shape, Seed, (MadeGround)first.made, sites);
            first.rockAfar = new RockAsked();
            CliffsHanded.LookedAtFromAfar(first, Seed);
            all[key] = (p, raised, first);
        }
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        MadeIslands.Stop();
        CliffsHanded.AnsweredBy(null);
        CliffsHanded.SeenBy(null);
        (CutLeaves.On, IslandPlantsSwitch.On, BrokenCliffsStep.On, CliffLayersSwitch.On, IslandWorld.Current.OldLand, BrokenCliffsStep.Folder) = was;
    }

    static List<PlantedPiece> Trees(RaisedIsland raised) => raised.Of<IslandPlantsStep.Made>().planting.pieces.Where(p => PlantedCrowns.Leaf(p.kind).a > 0f).ToList();

    [TestCase(Jungle)]
    [TestCase(Pines)]
    [TestCase(Thorn)]
    public void NoMoreTreesFromAfarThanTheIslandEndsWith(int key)
    {
        var (_, raised, first) = all[key];
        var near = Trees(raised);
        foreach (var (plan, most) in new[] { (first, KnownBefore), (raised.plan, 1.1f) })
        {
            var far = PlantedCrowns.Of(plan);
            int same = far.Count(c => near.Any(p => (p.Local - c.at).magnitude < NearTo));
            TestContext.Out?.WriteLine($"{key}: {far.Count} from afar, {near.Count} on the island, {same} of them the same");
            Assert.That(far.Count, Is.LessThanOrEqualTo(near.Count * most));
            Assert.That(same, Is.GreaterThan(0.65f * near.Count));
        }
    }

    [TestCase(Jungle)]
    [TestCase(Thorn)]
    public void TheRocksOwnMassesStandFromTheStart(int key)
    {
        var (_, raised, first) = all[key];
        var rock = (IslandCliffs)raised.Of<BrokenCliffsStep.Made>().rock;
        float half = first.half, smooth = 0f, known = 0f;
        int asked = 0;
        for (float z = -half; z < half; z += 7f)
            for (float x = -half; x < half; x += 7f)
            {
                if (!rock.InHole(x, z)) continue;
                float top = rock.TopAt(x, z), drawn = rock.Drawn(x, z);
                smooth += Mathf.Abs(top - drawn);
                known += Mathf.Abs(top - drawn - first.rockAfar.Found.Off(new Vector2(x, z)));
                asked++;
            }
        TestContext.Out?.WriteLine($"{key}: {asked} places in the broken rock; the old far shape {smooth / asked:0.00} m off, the new {known / asked:0.00} m");
        Assert.That(asked, Is.GreaterThan(50));
        Assert.That(known, Is.LessThan(MassesLeft * smooth));
    }

    [Test]
    public void TheRockIsTheSameWithWhatTheFarShapeFound()
    {
        var (_, raised, _) = all[Jungle];
        BrokenCliffs Laid(BrokenCliffs before) => new(raised.heights, raised.n, raised.step, raised.plan.half, 7, WallSets.Of(BrokenCliffsStep.Folder, RockKind.Basalt.name), page: LayerPage.BasaltFlows, before: before);
        var early = new BrokenCliffs(raised.heights, raised.n, raised.step, raised.plan.half, 7, WallSets.Of(BrokenCliffsStep.Folder, RockKind.Basalt.name), page: LayerPage.BasaltFlows, fromAfar: true);
        var seen = new BrokenCliffs.Seen();
        for (float x = -raised.plan.half; x < raised.plan.half; x += 9f)
            if (early.InHole(x, x)) early.TopFromAfar(x, x, seen);
        BrokenCliffs a = Laid(null), b = Laid(early);
        int asked = 0;
        for (float z = -raised.plan.half; z < raised.plan.half; z += 5f)
            for (float x = -raised.plan.half; x < raised.plan.half; x += 5f)
            {
                Assert.That(b.InHole(x, z), Is.EqualTo(a.InHole(x, z)));
                if (!a.InHole(x, z)) continue;
                Assert.That(b.TopAt(x, z), Is.EqualTo(a.TopAt(x, z)));
                asked++;
            }
        Assert.That(asked, Is.GreaterThan(100));
        Assert.That(b.GroundTaken(early), Is.True, "what it found is taken over");
    }

    [Test]
    public void ARidgeOfGreatStonesStandsFromAfar()
    {
        var (_, raised, first) = all[Thorn];
        var near = raised.Of<RocksStep.Made>().rocks.rocks.Where(r => r.size.x >= BouldersAfar.Widest).ToList();
        var far = BouldersAfar.Of(first, PlantedCrowns.Of(first).ConvertAll(c => c.at));
        int same = near.Count(r => far.Any(s => new Vector2(s.heap.top.x - r.at.x, s.heap.top.z - r.at.z).magnitude < 1f));
        TestContext.Out?.WriteLine($"{far.Count} great stones from afar, {near.Count} on the island, {same} the same");
        Assert.That(same, Is.GreaterThan(0.75f * near.Count));
    }
}
