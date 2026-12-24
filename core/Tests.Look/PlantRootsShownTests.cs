using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What two of the shore's plants must not look like (#1709): a bush is leaves and stems to its foot, with no solid body a player sees below its leaves as a bowl; driftwood tapers, bends and is of many tones, never a straight bar of one colour.
public class PlantRootsShownTests
{
    [Test]
    public void NoSolidBodyStandsUnderABushsLeaves()
    {
        foreach (bool flowering in new[] { false, true })
        {
            var bush = PlantShapes.Bush(flowering);
            float widest = 0f;
            for (int t = 0; t < bush.tris.Count; t += 3)
            {
                var a = bush.verts[bush.tris[t]];
                var b = bush.verts[bush.tris[t + 1]];
                var c = bush.verts[bush.tris[t + 2]];
                if (Mathf.Min(a.y, Mathf.Min(b.y, c.y)) < 0.4f) widest = Mathf.Max(widest, Vector3.Cross(b - a, c - a).magnitude * 0.5f);
            }
            Assert.That(widest, Is.LessThan(0.02f), "the largest face low in a bush is a leaf's");
            Assert.That(bush.verts.Count(v => v.y > 0.08f && v.y < 0.35f), Is.GreaterThan(80), "leaves low down");
        }
    }

    [Test]
    public void DriftwoodTapersBendsAndIsOfManyTones()
    {
        var log = DriftwoodShape.Make();
        float Wide(float z) => log.verts.Where(v => Mathf.Abs(v.z - z) < 0.06f).Max(v => v.x) - log.verts.Where(v => Mathf.Abs(v.z - z) < 0.06f).Min(v => v.x);
        float Middle(float z) => log.verts.Where(v => Mathf.Abs(v.z - z) < 0.06f).Average(v => v.x);
        Assert.That(Wide(0.45f), Is.LessThan(Wide(-0.3f) * 0.85f));
        Assert.That(Mathf.Abs(Middle(0f) - Middle(0.45f)), Is.GreaterThan(0.05f));
        Assert.That(log.colors.Select(c => Mathf.RoundToInt(FloraPalette.Luminance(c) * 50f)).Distinct().Count(), Is.GreaterThan(7));
        Assert.That(log.Tris, Is.LessThan(420));
    }
}
