using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

// A save you can trust (B16): it keeps everything it is given, it refuses one from a newer version, and a
// broken one gives way to the last good one kept beside it.
public class SaveTests
{
    const long MostStepsApart = 2;

    static SaveGame Full() => new()
    {
        when = "2026-11-16T03:00:00", world = 1234.5, hourShift = 1.25f, raftThere = true,
        raftAt = new Vector3(1f, 2f, 3f), raftTurn = Quaternion.Euler(0f, 40f, 0f), sailSet = 0.5f, sheet = 60f,
        aboard = true, feet = new Vector3(0.3f, 0.02f, -0.4f), standing = new Vector3(5f, 1f, 6f), yaw = 33f,
        castaway = new SaveGame.Beginning
        {
            begun = true, done = false, storm = true, mast = true, logs = 4, breeze = true,
            partAt = new[] { new Vector3(7f, 0.5f, 8f) }, partTurn = new[] { Quaternion.Euler(10f, 20f, 30f) }, partLaid = new[] { true },
        },
        anchorOut = 12.5f, anchorStone = new Vector3(9f, -3f, 10f), anchorOnBed = true,
        crew = new List<SaveGame.CrewPlace> { new() { id = "abc", aboard = false, standing = new Vector3(11f, 1f, 12f), yaw = 90f } },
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
        var b = SaveGame.Parse(json, new UnitySaveJson(), out string problem);
        Assert.IsNull(problem);
        Assert.AreEqual(json, JsonUtility.ToJson(b, true), "read back, it writes the same");
        Assert.AreEqual(SaveGame.Version, b.version);
        Assert.AreEqual(12.5f, b.anchorOut);
        Assert.AreEqual("abc", b.crew[0].id);
        Assert.AreEqual(4, b.castaway.logs);
        var every = EverySaveField.Filled();
        string all = JsonUtility.ToJson(every, true);
        var back = SaveGame.Parse(all, new UnitySaveJson(), out problem);
        Assert.IsNull(problem);
        CollectionAssert.IsEmpty(EverySaveField.AtDefault(back), "every field of today's save read back by Unity");
        Assert.AreEqual(all, JsonUtility.ToJson(back, true), "every field read back, it writes the same");
    }

    [Test]
    public void TheFirstBreezeLoadsAsItWasSaved()
    {
        var blowing = Full();
        var read = SaveGame.Parse(JsonUtility.ToJson(blowing), new UnitySaveJson(), out string problem);
        Assert.IsNull(problem);
        Assert.IsTrue(read.castaway.breeze);
        Assert.IsTrue(double.IsPositiveInfinity(Castaway.BreezeLoaded(read.castaway)), "saved while it blew, it blows");
        var arrived = Full();
        arrived.castaway.done = true;
        arrived.castaway.breeze = false;
        read = SaveGame.Parse(JsonUtility.ToJson(arrived), new UnitySaveJson(), out problem);
        Assert.IsFalse(read.castaway.breeze);
        Assert.IsTrue(double.IsNegativeInfinity(Castaway.BreezeLoaded(read.castaway)), "saved after arriving, none");
        var older = SaveGame.Parse("{\"version\":1,\"world\":5.0,\"castaway\":{\"begun\":true,\"done\":true,\"logs\":6}}", new UnitySaveJson(), out problem);
        Assert.IsNotNull(older);
        Assert.IsTrue(double.IsNegativeInfinity(Castaway.BreezeLoaded(older.castaway)), "a save from before the breeze has none");
        Assert.IsTrue(double.IsNegativeInfinity(Castaway.BreezeLoaded(null)));
    }

    [Test]
    public void ASaveFromANewerVersionIsRefused()
    {
        var a = Full();
        a.version = SaveGame.Version + 1;
        Assert.IsNull(SaveGame.Parse(JsonUtility.ToJson(a), new UnitySaveJson(), out string problem));
        Assert.AreEqual(SaveGame.Newer, problem);
        var old = SaveGame.Parse("{\"version\":1,\"world\":5.0,\"raftThere\":true}", new UnitySaveJson(), out problem);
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
            var store = new FileSaveStore(dir);
            string path = store.PathOf("save.json");
            var first = Full();
            first.world = 100.0;
            SaveGame.Write(store, "save.json", first, new UnitySaveJson());
            var second = Full();
            second.world = 200.0;
            SaveGame.Write(store, "save.json", second, new UnitySaveJson());
            Assert.IsTrue(File.Exists(store.PathOf(SaveGame.BackupOf("save.json"))), "the last good one is kept");
            Assert.IsFalse(File.Exists(path + ".tmp"), "nothing left half written");
            Assert.AreEqual(200.0, SaveGame.Read(store, "save.json", new UnitySaveJson(), out _).world);
            string whole = File.ReadAllText(path);
            File.WriteAllText(path, whole.Substring(0, whole.Length / 2));
            var read = SaveGame.Read(store, "save.json", new UnitySaveJson(), out string said);
            Assert.IsNotNull(read, "the one before is loaded");
            Assert.AreEqual(100.0, read.world);
            StringAssert.Contains("damaged", said);
        }
        finally { Directory.Delete(dir, true); }
    }

    static SaveGame Busy()
    {
        var a = Full();
        a.hourShift = 0.1f;
        a.raftTurn = Quaternion.Euler(3f, 41.7f, -2f);
        a.sheet = 1e-7f;
        a.yaw = -123.456f;
        a.castaway.gustHad = true;
        a.castaway.gustAt = 1e21;
        a.castaway.gustPlace = new Vector2(-0.000012f, 3.3f);
        a.when = "a \"quoted\" \\ line\n";
        a.loose.Add(new LooseSaved { kind = 4, state = 2, slot = 7, moved = false, at = new Vector3(1.5f, -2.25f, 1e9f), turn = Quaternion.identity, flame = 0.333f });
        a.pulls.Add(new FlaxPull { island = (123456789L << 32) ^ 987654321u, stand = 3, at = 98765.4321 });
        a.raftCloth = 1;
        a.loomSince = 42.5;
        a.loomWoven = 12;
        a.pace = PaceSettings.Default.Record;
        a.weather = PaceSettings.Default.Kept();
        return a;
    }

    [Test]
    public void TheCoresTextIsUnitysText()
    {
        var formats = new ISaveFormat[] { new UnitySaveJson(), new SaveJson() };
        foreach (var a in new[] { new SaveGame(), Full(), Busy(), EverySaveField.Filled() })
        {
            string unity = formats[0].Write(a), core = formats[1].Write(a);
            Assert.AreEqual(unity, core, "the core writes a save as Unity does");
            Assert.AreEqual(unity, formats[0].Write(formats[1].Read(unity)), "the core reads what Unity wrote whole");
            Assert.AreEqual(unity, formats[1].Write(formats[0].Read(core)), "and Unity what the core wrote");
        }
    }

    [Test]
    public void TheCoresNumbersReadBackAsUnitys()
    {
        var save = new SaveGame();
        ulong x = 88172645463325252UL;
        int differ = 0, n = 0;
        long most = 0;
        string first = null, worst = null;
        for (int i = 0; i < 40000; i++)
        {
            x ^= x << 13;
            x ^= x >> 7;
            x ^= x << 17;
            double v = (i & 1) == 0 ? System.BitConverter.ToSingle(System.BitConverter.GetBytes((uint)x), 0) : System.BitConverter.Int64BitsToDouble((long)x);
            if (double.IsNaN(v) || double.IsInfinity(v)) continue;
            save.world = v;
            string json = JsonUtility.ToJson(save);
            int from = json.IndexOf("\"world\":") + 8;
            string unity = json.Substring(from, json.IndexOf(',', from) - from), core = SaveJson.Number(v);
            n++;
            if (unity == core) continue;
            differ++;
            first ??= $"{System.BitConverter.DoubleToInt64Bits(v):X16}: Unity {unity}, the core {core}";
            long a = System.BitConverter.DoubleToInt64Bits(JsonUtility.FromJson<SaveGame>(json).world);
            long b = System.BitConverter.DoubleToInt64Bits(JsonUtility.FromJson<SaveGame>(json.Replace("\"world\":" + unity, "\"world\":" + core)).world);
            if (System.Math.Abs(a - b) <= most) continue;
            most = System.Math.Abs(a - b);
            worst = $"{System.BitConverter.DoubleToInt64Bits(v):X16}: Unity {unity}, the core {core}, read back {most} apart";
        }
        TestContext.Out?.WriteLine($"{n} numbers, {differ} written otherwise by the core (first {first}), read back at most {most} steps of the last bit from Unity's own");
        Assert.LessOrEqual(most, MostStepsApart, worst);
    }
}
