using UnityEngine;

// How quick the going is on foot (B100): a share of the walking pace set by what is underfoot and by the climb. Flat open ground (grass, sand, a dock) walks at the walking pace as before; the hill path's worn earth is a little quicker, rock slower, and plants slow by how dense they stand (InlandPlants' kept stands, or PlantsAt in their place); a gentle grade costs nothing, a steep one a lot, so on a hill the path's switchbacks beat the straight line up, and steep ground down slows too, less. A rise or drop steeper than Ledge is an edge (a dock's end, a rock's face), not ground to walk: the step and the fall decide it. Pure arithmetic on the island's plan, built and tested in the core.
public static class Footing
{
    public const float Worn = 1.08f, Open = 1f, Rock = 0.75f, Thicket = 0.5f, Up = 0.2f, Down = 0.42f, Gentle = 0.06f, Slowest = 0.06f, Ahead = 0.6f, WornFades = 0.5f, Ledge = 1.5f;

    public static System.Func<Vector2, float> PlantsAt;

    public static float Ground(float worn, float rock, float plants)
    {
        float bare = Mathf.Lerp(Open, Rock, Mathf.Clamp01(rock));
        return Mathf.Lerp(bare, Worn, Mathf.Clamp01(worn)) * Mathf.Lerp(1f, Thicket, Mathf.Clamp01(plants));
    }

    public static float Climb(float grade)
    {
        if (Mathf.Abs(grade) > Ledge) return 1f;
        float k = grade >= 0f ? Mathf.Max(0f, grade - Gentle) / Up : Mathf.Max(0f, -grade - Gentle) / Down;
        k *= k;
        if (grade > 0f) k *= k;
        return Mathf.Max(Slowest, 1f / (1f + k));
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
