// The player on foot and the people of a village (SolidFolk): from any side and at any pace no step ends in anybody, a step past somebody slides round them, one away is left as it was, and with nobody there it is the same to the bit; an arm's length is kept from a face where there is room, and in a narrow way nobody stops the player for half a second.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class SolidFolkTests
{
    [TearDown]
    public void Left() => SolidFolk.Forget();

    [Test]
    public void NoWalkEndsInAnybodyAndMostGetPast([Values(1.4f, 3f, 6f)] float pace)
    {
        int past = 0, all = 0;
        for (int k = 0; k < 200; k++)
        {
            SolidFolk.Forget();
            var body = new Vector3(0f, 1f, 0f);
            SolidFolk.Stand(this, new List<Vector3> { body });
            float aim = Mathf.Lerp(-0.6f, 0.6f, k / 199f);
            var at = new Vector3(aim, 1f, -3f);
            var step = new Vector3(0f, 0f, pace / 30f);
            for (int n = 0; n < 6f / pace * 30f * 1.5f; n++)
            {
                at += SolidFolk.Step(at, step);
                Assert.GreaterOrEqual(new Vector2(at.x, at.z).magnitude, SolidFolk.Round - 0.02f, $"aimed {aim:0.00} beside them");
            }
            all++;
            if (at.z > 0.5f) past++;
        }
        Assert.AreEqual(all, past, "they slide round and go on");
    }

    [Test]
    public void AnArmsLengthIsKeptFromAFaceWithRoomAndGivenUpWithNone()
    {
        const float dt = 1f / 30f;
        Vector3 body = new(0f, 0f, 0f), face = new(0f, 1.6f, -0.06f), step = new(0f, 0f, 1.4f * dt), at = new(0.02f, 0f, -3f);
        float least = 9f;
        for (int n = 0; n < 200; n++)
        {
            SolidFolk.Stand(this, new List<Vector3> { body }, new List<FaceNear> { new() { at = face, size = 1f } });
            at += SolidFolk.Step(at, step, dt);
            least = Mathf.Min(least, (at + Vector3.up * 1.6f - face).magnitude);
        }
        Assert.GreaterOrEqual(least, SolidFolk.Arm);
        Assert.Greater(at.z, 1f, "they slid round and went on");
        SolidFolk.Forget();
        at = new Vector3(0.02f, 0f, -2f);
        float still = 0f, longest = 0f;
        for (int n = 0; n < 200; n++)
        {
            SolidFolk.Stand(this, new List<Vector3> { body }, new List<FaceNear> { new() { at = face, size = 1f } });
            var by = SolidFolk.Step(at, step, dt, 1.6f, _ => true);
            var to = at + by;
            if (Mathf.Abs(to.x) > 0.3f) to.x = at.x;
            still = (to - at).magnitude < 0.3f * step.magnitude ? still + dt : 0f;
            longest = Mathf.Max(longest, still);
            at = to;
        }
        Assert.Less(longest, 0.5f, "nobody stops the player in a narrow way");
        Assert.Greater(at.z, 1f);
    }

    [Test]
    public void AHeadIsLeftOutOnlyWhileTheEyeIsInIt()
    {
        Assert.IsTrue(SolidFolk.InTheHead(Vector3.zero, Vector3.right * 0.34f, false));
        Assert.IsFalse(SolidFolk.InTheHead(Vector3.zero, Vector3.right * 0.37f, false));
        Assert.IsTrue(SolidFolk.InTheHead(Vector3.zero, Vector3.right * 0.37f, true), "it does not flicker at the edge");
        Assert.IsFalse(SolidFolk.InTheHead(Vector3.zero, Vector3.right * 0.4f, true));
    }

    [Test]
    public void AFaceFarBelowTheEyeAsksForLess()
    {
        Assert.Greater(SolidFolk.FaceKept(0f, 0f), SolidFolk.FaceKept(-0.5f, 0f));
        Assert.Less(SolidFolk.FaceKept(-0.8f, 0f), 0.2f);
        Assert.AreEqual(0f, SolidFolk.FaceKept(0f, 2f), 1e-6f);
    }

    [Test]
    public void AStepAwayOrWithNobodyThereIsLeftAsItWas()
    {
        var step = new Vector3(0.05f, 0.01f, 0.02f);
        Assert.AreEqual(step, SolidFolk.Step(Vector3.zero, step));
        SolidFolk.Stand(this, new List<Vector3> { new(-0.2f, 0f, 0f), new(8f, 0f, 0f), new(0.3f, 4f, 0f) });
        Assert.AreEqual(step, SolidFolk.Step(Vector3.zero, step), "away from one too near, one far, one on another floor");
    }
}
