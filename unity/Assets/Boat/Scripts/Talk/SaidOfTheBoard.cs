using System.Collections.Generic;
using UnityEngine;

// What a place's people say of an ask on the board that sends a crew to see an island (#1569), one after another and each at most so long after it was asked for: said by the grown one nearest whoever took the ask or holds the chart up to it, in hail, with their hands free or at work; whoever finds nobody near in that time hears nothing. TalkRound says when nobody else is talking, and lets go of what waits when the world's clock goes back.
public sealed class SaidOfTheBoard
{
    public const double WaitsFor = 12.0;

    readonly Folk folk;
    readonly TalkSettings settings;
    readonly List<(int to, TalkKind kind, int about, double until)> waiting = new();

    public SaidOfTheBoard(Folk folk, TalkSettings settings) => (this.folk, this.settings) = (folk, settings);

    public void Waits(int to, TalkKind kind, int place, double now) => waiting.Add((to, kind, place, now + WaitsFor));

    public void Forget() => waiting.Clear();

    public TalkLine Says(double now, IReadOnlyList<TalkStand> stands, IReadOnlyList<Hearer> hearers, List<TalkSent> sent)
    {
        for (int k = waiting.Count - 1; k >= 0; k--)
            if (now > waiting[k].until) waiting.RemoveAt(k);
        if (waiting.Count == 0) return null;
        var (to, kind, about, _) = waiting[0];
        for (int nth = 0; nth < hearers.Count; nth++)
        {
            var h = hearers[nth];
            if (h.id != to || GrownNearest(h, stands, settings.greetMetres) is not (>= 0 and var says)) continue;
            var one = new TalkSent(says, to, (int)kind, about, true, now);
            waiting.RemoveAt(0);
            if (one.Said(folk, stands[says].at, settings) is not { } line) return null;
            sent.Add(one);
            return line;
        }
        return null;
    }

    public int Beside(int who, IReadOnlyList<TalkStand> stands, float within)
    {
        int best = -1;
        for (int i = 0; i < stands.Count; i++)
        {
            float far = (stands[i].at - stands[who].at).magnitude;
            if (i == who || far >= within || !TalkRound.Sits(stands[i]) || folk.people[i].age == AgeBand.Child) continue;
            (best, within) = (i, far);
        }
        return best;
    }

    public int GrownNearest(Hearer h, IReadOnlyList<TalkStand> stands, float within)
    {
        int nearest = -1;
        for (int i = 0; i < stands.Count; i++)
            if (stands[i].mood is TalkMood.Free or TalkMood.Working && folk.people[i].age != AgeBand.Child && TalkSettings.Apart(stands[i].at, stands[i].high, h.at, h.high) is var far && far < within) (nearest, within) = (i, far);
        return nearest;
    }
}
