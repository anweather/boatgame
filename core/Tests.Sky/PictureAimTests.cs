using System;
using System.Collections.Generic;
using NUnit.Framework;

// The ladder's first small steps (PictureAim): it holds the screen's rate up to 120 where a few hundredths of a side are enough, is never under the smallest, draws no step while the view is still, does not swing at a card on the edge, and leaves a picture the processor holds alone.
public class PictureAimTests
{
    const float May = 1f / 120f;

    sealed class Player
    {
        public readonly PictureAim aim = new();
        public readonly List<(float at, int size)> steps = new();
        public float clock, processor = 0.004f, byDots, steady = 0.001f;
        public bool still;

        public float Card => steady + byDots * aim.Size * aim.Size / 10000f;

        public Player For(float seconds, float turnsEvery = 4f)
        {
            for (float until = clock + seconds; clock < until;)
            {
                float whole = Math.Max(Card, processor);
                clock += whole;
                bool turns = !still && clock % turnsEvery < 0.5f;
                if (aim.Took(whole, Card, processor, May, turns)) steps.Add((clock, aim.Size));
            }
            return this;
        }
    }

    [Test]
    public void ACardThatHoldsTheRateKeepsTheWholePicture() => Assert.That(new Player { byDots = 0.0065f }.For(600f).steps, Is.Empty);

    [Test]
    public void ACardALittleShortHoldsTheRateAfterSecondsAndStaysThere()
    {
        var player = new Player { byDots = 0.0085f }.For(900f);
        Assert.That(player.Card, Is.LessThanOrEqualTo(May));
        Assert.That(player.steps[0].at, Is.LessThan(9f));
        Assert.That(player.steps, Has.Count.LessThanOrEqualTo(2));
    }

    [Test]
    public void AStrongShortfallGoesToTheSmallestInOneStepAndNoFurther()
    {
        var player = new Player { byDots = 0.02f }.For(900f);
        Assert.That(player.steps, Has.Count.EqualTo(1));
        Assert.That(player.aim.Size, Is.EqualTo(PictureAim.Sizes[^1]));
    }

    [Test]
    public void NothingStepsWhileTheViewIsStill()
    {
        var player = new Player { byDots = 0.012f, still = true }.For(600f);
        Assert.That(player.steps, Is.Empty);
        Assert.That(player.aim.Wanted, Is.LessThan(PictureSizes.Whole));
        player.still = false;
        player.For(5f);
        Assert.That(player.steps, Has.Count.EqualTo(1));
    }

    [Test]
    public void WhatWasAskedIsForgottenWhenTheReasonIsGoneBeforeTheViewTurns()
    {
        var player = new Player { byDots = 0.012f, still = true }.For(20f);
        player.byDots = 0.005f;
        player.For(5f);
        player.still = false;
        player.For(30f);
        Assert.That(player.steps, Is.Empty);
    }

    [Test]
    public void ComingFromADearPlaceToACheapOneThePictureIsWholeAgain()
    {
        var player = new Player { byDots = 0.011f }.For(60f);
        Assert.That(player.aim.Size, Is.LessThan(PictureSizes.Whole));
        player.byDots = 0.004f;
        player.For(120f);
        Assert.That(player.aim.Size, Is.EqualTo(PictureSizes.Whole));
    }

    [Test]
    public void OnNoCardDoesItSwing()
    {
        for (float byDots = 0.005f; byDots < 0.016f; byDots += 0.0001f)
            for (float steady = 0f; steady < 0.004f; steady += 0.001f)
                Assert.That(new Player { byDots = byDots, steady = steady }.For(1200f).steps, Has.Count.LessThanOrEqualTo(3), $"{byDots} {steady}");
    }

    [Test]
    public void APlaceWhoseCostGoesUpAndDownIsNotFollowedForEver()
    {
        var player = new Player();
        for (int k = 0; k < 60; k++)
        {
            player.byDots = k % 2 == 0 ? 0.0105f : 0.0045f;
            player.For(20f);
        }
        Assert.That(player.steps, Has.Count.LessThanOrEqualTo(24));
    }

    [Test]
    public void APictureTheProcessorHoldsIsNotMadeSmaller() => Assert.That(new Player { byDots = 0.009f, processor = 0.014f }.For(300f).steps, Is.Empty);

    [TestCase(143.8f, 0, 120f)]
    [TestCase(60f, 0, 60f)]
    [TestCase(0f, 0, 120f)]
    [TestCase(144f, 90, 90f)]
    [TestCase(144f, -1, 120f)]
    public void ItAimsAtTheScreensRateUpToOneHundredAndTwenty(float screen, int asked, float rate) => Assert.That(1f / PictureAim.Takes(screen, asked), Is.EqualTo(rate).Within(0.01f));
}
