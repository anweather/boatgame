using System.IO;
using UnityEngine;

// A painting of the kit as a finished picture in a file (#1708): a head that says whose it is, how large, in which of Unity's formats and its mean in linear light (what a wall wears until the picture is
// there), then the picture as the graphics card takes it, every level of it. A file of another painting, another size or cut short is not read. The build carries all of them (tools/make/island-files.mjs).
public readonly struct PaintingFile
{
    public const int Magic = 0x544E5054, Version = 1, HeadBytes = 9 * 4;
    public const string Extension = ".paint", FolderName = "Paintings", ListName = "paintings.txt";

    public readonly int width, height, format, bytes;
    public readonly Color mean;

    public PaintingFile(int width, int height, int format, int bytes, Color mean)
    {
        this.width = width;
        this.height = height;
        this.format = format;
        this.bytes = bytes;
        this.mean = mean;
    }

    public static string NameOf(KitPainting p) => NameOf(p.name, p.width, p.height);

    public static string NameOf(string name, int width, int height) => name + "-" + width + "x" + height + Extension;

    public void Write(Stream to, byte[] picture)
    {
        using var w = new BinaryWriter(to);
        foreach (int v in new[] { Magic, Version, width, height, format, picture.Length }) w.Write(v);
        foreach (float v in new[] { mean.r, mean.g, mean.b }) w.Write(v);
        w.Write(picture);
    }

    public static bool Head(Stream from, KitPainting p, out PaintingFile file) => Head(from, p.width, p.height, out file);

    public static bool Head(Stream from, int wide, int high, out PaintingFile file)
    {
        file = default;
        if (from.Length < HeadBytes) return false;
        var r = new BinaryReader(from);
        if (r.ReadInt32() != Magic || r.ReadInt32() != Version) return false;
        int width = r.ReadInt32(), height = r.ReadInt32(), format = r.ReadInt32(), bytes = r.ReadInt32();
        file = new PaintingFile(width, height, format, bytes, new Color(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), 1f));
        return width == wide && height == high && bytes > 0 && from.Length == HeadBytes + (long)bytes;
    }
}
