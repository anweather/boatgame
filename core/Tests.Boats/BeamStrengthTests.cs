// How strong a lashed beam is (B340, LashPlan.Strength): a canoe's beam at a pair of canoes' gap is the boat's own beamStrength, the outrigger's light float on its booms no stronger, and two log rafts alongside take about nine times, enough for the 3,347 N m a gale put on them in play.
using NUnit.Framework;

public class BeamStrengthTests
{
    const float CanoesBeam = 800f;

    [Test]
    public void TwoCanoesKeepTheirBeam()
    {
        float gap = LashPlan.Gap(BoatDesign.Canoe, BoatDesign.Canoe);
        Assert.That(LashPlan.Strength(CanoesBeam, BoatDesign.Canoe, gap), Is.EqualTo(CanoesBeam));
        Assert.That(LashPlan.Strength(CanoesBeam, BoatDesign.Canoe, -gap), Is.EqualTo(CanoesBeam));
    }

    [Test]
    public void TheOutriggersFloatIsNoStronger()
    {
        Assert.That(LashPlan.Strength(CanoesBeam, BoatDesign.Float, LashPlan.OutriggerOut), Is.EqualTo(CanoesBeam));
    }

    [Test]
    public void TwoRaftsHoldInAGale()
    {
        float strength = LashPlan.Strength(CanoesBeam, BoatDesign.Raft, 3.4f);
        Assert.That(strength / CanoesBeam, Is.EqualTo(8.94f).Within(0.05f));
        Assert.That(strength, Is.GreaterThan(3347f * 1.5f));
    }
}
