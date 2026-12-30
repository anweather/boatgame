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

    IEnumerable<int> Beside(int k)
    {
        int i = k % n, j = k / n;
        for (int o = 0; o < 9; o++)
        {
            int x = i + o % 3 - 1, y = j + o / 3 - 1;
            if (o != 4 && x >= 0 && y >= 0 && x < n && y < n) yield return y * n + x;
        }
    }

    bool[] OpenSea()
    {
        var sea = new bool[high.Length];
        var next = new Queue<int>();
        for (int k = 0; k < high.Length; k++)
            if (high[k] <= Sea && (k % n == 0 || k / n == 0 || k % n == n - 1 || k / n == n - 1)) (sea[k], _) = (true, Later(next, k));
        while (next.Count > 0)
            foreach (int o in Beside(next.Dequeue()))
                if (!sea[o] && high[o] <= Sea) (sea[o], _) = (true, Later(next, o));
        return sea;
    }

    static bool Later(Queue<int> next, int k)
    {
        next.Enqueue(k);
        return true;
    }

    bool Ashore(int k)
    {
        foreach (int o in Beside(k))
            if (!sea[o]) return true;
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
            foreach (int o in Beside(at))
            {
                if (met[o]) continue;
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
        foreach (int o in Beside(at))
        {
            bool aside = (o % n != at % n) && (o / n != at / n);
            float falls = (filled[at] - filled[o]) / (aside ? 1.41421f : 1f);
            if (falls > most) (most, best) = (falls, o);
        }
        return best;
    }

    sealed class Heap
    {
        readonly List<(float level, int at)> all = new();

        public void Put(float level, int at)
        {
            all.Add((level, at));
            for (int k = all.Count - 1; k > 0 && Before(k, (k - 1) / 2); k = (k - 1) / 2) (all[k], all[(k - 1) / 2]) = (all[(k - 1) / 2], all[k]);
        }

        bool Before(int a, int b) => all[a].level < all[b].level || all[a].level == all[b].level && all[a].at < all[b].at;

        public bool Take(out float level, out int at)
        {
            (level, at) = (0f, -1);
            if (all.Count == 0) return false;
            (level, at) = all[0];
            all[0] = all[^1];
            all.RemoveAt(all.Count - 1);
            for (int k = 0; ;)
            {
                int least = 2 * k + 1;
                if (least >= all.Count) return true;
                if (least + 1 < all.Count && Before(least + 1, least)) least++;
                if (!Before(least, k)) return true;
                (all[k], all[least]) = (all[least], all[k]);
                k = least;
            }
        }
    }
}
