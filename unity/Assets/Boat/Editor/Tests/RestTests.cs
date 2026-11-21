using NUnit.Framework;
using UnityEngine;

// Resting (B120) without Play mode: seated in a canoe you hold on to 50 degrees of heel, on a raft to 30 (B201); the rest key crouches moving and sits still, again lies back and sits up; walking, running, the water and the air stand you up; an edge is found where the ground drops away ahead, and not across a step up or a gentle slope; the eyes come down and the crew's middle with them.
public class RestTests
{
    static Rest.Pose Press(Rest.Pose now, bool walking = false, bool canLie = true) => Rest.Next(now, true, walking, false, true, true, canLie);

    static bool HeldRolledSlowlyTo(BoatDesign d, float heel)
    {
        for (float a = 0f; a <= heel + 1e-3f; a += 0.5f)
        {
            var down = Quaternion.Euler(0f, 0f, -a) * Vector3.down;
            if (!Rest.HoldsOn(d, down)) return false;
        }
        return true;
    }

    [Test]
    public void SeatedInTheCanoeRolledSlowlyTo45DegreesYouHoldOnAndTo55YouDoNot()
    {
        Assert.IsTrue(HeldRolledSlowlyTo(BoatDesign.Canoe, 45f));
        Assert.IsFalse(HeldRolledSlowlyTo(BoatDesign.Canoe, 55f));
        Assert.IsTrue(HeldRolledSlowlyTo(BoatDesign.Raft, 25f));
        Assert.IsFalse(HeldRolledSlowlyTo(BoatDesign.Raft, 35f));
    }

    [Test]
    public void TheKeyCrouchesMovingAndSitsStill()
    {
        Assert.AreEqual(Rest.Pose.Crouched, Press(Rest.Pose.Up, walking: true));
        Assert.AreEqual(Rest.Pose.Sitting, Press(Rest.Pose.Up));
        Assert.AreEqual(Rest.Pose.Sitting, Press(Rest.Pose.Crouched));
        Assert.AreEqual(Rest.Pose.Up, Press(Rest.Pose.Crouched, walking: true));
    }

    [Test]
    public void AgainLiesBackAndSitsUp()
    {
        Assert.AreEqual(Rest.Pose.Lying, Press(Rest.Pose.Sitting));
        Assert.AreEqual(Rest.Pose.Sitting, Press(Rest.Pose.Lying));
        Assert.AreEqual(Rest.Pose.Sitting, Press(Rest.Pose.Sitting, canLie: false));
    }

    [Test]
    public void MovingTheWaterAndTheAirStandYouUp()
    {
        Assert.AreEqual(Rest.Pose.Up, Rest.Next(Rest.Pose.Sitting, false, true, false, true, true, true));
        Assert.AreEqual(Rest.Pose.Up, Rest.Next(Rest.Pose.Lying, false, true, false, true, true, true));
        Assert.AreEqual(Rest.Pose.Up, Rest.Next(Rest.Pose.Crouched, false, true, true, true, true, true));
        Assert.AreEqual(Rest.Pose.Up, Rest.Next(Rest.Pose.Sitting, false, false, false, false, true, true));
        Assert.AreEqual(Rest.Pose.Up, Rest.Next(Rest.Pose.Up, true, false, false, false, true, true));
        Assert.AreEqual(Rest.Pose.Crouched, Rest.Next(Rest.Pose.Crouched, false, true, false, true, true, true));
        Assert.AreEqual(Rest.Pose.Sitting, Rest.Next(Rest.Pose.Sitting, false, false, false, true, true, true));
    }

    [Test]
    public void CarryingInBothHandsCrouchesButDoesNotSit()
    {
        Assert.AreEqual(Rest.Pose.Crouched, Rest.Next(Rest.Pose.Up, true, false, false, true, false, true));
        Assert.AreEqual(Rest.Pose.Up, Rest.Next(Rest.Pose.Crouched, true, false, false, true, false, true));
    }

    [Test]
    public void AnEdgeIsWhereTheGroundDropsAwayAhead()
    {
        Assert.IsTrue(Rest.EdgeAt(1f, d => d < 0.52f ? 1f : -0.2f, out float seat));
        Assert.AreEqual(0.55f - Rest.EdgeIn, seat, 1e-3f);
        Assert.IsFalse(Rest.EdgeAt(1f, d => 1f - d * 0.3f, out _));
        Assert.IsFalse(Rest.EdgeAt(1f, d => d < 0.3f ? 1f : 1.5f, out _));
        Assert.IsFalse(Rest.EdgeAt(1f, d => d < 0.3f ? 1f : 0.8f, out _));
        Assert.IsFalse(Rest.EdgeAt(1f, d => d < 0.9f ? 1f : 0f, out _));
    }

    [Test]
    public void TheEyesAndTheCrewsMiddleComeDown()
    {
        Assert.AreEqual(1.6f, Rest.Eyes(Rest.Pose.Up, false, 1.6f));
        Assert.Greater(1.6f, Rest.Eyes(Rest.Pose.Crouched, false, 1.6f));
        Assert.Greater(1.0f, Rest.Eyes(Rest.Pose.Crouched, true, 1.0f));
        Assert.Greater(Rest.Eyes(Rest.Pose.Crouched, true, 1f), Rest.Eyes(Rest.Pose.Sitting, true, 1f));
        Assert.Greater(Rest.Eyes(Rest.Pose.Sitting, false, 1.6f), Rest.Eyes(Rest.Pose.Lying, false, 1.6f));
        Assert.Greater(Rest.High(Rest.Pose.Up), Rest.High(Rest.Pose.Sitting));
        Assert.Greater(Rest.High(Rest.Pose.Sitting), Rest.High(Rest.Pose.Lying));
        Assert.AreEqual(0.5f, Rest.Pace(Rest.Pose.Crouched));
        Assert.AreEqual(1f, Rest.Pace(Rest.Pose.Up));
        var lying = Rest.EyesOver(Rest.Pose.Lying, false, 1.6f, 90f);
        Assert.AreEqual(-Rest.LieBack, lying.x, 1e-4f);
        Assert.AreEqual(Rest.LieEyes, lying.y, 1e-4f);
    }

    [Test]
    public void ThePoseAndTheEdgeGoOverTheNetAsOneNumber()
    {
        foreach (Rest.Pose p in System.Enum.GetValues(typeof(Rest.Pose)))
            foreach (bool edge in new[] { false, true })
            {
                int code = Rest.Code(p, edge);
                Assert.AreEqual(p, Rest.PoseOf(code));
                Assert.AreEqual(edge, Rest.EdgeOf(code));
            }
    }

    [Test]
    public void SittingOnAnEdgeTheViewTurnsOnlySoFar()
    {
        Assert.AreEqual(10f + Rest.Turns, Rest.Facing(10f + 170f, 10f), 1e-3f);
        Assert.AreEqual(40f, Rest.Facing(40f, 10f), 1e-3f);
    }

    [Test]
    public void SeatedTheEyesFollowTheDeckAMomentBehindAndNeverFarFromIt()
    {
        float eyes = 0f;
        eyes = Rest.Steady(eyes, 0.02f, 1f / 60f);
        Assert.That(eyes, Is.GreaterThan(0f).And.LessThan(0.02f));
        eyes = Rest.Steady(eyes, 1f, 1f / 60f);
        Assert.AreEqual(1f - Rest.SteadyGive, eyes, 1e-5f);
        for (int i = 0; i < 120; i++) eyes = Rest.Steady(eyes, 1f, 1f / 60f);
        Assert.AreEqual(1f, eyes, 1e-3f);
        float most = 0f, deckMost = 0f, was = 1f, deckWas = 1f;
        for (int i = 1; i < 600; i++)
        {
            float t = i / 60f, deck = 1f + 0.7f * Mathf.Sin(t * 4f);
            eyes = Rest.Steady(eyes, deck, 1f / 60f);
            most = Mathf.Max(most, Mathf.Abs(eyes - was) * 60f);
            deckMost = Mathf.Max(deckMost, Mathf.Abs(deck - deckWas) * 60f);
            was = eyes;
            deckWas = deck;
        }
        Assert.LessOrEqual(most, deckMost);
    }

    [Test]
    public void TheHurriedViewTakesLessOfTheHullsTilt()
    {
        Assert.AreEqual(0.3f, Rest.TiltShare(0.3f, 1f), 1e-6f);
        Assert.AreEqual(0.075f, Rest.TiltShare(0.3f, 4f), 1e-6f);
        Assert.AreEqual(0.3f, Rest.TiltShare(0.3f, 0.5f), 1e-6f);
    }
}
