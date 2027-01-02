using NUnit.Framework;

// The garbage collector begins when enough has been thrown away since it was last through, and falls behind by a bounded amount.
public sealed class CollectorPaceTests
{
    const long Mb = CollectorPace.Mega;

    static (int begun, long most) Played(double litterPerPicture, int pictures, double sweptPerMs)
    {
        var pace = new CollectorPace(512 * Mb, 1f);
        double live = 900, litter = 0, left = 0;
        int begun = 0;
        long most = 0;
        for (int k = 0; k < pictures; k++)
        {
            litter += litterPerPicture;
            long used = (long)((live + litter) * Mb);
            most = System.Math.Max(most, used);
            bool was = pace.Running;
            float ms = pace.Slice(used);
            if (ms <= 0f) continue;
            if (!was) (begun, left) = (begun + 1, live + litter);
            left -= ms * sweptPerMs;
            if (left > 0) continue;
            litter = 0;
            pace.Through((long)(live * Mb));
        }
        return (begun, most);
    }

    [Test]
    public void AMinuteOfLandComingInBeginsItAFewTimesAndNotAHundredAndFifty()
    {
        var (begun, most) = Played(1.5, 6000, 4);
        Assert.That(begun, Is.InRange(5, 20));
        Assert.That(most, Is.LessThan(2200 * Mb));
    }

    [Test]
    public void ThrowingAwayFourTimesAsMuchIsStillKeptUpWith() => Assert.That(Played(6, 6000, 4).most, Is.LessThan(2600 * Mb));

    [Test]
    public void AQuietMinuteDoesNotBeginIt() => Assert.That(Played(0.002, 6000, 4).begun, Is.Zero);

    [Test]
    public void ASmallMachineGivesItLessRoom() => Assert.That(CollectorPace.Every(16000), Is.LessThan(CollectorPace.Every(32000)));

    [Test]
    public void ALastStepThatHeldEveryThreadIsGivenTheTimeToEndAndOnlyThat()
    {
        var pace = new CollectorPace(512 * Mb, 1f);
        pace.Slice(900 * Mb);
        Assert.That(pace.Slice(1412 * Mb), Is.EqualTo(1f));
        pace.Took(1.2f);
        Assert.That(pace.Slice(1412 * Mb), Is.EqualTo(1f));
        pace.Took(36f);
        Assert.That(pace.Slice(1412 * Mb), Is.EqualTo(CollectorPace.Ends));
        pace.Through(900 * Mb);
        Assert.That(pace.Slice(1000 * Mb), Is.Zero);
        Assert.That(pace.Slice(1412 * Mb), Is.EqualTo(1f));
    }
}
