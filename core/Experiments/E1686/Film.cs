// One of the pictures' moments (#1686): #1685's drawn beach with planks and coconuts let go along the whole of it, evenly, half a minute before, each carried by the surf and by the stream to where it is now and riding the water there; and, for a swimmer, the eye put where swimming straight back has brought them. It adds to what BeachDrawn wrote for the sea bench.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

public static class Film
{
    const float Apart = 11f, Reach = 88f, LetGo = 30f, SwimsFor = 12f;
    static readonly Color Pale = new(0.62f, 0.47f, 0.28f), Husk = new(0.2f, 0.12f, 0.06f);

    public static void Write(string folder, RipBeach beach, string eye, float wind, bool runs, double first, double now, float face)
    {
        var waves = new SeaThere(wind);
        var flow = new RipFlow(beach, waves, runs);
        bool swims = eye == "swimmer";
        new BeachDrawn(beach, swims ? "raft" : eye, waves.high, false, face).Write(folder);
        var corners = new List<float>();
        var faces = new List<uint>();
        uint before = (uint)(new FileInfo(Path.Combine(folder, "land-vertices.bin")).Length / 32);
        int n = 0;
        for (float along = -Reach; along <= Reach; along += Apart, n++)
        {
            float out0 = 0.25f + 0.6f * Shaping.Unit(n, 3, 1686), turn = 6.283f * Shaping.Unit(n, 5, 1686);
            var at = Carried(flow, new Vector2(along, beach.Edge(along) - out0 * flow.surfWide), first - LetGo, now, Vector2.zero, 1f);
            if (flow.Depth(at) < 0.15f) continue;
            var world = RipBeach.World(at.x, at.y);
            var middle = new Vector3(world.x + BeachDrawn.Centre.x, waves.Height(flow, at, now) + 0.04f, world.y + BeachDrawn.Centre.y);
            bool plank = n % 2 == 0;
            Box(middle, plank ? new Vector3(1.3f, 0.07f, 0.17f) : new Vector3(0.14f, 0.13f, 0.13f), turn, plank ? Pale : Husk, before, corners, faces);
        }
        Append(folder, "land-vertices.bin", corners.ToArray());
        Append(folder, "land-triangles.bin", faces.ToArray());
        string file = Path.Combine(folder, "land.json"), json = File.ReadAllText(file);
        int triangles = int.Parse(Regex.Match(json, "\"triangles\": (\\d+)").Groups[1].Value);
        json = json.Replace($"\"triangles\": {triangles}", $"\"triangles\": {triangles + faces.Count}");
        if (swims)
        {
            var from = new Vector2(beach.at, beach.Edge(beach.at) - flow.surfWide);
            var at = Carried(flow, from, first - SwimsFor, now, Vector2.up * Tracks.Swims, Tracks.SwayCarries);
            var world = RipBeach.World(at.x, at.y);
            json = Said(json, "x", BeachDrawn.Centre.x + world.x);
            json = Said(json, "z", BeachDrawn.Centre.y + world.y);
            json = Said(json, "eye", waves.Height(flow, at, now) + 0.45f);
            Console.WriteLine($"{flow.Off(at):0.0} m off, {at.x - beach.at:0.0} m along");
        }
        File.WriteAllText(file, json);
    }

    static string Said(string json, string name, float v) => Regex.Replace(json, $"\"{name}\": [-0-9.E+]+", $"\"{name}\": {v.ToString("R", CultureInfo.InvariantCulture)}");

    static Vector2 Carried(RipFlow flow, Vector2 at, double from, double to, Vector2 own, float sway)
    {
        const double step = 0.1;
        for (double t = from; t < to - 1e-6; t += step) at += (own + flow.Steady(at, 100.0) + flow.Sway(at, t) * sway) * (float)step;
        return at;
    }

    static void Append(string folder, string file, Array data)
    {
        var bytes = new byte[data.Length * 4];
        Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);
        using var end = new FileStream(Path.Combine(folder, file), FileMode.Append);
        end.Write(bytes, 0, bytes.Length);
    }

    static float Packed(Color c)
    {
        static int Byte(float v) => Mathf.RoundToInt(Mathf.Sqrt(Mathf.Clamp01(v)) * 255f);
        return Byte(c.r) * 65536 + Byte(c.g) * 256 + Byte(c.b);
    }

    static void Box(Vector3 middle, Vector3 half, float turn, Color colour, uint before, List<float> corners, List<uint> faces)
    {
        float c = Mathf.Cos(turn), s = Mathf.Sin(turn);
        Vector3 Turned(Vector3 v) => new(v.x * c + v.z * s, v.y, v.z * c - v.x * s);
        for (int a = 0; a < 3; a++)
            foreach (float way in new[] { -1f, 1f })
            {
                Vector3 N = Vector3.zero, U = Vector3.zero, V = Vector3.zero;
                N[a] = way;
                U[(a + 1) % 3] = half[(a + 1) % 3];
                V[(a + 2) % 3] = half[(a + 2) % 3];
                uint first = before + (uint)(corners.Count / 8);
                foreach (var (i, j) in new[] { (-1f, -1f), (1f, -1f), (1f, 1f), (-1f, 1f) })
                {
                    var p = middle + Turned(N * half[a] + U * i + V * j);
                    var normal = Turned(N);
                    corners.AddRange(new[] { p.x, p.y, p.z, normal.x, normal.y, normal.z, Packed(colour), LandDrawn.Plain });
                }
                faces.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }
    }
}
