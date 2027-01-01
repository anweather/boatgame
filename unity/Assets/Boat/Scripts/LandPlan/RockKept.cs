// Files of long sums worked out once (#1708), each a few arrays packed, named by a print of all they were made from (WorkKept says of what), so a file is right or is not found: Read hands one back, from the player's own folder (Folder; none, and nothing is kept) or from those that came with the game (Shipped), Write puts one in the player's own, and the oldest go past MostBytes. RockWorked is what an island's broken rock is after its long sums: which trees and ways lost their hold, the pits filled, what fell, how deep it lies behind the old face, its foot (RockFeet). Nothing that goes wrong with a file is more than an island made as if there were none.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;

public sealed class RockWorked
{
    public bool[] bare, hollow, left;
    public int[] filled, opened, fallen, pockets, wedged;
    public bool shut;
    public UnityEngine.Vector4[] choked;
    public float[] fills, stone, wedges;
    public int[] fellAt;
    public uint[] fell;
    public int[] blockAt;
    public short[] blocks;
    public RockFeet feet;
}

public static class RockKept
{
    public const int Version = 6;
    public const long MostBytes = 512L << 20;
    public const string Extension = ".rock";
    const int Magic = 0x4b434f52;

    sealed class Places
    {
        public readonly string own, shipped;
        public readonly Func<DateTime> now;

        public Places(string own, string shipped, Func<DateTime> now) => (this.own, this.shipped, this.now) = (own, shipped, now);
    }

    static Places at = new(null, null, null);

    public static string Folder
    {
        get => System.Threading.Volatile.Read(ref at).own;
        set => System.Threading.Volatile.Write(ref at, new Places(value, Shipped, Now));
    }

    public static string Shipped
    {
        get => System.Threading.Volatile.Read(ref at).shipped;
        set => System.Threading.Volatile.Write(ref at, new Places(Folder, value, Now));
    }

    public static Func<DateTime> Now
    {
        get => System.Threading.Volatile.Read(ref at).now;
        set => System.Threading.Volatile.Write(ref at, new Places(Folder, Shipped, value));
    }

    public static int Refused;
    public static string LastRefusal;

    public struct Print
    {
        ulong a, b;

        public static Print New() => new() { a = 0xcbf29ce484222325UL + Version, b = 0x9E3779B97F4A7C15UL };

        public void Add<T>(T[] all) where T : unmanaged
        {
            Add(all?.Length ?? -1);
            if (all == null) return;
            Add(MemoryMarshal.AsBytes<T>(all.AsSpan()));
        }

        internal void Add(ReadOnlySpan<byte> bytes)
        {
            var longs = MemoryMarshal.Cast<byte, ulong>(bytes);
            foreach (ulong v in longs) Mix(v);
            for (int k = longs.Length * 8; k < bytes.Length; k++) Mix(bytes[k]);
        }

        public void Add(int v) => Mix((uint)v);

        public void Near(float v) => Mix((uint)UnityEngine.Mathf.RoundToInt(v * 4f));

        public void Near(UnityEngine.Vector2 v)
        {
            Near(v.x);
            Near(v.y);
        }

        void Mix(ulong v)
        {
            unchecked
            {
                a = (a ^ v) * 0x100000001B3UL;
                a ^= a >> 29;
                b = (b + v) * 0xC2B2AE3D27D4EB4FUL;
                b ^= b >> 31;
            }
        }

        internal ulong Sum => a ^ b;

        public string Said() => a.ToString("x16") + b.ToString("x16").Substring(0, 8);
    }

    public static bool Read(string print, Action<BinaryReader> read) => ReadIn(Folder, print, read, true) || ReadIn(Shipped, print, read, false);

    static bool ReadIn(string at, string print, Action<BinaryReader> read, bool own)
    {
        if (at == null) return false;
        string path = Path.Combine(at, print + Extension);
        try
        {
            if (!File.Exists(path)) return false;
            using var whole = Unpacked(path);
            if (own) SeenNow(path);
            using var r = new BinaryReader(whole);
            if (r.ReadInt32() != Magic || r.ReadInt32() != Version || r.ReadString() != print) return false;
            read(r);
            if (r.ReadInt32() != Magic) throw new InvalidDataException(path + " ends short");
            return true;
        }
        catch (Exception e)
        {
            Refuse(e);
            if (own) LetGo(path);
            return false;
        }
    }

    static int Length(FileStream file)
    {
        if (file.Length < 8) return 0;
        var last = new byte[4];
        file.Seek(-4, SeekOrigin.End);
        int got = file.Read(last, 0, 4);
        file.Seek(0, SeekOrigin.Begin);
        long says = last[0] | (long)last[1] << 8 | (long)last[2] << 16 | (long)last[3] << 24;
        return got == 4 && says <= file.Length * MostPacked ? (int)Math.Min(int.MaxValue / 2, says) : (int)Math.Min(int.MaxValue / 2, file.Length * 3);
    }

    const int MostPacked = 1032;

    static MemoryStream Unpacked(string path)
    {
        using var file = File.OpenRead(path);
        using var open = new GZipStream(file, CompressionMode.Decompress);
        var whole = new MemoryStream(Length(file));
        open.CopyTo(whole, 1 << 17);
        whole.Position = 0;
        return whole;
    }

    public static byte[] Bytes(string print) => BytesIn(Folder, print, true) ?? BytesIn(Shipped, print, false);

    static byte[] BytesIn(string at, string print, bool own)
    {
        if (at == null) return null;
        string path = Path.Combine(at, print + Extension);
        try
        {
            if (!File.Exists(path)) return null;
            var all = File.ReadAllBytes(path);
            if (own) SeenNow(path);
            return all;
        }
        catch (Exception e)
        {
            Refuse(e);
            return null;
        }
    }

    static void SeenNow(string path)
    {
        if (Now is not { } now) return;
        try { File.SetLastWriteTime(path, now()); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    public static ulong SumOf(byte[] bytes, int at, int count)
    {
        var sum = Print.New();
        sum.Add(count);
        sum.Add(new ReadOnlySpan<byte>(bytes, at, count));
        return sum.Sum;
    }

    public static void WriteBytes(string print, byte[] all) => Placed(print, true, file => file.Write(all, 0, all.Length));

    public static void Write(string print, Action<BinaryWriter> write) => Placed(print, false, file =>
    {
        using var packed = new GZipStream(file, CompressionLevel.Fastest);
        using var w = new BinaryWriter(new BufferedStream(packed, 1 << 17));
        w.Write(Magic);
        w.Write(Version);
        w.Write(print);
        write(w);
        w.Write(Magic);
    });

    static void Placed(string print, bool anew, Action<Stream> write)
    {
        if (Folder is not { } at) return;
        string path = Path.Combine(at, print + Extension), part = path + "." + Guid.NewGuid().ToString("N") + HalfWritten;
        try
        {
            Directory.CreateDirectory(at);
            using (var file = File.Create(part)) write(file);
            if (anew && File.Exists(path)) File.Delete(path);
            if (File.Exists(path)) File.Delete(part);
            else File.Move(part, path);
            LetTheOldestGo(at, Extension, MostBytes);
        }
        catch (Exception e)
        {
            LetGo(part);
            Refuse(e);
        }
    }

    public const string HalfWritten = ".part";
    public static readonly TimeSpan HalfWrittenFor = TimeSpan.FromDays(1);

    public static void LetTheOldestGo(string at, string extension, long most)
    {
        var all = new List<(string path, DateTime seen, long bytes)>();
        foreach (var f in new DirectoryInfo(at).GetFiles("*" + extension))
            if (Weighed(f) is { } one) all.Add(one);
        all.Sort((a, b) => b.seen.CompareTo(a.seen));
        long held = 0;
        foreach (var (path, _, bytes) in all)
            if ((held += bytes) > most) LetGo(path);
        if (all.Count == 0) return;
        foreach (var f in new DirectoryInfo(at).GetFiles("*" + HalfWritten))
            if (Weighed(f) is { } half && all[0].seen - half.seen > HalfWrittenFor) LetGo(half.path);
    }

    static (string path, DateTime seen, long bytes)? Weighed(FileInfo f)
    {
        try { return (f.FullName, f.LastWriteTimeUtc, f.Length); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
    }

    static void LetGo(string path)
    {
        try { File.Delete(path); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
    }

    internal static void Refuse(Exception e)
    {
        System.Threading.Interlocked.Increment(ref Refused);
        LastRefusal = e.Message;
    }

    public static void Put<T>(this BinaryWriter w, T[] all) where T : unmanaged
    {
        w.Write(all?.Length ?? -1);
        if (all != null) w.Write(MemoryMarshal.AsBytes(all.AsSpan()));
    }

    public static T[] Take<T>(this BinaryReader r) where T : unmanaged
    {
        int count = r.ReadInt32();
        if (count < 0) return null;
        var all = new T[count];
        var into = MemoryMarshal.AsBytes(all.AsSpan());
        while (into.Length > 0)
        {
            int got = r.Read(into);
            if (got <= 0) throw new EndOfStreamException();
            into = into.Slice(got);
        }
        return all;
    }

    public static void Put(this BinaryWriter w, RockWorked rock)
    {
        w.Put(rock.bare);
        w.Put(rock.hollow);
        w.Put(rock.filled);
        w.Put(rock.fills);
        w.Put(rock.fellAt);
        w.Put(rock.fell);
        w.Put(rock.blockAt);
        w.Put(rock.blocks);
        w.Put(rock.left);
        w.Put(rock.opened);
        w.Put(rock.fallen);
        w.Write(rock.shut);
        w.Put(rock.choked);
        w.Put(rock.pockets);
        w.Put(rock.stone);
        w.Put(rock.wedged);
        w.Put(rock.wedges);
    }

    public static RockWorked TakeWorked(this BinaryReader r) => Taken(r) is { filled: not null, fills: not null } whole ? whole : throw new InvalidDataException("a rock with parts missing");

    static RockWorked Taken(BinaryReader r) => new()
    {
        bare = r.Take<bool>(), hollow = r.Take<bool>(), filled = r.Take<int>(), fills = r.Take<float>(), fellAt = r.Take<int>(), fell = r.Take<uint>(), blockAt = r.Take<int>(), blocks = r.Take<short>(), left = r.Take<bool>(), opened = r.Take<int>(), fallen = r.Take<int>(), shut = r.ReadBoolean(), choked = r.Take<UnityEngine.Vector4>(), pockets = r.Take<int>(), stone = r.Take<float>(), wedged = r.Take<int>(), wedges = r.Take<float>(),
    };
}
