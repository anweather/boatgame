using System.Collections.Generic;

// Race to the bell (G3): from the race stake's third knock, the first racer to strike the dock's bell wins; strikes are ordered by the shared clock's stamp each carries, not by when they reach the host, so the finish waits a moment for a nearer stamp still on its way; finishes within 0.15 s of the first tie; a strike from someone not racing is the bell's plain strike; later finishers are rung once each but cut no notch.
public enum BellStrike { Plain, Finish, Later, Again }

public sealed class BellRace
{
    public const double TieWithin = 0.15, SettleFor = 0.5;
    public const int WinnerTolls = 3, LaterTolls = 1;

    public struct Finish
    {
        public int racer;
        public double stamp;
    }

    readonly GameRound round;
    readonly List<int> racers;
    readonly List<Finish> finishes = new();

    public BellRace(GameRound round)
    {
        this.round = round;
        racers = new List<int>(round.Players);
    }

    public IReadOnlyList<Finish> Order => finishes;
    public bool Decided { get; private set; }
    public bool Racing(int player) => racers.Contains(player) && round.In(player);

    public BellStrike Strike(int player, double stamp)
    {
        if (!Racing(player) || stamp < round.StartedAt) return BellStrike.Plain;
        foreach (var f in finishes)
            if (f.racer == player) return BellStrike.Again;
        int at = finishes.Count;
        while (at > 0 && finishes[at - 1].stamp > stamp) at--;
        finishes.Insert(at, new Finish { racer = player, stamp = stamp });
        return Decided ? BellStrike.Later : BellStrike.Finish;
    }

    public int Tolls(int player)
    {
        foreach (var w in Winners()) if (w == player) return WinnerTolls;
        foreach (var f in finishes) if (f.racer == player) return LaterTolls;
        return 0;
    }

    public List<int> Winners()
    {
        var won = new List<int>();
        if (finishes.Count == 0) return won;
        double first = finishes[0].stamp;
        foreach (var f in finishes)
            if (f.stamp - first <= TieWithin + 1e-9) won.Add(f.racer);
        return won;
    }

    public bool Step(double now)
    {
        if (Decided || round.Phase != RoundPhase.Playing || finishes.Count == 0) return false;
        if (now < finishes[0].stamp + SettleFor) return false;
        Decided = true;
        return round.Win(Winners(), now);
    }
}
