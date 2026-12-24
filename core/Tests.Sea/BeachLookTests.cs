using NUnit.Framework;

// The beach's look: off unless asked for, whole with no number, never under nothing nor over whole.
public class BeachLookTests
{
    [Test]
    public void OffUnlessAskedFor()
    {
        Assert.That(BeachLook.Strength(new[] { "Boat.exe" }), Is.EqualTo(0f));
        Assert.That(BeachLook.Strength(new[] { "Boat.exe", "-beach" }), Is.EqualTo(1f));
        Assert.That(BeachLook.Strength(new[] { "Boat.exe", "-beach", "-sea-blue" }), Is.EqualTo(1f));
        Assert.That(BeachLook.Strength(new[] { "Boat.exe", "-beach", "0.5" }), Is.EqualTo(0.5f));
        Assert.That(BeachLook.Strength(new[] { "Boat.exe", "-beach", "3" }), Is.EqualTo(1f));
        Assert.That(BeachLook.Strength(new[] { "Boat.exe", "-beach", "-1" }), Is.EqualTo(0f));
    }

    [Test]
    public void NoOtherLookTurnsItOn() => Assert.That(BeachLook.Strength(new[] { "Boat.exe", "-all-looks" }), Is.EqualTo(0f));
}
