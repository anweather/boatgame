using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The ring waves the sea's shader is handed when more than it can draw run at once (#1381): one that can break over a deck first, then the nearest to the eye by its ring's front, never simply the oldest.
public class SeaRingsDrawnTests
{
    static (bool breaks, Vector4 place) Ring(float x, float z, float middle, bool breaks = false) => (breaks, new Vector4(x, z, middle, 10f));

    [Test]
    public void ARogueAddedAfterFourFarRingsIsDrawn()
    {
        var live = new List<(bool breaks, Vector4 place)> { Ring(5000f, 0f, 100f), Ring(-5000f, 0f, 100f), Ring(0f, 5000f, 100f), Ring(0f, -5000f, 100f), Ring(60f, 0f, 30f, true) };
        Assert.That(SeaHeightSources.RingsToDraw(live, Vector2.zero, SeaHeightSources.MostDrawn), Does.Contain(4));
    }

    [Test]
    public void OfRingsThatCannotBreakTheNearestFrontsAreDrawn()
    {
        var live = new List<(bool breaks, Vector4 place)> { Ring(9000f, 0f, 50f), Ring(100f, 0f, 20f), Ring(0f, 300f, 20f), Ring(-200f, 0f, 20f), Ring(0f, -250f, 20f) };
        Assert.That(SeaHeightSources.RingsToDraw(live, Vector2.zero, SeaHeightSources.MostDrawn), Is.EquivalentTo(new[] { 1, 2, 3, 4 }));
    }
}
