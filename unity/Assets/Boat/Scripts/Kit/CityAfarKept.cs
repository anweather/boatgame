using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// A city seen from afar kept in a file (#477): the picture, the painted shapes and the tones of every building's large parts, named by the print of the very buildings asked for, in a folder named by the code that made them, so nothing old is ever read; the last few cities are kept. A file cut short or not to be read is as none: the city is worked out again. A city nobody kept is given its plain tones at once and its far-off shapes later (Toned), so that it stands without waiting for them.
public static class CityAfarKept
{
    public const int Most = 12;
    const int Mark = 0x46413036;
    const string Prefix = "afar-", Ending = ".bin";

    public static string PathOf(string folder, long city) => Path.Combine(folder, Prefix + city.ToString("x16") + Ending);

    public static CityAfar Laid(IReadOnlyList<CityAfar.Asked> all, string folder)
    {
        var city = new CityAfar(all);
        return Laid(city, () => city.Worked(), folder);
    }

    public static CityAfar Toned(IReadOnlyList<CityAfar.Asked> all, string folder, string shipped, out Action shapedLater)
    {
        var city = new CityAfar(all);
        shapedLater = null;
        if (shipped != null && Read(shipped, city) || folder != null && Read(folder, city)) return city;
        city.Toned();
        shapedLater = () =>
        {
            city.Shaped();
            if (folder != null) Write(folder, city);
        };
        return city;
    }

    public static CityAfar Laid(CityAfar city, Action worked, string folder)
    {
        if (folder != null && Read(folder, city)) return city;
        worked();
        if (folder != null) Write(folder, city);
        return city;
    }

    public static bool Read(string folder, CityAfar into)
    {
        string path = PathOf(folder, into.print);
        try
        {
            if (!File.Exists(path)) return false;
            using var from = new BinaryReader(new MemoryStream(File.ReadAllBytes(path)));
            if (from.BaseStream.Length < 2 * sizeof(int)) return false;
            from.BaseStream.Position = from.BaseStream.Length - sizeof(int);
            if (from.ReadInt32() != Mark) return false;
            from.BaseStream.Position = 0;
            return Read(from, into);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException)
        {
            into.made.Clear();
            return false;
        }
    }

    static bool Read(BinaryReader from, CityAfar into)
    {
        if (from.ReadInt32() != into.madeOf.Length) return false;
        for (int i = 0; i < into.madeOf.Length; i++)
        {
            into.madeOf[i] = from.ReadInt32();
            var tones = into.tones[i] = new KitAfar.Toning[from.ReadInt32()];
            for (int k = 0; k < tones.Length; k++) tones[k] = new KitAfar.Toning(from.ReadByte(), from.ReadUInt16(), from.ReadUInt16());
        }
        int count = from.ReadInt32();
        for (int i = 0; i < count; i++)
        {
            var m = new CityAfar.Made { foot = from.ReadSingle(), skin = new KitMesh.Skin(AfarSheet.Look) };
            for (int v = from.ReadInt32(); v > 0; v--)
            {
                m.skin.vertices.Add(Point(from));
                m.skin.normals.Add(Point(from));
                m.skin.uvs.Add(new Vector2(from.ReadSingle(), from.ReadSingle()));
            }
            for (int t = from.ReadInt32(); t > 0; t--) m.skin.triangles.Add(from.ReadInt32());
            into.made.Add(m);
        }
        int wide = from.ReadInt32(), high = from.ReadInt32();
        var bytes = from.ReadBytes(high * wide * 3);
        var pixels = new Color32[high * wide];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(bytes[i * 3], bytes[i * 3 + 1], bytes[i * 3 + 2], 255);
        into.sheet.Read(wide, high, pixels);
        return true;
    }

    static Vector3 Point(BinaryReader from) => new(from.ReadSingle(), from.ReadSingle(), from.ReadSingle());

    static void Write(BinaryWriter to, Vector3 v)
    {
        to.Write(v.x);
        to.Write(v.y);
        to.Write(v.z);
    }

    public static void Write(string folder, CityAfar of)
    {
        try
        {
            Directory.CreateDirectory(folder);
            string path = PathOf(folder, of.print), part = path + "." + Guid.NewGuid().ToString("N") + ".part";
            using (var to = new BinaryWriter(new BufferedStream(File.Create(part), 1 << 16))) Write(to, of);
            File.Delete(path);
            File.Move(part, path);
            foreach (var old in new DirectoryInfo(folder).GetFiles(Prefix + "*" + Ending).OrderByDescending(f => f.LastWriteTimeUtc).Skip(Most)) old.Delete();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
        }
    }

    static void Write(BinaryWriter to, CityAfar of)
    {
        to.Write(of.madeOf.Length);
        for (int i = 0; i < of.madeOf.Length; i++)
        {
            to.Write(of.madeOf[i]);
            to.Write(of.tones[i].Length);
            foreach (var t in of.tones[i])
            {
                to.Write(t.bend);
                to.Write(t.u);
                to.Write(t.v);
            }
        }
        to.Write(of.made.Count);
        foreach (var m in of.made)
        {
            to.Write(m.foot);
            to.Write(m.skin.vertices.Count);
            for (int v = 0; v < m.skin.vertices.Count; v++)
            {
                Write(to, m.skin.vertices[v]);
                Write(to, m.skin.normals[v]);
                to.Write(m.skin.uvs[v].x);
                to.Write(m.skin.uvs[v].y);
            }
            to.Write(m.skin.triangles.Count);
            foreach (int t in m.skin.triangles) to.Write(t);
        }
        to.Write(of.sheet.Wide);
        to.Write(of.sheet.High);
        foreach (var c in of.sheet.Pixels)
        {
            to.Write(c.r);
            to.Write(c.g);
            to.Write(c.b);
        }
        to.Write(Mark);
    }
}
