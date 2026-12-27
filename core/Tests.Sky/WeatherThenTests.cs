using NUnit.Framework;
using UnityEngine;

// The weather at a place a while ago (WeatherThen, #1748): the same whoever asks and in whatever order, and held only for the world, the pace and the hour it was made for.
public class WeatherThenTests
{
    static readonly Vector2 At = new(11784f, -59666f);

    [Test]
    public void TheSameWhoeverAsksAndInWhateverOrder()
    {
        var one = new WeatherThen(1, Pace.Settings, 0f).RainRound(At);
        var other = new WeatherThen(1, Pace.Settings, 0f).RainRound(At);
        float most = 0f;
        for (int k = 0; k < 120; k++) most = Mathf.Max(most, one(Vector2.zero, 17000.0 + k * 30.0));
        Assert.That(most, Is.GreaterThan(0.2f));
        for (int k = 119; k >= 0; k -= 7) Assert.That(other(Vector2.zero, 17000.0 + k * 30.0), Is.EqualTo(one(Vector2.zero, 17000.0 + k * 30.0)));
    }

    [Test]
    public void ItIsMadeAgainWhenTheHourIsMoved()
    {
        var then = new WeatherThen(1, Pace.Settings, 0f);
        Assert.That(then.Holds(1, Pace.Settings, 0f), Is.True);
        Assert.That(then.Holds(1, Pace.Settings, 2f), Is.False);
        Assert.That(then.Holds(2, Pace.Settings, 0f), Is.False);
    }
}
