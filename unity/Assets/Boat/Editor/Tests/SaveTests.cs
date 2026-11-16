using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

// A save you can trust (B16): it keeps everything it is given, it refuses one from a newer version, and a
// broken one gives way to the last good one kept beside it.
public class SaveTests
{
    static PauseMenu.Save Full() => new()
    {
        when = "2026-11-16T03:00:00", world = 1234.5, hourShift = 1.25f, raftThere = true,
        raftAt = new Vector3(1f, 2f, 3f), raftTurn = Quaternion.Euler(0f, 40f, 0f), sailSet = 0.5f, sheet = 60f,
        aboard = true, feet = new Vector3(0.3f, 0.02f, -0.4f), standing = new Vector3(5f, 1f, 6f), yaw = 33f,
        castaway = new Castaway.Saved
        {
            begun = true, done = false, storm = true, mast = true, logs = 4, breeze = true,
            partAt = new[] { new Vector3(7f, 0.5f, 8f) }, partTurn = new[] { Quaternion.Euler(10f, 20f, 30f) }, partLaid = new[] { true },
        },
        anchorOut = 12.5f, anchorStone = new Vector3(9f, -3f, 10f), anchorOnBed = true,
        crew = new List<PauseMenu.CrewPlace> { new() { id = "abc", aboard = false, standing = new Vector3(11f, 1f, 12f), yaw = 90f } },
    };

    static string Folder()
    {
        string dir = Path.Combine(Path.GetTempPath(), "boat-save-test-" + System.Guid.NewGuid().ToString("N").Substring(0, 8));
        Directory.CreateDirectory(dir);
        return dir;
    }

    [Test]
    public void ASaveKeepsEveryField()
    {
        var a = Full();
        string json = JsonUtility.ToJson(a, true);
        var b = PauseMenu.Parse(json, out string problem);
        Assert.IsNull(problem);
        Assert.AreEqual(json, JsonUtility.ToJson(b, true), "read back, it writes the same");
        Assert.AreEqual(PauseMenu.SaveVersion, b.version);
        Assert.AreEqual(12.5f, b.anchorOut);
        Assert.AreEqual("abc", b.crew[0].id);
        Assert.AreEqual(4, b.castaway.logs);
    }

    // The first breeze (B35): a save made while it blows loads with it blowing; one made after the raft arrived, or
    // from before there was a breeze, loads without.
    [Test]
    public void TheFirstBreezeLoadsAsItWasSaved()
    {
        var blowing = Full();
        var read = PauseMenu.Parse(JsonUtility.ToJson(blowing), out string problem);
        Assert.IsNull(problem);
        Assert.IsTrue(read.castaway.breeze);
        Assert.IsTrue(double.IsPositiveInfinity(Castaway.BreezeLoaded(read.castaway)), "saved while it blew, it blows");
        var arrived = Full();
        arrived.castaway.done = true;
        arrived.castaway.breeze = false;
        read = PauseMenu.Parse(JsonUtility.ToJson(arrived), out problem);
        Assert.IsFalse(read.castaway.breeze);
        Assert.IsTrue(double.IsNegativeInfinity(Castaway.BreezeLoaded(read.castaway)), "saved after arriving, none");
        var older = PauseMenu.Parse("{\"version\":1,\"world\":5.0,\"castaway\":{\"begun\":true,\"done\":true,\"logs\":6}}", out problem);
        Assert.IsNotNull(older);
        Assert.IsTrue(double.IsNegativeInfinity(Castaway.BreezeLoaded(older.castaway)), "a save from before the breeze has none");
        Assert.IsTrue(double.IsNegativeInfinity(Castaway.BreezeLoaded(null)));
    }

    [Test]
    public void ASaveFromANewerVersionIsRefused()
    {
        var a = Full();
        a.version = PauseMenu.SaveVersion + 1;
        Assert.IsNull(PauseMenu.Parse(JsonUtility.ToJson(a), out string problem));
        Assert.AreEqual(PauseMenu.Newer, problem);
        // (And an older one is taken, what it lacks at its defaults.)
        var old = PauseMenu.Parse("{\"version\":1,\"world\":5.0,\"raftThere\":true}", out problem);
        Assert.IsNotNull(old);
        Assert.AreEqual(0f, old.anchorOut);
        Assert.IsNotNull(old.crew);
    }

    [Test]
    public void ABrokenSaveGivesWayToTheOneBefore()
    {
        string dir = Folder();
        try
        {
            string path = Path.Combine(dir, "save.json");
            var first = Full();
            first.world = 100.0;
            PauseMenu.Write(path, first);
            var second = Full();
            second.world = 200.0;
            PauseMenu.Write(path, second);
            Assert.IsTrue(File.Exists(PauseMenu.BackupOf(path)), "the last good one is kept");
            Assert.IsFalse(File.Exists(path + ".tmp"), "nothing left half written");
            Assert.AreEqual(200.0, PauseMenu.Read(path, out _).world);
            // Cut short, as a write stopped half way would leave it.
            string whole = File.ReadAllText(path);
            File.WriteAllText(path, whole.Substring(0, whole.Length / 2));
            var read = PauseMenu.Read(path, out string said);
            Assert.IsNotNull(read, "the one before is loaded");
            Assert.AreEqual(100.0, read.world);
            StringAssert.Contains("broken", said);
        }
        finally { Directory.Delete(dir, true); }
    }
}
