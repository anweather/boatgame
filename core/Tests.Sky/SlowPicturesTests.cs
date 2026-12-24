using NUnit.Framework;

// The net under the choice of clouds (#1647): twenty slow seconds on end, not nineteen and not twenty with a good one among them, and only when the graphics card is what is slow.
public class SlowPicturesTests
{
    static bool Play(SlowPictures pictures, float seconds, float picture, float card)
    {
        bool slow = false;
        for (float played = 0f; played < seconds; played += picture) slow |= pictures.Took(picture, card);
        return slow;
    }

    [Test]
    public void TwentySecondsOverThirtyThreeMillisecondsAreSlowAndEighteenAreNot()
    {
        Assert.That(Play(new SlowPictures(), 18f, 0.045f, 0.044f), Is.False);
        Assert.That(Play(new SlowPictures(), 23f, 0.045f, 0.044f), Is.True);
    }

    [Test]
    public void AScreenThatWaitsForThirtyPicturesASecondIsSlow() => Assert.That(Play(new SlowPictures(), 23f, 1f / 30f, 0.021f), Is.True);

    [Test]
    public void ThirtyOnePicturesASecondAreNot() => Assert.That(Play(new SlowPictures(), 120f, 1f / 31f, 0.032f), Is.False);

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
            Assert.That(pictures.Took(0.25f, 0.02f), Is.False);
            for (int k = 0; k < 60; k++) Assert.That(pictures.Took(0.0125f, 0.012f), Is.False);
        }
    }

    [Test]
    public void WhatTheProcessorIsSlowAtLighterCloudsWouldNotMend() => Assert.That(Play(new SlowPictures(), 60f, 0.05f, 0.012f), Is.False);

    [Test]
    public void ACardWhoseTimeIsNotKnownIsGivenThePictures() => Assert.That(Play(new SlowPictures(), 23f, 0.05f, 0f), Is.True);

    [Test]
    public void ForgottenItBeginsFromNothing()
    {
        var pictures = new SlowPictures();
        Assert.That(Play(pictures, 15f, 0.05f, 0.05f), Is.False);
        pictures.Forget();
        Assert.That(Play(pictures, 15f, 0.05f, 0.05f), Is.False);
    }
}
