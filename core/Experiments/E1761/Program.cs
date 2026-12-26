// The ice cave (#1761): `e1761 tell <folder> [seed]` writes what the page is given and says what it measures; `e1761 sites [seed]` lists the crevasses of the wall that reach the sea and are deep and wide enough to light a cave beside them.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public static class E1761Program
{
    public static int Main(string[] args)
    {
        if (args[0] == "sites") Sites(args.Length > 1 ? int.Parse(args[1]) : 1);
        if (args[0] == "tell") Tell(args[1], args.Length > 2 ? int.Parse(args[2]) : 1);
        return 0;
    }

    static void Tell(string folder, int seed)
    {
        Directory.CreateDirectory(folder);
        var front = new IceFront(seed);
        var cave = new IceCave(front);
        var silt = new Silt(seed);
        var (at, ways, tris) = IceTold.Cut(cave, IceTold.Fine);
        var light = new CaveLight(cave, at, ways, tris, IceTold.Lights);
        Console.WriteLine($"lit: the thinnest ice {light.thinnest.Take(at.Count).Where((_, v) => IceTold.Inside(cave, at[v]) > 0.99f).Min():0.0} m; {light.water.Count} places on the water");
        for (float s = -4f; s < cave.Long; s += 10f)
        {
            var on = cave.On(s);
            int near = Enumerable.Range(0, light.water.Count).OrderBy(k => (light.water[k] - on).sqrMagnitude).First();
            var c = light.falls[0][at.Count + near];
            var walls = Enumerable.Range(0, at.Count).Where(v => (at[v] - new Vector3(on.x, 2.5f, on.y)).magnitude < 7f).ToArray();
            var t = walls.Aggregate(Vector3.zero, (a, v) => a + light.through[0][v]) / Mathf.Max(1, walls.Length);
            Console.WriteLine($"        {s,4:0} m in: {2f * cave.HalfAt(s):0.0} m wide, {cave.RoofAt(s):0.0} high; on the water {c.x:0.0000} {c.y:0.0000} {c.z:0.0000}; through the walls {t.x:0.0000} {t.y:0.0000} {t.z:0.0000}");
        }
        var (seen, faces) = IceTold.Cave(folder, cave, light, tris);
        Console.WriteLine($"the cave is cut: {cave.Long:0} m long, {faces} triangles that are seen, {seen} corners, {(seen * 68 + faces * 12) / 1e6:0.0} MB with three lights, {(seen * 52 + faces * 12) / 1e6:0.0} with one; {cave.Icicles().Count} icicles");
        var onwater = IceTold.OnWater(folder, cave, light, at.Count);
        IceTold.Off(folder, cave);
        var (corners, wallTris) = IceTold.Wall(folder, front);
        Console.WriteLine($"the game's wall, {2f * IceTold.WallFar / 1000f:0} km: {wallTris} triangles, {(corners * 40 + wallTris * 12) / 1e6:0.0} MB");
        File.WriteAllBytes(Path.Combine(folder, "silt.bin"), silt.Map());
        var (driftTris, solid, pieces) = IceTold.Drift(folder, front, silt);
        Console.WriteLine($"the game's drifting ice: {pieces} pieces, {driftTris} triangles");
        var boats = Told.Boats(folder);
        var line = Enumerable.Range(-20, 41).Select(k => silt.LineAhead(k * 20f)).ToArray();
        Console.WriteLine($"the milky line lies {-line[20].y:0} m off the mouth, {-line.Max(p => p.y):0} to {-line.Min(p => p.y):0} within 400 m aside");
        Told.Write(folder, new { boats, onwater, bright = IceTold.Bright, off = new { x = IceTold.OffCorner.x, z = IceTold.OffCorner.y, wide = IceTold.OffWide, tall = IceTold.OffLong, step = IceTold.OffStep }, silt = new { x = Silt.Corner.x, z = Silt.Corner.y, size = Silt.Wide * Silt.Step, wide = Silt.Wide, most = Silt.Most }, solid, drips = IceTold.Drips(cave), way = Enumerable.Range(-3, 23).Select(k => cave.On(k * 5f)).Select(p => new[] { p.x, p.y }), length = cave.Long, line = new[] { line[20].x, line[20].y }, crevasse = -IceFront.MouthAside });
    }

    static void Sites(int seed)
    {
        float from = World.West + 1000f;
        for (float x = from; x < from + 60000f; x += 1f)
        {
            var p = IceWall.PieceAt(seed, x);
            if (p.floor > 0f || p.recess < 85f || p.recess < IceWall.PieceAt(seed, x - 1f).recess || p.recess <= IceWall.PieceAt(seed, x + 1f).recess) continue;
            float half = 0f;
            while (IceWall.PieceAt(seed, x + half).recess > 0f) half += 0.5f;
            if (half > 8.5f) Console.WriteLine($"{x - World.West:0}: {p.recess:0} m deep, {2f * half:0} m wide, wall {IceWall.Height(seed, x):0} m high");
        }
    }
}
