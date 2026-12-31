// What the host tells whole is shown once, and once more after a join (ToldOnce): somebody who left, opened their own save and joined the same host again sees the host's ship and islands, not their own.
using NUnit.Framework;

public class ToldOnceTests
{
    [Test]
    public void JoiningTheSameHostAgainShowsTheHostsShipAgain()
    {
        var name = new ToldOnce();
        Assert.IsTrue(name.New(false));
        Assert.IsFalse(name.New(false));
        name.Joined();
        Assert.IsTrue(name.New(false), "one's own save was opened in between");
        Assert.IsFalse(name.New(false));
        Assert.IsTrue(name.New(true));
    }
}
