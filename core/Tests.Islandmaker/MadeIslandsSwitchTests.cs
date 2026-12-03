using NUnit.Framework;

// The switch for the island maker's islands at sea (I07): off unless asked for or kept on, and a tool's run never takes the kept choice.
[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class MadeIslandsSwitchTests
{
    [Test, Category("Smoke")]
    public void OffUnlessAskedOrKept()
    {
        Assert.That(MadeIslandsSwitch.On(new[] { "Boat.exe" }, false), Is.False);
        Assert.That(MadeIslandsSwitch.On(new[] { "Boat.exe", "-made-islands" }, false), Is.True);
        Assert.That(MadeIslandsSwitch.On(new[] { "Boat.exe" }, true), Is.True);
    }

    [Test]
    public void AToolsRunIgnoresTheKeptChoice()
    {
        foreach (var tool in new[] { "-tour", "-bench", "-views" })
        {
            Assert.That(MadeIslandsSwitch.On(new[] { "Boat.exe", tool, "x" }, true), Is.False, tool);
            Assert.That(MadeIslandsSwitch.On(new[] { "Boat.exe", tool, "x", "-made-islands" }, false), Is.True, tool);
        }
    }
}
