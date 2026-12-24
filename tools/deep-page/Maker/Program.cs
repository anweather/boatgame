// Writes the first quarter of the city under the sea (DeepMade, the game's own C#, brief 316) into one file for its page: every piece packed small, what grows and lies there, who lives there, the currents, and the solid itself on its grids for a body to swim against. Usage: deepmaker <file> [walk (only: can one swim into every room?)].
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using UnityEngine;

public static class Program
{
    static readonly MemoryStream bytes = new();
    static readonly Dictionary<string, int[]> sections = new();

    static void Put(string name, byte[] data)
    {
        while (bytes.Length % 4 != 0) bytes.WriteByte(0);
        sections[name] = new[] { (int)bytes.Length, data.Length };
        bytes.Write(data);
    }

    static byte Coarse(float v, int by) => (byte)Mathf.Min(255 / by * by, Mathf.RoundToInt(Mathf.Clamp01(v) * 255f / by) * by);

    static float[] V(Vector3 v) => new[] { MathF.Round(v.x, 3), MathF.Round(v.y, 3), MathF.Round(v.z, 3) };

    static float[] C(Color c) => new[] { MathF.Round(c.r, 3), MathF.Round(c.g, 3), MathF.Round(c.b, 3) };

    static float Sent(float v) => Mathf.Floor(DeepMesh.Rooted(v) * 255f);

    static string KindOf(DeepPart part) => part == DeepPart.Bell ? "divingbell" : part.ToString().ToLowerInvariant();

    static object Written(DeepMesh m, DeepSight sight)
    {
        var boxes = new HashSet<int>();
        if (sight != null) foreach (var p in m.at) boxes.Add(sight.Of(p));
        foreach (int b in boxes) sight.held[b] = true;
        string name = m.name;
        Vector3 lo = Vector3.one * 1e6f, hi = -lo;
        foreach (var p in m.at) { lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); }
        float step = Mathf.Max(hi.x - lo.x, Mathf.Max(hi.y - lo.y, hi.z - lo.z)) < 31.5f ? 2048f : 512f;
        lo = new Vector3(Mathf.Floor(lo.x * step), Mathf.Floor(lo.y * step), Mathf.Floor(lo.z * step)) / step;
        var size = Vector3.one * (65535f / step);
        hi = lo + size;
        var top = Vector3.one * -1e6f;
        foreach (var p in m.at) top = Vector3.Max(top, p);
        var v = new byte[m.at.Count * 20];
        for (int i = 0; i < m.at.Count; i++)
        {
            int o = i * 20;
            var q = m.at[i] - lo;
            for (int c = 0; c < 3; c++) BitConverter.TryWriteBytes(v.AsSpan(o + c * 2), (ushort)Mathf.RoundToInt(q[c] / size[c] * 65535f));
            v[o + 6] = m.stuff[i].stuff;
            v[o + 7] = m.stuff[i].gives;
            for (int c = 0; c < 3; c++) v[o + 8 + c] = (byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(m.out_[i][c], -1f, 1f) * 127f);
            v[o + 12] = m.stuff[i].stuff == (byte)DeepStuff.Net ? DeepMesh.Small(m.colour[i].r) : Coarse(m.colour[i].r, 5);
            v[o + 13] = m.stuff[i].stuff == (byte)DeepStuff.Net ? DeepMesh.Small(m.colour[i].g) : Coarse(m.colour[i].g, 5);
            v[o + 14] = m.stuff[i].stuff == (byte)DeepStuff.Net ? DeepMesh.Small(m.colour[i].b) : Coarse(m.colour[i].b, 5);
            v[o + 15] = DeepMesh.Small(m.colour[i].a);
            var l = m.light == null ? new Color(1f, 0f, 0f, 0f) : m.light[i];
            v[o + 16] = Coarse(l.r, 3);
            v[o + 17] = Coarse(l.g, 3);
            v[o + 18] = Coarse(l.b, 3);
            v[o + 19] = Coarse(l.a, 3);
        }
        Put(name + "-v", v);
        bool wide = m.at.Count > 65535;
        var f = new byte[m.faces.Count * (wide ? 4 : 2)];
        for (int i = 0; i < m.faces.Count; i++)
            if (wide) BitConverter.TryWriteBytes(f.AsSpan(i * 4), (uint)m.faces[i]);
            else BitConverter.TryWriteBytes(f.AsSpan(i * 2), (ushort)m.faces[i]);
        Put(name + "-f", f);
        return new { name, kind = KindOf(m.part), m.home, m.alone, lo = new[] { lo.x, lo.y, lo.z }, size = size.x, hi = V(top), corners = m.at.Count, faces = m.faces.Count, wide, boxes = boxes.OrderBy(b => b) };
    }

    public static int Main(string[] args)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        void Say(string what) => Console.WriteLine($"{clock.Elapsed.TotalSeconds,6:0.0} s  {what}");
        var town = new DeepTown();
        var field = new DeepField(town);
        Say($"solid: {town.homes.Count} buildings, {field.rock.Length / 1000000f:0.0} M places");
        var wrong = DeepWalk.Wrong(field);
        Say($"swum: {wrong.Count} wrong");
        foreach (var w in wrong.Take(40)) Console.WriteLine("  " + w);
        if (args.Length > 1 && args[1] == "walk") return wrong.Count;
        var made = new DeepMade(field, Say);
        var light = made.light;
        var sight = made.sight;
        var meshes = made.meshes.OrderBy(x => x.name, StringComparer.Ordinal).Select(x => Written(x, sight)).ToList();
        meshes.Add(Written(made.bell, null));
        meshes.Add(Written(made.ship, null));
        var shapes = new List<object>();
        var all = DeepShapes.All();
        foreach (var (name, near, far, speck) in all)
        {
            var parts = new List<object>();
            foreach (var (level, s) in new[] { ("near", near), ("far", far), ("speck", speck) })
            {
                var v = new float[s.at.Count * 9];
                for (int i = 0; i < s.at.Count; i++)
                {
                    for (int c = 0; c < 3; c++) { v[i * 9 + c] = s.at[i][c]; v[i * 9 + 3 + c] = s.out_[i][c]; }
                    v[i * 9 + 6] = s.tint[i].r; v[i * 9 + 7] = s.tint[i].g; v[i * 9 + 8] = s.tint[i].b;
                }
                Put($"shape-{name}-{level}-v", Raw(v));
                Put($"shape-{name}-{level}-f", Raw(s.faces.Select(f => (ushort)f).ToArray()));
                parts.Add(new { corners = s.at.Count, faces = s.faces.Count });
            }
            var mine = made.things.TryGetValue(name, out var laid) ? laid : new List<DeepLaid>();
            int many = mine.Count;
            var cells = new List<int>();
            for (int i = 0; i < many; i++) if (i == 0 || mine[i].box != mine[i - 1].box) cells.AddRange(new[] { mine[i].box, i });
            var data = new float[many * 14];
            for (int i = 0; i < many; i++)
            {
                var (t, l) = (mine[i].thing, mine[i]);
                float[] o = { t.at.x, t.at.y, t.at.z, t.size, l.lean.x, l.lean.y, l.lean.z, t.turn * Mathf.Deg2Rad, t.colour.r, t.colour.g, t.colour.b, l.sky, Sent(l.lamp.x) + Sent(l.lamp.y) * 256f, Sent(l.lamp.z) };
                o.CopyTo(data, i * 14);
            }
            Put($"things-{name}", Raw(data));
            shapes.Add(new { name, near = parts[0], far = parts[1], speck = parts[2], many, cells });
        }
        var souls = made.souls;
        Put("sight", sight.Told(out int from, out float share));
        Say($"sight: from {from} boxes, {share:0%} of what there is");

        made.Water();
        Put("air", made.air);
        Put("toair", made.toAir);
        Say($"air: at most {made.airMost:0} m from anywhere one can be");
        Put("solid", field.rock.Select(d => (byte)(sbyte)Mathf.Clamp(Mathf.RoundToInt(d * 40f), -127, 127)).ToArray());
        for (int h = 0; h < field.homes.Length; h++) Put($"solid-{h}", field.homes[h].d.Select(d => (byte)(sbyte)Mathf.Clamp(Mathf.RoundToInt(d * 100f), -127, 127)).ToArray());
        foreach (var l in town.currents.lines) Put($"line-{l.name}", Raw(l.at.SelectMany(p => new[] { p.x, p.y, p.z }).ToArray()));
        Say("the solid and the water kept");

        var facts = new
        {
            meshes,
            shapes,
            souls = souls.Select(s =>
            {
                return new { s.pose, s.family, at = V(s.at), s.turn, s.size };
            }),
            lamps = light.lamps.Select(l => new { at = V(l.at), light = V(l.light) }),
            homes = field.homes.Select(k => new { kind = k.home.kind.ToString(), k.home.who, k.home.away, at = V(k.home.at), k.home.yaw, lo = V(k.lo), n = new[] { k.nx, k.ny, k.nz }, rooms = k.home.rooms.Select(r => V(k.home.World(r))), doors = k.home.holes.Where(o => o.wide > 0.5f && !k.home.away).Select(o => new { at = V(k.home.World(o.at)), way = V(k.home.Turned(o.way)) }), low = V(k.home.lo), high = V(k.home.hi) }),
            pens = town.pens.Select(p => new { at = V(p.at), p.wide, p.high }),
            bells = new[] { true, false }.Select(u => new { at = V(DeepRock.BellAt(u)), wide = DeepRock.BellWide(u), high = 3.4f }).Concat(town.hung.Select(b => new { at = V(b.at), wide = b.wide, high = 1.6f })),
            kitchens = town.homes.Where(h => h.kitchen != null).Select(h => V(h.World(h.kitchen.Value))),
            lines = town.currents.lines.Select(l => new { l.name, l.long_, many = l.at.Length }),
            solid = new { lo = V(DeepRock.Lo), n = new[] { field.nx, field.ny, field.nz }, cell = DeepField.Cell, fine = DeepField.Fine },
            air = new { lo = V(DeepRock.Lo), n = new[] { made.airs.x, made.airs.y, made.airs.z }, cell = DeepMade.Big },
            sight = new { n = new[] { sight.nx, sight.ny, sight.nz }, wide = (sight.nx * sight.ny * sight.nz + 7) / 8, box = DeepSight.Box },
            hoops = DeepTown.Hoops.Select(V),
            water = new { falls = V(DeepWater.FallsDown), takes = V(DeepWater.TakesAlong), clearer = DeepWater.Clearer },
            current = new { pace = DeepCurrents.Pace, wide = DeepCurrents.Wide },
            edge = Enumerable.Range(0, Mathf.RoundToInt(DeepRock.Hi.x - DeepRock.Lo.x) + 1).Select(i => MathF.Round(DeepRock.Edge(DeepRock.Lo.x + i), 2)),
            sections,
        };
        var head = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(facts));
        using var file = File.Create(args[0]);
        file.Write(BitConverter.GetBytes(head.Length));
        file.Write(head);
        while (file.Position % 4 != 0) file.WriteByte(32);
        file.Write(bytes.GetBuffer(), 0, (int)bytes.Length);
        Say($"{args[0]}: {file.Length / 1e6:0.0} MB");
        return 0;
    }

    static byte[] Raw<T>(T[] v) where T : struct
    {
        var b = new byte[Buffer.ByteLength(v)];
        Buffer.BlockCopy(v, 0, b, 0, b.Length);
        return b;
    }
}
