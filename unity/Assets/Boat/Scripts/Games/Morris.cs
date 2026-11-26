using System.Collections.Generic;

// Nine men's morris's rules (G21), the sailors' game carved in ships' timbers: 24 points on three squares joined at their middles; nine stones each, laid one a turn, then moved along a line to the empty point next; three in a row (a mill) takes one of the other's stones, never one in a mill unless all of theirs are; with three left a stone may fly to any empty point. A player left with two stones, or with no move, loses; fifty moves without a mill, or a position come round a third time, is a tie. A lay and a take are the point alone, a move the point and where it goes.
public sealed class Morris : IGameBoard
{
    public const int Points = 24, StonesEach = 9, Sides = 2, FlyAt = 3, LoseBelow = 3;
    public const int MovesWithoutMillForTie = 50, TieAtRepeat = 3;
    public const int MoverCell = Points, HandCell = Points + 1, TakeCell = Points + 3, BoardLength = Points + 4;

    public static readonly int[][] Lines =
    {
        new[] { 1, 9 }, new[] { 0, 2, 4 }, new[] { 1, 14 },
        new[] { 4, 10 }, new[] { 1, 3, 5, 7 }, new[] { 4, 13 },
        new[] { 7, 11 }, new[] { 4, 6, 8 }, new[] { 7, 12 },
        new[] { 0, 10, 21 }, new[] { 3, 9, 11, 18 }, new[] { 6, 10, 15 },
        new[] { 8, 13, 17 }, new[] { 5, 12, 14, 20 }, new[] { 2, 13, 23 },
        new[] { 11, 16 }, new[] { 15, 17, 19 }, new[] { 12, 16 },
        new[] { 10, 19 }, new[] { 16, 18, 20, 22 }, new[] { 13, 19 },
        new[] { 9, 22 }, new[] { 19, 21, 23 }, new[] { 14, 22 },
    };

    public static readonly int[][] Mills =
    {
        new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 6, 7, 8 }, new[] { 9, 10, 11 },
        new[] { 12, 13, 14 }, new[] { 15, 16, 17 }, new[] { 18, 19, 20 }, new[] { 21, 22, 23 },
        new[] { 0, 9, 21 }, new[] { 3, 10, 18 }, new[] { 6, 11, 15 }, new[] { 1, 4, 7 },
        new[] { 16, 19, 22 }, new[] { 8, 12, 17 }, new[] { 5, 13, 20 }, new[] { 2, 14, 23 },
    };

    public enum End { None, TwoLeft, NoMove, FiftyMoves, Repeat }

    readonly int[] points = new int[Points];
    readonly int[] inHand = { StonesEach, StonesEach };
    readonly int[] onBoard = new int[Sides];
    readonly List<int> winners = new List<int>();
    readonly BoardRepeats repeats = new BoardRepeats();

    public int Mover { get; private set; }
    public bool MustTake { get; private set; }
    public int SinceMill { get; private set; }
    public End Ended { get; private set; }
    public int Players => Sides;
    public int Played { get; private set; }
    public bool Over { get; private set; }
    public IReadOnlyList<int> Winners => winners;

    public Morris()
    {
        repeats.Count(Position());
    }

    public Morris(int[] start, int handOf0, int handOf1, int mover, int sinceMill = 0)
    {
        SinceMill = sinceMill;
        System.Array.Copy(start, points, Points);
        inHand[0] = handOf0;
        inHand[1] = handOf1;
        Mover = mover;
        Count();
        repeats.Count(Position());
        CheckEnd();
    }

    public int this[int point] => points[point];

    public int InHand(int player) => inHand[player];

    public int OnBoard(int player) => onBoard[player];

    void Count()
    {
        onBoard[0] = onBoard[1] = 0;
        for (int i = 0; i < Points; i++) if (points[i] != GameBoard.Empty) onBoard[GameBoard.OwnerOf(points[i])]++;
    }

    public bool InMill(int point)
    {
        int stone = points[point];
        if (stone == GameBoard.Empty) return false;
        foreach (var mill in Mills)
            if (System.Array.IndexOf(mill, point) >= 0 && points[mill[0]] == stone && points[mill[1]] == stone && points[mill[2]] == stone) return true;
        return false;
    }

    public bool ToMove(int player) => !Over && player == Mover;

    public bool Legal(int player, BoardMove move)
    {
        if (!ToMove(player)) return false;
        int a = move.A;
        if (a < 0 || a >= Points) return false;
        if (MustTake) return move.Single && Takeable(a, 1 - player);
        if (inHand[player] > 0) return move.Single && points[a] == GameBoard.Empty;
        if (move.Single || points[a] != GameBoard.StoneOf(player)) return false;
        long to = move.B;
        if (to < 0 || to >= Points || points[to] != GameBoard.Empty) return false;
        return OnBoard(player) == FlyAt || System.Array.IndexOf(Lines[a], (int)to) >= 0;
    }

    public bool Play(int player, BoardMove move)
    {
        if (!Legal(player, move)) return false;
        Played++;
        if (MustTake)
        {
            points[move.A] = GameBoard.Empty;
            onBoard[1 - player]--;
            MustTake = false;
            EndTurn();
            return true;
        }
        int landed = move.A;
        if (inHand[player] > 0)
        {
            inHand[player]--;
            points[landed] = GameBoard.StoneOf(player);
            onBoard[player]++;
        }
        else
        {
            landed = (int)move.B;
            points[landed] = points[move.A];
            points[move.A] = GameBoard.Empty;
        }
        if (InMill(landed))
        {
            SinceMill = 0;
            if (OnBoard(1 - player) > 0)
            {
                MustTake = true;
                return true;
            }
        }
        else SinceMill++;
        EndTurn();
        return true;
    }

    public void Choices(int player, List<BoardMove> into)
    {
        into.Clear();
        if (!ToMove(player)) return;
        for (int a = 0; a < Points; a++)
        {
            if (MustTake || inHand[player] > 0)
            {
                if (Legal(player, new BoardMove(a))) into.Add(new BoardMove(a));
                continue;
            }
            if (points[a] != GameBoard.StoneOf(player)) continue;
            for (int to = 0; to < Points; to++)
                if (points[to] == GameBoard.Empty && (OnBoard(player) == FlyAt || System.Array.IndexOf(Lines[a], to) >= 0)) into.Add(new BoardMove(a, to));
        }
    }

    public int[] SeenBy(int player)
    {
        var seen = new int[BoardLength];
        System.Array.Copy(points, seen, Points);
        seen[MoverCell] = Mover;
        seen[HandCell] = inHand[0];
        seen[HandCell + 1] = inHand[1];
        seen[TakeCell] = MustTake ? 1 : 0;
        return seen;
    }

    bool HasMove(int player)
    {
        if (inHand[player] > 0) return true;
        for (int a = 0; a < Points; a++)
        {
            if (points[a] != GameBoard.StoneOf(player)) continue;
            if (OnBoard(player) == FlyAt) return true;
            foreach (int to in Lines[a]) if (points[to] == GameBoard.Empty) return true;
        }
        return false;
    }

    bool Takeable(int point, int owner)
    {
        if (points[point] != GameBoard.StoneOf(owner)) return false;
        if (!InMill(point)) return true;
        for (int i = 0; i < Points; i++)
            if (points[i] == GameBoard.StoneOf(owner) && !InMill(i)) return false;
        return true;
    }

    void EndTurn()
    {
        Mover = 1 - Mover;
        int seen = repeats.Count(Position());
        if (CheckEnd()) return;
        if (SinceMill >= MovesWithoutMillForTie || seen >= TieAtRepeat)
        {
            Ended = SinceMill >= MovesWithoutMillForTie ? End.FiftyMoves : End.Repeat;
            Over = true;
            winners.AddRange(GameBoard.All(Sides));
        }
    }

    bool CheckEnd()
    {
        if (OnBoard(Mover) + inHand[Mover] >= LoseBelow && HasMove(Mover)) return false;
        Ended = OnBoard(Mover) + inHand[Mover] < LoseBelow ? End.TwoLeft : End.NoMove;
        Over = true;
        winners.Add(1 - Mover);
        return true;
    }

    long Position()
    {
        long key = 0;
        for (int i = 0; i < Points; i++) key = key * 3 + points[i];
        return ((key * (StonesEach + 1) + inHand[0]) * (StonesEach + 1) + inHand[1]) * Sides + Mover;
    }
}
