// The world's own switches (B254, SwitchPlan): the gong strikes on through dawn, noon, dusk and night and round again, always moving the day on, never back.
using NUnit.Framework;

public class SwitchTests
{
    [Test]
    public void TheGongStrikesOnThroughTheDay()
    {
        float hour = 3f;
        var seen = new System.Collections.Generic.List<string>();
        for (int k = 0; k < 5; k++)
        {
            var (name, to) = SwitchPlan.Hours[SwitchPlan.Next(hour)];
            float by = SwitchPlan.Forward(hour, to);
            Assert.That(by, Is.GreaterThan(0f).And.LessThan(24f), $"from {hour} to {name}: forward");
            hour = (hour + by) % 24f;
            Assert.AreEqual(to, hour, 1e-3f);
            seen.Add(name);
        }
        Assert.AreEqual(new[] { "dawn", "noon", "dusk", "night", "dawn" }, seen.ToArray());
    }

    [Test]
    public void JustPastAnHourItGoesToTheNext()
    {
        Assert.AreEqual("noon", SwitchPlan.Hours[SwitchPlan.Next(6.1f)].name);
        Assert.AreEqual("dawn", SwitchPlan.Hours[SwitchPlan.Next(23.5f)].name);
    }

    [Test]
    public void TheDebugPagesTimeGoesTheNearWay()
    {
        Assert.AreEqual(-2f, SwitchPlan.Nearest(8f, 6f), 1e-4f);
        Assert.AreEqual(7f, SwitchPlan.Nearest(23f, 6f), 1e-4f);
    }

    [Test]
    public void TheDayMovesOnAtAWholeSecondOfTheSharedClock()
    {
        foreach (double now in new[] { 0.0, 33.2, 33.5, 33.9, 34.0, 1234.49, 86399.7 })
        {
            double at = SwitchPlan.DayMovesAt(now);
            Assert.AreEqual(System.Math.Floor(at), at, $"from {now}: a whole second");
            Assert.That(at - now, Is.GreaterThanOrEqualTo(SwitchPlan.MovesAfter).And.LessThan(SwitchPlan.MovesAfter + 1.0), $"from {now}: far enough on for the joiners to hear of it first");
        }
    }
}
