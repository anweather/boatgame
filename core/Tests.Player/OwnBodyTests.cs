using System;
using NUnit.Framework;
using UnityEngine;

// What one's own body does by the numbers it can be given that the game's own leave at nothing (BodyNumbers): a jump a moment late or early counts, a pace takes its time, feet keep to ground that falls away, a jump goes as high and hangs as long as it is told to.
public class OwnBodyTests
{
    const float Dt = 1f / 60f;

    static BodyState Stepped(BodyNumbers n, float seconds, Func<float, float> ground, Func<float, bool> jumps, Action<float, BodyState> seen = null)
    {
        var s = new BodyState { at = new Vector3(0f, ground(0f), 0f) };
        for (float t = 0f; t < seconds; t += Dt)
        {
            var step = OwnWalk.Strides(n, s, new OwnWalk.Seen { heading = Vector3.forward, hauls = 1f, going = 1f, crouches = 1f }, 1.2f, 1.35f, Dt);
            var next = s.at + step;
            float under = OwnWalk.Goes(n, s, step, next, ground(s.at.z), ground(next.z), false, Vector2.up, Dt);
            OwnWalk.Falls(n, s, under, jumps(t), 0f, Dt);
            seen?.Invoke(t, s);
        }
        return s;
    }

    [TestCase(1.1f, 0.8f)]
    [TestCase(0.7f, 0.6f)]
    public void A_jump_goes_as_high_and_hangs_as_long_as_it_is_told(float high, float hangs)
    {
        var n = new BodyNumbers { jumpSpeed = OneBody.LeavesAt(high, hangs), fallsBy = OneBody.PulledBy(high, hangs) };
        float aloft = 0f;
        var s = Stepped(n, 2f, z => 0f, t => t == 0f, (t, b) => aloft += b.inAir ? Dt : 0f);
        Assert.That(s.jumpTop, Is.EqualTo(high).Within(0.05f));
        Assert.That(aloft, Is.EqualTo(hangs).Within(0.04f));
    }

    [TestCase(0f, false)]
    [TestCase(0.12f, true)]
    public void A_jump_just_past_the_edge_counts_where_it_may_be_late(float late, bool counts)
    {
        var n = new BodyNumbers { jumpLateBy = late };
        bool left = false;
        float since = 0f, top = float.MinValue;
        Stepped(n, 1f, z => z < 1f ? 0f : -3f, t => since > 0.05f && since < 0.07f, (t, s) =>
        {
            left |= s.inAir;
            if (left) since += Dt;
            top = Mathf.Max(top, s.at.y);
        });
        Assert.That(top > 0.5f, Is.EqualTo(counts), $"it rose to {top}");
    }

    [TestCase(0f, false)]
    [TestCase(0.12f, true)]
    public void A_jump_asked_just_before_landing_counts_where_it_may_be_early(float early, bool counts)
    {
        var n = new BodyNumbers { jumpEarlyBy = early };
        int jumps = 0;
        bool was = false;
        Stepped(n, 1.5f, z => 0f, t => t == 0f || t > 0.82f && t < 0.835f, (t, s) =>
        {
            if (s.inAir && !was) jumps++;
            was = s.inAir;
        });
        Assert.That(jumps, Is.EqualTo(counts ? 2 : 1));
    }

    [Test]
    public void One_jump_past_an_edge_is_one_jump()
    {
        var n = new BodyNumbers { jumpLateBy = 0.2f, jumpEarlyBy = 0.2f };
        float top = float.MinValue;
        Stepped(n, 0.5f, z => 0f, t => true, (t, s) => top = Mathf.Max(top, s.at.y));
        Assert.That(top, Is.LessThan(1f));
    }

    [TestCase(0f, 0.01f)]
    [TestCase(0.2f, 0.001f)]
    public void Feet_keep_to_a_slope_going_down(float keeps, float off)
    {
        var n = new BodyNumbers { keepsToGround = keeps };
        float most = 0f;
        Stepped(n, 3f, z => -0.6f * z, t => false, (t, s) => most = Mathf.Max(most, s.at.y + 0.6f * s.at.z));
        Assert.That(most, keeps > 0f ? Is.LessThan(off) : Is.GreaterThan(off));
    }

    [Test]
    public void A_pace_takes_its_time_to_come_and_to_go()
    {
        var n = new BodyNumbers { startsIn = 0.3f, stopsIn = 0.2f, turnsRoundIn = 0.25f };
        var pace = Vector3.zero;
        var wanted = Vector3.forward * (n.walkPace * n.runTimesAsFast);
        float t = 0f;
        for (; (pace - wanted).magnitude > 1e-3f && t < 1f; t += Dt) pace = OwnWalk.Quickened(n, pace, wanted, Dt);
        Assert.That(t, Is.EqualTo(0.3f).Within(0.03f));
        for (t = 0f; pace.magnitude > 1e-3f && t < 1f; t += Dt) pace = OwnWalk.Quickened(n, pace, Vector3.zero, Dt);
        Assert.That(t, Is.EqualTo(0.2f).Within(0.03f));
    }
}
