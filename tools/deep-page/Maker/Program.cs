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

    static byte Coarse(float v, int by) => (byte)Mathf.Min(255 / by * by, Mathf.RoundToInt(Mathf.Clamp01(v) * 255f / by) * by);

    static float Rooted(float v) => Mathf.Sqrt(Mathf.Clamp01(v / 4f));

    sealed class Mesh
    {
        public string kind;
        public int home = -1;
        public bool alone;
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
                bool thin = stuff[i].stuff is (byte)DeepStuff.Silk or (byte)DeepStuff.Kelp or (byte)DeepStuff.Net;
                var n = thin ? Vector3.up : out_[i];
                var p = kind == "rockfar" ? at[i] + n * 0.35f : at[i];
                var lamp = l.Lamps(p, n, thin);
                light[i] = new Color(l.Sky(p, n), Rooted(lamp.x), Rooted(lamp.y), Rooted(lamp.z));
            });
        }

        public object Write(string name, Sight sight)
        {
            var boxes = new HashSet<int>();
            if (sight != null) foreach (var p in at) boxes.Add(sight.Of(p));
            foreach (int b in boxes) sight.held[b] = true;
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
                v[o + 12] = stuff[i].stuff == (byte)DeepStuff.Net ? Small(colour[i].r) : Coarse(colour[i].r, 5);
                v[o + 13] = stuff[i].stuff == (byte)DeepStuff.Net ? Small(colour[i].g) : Coarse(colour[i].g, 5);
                v[o + 14] = stuff[i].stuff == (byte)DeepStuff.Net ? Small(colour[i].b) : Coarse(colour[i].b, 5);
                v[o + 15] = Small(colour[i].a);
                var l = light == null ? new Color(1f, 0f, 0f, 0f) : light[i];
                v[o + 16] = Coarse(l.r, 3);
                v[o + 17] = Coarse(l.g, 3);
                v[o + 18] = Coarse(l.b, 3);
                v[o + 19] = Coarse(l.a, 3);
            }
            Put(name + "-v", v);
            bool wide = at.Count > 65535;
            var f = new byte[faces.Count * (wide ? 4 : 2)];
            for (int i = 0; i < faces.Count; i++)
                if (wide) BitConverter.TryWriteBytes(f.AsSpan(i * 4), (uint)faces[i]);
                else BitConverter.TryWriteBytes(f.AsSpan(i * 2), (ushort)faces[i]);
            Put(name + "-f", f);
            return new { name, kind, home, alone, lo = new[] { lo.x, lo.y, lo.z }, size = size.x, hi = V(top), corners = at.Count, faces = faces.Count, wide, boxes = boxes.OrderBy(b => b) };
        }
    }

    static float[] V(Vector3 v) => new[] { MathF.Round(v.x, 3), MathF.Round(v.y, 3), MathF.Round(v.z, 3) };

    static float[] C(Color c) => new[] { MathF.Round(c.r, 3), MathF.Round(c.g, 3), MathF.Round(c.b, 3) };

    static float Worn(DeepTown town, Vector3 p, float grit)
    {
        float off = 9f;
        if (p.y > -12f)
        {
            town.currents.Nearest(p + Vector3.up * 2.6f, out off);
            off -= 0.8f;
        }
        else if (p.z < DeepRock.Edge(p.x) - 9f)
            foreach (var h in town.homes)
            {
                if (h.away || h.kind == DeepKind.Bell || Mathf.Abs(h.at.y - p.y) > 6f) continue;
                Vector3 a = new(9f, p.y, -37f), b = new(h.at.x, p.y, h.at.z);
                off = Mathf.Min(off, (p - a - (b - a) * DeepSums.Along(p, a, b)).magnitude);
            }
        float worn = DeepSums.Eased(1.7f, 0.7f, off + 0.45f * grit), bank = DeepSums.Eased(1.1f, 1.8f, off) * DeepSums.Eased(3.4f, 2f, off);
        return 0.9f + 0.32f * worn - 0.2f * bank * (0.6f + 0.4f * grit);
    }

    static Color RockLook(DeepTown town, Vector3 p, Vector3 n, float sand, out DeepStuff stuff)
    {
        float a = DeepSums.Mottle(p, 3.4f, 32501), b = DeepSums.Mottle(p, 1.1f, 32502), depth = -p.y;
        if (sand < 0.12f && n.y > 0.45f)
        {
            stuff = DeepStuff.Sand;
            return Color.Lerp(new Color(0.8f, 0.75f, 0.63f), new Color(0.58f, 0.53f, 0.43f), 0.5f + 0.35f * b + 0.45f * a) * Worn(town, p, b);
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

    static void Rods(Mesh m, IEnumerable<DeepHome.Rod_> rods, Func<Vector3, Vector3> to, int round = 10)
    {
        foreach (var r in rods)
        {
            var s = new DeepShape();
            var line = r.at.Where((_, i) => round > 4 || i % 2 == 0 || i == r.at.Length - 1).Select(to).ToArray();
            s.Tube(line, t => Mathf.Lerp(r.thick, r.tip, t) * (r.stuff == DeepStuff.Bone && r.thick > 0.08f ? (0.9f + 0.22f * Mathf.Abs(t - 0.5f)) * (1f + 0.16f * GorgeNoise.Along(t * 11f + line[0].x * 3f, 32511)) : 1f), r.thick < 0.03f ? 3 : r.thick < 0.08f ? Mathf.Min(round, 6) : r.thick > 0.4f ? round + 2 : round, 1f, 0f, t => r.gives * t);
            int first = m.at.Count;
            for (int i = 0; i < s.at.Count; i++)
            {
                m.at.Add(s.at[i]);
                m.out_.Add(s.out_[i]);
                float n = DeepSums.Mottle(s.at[i], 0.5f, 32510);
                var c = r.colour * (0.84f + 0.18f * n);
                float crust = r.stuff == DeepStuff.Bone && r.thick > 0.08f ? DeepSums.Eased(0.12f, 0.42f, DeepSums.Mottle(s.at[i], 0.9f, 32512) + 0.4f * n) : 0f;
                m.colour.Add(Color.Lerp(c, DeepSums.Mottle(s.at[i], 2.3f, 32513) > 0f ? new Color(0.6f, 0.42f, 0.44f) : new Color(0.5f, 0.5f, 0.3f), crust * 0.8f));
                m.stuff.Add(((byte)r.stuff, Small(s.tint[i].b)));
            }
            m.faces.AddRange(s.faces.Select(f => f + first));
        }
    }

    static void Panes(Mesh m, DeepHome h)
    {
        const int round = 14;
        foreach (var (at, way, wide, lit) in h.panes)
        {
            var side = Vector3.Cross(Vector3.up, way).normalized;
            var up = Vector3.Cross(way, side);
            int first = m.at.Count;
            for (int i = 0; i <= round; i++)
            {
                float a = i * 2f * Mathf.PI / round;
                m.at.Add(h.World(at + (i == round ? Vector3.zero : (side * Mathf.Cos(a) + up * Mathf.Sin(a)) * wide)));
                m.out_.Add(h.Turned(way));
                m.colour.Add(lit ? new Color(0.46f, 0.3f, 0.13f) * (i == round ? 1.12f : 0.86f) : new Color(0.1f, 0.16f, 0.17f));
                m.stuff.Add(((byte)DeepStuff.Glow, 0));
            }
            for (int i = 0; i < round; i++) m.faces.AddRange(new[] { first + round, first + i, first + (i + 1) % round });
        }
    }

    static Mesh BellMesh()
    {
        var m = new Mesh { kind = "divingbell", light = null };
        var light = new List<Color>();
        foreach (var part in DivingBell.Parts())
        {
            int first = m.at.Count;
            for (int i = 0; i < part.shape.at.Count; i++)
            {
                Vector3 p = part.shape.at[i], n = part.shape.out_[i];
                m.at.Add(p);
                m.out_.Add(n);
                var c = part.colour;
                c.a = part.inside ? 0f : 1f;
                m.colour.Add(c);
                m.stuff.Add(((byte)part.stuff, 0));
                light.Add(DivingBell.LightOn(p, n, part.inside));
            }
            m.faces.AddRange(part.shape.faces.Select(f => f + first));
        }
        m.light = light.ToArray();
        return m;
    }

    static Mesh ShipMesh()
    {
        var m = new Mesh { kind = "ship" };
        var skin = DeepSkin.Of(DivingBell.Hull, new Vector3(-9.6f, -2.6f, -3f), new Vector3Int32(80, 14, 26), 0.24f);
        for (int i = 0; i < skin.at.Count; i++)
        {
            var p = skin.at[i];
            m.at.Add(p);
            m.out_.Add(skin.out_[i]);
            float weed = DeepSums.Eased(0f, 0.5f, DeepSums.Mottle(p, 0.9f, 33001));
            m.colour.Add(Color.Lerp(new Color(0.4f, 0.27f, 0.17f), new Color(0.3f, 0.36f, 0.2f), weed * 0.7f));
            m.stuff.Add(((byte)DeepStuff.Oak, 0));
        }
        m.faces.AddRange(skin.faces);
        m.light = skin.out_.Select(n => new Color(0.42f + 0.2f * n.y, 0f, 0f, 0f)).ToArray();
        return m;
    }

    static void Cloths(Mesh m, IEnumerable<DeepHome.Cloth> cloths, Func<Vector3, Vector3> to, Func<Vector3, Vector3> turned)
    {
        foreach (var c in cloths)
        {
            Vector3 a = to(c.a), b = to(c.b), fall = turned(c.fall);
            float wide = (b - a).magnitude, long_ = fall.magnitude;
            int nx = Mathf.Clamp(Mathf.CeilToInt(wide / 0.24f), 2, 12), ny = Mathf.Clamp(Mathf.CeilToInt(long_ / 0.24f), 2, 11), first = m.at.Count;
            var n = Vector3.Cross(b - a, fall).normalized;
            bool leaf = c.stuff == DeepStuff.Kelp;
            for (int j = 0; j <= ny; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float u = i / (float)nx, v = j / (float)ny, thin = leaf ? Mathf.Min(1f, 0.5f + 2f * v) * Mathf.Min(1f, 0.12f + (1f - v) * 2.4f) : 1f;
                    var p = Vector3.Lerp(a, b, 0.5f + (u - 0.5f) * thin) + fall * v + n * ((leaf ? 0.16f * Mathf.Sin(v * 6f + a.x * 9f + a.z * 7f) : 0.1f * Mathf.Sin(u * 5f + v * 4f + a.x * 5f) + 0.045f * Mathf.Sin(u * 13f - v * 5f)) * Mathf.Min(1f, v * 1.6f) * (c.stuff == DeepStuff.Net ? Mathf.Sin(Mathf.PI * u) : 1f));
                    m.at.Add(p);
                    m.out_.Add(n);
                    var hue = c.colour * (0.85f + 0.15f * Mathf.Sin(u * 9f + a.z * 3f)) * (leaf ? 1.1f - 0.35f * Mathf.Abs(u - 0.5f) * 2f : 1f);
                    hue.a = Mathf.Clamp01(Mathf.Min(Mathf.Min(u, 1f - u) * wide * (leaf ? 26f : 5f), (1f - v) * long_ * 3f));
                    if (c.stuff == DeepStuff.Net) hue = new Color(u * Mathf.Round(wide * 3.2f) / 3.2f / 6f, v * long_ / 6f, 0f, hue.a);
                    m.colour.Add(hue);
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
        var light = new DeepLight(field);
        var sight = new Sight(field);
        var growth = new DeepGrowth(field);
        var meshes = new List<object>();
        var made = new ConcurrentBag<(string name, Mesh mesh)>();

        const int Chunk = 32;
        var chunks = new List<(int, int, int)>();
        for (int k = 0; k < (field.nz - 1 + Chunk - 1) / Chunk; k++) for (int j = 0; j < (field.ny - 1 + Chunk - 1) / Chunk; j++) for (int i = 0; i < (field.nx - 1 + Chunk - 1) / Chunk; i++) chunks.Add((i, j, k));
        Parallel.ForEach(chunks, c =>
        {
            bool alone = DeepRock.Lo.x + (c.Item1 + 1) * Chunk * DeepField.Cell <= -70f || DeepRock.Lo.x + c.Item1 * Chunk * DeepField.Cell >= 104f || DeepRock.Lo.y + (c.Item2 + 1) * Chunk * DeepField.Cell <= -60f;
            foreach (int step in alone ? new[] { 2 } : new[] { 1, 2 })
            {
                int n = Mathf.CeilToInt(Chunk / (float)step);
                var lo = DeepRock.Lo + new Vector3(c.Item1 * Chunk - step, c.Item2 * Chunk - step, c.Item3 * Chunk - step) * DeepField.Cell;
                var skin = DeepSkin.Of(step == 1 ? field.Rock : p => field.Rock(p) + 0.16f, lo, new Vector3Int32(n + 1, n + 1, n + 1), DeepField.Cell * step);
                if (skin.faces.Count == 0) continue;
                var m = new Mesh { kind = step == 1 ? "rock" : "rockfar", alone = alone };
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
                        m.colour.Add(RockLook(town, p, skin.out_[f], sand, out var stuff));
                        m.stuff.Add(((byte)stuff, 0));
                    }
                    m.faces.Add(name_[f]);
                }
                made.Add(($"{m.kind}-{c.Item1}-{c.Item2}-{c.Item3}", m));
            }
        });
        foreach (var (_, m) in made.OrderBy(x => x.name)) if (m.kind == "rock" || m.alone) for (int i = 0; i < m.at.Count; i++) growth.OnRock(m.at[i], m.out_[i], m.stuff[i].stuff == (byte)DeepStuff.Sand);
        Say($"rock: {made.Count(m => m.mesh.kind == "rock")} pieces, {made.Where(m => m.mesh.kind == "rock").Sum(m => m.mesh.faces.Count) / 3:n0} triangles near, {made.Where(m => m.mesh.kind == "rockfar").Sum(m => m.mesh.faces.Count) / 3:n0} far");

        var homeMeshes = new ConcurrentBag<(string name, Mesh mesh)>();
        Parallel.For(0, town.homes.Count, h =>
        {
            var o = town.homes[h];
            foreach (var (kind, step) in new[] { ("home", o.kind == DeepKind.Wreck ? 0.162f : 0.165f), ("homemid", o.hull != null ? 0.21f : 0.28f), ("homefar", o.hull != null ? 0.32f : 0.46f) })
            {
                if (o.away && kind == "home") continue;
                var size = o.hi - o.lo;
                var skin = DeepSkin.Of(kind == "home" ? o.Off : kind == "homemid" ? p => o.Off(p) - 0.085f : p => o.Off(p) - 0.13f, o.lo, new Vector3Int32(Mathf.CeilToInt(size.x / step), Mathf.CeilToInt(size.y / step), Mathf.CeilToInt(size.z / step)), step);
                var m = new Mesh { kind = kind, home = h, alone = o.away };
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
                if (kind == (o.away ? "homemid" : "home") && o.kind is not (DeepKind.Stall or DeepKind.Bell)) lock (growth) for (int i = 0; i < skin.at.Count; i++) growth.OnHome(o, skin.at[i], skin.out_[i]);
                Rods(m, kind != "homefar" ? o.rods : o.rods.Where(r => r.thick > 0.08f), o.World, kind == "home" ? 8 : kind == "homemid" ? 6 : 4);
                Panes(m, o);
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
            meshes.Add(m.Write(name, sight));
        }
        meshes.Add(BellMesh().Write("divingbell", null));
        meshes.Add(ShipMesh().Write("ship", null));
        Say($"lit by {light.lamps.Count} lamps");

        growth.Banks();
        growth.Road();
        growth.RoundTheCorner();
        growth.Gardens();
        var things = growth.things;
        void Lay(DeepHome.Good g, Func<Vector3, Vector3> to, float yaw) => things.Add(new DeepThing { shape = g.shape, at = to(g.at), up = Vector3.up, turn = g.turn + yaw, size = g.size, colour = g.colour, gives = g.gives });
        foreach (var g in town.goods) Lay(g, p => p, 0f);
        foreach (var h in town.homes) foreach (var g in h.goods) Lay(g, h.World, h.yaw);
        foreach (var (at, lit) in light.lamps)
        {
            var c = lit.x > lit.z ? new Color(1f, 0.5f, 0.2f) : new Color(0.35f, 0.95f, 0.85f);
            things.Add(new DeepThing { shape = "lamp", at = at, up = Vector3.up, size = 1f, colour = c, turn = at.x * 50f });
            things.Add(new DeepThing { shape = "cage", at = at, up = Vector3.up, size = 1f, colour = DeepTown.Pale, turn = at.x * 50f });
        }
        growth.kelp.Sort((a, b) => sight.Of(a.at).CompareTo(sight.Of(b.at)));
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
            var mine = things.Where(t => t.shape == name).OrderBy(t => sight.Of(t.at)).ToArray();
            var many = name == "kelp" ? growth.kelp.Count : mine.Length;
            var where = (name == "kelp" ? growth.kelp.Select(k => k.at) : mine.Select(t => t.at)).Select(sight.Of).ToArray();
            var cells = new List<int>();
            for (int i = 0; i < where.Length; i++)
            {
                sight.held[where[i]] = true;
                if (i == 0 || where[i] != where[i - 1]) cells.AddRange(new[] { where[i], i });
            }
            var data = new float[many * 14];
            Parallel.For(0, many, i =>
            {
                var t = name == "kelp" ? new DeepThing { at = growth.kelp[i].at, up = Vector3.up, size = growth.kelp[i].high, turn = growth.kelp[i].turn, colour = i % 4 == 0 ? DeepTown.Gold : DeepTown.Olive } : mine[i];
                var lean = name == "kelp" ? growth.kelp[i].lean : t.up.normalized * (1f + t.gives);
                var over = t.at + t.up * Mathf.Min(0.45f, t.size * 0.5f + 0.1f) + (name == "kelp" ? Vector3.up : Vector3.zero);
                var lamp = name is "lamp" or "cage" ? Vector3.one * 0.6f : light.Lamps(over, t.up, true);
                float sky = light.Sky(over, t.up);
                float[] o = { t.at.x, t.at.y, t.at.z, t.size, lean.x, lean.y, lean.z, t.turn * Mathf.Deg2Rad, t.colour.r, t.colour.g, t.colour.b, sky, 0f, 0f };
                o[12] = Mathf.Floor(Rooted(lamp.x) * 255f) + Mathf.Floor(Rooted(lamp.y) * 255f) * 256f;
                o[13] = Mathf.Floor(Rooted(lamp.z) * 255f);
                o.CopyTo(data, i * 14);
            });
            Put($"things-{name}", Raw(data));
            shapes.Add(new { name, near = parts[0], far = parts[1], speck = parts[2], many, cells });
        }
        Say($"growth: {things.Count:n0} things, {growth.kelp.Count:n0} kelp");

        var souls = DeepLives.All(field);
        Say($"people: {souls.Count}");

        Put("sight", sight.Told(out int from, out float share));
        Say($"sight: from {from} boxes, {share:0%} of what there is");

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
        Put("toair", Airward.Of(field, new Vector3Int32(bx, by, bz), Big, out float most));
        Say($"air: at most {most:0} m from anywhere one can be");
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
            air = new { lo = V(DeepRock.Lo), n = new[] { bx, by, bz }, cell = Big },
            sight = new { n = new[] { sight.nx, sight.ny, sight.nz }, wide = (sight.nx * sight.ny * sight.nz + 7) / 8, box = Sight.Box },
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
