// The village games as their players see them (G1, G3, G4, G6, G8, G11, G15, G17, G21, D40), each at a number or an edge no other test holds: how long, how many and how far said as numbers, a player who leaves, a strike or a throw out of a round, and what a board shows each player.
using System.Collections.Generic;
using NUnit.Framework;

public class GamesAsPlayedTests
{
    const int A = 0, B = 1, C = 2, D = 3;

    static double S => VillageRounds.Start;

    [Test]
    public void ARibbonIsUntiedForAnotherOnlyOverThirtyMetresAway()
    {
        var r = new GameRound();
        r.Strike(A);
        r.Strike(B);
        Assert.IsFalse(r.Untie(A, B, 29f));
        Assert.IsTrue(r.Untie(A, B, 31f));
    }

    [Test]
    public void ACallOffKnocksThreeTimesASecondApartHoweverOftenItIsAsked()
    {
        var r = VillageRounds.PlayingLetGo(A, B);
        r.Hold(A, S + 5.0);
        r.Hold(B, S + 5.0);
        var knocks = new List<double>();
        for (int k = 0; k <= 25; k++)
        {
            double t = S + 5.0 + k * 0.1;
            var heard = r.Step(t);
            if (heard == RoundHeard.None) continue;
            knocks.Add(System.Math.Round(t - S - 5.0, 1));
            Assert.AreEqual(knocks.Count < 3 ? RoundHeard.FallingKnock : RoundHeard.CalledOff, heard);
        }
        CollectionAssert.AreEqual(new[] { 0.0, 1.0, 2.0 }, knocks);
        Assert.AreEqual(S + 7.0, r.EndedAt, 1e-9);
    }

    [Test]
    public void AHostCallingOffARoundInPlayEndsItWithNoWinner()
    {
        var r = VillageRounds.Playing(A, B);
        Assert.IsTrue(r.CallOff(S + 3.0));
        Assert.AreEqual(RoundPhase.Over, r.Phase);
        Assert.IsEmpty(r.Winners);
    }

    [Test]
    public void AFreshHaulDrawsTheRagFiveCentimetresAndTwoInTimeFifteen()
    {
        var alone = new TugOfWar(VillageRounds.PlayingLetGo(A, B));
        alone.Take(A, TugSide.Right, S);
        alone.Stroke(A, S + 1.0);
        Assert.AreEqual(0.05f, alone.Middle, 1e-5f);
        var pair = new TugOfWar(VillageRounds.PlayingLetGo(A, B, C));
        pair.Take(A, TugSide.Right, S);
        pair.Take(B, TugSide.Right, S);
        pair.Stroke(A, S + 1.0);
        pair.Stroke(B, S + 1.1);
        Assert.AreEqual(0.15f, pair.Middle, 1e-5f, "half as much again for each");
    }

    [Test]
    public void AHaulBeforeTheStartOrOffTheRopeOrAfterTheEndMovesNothing()
    {
        var round = new GameRound();
        round.Strike(A);
        round.Strike(B);
        var early = new TugOfWar(round);
        early.Take(A, TugSide.Right, 0.0);
        Assert.AreEqual(0f, early.Stroke(A, 1.0), "no round is playing yet");
        var tug = new TugOfWar(VillageRounds.PlayingLetGo(A, B, C));
        tug.Take(A, TugSide.Right, S);
        tug.Take(B, TugSide.Right, S);
        tug.Take(C, TugSide.Left, S);
        Assert.IsFalse(tug.Let(D, S + 1.0), "never on the rope");
        Assert.IsTrue(tug.Let(A, S + 1.0));
        Assert.IsFalse(tug.Let(A, S + 1.1), "already off it");
        Assert.AreEqual(0f, tug.Stroke(A, S + 1.5), "hands off the rope");
        Assert.AreEqual(0f, tug.Middle);
        Assert.IsFalse(tug.Step(S + 89.0));
        Assert.IsTrue(tug.Step(S + 90.0), "a minute and a half");
        Assert.AreEqual(0f, tug.Stroke(B, S + 91.0));
    }

    [Test]
    public void ASideWhoseHandsComeOffHalfASecondApartTumblesNobody()
    {
        var tug = new TugOfWar(VillageRounds.PlayingLetGo(A, B, C));
        tug.Take(A, TugSide.Left, S);
        tug.Take(B, TugSide.Left, S);
        tug.Take(C, TugSide.Right, S);
        tug.Let(A, S + 5.0);
        tug.Let(B, S + 5.5);
        Assert.AreEqual(TugEnd.Dropped, tug.Ended);
        Assert.IsFalse(tug.Tumbled(TugSide.Right));
        Assert.AreEqual(TugSide.Right, tug.Winner);
    }

    [Test]
    public void EachPlayerThrowsThreeCoconutsAndTheShyWaitsThreeSecondsForTheLast()
    {
        var round = VillageRounds.PlayingLetGo(A, B);
        var shy = new CoconutShy(round);
        double t = S;
        for (int k = 0; k < 3; k++)
        {
            Assert.IsTrue(shy.Throw(A, t += 1.0));
            Assert.IsTrue(shy.Throw(B, t += 1.0));
        }
        Assert.IsFalse(shy.Throw(A, t));
        Assert.IsFalse(shy.Step(t + 2.9));
        Assert.IsTrue(shy.Hit(2, B), "the last coconut lands");
        Assert.IsTrue(shy.Step(t + 3.0));
        CollectionAssert.AreEqual(new[] { B }, round.Winners);
        Assert.IsTrue(shy.Ended);
        Assert.IsFalse(shy.Hit(3, B), "the round is over");
        Assert.IsFalse(shy.Step(t + 9.0));
    }

    [Test]
    public void APlayerWhoLeavesTheCoconutShyIsNotWaitedFor()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C);
        var shy = new CoconutShy(round);
        shy.Throw(A, S + 1.0);
        Assert.AreEqual(B, shy.ToThrow);
        round.Leave(B, S + 2.0);
        Assert.AreEqual(C, shy.ToThrow);
        Assert.AreEqual(0, shy.Left(B));
    }

    [Test]
    public void ARacerWhoLeftOrARaceDecidedCannotBeWon()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C);
        var race = new BellRace(round);
        round.Leave(C, S + 5.0);
        Assert.AreEqual(BellStrike.Plain, race.Strike(C, S + 10.0), "the bell's own strike");
        Assert.IsFalse(race.Step(S + 11.0), "no one is home yet");
        race.Strike(A, S + 20.0);
        Assert.IsTrue(race.Step(S + 20.5));
        Assert.IsFalse(race.Step(S + 21.0), "decided once");
        race.Strike(B, S + 25.0);
        Assert.AreEqual(3, race.Tolls(A));
        Assert.AreEqual(1, race.Tolls(B));
    }

    [Test]
    public void ARoundCalledOffIsNotWonAtTheBell()
    {
        var round = VillageRounds.PlayingLetGo(A, B);
        var race = new BellRace(round);
        race.Strike(A, S + 20.0);
        round.CallOff(S + 20.2);
        Assert.IsFalse(race.Step(S + 21.0));
        Assert.IsFalse(race.Decided);
        Assert.AreEqual(0, round.Notches(A));
    }

    [Test]
    public void CastlesAreBuiltForFiveMinutesAndJudgedOnce()
    {
        var round = VillageRounds.PlayingLetGo(A, B);
        var contest = new SandcastleContest(round);
        Assert.IsTrue(contest.Building(S + 299.0));
        Assert.IsFalse(contest.Building(S + 300.0));
        var castles = new[] { new SandcastleContest.Castle { maker = A, stampedAt = S + 10.0, footY = 0.2f, standing = true } };
        Assert.IsTrue(contest.Step(S + 300.0, castles, 0f));
        Assert.IsTrue(contest.Judged);
        Assert.IsFalse(contest.Building(S + 200.0), "the round is over");
        Assert.AreEqual(1, round.Notches(A));
    }

    static HideAndSeek SoughtBy(GameRound round, params int[] hiders)
    {
        foreach (int h in hiders) round.Let(h);
        var game = new HideAndSeek(round);
        for (int k = 1; k < 30; k++) game.Step(S + k);
        Assert.AreEqual(SeekStage.Counting, game.Stage, "eyes shut to the thirtieth knock");
        Assert.AreEqual(29, game.CountKnock);
        game.Step(S + 30.0);
        Assert.AreEqual(SeekStage.Seeking, game.Stage);
        return game;
    }

    [Test]
    public void ASeekerCountsToThirtyAndNobodyIsHomeBeforeThat()
    {
        var game = SoughtBy(VillageRounds.Playing(A, B, C), B, C);
        Assert.IsFalse(game.HomeFree(B, S + 29.0));
        Assert.IsFalse(game.HomeFree(A, S + 40.0), "a seeker has no home to run to");
        Assert.IsTrue(game.HomeFree(B, S + 31.0));
        Assert.IsTrue(game.OutOfBounds(C, S + 32.0));
        game.Step(S + 33.0);
        Assert.AreEqual(-1, game.TaggedBy(C), "nobody tagged the one who went out of bounds");
    }

    [Test]
    public void AHiderWhoLeavesIsNotSoughtForeverAndASeekerWhoLeavesEndsTheHunt()
    {
        var round = VillageRounds.Playing(A, B, C, D);
        var game = SoughtBy(round, B, C, D);
        game.Tag(A, B, 1f, S + 40.0);
        game.Tag(A, C, 1f, S + 45.0);
        Assert.IsTrue(game.Step(S + 46.0));
        Assert.AreEqual(RoundPhase.Playing, round.Phase, "one still hides");
        round.Leave(D, S + 50.0);
        Assert.IsTrue(game.Step(S + 50.0));
        CollectionAssert.AreEqual(new[] { C }, round.Winners);

        var other = VillageRounds.Playing(A, B, C);
        var hunt = SoughtBy(other, B, C);
        other.Leave(A, S + 40.0);
        Assert.IsTrue(hunt.Step(S + 40.0));
        Assert.AreEqual(RoundPhase.Over, other.Phase);
        Assert.IsEmpty(other.Winners);
    }

    [Test]
    public void AHideAndSeekWhoseRoundIsNotPlayingDoesNothing()
    {
        var round = new GameRound();
        round.Strike(A);
        round.Strike(B);
        var game = new HideAndSeek(round);
        Assert.IsFalse(game.Step(100.0));
        Assert.AreEqual(SeekStage.Choosing, game.Stage);
        Assert.IsEmpty(game.Seekers);
    }

    static double Drum(DrumEcho echo, int player, double from, params int[] tones)
    {
        for (int k = 0; k < tones.Length; k++) Assert.IsTrue(echo.Strike(player, tones[k], from + 0.5 * k), $"stroke {k + 1}");
        return from + 0.5 * (tones.Length - 1);
    }

    [Test]
    public void FourSecondsOfQuietMakeALeaderAndAStrokeInItStartsTheQuietAgain()
    {
        var echo = new DrumEcho(VillageRounds.PlayingLetGo(A, B, C));
        Assert.IsFalse(echo.Strike(A, 0, S + 3.0));
        Assert.IsFalse(echo.Strike(B, 0, S + 6.0), "only three seconds since the last");
        Assert.AreEqual(-1, echo.Leader);
        Assert.IsTrue(echo.Strike(C, 0, S + 10.0));
        Assert.AreEqual(C, echo.Leader);
        Assert.IsFalse(echo.Strike(A, 0, S + 10.4), "the phrase is the leader's alone");
    }

    [Test]
    public void APhraseIsAtMostEightStrokes()
    {
        var echo = new DrumEcho(VillageRounds.PlayingLetGo(A, B, C));
        double last = Drum(echo, A, S + 4.0, 0, 1, 2, 3, 0, 1, 2, 3);
        Assert.IsFalse(echo.Strike(A, 0, last + 0.5));
        Assert.AreEqual(8, echo.Phrase.Count);
    }

    [Test]
    public void AfterAWrongEchoTheNextPlayerInRibbonOrderPlays()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C, D);
        var echo = new DrumEcho(round);
        double last = Drum(echo, A, S + 4.0, 0, 1);
        Assert.AreEqual(EchoHeard.Phrase, echo.Step(last + 2.0));
        last = Drum(echo, B, last + 2.5, 0, 2);
        Assert.AreEqual(EchoHeard.Out, echo.Step(last + 2.0));
        Assert.AreEqual(C, echo.In[echo.Turn]);
    }

    [Test]
    public void ADrummerWhoLeavesBeforeTheirTurnDoesNotCostTheOneDrumming()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C, D);
        var echo = new DrumEcho(round);
        double last = Drum(echo, A, S + 4.0, 0, 1);
        echo.Step(last + 2.0);
        last = Drum(echo, B, last + 2.5, 0, 1);
        Assert.AreEqual(EchoHeard.Passed, echo.Step(last + 2.0));
        Assert.AreEqual(C, echo.In[echo.Turn]);
        double from = last + 2.5;
        Assert.IsTrue(echo.Strike(C, 0, from));
        round.Leave(B, from + 0.1);
        echo.Step(from + 0.2);
        Assert.AreEqual(C, echo.In[echo.Turn], "still C's echo");
        Assert.IsTrue(echo.Strike(C, 1, from + 0.5));
        Assert.AreEqual(EchoHeard.Passed, echo.Step(from + 2.5));
        Assert.AreEqual(D, echo.In[echo.Turn]);
    }

    [Test]
    public void WhenTheLeaderLeavesTheNextRibbonLeads()
    {
        var round = VillageRounds.PlayingLetGo(A, B, C);
        var echo = new DrumEcho(round);
        double last = Drum(echo, A, S + 4.0, 0, 1);
        round.Leave(A, last + 0.1);
        Assert.AreEqual(EchoHeard.Out, echo.Step(last + 0.2));
        Assert.AreEqual(EchoStage.Waiting, echo.Stage);
        Assert.AreEqual(B, echo.Leader);
        Assert.IsEmpty(echo.Phrase);
        Assert.IsFalse(echo.Strike(C, 0, last + 1.0), "not C's to lead");
        Assert.IsTrue(echo.Strike(B, 0, last + 1.1));
    }

    [Test]
    public void TheDrumsAreSilentToAGameNotPlaying()
    {
        var round = new GameRound();
        round.Strike(A);
        round.Strike(B);
        Assert.IsFalse(new DrumEcho(round).Strike(A, 0, 50.0));
        var over = VillageRounds.PlayingLetGo(A, B);
        var echo = new DrumEcho(over);
        over.CallOff(S + 1.0);
        Assert.IsFalse(echo.Strike(A, 0, S + 9.0));
        Assert.AreEqual(EchoHeard.None, echo.Step(S + 9.0));
        Assert.AreEqual(EchoStage.Ended, echo.Stage);
    }

    [Test]
    public void EitherSideOfMuTorereCanWinByBlockingTheOther()
    {
        const int e = GameBoard.Empty, black = 1, white = 2;
        var blocked = new MuTorere(new[] { e, black, white, white, white, white, black, black, black }, 1);
        Assert.IsTrue(blocked.Over);
        CollectionAssert.AreEqual(new[] { 0 }, blocked.Winners);
    }

    [Test]
    public void EachBoardShowsItsPlayersWhereTheStonesLieAndWhoseTurnItIs()
    {
        var morris = new Morris();
        morris.Play(0, new BoardMove(4));
        var seen = morris.SeenBy(1);
        Assert.AreEqual(GameBoard.StoneOf(0), seen[4]);
        Assert.AreEqual(1, seen[Morris.MoverCell]);
        Assert.AreEqual(8, seen[Morris.HandCell], "eight left to lay");

        var konane = new Konane();
        konane.Play(0, new BoardMove(0));
        seen = konane.SeenBy(1);
        Assert.AreEqual(GameBoard.Empty, seen[0]);
        Assert.AreEqual(1, seen[36], "white's turn");
        Assert.AreEqual((int)Konane.Phase.WhiteLifts, seen[37]);
        konane.Play(1, new BoardMove(1));
        Assert.AreEqual(0, konane.SeenBy(0)[36], "black's turn");
        Assert.AreEqual((int)Konane.Phase.Jumping, konane.SeenBy(0)[37]);
    }

    [Test]
    public void TheTallyTableShowsThePrizeAtStakeAndThatTheGameIsOver()
    {
        var game = new Goofspiel(2, new[] { 13, 1, 12, 2, 11, 3, 10, 4, 9, 5, 8, 6, 7 });
        Assert.AreEqual(13, game.SeenBy(0)[1]);
        Assert.AreEqual(0, game.SeenBy(0)[3]);
        for (int r = 1; r <= Goofspiel.Turns; r++)
        {
            game.Play(0, new BoardMove(r));
            game.Play(1, new BoardMove(r));
        }
        Assert.AreEqual(1, game.SeenBy(0)[3]);
        Assert.AreEqual(0, game.SeenBy(0)[1], "nothing left to play for");
    }

    [Test]
    public void AMorrisPlayerHemmedInLosesForWantOfAMoveNotForWantOfStones()
    {
        var points = new int[Morris.Points];
        foreach (int p in new[] { 0, 1, 2, 9 }) points[p] = GameBoard.StoneOf(0);
        foreach (int p in new[] { 4, 14, 21, 10 }) points[p] = GameBoard.StoneOf(1);
        var hemmed = new Morris(points, 0, 0, 0);
        Assert.IsTrue(hemmed.Over);
        Assert.AreEqual(Morris.End.NoMove, hemmed.Ended);
        CollectionAssert.AreEqual(new[] { 1 }, hemmed.Winners);
    }

    static int T(Suit suit, int rank) => Cards.Of(suit, rank);

    static Casino Table(int[] hand0, int[] hand1, params int[] mat) => new Casino(2, 1, new[] { hand0, hand1 }, mat, 0);

    [Test]
    public void ABuildIsRefusedToAPlayerWithNoTallyLeftToTakeIt()
    {
        var without = Table(new[] { T(Suit.Bird, 3), T(Suit.Fish, 6) }, new[] { T(Suit.Star, 8), T(Suit.Star, 1) }, T(Suit.Fish, 5));
        Assert.IsFalse(without.Legal(0, Casino.Build(0, 8, 0b1)), "3 on 5 makes 8, and no 8 is held");
        var with = Table(new[] { T(Suit.Bird, 3), T(Suit.Fish, 8) }, new[] { T(Suit.Star, 8), T(Suit.Star, 1) }, T(Suit.Fish, 5));
        Assert.IsTrue(with.Legal(0, Casino.Build(0, 8, 0b1)));
    }

    [Test]
    public void AHandIsShownEveryPileItCanTakeTheFirstOnTheMatToo()
    {
        var table = Table(new[] { T(Suit.Bird, 7), T(Suit.Fish, 4) }, new[] { T(Suit.Star, 8), T(Suit.Star, 1) }, T(Suit.Fish, 7), T(Suit.Star, 4));
        var choices = new List<BoardMove>();
        table.Choices(0, choices);
        CollectionAssert.Contains(choices, Casino.Take(0, 0b01));
        CollectionAssert.Contains(choices, Casino.Take(1, 0b10));
        foreach (var move in choices) Assert.IsTrue(table.Legal(0, move), move.ToString());
    }

    [Test]
    public void ClearingTheMatIsASweepOnTheLastPlayOfADealButNotOfTheRound()
    {
        int atADealsEnd = 0;
        var choices = new List<BoardMove>();
        for (int game = 0; game < 400; game++)
        {
            var c = new Casino(2, 0, Cards.Shuffled(game, game, 1 + game % 51));
            var swept = new int[2];
            while (!c.Over)
            {
                int player = c.Mover;
                c.Choices(player, choices);
                int most = 0;
                for (int k = 1; k < choices.Count; k++)
                    if (Casino.KindOf(choices[k]) == Casino.Kind.Take && (Casino.KindOf(choices[most]) != Casino.Kind.Take || choices[k].B > choices[most].B)) most = k;
                bool takes = Casino.KindOf(choices[most]) == Casino.Kind.Take, lastOfDeal = c.Hand(0).Count + c.Hand(1).Count == 1;
                Assert.IsTrue(c.Play(player, choices[most]));
                if (!takes || c.Over || c.Mat.Count > 0) continue;
                swept[player]++;
                if (lastOfDeal) atADealsEnd++;
            }
            Assert.AreEqual((swept[0], swept[1]), (c.Sweeps(0), c.Sweeps(1)), $"game {game}");
            Assert.IsEmpty(c.Mat, "the round over, the mat is cleared");
        }
        Assert.Greater(atADealsEnd, 0);
    }

    [Test]
    public void CasinoIsForTwoToFour()
    {
        Assert.Throws<System.ArgumentException>(() => new Casino(1, 0, Cards.Fresh()));
        Assert.Throws<System.ArgumentException>(() => new Casino(5, 0, Cards.Fresh()));
    }

    [Test]
    public void TheMostTalliesAreThreePointsTheTenOfShellsTwoAndTheRestOneEach()
    {
        var all = Table(new[] { T(Suit.Shell, 10) }, new[] { T(Suit.Fish, 2) }, T(Suit.Bird, 10), T(Suit.Fish, 1));
        all.Play(0, Casino.Take(0, 0b01));
        all.Play(1, Casino.Trail(0));
        Assert.AreEqual((8, 0), (all.Points(0), all.Points(1)), "most tallies 3, most fish 1, the ten 2, the two 1, a one 1");
        var shared = Table(new[] { T(Suit.Shell, 10) }, new[] { T(Suit.Fish, 1) }, T(Suit.Bird, 10), T(Suit.Star, 1));
        shared.Play(0, Casino.Take(0, 0b01));
        shared.Play(1, Casino.Take(0, 0b1));
        Assert.AreEqual((2, 3), (shared.Points(0), shared.Points(1)), "the ten 2; most fish 1 and two ones");
        var sweep = Table(new[] { T(Suit.Star, 9), T(Suit.Star, 3) }, new[] { T(Suit.Bird, 7), T(Suit.Bird, 8) }, T(Suit.Bird, 9));
        sweep.Play(0, Casino.Take(0, 0b1));
        sweep.Play(1, Casino.Trail(0));
        sweep.Play(0, Casino.Trail(0));
        sweep.Play(1, Casino.Trail(0));
        Assert.AreEqual((4, 0), (sweep.Points(0), sweep.Points(1)), "most tallies 3 and a sweep 1");
    }
}
