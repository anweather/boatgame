using NUnit.Framework;

// Which shade a machine draws (ShadeChoice): the light one at middle detail on a weak card and nowhere else by itself, the whole for whoever chose high, the least at low.
public class ShadeChoiceTests
{
    [TestCase(0, true, ShadeDrawn.Low)]
    [TestCase(0, false, ShadeDrawn.Low)]
    [TestCase(1, true, ShadeDrawn.Light)]
    [TestCase(1, false, ShadeDrawn.Whole)]
    [TestCase(2, true, ShadeDrawn.Whole)]
    [TestCase(2, false, ShadeDrawn.Whole)]
    public void AWeakCardDrawsTheLightShadeUnlessThePlayerChoseHigh(int detail, bool weak, ShadeDrawn drawn) =>
        Assert.AreEqual(drawn, ShadeChoice.For(detail, false, weak, false));

    [Test]
    public void ADetailGivenToATakerOfPicturesIsDrawnWholeWhateverTheCard() => Assert.AreEqual(ShadeDrawn.Whole, ShadeChoice.For(1, true, true, false));

    [TestCase(1)]
    [TestCase(2)]
    public void AskedForItIsLightAnywhere(int detail) => Assert.AreEqual(ShadeDrawn.Light, ShadeChoice.For(detail, true, false, true));
}
