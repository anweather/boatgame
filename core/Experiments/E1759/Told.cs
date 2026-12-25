// What the page is given (#1759): the island's ground and which of it the broken cliffs leave out, the cliffs' skin a chunk at a time, finer near the five places, today's rocks as the game makes them, the one rock's forms and where each stands.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using UnityEngine;

public static class Told
{
    public sealed class Place
    {
        public string key;
        public Vector2 at;
        public float reach;
    }

    static byte Way(float v) => (byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 127f);

    static byte Share(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    static void V(BinaryWriter w, Vector3 v)
    {
        w.Write(v.x);
        w.Write(v.y);
        w.Write(v.z);
    }

    static void W(BinaryWriter w, Vector3 v)
    {
        w.Write(Way(v.x));
        w.Write(Way(v.y));
        w.Write(Way(v.z));
        w.Write((byte)0);
    }

    static float Off(CliffKey k, IEnumerable<Place> places) => places.Min(p =>
    {
        var lo = k.Lo;
        float x = Mathf.Max(0f, Mathf.Max(lo.x - p.at.x, p.at.x - lo.x - k.Size)), z = Mathf.Max(0f, Mathf.Max(lo.z - p.at.y, p.at.y - lo.z - k.Size));
        return Mathf.Sqrt(x * x + z * z) - p.reach;
    });

    static readonly float[] Within = { float.MaxValue, 260f, 75f, 14f };

    public static object Cliffs(string folder, Isle isle, Place[] places, Func<Vector2, bool> spared)
    {
        var chosen = new List<CliffKey>();
        var exists = Enumerable.Range(0, 4).Select(l => isle.rock.Chunks.At(l).ToHashSet()).ToArray();
        void Choose(CliffKey k)
        {
            if (k.level < 3 && Off(k, places) < Within[k.level + 1])
            {
                for (int c = 0; c < 8; c++) if (exists[k.level + 1].Contains(k.Finer(c))) Choose(k.Finer(c));
                return;
            }
            chosen.Add(k);
        }
        foreach (var k in exists[0]) Choose(k);
        var made = new CliffPiece[chosen.Count];
        Parallel.For(0, made.Length, k => BrokenCliffsStep.Work(isle.island.plan, isle.rock, chosen[k], out made[k]));
        var said = new List<object>();
        int corners = 0, tris = 0;
        using var a = new BinaryWriter(File.Create(Path.Combine(folder, "cliffs.bin")));
        using var b = new BinaryWriter(File.Create(Path.Combine(folder, "cliffs-tris.bin")));
        for (int k = 0; k < made.Length; k++)
            foreach (bool turf in new[] { false, true })
                foreach (bool own in new[] { false, true })
                {
                    var part = turf ? made[k].ground : made[k].rock;
                    if (part == null || part.corners == null || part.corners.Length == 0) continue;
                    var kept = new List<int>();
                    for (int t = 0; t < part.tris.Length; t += 3)
                    {
                        var m = (part.corners[part.tris[t]].at + part.corners[part.tris[t + 1]].at + part.corners[part.tris[t + 2]].at) / 3f;
                        if (spared(new Vector2(m.x, m.z)) == own) for (int c = 0; c < 3; c++) kept.Add(part.tris[t + c]);
                    }
                    if (kept.Count == 0) continue;
                    var place = new Dictionary<int, int>();
                    Vector3 lo = Vector3.one * 1e9f, hi = -lo;
                    foreach (int v in kept)
                    {
                        if (!place.TryGetValue(v, out int to))
                        {
                            place[v] = to = place.Count;
                            var c = part.corners[v];
                            V(a, c.at);
                            W(a, new Vector3(c.way.r - 127.5f, c.way.g - 127.5f, c.way.b - 127.5f).normalized);
                            a.Write(c.look.r);
                            a.Write(c.look.g);
                            a.Write(c.look.b);
                            a.Write(c.look.a);
                            lo = Vector3.Min(lo, c.at);
                            hi = Vector3.Max(hi, c.at);
                        }
                        b.Write((uint)(corners + to));
                    }
                    said.Add(new { turf, own, first = tris, count = kept.Count, lo = new[] { lo.x, lo.y, lo.z }, hi = new[] { hi.x, hi.y, hi.z } });
                    corners += place.Count;
                    tris += kept.Count;
                }
        Console.WriteLine($"cliffs: {chosen.Count} chunks, {tris / 3} triangles");
        return said;
    }

    public static object Ground(string folder, Isle isle)
    {
        var i = isle.island;
        int x0 = i.n, x1 = 0, z0 = i.n, z1 = 0;
        for (int k = 0; k < i.heights.Length; k++)
        {
            if (i.heights[k] < -4f) continue;
            x0 = Mathf.Min(x0, k % i.n);
            x1 = Mathf.Max(x1, k % i.n);
            z0 = Mathf.Min(z0, k / i.n);
            z1 = Mathf.Max(z1, k / i.n);
        }
        int wide = x1 - x0 + 1, deep = z1 - z0 + 1;
        using var a = new BinaryWriter(File.Create(Path.Combine(folder, "ground.bin")));
        using var b = new BinaryWriter(File.Create(Path.Combine(folder, "hole.bin")));
        for (int z = z0; z <= z1; z++)
            for (int x = x0; x <= x1; x++) a.Write(i.heights[z * i.n + x]);
        for (int z = z0; z <= z1; z++)
            for (int x = x0; x <= x1; x++) b.Write((byte)(x < i.n - 1 && z < i.n - 1 && isle.rock.Hole(x, z) ? 1 : 0));
        var stands = new float[wide * deep];
        Parallel.For(0, deep, j =>
        {
            for (int k = 0; k < wide; k++)
            {
                var p = new Vector2((x0 + k) * i.step - i.plan.half, (z0 + j) * i.step - i.plan.half);
                stands[j * wide + k] = Five.OwnCliff(p) || !isle.cliffs.InHole(p.x, p.y) ? i.heights[(z0 + j) * i.n + x0 + k] : isle.rock.StandsAt(p.x, p.y);
            }
        });
        using var c = new BinaryWriter(File.Create(Path.Combine(folder, "stands.bin")));
        foreach (float h in stands) c.Write(h);
        return new { wide, deep, i.step, x = x0 * i.step - i.plan.half, z = z0 * i.step - i.plan.half };
    }

    public static object Today(string folder, Isle isle, Place[] places)
    {
        var m = isle.rocks;
        using var a = new BinaryWriter(File.Create(Path.Combine(folder, "today.bin")));
        var said = new List<object>();
        int first = 0;
        foreach (var square in m.rocks.Where(r => places.Any(p => (new Vector2(r.at.x, r.at.z) - p.at).magnitude < 420f)).GroupBy(r => (Mathf.FloorToInt(r.at.x / 64f), Mathf.FloorToInt(r.at.z / 64f))))
        {
            Vector3 lo = Vector3.one * 1e9f, hi = -lo;
            int count = 0;
            foreach (var r in square)
                for (int k = r.first; k < r.first + r.count; k++, count++)
                {
                    V(a, m.verts[k]);
                    W(a, m.normals[k]);
                    a.Write(Share(m.lichens[k].x));
                    a.Write(Share(m.lichens[k].y));
                    a.Write(Share(m.colors[k].g));
                    a.Write(Share((m.lichens[k].w + 0.5f) / 4f));
                    lo = Vector3.Min(lo, m.verts[k]);
                    hi = Vector3.Max(hi, m.verts[k]);
                }
            said.Add(new { first, count, rocks = square.Count(), lo = new[] { lo.x, lo.y, lo.z }, hi = new[] { hi.x, hi.y, hi.z } });
            first += count;
        }
        return said;
    }

    public static object Rocks(string folder, OneRock[] of, List<LaidRock> laid)
    {
        using var a = new BinaryWriter(File.Create(Path.Combine(folder, "forms.bin")));
        using var b = new BinaryWriter(File.Create(Path.Combine(folder, "forms-tris.bin")));
        using var c = new BinaryWriter(File.Create(Path.Combine(folder, "laid.bin")));
        var forms = new List<object>();
        int corners = 0, tris = 0;
        for (int o = 0; o < of.Length; o++)
            for (int l = 0; l < of[o].forms.Length; l++)
            {
                var f = of[o].forms[l];
                for (int k = 0; k < f.at.Length; k++)
                {
                    V(a, f.at[k]);
                    W(a, f.ways[k]);
                    a.Write(f.open[k]);
                }
                foreach (int t in f.tris) b.Write((ushort)(t));
                forms.Add(new { rock = o, level = l, from = corners, corners = f.at.Length, first = tris, count = f.tris.Length });
                corners += f.at.Length;
                tris += f.tris.Length;
            }
        foreach (var r in laid)
        {
            V(c, r.at);
            c.Write(r.mirrored ? -r.size : r.size);
            foreach (float v in new[] { r.turn.x, r.turn.y, r.turn.z, r.turn.w }) c.Write(v);
            c.Write(r.which + (r.cliff ? 16f : 0f));
            c.Write(r.hidden);
            foreach (int who in new[] { r.besideOne, r.besideTwo, r.besideThree }) c.Write((float)who);
        }
        File.WriteAllBytes(Path.Combine(folder, "off.bin"), of.SelectMany(r => r.off.told).ToArray());
        return new { forms, off = new[] { RockOff.Wide, RockOff.High, RockOff.Deep }, reach = new[] { RockOff.Reach.x, RockOff.Reach.y, RockOff.Reach.z, RockOff.Far }, round = of.Max(r => r.round), many = laid.Count };
    }

    public static void Write(string folder, object said) => File.WriteAllText(Path.Combine(folder, "said.json"), JsonSerializer.Serialize(said));
}
