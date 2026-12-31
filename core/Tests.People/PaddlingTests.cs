// The paddling move (PaddleStroke, PaddlingHands), on every grown build: the blade is in the water while it is drawn back and out of it on the way forward, beside the hull and never through it, both hands are on the paddle at every moment and as they pass each other when it changes sides, the same on the left as on the right, with no jump; the boat gathers way while the blade is in, rolls to its side and turns from it, and comes out even; and nobody's moves are baked for it who does not paddle.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PaddlingTests
{
    static readonly string[] grown = { "man", "woman", "fisher", "cook", "weaver", "grower", "old-man", "old-woman", "boatwright", "healer", "grower-south" };

    static IEnumerable<(string build, float t, PersonPose pose, PaddleStroke.Now now)> Strokes(string act = PaddlingHands.Paddling, float step = 0.05f)
    {
        var acting = new PersonActing(PeopleFiles.Moves);
        foreach (string b in grown)
        {
            var pose = new PersonPose(PeopleFiles.Frames[b]);
            for (float t = 0f; t < PaddleStroke.Loop; t += step)
                yield return (b, t, acting.Lay(pose, PersonActs.Of(act), t, PaddleStroke.Seat), PaddleStroke.At(t));
        }
    }

    [Test]
    public void TheBladeIsInTheWaterWhileItIsDrawnAndNeverThroughTheHull()
    {
        for (float t = 0f; t < PaddleStroke.Loop; t += 0.01f)
        {
            var now = PaddleStroke.At(t);
            float beat = Mathf.Repeat(t / PaddleStroke.Seconds, PaddleStroke.ASide + 1), u = beat - Mathf.Floor(beat);
            bool passes = beat is > PaddleStroke.ASide - 0.3f and < PaddleStroke.ASide + 0.6f;
            if (passes || beat < PaddleStroke.ASide - 0.5f && u is > 0.54f and < 0.86f) Assert.IsFalse(now.InTheWater, $"{t:0.00}");
            if (beat < PaddleStroke.ASide && u is > 0.03f and < 0.4f) Assert.IsTrue(now.InTheWater, $"{t:0.00}");
            if (beat < PaddleStroke.ASide && u < 0.4f) Assert.Less(PaddleStroke.At(t + 0.02f).Tip.z, now.Tip.z, "drawn back");
            for (float on = 0f; on <= PaddleStroke.Long; on += 0.02f)
                if (now.On(on) is var p && p.y < PaddleStroke.Seat + 0.02f) Assert.Greater(Mathf.Abs(p.x), PaddleStroke.Gunwale, $"{t:0.00} s, {on:0.00} m along");
            var next = PaddleStroke.At(t + 0.01f);
            Assert.Less((next.Tip - now.Tip).magnitude + (next.grip - now.grip).magnitude, 0.09f, $"no jump at {t:0.00}");
            var other = PaddleStroke.At(t + PaddleStroke.Loop * 0.5f);
            Assert.Less((new Vector3(-other.Tip.x, other.Tip.y, other.Tip.z) - now.Tip).magnitude, 1e-3f, "the same on the other side");
        }
        Assert.Greater(PaddleStroke.At(0.3f).Tip.x, 0.4f);
        Assert.Less(PaddleStroke.At(0.3f + PaddleStroke.Loop * 0.5f).Tip.x, -0.4f);
    }

    [Test]
    public void BothHandsAreOnThePaddle()
    {
        var off = new List<string>();
        foreach (var (build, t, pose, now) in Strokes())
            for (int s = 0; s < 2; s++)
            {
                var hand = pose.BarAt(s, 0.017f * pose.frame.share);
                float along = Mathf.Clamp(Vector3.Dot(hand - now.grip * pose.frame.share, now.way), 0f, PaddleStroke.Long), from = (now.grip * pose.frame.share + now.way * along - hand).magnitude;
                if (from > (now.change is > 0.02f and < 0.98f ? 0.1f : 0.015f)) off.Add($"{build} {t:0.00} s, the {(s == 0 ? "left" : "right")} hand {from * 100f:0} cm off");
            }
        Assert.IsEmpty(off, off.Count + ": " + string.Join("\n", off.Take(30)));
    }

    [Test]
    public void ThePaddleGoesOverTheKneesAndTheHead()
    {
        foreach (var (build, t, pose, now) in Strokes())
        {
            int over = 1 - now.right;
            if (now.change == 0f) Assert.Greater(pose.at[PersonBones.LowerArm(over)].z, pose.at[PersonBones.Neck].z - 0.02f, $"{build} {t:0.00} s, the arm over the chest goes before it");
            foreach (int s in new[] { 0, 1 })
            {
                var knee = pose.at[PersonBones.Shin(s)];
                float on = Mathf.Clamp(Vector3.Dot(knee - now.grip, now.way), 0f, PaddleStroke.Long);
                Assert.Greater((now.On(on) - knee).magnitude, 0.09f, $"{build} {t:0.00} s, a knee");
            }
            Assert.Greater((now.grip * pose.frame.share - pose.at[PersonBones.Head]).magnitude, 0.15f, $"{build} {t:0.00} s, the face");
        }
    }

    [Test]
    public void HisLightsPoleIsInTheHand()
    {
        foreach (var (build, t, pose, _) in Strokes(PaddlingHands.LightUp, 1f)) Assert.Less((pose.BarAt(1, 0.017f * pose.frame.share) - PaddlingHands.PoleHeldAt).magnitude, 0.015f, $"{build} {t:0.0}");
    }

    [Test]
    public void TheBoatAnswersTheStroke()
    {
        const float Pace = 1.3f;
        float Runs(float t) => (PaddleStroke.Answers(t + 0.01f, Pace).ahead - PaddleStroke.Answers(t, Pace).ahead) / 0.01f;
        Assert.Greater(Runs(0.35f), 0.4f, "she gathers way");
        Assert.Less(Runs(1.1f), -0.4f, "and loses it");
        for (float t = 0f; t < PaddleStroke.Loop; t += 0.02f)
        {
            PaddleStroke.Answer now = PaddleStroke.Answers(t, Pace), next = PaddleStroke.Answers(t + 0.02f, Pace);
            Assert.Greater(Pace + Runs(t), 0.3f, "never backwards");
            Assert.That(now.ahead, Is.InRange(-1e-4f, 0.35f));
            Assert.Less(Mathf.Abs(next.roll - now.roll) + Mathf.Abs(next.yaw - now.yaw) + Mathf.Abs(next.pitch - now.pitch), 0.45f, $"{t:0.00}");
            if (PaddleStroke.At(t).InTheWater && Mathf.Repeat(t, 1.5f) is > 0.1f and < 0.5f) Assert.AreEqual(-Mathf.Sign(PaddleStroke.At(t).Tip.x), Mathf.Sign(now.roll));
        }
        Assert.AreEqual(0f, PaddleStroke.Answers(PaddleStroke.Loop - 1e-4f, Pace).ahead, 1e-3f);
        int dips = Enumerable.Range(0, 1200).Count(k => PaddleStroke.Dips(k * 0.01f + 0.005f, k * 0.01f + 0.015f)), back = Enumerable.Range(0, 1200).Count(k => PaddleStroke.Dips(-k * 0.01f - 0.005f, -k * 0.01f - 0.015f));
        Assert.AreEqual((6, 6), (dips, back));
    }

    [Test]
    public void NobodysMovesAreBakedForIt() => Assert.IsFalse(PersonActs.All.Any(a => PaddlingHands.Lays(a.hands)));

    [Test]
    public void ThePaddleIsAPaddle()
    {
        var made = PersonThings.Of(PersonThing.CanoePaddle);
        Assert.That(made.points.Max(p => p.z), Is.EqualTo(PaddleStroke.Long).Within(0.02f));
        Assert.That(made.points.Max(p => p.x) * 2f, Is.EqualTo(PaddleStroke.BladeWide).Within(0.02f));
        Assert.Less(made.Triangles, 120);
        for (int k = 0; k < made.points.Count; k += 3) Assert.Greater(Vector3.Cross(made.points[k + 1] - made.points[k], made.points[k + 2] - made.points[k]).magnitude, 1e-9f);
    }
}
