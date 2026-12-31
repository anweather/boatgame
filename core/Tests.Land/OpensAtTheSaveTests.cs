// A game gone on from a save opens where one was: only when nothing else was asked; let in as soon as what is under one's feet is solid and lived in, and never before; at sea at once; and never held for good.
using NUnit.Framework;
using UnityEngine;

public class OpensAtTheSaveTests
{
    static OpensAtTheSave At(Vector3 at, bool aboard = false) => new(new WhereOneWas(at, 0f, aboard));

    static OpensAtTheSave.Under Under(float? land, bool solid = false, bool laid = true, bool known = true, bool cannot = false) => new() { known = known, land = land, solid = solid, laid = laid, cannot = cannot };

    static readonly Vector3 Ashore = new(4000f, 12f, 900f), Afloat = new(4000f, 0.5f, 900f);

    [Test, Category("Smoke")]
    public void OnlyAPlainStartGoesStraightThere()
    {
        Assert.IsTrue(OpensAtTheSave.Asked(new[] { "Boat", "-all-new" }, true, false));
        Assert.IsTrue(OpensAtTheSave.Asked(new[] { "Boat", "-host-online" }, true, false));
        Assert.IsFalse(OpensAtTheSave.Asked(new[] { "Boat" }, false, false), "aboard, or a measured run");
        Assert.IsFalse(OpensAtTheSave.Asked(new[] { "Boat" }, true, true), "a start in a town");
        foreach (var flag in new[] { "-new-game", "-started-new", "-join-code", "-join-address" }) Assert.IsFalse(OpensAtTheSave.Asked(new[] { "Boat", flag, "X" }, true, false), flag);
    }

    [Test, Category("Smoke")]
    public void OnFootOneIsLetInWhenTheGroundIsSolidAndNotBefore()
    {
        var saved = At(Ashore);
        Assert.IsFalse(saved.There(Under(null, known: false), 0.1f, 1f), "what stands there is not known yet");
        Assert.IsFalse(saved.There(Under(11.8f), 0.1f, 200f));
        Assert.IsTrue(saved.There(Under(11.8f, solid: true), 0.1f, 1f));
    }

    [Test]
    public void InAHouseOrAVillageItsHousesAreWaitedForAWhile()
    {
        var saved = At(Ashore);
        float waited = 0f;
        while (!saved.There(Under(11f, solid: true, laid: false), 0.5f, 5f) && waited < 100f) waited += 0.5f;
        Assert.AreEqual(OpensAtTheSave.LaidFor, waited, 0.6f);
        Assert.IsTrue(At(Ashore).There(Under(11f, solid: true), 0.5f, 5f));
    }

    [Test, Category("Smoke")]
    public void AtSeaNothingIsWaitedForButByTheShoreTheLandIs()
    {
        var boat = At(Afloat, true);
        Assert.IsTrue(boat.There(Under(null), 0.1f, 0f), "no island is there at all");
        Assert.IsTrue(boat.There(Under(-20f), 0.1f, 0f), "deep water off an island");
        Assert.IsFalse(boat.There(Under(-2f), 0.1f, 0f), "by a dock");
        Assert.IsTrue(boat.There(Under(-2f, solid: true), 0.1f, 0f));
        Assert.IsTrue(At(Afloat).There(Under(-20f), 0.1f, 0f), "swimming");
        Assert.IsFalse(At(Ashore).There(Under(-20f), 0.1f, 0f), "on a quay over deep water");
    }

    [Test]
    public void NobodyIsHeldForGood()
    {
        Assert.IsTrue(At(Ashore).There(Under(11f, cannot: true), 0.1f, 1f), "the load holds them there as it always did");
        Assert.IsTrue(At(Ashore).There(Under(null, known: false), 0.1f, CrewToCome.OwnLandWaitedFor));
    }

    [Test]
    public void HomeIsBegunOnlyWhereItIsRaisedToo()
    {
        Assert.IsTrue(At(new Vector3(500f, 1f, 900f)).HomeBeside(World.HomeCentre, Reach.BuildWithin));
        Assert.IsFalse(At(new Vector3(9000f, 1f, 900f)).HomeBeside(World.HomeCentre, Reach.BuildWithin));
    }

    [Test]
    public void ABoatLeftInTheShallowsWaitsForItsShore()
    {
        Assert.IsTrue(OpensAtTheSave.BoatWaits(true, false, 0.2f, false));
        Assert.IsFalse(OpensAtTheSave.BoatWaits(true, true, 0.2f, false), "the shore is there");
        Assert.IsFalse(OpensAtTheSave.BoatWaits(true, false, -8f, false), "deep water");
        Assert.IsFalse(OpensAtTheSave.BoatWaits(false, false, 0.2f, false), "a shore too far away to be raised");
        Assert.IsFalse(OpensAtTheSave.BoatWaits(true, false, 0.2f, true), "one that cannot be made");
    }

    [Test]
    public void TheRestComesWhileOnePlays()
    {
        var hold = new StartHold { SightFor = OpensAtTheSave.SightFor };
        float t = 0f;
        while (hold.Step(0.5f, t >= 3f, false, false, false)) t += 0.5f;
        Assert.AreEqual(3f + OpensAtTheSave.SightFor, t, 0.6f, "two seconds for the sight and not thirty");
    }
}
