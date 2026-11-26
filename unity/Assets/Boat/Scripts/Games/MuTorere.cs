using System.Collections.Generic;

// Mū tōrere's rules (G17), the Māori game of the eight-pointed star: eight points round its rim and the middle, four stones each on four points side by side, one place always empty. A stone moves to the empty point next to it, into the middle only when it stands next to one of the other's stones, and out of the middle to any empty point; the player who can't move loses, and a position come round a third time is a tie.
public sealed class MuTorere : IGameBoard
{
    public const int Rim = 8, Middle = Rim, Points = Rim + 1, StonesEach = 4, Sides = 2;
    public const int MoverCell = Points, BoardLength = Points + 1, TieAtRepeat = 3;

    readonly int[] points = new int[Points];
    readonly List<int> winners = new List<int>();
    readonly BoardRepeats repeats = new BoardRepeats();

    public int Mover { get; private set; }
    public int Players => Sides;
    public int Played { get; private set; }
    public bool Over { get; private set; }
    public IReadOnlyList<int> Winners => winners;

    public MuTorere()
    {
        for (int i = 0; i < Rim; i++) points[i] = GameBoard.StoneOf(i / StonesEach);
        repeats.Count(Position());
    }

    public MuTorere(int[] start, int mover)
    {
        System.Array.Copy(start, points, Points);
        Mover = mover;
        repeats.Count(Position());
        CheckBlocked();
    }

    public int this[int point] => points[point];

    public static bool Beside(int a, int b) => a < Rim && b < Rim && ((a - b + Rim) % Rim == 1 || (b - a + Rim) % Rim == 1);

    public bool ToMove(int player) => !Over && player == Mover;

    public bool Legal(int player, BoardMove move)
    {
        if (!ToMove(player) || move.Single) return false;
        int from = move.A;
        long to = move.B;
        if (from < 0 || from >= Points || to < 0 || to >= Points || from == to) return false;
        if (points[from] != GameBoard.StoneOf(player) || points[to] != GameBoard.Empty) return false;
        if (from == Middle) return true;
        if (to == Middle) return NextToOther(from, player);
        return Beside(from, (int)to);
    }

    public bool Play(int player, BoardMove move)
    {
        if (!Legal(player, move)) return false;
        points[(int)move.B] = points[move.A];
        points[move.A] = GameBoard.Empty;
        Played++;
        Mover = 1 - Mover;
        if (repeats.Count(Position()) >= TieAtRepeat)
        {
            Over = true;
            winners.AddRange(GameBoard.All(Sides));
            return true;
        }
        CheckBlocked();
        return true;
    }

    public void Choices(int player, List<BoardMove> into)
    {
        into.Clear();
        if (!ToMove(player)) return;
        for (int from = 0; from < Points; from++)
            for (int to = 0; to < Points; to++)
            {
                var m = new BoardMove(from, to);
                if (Legal(player, m)) into.Add(m);
            }
    }

    public int[] SeenBy(int player)
    {
        var seen = new int[BoardLength];
        System.Array.Copy(points, seen, Points);
        seen[MoverCell] = Mover;
        return seen;
    }

    bool NextToOther(int rim, int player)
    {
        int other = GameBoard.StoneOf(1 - player);
        return points[(rim + 1) % Rim] == other || points[(rim + Rim - 1) % Rim] == other;
    }

    long Position()
    {
        long key = Mover;
        for (int i = 0; i < Points; i++) key = key * 3 + points[i];
        return key;
    }

    void CheckBlocked()
    {
        var moves = new List<BoardMove>();
        Choices(Mover, moves);
        if (moves.Count > 0) return;
        Over = true;
        winners.Add(1 - Mover);
    }
}
