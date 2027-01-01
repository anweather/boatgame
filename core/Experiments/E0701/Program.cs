// The maker of the island with a dam (701). `e0701 above <folder>` draws it from above and in section, with its lake's store; `e0701 page <folder>` writes what its page (tools/dam-page) draws and walks on.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static int Main(string[] args)
    {
        string folder = args[1];
        Directory.CreateDirectory(folder);
        var isle = new DamIsle();
        Console.WriteLine($"{string.Join(", ", isle.Built().Select(b => $"{b.name} {b.shape.Triangles}"))} triangles; {isle.Solids().Count} firm things; {isle.woods.all.Count} plants and stones");
        var w = new DamWater(isle.stored);
        Console.WriteLine($"full at {w.level:0.00} m; from full to {DamWater.KeepsUp} m {w.Stored(w.level) - w.Stored(DamWater.KeepsUp):0} cubic metres");
        if (args[0] == "above") Drawn(isle, folder);
        if (args[0] == "page") Page(isle, folder);
        if (args[0] == "held") Held(isle, args.Skip(2).Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray());
        return 0;
    }

    static void Held(DamIsle isle, float[] at)
    {
        var walker = new CastleWalker(isle.land.high, isle.SolidNumbers());
        var names = isle.Built().SelectMany(b => b.shape.solids.Select(_ => b.name)).ToArray();
        var all = isle.Solids();
        for (int o = 0; o + 2 < at.Length; o += 3)
        {
            var (s, off) = DamSite.On(new Vector2(at[o], at[o + 2]));
            Console.WriteLine($"{at[o]}, {at[o + 1]}, {at[o + 2]}: s {s:0.0} off {off:0.00}, the face there {DamSite.Face(at[o + 1]):0.00}, ground {walker.Ground(at[o], at[o + 2]):0.0}");
            for (int z = 2; z >= -2; z--) Console.WriteLine("      " + string.Join(" ", Enumerable.Range(-2, 5).Select(x => $"{isle.land.Height(new Vector2(Mathf.Round(at[o]) + x, Mathf.Round(at[o + 2]) + z)),6:0.0}")));
            for (int k = 0; k < 12; k++)
            {
                float east = Mathf.Sin(k * Mathf.PI / 6f), north = Mathf.Cos(k * Mathf.PI / 6f);
                walker.Put(at[o], at[o + 1], at[o + 2]);
                for (int i = 0; i < 24; i++) walker.Step(east, north, 0.05f);
                float x = walker.x, z = walker.z;
                int by = walker.Stops(x + east * 0.09f, z + north * 0.09f, walker.y);
                Console.WriteLine($"   {k * 30,3}: to {x:0.0}, {walker.y:0.0}, {z:0.0} {(by >= 0 ? $"stopped by {names[by]} {all[by].low:0.0} to {all[by].high:0.0}" : "")} ground ahead {walker.Ground(x + east * 0.5f, z + north * 0.5f):0.0}");
            }
        }
    }

    static void Drawn(DamIsle isle, string folder)
    {
        var land = isle.land;
        Color Paint(Vector2 p, float h, float steep) => DamBody.InLake(p.x, p.y) && h < 30.25f ? Color.Lerp(new Color(0.12f, 0.28f, 0.26f), new Color(0.45f, 0.5f, 0.4f), (h - 12f) / 18f) : steep > 0.9f ? new Color(0.6f, 0.58f, 0.55f) : new Color(0.3f, 0.45f, 0.25f);
        var p = Above.Of(land.Height, 330f, 1100, Paint);
        foreach (var way in land.ways.Append(land.stream)) Above.Line(p, 330f, way.at.Select(v => new Vector2(v.x, v.z)).ToArray(), 0, new Color(0.9f, 0.3f, 0.2f));
        p.Save(Path.Combine(folder, "above.png"));
        var middle = new Vector2(0f, -150f);
        Above.Of(v => land.Height(v + middle), 110f, 1100, (v, h, s) => Paint(v + middle, h, s)).Save(Path.Combine(folder, "gap.png"));
    }

    static void Page(DamIsle isle, string folder)
    {
        var p = new Packed();
        p.Heights("ground", isle.land.high, DamLand.Wide);
        foreach (var (name, shape) in isle.Built()) p.Shape(name, shape);
        foreach (var (name, shape) in new[] { ("wheel", isle.gate.wheel), ("beam", isle.gate.beam), ("boat", isle.boat), ("barge", isle.barge) }) p.Shape(name, shape);
        var (cover, more) = Cover(isle);
        p.Part("cover", cover);
        p.Part("cover2", more);
        p.Solids(isle.Solids());
        p.Floats("stored", isle.stored);
        p.Floats("stream", isle.StreamNumbers());
        string V3(Vector3 v) => $"[{Packed.N(v.x)},{Packed.N(v.y)},{Packed.N(v.z)}]";
        var treads = new List<string>();
        DamOverflow.Water((a, b, c, d) => treads.Add($"[0,{V3(a)},{V3(b)},{V3(c)},{V3(d)}]"), (a, b, c, d) => treads.Add($"[1,{V3(a)},{V3(b)},{V3(c)},{V3(d)}]"));
        string kinds = Kinds(p, isle.woods), folk = Folk(p, isle);
        var mouths = new[] { -1, 1 }.Select(k => DamSite.At(DamSite.GateAt + k * DamSite.MouthApart, DamSite.Face(DamSite.MouthSill) - 1.45f)).Select(m => V3(new Vector3(m.x, DamSite.MouthSill, m.y)));
        p.Save(folder, $"\"folk\":[{folk}],\"built\":[{string.Join(",", isle.Built().Select(b => $"\"{b.name}\""))}],\"kinds\":[{kinds}],\"treads\":[{string.Join(",", treads)}],\"mouths\":[{string.Join(",", mouths)}],\"wheel\":{V3(isle.gate.wheelAt)},\"beam\":{V3(isle.gate.beamAt)},\"stand\":{V3(isle.gate.stand)},\"turned\":{Packed.N(isle.gate.degrees)},\"landing\":[{Packed.N(DamSite.Shingle.x)},{Packed.N(DamSite.Shingle.y)}],\"bargeLies\":{Packed.N(DamIsle.BargeLies)},\"ways\":[{string.Join(",", isle.land.ways.Select(w => $"{{\"name\":\"{w.name}\",\"line\":[{string.Join(",", w.at.Select(V3))}]}}"))}]");
    }

    static string Folk(Packed p, DamIsle isle)
    {
        var folk = new CastleIsleFolk(new CastleIsleRaised());
        folk.all.Clear();
        void Stands(string body, string act, Vector3 at, float facing, Color upper, Color lower, string hat, string holds) => folk.all.Add(new CastleIsleFolk.One { body = body, act = act, at = at, facing = facing, upper = upper, lower = lower, hat = hat, holds = holds, starts = folk.all.Count * 1.7f });
        Vector3 On(float s, float off, float high) { var at = DamSite.At(s, off); return new Vector3(at.x, high, at.y); }
        Stands("man", "standing still", On(-9f, -1.05f, DamSite.CrestHigh), Mathf.PI + 0.35f, CastleIsleFolk.Faded, CastleIsleFolk.Brown, "sedge", "staff");
        var shore = new Vector2(62.3f, -15.2f);
        Stands("woman", "fishing with a rod", new Vector3(shore.x, isle.land.Height(shore), shore.y), -1.25f, CastleIsleFolk.Rust, CastleIsleFolk.Indigo, "sedge", "rod");
        var landing = isle.wall.treads.Where(t => t.y > 21f && t.y < 26.5f).OrderBy(t => -t.x).First();
        Stands("weaver", "standing still", landing + new Vector3(-0.35f, 0f, -0.35f), Mathf.PI + 0.7f, CastleIsleFolk.Rust, CastleIsleFolk.Dark, "sedge", null);
        var wheel = isle.gate.house.World(new Vector3(1.75f, DamSite.CrestHigh, DamGatehouse.WheelOff - 0.35f));
        Stands("man", "standing still", wheel, DamSite.GateAt / DamSite.Bow - Mathf.PI * 0.5f, CastleIsleFolk.Moss, CastleIsleFolk.Dark, null, null);
        string told = new CastleFolkPacked("unity/Assets/Boat/People").Pack(p, folk);
        p.Floats("folkat", folk.all.SelectMany(o => new[] { o.at.x, o.at.y, o.at.z, o.facing }));
        return told;
    }

    static (byte[] cover, byte[] more) Cover(DamIsle isle)
    {
        int wide = DamLand.Wide;
        byte[] a = new byte[wide * wide * 4], b = new byte[wide * wide * 4];
        System.Threading.Tasks.Parallel.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var p = new Vector2(i - DamLand.Half, j - DamLand.Half);
                float h = isle.land.high[j * wide + i], way = 1e9f, up = isle.land.Up(p).y;
                if (Mathf.Abs(p.x) < 115f && p.y > -262f && p.y < 45f)
                    foreach (var w in isle.land.ways) way = Mathf.Min(way, w.From(p, out _) - w.half);
                float stream = p.y < -125f ? isle.land.stream.From(p, out _) - isle.land.stream.half : 99f;
                float beach = Mathf.Clamp01((2.6f + 1.4f * DamNoise.Of(p.x / 9f, p.y / 9f, 81) - h) / 1.2f) * Mathf.Clamp01((up - 0.80f) * 8f), lake = DamBody.InLake(p.x, p.y) && DamLand.Lake(p) < 1.35f ? 1f : 0f;
                int o = (j * wide + i) * 4;
                byte B(float v) => (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(v));
                a[o] = B(1.1f - Mathf.Max(0f, way + 0.4f) * 0.9f);
                a[o + 1] = B(up > 0.6f && h > 4f ? DamNoise.Heaped(p, 55f, 70) * 1.9f - 0.45f : 0f);
                a[o + 2] = B(beach);
                a[o + 3] = 0;
                b[o] = 0;
                b[o + 1] = B(1.3f - Mathf.Max(0f, stream) * 0.13f);
                b[o + 2] = 255;
                b[o + 3] = B(lake);
            }
        });
        var from = new int[wide * wide];
        var next = new Queue<int>();
        for (int c = 0; c < from.Length; c++) from[c] = isle.land.high[c] > 0f ? 0 : 9999;
        for (int c = 0; c < from.Length; c++) if (from[c] == 0) next.Enqueue(c);
        while (next.Count > 0)
        {
            int c = next.Dequeue(), x = c % wide, y = c / wide;
            if (from[c] >= 40) continue;
            foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                int u = x + dx, v = y + dy;
                if (u < 0 || v < 0 || u >= wide || v >= wide || from[v * wide + u] <= from[c] + 1) continue;
                from[v * wide + u] = from[c] + 1;
                next.Enqueue(v * wide + u);
            }
        }
        for (int c = 0; c < from.Length; c++) b[c * 4 + 2] = (byte)Mathf.Min(255, from[c] * 255 / 40);
        return (a, b);
    }

    static string Kinds(Packed p, DamWoods woods)
    {
        var told = new List<string>();
        foreach (var kind in woods.all.GroupBy(s => (s.tree, s.shape)).OrderBy(g => g.Key))
        {
            string name = $"{kind.Key.tree}{kind.Key.shape}";
            var levels = Enumerable.Range(0, CastlePlants.Upto(kind.Key.tree).Length).Select(l => CastlePlants.Make(kind.Key.tree, kind.Key.shape, l)).ToArray();
            for (int l = 0; l < levels.Length; l++) p.Plant($"{name}-{l}", levels[l]);
            p.Floats($"{name}-stands", kind.SelectMany(s => new[] { s.at.x, s.at.y, s.at.z, 1f, s.turn, s.size, s.tone, 0f }));
            float high = CastlePlants.High(kind.Key.tree), wide = CastlePlants.Wide(kind.Key.tree);
            told.Add($"{{\"name\":\"{name}\",\"levels\":[{string.Join(",", levels.Select((_, l) => $"\"{name}-{l}\""))}],\"stands\":\"{name}-stands\",\"high\":{Packed.N(high)},\"reach\":{Packed.N(Mathf.Max(high * 0.6f, wide * 1.4f) + 1f)},\"upto\":[{string.Join(",", CastlePlants.Upto(kind.Key.tree).Select(Packed.N))}]}}");
        }
        return string.Join(",", told);
    }
}
