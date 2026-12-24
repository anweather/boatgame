// The walls made beforehand, twelve a rock, as the game keeps them (#1660): StreamingAssets/Cliffs/<rock>.walls, packed. Read once a rock and shared.
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

public static class WallSets
{
    public const string FolderName = "Cliffs";
    public const string Columns = "columns";
    public const int Each = 12;

    public static WallCut CutOf(string rock) => rock == Columns ? WallCut.Columns : rock == RockKind.Granite.name ? WallCut.Shells : WallCut.Blocks;

    static readonly Dictionary<string, WallPiece[]> read = new();

    public static WallPiece[] Of(string folder, string rock)
    {
        string path = Path.Combine(folder, rock + ".walls");
        lock (read)
        {
            if (read.TryGetValue(path, out var known)) return known;
            using var file = File.OpenRead(Path.Combine(folder, (rock == Columns ? RockKind.Basalt.name : rock) + ".walls"));
            var set = Read(file);
            foreach (var p in set) p.cut = CutOf(rock);
            return read[path] = set;
        }
    }

    public static string PrintOf(string folder)
    {
        var print = RockKept.Print.New();
        var files = Directory.GetFiles(folder, "*.walls");
        System.Array.Sort(files, System.StringComparer.Ordinal);
        foreach (string file in files) print.Add(File.ReadAllBytes(file));
        return print.Said();
    }

    public static WallPiece[] Read(Stream packed)
    {
        using var open = new GZipStream(packed, CompressionMode.Decompress);
        using var all = new MemoryStream();
        open.CopyTo(all);
        all.Position = 0;
        using var r = new BinaryReader(all);
        var set = new WallPiece[r.ReadInt32()];
        for (int k = 0; k < set.Length; k++) set[k] = WallPiece.Read(r);
        return set;
    }

    public static void Write(Stream to, WallPiece[] set)
    {
        using var packed = new GZipStream(to, CompressionLevel.Optimal, true);
        using var w = new BinaryWriter(packed);
        w.Write(set.Length);
        foreach (var p in set) p.Write(w);
    }
}
