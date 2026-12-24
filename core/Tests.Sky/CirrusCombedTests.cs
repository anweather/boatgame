using NUnit.Framework;

// The combed cirrus as a switch (#1491): on or off and nothing between, whatever number is given it; on with no switch since D65.
public class CirrusCombedTests
{
    static float Of(params string[] args) => CirrusCombed.Strength(args);

    [Test]
    public void OnWithNoSwitchLeftOutByItsNameAndNeverMoreThanWhole()
    {
        Assert.That(Of("Boat.exe"), Is.EqualTo(1f));
        Assert.That(Of("Boat.exe", "-not", "cirrus-combed"), Is.EqualTo(0f));
        Assert.That(Of("Boat.exe", CirrusCombed.Flag, "3"), Is.EqualTo(1f));
        Assert.That(Of("Boat.exe", CirrusCombed.Flag, "0"), Is.EqualTo(0f));
    }
}
