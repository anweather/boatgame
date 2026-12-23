using System;
using System.Collections.Generic;
using UnityEngine;

// Where rain stands and runs on a town's ground (#1110), worked out from the ground's own heights: a trodden way is never smooth, so small dips fixed by the place (Dips) are laid over it, deeper on a slope, which feet wear into treads that take up most of its rise, and none where it is steep (SteepFrom to Steep); then every hollow is filled to the lip it spills over (deep: how much water it holds when full, in metres) and the water that spills is followed downhill, cell by cell (run: from 0, none, to 1, a runnel). So a puddle lies only where the ground is flat and low, its edge the ground's own line, and a runnel only where a way slopes. The same heights give the same water on every machine. Shaders/KitWet.hlsl and WetMirror.shader read the result as one picture. Plain C#, built in the core.
public sealed class WetGround
{
    public const float Dip = 0.04f, Tread = 2.8f, SmallDip = 0.014f, DipAcross = 1.5f, SmallDipAcross = 0.6f, SteepFrom = 0.13f, Steep = 0.2f, RunFrom = 2.5f, RunFull = 45f, RunSlope = 0.012f, SlopeOver = 1f;

    public readonly Vector2 from;
    public readonly float cell;
    public readonly int size;
    public readonly float[] high, deep, run;

    public float Across => cell * size;

    WetGround(Vector2 from, float cell, int size)
    {
        this.from = from;
        this.cell = cell;
        this.size = size;
        high = new float[size * size];
        deep = new float[size * size];
        run = new float[size * size];
    }

    public static float Dips(float x, float z, float slope)
    {
        float deep = (Dip + Tread * slope) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(SteepFrom, Steep, slope)));
        return deep * KitNoise.Noise(x / DipAcross, z / DipAcross, 11101) + SmallDip * KitNoise.Noise(x / SmallDipAcross, z / SmallDipAcross, 11102);
    }

    public static WetGround Of(Func<float, float, float> height, Vector2 middle, float cell, int size, float sea = float.NegativeInfinity)
    {
        var from = new Vector2(Mathf.Floor(middle.x / cell - size * 0.5f) * cell, Mathf.Floor(middle.y / cell - size * 0.5f) * cell);
        var g = new WetGround(from, cell, size);
        var worn = new float[size * size];
        for (int j = 0; j < size; j++)
            for (int i = 0; i < size; i++)
            {
                float x = from.x + (i + 0.5f) * cell, z = from.y + (j + 0.5f) * cell;
                g.high[j * size + i] = height(x, z);
            }
        int over = Mathf.Max(1, Mathf.RoundToInt(SlopeOver / cell));
        for (int j = 0; j < size; j++)
            for (int i = 0; i < size; i++)
            {
                int a = Mathf.Max(0, i - over), b = Mathf.Min(size - 1, i + over), c = Mathf.Max(0, j - over), d = Mathf.Min(size - 1, j + over);
                float east = (g.high[j * size + b] - g.high[j * size + a]) / ((b - a) * cell), north = (g.high[d * size + i] - g.high[c * size + i]) / ((d - c) * cell);
                worn[j * size + i] = g.high[j * size + i] + Dips(from.x + (i + 0.5f) * cell, from.y + (j + 0.5f) * cell, Mathf.Sqrt(east * east + north * north));
            }
        g.Fill(worn, sea);
        return g;
    }

    static readonly int[] Aside = { 1, -1, 0, 0, 1, 1, -1, -1 }, Along = { 0, 0, 1, -1, 1, -1, 1, -1 };

    void Fill(float[] worn, float sea)
    {
        var filled = new float[worn.Length];
        var downTo = new int[worn.Length];
        var seen = new bool[worn.Length];
        var order = new List<int>(worn.Length);
        var open = new Lowest(filled);
        void Reach(int k, float at, int to)
        {
            seen[k] = true;
            filled[k] = Mathf.Max(worn[k], at);
            downTo[k] = to;
            open.Add(k);
        }
        for (int j = 0; j < size; j++)
            for (int i = 0; i < size; i++)
            {
                int k = j * size + i;
                if (i == 0 || j == 0 || i == size - 1 || j == size - 1 || worn[k] <= sea) Reach(k, float.NegativeInfinity, -1);
            }
        while (open.Any)
        {
            int k = open.Take();
            order.Add(k);
            int i = k % size, j = k / size;
            for (int n = 0; n < 8; n++)
            {
                int a = i + Aside[n], b = j + Along[n], to = b * size + a;
                if (a < 0 || b < 0 || a >= size || b >= size || seen[to]) continue;
                Reach(to, filled[k], k);
            }
        }
        foreach (int k in order)
        {
            int i = k % size, j = k / size;
            if (downTo[k] < 0 || filled[k] > worn[k]) continue;
            float most = 0f;
            for (int n = 0; n < 8; n++)
            {
                int to = (j + Along[n]) * size + i + Aside[n];
                float fall = (filled[k] - filled[to]) / (n < 4 ? 1f : 1.4142f);
                if (fall <= most) continue;
                most = fall;
                downTo[k] = to;
            }
        }
        var carried = new float[worn.Length];
        var thin = new float[worn.Length];
        for (int n = order.Count - 1; n >= 0; n--)
        {
            int k = order[n], to = downTo[k];
            carried[k] += 1f;
            deep[k] = filled[k] - worn[k];
            if (to < 0) continue;
            carried[to] += carried[k];
            float slope = (filled[k] - filled[to]) / cell;
            thin[k] = Mathf.InverseLerp(Mathf.Log(RunFrom), Mathf.Log(RunFull), Mathf.Log(carried[k] * cell * cell)) * Mathf.Clamp01(slope / RunSlope);
        }
        for (int j = 1; j < size - 1; j++)
            for (int i = 1; i < size - 1; i++)
            {
                int k = j * size + i;
                run[k] = 0.4f * thin[k] + 0.1f * (thin[k - 1] + thin[k + 1] + thin[k - size] + thin[k + size]) + 0.05f * (thin[k - size - 1] + thin[k - size + 1] + thin[k + size - 1] + thin[k + size + 1]);
            }
    }

    sealed class Lowest
    {
        readonly float[] by;
        readonly List<int> heap = new();

        public Lowest(float[] by) => this.by = by;

        public bool Any => heap.Count > 0;

        bool Under(int a, int b) => by[heap[a]] < by[heap[b]] || by[heap[a]] == by[heap[b]] && heap[a] < heap[b];

        void Swap(int a, int b) => (heap[a], heap[b]) = (heap[b], heap[a]);

        public void Add(int k)
        {
            heap.Add(k);
            for (int i = heap.Count - 1; i > 0 && Under(i, (i - 1) / 2); i = (i - 1) / 2) Swap(i, (i - 1) / 2);
        }

        public int Take()
        {
            int top = heap[0], last = heap.Count - 1;
            heap[0] = heap[last];
            heap.RemoveAt(last);
            for (int i = 0; ;)
            {
                int least = i, a = 2 * i + 1;
                if (a < last && Under(a, least)) least = a;
                if (a + 1 < last && Under(a + 1, least)) least = a + 1;
                if (least == i) return top;
                Swap(i, least);
                i = least;
            }
        }
    }

    public float DeepAt(float x, float z) => At(deep, x, z);

    public float RunAt(float x, float z) => At(run, x, z);

    float At(float[] of, float x, float z)
    {
        int i = Mathf.FloorToInt((x - from.x) / cell), j = Mathf.FloorToInt((z - from.y) / cell);
        return i < 0 || j < 0 || i >= size || j >= size ? 0f : of[j * size + i];
    }

    public float[] Picture()
    {
        var p = new float[size * size * 4];
        for (int k = 0; k < high.Length; k++)
        {
            p[k * 4] = deep[k];
            p[k * 4 + 1] = run[k];
            p[k * 4 + 2] = high[k];
            p[k * 4 + 3] = 1f;
        }
        return p;
    }
}
