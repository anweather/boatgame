// A town laid light once for a whole list of pictures: laying one takes a minute, a picture seconds. `kitmeshes <folder> thin:<key> eye=x,up,z ...` writes what each eye is drawn; a scene asked for with BENCH_THIN naming that folder reads its own.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class ThinKept
{
    static string FileOf(string folder, string key, Vector3 eye) => Path.Combine(folder, $"{key}-{string.Join("_", new[] { eye.x, eye.y, eye.z }.Select(n => n.ToString("0.00", CultureInfo.InvariantCulture)))}.thin");

    static readonly string from = Environment.GetEnvironmentVariable("BENCH_THIN");

    public static KitMesh Read(string key, Vector3 eye)
    {
        if (string.IsNullOrEmpty(from) || !File.Exists(FileOf(from, key, eye))) return null;
        using var file = new BinaryReader(File.OpenRead(FileOf(from, key, eye)));
        var all = new KitMesh();
        Console.WriteLine(file.ReadString());
        for (int n = file.ReadInt32(); n > 0; n--)
        {
            var k = all.Of(file.ReadString());
            Vector3 V() => new(file.ReadSingle(), file.ReadSingle(), file.ReadSingle());
            for (int i = file.ReadInt32(); i > 0; i--)
            {
                k.vertices.Add(V());
                k.normals.Add(V());
            }
            for (int i = 0, uvs = file.ReadInt32(); i < uvs; i++) k.uvs.Add(new Vector2(file.ReadSingle(), file.ReadSingle()));
            for (int i = file.ReadInt32(); i > 0; i--) k.triangles.Add(file.ReadInt32());
        }
        return all;
    }

    static void Write(string path, string said, KitMesh all)
    {
        using var file = new BinaryWriter(File.Create(path));
        file.Write(said);
        file.Write(all.skins.Count);
        foreach (var k in all.skins)
        {
            file.Write(k.look);
            file.Write(k.vertices.Count);
            for (int i = 0; i < k.vertices.Count; i++)
                foreach (var v in new[] { k.vertices[i], k.normals[i] })
                    for (int c = 0; c < 3; c++) file.Write(v[c]);
            file.Write(k.uvs.Count);
            foreach (var u in k.uvs)
            {
                file.Write(u.x);
                file.Write(u.y);
            }
            file.Write(k.triangles.Count);
            foreach (int t in k.triangles) file.Write(t);
        }
    }

    public static string Said(TownLight town, Vector3 eye, Vector3 at)
    {
        var sight = town.InSight(eye, at - eye);
        return $"thin: {sight.triangles} triangles in sight, {sight.around} all round, {sight.draws} draws, its lines drawn in to {town.DrawnIn(eye):0.00}";
    }

    public static int Made(string folder, string key, List<(Vector3 eye, Vector3 at)> looks, MadePlace place)
    {
        Directory.CreateDirectory(folder);
        var plan = place.Plan;
        var ground = TestGrounds.Use(key);
        var town = new TownLight(plan, ground.Height);
        Vector3 Stood(Vector3 p) => new(p.x, Scene.FloorOf(plan, ground, p.x, p.z) + p.y, p.z);
        foreach (var (eye, at) in looks) Write(FileOf(folder, key, eye), Said(town, Stood(eye), Stood(at)), town.Seen(Stood(eye)));
        return 0;
    }
}
