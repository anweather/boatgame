// The set of walls made beforehand (#1660), twelve a rock, made side by side and kept in a file a rock.
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

public static class Baking
{
    public const int Each = 12;

    public static WallPiece[] Set(string folder, string rock)
    {
        string path = Path.Combine(folder, rock + ".walls");
        if (File.Exists(path)) return Read(path);
        var kind = RockKind.Of(rock);
        var set = new WallPiece[Each];
        var clock = Stopwatch.StartNew();
        Parallel.For(0, Each, k =>
        {
            var one = Stopwatch.StartNew();
            set[k] = WallMaking.Made(kind, 100 + k, out int blocks, out float took);
            Console.WriteLine($"  {rock} {k}: {blocks} blocks, {took:0} m3 fell, {set[k].Cuts} cuts and {set[k].Leaves} leaves kept, {one.Elapsed.TotalSeconds:0.0} s");
        });
        Directory.CreateDirectory(folder);
        using (var w = new BinaryWriter(File.Create(path)))
        {
            w.Write(Each);
            foreach (var p in set) p.Write(w);
        }
        Console.WriteLine($"{rock}: {new FileInfo(path).Length / 1024} KB in {clock.Elapsed.TotalSeconds:0} s");
        return set;
    }

    static WallPiece[] Read(string path)
    {
        using var r = new BinaryReader(File.OpenRead(path));
        var set = new WallPiece[r.ReadInt32()];
        for (int k = 0; k < set.Length; k++) set[k] = WallPiece.Read(r);
        return set;
    }
}
