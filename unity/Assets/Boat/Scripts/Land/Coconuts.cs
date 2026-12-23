using System.Collections.Generic;
using UnityEngine;

// Where coconuts lie to be gathered (#1559, for home's first asks, #1560): under each palm of the home island that bears, as many as its clusters and at most MostAPalm, half a metre to two and a half from its foot, on dry gentle ground off every way, door and work place, within Reach of the village's fire, fixed by the palm's number and the island's seed and numbered nearest the fire first. One taken is counted on the flax's list of pulls (Haul.NutFirst) and lies there again a game day later. Plain, for the core.
public static class Coconuts
{
    public const int MostAPalm = 3, Most = 160;
    public const float Reach = 130f, Nearest = 0.5f, Farthest = 2.5f, Dry = 0.9f, Steepest = 0.4f, Apart = 0.35f;
    const int Salt = 1559;

    public static List<Vector3> Lying(IslandPlan plan, int worldSeed)
    {
        var lying = new List<Vector3>();
        if (plan == null || plan.villageRound <= 0f) return lying;
        int n = plan.GridPoints(out float step);
        var drawn = new Dictionary<int, float>();
        foreach (var palm in PalmGroves.Place(plan, worldSeed))
        {
            var foot = plan.centre + palm.Foot;
            if (palm.coconuts <= 0 || (foot - plan.village).magnitude > Reach) continue;
            for (int k = 0; k < Mathf.Min(palm.coconuts, MostAPalm); k++)
            {
                float turn = 2f * Mathf.PI * Seeded.Unit(plan.seed, palm.number, Salt + k * 2), out_ = Mathf.Lerp(Nearest, Farthest, Seeded.Unit(plan.seed, palm.number, Salt + k * 2 + 1));
                var at = foot + new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)) * out_;
                if (!Lies(plan, at) || !lying.TrueForAll(o => (new Vector2(o.x, o.z) - at).magnitude >= Apart)) continue;
                lying.Add(new Vector3(at.x, plan.DrawnAt(at, n, step, drawn), at.y));
            }
        }
        float Off(Vector3 p) => (new Vector2(p.x, p.z) - plan.village).sqrMagnitude;
        lying.Sort((a, b) => Off(a).CompareTo(Off(b)));
        if (lying.Count > Most) lying.RemoveRange(Most, lying.Count - Most);
        return lying;
    }

    static bool Lies(IslandPlan plan, Vector2 at)
    {
        if (plan.Height(at) < Dry || PalmGroves.InTheWay(plan, at)) return false;
        float dx = plan.Height(at + new Vector2(1f, 0f)) - plan.Height(at - new Vector2(1f, 0f)), dz = plan.Height(at + new Vector2(0f, 1f)) - plan.Height(at - new Vector2(0f, 1f));
        return Mathf.Sqrt(dx * dx + dz * dz) * 0.5f <= Steepest;
    }
}
