// A raft lashed to the ship rides beside her on ropes with give (B522, #1449; the user, 2026-12-19: "let her ride ... the ropes part only in heavy seas"): driven by the ship's side as she rolls, the raft on her ropes is held alongside at a normal sea's roll (#1448: 5 to 9 degrees at a 2.5 s period) and the ropes part in a heavy sea's.
using NUnit.Framework;
using UnityEngine;

public class RopedAlongsideTests
{
    const float GunwaleOverRaft = 2.6f, Step = 0.01f;

    static (float most, bool parted) Ride(float rollDegrees, float period, float seconds = 60f)
    {
        float m = BoatDesign.Raft.mass, x = 0f, v = 0f, most = 0f, w = 2f * Mathf.PI / period, sway = GunwaleOverRaft * Mathf.Sin(rollDegrees * Mathf.Deg2Rad);
        for (float t = 0f; t < seconds; t += Step)
        {
            float anchor = sway * Mathf.Sin(w * t), anchorV = sway * w * Mathf.Cos(w * t);
            var pull = LashPlan.RopePull(new Vector3(x - anchor, 0f, 0f), new Vector3(v - anchorV, 0f, 0f), m);
            most = Mathf.Max(most, pull.magnitude);
            if (LashPlan.RopeParts(pull, m)) return (most, true);
            v += pull.x / m * Step;
            x += v * Step;
        }
        return (most, false);
    }

    [Test]
    public void TheShipKeepsHerStiffBeamsForLikeHullsAndRopesARaft()
    {
        Assert.IsTrue(LashPlan.Roped(BoatDesign.Ship, BoatDesign.Raft));
        Assert.IsFalse(LashPlan.Roped(BoatDesign.Canoe, BoatDesign.Canoe));
        Assert.IsFalse(LashPlan.Roped(BoatDesign.Raft, BoatDesign.Raft));
        Assert.IsFalse(LashPlan.Roped(BoatDesign.Canoe, BoatDesign.Float));
    }

    [TestCase(5f, 2.5f)]
    [TestCase(9f, 2.5f)]
    [TestCase(9f, 4f)]
    public void InANormalSeaTheRopesHold(float roll, float period)
    {
        var (most, parted) = Ride(roll, period);
        TestContext.Out?.WriteLine($"rolling {roll} deg every {period} s: the ropes pull at most {most:0} N, parting at {LashPlan.RopePartsAt * BoatDesign.Raft.mass * 9.81f:0} N");
        Assert.IsFalse(parted);
    }

    [TestCase(30f, 2.5f)]
    [TestCase(40f, 3f)]
    public void InAHeavySeaTheyPart(float roll, float period)
    {
        var (most, parted) = Ride(roll, period);
        TestContext.Out?.WriteLine($"rolling {roll} deg every {period} s: the ropes pull at most {most:0} N");
        Assert.IsTrue(parted);
    }

    [Test]
    public void WithinTheSlackTheyDoNotPull()
    {
        Assert.AreEqual(Vector3.zero, LashPlan.RopePull(new Vector3(0.2f, 0f, 0f), new Vector3(1f, 0f, 0f), 800f));
        Assert.AreEqual(Vector3.zero, LashPlan.RopePull(new Vector3(0f, 2f, 0f), Vector3.zero, 800f), "she rides up and down freely");
        Assert.Less(LashPlan.RopePull(new Vector3(1f, 0f, 0f), Vector3.zero, 800f).x, 0f, "pulled back toward her place");
    }
}
