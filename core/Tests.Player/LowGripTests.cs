using NUnit.Framework;
using UnityEngine;

// A person at a low grip (#149): on the raft's tiller and sheet, at shin height, they go down on one knee with the back nearly straight and the eyes no lower than they need, on every grown build the game has; a rower sits on both heels; none of it for a grip at the waist, and nothing jumps on the way down.
public class LowGripTests
{
    static readonly LowGrip.Build[] Builds =
    {
        new(0.933f, 0.405f, 0.455f, 0.075f, 1.648f, 0.157f), new(0.845f, 0.381f, 0.389f, 0.076f, 1.539f, 0.126f), new(0.979f, 0.428f, 0.475f, 0.079f, 1.730f, 0.165f), new(0.802f, 0.362f, 0.369f, 0.073f, 1.460f, 0.122f),
    };

    static readonly float[] Shoulders = { 1.403f, 1.302f, 1.472f, 1.236f }, Arms = { 0.508f, 0.453f, 0.537f, 0.429f };

    static Vector3 Hip(in LowGrip.Stance s, int side) => s.hips + Vector3.right * (side == 0 ? -0.09f : 0.09f);

    static Vector3 KneeAt(in LowGrip.Stance s, in LowGrip.Build b, int side) => ArmsAndLegs.Joint(Hip(s, side), s.Ankle(side), s.Knee(side), b.thigh, b.shin);

    static Vector3 Eyes(in LowGrip.Stance s, in LowGrip.Build b) => s.hips + Quaternion.AngleAxis(s.lean, Vector3.right) * new Vector3(0f, b.Back, 0f) + Vector3.forward * b.eyesAhead;

    [Test]
    public void AtAShinHighGripTheyKneelWithTheBackNearlyStraightAndReachIt([Values(0, 1, 2, 3)] int who, [Values(0, 1)] int down, [Values(0.2f, 0.28f, 0.35f, 0.45f)] float grip)
    {
        var b = Builds[who];
        Assert.AreEqual(1f, LowGrip.Share(grip), 1e-4f);
        float eyes = 1f, lower = 0f;
        for (int i = 0; i < 20; i++)
        {
            var t = LowGrip.OneKnee(b, eyes - lower, down);
            lower = Mathf.Max(lower, LowGrip.Lower(ShoulderHigh(t, who) + lower, grip, Arms[who]));
        }
        var s = LowGrip.OneKnee(b, eyes - lower, down);
        Assert.Less(s.lean, grip < 0.25f ? 36f : 30f, "the back");
        Assert.AreEqual(eyes - lower, Eyes(s, b).y, 0.02f, "the eyes stay where the game has them");
        Assert.AreEqual(0f, Eyes(s, b).z, 0.02f);
        Assert.Less(s.lean - s.headUp, 5f, "the head is up");
        var knee = KneeAt(s, b, down);
        Assert.AreEqual(LowGrip.KneeHigh, knee.y, 0.04f, "one knee is on the deck");
        Assert.Greater(KneeAt(s, b, 1 - down).y, 0.25f, "the other is up");
        Assert.AreEqual(b.ankle, s.Ankle(1 - down).y, 1e-4f, "with its foot flat");
        for (int side = 0; side < 2; side++) Assert.Less((Hip(s, side) - s.Ankle(side)).magnitude, b.thigh + b.shin, "a leg is no longer than it is");
        Assert.Less(ShoulderHigh(s, who) - grip, Arms[who] + 0.02f, "and the arm reaches");
    }

    static float ShoulderHigh(in LowGrip.Stance s, int who) => s.hips.y + (Shoulders[who] - Builds[who].hip) * Mathf.Cos(s.lean * Mathf.Deg2Rad);

    [Test]
    public void ARowerSitsOnBothHeelsAndSwingsFromTheHips([Values(0, 1, 2, 3)] int who)
    {
        var b = Builds[who];
        float hipsAt = LowGrip.Rower(b, 0.95f, 0f).hips.z, leanBack = LowGrip.Rower(b, 0.95f, -0.15f).lean, leanAhead = LowGrip.Rower(b, 0.95f, 0.2f).lean;
        Assert.Greater(leanAhead - leanBack, 20f);
        for (float sway = -0.15f; sway <= 0.2f; sway += 0.05f)
        {
            var s = LowGrip.Rower(b, 0.95f, sway);
            Assert.AreEqual(hipsAt, s.hips.z, 0.05f, "the hips stay on the heels");
            for (int side = 0; side < 2; side++)
            {
                Assert.AreEqual(LowGrip.KneeHigh, KneeAt(s, b, side).y, 0.04f, "a knee on the deck");
                Assert.Less(Mathf.Abs(s.Ankle(side).z - s.hips.z), 0.2f, "the heel under the hips");
            }
        }
    }

    [Test]
    public void AGripAtTheWaistAsksNoneOfItAndTheWayDownIsSmooth()
    {
        Assert.AreEqual(0f, LowGrip.Share(1f));
        float was = 1f;
        for (float h = 0.5f; h < 1f; h += 0.02f)
        {
            float now = LowGrip.Share(h);
            Assert.LessOrEqual(now, was + 1e-5f);
            Assert.Less(was - now, 0.12f);
            was = now;
        }
        var b = Builds[0];
        var stands = new LowGrip.Stance { hips = new Vector3(0f, 0.4f, -0.2f), leftAnkle = new Vector3(-0.1f, b.ankle, 0f), rightAnkle = new Vector3(0.1f, b.ankle, 0f), leftKnee = Vector3.forward, rightKnee = Vector3.forward };
        var kneels = LowGrip.OneKnee(b, 0.95f, 1);
        var last = stands;
        float share = 0f, longest = 0f;
        for (int i = 0; i < 60; i++)
        {
            share = LowGrip.Eased(share, 1f, 1f / 60f);
            var s = LowGrip.Between(stands, kneels, share);
            for (int side = 0; side < 2; side++) longest = Mathf.Max(longest, (s.Ankle(side) - last.Ankle(side)).magnitude);
            Assert.GreaterOrEqual(Mathf.Min(s.leftAnkle.y, s.rightAnkle.y), b.ankle - 1e-3f, "no foot goes through the deck");
            last = s;
        }
        Assert.AreEqual(1f, share);
        Assert.Less(longest, 0.05f, "no foot jumps");
        Assert.AreEqual(kneels.hips.y, last.hips.y, 1e-4f);
    }
}
