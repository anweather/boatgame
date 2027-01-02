// The lines on a skin made light (#1770): where faces of two kinds meet the line between them holds as a skin's own edge does, and a point on a seam goes into another of that seam, or onto the straight between two, when SkinSeams says so.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class LightSkin
{
    void Parted(bool[] kinds)
    {
        for (int t = 0; t < faces; t++)
            for (int k = 0; k < 3 && !dead[t]; k++)
            {
                int a = corner[3 * t + k], b = corner[3 * t + (k + 1) % 3], o = Beyond(t, a, b);
                if (o < 0 || kinds[o] == kinds[t]) continue;
                var along = at[b] - at[a];
                var m = Vector3.Cross(along, Vector3.Cross(at[corner[3 * t + 1]] - at[corner[3 * t]], at[corner[3 * t + 2]] - at[corner[3 * t]])).normalized;
                Plane(a, m, at[a], along.sqrMagnitude);
                Plane(b, m, at[a], along.sqrMagnitude);
            }
    }

    int Beyond(int t, int a, int b)
    {
        for (int c = head[a]; c >= 0; c = next[c])
        {
            int o = c / 3;
            if (o != t && !dead[o] && (corner[3 * o] == b || corner[3 * o + 1] == b || corner[3 * o + 2] == b)) return o;
        }
        return -1;
    }

    public bool Gone(int v) => head[v] < 0;

    public void Put(int v, Vector3 to)
    {
        at[v] = to;
        ages[v]++;
        Ring(v, ringA);
        foreach (int o in ringA) Offer(v, o);
    }

    public bool Into(int gone, int stays) => head[gone] >= 0 && head[stays] >= 0 && held[stays] && Close(stays, gone);

    public void Crumbs(float least)
    {
        var from = SkinBench.AtLeast(ref desk.from, points);
        for (int v = 0; v < points; v++) from[v] = -1;
        var line = ringA;
        for (int v = 0; v < points; v++)
        {
            if (from[v] >= 0 || head[v] < 0) continue;
            line.Clear();
            line.Add(v);
            from[v] = v;
            Vector3 lo = at[v], hi = lo;
            bool holds = false;
            for (int k = 0; k < line.Count; k++)
            {
                lo = Vector3.Min(lo, at[line[k]]);
                hi = Vector3.Max(hi, at[line[k]]);
                holds |= held[line[k]];
                for (int c = head[line[k]]; c >= 0; c = next[c])
                    if (!dead[c / 3])
                        for (int i = 0; i < 3; i++)
                        {
                            int o = corner[c / 3 * 3 + i];
                            if (from[o] >= 0) continue;
                            from[o] = v;
                            line.Add(o);
                        }
            }
            if (holds || (hi - lo).magnitude >= least) continue;
            foreach (int o in line)
            {
                for (int c = head[o]; c >= 0; c = next[c])
                    if (!dead[c / 3])
                    {
                        dead[c / 3] = true;
                        left--;
                    }
                head[o] = -1;
            }
        }
    }

    internal sealed class Desk
    {
        public double[] q;
        public Vector3[] at;
        public int[] corner, next, head, tail, ages, marked, from;
        public bool[] held, dead;
        public byte[] walls;
        internal Edge[] heap;
        public readonly List<int> ringA = new(), ringB = new();
        public readonly List<Vector3> some = new();
    }

    public void Spent()
    {
        desk.heap = heap;
        SkinBench.Here.desk = desk;
    }
}
