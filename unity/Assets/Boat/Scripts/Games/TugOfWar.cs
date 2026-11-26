using System.Collections.Generic;

// Tug of war (G8, GLOSSARY: tug rope): two sides on one rope; each stroke hand over hand, stamped by the shared clock, draws the rag at the rope's middle toward its side, half as much again when it falls within 0.15 s of a teammate's, and less as its hauler tires (each stroke tires, holding on without hauling rests); the rag past a side's stake wins it the round and the other side stumbles; a side all letting go at once ends it too, the side still holding tumbling back but winning; after 90 s the side the rag is nearer wins, dead on the middle line a tie. Middle is the rag's offset from the middle line, toward the Right side positive.
public enum TugSide { Left, Right }

public enum TugEnd { None, AtStake, LetGo, Dropped, Time }

public sealed class TugOfWar
{
    public const double InTime = 0.15, LastFor = 90.0, LetGoTogether = 0.3;
    public const float StrokeMoves = 0.05f, InTimeCounts = 1.5f, TirePerStroke = 0.06f, RestPerSecond = 0.08f, TiredCut = 0.8f;
    public const float StakeAt = 2f, DeadOnMiddle = 0.02f;
    public const int Remembered = 8;

    sealed class Hauler
    {
        public TugSide side;
        public float weary;
        public double last = double.NaN, letAt = double.NaN;
        public bool holding;
    }

    struct Pulled
    {
        public int player;
        public double stamp;
        public float pull;
        public bool inTime;
    }

    readonly GameRound round;
    readonly Dictionary<int, Hauler> haulers = new();
    readonly List<Pulled> recent = new();

    public TugOfWar(GameRound round) => this.round = round;

    public float Middle { get; private set; }
    public TugEnd Ended { get; private set; }
    public bool Tumbled(TugSide side) => Ended == TugEnd.LetGo && side == Winner;
    public TugSide Winner { get; private set; }
    public bool Tie { get; private set; }

    public static float Toward(TugSide side) => side == TugSide.Right ? 1f : -1f;
    public static TugSide Other(TugSide side) => side == TugSide.Left ? TugSide.Right : TugSide.Left;

    public float Weary(int player) => haulers.TryGetValue(player, out var h) ? h.weary : 0f;
    public bool OnRope(int player) => haulers.TryGetValue(player, out var h) && h.holding;

    public bool Take(int player, TugSide side, double now)
    {
        if (Ended != TugEnd.None || !round.In(player)) return false;
        if (!haulers.TryGetValue(player, out var h)) haulers[player] = h = new Hauler { side = side };
        h.side = side;
        h.holding = true;
        h.letAt = double.NaN;
        Rest(h, now);
        return true;
    }

    public bool Let(int player, double stamp)
    {
        if (Ended != TugEnd.None || !haulers.TryGetValue(player, out var h) || !h.holding) return false;
        h.holding = false;
        h.letAt = stamp;
        CheckLetGo(h.side, stamp);
        return true;
    }

    public float Stroke(int player, double stamp)
    {
        if (Ended != TugEnd.None || round.Phase != RoundPhase.Playing || stamp < round.StartedAt) return 0f;
        if (!haulers.TryGetValue(player, out var h) || !h.holding || !round.In(player)) return 0f;
        Rest(h, stamp);
        float pull = StrokeMoves * (1f - TiredCut * h.weary);
        h.weary = System.Math.Min(1f, h.weary + TirePerStroke);
        var s = new Pulled { player = player, stamp = stamp, pull = pull };
        float moved = pull;
        for (int i = 0; i < recent.Count; i++)
        {
            var o = recent[i];
            if (o.player == player || !haulers.TryGetValue(o.player, out var oh) || oh.side != h.side) continue;
            if (System.Math.Abs(o.stamp - stamp) > InTime + 1e-9) continue;
            if (!s.inTime)
            {
                s.inTime = true;
                moved += pull * (InTimeCounts - 1f);
            }
            if (!o.inTime)
            {
                o.inTime = true;
                moved += o.pull * (InTimeCounts - 1f);
                recent[i] = o;
            }
        }
        recent.Add(s);
        if (recent.Count > Remembered) recent.RemoveAt(0);
        Middle += Toward(h.side) * moved;
        if (System.Math.Abs(Middle) >= StakeAt) Finish(TugEnd.AtStake, Middle > 0f ? TugSide.Right : TugSide.Left, false, stamp);
        return moved;
    }

    public bool Step(double now)
    {
        if (Ended != TugEnd.None) return false;
        if (round.Phase != RoundPhase.Playing) return false;
        foreach (var h in haulers.Values) if (h.holding) Rest(h, now);
        if (now < round.StartedAt + LastFor) return false;
        if (System.Math.Abs(Middle) <= DeadOnMiddle) Finish(TugEnd.Time, TugSide.Left, true, now);
        else Finish(TugEnd.Time, Middle > 0f ? TugSide.Right : TugSide.Left, false, now);
        return true;
    }

    static void Rest(Hauler h, double now)
    {
        if (!double.IsNaN(h.last) && now > h.last) h.weary = System.Math.Max(0f, h.weary - RestPerSecond * (float)(now - h.last));
        if (double.IsNaN(h.last) || now > h.last) h.last = now;
    }

    void CheckLetGo(TugSide side, double stamp)
    {
        if (round.Phase != RoundPhase.Playing) return;
        bool others = false, any = false;
        double first = double.PositiveInfinity;
        foreach (var h in haulers.Values)
        {
            if (h.side != side)
            {
                others |= h.holding;
                continue;
            }
            if (h.holding) return;
            any = true;
            if (!double.IsNaN(h.letAt)) first = System.Math.Min(first, h.letAt);
        }
        if (!any || !others) return;
        bool together = stamp - first <= LetGoTogether + 1e-9;
        Finish(together ? TugEnd.LetGo : TugEnd.Dropped, Other(side), false, stamp);
    }

    void Finish(TugEnd how, TugSide winner, bool tie, double now)
    {
        Ended = how;
        Winner = winner;
        Tie = tie;
        var won = new List<int>();
        foreach (var p in haulers)
            if (tie || p.Value.side == winner) won.Add(p.Key);
        won.Sort();
        round.Win(won, now);
    }
}
