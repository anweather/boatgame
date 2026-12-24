using NUnit.Framework;

// The combed cirrus as a switch (#1491): on or off and nothing between, whatever number is given it; one of the looks the game has on (D65).
public class CirrusCombedTests
{
    static float Of(params string[] args) => CirrusCombed.Strength(args);

    [Test]
    public void OnUnlessLeftOutAndNeverMoreThanWhole()
    {
        Assert.That(Of("Boat.exe"), Is.EqualTo(1f));
        Assert.That(Of("Boat.exe", AllNew.Without, "all-looks"), Is.EqualTo(0f));
        Assert.That(Of("Boat.exe", AllNew.Without, "cirrus-combed"), Is.EqualTo(0f));
        Assert.That(Of("Boat.exe", CirrusCombed.Flag, "3"), Is.EqualTo(1f));
        Assert.That(Of("Boat.exe", CirrusCombed.Flag, "0"), Is.EqualTo(0f));
    }
}
