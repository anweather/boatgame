using NUnit.Framework;

// The game's day (GameDay, the owner's ruling of 2026-11-25): twenty minutes of play, and a fresh fish keeps ninety of them, about four and a half game days.
public class GameDayTests
{
    [Test]
    public void ADayIsTwentyMinutesOfPlay()
    {
        Assert.That(GameDay.Minutes, Is.EqualTo(20f));
        Assert.That(GameDay.Seconds, Is.EqualTo(1200.0));
        Assert.That(GameDay.Of(1200.0), Is.EqualTo(1.0));
        Assert.That(GameDay.Of(600.0), Is.EqualTo(0.5));
        Assert.That(GameDay.Of(0.0), Is.EqualTo(0.0));
    }

    [Test]
    public void AFreshFishKeepsAboutFourAndAHalfDays()
    {
        Assert.That(GameDay.FreshFishMinutes, Is.EqualTo(90f));
        Assert.That(GameDay.Of(GameDay.FreshFishMinutes * 60.0), Is.EqualTo(4.5).Within(1e-9));
    }
}
