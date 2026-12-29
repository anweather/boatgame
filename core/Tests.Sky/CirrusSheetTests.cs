using System;
using System.Linq;
using NUnit.Framework;

// The high thin cloud drawn as a sheet (CirrusSheet, CirrusSmoke, #1814): off unless asked for and only in the sky with every look; its tile the same every time and with no seam; any share of the sky can be asked of its smoke; it runs no way more than another, so no lines run to one point; and the ripples and the streaks are few.
public class CirrusSheetTests
{
    const int N = CirrusSmoke.Side;
    static readonly byte[] texture = CirrusSmoke.Texture();

    static float At(int x, int y, int part) => texture[((y & (N - 1)) * N + (x & (N - 1))) * CirrusSmoke.Channels + part] / 255f;

    static float Step(int part, int dx, int dy, Func<int, (int x, int y)> from) => Enumerable.Range(0, N).Average(i => MathF.Abs(At(from(i).x + dx, from(i).y + dy, part) - At(from(i).x, from(i).y, part)));

    [Test]
    public void OffUnlessAskedForAndOnlyWithEveryLook()
    {
        Assert.That(CirrusSheet.Asked(new[] { "Boat.exe" }), Is.False);
        Assert.That(CirrusSheet.Asked(new[] { "Boat.exe", CirrusSheet.Flag }), Is.True);
        Assert.That(CirrusSheet.Asked(new[] { "Boat.exe", CirrusSheet.Flag, "-not", "cirrus-combed" }), Is.False, "the thin cloud left out is left out");
        Assert.That(CirrusSheet.Drawn(SkyLooks.All), Is.False, "no switch was given to this run");
    }

    [Test]
    public void TheSameSmokeEveryTime() => Assert.That(CirrusSmoke.Texture(), Is.EqualTo(texture));

    [Test]
    public void TheTileMeetsItselfWithNoSeam()
    {
        for (int part = 0; part < CirrusSmoke.Channels; part++)
        {
            float across = Enumerable.Range(0, 16).Average(k => Step(part, 1, 0, i => (k * 61 + 9, i))), down = Enumerable.Range(0, 16).Average(k => Step(part, 0, 1, i => (i, k * 61 + 9)));
            Assert.That(Step(part, 1, 0, i => (N - 1, i)), Is.LessThan(across * 2.5f), $"part {part}");
            Assert.That(Step(part, 0, 1, i => (i, N - 1)), Is.LessThan(down * 2.5f), $"part {part}");
        }
    }

    [Test]
    public void AnyShareOfTheSkyCanBeAskedOfTheSmoke()
    {
        foreach (float share in new[] { 0.1f, 0.3f, 0.5f, 0.8f }) Assert.That(Enumerable.Range(0, N * N).Average(i => texture[i * CirrusSmoke.Channels] > 255f * (1f - share) ? 1f : 0f), Is.EqualTo(share).Within(0.01f));
    }

    [Test]
    public void TheSmokeRunsNoWayMoreThanAnother()
    {
        float along = Enumerable.Range(0, 64).Average(k => Step(0, 6, 0, i => (i, k * 16))), across = Enumerable.Range(0, 64).Average(k => Step(0, 0, 6, i => (k * 16, i)));
        Assert.That(along / across, Is.InRange(0.8f, 1.25f));
    }

    [Test]
    public void TheRipplesAndTheStreaksAreFew()
    {
        Assert.That(Enumerable.Range(0, N * N).Average(i => MathF.Abs(texture[i * CirrusSmoke.Channels + 1] / 255f - 0.5f) > 0.1f ? 1f : 0f), Is.InRange(0.02f, 0.4f));
        Assert.That(Enumerable.Range(0, N * N).Average(i => texture[i * CirrusSmoke.Channels + 3] / 255f), Is.InRange(0.005f, 0.12f));
    }
}
