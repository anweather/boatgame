// What the page of the bank and the spires is given (#1760): the bed's heights and what grows on it, the spires and the stones at their feet at three finenesses in the broken cliffs' own layout (20 bytes a corner), how far the water is from stone, the scrub on the tops, and the game's own raft and ship as coloured triangles.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public static class Told
{
    public static readonly float[] Steps = { 0.7f, 1.5f, 2.2f };

    static byte Way(float v) => (byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 127f);

    static void Corner(BinaryWriter w, Vector3 at, Vector3 way, Color32 look)
    {
        w.Write(at.x);
        w.Write(at.y);
        w.Write(at.z);
        w.Write(Way(way.x));
        w.Write(Way(way.y));
        w.Write(Way(way.z));
        w.Write((byte)0);
        w.Write(look.r);
        w.Write(look.g);
        w.Write(look.b);
        w.Write(look.a);
    }

    static byte Share(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    static void Stone(Spire.Skin s, LaidRock r, OneRock[] of, int level, Vector3 from, float contact, int id)
    {
        var f = of[r.which].forms[level];
        int first = s.at.Count;
        for (int v = 0; v < f.at.Length; v++)
        {
            var way = r.turn * new Vector3(r.mirrored ? -f.ways[v].x : f.ways[v].x, f.ways[v].y, f.ways[v].z);
            s.at.Add(r.Of(f.at[v]) - from);
            s.ways.Add(way);
            s.look.Add(new Color32(Share(0.12f * Seeded.Unit(id, 5, 1)), Share(Seeded.Unit(id, 5, 2)), 0, Share(f.open[v] * contact)));
        }
        for (int t = 0; t < f.tris.Length; t += 3)
        {
            s.tris.Add(first + f.tris[t]);
            s.tris.Add(first + f.tris[t + (r.mirrored ? 2 : 1)]);
            s.tris.Add(first + f.tris[t + (r.mirrored ? 1 : 2)]);
        }
    }

    static Spire.Skin None() => new() { at = new(), ways = new(), look = new(), tris = new() };

    public static object Spires(string folder, SpireField field, OneRock[] of, bool both)
    {
        var said = new List<object>();
        using var a = new BinaryWriter(File.Create(Path.Combine(folder, "spires.bin")));
        using var b = new BinaryWriter(File.Create(Path.Combine(folder, "spires-tris.bin")));
        int corners = 0, tris = 0;
        void Put(int who, string part, int level, Spire.Skin s, Vector3 from)
        {
            if (s.at.Count == 0) return;
            Vector3 lo = s.at.Aggregate(Vector3.Min) + from, hi = s.at.Aggregate(Vector3.Max) + from;
            said.Add(new { who, part, level, first = tris, count = s.tris.Count, lo = new[] { lo.x, lo.y, lo.z }, hi = new[] { hi.x, hi.y, hi.z } });
            for (int v = 0; v < s.at.Count; v++) Corner(a, s.at[v] + from, s.ways[v], s.look[v]);
            foreach (int t in s.tris) b.Write((uint)(corners + t));
            corners += s.at.Count;
            tris += s.tris.Count;
        }
        var own = field.stones.Select(r => Enumerable.Range(0, field.spires.Count).OrderBy(k => (field.spires[k].spec.at - new Vector2(r.at.x, r.at.z)).sqrMagnitude).First()).ToArray();
        var made = new Spire.Skin[field.spires.Count, Steps.Length];
        System.Threading.Tasks.Parallel.For(0, made.Length, k => made[k / Steps.Length, k % Steps.Length] = field.spires[k / Steps.Length].Drawn(Steps[k % Steps.Length]));
        for (int w = 0; w < field.spires.Count; w++)
        {
            var spec = field.spires[w].spec;
            var from = new Vector3(spec.at.x, 0f, spec.at.y);
            for (int l = 0; l < Steps.Length; l++)
            {
                Put(w, "broken", l, made[w, l], from);
                var stones = None();
                for (int k = 0; k < own.Length; k++) if (own[k] == w && (l < 2 || field.stones[k].size > 1.2f)) Stone(stones, field.stones[k], of, l == 0 && field.stones[k].size > 1.8f ? 0 : l + 1, from, 0.92f, k);
                Put(w, "stones", l, stones, from);
                if (!both) continue;
                var stacked = None();
                int id = 0;
                foreach (var r in SpireField.Stacked(field.spires[w], of)) Stone(stacked, r, of, l + 1, Vector3.zero, 0.9f, id++);
                Put(w, "stacked", l, stacked, from);
            }
        }
        for (int l = 0; l < Steps.Length; l++) Console.WriteLine($"spires, step {Steps[l]} m: {Enumerable.Range(0, field.spires.Count).Sum(w => made[w, l].Triangles)} triangles, {Enumerable.Range(0, field.spires.Count).Sum(w => made[w, l].at.Count) * 20 / 1e6:0.0} MB of corners");
        return said;
    }

    public static int Scrub(string folder, SpireField field)
    {
        using var w = new BinaryWriter(File.Create(Path.Combine(folder, "scrub.bin")));
        int many = 0;
        for (int s = 0; s < field.spires.Count; s++)
        {
            var spire = field.spires[s];
            var skin = spire.Drawn(Steps[0]);
            var rays = new Rays(skin.at, skin.tris, new List<int>(new int[skin.Triangles]));
            const float Cell = 1.15f;
            int n = Mathf.CeilToInt(spire.reach / Cell);
            for (int j = -n; j <= n; j++)
                for (int i = -n; i <= n; i++)
                {
                    int id = (s * 211 + j + n) * 211 + i + n;
                    float U(int what) => Seeded.Unit(field.bank.seed, 17800 + what, id);
                    var q = new Vector3((i + U(1)) * Cell, 0f, (j + U(2)) * Cell);
                    float y = spire.spec.high * 1.05f + 4f;
                    for (int shelves = 0; shelves < 3 && y > 7f; shelves++)
                    {
                        float far = y - 7f;
                        int hit = rays.Hit(new Vector3(q.x, y, q.z), Vector3.down, ref far);
                        if (hit < 0) break;
                        float top = y - far, high = top / spire.spec.high, up = Vector3.Cross(rays.e1[hit], rays.e2[hit]).normalized.y, grows = shelves == 0 ? (high > 0.72f ? 0.74f : 0.42f) : 0.2f;
                        if (up > 0.45f && U(3 + shelves) < grows * Mathf.Clamp01(0.75f + 1.1f * RockNoise.At(q.x / 6f, q.z / 6f, spire.spec.seed + 9)))
                        {
                            w.Write(spire.spec.at.x + q.x);
                            w.Write(top - 0.05f);
                            w.Write(spire.spec.at.y + q.z);
                            w.Write(Mathf.Lerp(0.55f, 1.7f, U(8 + shelves) * U(12 + shelves)) * (high > 0.72f ? 1.15f : 0.7f));
                            many++;
                        }
                        y = top - 1.2f;
                    }
                }
        }
        return many;
    }

    static readonly Vector3 Timber = new(0.21f, 0.145f, 0.09f), Rope = new(0.42f, 0.33f, 0.19f), Iron = new(0.05f, 0.05f, 0.055f);

    static Vector3 Coloured(BuiltParts.Part p, int k)
    {
        string look = p.look.ToString();
        var c = look.Contains("Rope") || look.Contains("Line") ? Rope : look.Contains("Iron") ? Iron : Timber;
        return c * (0.72f + 0.5f * Seeded.Unit(k, 17, 3)) * (look.Contains("Dark") || look.Contains("Hull") ? 0.6f : 1f);
    }

    static (int first, int count) Boat(BinaryWriter w, IEnumerable<BuiltParts.Part> parts, Vector3 up, IEnumerable<(Vector3 a, Vector3 b, Vector3 c, Vector3 colour)> more, ref int first)
    {
        int from = first, count = 0, k = 0;
        void Put(Vector3 a, Vector3 way, Vector3 c)
        {
            Corner(w, a + up, way, new Color32(Share(Mathf.Sqrt(c.x)), Share(Mathf.Sqrt(c.y)), Share(Mathf.Sqrt(c.z)), 255));
            count++;
        }
        foreach (var p in parts)
        {
            var c = Coloured(p, k++);
            foreach (var piece in PartsMesh.Build(new[] { p }).Values)
                foreach (int t in piece.triangles) Put(piece.vertices[t], piece.normals[t], c);
        }
        foreach (var (a, b, d, c) in more)
        {
            var n = Vector3.Cross(b - a, d - a).normalized;
            Put(a, n, c);
            Put(b, n, c);
            Put(d, n, c);
        }
        first += count;
        return (from, count);
    }

    public static float RaftDraft(out float floats)
    {
        var raft = BoatDesign.Raft;
        var (verts, tris) = HullPlan.Shell(raft);
        var water = new HullWater();
        water.Load(verts.ToArray(), tris.ToArray(), raft.length);
        floats = water.Afloat(raft.mass);
        return -(verts.Min(v => v.y) + floats);
    }

    public static object Boats(string folder)
    {
        using var w = new BinaryWriter(File.Create(Path.Combine(folder, "boats.bin")));
        RaftDraft(out float floats);
        var d = BoatDesign.Raft;
        var r = new RaftParts.Raft(d.length, d.beam, d.depth);
        var hull = RaftParts.Hull(r);
        float tall = Mathf.Sqrt(d.sailArea / 1.2f), wide = d.sailArea / tall, low = d.sailHeight - tall * 0.5f;
        BuiltParts.Part Spar(Vector3 a, Vector3 b, float thick) => new(BuiltParts.Kind.Mast, RaftParts.Wood, BuiltParts.Shape.Tapered, (a + b) * 0.5f, new Vector3(thick, thick, (b - a).magnitude), Quaternion.LookRotation(b - a, Mathf.Abs((b - a).normalized.y) > 0.9f ? Vector3.right : Vector3.up), "");
        hull.Add(Spar(new Vector3(0f, -0.1f, d.mastForward), new Vector3(0f, low + tall + 0.35f, d.mastForward), 0.11f));
        hull.Add(Spar(new Vector3(-wide * 0.54f, low + tall, d.mastForward + 0.1f), new Vector3(wide * 0.54f, low + tall, d.mastForward + 0.1f), 0.07f));
        var furled = new List<BuiltParts.Part> { new(BuiltParts.Kind.Mast, KitLook.Rope, BuiltParts.Shape.Tapered, new Vector3(0f, low + tall - 0.12f, d.mastForward + 0.16f), new Vector3(0.24f, 0.2f, wide), Quaternion.LookRotation(Vector3.right), "") };
        hull.AddRange(furled);
        int first = 0;
        var raft = Boat(w, hull, Vector3.up * floats, Enumerable.Empty<(Vector3, Vector3, Vector3, Vector3)>(), ref first);
        var ship = Boat(w, ShipParts.All, Vector3.up * -ShipPlan.Waterline, Enumerable.Empty<(Vector3, Vector3, Vector3, Vector3)>(), ref first);
        return new { raft = new { raft.first, raft.count, deck = floats }, ship = new { ship.first, ship.count, deck = ShipPlan.MainDeck - ShipPlan.Waterline, wheel = ShipPlan.WheelDeck - ShipPlan.Waterline } };
    }

    public static void Write(string folder, object said) => File.WriteAllText(Path.Combine(folder, "said.json"), JsonSerializer.Serialize(said));
}
