using UnityEngine;

// How quick the going is on foot (B100, B245): a share of the walking pace set by what is underfoot and by the climb. Since the user's playtest of 0.0.10 ("you don't slow down in grass... maybe very slightly going up a hill") no ground slows you: grass, plants, sand, rock, the path and the dock all walk at the walking pace (the plants' density is still read, InlandPlants' kept stands or PlantsAt in their place, and weighs nothing); a gentle grade up costs nothing and the steepest climb at most UphillMost (5%); ground down and across the slope walks at the walking pace. A rise or drop steeper than Ledge is an edge (a dock's end, a rock's face), not ground to walk: the step and the fall decide it. Pure arithmetic on the island's plan, built and tested in the core.
public static class Footing
{
    public const float Worn = 1f, Open = 1f, Rock = 1f, Thicket = 1f, Gentle = 0.06f, Steep = 0.6f, UphillMost = 0.05f, Ahead = 0.6f, WornFades = 0.5f, Ledge = 1.5f;

    public static System.Func<Vector2, float> PlantsAt;

    public static float Ground(float worn, float rock, float plants)
    {
        float bare = Mathf.Lerp(Open, Rock, Mathf.Clamp01(rock));
        return Mathf.Lerp(bare, Worn, Mathf.Clamp01(worn)) * Mathf.Lerp(1f, Thicket, Mathf.Clamp01(plants));
    }

    public static float Climb(float grade)
    {
        if (Mathf.Abs(grade) > Ledge || grade <= Gentle) return 1f;
        return 1f - UphillMost * Mathf.SmoothStep(0f, 1f, (grade - Gentle) / (Steep - Gentle));
    }

    public static float WornAt(IslandPlan plan, Vector2 xz)
    {
        if (plan?.path == null) return 0f;
        float off = Mathf.Min(plan.path.From(xz), (xz - plan.path.Top).magnitude - HillPath.Pad + HillPath.Worn);
        return 1f - Mathf.SmoothStep(0f, 1f, (off - HillPath.Worn) / WornFades);
    }

    public static float Underfoot(IslandPlan plan, Vector2 xz, float loose = 0f)
    {
        float rock = loose;
        if (plan != null)
        {
            plan.Shape(xz, out _, out float bare, out _);
            rock = Mathf.Max(rock, bare);
        }
        float plants = PlantsAt != null ? PlantsAt(xz) : InlandPlants.DenseAt(xz);
        return Ground(WornAt(plan, xz), rock, plants);
    }

    public static float Of(IslandPlan plan, Vector2 xz, Vector2 way)
    {
        float grade = plan != null ? (plan.Height(xz + way.normalized * Ahead) - plan.Height(xz)) / Ahead : 0f;
        return Underfoot(plan, xz) * Climb(grade);
    }

    public static float Seconds(IslandPlan plan, System.Collections.Generic.IList<Vector2> way, float speed, float step = 0.5f)
    {
        float seconds = 0f;
        for (int i = 1; i < way.Count; i++)
        {
            var a = way[i - 1];
            var b = way[i];
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / step));
            var d = (b - a) / n;
            for (int k = 0; k < n; k++) seconds += d.magnitude / (speed * Of(plan, a + d * k, d));
        }
        return seconds;
    }
}
