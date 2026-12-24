using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What driftwood must not look like (#1709): it tapers, bends and is of many tones, never a straight bar of one colour.
public class PlantRootsShownTests
{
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
