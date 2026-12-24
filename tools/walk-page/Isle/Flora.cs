using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The plants as the walk page draws them (page/flora.js): each kind's corners as whole steps of its own size, a normal, a colour in the square root of its light and how far the wind moves it, at three levels; its cut leaves beside them (page/leaves.js), each corner with its place on the sheet; and each plant as sixteen bytes: where its foot is, how it is turned, how large and how tall. The halves of every number lie apart, so that gzip finds what repeats.
public static class Flora
{
    const float Rise = 150f;

    static byte B(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    static byte Signed(float v) => (byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 127f);

    sealed class Corners
    {
        public readonly List<(Vector3 at, Vector3 normal, Color colour, Vector4 sway)> all = new();
        public readonly List<int> tris = new();
    }

    const int LeafColumns = 22;
    static readonly MemoryStream[] leaves = Enumerable.Range(0, LeafColumns + 2).Select(_ => new MemoryStream()).ToArray();
    static int leafCorners, leafFaces;

    static object Leaved(ForestShapes.Shape s, float step, bool palm, bool own)
    {
        var known = new Dictionary<int, int>();
        void Wide(int column, int v)
        {
            v = Mathf.Clamp(v, 0, 65535);
            leaves[column].WriteByte((byte)v);
            leaves[column + 1].WriteByte((byte)(v >> 8));
        }
        for (int k = s.CutFrom; k < s.tris.Count; k++)
        {
            int v = s.tris[k];
            if (!known.TryGetValue(v, out int i))
            {
                known[v] = i = known.Count;
                Vector3 p = s.verts[v], n = s.normals[v].normalized;
                Vector2 at = s.cut[v], whole = new(Mathf.Floor(at.x), Mathf.Floor(at.y));
                for (int c = 0; c < 3; c++) Wide(c * 2, Mathf.RoundToInt(p[c] / step) + 32768);
                for (int c = 0; c < 3; c++) leaves[6 + c].WriteByte(Signed(n[c]));
                leaves[9].WriteByte((byte)((int)whole.x * 16 + (int)whole.y));
                Wide(10, Mathf.RoundToInt((at.x - whole.x) * 65535f));
                Wide(12, Mathf.RoundToInt((at.y - whole.y) * 65535f));
                var tint = s.colors[v];
                foreach (float c in new[] { tint.r, tint.g, tint.b }) leaves[14 + leaf++ % 3].WriteByte(B(Mathf.Sqrt(Mathf.Max(0f, c) * 0.5f)));
                var sway = v < s.sway.Count ? s.sway[v] : Vector4.zero;
                leaves[17].WriteByte(B(palm ? s.grew[v] / 6.2831853f : 0f));
                foreach (var (c, much) in new[] { (18, sway.x / 16f), (19, sway.y), (20, Mathf.Repeat(sway.z / 6.2831853f, 1f)), (21, sway.w / 8f) }) leaves[c].WriteByte(B(much));
            }
            leaves[LeafColumns].WriteByte((byte)i);
            leaves[LeafColumns + 1].WriteByte((byte)(i >> 8));
        }
        if (known.Count > 65535) throw new InvalidOperationException("a plant of more leaves than a corner's number can say");
        leafCorners += known.Count;
        int faces = (s.tris.Count - s.CutFrom) / 3;
        leafFaces += faces;
        return new { corners = known.Count, tris = faces, sheet = own ? Stand.OwnSheet : s.cutSheet };
    }

    static int leaf;

    static Corners Of(ForestShapes.Shape s)
    {
        var made = new Corners();
        var known = new Dictionary<(int, int, int, int, int, int, int), int>();
        for (int k = 0; k + 2 < s.CutFrom; k += 3)
            for (int c = 0; c < 3; c++)
            {
                int v = s.tris[k + c];
                var p = s.verts[v];
                var n = s.normals[v].normalized;
                var col = s.colors[v];
                var key = (Mathf.RoundToInt(p.x * 2000f), Mathf.RoundToInt(p.y * 2000f), Mathf.RoundToInt(p.z * 2000f), Mathf.RoundToInt(n.x * 60f) * 1000 + Mathf.RoundToInt(n.y * 60f), Mathf.RoundToInt(n.z * 60f), B(col.r) << 8 | B(col.g), B(col.b));
                if (!known.TryGetValue(key, out int i))
                {
                    known[key] = i = made.all.Count;
                    made.all.Add((p, n, col, v < s.sway.Count ? s.sway[v] : Vector4.zero));
                }
                made.tris.Add(i);
            }
        return made;
    }

    public static void Write(string folder, List<Stand> stands, Vector3 corner, float size)
    {
        var said = new List<object>();
        var at = new[] { new MemoryStream(), new MemoryStream(), new MemoryStream(), new MemoryStream(), new MemoryStream(), new MemoryStream() };
        var rest = new MemoryStream();
        var tris = new[] { new MemoryStream(), new MemoryStream() };
        var places = Enumerable.Range(0, 14).Select(_ => new MemoryStream()).ToArray();
        float grain = 65000f / size;
        int first = 0, corners = 0, faces = 0;
        foreach (var s in stands.OrderBy(s => s.name, StringComparer.Ordinal))
        {
            float reach = s.levels.Max(l => l.shape.verts.Count == 0 ? 0f : l.shape.verts.Max(v => Mathf.Max(Mathf.Abs(v.x), Mathf.Max(Mathf.Abs(v.y), Mathf.Abs(v.z))))), step = Mathf.Max(reach / 32000f, Mathf.Min(reach / 2500f, 0.006f));
            var levels = new List<object>();
            foreach (var (shape, to) in s.levels)
            {
                var c = Of(shape);
                foreach (var (p, n, col, sway) in c.all)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        int v = Mathf.RoundToInt(p[k] / step) + 32768;
                        at[k].WriteByte((byte)v);
                        at[k + 3].WriteByte((byte)(v >> 8));
                    }
                    rest.Write(new[] { Signed(n.x), Signed(n.y), Signed(n.z), B(sway.x), B(Mathf.Sqrt(Mathf.Max(0f, col.r))), B(Mathf.Sqrt(Mathf.Max(0f, col.g))), B(Mathf.Sqrt(Mathf.Max(0f, col.b))), B(col.a) });
                }
                foreach (int t in c.tris)
                {
                    tris[0].WriteByte((byte)t);
                    tris[1].WriteByte((byte)(t >> 8));
                }
                object leaf = shape.Cut ? Leaved(shape, step, s.palm != null, s.leafed) : null;
                levels.Add(new { to = Mathf.Min(to, 4000f), corners = c.all.Count, tris = c.tris.Count / 3, leaf });
                corners += c.all.Count;
                faces += c.tris.Count / 3;
            }
            var stood = s.places.Where(m => m.m03 + corner.x > 1f && m.m23 + corner.z > 1f && m.m03 + corner.x < size - 1f && m.m23 + corner.z < size - 1f).OrderBy(m => Mathf.FloorToInt(m.m03 / 16f)).ThenBy(m => Mathf.FloorToInt(m.m23 / 16f)).ThenBy(m => m.m03).ToList();
            float most = stood.Count == 0 ? 1f : stood.Max(m => Mathf.Max(new Vector3(m.m00, m.m10, m.m20).magnitude, new Vector3(m.m01, m.m11, m.m21).magnitude));
            foreach (var m in stood)
            {
                Vector3 x = new(m.m00, m.m10, m.m20), y = new(m.m01, m.m11, m.m21), z = new(m.m02, m.m12, m.m22);
                var turn = Quaternion.LookRotation(z.normalized, y.normalized);
                if (turn.w < 0f) turn = new Quaternion(-turn.x, -turn.y, -turn.z, -turn.w);
                var shorts = new[] { (m.m03 + corner.x) * grain, (m.m13 + 40f) * Rise, (m.m23 + corner.z) * grain };
                for (int k = 0; k < 3; k++)
                {
                    int v = Mathf.Clamp(Mathf.RoundToInt(shorts[k]), 0, 65535);
                    places[k].WriteByte((byte)v);
                    places[k + 3].WriteByte((byte)(v >> 8));
                }
                places[6].WriteByte(Signed(turn.x));
                places[7].WriteByte(Signed(turn.y));
                places[8].WriteByte(Signed(turn.z));
                places[9].WriteByte(B(x.magnitude / most));
                places[10].WriteByte(B(y.magnitude / most));
                places[11].WriteByte(B(z.magnitude / most));
            }
            said.Add(new { s.name, step, most, s.shadow, first, count = stood.Count, levels, crown = s.palm is { } top ? new[] { top.x, top.y, top.z } : null });
            first += stood.Count;
        }
        File.WriteAllBytes(Path.Combine(folder, "flora-leaves.bin"), leaves.SelectMany(m => m.ToArray()).ToArray());
        byte[] Joined(IEnumerable<MemoryStream> all) => all.SelectMany(m => m.ToArray()).ToArray();
        File.WriteAllBytes(Path.Combine(folder, "flora-shapes.bin"), Joined(at.Append(rest).Concat(tris)));
        File.WriteAllBytes(Path.Combine(folder, "flora-places.bin"), Joined(places.Take(12)));
        File.WriteAllText(Path.Combine(folder, "flora.json"), JsonSerializer.Serialize(new { corners, faces, places = first, leafCorners, leafFaces, grain, rise = Rise, kinds = said }));
        Console.WriteLine($"isle: {stands.Count} kinds, {corners} corners, {faces} faces, {first} plants");
    }
}
