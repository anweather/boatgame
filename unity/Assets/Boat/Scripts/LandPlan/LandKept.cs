// What an island is made of by long sums, kept in one file of its own and read back when somebody comes again (brief 572): its ground's tiles, where one walks on it, its ground's points and layers, its plants seated on the rock. Each part is packed by itself (Keep), read by whoever needs it on whatever thread that is (Read), and has a sum of its own, so that a part cut short or changed is made again and the others still stand. The file is one of RockKept's: named by a print of the game's code, its switches, the world and the island (Of), so another version's is never found; written with WorkKept's once an island stands, what was read before kept in it. A plan carried round the world has another middle, whose places round their last digit differently: it reads and keeps nothing (Moved).
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

public sealed class LandKept : ILandKept
{
    public static readonly LandKept None = new(null);
    const int Magic = 0x444e414c, Version = 1;

    readonly string print;
    readonly object gate = new();
    readonly List<(string part, Action<BinaryWriter> write)> fresh = new();
    Dictionary<string, (int at, int count, ulong sum)> parts;
    byte[] file;

    LandKept(string print) => this.print = print;

    public static LandKept Of(string island)
    {
        if (!WorkKept.On) return None;
        var print = WorkKept.Print("an island's land", null);
        print.Add(Encoding.UTF8.GetBytes(island));
        return new LandKept(print.Said());
    }

    public static LandKept Of(IslandPlan plan, int worldSeed)
    {
        if (!WorkKept.On) return None;
        if (plan.kept is LandKept given) return plan.Original.centre == plan.centre ? given : None;
        var print = WorkKept.Print("an island's land by its plan", plan);
        foreach (int v in new[] { worldSeed, (int)plan.kind, plan.streetsByTheMetre ? 1 : 0 }) print.Add(v);
        return new LandKept(print.Said());
    }

    public bool Read(string part, Action<BinaryReader> read)
    {
        if (print == null) return false;
        byte[] from;
        (int at, int count, ulong sum) where;
        lock (gate)
        {
            Open();
            if (parts == null || !parts.TryGetValue(part, out where)) return false;
            from = file;
        }
        try
        {
            if (RockKept.SumOf(from, where.at, where.count) != where.sum) throw new InvalidDataException(part + " is not as it was written");
            using var whole = new MemoryStream();
            using (var open = new DeflateStream(new MemoryStream(from, where.at, where.count), CompressionMode.Decompress)) open.CopyTo(whole, 1 << 17);
            whole.Position = 0;
            read(new BinaryReader(whole));
            return whole.Position == whole.Length ? true : throw new InvalidDataException(part + " holds more than was read");
        }
        catch (Exception e)
        {
            RockKept.Refuse(e);
            lock (gate) parts?.Remove(part);
            return false;
        }
    }

    public void Keep(string part, Action<BinaryWriter> write)
    {
        if (print == null) return;
        lock (gate)
        {
            fresh.Add((part, write));
            if (fresh.Count == 1) WorkKept.Later(Written);
        }
    }

    public List<(string part, int bytes)> Weighed()
    {
        lock (gate)
        {
            if (print == null) return new List<(string, int)>();
            Open();
            var all = new List<(string, int)>();
            if (parts != null)
                foreach (var (part, where) in parts) all.Add((part, where.count));
            return all;
        }
    }

    public void LetGo()
    {
        lock (gate) (file, parts) = (null, null);
    }

    void Open()
    {
        if (file != null) return;
        file = RockKept.Bytes(print) ?? Array.Empty<byte>();
        try { parts = Listed(file); }
        catch (Exception e)
        {
            RockKept.Refuse(e);
            parts = null;
        }
    }

    static Dictionary<string, (int at, int count, ulong sum)> Listed(byte[] file)
    {
        if (file.Length == 0) return null;
        using var r = new BinaryReader(new MemoryStream(file));
        if (r.ReadInt32() != Magic || r.ReadInt32() != Version) throw new InvalidDataException("not an island's land");
        var parts = new Dictionary<string, (int, int, ulong)>();
        while (r.BaseStream.Position < file.Length)
        {
            string part = r.ReadString();
            int count = r.ReadInt32();
            ulong sum = r.ReadUInt64();
            int at = (int)r.BaseStream.Position;
            if (count < 0 || at + (long)count > file.Length) return parts;
            parts[part] = (at, count, sum);
            r.BaseStream.Position = at + count;
        }
        return parts;
    }

    static byte[] PackedOrNone(Action<BinaryWriter> write)
    {
        try { return Packed(write); }
        catch (Exception e)
        {
            RockKept.Refuse(e);
            return null;
        }
    }

    static byte[] Packed(Action<BinaryWriter> write)
    {
        var into = new MemoryStream();
        using (var packed = new DeflateStream(into, CompressionLevel.Fastest, true))
        using (var w = new BinaryWriter(new BufferedStream(packed, 1 << 17))) write(w);
        return into.ToArray();
    }

    void Written()
    {
        (string part, Action<BinaryWriter> write)[] now;
        lock (gate)
        {
            now = fresh.ToArray();
            fresh.Clear();
        }
        var made = new byte[now.Length][];
        LowWork.For(0, now.Length, k => made[k] = PackedOrNone(now[k].write));
        lock (gate)
        {
            Open();
            var into = new MemoryStream();
            var w = new BinaryWriter(into);
            w.Write(Magic);
            w.Write(Version);
            if (parts != null)
                foreach (var (part, (at, count, sum)) in parts)
                    if (!Array.Exists(now, n => n.part == part)) Put(w, part, file, at, count, sum);
            for (int k = 0; k < now.Length; k++) if (made[k] != null) Put(w, now[k].part, made[k], 0, made[k].Length, RockKept.SumOf(made[k], 0, made[k].Length));
            RockKept.WriteBytes(print, into.ToArray());
            LetGo();
        }
    }

    static void Put(BinaryWriter w, string part, byte[] bytes, int at, int count, ulong sum)
    {
        w.Write(part);
        w.Write(count);
        w.Write(sum);
        w.Write(bytes, at, count);
    }
}
