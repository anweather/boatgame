// A dark place's box of light written for bench.mjs (--dark), laid as the game lays it: the ship's inside (ShipMadeDark), or a home's room from the numbers of its plan (DarkRoom) and as its file gives it back; BENCH_SHIP_LIGHT names the file of the new ship's light that comes with the game; its doorways and its windows.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class DarkKept
{
    public static int Made(string folder, string[] asked)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var eye = Numbers(asked[1]);
        string file = Environment.GetEnvironmentVariable("BENCH_SHIP_LIGHT");
        var box = asked[0] == "ship" ? file != null ? ShipMadeDark.Read(File.ReadAllBytes(file)).box : ShipMadeDark.Laid(new ShipDress { sailsSet = false }) : AsKept(Room(asked.Skip(2).Select(Numbers).ToArray()));
        Colours(Path.Combine(folder, "dark-light.bin"), box.light);
        Colours(Path.Combine(folder, "dark-way.bin"), box.way);
        var seen = new Vector3(eye[0], eye[1], eye[2]);
        float sky = box.Holds(seen) ? box.At(seen).sky : 1f;
        Console.WriteLine(FormattableString.Invariant($"{{\"low\":[{box.low.x},{box.low.y},{box.low.z}],\"size\":[{box.size.x},{box.size.y},{box.size.z}],\"cells\":[{box.across},{box.up},{box.deep}],\"sky\":{sky:0.0000},\"opens\":{EyeOpens.Wanted(1f, sky, eye[3]):0.00},\"seconds\":{clock.Elapsed.TotalSeconds:0.00}}}"));
        return 0;
    }

    static DarkBox AsKept(DarkBox box)
    {
        var to = new MemoryStream();
        using var w = new BinaryWriter(to);
        DarkBoxKept.Put(w, box);
        return DarkBoxKept.Take(new BinaryReader(new MemoryStream(to.ToArray())));
    }

    static float[] Numbers(string said) => Array.ConvertAll(said.Split(','), v => float.Parse(v, CultureInfo.InvariantCulture));

    static DarkBox Room(float[][] n) => DarkRoom.Box(new Vector4(n[0][0], n[0][1], n[0][2], n[0][3]), new Vector4(n[1][0], n[1][1], n[1][2], n[1][3]), n.Skip(2).Select(o => new DarkOpening { at = new Vector3(o[0], 0f, o[1]), wide = o[2], low = o[3], high = o[4] }).ToArray());

    static void Colours(string file, Color32[] all)
    {
        using var f = new BinaryWriter(new BufferedStream(File.Create(file)));
        foreach (var c in all)
            foreach (byte b in new[] { c.r, c.g, c.b, c.a }) f.Write(b / 255f);
    }
}
