// The island cache (T124): an island shaped and settled (its sites and its city's plan) is fixed by its recipe, its grant, the city's order and the island maker's code, so it is kept in a file in `Folder` under the code's fingerprint and read back the next time instead of made again. A file of another fingerprint, one that will not read, or none, and the island is made as before and kept; nothing else reads the folder, so deleting it loses nothing. Past MostBytes the one longest since it was made goes first.
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class IslandsKept
{
    public const string Extension = ".island";
    public const long MostBytes = 160L << 20;
    const int Magic = 0x4b534c49, Version = 1;

    static (string own, string shipped) folders;
    static string fingerprint;
    static readonly object gate = new();
    static int read, made, refused;

    public static string Folder
    {
        get { lock (gate) return folders.own; }
        set { lock (gate) folders.own = value; }
    }

    public static string Shipped
    {
        get { lock (gate) return folders.shipped; }
        set { lock (gate) folders.shipped = value; }
    }

    public static string Fingerprint
    {
        get
        {
            lock (gate) return fingerprint ??= OfAssemblies();
        }
        set { lock (gate) fingerprint = value; }
    }

    public static int Read => System.Threading.Volatile.Read(ref read);
    public static int Made => System.Threading.Volatile.Read(ref made);
    public static int Refused => System.Threading.Volatile.Read(ref refused);
    public static string LastRefusal { get; private set; }

    public static string OfAssemblies()
    {
        var root = typeof(IslandsKept).Assembly;
        var loaded = new Dictionary<string, Assembly> { [root.GetName().Name] = root };
        var o = new StringBuilder();
        foreach (var name in Reached(root.GetName().Name, n => OursReferencedBy(loaded, n)))
            o.Append(name).Append(loaded[name].ManifestModule.ModuleVersionId.ToString("N"));
        o.Append(typeof(Mathf).Assembly.ManifestModule.ModuleVersionId.ToString("N"));
        return Short(o.ToString());
    }

    static IEnumerable<string> OursReferencedBy(Dictionary<string, Assembly> loaded, string name)
    {
        var names = new List<string>();
        foreach (var r in loaded[name].GetReferencedAssemblies())
        {
            if (!IsOurs(r.Name)) continue;
            if (!loaded.ContainsKey(r.Name)) loaded[r.Name] = Assembly.Load(r);
            names.Add(r.Name);
        }
        return names;
    }

    static bool IsOurs(string assembly) => assembly.StartsWith("Boat.", StringComparison.Ordinal);

    public static List<string> Reached(string from, Func<string, IEnumerable<string>> referencesOf)
    {
        var reached = new SortedSet<string>(StringComparer.Ordinal);
        var waiting = new Stack<string>();
        waiting.Push(from);
        while (waiting.Count > 0)
        {
            var name = waiting.Pop();
            if (!reached.Add(name)) continue;
            foreach (var r in referencesOf(name))
                if (IsOurs(r) && !reached.Contains(r)) waiting.Push(r);
        }
        return new List<string>(reached);
    }

    public static string Short(string text) => Short(Encoding.UTF8.GetBytes(text));

    public static string Short(byte[] bytes)
    {
        using var sha = SHA256.Create();
        var hash = sha.ComputeHash(bytes);
        var o = new StringBuilder();
        for (int k = 0; k < 8; k++) o.Append(hash[k].ToString("x2"));
        return o.ToString();
    }

    public static string KeyOf(int worldSeed, int key, IslandRecipe recipe, SiteGrant grant, CityOrder order, KeptLand land = null)
    {
        var o = new StringBuilder();
        o.Append(worldSeed).Append('/').Append(key).Append('/').Append(grant).Append('/');
        foreach (var f in KeptGraph.FieldsOf(typeof(IslandRecipe))) o.Append(Said(f.GetValue(recipe))).Append(',');
        if (order != null) o.Append(order.theme?.id).Append('/').Append(order.name).Append('/').Append(Said(order.weatherFrom.x)).Append(',').Append(Said(order.weatherFrom.y)).Append('/').Append(order.key).Append('/').Append(order.houses).Append('/').Append(Said(order.radius)).Append('/').Append(Said(order.marketRadius));
        if (land != null)
        {
            o.Append("/kept ").Append(Said(land.radius));
            foreach (var m in land.middles) o.Append(' ').Append(Said(m.x)).Append(',').Append(Said(m.y));
        }
        if (order != null && LandFirst.Takes(order.theme)) o.Append("/land first ").Append(LandFirst.By.PrintOf(order.theme));
        return $"w{worldSeed}-k{key}-{grant}-{order?.theme?.id ?? "none"}-{Short(o.ToString())}";
    }

    static string Said(object v) => v switch
    {
        null => "-",
        float f => BitConverter.ToInt32(BitConverter.GetBytes(f), 0).ToString(),
        double d => BitConverter.DoubleToInt64Bits(d).ToString(),
        Biome b => b.id,
        _ => v.GetType().IsPrimitive || v.GetType().IsEnum || v is string ? Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture) : v.GetType().Name,
    };

    public static string PathOf(string at, string print, string name) => at == null ? null : Path.Combine(at, print, name + Extension);

    public static (IslandShape shape, IslandSites sites) Settled(int worldSeed, int key, IslandRecipe recipe, SiteGrant grant, CityOrder order) => SettledIn(Folder, Fingerprint, worldSeed, key, recipe, grant, order, out _);

    public static bool Has(int worldSeed, int key, IslandRecipe recipe, SiteGrant grant, CityOrder order, KeptLand land)
    {
        string name = KeyOf(worldSeed, key, recipe, grant, order, land);
        return File.Exists(PathOf(Folder, Fingerprint, name)) || File.Exists(PathOf(Shipped, Fingerprint, name));
    }

    public static (IslandShape shape, IslandSites sites) SettledIn(string at, string print, int worldSeed, int key, IslandRecipe recipe, SiteGrant grant, CityOrder order, out bool wasKept, KeptLand land = null)
    {
        string name = KeyOf(worldSeed, key, recipe, grant, order, land), path = PathOf(at, print, name), shipped = PathOf(Shipped, print, name);
        (IslandShape shape, IslandSites sites) kept = default;
        wasKept = path != null && TryRead(path, print, out kept) || path != null && LetGo(path) || shipped != null && TryRead(shipped, print, out kept);
        if (wasKept) return kept;
        var shape = IslandMaker.Fitted(recipe, out _);
        shape.kept = land;
        var sites = IslandMaker.Settle(shape, grant, order);
        System.Threading.Interlocked.Increment(ref made);
        if (path != null) Keep(path, print, shape, sites);
        return (shape, sites);
    }

    public static byte[] Bytes(IslandShape shape, IslandSites sites) => Bytes(Fingerprint, shape, sites);

    public static byte[] Bytes(string print, IslandShape shape, IslandSites sites)
    {
        var body = KeptGraph.Write(new object[] { shape, sites });
        using var stream = new MemoryStream();
        using (var w = new BinaryWriter(stream, Encoding.UTF8, true))
        {
            w.Write(Magic);
            w.Write(Version);
            w.Write(print);
            w.Write(Short(body));
            w.Write(body.Length);
            w.Write(body);
        }
        return stream.ToArray();
    }

    public static bool FromBytes(byte[] bytes, out (IslandShape shape, IslandSites sites) kept) => FromBytes(Fingerprint, bytes, out kept);

    public static bool FromBytes(string print, byte[] bytes, out (IslandShape shape, IslandSites sites) kept)
    {
        kept = default;
        using var r = new BinaryReader(new MemoryStream(bytes));
        if (bytes.Length < 12 || r.ReadInt32() != Magic || r.ReadInt32() != Version || r.ReadString() != print) return false;
        string sum = r.ReadString();
        var body = r.ReadBytes(r.ReadInt32());
        if (Short(body) != sum) return false;
        var both = (object[])KeptGraph.Read(body);
        kept = ((IslandShape)both[0], (IslandSites)both[1]);
        return kept.shape != null && kept.sites != null;
    }

    static bool TryRead(string path, string print, out (IslandShape shape, IslandSites sites) kept)
    {
        kept = default;
        try
        {
            if (!File.Exists(path)) return false;
            if (!FromBytes(print, File.ReadAllBytes(path), out kept)) return false;
            System.Threading.Interlocked.Increment(ref read);
            return true;
        }
        catch (Exception e)
        {
            Refuse(e.Message);
            return false;
        }
    }

    static bool LetGo(string path)
    {
        try { File.Delete(path); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        return false;
    }

    static void Keep(string path, string print, IslandShape shape, IslandSites sites)
    {
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".part";
        try
        {
            var bytes = Bytes(print, shape, sites);
            var dir = Path.GetDirectoryName(path);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
                Prune(Path.GetDirectoryName(dir), Path.GetFileName(dir));
            }
            File.WriteAllBytes(temp, bytes);
            if (File.Exists(path)) File.Delete(temp);
            else File.Move(temp, path);
            LetTheOldestGo(dir, MostBytes);
        }
        catch (Exception e)
        {
            LetGo(temp);
            Refuse(e.Message);
        }
    }

    public static void LetTheOldestGo(string at, long most)
    {
        var all = new List<FileInfo>(new DirectoryInfo(at).GetFiles("*" + Extension));
        all.Sort((a, b) => b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc));
        long held = 0;
        foreach (var f in all)
            if ((held += f.Length) > most) f.Delete();
    }

    static void Prune(string root, string kept)
    {
        foreach (var other in Directory.GetDirectories(root))
        {
            if (Path.GetFileName(other) == kept) continue;
            try
            {
                foreach (var f in Directory.GetFiles(other, "*" + Extension)) File.Delete(f);
                foreach (var f in Directory.GetFiles(other, "*.part")) File.Delete(f);
                if (Directory.GetFileSystemEntries(other).Length == 0) Directory.Delete(other);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    static void Refuse(string why)
    {
        System.Threading.Interlocked.Increment(ref refused);
        LastRefusal = why;
    }
}
