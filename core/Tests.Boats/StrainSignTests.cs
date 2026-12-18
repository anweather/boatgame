// The strained parts' warnings (B493, B494, StrainSign): a beam shows nothing under half its strength, then bends and creaks more and more to its fullest as it snaps; the mast creaks from 0.55 to its loudest at 0.95, as the sea's sound has always played it; and the strain sent between machines as a byte gives a creak and a bend within a step of the runner's.
using NUnit.Framework;

public class StrainSignTests
{
    [Test]
    public void ABeamShowsNothingUnderHalfItsStrength()
    {
        foreach (float s in new[] { 0f, 0.2f, 0.45f, 0.5f })
        {
            Assert.That(StrainSign.BeamSign(s), Is.EqualTo(0f), $"strain {s}");
            Assert.That(StrainSign.BeamSag(s, 3f), Is.EqualTo(0f), $"strain {s}");
        }
    }

    [Test]
    public void ABeamsSignGrowsFromHalfItsStrengthToFullAsItSnaps()
    {
        float last = 0f;
        for (float s = 0.55f; s <= 1.0001f; s += 0.05f)
        {
            float sign = StrainSign.BeamSign(s);
            Assert.That(sign, Is.GreaterThan(last), $"strain {s:0.00}");
            last = sign;
        }
        Assert.That(StrainSign.BeamSign(0.75f), Is.EqualTo(0.5f).Within(1e-6f));
        Assert.That(StrainSign.BeamSign(1f), Is.EqualTo(1f));
        Assert.That(StrainSign.BeamSign(1.4f), Is.EqualTo(1f), "past the snap it holds full");
        Assert.That(StrainSign.BeamSag(1f, 3f), Is.EqualTo(0.12f).Within(1e-6f), "a 3 m beam sags 12 cm as it snaps: seen from the deck");
    }

    [Test]
    public void TheMastCreaksAsTheSeasSoundPlayedIt()
    {
        Assert.That(StrainSign.MastCreak(0.5f), Is.EqualTo(0f));
        Assert.That(StrainSign.MastCreak(0.55f), Is.EqualTo(0f));
        Assert.That(StrainSign.MastCreak(0.75f), Is.EqualTo(0.5f).Within(1e-6f));
        Assert.That(StrainSign.MastCreak(0.95f), Is.EqualTo(1f).Within(1e-6f));
        Assert.That(StrainSign.MastCreak(1.2f), Is.EqualTo(1f));
    }

    [Test]
    public void TheStrainSentAsAByteGivesTheSameWarningWithinAStep()
    {
        for (float s = 0f; s <= 1.2f; s += 0.0137f)
        {
            float heard = StrainSign.Heard(StrainSign.Sent(s));
            Assert.That(StrainSign.MastCreak(heard), Is.EqualTo(StrainSign.MastCreak(s)).Within(StrainSign.Step / (StrainSign.MastCreakFull - StrainSign.MastCreakFrom)), $"strain {s:0.000}");
            Assert.That(StrainSign.BeamSign(heard), Is.EqualTo(StrainSign.BeamSign(s)).Within(StrainSign.Step / (1f - StrainSign.BeamSignFrom)), $"strain {s:0.000}");
        }
        Assert.That(StrainSign.Sent(-1f), Is.EqualTo(0));
        Assert.That(StrainSign.Sent(5f), Is.EqualTo(255));
    }
}
