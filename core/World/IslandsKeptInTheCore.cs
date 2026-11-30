// The island cache for the core's tests and tools (T124): kept under the repository's ignored .cache/islands, its fingerprint the hash of the island maker's own source files and the code it stands on (Scripts/IslandMaker, Scripts/World, core/UnityMath), so a change to any of them makes every island again and a change anywhere else keeps them.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public static class IslandsKeptInTheCore
{
    public static readonly string[] Sources = { "unity/Assets/Boat/Scripts/IslandMaker", "unity/Assets/Boat/Scripts/World", "core/UnityMath" };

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
        foreach (var s in Sources)
        {
            var dir = Path.Combine(root, s);
            if (Directory.Exists(dir)) files.AddRange(Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories));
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

    public static void Use()
    {
        lock (gate)
        {
            if (used) return;
            used = true;
            var root = Root();
            if (root == null) return;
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
