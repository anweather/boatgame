using System.Linq;
using NUnit.Framework;

// The levels the bench writes (brief 221): nothing is changed without -ears, and with it every kind of sound the game plays has a number of its own.
public class EarLevelsTests
{
    static readonly string[] Groups = { "Wind", "Sea", "Hull", "Rain", "Creak", "Whirlpool", "Motor", "Landing", "Surf", "Falls", "Stream", "Fire", "Wood", "Birds", "Steps", "Oars", "Sail", "Water", "Anchor", "Logs", "Under", "Thunder", "Town", "Door" };

    [TearDown]
    public void Off() => NewSounds.Ears = false;

    [Test]
    public void WithoutTheSwitchEverySoundIsAsLoudAsItWas()
    {
        NewSounds.Ears = false;
        Assert.That(Groups.Select(EarLevels.Of), Is.All.EqualTo(1f));
    }

    [Test]
    public void WithTheSwitchEachIsHeardAndAStrangeOneIsLeftAlone()
    {
        NewSounds.Ears = true;
        Assert.That(Groups.Select(EarLevels.Of), Is.All.InRange(0f, 4f));
        Assert.That(EarLevels.Of("Nothing of ours"), Is.EqualTo(1f));
    }
}
