// A share of a frame (#1647, FrameTurn): spent when its milliseconds are gone, whole again when the next frame begins, so a part is never more than one past the share.
using NUnit.Framework;

public class FrameTurnTests
{
    [Test]
    public void ItIsSpentAtItsMillisecondsAndWholeAgainNextFrame()
    {
        double now = 5.0;
        var turn = new FrameTurn(1.0, () => now);
        Assert.That(turn.Spent, Is.False);
        now += 0.0009;
        Assert.That(turn.Spent, Is.False);
        now += 0.0002;
        Assert.That(turn.Spent, Is.True);
        now += 0.016;
        turn.Again();
        Assert.That(turn.Spent, Is.False);
        now += 0.0011;
        Assert.That(turn.Spent, Is.True, "the part done after the yield counts to the new frame");
    }
}
