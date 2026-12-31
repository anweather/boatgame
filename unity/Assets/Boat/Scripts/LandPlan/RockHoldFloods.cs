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
        bool any = false;
        for (int c = 0; c < nx * nz; c++)
            for (int w = 0; w < words; w++)
            {
                int k = c * words + w;
                ulong r = rock[k];
                if (r != 0UL) r = Shrunk(r, w > 0 ? rock[k - 1] : ulong.MaxValue, w < words - 1 ? rock[k + 1] : ulong.MaxValue);
                spare[k] = r;
                any |= r != 0UL;
            }
        if (!any)
        {
            Array.Clear(deep, 0, deep.Length);
            return;
        }
        for (int row = 0; row < nz; row++) ShrunkAlong(spare, deep, row * nx * words, words, nx);
        for (int column = 0; column < nx; column++) ShrunkAlong(deep, spare, column * words, nx * words, nz);
        Array.Copy(spare, deep, deep.Length);
    }

    ulong Shrunk(ulong here, ulong below, ulong above)
    {
        if ((here & below & above) == ulong.MaxValue) return here;
        ulong up = here, upOver = above, down = here, downUnder = below;
        for (int done = 1; done <= heart;)
        {
            int by = Math.Min(done, heart + 1 - done);
            up &= up >> by | upOver << 64 - by;
            upOver &= upOver >> by | ulong.MaxValue << 64 - by;
            down &= down << by | downUnder >> 64 - by;
            downUnder &= downUnder << by | ulong.MaxValue >> 64 - by;
            done += by;
        }
        return up & down;
    }

    void ShrunkAlong(ulong[] from, ulong[] to, int first, int apart, int many)
    {
        for (int w = 0; w < words; w++) ShrunkLine(from, to, first + w, apart, many);
    }

    void ShrunkLine(ulong[] from, ulong[] to, int at, int apart, int many)
    {
        int solid = heart;
        for (int k = 0; k < many + heart; k++)
        {
            ulong here = k < many ? from[at + k * apart] : ulong.MaxValue;
            solid = here == ulong.MaxValue ? solid + 1 : 0;
            int middle = k - heart;
            if (middle >= 0) to[at + middle * apart] = here == 0UL ? 0UL : solid > 2 * heart ? ulong.MaxValue : Least(from, at, middle, apart, many);
        }
    }

    ulong Least(ulong[] from, int at, int middle, int apart, int many)
    {
        ulong r = from[at + middle * apart];
        for (int by = 1; by <= heart && r != 0UL; by++) r &= (middle >= by ? from[at + (middle - by) * apart] : ulong.MaxValue) & (middle < many - by ? from[at + (middle + by) * apart] : ulong.MaxValue);
        return r;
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
