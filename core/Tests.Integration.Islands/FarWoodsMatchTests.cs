// An island's far shape against the island it stands for (643): no more trees than the raised island has where the count can be known, and those where the island's are; no crown far taller than its tree; the broken rock's own heights from the start; the great stones of a ridge there from afar; a tower as broad at its head from afar as it is, and no tree see-through for long while the island takes its far shape's place (657).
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
        IslandFar.Own = HomeFar.OrTheDoors;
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
        IslandFar.Own = null;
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
                known += Mathf.Abs(top - first.rockAfar.Found.Stands(new Vector2(x, z), drawn));
                asked++;
            }
        TestContext.Out?.WriteLine($"{key}: {asked} places in the broken rock; the old far shape {smooth / asked:0.00} m off, the new {known / asked:0.00} m");
        Assert.That(asked, Is.GreaterThan(50));
        Assert.That(known, Is.LessThan(MassesLeft * smooth));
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

    const int Birds = 539164656, Dolerite = 538378352, Granite = 537460768;

    static ForestFar.Shape FromAfar(MadeIslands source, int key, bool withoutColumns)
    {
        var field = typeof(CommandLine).GetField("given", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        var before = field.GetValue(null);
        field.SetValue(null, withoutColumns ? new[] { "Boat", NoColumnsSwitch.Asked } : new[] { "Boat" });
        try
        {
            var p = IslandLayout.All(Seed, IslandWorld.Current.HandMade(Seed)).First(i => i.key == key);
            var plan = MadeIslands.CoarseOf(p, source.SettledOf(Seed, p).shape);
            plan.rockAfar = new RockAsked();
            CliffsHanded.LookedAtFromAfar(plan, Seed);
            return IslandFar.Make(new IslandSeen(plan), new List<IslandSeen.Palm>(), Seed);
        }
        finally { field.SetValue(null, before); }
    }

    static HashSet<(Vector3, Vector3)> Open(Vector3[] at, IEnumerable<int> tris)
    {
        var open = new HashSet<(Vector3, Vector3)>();
        var t = tris.ToArray();
        for (int k = 0; k < t.Length; k++)
        {
            Vector3 a = at[t[k]], b = at[t[k - k % 3 + (k + 1) % 3]];
            if (!open.Remove((b, a))) open.Add((a, b));
        }
        return open;
    }

    static float Off(Vector3 p, Vector3 a, Vector3 b) => (a + (b - a) * Mathf.Clamp01(Vector3.Dot(p - a, b - a) / (b - a).sqrMagnitude) - p).magnitude;

    [TestCase(Birds)]
    [TestCase(Dolerite)]
    [TestCase(Granite)]
    public void TheFinerNetOfTheBrokenRockLeavesNoGap(int key)
    {
        var plain = FromAfar(source, key, false);
        var shape = FromAfar(source, key, true);
        TestContext.Out?.WriteLine($"{key}: {plain.tris.Length / 3} triangles with columns, {shape.tris.Length / 3} without, {shape.verts.Length - shape.n * shape.n} corners more");
        Assert.That(plain.finer, Is.Null);
        Assert.That(shape.finer, Is.Not.Null);
        var net = Open(shape.verts, shape.tris.Take(shape.tris.Length - shape.finer.Length)).GroupBy(e => (Mathf.FloorToInt(e.Item1.x / 40f), Mathf.FloorToInt(e.Item1.z / 40f))).ToDictionary(g => g.Key, g => g.ToList());
        int gaps = 0;
        foreach (var (a, b) in Open(shape.verts, shape.finer))
        {
            var middle = (a + b) * 0.5f;
            if (Mathf.Max(a.y, b.y) <= IslandFar.DryFrom) continue;
            int i = Mathf.FloorToInt(middle.x / 40f), j = Mathf.FloorToInt(middle.z / 40f);
            if (!Enumerable.Range(0, 9).Any(c => net.TryGetValue((i + c % 3 - 1, j + c / 3 - 1), out var some) && some.Any(e => Off(middle, e.Item1, e.Item2) < 0.02f))) gaps++;
        }
        Assert.That(gaps, Is.Zero);
    }

    [TestCase(Jungle)]
    [TestCase(Pines)]
    public void ATowerKeepsItsBroadHeadFromAfar(int key)
    {
        var placed = source.PlacedIn(Seed).Find(p => p.key == key);
        var whole = source.WholeOf(Seed, placed);
        var raised = new RaisedIsland(whole, Seed);
        CliffsHanded.LookedAtFromAfar(whole, Seed);
        foreach (var step in RaisingStep.ByMake) step.Make(raised);
        var (rocks, outline, wide, farWide) = FarRocksSaid.Told(raised, whole, Seed);
        TestContext.Out?.WriteLine($"{key}: {rocks} lone rocks, their outline {outline:0.00} dots off at 2.2 km, {wide:0.0} m wide three quarters up and {farWide:0.0} m from afar");
        Assert.That(rocks, Is.GreaterThan(5));
        Assert.That(outline, Is.LessThan(1.15f));
        Assert.That(farWide, Is.EqualTo(wide).Within(0.1f * wide));
    }

    [Test]
    public void ATreeGoesWithItsTrunkAtAMomentOfItsOwnAfterTheGround()
    {
        var shape = IslandFar.For(new IslandSeen(all[Jungle].raised.plan), Seed);
        int grid = shape.n * shape.n;
        for (int k = 0; k < grid; k++) Assert.That(shape.lets[k].y, Is.EqualTo(0f));
        var moments = new HashSet<float>();
        for (int k = 0; k < shape.things.Length; k += 3)
        {
            float goes = shape.lets[shape.things[k]].y;
            Assert.That(goes, Is.InRange(FarWoods.GoesLast, FarWoods.GoesFirst));
            Assert.That((shape.lets[shape.things[k + 1]].y, shape.lets[shape.things[k + 2]].y), Is.EqualTo((goes, goes)));
            moments.Add(goes);
        }
        Assert.That(moments.Count, Is.GreaterThan(50));
        for (int k = 1; k < shape.crownOf.Length; k++)
            if (shape.crownOf[k - 1] >= 0 && shape.crownOf[k] == shape.crownOf[k - 1]) Assert.That(shape.lets[grid + k].y, Is.EqualTo(shape.lets[grid + k - 1].y));
    }
}
