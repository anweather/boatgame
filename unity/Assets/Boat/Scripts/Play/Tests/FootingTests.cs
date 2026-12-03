using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using UnityEngine;

// The pace on foot (B100, B245) without Play mode: no ground slows you (the path, grass, plants and rock all walk at the walking pace); a gentle grade up costs nothing and the steepest at most 5%; down and across walk at the walking pace; so up the hill path to the shrine you are at most 5% slower than on the flat. FootingTests.Table(1) prints the numbers.
public class FootingTests
{
    public const float Walks = 3.2f;

    public struct Ways
    {
        public float path, straight, pathLength, straightLength, flatPath, flatGrass;
    }

    public static List<Vector2> PathWay(HillPath path)
    {
        var way = new List<Vector2>();
        foreach (var p in path.points) way.Add(new Vector2(p.x, p.z));
        way.Add(path.Top);
        return way;
    }

    public static Ways Measure(int seed)
    {
        var plan = IslandPlan.Home(seed);
        var path = plan.path;
        var w = new Ways();
        var along = PathWay(path);
        var straight = new List<Vector2> { path.Start, path.Top };
        w.path = Footing.Seconds(plan, along, Walks);
        w.straight = Footing.Seconds(plan, straight, Walks);
        for (int i = 1; i < along.Count; i++) w.pathLength += (along[i] - along[i - 1]).magnitude;
        w.straightLength = (path.Top - path.Start).magnitude;
        w.flatPath = Footing.Ground(1f, 0f, 0f) * Footing.Climb(0f);
        w.flatGrass = Footing.Ground(0f, 0f, 0f) * Footing.Climb(0f);
        return w;
    }

    public static string Table(int seed)
    {
        var w = Measure(seed);
        var s = new StringBuilder();
        s.AppendLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "seed {0}: by the path {1:0} m in {2:0} s, straight up {3:0} m in {4:0} s: the path {5:0}% quicker", seed, w.pathLength, w.path, w.straightLength, w.straight, (1f - w.path / w.straight) * 100f));
        s.AppendLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "on flat ground: the path {0:0.00}, grass {1:0.00} of the walking pace ({2:0}% apart)", w.flatPath, w.flatGrass, (w.flatPath / w.flatGrass - 1f) * 100f));
        foreach (float g in new[] { -0.6f, -0.4f, -0.2f, -0.1f, 0f, 0.05f, 0.1f, 0.15f, 0.2f, 0.3f, 0.4f, 0.6f })
            s.AppendLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "grade {0:0.00}: {1:0.00}", g, Footing.Climb(g)));
        return s.ToString();
    }

    [Test]
    public void UpTheHillPathYouAreAtMostAFewPercentSlower()
    {
        var w = Measure(1);
        Assert.Greater(w.pathLength, w.straightLength * 1.5f, "the path winds");
        Assert.LessOrEqual(w.path, w.pathLength / Walks / (1f - Footing.UphillMost) + 1e-3f, $"by the path {w.pathLength:0} m in {w.path:0} s");
        Assert.GreaterOrEqual(w.path, w.pathLength / Walks - 1e-3f);
    }

    [Test]
    public void OnFlatGroundThePathAndGrassWalkTheSame()
    {
        var w = Measure(1);
        Assert.AreEqual(1f, w.flatGrass, 1e-6f, "flat open ground walks at the walking pace, as before");
        Assert.AreEqual(1f, w.flatPath, 1e-6f, "the path too");
    }

    [Test]
    public void TheClimbCostsAtMostFivePercent()
    {
        Assert.AreEqual(1f, Footing.Climb(0f), 1e-6f, "flat ground walks at the walking pace");
        Assert.AreEqual(1f, Footing.Climb(0.05f), 1e-6f, "a gentle grade costs nothing");
        Assert.Greater(Footing.Climb(0.2f), 0.97f);
        Assert.AreEqual(1f - Footing.UphillMost, Footing.Climb(1f), 1e-6f, "the steepest at most 5%");
        for (float g = 0f; g < 1.4f; g += 0.05f) Assert.LessOrEqual(Footing.Climb(g + 0.05f), Footing.Climb(g), "steeper is never quicker");
        for (float g = -1.4f; g <= 0f; g += 0.05f) Assert.AreEqual(1f, Footing.Climb(g), 1e-6f, "down walks at the walking pace");
        Assert.AreEqual(1f, Footing.Climb(-3f), 1e-6f, "a drop ahead (a dock's end) is an edge, not a slope: no slower walking to it");
        Assert.AreEqual(1f, Footing.Climb(3f), 1e-6f, "a face ahead is not a slope either");
    }

    [Test]
    public void NoGroundSlowsYou()
    {
        foreach (var (worn, rock, plants) in new[] { (1f, 0f, 0f), (0f, 0f, 0f), (0f, 1f, 0f), (0f, 0f, 0.5f), (0f, 0f, 1f), (1f, 0f, 1f) })
            Assert.AreEqual(1f, Footing.Ground(worn, rock, plants), 1e-6f, $"worn {worn}, rock {rock}, plants {plants}: no ground slows you (B245)");
    }

    [Test]
    public void PlantsSlowThroughTheSameRule()
    {
        var plan = IslandPlan.Home(1);
        var at = plan.path.points[plan.path.points.Count / 2];
        var xz = new Vector2(at.x, at.z) + plan.path.Side(plan.path.points.Count / 2) * 12f;
        float bare = Footing.Underfoot(plan, xz);
        Footing.PlantsAt = _ => 1f;
        try
        {
            Assert.AreEqual(bare * Footing.Thicket, Footing.Underfoot(plan, xz), 1e-5f);
        }
        finally
        {
            Footing.PlantsAt = null;
        }
    }

    [Test]
    public void OnThePathTheGroundIsWorn()
    {
        var plan = IslandPlan.Home(1);
        var p = plan.path.points[plan.path.points.Count / 3];
        var xz = new Vector2(p.x, p.z);
        Assert.AreEqual(Footing.Worn, Footing.Underfoot(plan, xz), 1e-4f, "on the path");
        Assert.AreEqual(Footing.Open, Footing.Underfoot(plan, xz + plan.path.Side(plan.path.points.Count / 3) * 4f), 1e-4f, "off it");
        Assert.AreEqual(Footing.Rock, Footing.Underfoot(plan, xz + plan.path.Side(plan.path.points.Count / 3) * 4f, 1f), 1e-4f, "on rock");
    }
}
