// An island's run-off for the ashore bench (#1748, --rained): the game's own gullies, streams and rule (Gullies, RunOffNow, RunOffShape) after a rain that fell so many minutes on the whole island, or on one half of it, its rows worked out for each of Moments, minutes after the last drop (less than nought: while it still falls; -1000: before it), so that one island laid once is drawn at any of them.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

public static class RunOffLaid
{
    public static readonly float[] Moments = { -1000f, -2f, 0f, 2f, 5f, 10f, 20f, 30f, 60f, 90f };
    const double Ends = 60000.0;

    static void Raw<T>(string file, List<T> of) where T : struct => File.WriteAllBytes(file, MemoryMarshal.AsBytes<T>(of.ToArray()).ToArray());

    public static string Write(string folder, IslandPlan plan, float minutes, float side)
    {
        var ground = RunOffAnswered.For(plan);
        var shape = RunOffShape.Of(ground);
        var v = new List<float>();
        for (int k = 0; k < shape.at.Count; k++)
        {
            Vector3 a = shape.at[k], n = shape.outward[k];
            Vector4 c = shape.corner[k], m = shape.more[k];
            v.AddRange(new[] { a.x, a.y, a.z, n.x, n.y, n.z, c.x, c.y, c.z, c.w, m.x, m.y, m.z, m.w });
        }
        Raw(Path.Combine(folder, "runoff.bin"), v);
        Raw(Path.Combine(folder, "runoff-tris.bin"), shape.tris);
        var way = side < 0f ? Vector2.zero : new Vector2(Mathf.Sin(side * Mathf.Deg2Rad), Mathf.Cos(side * Mathf.Deg2Rad));
        float Rain(Vector2 at, double t) => t >= Ends - minutes * 60.0 && t < Ends && (side < 0f || Vector2.Dot(at, way) > 0f) ? 1f : 0f;
        string N(IEnumerable<float> of) => string.Join(",", of.Select(x => x.ToString("0.####", CultureInfo.InvariantCulture)));
        var moments = Moments.Select(m =>
        {
            var now = new RunOffNow(ground, plan.half);
            now.At(Ends + m * 60.0, Rain);
            var fans = ground.streams.Select((s, k) => $"{{\"mouth\":[{N(new[] { s.mouth.x, s.mouth.y, s.seaward.x, s.seaward.y })}],\"fan\":[{N(new[] { now.fans[k].reach, now.fans[k].strength, now.fans[k].drifted })}]}}");
            return $"\"{m.ToString(CultureInfo.InvariantCulture)}\":{{\"rows\":[{N(now.rows.SelectMany(r => new[] { r.x, r.y, r.z, r.w }))}],\"fans\":[{string.Join(",", fans)}]}}";
        });
        var streams = ground.streams.Select(s => $"{{\"drains\":{s.drains.drains:0},\"length\":{s.at.Count},\"halfway\":[{N(new[] { s.at[s.at.Count / 2].x, s.at[s.at.Count / 2].y, s.at[s.at.Count / 2].z })}]}}");
        Console.WriteLine($"run-off: {ground.falls.Count} falls in {shape.fallTriangles} triangles, {ground.streams.Count} streams in {shape.tris.Count / 3 - shape.fallTriangles}");
        return $"{{\"count\":{shape.tris.Count},\"streams\":[{string.Join(",", streams)}],\"moments\":{{{string.Join(",", moments)}}}}}";
    }
}
