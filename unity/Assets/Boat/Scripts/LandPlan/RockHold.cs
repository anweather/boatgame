// Which stone of a broken cliff is held and which must fall (#1660), asked of a box of cubes that are rock or air. Held outright is what has rock under it all the way down (to the box's floor, and below it unless the asker says that column hangs), and the heart of the mass, some metres in from any air, that runs down to such rock or on out of the box. Everything else juts out, and is followed from its tip inward: at each section what lies beyond weighs on it, and the section carries that by the faces it truly shares, by how tall it is, and by how far out the weight lies; where it cannot, it breaks there and all beyond it falls and weighs no more. What no face joins to anything held falls too. Asked again of what is left, nothing more falls.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class RockHold
{
    public const float Bends = 1.15f, Shears = 5f, Sideways = 1f, Under = 3f, Over = 0.3f, Heart = 3f;
    readonly int nx, nz, words, tall;
    readonly ulong[] held, deep, spare;
    readonly int[] own;
    readonly List<int> starts = new(), tops = new();
    readonly Queue<int> asked = new();
    int[] up = new int[1024], next = new int[1024], last = new int[1024];
    Load[] loads = new Load[1024];
    Spot[] line = new Spot[1024];
    int reached;
    ulong[] rock;
    float cell, bears;
    bool[] hangs;
    int heart;
    public readonly List<(int cubes, Vector3 middle)> fell = new();
    public readonly List<int> went = new();

    struct Spot
    {
        public int at;
        public short x, y, z;
    }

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
        own = new int[nx * nz * tall];
    }

    public int Jutting => reached;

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

    ulong BesideHeld(int c, int w)
    {
        int k = c * words + w, x = c % nx, row = nx * words;
        ulong h = held[k], by = h << 1 | h >> 1;
        if (w > 0) by |= held[k - 1] >> 63;
        if (w < words - 1) by |= held[k + 1] << 63;
        if (x > 0) by |= held[k - words];
        if (x < nx - 1) by |= held[k + words];
        if (c >= nx) by |= held[k - row];
        if (c < nx * (nz - 1)) by |= held[k + row];
        return by;
    }

    void Reach()
    {
        reached = 0;
        starts.Clear();
        starts.Add(0);
        for (int c = 0; c < nx * nz; c++)
            for (int w = 0; w < words; w++)
            {
                int o = c * words + w;
                ulong juts = spare[o] = rock[o] & ~held[o];
                if (juts == 0UL) continue;
                ulong first = juts & BesideHeld(c, w);
                spare[o] &= ~first;
                for (int y = w * 64; first != 0UL; y++, first >>= 1)
                    if ((first & 1UL) != 0UL) Add(c % nx, y, c / nx);
            }
        for (int at = 0; at < reached;)
        {
            starts.Add(reached);
            for (int to = reached; at < to; at++) Spread(at);
        }
        starts.RemoveAt(starts.Count - 1);
    }

    void Spread(int at)
    {
        int x = line[at].x, y = line[at].y, z = line[at].z;
        if (y < tall - 1) To(x, y + 1, z);
        if (y > 0) To(x, y - 1, z);
        if (x < nx - 1) To(x + 1, y, z);
        if (x > 0) To(x - 1, y, z);
        if (z < nz - 1) To(x, y, z + 1);
        if (z > 0) To(x, y, z - 1);
    }

    void To(int x, int y, int z)
    {
        ref ulong left = ref spare[(z * nx + x) * words + (y >> 6)];
        ulong bit = 1UL << (y & 63);
        if ((left & bit) == 0UL) return;
        left &= ~bit;
        Add(x, y, z);
    }

    void Add(int x, int y, int z)
    {
        if (reached == line.Length) Array.Resize(ref line, 2 * reached);
        int at = (z * nx + x) * tall + y;
        line[reached++] = new Spot { at = at, x = (short)x, y = (short)y, z = (short)z };
        own[at] = reached;
    }

    int Top(int k)
    {
        while (up[k] != k) k = up[k] = up[up[k]];
        return k;
    }

    public int Fall(ulong[] rock, float cell, float share = 1f, bool[] hangs = null)
    {
        bears = share;
        this.hangs = hangs;
        (this.rock, this.cell, heart) = (rock, cell, Mathf.Max(1, Mathf.RoundToInt(Heart / cell)));
        fell.Clear();
        went.Clear();
        HoldOutright();
        Reach();
        int n = reached;
        if (n > up.Length)
        {
            up = new int[2 * n];
            next = new int[2 * n];
            last = new int[2 * n];
            loads = new Load[2 * n];
        }
        for (int level = starts.Count - 1; level >= 0 && n > 0; level--)
        {
            int from = starts[level], to = level + 1 < starts.Count ? starts[level + 1] : n;
            Section(from, to, level == 0 ? -1 : starts[level - 1]);
            foreach (int top in tops)
                if (!Carries(loads[top])) LetGo(top);
        }
        for (int k = 0; k < n; k++) own[line[k].at] = 0;
        LoseWhole();
        return fell.Count;
    }

    void Section(int from, int to, int before)
    {
        int row = nx * tall;
        for (int k = from; k < to; k++)
        {
            var on = line[k];
            up[k] = last[k] = k;
            next[k] = -1;
            loads[k] = new Load { count = 1f, x = on.x, y = on.y, z = on.z };
        }
        for (int k = from; k < to; k++)
        {
            var on = line[k];
            if (on.y < tall - 1) Meets(k, on.at + 1, from, to);
            if (on.y > 0) Meets(k, on.at - 1, from, to);
            if (on.x < nx - 1) Meets(k, on.at + tall, from, to);
            if (on.x > 0) Meets(k, on.at - tall, from, to);
            if (on.z < nz - 1) Meets(k, on.at + row, from, to);
            if (on.z > 0) Meets(k, on.at - row, from, to);
        }
        tops.Clear();
        for (int k = from; k < to; k++)
        {
            int top = Top(k), c = 0;
            var on = line[k];
            int x = on.x, y = on.y, z = on.z;
            ref var l = ref loads[top];
            if (l.level != from + 1)
            {
                l.level = from + 1;
                l.area = l.sx = l.sy = l.sz = l.yy = l.across = l.downs = 0f;
                tops.Add(top);
            }
            if (before < 0) c = z * nx + x;
            if (y < tall - 1 && Bears(on.at + 1, c, y + 1, before, from)) Leans(ref l, Over, x, y, z);
            if (y > 0 && Bears(on.at - 1, c, y - 1, before, from))
            {
                Leans(ref l, Under, x, y, z);
                l.downs += Under;
            }
            if (x < nx - 1 && Bears(on.at + tall, c + 1, y, before, from)) Leans(ref l, Sideways, x, y, z);
            if (x > 0 && Bears(on.at - tall, c - 1, y, before, from)) Leans(ref l, Sideways, x, y, z);
            if (z < nz - 1 && Bears(on.at + row, c + nx, y, before, from)) Leans(ref l, Sideways, x, y, z);
            if (z > 0 && Bears(on.at - row, c - nx, y, before, from)) Leans(ref l, Sideways, x, y, z);
        }
    }

    void Meets(int k, int o, int from, int to)
    {
        int other = own[o] - 1;
        if (other >= to || other >= 0 && other < k && other >= from) Join(k, other);
    }

    bool Bears(int o, int c, int y, int before, int from) => before < 0 ? (held[c * words + (y >> 6)] >> (y & 63) & 1UL) != 0UL : own[o] > before && own[o] <= from;

    static void Leans(ref Load l, float share, float x, float y, float z)
    {
        l.area += share;
        l.sx += share * x;
        l.sy += share * y;
        l.sz += share * z;
        l.yy += share * y * y;
        l.across += share * (x * x + z * z);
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

    void Take(in Spot s)
    {
        rock[(s.z * nx + s.x) * words + (s.y >> 6)] &= ~(1UL << (s.y & 63));
        own[s.at] = 0;
        went.Add(s.at);
    }

    void LetGo(int top)
    {
        ref var l = ref loads[top];
        fell.Add(((int)l.count, new Vector3(l.x, l.y, l.z) / l.count));
        for (int k = top; k >= 0; k = next[k]) Take(line[k]);
    }

    void LoseWhole()
    {
        for (int c = 0; c < nx * nz; c++)
            for (int w = 0; w < words; w++)
                for (int y = 0; spare[c * words + w] != 0UL; y++)
                    if ((spare[c * words + w] >> y & 1UL) != 0UL) LoseWhole(c % nx, w * 64 + y, c / nx);
    }

    void LoseWhole(int x, int y, int z)
    {
        int first = reached;
        To(x, y, z);
        var sum = Vector3.zero;
        for (int at = first; at < reached; at++)
        {
            sum += new Vector3(line[at].x, line[at].y, line[at].z);
            Spread(at);
        }
        for (int k = first; k < reached; k++) Take(line[k]);
        fell.Add((reached - first, sum / (reached - first)));
    }
}
