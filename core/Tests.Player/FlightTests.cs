// Flying about (B243, Flight): the move goes where you look, up and down with jump and rest held, faster on the run, and nothing in the way; over open sea far faster the longer it is held, easing back near land and the sea (B317); the right hand boosts, the left brakes to a hover, the view widens and banks (#1530).
using NUnit.Framework;
using UnityEngine;

public class FlightTests
{
    static void Near(Vector3 want, Vector3 got) => Assert.Less((want - got).magnitude, 1e-3f, $"want {want}, got {got}");

    [Test]
    public void TheMoveGoesWhereYouLookUpAndDownToo()
    {
        Near(Vector3.forward, Flight.Way(0f, 0f, new Vector2(0f, 1f), false, false));
        Near(Vector3.right, Flight.Way(90f, 0f, new Vector2(0f, 1f), false, false));
        Near(new Vector3(0f, -Mathf.Sin(30f * Mathf.Deg2Rad), Mathf.Cos(30f * Mathf.Deg2Rad)), Flight.Way(0f, 30f, new Vector2(0f, 1f), false, false));
        Near(Vector3.left, Flight.Way(0f, 0f, new Vector2(-1f, 0f), false, false));
    }

    [Test]
    public void JumpHeldRisesRestHeldSinksBothHold()
    {
        Near(Vector3.up, Flight.Way(40f, 20f, Vector2.zero, true, false));
        Near(Vector3.down, Flight.Way(40f, 20f, Vector2.zero, false, true));
        Near(Vector3.zero, Flight.Way(40f, 20f, Vector2.zero, true, true));
        Assert.LessOrEqual(Flight.Way(0f, 0f, new Vector2(1f, 1f), true, false).magnitude, 1.0001f);
    }

    [Test]
    public void TheRunGoesFasterAndNothingStopsIt()
    {
        var from = new Vector3(0f, -30f, 0f);
        Near(new Vector3(0f, -30f, Flight.Speed), Flight.Step(from, 0f, 0f, new Vector2(0f, 1f), false, false, false, 1f));
        Near(new Vector3(0f, -30f, Flight.Fast), Flight.Step(from, 0f, 0f, new Vector2(0f, 1f), false, false, true, 1f));
        Assert.Greater(Flight.Fast, Flight.Speed * 3f);
        Near(new Vector3(0f, -30f - Flight.Speed, 0f), Flight.Step(from, 0f, 0f, Vector2.zero, false, true, false, 1f));
    }

    [Test]
    public void OverOpenSeaHeldLongItGoesFiveTimesTheRunOrMore()
    {
        Assert.AreEqual(Flight.Fast, Flight.Wanted(0f, true, 1e4f, 100f), 1e-3f);
        Assert.GreaterOrEqual(Flight.Wanted(Flight.Builds, true, 1e4f, 100f), Flight.Fast * 5f);
        Assert.Greater(Flight.Wanted(Flight.Builds * 0.5f, true, 1e4f, 100f), Flight.Fast);
        Assert.Less(Flight.Wanted(Flight.Builds * 0.5f, true, 1e4f, 100f), Flight.Wanted(Flight.Builds, true, 1e4f, 100f));
    }

    [Test]
    public void NearLandOrTheSeaItIsThePlainPace()
    {
        Assert.AreEqual(Flight.Fast, Flight.Wanted(60f, true, 0f, 100f), 1e-3f);
        Assert.AreEqual(Flight.Speed, Flight.Wanted(60f, false, 0f, 100f), 1e-3f);
        Assert.AreEqual(Flight.Fast, Flight.Wanted(60f, true, 1e4f, Flight.LowOver), 1e-3f);
        Assert.AreEqual(200f / Flight.ClearAhead, Flight.Wanted(60f, true, 200f, 100f), 1e-3f);
    }

    [Test]
    public void ItEasesBackAndTheLandAheadIsFound()
    {
        float eased = Flight.Eased(300f, 60f, 0.1f);
        Assert.Less(eased, 300f);
        Assert.Greater(eased, 60f);
        Assert.AreEqual(300f, Flight.Eased(100f, 300f, 0.1f), 1e-3f);
        System.Func<Vector2, float> island = p => p.x > 500f ? 5f : -30f;
        Assert.AreEqual(520f, Flight.LandAhead(island, Vector2.zero, Vector2.right, 900f, 2f, 0f), 1e-3f);
        Assert.AreEqual(900f, Flight.LandAhead(island, Vector2.zero, Vector2.left, 900f, 2f, 0f), 1e-3f);
        Assert.AreEqual(0f, Flight.LandAhead(island, new Vector2(600f, 0f), Vector2.left, 900f, 2f, 0f), 1e-3f);
    }

    static float Run(float now, float seconds, float held, bool fast, float landAhead, float overSea, float boost, float brake)
    {
        const float dt = 1f / 60f;
        for (float t = 0f; t < seconds; t += dt) now = Flight.Pace(now, held, fast, landAhead, overSea, boost, brake, dt);
        return now;
    }

    [Test]
    public void TheBoostGoesThreeTimesThePaceYouWouldHaveHadLowOverTheSeaAndNearLandToo()
    {
        Assert.AreEqual(3f * Flight.Speed, Run(Flight.Speed, 1f, 1f, false, 0f, 1f, 1f, 0f), 1e-3f);
        Assert.AreEqual(3f * Flight.Fast, Run(Flight.Fast, 1f, 1f, true, 10f, 1f, 1f, 0f), 1e-3f);
        Assert.AreEqual(3f * Flight.Top, Run(Flight.Top, 1f, 10f, true, 1e5f, 100f, 1f, 0f), 1e-2f);
        Assert.AreEqual(2f * Flight.Speed, Run(Flight.Speed, 1f, 1f, false, 0f, 1f, 0.5f, 0f), 1e-3f);
        Assert.AreEqual(Flight.Fast, Run(Flight.Fast, 1f, 10f, true, 0f, 100f, 0f, 0f), 1e-3f, "unboosted, land ahead still slows it");
    }

    [Test]
    public void LetGoTheBoostEasesBackOverEases()
    {
        float boosted = 3f * Flight.Speed;
        float after = Run(boosted, Flight.Eases, 1f, false, 0f, 1f, 0f, 0f);
        Assert.Greater(after, Flight.Speed);
        Assert.Less(after, boosted);
        Assert.AreEqual(Flight.Speed, Run(boosted, 6f * Flight.Eases, 1f, false, 0f, 1f, 0f, 0f), 0.1f);
    }

    [Test]
    public void TheBrakeHeldFullyStopsToAHoverInAboutHalfASecondEvenFromTheTop()
    {
        Assert.AreEqual(0f, Run(Flight.Fast, 0.5f, 1f, true, 0f, 1f, 0f, 1f));
        Assert.Less(Run(Flight.Top, 0.6f, 10f, true, 1e5f, 100f, 0f, 1f), 1f);
        Assert.AreEqual(0f, Run(Flight.Top, 1f, 10f, true, 1e5f, 100f, 0f, 1f));
        Assert.AreEqual(Flight.Speed * 0.5f, Run(Flight.Speed, 2f, 1f, false, 0f, 1f, 0f, 0.5f), 1e-2f, "half pulled, half the pace");
        Near(Vector3.zero, Flight.Way(0f, 0f, Vector2.zero, true, false) * Run(Flight.Speed, 1f, 0f, false, 0f, 1f, 0f, 1f));
    }

    [Test]
    public void TheViewWidensWithTheBoostAndBanksALittleIntoATurn()
    {
        Assert.AreEqual(0f, Flight.Widen(0f));
        Assert.AreEqual(Flight.Widens, Flight.Widen(1f));
        Assert.AreEqual(0f, Flight.Bank(0f));
        Assert.Less(Flight.Bank(60f), 0f, "a turn to the right rolls the view to the right");
        Assert.Greater(Flight.Bank(-60f), 0f);
        Assert.AreEqual(-Flight.BankMost, Flight.Bank(1000f));
        Assert.LessOrEqual(Flight.BankMost, 8f);
    }

    static float Cliff(Vector2 p) => p.x > 100f ? Flight.ClearsUnraised(90f + 0.2f * (p.x - 100f)) : float.NegativeInfinity;

    [TestCase(60f)]
    [TestCase(Flight.Top)]
    [TestCase(Flight.Top * Flight.BoostBy)]
    public void AnIslandNotRaisedYetIsFlownOverAndNeverInto(float pace)
    {
        const float dt = 1f / 60f;
        var at = new Vector3(0f, 10f, 0f);
        float highest = 0f;
        for (float t = 0f; t < 8f; t += dt)
        {
            var was = at;
            at = Flight.OverUnraised(at, at + Vector3.right * (pace * dt), Cliff, dt);
            Assert.GreaterOrEqual(at.y, Cliff(new Vector2(at.x, at.z)) - 1e-3f, $"at {at}, {t:0.00} s");
            Assert.LessOrEqual((at - was).magnitude, 2.3f * Mathf.Max(pace, Flight.ClimbsAtLeast) * dt, "carried up, never thrown");
            highest = Mathf.Max(highest, at.y);
        }
        Assert.Greater(at.x, 200f, "and it goes on over the top");
        Assert.Greater(highest, 90f);
    }

    [Test]
    public void WhoIsInsideAsTheLandIsKnownIsCarriedOutAndTheOpenSeaIsLeftAlone()
    {
        const float dt = 1f / 60f;
        var at = new Vector3(150f, 5f, 0f);
        for (float t = 0f; t < 1f; t += dt) at = Flight.OverUnraised(at, at, Cliff, dt);
        Assert.AreEqual(Cliff(new Vector2(150f, 0f)), at.y, 1e-2f);
        var sea = new Vector3(0f, 3f, 0f);
        Near(new Vector3(5f, -2f, 1f), Flight.OverUnraised(sea, new Vector3(5f, -2f, 1f), Cliff, dt));
        Assert.AreEqual(float.NegativeInfinity, Flight.ClearsUnraised(-8f), "the sea's bed carries nobody");
    }

    static float Along(float over, System.Func<Vector2, float> ground, float seconds, out float slowest)
    {
        const float dt = 1f / 60f;
        float x = 0f, now = 0f, held = 0f, eased = 0f, y = ground(Vector2.zero) + over;
        slowest = float.MaxValue;
        for (float t = 0f; t < seconds; t += dt)
        {
            held += dt;
            var at = new Vector2(x, 0f);
            float far = Flight.Top * Flight.ClearAhead, ahead = Flight.LandAhead(ground, at, Vector2.right, far, y, 0f);
            eased = Flight.OverEased(eased, Flight.Over(y, 0f, ground(at)), dt);
            now = Flight.Pace(now, held, true, ahead, eased, 0f, 0f, dt);
            if (t > seconds * 0.8f) slowest = Mathf.Min(slowest, now);
            x += now * dt;
        }
        return now;
    }

    [TestCase(-40f)]
    [TestCase(2f)]
    [TestCase(180f)]
    public void WellAboveTheGroundItIsAsFastAsOverTheSea(float ground)
    {
        float over = ground < 0f ? Flight.HighOver - ground : Flight.HighOver;
        Along(over, _ => ground, 12f, out float slowest);
        Assert.AreEqual(Flight.Top, slowest, 1f);
    }

    [Test]
    public void LowOverTheGroundItIsThePlainPaceHoweverHighTheGround()
    {
        Assert.AreEqual(Flight.Fast, Along(8f, _ => 180f, 12f, out _), 1e-2f, "180 m over the sea and 8 over the hill");
        Assert.AreEqual(Flight.Fast, Along(8f, _ => 2f, 12f, out _), 1e-2f);
    }

    [Test]
    public void AHillInTheWayIsSlowedForAndOneBelowIsNot()
    {
        System.Func<Vector2, float> hill = p => p.x > 2000f ? 90f : 2f;
        Assert.AreEqual(500f, Flight.LandAhead(hill, new Vector2(1501f, 0f), Vector2.right, 900f, 80f, 0f), 20f);
        Assert.AreEqual(900f, Flight.LandAhead(hill, new Vector2(1501f, 0f), Vector2.right, 900f, 130f, 0f));
        Assert.AreEqual(900f, Flight.LandAhead(hill, new Vector2(1501f, 0f), Vector2.right, 900f, 80f, 0.3f), "climbing over it");
        Assert.Less(Flight.LandAhead(hill, new Vector2(0f, 0f), Vector2.right, 900f, 80f, -0.3f), 260f, "diving at the ground");
    }

    [Test]
    public void LetGoOverLandNotYetRaisedOneIsHeldUntilItStands()
    {
        var alighting = new Alighting();
        Assert.IsFalse(alighting.Comes(false, 0.1f), "nobody asked");
        alighting.Ask();
        Assert.IsFalse(alighting.Comes(true, 0.5f), "let go now one falls through the island into the sea under it");
        Assert.IsFalse(alighting.Comes(true, 0.5f));
        Assert.AreEqual(1f, alighting.Waited, 1e-5f);
        Assert.IsTrue(alighting.Comes(false, 0.5f));
        alighting.Over();
        Assert.IsFalse(alighting.Asked);
        Assert.AreEqual(0f, alighting.Waited);
        alighting.Ask();
        Assert.IsTrue(alighting.Comes(false, 0.1f), "over land that stands, or the sea, one drops at once");
    }
}
