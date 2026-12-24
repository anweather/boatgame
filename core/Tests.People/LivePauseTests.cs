// Somebody stopped on their way by a talk (#1567, LivePause): their own time slows to a stand and never runs back, goes on after and catches the clock up, with no jump in where they are or in how fast, the same whenever it is asked; a second talk before the first is worked off; a talk shorter than the stopping.
using NUnit.Framework;

public class LivePauseTests
{
    static LivePause Held(params (float from, float to)[] all)
    {
        var p = new LivePause();
        foreach (var (from, to) in all)
        {
            p.Begin(from);
            if (!float.IsPositiveInfinity(to)) p.End(to);
        }
        return p;
    }

    [Test]
    public void TheyStandWhileItLastsAndAreWhereTheyWouldHaveBeenAfter()
    {
        var p = Held((10f, 18f));
        Assert.AreEqual(9f, p.Own(9f));
        Assert.AreEqual(p.Own(11f), p.Own(17.9f), 1e-3f);
        Assert.Greater(p.Behind(18f), 7f);
        Assert.AreEqual(0f, p.Behind(18f + 60f), 1e-3f);
        Assert.AreEqual(0f, p.Open(9.9f));
        Assert.AreEqual(1f, p.Open(14f), 1e-3f);
        Assert.AreEqual(0f, p.Open(19f), 1e-3f);
    }

    [TestCase(10f, 18f, 24f, 31f)]
    [TestCase(10f, 10.1f, 10.9f, 12f)]
    [TestCase(10f, 40f, 40.2f, 44f)]
    public void NothingRunsBackAndNothingJumps(float a, float b, float c, float d)
    {
        var p = Held((a, b), (c, d));
        const float step = 0.02f;
        float was = p.Own(5f), rate = 1f;
        for (float t = 5f + step; t < 250f; t += step)
        {
            float own = p.Own(t), now = (own - was) / step;
            Assert.That(now, Is.InRange(-0.02f, 1f + LivePause.Hurries + 0.05f), $"{t}");
            Assert.Less(System.Math.Abs(now - rate), 0.3f, $"{t}");
            was = own;
            rate = now;
        }
        Assert.AreEqual(250f, p.Own(250f), 0.05f);
    }

    [Test]
    public void AnOpenPauseIsOpenAndEndsNoSoonerThanTheStopping()
    {
        var p = Held((10f, float.PositiveInfinity));
        Assert.IsTrue(p.IsOpen);
        Assert.AreEqual(p.Own(12f), p.Own(500f), 0.02f);
        p.End(10.05f);
        Assert.IsFalse(p.IsOpen);
        Assert.AreEqual(1f, p.Open(10f + LivePause.Opens), 1e-3f);
    }
}
