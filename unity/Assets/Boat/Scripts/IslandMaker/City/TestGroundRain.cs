using UnityEngine;

// The test ground's hillside as rain has cut it, once, on a metre grid.
public static class TestGroundRain
{
    public static readonly float[] Cut = Rained();

    const int Passes = 5, Smoothing = 2;
    const float HeadArea = 60f, TrunkArea = 2500f, NarrowHalf = 1.2f, WideHalf = 5.5f, Rough = 2.6f, Shallowest = 0.12f;
    const int Straighten = 4;
    const float SoaksFrom = 0.06f, SoaksSmall = 0.4f, SoaksRun = 0.15f;

    static float[] Rained()
    {
        int w = TestGround.ErodeWide, l = TestGround.ErodeLong, n = w * l;
        var ground = new float[n];
        var rain = new float[n];
        var most = new float[n];
        var up = new float[n];
        var stop = new bool[n];
        for (int j = 0; j < l; j++)
            for (int i = 0; i < w; i++)
            {
                float x = i * TestGround.ErodeCell, z = TestGround.ErodeFrom + j * TestGround.ErodeCell;
                int k = j * w + i;
                up[k] = TestGround.Up(x, z);
                ground[k] = TestGround.Shaped(x, z) + Rough * (TestGround.Noise(x / 38f, z / 38f, 313) + 0.6f * TestGround.Noise(x / 15f, z / 15f, 311) + 0.15f * TestGround.Noise(x / 4.5f, z / 4.5f, 312));
                rain[k] = up[k] < 0.04f ? 0f : TestGround.Rainy(x, z);
                stop[k] = TestGround.FromRiver(x, z) < TestGround.RiverHalf + TestGround.PlainBank;
                most[k] = TestGround.MostCut * TestGround.GullyStrength(x, z) * TestGround.Ease(Mathf.Clamp01((up[k] - 0.03f) / 0.25f)) * (1f - Mathf.Clamp01(TestGround.Rock01(x, z) * 1.5f + TestGround.RockNear(x, z))) * (1f - TestGround.Ease(Mathf.Clamp01((z - TestGround.FallFrom + 8f) / 10f)));
            }
        var cut = new float[n];
        var order = new int[n];
        var keys = new float[n];
        var area = new float[n];
        var to = new int[n];
        var from = new int[n];
        var filled = new float[n];
        for (int pass = 0; pass < Passes; pass++)
        {
            for (int k = 0; k < n; k++) filled[k] = ground[k] + cut[k];
            Fill(filled, stop, w, l);
            for (int k = 0; k < n; k++)
            {
                order[k] = k;
                keys[k] = -filled[k];
                area[k] = rain[k];
                from[k] = -1;
            }
            System.Array.Sort(keys, order);
            foreach (int k in order)
            {
                to[k] = stop[k] ? -1 : Lowest(filled, w, l, k);
                if (to[k] < 0) continue;
                area[to[k]] += area[k];
                if (from[to[k]] < 0 || area[k] > area[from[to[k]]]) from[to[k]] = k;
            }
            var next = new float[n];
            for (int k = 0; k < n; k++)
            {
                if (area[k] < HeadArea || most[k] <= 0f) continue;
                float grown = Mathf.Clamp01(Mathf.Log(area[k] / HeadArea) / Mathf.Log(TrunkArea / HeadArea));
                float depth = most[k] * (Shallowest + (1f - Shallowest) * Mathf.Pow(grown, 1.3f)) * TestGround.Ease(Mathf.Clamp01((up[k] - SoaksFrom - SoaksSmall * (1f - grown)) / SoaksRun));
                float half = Mathf.Lerp(NarrowHalf, WideHalf, grown);
                float sx = k % w, sz = k / w;
                int count = 1, a = k, b = k;
                for (int step = 0; step < Straighten; step++)
                {
                    if (to[a] >= 0) { a = to[a]; sx += a % w; sz += a / w; count++; }
                    if (from[b] >= 0) { b = from[b]; sx += b % w; sz += b / w; count++; }
                }
                Splat(next, w, l, sx / count, sz / count, depth, half, 0.65f + 0.35f * (1f - grown));
            }
            cut = next;
        }
        Blur(cut, w, l, Smoothing);
        for (int k = 0; k < cut.Length; k++)
        {
            int j = k / w;
            cut[k] *= Mathf.Clamp01(j / 8f) * Mathf.Clamp01((l - 1 - j) / 4f);
        }
        return cut;
    }

    static int Lowest(float[] h, int w, int l, int k)
    {
        int i = k % w, j = k / w, best = -1;
        float here = h[k], steepest = 0f;
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                if (di == 0 && dj == 0) continue;
                int ni = i + di, nj = j + dj;
                if (ni < 0 || nj < 0 || ni >= w || nj >= l) continue;
                int m = nj * w + ni;
                float drop = (here - h[m]) / (di != 0 && dj != 0 ? 1.4142f : 1f);
                if (drop > steepest) { steepest = drop; best = m; }
            }
        return best;
    }

    static void Splat(float[] into, int w, int l, float x, float z, float depth, float half, float walls)
    {
        int reach = Mathf.CeilToInt(half), i = Mathf.RoundToInt(x), j = Mathf.RoundToInt(z);
        for (int dj = -reach; dj <= reach; dj++)
            for (int di = -reach; di <= reach; di++)
            {
                int ni = i + di, nj = j + dj;
                if (ni < 0 || nj < 0 || ni >= w || nj >= l) continue;
                float r = Mathf.Sqrt((ni - x) * (ni - x) + (nj - z) * (nj - z)) / half;
                if (r >= 1f) continue;
                float v = -depth * TestGround.Ease(Mathf.Clamp01((1f - r) / walls));
                int m = nj * w + ni;
                if (v < into[m]) into[m] = v;
            }
    }

    static void Fill(float[] h, bool[] stop, int w, int l)
    {
        int n = w * l;
        var done = new bool[n];
        var heap = new Heap(n);
        for (int k = 0; k < n; k++)
        {
            int i = k % w, j = k / w;
            if (!stop[k] && i > 0 && j > 0 && i < w - 1 && j < l - 1) continue;
            done[k] = true;
            heap.Push(h[k], k);
        }
        while (heap.Count > 0)
        {
            int k = heap.Pop();
            int i = k % w, j = k / w;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    int ni = i + di, nj = j + dj;
                    if (ni < 0 || nj < 0 || ni >= w || nj >= l) continue;
                    int m = nj * w + ni;
                    if (done[m]) continue;
                    done[m] = true;
                    h[m] = Mathf.Max(h[m], h[k] + 1e-3f);
                    heap.Push(h[m], m);
                }
        }
    }

    sealed class Heap
    {
        readonly float[] keys;
        readonly int[] items;
        public int Count;

        public Heap(int size)
        {
            keys = new float[size];
            items = new int[size];
        }

        public void Push(float key, int item)
        {
            int c = Count++;
            while (c > 0)
            {
                int p = (c - 1) / 2;
                if (keys[p] <= key) break;
                keys[c] = keys[p];
                items[c] = items[p];
                c = p;
            }
            keys[c] = key;
            items[c] = item;
        }

        public int Pop()
        {
            int top = items[0];
            float key = keys[--Count];
            int item = items[Count], c = 0;
            while (true)
            {
                int a = 2 * c + 1;
                if (a >= Count) break;
                if (a + 1 < Count && keys[a + 1] < keys[a]) a++;
                if (keys[a] >= key) break;
                keys[c] = keys[a];
                items[c] = items[a];
                c = a;
            }
            keys[c] = key;
            items[c] = item;
            return top;
        }
    }

    static void Blur(float[] f, int w, int l, int passes)
    {
        var t = new float[f.Length];
        for (int p = 0; p < passes; p++)
        {
            for (int j = 0; j < l; j++)
                for (int i = 0; i < w; i++)
                    t[j * w + i] = (f[j * w + Mathf.Max(0, i - 1)] + 2f * f[j * w + i] + f[j * w + Mathf.Min(w - 1, i + 1)]) * 0.25f;
            for (int j = 0; j < l; j++)
                for (int i = 0; i < w; i++)
                    f[j * w + i] = (t[Mathf.Max(0, j - 1) * w + i] + 2f * t[j * w + i] + t[Mathf.Min(l - 1, j + 1) * w + i]) * 0.25f;
        }
    }
}
