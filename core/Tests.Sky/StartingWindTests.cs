// The starting wind and the first trip's gust (StartingWind, T16), and the wind's gusts (WindGusts, D12), as plain C#: the strength before, through and after the gust, felt by the sails and remembered by the sea; the gusts within their bounds, the same for the same seed and time, and drifting with the clock.
using NUnit.Framework;
using UnityEngine;

public class StartingWindTests
{
    [Test]
    public void TheGustRisesHoldsAndLeavesTheStartingWindAtHalf()
    {
        const double at = 100.0;
        float S(double t, bool felt = true) => StartingWind.Strength(t, at, 1.6f, StartingWind.GustStrength, StartingWind.GustLeaves, felt);
        Assert.AreEqual(1.6f, StartingWind.Strength(50.0, double.NaN, 1.6f, 5f, 0.5f, true));
        Assert.AreEqual(1.6f, S(99.9));
        Assert.AreEqual((1.6f + StartingWind.GustStrength) * 0.5f, S(at + StartingWind.Rises * 0.5), 1e-4f);
        Assert.AreEqual(StartingWind.GustStrength, S(at + 2.0));
        Assert.AreEqual((StartingWind.GustStrength + 0.8f) * 0.5f, S(at + StartingWind.Holds + StartingWind.Rises * 0.5), 1e-4f);
        Assert.AreEqual(0.8f, S(at + 10.0), 1e-5f);
        Assert.AreEqual(1.6f, S(at + 2.0, false), "the sea's memory does not take the gust in");
        Assert.AreEqual(0.8f, S(at + 10.0, false), 1e-5f);
    }

    [Test]
    public void TheGustIsToldNearTheDockAndStrikesWhereTheRaftWillBe()
    {
        Assert.IsFalse(StartingWind.Comes(StartingWind.GustAt + 0.1f));
        Assert.IsTrue(StartingWind.Comes(StartingWind.GustAt - 0.1f));
        Assert.AreEqual(new Vector2(10f + 2f * StartingWind.Warns, 5f - StartingWind.Warns), StartingWind.StrikesAt(new Vector2(10f, 5f), new Vector2(2f, -1f)));
    }

    [Test]
    public void TheGustsStayWithinTheirBoundsAndDriftWithTheClock()
    {
        var a = new WindGusts();
        var b = new WindGusts();
        float least = float.MaxValue, most = 0f, moved = 0f;
        for (int i = 0; i < 200; i++)
        {
            var at = new Vector3(i * 37f, 0f, i * -23f);
            a.Set(1, 30.0 + i);
            b.Set(1, 30.0 + i);
            float g = a.At(at, 0.15f);
            Assert.AreEqual(g, b.At(at, 0.15f));
            least = Mathf.Min(least, g);
            most = Mathf.Max(most, g);
            a.Set(1, 90.0 + i);
            moved = Mathf.Max(moved, Mathf.Abs(a.At(at, 0.15f) - g));
        }
        TestContext.Out?.WriteLine($"gusts 0.15: {least:0.000} to {most:0.000} of the steady wind; a minute later up to {moved:0.000} apart");
        Assert.GreaterOrEqual(least, 0.85f - 1e-5f);
        Assert.LessOrEqual(most, 1.21f + 1e-5f);
        Assert.Greater(most - least, 0.05f);
        Assert.Greater(moved, 0.01f);
    }
}
