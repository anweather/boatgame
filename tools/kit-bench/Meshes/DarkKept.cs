// A dark place's box of light written for bench.mjs (--dark), laid as the game lays it: the ship's inside (ShipMadeDark), or a home's room from the numbers of its plan (DarkRoom), its doorways and its windows; how far it is day; and how far the eye has opened at each step of a walk (EyeOpens), told where it stood.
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
        var box = asked[0] == "ship" ? ShipMadeDark.Laid(new ShipDress { sailsSet = false }) : Room(asked.Skip(3).Select(Numbers).ToArray());
        float day = eye[4];
        box.Sum(null, day);
        Colours(Path.Combine(folder, "dark-light.bin"), box.light);
        Colours(Path.Combine(folder, "dark-way.bin"), box.way);
        var seen = new Vector3(eye[0], eye[1], eye[2]);
        Console.WriteLine(FormattableString.Invariant($"{{\"low\":[{box.low.x},{box.low.y},{box.low.z}],\"size\":[{box.size.x},{box.size.y},{box.size.z}],\"cells\":[{box.across},{box.up},{box.deep}],\"sky\":{Sky(box, seen):0.0000},\"opens\":{Wanted(box, seen, eye[3], day):0.00},\"warm\":[{box.Warm.x:0.000},{box.Warm.y:0.000},{box.Warm.z:0.000},{box.ByTheDoor:0.00}],\"walked\":[{string.Join(",", Walked(box, asked[2], eye[3], day).Select(g => g.ToString("0.000", CultureInfo.InvariantCulture)))}],\"seconds\":{clock.Elapsed.TotalSeconds:0.00}}}"));
        return 0;
    }

    static float Sky(DarkBox box, Vector3 at) => box.Holds(at) ? box.At(at).sky : 1f;

    static float Wanted(DarkBox box, Vector3 at, float lamps, float day) => EyeOpens.Wanted(1f, Sky(box, at), lamps, box.Lived(at) ? day : 0f);

    static float[] Walked(DarkBox box, string steps, float lamps, float day)
    {
        var at = steps == "-" ? Array.Empty<Vector3>() : steps.Split(';').Select(Numbers).Select(p => new Vector3(p[0], p[1], p[2])).ToArray();
        var eye = new EyeOpens();
        if (at.Length > 0) eye.Settle(Wanted(box, at[0], lamps, day));
        return Array.ConvertAll(at, p =>
        {
            for (int k = 0; k < 5; k++) eye.Step(Wanted(box, p, lamps, day), 1f / 60f, box.Lived(p) ? day : 0f, day);
            return eye.Gain;
        });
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
