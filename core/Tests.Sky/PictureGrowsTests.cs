using System.Collections.Generic;
using NUnit.Framework;

// A machine's first picture (#1647, PictureGrows): it begins at two thirds, a strong card has the whole one within seconds and a weak one stays small and is never drawn slower for it, a step waits till nobody sees it, and a card that tells no times gets what it had before.
public class PictureGrowsTests
{
    sealed class Card
    {
        public float byPixel, steady, samples = 1.5f, vsync, from;
        public bool weak, silent, turning = true;

        public float Takes(int rung)
        {
            float side = PictureRungs.SizeOf(rung) * 0.01f;
            return steady + byPixel * side * side * (rung == PictureRungs.WithSamples ? samples : 1f);
        }
    }

    static (List<(float at, int rung)> steps, float settled, PictureGrows grows) Plays(Card card, float seconds, int first = 0)
    {
        var grows = new PictureGrows();
        var steps = new List<(float at, int rung)>();
        int rung = PictureRungs.Last;
        float settled = -1f;
        for (float clock = 0f; clock < seconds;)
        {
            float takes = card.Takes(rung), picture = System.Math.Max(takes, card.vsync);
            clock += picture;
            int now = grows.Took(picture, card.silent ? 0f : takes, card.turning, rung, first, card.weak);
            if (now != rung) steps.Add((clock, rung = now));
            if (settled < 0f && grows.Settled) settled = clock;
        }
        return (steps, settled, grows);
    }

    [Test]
    public void AStrongCardHasTheWholePictureBeforeThePlayerHasStoodUp()
    {
        var (steps, settled, _) = Plays(new Card { byPixel = 0.0055f, steady = 0.0005f, vsync = 1f / 60f }, 60f);
        Assert.That(steps, Has.Count.EqualTo(1), "one step and not four");
        Assert.That(steps[0].rung, Is.EqualTo(PictureRungs.WithSamples));
        Assert.That(steps[0].at, Is.LessThan(3.5f));
        Assert.That(settled, Is.InRange(8f, 13f));
    }

    [Test]
    public void ACardThatIsSlowAtTwoThirdsStaysThereAndIsSettledSoon()
    {
        var (steps, settled, _) = Plays(new Card { byPixel = 0.045f, steady = 0.004f, weak = true }, 60f);
        Assert.That(steps, Is.Empty);
        Assert.That(settled, Is.InRange(7f, 10f));
    }

    [Test]
    public void ACardInTheMiddleGetsTheBiggestPictureItCarriesAndNoBigger()
    {
        for (float byPixel = 0.006f; byPixel < 0.03f; byPixel += 0.001f)
        {
            var card = new Card { byPixel = byPixel, steady = 0.001f, weak = true };
            var (steps, _, _) = Plays(card, 60f);
            int at = steps.Count == 0 ? PictureRungs.Last : steps[^1].rung;
            Assert.That(card.Takes(at), Is.LessThanOrEqualTo(PictureGrows.Carries + (at == PictureRungs.Last ? 1f : 0f)), $"{byPixel}");
            if (at > PictureRungs.Filtered) Assert.That(card.Takes(at - 1), Is.GreaterThan(PictureGrows.Carries * 0.9f), $"{byPixel}: a bigger one would have done");
            for (int i = 1; i < steps.Count; i++) Assert.That(steps[i].rung, Is.LessThan(steps[i - 1].rung), "never smaller");
        }
    }

    [Test]
    public void AWeakCardIsNotGivenTheSamplesHoweverQuickItsFirstSecondsAre()
    {
        var (steps, _, _) = Plays(new Card { byPixel = 0.003f, weak = true }, 60f);
        Assert.That(steps[^1].rung, Is.EqualTo(PictureRungs.Filtered));
    }

    [Test]
    public void AStepWaitsTillNobodySeesItAndNoLongerThanAFewSeconds()
    {
        var (still, _, _) = Plays(new Card { byPixel = 0.005f, vsync = 1f / 60f, turning = false }, 60f);
        var (turning, _, _) = Plays(new Card { byPixel = 0.005f, vsync = 1f / 60f }, 60f);
        Assert.That(still[0].at - turning[0].at, Is.EqualTo(PictureGrows.SeenAfter).Within(0.1f));
    }

    [Test]
    public void ACardThatTellsNothingGetsThePictureItHadBeforeThisRule()
    {
        Assert.That(Plays(new Card { byPixel = 0.03f, silent = true }, 20f).steps[0].rung, Is.EqualTo(PictureRungs.WithSamples));
        var weak = Plays(new Card { byPixel = 0.03f, silent = true, weak = true }, 20f);
        Assert.That(weak.steps[0].rung, Is.EqualTo(PictureRungs.Filtered));
        Assert.That(weak.steps[0].at, Is.LessThan(6.5f));
        Assert.That(weak.grows.Settled, Is.True);
    }

    [Test]
    public void AHitchAmongTheTimesChangesNothing()
    {
        var grows = new PictureGrows();
        int rung = PictureRungs.Last;
        for (int i = 0; i < 400; i++) rung = grows.Took(1f / 60f, i % 20 == 0 ? 0.2f : 0.003f, true, rung, 0, false);
        Assert.That(rung, Is.EqualTo(PictureRungs.WithSamples));
    }

    [Test]
    public void AfterASizeOfThePlayersOwnThereIsNothingToGrow() =>
        Assert.That(PictureRungs.Range(EdgeSmoothing.ByItself, 75, 1).last, Is.EqualTo(PictureRungs.Filtered));
}
