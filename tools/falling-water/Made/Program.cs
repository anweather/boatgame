// The falls of the page falling-water (620) as the game itself makes them: fallmade <folder> [old] writes each fall's corners (15 numbers: place, run, more, way) and triangles, what they measure, and the picture they are torn by.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    static readonly (string name, float half, float high, int seed)[] Falls = { ("wide", 8f, 13f, 7), ("tall", 1.1f, 5.2f, 11), ("thin", 0.45f, 2f, 5) };

    const float Across = 12f;

    static byte[] Bytes<T>(T[] of) where T : struct
    {
        var bytes = new byte[of.Length * 4];
        Buffer.BlockCopy(of, 0, bytes, 0, bytes.Length);
        return bytes;
    }

    public static void Main(string[] args)
    {
        Directory.CreateDirectory(args[0]);
        IslandWorld.Current.TornFalls = !args.Contains("old");
        var told = new List<string>();
        foreach (var (name, half, high, seed) in Falls)
        {
            var fall = new RiverFall { lip = 12, at = Vector2.zero, way = new Vector2(0f, 1f), top = high, foot = 0f, half = half };
            var land = new RiverLand(seed, _ => 0f, new List<RiverCourse>(), new List<RiverStill>());
            var p = new RiverWater(land, new List<RiverLies>()).Falling(fall);
            var v = Enumerable.Range(0, p.at.Count).SelectMany(k => new[] { p.at[k].x, p.at[k].y, p.at[k].z, p.run[k].x, p.run[k].y, p.run[k].z, p.run[k].w, p.more[k].x, p.more[k].y, p.more[k].z, p.more[k].w, p.way[k].x, p.way[k].y, p.way[k].z, p.way[k].w }).ToArray();
            File.WriteAllBytes(Path.Combine(args[0], name + ".bin"), Bytes(v));
            File.WriteAllBytes(Path.Combine(args[0], name + "-tris.bin"), Bytes(p.tris.ToArray()));
            var middle = TornFall.PoolUnder(fall, seed, Vector2.zero);
            var lands = Enumerable.Range(0, 65).Select(k => (-TornFall.PoolUnder(fall, seed, new Vector2(-Across * (k / 32f - 1f), 0f)).x).ToString("0.000", CultureInfo.InvariantCulture));
            told.Add(string.Format(CultureInfo.InvariantCulture, "\"{0}\":{{\"half\":{1},\"high\":{2},\"corners\":{3},\"tris\":{4},\"across\":{5},\"from\":{6},\"lands\":[{7}]}}", name, half, high, p.at.Count, p.tris.Count, Across, middle.y, string.Join(",", lands)));
        }
        var from = System.Diagnostics.Stopwatch.StartNew();
        File.WriteAllBytes(Path.Combine(args[0], "torn.rgba"), TornPicture.Made());
        File.WriteAllText(Path.Combine(args[0], "falls.json"), "{" + string.Join(",", told) + "}");
        Console.WriteLine($"{string.Join(" ", told)}; the picture in {from.ElapsedMilliseconds} ms");
    }
}
