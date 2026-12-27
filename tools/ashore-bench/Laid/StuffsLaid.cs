// A great city's painted things for the ashore bench (#1790): the skins that carry their own places on a picture (KitGrain's stuffs and KitPaintings' looks) gathered a look at a time from every mesh handed over, each a mesh of its own beside the picture the game would hang on it, its smaller sizes made by halving in the light's own numbers. What carries no places is handed back to be drawn in its look's one colour.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class StuffsLaid
{
    sealed class Stuff
    {
        public KitPainting picture;
        public readonly List<float> corners = new();
        public readonly List<int> tris = new();
    }

    readonly SortedDictionary<string, Stuff> stuffs = new(StringComparer.Ordinal);

    static KitPainting PictureOf(KitMesh.Skin k) => !k.Painted ? null : k.grain ?? KitPaintings.Of(k.look);

    public KitMesh Taken(KitMesh mesh)
    {
        var left = new KitMesh();
        foreach (var k in mesh.skins)
        {
            if (PictureOf(k) is not { } picture)
            {
                left.skins.Add(k);
                continue;
            }
            if (!stuffs.TryGetValue(picture.name, out var s)) stuffs[picture.name] = s = new Stuff { picture = picture };
            int from = s.corners.Count / 8;
            for (int i = 0; i < k.vertices.Count; i++)
            {
                Vector3 p = k.vertices[i], n = k.normals[i];
                var uv = k.UvOf(i);
                s.corners.AddRange(new[] { p.x, p.y, p.z, n.x, n.y, n.z, uv.x, uv.y });
            }
            foreach (int t in k.triangles) s.tris.Add(from + t);
        }
        return left;
    }

    public string Write(string folder, string kept)
    {
        Directory.CreateDirectory(kept);
        var said = new List<string>();
        int n = 0;
        foreach (var (name, s) in stuffs)
        {
            Bytes.Write(Path.Combine(folder, $"stuff-{n}.bin"), s.corners);
            Bytes.Write(Path.Combine(folder, $"stuff-{n}-tris.bin"), s.tris);
            string file = Path.Combine(kept, name + ".f32");
            int mips = 1 + (int)Math.Log2(Math.Max(s.picture.width, s.picture.height));
            if (!File.Exists(file)) Picture(file, s.picture, mips);
            said.Add($"{{\"id\":{n},\"name\":\"{name}\",\"count\":{s.tris.Count},\"width\":{s.picture.width},\"height\":{s.picture.height},\"mips\":{mips},\"file\":\"{Path.GetFullPath(file)}\"}}");
            n++;
        }
        Console.WriteLine($"painted: {string.Join(", ", stuffs.Select(s => $"{s.Key} {s.Value.tris.Count / 3}"))}");
        return "[" + string.Join(",", said) + "]";
    }

    static void Picture(string file, KitPainting picture, int mips)
    {
        int w = picture.width, h = picture.height;
        var level = picture.Pixels().Select(c => c.linear).ToArray();
        var all = new List<float>();
        for (int mip = 0; mip < mips; mip++)
        {
            foreach (var c in level) all.AddRange(new[] { c.r, c.g, c.b, 1f });
            int nw = Math.Max(1, w / 2), nh = Math.Max(1, h / 2);
            var next = new Color[nw * nh];
            for (int y = 0; y < nh; y++)
                for (int x = 0; x < nw; x++)
                {
                    int x1 = Math.Min(w - 1, 2 * x + 1), y1 = Math.Min(h - 1, 2 * y + 1), x0 = Math.Min(w - 1, 2 * x), y0 = Math.Min(h - 1, 2 * y);
                    Color a = level[y0 * w + x0], b = level[y0 * w + x1], c = level[y1 * w + x0], d = level[y1 * w + x1];
                    next[y * nw + x] = new Color((a.r + b.r + c.r + d.r) * 0.25f, (a.g + b.g + c.g + d.g) * 0.25f, (a.b + b.b + c.b + d.b) * 0.25f, 1f);
                }
            (level, w, h) = (next, nw, nh);
        }
        Bytes.Write(file, all);
    }
}
