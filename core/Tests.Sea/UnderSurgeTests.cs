using NUnit.Framework;
using UnityEngine;

// The water's to and fro that sea grass leans with (UnderSurge): the waves that move the bottom's water most come first, a long low one before a short high one, no wave reaches deep water, and the lean is where the wave is over the eye.
public class UnderSurgeTests
{
    static readonly Vector4 Long = new(1f, 0f, 2f * Mathf.PI / 60f, 0.3f), Short = new(0f, 1f, 2f * Mathf.PI / 3f, 0.5f), Middle = new(0f, -1f, 2f * Mathf.PI / 15f, 0.2f), Least = new(1f, 0f, 2f * Mathf.PI / 2f, 0.1f);

    [Test]
    public void TheLongWaveMovesTheBottomMost()
    {
        var into = new Vector4[UnderSurge.Kept];
        UnderSurge.Pick(new[] { Least, Short, Middle, Long }, new Vector4[4], 4, Vector2.zero, 4f, into);
        Assert.That(into[0].x, Is.EqualTo(Long.z).Within(1e-6f));
        Assert.That(into[1].y, Is.EqualTo(-Middle.z).Within(1e-6f));
        Assert.That(into[0].w, Is.GreaterThan(into[1].w));
        Assert.That(into[1].w, Is.GreaterThanOrEqualTo(into[2].w));
    }

    [Test]
    public void DeepWaterLiesStillAndShallowIsHeld()
    {
        Assert.That(UnderSurge.Carries(1f, Long.z, 200f), Is.EqualTo(0f));
        Assert.That(UnderSurge.Carries(1f, Long.z, 0.1f), Is.EqualTo(UnderSurge.ShallowMost).Within(1e-5f));
        Assert.That(UnderSurge.Carries(1f, Short.z, 3f), Is.LessThan(UnderSurge.Carries(1f, Long.z, 3f)));
    }

    [Test]
    public void ThePhaseIsTheWavesOverTheEye()
    {
        var into = new Vector4[UnderSurge.Kept];
        UnderSurge.Pick(new[] { Long }, new[] { new Vector4(0f, 0.4f, 0f, 0f) }, 1, new Vector2(10f, 5f), 4f, into);
        Assert.That(into[0].z, Is.EqualTo(Mathf.Repeat(Long.z * 10f - 0.4f, 2f * Mathf.PI)).Within(1e-4f));
        Assert.That(into[1].w, Is.EqualTo(0f));
    }
}
