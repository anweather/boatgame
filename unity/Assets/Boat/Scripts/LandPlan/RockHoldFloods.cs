// The floods of RockHold (#1660), 64 cubes at a time: which rock is held outright, standing on rock or in the heart of the mass, and which of what juts hangs together with the middle of the box when only the middle is asked about (656).
using System;
using UnityEngine;

public sealed partial class RockHold
{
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
                if ((seed & deep[o] & ~spare[o]) == 0UL) return;
                spare[o] = Filled(seed | spare[o], deep[o]);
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
                ulong r = rock[k];
                if (held[k] == r)
                {
                    under = r >> 63 != 0UL;
                    continue;
                }
                ulong seed = held[k] | spare[k] | (under ? 1UL : 0UL), a = seed & r;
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
                if ((r & above & below) == ulong.MaxValue || r == 0UL)
                {
                    spare[k] = r;
                    continue;
                }
                for (int by = 1; by <= heart && r != 0UL; by++) r &= (rock[k] >> by | above << (64 - by)) & (rock[k] << by | below >> (64 - by));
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

    bool JoinedTo(int margin)
    {
        ulong within = ~0UL << margin & ~0UL >> 64 - 2 * margin;
        Array.Clear(deep, 0, deep.Length);
        asked.Clear();
        void To(int k, ulong seed)
        {
            if ((seed & spare[k] & ~deep[k]) == 0UL) return;
            deep[k] = Filled(seed | deep[k], spare[k]);
            asked.Enqueue(k);
        }
        for (int z = margin; z < nz - margin; z++)
            for (int x = margin; x < nx - margin; x++) To((z * nx + x) * words, within);
        if (asked.Count == 0) return false;
        while (asked.Count > 0)
        {
            int k = asked.Dequeue(), c = k / words, w = k % words, x = c % nx;
            ulong here = deep[k];
            if (x > 0) To(k - words, here);
            if (x < nx - 1) To(k + words, here);
            if (c >= nx) To(k - nx * words, here);
            if (c < nx * (nz - 1)) To(k + nx * words, here);
            if (w > 0) To(k - 1, here << 63);
            if (w < words - 1) To(k + 1, here >> 63);
        }
        Array.Copy(deep, spare, spare.Length);
        return true;
    }
}
