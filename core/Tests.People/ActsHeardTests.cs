// The mallet heard as it lands (ActsHeard), held to the move it is drawn by: the hand that has it is falling fast just before the blow and no lower a moment after; one blow a second whatever the frames, and none from an act with no mallet.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ActsHeardTests
{
    static readonly PersonAct Hammering = PersonActs.Of("hammering");

    [Test]
    public void TheBlowIsWhereTheHandComesDown([Values("man", "woman", "boatwright")] string build)
    {
        var acting = new PersonActing(PeopleFiles.Moves);
        var pose = new PersonPose(PeopleFiles.Frames[build]);
        float Hand(float t)
        {
            acting.Lay(pose, Hammering, t, 0.42f);
            return pose.at[PersonBones.Hand(1)].y;
        }
        for (int n = 0; n < 3; n++)
        {
            float lands = n * ActsHeard.Every + ActsHeard.Falls;
            Assert.Greater(Hand(lands - 0.15f) - Hand(lands), 0.15f, "it comes down");
            Assert.Less(Mathf.Abs(Hand(lands + 0.1f) - Hand(lands)), 0.05f, "and stops");
        }
    }

    [Test]
    public void OneBlowASecondWhateverTheFrames()
    {
        foreach (float step in new[] { 1f / 60f, 0.11f, 0.3f })
        {
            int n = 0;
            for (int k = 0; k * step < 30f; k++)
                if (ActsHeard.Strikes(Hammering, k * step, (k + 1) * step, out _)) n++;
            Assert.AreEqual(30, n, 1);
        }
        Assert.IsFalse(ActsHeard.Strikes(PersonActs.Of("listening, standing"), 0f, 0.4f, out _));
        Assert.IsFalse(ActsHeard.Strikes(Hammering, float.MaxValue, 0.8f, out _), "nobody strikes as they are first seen");
    }

    [Test]
    public void NoTwoBlowsAlike()
    {
        var blows = Enumerable.Range(0, 20).Select(n => ActsHeard.Blow(5, 3, n, Vector3.zero, Quaternion.identity)).ToList();
        Assert.AreEqual(20, blows.Select(b => (b.pitch, b.loud)).Distinct().Count());
    }
}
