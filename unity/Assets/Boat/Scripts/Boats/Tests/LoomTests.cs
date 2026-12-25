using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The loom (B10) without Play mode: one bundle an hour, twelve to a sail, worked out from the clock so the hours give the same cloth however they pass; a save keeps its numbers and the raft's sail; the woven sail is half again the raft's own.
public class LoomTests
{
    const double Hour = 50.0;

    static Loom.Weaving Run(int racked, double from, double to, double step, out int taken, out int sails)
    {
        var w = Loom.Step(new Loom.Weaving(), racked, from, Hour);
        taken = sails = 0;
        long n = (long)System.Math.Round((to - from) / step);
        for (long i = 1; i <= n; i++)
        {
            w = Loom.Step(w, racked - taken, from + i * step, Hour);
            taken += w.taken;
            sails += w.sails;
        }
        return w;
    }

    [Test]
    public void TwelveHoursMakeASail()
    {
        var w = Run(12, 100.0, 100.0 + 12 * Hour, 12 * Hour, out int taken, out int sails);
        Assert.AreEqual(12, taken, "the rack empty");
        Assert.AreEqual(1, sails, "a sail made");
        Assert.AreEqual(0, w.woven, "the loom empty");
        Assert.IsFalse(w.busy);
    }

    [Test]
    public void SixHoursWeaveHalf()
    {
        var w = Run(12, 100.0, 100.0 + 6 * Hour, 6 * Hour, out int taken, out int sails);
        Assert.AreEqual(6, taken, "six left on the rack");
        Assert.AreEqual(0, sails);
        Assert.AreEqual(6, w.woven, "half the cloth");
        Assert.IsTrue(w.busy, "still weaving");
        Assert.AreEqual(0f, Loom.Progress(w.since, 100.0 + 6 * Hour, 6, Hour), 1e-4f, "the seventh not begun");
        Assert.AreEqual(0.5f, Loom.Progress(w.since, 100.0 + 6.5 * Hour, 6, Hour), 1e-4f);
    }

    [Test]
    public void TheHoursGiveTheSameClothHoweverTheyPass([Values(6, 12, 30)] int hours)
    {
        var jump = Run(24, 0.0, hours * Hour, hours * Hour, out int takenJump, out int sailsJump);
        var steps = Run(24, 0.0, hours * Hour, 1.0 / 60.0, out int takenSteps, out int sailsSteps);
        var minutes = Run(24, 0.0, hours * Hour, Hour / 60.0, out int takenMinutes, out int sailsMinutes);
        Assert.AreEqual(Mathf.Min(hours, 24), takenJump);
        Assert.AreEqual(takenJump, takenSteps);
        Assert.AreEqual(takenJump, takenMinutes);
        Assert.AreEqual(sailsJump, sailsSteps);
        Assert.AreEqual(sailsJump, sailsMinutes);
        Assert.AreEqual(jump.woven, steps.woven);
        Assert.AreEqual(jump.woven, minutes.woven);
    }

    [Test]
    public void NothingIsWovenWithoutFlax()
    {
        var w = Loom.Step(new Loom.Weaving { busy = true, since = 0.0, woven = 3 }, 0, 10 * Hour, Hour);
        Assert.AreEqual(0, w.taken);
        Assert.AreEqual(3, w.woven, "the cloth stays");
        Assert.IsFalse(w.busy);
        w = Loom.Step(w, 2, 20 * Hour, Hour);
        Assert.AreEqual(0, w.taken, "the idle hours do not count");
        Assert.AreEqual(20 * Hour, w.since);
        w = Loom.Step(w, 2, 21 * Hour, Hour);
        Assert.AreEqual(1, w.taken);
        Assert.AreEqual(4, w.woven);
    }

    [Test]
    public void ASaveKeepsTheLoomAndTheSail()
    {
        var a = new SaveGame
        {
            world = 900.0, raftCloth = (int)SailCloth.Woven, loomSince = 812.5, loomWoven = 7,
            loose = new List<LooseSaved>
            {
                new() { kind = (int)LooseKind.OldSail, state = (int)LooseState.Aboard, at = new Vector3(0.5f, 0.12f, -0.6f), turn = Quaternion.identity },
                new() { kind = (int)LooseKind.WovenSail, state = (int)LooseState.Free, moved = false, at = new Vector3(4f, 1.1f, 5f), turn = Quaternion.identity },
            },
        };
        var b = SaveGame.Parse(JsonUtility.ToJson(a, true), new UnitySaveJson(), out string problem);
        Assert.IsNull(problem);
        Assert.AreEqual((int)SailCloth.Woven, b.raftCloth);
        Assert.AreEqual(812.5, b.loomSince);
        Assert.AreEqual(7, b.loomWoven);
        Assert.AreEqual((int)LooseKind.OldSail, b.loose[0].kind);
        Assert.IsFalse(b.loose[1].moved, "the sail still lying where the loom left it");
        var older = SaveGame.Parse("{\"version\":6,\"world\":640.0}", new UnitySaveJson(), out _);
        Assert.AreEqual(640.0, older.loomSince, "an older save's rack begins weaving when it is loaded");
        Assert.AreEqual((int)SailCloth.Own, older.raftCloth, "and the raft has its own sail");
    }

    [Test]
    public void TheWovenSailIsHalfAgainTheRafts()
    {
        Assert.AreEqual(18f, BoatDesign.Raft.sailArea * BoatDesign.WovenSailShare, 0.01f);
        Assert.AreEqual(LooseKind.WovenSail, Loose.RolledSail(SailCloth.Woven));
        Assert.AreEqual(LooseKind.OldSail, Loose.RolledSail(SailCloth.Own));
    }
}
