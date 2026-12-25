// A mast split by lightning or burnt through all round is a mast to replace (#1363): the boat says it needs one, and a spare spar or the village's new mast stepped in its place mends the split, its sail whole again; on the ship the other masts' sails are left as they were.
using NUnit.Framework;
using UnityEngine;

public class SplitMastTests
{
    [Test]
    public void ARaftsSplitMastIsReplacedByASteppedSpar()
    {
        var raft = new CoreBoat(BoatDesign.Raft, new OpenSea(new SeaWaves()), Vector3.zero);
        float whole = raft.step.Sail.area;
        Assert.IsFalse(raft.step.NeedsAMast);
        raft.step.Sail.SplitMast();
        Assert.IsTrue(raft.step.NeedsAMast, "split, she needs a mast");
        Assert.IsFalse(raft.step.MastBroken, "it did not break under its sail");
        raft.step.StepMast(BoatDesign.Raft.sailArea);
        Assert.IsFalse(raft.step.Sail.Split, "the spar stepped mends the split");
        Assert.IsFalse(raft.step.NeedsAMast);
        Assert.AreEqual(whole, raft.step.Sail.area, 1e-4f, "her sail whole again");
    }

    [Test]
    public void TheShipsStruckMastIsReplacedAndHerOtherSailsAreLeftAsTheyWere()
    {
        var ship = new CoreBoat(BoatDesign.Ship, new OpenSea(new SeaWaves()), Vector3.zero);
        var sails = ship.step.Sails;
        sails[1].set = 0.7f;
        sails[0].SplitMast();
        Assert.IsTrue(ship.step.NeedsAMast);
        Assert.Greater(sails[1].area, 0f, "the others sail on");
        ship.step.StepMast(BoatDesign.Ship.sailArea);
        foreach (var s in sails) Assert.IsFalse(s.Split);
        Assert.IsFalse(ship.step.NeedsAMast);
        Assert.AreEqual(BoatDesign.Ship.sailArea / sails.Length, sails[0].area, 1e-3f);
        Assert.AreEqual(0f, sails[0].set, "the new mast's sail is furled, to be raised");
        Assert.AreEqual(0.7f, sails[1].set, "the others stay as they were set");
        Assert.AreEqual(BoatDesign.Ship.sailArea / sails.Length, sails[1].area, 1e-3f);
    }

    [Test]
    public void ANewMastDoesNotMakeABurntSailWholeAgain([Values(false, true)] bool everyMastBroke)
    {
        var ship = new CoreBoat(BoatDesign.Ship, new OpenSea(new SeaWaves()), Vector3.zero);
        var sails = ship.step.Sails;
        float whole = sails[0].area;
        sails[0].Burn(0.2f);
        sails[1].Burn(0.4f);
        if (everyMastBroke) ship.step.BreakMast();
        else sails[0].SplitMast();
        ship.step.StepMast(BoatDesign.Ship.sailArea);
        Assert.IsFalse(ship.step.NeedsAMast);
        Assert.AreEqual(0.8f * whole, sails[0].area, 1e-2f, "a fifth burnt on the new mast");
        Assert.AreEqual(0.6f * whole, sails[1].area, 1e-2f, "two fifths burnt on another mast");
    }
}
