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

    public static int Made(string folder, string specFile)
    {
        var began = DateTime.Now;
        var spec = JsonDocument.Parse(File.ReadAllText(specFile)).RootElement;
        float[] F(JsonElement e) => e.EnumerateArray().Select(v => v.GetSingle()).ToArray();
        var lamps = spec.GetProperty("lamps").EnumerateArray().Select(F).Select(l => new LampShades.Lamp(new Vector3(l[0], l[1], l[2]), l[3], l.Length > 4 ? l[4] : 1f)).ToList();
        var eye = F(spec.GetProperty("eye"));
        var raw = MemoryMarshal.Cast<byte, float>(File.ReadAllBytes(Path.Combine(folder, spec.GetProperty("vertices").GetString()))).ToArray();
        var corners = MemoryMarshal.Cast<byte, int>(File.ReadAllBytes(Path.Combine(folder, spec.GetProperty("triangles").GetString()))).ToArray();
        var at = new Vector3[raw.Length / Floats];
        for (int i = 0; i < at.Length; i++) at[i] = new Vector3(raw[i * Floats], raw[i * Floats + 1], raw[i * Floats + 2]);
        var skins = spec.GetProperty("skins").EnumerateArray().Select(F).Select(s => ((IReadOnlyList<Vector3>)at, (IReadOnlyList<int>)new ArraySegment<int>(corners, (int)s[0], (int)s[1]))).ToList();
        var shapes = ShadeShapes.Of(skins, lamps.ConvertAll(l => l.at));
        LampShades.Stands("the picture", shapes.ToArray(), () => (Vector3.zero, Quaternion.identity));
        var drawn = new LampShades.Drawn();
        LampShades.Lay(lamps, new Vector3(eye[0], eye[1], eye[2]), drawn);
        float[] A(Vector4[] all) => all.SelectMany(v => new[] { v.x, v.y, v.z, v.w }).ToArray();
        File.WriteAllText(Path.Combine(folder, "shades.json"), JsonSerializer.Serialize(new { _ShadeLampAt = A(drawn.at), _ShadeLampOf = A(drawn.of), _ShadeShapeA = A(drawn.a), _ShadeShapeB = A(drawn.b), _ShadeShapeC = A(drawn.c), _ShadeShapeRound = A(drawn.round) }));
        if (Environment.GetEnvironmentVariable("BENCH_SHADES_SAID") == "1")
            for (int n = 0; n < drawn.lamps; n++)
            {
                Console.WriteLine($"  lamp {drawn.at[n].x:0.00} {drawn.at[n].y:0.00} {drawn.at[n].z:0.00}");
                for (int k = 0; k < drawn.at[n].w; k++)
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
