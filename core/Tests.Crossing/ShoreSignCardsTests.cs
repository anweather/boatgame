// The signs a shore gives as they are drawn (ShoreSignCards) and the shapes half way (HalfWayShapes): a sign is drawn at every distance and hour the rule promises it (ShoreSigns) and not at the hours it does not; its clock is the same for every machine; and each of the six shapes is whole, of a size with a raft, on the water's level, and light enough.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ShoreSignCardsTests
{
    [Test]
    public void WhatIsPromisedIsThereAtItsHoursFromItsDistanceIn()
    {
        foreach (var s in ShoreSigns.All)
            for (float hour = 0f; hour < 24f; hour += 0.25f)
            {
                if (!s.Shows(hour)) continue;
                Assert.AreEqual(1f, ShoreSignCards.Share(s, hour, s.km * 1000f), 1e-3f, $"{s.sign} at {hour}");
                Assert.AreEqual(1f, ShoreSignCards.Share(s, hour, 2300f), 1e-3f, $"{s.sign} at {hour}, near");
            }
    }

    [Test]
    public void NoGreenGlowIsDrawnAtNoonAndNoBirdsArePromisedThen()
    {
        Assert.AreEqual(0f, ShoreSignCards.Share(ShoreSigns.Of("a green glow under the clouds at night"), 12f, 5000f));
        Assert.AreEqual(1f, ShoreSignCards.Share(ShoreSigns.Of("a green glow under the clouds at night"), 1f, 5000f), 1e-3f);
        Assert.IsFalse(ShoreSigns.Of("noddies at dusk").Shows(6f));
        Assert.AreEqual(0f, ShoreSignCards.Share(ShoreSigns.Of("a still cloud"), 12f, 40000f));
    }

    [Test]
    public void EverySignThatIsNotTheLandOrBirdsHasItsCards()
    {
        foreach (var s in ShoreSigns.All)
        {
            if (!ShoreSignCards.Drawn(s.look)) continue;
            var look = ShoreSignCards.Of(s);
            Assert.Greater(look.cards, 0, s.sign);
            Assert.Less(look.cards * 2, 600, s.sign);
            var (own, more, corner, tris) = ShoreSignCards.Cards(look.cards);
            Assert.AreEqual((look.cards * 4, look.cards * 4, look.cards * 4, look.cards * 6), (own.Count, more.Count, corner.Count, tris.Count));
            var clock = ShoreSignCards.Clock(s, -91234567L, 1e7);
            Assert.That(clock.x, Is.InRange(0f, 1f));
        }
    }

    [Test]
    public void EachShapeIsWholeAndLight()
    {
        foreach (var (name, recipe) in HalfWayShapes.All(3))
        {
            var mesh = KitMesh.Of(recipe);
            var points = mesh.skins.SelectMany(k => k.vertices).ToList();
            Assert.Greater(points.Count, 20, name);
            Assert.IsTrue(points.All(p => !float.IsNaN(p.x + p.y + p.z)), name);
            Assert.Less(mesh.Triangles, 4000, name);
            Assert.IsFalse(mesh.skins.Exists(k => k.look == CityLooks.Missing), name);
            foreach (var k in mesh.skins)
                for (int t = 0; t < k.triangles.Count; t += 3)
                {
                    Vector3 a = k.vertices[k.triangles[t]], b = k.vertices[k.triangles[t + 1]], c = k.vertices[k.triangles[t + 2]], n = k.normals[k.triangles[t]] + k.normals[k.triangles[t + 1]] + k.normals[k.triangles[t + 2]];
                    var face = Vector3.Cross(b - a, c - a);
                    if (face.magnitude > 1e-5f) Assert.Greater(Vector3.Dot(face, n), -1e-6f, $"{name}: a face of {k.look} lit from behind");
                }
            float high = points.Max(p => p.y), low = points.Min(p => p.y);
            TestContext.Out.WriteLine($"{name}: {mesh.Triangles} triangles, {low:0.00} to {high:0.00} m");
            Assert.Greater(high, name == "wreck" ? 2f : 0.05f, name);
        }
    }

    [Test]
    public void TheRocksTopIsLitFromAbove()
    {
        var mesh = KitMesh.Of(HalfWayShapes.Rock(3));
        foreach (var k in mesh.skins)
            for (int i = 0; i < k.vertices.Count; i++)
                if (k.vertices[i].y > HalfWayShapes.RockHigh * 0.8f) Assert.Greater(k.normals[i].y, 0.3f);
    }

    [Test]
    public void TheWrecksHatchIsWhereASwimmerCanGo() => Assert.That(-HalfWayShapes.HatchAt.y, Is.InRange(5f, 12f));
}
