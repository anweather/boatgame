// The shades by lamplight in the kit bench's pictures (#1739): what the game's own ShadeShapes finds in the triangles a picture is drawn from, laid by the game's own LampShades for the picture's eye and its lamps, written as the numbers LampShade.hlsl reads.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using UnityEngine;

public static class ShadesLaid
{
    const int Floats = 8;
    static readonly Dictionary<int, List<ShadeShape>> bodies = new();

    public static void Body(int frame, Vector3 hips, Vector3 head, Vector3 kneeLeft, Vector3 footLeft, Vector3 kneeRight, Vector3 footRight, float share)
    {
        if (!bodies.TryGetValue(frame, out var into)) bodies[frame] = into = new();
        BodyShade.Of(hips, head, kneeLeft, footLeft, kneeRight, footRight, share, into);
    }

    public static void Said(string folder) => File.WriteAllText(Path.Combine(folder, "bodies.json"), JsonSerializer.Serialize(bodies.ToDictionary(b => b.Key.ToString(), b => b.Value.Select(s => new[] { s.a.x, s.a.y, s.a.z, s.a.w, s.b.x, s.b.y, s.b.z }).ToArray())));

    static void Bodies(string folder, int frame, List<ShadeShape> into)
    {
        string file = Path.Combine(folder, "bodies.json");
        if (!File.Exists(file) || !JsonDocument.Parse(File.ReadAllText(file)).RootElement.TryGetProperty(frame.ToString(), out var all)) return;
        foreach (var b in all.EnumerateArray().Select(b => b.EnumerateArray().Select(v => v.GetSingle()).ToArray()))
            into.Add(new ShadeShape { a = new Vector4(b[0], b[1], b[2], b[3]), b = new Vector4(b[4], b[5], b[6], 0f) });
    }

    public static int Made(string folder, string specFile)
    {
        var began = DateTime.Now;
        var spec = JsonDocument.Parse(File.ReadAllText(specFile)).RootElement;
        float[] F(JsonElement e) => e.EnumerateArray().Select(v => v.GetSingle()).ToArray();
        var lamps = spec.GetProperty("lamps").EnumerateArray().Select(F).Select(l => new LampShades.Lamp(new Vector3(l[0], l[1], l[2]), l[3], l.Length > 4 ? l[4] : 1f, l.Length > 5 ? l[5] : LampShades.LampStirs)).ToList();
        var eye = F(spec.GetProperty("eye"));
        var raw = MemoryMarshal.Cast<byte, float>(File.ReadAllBytes(Path.Combine(folder, spec.GetProperty("vertices").GetString()))).ToArray();
        var corners = MemoryMarshal.Cast<byte, int>(File.ReadAllBytes(Path.Combine(folder, spec.GetProperty("triangles").GetString()))).ToArray();
        var at = new Vector3[raw.Length / Floats];
        for (int i = 0; i < at.Length; i++) at[i] = new Vector3(raw[i * Floats], raw[i * Floats + 1], raw[i * Floats + 2]);
        var skins = spec.GetProperty("skins").EnumerateArray().Select(F).Select(s => ((IReadOnlyList<Vector3>)at, (IReadOnlyList<int>)new ArraySegment<int>(corners, (int)s[0], (int)s[1]))).ToList();
        var shapes = ShadeShapes.Of(skins, lamps.ConvertAll(l => l.at));
        LampShades.Stands("the picture", shapes.ToArray(), () => (Vector3.zero, Quaternion.identity));
        int frame = 0;
        var people = new List<ShadeShape>();
        LampShades.Moves("the people", into => into.AddRange(people));
        var drawn = new LampShades.Drawn();
        float[] A(Vector4[] all) => all.SelectMany(v => new[] { v.x, v.y, v.z, v.w }).ToArray();
        var said = new List<object>();
        foreach (float seconds in spec.GetProperty("seconds").EnumerateArray().Select(v => v.GetSingle()))
        {
            people.Clear();
            Bodies(folder, frame, people);
            var took = System.Diagnostics.Stopwatch.StartNew();
            int times = frame > 0 ? 50 : 1;
            for (int k = 0; k < times; k++) LampShades.Lay(lamps, new Vector3(eye[0], eye[1], eye[2]), seconds, drawn);
            if (frame > 0) Console.WriteLine($"  laid in {took.Elapsed.TotalMilliseconds / times:0.00} ms");
            said.Add(new { _ShadeLampAt = A(drawn.at), _ShadeLampOf = A(drawn.of), _ShadeShapeA = A(drawn.a), _ShadeShapeB = A(drawn.b), _ShadeShapeC = A(drawn.c), _ShadeWays = A(drawn.ways), _ShadeLampBright = drawn.bright });
            frame++;
        }
        File.WriteAllText(Path.Combine(folder, "shades.json"), JsonSerializer.Serialize(said));
        if (Environment.GetEnvironmentVariable("BENCH_SHADES_SAID") == "1")
            for (int n = 0; n < drawn.lamps; n++)
            {
                Console.WriteLine($"  lamp {drawn.at[n].x:0.00} {drawn.at[n].y:0.00} {drawn.at[n].z:0.00}");
                for (int k = 0; k < LampShade.Shapes && drawn.a[n * LampShade.Shapes + k].w > 0f; k++)
                {
                    var s = new ShadeShape { a = drawn.a[n * LampShade.Shapes + k], b = drawn.b[n * LampShade.Shapes + k], c = drawn.c[n * LampShade.Shapes + k] };
                    Console.WriteLine($"    {(s.Box ? "box " : "limb")} {s.Middle.x:0.00} {s.Middle.y:0.00} {s.Middle.z:0.00} half {s.a.w:0.00} {s.b.w:0.00} {s.c.w:0.00} round {s.Round:0.00}, {(s.Middle - new Vector3(drawn.at[n].x, drawn.at[n].y, drawn.at[n].z)).magnitude:0.0} m");
                }
            }
        if (Environment.GetEnvironmentVariable("BENCH_SHADES_NEAR") is { Length: > 0 } near)
            foreach (var s in shapes.Where(s => (s.Middle - new Vector3(near.Split(',').Select(float.Parse).ToArray() is var n ? n[0] : 0f, n[1], n[2])).magnitude < n[3]))
                Console.WriteLine($"  near: {(s.Box ? "box " : "limb")} {s.Middle.x:0.00} {s.Middle.y:0.00} {s.Middle.z:0.00} half {s.a.w:0.00} {s.b.w:0.00} {s.c.w:0.00} round {s.Round:0.00}");
        Console.WriteLine($"shades: {shapes.Count} shapes near {lamps.Count} lamps, {drawn.lamps} lamps drawn with {drawn.shapes} shapes, {(DateTime.Now - began).TotalSeconds:0.0} s");
        return 0;
    }
}
