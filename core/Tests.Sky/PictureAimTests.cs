using System;
using System.Collections.Generic;
using NUnit.Framework;

// The ladder's first small step (PictureAim): it holds the screen's rate up to 120 where a side 15 hundredths smaller is enough, is never under the smallest, draws no step while the view is still, does not swing at a card on the edge, and leaves a picture the processor holds alone.
public class PictureAimTests
{
    const float May = 1f / 120f;

    sealed class Player
    {
        public readonly PictureAim aim = new();
        public readonly List<(float at, int size)> steps = new();
        public float clock, processor = 0.004f, whole, wholeCosts = 1.05f;
        public bool still;

        public float Card => aim.Size == PictureSizes.Whole ? whole : whole / wholeCosts;

        public Player For(float seconds, float turnsEvery = 4f)
        {
            for (float until = clock + seconds; clock < until;)
            {
                float took = Math.Max(Card, processor);
                clock += took;
                bool turns = !still && clock % turnsEvery < 0.5f;
                if (aim.Took(took, Card, processor, May, turns)) steps.Add((clock, aim.Size));
            }
            return this;
        }
    }

    [Test]
    public void ACardThatHoldsTheRateKeepsTheWholePicture() => Assert.That(new Player { whole = 0.0075f }.For(600f).steps, Is.Empty);

    [Test]
    public void ACardALittleShortHoldsTheRateAfterSecondsAndStaysThere()
    {
        var player = new Player { whole = 0.0085f }.For(900f);
        Assert.That(player.Card, Is.LessThanOrEqualTo(May));
        Assert.That(player.steps[0].at, Is.LessThan(9f));
        Assert.That(player.steps, Has.Count.LessThanOrEqualTo(2));
    }

    [Test]
    public void AStrongShortfallGoesToTheSmallestInOneStepAndNoFurther()
    {
        var player = new Player { whole = 0.02f }.For(900f);
        Assert.That(player.steps, Has.Count.EqualTo(1));
        Assert.That(player.aim.Size, Is.EqualTo(PictureAim.Sizes[^1]));
    }

    [Test]
    public void NothingStepsWhileTheViewIsStill()
    {
        var player = new Player { whole = 0.012f, still = true }.For(600f);
        Assert.That(player.steps, Is.Empty);
        Assert.That(player.aim.Wanted, Is.LessThan(PictureSizes.Whole));
        player.still = false;
        player.For(5f);
        Assert.That(player.steps, Has.Count.EqualTo(1));
    }

    [Test]
    public void WhatWasAskedIsForgottenWhenTheReasonIsGoneBeforeTheViewTurns()
    {
        var player = new Player { whole = 0.012f, still = true }.For(20f);
        player.whole = 0.005f;
        player.For(5f);
        player.still = false;
        player.For(30f);
        Assert.That(player.steps, Is.Empty);
    }

    [Test]
    public void ComingFromADearPlaceToACheapOneThePictureIsWholeAgain()
    {
        var player = new Player { whole = 0.011f }.For(60f);
        Assert.That(player.aim.Size, Is.LessThan(PictureSizes.Whole));
        player.whole = 0.004f;
        player.For(120f);
        Assert.That(player.aim.Size, Is.EqualTo(PictureSizes.Whole));
    }

    [Test]
    public void OnNoCardDoesItSwing()
    {
        for (float whole = 0.005f; whole < 0.016f; whole += 0.0001f)
            foreach (float costs in new[] { 1.02f, 1.04f, 1.11f, 1.15f })
                Assert.That(new Player { whole = whole, wholeCosts = costs }.For(1200f).steps, Has.Count.LessThanOrEqualTo(1), $"{whole} {costs}");
    }

    static readonly float[] Castle = { 7.1f, 3.9f, 4.2f, 11.2f, 4.5f, 5.4f, 4.0f, 5.7f }, Home = { 8.8f, 6.5f, 6.1f, 13.3f, 14.0f, 5.9f, 8.3f, 9.6f, 9.3f, 7.6f, 8.9f, 8.0f },
        Valley = { 8.1f, 5.2f, 8.2f, 6.4f, 6.5f, 4.8f, 8.5f, 6.9f, 6.7f, 4.6f, 7.6f, 7.6f };

    static Player Walked(float[] atTheSmaller, int times, float costs)
    {
        var player = new Player { wholeCosts = costs };
        player.aim.Begin(PictureAim.Sizes[^1]);
        for (int k = 0; k < times * atTheSmaller.Length; k++)
        {
            player.whole = atTheSmaller[k % atTheSmaller.Length] * costs * 0.001f;
            player.For(15f);
        }
        return player;
    }

    [TestCase(1.04f)]
    [TestCase(1.15f)]
    public void InTheCastleTownAsMeasuredThePictureComesBackToWholeAndStays(float costs)
    {
        var player = Walked(Castle[4..], 8, costs);
        Assert.That(player.steps, Has.Count.EqualTo(1));
        Assert.That(player.aim.Size, Is.EqualTo(PictureSizes.Whole));
        Assert.That(player.steps[0].at, Is.LessThan(90f));
    }

    [TestCase(1.04f)]
    [TestCase(1.15f)]
    public void AtHomeAndInTheValleyAsMeasuredNoCheapSideBringsItBack(float costs)
    {
        Assert.That(Walked(Home, 4, costs).steps, Is.Empty);
        Assert.That(Walked(Valley, 4, costs).steps, Is.Empty);
    }

    [Test]
    public void APlaceWhoseCostGoesUpAndDownIsNotFollowedForEver()
    {
        var player = new Player();
        for (int k = 0; k < 60; k++)
        {
            player.whole = k % 2 == 0 ? 0.0115f : 0.0055f;
            player.For(80f);
        }
        Assert.That(player.steps, Has.Count.LessThan(60 / 4));
    }

    [Test]
    public void APictureTheProcessorHoldsIsNotMadeSmaller() => Assert.That(new Player { whole = 0.01f, processor = 0.014f }.For(300f).steps, Is.Empty);

    [TestCase(143.8f, 0, 120f)]
    [TestCase(60f, 0, 60f)]
    [TestCase(0f, 0, 120f)]
    [TestCase(144f, 90, 90f)]
    [TestCase(144f, -1, 120f)]
    public void ItAimsAtTheScreensRateUpToOneHundredAndTwenty(float screen, int asked, float rate) => Assert.That(1f / PictureAim.Takes(screen, asked), Is.EqualTo(rate).Within(0.01f));
}
