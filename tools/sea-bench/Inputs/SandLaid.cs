using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// Running sand (#1731) for the sea bench: the shelter's map round the eye from what stands on the beach (kept beside it by BeachLand), and for each frame of a film the game's own gusts, how far the wind has carried the sand (RunningSand.Carried) and the wind at the eye. Usage: seainputs sand <beach's folder> <out folder> <seed> <eye x> <eye z> <toward x> <toward z> <wind m/s> <gusts> <the clock> <frames> <frames a second>.
public static class SandLaid
{
    const string Kept = "stands.txt";

    static string F(float v) => v.ToString("R", CultureInfo.InvariantCulture);

    static string List(IEnumerable<float> v) => $"[{string.Join(", ", v.Select(F))}]";

    public static void Keep(string folder, List<SandShelter.Stands> stands) => File.WriteAllLines(Path.Combine(folder, Kept), stands.Select(s => $"{F(s.at.x)} {F(s.at.y)} {F(s.round)} {F(s.high)}"));

    public static int Frames(string[] args)
    {
        float N(int k) => float.Parse(args[k], CultureInfo.InvariantCulture);
        string into = args[2];
        Directory.CreateDirectory(into);
        var stands = File.ReadLines(Path.Combine(args[1], Kept)).Select(l => l.Split(' ').Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray()).Select(v => new SandShelter.Stands(new Vector2(v[0], v[1]), v[2], v[3])).ToList();
        var eye = new Vector2(N(4), N(5));
        float wind = N(8), gusts = N(9), rate = N(12);
        double from = double.Parse(args[10], CultureInfo.InvariantCulture);
        var shelter = new SandShelter();
        shelter.Lay(eye, new Vector2(N(6), N(7)), stands);
        var map = shelter.map.Select(b => b / 255f).ToArray();
        var bytes = new byte[map.Length * 4];
        System.Buffer.BlockCopy(map, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(into, "shelter.f32"), bytes);
        var g = new WindGusts();
        var frames = Enumerable.Range(0, (int)N(11)).Select(k =>
        {
            double now = from + k / (double)rate;
            g.Set((int)N(3), now);
            var c = RunningSand.Carried(now);
            return $"  {{ \"_SeaGust\": {List(g.waves.SelectMany(w => new[] { w.x, w.y, w.z, w.w }))}, \"_SeaGusts\": [{F(WindGusts.Capped(gusts))}], \"_SandCarried\": {List(new[] { c.x, c.y, c.z, c.w })}, \"wind\": [{F(wind * g.At(new Vector3(eye.x, 0f, eye.y), gusts))}] }}";
        }).ToArray();
        File.WriteAllText(Path.Combine(into, "frames.json"), $"{{ \"side\": {SandShelter.Texels}, \"rect\": {List(new[] { shelter.Rect.x, shelter.Rect.y, shelter.Rect.z, shelter.Rect.w })}, \"frames\": [\n{string.Join(",\n", frames)}\n] }}\n");
        return 0;
    }
}
