using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

// The shaders' texts as this very build gives them to the Mac's driver, by the chapter they are first needed in (WarmAhead), kept in one packed file with the build: each text with the functions asked of it and the numbers set in them, and the driver's settings they are compiled with, which are the same for all. DriverTextsTaken writes it, DriverTextsFed reads it. unity/docs/first-met.md.
public sealed class DriverTexts
{
    public const string FileName = "driver-texts.pack";
    const int Mark = 0x54585431;

    public readonly List<string> chapters = new();
    public readonly List<DriverText> texts = new();
    public readonly List<KeyValuePair<string, int>> macros = new();
    public bool invariant;

    public void Save(string file)
    {
        var plain = new MemoryStream();
        using (var w = new BinaryWriter(plain, Encoding.UTF8, true))
        {
            w.Write(Mark);
            w.Write(invariant);
            w.Write(macros.Count);
            foreach (var m in macros) { w.Write(m.Key); w.Write(m.Value); }
            w.Write(chapters.Count);
            foreach (string c in chapters) w.Write(c);
            w.Write(texts.Count);
            foreach (var t in texts) t.Write(w);
        }
        using var packed = new GZipStream(File.Create(file), CompressionLevel.Optimal);
        plain.Position = 0;
        plain.CopyTo(packed);
    }

    public static DriverTexts Load(string file)
    {
        var plain = new MemoryStream();
        using (var packed = new GZipStream(File.OpenRead(file), CompressionMode.Decompress)) packed.CopyTo(plain);
        plain.Position = 0;
        using var r = new BinaryReader(plain, Encoding.UTF8);
        if (r.ReadInt32() != Mark) throw new InvalidDataException("not a pack of the driver's texts: " + file);
        var all = new DriverTexts { invariant = r.ReadBoolean() };
        for (int n = r.ReadInt32(); n > 0; n--)
        {
            string name = r.ReadString();
            all.macros.Add(new KeyValuePair<string, int>(name, r.ReadInt32()));
        }
        for (int n = r.ReadInt32(); n > 0; n--) all.chapters.Add(r.ReadString());
        for (int n = r.ReadInt32(); n > 0; n--) all.texts.Add(DriverText.Read(r));
        return all;
    }

    public void InOrder() => texts.Sort((a, b) => a.chapter != b.chapter ? a.chapter.CompareTo(b.chapter) : b.text.Length.CompareTo(a.text.Length));

    public int[] LeftByChapter()
    {
        var left = new int[chapters.Count];
        foreach (var t in texts) left[t.chapter]++;
        return left;
    }
}

public sealed class DriverText
{
    public int chapter;
    public byte[] text;
    public readonly List<DriverFunction> functions = new();

    public void Write(BinaryWriter w)
    {
        w.Write(chapter);
        w.Write(text.Length);
        w.Write(text);
        w.Write(functions.Count);
        foreach (var f in functions)
        {
            w.Write(f.name);
            w.Write(f.set.Count);
            foreach (var s in f.set) { w.Write(s.index); w.Write(s.type); w.Write(s.value); }
        }
    }

    public static DriverText Read(BinaryReader r)
    {
        var t = new DriverText { chapter = r.ReadInt32() };
        t.text = r.ReadBytes(r.ReadInt32());
        for (int n = r.ReadInt32(); n > 0; n--)
        {
            var f = new DriverFunction { name = r.ReadString() };
            for (int k = r.ReadInt32(); k > 0; k--) f.set.Add((r.ReadInt32(), r.ReadInt32(), r.ReadUInt32()));
            t.functions.Add(f);
        }
        return t;
    }

    public void Asked(DriverFunction f)
    {
        foreach (var had in functions)
            if (had.Same(f)) return;
        functions.Add(f);
    }
}

public sealed class DriverFunction
{
    public const int Bool = 53, UInt = 33;

    public string name;
    public readonly List<(int index, int type, uint value)> set = new();

    public bool Same(DriverFunction other)
    {
        if (name != other.name || set.Count != other.set.Count) return false;
        for (int i = 0; i < set.Count; i++)
            if (!set[i].Equals(other.set[i])) return false;
        return true;
    }

    public static DriverFunction Told(string name, string said)
    {
        var f = new DriverFunction { name = name };
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(said, @"index: (\d+); type: MTLDataType(\w+); value: \((-?\d+)\)"))
        {
            int type = m.Groups[2].Value == "Bool" ? Bool : m.Groups[2].Value == "UInt" ? UInt : -1;
            if (type < 0) return null;
            f.set.Add((int.Parse(m.Groups[1].Value), type, unchecked((uint)long.Parse(m.Groups[3].Value))));
        }
        return System.Text.RegularExpressions.Regex.Matches(said, "index: ").Count == f.set.Count ? f : null;
    }
}
