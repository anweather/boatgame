using System.Collections.Generic;

// Hide and seek (G4, GLOSSARY: tag, home free): whoever still holds the post a knock after the round's start seeks, eyes shut while the post knocks 30 times, and the rest hide; a seeker letting go before the 30th calls the round off; then a seeker's empty hand on a hider within reach (plus slack for lag) tags them, a hider striking the post first is home free, and one out of bounds is as good as tagged; tags and homes are judged by their stamps, the first winning, once a moment has passed for a nearer stamp on its way; the round ends when no hider is left, won by those home free, else by the last tagged.
public enum Hider { Hiding, Tagged, Home, Out }

public enum SeekStage { Choosing, Counting, Seeking, Ended }

public sealed class HideAndSeek
{
    public const double ChooseWithin = 1.0, CountEvery = 1.0, SettleFor = 0.5;
    public const int CountTo = 30;
    public const float Reach = 1.8f, Slack = 0.5f, OutToSea = 30f;

    struct Said
    {
        public int hider, by;
        public Hider becomes;
        public double stamp;
    }

    readonly GameRound round;
    readonly List<int> seekers = new();
    readonly Dictionary<int, Hider> hiders = new();
    readonly Dictionary<int, double> when = new();
    readonly Dictionary<int, int> taggedBy = new();
    readonly List<Said> waiting = new();

    public HideAndSeek(GameRound round) => this.round = round;

    public SeekStage Stage { get; private set; } = SeekStage.Choosing;
    public int CountKnock { get; private set; }
    public IReadOnlyList<int> Seekers => seekers;
    public double CountEnds => round.StartedAt + CountTo * CountEvery;
    public bool Seeks(int player) => seekers.Contains(player);
    public Hider Of(int hider) => hiders.TryGetValue(hider, out var h) ? h : Hider.Out;
    public bool IsHider(int player) => hiders.ContainsKey(player);
    public int TaggedBy(int hider) => taggedBy.TryGetValue(hider, out int s) ? s : -1;

    public static bool OutOfBounds(bool onHomeGround, bool aboard, float outToSea) => !onHomeGround || aboard || outToSea > OutToSea;

    public bool Tag(int seeker, int hider, float apart, double stamp)
    {
        if (Stage != SeekStage.Seeking || !Seeks(seeker) || !IsHider(hider) || stamp < CountEnds) return false;
        if (apart > Reach + Slack) return false;
        waiting.Add(new Said { hider = hider, by = seeker, becomes = Hider.Tagged, stamp = stamp });
        return true;
    }

    public bool HomeFree(int hider, double stamp)
    {
        if (Stage != SeekStage.Seeking || !IsHider(hider) || stamp < CountEnds) return false;
        waiting.Add(new Said { hider = hider, by = -1, becomes = Hider.Home, stamp = stamp });
        return true;
    }

    public bool OutOfBounds(int hider, double stamp)
    {
        if (Stage != SeekStage.Seeking || !IsHider(hider)) return false;
        waiting.Add(new Said { hider = hider, by = -1, becomes = Hider.Out, stamp = stamp });
        return true;
    }

    public bool Step(double now)
    {
        if (Stage == SeekStage.Ended || round.Phase != RoundPhase.Playing) return false;
        if (Stage == SeekStage.Choosing)
        {
            if (now < round.StartedAt + ChooseWithin) return false;
            foreach (int p in round.Players)
            {
                if (round.Holding(p)) seekers.Add(p);
                else hiders[p] = Hider.Hiding;
            }
            CountKnock = 1;
            if (seekers.Count == 0) return Off(now);
            if (hiders.Count == 0) return End(now);
            Stage = SeekStage.Counting;
            return true;
        }
        if (Stage == SeekStage.Counting)
        {
            DropLeavers();
            if (seekers.Count == 0) return Off(now);
            foreach (int s in seekers)
                if (!round.Holding(s) && now < CountEnds) return Off(now);
            int due = System.Math.Min(CountTo, (int)System.Math.Floor((now - round.StartedAt) / CountEvery + 1e-9));
            bool changed = due > CountKnock;
            if (changed) CountKnock = due;
            if (CountKnock < CountTo) return changed;
            Stage = SeekStage.Seeking;
            return true;
        }
        DropLeavers();
        bool moved = Settle(now);
        if (seekers.Count == 0) return Off(now);
        foreach (var h in hiders.Values)
            if (h == Hider.Hiding) return moved;
        return End(now);
    }

    public List<int> Winners()
    {
        var won = new List<int>();
        foreach (var h in hiders)
            if (h.Value == Hider.Home) won.Add(h.Key);
        if (won.Count > 0) return won;
        double last = double.NegativeInfinity;
        foreach (var h in hiders)
            if (h.Value == Hider.Tagged && when[h.Key] > last) last = when[h.Key];
        foreach (var h in hiders)
            if (h.Value == Hider.Tagged && when[h.Key] == last) won.Add(h.Key);
        won.Sort();
        return won;
    }

    bool Settle(double now)
    {
        waiting.Sort((a, b) => a.stamp.CompareTo(b.stamp));
        bool moved = false;
        int i = 0;
        for (; i < waiting.Count && waiting[i].stamp + SettleFor <= now; i++)
        {
            var s = waiting[i];
            if (!hiders.TryGetValue(s.hider, out var was) || was != Hider.Hiding) continue;
            hiders[s.hider] = s.becomes;
            when[s.hider] = s.stamp;
            if (s.becomes == Hider.Tagged) taggedBy[s.hider] = s.by;
            moved = true;
        }
        waiting.RemoveRange(0, i);
        return moved;
    }

    void DropLeavers()
    {
        seekers.RemoveAll(s => !round.In(s));
        var gone = new List<int>();
        foreach (int h in hiders.Keys) if (!round.In(h)) gone.Add(h);
        foreach (int h in gone) hiders.Remove(h);
    }

    bool Off(double now)
    {
        Stage = SeekStage.Ended;
        round.CallOff(now);
        return true;
    }

    bool End(double now)
    {
        Stage = SeekStage.Ended;
        round.Win(Winners(), now);
        return true;
    }
}
