using NUnit.Framework;
using UnityEngine;

// The camera culls by the bent world (F27, BentCulling): a thing over the top of the view where the world is flat, drawn inside it by the world's drop, is not culled; a flat world culls by the camera's own frustum.
public class BentCullingTests
{
    static Camera Eye(out GameObject made)
    {
        made = new GameObject("Bent culling eye");
        var cam = made.AddComponent<Camera>();
        cam.fieldOfView = 60f;
        cam.aspect = 16f / 9f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 30000f;
        made.transform.SetPositionAndRotation(new Vector3(0f, 1.7f, 0f), Quaternion.identity);
        return cam;
    }

    static bool Culled(Camera cam, Vector3 at) => !GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(cam.cullingMatrix), new Bounds(at, Vector3.one));

    [Test]
    public void AThingTheDropBringsIntoViewIsNotCulled()
    {
        var cam = Eye(out var made);
        try
        {
            var shape = new SphereWorld(600000f);
            float d = 20000f, drop = shape.Drop(d, 0f);
            float overTop = 1.7f + d * Mathf.Tan(Mathf.Deg2Rad * 30f) + drop * 0.5f;
            var at = new Vector3(0f, overTop, d);
            Assert.IsTrue(Culled(cam, at), "over the flat world's view");
            BentCulling.Cull(cam, shape);
            Assert.IsFalse(Culled(cam, at), "drawn half the drop lower, inside the view");
            BentCulling.Cull(cam, new FlatWorld());
            Assert.IsTrue(Culled(cam, at), "a flat world culls by the camera's own frustum");
        }
        finally { Object.DestroyImmediate(made); }
    }

    [Test]
    public void AFlatWorldLiftsNothing()
    {
        Assert.AreEqual(0f, BentCulling.Lift(new FlatWorld(), 30000f));
        Assert.Greater(BentCulling.Lift(new SphereWorld(600000f), 30000f), 0.02f);
    }
}
