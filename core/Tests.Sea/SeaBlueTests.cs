using NUnit.Framework;

// The sea's blue: off unless asked for, whole with no number, never under nothing.
public class SeaBlueTests
{
    [Test]
    public void OnWithNoSwitchAndLeftOutByItsName()
    {
        Assert.That(SeaBlue.Strength(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(SeaBlue.Strength(new[] { "Boat.exe", "-not", "sea-blue" }), Is.EqualTo(0f));
        Assert.That(SeaBlue.Strength(new[] { "Boat.exe", "-sea-blue" }), Is.EqualTo(1f));
        Assert.That(SeaBlue.Strength(new[] { "Boat.exe", "-sea-blue", "-sunset-blue" }), Is.EqualTo(1f));
        Assert.That(SeaBlue.Strength(new[] { "Boat.exe", "-sea-blue", "0.5" }), Is.EqualTo(0.5f));
        Assert.That(SeaBlue.Strength(new[] { "Boat.exe", "-sea-blue", "-1" }), Is.EqualTo(0f));
    }
}
