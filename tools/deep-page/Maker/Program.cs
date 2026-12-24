// Makes the first quarter of the city under the sea (brief 316) into one file for its page: the rock and every house as skins at two finenesses, lit once by the sky and the lamps, what grows and lies there, who lives there, the currents, and the solid itself on its grids for a body to swim against. Usage: deepmaker <file> [walk (only: can one swim into every room?)].
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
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

    static byte Small(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255);

    static float Rooted(float v) => Mathf.Sqrt(Mathf.Clamp01(v / 4f));

    sealed class Mesh
    {
        public string kind;
        public int home = -1;
        public Vector3 lo, hi;
        public readonly List<Vector3> at = new(), out_ = new();
        public readonly List<Color> colour = new();
        public readonly List<(byte stuff, byte gives)> stuff = new();
        public readonly List<int> faces = new();
        public Color[] light;

        public void Lit(DeepLight l)
        {
            light = new Color[at.Count];
            Parallel.For(0, at.Count, i =>
            {
                var lamp = l.Lamps(at[i], out_[i]);
                light[i] = new Color(l.Sky(at[i], out_[i]), Rooted(lamp.x), Rooted(lamp.y), Rooted(lamp.z));
            });
        }

        public object Write(string name)
        {
            lo = Vector3.one * 1e6f;
            hi = -lo;
            foreach (var p in at) { lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); }
            float step = Mathf.Max(hi.x - lo.x, Mathf.Max(hi.y - lo.y, hi.z - lo.z)) < 31.5f ? 2048f : 512f;
            lo = new Vector3(Mathf.Floor(lo.x * step), Mathf.Floor(lo.y * step), Mathf.Floor(lo.z * step)) / step;
            var size = Vector3.one * (65535f / step);
            hi = lo + size;
            var top = Vector3.one * -1e6f;
            foreach (var p in at) top = Vector3.Max(top, p);
            var v = new byte[at.Count * 20];
            for (int i = 0; i < at.Count; i++)
            {
                int o = i * 20;
                var q = at[i] - lo;
                for (int c = 0; c < 3; c++) BitConverter.TryWriteBytes(v.AsSpan(o + c * 2), (ushort)Mathf.RoundToInt(q[c] / size[c] * 65535f));
                v[o + 6] = stuff[i].stuff;
                v[o + 7] = stuff[i].gives;
                for (int c = 0; c < 3; c++) v[o + 8 + c] = (byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(out_[i][c], -1f, 1f) * 127f);
                v[o + 12] = Small(colour[i].r);
                v[o + 13] = Small(colour[i].g);
                v[o + 14] = Small(colour[i].b);
                v[o + 15] = Small(colour[i].a);
                var l = light == null ? new Color(1f, 0f, 0f, 0f) : light[i];
                v[o + 16] = Small(l.r);
                v[o + 17] = Small(l.g);
                v[o + 18] = Small(l.b);
                v[o + 19] = Small(l.a);
            }
            Put(name + "-v", v);
            bool wide = at.Count > 65535;
            var f = new byte[faces.Count * (wide ? 4 : 2)];
            for (int i = 0; i < faces.Count; i++)
                if (wide) BitConverter.TryWriteBytes(f.AsSpan(i * 4), (uint)faces[i]);
                else BitConverter.TryWriteBytes(f.AsSpan(i * 2), (ushort)faces[i]);
            Put(name + "-f", f);
            return new { name, kind, home, lo = new[] { lo.x, lo.y, lo.z }, size = size.x, hi = V(top), corners = at.Count, faces = faces.Count, wide };
        }
    }

    static float[] V(Vector3 v) => new[] { MathF.Round(v.x, 3), MathF.Round(v.y, 3), MathF.Round(v.z, 3) };

    static float[] C(Color c) => new[] { MathF.Round(c.r, 3), MathF.Round(c.g, 3), MathF.Round(c.b, 3) };

    static Color RockLook(Vector3 p, Vector3 n, float sand, out DeepStuff stuff)
    {
        float a = DeepSums.Mottle(p, 3.4f, 32501), b = DeepSums.Mottle(p, 1.1f, 32502), depth = -p.y;
        if (sand < 0.12f && n.y > 0.45f)
        {
            stuff = DeepStuff.Sand;
            return Color.Lerp(new Color(0.9f, 0.86f, 0.75f), new Color(0.8f, 0.76f, 0.66f), 0.5f + 0.5f * b);
        }
        stuff = DeepStuff.Rock;
        var c = Color.Lerp(new Color(0.55f, 0.52f, 0.45f), new Color(0.72f, 0.67f, 0.56f), 0.5f + 0.5f * a);
        var pink = Color.Lerp(new Color(0.6f, 0.36f, 0.45f), new Color(0.45f, 0.33f, 0.52f), 0.5f + 0.5f * DeepSums.Mottle(p, 7f, 32503));
        c = Color.Lerp(c, pink, DeepSums.Eased(0.05f, 0.45f, a + 0.6f * b) * 0.75f);
        var ochre = depth < 22f ? new Color(0.52f, 0.48f, 0.24f) : new Color(0.6f, 0.42f, 0.24f);
        c = Color.Lerp(c, ochre, DeepSums.Eased(0.1f, 0.5f, DeepSums.Mottle(p, 2.3f, 32504) + 0.4f * b) * 0.7f);
        if (n.y < -0.3f) c = Color.Lerp(c, new Color(0.62f, 0.34f, 0.22f), 0.45f * DeepSums.Eased(0f, 0.4f, b));
        bool grotto = p.z < DeepRock.Edge(p.x) - 9f && depth > 11f;
        if (grotto) c = Color.Lerp(c, new Color(0.6f, 0.57f, 0.5f), 0.6f);
        if (DeepRock.InBell(p, out _)) c = Color.Lerp(c, new Color(0.62f, 0.56f, 0.48f), 0.85f);
        return c * (0.86f + 0.2f * b);
    }

    static void Rods(Mesh m, IEnumerable<DeepHome.Rod_> rods, Func<Vector3, Vector3> to)
    {
        foreach (var r in rods)
        {
            var s = new DeepShape();
            var line = r.at.Select(to).ToArray();
            s.Tube(line, t => Mathf.Lerp(r.thick, r.tip, t) * (r.stuff == DeepStuff.Bone && r.thick > 0.08f ? 0.92f + 0.16f * Mathf.Abs(t - 0.5f) : 1f), r.thick < 0.03f ? 3 : r.thick < 0.08f ? 5 : 8, 1f, 0f, _ => 0f);
            int first = m.at.Count;
            for (int i = 0; i < s.at.Count; i++)
            {
                m.at.Add(s.at[i]);
                m.out_.Add(s.out_[i]);
                float n = DeepSums.Mottle(s.at[i], 0.5f, 32510);
                m.colour.Add(r.colour * (0.88f + 0.14f * n));
                m.stuff.Add(((byte)r.stuff, 0));
            }
            m.faces.AddRange(s.faces.Select(f => f + first));
        }
    }

    static void Cloths(Mesh m, IEnumerable<DeepHome.Cloth> cloths, Func<Vector3, Vector3> to, Func<Vector3, Vector3> turned)
    {
        foreach (var c in cloths)
        {
            Vector3 a = to(c.a), b = to(c.b), fall = turned(c.fall);
            float wide = (b - a).magnitude, long_ = fall.magnitude;
            int nx = Mathf.Clamp(Mathf.CeilToInt(wide / 0.24f), 1, 12), ny = Mathf.Clamp(Mathf.CeilToInt(long_ / 0.24f), 2, 11), first = m.at.Count;
            var n = Vector3.Cross(b - a, fall).normalized;
            bool leaf = c.stuff == DeepStuff.Kelp;
            for (int j = 0; j <= ny; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float u = i / (float)nx, v = j / (float)ny, thin = leaf ? Mathf.Min(1f, 0.5f + 2f * v) * Mathf.Min(1f, 0.12f + (1f - v) * 2.4f) : 1f;
                    var p = Vector3.Lerp(a, b, 0.5f + (u - 0.5f) * thin) + fall * v + n * ((leaf ? 0.16f * Mathf.Sin(v * 6f + a.x * 9f + a.z * 7f) : 0.1f * Mathf.Sin(u * 5f + v * 4f + a.x * 5f) + 0.045f * Mathf.Sin(u * 13f - v * 5f)) * Mathf.Min(1f, v * 1.6f));
                    m.at.Add(p);
                    m.out_.Add(n);
                    m.colour.Add(new Color(c.colour.r, c.colour.g, c.colour.b, 1f) * (0.85f + 0.15f * Mathf.Sin(u * 9f + a.z * 3f)));
                    m.stuff.Add(((byte)c.stuff, Small(c.gives * v)));
                }
            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++)
                {
                    int k = first + j * (nx + 1) + i;
                    m.faces.AddRange(new[] { k, k + 1, k + nx + 1, k + 1, k + nx + 2, k + nx + 1 });
                }
        }
    }

    static List<string> Walk(DeepField f)
    {
        var wrong = new ConcurrentBag<string>();
        const float g = 1f;
        int nx = 224, ny = 76, nz = 144;
        var seen = new bool[nx * ny * nz];
        var next = new Queue<(int, int, int)>();
        void See(int i, int j, int k)
        {
            if (i < 0 || j < 0 || k < 0 || i >= nx || j >= ny || k >= nz || seen[(k * ny + j) * nx + i]) return;
            if (f.Off(DeepRock.Lo + new Vector3(i, j, k) * g) < 0.36f) return;
            seen[(k * ny + j) * nx + i] = true;
            next.Enqueue((i, j, k));
        }
        See(74, 72, 40);
        while (next.Count > 0)
        {
            var (i, j, k) = next.Dequeue();
            See(i - 1, j, k); See(i + 1, j, k); See(i, j - 1, k); See(i, j + 1, k); See(i, j, k - 1); See(i, j, k + 1);
        }
        bool Reached(Vector3 p)
        {
            var q = (p - DeepRock.Lo) / g;
            return seen[(Mathf.Clamp(Mathf.RoundToInt(q.z), 0, nz - 1) * ny + Mathf.Clamp(Mathf.RoundToInt(q.y), 0, ny - 1)) * nx + Mathf.Clamp(Mathf.RoundToInt(q.x), 0, nx - 1)];
        }
        Parallel.For(0, f.homes.Length, h =>
        {
            var o = f.homes[h].home;
            const float s = 0.16f;
            for (int r = 0; r < o.rooms.Count; r++)
            {
                var from = o.World(o.rooms[r]);
                if (f.Off(from) < 0.3f) { wrong.Add($"{o.kind} {h} ({o.who}): room {r} is stopped up, {f.Off(from):0.00} (rock {f.Rock(from):0.00})"); continue; }
                var been = new HashSet<(int, int, int)> { (0, 0, 0) };
                var q = new Queue<(int, int, int)>(been);
                bool out_ = false;
                while (q.Count > 0 && been.Count < 500000 && !out_)
                {
                    var (i, j, k) = q.Dequeue();
                    foreach (var c in new[] { (i - 1, j, k), (i + 1, j, k), (i, j - 1, k), (i, j + 1, k), (i, j, k - 1), (i, j, k + 1) })
                    {
                        if (!been.Add(c)) continue;
                        var p = from + new Vector3(c.Item1, c.Item2, c.Item3) * s;
                        if (f.Off(p) < 0.3f) continue;
                        if (f.Homes(p, out _) > 1.2f && f.Rock(p) > 0.9f && Reached(p)) { out_ = true; break; }
                        q.Enqueue(c);
                    }
                }
                if (!out_) wrong.Add($"{o.kind} {h} ({o.who}): no way in to room {r} at {from.x:0.0},{from.y:0.0},{from.z:0.0} ({been.Count} places seen)");
            }
        });
        Parallel.For(0, f.homes.Length, h =>
        {
            for (int o = 0; o < f.homes.Length; o++)
            {
                if (o == h || (f.homes[h].home.at - f.homes[o].home.at).magnitude > 24f) continue;
                var k = f.homes[h];
                int inside = 0;
                for (int i = 0; i < k.d.Length; i += 3)
                {
                    if (k.d[i] > -0.05f) continue;
                    var p = k.home.World(k.lo + new Vector3(i % k.nx, i / k.nx % k.ny, i / k.nx / k.ny) * DeepField.Fine);
                    if (f.homes[o].At(f.homes[o].home.Local(p)) < -0.05f) inside++;
                }
                if (inside > 6 && o > h) wrong.Add($"{k.home.kind} {h} ({k.home.who}) stands in {f.homes[o].home.kind} {o} ({f.homes[o].home.who})");
            }
        });
        foreach (var l in f.town.currents.lines)
            for (int i = 0; i < l.at.Length; i++)
                if (f.Off(l.at[i]) < 0.75f) wrong.Add($"{l.name}: {f.Off(l.at[i]):0.00} m of room at {i} ({l.at[i].x:0.0},{l.at[i].y:0.0},{l.at[i].z:0.0}), home {f.Homes(l.at[i], out int w):0.0} {(w >= 0 ? f.homes[w].home.who : "")}");
        return wrong.OrderBy(x => x).ToList();
    }

    public static int Main(string[] args)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        void Say(string what) => Console.WriteLine($"{clock.Elapsed.TotalSeconds,6:0.0} s  {what}");
        var town = new DeepTown();
        var field = new DeepField(town);
        Say($"solid: {town.homes.Count} buildings, {field.rock.Length / 1000000f:0.0} M places");
        var wrong = Walk(field);
        Say($"swum: {wrong.Count} wrong");
        foreach (var w in wrong.Take(40)) Console.WriteLine("  " + w);
        if (args.Length > 1 && args[1] == "walk") return wrong.Count;
        var light = new DeepLight(field);
        var growth = new DeepGrowth(field);
        var meshes = new List<object>();
        var made = new ConcurrentBag<(string name, Mesh mesh)>();

        const int Chunk = 32;
        var chunks = new List<(int, int, int)>();
        for (int k = 0; k < (field.nz - 1 + Chunk - 1) / Chunk; k++) for (int j = 0; j < (field.ny - 1 + Chunk - 1) / Chunk; j++) for (int i = 0; i < (field.nx - 1 + Chunk - 1) / Chunk; i++) chunks.Add((i, j, k));
        Parallel.ForEach(chunks, c =>
        {
            foreach (int step in new[] { 1, 2 })
            {
                int n = Mathf.CeilToInt(Chunk / (float)step);
                var lo = DeepRock.Lo + new Vector3(c.Item1 * Chunk - step, c.Item2 * Chunk - step, c.Item3 * Chunk - step) * DeepField.Cell;
                var skin = DeepSkin.Of(step == 1 ? field.Rock : p => field.Rock(p) + 0.16f, lo, new Vector3Int32(n + 1, n + 1, n + 1), DeepField.Cell * step);
                if (skin.faces.Count == 0) continue;
                var m = new Mesh { kind = step == 1 ? "rock" : "rockfar" };
                var name_ = new int[skin.at.Count];
                Array.Fill(name_, -1);
                foreach (int f in skin.faces)
                {
                    if (name_[f] < 0)
                    {
                        name_[f] = m.at.Count;
                        var p = skin.at[f];
                        DeepRock.Off(p, out float sand);
                        m.at.Add(p);
                        m.out_.Add(skin.out_[f]);
                        m.colour.Add(RockLook(p, skin.out_[f], sand, out var stuff));
                        m.stuff.Add(((byte)stuff, 0));
                    }
                    m.faces.Add(name_[f]);
                }
                made.Add(($"{m.kind}-{c.Item1}-{c.Item2}-{c.Item3}", m));
            }
        });
        foreach (var (_, m) in made.OrderBy(x => x.name)) if (m.kind == "rock") for (int i = 0; i < m.at.Count; i++) growth.OnRock(m.at[i], m.out_[i], m.stuff[i].stuff == (byte)DeepStuff.Sand);
        Say($"rock: {made.Count(m => m.mesh.kind == "rock")} pieces, {made.Where(m => m.mesh.kind == "rock").Sum(m => m.mesh.faces.Count) / 3:n0} triangles near, {made.Where(m => m.mesh.kind == "rockfar").Sum(m => m.mesh.faces.Count) / 3:n0} far");

        var homeMeshes = new ConcurrentBag<(string name, Mesh mesh)>();
        Parallel.For(0, town.homes.Count, h =>
        {
            var o = town.homes[h];
            foreach (var (kind, step) in new[] { ("home", o.kind == DeepKind.Wreck ? 0.15f : 0.16f), ("homefar", 0.42f) })
            {
                var size = o.hi - o.lo;
                var skin = DeepSkin.Of(kind == "home" ? o.Off : p => o.Off(p) - 0.05f, o.lo, new Vector3Int32(Mathf.CeilToInt(size.x / step), Mathf.CeilToInt(size.y / step), Mathf.CeilToInt(size.z / step)), step);
                var m = new Mesh { kind = kind, home = h };
                for (int i = 0; i < skin.at.Count; i++)
                {
                    var stuff = o.Stuff(skin.at[i], out var c);
                    m.at.Add(o.World(skin.at[i]));
                    m.out_.Add(o.Turned(skin.out_[i]));
                    m.colour.Add(c);
                    m.stuff.Add(((byte)stuff, 0));
                }
                for (int i = 0; i < skin.faces.Count; i += 3)
                {
                    if (field.Rock(m.at[skin.faces[i]]) < -0.5f && field.Rock(m.at[skin.faces[i + 1]]) < -0.5f) continue;
                    m.faces.Add(skin.faces[i]);
                    m.faces.Add(skin.faces[i + 1]);
                    m.faces.Add(skin.faces[i + 2]);
                }
                if (kind == "home" && o.kind != DeepKind.Stall) lock (growth) for (int i = 0; i < skin.at.Count; i++) growth.OnHome(o, skin.at[i], skin.out_[i]);
                Rods(m, kind == "home" ? o.rods : o.rods.Where(r => r.thick > 0.08f), o.World);
                homeMeshes.Add(($"{kind}-{h:00}", m));
            }
            var cloth = new Mesh { kind = "cloth", home = h };
            Cloths(cloth, o.cloths, o.World, o.Turned);
            if (cloth.at.Count > 0) homeMeshes.Add(($"cloth-{h:00}", cloth));
        });
        foreach (var cell in town.rods.GroupBy(r => (Mathf.FloorToInt(r.at[0].x / 32f), Mathf.FloorToInt(r.at[0].z / 32f), r.at[0].y < -20f)))
        {
            var m = new Mesh { kind = "rods" };
            Rods(m, cell, p => p);
            homeMeshes.Add(($"rods-{cell.Key}", m));
        }
        foreach (var cell in town.cloths.GroupBy(r => (Mathf.FloorToInt(r.a.x / 32f), Mathf.FloorToInt(r.a.z / 32f), r.a.y < -20f)))
        {
            var m = new Mesh { kind = "cloth" };
            Cloths(m, cell, p => p, p => p);
            homeMeshes.Add(($"cloth-{cell.Key}", m));
        }
        Say($"homes: {homeMeshes.Where(m => m.mesh.kind == "home").Sum(m => m.mesh.faces.Count) / 3:n0} triangles near, {homeMeshes.Where(m => m.mesh.kind == "homefar").Sum(m => m.mesh.faces.Count) / 3:n0} far, {homeMeshes.Where(m => m.mesh.kind == "cloth").Sum(m => m.mesh.faces.Count) / 3:n0} of cloth");
        foreach (var (name, m) in made.Concat(homeMeshes).OrderBy(x => x.name))
        {
            m.Lit(light);
            meshes.Add(m.Write(name));
        }
        Say($"lit by {light.lamps.Count} lamps");

        growth.Banks();
        growth.Gardens();
        var things = growth.things;
        void Lay(DeepHome.Good g, Func<Vector3, Vector3> to, float yaw) => things.Add(new DeepThing { shape = g.shape, at = to(g.at), up = Vector3.up, turn = g.turn + yaw, size = g.size, colour = g.colour });
        foreach (var g in town.goods) Lay(g, p => p, 0f);
        foreach (var h in town.homes) foreach (var g in h.goods) Lay(g, h.World, h.yaw);
        foreach (var (at, lit) in light.lamps)
        {
            var c = lit.x > lit.z ? new Color(1f, 0.5f, 0.2f) : new Color(0.35f, 0.95f, 0.85f);
            things.Add(new DeepThing { shape = "lamp", at = at, up = Vector3.up, size = 1f, colour = c, turn = at.x * 50f });
            things.Add(new DeepThing { shape = "cage", at = at, up = Vector3.up, size = 1f, colour = DeepTown.Pale, turn = at.x * 50f });
        }
        var shapes = new List<object>();
        var all = DeepShapes.All();
        foreach (var (name, near, far) in all)
        {
            var parts = new List<object>();
            foreach (var (level, s) in new[] { ("near", near), ("far", far) })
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
            var mine = things.Where(t => t.shape == name).ToArray();
            var many = name == "kelp" ? growth.kelp.Count : mine.Length;
            var data = new float[many * 14];
            Parallel.For(0, many, i =>
            {
                var t = name == "kelp" ? new DeepThing { at = growth.kelp[i].at, up = Vector3.up, size = growth.kelp[i].high, turn = growth.kelp[i].turn, colour = i % 4 == 0 ? DeepTown.Gold : DeepTown.Olive } : mine[i];
                var lean = name == "kelp" ? growth.kelp[i].lean : t.up;
                var over = t.at + t.up * Mathf.Min(0.45f, t.size * 0.5f + 0.1f) + (name == "kelp" ? Vector3.up : Vector3.zero);
                var lamp = name is "lamp" or "cage" ? Vector3.one * 0.6f : light.Lamps(over, t.up, true);
                float sky = light.Sky(over, t.up);
                float[] o = { t.at.x, t.at.y, t.at.z, t.size, lean.x, lean.y, lean.z, t.turn * Mathf.Deg2Rad, t.colour.r, t.colour.g, t.colour.b, sky, 0f, 0f };
                o[12] = Mathf.Floor(Rooted(lamp.x) * 255f) + Mathf.Floor(Rooted(lamp.y) * 255f) * 256f;
                o[13] = Mathf.Floor(Rooted(lamp.z) * 255f);
                o.CopyTo(data, i * 14);
            });
            Put($"things-{name}", Raw(data));
            shapes.Add(new { name, near = parts[0], far = parts[1], many });
        }
        Say($"growth: {things.Count:n0} things, {growth.kelp.Count:n0} kelp");

        var poses = DeepFolk.Poses();
        var folk = new object[poses.Count];
        var souls = DeepLives.All(field);
        var laid = new (DeepSkin near, DeepSkin far)[poses.Count];
        Parallel.For(0, poses.Count, i =>
        {
            DeepSkin At(float step)
            {
                var lo = new Vector3(-0.85f, -1.45f, -1.65f);
                if (poses[i].name != "swims") lo.z = -0.75f;
                if (poses[i].name == "sleeps") lo = new Vector3(-1.45f, -0.4f, -0.4f);
                var hi = poses[i].name == "swims" ? new Vector3(0.85f, 0.6f, 1.25f) : poses[i].name == "sleeps" ? new Vector3(0.95f, 0.6f, 0.75f) : new Vector3(0.85f, 1.15f, 1.15f);
                var n = (hi - lo) / step;
                return DeepSkin.Of(poses[i].Off, lo, new Vector3Int32((int)n.x, (int)n.y, (int)n.z), step);
            }
            laid[i] = (At(0.017f), At(0.036f));
        });
        for (int i = 0; i < poses.Count; i++)
        {
            var families = souls.Where(s => s.pose == poses[i].name).Select(s => s.family % (poses[i].ours ? 2 : 5)).Distinct().OrderBy(x => x).ToArray();
            var parts = new List<object>();
            foreach (var (level, s) in new[] { ("near", laid[i].near), ("far", laid[i].far) })
            {
                Put($"folk-{i}-{level}-v", Raw(s.at.SelectMany((p, k) => new[] { p.x, p.y, p.z, s.out_[k].x, s.out_[k].y, s.out_[k].z }).ToArray()));
                Put($"folk-{i}-{level}-f", Raw(s.faces.Select(f => (uint)f).ToArray()));
                foreach (int fam in families)
                    Put($"folk-{i}-{level}-c{fam}", s.at.SelectMany((p, k) =>
                    {
                        var stuff = poses[i].Stuff(p, s.out_[k], fam, out var c);
                        return new[] { Small(c.r), Small(c.g), Small(c.b), (byte)stuff };
                    }).ToArray());
                parts.Add(new { corners = s.at.Count, faces = s.faces.Count });
            }
            folk[i] = new { poses[i].name, poses[i].ours, families, near = parts[0], far = parts[1] };
        }
        Say($"people: {souls.Count}, {laid.Average(l => l.near.faces.Count) / 3:n0} triangles near");

        const float Big = 2.5f;
        int bx = Mathf.CeilToInt((DeepRock.Hi.x - DeepRock.Lo.x) / Big), by = Mathf.CeilToInt((0f - DeepRock.Lo.y) / Big), bz = Mathf.CeilToInt((DeepRock.Hi.z - DeepRock.Lo.z) / Big);
        var air = new byte[bx * by * bz * 4];
        Parallel.For(0, bz, k =>
        {
            for (int j = 0; j < by; j++)
                for (int i = 0; i < bx; i++)
                {
                    var p = DeepRock.Lo + new Vector3(i + 0.5f, j + 0.5f, k + 0.5f) * Big;
                    float d = field.Rock(p);
                    int o = ((k * by + j) * bx + i) * 4;
                    if (d < -1.6f) continue;
                    if (d < 0.2f)
                    {
                        const float e = 0.6f;
                        var n = new Vector3(field.Rock(p + Vector3.right * e) - field.Rock(p - Vector3.right * e), field.Rock(p + Vector3.up * e) - field.Rock(p - Vector3.up * e), field.Rock(p + Vector3.forward * e) - field.Rock(p - Vector3.forward * e)).normalized;
                        p += n * (0.5f - d);
                    }
                    var l = light.Lamps(p, Vector3.up, true);
                    air[o] = Small(Rooted(l.x));
                    air[o + 1] = Small(Rooted(l.y));
                    air[o + 2] = Small(Rooted(l.z));
                    air[o + 3] = Small(light.Sky(p, Vector3.up));
                }
        });
        Put("air", air);
        Put("solid", field.rock.Select(d => (byte)(sbyte)Mathf.Clamp(Mathf.RoundToInt(d * 40f), -127, 127)).ToArray());
        for (int h = 0; h < field.homes.Length; h++) Put($"solid-{h}", field.homes[h].d.Select(d => (byte)(sbyte)Mathf.Clamp(Mathf.RoundToInt(d * 100f), -127, 127)).ToArray());
        foreach (var l in town.currents.lines) Put($"line-{l.name}", Raw(l.at.SelectMany(p => new[] { p.x, p.y, p.z }).ToArray()));
        Say("the solid and the water kept");

        var facts = new
        {
            meshes,
            shapes,
            folk,
            souls = souls.Select(s =>
            {
                var over = s.at + Vector3.up * 0.3f;
                var lamp = light.Lamps(over, Vector3.up, true);
                return new { pose = poses.FindIndex(p => p.name == s.pose), s.family, at = V(s.at), s.turn, s.size, sky = MathF.Round(light.Sky(over, Vector3.up), 3), lamp = V(lamp) };
            }),
            lamps = light.lamps.Select(l => new { at = V(l.at), light = V(l.light) }),
            homes = field.homes.Select(k => new { kind = k.home.kind.ToString(), k.home.who, at = V(k.home.at), k.home.yaw, lo = V(k.lo), n = new[] { k.nx, k.ny, k.nz }, rooms = k.home.rooms.Select(r => V(k.home.World(r))), doors = k.home.holes.Where(o => o.wide > 0.5f).Select(o => new { at = V(k.home.World(o.at)), way = V(k.home.Turned(o.way)) }), low = V(k.home.lo), high = V(k.home.hi) }),
            pens = town.pens.Select(p => new { at = V(p.at), p.wide, p.high }),
            bells = new[] { true, false }.Select(u => new { at = V(DeepRock.BellAt(u)), wide = DeepRock.BellWide(u) }),
            lines = town.currents.lines.Select(l => new { l.name, l.long_, many = l.at.Length }),
            solid = new { lo = V(DeepRock.Lo), n = new[] { field.nx, field.ny, field.nz }, cell = DeepField.Cell, fine = DeepField.Fine },
            air = new { lo = V(DeepRock.Lo), n = new[] { bx, by, bz }, cell = Big },
            water = new { falls = V(DeepWater.FallsDown), takes = V(DeepWater.TakesAlong), clearer = DeepWater.Clearer },
            current = new { pace = DeepCurrents.Pace, wide = DeepCurrents.Wide },
            edge = Enumerable.Range(0, 225).Select(i => MathF.Round(DeepRock.Edge(DeepRock.Lo.x + i), 2)),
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
