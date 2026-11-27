using System.Collections.Generic;
using NUnit.Framework;

// Where a run of the game keeps what it writes (T73): the folder a tool gives on the command line or in the environment, else none (the player's own), and the settings kept as text in it.
public class SaveFolderTests
{
    [Test, Category("Smoke")]
    public void TheCommandLineThenTheEnvironmentThenThePlayersOwn()
    {
        Assert.That(SaveFolder.Given(new[] { "Boat.exe", "-aboard" }, null), Is.Null);
        Assert.That(SaveFolder.Given(new[] { "Boat.exe", "-aboard" }, " "), Is.Null);
        Assert.That(SaveFolder.Given(new[] { "Boat.exe", "-save-folder", "C:/a" }, "C:/b"), Is.EqualTo("C:/a"));
        Assert.That(SaveFolder.Given(new[] { "Boat.exe" }, "C:/b"), Is.EqualTo("C:/b"));
        Assert.That(SaveFolder.Given(new[] { "Boat.exe", "-save-folder" }, null), Is.Null);
    }

    [Test]
    public void TheSettingsReadBackAsWritten()
    {
        var values = new Dictionary<string, string> { ["settings.sound"] = "0.7", ["settings.width"] = "1280", ["settings.madeIslands"] = "1" };
        var text = SaveFolder.SettingsText(values);
        Assert.That(text, Is.EqualTo("settings.madeIslands=1\nsettings.sound=0.7\nsettings.width=1280\n"));
        Assert.That(SaveFolder.SettingsFrom(text), Is.EquivalentTo(values));
        Assert.That(SaveFolder.SettingsFrom("a=1\r\nnonsense\n=2\nb=x=y\n"), Is.EquivalentTo(new Dictionary<string, string> { ["a"] = "1", ["b"] = "x=y" }));
    }
}
