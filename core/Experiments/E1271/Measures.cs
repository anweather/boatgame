// What a roost up in alarm looks like as numbers. Look: how aligned its birds are, all together and each with its nearest seven, how much it goes round its own middle, how many birds are left more than 15 m from any other and in how many groups, its size, how many birds touch or are in the ground, how near the hawk's body comes. TurnShared: how the flock's turn crosses it, by each bird's own delay behind the flock's heading (as the starlings over Rome were measured). TurnPassed: who turns for the hawk, by flying the same alarm twice, with the hawk's fright near it and without.
using System;
using System.Collections.Generic;
using UnityEngine;

public struct Look
{
    public float up, polar, local, mill, alone, groups, wide, tall, gap, touching, under, off, hawk;

    public static Look operator +(Look a, Look b) => Each(a, b, (x, y) => x + y);

    public static Look operator /(Look a, float n) => Each(a, a, (x, _) => x / n);

    static Look Each(Look a, Look b, Func<float, float, float> f) => new()
    {
        up = f(a.up, b.up), polar = f(a.polar, b.polar), local = f(a.local, b.local), mill = f(a.mill, b.mill), alone = f(a.alone, b.alone), groups = f(a.groups, b.groups),
        wide = f(a.wide, b.wide), tall = f(a.tall, b.tall), gap = f(a.gap, b.gap), touching = f(a.touching, b.touching), under = f(a.under, b.under), off = f(a.off, b.off), hawk = f(a.hawk, b.hawk),
    };
}

public static class Measures
{
    public const float Alone = 15f, DrawnSpan = 0.75f * 1.7f;
    public const int Near = 7;

    static readonly List<int> flying = new(), left = new();
    static readonly Stack<int> reached = new();
    static readonly float[] nearD = new float[Near];
    static readonly int[] nearI = new int[Near];

    public static Look Of(Roost r, float within = float.MaxValue)
    {
        flying.Clear();
        for (int i = 0; i < r.Count; i++)
            if (r.up[i] && r.plan[i].doing == BirdDoing.Alarmed && r.going[i].sqrMagnitude > 1f && new Vector2(r.at[i].x - r.terns.roost.x, r.at[i].z - r.terns.roost.z).magnitude < within) flying.Add(i);
        int n = flying.Count;
        var look = new Look { up = n, hawk = float.MaxValue };
        if (n < 2) return look;
        var centre = Vector3.zero;
        var way = Vector3.zero;
        foreach (int i in flying)
        {
            centre += r.at[i] / n;
            way += r.going[i].normalized / n;
        }
        look.polar = way.magnitude;
        look.off = new Vector2(centre.x - r.terns.roost.x, centre.z - r.terns.roost.z).magnitude;
        float round = 0f;
        var least = Vector3.positiveInfinity;
        var most = least * -1f;
        foreach (int i in flying)
        {
            var out_ = r.at[i] - centre;
            var dir = r.going[i];
            out_.y = dir.y = 0f;
            round += Vector3.Cross(out_.normalized, dir.normalized).y / n;
            least = Vector3.Min(least, r.at[i]);
            most = Vector3.Max(most, r.at[i]);
            int found = 0;
            foreach (int j in flying)
                if (i != j) found = NeighbourGrid.Keep(nearI, nearD, found, j, (r.at[j] - r.at[i]).magnitude);
            float same = 0f;
            for (int k = 0; k < found; k++) same += Vector3.Dot(r.going[i].normalized, r.going[nearI[k]].normalized) / found;
            look.local += same / n;
            look.gap += nearD[0] / n;
            if (nearD[0] > Alone) look.alone++;
            if (nearD[0] < DrawnSpan) look.touching++;
            if (r.at[i].y < r.terns.island.Height(new Vector2(r.at[i].x, r.at[i].z))) look.under++;
            look.hawk = Math.Min(look.hawk, (r.at[i] - r.hawkAt).magnitude);
        }
        look.mill = Mathf.Abs(round);
        look.wide = Mathf.Max(most.x - least.x, most.z - least.z);
        look.tall = most.y - least.y;
        look.groups = Groups(r);
        return look;
    }

    static int Groups(Roost r)
    {
        left.Clear();
        left.AddRange(flying);
        int groups = 0;
        while (left.Count > 0)
        {
            groups++;
            reached.Push(left[left.Count - 1]);
            left.RemoveAt(left.Count - 1);
            while (reached.Count > 0)
            {
                var p = r.at[reached.Pop()];
                for (int k = left.Count - 1; k >= 0; k--)
                {
                    if ((r.at[left[k]] - p).sqrMagnitude > Alone * Alone) continue;
                    reached.Push(left[k]);
                    left[k] = left[left.Count - 1];
                    left.RemoveAt(left.Count - 1);
                }
            }
        }
        return groups;
    }

    public static float Quantile(List<float> from, float q)
    {
        if (from.Count == 0) return float.NaN;
        var sorted = new List<float>(from);
        sorted.Sort();
        float at = q * (sorted.Count - 1);
        int k = (int)at;
        return k + 1 < sorted.Count ? Mathf.Lerp(sorted[k], sorted[k + 1], at - k) : sorted[k];
    }
}

public sealed class TurnShared
{
    public const float From = 5f, To = 12f, Most = 1.5f;

    public float seconds, speed, apart, turned;

    public static TurnShared Of(Roost r, double stoop, float dt)
    {
        int n = r.Count, frames = (int)Math.Round((To - From) / dt), before = (int)Math.Round((From + 1f) / dt), most = (int)Math.Round(Most / dt);
        var way = new float[n][];
        for (int i = 0; i < n; i++) way[i] = new float[frames];
        var mean = new float[frames];
        var at = new Vector3[n];
        var there = new bool[n];
        Array.Fill(there, true);
        for (int k = 0; k < before; k++) r.Step(stoop - 1.0 + k * (double)dt, dt);
        for (int k = 0; k < frames; k++)
        {
            r.Step(stoop + From + k * (double)dt, dt);
            var sum = Vector3.zero;
            for (int i = 0; i < n; i++)
            {
                there[i] &= r.up[i];
                way[i][k] = Mathf.Atan2(r.going[i].x, r.going[i].z) * Mathf.Rad2Deg;
                sum += new Vector3(r.going[i].x, 0f, r.going[i].z).normalized;
            }
            mean[k] = Mathf.Atan2(sum.x, sum.z) * Mathf.Rad2Deg;
            if (k > 0) mean[k] = mean[k - 1] + Mathf.DeltaAngle(mean[k - 1], mean[k]);
            if (k == frames / 2) Array.Copy(r.at, at, n);
        }
        var late = new List<float>();
        var who = new List<Vector3>();
        var found = new TurnShared { turned = Mathf.Abs(mean[frames - 1] - mean[0]) };
        for (int i = 0; i < n; i++)
        {
            if (!there[i]) continue;
            float best = float.MaxValue;
            int shift = 0;
            for (int d = -most; d <= most; d++)
            {
                float sum = 0f;
                for (int k = most; k < frames - most; k++)
                {
                    float off = Mathf.DeltaAngle(way[i][k], mean[k - d]);
                    sum += off * off / (frames - 2 * most);
                }
                if (sum >= best) continue;
                best = sum;
                shift = d;
            }
            found.apart += Mathf.Sqrt(best);
            late.Add(shift * dt);
            who.Add(at[i]);
        }
        found.apart /= Math.Max(late.Count, 1);
        found.seconds = Measures.Quantile(late, 0.95f) - Measures.Quantile(late, 0.05f);
        found.speed = Speed(who, late);
        return found;
    }

    static float Speed(List<Vector3> at, List<float> late)
    {
        int n = at.Count;
        if (n < 4) return float.NaN;
        var middle = Vector3.zero;
        float mean = 0f;
        for (int k = 0; k < n; k++)
        {
            middle += at[k] / n;
            mean += late[k] / n;
        }
        float xx = 0f, xz = 0f, zz = 0f, xt = 0f, zt = 0f;
        for (int k = 0; k < n; k++)
        {
            float x = at[k].x - middle.x, z = at[k].z - middle.z, t = late[k] - mean;
            xx += x * x; xz += x * z; zz += z * z; xt += x * t; zt += z * t;
        }
        float det = xx * zz - xz * xz;
        var slope = new Vector2((xt * zz - zt * xz) / det, (zt * xx - xt * xz) / det);
        return 1f / slope.magnitude;
    }
}

public sealed class TurnPassed
{
    public const float Turned = 15f, Watched = 4f, From = 2.5f;

    public int birds, turned, frightened;

    public static TurnPassed Of(Func<Roost> make, double stoop, float dt)
    {
        var with = make();
        var without = make();
        without.hawkScares = false;
        with.catches = without.catches = false;
        int before = (int)Math.Round((1f + From) / dt), watched = (int)Math.Round(Watched / dt), n = with.Count;
        for (int k = 0; k < before; k++) without.Step(stoop - 1.0 + k * (double)dt, dt);
        with.CopyFrom(without);
        var turned = new bool[n];
        var frightened = new bool[n];
        float within = with.steered == Steered.NearestSeven ? with.rules.frightWithin : 40f;
        for (int k = 0; k < watched; k++)
        {
            double clock = stoop + From + k * (double)dt;
            with.Step(clock, dt);
            without.Step(clock, dt);
            for (int i = 0; i < n; i++)
            {
                if (turned[i] || !with.up[i] || !without.up[i] || with.going[i].sqrMagnitude < 4f || without.going[i].sqrMagnitude < 4f) continue;
                frightened[i] |= (with.at[i] - with.hawkAt).magnitude < within;
                turned[i] = Vector3.Angle(with.going[i], without.going[i]) > Turned;
            }
        }
        var found = new TurnPassed { birds = n };
        for (int i = 0; i < n; i++)
        {
            if (!turned[i]) continue;
            found.turned++;
            if (frightened[i]) found.frightened++;
        }
        return found;
    }
}
