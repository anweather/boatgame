// The crown's ferry chair (PlaceChair): it goes to and fro by the clock without a jump, hangs at each platform long enough to step in, its open side turned to whoever waits there, holds and carries who stands in it and nobody beside it, and never touches rock on its way.
using NUnit.Framework;
using UnityEngine;

public class PlaceChairTests
{
    static readonly PlaceChair chair = PlaceList.Find(PeakCrown.Key).InPlay.chair;

    [Test]
    public void ItGoesToAndFroWithoutAJump()
    {
        const float dt = 1f / 60f;
        var was = chair.At(0.0);
        float far = 0f;
        for (float s = dt; s < chair.Round * 1.5f; s += dt)
        {
            var now = chair.At(s);
            Assert.Less((now.at - was.at).magnitude / dt, 2.4f, $"at {s}");
            Assert.Less(Mathf.Abs(Mathf.DeltaAngle(now.yaw, was.yaw)) / dt, 30f, $"it spins at {s}");
            far = Mathf.Max(far, now.over);
            was = now;
        }
        Assert.AreEqual(1f, far, 0.001f);
        Assert.AreEqual(0f, (chair.At(5.0).at - chair.At(5.0 + chair.Round * 12.0).at).magnitude, 0.01f);
    }

    [Test]
    public void ItsOpenSideMeetsWhoeverWaits()
    {
        foreach (bool far in new[] { false, true })
        {
            var h = chair.At(far ? chair.Round * 0.5 + 3.0 : 3.0);
            Assert.AreEqual(far ? 1 : 0, h.end);
            Assert.IsFalse(chair.Barred(h));
            var platform = far ? chair.to : chair.from;
            var open = h.Turn * Vector3.back;
            var there = platform - h.at;
            there.y = 0f;
            Assert.Greater(Vector3.Dot(open, there.normalized), 0.99f);
            Assert.AreEqual(PlaceChair.Board, there.magnitude, 0.01f);
            Assert.AreEqual(platform.y, h.at.y, 0.01f);
        }
        Assert.IsTrue(chair.Barred(chair.At(PlaceChair.Waits + 2.0)));
    }

    [Test]
    public void ItCarriesWhoStandsInItAndNobodyBeside()
    {
        double s = PlaceChair.Waits - 1.0;
        var was = chair.At(s);
        var feet = was.at + was.Turn * new Vector3(0.3f, 0.02f, -0.2f);
        Assert.IsTrue(chair.Holds(was, feet));
        Assert.IsFalse(chair.Holds(was, chair.from));
        Assert.IsFalse(chair.Holds(was, feet + Vector3.up * 2f));
        while (s < chair.Round * 0.5 + 4.0)
        {
            var now = chair.At(s += 1.0 / 50.0);
            Assert.IsTrue(chair.Holds(was, feet));
            feet += PlaceChair.Borne(was, now, feet);
            was = now;
        }
        Assert.AreEqual(1, was.end);
        Assert.Less((Quaternion.Inverse(was.Turn) * (feet - was.at) - new Vector3(0.3f, 0.02f, -0.2f)).magnitude, 0.03f);
        Assert.Less((feet - chair.to).magnitude, 3f);
    }

    [Test]
    public void NoRockStandsInItsWay()
    {
        for (float s = 0f; s < chair.Round * 0.5f; s += 0.25f)
        {
            var h = chair.At(s);
            foreach (float x in new[] { -0.65f, 0.65f })
                foreach (float z in new[] { -0.55f, 0.55f })
                    foreach (float y in new[] { 0.1f, 1.8f, 3.2f }) Assert.Less(PeakRock.Rock(PeakWays.CrownAt + h.at + h.Turn * new Vector3(x, y, z)), 0f, $"rock at {s} s");
        }
    }
}
