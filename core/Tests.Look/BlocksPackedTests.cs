using System;
using NUnit.Framework;

public class BlocksPackedTests
{
    static byte[] Opened(byte[] packed, int wide, int high)
    {
        var rgba = new byte[wide * high * 4];
        for (int b = 0; b < packed.Length / 16; b++)
        {
            int at = b * 16, bx = b % (wide / 4) * 4, by = b / (wide / 4) * 4;
            ulong covers = 0;
            for (int k = 0; k < 6; k++) covers |= (ulong)packed[at + 2 + k] << (8 * k);
            int first = packed[at + 8] | packed[at + 9] << 8, last = packed[at + 10] | packed[at + 11] << 8;
            uint bits = BitConverter.ToUInt32(packed, at + 12);
            for (int k = 0; k < 16; k++)
            {
                int to = ((by + k / 4) * wide + bx + k % 4) * 4;
                double share = new[] { 0.0, 1.0, 1 / 3.0, 2 / 3.0 }[bits >> (2 * k) & 3];
                for (int c = 0; c < 3; c++) rgba[to + c] = (byte)Math.Round(Part(first, c) * (1 - share) + Part(last, c) * share);
                int index = (int)(covers >> (3 * k) & 7);
                double along = index == 0 ? 0 : index == 1 ? 1 : (index - 1) / 7.0;
                rgba[to + 3] = (byte)Math.Round(packed[at] * (1 - along) + packed[at + 1] * along);
            }
        }
        return rgba;
    }

    static double Part(int c, int which) => which == 0 ? (c >> 11 & 31) * 255 / 31.0 : which == 1 ? (c >> 5 & 63) * 255 / 63.0 : (c & 31) * 255 / 31.0;

    [Test]
    public void ALeafsColoursAndItsEdgeComeBackCloseToWhatTheyWere()
    {
        const int Wide = 32, High = 16;
        var rgba = new byte[Wide * High * 4];
        for (int k = 0; k < Wide * High; k++)
        {
            int x = k % Wide, y = k / Wide;
            rgba[k * 4] = (byte)(60 + 3 * x);
            rgba[k * 4 + 1] = (byte)(90 + 4 * x);
            rgba[k * 4 + 2] = (byte)(110 - 2 * x);
            rgba[k * 4 + 3] = (byte)(y * 16);
        }
        var back = Opened(BlocksPacked.Colour(rgba, Wide, High), Wide, High);
        for (int k = 0; k < rgba.Length; k++) Assert.That(back[k], Is.EqualTo(rgba[k]).Within(k % 4 == 3 ? 5 : 8), "dot " + k / 4 + ", channel " + k % 4);
    }

    [Test]
    public void AnEmptyBlockStaysEmptyAndAFullOneFull()
    {
        var rgba = new byte[8 * 4 * 4];
        for (int k = 0; k < 32; k++)
            if (k % 8 >= 4) for (int c = 0; c < 4; c++) rgba[k * 4 + c] = 255;
        Assert.That(Opened(BlocksPacked.Colour(rgba, 8, 4), 8, 4), Is.EqualTo(rgba));
    }

    [Test]
    public void ASheetTakesAByteADotAndASingleChannelHalf()
    {
        Assert.That(BlocksPacked.Colour(new byte[16 * 8 * 4], 16, 8).Length, Is.EqualTo(16 * 8));
        Assert.That(BlocksPacked.Single(new byte[16 * 8], 16, 8).Length, Is.EqualTo(16 * 8 / 2));
    }
}
