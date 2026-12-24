using NUnit.Framework;

// The fog's own light and drifts: off unless asked for, and never past whole.
public class FogDriftsTests
{
    [Test]
    public void OnWithNoSwitchAndLeftOutByItsName()
    {
        Assert.That(FogDrifts.Strength(new[] { "Boat.exe" }), Is.EqualTo(1f));
        Assert.That(FogDrifts.Strength(new[] { "Boat.exe", "-not", "fog-drifts" }), Is.EqualTo(0f));
        Assert.That(FogDrifts.Strength(new[] { "Boat.exe", "-fog-drifts" }), Is.EqualTo(1f));
        Assert.That(FogDrifts.Strength(new[] { "Boat.exe", "-fog-drifts", "0.5" }), Is.EqualTo(0.5f));
        Assert.That(FogDrifts.Strength(new[] { "Boat.exe", "-fog-drifts", "3" }), Is.EqualTo(1f));
        Assert.That(FogDrifts.Strength(new[] { "Boat.exe", "-fog-drifts", "-cloud-fluff" }), Is.EqualTo(1f));
    }
}
