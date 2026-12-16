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
    public void TheKeysPageTeachesLookingThrowingAndTheMenuOnEachDeviceAndWhereANoteIsKept()
    {
        foreach (bool pad in new[] { false, true })
        {
            string keys = MenuWords.Keys(pad);
            StringAssert.Contains("Look", keys);
            StringAssert.Contains("To throw", keys);
            StringAssert.Contains("Menu", keys);
            StringAssert.Contains("notes folder", keys);
            StringAssert.DoesNotContain("F2", keys);
            StringAssert.DoesNotContain("Debug", keys);
        }
        StringAssert.Contains("<b>Esc</b>", MenuWords.Keys(false));
        StringAssert.Contains("<b>Start</b>", MenuWords.Keys(true));
        StringAssert.Contains("triggers", MenuWords.Keys(true));
        StringAssert.DoesNotContain("WASD", MenuWords.Keys(true));
    }
}
