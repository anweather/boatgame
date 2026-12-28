using System;
using System.IO;
using System.IO.Compression;
using UnityEngine;

// The light laid on corners (LaidCorner) kept small in a town's file: each of its sixteen bytes in a row of its own, stepped as coarsely as an eye does not see (the lamps' by twos, the way it comes by eights, the beam's by fours; the groups whole), said by what differs from the corner before, for corners lie in the order their triangles use them, and the whole deflated.
public static class LaidKept
{
    static readonly int[] Steps = { 2, 2, 2, 2, 2, 2, 2, 8, 6, 6, 1, 1, 4, 4, 4, 4 };

    static byte Of(in LaidCorner c, int k)
    {
        var from = k < 4 ? c.first : k < 8 ? c.second : k < 12 ? c.way : c.thrown;
        return (k & 3) == 0 ? from.r : (k & 3) == 1 ? from.g : (k & 3) == 2 ? from.b : from.a;
    }

    static byte Stepped(byte v, int k)
    {
        if (Steps[k] == 1 || v == 0) return v;
        if (k is 8 or 9) return (byte)Math.Clamp(128 + (int)Math.Round((v - 128) / (double)Steps[k]) * Steps[k], 1, 255);
        return (byte)Math.Clamp((int)Math.Round(v / (double)Steps[k]) * Steps[k], 1, 255);
    }

    public static LaidCorner Kept(in LaidCorner c)
    {
        var b = new byte[LaidCorner.Bytes];
        for (int k = 0; k < b.Length; k++) b[k] = Stepped(Of(c, k), k);
        return From(b);
    }

    static LaidCorner From(byte[] b) => new() { first = new Color32(b[0], b[1], b[2], b[3]), second = new Color32(b[4], b[5], b[6], b[7]), way = new Color32(b[8], b[9], b[10], b[11]), thrown = new Color32(b[12], b[13], b[14], b[15]) };

    public static byte[] Packed(LaidCorner[] all)
    {
        var plain = new byte[all.Length * LaidCorner.Bytes];
        for (int k = 0; k < LaidCorner.Bytes; k++)
        {
            byte was = 0;
            for (int i = 0; i < all.Length; i++)
            {
                byte now = Stepped(Of(all[i], k), k);
                plain[k * all.Length + i] = (byte)(now - was);
                was = now;
            }
        }
        var to = new MemoryStream();
        using (var w = new BinaryWriter(to))
        {
            w.Write(all.Length);
            using var d = new DeflateStream(to, System.IO.Compression.CompressionLevel.Optimal, true);
            d.Write(plain, 0, plain.Length);
        }
        return to.ToArray();
    }

    public static LaidCorner[] Read(byte[] file, int from, int length)
    {
        int n = BitConverter.ToInt32(file, from);
        var plain = new byte[n * LaidCorner.Bytes];
        using (var d = new DeflateStream(new MemoryStream(file, from + 4, length - 4, false), CompressionMode.Decompress))
            for (int read = 0; read < plain.Length;)
            {
                int more = d.Read(plain, read, plain.Length - read);
                if (more <= 0) throw new EndOfStreamException();
                read += more;
            }
        for (int k = 0; k < LaidCorner.Bytes; k++)
        {
            byte was = 0;
            for (int i = k * n, end = i + n; i < end; i++) plain[i] = was = (byte)(plain[i] + was);
        }
        var all = new LaidCorner[n];
        for (int i = 0; i < n; i++)
            all[i] = new LaidCorner
            {
                first = new Color32(plain[i], plain[n + i], plain[2 * n + i], plain[3 * n + i]), second = new Color32(plain[4 * n + i], plain[5 * n + i], plain[6 * n + i], plain[7 * n + i]),
                way = new Color32(plain[8 * n + i], plain[9 * n + i], plain[10 * n + i], plain[11 * n + i]), thrown = new Color32(plain[12 * n + i], plain[13 * n + i], plain[14 * n + i], plain[15 * n + i]),
            };
        return all;
    }
}
