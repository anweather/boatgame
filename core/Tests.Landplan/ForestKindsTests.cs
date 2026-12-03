// The forest island's own trees (B213, ForestTrees.Habitat): pines on the high dry ground and the sea cliffs' tops, spruces in the damp valley by the stream, aspens in stands, the growth under them thicker where the canopy is open; B152's resin trees and windfalls keep their places in the list; counts by kind, height and wetness.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ForestKindsTests
{
    [Test]
    public void EachKindWhereItWouldGrow()
    {
        var plan = IslandPlan.Forest(1);
        var t = plan.tall;
        var trees = ForestTrees.Place(plan);
        float top = Mathf.Max(t.highest, 1f);
        TestContext.Out?.WriteLine("kind | count | in the valley (wet) | on the high ground (over 0.55 of the peak) | median height m");
        foreach (ForestTrees.Kind kind in System.Enum.GetValues(typeof(ForestTrees.Kind)))
        {
            var of = trees.Where(k => k.kind == kind).ToList();
            int wet = of.Count(k => ForestTrees.FromPolyline(plan.centre + k.Local, t.stream) < ForestTrees.ValleyReach);
            int high = of.Count(k => k.foot.y / top > ForestTrees.RidgeFrom);
            float median = of.Count > 0 ? of.Select(k => k.height).OrderBy(h => h).ElementAt(of.Count / 2) : 0f;
            TestContext.Out?.WriteLine($"{kind,-8} | {of.Count,5} | {wet,5} | {high,5} | {median:0.0}");
        }
        var pines = trees.Where(k => k.kind == ForestTrees.Kind.Pine).ToList();
        var spruces = trees.Where(k => k.kind == ForestTrees.Kind.Spruce).ToList();
        Assert.That(pines.Count, Is.GreaterThan(100));
        Assert.That(spruces.Count, Is.GreaterThan(20));
        Assert.That(trees.Count(k => k.kind == ForestTrees.Kind.Aspen), Is.GreaterThan(100));
        Assert.That(spruces.All(k => ForestTrees.FromPolyline(plan.centre + k.Local, t.stream) < ForestTrees.ValleyReach), "spruces by the stream");
        Assert.That(trees.Count(k => ForestTrees.Low(k.kind)), Is.GreaterThan(2000), "growth under the trees");
    }

    [Test]
    public void ResinTreesAndWindfallsKeepTheirPlaces()
    {
        var plan = IslandPlan.Forest(1);
        var trees = ForestTrees.Place(plan);
        var logs = ForestTrees.Windfalls(plan);
        Assert.That(logs.Count, Is.GreaterThan(0));
        foreach (var l in logs) Assert.That(trees.Any(k => k.kind == ForestTrees.Kind.Windfall && (k.foot - l.foot).sqrMagnitude < 1e-4f), "the windfall B152's log lies beside");
        Assert.That(trees.Take(trees.FindIndex(k => k.kind != ForestTrees.Kind.Resin)).All(k => k.kind == ForestTrees.Kind.Resin), "resin trees first, as before");
    }
}
