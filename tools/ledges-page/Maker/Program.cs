// Lays the pass through broken ledges (699) out for its page as the game's own plain C# makes it: the rock's skin, the ground near and far, where a body stands, trees, ferns, and what was left. Usage: ledgesmade <folder> [cell in metres] [seed].
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class LedgesMade
{
    static readonly (float cell, float small)[] Finenesses = { (0.35f, 0.07f), (0.62f, 0.16f), (1.15f, 0f) };

    static int Kept(string file)
    {
        var clock = Stopwatch.StartNew();
        var pass = new LedgesPass(6991);
        var kept = new LedgesKept { seed = pass.seed, seat = pass.Seat, left = pass.Left, bare = new float[LedgesPass.GridWide * LedgesPass.GridLong] };
        for (int n = 0; n < kept.bare.Length; n++) kept.bare[n] = pass.Bare(LedgesPass.GridLow + new Vector2(n % LedgesPass.GridWide, n / LedgesPass.GridWide) * LedgesPass.GridStep);
        kept.levels = Finenesses.Select(l =>
        {
            var skin = LedgesSkin.Of(pass.rock, new Vector3(-29f, -1.6f, -6f), new Vector3(36f, 16f, 45f), l.cell, pass.Bare, _ => true).Lighted();
            if (l.small > 0f)
                foreach (var at in new[] { pass.Seat, pass.Left }) skin.Takes(LedgesSkin.Of(pass.small, at - new Vector3(1.3f, 0.75f, 1.3f), at + new Vector3(1.3f, 0.85f, 1.3f), l.small, pass.Bare, _ => true).Lighted());
            Console.WriteLine($"{l.cell} m: {skin.tris.Count / 3} triangles");
            return LedgesKept.Quartered(skin, new Vector2(4f, 17f));
        }).ToArray();
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        using (var to = File.Create(file)) kept.Write(to);
        Console.WriteLine($"{file}: {new FileInfo(file).Length / 1024} KB, {clock.Elapsed.TotalSeconds:0} s");
        return 0;
    }

    static string N(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    static string V(Vector3 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)}]";
    static byte B(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255);
    static short S(float v, float unit) => (short)Mathf.Clamp(Mathf.RoundToInt(v / unit), -32767, 32767);

    public static int Main(string[] args)
    {
        if (args[0] == "--keep") return Kept(args[1]);
        Directory.CreateDirectory(args[0]);
        float cell = args.Length > 1 ? float.Parse(args[1], CultureInfo.InvariantCulture) : 0.17f;
        int seed = args.Length > 2 ? int.Parse(args[2]) : 6991;
        var clock = Stopwatch.StartNew();
        var pass = new LedgesPass(seed);
        Console.WriteLine($"planned {clock.Elapsed.TotalSeconds:0.0} s: {pass.rock.blocks.Count} blocks, {pass.Steps.steps.Count} steps, {pass.Steps.length:0} m");
        clock.Restart();
        var skin = LedgesSkin.Of(pass.rock, new Vector3(-29f, -1.6f, -6f), new Vector3(36f, 16f, 45f), cell, pass.Bare, _ => true);
        double made = clock.Elapsed.TotalSeconds;
        skin.Lighted();
        foreach (var at in new[] { pass.Seat, pass.Left }) skin.Takes(LedgesSkin.Of(pass.small, at - new Vector3(1.3f, 0.75f, 1.3f), at + new Vector3(1.3f, 0.85f, 1.3f), 0.042f, pass.Bare, _ => true).Lighted());
        Console.WriteLine($"skin {made:0.0} s, lit {clock.Elapsed.TotalSeconds - made:0.0} s: {skin.tris.Count / 3} triangles, {skin.verts.Count} corners");
        clock.Restart();
        var walk = pass.Walk(0f);
        var held = walk.Held(pass.Free);
        Console.WriteLine($"walked {clock.Elapsed.TotalSeconds:0.0} s: {walk.stands.Count(s => !float.IsNaN(s))} places to stand, {held.Count} that hold somebody");
        foreach (var g in held.GroupBy(h => (Mathf.FloorToInt(h.x / 2f), Mathf.FloorToInt(h.z / 2f))).OrderByDescending(g => g.Count()).Take(8)) Console.WriteLine($"  {g.Count()} at {V(g.First())}");
        using (var to = new BinaryWriter(File.Create(Path.Combine(args[0], "rock.bin"))))
        {
            for (int i = 0; i < skin.verts.Count; i++)
            {
                Vector3 p = skin.verts[i], n = skin.normals[i];
                var c = skin.told[i];
                foreach (float v in new[] { p.x, p.y, p.z, 0f }) to.Write(S(v, 0.002f));
                foreach (float v in new[] { n.x, n.y, n.z, 0f }) to.Write((sbyte)Mathf.RoundToInt(v * 127f));
                foreach (float v in new[] { c.r, c.g, c.b, c.a }) to.Write(B(v));
                to.Write(S(skin.beds[i].x, 0.002f));
                to.Write(S(skin.beds[i].y, 0.002f));
            }
            foreach (int t in skin.tris) to.Write(t);
        }
        var rows = new (float high, float sky, float near, float rocky)[LedgesPass.GridWide * LedgesPass.GridLong];
        Parallel.For(0, LedgesPass.GridLong, k =>
        {
            for (int i = 0; i < LedgesPass.GridWide; i++)
            {
                var at = LedgesPass.GridLow + new Vector2(i, k) * LedgesPass.GridStep;
                float g = pass.Bare(at), far = Mathf.Abs(pass.Beside(at, out float s));
                var p = new Vector3(at.x, g + 0.05f, at.y);
                rows[k * LedgesPass.GridWide + i] = (g, skin.Sky(p, Vector3.up), far, pass.rock.Plain(p));
            }
        });
        using (var to = new BinaryWriter(File.Create(Path.Combine(args[0], "ground.bin"))))
        {
            foreach (var r in rows) to.Write(r.high);
            foreach (var r in rows) to.Write(B(r.sky));
            foreach (var r in rows) to.Write(B(r.near / 5f));
            foreach (var r in rows) to.Write(B(r.rocky * 0.5f + 0.5f));
        }
        const int Far = 170;
        using (var to = new BinaryWriter(File.Create(Path.Combine(args[0], "far.bin"))))
            for (int k = 0; k < Far; k++)
                for (int i = 0; i < Far; i++) to.Write(pass.Bare(new Vector2(-130f + i * 1.7f, -120f + k * 1.7f)));
        using (var to = new BinaryWriter(File.Create(Path.Combine(args[0], "walk.bin"))))
            foreach (float s in walk.stands) to.Write(float.IsNaN(s) ? short.MinValue : S(s, 0.002f));
        var left = LedgesLeft.Of(pass.Left, pass.Out);
        string Grown(IEnumerable<LedgesGrown> all) => string.Join(",", all.Select(g => $"[{N(g.at.x)},{N(g.at.y)},{N(g.at.z)},{N(g.up.x)},{N(g.up.y)},{N(g.up.z)},{N(g.size)},{N(g.turn)},{g.kind}]"));
        var said = new StringBuilder("{");
        said.Append($"\"corners\":{skin.verts.Count},\"grid\":[{N(LedgesPass.GridLow.x)},{N(LedgesPass.GridLow.y)},{LedgesPass.GridWide},{LedgesPass.GridLong},{N(LedgesPass.GridStep)}],\"far\":[-130,-120,{Far},1.7],");
        said.Append($"\"walk\":[{N(walk.low.x)},{N(walk.low.y)},{walk.wide},{walk.long_},{N(walk.every)},{LedgesWalk.Most}],\"seed\":{seed},");
        said.Append($"\"way\":[{string.Join(",", pass.path.line.Select(p => $"[{N(p.x)},{N(p.y)}]"))}],\"half\":[{string.Join(",", pass.path.halfWide.Select(N))}],");
        said.Append($"\"beds\":[{string.Join(",", pass.rock.beds.Select(N))}],\"bedUp\":{V(pass.rock.bedUp)},\"seat\":{V(pass.Seat)},\"left\":{V(pass.Left)},\"out\":[{N(pass.Out.x)},{N(pass.Out.y)}],");
        said.Append($"\"boat\":{{\"verts\":[{string.Join(",", left.verts.Select(p => $"{p.x:0.####},{p.y:0.####},{p.z:0.####}"))}],\"tris\":[{string.Join(",", left.tris)}]}},");
        said.Append($"\"trees\":[{Grown(pass.Trees())}],\"ferns\":[{Grown(pass.Ferns(skin))}]}}");
        File.WriteAllText(Path.Combine(args[0], "pass.json"), said.ToString());
        return 0;
    }
}
