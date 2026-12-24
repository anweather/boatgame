using NUnit.Framework;

// Which shade a machine draws (ShadeChoice): the least at low detail, the light one at middle, the whole for whoever chose high and did not ask for the light one.
public class ShadeChoiceTests
{
    [TestCase(0, false, ShadeDrawn.Low)]
    [TestCase(0, true, ShadeDrawn.Low)]
    [TestCase(1, false, ShadeDrawn.Light)]
    [TestCase(1, true, ShadeDrawn.Light)]
    [TestCase(2, false, ShadeDrawn.Whole)]
    [TestCase(2, true, ShadeDrawn.Light)]
    public void OnlyWhoeverChoseHighHasTheWholeShade(int detail, bool lightAsked, ShadeDrawn drawn) =>
        Assert.AreEqual(drawn, ShadeChoice.For(detail, lightAsked));
}
