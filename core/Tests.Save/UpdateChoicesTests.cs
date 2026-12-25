using System;
using System.IO;
using BoatLauncher;
using NUnit.Framework;

// The launcher's kept choices (updates.txt, tools/update/Launcher/Choices.cs) where another program holds the file, as a virus scanner may: the game still starts, and what the player chose is never written over by what could not be read.
public class UpdateChoicesTests
{
    string folder, file;

    [SetUp]
    public void Folder()
    {
        folder = Path.Combine(Path.GetTempPath(), "boat-choices-ü 山-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        file = Path.Combine(folder, Choices.FileName);
    }

    [TearDown]
    public void Gone() => Directory.Delete(folder, true);

    [Test]
    public void WhatIsChosenIsReadBack()
    {
        Assert.IsTrue(new Choices { Channel = Choices.Nightly, StayOn = "0.0.13" }.Write(file));
        var read = Choices.Read(file);
        Assert.AreEqual((Choices.Nightly, "0.0.13", false, false), (read.Channel, read.StayOn, read.GoBack, read.Unread));
    }

    [Test]
    public void AFileThatStaysHeldIsLeftAsItIs()
    {
        Assert.IsTrue(new Choices { StayOn = "0.0.13" }.Write(file));
        string before = File.ReadAllText(file);
        Choices read;
        using (new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) read = Choices.Read(file);
        Assert.IsTrue(read.Unread);
        Assert.IsFalse(read.Write(file));
        Assert.AreEqual(before, File.ReadAllText(file));
    }

    [Test]
    public void AFolderThatTakesNoFileIsNoCrash() => Assert.IsFalse(new Choices().Write(Path.Combine(folder, "gone", Choices.FileName)));
}
