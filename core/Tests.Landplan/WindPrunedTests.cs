// The wind that blows most keeps the trees on a rim low (#1745, WindPruned): lower the harder they are blown on, tall in the lee and in a hollow, all leaning away from the wind; nothing sheltered changed; the same places in every world; and the straight tall trees and the logs a mast is made of still there on twenty worlds.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, NUnit.Framework.Property("Alone", "turns TrueSize on and off")]
public class WindPrunedTests
{
    static readonly Vector2 West = new(-1f, 0f);

    [TearDown]
    public void AsBefore() => TrueSize.On = false;

    static float Table(Vector2 p) => p.x < 0f ? -5f : 200f;

    static float Hill(Vector2 p) => p.x < 0f ? -5f : Mathf.Max(80f - Mathf.Abs(p.x - 200f) * 0.4f, 2f);

    static float Bay(Vector2 p) => p.x < 0f ? -3f : 6f;

    [Test]
    public void OnARimATreeIsThreeToNineMetresAndInTheLeeAsTallAsItWas()
    {
        float rim = WindPruned.Blown(Table, new Vector2(8f, 0f), West), lee = WindPruned.Blown(Hill, new Vector2(300f, 0f), West), cape = WindPruned.Blown(Bay, new Vector2(12f, 0f), West), inland = WindPruned.Blown(Bay, new Vector2(400f, 0f), West);
        TestContext.Out.WriteLine($"rim {rim:0.00}, lee {lee:0.00}, cape {cape:0.00}, low and far inland {inland:0.00}");
        for (float own = 0f; own <= 1f; own += 0.25f)
            Assert.That(22f * WindPruned.Kept(22f, rim, own), Is.InRange(3f, 9f), $"own {own}");
        Assert.AreEqual(1f, WindPruned.Kept(30f, lee, 0.5f), "in the lee nothing is taken");
        Assert.Greater(cape, 0.35f, "a low cape is a sign too");
        Assert.Less(inland, 0.25f, "and far from the sea it is hardly felt");
        Assert.Greater(22f * WindPruned.Kept(22f, inland, 0.3f), 18f);
    }

    [Test]
    public void TheHarderTheWindTheLowerTheTreeAndTheMoreItLeans()
    {
        float tall = 99f, lean = -1f;
        for (float blown = 0.15f; blown <= 1f; blown += 0.05f)
        {
            float now = 25f * WindPruned.Kept(25f, blown, 0.5f), leans = WindPruned.Leaned(Vector3.up, blown, West).x;
            Assert.Less(now, tall);
            Assert.Greater(leans, lean, "away from the west");
            (tall, lean) = (now, leans);
        }
        Assert.AreEqual(Vector3.up, WindPruned.Leaned(Vector3.up, 0.05f, West));
    }

    [Test]
    public void ThePlacedTreeIsATableThatRisesToLeeward()
    {
        var along = WindPruned.Leaned(Vector3.up, 1f, West);
        var m = WindPruned.Placed(Vector3.zero, 40f, along, 0.4f, 0.2f, 1f);
        var top = m.MultiplyPoint3x4(new Vector3(0f, 30f, 0f));
        Assert.Greater(top.x, 2f);
        Assert.AreEqual(0f, top.z, 1e-3f);
        float a = 40f * Mathf.Deg2Rad;
        var lee = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 7f;
        Assert.Greater(m.MultiplyPoint3x4(lee).y, 0.5f, "the leeward side is the higher");
        Assert.AreEqual(2.8f, m.MultiplyPoint3x4(lee).x, 1e-3f);
    }

    [Test]
    public void HomeKeepsItsWoodAndOnlyTheCapesOutermostRowBends([Values(1, 2, 3, 4)] int seed)
    {
        List<PlantedPiece> Laid(bool on, out IslandPlan plan)
        {
            TrueSize.On = on;
            var world = new IslandWorld();
            world.PlantHome(true);
            plan = world.Home(seed);
            var heights = BeachPlants.Heights(plan, out int n, out float step);
            return IslandPlanting.Lay(plan.planted, null, heights, n, step, plan.half, new List<Vector3>(), false).pieces;
        }
        List<PlantedPiece> was = Laid(false, out var before), now = Laid(true, out var plan);
        Assert.AreEqual(was.Count, now.Count, "no tree is left out and none is added");
        var bent = Enumerable.Range(0, now.Count).Where(k => !now[k].Equals(was[k])).ToList();
        foreach (int k in bent) TestContext.Out.WriteLine($"{now[k].kind} {now[k].shape} at {now[k].at}, from {plan.planted.home.rimWind}, blown {now[k].blown:0.00}, high {was[k].high:0.00} to {now[k].high:0.00}");
        TestContext.Out.WriteLine($"{now.Count} plants, {bent.Count} trees bent");
        Assert.That(bent.Count, Is.InRange(seed == 2 ? 10 : WindSign.Most, WindSign.Most), "a sign, and small; the second world's windward capes hold few trees");
        var away = -plan.planted.home.rimWind.normalized;
        foreach (int k in bent)
        {
            var (a, b) = (was[k], now[k]);
            Assert.AreEqual((a.kind, a.shape, a.at, a.size, a.turn, a.stem), (b.kind, b.shape, b.at, b.size, b.turn, b.stem), "it stands where it stood");
            Assert.AreEqual(0f, b.sunk, "and no roof closes over home");
            Assert.LessOrEqual(b.high, a.high);
            Assert.Greater(Vector2.Dot(new Vector2(b.up.x, b.up.z), away), 0.1f, "away from the wind");
        }
        Assert.AreEqual(PalmGroves.Place(before, seed), PalmGroves.Place(plan, seed), "the palms stand as they stood");
        Assert.AreEqual(Vector2.zero, plan.wind, "nothing else on home is bent by the wind");
    }

    [Test]
    public void TheRowIsTheEdgeOfTheCapeFarthestToWindward()
    {
        var trees = new List<WindSign.Stands>();
        void Stand(float x, float z, float ashore, float blown = 0.9f) => trees.Add(new WindSign.Stands { at = new Vector2(x, z), blown = blown, ashore = ashore, index = trees.Count });
        for (int k = 0; k < 100; k++) Stand(k * 2f, k * 5f, 20f);
        Stand(4f, 0f, 90f);
        Stand(-30f, 0f, 20f, 0.3f);
        CollectionAssert.AreEqual(Enumerable.Range(0, WindSign.Most), WindSign.Row(trees, West), "not who stands inland nor in the lee");
        Assert.IsEmpty(WindSign.Row(new List<WindSign.Stands>(), West));
    }

    [Test, Category("Long")]
    public void TwentyWorldsKeepTheirPlacesAndTheirMasts()
    {
        var lines = new string[20];
        var faults = new string[20];
        for (int on = 0; on < 2; on++)
        {
            TrueSize.On = on == 1;
            Parallel.For(0, 20, new ParallelOptions { MaxDegreeOfParallelism = 3 }, k => Made[on, k] = ForestTrees.Place(new IslandWorld().Forest(k + 1)));
        }
        for (int k = 0; k < 20; k++)
        {
            List<ForestTrees.Tree> was = Made[0, k], now = Made[1, k];
            var plan = new IslandWorld().Forest(k + 1);
            Assert.AreEqual(was.Select(t => (t.foot, t.kind)), now.Select(t => (t.foot, t.kind)), $"seed {k + 1}: the same places");
            Assert.AreEqual(was.Where(t => t.kind == ForestTrees.Kind.Windfall), now.Where(t => t.kind == ForestTrees.Kind.Windfall), "the logs lie as they lay");
            bool Mast(ForestTrees.Tree t) => t.kind is ForestTrees.Kind.Timber or ForestTrees.Kind.Pine && t.height >= 20f && t.lean < 5f;
            int before = was.Count(Mast), left = now.Count(Mast), near = now.Count(t => Mast(t) && (plan.centre + t.Local - plan.tall.landing).magnitude < 250f);
            var blown = now.Where(t => t.blown > 0.4f && !ForestTrees.Low(t.kind)).ToList();
            var toward = -plan.wind.normalized;
            int away = blown.Count(t => Vector2.Dot(new Vector2(t.tip.x - t.foot.x, t.tip.z - t.foot.z), toward) > 0f);
            TestContext.Out.WriteLine($"seed {k + 1}: {was.Count(t => ForestTrees.Standing(t.kind))} trees, fit for a mast {before} before, {left} now, {near} within 250 m of the landing; {blown.Count} on the wind, {away} lean away from it, middle height {(blown.Count == 0 ? 0f : blown.OrderBy(t => t.height).ElementAt(blown.Count / 2).height):0.0} m");
            Assert.GreaterOrEqual(near, 40, $"seed {k + 1}: masts by the landing");
            Assert.GreaterOrEqual(away, blown.Count * 0.98f, $"seed {k + 1}");
        }
    }

    static readonly List<ForestTrees.Tree>[,] Made = new List<ForestTrees.Tree>[2, 20];
}
