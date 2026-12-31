using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A far shape's coarser shapes (FarCoarse, brief 683), on the forest island's: the whole one stays as it was, each coarser one has far fewer triangles, reaches as far and nearly as high, and which is shown goes by how large a dot is where it stands, held a little so that standing on a line changes nothing.
public class FarCoarseTests
{
    const float Dot = 0.0008f;
    static ForestFar.Shape whole, coarse;

    static void Made()
    {
        if (coarse != null) return;
        var plan = new IslandSeen(IslandPlan.Forest(1));
        whole = ForestFar.Make(plan, plan.Trees(), 1);
        coarse = FarCoarse.With(whole);
    }

    static Vector3[] Corners(FarCoarse.Part part) => Enumerable.Range(part.first, part.count).Select(k => coarse.verts[coarse.tris[k]]).ToArray();

    [Test]
    public void TheWholeShapeIsAsItWas()
    {
        Made();
        Assert.That(coarse.tris.Take(whole.tris.Length), Is.EqualTo(whole.tris));
        Assert.That(coarse.verts.Take(whole.verts.Length), Is.EqualTo(whole.verts));
        Assert.That(coarse.parts[0].count, Is.EqualTo(whole.tris.Length));
    }

    [Test]
    public void EachCoarserOneIsLighterAndReachesAsFar()
    {
        Made();
        Assert.That(coarse.parts.Length, Is.GreaterThanOrEqualTo(3));
        var all = Corners(coarse.parts[0]);
        Vector3 lo = all.Aggregate(Vector3.Min), hi = all.Aggregate(Vector3.Max);
        for (int k = 1; k < coarse.parts.Length; k++)
        {
            Assert.That(coarse.parts[k].count, Is.LessThanOrEqualTo(coarse.parts[k - 1].count * FarCoarse.FewerBy));
            var own = Corners(coarse.parts[k]);
            float within = coarse.parts[k].cell;
            Assert.That((own.Aggregate(Vector3.Min) - lo).magnitude, Is.LessThan(2f * within));
            Assert.That((own.Aggregate(Vector3.Max) - hi).magnitude, Is.LessThan(2f * within));
        }
    }

    [Test]
    public void FromHomeTheForestIsDrawnLighterAndNearbyWhole()
    {
        Made();
        Assert.That(FarCoarse.At(coarse.parts, 2000f, Dot, 0), Is.EqualTo(0));
        Assert.That(FarCoarse.At(coarse.parts, 5400f, Dot, 0), Is.EqualTo(1));
        Assert.That(FarCoarse.At(coarse.parts, 5400f, Dot / 8f, 0), Is.EqualTo(0), "through a spyglass");
        Assert.That(FarCoarse.At(coarse.parts, 40000f, Dot, 0), Is.EqualTo(coarse.parts.Length - 1));
    }

    [Test]
    public void StandingOnTheLineChangesNothing()
    {
        Made();
        float line = coarse.parts[1].cell / (Dot * FarCoarse.Dots);
        Assert.That(FarCoarse.At(coarse.parts, line * 0.97f, Dot, 1), Is.EqualTo(1));
        Assert.That(FarCoarse.At(coarse.parts, line * 0.97f, Dot, 0), Is.EqualTo(0));
    }

    [Test]
    public void PackingKeepsTheParts()
    {
        Made();
        var packed = coarse.Packed();
        Assert.That(packed.parts, Is.EqualTo(coarse.parts));
        Assert.That(packed.tris.Select(t => packed.verts[t]), Is.EqualTo(coarse.tris.Select(t => coarse.verts[t])));
    }
}
