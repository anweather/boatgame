using UnityEngine;

// The crew's raft lost off an island comes back to it (#1694, D23, behind -left-safe, off): afloat with nobody aboard, held by neither post nor stone, FarOff from everyone with the whole crew ashore for After, she is found washed up high on that island's sand, on the side she went, her sail down: what leaving her badly costs is the time she was gone and the walk round to her. Plain sums of the island's plan and where she was (D2).
public sealed class RaftAshore
{
    public const string Flag = "-left-safe";
    public static readonly bool On = CommandLine.Has(Flag);

    public const float FarOff = 500f, After = 60f, DeepUnder = 2f, High = 0.8f, Clear = 25f;
    public const float SteepestBeach = 0.25f, TurnCosts = 0.15f, LooksInland = 14f;
    const int Bearings = 48;

    float gone;

    public bool Step(bool leftAlone, float fromNearest, float dt)
    {
        gone = leftAlone && fromNearest > FarOff ? gone + dt : 0f;
        if (gone < After) return false;
        gone = 0f;
        return true;
    }

    public struct Lies
    {
        public Vector3 at;
        public Vector2 inland;
        public float slope;
    }

    public static Lies? Where(IslandPlan plan, Vector2 raft, float depth, System.Func<Vector2, bool> taken = null)
    {
        Lies? best = null;
        float least = float.MaxValue;
        var went = (raft - plan.centre).normalized;
        for (int k = 0; k < Bearings; k++)
        {
            var way = IslandPlan.Compass(k * 360f / Bearings);
            if (!Beach(plan, way, out var lies) || taken != null && taken(new Vector2(lies.at.x, lies.at.z))) continue;
            float costs = lies.slope + TurnCosts * Vector2.Angle(way, went) / 90f;
            if (costs >= least) continue;
            least = costs;
            lies.at.y += depth;
            best = lies;
        }
        return best;
    }

    static bool Beach(IslandPlan plan, Vector2 way, out Lies lies)
    {
        lies = default;
        float t = plan.half;
        while (t > 0f && plan.Height(plan.centre + way * t) < 0f) t -= 6f;
        t += 6f;
        while (t > 0f && plan.Height(plan.centre + way * t) < 0f) t -= 1f;
        float edge = t;
        while (t > 0f && plan.Height(plan.centre + way * t) < High) t -= 0.5f;
        if (t <= 0f || edge - t > LooksInland) return false;
        var at = plan.centre + way * t;
        plan.Shape(at, out float coral, out float rock, out _);
        if (coral > 0.3f || rock > 0.3f) return false;
        float up = plan.Height(at - way * 2f), down = plan.Height(at + way * 2f);
        lies = new Lies { at = new Vector3(at.x, Mathf.Max(up, down), at.y), inland = -way, slope = (up - down) / 4f };
        return lies.slope is > -0.05f and < SteepestBeach;
    }
}
