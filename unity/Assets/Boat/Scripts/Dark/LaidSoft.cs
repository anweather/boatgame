// The laid light evened over a dark place's skin where no lamp is near (LaidLight, LaidPlace.softened): far off the shadow of a post or a neighbour is wide and faint, while one line of sight to a street of lamps says all or nothing; so a corner takes from those it is joined to, a few rounds of it, more the farther the nearest lamp is; near a lamp the shadows stay as sharp as they were.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class LaidSoft
{
    public const float SharpWithin = 5f, SoftOver = 8f, Share = 0.7f;
    const int Part = 512;

    public static void Even(Vector3[] at, Vector3[] way, int[] tris, LaidLamp[] lamps, int rounds, LaidOne[] light)
    {
        if (rounds == 0 || lamps.Length == 0 || light.Length == 0) return;
        var (own, first) = Welded(at, way);
        var (from, to) = Joined(own, first.Length, tris);
        var soft = new float[first.Length];
        var now = new LaidOne[first.Length];
        for (int i = 0; i < first.Length; i++) now[i] = light[first[i]];
        LowWork.For(0, Parts(first.Length), part =>
        {
            for (int i = part * Part; i < Math.Min(first.Length, (part + 1) * Part); i++) soft[i] = Share * Mathf.Clamp01((Nearest(at[first[i]], lamps) - SharpWithin) / SoftOver);
        });
        for (int round = 0; round < rounds; round++) now = Once(now, from, to, soft);
        for (int i = 0; i < light.Length; i++) light[i] = now[own[i]];
    }

    static int Parts(int many) => (many + Part - 1) / Part;

    static float Nearest(Vector3 at, LaidLamp[] lamps)
    {
        float least = float.MaxValue;
        foreach (var l in lamps) least = Mathf.Min(least, (l.at - at).sqrMagnitude);
        return Mathf.Sqrt(least);
    }

    static (int[] own, int[] first) Welded(Vector3[] at, Vector3[] way)
    {
        var known = new Dictionary<(int, int, int, int, int, int), int>();
        var own = new int[at.Length];
        var first = new List<int>();
        for (int i = 0; i < at.Length; i++)
        {
            Vector3 p = at[i] * 200f, n = way[i] * 4f;
            var key = (Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y), Mathf.RoundToInt(p.z), Mathf.RoundToInt(n.x), Mathf.RoundToInt(n.y), Mathf.RoundToInt(n.z));
            if (!known.TryGetValue(key, out own[i]))
            {
                known[key] = own[i] = first.Count;
                first.Add(i);
            }
        }
        return (own, first.ToArray());
    }

    static (int[] from, int[] to) Joined(int[] own, int many, int[] tris)
    {
        var from = new int[many + 1];
        foreach (int t in tris) from[own[t] + 1] += 2;
        for (int i = 0; i < many; i++) from[i + 1] += from[i];
        var next = new int[many + 1];
        for (int i = 0; i <= many; i++) next[i] = from[i];
        var to = new int[tris.Length * 2];
        for (int t = 0; t < tris.Length; t++)
        {
            int p = own[tris[t]];
            to[next[p]++] = own[tris[t - t % 3 + (t + 1) % 3]];
            to[next[p]++] = own[tris[t - t % 3 + (t + 2) % 3]];
        }
        return (from, to);
    }

    static LaidOne[] Once(LaidOne[] was, int[] from, int[] to, float[] soft)
    {
        var now = new LaidOne[was.Length];
        LowWork.For(0, Parts(was.Length), part =>
        {
            var sum = new LaidSum();
            for (int i = part * Part; i < Math.Min(was.Length, (part + 1) * Part); i++) now[i] = Between(was, i, from, to, soft[i], sum);
        });
        return now;
    }

    static LaidOne Between(LaidOne[] was, int i, int[] from, int[] to, float soft, LaidSum sum)
    {
        int many = from[i + 1] - from[i];
        if (soft <= 0f || many == 0) return was[i];
        sum.Clear();
        float sky = 0f, each = soft / many;
        var thrown = Vector4.zero;
        void Take(LaidOne l, float share)
        {
            sum.Add(l.firstGroup, l.first * share);
            sum.Add(l.secondGroup, l.second * share);
            sum.way += l.way * (LaidLight.Bright(l.Lamps) * share);
            sky += l.sky * share;
            thrown += l.thrown * share;
        }
        Take(was[i], 1f - soft);
        for (int k = from[i]; k < from[i + 1]; k++) Take(was[to[k]], each);
        var laid = sum.Two();
        (laid.sky, laid.thrown) = (sky, thrown);
        return laid;
    }
}
