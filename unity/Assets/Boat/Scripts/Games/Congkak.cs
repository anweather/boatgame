using System.Collections.Generic;

// Congkak's rules (G13), the island seafarers' shell game made simpler: two sides of seven pits and a store each, seven shells a pit; a move lifts a pit of your side and sows a shell a pit round the board, past the other's store; the last shell in your store goes again, in a pit with shells lifts them and sows on (the relay), in your own empty pit takes it and the pit opposite, elsewhere ends the turn. The round ends when the player to move has no shells, the rest going to their side's store; the fuller store wins, an even split ties. Path is the last move shell by shell, for drawing it.
public sealed class Congkak : IGameBoard
{
    public const int PitsASide = 7, ShellsAPit = 7, Sides = 2;
    public const int CellsASide = PitsASide + 1, Cells = CellsASide * Sides, MoverCell = Cells, BoardLength = Cells + 1;
    public const int Shells = PitsASide * ShellsAPit * Sides;
    public const int TurnsAtMost = 2000, DropsATurnAtMost = 100000;

    public enum Step { Lift, Drop, Take, Again, Sweep }

    public readonly struct Sowing
    {
        public readonly Step step;
        public readonly int pit, shells;

        public Sowing(Step step, int pit, int shells)
        {
            this.step = step;
            this.pit = pit;
            this.shells = shells;
        }
    }

    readonly int[] cells = new int[Cells];
    readonly List<int> winners = new List<int>();
    readonly List<Sowing> path = new List<Sowing>();

    public int Mover { get; private set; }
    public int Players => Sides;
    public int Played { get; private set; }
    public bool Over { get; private set; }
    public IReadOnlyList<int> Winners => winners;
    public IReadOnlyList<Sowing> Path => path;

    public Congkak()
    {
        for (int s = 0; s < Sides; s++)
            for (int i = 0; i < PitsASide; i++) cells[Pit(s, i)] = ShellsAPit;
    }

    public Congkak(int[] start, int mover)
    {
        System.Array.Copy(start, cells, Cells);
        Mover = mover;
        CheckEnd();
    }

    public static int Pit(int side, int i) => side * CellsASide + i;

    public static int Store(int side) => side * CellsASide + PitsASide;

    public static int SideOf(int cell) => cell / CellsASide;

    public static bool IsStore(int cell) => cell % CellsASide == PitsASide;

    public static int Opposite(int pit) => 2 * PitsASide - pit;

    public int this[int cell] => cells[cell];

    public bool ToMove(int player) => !Over && player == Mover;

    public bool Legal(int player, BoardMove move)
    {
        if (!ToMove(player) || !move.Single) return false;
        int pit = move.A;
        return pit >= 0 && pit < Cells && !IsStore(pit) && SideOf(pit) == player && cells[pit] > 0;
    }

    public bool Play(int player, BoardMove move)
    {
        if (!Legal(player, move)) return false;
        path.Clear();
        int at = move.A, hand = Lift(at), drops = 0;
        bool again = false;
        while (hand > 0 && drops < DropsATurnAtMost)
        {
            at = Next(at, player);
            cells[at]++;
            hand--;
            drops++;
            path.Add(new Sowing(Step.Drop, at, 1));
            if (hand > 0) continue;
            if (at == Store(player)) { again = true; path.Add(new Sowing(Step.Again, at, 0)); }
            else if (cells[at] > 1) hand = Lift(at);
            else if (SideOf(at) == player) Take(at, player);
        }
        Played++;
        if (!again) Mover = 1 - Mover;
        CheckEnd();
        return true;
    }

    public void Choices(int player, List<BoardMove> into)
    {
        into.Clear();
        if (!ToMove(player)) return;
        for (int i = 0; i < PitsASide; i++)
            if (cells[Pit(player, i)] > 0) into.Add(new BoardMove(Pit(player, i)));
    }

    public int[] SeenBy(int player)
    {
        var seen = new int[BoardLength];
        System.Array.Copy(cells, seen, Cells);
        seen[MoverCell] = Mover;
        return seen;
    }

    public int OnSide(int side)
    {
        int n = 0;
        for (int i = 0; i < PitsASide; i++) n += cells[Pit(side, i)];
        return n;
    }

    int Lift(int pit)
    {
        int n = cells[pit];
        cells[pit] = 0;
        path.Add(new Sowing(Step.Lift, pit, n));
        return n;
    }

    void Take(int pit, int player)
    {
        int n = cells[pit] + cells[Opposite(pit)];
        cells[pit] = 0;
        cells[Opposite(pit)] = 0;
        cells[Store(player)] += n;
        path.Add(new Sowing(Step.Take, pit, n));
    }

    static int Next(int cell, int player)
    {
        int next = (cell + 1) % Cells;
        return next == Store(1 - player) ? (next + 1) % Cells : next;
    }

    void CheckEnd()
    {
        if (Over || (OnSide(Mover) > 0 && Played < TurnsAtMost)) return;
        for (int s = 0; s < Sides; s++)
        {
            int n = OnSide(s);
            for (int i = 0; i < PitsASide; i++) cells[Pit(s, i)] = 0;
            cells[Store(s)] += n;
            if (n > 0) path.Add(new Sowing(Step.Sweep, Store(s), n));
        }
        Over = true;
        winners.AddRange(GameBoard.Best(new[] { cells[Store(0)], cells[Store(1)] }));
    }
}
