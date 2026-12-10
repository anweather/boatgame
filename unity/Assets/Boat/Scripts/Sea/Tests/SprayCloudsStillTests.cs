using NUnit.Framework;
using UnityEngine;

// The spray clouds in a still (B395): a view taken with the clock held lays its puffs from a scatter fixed by the clock and the eye alone, so two takes of one view on one build show the same puffs whatever came before them.
public class SprayCloudsStillTests
{
    [Test]
    public void TheStillsScatterIsFixedByTheClockAndTheEyeAlone()
    {
        var eye = new Vector3(400f, 3f, -12.5f);
        Assert.AreEqual(SprayClouds.StillScatter(2400.0, eye), SprayClouds.StillScatter(2400.0, eye));
        Assert.AreNotEqual(SprayClouds.StillScatter(2400.0, eye), SprayClouds.StillScatter(2401.0, eye));
        Assert.AreNotEqual(SprayClouds.StillScatter(2400.0, eye), SprayClouds.StillScatter(2400.0, eye + Vector3.right));
        Assert.AreNotEqual(0u, SprayClouds.StillScatter(0.0, Vector3.zero), "xorshift never leaves zero");
    }

    [Test]
    public void AStillIsLaidOverAFixedSpanOfTheSeasTime()
    {
        Assert.AreEqual(3f, SprayClouds.StillStep * SprayClouds.StillSteps, 1e-4f, "as long as the views' settle, so a still shows clouds of every age");
    }
}
