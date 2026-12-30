// The texts the crew's world is kept in (KeptText): the holder's own text is what is saved, a loaded one is handed on untouched until its holder takes it, and it is taken once; a new game begins with none.
using NUnit.Framework;

public class KeptTextTests
{
    [SetUp, TearDown]
    public void None() => KeptText.Reset();

    [Test]
    public void ALoadedTextIsSavedAsItCameUntilItsHolderTakesItOnce()
    {
        KeptText.Song.Text = () => "sung";
        KeptText.Song.Loaded = "of old";
        Assert.AreEqual("of old", KeptText.Song.Saved);
        Assert.IsTrue(KeptText.Song.Take(out string loaded));
        Assert.AreEqual("of old", loaded);
        Assert.AreEqual("sung", KeptText.Song.Saved);
        Assert.IsFalse(KeptText.Song.Take(out _));
    }

    [Test]
    public void EachTextIsItsOwnAndANewGameHasNone()
    {
        KeptText.Ruin.Loaded = "";
        KeptText.Asks.Text = () => "asked";
        Assert.AreEqual("", KeptText.Shores.Saved);
        Assert.IsTrue(KeptText.Ruin.Take(out string empty) && empty == "");
        KeptText.Reset();
        Assert.AreEqual("", KeptText.Asks.Saved);
    }

    [Test]
    public void AFriendsOwnSaveStillWaitingIsNotReadInTheHostsWorld()
    {
        KeptText.Shores.Text = () => "the host's";
        KeptText.Shores.Loaded = "my own";
        KeptText.NothingToLoad();
        Assert.IsFalse(KeptText.Shores.Take(out _));
        Assert.AreEqual("the host's", KeptText.Shores.Saved);
    }
}
