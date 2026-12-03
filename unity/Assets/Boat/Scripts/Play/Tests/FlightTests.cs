// Flying about (B243, Flight): the move goes where you look, up and down with jump and rest held, faster on the run, and nothing in the way; over open sea far faster the longer it is held, easing back near land and the sea (B317).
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
        Assert.AreEqual(520f, Flight.LandAhead(island, Vector2.zero, Vector2.right, 900f), 1e-3f);
        Assert.AreEqual(900f, Flight.LandAhead(island, Vector2.zero, Vector2.left, 900f), 1e-3f);
        Assert.AreEqual(0f, Flight.LandAhead(island, new Vector2(600f, 0f), Vector2.left, 900f), 1e-3f);
    }
}
