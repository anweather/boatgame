// The marks a crew plants (#1782): a pole planted stands upright with its foot in the ground and its red top over a head, a lamp hangs on it within a hand's reach and not on one that lies, the red top is made out from beyond any home reef in clear air and less far in thick, and at home a pair has its place behind the gap in the reef.
using NUnit.Framework;
using UnityEngine;

public class LeadingMarksTests
{
    [TestCase(0f)]
    [TestCase(130f)]
    public void APlantedPoleStands(float yaw)
    {
        var turn = LeadingMarks.Upright(yaw);
        Assert.IsTrue(LeadingMarks.StandsUp(turn));
        float foot = LeadingMarks.PoleOver - LeadingMarks.PoleLong * 0.5f;
        Assert.AreEqual(-LeadingMarks.PoleSunk, foot, 1e-4f);
        Assert.Greater(LeadingMarks.PoleOver + LeadingMarks.PoleLong * 0.5f - LeadingMarks.HeadHigh, 2.2f, "the red top clears a head");
    }

    [Test]
    public void ALampHangsWithinReachOnOneThatStands()
    {
        var middle = new Vector3(5f, 2f + LeadingMarks.PoleOver, 9f);
        var hook = LeadingMarks.HookAt(middle, LeadingMarks.Upright(40f));
        Assert.AreEqual(2f + LeadingMarks.HookOver, hook.y, 1e-3f);
        Assert.IsTrue(LeadingMarks.HangsOn(hook + Vector3.down * LidLampShape.RingAt, middle, LeadingMarks.Upright(40f)));
        Assert.IsFalse(LeadingMarks.HangsOn(hook, middle, Quaternion.identity), "nothing hangs on a pole that lies");
        Assert.IsFalse(LeadingMarks.HangsOn(hook + Vector3.right * 3f, middle, LeadingMarks.Upright(40f)));
    }

    [Test]
    public void TheRedTopIsMadeOutFromBeyondTheReefAndLessFarInThickAir()
    {
        float clear = LeadingMarks.MadeOut(LeadingMarks.HeadWide, new Air { reach = Air.ReachIn(0.3f) }), thick = LeadingMarks.MadeOut(LeadingMarks.HeadWide, new Air { reach = 250f });
        Assert.Greater(clear, 700f);
        Assert.LessOrEqual(clear, LeadingMarks.DrawnPole);
        Assert.Less(thick, clear * 0.7f);
        Assert.Greater(LeadingMarks.DrawnStone, LeadingMarks.MadeOut(LeadingMarks.StoneWide, new Air { reach = Air.ReachIn(0.3f) }));
    }

    [TestCase(1)]
    [TestCase(4)]
    public void AtHomeAPairStandsBehindTheGap(int seed)
    {
        var home = IslandPlan.Home(seed);
        var place = LeadingMarks.AtHome(home);
        Assert.IsNotNull(place);
        var gap = home.Grown.gap;
        Assert.Less(Mathf.Abs(place.line.Aside(gap)), 0.5f);
        Assert.IsTrue(place.line.InLine(gap));
        for (float t = 0f; t < 200f; t += 2f)
        {
            var at = gap + place.line.Seaward * (t - 60f);
            if ((at - place.line.near).magnitude > 25f) Assert.Less(home.Height(at), -LeadingPlace.Deep * 0.8f, $"{t:0} m along");
        }
        var elsewhere = LeadingMarks.AtHome(home, new[] { (place.line.far, 4f) });
        Assert.IsTrue(elsewhere == null || (elsewhere.line.far - place.line.far).magnitude > 6f, "no mark in a house");
        var (stone, butt, head) = LeadingMarks.SparesBy(place.line, home.Height);
        foreach (var at in new[] { place.line.near, place.line.far, stone, butt, head }) Assert.Greater(home.Height(at), 0.3f);
        Assert.Greater(Mathf.Abs(place.line.Aside(stone)), 5f, "the pair that lies does not muddle the line of the one that stands");
    }
}
