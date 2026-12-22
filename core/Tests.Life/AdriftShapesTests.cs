// The small shapes of the things adrift (#1127, #1324, AdriftShapes, AdriftKind, AdriftPiece): each fits its box, so the drawing's scale is a piece's true size, stands to 1 over the water and is few triangles; every face looks the way its points are wound; a piece on a slope leans down it.
using NUnit.Framework;
using UnityEngine;

public class AdriftShapesTests
{
    [Test]
    public void EachKindFitsItsBoxAndIsSmall()
    {
        foreach (var kind in AdriftKind.All)
        {
            Assert.AreSame(kind, AdriftKind.All[kind.id]);
            var shape = AdriftShapes.Of(kind);
            float high = float.MinValue, low = float.MaxValue, wide = 0f, near = float.MaxValue, far = float.MinValue;
            foreach (var p in shape.points)
            {
                high = Mathf.Max(high, p.y);
                low = Mathf.Min(low, p.y);
                wide = Mathf.Max(wide, Mathf.Abs(p.x));
                near = Mathf.Min(near, p.z);
                far = Mathf.Max(far, p.z);
            }
            TestContext.Out?.WriteLine($"{kind.name}: {shape.triangles.Count / 3} triangles, {far - near:0.00} long, {2f * wide:0.00} wide, {low:0.00} to {high:0.00} high");
            Assert.That(high, Is.InRange(0.85f, 1.001f), kind.name + "'s top");
            Assert.That(low, Is.InRange(-1.4f, 0.001f), kind.name + "'s foot");
            Assert.That(wide, Is.InRange(0.35f, 0.501f), kind.name + "'s width");
            Assert.That(far - near, Is.InRange(0.7f, 1.001f), kind.name + "'s length");
            Assert.LessOrEqual(shape.triangles.Count / 3, 60);
        }
    }

    [Test]
    public void EveryFaceLooksTheWayItsPointsAreWound()
    {
        foreach (var kind in AdriftKind.All)
        {
            var shape = AdriftShapes.Of(kind);
            Assert.AreEqual(shape.points.Count, shape.normals.Count);
            for (int t = 0; t < shape.triangles.Count; t += 3)
            {
                var a = shape.points[shape.triangles[t]];
                var n = Vector3.Cross(shape.points[shape.triangles[t + 1]] - a, shape.points[shape.triangles[t + 2]] - a).normalized;
                Assert.Greater(Vector3.Dot(n, shape.normals[shape.triangles[t]]), 0.99f, kind.name);
            }
        }
    }

    [Test]
    public void APieceOnASlopeLeansDownIt()
    {
        Assert.AreEqual(Vector3.up, AdriftPiece.Up(2f, 2f, 2f, 0.5f));
        var up = AdriftPiece.Up(0f, 0.5f, 0f, 0.5f);
        Assert.AreEqual(-0.7071f, up.x, 1e-3f);
        Assert.AreEqual(0f, up.z, 1e-5f);
    }

    [Test]
    public void TheLiftWithDistanceIsNeverSeen()
    {
        float pixelAMetreOff = 2f * Mathf.Tan(30f * Mathf.Deg2Rad) / 1080f;
        for (float away = 1f; away <= LitterRound.Within; away += 10f) Assert.LessOrEqual(AdriftPiece.Lift(away), 0.2f * pixelAMetreOff * away);
    }
}
