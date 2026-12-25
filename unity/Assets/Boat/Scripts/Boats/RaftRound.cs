using System.Collections.Generic;
using UnityEngine;

// The way a raft taken off a beach goes (#1705, behind -pulled-up): along the shore with the stream, a little outside the breakers, to sand further round the same island, and up it, where she lies with her sail loose until she is found. Only sand that can be walked to from where she lay is chosen, by the beach and the shallows, no swimming and no climbing; where there is none she comes back to the sand she left. All of it is fixed by the island and the place she left, and she is there within MostTime.
public sealed class RaftRound
{
    public const float MostTime = 480f, LeastTime = 90f, Goes = 0.9f, Off = 14f, Nearest = 60f, Furthest = 320f, Wades = 0.9f, SteepestWalk = 0.8f, SailLoose = 0.7f, Inland = 14f, SteepestBeach = 0.3f;
    const int Bearings = 180;

    public readonly struct Shore
    {
        public readonly Vector2 edge, way;
        public readonly bool walked, sand;
        public readonly float up;

        public Shore(Vector2 edge, Vector2 way, bool walked, bool sand, float up) => (this.edge, this.way, this.walked, this.sand, this.up) = (edge, way, walked, sand, up);

        public Vector2 Lies => edge - way * up;
    }

    readonly List<Vector2> path = new();
    readonly List<float> gone = new();

    public Vector2 Ends => path[^1];
    public Vector2 Inward { get; private set; }
    public float Walk { get; private set; }
    public float Length => gone[^1];
    public float Takes => Mathf.Clamp(Length / Goes, LeastTime, MostTime);

    public (Vector2 at, float yaw, bool there) After(float seconds)
    {
        float along = Mathf.Clamp01(seconds / Takes) * Length;
        int k = 1;
        while (k < path.Count - 1 && gone[k] < along) k++;
        var way = path[k] - path[k - 1];
        float share = Mathf.Clamp01((along - gone[k - 1]) / Mathf.Max(gone[k] - gone[k - 1], 1e-3f));
        return (Vector2.Lerp(path[k - 1], path[k], share), Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, seconds >= Takes);
    }

    public static Shore[] ShoreOf(IslandPlan plan, float level)
    {
        var all = new Shore[Bearings];
        for (int k = 0; k < Bearings; k++) all[k] = At(plan, IslandPlan.Compass(k * 360f / Bearings), level);
        return all;
    }

    static Shore At(IslandPlan plan, Vector2 way, float level)
    {
        float H(float r) => plan.Height(plan.centre + way * r) - level;
        float t = plan.half;
        while (t > 0f && H(t) < 0f) t -= 4f;
        if (t <= 0f) return default;
        t += 4f;
        while (t > 0f && H(t) < 0f) t -= 0.5f;
        float up = 0f;
        while (up < Inland && H(t - up) < PulledUp.LiesAt) up += 0.5f;
        var lies = plan.centre + way * (t - up);
        plan.Shape(lies, out float coral, out float rock, out _);
        bool sand = up < Inland && coral < 0.3f && rock < 0.3f && H(t - up - 2f) - H(t - up + 2f) < SteepestBeach * 4f;
        return new Shore(plan.centre + way * t, way, H(t - 1.5f) < 1.5f * SteepestWalk + 0.3f || H(t + 1.5f) > -Wades, sand, up);
    }

    static bool Steps(IslandPlan plan, in Shore a, in Shore b, float level)
    {
        if (!a.walked || !b.walked) return false;
        int n = Mathf.Max(1, Mathf.CeilToInt((b.edge - a.edge).magnitude / 2f));
        if (n > 40) return false;
        float was = float.NaN;
        for (int i = 0; i <= n; i++)
        {
            var p = Vector2.Lerp(a.edge, b.edge, i / (float)n);
            float h = plan.Height(p) - level;
            if (h < -Wades || !float.IsNaN(was) && Mathf.Abs(h - was) > 2f * SteepestWalk) return false;
            was = h;
        }
        return true;
    }

    public static RaftRound From(IslandPlan plan, Vector2 raft, Vector2 stream, float level = 0f, System.Func<Vector2, bool> taken = null) =>
        From(plan, ShoreOf(plan, level), raft, stream, level, taken);

    public static RaftRound From(IslandPlan plan, Shore[] shore, Vector2 raft, Vector2 stream, float level = 0f, System.Func<Vector2, bool> taken = null)
    {
        int from = 0;
        for (int k = 1; k < Bearings; k++)
            if (shore[k].way != Vector2.zero && (shore[k].edge - raft).sqrMagnitude < (shore[from].edge - raft).sqrMagnitude) from = k;
        float best = float.MaxValue, walkTo = 0f;
        int to = from, turns = 1;
        for (int s = -1; s <= 1; s += 2)
        {
            float walk = 0f;
            for (int i = 1; i <= Bearings / 2 && walk < Furthest; i++)
            {
                int a = Around(from + s * (i - 1)), b = Around(from + s * i);
                if (!Steps(plan, shore[a], shore[b], level)) break;
                walk += (shore[b].edge - shore[a].edge).magnitude;
                if (!shore[b].sand || taken != null && taken(shore[b].Lies)) continue;
                var along = (shore[b].edge - shore[a].edge).normalized;
                float costs = Mathf.Abs(walk - Nearest * 2.5f) - 40f * Mathf.Clamp(Vector2.Dot(stream, along), -1f, 1f) + (walk < Nearest ? 500f : 0f);
                if (costs >= best) continue;
                (best, to, turns, walkTo) = (costs, b, s, walk);
            }
        }
        var round = new RaftRound { Walk = walkTo, Inward = -shore[to].way };
        round.Goto(raft);
        for (int k = from; k != to; k = Around(k + turns)) round.Goto(shore[k].edge + shore[k].way * Off);
        round.Goto(shore[to].edge + shore[to].way * Off);
        round.Goto(to == from && !shore[to].sand ? shore[to].edge - shore[to].way * 3f : shore[to].Lies);
        return round;
    }

    static int Around(int k) => (k % Bearings + Bearings) % Bearings;

    void Goto(Vector2 p)
    {
        if (path.Count > 0 && (path[^1] - p).magnitude < 0.5f) return;
        gone.Add(path.Count == 0 ? 0f : gone[^1] + (path[^1] - p).magnitude);
        path.Add(p);
    }
}
