// Where a rock's faces meet inside a cube (SkinCorner): on the corner of three planes when it is asked hard, nearer the middle of the crossings the softer it is asked, and the middle itself when no plane says anything.
using System;
using NUnit.Framework;
using UnityEngine;

public sealed class SkinCornerTests
{
    static readonly Vector3 Corner = new(0.3f, 0.6f, 0.2f);
    static readonly Vector3[] Ways = { Vector3.right, Vector3.up, Vector3.forward };
    static readonly Vector3[] Crossed = { new(0.3f, 0f, 0f), new(1f, 0.6f, 0f), new(0f, 1f, 0.2f) };

    static Vector3 Met(float soft) => SkinCorner.Of(Crossed, Ways, 3, soft);

    static Vector3 Middle => (Crossed[0] + Crossed[1] + Crossed[2]) / 3f;

    [Test]
    public void ThreePlanesMeetOnTheirCorner() => Assert.That((Met(1e-4f) - Corner).magnitude, Is.LessThan(1e-3f));

    [Test]
    public void TheSofterTheNearerTheMiddle()
    {
        float hard = (Met(0.02f) - Middle).magnitude, soft = (Met(0.5f) - Middle).magnitude;
        Assert.That(soft, Is.LessThan(hard));
        Assert.That((Met(0.02f) - Corner).magnitude, Is.LessThan((Met(0.5f) - Corner).magnitude));
    }

    [Test]
    public void FlatPlanesGiveTheMiddle() => Assert.That(SkinCorner.Of(Crossed, new Vector3[3], 3, 0f), Is.EqualTo(Middle));
}
