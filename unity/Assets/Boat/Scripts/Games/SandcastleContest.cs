using System.Collections.Generic;
using UnityEngine;

// The sandcastle contest the sea judges (G6): for five minutes from the round's start, with a knock each minute and three quick ones at the end, the players stamp castles as low down the beach as they dare; at the end the castle standing lowest over the still water wins for its maker, castles within 1 cm of it tying; only castles stamped by a player in the round, during it, and still standing count; during the round a player's feet knock down only their own castles (OnlyOwnKnock, for SandcastleBook.Trample). It is told each castle as a Castle: the heap's maker, when it was stamped, its foot's height and whether it stands.
public sealed class SandcastleContest
{
    public const double BuildFor = 300.0, KnockEvery = 60.0;
    public const float TieWithin = 0.01f;
    public const int EndKnocks = 3, Nobody = -1;

    public struct Castle
    {
        public int maker;
        public double stampedAt;
        public float footY;
        public bool standing;
    }

    readonly GameRound round;

    public SandcastleContest(GameRound round) => this.round = round;

    public bool Judged { get; private set; }
    public double EndsAt => round.StartedAt + BuildFor;
    public bool Building(double now) => round.Phase == RoundPhase.Playing && now < EndsAt;
    public bool OnlyOwnKnock => round.Phase == RoundPhase.Playing;
    public int MinuteKnocks(double now) => Mathf.Clamp((int)System.Math.Floor((now - round.StartedAt) / KnockEvery + 1e-9), 0, (int)(BuildFor / KnockEvery) - 1);

    public bool Counts(in Castle c) => c.standing && c.maker != Nobody && round.In(c.maker) && c.stampedAt >= round.StartedAt && c.stampedAt <= EndsAt;

    public List<int> Winners(IEnumerable<Castle> castles, float stillWater)
    {
        var lowest = new Dictionary<int, float>();
        foreach (var c in castles)
        {
            if (!Counts(c)) continue;
            float over = c.footY - stillWater;
            if (!lowest.TryGetValue(c.maker, out float was) || over < was) lowest[c.maker] = over;
        }
        var won = new List<int>();
        if (lowest.Count == 0) return won;
        float best = float.PositiveInfinity;
        foreach (float v in lowest.Values) best = Mathf.Min(best, v);
        foreach (var m in lowest)
            if (m.Value - best <= TieWithin + 1e-6f) won.Add(m.Key);
        won.Sort();
        return won;
    }

    public bool Step(double now, IEnumerable<Castle> castles, float stillWater)
    {
        if (Judged || round.Phase != RoundPhase.Playing || now < EndsAt) return false;
        Judged = true;
        return round.Win(Winners(castles, stillWater), now);
    }
}
