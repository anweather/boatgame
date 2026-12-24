// A crew member's clock follows the host's, holds while the host is not heard and never steps back a little (B386).
using NUnit.Framework;

public class HostClockFollowTests
{
    [Test, Category("Smoke")]
    public void RunsWithTheNetworkWhileTheHostIsHeard()
    {
        var f = new HostClockFollow();
        Assert.AreEqual(20.0, f.At(20.0, 100.0, 1f, 100.0, 100.0), 1e-9);
        Assert.AreEqual(20.5, f.At(20.0, 100.0, 1f, 100.45, 100.5), 1e-9);
        Assert.AreEqual(21.0, f.At(20.0, 100.0, 2f, 100.5, 100.5), 1e-9);
    }

    [Test, Category("Smoke")]
    public void AHostsHitchHoldsTheClockInsteadOfRunningOnAndSteppingBack()
    {
        var f = new HostClockFollow();
        Assert.AreEqual(20.0, f.At(20.0, 100.0, 1f, 100.0, 100.0), 1e-9);
        double held = f.At(20.0, 100.0, 1f, 100.0, 100.6);
        Assert.AreEqual(20.0 + HostClockFollow.MostAhead, held, 1e-9);
        Assert.AreEqual(held, f.At(20.0, 100.0, 1f, 100.0, 101.0), 1e-9);
        Assert.AreEqual(held, f.At(20.1, 100.6, 1f, 100.6, 100.62), 1e-9);
        Assert.AreEqual(20.1 + 0.2 + 0.05, f.At(20.1, 100.6, 1f, 100.85, 100.85), 1e-9);
    }

    [Test, Category("Smoke")]
    public void AHostsClockSetFarBackIsFollowed()
    {
        var f = new HostClockFollow();
        Assert.AreEqual(500.0, f.At(500.0, 100.0, 1f, 100.0, 100.0), 1e-9);
        Assert.AreEqual(30.0, f.At(30.0, 100.1, 1f, 100.1, 100.1), 1e-9);
    }

    [Test]
    public void OneWhoLeftWhileTheirPlansWereMadeDoesNotTakeUpTheHostsClock()
    {
        var f = new HostClockFollow();
        int first = f.Join();
        Assert.IsTrue(f.StillJoined(first), "in the game when the plans are ready: the host's clock is followed");
        f.Leave();
        Assert.IsFalse(f.StillJoined(first), "gone when they are: their own clock runs on");
        int again = f.Join();
        Assert.IsFalse(f.StillJoined(first), "back in the game, the old wait is still not the one to answer");
        Assert.IsTrue(f.StillJoined(again));
    }
}
