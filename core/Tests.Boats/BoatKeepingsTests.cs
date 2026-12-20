using NUnit.Framework;
using UnityEngine;

// What a boat holds only on her runner (#1407): a record taken from a holed, burnt boat with a parted sheet and her tiller lashed, restored onto a fresh one, writes back the same; a fresh boat's record restored holds her as she was.
public class BoatKeepingsTests
{
    [Test]
    public void ARecordRestoredOntoAFreshBoatWritesBackTheSame()
    {
        var harmed = new BoatFireTests.Afloat(BoatDesign.Ship, BoatPatches.Ship());
        harmed.Bilge.holed = 4.5f;
        harmed.Bilge.fought = 1.25f;
        harmed.Bilge.burnt = 0.75f;
        harmed.step.Sails[0].Burn(0.3f);
        harmed.step.Sails[harmed.step.Sails.Length - 1].SheetParted = true;
        var kept = BoatKeepings.Of(harmed.step, 200f, true, new Vector3(1f, 0f, 2.5f), new Vector3(0f, 0.1f, 0f));
        var fresh = new BoatFireTests.Afloat(BoatDesign.Ship, BoatPatches.Ship());
        Assert.AreNotEqual(kept, BoatKeepings.Of(fresh.step, 200f, true, kept.going, kept.spin), "a fresh boat is not the harmed one");
        kept.Into(fresh.step);
        Assert.AreEqual(kept, BoatKeepings.Of(fresh.step, 200f, true, kept.going, kept.spin));
        Assert.AreEqual(harmed.step.Sails[0].area, fresh.step.Sails[0].area, 1e-4f, "the burnt sail's cloth went with it");
        Assert.AreEqual(4.5f, fresh.Bilge.holed, "and she still leaks");
    }

    [Test]
    public void AFreshBoatsRecordRestoredHoldsHerAsSheWas()
    {
        var a = new BoatFireTests.Afloat(BoatDesign.Raft, BoatPatches.Raft());
        float area = a.step.Sails[0].area;
        var kept = BoatKeepings.Of(a.step, 0f, false, Vector3.zero, Vector3.zero);
        kept.Into(a.step);
        Assert.AreEqual(kept, BoatKeepings.Of(a.step, 0f, false, Vector3.zero, Vector3.zero));
        Assert.AreEqual(area, a.step.Sails[0].area);
        Assert.IsFalse(kept.SameButMotion(BoatKeepings.Of(a.step, 10f, false, Vector3.zero, Vector3.zero)), "the peg's course is a moment, not motion");
        Assert.IsTrue(kept.SameButMotion(BoatKeepings.Of(a.step, 0f, false, Vector3.one, Vector3.zero)));
    }

    [Test]
    public void TheGunsStateAndWhatItHoldsAreMomentsAndItsWindingIsMotion()
    {
        var a = new BoatKeepings { gun = (byte)HarpoonGun.State.Holding, gunHeld = BoatKeepings.HeldBoat, gunHeldBoat = 7, gunWound = 0f };
        var wound = a;
        wound.gunWound = 4f;
        wound.gunAt = new Vector3(1f, 0f, 2f);
        Assert.IsTrue(a.SameButMotion(wound), "winding and the harpoon's flight are sent with her motion");
        Assert.IsFalse(a.Equals(wound));
        var cut = a;
        cut.gun = (byte)HarpoonGun.State.Empty;
        Assert.IsFalse(a.SameButMotion(cut), "a cut line is sent at once");
        var other = a;
        other.gunHeldBoat = 8;
        Assert.IsFalse(a.SameButMotion(other), "another boat on the line is sent at once");
    }

    [Test]
    public void AStrikeOrASlamIsAMomentSentAtOnce()
    {
        var a = new BoatKeepings { strikes = 3, slams = 5, struckBy = 2f, slam = 0.4f };
        var struck = a;
        struck.strikes = 4;
        Assert.IsFalse(a.SameButMotion(struck));
        var slammed = a;
        slammed.slams = 6;
        Assert.IsFalse(a.SameButMotion(slammed));
    }

    [Test]
    public void APieceTakenOutIsAsAFreshBoatsAndTheRestIsKept()
    {
        var k = new BoatKeepings { pegHeading = 200f, pegByWheel = true, holed = 1.5f, burnt = 0.2f, sailBurnt0 = 0.3f, sheetsParted = 2, gun = (byte)HarpoonGun.State.Holding, gunHeld = BoatKeepings.HeldBoat, gunHeldBoat = 9, going = Vector3.one, strikes = 4 };
        var noLeaks = k.Without(BoatKeepings.Pieces.Leaks);
        Assert.AreEqual(0f, noLeaks.holed);
        Assert.AreEqual(0f, noLeaks.burnt);
        Assert.AreEqual(200f, noLeaks.pegHeading);
        var noPeg = k.Without(BoatKeepings.Pieces.Peg);
        Assert.AreEqual(0f, noPeg.pegHeading);
        Assert.IsFalse(noPeg.pegByWheel);
        Assert.AreEqual(1.5f, noPeg.holed);
        var noSails = k.Without(BoatKeepings.Pieces.Sails);
        Assert.AreEqual(0f, noSails.sailBurnt0);
        Assert.AreEqual(0, noSails.sheetsParted);
        var noGun = k.Without(BoatKeepings.Pieces.Gun);
        Assert.AreEqual((byte)HarpoonGun.State.Loaded, noGun.gun);
        Assert.AreEqual(0UL, noGun.gunHeldBoat);
        Assert.AreEqual(k.going, noGun.going);
        Assert.AreEqual(Vector3.zero, k.Without(BoatKeepings.Pieces.Motion).going);
        Assert.AreEqual(k, k.Without(BoatKeepings.Pieces.None));
    }
}
