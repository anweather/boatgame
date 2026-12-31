// A chunk of broken cliff with worn edges (711) as bench.mjs reads it, and the edges of every chunk a laid island keeps worked out anew without laying it again (`ashorelaid.dll rewear <laid folder>`, seconds in place of minutes).
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class WornBin
{
    const string Last = "w-upto.txt";

    public static void Written(string path, CliffPacked rock)
    {
        var v = new List<float>(rock.worn.Length * 27);
        foreach (var k in rock.worn)
        {
            v.AddRange(new[] { k.at.x, k.at.y, k.at.z, k.look.r / 255f, k.look.g / 255f, k.look.b / 255f, k.look.a / 255f, k.way.r / 255f, k.way.g / 255f, k.way.b / 255f, k.way.a / 255f });
            foreach (var p in new[] { k.first.Seen, k.second.Seen, k.third.Seen, k.fourth.Seen }) v.AddRange(new[] { p.x, p.y, p.z, p.w });
        }
        Bytes.Write(path + ".bin", v);
        Bytes.Write(path + "-tris.bin", Array.ConvertAll(rock.tris, t => (int)t));
    }

    public static void Again(string folder)
    {
        var all = Directory.GetFiles(folder, "*" + Last);
        LowWork.For(0, all.Length, n =>
        {
            string path = all[n][..^Last.Length];
            float[] plain = Read<float>(path + ".bin");
            var corners = new CliffPiece.Corner[plain.Length / 11];
            Color32 Four(int k) => new((byte)MathF.Round(plain[k] * 255f), (byte)MathF.Round(plain[k + 1] * 255f), (byte)MathF.Round(plain[k + 2] * 255f), (byte)MathF.Round(plain[k + 3] * 255f));
            for (int k = 0; k < corners.Length; k++) corners[k] = new CliffPiece.Corner { at = new Vector3(plain[11 * k], plain[11 * k + 1], plain[11 * k + 2]), look = Four(11 * k + 3), way = Four(11 * k + 7) };
            Written(path + "w", CliffPacked.Worn(new CliffPiece.Part { corners = corners, tris = Read<int>(path + "-tris.bin"), curtain = int.Parse(File.ReadAllText(all[n])) }));
        });
        Console.WriteLine($"{all.Length} chunks' edges anew");
    }

    static T[] Read<T>(string path) where T : struct
    {
        var bytes = File.ReadAllBytes(path);
        var all = new T[bytes.Length / 4];
        Buffer.BlockCopy(bytes, 0, all, 0, bytes.Length);
        return all;
    }
}
