using System;

// A picture packed small for the graphics card on a worker thread, in the two forms every PC and Mac card reads (#1766): colours with a cover at a byte a dot (BC3, Unity's DXT5) and one channel alone at half a byte (BC4), four by four dots at a time. Every dot counts alike, where BlockPacked.cs weighs a leaf sheet's colours by their cover: here the fourth channel may be a depth. Each block's colours lie on the line between its darkest and lightest corner, turned the way its reds and blues go with its greens.
public static class BlocksPacked
{
    public static int Bytes(int wide, int high, bool colour) => Math.Max(1, (wide + 3) / 4) * Math.Max(1, (high + 3) / 4) * (colour ? 16 : 8);

    public static byte[] Colour(byte[] rgba, int wide, int high)
    {
        var to = new byte[Bytes(wide, high, true)];
        var dots = new byte[64];
        int[] low = new int[3], most = new int[3], mean = new int[3];
        int at = 0;
        for (int y = 0; y < high; y += 4)
            for (int x = 0; x < wide; x += 4, at += 16)
            {
                Gather(rgba, wide, high, x, y, 4, dots);
                Channel(dots, 3, 4, to, at);
                Line(dots, to, at + 8, low, most, mean);
            }
        return to;
    }

    public static byte[] Single(byte[] one, int wide, int high)
    {
        var to = new byte[Bytes(wide, high, false)];
        var dots = new byte[16];
        int at = 0;
        for (int y = 0; y < high; y += 4)
            for (int x = 0; x < wide; x += 4, at += 8)
            {
                Gather(one, wide, high, x, y, 1, dots);
                Channel(dots, 0, 1, to, at);
            }
        return to;
    }

    static void Gather(byte[] from, int wide, int high, int x, int y, int channels, byte[] dots)
    {
        for (int k = 0; k < 16; k++)
        {
            int px = Math.Min(x + (k & 3), wide - 1), py = Math.Min(y + (k >> 2), high - 1);
            for (int c = 0; c < channels; c++) dots[k * channels + c] = from[(py * wide + px) * channels + c];
        }
    }

    static void Channel(byte[] dots, int first, int step, byte[] to, int at)
    {
        int low = 255, most = 0;
        for (int k = 0; k < 16; k++)
        {
            int v = dots[first + k * step];
            low = Math.Min(low, v);
            most = Math.Max(most, v);
        }
        to[at] = (byte)most;
        to[at + 1] = (byte)low;
        ulong bits = 0;
        if (most > low)
            for (int k = 0; k < 16; k++)
            {
                int step7 = ((most - dots[first + k * step]) * 14 / (most - low) + 1) / 2;
                ulong index = step7 == 0 ? 0ul : step7 == 7 ? 1ul : (ulong)(step7 + 1);
                bits |= index << (3 * k);
            }
        for (int b = 0; b < 6; b++) to[at + 2 + b] = (byte)(bits >> (8 * b));
    }

    static void Line(byte[] dots, byte[] to, int at, int[] low, int[] most, int[] mean)
    {
        for (int c = 0; c < 3; c++) (low[c], most[c], mean[c]) = (255, 0, 0);
        for (int k = 0; k < 16; k++)
            for (int c = 0; c < 3; c++)
            {
                int v = dots[k * 4 + c];
                low[c] = Math.Min(low[c], v);
                most[c] = Math.Max(most[c], v);
                mean[c] += v;
            }
        int redWith = 0, blueWith = 0;
        for (int k = 0; k < 16; k++)
        {
            int green = dots[k * 4 + 1] * 16 - mean[1];
            redWith += green * (dots[k * 4] * 16 - mean[0]) >> 8;
            blueWith += green * (dots[k * 4 + 2] * 16 - mean[2]) >> 8;
        }
        if (redWith < 0) (low[0], most[0]) = (most[0], low[0]);
        if (blueWith < 0) (low[2], most[2]) = (most[2], low[2]);
        int a = Packed(most[0], most[1], most[2]), b = Packed(low[0], low[1], low[2]);
        uint bits = 0;
        if (a != b)
        {
            if (a < b) (a, b) = (b, a);
            Opened(a, most);
            Opened(b, low);
            int dr = low[0] - most[0], dg = low[1] - most[1], db = low[2] - most[2], length = Math.Max(1, dr * dr + dg * dg + db * db);
            for (int k = 0; k < 16; k++)
            {
                int along = (dots[k * 4] - most[0]) * dr + (dots[k * 4 + 1] - most[1]) * dg + (dots[k * 4 + 2] - most[2]) * db;
                int third = Math.Clamp((along * 6 / length + 1) / 2, 0, 3);
                uint index = third == 0 ? 0u : third == 3 ? 1u : (uint)(third + 1);
                bits |= index << (2 * k);
            }
        }
        to[at] = (byte)a;
        to[at + 1] = (byte)(a >> 8);
        to[at + 2] = (byte)b;
        to[at + 3] = (byte)(b >> 8);
        for (int n = 0; n < 4; n++) to[at + 4 + n] = (byte)(bits >> (8 * n));
    }

    static int Packed(int r, int g, int b) => (r * 31 + 127) / 255 << 11 | (g * 63 + 127) / 255 << 5 | (b * 31 + 127) / 255;

    static void Opened(int c, int[] rgb)
    {
        int r = c >> 11 & 31, g = c >> 5 & 63, b = c & 31;
        rgb[0] = r << 3 | r >> 2;
        rgb[1] = g << 2 | g >> 4;
        rgb[2] = b << 3 | b >> 2;
    }
}
