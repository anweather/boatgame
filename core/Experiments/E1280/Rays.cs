// Wave rays traced in over an island's sea floor (#1280): the speed at each depth by the full dispersion relation, each ray turned toward the slower water by the speed's gradient across it (Snell's law in small steps) and stopped where the waves break, then how much of the open sea's crest width lands on each stretch of the shore.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class SeaFloor
{
    public readonly int n;
    public readonly float step, reach;
    public readonly float[] heights;

    public SeaFloor(Func<Vector2, float> height, float reach, int n)
    {
        this.n = n;
        this.reach = reach;
        step = 2f * reach / (n - 1);
        heights = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) heights[j * n + i] = height(At(i, j));
    }

    public Vector2 At(int i, int j) => new Vector2(-reach + i * step, -reach + j * step);

    public bool Inside(Vector2 p) => p.x > -reach && p.y > -reach && p.x < reach && p.y < reach;

    public float Bilinear(float[] v, Vector2 p)
    {
        float gx = Mathf.Clamp((p.x + reach) / step, 0f, n - 1.001f), gy = Mathf.Clamp((p.y + reach) / step, 0f, n - 1.001f);
        int i = (int)gx, j = (int)gy;
        float fx = gx - i, fy = gy - j;
        int k = j * n + i;
        return Mathf.Lerp(Mathf.Lerp(v[k], v[k + 1], fx), Mathf.Lerp(v[k + n], v[k + n + 1], fx), fy);
    }
}

public static class Waves
{
    public const float Gravity = 9.81f;

    public static float Number(float period, float depth)
    {
        float w = 2f * Mathf.PI / period;
        float k0 = w * w / Gravity;
        if (depth <= 0f) return 1e3f;
        float k = k0 / Mathf.Sqrt((float)Math.Tanh(k0 * depth));
        for (int it = 0; it < 8; it++)
        {
            float t = (float)Math.Tanh(k * depth);
            float f = Gravity * k * t - w * w;
            float df = Gravity * t + Gravity * k * depth * (1f - t * t);
            k -= f / df;
        }
        return k;
    }

    public static float Speed(float period, float depth) => 2f * Mathf.PI / period / Number(period, depth);

    public static float GroupSpeed(float period, float depth)
    {
        float k = Number(period, depth), kd = k * depth;
        float c = 2f * Mathf.PI / period / k;
        return kd > 20f ? c * 0.5f : c * 0.5f * (1f + 2f * kd / (float)Math.Sinh(2f * kd));
    }

    public static float Shoaling(float period, float depth) => Mathf.Sqrt(Gravity * period / (4f * Mathf.PI) / GroupSpeed(period, depth));
}

public struct Ray
{
    public Vector2 start, end, way;
    public bool landed;
    public List<Vector2> path;
}

public sealed class Tracer
{
    public const float RayApart = 2f, StepAtMost = 1f, FloorDepth = 0.05f;

    readonly SeaFloor floor;
    readonly float period, breakDepth;
    readonly float[] speed, slopeX, slopeY;

    public Tracer(SeaFloor floor, float period, float breakDepth)
    {
        this.floor = floor;
        this.period = period;
        this.breakDepth = breakDepth;
        int n = floor.n, count = n * n;
        speed = new float[count];
        slopeX = new float[count];
        slopeY = new float[count];
        for (int k = 0; k < count; k++) speed[k] = Waves.Speed(period, Mathf.Max(-floor.heights[k], FloorDepth));
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int l = Math.Max(i - 1, 0), r = Math.Min(i + 1, n - 1), d = Math.Max(j - 1, 0), u = Math.Min(j + 1, n - 1);
                slopeX[j * n + i] = (speed[j * n + r] - speed[j * n + l]) / ((r - l) * floor.step);
                slopeY[j * n + i] = (speed[u * n + i] - speed[d * n + i]) / ((u - d) * floor.step);
            }
    }

    float Depth(Vector2 p) => -floor.Bilinear(floor.heights, p);

    float Turn(Vector2 p, Vector2 way)
    {
        float c = floor.Bilinear(speed, p);
        float across = floor.Bilinear(slopeX, p) * -way.y + floor.Bilinear(slopeY, p) * way.x;
        return -across / c;
    }

    public List<Ray> Trace(Vector2 toward, bool keepPaths)
    {
        var rays = new List<Ray>();
        var side = new Vector2(-toward.y, toward.x);
        float half = floor.reach * 1.4143f, ds = Mathf.Min(StepAtMost, floor.step / 3f);
        for (float s = -half; s <= half; s += RayApart)
        {
            var p = side * s - toward * half;
            for (float t = 0f; t < 2f * half && !floor.Inside(p); t += ds) p += toward * ds;
            if (!floor.Inside(p)) continue;
            var ray = new Ray { start = p, path = keepPaths ? new List<Vector2> { p } : null };
            float angle = Mathf.Atan2(toward.y, toward.x);
            int steps = (int)(4f * half / ds);
            for (int k = 0; k < steps; k++)
            {
                var way = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                var mid = p + way * (ds * 0.5f);
                float midAngle = angle + Turn(p, way) * ds * 0.5f;
                var midWay = new Vector2(Mathf.Cos(midAngle), Mathf.Sin(midAngle));
                angle += Turn(mid, midWay) * ds;
                p += midWay * ds;
                if (keepPaths && k % 4 == 0) ray.path.Add(p);
                if (!floor.Inside(p)) break;
                if (Depth(p) < breakDepth)
                {
                    ray.landed = true;
                    break;
                }
            }
            ray.end = p;
            ray.way = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            rays.Add(ray);
        }
        return rays;
    }

    public const float FarthestOff = 15f, LeastWindow = 15f, GrazingAtLeast = 0.25f, Most = 2.5f;

    public static float[] Refraction(Shore shore, Shore breaking, List<Ray> rays, out int landed, out int lost)
    {
        var onBreaking = OnLine(breaking, rays, out landed, out lost);
        var o = new float[shore.line.Count];
        for (int i = 0; i < o.Length; i++) o[i] = onBreaking[Nearest(breaking, shore.line[i], float.MaxValue)];
        return o;
    }

    static int Nearest(Shore line, Vector2 p, float within)
    {
        int best = -1;
        float near = within;
        for (int i = 0; i < line.line.Count; i++)
        {
            float d = (line.line[i] - p).sqrMagnitude;
            if (d < near)
            {
                near = d;
                best = i;
            }
        }
        return best;
    }

    static float[] OnLine(Shore shore, List<Ray> rays, out int landed, out int lost)
    {
        int count = shore.line.Count;
        var crest = new float[count];
        var waySum = new Vector2[count];
        landed = 0;
        lost = 0;
        foreach (var r in rays)
        {
            if (!r.landed) continue;
            int best = Nearest(shore, r.end, FarthestOff * FarthestOff);
            if (best < 0)
            {
                lost++;
                continue;
            }
            landed++;
            crest[best] += RayApart;
            waySum[best] += r.way;
        }
        int w = Mathf.Max(2, Mathf.CeilToInt(LeastWindow / shore.step));
        var factor = new float[count];
        for (int i = 0; i < count; i++)
        {
            float sum = 0f;
            var way = Vector2.zero;
            for (int d = -w; d <= w; d++)
            {
                sum += crest[shore.Wrap(i + d)];
                way += waySum[shore.Wrap(i + d)];
            }
            if (sum <= 0f) continue;
            var along = (shore.line[shore.Wrap(i + 1)] - shore.line[shore.Wrap(i - 1)]).normalized;
            var u = way.normalized;
            float facing = Mathf.Max(Mathf.Abs(along.x * u.y - along.y * u.x), GrazingAtLeast);
            factor[i] = Mathf.Min(Mathf.Sqrt(sum / ((2 * w + 1) * shore.step * facing)), Most);
        }
        return factor;
    }
}
