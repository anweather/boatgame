using System;
using System.IO;
using NUnit.Framework;

// A game that stopped by itself is known at the next start (#1730) by the mark it left, and one that ended, still runs or started this one is not taken for it; the menu's line; and its log copied beside the playtest notes.
public class RunMarkTests
{
    static readonly DateTime Now = new(2026, 12, 24, 15, 0, 0);
    static readonly string First = RunMark.Of(12, 1000L, "Boat"), Second = RunMark.Of(13, 2000L, "Boat");
    static readonly Func<int, string, bool> Dead = (_, _) => false;

    [Test]
    public void AMarkLeftIsOfAGameThatStoppedByItself()
    {
        var store = new MemorySaveStore();
        Assert.IsFalse(RunMark.Left(store, Second, Dead), "the first start of all");
        RunMark.Begin(store, First);
        Assert.IsTrue(RunMark.Left(store, Second, Dead), "ended by force");
        Assert.IsFalse(RunMark.Left(store, Second, (id, mark) => id == 12 && mark == First), "it still runs");
        Assert.IsFalse(RunMark.Left(store, First, Dead), "its own mark, met again from another scene");
        Assert.IsTrue(RunMark.Left(store, RunMark.Of(12, 3000L, "Boat"), Dead), "after a power cut a new run may have the old one's number");
        RunMark.End(store, First);
        Assert.IsFalse(RunMark.Left(store, Second, Dead), "ended as it should");
        store.Put(RunMark.Name, "");
        Assert.IsTrue(RunMark.Left(store, Second, Dead), "a mark half written is a mark");
    }

    [Test]
    public void AGameStartedAgainByTheOneBeforeKeepsItsOwnMark()
    {
        var store = new MemorySaveStore();
        RunMark.Begin(store, First);
        RunMark.Begin(store, Second);
        RunMark.End(store, First);
        Assert.IsTrue(store.Has(RunMark.Name));
        RunMark.End(store, Second);
        Assert.IsFalse(store.Has(RunMark.Name));
    }

    [Test]
    public void ASecondCopyIsKnownFromOneThatIsOnlyJustClosing()
    {
        var store = new MemorySaveStore();
        bool open = true;
        bool Runs(int id, string mark) => open && id == 12 && mark == First;
        Assert.IsNull(RunMark.Another(store, Second, Runs));
        RunMark.Begin(store, First);
        Assert.IsNull(RunMark.Another(store, First, Runs), "itself");
        string other = RunMark.Another(store, Second, Runs);
        Assert.AreEqual(First, other);
        RunMark.Begin(store, Second);
        Assert.IsTrue(RunMark.StillThere(other, Runs), "twenty seconds later both are open");
        open = false;
        Assert.IsFalse(RunMark.StillThere(other, Runs), "the one before had only started this one");
        Assert.IsNull(RunMark.Another(store, First, Runs), "a mark left by one that crashed is no second copy");
        store.Put(RunMark.Name, "");
        Assert.IsNull(RunMark.Another(store, First, Runs));
    }

    [Test]
    public void TheLineSaysWhereItGoesOnFrom()
    {
        Assert.AreEqual("Boat stopped by itself last time. It goes on from 14:32.", RunMark.Says(new DateTime(2026, 12, 24, 14, 32, 5), Now));
        Assert.AreEqual("Boat stopped by itself last time. It goes on from yesterday, 23:50.", RunMark.Says(new DateTime(2026, 12, 23, 23, 50, 0), Now));
        Assert.AreEqual("Boat stopped by itself last time. It goes on from 2 December, 23:50.", RunMark.Says(new DateTime(2026, 12, 2, 23, 50, 0), Now));
        Assert.AreEqual("Boat stopped by itself last time.", RunMark.Says(null, Now));
        var notice = new StartNotice(null, "Boat 0.0.14, up to date.", RunMark.Says(null, Now));
        Assert.AreEqual("Boat stopped by itself last time.\nBoat 0.0.14, up to date.", notice.Text);
        Assert.IsFalse(notice.OpensTheMenu(new[] { "Boat.exe" }), "it waits for the menu to be opened");
    }

    [Test]
    public void ItsLogIsCopiedBesideTheNotes()
    {
        string folder = Path.Combine(Path.GetTempPath(), "boat-run-" + Guid.NewGuid().ToString("N")), notes = Path.Combine(folder, "notes");
        Directory.CreateDirectory(folder);
        try
        {
            string log = Path.Combine(folder, RunMark.LogNow);
            Assert.IsNull(RunMark.KeepLog(log, notes, Now), "there is none");
            File.WriteAllText(Path.Combine(folder, RunMark.LogBefore), "the end of it");
            string kept = RunMark.KeepLog(log, notes, Now);
            Assert.AreEqual(Path.Combine(notes, "20261224-150000-stopped.log"), kept);
            Assert.AreEqual("the end of it", File.ReadAllText(kept));
            Assert.IsNull(RunMark.KeepLog(Path.Combine(folder, "a-tools-own.log"), notes, Now), "a tool's log is its own");
            Assert.IsNull(RunMark.KeepLog(null, notes, Now));
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }
}
