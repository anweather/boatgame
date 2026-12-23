using System.IO;
using NUnit.Framework;
using UnityEngine;

// What a player finds again from a save an older Boat made, or one with something odd in it: a boat the older save says nothing of is tied to nothing, each thing is only taken from a save new enough to have kept it, a lost save is still offered while the one before it is there, each thing gets its own fire back, what lay aboard stays where it lay in the boat, and a name with any character in it comes back the same.
public class SavesFoundAgainTests
{
    static readonly ISaveFormat Json = new SaveJson();

    static SaveGame Read(string text)
    {
        var save = SaveGame.Parse(text, Json, out string problem);
        Assert.IsNull(problem);
        return save;
    }

    [Test]
    public void AnOlderSaveThatSaysNothingOfAShipOrARaftLeavesThemTiedToNothing()
    {
        var old = Read("{\"version\": 1, \"loose\": [{\"kind\": 1}], \"crew\": [{\"id\": \"a\"}], \"ownRafts\": [{\"owner\": \"a\"}]}");
        Assert.AreEqual(-1, old.shipTiedTo, "-2 is her own mooring: she would be laid there");
        Assert.AreEqual(-1, old.tiedTo, "the raft");
        Assert.AreEqual(-1, old.canoeTiedTo, "the canoe");
        Assert.AreEqual(-1, old.ownRafts[0].tiedTo, "a player's own raft");
        Assert.AreEqual(-1, old.aboardOwn, "nobody is aboard an own raft");
        Assert.AreEqual(-1, old.crew[0].ownRaft);
        Assert.AreEqual(-1, old.loose[0].slot, "a loose thing is in no place of the rack");
    }

    [TestCase(19, "the boats")]
    [TestCase(23, "the chart")]
    [TestCase(25, "the home island's shape")]
    [TestCase(26, "the ice broken")]
    [TestCase(27, "the freak waves met")]
    [TestCase(28, "the ship's hatch")]
    [TestCase(29, "the ship's reef hole")]
    [TestCase(30, "the canoe's line, water and anchor")]
    [TestCase(32, "the chafed sheets")]
    public void AThingIsOnlyTakenFromASaveNewEnoughToHaveKeptIt(int since, string what)
    {
        static bool Kept(int since, SaveGame s) => since switch
        {
            19 => s.BoatsSaved,
            23 => s.ChartKept,
            25 => s.HomeShapeKept,
            26 => s.IceKept,
            27 => s.FreakWavesKept,
            28 => s.HatchKept,
            29 => s.HoledKept,
            30 => s.CanoeKeptWhole,
            _ => s.ChafeKept,
        };
        Assert.IsTrue(Kept(since, new SaveGame { version = since }), what);
        Assert.IsFalse(Kept(since, new SaveGame { version = since - 1 }), what + ", a save from before it");
    }

    [Test]
    public void ALostSaveIsStillOfferedWhileTheOneBeforeItIsThere()
    {
        var store = new MemorySaveStore();
        SaveGame.Write(store, "save.json", new SaveGame { world = 100.0 }, Json);
        SaveGame.Write(store, "save.json", new SaveGame { world = 200.0 }, Json);
        store.Remove("save.json");
        Assert.IsTrue(SaveGame.Saved(store, "save.json"), "Load is still in the menu");
        Assert.AreEqual(100.0, SaveGame.Read(store, "save.json", Json, out string said).world);
        Assert.AreEqual(SaveGame.Broken, said);
    }

    [Test]
    public void AFullDiskSaysWhichFolderAndToMakeRoom()
    {
        string said = SaveGame.NotSaved(new IOException("There is not enough space on the disk."), "C:\\saves");
        StringAssert.Contains("C:\\saves", said);
        StringAssert.Contains("check the disk has room", said);
    }

    [Test]
    public void EachThingGetsItsOwnFireBack()
    {
        var save = new SaveGame();
        save.patches.Add(new SaveGame.PatchesSaved { thing = "the ship", state = "burnt" });
        save.patches.Add(new SaveGame.PatchesSaved { thing = "the village's dock", state = "wet" });
        Assert.AreEqual("wet", save.PatchesOf("the village's dock").state);
        Assert.AreEqual("burnt", save.PatchesOf("the ship").state);
        Assert.IsNull(save.PatchesOf("the village's smokehouse"), "it was never burnt or wet");
    }

    [Test]
    public void WhatLayAboardStaysWhereItLayInTheBoatWhenTheGroundIsLifted()
    {
        var save = Read("{\"version\": 24, \"loose\": [{\"state\": 3, \"at\": {\"x\": 0.5, \"y\": 0.25, \"z\": 1.0}}, {\"state\": 1, \"at\": {\"x\": 40.0, \"y\": 2.0, \"z\": 9.0}}]}");
        save.Lifted(at => at + Vector3.up * 5f);
        Assert.AreEqual(0.25f, save.loose[0].at.y, "aboard, its place is the boat's own");
        Assert.AreEqual(7f, save.loose[1].at.y, "ashore, it goes up with the ground");
    }

    [Test]
    public void ANameWithAnyCharacterInItComesBackTheSame()
    {
        const string name = "Zoë \"the\tgull\" \\ \u0001\u001f 船\r\n\b\f/";
        var save = new SaveGame();
        save.ownRafts.Add(new SaveGame.OwnRaft { owner = name });
        string text = Json.Write(save);
        Assert.AreEqual(name, Read(text).ownRafts[0].owner);
        foreach (char ch in text) Assert.IsTrue(ch >= ' ' || ch == '\n', "nothing in the file that other readers of JSON refuse");
    }

    [Test]
    public void TwoStandsOfFlaxOnOneIslandAreTwoStands()
    {
        var pulled = new FlaxPull { island = 7, stand = 1, at = 50.0 };
        Assert.IsTrue(pulled.Equals(new FlaxPull { island = 7, stand = 1, at = 50.0 }));
        Assert.IsFalse(pulled.Equals(new FlaxPull { island = 7, stand = 2, at = 50.0 }), "pulling one leaves the other standing");
        Assert.IsFalse(pulled.Equals(new FlaxPull { island = 8, stand = 1, at = 50.0 }));
    }

    [Test]
    public void ABoatStartedWithNoChannelNamedSaysOnlyItsVersion()
    {
        Assert.AreEqual("Boat 0.0.12, up to date.", UpdateLine.UpToDate("0.0.12", ""));
        Assert.AreEqual("Boat 0.0.12, up to date.", UpdateLine.UpToDate("0.0.12", null));
    }

    [Test]
    public void ARefusedSaveIsSaidWithNothingFromTheLauncher()
    {
        var notice = new StartNotice("Your save is from a newer Boat.", null);
        Assert.IsTrue(notice.Says);
        Assert.AreEqual("Your save is from a newer Boat.", notice.Text);
    }
}
