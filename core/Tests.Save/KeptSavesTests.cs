using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

// The saves the game keeps by itself (#1730) beside the player's own: never over it, three deep, the newest of all gone on from, a spoiled one passed over, a newer game's never read past nor pushed out; every field of a save in the kept one; what Load says of each; and the writing on a worker, whose failures come back as one line's worth.
public class KeptSavesTests
{
    const string Own = "save.json";
    static readonly ISaveFormat Json = new SaveJson();
    static readonly DateTime Now = new(2026, 12, 24, 15, 0, 0);

    static string Of(double minutesAgo, double world = 1.0) => Json.Write(new SaveGame { when = Now.AddMinutes(-minutesAgo).ToString("s"), world = world });

    static double Read(ISaveStore store, out string said) => KeptSaves.Read(store, Own, Json, out said)?.world ?? -1.0;

    [Test]
    public void TheKeptOnesAreThreeAndThePlayersOwnIsNotTouched()
    {
        var store = new MemorySaveStore();
        string own = Of(500, 7);
        store.Put(Own, own);
        for (int k = 1; k <= 6; k++) KeptSaves.Keep(store, Of(60 - k * 5, 100 + k));
        Assert.AreEqual(own, store.Text(Own));
        CollectionAssert.AreEquivalent(KeptSaves.Names.Append(Own), store.Texts.Keys);
        CollectionAssert.AreEqual(new[] { 106.0, 105.0, 104.0 }, KeptSaves.Names.Select(n => Json.Read(store.Text(n)).world));
        Assert.AreEqual(106.0, Read(store, out string said));
        Assert.IsNull(said);
        SaveGame.Write(store, Own, new SaveGame { when = Now.ToString("s"), world = 200 }, Json);
        Assert.AreEqual(200.0, Read(store, out _), "the player's own is the newest now");
        Assert.AreEqual(105.0, KeptSaves.Read(store, Own, Json, KeptSaves.Names[1], out _).world, "and an older one when it is asked for");
    }

    [Test]
    public void ASpoiledOneFallsBackToTheOneBeforeAndSaysSo()
    {
        var store = new MemorySaveStore();
        store.Put(Own, Of(90, 1));
        KeptSaves.Keep(store, Of(20, 2));
        KeptSaves.Keep(store, Of(10, 3));
        store.Put(KeptSaves.Names[0], store.Text(KeptSaves.Names[0]).Substring(0, 200));
        Assert.AreEqual(2.0, Read(store, out string said));
        Assert.AreEqual(SaveGame.Broken, said);
        Assert.IsNull(KeptSaves.Refused(store, Own, Json, "0.0.14"), "the game goes on, so nothing is refused at the start");
        store.Put(KeptSaves.Names[0], "");
        store.Put(KeptSaves.Names[1], "");
        Assert.AreEqual(1.0, Read(store, out said));
        store.Put(Own, "{ not a save");
        Assert.AreEqual(-1.0, Read(store, out said));
        Assert.AreEqual(SaveGame.WillNotRead, said);
        StringAssert.StartsWith(SaveGame.WillNotRead, KeptSaves.Refused(store, Own, Json, "0.0.14"));
    }

    [Test]
    public void ANewerGamesSaveIsNeitherReadPastNorPushedOut()
    {
        string newer = Of(5).Replace("\"version\": " + SaveGame.Version, "\"version\": " + (SaveGame.Version + 1));
        var store = new MemorySaveStore();
        store.Put(Own, Of(90, 1));
        store.Put(KeptSaves.Names[0], newer);
        Assert.AreEqual(-1.0, Read(store, out string said));
        Assert.AreEqual(SaveGame.Newer, said);
        StringAssert.Contains("a newer Boat than this one (0.0.14)", KeptSaves.Refused(store, Own, Json, "0.0.14"));
        for (int k = 0; k < 5; k++) KeptSaves.Keep(store, Of(4 - k * 0.5, 10 + k));
        Assert.AreEqual(newer, store.Text("kept.newer.json"));
        Assert.AreEqual(14.0, Read(store, out _));
    }

    sealed class Locked : ISaveStore
    {
        public readonly MemorySaveStore on = new();
        public string refuses;

        public bool Has(string name) => on.Has(name);
        public string Text(string name) => name == refuses ? throw new UnauthorizedAccessException(name) : on.Text(name);
        public void Put(string name, string text) => on.Put(name, text);
        public void Copy(string from, string to) => on.Copy(from, to);
        public void Move(string from, string to) => on.Move(from, to);
        public void Remove(string name) => on.Remove(name);
    }

    [Test]
    public void AFileTheMachineRefusesToOpenIsPassedOverAsASpoiledOne()
    {
        var store = new Locked { refuses = KeptSaves.Names[0] };
        store.Put(Own, Of(90, 1));
        KeptSaves.Keep(store, Of(10, 3));
        Assert.IsNull(KeptSaves.Refused(store, Own, Json, "0.0.14"), "the start goes on");
        Assert.AreEqual(1.0, Read(store, out string said));
        Assert.AreEqual(SaveGame.Broken, said);
        Assert.AreEqual(2, KeptSaves.All(store, Own).Count);
        var only = new Locked { refuses = Own };
        only.Put(Own, Of(90, 1));
        StringAssert.StartsWith(SaveGame.WillNotRead, KeptSaves.Refused(only, Own, Json, "0.0.14"), "said at the start, not thrown");
    }

    [Test]
    public void TheEveningBeforeANewGameIsStillThereHoweverLongTheNewOneIsPlayed([Values(false, true)] bool everSaved)
    {
        var store = new MemorySaveStore();
        if (everSaved) SaveGame.Write(store, Own, Json.Read(Of(600, 40)), Json);
        KeptSaves.Keep(store, Of(500, 50));
        Assert.IsTrue(KeptSaves.SetBefore(store, Own, Json));
        Assert.IsFalse(KeptSaves.SetBefore(store, Own, Json), "once is enough");
        Assert.IsFalse(KeptSaves.Rows(KeptSaves.All(store, Own), Now).Exists(r => r.words.StartsWith("Before")), "not said twice while it is still there itself");
        Assert.AreEqual(50.0, Read(store, out _));
        for (int k = 0; k < 6; k++) KeptSaves.Keep(store, Of(100 - k * 5, k));
        for (int k = 0; k < 2; k++) SaveGame.Write(store, Own, Json.Read(Of(60 - k, 10 + k)), Json);
        Assert.AreEqual(11.0, Read(store, out _), "the new game is gone on from");
        var (name, words) = KeptSaves.Rows(KeptSaves.All(store, Own), Now).Last();
        Assert.AreEqual("Before the new game, this morning", words);
        Assert.AreEqual(50.0, KeptSaves.Read(store, Own, Json, name, out string said).world);
        Assert.IsNull(said);
        Assert.IsTrue(KeptSaves.SetBefore(store, Own, Json));
        Assert.AreEqual(50.0, KeptSaves.Read(store, Own, Json, KeptSaves.Befores[1], out _).world, "a second new game leaves the first evening too");
    }

    [Test]
    public void AClockSetBackNeverMakesAnOlderEveningTheNewest()
    {
        var store = new MemorySaveStore();
        DateTime? newest = KeptSaves.Newest(store, Own);
        Assert.IsNull(newest);
        void Played(DateTime clock, double world, bool byThePlayer)
        {
            newest = KeptSaves.After(newest, clock);
            var save = new SaveGame { when = newest.Value.ToString("s", System.Globalization.CultureInfo.InvariantCulture), world = world };
            if (byThePlayer) SaveGame.Write(store, Own, save, Json);
            else KeptSaves.Keep(store, Json.Write(save));
        }
        var night = new DateTime(2026, 10, 25, 2, 40, 0);
        Played(night, 1, false);
        Played(night.AddMinutes(10), 2, false);
        Played(night.AddMinutes(-40), 3, false);
        Assert.AreEqual(3.0, Read(store, out _), "the hour the clocks go back");
        Played(night.AddHours(-9), 4, true);
        Assert.AreEqual(4.0, Read(store, out _), "a flight west, and the player's own");
        Assert.AreEqual(newest, KeptSaves.Newest(store, Own), "the next start finds the same newest");
        newest = KeptSaves.Newest(store, Own);
        Played(new DateTime(2020, 1, 1), 5, false);
        Assert.AreEqual(5.0, Read(store, out _), "a computer whose clock forgot the year");
        Played(Now, 6, false);
        Assert.AreEqual(Now, newest, "a clock that goes on is taken as it is");
    }

    [Test]
    public void AFileHeldForAMomentIsAskedForAgain()
    {
        int asked = 0;
        Assert.AreEqual("text", FileSaveStore.Patiently(() => ++asked < HeldFile.Tries ? throw new UnauthorizedAccessException("held") : "text"));
        Assert.AreEqual(HeldFile.Tries, asked);
        asked = 0;
        Assert.Throws<IOException>(() => FileSaveStore.Patiently<bool>(() => { asked++; throw new UnauthorizedAccessException("refused"); }));
        Assert.AreEqual(HeldFile.Tries, asked);
        asked = 0;
        Assert.Throws<DirectoryNotFoundException>(() => FileSaveStore.Patiently<bool>(() => { asked++; throw new DirectoryNotFoundException(); }));
        Assert.AreEqual(1, asked, "what is not there is not waited for");
    }

    sealed class Held : ISaveStore
    {
        public readonly MemorySaveStore of = new();
        public string held;

        public bool Has(string name) => of.Has(name);
        public string Text(string name) => name == held ? throw new IOException("held") : of.Text(name);
        public void Put(string name, string text) => of.Put(name, text);
        public void Copy(string from, string to) => of.Copy(from, to);
        public void Move(string from, string to) => of.Move(from, to);
        public void Remove(string name) => of.Remove(name);
    }

    [Test]
    public void ASaveThatStaysHeldIsPassedOverAndTheStartGoesOn()
    {
        var store = new Held { held = Own };
        store.Put(Own, Of(5, 9));
        StringAssert.StartsWith(SaveGame.WillNotRead, KeptSaves.Refused(store, Own, Json, "0.0.14"));
        KeptSaves.Keep(store, Of(10, 3));
        Assert.AreEqual(3.0, Read(store, out _));
        Assert.IsNull(KeptSaves.Refused(store, Own, Json, "0.0.14"));
    }

    [Test]
    public void WithNothingKeptTheStartIsAsItWas()
    {
        var store = new MemorySaveStore();
        Assert.IsFalse(KeptSaves.Any(store, Own));
        Assert.AreEqual(-1.0, Read(store, out string said));
        Assert.AreEqual(SaveGame.NothingSaved, said);
        Assert.IsNull(KeptSaves.Refused(store, Own, Json, "0.0.14"));
        store.Put(Own, "{\"version\": 1, \"world\": 5.0}");
        Assert.AreEqual(5.0, Read(store, out said));
        store.Put(SaveGame.BackupOf(Own), Of(100, 4));
        store.Put(Own, "{");
        Assert.AreEqual(4.0, Read(store, out said));
        Assert.AreEqual(SaveGame.Broken, said);
        Assert.AreEqual(1, KeptSaves.All(new MemorySaveStore { Texts = { [SaveGame.BackupOf(Own)] = Of(100) } }, Own).Count, "a backup alone can be loaded");
    }

    [Test]
    public void EveryFieldOfASaveIsInTheKeptOne()
    {
        var save = EverySaveField.Filled();
        var store = new MemorySaveStore();
        var writing = new KeptWriting();
        writing.Begin(store, () => Json.Write(save));
        Assert.IsTrue(writing.Finish(20000));
        Assert.IsTrue(writing.Ended(out var failed));
        Assert.IsNull(failed);
        var read = KeptSaves.Read(store, Own, Json, KeptSaves.Names[0], out string said);
        Assert.IsNull(said);
        CollectionAssert.IsEmpty(EverySaveField.AtDefault(read));
        Assert.AreEqual(Json.Write(EverySaveField.Filled()), Json.Write(read));
    }

    [Test]
    public void ASaveNoWorkerHasBegunIsWrittenByWhoLeavesTheGame()
    {
        using var hold = new System.Threading.ManualResetEventSlim();
        using var busy = new System.Threading.CountdownEvent(LowWork.Threads.Count);
        var store = new MemorySaveStore();
        var writing = new KeptWriting();
        try
        {
            for (int i = 0; i < LowWork.Threads.Count; i++) LowWork.Run(() => { busy.Signal(); hold.Wait(); });
            Assert.IsTrue(busy.Wait(20000));
            writing.Begin(store, () => Of(0, 3));
            Assert.IsTrue(writing.Finish(100), "it waited for a worker that never came");
            Assert.AreEqual(3.0, Read(store, out _));
        }
        finally { hold.Set(); }
        Assert.IsTrue(writing.Ended(out var failed));
        Assert.IsNull(failed);
    }

    [Test]
    public void LoadSaysWhatThereIs()
    {
        var store = new MemorySaveStore();
        store.Put(Own, Json.Write(new SaveGame { when = "2026-12-24T09:14:00" }));
        KeptSaves.Keep(store, Of(4));
        CollectionAssert.AreEqual(new[] { "As it was 4 minutes ago", "Your own save, from this morning" }, KeptSaves.Rows(KeptSaves.All(store, Own), Now).Select(r => r.words));
        CollectionAssert.AreEqual(new[] { KeptSaves.Names[0], Own }, KeptSaves.Rows(KeptSaves.All(store, Own), Now).Select(r => r.name));
        KeptSaves.Keep(store, Json.Write(new SaveGame { when = "2026-12-23T21:09:00" }));
        KeptSaves.Keep(store, Json.Write(new SaveGame { when = "2026-12-23T21:14:00" }));
        CollectionAssert.AreEqual(new[] { "As it was 4 minutes ago", "Your own save, from this morning", "As it was yesterday evening, 21:14", "As it was yesterday evening, 21:09" }, KeptSaves.Rows(KeptSaves.All(store, Own), Now).Select(r => r.words));
    }

    [Test]
    public void WithOneSaveLoadStaysOneRow() => Assert.AreEqual("Load: your own save, from this morning", KeptSaves.OneRow("Your own save, from this morning"));

    [TestCase("2026-12-24T14:59:30", "a moment ago")]
    [TestCase("2026-12-24T14:58:30", "a minute ago")]
    [TestCase("2026-12-24T14:01:00", "59 minutes ago")]
    [TestCase("2026-12-24T13:30:00", "this afternoon")]
    [TestCase("2026-12-24T01:30:00", "last night")]
    [TestCase("2026-12-23T09:00:00", "yesterday morning")]
    [TestCase("2026-12-12T09:00:00", "12 December")]
    [TestCase("2025-12-12T09:00:00", "12 December 2025")]
    [TestCase("2026-12-24T16:00:00", "24 December")]
    public void HowLongAgoInPlainWords(string at, string words) => Assert.AreEqual(words, KeptSaves.Ago(KeptSaves.AtSaid(at), Now));

    [Test]
    public void AFolderThatIsGoneIsHandedBackAndTheNextOneIsWritten()
    {
        string folder = Path.Combine(Path.GetTempPath(), "boat-kept-" + Guid.NewGuid().ToString("N"));
        var store = new FileSaveStore(folder);
        var writing = new KeptWriting();
        try
        {
            writing.Begin(store, () => Of(1));
            Assert.IsTrue(writing.Busy);
            Assert.Throws<InvalidOperationException>(() => writing.Begin(store, () => Of(1)));
            Assert.IsTrue(writing.Finish(20000));
            Assert.IsTrue(writing.Ended(out var failed));
            Assert.IsInstanceOf<IOException>(failed);
            StringAssert.Contains(folder, SaveGame.NotKept(folder));
            Assert.IsFalse(writing.Ended(out _), "told once");
            Directory.CreateDirectory(folder);
            for (int k = 2; k <= 5; k++)
            {
                int world = k;
                writing.Begin(store, () => Of(-world, world));
                writing.Finish(20000);
                Assert.IsTrue(writing.Ended(out failed));
                Assert.IsNull(failed);
            }
            Assert.AreEqual(5.0, Read(store, out _));
            CollectionAssert.AreEquivalent(KeptSaves.Names, Directory.GetFiles(folder).Select(Path.GetFileName));
            Assert.AreEqual((byte)'{', File.ReadAllBytes(store.PathOf(KeptSaves.Names[0]))[0], "no mark before the text, as before");
        }
        finally
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }
}
