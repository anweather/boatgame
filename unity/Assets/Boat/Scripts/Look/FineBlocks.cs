using System;

// A picture of four numbers a dot packed to one byte a dot for the graphics card, in the fine form every PC and Mac card reads (BC7, 660), for pictures whose four channels are no colours and have little to do with each other: each block of four dots by four is tried with all four channels on one line (its sixth form) and with each channel in turn on a line of its own (its fourth and fifth), and where that leaves something out, as one dot of a gull's toe on flat sand, in two groups with a line each (its seventh); the nearest is kept. Whole numbers and floats in one order, so the same picture gives the same bytes; FineBlocksRead says what the card will read.
public static partial class FineBlocks
{
    static readonly int[] Two = { 0, 21, 43, 64 }, Three = { 0, 9, 18, 27, 37, 46, 55, 64 }, Four = { 0, 4, 9, 13, 17, 21, 26, 30, 34, 38, 43, 47, 51, 55, 60, 64 };
    const int Dots = 16, Bytes16 = 16, Refined = 2, PartedOver = 200;

    static readonly int[] Parts =
    {
        0xCCCC, 0x8888, 0xEEEE, 0xECC8, 0xC880, 0xFEEC, 0xFEC8, 0xEC80, 0xC800, 0xFFEC, 0xFE80, 0xE800, 0xFFE8, 0xFF00, 0xFFF0, 0xF000, 0xF710, 0x008E, 0x7100, 0x08CE, 0x008C, 0x7310, 0x3100, 0x8CCE, 0x088C, 0x3110, 0x6666, 0x366C, 0x17E8, 0x0FF0, 0x718E, 0x399C,
        0xAAAA, 0xF0F0, 0x5A5A, 0x33CC, 0x3C3C, 0x55AA, 0x9696, 0xA55A, 0x73CE, 0x13C8, 0x324C, 0x3BDC, 0x6996, 0xC33C, 0x9966, 0x0660, 0x0272, 0x04E4, 0x4E40, 0x2720, 0xC936, 0x936C, 0x39C6, 0x639C, 0x9336, 0x9CC6, 0x817E, 0xE718, 0xCCF0, 0x0FCC, 0x7744, 0xEE22
    };

    static readonly int[] Seconds =
    {
        15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 2, 8, 2, 2, 8, 8, 15, 2, 8, 2, 2, 8, 8, 2, 2,
        15, 15, 6, 8, 2, 8, 15, 15, 2, 8, 2, 2, 2, 15, 15, 6, 6, 2, 6, 8, 15, 15, 2, 2, 15, 15, 15, 15, 15, 2, 2, 15
    };

    public static int Bytes(int wide, int high) => Math.Max(1, (wide + 3) / 4) * Math.Max(1, (high + 3) / 4) * Bytes16;

    sealed class Line
    {
        public readonly int[] from = new int[4], to = new int[4], picks = new int[Dots];
        public readonly int[] seenFrom = new int[4], seenTo = new int[4];
        public int lowBitFrom, lowBitTo;
        public int error;

        public void Take(Line o)
        {
            Array.Copy(o.from, from, 4);
            Array.Copy(o.to, to, 4);
            Array.Copy(o.picks, picks, Dots);
            (lowBitFrom, lowBitTo, error) = (o.lowBitFrom, o.lowBitTo, o.error);
        }
    }

    sealed class Desk
    {
        public readonly int[] dots = new int[Dots * 4], turned = new int[Dots * 4];
        public readonly float[] a = new float[4], b = new float[4], mean = new float[4], way = new float[4], next = new float[4], spread = new float[16];
        public readonly Line tried = new(), best = new(), alone = new(), colour = new(), scalar = new(), pair = new(), pairBest = new(), otherBest = new();
        public int[] own = All;
        public int parted;
        public ulong low, high;
        public int at;

        public void Put(int value, int bits)
        {
            for (int k = 0; k < bits; k++, at++)
                if ((value >> k & 1) != 0)
                {
                    if (at < 64) low |= 1ul << at;
                    else high |= 1ul << (at - 64);
                }
        }
    }

    public static byte[] Packed(byte[] four, int wide, int high)
    {
        var to = new byte[Bytes(wide, high)];
        for (int row = 0; row < (high + 3) / 4; row++) Row(four, 0, wide, high, row, to, 0);
        return to;
    }

    public static void Row(byte[] four, int first, int wide, int high, int row, byte[] to, int at)
    {
        var desk = new Desk();
        int across = Math.Max(1, (wide + 3) / 4);
        for (int x = 0; x < across; x++)
        {
            for (int k = 0; k < Dots; k++)
            {
                int px = Math.Min(x * 4 + (k & 3), wide - 1), py = Math.Min(row * 4 + (k >> 2), high - 1);
                for (int c = 0; c < 4; c++) desk.dots[k * 4 + c] = four[first + (py * wide + px) * 4 + c];
            }
            Block(desk);
            int into = at + (row * across + x) * Bytes16;
            for (int b = 0; b < 8; b++) (to[into + b], to[into + 8 + b]) = ((byte)(desk.low >> (8 * b)), (byte)(desk.high >> (8 * b)));
        }
    }

    static readonly int[] All = Numbered(0xFFFF);
    static readonly int[][] First = Array.ConvertAll(Parts, p => Numbered(~p & 0xFFFF)), Then = Array.ConvertAll(Parts, Numbered);

    static int[] Numbered(int mask)
    {
        var of = new int[Dots];
        int n = 0;
        for (int k = 0; k < Dots; k++)
            if ((mask >> k & 1) != 0) of[n++] = k;
        Array.Resize(ref of, n);
        return of;
    }

    static bool Parted(Desk d, int least)
    {
        d.parted = -1;
        for (int p = 0; p < Parts.Length; p++)
        {
            d.own = First[p];
            Fit(d, d.dots, 0, 4, 6, true, Two, d.colour);
            if (d.colour.error >= least) continue;
            d.own = Then[p];
            Fit(d, d.dots, 0, 4, 6, true, Two, d.pair);
            if (d.colour.error + d.pair.error >= least) continue;
            (least, d.parted) = (d.colour.error + d.pair.error, p);
            d.pairBest.Take(d.colour);
            d.otherBest.Take(d.pair);
        }
        d.own = All;
        return d.parted >= 0;
    }

    static void PutParted(Desk d)
    {
        int p = d.parted, second = Seconds[p];
        Line a = d.pairBest, b = d.otherBest;
        Anchored(a, First[p], 0, 3, true);
        Anchored(b, Then[p], second, 3, true);
        d.Put(1 << 7, 8);
        d.Put(p, 6);
        for (int c = 0; c < 4; c++)
        {
            d.Put(a.from[c], 5);
            d.Put(a.to[c], 5);
            d.Put(b.from[c], 5);
            d.Put(b.to[c], 5);
        }
        d.Put(a.lowBitFrom, 1);
        d.Put(a.lowBitTo, 1);
        d.Put(b.lowBitFrom, 1);
        d.Put(b.lowBitTo, 1);
        for (int k = 0; k < Dots; k++) d.Put(((Parts[p] >> k & 1) != 0 ? b : a).picks[k], k == 0 || k == second ? 1 : 2);
    }

    static void Alone(Desk d, int apart, ref int least, ref int form, ref int turn, ref int swapped)
    {
        for (int k = 0; k < Dots; k++)
            for (int c = 0; c < 4; c++) d.turned[k * 4 + c] = d.dots[k * 4 + (c == 3 ? apart : c == apart ? 3 : c)];
        for (int way = 0; way < 3; way++)
        {
            bool five = way == 0;
            Fit(d, d.turned, 0, 3, five ? 7 : 5, false, way == 2 ? Three : Two, d.colour);
            if (d.colour.error >= least) continue;
            Fit(d, d.turned, 3, 1, five ? 8 : 6, false, way == 1 ? Three : Two, d.scalar);
            if (d.colour.error + d.scalar.error >= least) continue;
            (least, form, turn, swapped) = (d.colour.error + d.scalar.error, five ? 5 : 4, (apart + 1) % 4, way == 2 ? 1 : 0);
            d.best.Take(d.colour);
            d.alone.Take(d.scalar);
        }
    }

    static void Block(Desk d)
    {
        Fit(d, d.dots, 0, 4, 7, true, Four, d.best);
        int least = d.best.error, form = 6, turn = 0, swapped = 0;
        for (int apart = 0; apart < 4 && least > 0; apart++) Alone(d, apart, ref least, ref form, ref turn, ref swapped);
        (d.low, d.high, d.at) = (0ul, 0ul, 0);
        if (least > PartedOver && Parted(d, least))
        {
            PutParted(d);
            return;
        }
        d.Put(1 << form, form + 1);
        if (form == 6)
        {
            Anchored(d.best, 15, true);
            for (int c = 0; c < 4; c++)
            {
                d.Put(d.best.from[c], 7);
                d.Put(d.best.to[c], 7);
            }
            d.Put(d.best.lowBitFrom, 1);
            d.Put(d.best.lowBitTo, 1);
            Picks(d, d.best, 4);
            return;
        }
        PutAlone(d, form, turn, swapped);
    }

    static void PutAlone(Desk d, int form, int turn, int swapped)
    {
        d.Put(turn, 2);
        if (form == 4) d.Put(swapped, 1);
        int colourBits = form == 5 ? 7 : 5, aloneBits = form == 5 ? 8 : 6, colourPicks = form == 4 && swapped == 1 ? 3 : 2, alonePicks = form == 4 && swapped == 0 ? 3 : 2;
        Anchored(d.best, (1 << colourPicks) - 1, false);
        Anchored(d.alone, (1 << alonePicks) - 1, false);
        for (int c = 0; c < 3; c++)
        {
            d.Put(d.best.from[c], colourBits);
            d.Put(d.best.to[c], colourBits);
        }
        d.Put(d.alone.from[0], aloneBits);
        d.Put(d.alone.to[0], aloneBits);
        if (colourPicks <= alonePicks)
        {
            Picks(d, d.best, colourPicks);
            Picks(d, d.alone, alonePicks);
        }
        else
        {
            Picks(d, d.alone, alonePicks);
            Picks(d, d.best, colourPicks);
        }
    }

    static void Picks(Desk d, Line l, int bits)
    {
        for (int k = 0; k < Dots; k++) d.Put(l.picks[k], k == 0 ? bits - 1 : bits);
    }

    static void Anchored(Line l, int most, bool lowBits) => Anchored(l, All, 0, most, lowBits);

    static void Anchored(Line l, int[] own, int anchor, int most, bool lowBits)
    {
        if (l.picks[anchor] <= most >> 1) return;
        for (int c = 0; c < 4; c++) (l.from[c], l.to[c]) = (l.to[c], l.from[c]);
        if (lowBits) (l.lowBitFrom, l.lowBitTo) = (l.lowBitTo, l.lowBitFrom);
        foreach (int k in own) l.picks[k] = most - l.picks[k];
    }

    static void Fit(Desk d, int[] dots, int first, int channels, int bits, bool lowBits, int[] weights, Line best)
    {
        best.error = int.MaxValue;
        Ends(d, dots, first, channels);
        for (int round = 0; round <= Refined; round++)
        {
            Laid(d, dots, first, channels, bits, lowBits, weights, d.tried);
            if (d.tried.error >= best.error) return;
            best.Take(d.tried);
            if (best.error == 0 || round == Refined || !Nearer(d, dots, first, channels, weights, d.tried)) return;
        }
    }

    static void Ends(Desk d, int[] dots, int first, int channels)
    {
        for (int c = 0; c < channels; c++)
        {
            float sum = 0f, least = 255f, most = 0f;
            foreach (int k in d.own)
            {
                float v = dots[k * 4 + first + c];
                sum += v;
                least = Math.Min(least, v);
                most = Math.Max(most, v);
            }
            d.mean[c] = sum / d.own.Length;
            d.way[c] = most - least;
        }
        for (int c = 0; c < channels; c++)
            for (int e = 0; e < channels; e++)
            {
                float sum = 0f;
                foreach (int k in d.own) sum += (dots[k * 4 + first + c] - d.mean[c]) * (dots[k * 4 + first + e] - d.mean[e]);
                d.spread[c * 4 + e] = sum;
            }
        int widest = 0;
        for (int c = 1; c < channels; c++)
            if (d.spread[c * 5] > d.spread[widest * 5]) widest = c;
        for (int c = 0; c < channels; c++) d.way[c] = d.spread[widest * 4 + c];
        for (int turn = 0; turn < 6; turn++)
        {
            float length = 0f;
            for (int c = 0; c < channels; c++)
            {
                float sum = 0f;
                for (int e = 0; e < channels; e++) sum += d.spread[c * 4 + e] * d.way[e];
                d.next[c] = sum;
                length = Math.Max(length, Math.Abs(sum));
            }
            if (length < 1e-6f) break;
            for (int c = 0; c < channels; c++) d.way[c] = d.next[c] / length;
        }
        Reached(d, dots, first, channels);
    }

    static void Reached(Desk d, int[] dots, int first, int channels)
    {
        float square = 0f, low = 0f, high = 0f;
        for (int c = 0; c < channels; c++) square += d.way[c] * d.way[c];
        if (square > 1e-9f)
            foreach (int k in d.own)
            {
                float along = 0f;
                for (int c = 0; c < channels; c++) along += (dots[k * 4 + first + c] - d.mean[c]) * d.way[c];
                low = Math.Min(low, along / square);
                high = Math.Max(high, along / square);
            }
        for (int c = 0; c < channels; c++) (d.a[c], d.b[c]) = (d.mean[c] + low * d.way[c], d.mean[c] + high * d.way[c]);
    }

    static void Laid(Desk d, int[] dots, int first, int channels, int bits, bool lowBits, int[] weights, Line l)
    {
        l.lowBitFrom = lowBits ? LowBit(d.a, channels, bits) : 0;
        l.lowBitTo = lowBits ? LowBit(d.b, channels, bits) : 0;
        for (int c = 0; c < channels; c++)
        {
            (l.from[c], l.seenFrom[c]) = Kept(d.a[c], bits, lowBits, l.lowBitFrom);
            (l.to[c], l.seenTo[c]) = Kept(d.b[c], bits, lowBits, l.lowBitTo);
        }
        int error = 0, length = 0;
        for (int c = 0; c < channels; c++) length += (l.seenTo[c] - l.seenFrom[c]) * (l.seenTo[c] - l.seenFrom[c]);
        foreach (int k in d.own)
        {
            int along = 0;
            for (int c = 0; c < channels; c++) along += (dots[k * 4 + first + c] - l.seenFrom[c]) * (l.seenTo[c] - l.seenFrom[c]);
            int guess = length == 0 ? 0 : Math.Clamp((int)(along * (weights.Length - 1f) / length + 0.5f), 0, weights.Length - 1), nearest = int.MaxValue;
            for (int pick = Math.Max(0, guess - 1); pick <= Math.Min(weights.Length - 1, guess + 1); pick++)
            {
                int off = 0;
                for (int c = 0; c < channels; c++)
                {
                    int miss = Between(l.seenFrom[c], l.seenTo[c], weights[pick]) - dots[k * 4 + first + c];
                    off += miss * miss;
                }
                if (off < nearest) (nearest, l.picks[k]) = (off, pick);
            }
            error += nearest;
        }
        l.error = error;
    }

    static int LowBit(float[] end, int channels, int bits)
    {
        float even = 0f, odd = 0f;
        for (int c = 0; c < channels; c++)
        {
            float e = Kept(end[c], bits, true, 0).seen - end[c], o = Kept(end[c], bits, true, 1).seen - end[c];
            even += e * e;
            odd += o * o;
        }
        return odd < even ? 1 : 0;
    }

    static (int kept, int seen) Kept(float v, int bits, bool lowBits, int lowBit)
    {
        v = Math.Clamp(v, 0f, 255f);
        if (lowBits)
        {
            if (bits == 6)
            {
                int five = Math.Clamp((int)MathF.Round((v * 63f / 255f - lowBit) / 2f), 0, 31);
                return (five, Opened(five * 2 + lowBit, 6));
            }
            int half = Math.Clamp((int)MathF.Round((v - lowBit) / 2f), 0, 127);
            return (half, half * 2 + lowBit);
        }
        int most = (1 << bits) - 1, kept = Math.Clamp((int)(v * most / 255f + 0.5f), 0, most);
        return (kept, Opened(kept, bits));
    }

    static int Opened(int kept, int bits) => bits == 8 ? kept : kept << (8 - bits) | kept >> (2 * bits - 8);

    static int Between(int a, int b, int weight) => ((64 - weight) * a + weight * b + 32) >> 6;

    static bool Nearer(Desk d, int[] dots, int first, int channels, int[] weights, Line l)
    {
        float aa = 0f, ab = 0f, bb = 0f;
        foreach (int k in d.own)
        {
            float b = weights[l.picks[k]] / 64f, a = 1f - b;
            aa += a * a;
            ab += a * b;
            bb += b * b;
        }
        float whole = aa * bb - ab * ab;
        if (Math.Abs(whole) < 1e-4f) return false;
        for (int c = 0; c < channels; c++)
        {
            float a = 0f, b = 0f;
            foreach (int k in d.own)
            {
                float share = weights[l.picks[k]] / 64f, v = dots[k * 4 + first + c];
                a += (1f - share) * v;
                b += share * v;
            }
            (d.a[c], d.b[c]) = ((a * bb - b * ab) / whole, (b * aa - a * ab) / whole);
        }
        return true;
    }
}
