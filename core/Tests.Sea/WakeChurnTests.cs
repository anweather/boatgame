// How white a hull churns the water (WakeChurn): none while she lies still, more the faster, more in a chop.
using NUnit.Framework;

public class WakeChurnTests
{
    [Test]
    public void AHullThatLiesStillLeavesNoFoam()
    {
        foreach (float significant in new[] { 0f, 1f, 4f })
            foreach (float speed in new[] { 0f, 0.1f, WakeChurn.From }) Assert.AreEqual(0f, WakeChurn.Of(speed, significant));
    }

    [Test]
    public void AFasterHullIsWhiterAndNeverOverWhole()
    {
        float before = 0f;
        for (float speed = 0.4f; speed < 12f; speed += 0.1f)
        {
            float now = WakeChurn.Of(speed, 1f);
            Assert.GreaterOrEqual(now, before);
            Assert.LessOrEqual(now, 1f);
            before = now;
        }
        Assert.Greater(before, 0.85f);
    }

    [Test]
    public void AChopMakesTheSameWayWhiter() => Assert.Greater(WakeChurn.Of(1.5f, 1.5f), 1.4f * WakeChurn.Of(1.5f, 0f));
}
