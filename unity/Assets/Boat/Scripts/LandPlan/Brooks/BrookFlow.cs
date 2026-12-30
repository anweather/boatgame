// Where rain runs on an island as its ground is drawn (#1819, brooks): over the ground's own points, every hollow filled to the lip it would run over at, each point's way down and how much ground drains through it, in square metres. The sea is what lies low and is joined to the edge of the grid; a low hollow behind a beach is land. Plain sums, the same on every machine.
using System.Collections.Generic;
using UnityEngine;

public sealed class BrookFlow
{
    public const float Sea = -0.08f;

    public readonly int n;
    public readonly float step, half;
    public readonly float[] high, filled, area;
    public readonly int[] down;
    public bool[] sea { get; private set; }

    public BrookFlow(float[] high, int n, float step, float half)
    {
        (this.high, this.n, this.step, this.half) = (high, n, step, half);
        filled = new float[high.Length];
        area = new float[high.Length];
        down = new int[high.Length];
        var order = Flooded();
        for (int k = order.Count - 1; k >= 0; k--)
        {
            int at = order[k];
            area[at] += step * step;
            down[at] = Steepest(at);
            if (down[at] >= 0) area[down[at]] += area[at];
        }
    }

    public Vector2 At(int k) => new(k % n * step - half, k / n * step - half);

    static readonly (int x, int y)[] round = { (-1, -1), (0, -1), (1, -1), (-1, 0), (1, 0), (-1, 1), (0, 1), (1, 1) };

    int Beside(int k, int o)
    {
        int x = k % n + round[o].x, y = k / n + round[o].y;
        return x >= 0 && y >= 0 && x < n && y < n ? y * n + x : -1;
    }

    bool[] OpenSea()
    {
        var sea = new bool[high.Length];
        var next = new Queue<int>();
        for (int k = 0; k < high.Length; k++)
            if (high[k] <= Sea && (k % n == 0 || k / n == 0 || k % n == n - 1 || k / n == n - 1)) (sea[k], _) = (true, Later(next, k));
        while (next.Count > 0)
            Joins(next.Dequeue(), sea, next);
        return sea;
    }

    void Joins(int at, bool[] sea, Queue<int> next)
    {
        for (int k = 0; k < round.Length; k++)
            if (Beside(at, k) is var o && o >= 0 && !sea[o] && high[o] <= Sea) (sea[o], _) = (true, Later(next, o));
    }

    static bool Later(Queue<int> next, int k)
    {
        next.Enqueue(k);
        return true;
    }

    bool Ashore(int k)
    {
        for (int b = 0; b < round.Length; b++)
            if (Beside(k, b) is var o && o >= 0 && !sea[o]) return true;
        return false;
    }

    List<int> Flooded()
    {
        sea = OpenSea();
        var order = new List<int>();
        var heap = new Heap();
        var met = new bool[high.Length];
        for (int k = 0; k < high.Length; k++)
        {
            down[k] = -1;
            if (!sea[k]) continue;
            (met[k], filled[k]) = (true, high[k]);
            if (Ashore(k)) heap.Put(high[k], k);
        }
        while (heap.Take(out float level, out int at))
        {
            if (!sea[at]) order.Add(at);
            for (int k = 0; k < round.Length; k++)
            {
                int o = Beside(at, k);
                if (o < 0 || met[o]) continue;
                (met[o], down[o], filled[o]) = (true, at, Mathf.Max(high[o], level));
                heap.Put(filled[o], o);
            }
        }
        return order;
    }

    int Steepest(int at)
    {
        int best = down[at];
        float most = 0f;
        for (int k = 0; k < round.Length; k++)
        {
            int o = Beside(at, k);
            if (o < 0) continue;
            bool aside = round[k].x != 0 && round[k].y != 0;
            float falls = (filled[at] - filled[o]) / (aside ? 1.41421f : 1f);
            if (falls > most) (most, best) = (falls, o);
        }
        return best;
    }

    sealed class Heap
    {
        ulong[] all = new ulong[4096];
        int count;

        static ulong Ranked(float level, int at)
        {
            uint bits = (uint)System.BitConverter.SingleToInt32Bits(level + 0f);
            return (ulong)((bits & 0x80000000u) != 0 ? ~bits : bits | 0x80000000u) << 32 | (uint)at;
        }

        static float LevelOf(ulong ranked)
        {
            uint bits = (uint)(ranked >> 32);
            return System.BitConverter.Int32BitsToSingle((int)((bits & 0x80000000u) != 0 ? bits & 0x7FFFFFFFu : ~bits));
        }

        public void Put(float level, int at)
        {
            if (count == all.Length) System.Array.Resize(ref all, count * 2);
            ulong put = Ranked(level, at);
            int k = count++;
            for (; k > 0 && put < all[(k - 1) / 2]; k = (k - 1) / 2) all[k] = all[(k - 1) / 2];
            all[k] = put;
        }

        public bool Take(out float level, out int at)
        {
            (level, at) = (0f, -1);
            if (count == 0) return false;
            (level, at) = (LevelOf(all[0]), (int)(uint)all[0]);
            ulong last = all[--count];
            int k = 0;
            for (int least = 1; least < count; least = 2 * k + 1)
            {
                if (least + 1 < count && all[least + 1] < all[least]) least++;
                if (all[least] >= last) break;
                all[k] = all[least];
                k = least;
            }
            all[k] = last;
            return true;
        }
    }
}
