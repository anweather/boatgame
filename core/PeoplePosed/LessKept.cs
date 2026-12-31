// The villages' and the castle's people made lighter, into the one file the game reads (#566, LighterFolk): each far figure of People/Crowd and Resources/CastleFolk/Far as one of CityWardrobe.Less triangles and one of a few, and how far the soles of its whole figure reach under the ground.
using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using UnityEngine;

public static class LessKept
{
    const float LeastSunk = 0.006f;

    public static int Write()
    {
        string assets = Path.Combine(CityFolkPosed.Root, "unity", "Assets"), people = Path.Combine(assets, "Boat", "People"), castle = Path.Combine(assets, "Resources", "CastleFolk");
        var from = new[] { (far: Path.Combine(people, "Crowd"), whole: Path.Combine(people, "Whole"), bodies: Path.Combine(people, "bodies.txt")), (far: Path.Combine(castle, "Far"), whole: Path.Combine(castle, "Near"), bodies: Path.Combine(castle, "bodies.txt")) };
        var all = from.SelectMany(f => Directory.GetFiles(f.far, "*.bytes").OrderBy(p => p, StringComparer.Ordinal).Select(p => (path: p, f.whole, f.bodies))).ToArray();
        var made = new (string name, float sole, byte[] less, byte[] afar)[all.Length];
        LowWork.For(0, all.Length, i =>
        {
            string name = Path.GetFileNameWithoutExtension(all[i].path);
            var shape = new PersonShape(name, File.ReadAllBytes(all[i].path));
            float sunk = -new PersonShape(name, File.ReadAllBytes(Path.Combine(all[i].whole, name + ".bytes"))).points.Min(p => p.y);
            made[i] = (name, sunk > LeastSunk ? sunk : 0f, PersonLess.Of(shape, CityWardrobe.Less).Bytes(), PersonLess.Afar(shape, PersonFrame.Read(File.ReadAllText(all[i].bodies))[name], false).Bytes());
        });
        string to = Path.Combine(assets, "Resources", LighterFolk.File + ".bytes");
        Directory.CreateDirectory(Path.GetDirectoryName(to));
        using (var small = new DeflateStream(File.Create(to), CompressionLevel.SmallestSize))
        using (var w = new BinaryWriter(small, Encoding.UTF8))
        {
            w.Write(made.Length);
            foreach (var (name, sole, less, afar) in made)
            {
                w.Write(name);
                w.Write(sole);
                foreach (var b in new[] { less, afar })
                {
                    w.Write(b.Length);
                    w.Write(b);
                }
            }
        }
        var kept = new LighterFolk(File.ReadAllBytes(to));
        foreach (var m in made) Console.WriteLine($"{m.name}: {kept.Of(m.name)?.less.Triangles} and {kept.Of(m.name)?.afar.Triangles} triangles, soles {100f * m.sole:0.0} cm under");
        Console.WriteLine($"{made.Length} figures, {new FileInfo(to).Length / 1024} KB");
        return 0;
    }
}
