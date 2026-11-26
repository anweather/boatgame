using System.Collections.Generic;

// The game board's rules (G12's core): every board and card game the players sit down to is a small array of ints and a move of one or two small numbers, checked and played by the host, refused when illegal; whose turn it is, the end and the winners (a tie is more than one); what each player is shown of it (SeenBy), so one board component in Unity can host any of them.
public interface IGameBoard
{
    int Players { get; }
    int Played { get; }
    bool Over { get; }
    IReadOnlyList<int> Winners { get; }
    bool ToMove(int player);
    bool Legal(int player, BoardMove move);
    bool Play(int player, BoardMove move);
    void Choices(int player, List<BoardMove> into);
    int[] SeenBy(int player);
}

public readonly struct BoardMove
{
    public const long None = -1;

    public readonly int A;
    public readonly long B;

    public BoardMove(int a, long b = None)
    {
        A = a;
        B = b;
    }

    public bool Single => B == None;

    public override string ToString() => Single ? A.ToString() : A + ">" + B;
}

public static class GameBoard
{
    public const int Everyone = -1, Empty = 0, NoOne = -1;

    public static int StoneOf(int player) => player + 1;

    public static int OwnerOf(int stone) => stone - 1;

    public static List<int> Best(int[] scores)
    {
        var best = new List<int>();
        int most = int.MinValue;
        for (int p = 0; p < scores.Length; p++)
        {
            if (scores[p] > most) { most = scores[p]; best.Clear(); }
            if (scores[p] == most) best.Add(p);
        }
        return best;
    }

    public static List<int> All(int players)
    {
        var all = new List<int>();
        for (int p = 0; p < players; p++) all.Add(p);
        return all;
    }
}

public sealed class BoardRepeats
{
    readonly Dictionary<long, int> seen = new Dictionary<long, int>();

    public int Count(long position)
    {
        seen.TryGetValue(position, out int n);
        seen[position] = ++n;
        return n;
    }
}
