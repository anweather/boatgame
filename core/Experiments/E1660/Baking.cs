// The set of walls made beforehand (#1660), twelve a rock, made side by side and kept in a file a rock.
using System;
using System.IO;
using System.Threading.Tasks;

public static class Baking
{
    public const int Each = 12;

    public static WallPiece[] Set(string folder, string rock)
    {
        string path = Path.Combine(folder, rock + ".walls");
        if (rock == WallSets.Columns || File.Exists(path)) return WallSets.Of(folder, rock);
        var kind = RockKind.Of(rock);
        var set = new WallPiece[Each];
        Parallel.For(0, Each, k =>
        {
            set[k] = WallMaking.Made(kind, 100 + k, out int blocks, out float took);
            Console.WriteLine($"  {rock} {k}: {blocks} blocks, {took:0} m3 fell, {set[k].Cuts} cuts and {set[k].Leaves} leaves kept");
        });
        Directory.CreateDirectory(folder);
        using (var file = File.Create(path)) WallSets.Write(file, set);
        Console.WriteLine($"{rock}: {new FileInfo(path).Length / 1024} KB");
        return WallSets.Of(folder, rock);
    }
}
