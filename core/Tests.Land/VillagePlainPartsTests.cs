// The village's and the shore's plain parts moved out of the scene (R47): the shrine's shape the same for a seed and different for another, its two carved posts on their feet; the village's lights lit at night and dark at noon; a hut's rafters under its roof; a look falling on a point or a rod within reach; a tow line sagging by its slack and never below its ends when taut; the dock's tie posts either side of the walk; the wash-up sign's edges dark at the rim.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class VillagePlainPartsTests
{
    static (ShrineShapes stones, List<Vector3> feet) Shrine(int seed)
    {
        var stones = new ShrineShapes();
        var feet = new List<Vector3>();
        ShrineShape.Lay(seed, stones, new ShrineShapes(), new ShrineShapes(), new ShrineShapes(), feet);
        return (stones, feet);
    }

    [Test]
    public void TheShrineIsTheSameForASeed()
    {
        var a = Shrine(7);
        var b = Shrine(7);
        var c = Shrine(8);
        CollectionAssert.AreEqual(a.stones.verts, b.stones.verts);
        CollectionAssert.AreNotEqual(a.stones.verts, c.stones.verts);
        Assert.AreEqual(a.stones.verts.Count, a.stones.normals.Count);
        Assert.AreEqual(a.stones.verts.Count, a.stones.uvs.Count);
        Assert.AreEqual(0, a.stones.tris.Count % 3);
        Assert.AreEqual(2, a.feet.Count);
    }

    [Test]
    public void TheVillageIsLitByNight()
    {
        Assert.IsTrue(VillageLights.Lit(2f));
        Assert.IsTrue(VillageLights.Lit(21f));
        Assert.IsFalse(VillageLights.Lit(12f));
        Assert.AreEqual(1f, VillageLights.Day(12f));
        Assert.AreEqual(0f, VillageLights.Day(3f));
        Assert.AreEqual(0f, VillageLights.ClearGlow(false, 2000f, 500f));
    }

    [Test]
    public void ARaftersEndsAreUnderTheRoof()
    {
        var h = HutPlan.Of(3, Vector3.zero, 30f, 0);
        for (int k = 0; k < HutInside.Rafters; k++)
        {
            HutInside.Rafter(h, k, out var foot, out var knee, out var top);
            Assert.That(foot.y, Is.LessThan(knee.y));
            Assert.That(knee.y, Is.LessThan(top.y));
            Assert.That(top.y, Is.LessThan(h.middle.y + h.peak + 0.01f));
        }
    }

    [Test]
    public void ALookFallsOnAPointOrARod()
    {
        var eye = Vector3.zero;
        var ahead = Vector3.forward;
        Assert.IsTrue(Pointing.AtPoint(eye, ahead, 3f, new Vector3(0.2f, 0f, 2f), 0.45f));
        Assert.IsFalse(Pointing.AtPoint(eye, ahead, 3f, new Vector3(0f, 0f, 4f), 0.45f), "out of reach");
        Assert.IsFalse(Pointing.AtPoint(eye, ahead, 3f, new Vector3(0f, 0f, -1f), 0.45f), "behind");
        Assert.IsTrue(Pointing.AtRod(eye, ahead, 3f, new Vector3(0f, 0f, 2f), Vector3.right, 4f, 0.1f, out var point));
        Assert.AreEqual(0f, point.x, 1e-4f);
        Assert.IsFalse(Pointing.AtRod(eye, ahead, 3f, new Vector3(0f, 2f, 2f), Vector3.right, 4f, 0.1f, out _));
    }

    [Test]
    public void ATowLineSagsByItsSlack()
    {
        var from = Vector3.zero;
        var near = new Vector3(0f, 0f, Haul.TowLine * 0.5f);
        var far = new Vector3(0f, 0f, Haul.TowLine * 2f);
        Assert.AreEqual(from, TowLine.Point(from, near, 0, 6));
        Assert.That((TowLine.Point(from, near, 5, 6) - near).magnitude, Is.LessThan(1e-5f));
        Assert.That(TowLine.Point(from, near, 3, 6).y, Is.LessThan(0f));
        Assert.AreEqual(0f, TowLine.Point(from, far, 3, 6).y, 1e-5f);
        Assert.AreEqual(Vector3.back, TowLine.Back(Vector3.up));
    }

    [Test]
    public void TheDocksTiePostsStandEitherSide()
    {
        var left = DockPlan.WalkPost(-1, 2.4f, 20f);
        var right = DockPlan.WalkPost(1, 2.4f, 20f);
        Assert.AreEqual(-left.x, right.x);
        Assert.That(right.x, Is.GreaterThan(1.2f));
        Assert.AreEqual(0.15f, DockPlan.HeadPileAbove(0));
        Assert.AreEqual(1.9f, DockPlan.HeadPileAbove(3));
    }

    [Test]
    public void TheWashUpSignIsDarkAtTheRim()
    {
        var px = WashUpPlan.Edges(32);
        Assert.AreEqual(32 * 32, px.Length);
        Assert.That(px[0].a, Is.GreaterThan(px[16 * 32 + 16].a));
    }

    [Test]
    public void OnADarkNightAFireIsSeenUntilTheWorldsEdgeHidesItAndElseAsFarAsEver()
    {
        Assert.AreEqual(2700f, VillageLights.SeenFrom(2700f, false));
        Assert.AreEqual(0f, VillageLights.ClearGlow(true, VillageLights.SeenFrom(2700f, false), 3900f));
        Assert.AreEqual(1f, VillageLights.ClearGlow(true, VillageLights.SeenFrom(2700f, true), 3900f));
        Assert.AreEqual(5f, VillageLights.Wide(5f, 2000f, false));
        Assert.That(VillageLights.Wide(5f, 2000f, true), Is.GreaterThan(15f));
        const float radius = 2000000f, eye = 1.6f, fire = 2.6f;
        Assert.That(VillageLights.SeenInTheDark, Is.EqualTo(Mathf.Sqrt(2f * radius * eye) + Mathf.Sqrt(2f * radius * fire)).Within(200f));
    }
}
