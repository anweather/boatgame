using System.Collections.Generic;
using NUnit.Framework;

// The full clouds are worked out over nine frames where frames come quickly and over four where they do not, every dot has its turn, and frames near the line do not send it to and fro.
public class CloudsSpreadTests
{
    static int After(CloudsSpread spread, float fps, float seconds, bool held = false)
    {
        int side = spread.Side;
        for (float t = 0f; t < seconds; t += 1f / fps) side = spread.Next(1f / fps, held);
        return side;
    }

    [Test]
    public void EveryDotHasItsTurnInNineFrames()
    {
        var met = new HashSet<(int, int)>();
        for (int f = 100; f < 109; f++)
        {
            var (x, y) = CloudsSpread.Turn(f);
            Assert.That(x is >= 0 and < CloudsSpread.Many && y is >= 0 and < CloudsSpread.Many);
            met.Add((x, y));
        }
        Assert.That(met.Count, Is.EqualTo(9));
        Assert.That(CloudsSpread.Turn(-1), Is.EqualTo(CloudsSpread.Turn(8)));
    }

    [Test]
    public void QuickFramesSpreadThemAndSlowOnesDoNot()
    {
        Assert.That(After(new CloudsSpread(), 100f, 4f), Is.EqualTo(CloudsSpread.Many));
        Assert.That(After(new CloudsSpread(), 60f, 4f), Is.EqualTo(CloudsSpread.Few));
        Assert.That(After(new CloudsSpread(), 30f, 4f), Is.EqualTo(CloudsSpread.Few));
    }

    [Test]
    public void ItStaysWhereItIsBetweenTheLines()
    {
        var spread = new CloudsSpread();
        After(spread, 65f, 4f);
        Assert.That(spread.Side, Is.EqualTo(CloudsSpread.Few));
        After(spread, 120f, 4f);
        Assert.That(After(spread, 65f, 4f), Is.EqualTo(CloudsSpread.Many));
        Assert.That(After(spread, 45f, 4f), Is.EqualTo(CloudsSpread.Few));
    }

    [Test]
    public void OneLongFrameDoesNotTurnItBack()
    {
        var spread = new CloudsSpread();
        After(spread, 120f, 4f);
        spread.Next(0.05f, false);
        Assert.That(After(spread, 120f, 0.5f), Is.EqualTo(CloudsSpread.Many));
    }

    [Test]
    public void UnderHeldFramesItIsTheOldFour()
    {
        var spread = new CloudsSpread();
        After(spread, 120f, 4f);
        Assert.That(spread.Next(1f / 120f, true), Is.EqualTo(CloudsSpread.Few));
    }

    [Test]
    public void TheDotsBetweenTakeLessARoundThanInTheRoundOfFourForTheyTakeFromFurtherOff() => Assert.That(8f * CloudsSpread.Between, Is.InRange(0.3f, 0.6f * 3f * 0.33f));
}
