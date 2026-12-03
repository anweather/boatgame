// A boat tied at the dock held upright (B102): a hard steady heeling push and a sudden throw both leave it under 20 degrees, it rocks freely when barely tipped, and its turning about the vertical is left alone.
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
}
