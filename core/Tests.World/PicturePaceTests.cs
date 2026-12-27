// How many pictures a second (PicturePace): by itself sixty in the menu and on a battery and all it can in play; a number the player chose holds everywhere.
using NUnit.Framework;

public class PicturePaceTests
{
    [Test]
    public void ALaptopIsNotHeatedForNothing()
    {
        Assert.AreEqual(PicturePace.AllItCan, PicturePace.Most(PicturePace.ByItself, menuOpen: false, onABattery: false), "in play and plugged in, as it always was");
        Assert.AreEqual(60, PicturePace.Most(PicturePace.ByItself, true, false));
        Assert.AreEqual(60, PicturePace.Most(PicturePace.ByItself, false, true));
        Assert.AreEqual(PicturePace.AllItCan, PicturePace.Most(PicturePace.AllItCan, false, true), "the player said so");
        Assert.AreEqual(60, PicturePace.Most(PicturePace.AllItCan, true, false));
        Assert.AreEqual(90, PicturePace.Most(90, false, true));
        Assert.AreEqual(60, PicturePace.Most(90, true, false));
        Assert.AreEqual(30, PicturePace.Most(30, true, false));
    }

    [Test]
    public void EveryPlaceOfTheMenuIsFoundAgain()
    {
        for (int k = 0; k <= PicturePace.LastMenuPlace; k++) Assert.AreEqual(k, PicturePace.MenuPlace(PicturePace.AtMenuPlace(k)));
        Assert.AreEqual(0, PicturePace.MenuPlace(77), "a number of another version");
        Assert.AreEqual(PicturePace.ByItself, PicturePace.AtMenuPlace(-3));
    }
}
