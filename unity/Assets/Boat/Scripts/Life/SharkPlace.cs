using System.Collections.Generic;
using UnityEngine;

// Where an island's shark lives (#1617, from experiment #1322): Beside metres from a school of the island's bait, about as the jacks have theirs, so it hunts. The nearest school to the seed's own bearing is tried first, straight out to sea of it and then round it, and then the next school, until the water under the shark's waiting circle and along its strikes, wherever school and shark then are, is deep enough. Where no place is that clear, the best is kept and the strike turns back before the bed (Shoal.runsTo). Fixed by the seed and the island's ground. Plain C#, built in the core.
public static class SharkPlace
{
    public const float Beside = 25f, Under = 6f, Range = 40f, Clear = 1f;
    const int Ways = 12, Circle = 12, Pairs = 96, Steps = 12;

    public static Shoal Of(IslandPlan plan, List<Shoal> all, Shoal shark)
    {
        var baits = all.FindAll(s => s.kind == FishKind.Bait);
        if (baits.Count == 0) return shark;
        baits.Sort((a, b) => (a.home - shark.home).sqrMagnitude.CompareTo((b.home - shark.home).sqrMagnitude));
        Shoal best = null;
        foreach (var bait in baits)
        {
            var at = new Vector2(bait.home.x, bait.home.z);
            var outward = (at - plan.centre).normalized;
            for (int k = 0; k < Ways; k++)
            {
                float turn = ((k + 1) / 2) * ((k & 1) == 0 ? -1f : 1f) * Mathf.PI * 2f / Ways, c = Mathf.Cos(turn), s = Mathf.Sin(turn);
                var home = at + new Vector2(outward.x * c - outward.y * s, outward.x * s + outward.y * c) * Beside;
                var tried = new Shoal
                {
                    seed = shark.seed,
                    kind = shark.kind,
                    home = new Vector3(home.x, -Under, home.y),
                    range = Range,
                    bed = plan.Height(home),
                    every = shark.every,
                    strikeFor = shark.strikeFor,
                    bait = bait,
                };
                if (!CircleClear(plan, tried)) continue;
                tried.runsTo = RunsTo(plan, tried, best?.runsTo ?? 0f);
                if (best == null || tried.runsTo > best.runsTo) best = tried;
                if (best.runsTo >= 1f) return best;
            }
        }
        return best ?? shark;
    }

    static bool Holds(IslandPlan plan, Vector3 at) => plan.HeightOrShips(new Vector2(at.x, at.z)) < at.y - Clear;

    static bool CircleClear(IslandPlan plan, Shoal shark)
    {
        if (!Holds(plan, shark.home)) return false;
        for (int k = 0; k < Circle; k++)
            if (!Holds(plan, shark.Lurk(k * Mathf.PI * 2f / Circle))) return false;
        return true;
    }

    static float RunsTo(IslandPlan plan, Shoal shark, float atLeast)
    {
        int clear = Steps;
        double round = shark.bait.Round;
        for (int k = 0; k < Pairs && clear > atLeast * Steps; k++)
        {
            var from = shark.Lurk(k * 2.39996f);
            var to = shark.Beyond(from, shark.bait.Middle(round * k / Pairs));
            for (int q = 1; q <= clear; q++)
                if (!Holds(plan, Vector3.Lerp(from, to, q / (float)Steps))) clear = q - 1;
        }
        return clear / (float)Steps;
    }
}
