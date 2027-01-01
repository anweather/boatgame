// The first minutes told a line each (MinutesTold): the numbers of a made-up minute, a new minute begun clean, and silence after the last.
using NUnit.Framework;

public class MinutesToldTests
{
    static string Played(MinutesTold told, ref double now, int pictures, double ms, double lastMs, ref long heap)
    {
        string said = null;
        for (int k = 0; k < pictures; k++)
        {
            double one = k == pictures - 1 ? lastMs : ms;
            now += one / 1000.0;
            heap += k % 100 == 0 ? -50 << 20 : 1 << 20;
            said = told.Picture(one, now, 1.5, heap, (int)(now / 30.0), () => 0.0, () => "[Islands.Update:9.0]", () => new MinutesTold.Held(120L << 20, 700L << 20, 900L << 20, 5000L << 20)) ?? said;
        }
        return said;
    }

    [Test]
    public void AMinuteIsToldOnceItIsOverAndTheNextBeginsClean()
    {
        var told = new MinutesTold();
        double now = 100.0;
        long heap = 1L << 30;
        string first = Played(told, ref now, 5971, 10.0, 700.0, ref heap);
        TestContext.Out?.WriteLine(first);
        Assert.That(first, Does.StartWith("MINUTE 1: 99 pictures a second, half within 10.2 ms, 99 in 100 within 10.2, the longest 700; 1 over 33 ms, 1 over 100; brought in 1.50 ms a picture, 1.5 at most;").Or.StartWith("MINUTE 1: 99 pictures a second, half within 10.3 ms"));
        Assert.That(first, Does.Contain("cores at work; held 120 MB of C# in use of 700 set aside, 900 set aside by Unity, 5000 by the program in all; [Islands.Update:9.0]"));
        string second = Played(told, ref now, 6001, 10.0, 10.0, ref heap);
        Assert.That(second, Does.StartWith("MINUTE 2: 100 pictures a second").And.Contain("the longest 10; 0 over 33 ms, 0 over 100"));
    }

    [Test]
    public void AfterTheLastNothingIsToldAndNothingAsked()
    {
        var told = new MinutesTold();
        double now = 0.0;
        long heap = 0L;
        for (int m = 0; m < MinutesTold.Minutes; m++) Assert.That(Played(told, ref now, 6002, 10.0, 10.0, ref heap), Does.StartWith("MINUTE " + (m + 1)));
        Assert.That(told.Done, Is.True);
        Assert.That(told.Picture(10.0, now + 100.0, 0.0, 0L, 0, () => throw new System.Exception("asked"), () => throw new System.Exception("asked"), () => throw new System.Exception("asked")), Is.Null);
    }
}
