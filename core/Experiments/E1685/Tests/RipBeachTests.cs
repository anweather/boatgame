// The trial beach of #1685 held to what its answer says: its slope, its gap, where the surf's own sums leave the line dark, and where the rip is drawn.
using NUnit.Framework;
using UnityEngine;

public class RipBeachTests
{
    const float Light = 0.92f, Fresh = 1.24f, Strong = 2.08f;

    static float High(RipBeach b, float along, float off) => b.Height(new Vector2(along, b.Edge(along) - off));

    [Test]
    public void ThePlainBeachGoesDownOneInTwentyTwo()
    {
        var b = new RipBeach(RipBed.Plain, 0f, 0f);
        Assert.That(High(b, 30f, 44f), Is.EqualTo(-2f).Within(1e-3f));
        Assert.That(High(b, 30f, 10f) - High(b, 30f, 32f), Is.EqualTo(1f).Within(1e-3f));
    }

    [Test]
    public void TheBarStandsAMetreDownAndTheGapIsDeeper()
    {
        var b = new RipBeach(RipBed.Bar, 15f, 0f);
        Assert.That(High(b, 70f, RipBeach.BarOut), Is.EqualTo(-RipBeach.BarDeep).Within(0.15f));
        Assert.That(High(b, 70f, 24f), Is.LessThan(High(b, 70f, RipBeach.BarOut) - 0.2f), "a trough inside it");
        Assert.That(High(b, 0f, RipBeach.BarOut), Is.LessThan(-1.8f));
    }

    [Test]
    public void ThereAndBackBetweenTheBeachsPlacesAndTheWorlds()
    {
        var back = RipBeach.Local(RipBeach.World(37f, -51f));
        Assert.That(back.x, Is.EqualTo(37f).Within(1e-3f));
        Assert.That(back.y, Is.EqualTo(-51f).Within(1e-3f));
    }

    [Test]
    public void TheSandIsScoopedInBehindTheGapOnly()
    {
        RipBeach with = new(RipBed.Bar, 15f, 20f), none = new(RipBed.Bar, 0f, 20f);
        Assert.That(with.Edge(20f) - none.Edge(20f), Is.EqualTo(4f).Within(1e-3f));
        Assert.That(with.Edge(80f), Is.EqualTo(none.Edge(80f)).Within(1e-3f));
    }

    [TestCase(Light)]
    [TestCase(Fresh)]
    [TestCase(Strong)]
    public void AFifteenMetreGapIsDarkOnTheBarAndNowhereElse(float sea)
    {
        var read = new SurfRead(new RipBeach(RipBed.Bar, 15f, 0f));
        Assert.That(read.DarkAcross(RipBeach.BarOut, sea, -30f, 30f), Is.InRange(12f, 22f));
        Assert.That(read.DarkAcross(RipBeach.BarOut, sea, 60f, 120f), Is.Zero);
    }

    [Test]
    public void AFortyMetreGapLetsTheWavesInOnceTheSeaIsFresh()
    {
        var read = new SurfRead(new RipBeach(RipBed.Bar, 40f, 0f));
        Assert.That(read.DarkAcross(RipBeach.BarOut, Light, -30f, 30f), Is.GreaterThan(30f));
        Assert.That(read.WhiteMetres(0f, Fresh), Is.GreaterThan(read.WhiteMetres(70f, Fresh)));
    }

    [Test]
    public void AStrongSeaBreaksOutsideTheBarAcrossTheGapToo()
    {
        var read = new SurfRead(new RipBeach(RipBed.Bar, 15f, 0f));
        Assert.That(read.Front(0f, -60f, Strong, out _), Is.GreaterThan(SurfRead.White));
        Assert.That(read.Front(0f, -60f, Light, out _), Is.LessThan(SurfRead.Dark));
    }

    [Test]
    public void TheRipIsDrawnThroughTheGapAndDiesOutPastTheBreakers()
    {
        var gap = new RipBeach(RipBed.Bar, 15f, 0f);
        var drawn = new BeachDrawn(gap, "raft", Light, true, 0f);
        Assert.That(drawn.Rip(new Vector2(0f, -34f)), Is.GreaterThan(0.95f));
        Assert.That(drawn.Rip(new Vector2(40f, -34f)), Is.Zero);
        Assert.That(drawn.Rip(new Vector2(0f, -120f)), Is.Zero);
        Assert.That(new BeachDrawn(gap, "raft", Light, false, 0f).Rip(new Vector2(0f, -34f)), Is.Zero);
        Assert.That(new BeachDrawn(new RipBeach(RipBed.Bar, 0f, 0f), "raft", Light, true, 0f).Rip(new Vector2(0f, -34f)), Is.Zero);
    }
}
