using NUnit.Framework;

// The tone curve (#1113): ours unless asked, below the knee a colour is untouched, past it the brightest channel is held under white and keeps rising, what is past white eases toward white, and the glow's start is where the curve puts GlowLook.Threshold.
public class ToneCurveTests
{
    [Test]
    public void OursUnlessAnotherIsAsked()
    {
        Assert.AreEqual(ToneCurve.Kind.Ours, ToneCurve.Read(new string[0]));
        Assert.AreEqual(ToneCurve.Kind.None, ToneCurve.Read(new[] { ToneCurve.Flag, "none" }));
        Assert.AreEqual(ToneCurve.Kind.Aces, ToneCurve.Read(new[] { ToneCurve.Flag, "ACES" }));
        Assert.AreEqual(ToneCurve.Kind.Ours, ToneCurve.Read(new[] { ToneCurve.Flag, "filmic" }));
    }

    [Test]
    public void BelowTheKneeNothingMovesAndAboveItStaysUnderWhite()
    {
        Assert.AreEqual(0.5f, ToneCurve.Held(0.5f));
        Assert.AreEqual(ToneCurve.Knee, ToneCurve.Held(ToneCurve.Knee));
        float last = ToneCurve.Knee;
        for (float m = 0.8f; m < 4f; m *= 1.2f)
        {
            float held = ToneCurve.Held(m);
            Assert.Greater(held, last);
            Assert.Less(held, 1f);
            last = held;
        }
        Assert.LessOrEqual(ToneCurve.Held(50f), 1f);
    }

    [Test]
    public void PastWhiteEasesTowardWhite()
    {
        Assert.AreEqual(0f, ToneCurve.TowardWhite(1f));
        Assert.Greater(ToneCurve.TowardWhite(2.7f), 0.9f);
        Assert.Less(ToneCurve.TowardWhite(1.2f), 0.4f);
    }

    [Test]
    public void TheGlowStartsWhereTheCurvePutsItsThreshold() => Assert.AreEqual(ToneCurve.Held(GlowLook.Threshold), ToneCurve.GlowFrom, 0.005f);
}
