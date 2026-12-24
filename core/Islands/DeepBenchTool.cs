using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// What the game hands the card at each of the deep's eyes (DeepEyes, DeepPicked, brief 361), for tools/deep-bench: `deep-bench <the-deep.town> <folder> [eye,eye] [the hour] [low]` writes each eye's rock, houses, cloths, small things and shade as plain numbers.
[PlaceTool("deep-bench")]
public static class DeepBenchTool
{
    static string N(FormattableString s) => FormattableString.Invariant(s);

    internal static void Write(string file, IEnumerable<float> v)
    {
        var a = v as float[] ?? v.ToArray();
        var b = new byte[a.Length * 4];
        Buffer.BlockCopy(a, 0, b, 0, b.Length);
        File.WriteAllBytes(file, b);
    }

    internal static void Write(string file, List<int> faces)
    {
        var b = new byte[faces.Count * 4];
        Buffer.BlockCopy(faces.ToArray(), 0, b, 0, b.Length);
        File.WriteAllBytes(file, b);
    }

    sealed class Merged
    {
        public readonly List<float> corners = new();
        public readonly List<int> faces = new();
        int many;

        public void Add(DeepPiece p, Vector3 foot, int kind)
        {
            foreach (var c in p.corners)
            {
                var at = DeepTurned.Way(c.at + foot);
                var n = DeepTurned.Way(new Vector3((sbyte)c.way, (sbyte)(c.way >> 8), (sbyte)(c.way >> 16)) / 127f);
                corners.AddRange(new[] { at.x, at.y, at.z });
                if (kind == 2) continue;
                if (kind == 0) Four(c.colour);
                corners.AddRange(kind == 0 ? new[] { n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f } : new[] { n.x, n.y, n.z });
                if (kind == 1) Four(c.colour);
                Four(c.light);
                Four(c.what);
            }
            foreach (int f in p.faces) faces.Add(many + f);
            many += p.corners.Length;
        }

        void Four(Color32 c) => corners.AddRange(new[] { c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f });
    }

    static Vector3 FootOf(DeepPart part) => part == DeepPart.Bell ? Hung : part == DeepPart.Ship ? Hung + new Vector3(-1f, 11f, 3.5f) : Vector3.zero;

    static readonly Vector3 Hung = new(27.5f, -10.9f, DeepRock.Edge(27.5f) + 9.6f);

    static bool low;

    public static int Run(string[] args)
    {
        low = args.Contains("low");
        var kept = BroughtDeep.Lit(DeepKept.Read(args[1], () => 0.0));
        Directory.CreateDirectory(args[2]);
        var people = new DeepBenchFolk(args[1], kept, args[2], args.Length > 4 ? float.Parse(args[4], CultureInfo.InvariantCulture) : 12f, low);
        var shapes = DeepShapes.All().Concat(ThirdShapes.All()).ToList();
        var levels = new HashSet<string>();
        var eyes = BroughtDeep.Or(ThirdPictured.Eyes(args.Length > 3 ? args[3] : "")).Where(e => args.Length < 4 || args[3] == "" || args[3].Split(',').Any(n => e.name == n || e.name.StartsWith(n + "-"))).Select((e, i) => Eye(kept, shapes, levels, e, $"e{i}", args[2], people)).ToArray();
        foreach (var (name, near, far, speck) in shapes)
            foreach (var (k, s) in new[] { (0, near), (1, far), (2, speck) })
            {
                if (!levels.Contains($"{name}-{k}")) continue;
                Write(Path.Combine(args[2], $"{name}-{k}.bin"), Enumerable.Range(0, s.at.Count).SelectMany(i => new[] { s.at[i].x, s.at[i].y, s.at[i].z, s.out_[i].x, s.out_[i].y, s.out_[i].z, s.tint[i].r, s.tint[i].g, s.tint[i].b, 1f }));
                Write(Path.Combine(args[2], $"{name}-{k}-tris.bin"), s.faces);
            }
        Write(Path.Combine(args[2], "air.f32"), kept.air.Select(b => b / 255f));
        Write(Path.Combine(args[2], "lamps.bin"), kept.lamps.SelectMany(l => Enumerable.Range(0, 4).SelectMany(i => new[] { -l.at.x, l.at.y, -l.at.z, l.light.x, l.light.y, l.light.z, 1f, (i & 1) * 2f - 1f, (i & 2) - 1f })));
        Write(Path.Combine(args[2], "lamps-tris.bin"), Enumerable.Range(0, kept.lamps.Length).SelectMany(l => new[] { 0, 1, 2, 1, 3, 2 }.Select(i => l * 4 + i)).ToList());
        Write(Path.Combine(args[2], "disc.bin"), kept.solid.bells.SelectMany(b => Enumerable.Range(0, 41).SelectMany(i =>
        {
            float a = i * 2f * Mathf.PI / 40f, x = i == 40 ? 0f : Mathf.Cos(a), z = i == 40 ? 0f : Mathf.Sin(a);
            var p = DeepTurned.Way(b.at + new Vector3(x, 0f, z) * b.wide);
            return new[] { p.x, p.y, p.z, x, z };
        })));
        Write(Path.Combine(args[2], "disc-tris.bin"), Enumerable.Range(0, 40).SelectMany(i => new[] { 40, i, (i + 1) % 40 }).ToList());
        for (int b = 0; b < kept.solid.bells.Length; b++) Write(Path.Combine(args[2], $"disc{b}-tris.bin"), Enumerable.Range(0, 40).SelectMany(i => new[] { 40, i, (i + 1) % 40 }.Select(v => v + b * 41)).ToList());
        var bells = kept.solid.bells.Select(b => new { lamp = kept.AirAt(b.at + Vector3.up * 1.2f) is var l ? new[] { l.x, l.y, l.z, 0f } : null, sky = kept.AirAt(b.at + Vector3.down * 2.4f).w }).ToArray();
        File.WriteAllText(Path.Combine(args[2], "scene.json"), JsonSerializer.Serialize(new { eyes, folks = people.Builds, looks = people.Looks, shapes = levels.OrderBy(l => l), airs = kept.airs, airLo = V(kept.sightLo), airSize = kept.airs.Select(n => n * DeepMade.Big), lamps = kept.lamps.Length * 6, bells }));
        return 0;
    }

    static float[] V(Vector3 v) => new[] { v.x, v.y, v.z };

    static void Laid(List<float> to, Matrix4x4 m, in DeepOne o)
    {
        var lean = DeepTurned.Way(new Vector3(o.lean.x, o.lean.y, o.lean.z));
        to.AddRange(new[] { -m.m00, m.m10, -m.m20, 0f, -m.m01, m.m11, -m.m21, 0f, -m.m02, m.m12, -m.m22, 0f, -m.m03, m.m13, -m.m23, 1f, o.colour.x, o.colour.y, o.colour.z, 1f, o.light.x, o.light.y, o.light.z, o.light.w, lean.x, lean.y, lean.z, o.lean.w });
    }

    static object Eye(DeepKept kept, List<(string name, DeepShape near, DeepShape far, DeepShape speck)> shapes, HashSet<string> levels, DeepEyes.Eye e, string id, string folder, DeepBenchFolk people)
    {
        int box = kept.BoxOf(e.from);
        var sets = new Dictionary<string, Merged> { ["rock"] = new(), ["house"] = new(), ["cloth"] = new(), ["shade"] = new() };
        foreach (var p in kept.pieces)
        {
            var foot = FootOf(p.part);
            float off = DeepPicked.Off(e.from, p.lo + foot, p.hi + foot);
            if (DeepPicked.Shades(p.part, off, low)) sets["shade"].Add(p, foot, 2);
            if (!DeepPicked.Drawn(p.part, p.alone, off, low) || !kept.Sees(box, p)) continue;
            bool rock = DeepReady.IsRock(p.part);
            sets[rock ? "rock" : p.part == DeepPart.Cloth ? "cloth" : "house"].Add(p, foot, rock ? 0 : 1);
        }
        if (BroughtDeep.In(kept, e) is { } brought) sets["house"].Add(brought, Vector3.zero, 1);
        foreach (var (name, m) in sets)
        {
            Write(Path.Combine(folder, $"{id}-{name}.bin"), m.corners);
            Write(Path.Combine(folder, $"{id}-{name}-tris.bin"), m.faces);
        }
        var lots = new List<object>();
        var folk = people.At(e, id);
        foreach (var t in shapes.Select(s => Array.Find(kept.things, x => x.shape == s.name) ?? new DeepThings { shape = s.name }))
        {
            var ones = new[] { new List<float>(), new List<float>(), new List<float>() };
            bool kelp = DeepPicked.Kelp(t.shape);
            for (int b = 0; b < t.boxes.Length; b++)
            {
                if (!kept.Sees(box, t.boxes[b])) continue;
                for (int i = t.firsts[b]; i < t.firsts[b + 1]; i++)
                {
                    var o = t.ones[i];
                    int level = DeepPicked.Level(new Vector3(o.at.x, o.at.y, o.at.z) - e.from, o.at.w, i, kelp, DeepPicked.Big(t.shape), low);
                    if (level == DeepPicked.Not) continue;
                    Laid(ones[level], DeepPicked.Stood(o, kelp), o);
                }
            }
            foreach (var x in people.Held.Where(x => x.shape == t.shape)) Laid(ones[!DeepPicked.Swims(x.shape) || Vector3.Distance(x.one.at, e.from) < StandIns.To(DeepPicked.Thing, low) ? 0 : 1], x.stood, x.one);
            for (int k = 0; k < 3; k++)
            {
                if (ones[k].Count == 0) continue;
                levels.Add($"{t.shape}-{k}");
                Write(Path.Combine(folder, $"{id}-{t.shape}-{k}.places"), ones[k]);
                var s = shapes.Find(x => x.name == t.shape);
                lots.Add(new { shape = $"{t.shape}-{k}", many = ones[k].Count / 28, tris = (k == 0 ? s.near : k == 1 ? s.far : s.speck).faces.Count, kind = DeepPicked.Kind(t.shape), form = DeepPicked.Form(t.shape), shades = k == 0 || kelp });
            }
        }
        var air = kept.AirAt(e.from);
        bool dry = kept.solid.AirAt(e.from, out var bell);
        return new { id, e.name, eye = V(DeepTurned.Way(e.from)), at = V(DeepTurned.Way(e.to)), counts = sets.ToDictionary(s => s.Key, s => s.Value.faces.Count), lots, folk, dry, bell = bell.at.y, air = new[] { air.x, air.y, air.z, air.w } };
    }
}

[PlaceTool("deep-lights")]
public static class DeepLightsTool
{
    public static int Run(string[] args)
    {
        var kept = BroughtDeep.Lit(DeepKept.Read(args[1], () => 0.0));
        var sh = JsonSerializer.Deserialize<float[]>(args[3]);
        var sun = args[4].Split(',').Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray();
        var sky = new Color(sh[0] + sh[3] - sh[18] - sh[24], sh[1] + sh[4] - sh[19] - sh[25], sh[2] + sh[5] - sh[20] - sh[26]);
        var told = BroughtDeep.Or(ThirdPictured.Eyes(args.Length > 5 ? args[5] : "")).Where(e => args.Length < 6 || args[5] == "" || args[5].Split(',').Any(n => e.name == n || e.name.StartsWith(n + "-"))).Select(e =>
        {
            bool dry = kept.solid.AirAt(e.from, out var bell);
            float opens = DeepLights.Opens(kept, e.from, (e.to - e.from).normalized, sky, new Color(sun[0], sun[1], sun[2]), dry, out var whites);
            var l = DeepLights.Of(opens, whites, float.Parse(args[2], CultureInfo.InvariantCulture), dry, bell.at.y);
            return new { e.name, gain = new[] { l.gain.x, l.gain.y, l.gain.z, l.gain.w }, fed = new[] { l.fed.x, l.fed.y, l.fed.z, l.fed.w } };
        }).ToArray();
        if (args.Length > 7)
        {
            var at = args[6].Split(',').Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray();
            var reach = new DeepSunReach().Works(kept.solid, DeepTurned.Way(DeepSunReach.Bent(new Vector3(at[0], at[1], at[2]))));
            DeepBenchTool.Write(args[7], Enumerable.Range(0, DeepSunReach.Wide * DeepSunReach.Long).SelectMany(i => new[] { reach.told[i * 2], reach.told[i * 2 + 1], 0f, 0f }));
        }
        Console.Error.WriteLine($"sky {sky.r:0.00} {sky.g:0.00} {sky.b:0.00}");
        Console.WriteLine(JsonSerializer.Serialize(told));
        return 0;
    }
}
