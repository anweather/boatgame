// The beach's and the forest floor's solid shapes (PlantShapes, X44): a log's faces (driftwood, a rotten palm; a fallen palm is the same log) are wound to face out along their normals, so the plants' shader, which turns a face seen from behind to its other side, lights the top of a log by the sun and the moon and not as its underside.
using NUnit.Framework;
using UnityEngine;

public class PlantShapeFacesTests
{
    static int Inward(ForestShapes.Shape s)
    {
        int inward = 0;
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            var a = s.verts[s.tris[t]];
            var b = s.verts[s.tris[t + 1]];
            var c = s.verts[s.tris[t + 2]];
            var faced = Vector3.Cross(b - a, c - a);
            if (faced.sqrMagnitude < 1e-12f) continue;
            if (Vector3.Dot(faced, s.normals[s.tris[t]]) < 0f) inward++;
        }
        return inward;
    }

    [Test]
    public void ALogsFacesFaceOut()
    {
        Assert.That(Inward(PlantShapes.Driftwood()), Is.Zero, "driftwood");
        Assert.That(Inward(PlantShapes.FallenPalm(true)), Is.Zero, "a rotten palm");
    }
}
