using System.Collections.Generic;
using UnityEngine;

// Experiment #1510's trial lagoon: its water level stepped from the sea's tide through every opening in its reef (each gap, each break and the crest itself where it is under water), the flow through each set by the head between sea and lagoon against the loss of the water's speed and the reef's roughness, so the stream in the gap is the lagoon's filling and emptying shared among its openings.
public sealed class LagoonTrial
{
    public const float Gravity = 9.81f, Roughness = 0.035f, Bin = 0.01f;

    public sealed class Way
    {
        public float height, width;
        public bool gap;
    }

    readonly List<Way> ways = new();
    readonly RingScan ring;
    readonly float across;
    public float Level { get; private set; }
    public float Through { get; private set; }
    public float GapFlow { get; private set; }

    public LagoonTrial(RingScan ring, float across, HashSet<int> gapRays, float raiseCrest)
    {
        this.ring = ring;
        this.across = across;
        var bins = new Dictionary<int, Way>();
        for (int k = 0; k < ring.rays; k++)
        {
            if (ring.closed[k]) continue;
            if (gapRays.Contains(k))
            {
                ways.Add(new Way { height = ring.crestHeight[k], width = ring.crestWidth[k], gap = true });
                continue;
            }
            float h = ring.crestHeight[k] + raiseCrest;
            int b = Mathf.FloorToInt(h / Bin);
            if (!bins.TryGetValue(b, out var w)) bins[b] = w = new Way { height = (b + 0.5f) * Bin };
            w.width += ring.crestWidth[k];
        }
        ways.AddRange(bins.Values);
    }

    public float Speed(float height, float sea, float lagoon)
    {
        float depth = Mathf.Max(sea, lagoon) - height;
        if (depth <= 0f) return 0f;
        float head = sea - lagoon;
        float loss = 1f / (2f * Gravity) + Roughness * Roughness * across / Mathf.Pow(depth, 4f / 3f);
        return Mathf.Sign(head) * Mathf.Sqrt(Mathf.Abs(head) / loss);
    }

    float Inflow(float sea, float lagoon, out float gap)
    {
        float all = 0f;
        gap = 0f;
        foreach (var w in ways)
        {
            float depth = Mathf.Max(sea, lagoon) - w.height;
            if (depth <= 0f) continue;
            float q = w.width * depth * Speed(w.height, sea, lagoon);
            all += q;
            if (w.gap) gap += q;
        }
        return all;
    }

    public void Start(float level) => Level = level;

    public void Step(float sea, float dt)
    {
        float lo = Mathf.Min(Level, sea), hi = Mathf.Max(Level, sea);
        for (int i = 0; i < 40; i++)
        {
            float mid = 0.5f * (lo + hi);
            float area = Mathf.Max(ring.Area(0.5f * (mid + Level)), 1f);
            if (area * (mid - Level) - dt * Inflow(sea, mid, out _) > 0f) hi = mid;
            else lo = mid;
        }
        Level = 0.5f * (lo + hi);
        Through = Inflow(sea, Level, out float g);
        GapFlow = g;
    }
}
