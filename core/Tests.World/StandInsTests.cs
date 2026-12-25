// The stand-ins' lines (F47, D53, StandIns): a line in metres turned into an LODGroup's share and back is the same line at any field of view and LoD bias (while the share is under the most a group may ask), a bias of two halves the share asked for, and a great city's lines run whole, plain, block outward, the block past the island's shown line.
using NUnit.Framework;

public class StandInsTests
{
    [Test]
    public void ALineInMetresComesBackFromItsShareAtAnyViewAndBias()
    {
        foreach (float fov in new[] { 40f, 60f, 75f })
            foreach (float bias in new[] { 1f, 2f })
                foreach (float metres in new[] { StandIns.CityWhole, StandIns.CityPlain, 1500f })
                {
                    float share = StandIns.Share(16f, metres, fov, bias);
                    Assert.That(StandIns.Metres(16f, share, fov, bias), Is.EqualTo(metres).Within(metres * 1e-4f), $"{metres} m at {fov} degrees, bias {bias}");
                }
    }

    [Test]
    public void ABiasOfTwoAsksTwiceTheShareSoTheLineStaysPut()
    {
        float one = StandIns.Share(64f, StandIns.CityPlain, 60f, 1f), two = StandIns.Share(64f, StandIns.CityPlain, 60f, 2f);
        Assert.That(two, Is.EqualTo(one * 2f).Within(1e-6f));
    }

    [Test]
    public void AtLowDetailALineIsDrawnInToAShareOfItAndTheOthersStay()
    {
        Assert.That(StandIns.To(100f, false), Is.EqualTo(100f));
        Assert.That(StandIns.To(100f, true), Is.EqualTo(100f * StandIns.LowShare));
        Assert.That(StandIns.Seen(StandIns.To(100f, true), true), Is.EqualTo(100f).Within(1e-4f));
        Assert.That(StandIns.LowShare, Is.InRange(0.4f, 0.8f), "near enough to spare a weak card, far enough that a change is not at one's feet");
    }

    [Test]
    public void ACitysLinesRunWholePlainBlockOutwardTheBlockPastTheShownIsland()
    {
        Assert.That(StandIns.CityWhole, Is.LessThan(StandIns.CityPlain));
        Assert.That(StandIns.CityPlain, Is.LessThan(StandIns.CityBlockTo));
        Assert.That(StandIns.CityBlockTo, Is.GreaterThan(2500f), "the island is shown to 2.5 km and hides its city past it (F44)");
        Assert.That(StandIns.Share(64f, StandIns.CityWhole, 60f, 2f), Is.GreaterThan(StandIns.Share(64f, StandIns.CityPlain, 60f, 2f)));
        Assert.That(StandIns.Share(64f, StandIns.CityPlain, 60f, 2f), Is.GreaterThan(StandIns.Share(64f, StandIns.CityBlockTo, 60f, 2f)));
    }
}
