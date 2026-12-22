using System;
using System.Collections.Generic;
using UnityEngine;

// A lagoon read from an island's ground along rays from its middle: where each ray's reef crest stands and how deep the water over it is, and the lagoon's floor inside the crests, for the tide's experiments.
public sealed class RingScan
{
    public const float Step = 1f, ReefBelow = -4f, LowLand = 1f;
    public readonly int rays;
    public readonly Vector2 middle;
    public readonly float[] crestAt, crestHeight, crestWidth;
    public readonly bool[] closed;
    readonly List<(float height, float area)> floor = new();
    float[] floorHeights, floorAreaBelow;

    public RingScan(Func<Vector2, float> ground, Vector2 middle, float reach, float window, int rays = 1440)
    {
        this.rays = rays;
        this.middle = middle;
        crestAt = new float[rays];
        crestHeight = new float[rays];
        crestWidth = new float[rays];
        closed = new bool[rays];
        float turn = 2f * Mathf.PI / rays;
        int steps = (int)(reach / Step);
        var heights = new float[steps + 1];
        for (int k = 0; k < rays; k++)
        {
            float a = k * turn;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            for (int s = 0; s <= steps; s++) heights[s] = ground(middle + way * (s * Step));
            float most = float.MinValue;
            int at = 0, until = -1;
            bool land = false;
            for (int s = steps; s >= 0 && s >= until; s--)
            {
                float h = heights[s];
                if (until < 0 && h > ReefBelow) until = s - (int)(window / Step);
                if (h >= 0f)
                {
                    land = true;
                    most = h;
                    at = s;
                    break;
                }
                if (h > most)
                {
                    most = h;
                    at = s;
                }
            }
            closed[k] = land;
            crestAt[k] = at * Step;
            crestHeight[k] = most;
            crestWidth[k] = Mathf.Max(at * Step, 1f) * turn;
            for (int s = 1; s < at; s++)
                if (heights[s] < LowLand) floor.Add((heights[s], s * Step * turn * Step));
        }
        floor.Sort((p, q) => p.height.CompareTo(q.height));
        floorHeights = new float[floor.Count];
        floorAreaBelow = new float[floor.Count + 1];
        for (int i = 0; i < floor.Count; i++)
        {
            floorHeights[i] = floor[i].height;
            floorAreaBelow[i + 1] = floorAreaBelow[i] + floor[i].area;
        }
    }

    public float Area(float level)
    {
        int i = Array.BinarySearch(floorHeights, level);
        if (i < 0) i = ~i;
        return floorAreaBelow[i];
    }

    public sealed class Opening
    {
        public int from, to;
        public float width, deepest, bearing;
        public float Section(float level, RingScan ring)
        {
            float a = 0f;
            for (int k = from; k != (to + 1) % ring.rays; k = (k + 1) % ring.rays) a += ring.crestWidth[k] * ring.Depth(k, level);
            return a;
        }
        public IEnumerable<int> Rays(int rays)
        {
            for (int k = from; k != (to + 1) % rays; k = (k + 1) % rays) yield return k;
        }
    }

    public List<Opening> Openings(float deeperThan, float leastWidth)
    {
        var found = new List<Opening>();
        bool In(int k) => !closed[k] && crestHeight[k] < -deeperThan;
        int start = 0;
        while (start < rays && In(start)) start++;
        if (start == rays) return found;
        Opening now = null;
        for (int n = 1; n <= rays; n++)
        {
            int k = (start + n) % rays;
            if (In(k))
            {
                if (now == null) now = new Opening { from = k, deepest = float.MaxValue };
                now.to = k;
                now.width += crestWidth[k];
                if (crestHeight[k] < now.deepest)
                {
                    now.deepest = crestHeight[k];
                    now.bearing = Bearing(k);
                }
            }
            else if (now != null)
            {
                if (now.width >= leastWidth) found.Add(now);
                now = null;
            }
        }
        return found;
    }

    public float Depth(int ray, float level) => closed[ray] ? 0f : Mathf.Max(0f, level - crestHeight[ray]);

    public int Nearest(float bearingDegrees) => (int)Mathf.Repeat(Mathf.Round(bearingDegrees / 360f * rays), rays);

    public float Bearing(int ray) => ray * 360f / rays;
}
