// Fallen stones wedged in broken rock where a player would be held (brief 619), told on a grid of a metre: in each column rock from one height up to another, and what lies under it, a cave one walks in, left as it is. Between the columns their tops are drawn out evenly, and they end within half a metre of the last.
using System.Collections.Generic;
using UnityEngine;

public sealed class WedgedStones
{
    const float Falls = 1.5f, Ends = 0.5f;

    readonly Dictionary<long, (float lo, float hi)> all = new();

    public WedgedStones(int[] at, float[] spans)
    {
        for (int k = 0; 2 * k < at.Length; k++) all[Key(at[2 * k], at[2 * k + 1])] = (spans[2 * k], spans[2 * k + 1]);
    }

    public WedgedStones(WedgedStones before)
    {
        if (before == null) return;
        foreach (var one in before.all) all[one.Key] = one.Value;
    }

    public int Count => all.Count;

    public static bool Same(WedgedStones a, WedgedStones b, int x0, int z0, int x1, int z1) => Same(a, b, x0, z0, x1, z1, out _, out _);

    public static bool Same(WedgedStones a, WedgedStones b, int x0, int z0, int x1, int z1, out float least, out float most)
    {
        (least, most) = (float.MaxValue, float.MinValue);
        if (ReferenceEquals(a, b)) return true;
        bool same = true;
        for (int z = z0; z <= z1; z++)
            for (int x = x0; x <= x1; x++)
            {
                long key = Key(x, z);
                (float lo, float hi) here = default, there = default;
                bool lay = a != null && a.all.TryGetValue(key, out here), lies = b != null && b.all.TryGetValue(key, out there);
                if (lay) (least, most) = (Mathf.Min(least, here.lo), Mathf.Max(most, here.hi));
                if (lies) (least, most) = (Mathf.Min(least, there.lo), Mathf.Max(most, there.hi));
                same &= lay == lies && here == there;
            }
        return same;
    }

    public HashSet<(int x, int z)> Tiles()
    {
        var tiles = new HashSet<(int x, int z)>();
        foreach (long key in all.Keys) tiles.Add(((int)(key >> 32) >> 5, (int)(uint)key >> 5));
        return tiles;
    }

    public IEnumerable<(int x, int z, float high)> Highs()
    {
        foreach (var one in all) yield return ((int)(one.Key >> 32), (int)(uint)one.Key, one.Value.hi);
    }

    static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

    public void Told(out int[] at, out float[] spans)
    {
        var keys = new List<long>(all.Keys);
        keys.Sort();
        (at, spans) = (new int[2 * keys.Count], new float[2 * keys.Count]);
        for (int k = 0; k < keys.Count; k++)
        {
            (at[2 * k], at[2 * k + 1]) = ((int)(keys[k] >> 32), (int)(uint)keys[k]);
            (spans[2 * k], spans[2 * k + 1]) = all[keys[k]];
        }
    }

    public bool Wedge(int x, int z, float lo, float hi)
    {
        long key = Key(x, z);
        bool lies = all.TryGetValue(key, out var had);
        if (lies && had.lo <= lo && had.hi >= hi) return false;
        all[key] = lies ? (Mathf.Min(had.lo, lo), Mathf.Max(had.hi, hi)) : (lo, hi);
        return true;
    }

    public bool Holds(float x, float y, float z) => Lies(x, z, y, out _, out float high) && y < high;

    public float HighAt(float x, float z) => Lies(x, z, float.MaxValue, out float least, out float high) && high > least ? high : BrokenCliffs.NoHeap;

    bool Lies(float x, float z, float over, out float least, out float high)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(z);
        float a = x - i, b = z - j, most = float.MinValue, sum = 0f, there = 0f;
        least = float.MinValue;
        for (int k = 0; k < 4; k++)
        {
            float share = ((k & 1) == 0 ? 1f - a : a) * (k < 2 ? 1f - b : b);
            if (share <= 0f || !all.TryGetValue(Key(i + (k & 1), j + (k >> 1)), out var s) || s.lo >= over) continue;
            (most, least) = (Mathf.Max(most, s.hi), Mathf.Max(least, s.lo));
            sum += share * s.hi;
            there += share;
        }
        high = sum + (1f - there) * (most - Falls);
        return there >= Ends;
    }
}
