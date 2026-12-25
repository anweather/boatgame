// A boat tied at the dock held upright (B102): a hard steady heeling push and a sudden throw both leave it under 20 degrees, it rocks freely when barely tipped, and its turning about the vertical is left alone; woken from rest (B416), she is pulled back to where she rested, across the sea only, and settles there.
using NUnit.Framework;
using UnityEngine;

public class BerthTests
{
    const float Step = 0.02f;

    static float Tilt(Quaternion q) => Vector3.Angle(q * Vector3.up, Vector3.up);

    static float MostTiltUnder(Vector3 heel, Vector3 spin, float seconds, bool tied)
    {
        var q = Quaternion.identity;
        float most = 0f;
        for (float t = 0f; t < seconds; t += Step)
        {
            spin += heel * Step;
            if (tied) spin += Berth.Upright(q * Vector3.up, spin, Step);
            float rate = spin.magnitude;
            if (rate > 1e-6f) q = Quaternion.AngleAxis(rate * Step * Mathf.Rad2Deg, spin / rate) * q;
            most = Mathf.Max(most, Tilt(q));
        }
        return most;
    }

    [Test]
    public void ASteadyHardHeelIsHeldUnderTwentyDegrees()
    {
        var heel = new Vector3(0f, 0f, 8f);
        Assert.Greater(MostTiltUnder(heel, Vector3.zero, 20f, false), 90f);
        Assert.Less(MostTiltUnder(heel, Vector3.zero, 20f, true), 20f);
    }

    [Test]
    public void ASuddenThrowIsCaughtUnderTwentyDegrees()
    {
        Assert.Less(MostTiltUnder(Vector3.zero, new Vector3(3f, 0f, 2f), 10f, true), 20f);
    }

    [Test]
    public void ItRocksFreelyWhenBarelyTipped()
    {
        var up = Quaternion.AngleAxis(Berth.RocksFreely - 1f, Vector3.forward) * Vector3.up;
        Assert.AreEqual(Vector3.zero, Berth.Upright(up, new Vector3(0.5f, 0f, 0.5f), Step));
    }

    [Test]
    public void ItTurnsFreelyAboutTheVertical()
    {
        var up = Quaternion.AngleAxis(Berth.RocksFreely + 4f, Vector3.forward) * Vector3.up;
        var change = Berth.Upright(up, new Vector3(0f, 2f, 0f), Step);
        Assert.AreEqual(0f, change.y, 1e-6f);
    }

    [Test]
    public void WokenSheIsPulledBackToWhereSheRestedAndSettlesThere()
    {
        var rest = new Vector3(10f, 2f, -5f);
        var at = rest + new Vector3(3f, 0f, -2f);
        var going = new Vector3(4.6f, 0f, 0f);
        var push = new Vector3(0.03f, 0f, 0.01f);
        for (float t = 0f; t < 30f; t += Step)
        {
            going += (Berth.Kept(at, going, rest) + push) * Step;
            at += going * Step;
        }
        Assert.Less(new Vector2(at.x - rest.x, at.z - rest.z).magnitude, 0.02f);
        Assert.Less(going.magnitude, 0.01f);
    }

    [Test]
    public void TheKeepingPullsNeitherUpNorDown()
    {
        Assert.AreEqual(0f, Berth.Kept(new Vector3(0f, -3f, 0f), new Vector3(0f, 2f, 0f), new Vector3(0f, 1f, 0f)).y, 1e-6f);
    }

    [Test]
    public void WokenSheTurnsBackToHerHeadingTheShortWayRound()
    {
        float yaw = 350f, spin = 0f;
        for (float t = 0f; t < 30f; t += Step)
        {
            spin += Berth.KeptTurn(yaw, spin, 10f) * Step;
            yaw += spin * Mathf.Rad2Deg * Step;
        }
        Assert.Less(Mathf.Abs(Mathf.DeltaAngle(yaw, 10f)), 0.1f);
        Assert.Greater(Berth.KeptTurn(350f, 0f, 10f), 0f);
    }
}
