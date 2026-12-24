// What a mate in the water calls to the boat (#1693, WaterCalls): a raft adrift with her sail down and her oars idle is called to row, a ship running off to come round, one coming to them is told the side as her crew face, one coming too fast to ease; nothing at her side, nothing across a sea too wide for a shout; slower as they tire, an arm up on the crests only.
using NUnit.Framework;
using UnityEngine;

public class WaterCallsTests
{
    static WaterSeen Raft(float far, bool sails = false, bool rowed = false, float going = 1f) => new()
    {
        mate = new Vector2(0f, -far), boat = Vector2.zero, forward = Vector2.up, going = Vector2.up * going, halfLong = 2f, halfWide = 1.2f, sails = sails, oarsPulled = rowed, canRow = true,
    };

    static WaterSeen Ship(Vector2 mate, Vector2 going, bool sails = false, bool rowed = false) => new()
    {
        mate = mate, boat = Vector2.zero, forward = Vector2.up, going = going, halfLong = 14f, halfWide = 3.5f, sails = sails, oarsPulled = rowed, canRow = true,
    };

    [Test]
    public void ARaftWhoseSailHasComeDownIsCalledToRow()
    {
        foreach (float drift in new[] { 0f, 1f, 2.6f })
        {
            var s = Raft(40f, going: drift);
            Assert.AreEqual(WaterCall.Row, WaterCalls.Of(s), $"drifting at {drift} m/s");
            Assert.AreEqual("Row! Row!", WaterCalls.Words(WaterCall.Row, s));
        }
        Assert.AreEqual(WaterCall.Here, WaterCalls.Of(Raft(40f, rowed: true, going: -2f)), "rowed back: only where they are");
    }

    [Test]
    public void AShipRunningOffIsCalledRoundAndOneLyingIsCalledToRow()
    {
        var astern = new Vector2(5f, -60f);
        Assert.AreEqual(WaterCall.Round, WaterCalls.Of(Ship(astern, Vector2.up * 8f, sails: true)));
        Assert.AreEqual(WaterCall.Row, WaterCalls.Of(Ship(astern, Vector2.up * 0.3f)));
    }

    [Test]
    public void TheSideIsTheOneHerCrewSeeFacingHerBow()
    {
        foreach (var (mate, side) in new[] { (new Vector2(60f, 0f), "right"), (new Vector2(-60f, 0f), "left"), (new Vector2(0f, 60f), "Ahead"), (new Vector2(0f, -60f), "Behind") })
        {
            var s = Ship(mate, Vector2.zero, rowed: true);
            StringAssert.Contains(side, WaterCalls.Words(WaterCalls.Of(s), s));
            var turned = s;
            turned.forward = -s.forward;
            StringAssert.DoesNotContain(side, WaterCalls.Side(turned), "turned about, it is the other side");
        }
    }

    [Test]
    public void OneComingOnTooFastIsToldToEase()
    {
        Assert.AreEqual(WaterCall.Easy, WaterCalls.Of(Ship(new Vector2(0f, 40f), Vector2.up * 2.5f, rowed: true)));
        Assert.AreEqual(WaterCall.Here, WaterCalls.Of(Ship(new Vector2(0f, 40f), Vector2.up * 1f, rowed: true)));
    }

    [Test]
    public void NobodyCallsAtHerSideOrFromTooFarOrAsTheySwimBesideHer()
    {
        Assert.AreEqual(WaterCall.None, WaterCalls.Of(Ship(new Vector2(5f, 13f), Vector2.zero)), "at the side of her");
        Assert.IsFalse(WaterCalls.Calls(false, 10f), "a swim near the boat");
        Assert.IsTrue(WaterCalls.Calls(true, 10f), "but one who called goes on till they are near");
        Assert.IsFalse(WaterCalls.Calls(true, WaterCalls.CarriesFor + 1f));
    }

    [Test]
    public void TheyCallSlowerAsTheyTireAndRaiseAnArmOnTheCrests()
    {
        Assert.AreEqual(WaterCalls.Every, WaterCalls.Next(0f), 1e-4f);
        Assert.Greater(WaterCalls.Next(1f), WaterCalls.Next(0.5f));
        Assert.IsTrue(WaterCalls.ArmUp(true, 0.4f));
        Assert.IsTrue(WaterCalls.ArmUp(true, 0f), "on a flat sea too");
        Assert.IsFalse(WaterCalls.ArmUp(true, -0.4f), "not in a trough");
        Assert.IsFalse(WaterCalls.ArmUp(false, 0.4f));
    }
}
