using System.IO;
using System.IO.Compression;

// A picture written as a PNG with nothing but .NET, for the experiment's sheets.
public sealed class Png
{
    public readonly int width, height;
    readonly byte[] rgb;

    public Png(int width, int height)
    {
        this.width = width;
        this.height = height;
        rgb = new byte[width * height * 3];
    }

    public void Set(int x, int y, byte r, byte g, byte b)
    {
        if (x < 0 || y < 0 || x >= width || y >= height) return;
        int i = (y * width + x) * 3;
        rgb[i] = r;
        rgb[i + 1] = g;
        rgb[i + 2] = b;
    }

    public UnityEngine.Vector3 Get(int x, int y)
    {
        if (x < 0 || y < 0 || x >= width || y >= height) return new UnityEngine.Vector3(255f, 255f, 255f);
        int i = (y * width + x) * 3;
        return new UnityEngine.Vector3(rgb[i], rgb[i + 1], rgb[i + 2]);
    }

    public void Save(string path)
    {
        using var file = File.Create(path);
        file.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var head = new MemoryStream();
        BigEndian(head, width);
        BigEndian(head, height);
        head.Write(new byte[] { 8, 2, 0, 0, 0 });
        Chunk(file, "IHDR", head.ToArray());
        var raw = new MemoryStream();
        using (var z = new ZLibStream(raw, CompressionLevel.Optimal, true))
            for (int y = 0; y < height; y++)
            {
                z.WriteByte(0);
                z.Write(rgb, y * width * 3, width * 3);
            }
        Chunk(file, "IDAT", raw.ToArray());
        Chunk(file, "IEND", new byte[0]);
    }

    static void BigEndian(Stream s, int v)
    {
        s.WriteByte((byte)(v >> 24));
        s.WriteByte((byte)(v >> 16));
        s.WriteByte((byte)(v >> 8));
        s.WriteByte((byte)v);
    }

    static void Chunk(Stream s, string kind, byte[] data)
    {
        BigEndian(s, data.Length);
        var body = new byte[4 + data.Length];
        for (int i = 0; i < 4; i++) body[i] = (byte)kind[i];
        data.CopyTo(body, 4);
        s.Write(body);
        BigEndian(s, (int)Crc(body));
    }

    static uint Crc(byte[] data)
    {
        uint c = 0xFFFFFFFF;
        foreach (byte b in data)
        {
            c ^= b;
            for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
        }
        return c ^ 0xFFFFFFFF;
    }
}
