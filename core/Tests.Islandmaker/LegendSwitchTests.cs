// The legends' switch (#1633, #1635): one name asks for them, and only with the made islands and their plants, which they are met on.
using NUnit.Framework;

public class LegendSwitchTests
{
    [Test]
    public void OneSwitchThatWantsTheOtherTwo()
    {
        Assert.IsTrue(LegendSwitch.On(new[] { "Boat.exe", "-legends" }, true, true));
        Assert.IsFalse(LegendSwitch.On(new[] { "Boat.exe", "-legends" }, false, true));
        Assert.IsFalse(LegendSwitch.On(new[] { "Boat.exe", "-legends" }, true, false));
        Assert.IsFalse(LegendSwitch.On(new[] { "Boat.exe" }, true, true));
    }
}
