using System.Linq;
using UnityEngine;

// The water a city of ships has taken (#1794), as a mask over her island's own frame: every ship and every way with a boat's breadth round them, and the main street's dead ship with it. IslandPlan.Taken answers from it, one question for whoever asks whether there is open sea at a place; the sea's depth stays what it is.
public static class ShipsTaken
{
    public const float Cell = 2f, Round = 2.5f, Through = 3f;

    public static KeptGround Of(CityPlan plan)
    {
        if (plan?.ships == null) return null;
        Vector2 room = Vector2.one * 30f, lo = plan.plots.Aggregate(plan.centre, (m, p) => Vector2.Min(m, p.at)), hi = plan.plots.Aggregate(plan.centre, (m, p) => Vector2.Max(m, p.at));
        foreach (var s in plan.streets)
            foreach (var q in s.way.points) (lo, hi) = (Vector2.Min(lo, new Vector2(q.x, q.z)), Vector2.Max(hi, new Vector2(q.x, q.z)));
        var taken = new KeptGround(lo - room, hi + room, Cell);
        foreach (var p in plan.plots) taken.Mark(p.at, p.front, p.width + 2f * Round, p.depth + 2f * Round);
        foreach (var s in plan.streets)
            for (int k = 1; k < s.way.points.Count; k++)
            {
                Vector2 a = new(s.way.points[k - 1].x, s.way.points[k - 1].z), b = new(s.way.points[k].x, s.way.points[k].z);
                taken.Mark((a + b) * 0.5f, b - a, 2f * (s.way.halfWidth + Round + (s.main ? Through : 0f)), (b - a).magnitude + 2f * Round);
            }
        return taken;
    }
}
