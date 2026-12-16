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
}
