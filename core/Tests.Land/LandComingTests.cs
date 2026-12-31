using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// An island half handed over is never seen, and nobody is let go on ground that is not there yet (brief 586, LandComing): its handing over is gone through a slice a frame, as Islands does it, for whoever comes by sea, comes back, opens a save ashore and joins a friend there, and between every two frames it is asked what is seen and what bears.
public class LandComingTests
{
    const int Meshes = 5, Solids = 7, CornersEach = 90000, CornerBytes = 40;

    sealed class Seen
    {
        public readonly LandComing coming = new();
        public readonly List<(int frame, int handed, int solid, bool shown, bool bears)> frames = new();
        public int whole;
    }

    static Seen Gone(Func<int, bool> near, int solidWaits = 3)
    {
        var s = new Seen();
        var slices = Enumerable.Range(0, Meshes).SelectMany(_ => HandedOver.Slices(CornersEach, CornerBytes)).ToList();
        s.whole = slices.Count;
        s.coming.Begins(false);
        int solid = 0;
        for (int frame = 0; frame < slices.Count + solidWaits + Solids + 20; frame++)
        {
            int handed = Math.Min(frame + 1, slices.Count);
            if (handed == slices.Count && !s.coming.HandedOver) s.coming.AllHandedOver();
            else if (s.coming.HandedOver && frame > slices.Count + solidWaits && solid < Solids && ++solid == Solids) s.coming.AllSolid();
            s.coming.GivesUpOnLeaves(false, frame);
            s.coming.Changes(near(frame));
            s.frames.Add((frame, handed, solid, s.coming.Shown, s.coming.Stands));
        }
        return s;
    }

    static void NothingHalfWasSeen(Seen s)
    {
        foreach (var f in s.frames)
        {
            if (f.shown) Assert.That((f.handed, f.solid), Is.EqualTo((s.whole, Solids)), $"seen in frame {f.frame} with {f.handed} of {s.whole} slices handed over and {f.solid} of {Solids} solid");
            if (f.bears) Assert.That((f.handed, f.solid), Is.EqualTo((s.whole, Solids)), $"said to bear in frame {f.frame}");
            if (f.shown) Assert.That(f.bears, Is.True, $"seen and not to be stood on in frame {f.frame}");
        }
        Assert.That(s.whole, Is.GreaterThan(Meshes), "the handing over is cut");
    }

    [Test]
    public void OneWhoOpensASaveAshoreOrJoinsAFriendThereSeesItWholeOrNotAtAll()
    {
        var s = Gone(_ => true);
        NothingHalfWasSeen(s);
        Assert.That(s.frames[^1].shown, Is.True, "it is seen in the end");
        Assert.That(s.frames.First(f => f.shown).frame, Is.EqualTo(s.frames.First(f => f.bears).frame), "from the first frame it bears");
    }

    [TestCase(2)]
    [TestCase(12)]
    [TestCase(60)]
    public void OneWhoComesNearWhileItIsHandedOverSeesItsFarShapeUntilItIsWhole(int comesNear)
    {
        var s = Gone(frame => frame >= comesNear);
        NothingHalfWasSeen(s);
        Assert.That(s.frames.Where(f => f.frame < comesNear).Any(f => f.shown), Is.False, "from farther off the far shape alone");
    }

    [Test]
    public void OneWhoLeavesAndComesBackSeesTheSame()
    {
        var s = Gone(frame => frame < 4 || frame > 70);
        NothingHalfWasSeen(s);
        s.coming.Begins(false);
        Assert.That((s.coming.Shown, s.coming.Stands, s.coming.HandedOver), Is.EqualTo((false, false, false)), "let go and raised again it begins unseen");
    }

    [Test]
    public void ItIsNotSolidBeforeItIsHandedOver()
    {
        var c = new LandComing();
        c.Begins(false);
        c.AllSolid();
        c.GivesUpOnLeaves(false, 0.0);
        Assert.That(c.Stands, Is.False);
        Assert.That(c.Changes(true), Is.False);
    }

    static LandComing Solid()
    {
        var c = new LandComing();
        c.Begins(false);
        c.AllHandedOver();
        c.AllSolid();
        return c;
    }

    [Test]
    public void ItsWoodIsNotSeenBeforeItsLeavesArePainted()
    {
        var c = Solid();
        for (double t = 0.0; t < 5.0; t += 0.5)
        {
            Assert.That(c.GivesUpOnLeaves(true, t), Is.False);
            c.Changes(true);
            Assert.That((c.Shown, c.Stands), Is.EqualTo((false, false)), $"seen or said to bear {t} s on, its leaves not painted");
        }
        Assert.That(c.GivesUpOnLeaves(false, 5.0), Is.False);
        Assert.That(c.Changes(true), Is.True);
        Assert.That(c.ShownWhole, Is.True, "seen in the frame they are there");
        Assert.That(c.Waited, Is.EqualTo(4.5).Within(1e-6));
    }

    [Test]
    public void LeavesPaintedWhileItWasMadeKeepItNoFrameLonger()
    {
        var c = new LandComing();
        c.Begins(false);
        Assert.That(c.GivesUpOnLeaves(true, 0.0), Is.False);
        c.AllHandedOver();
        c.GivesUpOnLeaves(false, 40.0);
        c.AllSolid();
        c.GivesUpOnLeaves(false, 50.0);
        Assert.That(c.Changes(true), Is.True);
        Assert.That(c.Waited, Is.Zero);
    }

    [Test]
    public void LeavesThatNeverComeAreWaitedForOnlySoLongAndSaidOnce()
    {
        var c = Solid();
        int said = 0;
        double shown = double.NaN;
        for (double t = 100.0; t < 100.0 + 4.0 * LandComing.LeavesWaited; t += 0.5)
        {
            if (c.GivesUpOnLeaves(true, t)) said++;
            if (c.Changes(true)) shown = t;
        }
        Assert.That(said, Is.EqualTo(1));
        Assert.That(shown - 100.0, Is.EqualTo(LandComing.LeavesWaited).Within(0.5));
        Assert.That(c.ShownWhole, Is.True);
    }

    [Test]
    public void OnceSeenItIsNotTakenAwayForLeaves()
    {
        var c = Solid();
        c.GivesUpOnLeaves(false, 0.0);
        c.Changes(true);
        c.GivesUpOnLeaves(true, 1.0);
        Assert.That(c.Changes(true), Is.False);
        Assert.That((c.Shown, c.Stands), Is.EqualTo((true, true)));
    }

    [Test]
    public void SeenAgainFromNearerItWaitsForLeavesPaintedAnewAndStillBears()
    {
        var c = Solid();
        c.GivesUpOnLeaves(false, 0.0);
        c.Changes(true);
        c.Changes(false);
        c.GivesUpOnLeaves(true, 50.0);
        Assert.That(c.Changes(true), Is.False, "its far shape stands in meanwhile");
        Assert.That(c.Stands, Is.True);
        c.GivesUpOnLeaves(false, 52.0);
        Assert.That(c.Changes(true), Is.True);
    }

    [Test]
    public void RaisedAtOnceItIsSeenFromTheStart()
    {
        var c = new LandComing();
        c.Begins(true);
        Assert.That(c.Shown, Is.True);
        c.AllHandedOver();
        c.AllSolid();
        Assert.That(c.Changes(true), Is.False);
        Assert.That(c.ShownWhole, Is.True);
    }
}
