// The trees' sway in the wind (B165, SwayPlan): still in a calm, more with more wind and thrashing in a storm, the same for the same clock and wind wherever it is worked out, smooth through the phases' wrap, and the shares the shapes give their vertices (the foot never moves, the top the most, a frond's tip more than its base).
using NUnit.Framework;
using UnityEngine;

public class SwayPlanTests
{
    static readonly Vector3 Downwind = new Vector3(1f, 0f, 0f), Up = Vector3.up;
    static readonly Vector4 Top = SwayPlan.Vertex(10f, 10f, 0f, 0f, 0f), Tip = SwayPlan.Vertex(10f, 10f, 1f, 1.3f, 4f);

    static float Most(float speed, Vector4 sway)
    {
        float most = 0f;
        for (int i = 0; i < 400; i++)
        {
            var n = SwayPlan.At(1000.0 + i * 0.05, speed);
            most = Mathf.Max(most, SwayPlan.Moved(Vector3.zero, sway, Downwind, Up, 1f, n, 0.7f).magnitude);
        }
        return most;
    }

    [Test]
    public void StillInACalm()
    {
        Assert.AreEqual(0f, Most(0f, Top), 1e-6f);
        Assert.AreEqual(0f, Most(0f, Tip), 1e-6f);
        Assert.AreEqual(0f, Most(SwayPlan.StillBelow, Tip), 1e-6f);
    }

    [Test]
    public void MoreWithMoreWind()
    {
        float light = Most(4f, Tip), fresh = Most(10f, Tip), gale = Most(18f, Tip), storm = Most(26f, Tip);
        TestContext.Out?.WriteLine($"a frond's tip moves at most {light:0.000} m in 4 m/s, {fresh:0.000} in 10, {gale:0.000} in 18, {storm:0.000} in 26");
        Assert.Greater(light, 0.02f);
        Assert.Greater(fresh, light);
        Assert.Greater(gale, fresh);
        Assert.Greater(storm, gale);
        Assert.Greater(storm, 1f);
        float top = Most(26f, Top);
        Assert.Greater(top, 0.5f);
        Assert.Less(top, 2f);
    }

    [Test]
    public void TheSameForTheSameClockAndWind()
    {
        var a = SwayPlan.At(12345.678, 9f);
        var b = SwayPlan.At(12345.678, 9f);
        Assert.AreEqual(a.Phases, b.Phases);
        Assert.AreEqual(a.Bend, b.Bend);
        Assert.AreEqual(a.Flap, b.Flap);
    }

    [Test]
    public void SmoothThroughTheWrap()
    {
        foreach (float hz in new[] { SwayPlan.RockHzA, SwayPlan.RockHzB, SwayPlan.FlapHzSlow, SwayPlan.FlapHzFast })
        {
            double wrap = SwayPlan.Period / hz;
            float before = SwayPlan.Phase(wrap - 0.001, hz), after = SwayPlan.Phase(wrap + 0.001, hz);
            Assert.AreEqual(Mathf.Sin(before), Mathf.Sin(after), 0.05f, $"{hz} Hz");
            Assert.That(SwayPlan.Phase(1e7, hz), Is.InRange(0f, 2f * Mathf.PI));
        }
    }

    [Test]
    public void TheFootStaysTheTopMovesMost()
    {
        var foot = SwayPlan.Vertex(0f, 10f, 0f, 0f, 0f);
        var half = SwayPlan.Vertex(5f, 10f, 0f, 0f, 0f);
        Assert.AreEqual(0f, Most(26f, foot), 1e-6f);
        Assert.Less(Most(26f, half), Most(26f, Top) * 0.3f);
        var frondBase = SwayPlan.Vertex(10f, 10f, 0f, 1.3f, 4f);
        Assert.Greater(Most(10f, Tip), Most(10f, frondBase) + 0.05f);
    }

    [Test]
    public void TheGustMovesItMore()
    {
        var n = SwayPlan.At(500.0, 12f);
        float calmer = (SwayPlan.Moved(Vector3.zero, Tip, Downwind, Up, 0.5f, n, 0f)).magnitude;
        float gusty = (SwayPlan.Moved(Vector3.zero, Tip, Downwind, Up, 1.5f, n, 0f)).magnitude;
        Assert.Greater(gusty, calmer);
    }
}
