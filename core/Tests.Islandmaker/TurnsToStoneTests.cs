using NUnit.Framework;
using UnityEngine;

// What hangs under the drip turns to stone in ten of the game's days, by the days alone, and the row stands where a crew can reach it (brief 419, #1750).
public class TurnsToStoneTests
{
    [Test]
    public void AShellHungTodayHasASkinTomorrowAndIsStoneInTenDays()
    {
        var shell = new TurnsToStone(HungThing.Shell, 40f);
        Assert.AreEqual(StoneState.Wet, shell.State(40.5f));
        Assert.AreEqual(StoneState.Skinned, shell.State(41f));
        Assert.AreEqual(StoneState.Skinned, shell.State(49.9f));
        Assert.AreEqual(StoneState.Stone, shell.State(50f));
        Assert.AreEqual(TurnsToStone.Thickest, shell.Thick(500f), 1e-6f, "stone, and no thicker: it is still a shell");
    }

    [Test]
    public void TakenDownItKeepsTheStoneItHasAndHungAgainItGoesOn()
    {
        var glove = new TurnsToStone(HungThing.Glove, 0f).Taken(4f);
        Assert.IsFalse(glove.Hangs(4f));
        Assert.AreEqual(0.4f, glove.Share(90f), 1e-6f);
        var again = glove.HungAgain(90f);
        Assert.AreEqual(StoneState.Skinned, again.State(95.9f));
        Assert.AreEqual(StoneState.Stone, again.State(96f));
    }

    [Test]
    public void ItOnlyEverGetsMoreAndTakenTwiceIsTakenOnce()
    {
        var doll = new TurnsToStone(HungThing.Doll, 3f);
        for (float day = 0f; day < 20f; day += 0.25f) Assert.LessOrEqual(doll.Share(day), doll.Share(day + 0.25f));
        Assert.AreEqual(5f, doll.Taken(5f).Taken(9f).taken);
    }

    [Test]
    public void ALumpFacesOutward()
    {
        var stone = new PoolStone();
        stone.Lump(Vector3.up, Vector3.right * 0.2f, Vector3.up * 0.3f, Vector3.forward * 0.1f, 0.5f);
        stone.Lump(Vector3.up, Vector3.forward * 0.2f, Vector3.up * 0.3f, Vector3.right * 0.1f, 0.5f);
        foreach (var c in stone.corners) Assert.GreaterOrEqual(Vector3.Dot(c.way, c.at - Vector3.up), -1e-4f);
    }

    [TestCase(1)]
    [TestCase(7)]
    [TestCase(12)]
    [TestCase(419)]
    [TestCase(90210)]
    public void TheRowStandsUnderAWallBesideTheWayWithOnePegFree(int seed)
    {
        var isle = PoolIsle.Climbed(seed);
        var drip = isle.drip;
        Assert.IsNotNull(drip);
        TestContext.Out?.WriteLine($"seed {seed}: the row at {drip.ground:0} m of {isle.head:0} m");
        float near = float.MaxValue;
        foreach (var on in isle.climb) near = Mathf.Min(near, (on - drip.at).magnitude);
        Assert.Less(near, PoolDrip.FromTheWay);
        Assert.AreEqual(PoolDrip.Free, drip.things.Length, "the last peg is the crew's");
        Assert.Greater(isle.Top(drip.at - drip.faces * 1.7f), drip.ground + 1.2f, "a wall behind it");
        foreach (var thing in drip.things) Assert.AreEqual(thing.thing == HungThing.Glove ? StoneState.Skinned : StoneState.Stone, thing.State(0f));
    }
}
