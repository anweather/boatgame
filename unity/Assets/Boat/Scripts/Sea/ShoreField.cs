using Unity.Mathematics;

// What the surf knows of an island's water (B06, B53), made from its grid of heights on the island's worker thread: for each point its height, how long a wave takes from there to the shore at the shallow-water speed, how deep the shallowest water is on the way in from the open sea, how far it is from the shore, which way the shore is, and how much of the open sea's waves come in past the reef.
public static class ShoreField
{
    public const float ShoreDepth = 0.3f, ShallowestSpeedDepth = 0.4f, DeepestSpeedDepth = 14f, GapsNarrowerThan = 24f, LastStretch = 20f, UpTheBeach = 30f;
    public const float StreamEnds = -1e5f;
    public const float LagoonShare = 0.2f, ReefFrom = 2f, ReefFull = 1f, ReefLength = 3f, GapFade = 25f, LagoonGapsNarrowerThan = 60f, TunnelsNarrowerThan = 10f;
    const float Far = 1e9f, Unknown = 1e4f;

    public static (float4[] cells, float4[] ways) Make(float[] heights, int n, float step, bool reef)
    {
        int count = n * n;
        var land = new bool[count];
        var slow = new float[count];
        var ones = new float[count];
        for (int k = 0; k < count; k++)
        {
            land[k] = heights[k] >= -ShoreDepth;
            slow[k] = 1f / math.sqrt(Surf.Gravity * math.clamp(-heights[k], ShallowestSpeedDepth, DeepestSpeedDepth));
            ones[k] = 1f;
        }
        float[] travel = null, offshore = null, inland = null;
        System.Threading.Tasks.Parallel.Invoke(
            () => travel = Arrival(heights, land, slow, n, step, false),
            () => offshore = Arrival(heights, land, ones, n, step, false),
            () => inland = Arrival(heights, land, ones, n, step, true));
        var wayIn = WayIn(heights, land, offshore, inland, n, step);
        float landSlow = 1f / math.sqrt(Surf.Gravity * ShallowestSpeedDepth);
        var cells = new float4[count];
        for (int k = 0; k < count; k++)
            cells[k] = land[k]
                ? new float4(heights[k], -math.min(inland[k], Unknown) * landSlow, wayIn[k], -math.min(inland[k], Unknown))
                : new float4(heights[k], math.min(travel[k], Unknown), wayIn[k], math.min(offshore[k], Unknown));
        var ways = Ways(cells, n);
        var shelter = reef ? Shelter(heights, land, n, step) : null;
        var packed = new float4[count];
        for (int k = 0; k < count; k++) packed[k] = new float4(ways[k], shelter != null ? shelter[k] : 1f, 0f);
        return (cells, packed);
    }

    public static void EndsAt(float4[] cells, int at, float high) => (cells[at].x, cells[at].z) = (high, StreamEnds);

    public static float Reefiness(float depth) => math.smoothstep(ReefFrom, ReefFull, depth);

    static float[] Shelter(float[] heights, bool[] land, int n, float step)
    {
        int count = n * n;
        var depth = new float[count];
        for (int k = 0; k < count; k++) depth[k] = land[k] ? 0f : -heights[k];
        var closed = Filter(depth, n, math.max(1, (int)math.ceil(LagoonGapsNarrowerThan * 0.5f / step)), true);
        var cost = new float[count];
        for (int k = 0; k < count; k++) cost[k] = Reefiness(closed[k]) / ReefLength;
        var crossedClosed = Crossed(cost, n, step);
        var roofed = Filter(depth, n, math.max(1, (int)math.ceil(TunnelsNarrowerThan * 0.5f / step)), true);
        for (int k = 0; k < count; k++) cost[k] = Reefiness(roofed[k]) / ReefLength + (1f - math.exp(-crossedClosed[k])) / GapFade;
        var crossed = Crossed(cost, n, step);
        var share = new float[count];
        for (int k = 0; k < count; k++) share[k] = LagoonShare + (1f - LagoonShare) * math.exp(-crossed[k]);
        return share;
    }

    static float[] Crossed(float[] cost, int n, float step)
    {
        int count = n * n;
        var total = new float[count];
        var done = new bool[count];
        var heap = new Heap(count);
        for (int k = 0; k < count; k++) total[k] = Far;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                if (i != 0 && j != 0 && i != n - 1 && j != n - 1) continue;
                total[j * n + i] = 0f;
                heap.Push(0f, j * n + i);
            }
        float diagonal = step * math.SQRT2;
        while (heap.Pop(out float key, out int k))
        {
            if (done[k]) continue;
            done[k] = true;
            int i = k % n, j = k / n;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    if (di == 0 && dj == 0) continue;
                    int ni = i + di, nj = j + dj;
                    if (ni < 0 || nj < 0 || ni >= n || nj >= n) continue;
                    int q = nj * n + ni;
                    if (done[q]) continue;
                    float through = -key + 0.5f * (cost[k] + cost[q]) * (di != 0 && dj != 0 ? diagonal : step);
                    if (through >= total[q]) continue;
                    total[q] = through;
                    heap.Push(-through, q);
                }
        }
        return total;
    }

    public static float2[] Ways(float4[] cells, int n)
    {
        int count = n * n;
        var raw = new float2[count];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                int l = math.max(i - 1, 0), r = math.min(i + 1, n - 1), d = math.max(j - 1, 0), u = math.min(j + 1, n - 1);
                var g = new float2(cells[j * n + r].y - cells[j * n + l].y, cells[u * n + i].y - cells[d * n + i].y);
                float length = math.length(g);
                raw[j * n + i] = length > 1e-6f ? -g / length : 0f;
            }
        });
        const int Blur = 2;
        var ways = new float2[count];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float2 sum = 0f;
                for (int b = math.max(j - Blur, 0); b <= math.min(j + Blur, n - 1); b++)
                    for (int a = math.max(i - Blur, 0); a <= math.min(i + Blur, n - 1); a++) sum += raw[b * n + a];
                float length = math.length(sum);
                ways[j * n + i] = length > 1e-6f ? sum / length : 0f;
            }
        });
        return ways;
    }

    static float[] Arrival(float[] heights, bool[] land, float[] slow, int n, float step, bool onLand)
    {
        int count = n * n;
        var t = new float[count];
        var fixedAt = new bool[count];
        var inside = new bool[count];
        for (int k = 0; k < count; k++)
        {
            inside[k] = land[k] == onLand;
            t[k] = Far;
        }
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                if (!inside[k]) continue;
                float best = Far;
                if (i > 0 && !inside[k - 1]) best = math.min(best, Crossing(heights[k], heights[k - 1]));
                if (i < n - 1 && !inside[k + 1]) best = math.min(best, Crossing(heights[k], heights[k + 1]));
                if (j > 0 && !inside[k - n]) best = math.min(best, Crossing(heights[k], heights[k - n]));
                if (j < n - 1 && !inside[k + n]) best = math.min(best, Crossing(heights[k], heights[k + n]));
                if (best >= Far) continue;
                t[k] = best * step * slow[k];
                fixedAt[k] = true;
            }
        Sweep(t, fixedAt, inside, slow, n, step);
        return t;
    }

    static float Crossing(float here, float there) => math.clamp((-ShoreDepth - here) / (there - here), 0f, 1f);

    static void Sweep(float[] t, bool[] fixedAt, bool[] inside, float[] slow, int n, float step)
    {
        for (int round = 0; round < 10; round++)
        {
            float changed = 0f;
            for (int way = 0; way < 4; way++)
            {
                bool right = (way & 1) == 0, up = (way & 2) == 0;
                for (int jj = 0; jj < n; jj++)
                {
                    int j = up ? jj : n - 1 - jj;
                    for (int ii = 0; ii < n; ii++)
                    {
                        int i = right ? ii : n - 1 - ii;
                        int k = j * n + i;
                        if (!inside[k] || fixedAt[k]) continue;
                        float a = math.min(i > 0 && inside[k - 1] ? t[k - 1] : Far, i < n - 1 && inside[k + 1] ? t[k + 1] : Far);
                        float b = math.min(j > 0 && inside[k - n] ? t[k - n] : Far, j < n - 1 && inside[k + n] ? t[k + n] : Far);
                        if (a >= Far && b >= Far) continue;
                        float fh = slow[k] * step;
                        float u = math.abs(a - b) >= fh ? math.min(a, b) + fh : 0.5f * (a + b + math.sqrt(2f * fh * fh - (a - b) * (a - b)));
                        if (u < t[k])
                        {
                            changed = math.max(changed, t[k] >= Far ? 1f : t[k] - u);
                            t[k] = u;
                        }
                    }
                }
            }
            if (changed < 1e-3f) break;
        }
    }

    static float[] WayIn(float[] heights, bool[] land, float[] offshore, float[] inland, int n, float step)
    {
        int count = n * n;
        int r = math.max(1, (int)math.ceil(GapsNarrowerThan * 0.5f / step));
        var depth = new float[count];
        for (int k = 0; k < count; k++) depth[k] = land[k] ? Far : -heights[k];
        var eroded = Filter(depth, n, r, true);
        for (int k = 0; k < count; k++) if (land[k]) eroded[k] = -heights[k];
        var path = new float[count];
        var done = new bool[count];
        var heap = new Heap(count);
        for (int k = 0; k < count; k++) path[k] = -Far;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                if (i != 0 && j != 0 && i != n - 1 && j != n - 1) continue;
                int k = j * n + i;
                path[k] = eroded[k];
                heap.Push(eroded[k], k);
            }
        while (heap.Pop(out float through, out int k))
        {
            if (done[k]) continue;
            done[k] = true;
            int i = k % n, j = k / n;
            for (int m = 0; m < 4; m++)
            {
                int ni = i + (m == 0 ? 1 : m == 1 ? -1 : 0), nj = j + (m == 2 ? 1 : m == 3 ? -1 : 0);
                if (ni < 0 || nj < 0 || ni >= n || nj >= n) continue;
                int q = nj * n + ni;
                if (done[q] || through <= path[q]) continue;
                path[q] = through;
                heap.Push(math.min(eroded[q], through), q);
            }
        }
        var opened = Filter(path, n, r, false);
        var near = new bool[count];
        var queue = new int[count];
        int head = 0, tail = 0;
        for (int k = 0; k < count; k++)
        {
            near[k] = land[k] ? inland[k] < UpTheBeach : offshore[k] < LastStretch;
            if (!near[k] && !land[k]) queue[tail++] = k;
        }
        var reached = new bool[count];
        for (int k = 0; k < count; k++) reached[k] = !near[k];
        while (head < tail)
        {
            int k = queue[head++];
            int i = k % n, j = k / n;
            for (int m = 0; m < 4; m++)
            {
                int ni = i + (m == 0 ? 1 : m == 1 ? -1 : 0), nj = j + (m == 2 ? 1 : m == 3 ? -1 : 0);
                if (ni < 0 || nj < 0 || ni >= n || nj >= n) continue;
                int q = nj * n + ni;
                if (reached[q]) continue;
                reached[q] = true;
                opened[q] = opened[k];
                queue[tail++] = q;
            }
        }
        for (int k = 0; k < count; k++) opened[k] = math.clamp(opened[k], 0f, 100f);
        return opened;
    }

    static float[] Filter(float[] from, int n, int r, bool least)
    {
        var across = new float[from.Length];
        var to = new float[from.Length];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float v = from[j * n + i];
                for (int d = math.max(0, i - r); d <= math.min(n - 1, i + r); d++) v = least ? math.min(v, from[j * n + d]) : math.max(v, from[j * n + d]);
                across[j * n + i] = v;
            }
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float v = across[j * n + i];
                for (int d = math.max(0, j - r); d <= math.min(n - 1, j + r); d++) v = least ? math.min(v, across[d * n + i]) : math.max(v, across[d * n + i]);
                to[j * n + i] = v;
            }
        return to;
    }

    sealed class Heap
    {
        float[] keys;
        int[] items;
        int size;

        public Heap(int room)
        {
            keys = new float[room];
            items = new int[room];
        }

        public void Push(float key, int item)
        {
            if (size == keys.Length)
            {
                System.Array.Resize(ref keys, size * 2);
                System.Array.Resize(ref items, size * 2);
            }
            int at = size++;
            while (at > 0)
            {
                int parent = (at - 1) / 2;
                if (keys[parent] >= key) break;
                keys[at] = keys[parent];
                items[at] = items[parent];
                at = parent;
            }
            keys[at] = key;
            items[at] = item;
        }

        public bool Pop(out float key, out int item)
        {
            if (size == 0)
            {
                key = 0f;
                item = -1;
                return false;
            }
            key = keys[0];
            item = items[0];
            float lastKey = keys[--size];
            int lastItem = items[size];
            int at = 0;
            while (true)
            {
                int child = at * 2 + 1;
                if (child >= size) break;
                if (child + 1 < size && keys[child + 1] > keys[child]) child++;
                if (keys[child] <= lastKey) break;
                keys[at] = keys[child];
                items[at] = items[child];
                at = child;
            }
            keys[at] = lastKey;
            items[at] = lastItem;
            return true;
        }
    }
}
