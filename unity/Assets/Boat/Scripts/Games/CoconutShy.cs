using System.Collections.Generic;

// The coconut shy (G11, GLOSSARY: the shy): five coconuts in cups on posts; the players throw one at a time in the order their ribbons were tied, three each; a coconut knocked off its cup counts for the thrower whose coconut hit it, one knocked by a wave or the wind for no one; when every throw is thrown and a moment has passed for the last to land, most knocked off wins, a tie sharing it, none knocked no winner; then the shy stands its coconuts back up and the basket fills again. A throw out of turn is refused (the plain drop).
public sealed class CoconutShy
{
    public const int Targets = 5, ThrowsEach = 3, Nobody = -1, OnItsCup = int.MinValue;
    public const double SettleFor = 3.0;

    readonly GameRound round;
    readonly List<int> order;
    readonly Dictionary<int, int> thrown = new(), knocked = new();
    readonly int[] knockedBy = new int[Targets];
    double lastThrow = double.NaN;
    int turn;

    public CoconutShy(GameRound round)
    {
        this.round = round;
        order = new List<int>(round.Players);
        Reset();
    }

    public bool Ended { get; private set; }
    public bool Standing(int target) => knockedBy[target] == OnItsCup;
    public int KnockedBy(int target) => knockedBy[target] == OnItsCup ? Nobody : knockedBy[target];
    public int Knocked(int player) => knocked.TryGetValue(player, out int n) ? n : 0;
    public int Thrown(int player) => thrown.TryGetValue(player, out int n) ? n : 0;
    public int Left(int player) => order.Contains(player) && round.In(player) ? ThrowsEach - Thrown(player) : 0;

    public int ToThrow
    {
        get
        {
            for (int k = 0; k < order.Count; k++)
            {
                int p = order[(turn + k) % order.Count];
                if (Left(p) > 0) return p;
            }
            return Nobody;
        }
    }

    public bool Throw(int player, double stamp)
    {
        if (Ended || round.Phase != RoundPhase.Playing || player != ToThrow) return false;
        thrown[player] = Thrown(player) + 1;
        lastThrow = stamp;
        turn = (order.IndexOf(player) + 1) % order.Count;
        return true;
    }

    public bool Hit(int target, int thrower)
    {
        if (Ended || target < 0 || target >= Targets || !Standing(target)) return false;
        bool counts = thrower != Nobody && order.Contains(thrower) && Thrown(thrower) > 0;
        knockedBy[target] = counts ? thrower : Nobody;
        if (counts) knocked[thrower] = Knocked(thrower) + 1;
        return counts;
    }

    public List<int> Winners()
    {
        var won = new List<int>();
        int most = 0;
        foreach (int p in order) if (round.In(p) && Knocked(p) > most) most = Knocked(p);
        if (most == 0) return won;
        foreach (int p in order) if (round.In(p) && Knocked(p) == most) won.Add(p);
        return won;
    }

    public bool Step(double now)
    {
        if (Ended || round.Phase != RoundPhase.Playing) return false;
        if (ToThrow != Nobody || double.IsNaN(lastThrow) || now < lastThrow + SettleFor) return false;
        Ended = true;
        round.Win(Winners(), now);
        Reset();
        return true;
    }

    void Reset()
    {
        for (int i = 0; i < Targets; i++) knockedBy[i] = OnItsCup;
    }
}
