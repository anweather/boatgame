using System.Collections.Generic;
using NUnit.Framework;

// The second net under a slow graphics card (#1647): a rung down after fifteen seconds over 22 ms of the card's own time, one up after two minutes under 12 (6.5 where the four samples come back), never up in a session that came down, and nothing for a slow processor or a card that does not say its time.
public class PictureSteppedTests
{
    sealed class Player
    {
        readonly PictureStepped pictures = new();
        public readonly List<(float at, int step)> Steps = new();
        public int Step, First, Last = PictureRungs.Last;
        float clock;

        public Player Play(float seconds, float picture, float card, float processor = 0.005f)
        {
            for (float until = clock + seconds; clock < until; clock += picture)
            {
                int now = pictures.Took(picture, card, processor, Step, First, Last);
                if (now == Step) continue;
                Step = now;
                Steps.Add((clock, now));
            }
            return this;
        }

        public void Forget() => pictures.Forget();
    }

    static float Card(int rung, float fixedPart, float byPixel, float bySamples)
    {
        float side = PictureRungs.SizeOf(rung) / 100f;
        return fixedPart + byPixel * side * side + (rung == PictureRungs.WithSamples ? bySamples : 0f);
    }

    static Player OnACard(float fixedPart, float byPixel, float seconds, float bySamples = 0f, int from = 0)
    {
        var player = new Player { Step = from };
        for (int s = 0; s < seconds; s++)
        {
            float card = Card(player.Step, fixedPart, byPixel, bySamples);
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
        Assert.That(player.Step, Is.EqualTo(4));
        Assert.That(player.Steps, Has.Count.EqualTo(4));
        for (int i = 1; i < 4; i++) Assert.That(player.Steps[i].at - player.Steps[i - 1].at, Is.InRange(14.9f, 18f));
    }

    [Test]
    public void ACardALittleTooSlowComesDownOnceAndStays()
    {
        var player = OnACard(0.007f, 0.017f, 1200f, from: PictureRungs.Filtered);
        Assert.That(player.Steps, Has.Count.EqualTo(1));
        Assert.That(player.Step, Is.EqualTo(2));
    }

    [Test]
    public void ACardThatOnlyTheSamplesMakeSlowGivesUpThemAndNoPixel()
    {
        var player = OnACard(0.005f, 0.012f, 1200f, bySamples: 0.014f);
        Assert.That(player.Step, Is.EqualTo(PictureRungs.Filtered));
        Assert.That(player.Steps, Has.Count.EqualTo(1));
    }

    [Test]
    public void AWeakCardThatIsQuickEnoughForTheSamplesGetsThemOnceAndOneThatIsNotNeverSwings()
    {
        Assert.That(OnACard(0.002f, 0.004f, 1200f, bySamples: 0.005f, from: 1).Steps, Has.Count.EqualTo(1));
        Assert.That(OnACard(0.004f, 0.006f, 1200f, bySamples: 0.013f, from: 1).Steps, Is.Empty);
    }

    [Test]
    public void ASizeThePlayerChoseIsNotGoneUnder()
    {
        var player = new Player { Last = PictureRungs.Filtered }.Play(120f, 0.04f, 0.04f);
        Assert.That(player.Step, Is.EqualTo(PictureRungs.Filtered));
    }

    [Test]
    public void ACardFastEnoughIsLeftAlone() => Assert.That(OnACard(0.007f, 0.012f, 1200f).Steps, Is.Empty);

    [Test]
    public void OneGoodSecondBeginsTheCountAgain() =>
        Assert.That(new Player().Play(13f, 0.03f, 0.03f).Play(1.5f, 0.016f, 0.015f).Play(13f, 0.03f, 0.03f).Step, Is.EqualTo(0));

    [Test]
    public void KeptSmallFromBeforeItComesUpAStepAfterTwoMinutesUnderTwelve()
    {
        var player = new Player { Step = 3 };
        player.Play(118f, 0.0125f, 0.011f);
        Assert.That(player.Step, Is.EqualTo(3));
        player.Play(5f, 0.0125f, 0.011f);
        Assert.That(player.Step, Is.EqualTo(2));
        player.Play(125f, 0.0125f, 0.011f);
        Assert.That(player.Step, Is.EqualTo(1));
        player.Play(400f, 0.0125f, 0.011f);
        Assert.That(player.Step, Is.EqualTo(1), "the samples cost more than a size, and wait for more room");
        player.Play(125f, 0.0125f, 0.006f);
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
        var player = new Player { Step = 4, First = PictureRungs.LowDetail }.Play(600f, 0.0125f, 0.005f);
        Assert.That(player.Step, Is.EqualTo(PictureRungs.LowDetail));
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
    public void ACardThatDoesNotSayItsTimeIsLeftAloneWhileNobodyKnowsWhoIsSlow() => Assert.That(new Player { Step = 1 }.Play(300f, 0.05f, 0f, 0f).Step, Is.EqualTo(1));

    [Test]
    public void ACardThatDoesNotSayItsTimeIsJudgedByThePictureWhereTheProcessorOnlyWaited()
    {
        Assert.That(new Player { Step = 1 }.Play(20f, 0.05f, 0f, 0.008f).Step, Is.EqualTo(2), "20 pictures a second and the processor idle");
        Assert.That(new Player { Step = 1 }.Play(300f, 0.05f, 0f, 0.04f).Step, Is.EqualTo(1), "it is the processor that is slow");
        Assert.That(new Player { Step = 1 }.Play(300f, 0.0167f, 0f, 0.004f).Step, Is.EqualTo(1), "held to sixty a second is not slow");
    }

    [Test]
    public void AStrongCardGivesUpItsPictureRungByRungAndItsCloudsLast()
    {
        var (gone, full) = Played(fixedPart: 0.012f, byPixel: 0.02f, seconds: 300f);
        Assert.That(full, Is.False, "nothing was enough: the clouds went too");
        Assert.That(gone, Is.EqualTo(new[] { "1", "2", "3", "4", "clouds" }));
    }

    [Test]
    public void ACardThatOnlyASmallerPictureMendsKeepsItsClouds()
    {
        var (gone, full) = Played(fixedPart: 0.003f, byPixel: 0.016f, seconds: 1800f);
        Assert.That(full, Is.True);
        Assert.That(gone, Is.EqualTo(new[] { "1", "2" }));
    }

    static (string[] gone, bool full) Played(float fixedPart, float byPixel, float seconds)
    {
        var picture = new PictureStepped();
        var clouds = new SlowPictures();
        var gone = new List<string>();
        int rung = 0;
        bool full = true;
        for (float clock = 0f; clock < seconds;)
        {
            float card = Card(rung, fixedPart, byPixel, 0.004f);
            clock += card;
            int now = picture.Took(card, card, 0.004f, rung, 0, PictureRungs.Last, full ? SlowPictures.CardSlow : PictureStepped.CardSlow);
            if (now != rung) gone.Add(now.ToString());
            rung = now;
            if (!full || !PictureRungs.CloudsNext(rung, PictureRungs.Last)) clouds.Forget();
            else if (clouds.Took(card, card))
            {
                full = false;
                gone.Add("clouds");
            }
        }
        return (gone.ToArray(), full);
    }

    [Test]
    public void TheCloudsWaitForThePictureOnEveryCardWhosePictureCanGiveWay()
    {
        Assert.That(PictureStepped.TheCards(0.05f, 0.03f, 0.04f), Is.EqualTo(0.03f), "its own word");
        Assert.That(PictureStepped.TheCards(0.05f, 0f, 0.008f), Is.EqualTo(0.05f), "silent, and the processor waited for it");
        Assert.That(PictureStepped.TheCards(0.05f, 0f, 0.04f), Is.EqualTo(0f), "silent, and the processor was busy");
        Assert.That(PictureStepped.TheCards(0.05f, 0f, 0f), Is.EqualTo(0f), "nothing told at all");
    }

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
