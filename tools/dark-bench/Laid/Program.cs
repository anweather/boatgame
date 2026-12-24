// The hollow's light laid by the game's own sums (World/LaidLight) into its rock and its town, told in seconds and bytes, and written for bench.mjs to draw: the rock's and the town's corners with their sixteen bytes, and the box for what moves. Usage: darklaid <folder> [--fine] [--rays 48].
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    static readonly float[] Minutes = { -17f, -17f / 3f, 17f / 3f, 17f };

    public static void Main(string[] args)
    {
        string folder = args[0];
        Directory.CreateDirectory(folder);
        bool fine = args.Contains("--fine");
        int rays = Array.IndexOf(args, "--rays") is var r && r > 0 ? int.Parse(args[r + 1]) : 48;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        void Said(string what) => Console.WriteLine($"{clock.Elapsed.TotalSeconds,6:0.0} s  {what}");
        var solid = new HollowSolid();
        HollowTown.solid = solid;
        float k = fine ? 1.25f : 2.2f;
        var skin = HollowSkin.Made(solid, HollowSkin.Lines(-164f, 194f, x => k * (x < -112f ? 1.1f : x < 92f ? 0.62f : 1.05f)), HollowSkin.Lines(-10f, 151f, y => k * (y < -1.2f ? 1.1f : y < 23f ? 0.5f : Mathf.Min(1.7f, 0.5f + (y - 23f) * 0.12f))), HollowSkin.Lines(-196f, 124f, z => k * (z < -66f ? 1.1f : z < 104f ? 0.62f : 1.05f)));
        var s = new HollowShapes();
        HollowTown.Lay(s);
        var m = s.to;
        int rock = m.at.Count, town = m.tris.Count;
        var ways = new Vector3[skin.at.Count];
        LowWork.For(0, ways.Length, i => ways[i] = solid.Out(skin.at[i]));
        for (int i = 0; i < ways.Length; i++) m.Corner(skin.at[i], ways[i], Vector3.up, HollowLook.Of("rock"), 128);
        foreach (int t in skin.tris) m.tris.Add(rock + t);
        for (int i = 0; i < m.way.Count; i++)
            if (float.IsNaN(m.way[i].x) || m.way[i].sqrMagnitude < 0.01f) m.way[i] = Vector3.up;
        Said($"shapes: {m.tris.Count / 3} triangles, {m.at.Count} corners, {s.lamps.Count} lamps");
        var stops = new List<int>();
        for (int t = 0; t < m.tris.Count; t += 3)
            if (HollowLook.All[m.look[m.tris[t]]].kind is not (HollowKind.Glow or HollowKind.Water)) stops.AddRange(new[] { m.tris[t], m.tris[t + 1], m.tris[t + 2] });
        var place = new LaidPlace
        {
            at = m.at.ToArray(), way = m.way.ToArray(), tris = stops.ToArray(), rays = rays, evened = 2,
            white = m.look.Select(l => new Vector3(HollowLook.All[l].r, HollowLook.All[l].g, HollowLook.All[l].b)).ToArray(),
            lamps = s.lamps.Select(l => new LaidLamp { at = l.at, colour = new Vector3(l.r, l.g, l.b) * l.strength, clear = l.size * 1.75f + 0.03f, group = Group(l) }).ToArray(),
            holes = new[] { new LaidHole { at = HollowSun.Mouth + Vector3.down * 2f, across = Vector3.right * 5.3f, along = Vector3.forward * 5.3f } },
            beam = new SunBeam(HollowSun.Mouth, HollowSun.MouthRadius, Minutes.Select(t => HollowSun.Toward(t)).ToArray()),
        };
        var before = clock.Elapsed.TotalSeconds;
        var laid = new LaidLight(place);
        Said("the lamps, the hole and the beam laid on every corner, with one bounce");
        var all = laid.OfSolid();
        Said($"the second bounce: the corners' light took {clock.Elapsed.TotalSeconds - before:0.0} s on {LowWork.Threads.Count} threads");
        var box = new DarkBox(new Vector3(-130f, -1f, -110f), new Vector3(110f, 41f, 110f), 3f, 400000, laid, p => solid.Rock(p) > 0f);
        Said($"the box: {box.across} x {box.up} x {box.deep} cells");
        var corners = LaidCorner.Of(all);
        Said($"bytes: corners {corners.Length * (long)LaidCorner.Bytes / 1e6:0.0} MB, box {box.Count * (long)DarkBox.BytesACell / 1e6:0.0} MB");
        float whole = 0f, lost = 0f;
        foreach (var l in all) (whole, lost) = (whole + LaidLight.Bright(l.Lamps), lost + LaidLight.Bright(l.second));
        Said($"of all lamplight {100f * lost / whole:0.0}% lies in the second group");
        using (var f = new BinaryWriter(new BufferedStream(File.Create(Path.Combine(folder, "corners.bin")))))
            for (int i = 0; i < corners.Length; i++) Corner(f, m, i, i >= rock, corners[i]);
        using (var f = new BinaryWriter(new BufferedStream(File.Create(Path.Combine(folder, "tris.bin")))))
        {
            for (int t = town; t < m.tris.Count; t++) f.Write((uint)m.tris[t]);
            for (int t = 0; t < town; t++) f.Write((uint)m.tris[t]);
        }
        Colours(Path.Combine(folder, "box-light.bin"), box.light);
        Colours(Path.Combine(folder, "box-way.bin"), box.way);
        Colours(Path.Combine(folder, "box-thrown.bin"), box.thrown);
        static string V(Vector3 v) => FormattableString.Invariant($"[{v.x},{v.y},{v.z}]");
        File.WriteAllText(Path.Combine(folder, "hollow.json"), $"{{\"rock\":{m.tris.Count - town},\"town\":{town},\"box\":{{\"low\":{V(box.low)},\"size\":{V(box.size)},\"cells\":[{box.across},{box.up},{box.deep}]}},\"mouth\":{V(HollowSun.Mouth)},\"radius\":{HollowSun.MouthRadius},\"ways\":[{string.Join(",", place.beam.ways.Select(V))}],\"ledge\":{V(HollowPlan.Ledge)},\"looks\":{V(HollowPlan.LedgeLooks)},\"spot\":{V(HollowSun.Spot(-3f, 3f))},\"toSun\":{V(HollowSun.Toward(-3f))},\"weights\":{W(place.beam.Weights(HollowSun.Toward(-3f)))}}}");
        static string W(Vector4 v) => FormattableString.Invariant($"[{v.x},{v.y},{v.z},{v.w}]");
        Said("written");
    }

    static int Group(HollowLamp l) => l.inside ? 1 : 2 + Mathf.Clamp(Mathf.FloorToInt((l.at.x + 130f) / 40f), 0, 6) + 7 * Mathf.Clamp(Mathf.FloorToInt((l.at.z + 110f) / 40f), 0, 5);

    static void Corner(BinaryWriter f, HollowMesh m, int i, bool rock, LaidCorner laid)
    {
        Vector3 at = m.at[i], n = m.way[i];
        var look = HollowLook.All[m.look[i]];
        foreach (float v in new[] { at.x, at.y, at.z }) f.Write(v);
        if (rock) foreach (float v in new[] { 0.3f, m.tint[i] / 255f, 0f, 0.8f }) f.Write(v);
        else foreach (float v in new[] { look.r, look.g, look.b, look.glows }) f.Write(v);
        foreach (float v in new[] { n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f }) f.Write(v);
        foreach (var c in new[] { laid.first, laid.second, laid.way, laid.thrown })
            foreach (byte b in new[] { c.r, c.g, c.b, c.a }) f.Write(b / 255f);
    }

    static void Colours(string file, Color32[] all)
    {
        using var f = new BinaryWriter(new BufferedStream(File.Create(file)));
        foreach (var c in all)
            foreach (byte b in new[] { c.r, c.g, c.b, c.a }) f.Write(b / 255f);
    }
}
