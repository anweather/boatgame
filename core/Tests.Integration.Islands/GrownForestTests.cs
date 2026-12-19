// The grown home island's forest (C159): trees on the wet side, the stream banks and up to the cloud's edge, none on today's kept ground, the beach or a stream's bed, the lee thin, and a walk up from the village passing from the gardens through forest to the cloud forest.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GrownForestTests
{
    static readonly Dictionary<int, (IslandPlan plan, List<ForestTrees.Tree> trees)> made = new();


    static (IslandPlan plan, List<ForestTrees.Tree> trees) Grown(int seed)
    {
        lock (made)
        {
            if (made.TryGetValue(seed, out var d)) return d;
            var plan = IslandPlan.MakeGrownHome(seed);
            var heights = BeachPlants.Heights(plan, out int n, out float step);
            var trees = GrownForest.Place(plan, heights, n, step);
            d = (plan, trees);
            made[seed] = d;
            return d;
        }
    }

    static IEnumerable<ForestTrees.Tree> Tall(List<ForestTrees.Tree> t) => t.Where(x => x.kind == ForestTrees.Kind.Timber);

    [TestCase(1), TestCase(13)]
    public void ThereIsAForestAndItIsTheSameEachTime(int seed)
    {
        var (plan, trees) = Grown(seed);
        TestContext.Out?.WriteLine($"seed {seed}: {Tall(trees).Count()} trees, {trees.Count - Tall(trees).Count()} under them");
        Assert.Greater(Tall(trees).Count(), 1500);
        Assert.LessOrEqual(Tall(trees).Count(), GrownForest.Most);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var again = GrownForest.Place(plan, heights, n, step);
        Assert.AreEqual(trees.Count, again.Count);
        for (int i = 0; i < trees.Count; i += 97) Assert.AreEqual(trees[i].foot, again[i].foot);
    }

    [TestCase(1), TestCase(13)]
    public void NoneStandOnTheKeptGroundTheBeachOrAStreamsBed(int seed)
    {
        var (plan, trees) = Grown(seed);
        var g = plan.Grown;
        foreach (var t in trees)
        {
            var xz = plan.centre + t.Local;
            Assert.IsFalse(GrownForest.OnKeptGround(g, xz, GrownForest.KeptClear - 1f), $"seed {seed}: a {t.kind} on today's kept ground at {xz}");
            Assert.GreaterOrEqual(plan.Height(xz), GrownForest.Lowest - 0.01f, $"seed {seed}: a {t.kind} on the beach at {xz}");
            Assert.GreaterOrEqual(g.StreamDistance(xz), GrownForest.StreamClear - 0.01f, $"seed {seed}: a {t.kind} in a stream at {xz}");
            float h = plan.Height(xz);
            Assert.Greater(h, GrownForest.Lowest - 0.01f);
        }
    }

    [TestCase(1), TestCase(13)]
    public void OnlyBroadleafTreesBushesAndFernsNoConifers(int seed)
    {
        var (_, trees) = Grown(seed);
        var kinds = trees.Select(t => t.kind).Distinct().OrderBy(k => k).ToArray();
        CollectionAssert.AreEquivalent(new[] { ForestTrees.Kind.Timber, ForestTrees.Kind.Bush, ForestTrees.Kind.Fern }, kinds);
    }

    [Test]
    public void ThePlantsInAStreamAreTakenOutAndThoseBesideItStay()
    {
        var (plan, _) = Grown(1);
        var g = plan.Grown;
        var zones = new GrownForest.Zones(plan);
        var stream = g.streams.OrderByDescending(s => s.at.Count).First();
        var pieces = new List<Vector2> { stream.at[stream.at.Count / 4] - plan.centre, stream.at[stream.at.Count / 4] + new Vector2(30f, 30f) - plan.centre };
        GrownForest.OutOfTheStreams(plan, zones, pieces, p => p);
        Assert.AreEqual(1, pieces.Count, "the one in the water goes, the one 40 m off stays");
        Assert.AreEqual(stream.at[stream.at.Count / 4] + new Vector2(30f, 30f) - plan.centre, pieces[0]);
    }

    [TestCase(1), TestCase(13)]
    public void TheWetSideIsForestAndTheLeeThin(int seed)
    {
        var (plan, trees) = Grown(seed);
        var g = plan.Grown;
        var byZone = new Dictionary<GrownZone, int>();
        foreach (var t in Tall(trees))
        {
            var z = g.Zone(plan.centre + t.Local);
            byZone[z] = byZone.TryGetValue(z, out int c) ? c + 1 : 1;
        }
        int Of(GrownZone z) => byZone.TryGetValue(z, out int c) ? c : 0;
        TestContext.Out?.WriteLine($"seed {seed}: " + string.Join(", ", byZone.OrderBy(k => k.Key).Select(k => $"{k.Key} {k.Value}")));
        Assert.Greater(Of(GrownZone.Lowland) + Of(GrownZone.StreamBank) + Of(GrownZone.Montane), 1000);
        Assert.Greater(Of(GrownZone.CloudForest), 50);
        Assert.Less(Of(GrownZone.DryLee), (Of(GrownZone.Lowland) + Of(GrownZone.Montane)) / 4);
    }

    [TestCase(1), TestCase(13)]
    public void TheVillageHasClearedTheForestRoundItAndThinnedItBeyond(int seed)
    {
        var (plan, trees) = Grown(seed);
        float From(ForestTrees.Tree t) => (plan.centre + t.Local - plan.village).magnitude;
        Assert.That(Tall(trees).Where(t => From(t) < GrownForest.VillageClear), Is.Empty);
        int thin = Tall(trees).Count(t => From(t) >= GrownForest.VillageClear && From(t) < GrownForest.VillageThin);
        int beyond = Tall(trees).Count(t => From(t) >= GrownForest.VillageThin && From(t) < 2f * GrownForest.VillageThin - GrownForest.VillageClear);
        TestContext.Out?.WriteLine($"seed {seed}: {thin} trees in the thinned band, {beyond} in the band beyond it");
        Assert.Less(thin, beyond);
    }

    [TestCase(1), TestCase(13)]
    public void WalkingUpAValleyFromTheVillagePassesThroughForestToTheCloud(int seed)
    {
        var (plan, trees) = Grown(seed);
        var g = plan.Grown;
        var stream = g.streams.OrderByDescending(s => s.at.Count).First();
        var near = new HashSet<long>();
        foreach (var t in Tall(trees)) near.Add(Key(plan.centre + t.Local));
        var seen = new List<GrownZone>();
        bool forest = false, cloud = false;
        for (int k = stream.at.Count - 1; k >= 0; k--)
        {
            var at = stream.at[k];
            var z = g.Zone(at);
            if (seen.Count == 0 || seen[^1] != z) seen.Add(z);
            if (!forest && WoodsBeside(near, at)) forest = true;
            if (forest && z == GrownZone.CloudForest) cloud = true;
        }
        TestContext.Out?.WriteLine($"seed {seed}: up the longest stream: {string.Join(" > ", seen)}");
        Assert.IsTrue(forest, "forest beside the stream on the way up");
        Assert.IsTrue(cloud || seen.Contains(GrownZone.Top) || seen.Contains(GrownZone.Montane), "the way up reaches the high forest");
    }

    static bool WoodsBeside(HashSet<long> near, Vector2 at)
    {
        int found = 0;
        for (int dx = -2; dx <= 2; dx++)
            for (int dz = -2; dz <= 2; dz++)
                if (near.Contains(Key(at + new Vector2(dx, dz) * 10f))) found++;
        return found >= 4;
    }

    static long Key(Vector2 xz) => ((long)Mathf.FloorToInt(xz.x / 10f) << 32) ^ (uint)Mathf.FloorToInt(xz.y / 10f);
}
