// Hide and seek (G4): those still holding the post a knock after the start seek, two together if two hold; a seeker letting go in the count calls it off; a tag past reach and slack is refused; home free beats a tag stamped after it however they arrive; the last tagged wins when no one got home; out of bounds is tagged but never wins.
using NUnit.Framework;

public class HideAndSeekTests
{
    const int A = 0, B = 1, C = 2, D = 3;

    static double S => VillageRounds.Start;

    static HideAndSeek Counted(GameRound round)
    {
        var game = new HideAndSeek(round);
        for (int k = 0; k <= HideAndSeek.CountTo; k++) game.Step(S + k * HideAndSeek.CountEvery);
        Assert.AreEqual(SeekStage.Seeking, game.Stage);
        return game;
    }

    static GameRound SeekerA(params int[] hiders)
    {
        var all = new int[hiders.Length + 1];
        all[0] = A;
        hiders.CopyTo(all, 1);
        var round = VillageRounds.Playing(all);
        foreach (int h in hiders) round.Let(h);
        return round;
    }

    [Test]
    public void TwoHoldersBothSeek()
    {
        var round = VillageRounds.Playing(A, B, C);
        round.Let(C);
        var game = new HideAndSeek(round);
        game.Step(S + 0.5);
        Assert.AreEqual(SeekStage.Choosing, game.Stage);
        game.Step(S + HideAndSeek.ChooseWithin);
        CollectionAssert.AreEqual(new[] { A, B }, game.Seekers);
        Assert.IsTrue(game.IsHider(C));
        Assert.AreEqual(SeekStage.Counting, game.Stage);
    }

    [Test]
    public void ALetGoAtKnockTwelveIsACallOff()
    {
        var round = SeekerA(B);
        var game = new HideAndSeek(round);
        for (int k = 1; k <= 12; k++) game.Step(S + k);
        Assert.AreEqual(12, game.CountKnock);
        round.Let(A);
        game.Step(S + 12.3);
        Assert.AreEqual(SeekStage.Ended, game.Stage);
        Assert.AreEqual(RoundPhase.Over, round.Phase);
        Assert.AreEqual(0, round.Winners.Count);
    }

    [Test]
    public void NoOneHoldingIsACallOffAndNoOneHidingEndsAtOnce()
    {
        var none = VillageRounds.PlayingLetGo(A, B);
        var g = new HideAndSeek(none);
        g.Step(S + 1.0);
        Assert.AreEqual(RoundPhase.Over, none.Phase);
        var all = VillageRounds.Playing(A, B);
        var h = new HideAndSeek(all);
        h.Step(S + 1.0);
        Assert.AreEqual(RoundPhase.Over, all.Phase);
        Assert.AreEqual(0, all.Winners.Count);
    }

    [Test]
    public void ATagAtTwoPointFourMetresIsRefused()
    {
        var round = SeekerA(B);
        var game = Counted(round);
        double t = game.CountEnds + 20.0;
        Assert.IsFalse(game.Tag(A, B, 2.4f, t));
        Assert.IsFalse(game.Tag(A, B, 1.0f, game.CountEnds - 1.0), "not before the count is done");
        Assert.IsFalse(game.Tag(B, A, 1.0f, t), "a hider cannot tag");
        Assert.IsTrue(game.Tag(A, B, HideAndSeek.Reach + HideAndSeek.Slack - 0.01f, t));
        game.Step(t + HideAndSeek.SettleFor);
        Assert.AreEqual(Hider.Tagged, game.Of(B));
        Assert.AreEqual(A, game.TaggedBy(B));
    }

    [Test]
    public void HomeFreeBeatsATagATenthOfASecondLater()
    {
        var round = SeekerA(B, C);
        var game = Counted(round);
        double t = game.CountEnds + 40.0;
        Assert.IsTrue(game.Tag(A, B, 1.0f, t + 0.1));
        game.Step(t + 0.15);
        Assert.IsTrue(game.HomeFree(B, t), "arrives later, stamped first");
        game.Step(t + 0.1 + HideAndSeek.SettleFor);
        Assert.AreEqual(Hider.Home, game.Of(B));
        Assert.AreEqual(-1, game.TaggedBy(B));
        game.Tag(A, C, 1.0f, t + 5.0);
        game.Step(t + 10.0);
        Assert.AreEqual(RoundPhase.Over, round.Phase);
        CollectionAssert.AreEqual(new[] { B }, round.Winners);
    }

    [Test]
    public void TheLastTaggedWinsWhenNoOneGotHome()
    {
        var round = SeekerA(B, C, D);
        var game = Counted(round);
        double t = game.CountEnds;
        game.Tag(A, C, 1.0f, t + 10.0);
        game.OutOfBounds(D, t + 70.0);
        game.Tag(A, B, 1.0f, t + 60.0);
        game.Tag(A, B, 1.0f, t + 59.0);
        game.Step(t + 71.0);
        Assert.AreEqual(RoundPhase.Over, round.Phase);
        Assert.AreEqual(Hider.Out, game.Of(D));
        CollectionAssert.AreEqual(new[] { B }, round.Winners, "the last tagged; out of bounds counts as tagged but does not win");
    }

    [Test]
    public void BoundsAreTheHomeIslandsGroundAndThirtyMetresOfSea()
    {
        Assert.IsFalse(HideAndSeek.OutOfBounds(true, false, 0f));
        Assert.IsFalse(HideAndSeek.OutOfBounds(true, false, 29f));
        Assert.IsTrue(HideAndSeek.OutOfBounds(true, false, 31f));
        Assert.IsTrue(HideAndSeek.OutOfBounds(true, true, 0f));
        Assert.IsTrue(HideAndSeek.OutOfBounds(false, false, 0f));
    }
}
