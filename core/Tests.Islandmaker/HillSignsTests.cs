using NUnit.Framework;

// The signs that a sleeping hill is hollow (brief 407): cold air out of its foot on a hot day and in on a cold one, bats after the swallows, a spring that swells some time after the rain.
public class HillSignsTests
{
    [Test]
    public void ItBreathesColdAtTheFootOnAHotDayAndDrawsInOnAColdOne()
    {
        Assert.IsTrue(HillSigns.FeltAtTheFoot(29f, HollowSun.MouthHigh));
        Assert.Greater(HillSigns.Breath(29f, 150f), HillSigns.Breath(20f, 150f));
        Assert.Less(HillSigns.Breath(3f, 150f), -HillSigns.Feels);
        Assert.AreEqual(0f, HillSigns.Breath(HillSigns.RockWarmth, 150f), 1e-4f);
        Assert.Less(HillSigns.Breath(34f, 500f), 10f, "a wind, not a storm");
        Assert.Greater(HillSigns.MistAtTheFoot(30f, 0.9f), 0.5f);
        Assert.AreEqual(0f, HillSigns.MistAtTheFoot(18f, 0.9f));
    }

    [Test]
    public void TheBatsComeOutAsTheSwallowsGoIn()
    {
        Assert.AreEqual(1f, HillSigns.Swallows(12f), 1e-3f);
        Assert.AreEqual(0f, HillSigns.Bats(12f));
        Assert.AreEqual(0f, HillSigns.Swallows(18.6f));
        Assert.Greater(HillSigns.Bats(18.6f), 0.9f);
        Assert.AreEqual(0f, HillSigns.Bats(23f));
        Assert.AreEqual(HillSigns.Bats(18.6f), HillSigns.Bats(18.6f + 24f), 1e-3f);
    }

    [Test]
    public void ASpringSwellsAnHourAndAHalfAfterTheRain()
    {
        float After(float seconds) => HillSigns.SpringRuns(new[] { (seconds, 1f) });
        Assert.AreEqual(0.25f, After(0f), 1e-3f);
        Assert.Greater(After(HillSigns.RainReaches), After(HillSigns.RainReaches * 0.3f));
        Assert.Greater(After(HillSigns.RainReaches), After(HillSigns.RainReaches * 4f));
    }
}
