using System;

// What the graphics card reads out of a picture packed by FineBlocks (660): each block's form told, its ends opened and every dot mixed between them, as BC7 has it; for the benches and the tests, held against another's reader once.
public static partial class FineBlocks
{
    sealed class Bits
    {
        public byte[] from;
        public int block, at;

        public int Take(int bits)
        {
            int v = 0;
            for (int k = 0; k < bits; k++, at++) v |= (from[block * Bytes16 + (at >> 3)] >> (at & 7) & 1) << k;
            return v;
        }
    }

    public static byte[] Unpacked(byte[] packed, int wide, int high)
    {
        var to = new byte[wide * high * 4];
        var dots = new byte[Dots * 4];
        int across = Math.Max(1, (wide + 3) / 4);
        for (int n = 0; n < packed.Length / Bytes16; n++)
        {
            var bits = new Bits { from = packed, block = n };
            int form = 0;
            while (bits.Take(1) == 0) form++;
            if (form == 7) ReadParted(bits, dots);
            else if (form == 6) ReadTogether(bits, dots);
            else if (form is 4 or 5) ReadAlone(bits, form == 5, dots);
            else throw new FormatException("a block of another form: " + form);
            for (int k = 0; k < Dots; k++)
            {
                int px = n % across * 4 + (k & 3), py = n / across * 4 + (k >> 2);
                if (px < wide && py < high) Array.Copy(dots, k * 4, to, (py * wide + px) * 4, 4);
            }
        }
        return to;
    }

    static void ReadParted(Bits bits, byte[] dots)
    {
        int part = bits.Take(6);
        var ends = new int[16];
        for (int c = 0; c < 16; c++) ends[c] = bits.Take(5) * 2;
        for (int e = 0; e < 4; e++)
        {
            int low = bits.Take(1);
            for (int c = 0; c < 4; c++) ends[c * 4 + e] = Opened(ends[c * 4 + e] + low, 6);
        }
        for (int k = 0; k < Dots; k++)
        {
            int weight = Two[bits.Take(k == 0 || k == Seconds[part] ? 1 : 2)], side = (Parts[part] >> k & 1) * 2;
            for (int c = 0; c < 4; c++) dots[k * 4 + c] = (byte)Between(ends[c * 4 + side], ends[c * 4 + side + 1], weight);
        }
    }

    static void ReadTogether(Bits bits, byte[] dots)
    {
        var ends = new int[8];
        for (int c = 0; c < 8; c++) ends[c] = bits.Take(7) * 2;
        for (int e = 0; e < 2; e++)
        {
            int low = bits.Take(1);
            for (int c = 0; c < 4; c++) ends[c * 2 + e] += low;
        }
        for (int k = 0; k < Dots; k++)
        {
            int weight = Four[bits.Take(k == 0 ? 3 : 4)];
            for (int c = 0; c < 4; c++) dots[k * 4 + c] = (byte)Between(ends[c * 2], ends[c * 2 + 1], weight);
        }
    }

    static void ReadAlone(Bits bits, bool five, byte[] dots)
    {
        int turn = bits.Take(2), own = five ? 8 : 6, colours = five ? 7 : 5;
        bool swapped = !five && bits.Take(1) == 1;
        var ends = new int[8];
        for (int c = 0; c < 6; c++) ends[c] = Opened(bits.Take(colours), colours);
        for (int c = 6; c < 8; c++) ends[c] = Opened(bits.Take(own), own);
        int[] first = new int[Dots], then = new int[Dots];
        for (int k = 0; k < Dots; k++) first[k] = Two[bits.Take(k == 0 ? 1 : 2)];
        for (int k = 0; k < Dots; k++) then[k] = five ? Two[bits.Take(k == 0 ? 1 : 2)] : Three[bits.Take(k == 0 ? 2 : 3)];
        for (int k = 0; k < Dots; k++)
        {
            for (int c = 0; c < 4; c++) dots[k * 4 + c] = (byte)Between(ends[c * 2], ends[c * 2 + 1], c == 3 == swapped ? first[k] : then[k]);
            if (turn > 0) (dots[k * 4 + 3], dots[k * 4 + turn - 1]) = (dots[k * 4 + turn - 1], dots[k * 4 + 3]);
        }
    }
}
