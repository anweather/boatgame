using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The stair that winds up a great cap's stem to its landing (CapLandingWorks): its steps found from the top down so each stands out from the stem as wide as it is there, its flared foot too; its head where the landing has the most room between its bridges; and the well it comes up through, cut in the landing's deck with a rail round it, long enough that nobody's head meets the deck.
public static class CapStemStair
{
    const float Round = 2f * Mathf.PI;
    public const float WellOut = 0.6f, WellRail = 0.12f, WellLong = 1.55f, WellPast = 0.06f, OffTheBridge = 0.55f, Wide = 0.86f, Thick = 0.26f, Hand = 0.92f, Widens = 0.28f;

    public readonly struct CapStemStep
    {
        public readonly float up, turn, round;
        public readonly Vector3 at;

        public CapStemStep(float up, float turn, float round, Vector3 at)
        {
            this.up = up;
            this.turn = turn;
            this.round = round;
            this.at = at;
        }

        public Vector3 Out => new(Mathf.Cos(turn), 0f, Mathf.Sin(turn));

        public Vector3 On(float off) => new Vector3(at.x, up, at.z) + Out * (round + off);
    }

    public static float Head(IEnumerable<float> ways)
    {
        var at = ways.Select(w => Mathf.Repeat(w, Round)).OrderBy(w => w).ToList();
        float widest = -1f, head = 0f;
        for (int k = 0; k < at.Count; k++)
        {
            float gap = Mathf.Repeat(at[(k + 1) % at.Count] - at[k] - 1e-4f, Round) + 1e-4f;
            if (gap <= widest) continue;
            widest = gap;
            head = at[k] + gap - Mathf.Min(OffTheBridge, Mathf.Max(0f, (gap - WellLong) * 0.5f));
        }
        return Mathf.Repeat(head, Round);
    }

    public static (float from, float to) WellOf(float head) => (head - WellLong, head + WellPast);

    public static List<CapStemStep> Steps(CapTree c, float head)
    {
        var steps = new List<CapStemStep>();
        float turn = head, last = float.MaxValue;
        for (int k = Mathf.RoundToInt(c.landing / CapLandingKit.StepRise); k > 0; k--)
        {
            float up = k * CapLandingKit.StepRise;
            var (at, round) = StemAt(c, up, turn);
            last = round = Mathf.Min(round, last + Widens);
            steps.Add(new CapStemStep(up, turn, round, at));
            turn -= CapLandingKit.StepRun / (round + 0.6f);
        }
        steps.Reverse();
        return steps;
    }

    static (Vector3 at, float round) StemAt(CapTree c, float up, float turn)
    {
        var s = CapLanding.StemOf(c);
        float t = Mathf.Clamp01((up - s.foot.y) / (s.top.y - s.foot.y)), most = 0f;
        for (int k = -3; k <= 3; k++) most = Mathf.Max(most, CapGrowth.RoundAt(s, t, turn + 0.09f * k));
        return (CapGrowth.Along(s, t), most);
    }

    public static void Lay(Grown g, KitRecipe r, CapTree c, float head)
    {
        var steps = Steps(c, head);
        var last = Vector3.zero;
        for (int k = 0; k < steps.Count; k++)
        {
            var s = steps[k];
            if (k < steps.Count - 1) CapGrowth.Bracket(g, s.On(-0.25f), 90f - s.turn * Mathf.Rad2Deg, Wide, CapLandingKit.StepOut + 0.25f, Thick, k, 0f, true, k % 3 == 0 ? CapGrowth.WornShelf : CapGrowth.Shelf, 6, 1);
            var hand = s.On(CapLandingKit.StepOut - 0.04f) + Vector3.up * Hand;
            if (k % 5 == 0 && k > 0 || k == steps.Count - 1)
            {
                g.Tube(new[] { hand - Vector3.up * (Hand + 0.1f), hand }, _ => 0.03f, 5, (_, _) => CapGrowth.Shelf);
                if (last != Vector3.zero) CapGrowth.Rope(g, last, hand, 0.06f, 0.035f, 4);
                last = hand;
            }
            if (k % 18 != 9) continue;
            CapGrowth.Puffball(g, s.On(0.02f) + Vector3.up * 2f, 0.2f, k, CapGrowth.Moss);
            r.Glow(SolidShape.Dome, CapGrowth.Moss, s.On(0.3f) + Vector3.up * 2f, Vector3.one * 0.5f, Quaternion.identity);
        }
    }

    public static void Well(Grown g, int first, int last, Func<float, float, float, Vector3> on)
    {
        g.Sheet(last - first, 1, (i, j) => on(first + i, WellOut, j == 0 ? 0f : -0.22f), (_, _) => CityLooks.CapRim, false, true);
        g.Sheet(3, 1, (i, j) => on(first, WellOut * (1f - i / 3f), j == 0 ? 0f : -0.4f), (_, _) => CityLooks.CapRim, false, false);
        var posts = Enumerable.Range(0, (last - first) / 2 + 1).Select(k => on(first + 2 * k, WellOut + WellRail * 0.5f, 0f)).Prepend(on(first - 0.4f, WellOut * 0.55f, 0f)).Prepend(on(first - 0.4f, WellOut * 0.12f, 0f)).ToList();
        for (int k = 0; k < posts.Count; k++)
        {
            g.Tube(new[] { posts[k] - Vector3.up * 0.1f, posts[k] + Vector3.up * 1.02f }, _ => 0.045f, 6, (_, _) => CapGrowth.Shelf);
            if (k == 0) continue;
            foreach (float y in new[] { 0.5f, 0.95f }) CapGrowth.Rope(g, posts[k - 1] + Vector3.up * y, posts[k] + Vector3.up * y, 0.03f, 0.032f, 4);
        }
    }
}
