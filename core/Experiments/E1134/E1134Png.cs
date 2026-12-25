// The experiment's own PNG writer, copied from core/Experiments/E1127: pixels, digits and saving, and moving pictures as animated PNGs.
using System.IO;
using System.IO.Compression;

public sealed class E1134Png
{
    public readonly int width, height;
    public readonly byte[] rgb;

    public E1134Png(int width, int height)
    {
        this.width = width;
        this.height = height;
        rgb = new byte[width * height * 3];
    }

    public void Set(int x, int y, float r, float g, float b)
    {
        if (x < 0 || y < 0 || x >= width || y >= height) return;
        int k = (y * width + x) * 3;
        rgb[k] = Byte(r);
        rgb[k + 1] = Byte(g);
        rgb[k + 2] = Byte(b);
    }

    public void Blend(int x, int y, float r, float g, float b, float a)
    {
        if (x < 0 || y < 0 || x >= width || y >= height || a <= 0f) return;
        int k = (y * width + x) * 3;
        a = a > 1f ? 1f : a;
        Set(x, y, rgb[k] / 255f * (1f - a) + r * a, rgb[k + 1] / 255f * (1f - a) + g * a, rgb[k + 2] / 255f * (1f - a) + b * a);
    }

    public void Paste(E1134Png from, int sx, int sy, int w, int h, int dx, int dy, int scale)
    {
        for (int y = 0; y < h * scale; y++)
            for (int x = 0; x < w * scale; x++)
            {
                int fx = sx + x / scale, fy = sy + y / scale;
                if (fx < 0 || fy < 0 || fx >= from.width || fy >= from.height) continue;
                int k = (fy * from.width + fx) * 3;
                Set(dx + x, dy + y, from.rgb[k] / 255f, from.rgb[k + 1] / 255f, from.rgb[k + 2] / 255f);
            }
    }

    static byte Byte(float v) => (byte)(v <= 0f ? 0 : v >= 1f ? 255 : (int)(v * 255f + 0.5f));

    public void Dot(int x, int y, int r, float cr, float cg, float cb)
    {
        for (int dy = -r; dy <= r; dy++)
            for (int dx = -r; dx <= r; dx++)
                if (dx * dx + dy * dy <= r * r) Set(x + dx, y + dy, cr, cg, cb);
    }

    static readonly string[] Digits = { "111101101101111", "010110010010111", "111001111100111", "111001111001111", "101101111001001", "111100111001111", "111100111101111", "111001001001001", "111101111101111", "111101111001111" };

    public void Number(int x, int y, int n, int scale)
    {
        string s = n.ToString();
        for (int c = 0; c < s.Length; c++)
        {
            string d = Digits[s[c] - '0'];
            for (int k = 0; k < 15; k++)
                if (d[k] == '1')
                    for (int sy = 0; sy < scale; sy++)
                        for (int sx = 0; sx < scale; sx++) Set(x + (c * 4 + k % 3) * scale + sx, y + (k / 3) * scale + sy, 1f, 1f, 1f);
        }
    }

    byte[] Packed()
    {
        var raw = new MemoryStream();
        using (var z = new ZLibStream(raw, CompressionLevel.Optimal, true))
            for (int y = 0; y < height; y++)
            {
                z.WriteByte(1);
                int row = y * width * 3;
                for (int x = 0; x < width * 3; x++) z.WriteByte((byte)(rgb[row + x] - (x >= 3 ? rgb[row + x - 3] : 0)));
            }
        return raw.ToArray();
    }

    byte[] Head()
    {
        var head = new MemoryStream();
        Big(head, width);
        Big(head, height);
        head.Write(new byte[] { 8, 2, 0, 0, 0 });
        return head.ToArray();
    }

    static readonly byte[] Signature = { 137, 80, 78, 71, 13, 10, 26, 10 };

    public void Save(string path)
    {
        using var file = File.Create(path);
        file.Write(Signature);
        Chunk(file, "IHDR", Head());
        Chunk(file, "IDAT", Packed());
        Chunk(file, "IEND", new byte[0]);
    }

    public static void SaveMoving(string path, System.Collections.Generic.List<E1134Png> frames, int perSecond)
    {
        using var file = File.Create(path);
        file.Write(Signature);
        Chunk(file, "IHDR", frames[0].Head());
        var act = new MemoryStream();
        Big(act, frames.Count);
        Big(act, 0);
        Chunk(file, "acTL", act.ToArray());
        int sequence = 0;
        for (int f = 0; f < frames.Count; f++)
        {
            var fc = new MemoryStream();
            Big(fc, sequence++);
            Big(fc, frames[f].width);
            Big(fc, frames[f].height);
            Big(fc, 0);
            Big(fc, 0);
            fc.WriteByte(0);
            fc.WriteByte(1);
            fc.WriteByte((byte)(perSecond >> 8));
            fc.WriteByte((byte)perSecond);
            fc.WriteByte(0);
            fc.WriteByte(0);
            Chunk(file, "fcTL", fc.ToArray());
            if (f == 0)
            {
                Chunk(file, "IDAT", frames[f].Packed());
                continue;
            }
            var fd = new MemoryStream();
            Big(fd, sequence++);
            fd.Write(frames[f].Packed());
            Chunk(file, "fdAT", fd.ToArray());
        }
        Chunk(file, "IEND", new byte[0]);
    }

    internal static void Big(Stream s, int v)
    {
        s.WriteByte((byte)(v >> 24));
        s.WriteByte((byte)(v >> 16));
        s.WriteByte((byte)(v >> 8));
        s.WriteByte((byte)v);
    }

    internal static void Chunk(Stream s, string type, byte[] data)
    {
        Big(s, data.Length);
        var t = System.Text.Encoding.ASCII.GetBytes(type);
        s.Write(t);
        s.Write(data);
        uint crc = Crc(Crc(0xFFFFFFFFu, t), data) ^ 0xFFFFFFFFu;
        Big(s, (int)crc);
    }

    static uint[] table;

    static uint Crc(uint c, byte[] data)
    {
        if (table == null)
        {
            table = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint v = n;
                for (int k = 0; k < 8; k++) v = (v & 1) != 0 ? 0xEDB88320u ^ (v >> 1) : v >> 1;
                table[n] = v;
            }
        }
        foreach (var b in data) c = table[(c ^ b) & 0xFF] ^ (c >> 8);
        return c;
    }
}
