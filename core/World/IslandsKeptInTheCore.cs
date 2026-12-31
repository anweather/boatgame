// The island cache for the core's tests and tools (T124): kept under the repository's ignored .cache/islands, its fingerprint the hash of the source files of the island maker's assembly and of every assembly it references, read from their .asmdef files and followed through theirs (B468), with core/UnityMath, so a change to any of them makes every island again and a change anywhere else keeps them. It may grow to Most, not to the game's own share: the tests ask for the islands of hundreds of worlds, and a full cache threw each out before it was asked for again (671).
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

public static class IslandsKeptInTheCore
{
    public const string IslandMaker = "Boat.IslandMaker", UnityMath = "core/UnityMath";

    public static Dictionary<string, (string folder, string[] references)> Asmdefs(string root)
    {
        var all = new Dictionary<string, (string, string[])>();
        foreach (var f in Directory.GetFiles(Path.Combine(root, "unity", "Assets"), "*.asmdef", SearchOption.AllDirectories))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(f));
            var references = new List<string>();
            if (doc.RootElement.TryGetProperty("references", out var r))
                foreach (var x in r.EnumerateArray()) references.Add(x.GetString());
            all[doc.RootElement.GetProperty("name").GetString()] = (Path.GetRelativePath(root, Path.GetDirectoryName(f)).Replace('\\', '/'), references.ToArray());
        }
        return all;
    }

    public static List<string> Sources(string root)
    {
        var asmdefs = Asmdefs(root);
        var sources = new List<string>();
        foreach (var name in IslandsKept.Reached(IslandMaker, n => asmdefs.TryGetValue(n, out var a) ? a.references : Array.Empty<string>()))
            if (asmdefs.TryGetValue(name, out var a)) sources.Add(a.folder);
        sources.Add(UnityMath);
        return sources;
    }

    public const long Most = 4L << 30;

    static bool used;
    static readonly object gate = new();

    public static string Root()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "core")) && Directory.Exists(Path.Combine(dir.FullName, "unity", "Assets", "Boat"))) return dir.FullName;
        return null;
    }

    public static string FingerprintOf(string root)
    {
        var files = new List<string>();
        foreach (var s in Sources(root))
        {
            var dir = Path.Combine(root, s);
            if (Directory.Exists(dir)) files.AddRange(FilesOfItsOwn(dir));
        }
        files.Sort(StringComparer.Ordinal);
        var o = new StringBuilder();
        foreach (var f in files)
        {
            o.Append(Path.GetRelativePath(root, f).Replace('\\', '/')).Append('\n');
            o.Append(File.ReadAllText(f).Replace("\r\n", "\n")).Append('\n');
        }
        return IslandsKept.Short(o.ToString());
    }

    static IEnumerable<string> FilesOfItsOwn(string dir)
    {
        foreach (var f in Directory.GetFiles(dir, "*.cs")) yield return f;
        foreach (var sub in Directory.GetDirectories(dir))
            if (Directory.GetFiles(sub, "*.asmdef").Length == 0)
                foreach (var f in FilesOfItsOwn(sub)) yield return f;
    }

    public static void Use()
    {
        lock (gate)
        {
            if (used) return;
            used = true;
            var root = Root();
            if (root == null) return;
            IslandsKept.Most = Most;
            IslandsKept.Fingerprint = FingerprintOf(root);
            IslandsKept.Folder = Path.Combine(root, ".cache", "islands");
        }
    }

    public static (IslandShape shape, IslandSites sites) Settled(int worldSeed, PlacedIsland p, WorldSites ws)
    {
        Use();
        return IslandsKept.Settled(worldSeed, p.key, p.recipe, ws.GrantOf(p), ws.OrderOf(p));
    }

    public static (IslandShape shape, IslandSites sites) Settled(int worldSeed, PlacedIsland p, SiteGrant grant, CityOrder order)
    {
        Use();
        return IslandsKept.Settled(worldSeed, p.key, p.recipe, grant, order);
    }

    public static (IslandShape shape, IslandSites sites) For(int worldSeed, int i, int j, SiteGrant grant, CityOrder order = null)
    {
        Use();
        return IslandsKept.Settled(worldSeed, IslandRecipe.Key(i, j), IslandRecipe.Roll(worldSeed, i, j), grant, order);
    }

    public static (IslandShape shape, IslandSites sites) Of(IslandRecipe recipe, SiteGrant grant, CityOrder order = null)
    {
        Use();
        return IslandsKept.Settled(0, recipe.seed, recipe, grant, order);
    }
}
