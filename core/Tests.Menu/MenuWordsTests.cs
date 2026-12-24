// The menu's words that change with what the player does: the join code screen and the Play together page's Join row.
using NUnit.Framework;

public class MenuWordsTests
{
    [Test, Category("Smoke")]
    public void TheJoinCodeScreenSaysWhatIsLeftAndHowByDevice()
    {
        Assert.AreEqual("6 more", MenuWords.CodeMiddle("", 6, null));
        Assert.AreEqual("2 more", MenuWords.CodeMiddle("BCDF", 6, null));
        Assert.AreEqual("G", MenuWords.CodeMiddle("BCDF", 6, 'G'));
        Assert.AreEqual("Join", MenuWords.CodeMiddle("BCDFGH", 6, 'G'));
        StringAssert.Contains("stick", MenuWords.CodeHint(true));
        StringAssert.Contains("Backspace", MenuWords.CodeHint(false));
    }

    [Test, Category("Smoke")]
    public void TheJoinRowSaysACodeOrAnAddressOnThisNetwork()
    {
        Assert.AreEqual("Join BCD678", MenuWords.JoinTyped(" bcd678 "));
        Assert.AreEqual("Join 192.168.1.20 on this network", MenuWords.JoinTyped("192.168.1.20"));
        Assert.AreEqual("Join localhost on this network", MenuWords.JoinTyped("localhost"));
        Assert.IsFalse(MenuWords.IsAddress("BCD678"));
    }

    [Test, Category("Smoke")]
    public void TheLogSaysWhereACrewMateWasSaved()
    {
        Assert.AreEqual(", ashore", MenuWords.WhereSaved(false, true, 0));
        Assert.AreEqual(", aboard the ship", MenuWords.WhereSaved(true, true, 0));
        Assert.AreEqual(", aboard own raft 2", MenuWords.WhereSaved(true, false, 1));
        Assert.AreEqual(", aboard", MenuWords.WhereSaved(true, false, -1));
    }

    [Test, Category("Smoke")]
    public void TheKeysPageTeachesLookingThrowingAndTheMenuOnEachDeviceAndWhereANoteIsKept()
    {
        foreach (bool pad in new[] { false, true })
        {
            string keys = MenuWords.Keys(pad);
            StringAssert.Contains("Look", keys);
            StringAssert.Contains("To throw", keys);
            StringAssert.Contains("hold one down to take hold with that hand", keys);
            StringAssert.Contains("Raise an open hand", keys);
            StringAssert.Contains("Menu", keys);
            StringAssert.Contains("notes folder", keys);
            StringAssert.DoesNotContain("F2", keys);
            StringAssert.DoesNotContain("Debug", keys);
        }
        StringAssert.Contains("<b>Esc</b>", MenuWords.Keys(false));
        StringAssert.Contains("<b>Start</b>", MenuWords.Keys(true));
        StringAssert.Contains("triggers", MenuWords.Keys(true));
        StringAssert.Contains("bumper", MenuWords.Keys(true));
        StringAssert.Contains("<b>middle mouse</b> or <b>E</b>, held", MenuWords.Keys(false), "a trackpad has no middle button");
        StringAssert.DoesNotContain("WASD", MenuWords.Keys(true));
    }

    [Test, Category("Smoke")]
    public void TheKeysPageNamesTheLettersOnThisKeyboard()
    {
        Assert.AreEqual("WASD", MenuWords.Moving("W", "A", "S", "D"));
        Assert.AreEqual("Z Q S D", MenuWords.Moving("Z", "Q", "S", "D"));
        Assert.AreEqual("WASD", MenuWords.Moving(null, "A", "S", "D"));
        Assert.AreEqual("WASD", MenuWords.Moving("Num 8", "A", "S", "D"));
        string french = MenuWords.Keys(false, MenuWords.Moving("Z", "Q", "S", "D"));
        StringAssert.Contains("Move  <b>Z Q S D</b>", french);
        StringAssert.DoesNotContain("WASD", french);
        Assert.AreEqual("by itself", MenuWords.PicturesASecond(PicturePace.ByItself));
        Assert.AreEqual("at most 90", MenuWords.PicturesASecond(90));
    }

    [Test, Category("Smoke")]
    public void EachSettingShowsItsValueInWordsOrNumbers()
    {
        Assert.AreEqual("70%", MenuWords.Percent(0.7f));
        Assert.AreEqual("0%", MenuWords.Percent(0f));
        Assert.AreEqual("100%", MenuWords.Percent(1f));
        Assert.AreEqual("x1", MenuWords.Times(1f));
        Assert.AreEqual("x1.25", MenuWords.Times(1.25f));
        Assert.AreEqual("x0.5", MenuWords.Times(0.5f));
        Assert.AreEqual("1920 x 1080", MenuWords.ScreenSize(1920, 1080));
        Assert.AreEqual("", MenuWords.ScreenSize(0, 0));
        Assert.AreEqual("low", MenuWords.Detail(0f));
        Assert.AreEqual("middle", MenuWords.Detail(1f));
        Assert.AreEqual("high", MenuWords.Detail(2f));
        Assert.AreEqual("by itself", MenuWords.PictureSize(0));
        Assert.AreEqual("100%", MenuWords.PictureSize(100));
        Assert.AreEqual("67%", MenuWords.PictureSize(67));
        Assert.AreEqual("on", MenuWords.Edges(EdgeSmoothing.On, false));
        Assert.AreEqual("off", MenuWords.Edges(EdgeSmoothing.Off, false));
        Assert.AreEqual("by itself: full", MenuWords.Edges(EdgeSmoothing.ByItself, false));
        Assert.AreEqual("by itself: lighter", MenuWords.Edges(EdgeSmoothing.ByItself, true));
        Assert.AreEqual("75°", MenuWords.Degrees(75f));
    }

    [Test]
    public void TheMenuSaysWhenTheMachineChoseTheLighterSmoothingAndOnlyThen()
    {
        StringAssert.Contains("The game chose", MenuWords.EdgesAbout(EdgeSmoothing.ByItself, true));
        StringAssert.Contains("Set it to on", MenuWords.EdgesAbout(EdgeSmoothing.ByItself, true));
        Assert.AreEqual("", MenuWords.EdgesAbout(EdgeSmoothing.ByItself, false));
        Assert.AreEqual("", MenuWords.EdgesAbout(EdgeSmoothing.On, false));
        Assert.AreEqual("", MenuWords.EdgesAbout(EdgeSmoothing.Off, false));
    }
}
