// A move laid over the pose the game already gives a body: the game's own hands, feet and hips stay the game's, a free body gives itself to the move whole, and nothing jumps as one gives way to the other.
using NUnit.Framework;
using UnityEngine;

public class PersonLayingTests
{
    const float Dt = 1f / 60f;

    static PersonLaying Of(string body, int seed = 3) => new(PeopleFiles.Frames[body], PeopleFiles.Moves, seed);

    static MoveNow Base(string move, float t)
    {
        var now = new MoveNow();
        PeopleFiles.Moves[move].At(t, now);
        return now;
    }

    [TestCase("man")]
    [TestCase("woman")]
    [TestCase("old-woman")]
    public void AHandThatHoldsAndTheFeetOfASittingBodyStayWhereTheGamePutThem(string body)
    {
        var p = Of(body);
        var game = new PersonPose(p.Pose.frame);
        var known = new BodyKnown { leftFree = false };
        for (int i = 0; i < 400; i++)
        {
            var b = Base("Haul", i * Dt);
            game.FromWhole(b.whole, b.hips * p.Pose.frame.hip);
            known.Is(BodyTell.GreatWave, i > 60 && i < 260 ? 1f : 0f, new Vector3(4f, 2f, 5f));
            p.Lay(b.whole, b.hips * p.Pose.frame.hip, known, false, Vector2.zero, 0f, Dt);
            Assert.Less((p.Pose.at[PersonBones.Hand(0)] - game.at[PersonBones.Hand(0)]).magnitude, 0.012f, "the hand that holds, at step " + i);
            Assert.Less(PersonTurns.Between(p.Pose.whole[PersonBones.Hand(0)], game.whole[PersonBones.Hand(0)]), 0.01f, "and how it is turned");
            for (int s = 0; s < 2; s++) Assert.Less((p.Pose.at[PersonBones.Foot(s)] - game.at[PersonBones.Foot(s)]).magnitude, 1e-3f, "a foot, at step " + i);
        }
        Assert.Greater(Vector3.Distance(p.Pose.at[PersonBones.Hips], Vector3.zero), 0.3f);
    }

    [Test]
    public void AFreeStandingBodyGivesItselfToTheMoveWholeAndNothingJumps()
    {
        var p = Of("man");
        var known = new BodyKnown();
        var still = Base("Stand", 0f);
        var was = new Vector3[PersonBones.Count];
        float most = 0f;
        for (int i = 0; i < 600; i++)
        {
            known.Is(BodyTell.GreatWave, i > 60 && i < 360 ? 1f : 0f);
            p.Lay(still.whole, still.hips * p.Pose.frame.hip, known, true, Vector2.zero, 0f, Dt);
            for (int b = 0; b < PersonBones.Count; b++)
            {
                if (i > 0) most = Mathf.Max(most, (p.Pose.at[b] - was[b]).magnitude);
                was[b] = p.Pose.at[b];
            }
            if (i != 300) continue;
            Assert.AreEqual("Brace", p.Playing);
            var brace = Base("Brace", 0f);
            Assert.Less(p.Pose.hips.y, still.hips.y * p.Pose.frame.hip - 0.05f, "the hips are down in it");
            Assert.Less(PersonTurns.Between(brace.whole[PersonBones.Thigh(0)], p.Pose.whole[PersonBones.Thigh(0)]) * Mathf.Rad2Deg, 12f);
        }
        TestContext.Out?.WriteLine($"the most any joint goes in one frame: {most * 100f:0.0} cm");
        Assert.Less(most, 0.06f, "no joint faster than 3.6 m/s");
        Assert.IsNull(p.Playing);
    }

    [Test]
    public void TheHeadAndEyesTurnToWhatIsToBeSeen()
    {
        var p = Of("woman");
        var known = new BodyKnown();
        var still = Base("Stand", 0f);
        for (int i = 0; i < 180; i++)
        {
            known.Is(BodyTell.SomeoneSpeaks, 1f, p.Pose.frame.EyeAt + new Vector3(-2f, 0f, 2f));
            p.Lay(still.whole, still.hips * p.Pose.frame.hip, known, true, Vector2.zero, 0f, Dt);
        }
        var faces = p.Pose.whole[PersonBones.Head] * Vector3.forward;
        Assert.Less(faces.x, -0.3f, "the head is turned to the left, where it is");
        Assert.Greater(p.Face[(int)FaceShape.LookLeft], 0.2f, "and the eyes the rest of the way");
        Assert.AreEqual(0f, p.Face[(int)FaceShape.LookRight]);
    }
}
