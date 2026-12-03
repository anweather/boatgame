// The game board's rules (G12's core): every game answers the one interface the same way: a refused move changes nothing, only the player to move may move, the end has winners and a tie is more than one; and the fixed players the games' 10,000-game tests play with.
using System;
using System.Collections.Generic;
using NUnit.Framework;

public static class FixedPlayers
{
    public const int GamesEach = 10000;

    public static BoardMove Pick(IGameBoard board, int player, int game, List<BoardMove> choices)
    {
        board.Choices(player, choices);
        if (choices.Count == 0) return new BoardMove(-1);
        return choices[(int)(((long)game * 7 + (long)board.Played * 3 + player) % choices.Count)];
    }

    public static int PlayOut(IGameBoard board, int game, int most)
    {
        var choices = new List<BoardMove>();
        int moves = 0;
        while (!board.Over && moves < most)
        {
            bool moved = false;
            for (int p = 0; p < board.Players && !board.Over; p++)
            {
                if (!board.ToMove(p)) continue;
                var m = Pick(board, p, game, choices);
                Assert.IsTrue(board.Play(p, m), $"game {game}: the move chosen from the choices, {m}, was refused");
                moves++;
                moved = true;
            }
            Assert.IsTrue(moved || board.Over, $"game {game}: no one to move and not over");
        }
        return moves;
    }

    public static int MostToEnd(Func<int, IGameBoard> make, int most, out int ties)
    {
        int longest = 0;
        ties = 0;
        for (int g = 0; g < GamesEach; g++)
        {
            var board = make(g);
            int moves = PlayOut(board, g, most);
            Assert.IsTrue(board.Over, $"game {g} not over after {moves} moves");
            Assert.IsTrue(board.Winners.Count >= 1, $"game {g} over with no winner");
            if (board.Winners.Count > 1) ties++;
            longest = Math.Max(longest, moves);
        }
        return longest;
    }
}

public class GameBoardTests
{
    static IEnumerable<IGameBoard> Fresh()
    {
        yield return new Congkak();
        yield return new MuTorere();
        yield return new Konane();
        yield return new Konane(Konane.Large);
        yield return new Morris();
        yield return new Casino(2, 0, Cards.Shuffled(1, 100.0, 7));
        yield return new Goofspiel(2);
    }

    [Test]
    public void ARefusedMoveChangesNothingAndOnlyTheMoverMoves()
    {
        var choices = new List<BoardMove>();
        foreach (var board in Fresh())
        {
            var name = board.GetType().Name;
            var before = board.SeenBy(GameBoard.Everyone);
            Assert.IsFalse(board.Play(0, new BoardMove(999, 999)), name);
            Assert.IsFalse(board.Play(0, new BoardMove(-5)), name);
            Assert.AreEqual(before, board.SeenBy(GameBoard.Everyone), name);
            Assert.AreEqual(0, board.Played, name);
            Assert.IsFalse(board.Over, name);
            Assert.IsEmpty(board.Winners, name);
            for (int p = 0; p < board.Players; p++)
            {
                board.Choices(p, choices);
                Assert.AreEqual(board.ToMove(p), choices.Count > 0, $"{name}: player {p}'s choices and whose turn agree");
                foreach (var m in choices) Assert.IsTrue(board.Legal(p, m), $"{name}: {m}");
            }
        }
    }

    [Test]
    public void AnOverBoardRefusesEveryMove()
    {
        foreach (var board in Fresh())
        {
            FixedPlayers.PlayOut(board, 3, 100000);
            Assert.IsTrue(board.Over);
            var choices = new List<BoardMove>();
            for (int p = 0; p < board.Players; p++)
            {
                Assert.IsFalse(board.ToMove(p));
                board.Choices(p, choices);
                Assert.IsEmpty(choices);
            }
        }
    }

    [Test]
    public void BestListsEveryTiedPlayer()
    {
        CollectionAssert.AreEqual(new[] { 1 }, GameBoard.Best(new[] { 3, 5, 4 }));
        CollectionAssert.AreEqual(new[] { 0, 2 }, GameBoard.Best(new[] { 5, 4, 5 }));
    }
}
