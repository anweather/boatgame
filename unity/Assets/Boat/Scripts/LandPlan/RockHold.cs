// Which stone of a broken cliff is held and which must fall (#1660), asked of a box of cubes that are rock or air. Held outright is what has rock under it all the way down (to the box's floor, and below it unless the asker says that column hangs), and the heart of the mass, some metres in from any air, that runs down to such rock or on out of the box. Everything else juts out, and is followed from its tip inward: at each section what lies beyond weighs on it, and the section carries that by the faces it truly shares, by how tall it is, and by how far out the weight lies; where it cannot, it breaks there and all beyond it falls and weighs no more. What no face joins to anything held falls too. Asked again of what is left, nothing more falls.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class RockHold
{
    public const float Bends = 1.15f, Shears = 5f, Sideways = 1f, Under = 3f, Over = 0.3f, Heart = 3f;
    const int Held = -1, Fallen = -2;

    readonly int nx, nz, words, tall;
    readonly ulong[] held, deep, spare;
    readonly int[] far, own;
    readonly List<int> line = new(), tops = new();
    readonly Queue<int> asked = new();
    int[] up = new int[1024], next = new int[1024], last = new int[1024];
    Load[] loads = new Load[1024];
    ulong[] rock;
    float cell, bears;
    bool[] hangs;
    int heart;
    public readonly List<(int cubes, Vector3 middle)> fell = new();
    public readonly List<int> went = new();

    struct Load
    {
        public float count, x, y, z, area, sx, sy, sz, yy, across, downs;
        public int level;
    }

    public RockHold(int nx, int tall, int nz)
    {
        if (tall % 64 != 0) throw new ArgumentException("a column is whole words of 64");
        (this.nx, this.nz, this.tall, words) = (nx, nz, tall, tall / 64);
        held = new ulong[nx * nz * words];
        deep = new ulong[held.Length];
        spare = new ulong[held.Length];
        far = new int[nx * nz * tall];
        own = new int[far.Length];
    }

    public int Jutting => line.Count;

    static ulong Filled(ulong seed, ulong within)
    {
        seed &= within;
        ulong a = seed, m = within;
        a |= m & (a << 1);
        m &= m << 1;
        a |= m & (a << 2);
        m &= m << 2;
        a |= m & (a << 4);
        m &= m << 4;
        a |= m & (a << 8);
        m &= m << 8;
        a |= m & (a << 16);
        m &= m << 16;
        a |= m & (a << 32);
        ulong b = seed;
        m = within;
        b |= m & (b >> 1);
        m &= m >> 1;
        b |= m & (b >> 2);
        m &= m >> 2;
        b |= m & (b >> 4);
        m &= m >> 4;
        b |= m & (b >> 8);
        m &= m >> 8;
        b |= m & (b >> 16);
        m &= m >> 16;
        b |= m & (b >> 32);
        return a | b;
    }

    void HoldOutright()
    {
        for (int c = 0; c < nx * nz; c++)
        {
            bool whole = hangs == null || !hangs[c];
            for (int w = 0; w < words; w++)
            {
                ulong r = rock[c * words + w];
                held[c * words + w] = !whole ? 0UL : r == ulong.MaxValue ? r : r & ~(r + 1UL);
                whole &= r == ulong.MaxValue;
            }
        }
        Deepened();
        asked.Clear();
        for (int k = 0; k < deep.Length; k++)
        {
            int c = k / words, x = c % nx, z = c / nx;
            ulong sides = x == 0 || z == 0 || x == nx - 1 || z == nz - 1 ? ulong.MaxValue : k % words == words - 1 ? 1UL << 63 : 0UL;
            if ((spare[k] = Filled(held[k] | sides, deep[k])) != 0UL) asked.Enqueue(k);
        }
        while (asked.Count > 0)
        {
            int k = asked.Dequeue(), c = k / words, w = k % words, x = c % nx;
            ulong here = spare[k];
            void To(int o, ulong seed)
            {
                ulong more = Filled(seed | spare[o], deep[o]);
                if (more == spare[o]) return;
                spare[o] = more;
                asked.Enqueue(o);
            }
            if (x > 0) To(k - words, here);
            if (x < nx - 1) To(k + words, here);
            if (c >= nx) To(k - nx * words, here);
            if (c < nx * (nz - 1)) To(k + nx * words, here);
            if (w > 0) To(k - 1, here << 63);
            if (w < words - 1) To(k + 1, here >> 63);
        }
        for (int c = 0; c < nx * nz; c++)
        {
            bool under = false;
            for (int w = 0; w < words; w++)
            {
                int k = c * words + w;
                ulong seed = held[k] | spare[k] | (under ? 1UL : 0UL), r = rock[k], a = seed & r;
                a |= r & (a << 1);
                ulong m = r & (r << 1);
                a |= m & (a << 2);
                m &= m << 2;
                a |= m & (a << 4);
                m &= m << 4;
                a |= m & (a << 8);
                m &= m << 8;
                a |= m & (a << 16);
                m &= m << 16;
                a |= m & (a << 32);
                held[k] = a;
                under = a >> 63 != 0UL;
            }
        }
    }

    void Deepened()
    {
        for (int c = 0; c < nx * nz; c++)
            for (int w = 0; w < words; w++)
            {
                int k = c * words + w;
                ulong r = rock[k], above = w < words - 1 ? rock[k + 1] : ulong.MaxValue, below = w > 0 ? rock[k - 1] : ulong.MaxValue;
                for (int by = 1; by <= heart; by++) r &= (rock[k] >> by | above << (64 - by)) & (rock[k] << by | below >> (64 - by));
                spare[k] = r;
            }
        for (int c = 0; c < nx * nz; c++)
            for (int w = 0; w < words; w++)
            {
                int k = c * words + w, x = c % nx;
                ulong r = spare[k];
                for (int by = 1; by <= heart && r != 0UL; by++) r &= (x >= by ? spare[k - by * words] : ulong.MaxValue) & (x < nx - by ? spare[k + by * words] : ulong.MaxValue);
                deep[k] = r;
            }
        Array.Copy(deep, spare, deep.Length);
        for (int c = 0; c < nx * nz; c++)
            for (int w = 0; w < words; w++)
            {
                int k = c * words + w, z = c / nx;
                ulong r = spare[k];
                for (int by = 1; by <= heart && r != 0UL; by++) r &= (z >= by ? spare[k - by * nx * words] : ulong.MaxValue) & (z < nz - by ? spare[k + by * nx * words] : ulong.MaxValue);
                deep[k] = r;
            }
    }

    bool Beside(int k, int way, out int o)
    {
        int y = k % tall, c = k / tall, x = c % nx;
        o = k + (way == 0 ? 1 : way == 1 ? -1 : way == 2 ? tall : way == 3 ? -tall : way == 4 ? nx * tall : -nx * tall);
        return way == 0 ? y < tall - 1 : way == 1 ? y > 0 : way == 2 ? x < nx - 1 : way == 3 ? x > 0 : way == 4 ? c < nx * (nz - 1) : c >= nx;
    }

    static bool In(ulong[] bits, int k, int tall, int words) => (bits[k / tall * words + (k % tall >> 6)] >> (k % tall & 63) & 1UL) != 0UL;

    int Far(int o) => far[o] != 0 ? far[o] : In(held, o, tall, words) ? Held : 0;

    bool Rock(int o) => In(rock, o, tall, words);

    void Reach()
    {
        line.Clear();
        for (int c = 0; c < nx * nz; c++)
            for (int w = 0; w < words; w++)
            {
                ulong juts = rock[c * words + w] & ~held[c * words + w];
                for (int y = w * 64; juts != 0UL; y++, juts >>= 1)
                {
                    if ((juts & 1UL) == 0UL) continue;
                    int k = c * tall + y;
                    for (int s = 0; s < 6 && far[k] == 0; s++)
                        if (Beside(k, s, out int o) && In(held, o, tall, words))
                        {
                            far[k] = 1;
                            line.Add(k);
                        }
                }
            }
        for (int at = 0; at < line.Count; at++)
            for (int s = 0; s < 6; s++)
                if (Beside(line[at], s, out int o) && Rock(o) && Far(o) == 0)
                {
                    far[o] = far[line[at]] + 1;
                    line.Add(o);
                }
    }

    int Top(int k)
    {
        while (up[k] != k) k = up[k] = up[up[k]];
        return k;
    }

    Vector3 At(int k) => new(k / tall % nx, k % tall, k / (tall * nx));

    public int Fall(ulong[] rock, float cell, float share = 1f, bool[] hangs = null)
    {
        bears = share;
        this.hangs = hangs;
        (this.rock, this.cell, heart) = (rock, cell, Mathf.Max(1, Mathf.RoundToInt(Heart / cell)));
        fell.Clear();
        went.Clear();
        HoldOutright();
        Reach();
        int n = line.Count;
        if (n > up.Length)
        {
            up = new int[2 * n];
            next = new int[2 * n];
            last = new int[2 * n];
            loads = new Load[2 * n];
        }
        for (int k = 0; k < n; k++)
        {
            own[line[k]] = k;
            up[k] = last[k] = k;
            next[k] = -1;
            loads[k] = default;
        }
        for (int to = n; to > 0;)
        {
            int level = far[line[to - 1]], from = to;
            while (from > 0 && far[line[from - 1]] == level) from--;
            Section(from, to, level);
            foreach (int top in tops)
                if (!Carries(loads[top])) LetGo(top);
            to = from;
        }
        LoseWhole();
        foreach (int k in line) far[k] = 0;
        return fell.Count;
    }

    void Section(int from, int to, int level)
    {
        for (int k = from; k < to; k++)
        {
            var p = At(line[k]);
            loads[k].count += 1f;
            loads[k].x += p.x;
            loads[k].y += p.y;
            loads[k].z += p.z;
            for (int s = 0; s < 6; s++)
                if (Beside(line[k], s, out int o) && (far[o] > level || far[o] == level && own[o] < k)) Join(k, own[o]);
        }
        tops.Clear();
        for (int k = from; k < to; k++)
        {
            int top = Top(k);
            ref var l = ref loads[top];
            if (l.level != level)
            {
                l.level = level;
                l.area = l.sx = l.sy = l.sz = l.yy = l.across = l.downs = 0f;
                tops.Add(top);
            }
            var p = At(line[k]);
            for (int s = 0; s < 6; s++)
            {
                if (!Beside(line[k], s, out int o) || (level == 1 ? !In(held, o, tall, words) : far[o] != level - 1)) continue;
                float share = s == 0 ? Over : s == 1 ? Under : Sideways;
                l.area += share;
                l.sx += share * p.x;
                l.sy += share * p.y;
                l.sz += share * p.z;
                l.yy += share * p.y * p.y;
                l.across += share * (p.x * p.x + p.z * p.z);
                if (s == 1) l.downs += share;
            }
        }
    }

    bool Carries(in Load l)
    {
        float cx = l.sx / l.area, cy = l.sy / l.area, cz = l.sz / l.area, dx = l.x / l.count - cx, dz = l.z / l.count - cz;
        float steep = Mathf.Max(0f, l.yy / l.area - cy * cy), wide = Mathf.Max(0f, l.across / l.area - cx * cx - cz * cz) * l.downs / l.area;
        float high = Mathf.Sqrt(12f * (steep + wide)) + 1f, arm = Mathf.Sqrt(dx * dx + dz * dz), heavy = l.count * cell;
        return heavy * Mathf.Max(0f, arm - 0.5f) <= bears * Bends * l.area * high && heavy <= bears * Shears * l.area;
    }

    void Join(int a, int b)
    {
        a = Top(a);
        b = Top(b);
        if (a == b) return;
        up[b] = a;
        next[last[a]] = b;
        last[a] = last[b];
        loads[a].count += loads[b].count;
        loads[a].x += loads[b].x;
        loads[a].y += loads[b].y;
        loads[a].z += loads[b].z;
    }

    void Take(int k)
    {
        rock[k / tall * words + (k % tall >> 6)] &= ~(1UL << (k % tall & 63));
        far[k] = Fallen;
        went.Add(k);
    }

    void LetGo(int top)
    {
        ref var l = ref loads[top];
        fell.Add(((int)l.count, new Vector3(l.x, l.y, l.z) / l.count));
        for (int k = top; k >= 0; k = next[k]) Take(line[k]);
    }

    void LoseWhole()
    {
        foreach (int k in line)
            if (far[k] != Fallen) far[k] = Held;
        for (int c = 0; c < nx * nz; c++)
            for (int w = 0; w < words; w++)
            {
                ulong juts = rock[c * words + w] & ~held[c * words + w];
                for (int y = w * 64; juts != 0UL; y++, juts >>= 1)
                    if ((juts & 1UL) != 0UL && far[c * tall + y] == 0) LoseWhole(c * tall + y);
            }
    }

    void LoseWhole(int from)
    {
        int first = line.Count;
        line.Add(from);
        Take(from);
        var sum = Vector3.zero;
        for (int at = first; at < line.Count; at++)
        {
            sum += At(line[at]);
            for (int s = 0; s < 6; s++)
                if (Beside(line[at], s, out int o) && far[o] == 0 && Rock(o) && !In(held, o, tall, words))
                {
                    line.Add(o);
                    Take(o);
                }
        }
        fell.Add((line.Count - first, sum / (line.Count - first)));
    }
}
