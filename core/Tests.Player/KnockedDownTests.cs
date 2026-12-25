using NUnit.Framework;
using UnityEngine;

// Knocked down, helped up (D24, B296): a hard enough blow puts a sailor down, lying, hands holding nothing and taking nothing until up; a crewmate's hand on them for about 2 s helps them up, alone they come to after about 8 s, their eyes clearing and a hand lifted, and down in the water they wash up.
public class KnockedDownTests
{
    const float Dt = 1f / 60f;

    static SailorIntent Everything() => new SailorIntent { move = Vector2.one, look = new Vector2(3f, 1f), left = true, right = true, upLeft = true, upRight = true, jump = true, rest = true, runHeld = true, take = new Grip() };

    static float Until(KnockedDown k, System.Func<float, bool> handOn, out KnockEnd how, float most = 120f)
    {
        float t = 0f;
        how = KnockEnd.None;
        while (t < most)
        {
            how = k.Step(Dt, handOn(t), false);
            t += Dt;
            if (how != KnockEnd.Down) break;
            var held = k.Gate(Everything());
            Assert.IsFalse(held.left || held.right || held.upLeft || held.upRight || held.take.HasValue, $"at {t:0.00} s the hands hold nothing");
            Assert.IsFalse(held.jump || held.move != Vector2.zero, "lying, no walking and no jump");
            Assert.AreEqual(new Vector2(3f, 1f), held.look, "the eyes still look");
            Assert.AreEqual(Rest.Pose.Lying, k.Pose(Rest.Pose.Up));
        }
        return t;
    }

    [Test]
    public void AHardBlowKnocksDownAndTheHandsHoldNothingUntilUp()
    {
        var k = new KnockedDown();
        Assert.IsFalse(k.Blow(KnockedDown.KnocksAt - 0.5f), "a knock under the mark: still up");
        Assert.IsFalse(k.Down);
        Assert.IsTrue(k.Blow(KnockedDown.KnocksAt + 1f), "down: the hands let go");
        Assert.IsFalse(k.Blow(KnockedDown.KnocksAt + 3f), "down already: nothing more to let go");
        Until(k, _ => false, out var how);
        Assert.AreEqual(KnockEnd.CameTo, how);
        var up = k.Gate(Everything());
        Assert.IsTrue(up.left && up.right && up.take.HasValue && up.jump, "up: the hands are theirs again");
        Assert.AreEqual(Rest.Pose.Sitting, k.Pose(Rest.Pose.Sitting));
    }

    [Test]
    public void HelpedUpInAbout2SAloneUpInAbout8()
    {
        var helped = new KnockedDown();
        helped.Knock();
        Until(helped, t => t >= 4f, out var how);
        Assert.AreEqual(KnockEnd.HelpedUp, how);
        Assert.AreEqual(4f + KnockedDown.HelpTakes, helped.DownFor, 2 * Dt, "a hand on them from 4 s: up 2 s later");

        var letGo = new KnockedDown();
        letGo.Knock();
        float upAt = Until(letGo, t => t < 1.5f || t >= 5f, out how);
        Assert.AreEqual(KnockEnd.HelpedUp, how);
        Assert.AreEqual(5f + KnockedDown.HelpTakes, upAt, 2 * Dt, "a hand taken away starts the help again");

        var alone = new KnockedDown();
        alone.Knock();
        float cameTo = Until(alone, _ => false, out how);
        Assert.AreEqual(KnockEnd.CameTo, how);
        Assert.AreEqual(KnockedDown.ComesToAfter, cameTo, 2 * Dt);
        Assert.That(cameTo, Is.InRange(7f, 9f));
        TestContext.Out?.WriteLine($"helped up {KnockedDown.HelpTakes} s after a crewmate's hand is on them; alone, up at {cameTo:0.00} s");
    }

    [Test]
    public void DownInTheWaterTheyWashUp()
    {
        var k = new KnockedDown();
        k.Knock();
        Assert.AreEqual(KnockEnd.Down, k.Step(1f, false, false));
        Assert.AreEqual(KnockEnd.WashedUp, k.Step(Dt, true, true), "overboard and down: washed up ashore, as when a boat is lost");
        Assert.IsFalse(k.Down);
        Assert.AreEqual(KnockEnd.None, k.Step(Dt, false, true), "up, the water is only water");
    }
    [Test]
    public void KnockedDownWadingTheBodyLiesWhereTheRestWouldStandItUp()
    {
        var k = new KnockedDown();
        Assert.IsTrue(k.Blow(KnockedDown.KnocksAt + 1f));
        Assert.AreEqual(Rest.Pose.Up, Rest.Next(Rest.Pose.Lying, false, false, false, false, true, true), "wading too deep to rest, the rest alone stands one up");
        Assert.AreEqual(Rest.Pose.Lying, k.Next(Rest.Pose.Lying, false, false, false, false, true, true), "knocked down it lies however deep the wading");
        Assert.AreEqual(Rest.Pose.Lying, k.Next(Rest.Pose.Up, true, true, true, true, true, false), "nothing stands it up while down");
        Until(k, _ => false, out _);
        Assert.AreEqual(Rest.Pose.Up, k.Next(Rest.Pose.Lying, false, false, false, false, true, true), "come to, the rest has it again");
    }

    [TestCase(KnockedDown.ComesToAfter)]
    [TestCase(StormOnFoot.DownFor)]
    public void ComingToIsSeen(float seconds)
    {
        var k = new KnockedDown();
        Assert.AreEqual(0f, k.EyesShut);
        k.Knock(seconds);
        float most = 0f, before = 0f, steepest = 0f, stirred = 0f;
        int opened = 0;
        bool opening = false;
        while (k.Step(Dt, false, false) == KnockEnd.Down)
        {
            float shut = k.EyesShut;
            most = Mathf.Max(most, shut);
            if (k.DownFor > KnockedDown.ShutIn + Dt) steepest = Mathf.Max(steepest, Mathf.Abs(shut - before));
            if (shut < before - 1e-4f && !opening) opened++;
            if (Mathf.Abs(shut - before) > 1e-4f) opening = shut < before;
            before = shut;
            if (k.Arms.Any) stirred += Dt;
        }
        Assert.That(most, Is.InRange(0.85f, 0.95f), "all but dark at the blow, never a black screen");
        Assert.AreEqual(2, opened, "the eyes open, fall shut, and clear");
        Assert.AreEqual(0f, before, 1e-3f, "clear before one stands");
        Assert.Less(steepest, 0.05f, "no jump in the light");
        Assert.That(stirred, Is.InRange(seconds * 0.3f, KnockedDown.HandStirsFor + 0.1f), "a hand is lifted before one is up");
        Assert.IsFalse(k.Arms.Any);
        Assert.AreEqual(0f, k.EyesShut);
    }

    [Test]
    public void NoThrowOfOnesOwnMagicOrTheSeaKeepsOneDownPastTenSeconds()
    {
        foreach (float seconds in new[] { KnockedDown.ComesToAfter, Shocked.DownFor, IcebergsPlan.ThrownFor, StormOnFoot.DownFor })
            Assert.That(seconds, Is.InRange(2f, 10f));
        Assert.Less(KnockedDown.HelpTakes, IcebergsPlan.ThrownFor, "a friend is quicker");
    }
}
