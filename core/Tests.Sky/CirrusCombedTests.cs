using NUnit.Framework;

// The combed cirrus as a switch (#1491): on or off and nothing between, whatever number is given it; not among the looks the game has on (D65).
public class CirrusCombedTests
{
    static float Of(params string[] args) => CirrusCombed.Strength(args);

    [Test]
    public void OffUnlessAskedForAndNeverMoreThanWhole()
    {
        Assert.That(Of("Boat.exe"), Is.EqualTo(0f));
        Assert.That(Of("Boat.exe", AllLooks.Flag), Is.EqualTo(0f));
        Assert.That(Of("Boat.exe", CirrusCombed.Flag), Is.EqualTo(1f));
        Assert.That(Of("Boat.exe", CirrusCombed.Flag, "3"), Is.EqualTo(1f));
        Assert.That(Of("Boat.exe", CirrusCombed.Flag, "0"), Is.EqualTo(0f));
    }
}
