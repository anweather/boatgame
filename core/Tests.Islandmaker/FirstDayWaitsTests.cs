using NUnit.Framework;
using UnityEngine;

// The first day waits (FirstDayWaits): the sun of a new game's first day eases toward an hour past noon and never turns back, whoever sails meets the squall by daylight and lands at sunset, the hours go on from where they stood, the people's days with them, and a crew that stays ashore has its night in the end.
[NonParallelizable, Property("Alone", "puts the world's sun in place, which everything that asks the hour with no pace in hand reads")]
public class FirstDayWaitsTests
{
    SlowSun was;

    [SetUp]
    public void Kept() => was = SlowSun.Now;

    [TearDown]
    public void AsItWas() => SlowSun.Use(was);

    static float Waits(double world) => FirstDayWaits.Waits(world, PaceSettings.Default.startHour, PaceSettings.Default.DaySeconds);

    [Test]
    public void TheSunSlowsAndNeverTurnsBackOrStands()
    {
        double was = 7.0, pace = 1.0 / 50.0;
        for (double w = 1.0; w < FirstDayWaits.MostSeconds; w += 1.0)
        {
            double hour = 7.0 + w / 50.0 + Waits(w), went = hour - was;
            if (w < 600.0) Assert.That(went, Is.GreaterThan(0.0), $"stands at {w} s");
            Assert.That(went, Is.InRange(-1e-5, pace + 1e-5), $"at {w} s");
            pace = went;
            was = hour;
        }
        Assert.That(was, Is.LessThanOrEqualTo(FirstDayWaits.Nears + 1e-3));
    }

    [TestCase(905.0, TestName = "APairSailsPastNoon")]
    [TestCase(1420.0, TestName = "ASlowPairSailsPastNoon")]
    [TestCase(2300.0, TestName = "OneAloneAndSlowSailsPastNoon")]
    public void WhoeverSailsMeetsTheSquallByDay(double sails)
    {
        float shift = FirstDayWaits.Laid(Waits(sails));
        Assert.That(PaceSettings.Default.HourAt(sails, shift), Is.InRange(12.9f, 13.3f));
        Assert.That(PaceSettings.Default.HourAt(sails + 200.0, shift), Is.InRange(16.5f, 17.6f), "and meets the squall by daylight");
        Assert.That(PaceSettings.Default.HourAt(sails + 260.0, shift), Is.InRange(17.6f, 18.8f), "and lands about sunset");
        Assert.IsFalse(FirstDayWaits.Holds(sails + 1.0, shift, false), "once laid it never comes again");
        SlowSun.Use(new SlowSun(PaceSettings.Default[SunPace.Slow], shift / 24.0));
        Assert.AreEqual(PaceSettings.Default.HourAt(sails + 200.0, shift), TalkSettings.Default.HourAt(sails + 200.0), 0.05f, "the people keep the sky's hour");
        Assert.AreEqual(0.0, TalkSettings.Default.Day(sails + 200.0), "it is still the first evening for them");
        Assert.AreEqual(sails + 200.0, TalkSettings.Default.TimeOf(0.0, TalkSettings.Default.HourAt(sails + 200.0)), 1.0, "and back");
    }

    [Test]
    public void ACrewThatStaysHasItsNight()
    {
        Assert.IsTrue(FirstDayWaits.Holds(3599.0, 0f, false));
        Assert.IsFalse(FirstDayWaits.Holds(3600.0, 0f, false));
        Assert.That(PaceSettings.Default.HourAt(3600.0 + 400.0, FirstDayWaits.Laid(Waits(3600.0))), Is.GreaterThan(20f));
    }
}
