using System.Collections.Generic;
using NUnit.Framework;

// The second net under a slow graphics card (#1647): a step smaller after fifteen seconds over 22 ms of the card's own time, one up after two minutes under 12, never up in a session that came down, and nothing for a slow processor or a card that does not say its time.
public class PictureSteppedTests
{
    sealed class Player
    {
        readonly PictureStepped pictures = new();
        public readonly List<(float at, int step)> Steps = new();
        public int Step, Largest;
        float clock;

        public Player Play(float seconds, float picture, float card, float processor = 0.005f)
        {
            for (float until = clock + seconds; clock < until; clock += picture)
            {
                int now = pictures.Took(picture, card, processor, Step, Largest);
                if (now == Step) continue;
                Step = now;
                Steps.Add((clock, now));
            }
            return this;
        }

        public void Forget() => pictures.Forget();
    }

    static readonly float[] Share = { 1f, 0.85f * 0.85f, 0.75f * 0.75f, 0.67f * 0.67f };

    static Player OnACard(float fixedPart, float byPixel, float seconds)
    {
        var player = new Player();
        for (int s = 0; s < seconds; s++)
        {
            float card = fixedPart + byPixel * Share[player.Step];
            player.Play(1f, card, card);
        }
        return player;
    }

    [Test]
    public void FourteenSecondsAreNotEnoughAndSixteenAre()
    {
        Assert.That(new Player().Play(14f, 0.025f, 0.024f).Step, Is.EqualTo(0));
        Assert.That(new Player().Play(17f, 0.025f, 0.024f).Step, Is.EqualTo(1));
    }

    [Test]
    public void ACardFarTooSlowComesDownAStepEveryFifteenSecondsAndNoFurtherThanTheLast()
    {
        var player = OnACard(0.012f, 0.033f, 300f);
        Assert.That(player.Step, Is.EqualTo(3));
        Assert.That(player.Steps, Has.Count.EqualTo(3));
        for (int i = 1; i < 3; i++) Assert.That(player.Steps[i].at - player.Steps[i - 1].at, Is.InRange(14.9f, 18f));
    }

    [Test]
    public void ACardALittleTooSlowComesDownOnceAndStays()
    {
        var player = OnACard(0.007f, 0.017f, 1200f);
        Assert.That(player.Steps, Has.Count.EqualTo(1));
        Assert.That(player.Step, Is.EqualTo(1));
    }

    [Test]
    public void ACardFastEnoughIsLeftAlone() => Assert.That(OnACard(0.007f, 0.012f, 1200f).Steps, Is.Empty);

    [Test]
    public void OneGoodSecondBeginsTheCountAgain() =>
        Assert.That(new Player().Play(13f, 0.03f, 0.03f).Play(1.5f, 0.016f, 0.015f).Play(13f, 0.03f, 0.03f).Step, Is.EqualTo(0));

    [Test]
    public void KeptSmallFromBeforeItComesUpAStepAfterTwoMinutesUnderTwelve()
    {
        var player = new Player { Step = 2 };
        player.Play(118f, 0.0125f, 0.011f);
        Assert.That(player.Step, Is.EqualTo(2));
        player.Play(5f, 0.0125f, 0.011f);
        Assert.That(player.Step, Is.EqualTo(1));
        player.Play(125f, 0.0125f, 0.011f);
        Assert.That(player.Step, Is.EqualTo(0));
        player.Play(400f, 0.0125f, 0.011f);
        Assert.That(player.Step, Is.EqualTo(0));
    }

    [Test]
    public void AfterComingDownItNeverGoesUpAgainInTheSession()
    {
        var player = new Player { Step = 2 }.Play(125f, 0.0125f, 0.011f).Play(20f, 0.03f, 0.03f);
        Assert.That(player.Step, Is.EqualTo(2));
        player.Play(1200f, 0.0125f, 0.008f);
        Assert.That(player.Step, Is.EqualTo(2));
        Assert.That(player.Steps, Has.Count.EqualTo(2));
    }

    [Test]
    public void LowDetailNeverComesUpOverItsOwnSize()
    {
        var player = new Player { Step = 3, Largest = 2 }.Play(600f, 0.0125f, 0.008f);
        Assert.That(player.Step, Is.EqualTo(2));
    }

    [Test]
    public void PicturesTheProcessorIsSlowAtAreNotMadeSmaller() => Assert.That(new Player().Play(120f, 0.045f, 0.025f, 0.044f).Step, Is.EqualTo(0));

    [Test]
    public void ACardThatFillsThePictureIsSlowThoughTheProcessorsTimeHoldsItsWaiting() =>
        Assert.That(new Player().Play(17f, 0.03f, 0.029f, 0.03f).Step, Is.EqualTo(1));

    [Test]
    public void ACardThatWaitsForTheScreenIsStillSlow() => Assert.That(new Player().Play(17f, 1f / 30f, 0.023f, 0.006f).Step, Is.EqualTo(1));

    [Test]
    public void AScreenOfThirtyASecondDoesNotMakeTheCardSlow() => Assert.That(new Player().Play(120f, 1f / 30f, 0.013f).Step, Is.EqualTo(0));

    [Test]
    public void ACardThatDoesNotSayItsTimeIsLeftAlone() => Assert.That(new Player { Step = 1 }.Play(300f, 0.05f, 0f).Step, Is.EqualTo(1));

    [Test]
    public void OneLongHitchIsNotFifteenSeconds() => Assert.That(new Player().Play(1f, 20f, 19f).Step, Is.EqualTo(0));

    [Test]
    public void ForgottenItBeginsFromNothing()
    {
        var player = new Player().Play(13f, 0.03f, 0.03f);
        player.Forget();
        Assert.That(player.Play(13f, 0.03f, 0.03f).Step, Is.EqualTo(0));
    }
}
