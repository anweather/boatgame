using NUnit.Framework;

// The moonlit night's ink-blue and silver: off unless asked for, nothing with no moon or a thin one, whole from a half moon.
public class MoonSilverTests
{
    [Test]
    public void OnWithNoSwitchAndLeftOutByItsName()
    {
        Assert.That(MoonSilver.Strength(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(MoonSilver.Strength(new[] { "Boat.exe", "-not", "moon-silver" }), Is.EqualTo(0f));
        Assert.That(MoonSilver.Strength(new[] { "Boat.exe", "-moon-silver" }), Is.EqualTo(1f));
        Assert.That(MoonSilver.Strength(new[] { "Boat.exe", "-moon-silver", "0.5" }), Is.EqualTo(0.5f));
        Assert.That(MoonSilver.Shown(0f, 1f, 1f), Is.EqualTo(0f));
    }

    [Test]
    public void NothingWithNoMoonAndWholeFromAHalfMoon()
    {
        Assert.That(MoonSilver.Shown(1f, 0f, 1f), Is.EqualTo(0f));
        Assert.That(MoonSilver.Shown(1f, 1f, 0.1f), Is.EqualTo(0f));
        Assert.That(MoonSilver.Shown(1f, 1f, 0.5f), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(MoonSilver.Shown(1f, 1f, 1f), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(MoonSilver.Shown(1f, 0.5f, 1f), Is.EqualTo(0.5f).Within(1e-5f));
    }
}
