using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The island flora's draws bounded by what each draws (the curator's review, 2026-12-10): a near tree's whole level does not reach out to the far trees, so the far ones' bounds do not pull every draw through all the shadow cascades.
public class FloraShadowTests
{
    [Test]
    public void EachLevelIsBoundedByThePatchesItDraws()
    {
        var plan = IslandPlan.MakeHome(1);
        var pieces = new List<FloraPiece>
        {
            new FloraPiece { kind = FloraKind.TropicalAlmond, at = new Vector3(0f, 0f, 20f), size = new Vector3(12f, 12f, 12f), trunk = 0.3f },
            new FloraPiece { kind = FloraKind.TropicalAlmond, at = new Vector3(0f, 0f, 1000f), size = new Vector3(12f, 12f, 12f), trunk = 0.3f },
        };
        var material = new Material(Shader.Find("Boat/Forest Tree"));
        var eye = new GameObject("Flora shadow test eye");
        var cam = eye.AddComponent<Camera>();
        cam.farClipPlane = 3000f;
        eye.transform.SetPositionAndRotation(new Vector3(plan.centre.x, 2f, plan.centre.y), Quaternion.identity);
        FloraStand.Prepare();
        var stand = new FloraStand(plan, pieces, material);
        try
        {
            stand.Draw(cam);
            float middle = plan.centre.y + 500f;
            var whole = stand.DrawnBounds(FloraKind.TropicalAlmond, true);
            var plain = stand.DrawnBounds(FloraKind.TropicalAlmond, false);
            Assert.That(whole.max.z, Is.LessThan(middle), $"the near tree's whole level reaches {whole.max.z - plan.centre.y:0} m out");
            Assert.That(plain.min.z, Is.GreaterThan(middle), $"the far tree's plain level reaches in to {plain.min.z - plan.centre.y:0} m");
        }
        finally
        {
            stand.Release();
            Object.DestroyImmediate(eye);
            Object.DestroyImmediate(material);
        }
    }
}
