using NUnit.Framework;

// The net under the choice of clouds (#1647): twenty seconds on end in which the graphics card takes over 16 ms of its own a picture, not nineteen and not twenty with a good one among them, and nothing the processor or the screen is waited for.
public class SlowPicturesTests
{
    static bool Play(SlowPictures pictures, float seconds, float picture, float card)
    {
        bool slow = false;
        for (float played = 0f; played < seconds; played += picture) slow |= pictures.Took(picture, card);
        return slow;
    }

    [Test]
    public void TwentySecondsOverSixteenMillisecondsOfTheCardAreSlowAndEighteenAreNot()
    {
        Assert.That(Play(new SlowPictures(), 18f, 0.018f, 0.017f), Is.False);
        Assert.That(Play(new SlowPictures(), 23f, 0.018f, 0.017f), Is.True);
    }

    [Test]
    public void ACardThatKeepsUpWithSixtyASecondIsNotSlow() => Assert.That(Play(new SlowPictures(), 120f, 1f / 60f, 0.0155f), Is.False);

    [Test]
    public void AScreenThatShowsThirtyASecondDoesNotMakeTheCardSlow() => Assert.That(Play(new SlowPictures(), 120f, 1f / 30f, 0.009f), Is.False);

    [Test]
    public void OneGoodSecondBeginsTheCountAgain()
    {
        var pictures = new SlowPictures();
        Assert.That(Play(pictures, 15f, 0.05f, 0.05f), Is.False);
        Assert.That(Play(pictures, 2.5f, 0.016f, 0.015f), Is.False);
        Assert.That(Play(pictures, 15f, 0.05f, 0.05f), Is.False);
        Assert.That(Play(pictures, 8f, 0.05f, 0.05f), Is.True);
    }

    [Test]
    public void AHitchNowAndThenIsNotSlow()
    {
        var pictures = new SlowPictures();
        for (int second = 0; second < 60; second++)
        {
            Assert.That(pictures.Took(0.25f, 0.2f), Is.False);
            for (int k = 0; k < 60; k++) Assert.That(pictures.Took(0.0125f, 0.012f), Is.False);
        }
    }

    [Test]
    public void WhatTheProcessorIsSlowAtLighterCloudsWouldNotMend() => Assert.That(Play(new SlowPictures(), 60f, 0.05f, 0.012f), Is.False);

    [Test]
    public void ACardThatDoesNotSayItsTimeIsJudgedByTheWholePicture()
    {
        Assert.That(Play(new SlowPictures(), 23f, 0.035f, 0f), Is.True);
        Assert.That(Play(new SlowPictures(), 120f, 1f / 31f, 0f), Is.False);
    }

    [Test]
    public void APictureNowAndThenWithNoTimeFromTheCardChangesNothing()
    {
        var pictures = new SlowPictures();
        bool slow = false;
        for (int k = 0; k < 1500; k++) slow |= pictures.Took(0.018f, k % 5 == 0 ? 0f : 0.017f);
        Assert.That(slow, Is.True);
    }

    [Test]
    public void ForgottenItBeginsFromNothing()
    {
        var pictures = new SlowPictures();
        Assert.That(Play(pictures, 15f, 0.05f, 0.05f), Is.False);
        pictures.Forget();
        Assert.That(Play(pictures, 15f, 0.05f, 0.05f), Is.False);
    }
}
