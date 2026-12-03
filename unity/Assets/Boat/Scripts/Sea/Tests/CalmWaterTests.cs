using NUnit.Framework;

// The calm sea's arithmetic (CalmWater, B65): out of a calm the small waves are as steep as before, in glass a hundredth of it, and steeper the less glassy the water.
public class CalmWaterTests
{
    [Test]
    public void OutOfACalmTheSmallWavesAreUnchanged()
    {
        foreach (float wind in new[] { 1f, 4f, 8f, 20f })
            Assert.AreEqual(0.003f + 0.00512f * wind, CalmWater.SlopeVariance(wind, 0f, 0f), 1e-7f);
        Assert.AreEqual((0.003f + 0.00512f * 8f) * 1.8f, CalmWater.SlopeVariance(8f, 1f, 0f), 1e-7f);
    }

    [Test]
    public void InGlassAHundredthIsLeft()
    {
        Assert.AreEqual(CalmWater.Stillest * (0.003f + 0.00512f), CalmWater.SlopeVariance(1f, 0f, 1f), 1e-9f);
    }

    [Test]
    public void SmootherTheGlassier()
    {
        float before = float.MaxValue;
        for (float g = 0f; g <= 1f; g += 0.05f)
        {
            float now = CalmWater.Rough(g);
            Assert.LessOrEqual(now, before);
            before = now;
        }
    }
}
