using System.Collections.Generic;

// Kōnane's rules (G19), the Hawaiian game of lava and coral stones: a square board (6 by 6, or 8 by 8 for a longer game) full of stones in alternating colours. Black (the first player, on the squares whose row and column add to an even number) lifts one of its stones from the middle or a corner, white one of its own beside that gap; then every move jumps a stone of the other's beside it, not on a slant, into the empty place beyond, and may jump on in the same straight line, never turning. Every move takes; whoever can't move loses, so there is no tie. A move is the stone's place and where it lands; a lift is the place alone.
public sealed class Konane : IGameBoard
{
    public const int Small = 6, Large = 8, Sides = 2, Black = 0, White = 1;

    public enum Phase { BlackLifts, WhiteLifts, Jumping }

    static readonly int[] RowStep = { -1, 1, 0, 0 };
    static readonly int[] ColumnStep = { 0, 0, -1, 1 };

    readonly int[] cells;
    readonly List<int> winners = new List<int>();

    public int Size { get; }
    public int Cells => Size * Size;
    public int MoverCell => Cells;
    public int PhaseCell => Cells + 1;
    public int BoardLength => Cells + 2;
    public Phase Now { get; private set; }
    public int Mover { get; private set; }
    public int Players => Sides;
    public int Played { get; private set; }
    public bool Over { get; private set; }
    public IReadOnlyList<int> Winners => winners;

    public Konane(int size = Small)
    {
        if (size < 4 || size % 2 != 0) throw new System.ArgumentException("an even size of 4 or more", nameof(size));
        Size = size;
        cells = new int[Cells];
        for (int r = 0; r < Size; r++)
            for (int c = 0; c < Size; c++) cells[At(r, c)] = GameBoard.StoneOf(ColourOf(r, c));
    }

    public Konane(int size, int[] start, int mover) : this(size)
    {
        System.Array.Copy(start, cells, Cells);
        Now = Phase.Jumping;
        Mover = mover;
        CheckBlocked();
    }

    public int At(int row, int column) => row * Size + column;

    public static int ColourOf(int row, int column) => (row + column) % 2 == 0 ? Black : White;

    public int this[int cell] => cells[cell];

    public bool ToMove(int player) => !Over && player == Mover;

    public bool Legal(int player, BoardMove move)
    {
        if (!ToMove(player)) return false;
        int from = move.A;
        if (from < 0 || from >= Cells || cells[from] != GameBoard.StoneOf(player)) return false;
        if (Now != Phase.Jumping) return move.Single && Liftable(from);
        return !move.Single && Captures(from, move.B) > 0;
    }

    public bool Play(int player, BoardMove move)
    {
        if (!Legal(player, move)) return false;
        if (Now != Phase.Jumping)
        {
            cells[move.A] = GameBoard.Empty;
            Now = Now == Phase.BlackLifts ? Phase.WhiteLifts : Phase.Jumping;
        }
        else
        {
            int from = move.A, to = (int)move.B;
            int dr = System.Math.Sign(to / Size - from / Size), dc = System.Math.Sign(to % Size - from % Size);
            int step = dr * Size + dc;
            for (int at = from + step; at - step != to; at += 2 * step) cells[at] = GameBoard.Empty;
            cells[to] = cells[from];
            cells[from] = GameBoard.Empty;
        }
        Played++;
        Mover = 1 - Mover;
        CheckBlocked();
        return true;
    }

    public void Choices(int player, List<BoardMove> into)
    {
        into.Clear();
        if (!ToMove(player)) return;
        for (int from = 0; from < Cells; from++)
        {
            if (cells[from] != GameBoard.StoneOf(player)) continue;
            if (Now != Phase.Jumping)
            {
                if (Liftable(from)) into.Add(new BoardMove(from));
                continue;
            }
            int r = from / Size, c = from % Size;
            for (int d = 0; d < RowStep.Length; d++)
                for (int k = 2; ; k += 2)
                {
                    int tr = r + RowStep[d] * k, tc = c + ColumnStep[d] * k;
                    if (tr < 0 || tr >= Size || tc < 0 || tc >= Size) break;
                    if (Captures(from, At(tr, tc)) == 0) break;
                    into.Add(new BoardMove(from, At(tr, tc)));
                }
        }
    }

    public int[] SeenBy(int player)
    {
        var seen = new int[BoardLength];
        System.Array.Copy(cells, seen, Cells);
        seen[MoverCell] = Mover;
        seen[PhaseCell] = (int)Now;
        return seen;
    }

    public int Captures(int from, long to)
    {
        if (to < 0 || to >= Cells || to == from || cells[to] != GameBoard.Empty) return 0;
        int fr = from / Size, fc = from % Size, tr = (int)to / Size, tc = (int)to % Size;
        if (fr != tr && fc != tc) return 0;
        int length = System.Math.Abs(tr - fr) + System.Math.Abs(tc - fc);
        if (length % 2 != 0) return 0;
        int step = System.Math.Sign(tr - fr) * Size + System.Math.Sign(tc - fc);
        int other = GameBoard.StoneOf(1 - GameBoard.OwnerOf(cells[from]));
        for (int k = 1; k <= length; k++)
        {
            int at = from + step * k;
            if (cells[at] != (k % 2 == 1 ? other : GameBoard.Empty)) return 0;
        }
        return length / 2;
    }

    bool Liftable(int cell)
    {
        int r = cell / Size, c = cell % Size;
        if (Now == Phase.BlackLifts)
        {
            bool corner = (r == 0 || r == Size - 1) && (c == 0 || c == Size - 1);
            bool middle = (r == Size / 2 - 1 || r == Size / 2) && (c == Size / 2 - 1 || c == Size / 2);
            return corner || middle;
        }
        for (int d = 0; d < RowStep.Length; d++)
        {
            int nr = r + RowStep[d], nc = c + ColumnStep[d];
            if (nr >= 0 && nr < Size && nc >= 0 && nc < Size && cells[At(nr, nc)] == GameBoard.Empty) return true;
        }
        return false;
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
