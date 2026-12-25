using System.Collections.Generic;

// The game post's round (G1, GLOSSARY: game post, ribbon, notch, round, count-in): a strike ties or unties a ribbon; when every player in holds the post together it knocks three times a second apart and the round plays on the third, a let-go stopping the count; everyone in holding it again in play knocks three falling knocks and calls the round off; the game ends it with its winners, ties allowed, each cut a notch for the session; fewer than two in is no winner; the keeper takes out anyone no longer in the session, and a strike unties every ribbon whose owner is more than UntieFrom off before its own.
public enum RoundPhase { Open, CountIn, Playing, Over }

public enum RoundHeard { None, Knock, Started, FallingKnock, CalledOff, Ended }

public enum Struck { Nothing, Tied, Untied, ToTheGame }

public sealed class GameRound
{
    public const double KnockEvery = 1.0;
    public const int CountTo = 3, Fewest = 2;
    public const float UntieFrom = 30f;

    readonly List<int> players = new();
    readonly Dictionary<int, double> holding = new();
    readonly Dictionary<int, int> notches = new();
    readonly List<int> winners = new();
    double allSince, offSince;
    bool allHolding, allHoldingAgain;

    public RoundPhase Phase { get; private set; } = RoundPhase.Open;
    public int Knock { get; private set; }
    public int FallingKnock { get; private set; }
    public double StartedAt { get; private set; }
    public double EndedAt { get; private set; }
    public int Version { get; private set; }
    public int Rounds { get; private set; }
    public IReadOnlyList<int> Players => players;
    public IReadOnlyList<int> Winners => winners;

    public bool In(int player) => players.Contains(player);
    public bool Holding(int player) => holding.ContainsKey(player);
    public double HeldSince(int player) => holding.TryGetValue(player, out double t) ? t : double.NaN;
    public int Notches(int player) => notches.TryGetValue(player, out int n) ? n : 0;
    public bool Choosing => Phase == RoundPhase.Open || Phase == RoundPhase.Over;

    public Struck Strike(int player)
    {
        if (Phase == RoundPhase.Playing) return In(player) ? Struck.ToTheGame : Struck.Nothing;
        if (In(player))
        {
            TakeOut(player, double.NaN);
            return Struck.Untied;
        }
        players.Add(player);
        StopCount();
        Version++;
        return Struck.Tied;
    }

    public bool Untie(int by, int player, float apart)
    {
        if (by == player || !Choosing && Phase != RoundPhase.CountIn || !In(player) || apart <= UntieFrom) return false;
        TakeOut(player, double.NaN);
        return true;
    }

    public void Leave(int player, double now)
    {
        if (!In(player)) return;
        TakeOut(player, now);
    }

    public void KeepOnly(IReadOnlyCollection<int> present, double now)
    {
        foreach (int p in players.ToArray())
            if (!Contains(present, p)) Leave(p, now);
    }

    public Struck StrikeAmong(int player, System.Func<int, float> apart)
    {
        bool untied = false;
        foreach (int p in players.ToArray())
            if (Untie(player, p, apart(p))) untied = true;
        return untied ? Struck.Untied : Strike(player);
    }

    public bool Hold(int player, double now)
    {
        if (!In(player) || Holding(player)) return false;
        holding[player] = now;
        Version++;
        return true;
    }

    public bool Let(int player)
    {
        if (!holding.Remove(player)) return false;
        if (Phase == RoundPhase.CountIn) StopCount();
        allHolding = false;
        allHoldingAgain = false;
        FallingKnock = 0;
        Version++;
        return true;
    }

    public RoundHeard Step(double now)
    {
        if (Choosing || Phase == RoundPhase.CountIn) return StepCount(now);
        if (Phase == RoundPhase.Playing) return StepCallOff(now);
        return RoundHeard.None;
    }

    public bool Win(IEnumerable<int> who, double now)
    {
        if (Phase != RoundPhase.Playing) return false;
        var won = new List<int>();
        if (players.Count >= Fewest)
            foreach (int p in who)
                if (In(p) && !won.Contains(p)) won.Add(p);
        End(won, now);
        return true;
    }

    public bool CallOff(double now)
    {
        if (Phase != RoundPhase.Playing) return false;
        End(new List<int>(), now);
        return true;
    }

    RoundHeard StepCount(double now)
    {
        bool all = players.Count >= Fewest && holding.Count == players.Count;
        if (!all)
        {
            if (Phase == RoundPhase.CountIn) StopCount();
            return RoundHeard.None;
        }
        if (!allHolding)
        {
            allHolding = true;
            allSince = now;
        }
        int due = 1 + (int)System.Math.Floor((now - allSince) / KnockEvery + 1e-9);
        if (due <= Knock) return RoundHeard.None;
        Knock = System.Math.Min(due, CountTo);
        Version++;
        if (Knock < CountTo)
        {
            Phase = RoundPhase.CountIn;
            return RoundHeard.Knock;
        }
        Phase = RoundPhase.Playing;
        StartedAt = allSince + (CountTo - 1) * KnockEvery;
        winners.Clear();
        allHolding = false;
        FallingKnock = 0;
        Rounds++;
        return RoundHeard.Started;
    }

    RoundHeard StepCallOff(double now)
    {
        bool all = holding.Count == players.Count && players.Count > 0;
        if (all)
            foreach (var h in holding)
                if (h.Value <= StartedAt) { all = false; break; }
        if (!all)
        {
            allHoldingAgain = false;
            FallingKnock = 0;
            return RoundHeard.None;
        }
        if (!allHoldingAgain)
        {
            allHoldingAgain = true;
            offSince = now;
        }
        int due = 1 + (int)System.Math.Floor((now - offSince) / KnockEvery + 1e-9);
        if (due <= FallingKnock) return RoundHeard.None;
        FallingKnock = System.Math.Min(due, CountTo);
        Version++;
        if (FallingKnock < CountTo) return RoundHeard.FallingKnock;
        End(new List<int>(), offSince + (CountTo - 1) * KnockEvery);
        return RoundHeard.CalledOff;
    }

    void End(List<int> won, double now)
    {
        winners.Clear();
        winners.AddRange(won);
        foreach (int p in winners) notches[p] = Notches(p) + 1;
        Phase = RoundPhase.Over;
        EndedAt = now;
        Knock = 0;
        FallingKnock = 0;
        allHolding = false;
        allHoldingAgain = false;
        holding.Clear();
        Version++;
    }

    void TakeOut(int player, double now)
    {
        players.Remove(player);
        holding.Remove(player);
        Version++;
        if (Phase == RoundPhase.CountIn) StopCount();
        if (Phase == RoundPhase.Playing && players.Count < Fewest) End(new List<int>(), double.IsNaN(now) ? StartedAt : now);
    }

    static bool Contains(IReadOnlyCollection<int> present, int player)
    {
        foreach (int p in present)
            if (p == player) return true;
        return false;
    }

    void StopCount()
    {
        if (Phase == RoundPhase.CountIn) Phase = Rounds > 0 ? RoundPhase.Over : RoundPhase.Open;
        Knock = 0;
        allHolding = false;
    }
}
