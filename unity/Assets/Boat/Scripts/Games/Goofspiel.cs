using System.Collections.Generic;

// Goofspiel's rules (D40), the tally game of pure strategy with no shuffle: each player holds the same thirteen tallies, 1 to 13, and thirteen prize tallies of the star suit lie face up in a row, smallest first or in the order the last loser chose. Each turn every player lays one tally face down at once; when all have laid they turn together, and the highest alone takes the prize and any that rolled on to it; a tie for the highest rolls the prize on to the next turn, and what rolls past the last is lost. The most prize points win, a tie shared. A move is the rank laid; the host keeps a laid tally hidden from the others until all have laid.
public sealed class Goofspiel : IGameBoard
{
    public const int PlayersLeast = 2, PlayersMost = 3, Turns = Cards.Ranks;
    public const Suit PrizeSuit = Suit.Star;
    public const int Header = 4, EachPlayer = 4;

    static readonly Suit[] HandSuits = { Suit.Fish, Suit.Shell, Suit.Bird };

    readonly int[] prizes;
    readonly int[] held;
    readonly int[] laid;
    readonly int[] shown;
    readonly int[] points;
    readonly List<int> winners = new List<int>();

    public int Players { get; }
    public int Turn { get; private set; }
    public int RolledOn { get; private set; }
    public int Played { get; private set; }
    public bool Over { get; private set; }
    public IReadOnlyList<int> Winners => winners;

    public Goofspiel(int players, int[] prizeOrder = null)
    {
        if (players < PlayersLeast || players > PlayersMost) throw new System.ArgumentException("two or three players", nameof(players));
        Players = players;
        prizes = prizeOrder != null ? (int[])prizeOrder.Clone() : Ascending();
        if (!IsOrder(prizes)) throw new System.ArgumentException("each rank 1 to 13 once", nameof(prizeOrder));
        held = new int[players];
        laid = new int[players];
        shown = new int[players];
        points = new int[players];
        for (int p = 0; p < players; p++)
        {
            held[p] = (1 << Turns) - 1;
            laid[p] = Cards.NoTally;
            shown[p] = Cards.NoTally;
        }
    }

    public static Suit HandSuitOf(int player) => HandSuits[player];

    public static int[] Ascending()
    {
        var order = new int[Turns];
        for (int i = 0; i < Turns; i++) order[i] = i + Cards.LowRank;
        return order;
    }

    public static bool IsOrder(int[] order)
    {
        if (order == null || order.Length != Turns) return false;
        int seen = 0;
        foreach (int r in order)
        {
            if (r < Cards.LowRank || r > Cards.HighRank || (seen >> (r - 1) & 1) != 0) return false;
            seen |= 1 << (r - 1);
        }
        return true;
    }

    public int Prize => Over ? 0 : prizes[Turn];

    public int Points(int player) => points[player];

    public bool Holds(int player, int rank) => rank >= Cards.LowRank && rank <= Cards.HighRank && (held[player] >> (rank - 1) & 1) != 0;

    public int Shown(int player) => shown[player];

    public bool ToMove(int player) => !Over && player >= 0 && player < Players && laid[player] == Cards.NoTally;

    public bool Legal(int player, BoardMove move) => ToMove(player) && move.Single && Holds(player, move.A);

    public bool Play(int player, BoardMove move)
    {
        if (!Legal(player, move)) return false;
        laid[player] = move.A;
        held[player] &= ~(1 << (move.A - 1));
        Played++;
        for (int p = 0; p < Players; p++) if (laid[p] == Cards.NoTally) return true;
        Reveal();
        return true;
    }

    public void Choices(int player, List<BoardMove> into)
    {
        into.Clear();
        if (!ToMove(player)) return;
        for (int r = Cards.LowRank; r <= Cards.HighRank; r++)
            if (Holds(player, r)) into.Add(new BoardMove(r));
    }

    public int[] SeenBy(int player)
    {
        var seen = new int[Header + EachPlayer * Players + Turns];
        seen[0] = Turn;
        seen[1] = Prize;
        seen[2] = RolledOn;
        seen[3] = Over ? 1 : 0;
        for (int p = 0; p < Players; p++)
        {
            int at = Header + EachPlayer * p;
            seen[at] = points[p];
            seen[at + 1] = laid[p] == Cards.NoTally ? Cards.NoTally : player == GameBoard.Everyone || player == p ? laid[p] : Cards.Hidden;
            seen[at + 2] = shown[p];
            seen[at + 3] = held[p] | (laid[p] == Cards.NoTally || player == GameBoard.Everyone || player == p ? 0 : 1 << (laid[p] - 1));
        }
        System.Array.Copy(prizes, 0, seen, Header + EachPlayer * Players, Turns);
        return seen;
    }

    void Reveal()
    {
        int high = 0, count = 0, who = GameBoard.NoOne;
        for (int p = 0; p < Players; p++)
        {
            shown[p] = laid[p];
            if (laid[p] > high) { high = laid[p]; count = 1; who = p; }
            else if (laid[p] == high) count++;
            laid[p] = Cards.NoTally;
        }
        int stake = prizes[Turn] + RolledOn;
        if (count == 1)
        {
            points[who] += stake;
            RolledOn = 0;
        }
        else RolledOn = stake;
        Turn++;
        if (Turn < Turns) return;
        RolledOn = 0;
        Over = true;
        winners.AddRange(GameBoard.Best(points));
    }
}
