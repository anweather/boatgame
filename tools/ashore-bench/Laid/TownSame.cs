// Whether a town drawn in joined pieces is the picture it was (brief 691): `ashorelaid.dll town-same <folder>` draws the castle town's looks at the PC's three views in the order of the sixth build and in the order of its pieces now, each dot the look, tone and slope of the last thing at the nearest depth, and counts the dots that differ; two looks laid in one plane, where the order would tell, are what it can find. Each view is written as a picture in the looks' own colours, and what differs in red beside it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class TownSame
{
    const int Wide = 1920, High = 1080;

    sealed class Seen
    {
        public readonly float[] depth = new float[Wide * High];
        public readonly int[] shade = new int[Wide * High];
        readonly Vector3 eye, right, up, ahead;
        readonly float along;

        public Seen(Vector3 eye, Vector3 at)
        {
            this.eye = eye;
            ahead = (at - eye).normalized;
            right = Vector3.Cross(Vector3.up, ahead).normalized;
            up = Vector3.Cross(ahead, right);
            along = High * 0.5f / Mathf.Tan(30f * Mathf.Deg2Rad);
        }

        bool On(Vector3 p, out Vector3 at)
        {
            var d = p - eye;
            float z = Vector3.Dot(d, ahead);
            at = new Vector3(Wide * 0.5f + along * Vector3.Dot(d, right) / z, High * 0.5f - along * Vector3.Dot(d, up) / z, 1f / z);
            return z > Counted.Near;
        }

        static float Area(Vector3 a, Vector3 b, Vector3 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);

        public void Draw(CastlePieces.Skin skin, CastleLooks looks)
        {
            for (int t = 0; t < skin.tris.Count; t += 3)
            {
                int i = skin.tris[t], j = skin.tris[t + 1], k = skin.tris[t + 2];
                if (!On(skin.at[i], out var a) | !On(skin.at[j], out var b) | !On(skin.at[k], out var c)) continue;
                float area = Area(a, b, c);
                if (area <= 1e-6f) continue;
                int x0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - 0.5f)), x1 = Mathf.Min(Wide - 1, Mathf.FloorToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)) - 0.5f));
                int y0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)) - 0.5f)), y1 = Mathf.Min(High - 1, Mathf.FloorToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y)) - 0.5f));
                if (x1 < x0 || y1 < y0) continue;
                Color32 own = skin.look == null ? looks.Colours[Mathf.Clamp(Mathf.FloorToInt(skin.uvs[i].x * CastleLooks.Palette), 0, looks.Colours.Count - 1)] : looks.Tone(skin.look, CastleLooks.AtEveryDistance(skin.look) ? 0 : skin.tone);
                float lit = 0.55f + 0.45f * Mathf.Clamp01(Vector3.Dot(skin.ways[i].normalized, new Vector3(0.4f, 0.8f, 0.45f).normalized));
                int shaded = (int)(own.r * lit) << 16 | (int)(own.g * lit) << 8 | (int)(own.b * lit) | 1 << 24;
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        var p = new Vector3(x + 0.5f, y + 0.5f, 0f);
                        float u = Area(p, b, c) / area, v = Area(a, p, c) / area, w = 1f - u - v;
                        if (u < 0f || v < 0f || w < 0f) continue;
                        float z = u * a.z + v * b.z + w * c.z;
                        if (z < depth[y * Wide + x]) continue;
                        (depth[y * Wide + x], shade[y * Wide + x]) = (z, shaded);
                    }
            }
        }

        public void Written(string file, int[] other)
        {
            using var o = new BinaryWriter(File.Create(file));
            o.Write(System.Text.Encoding.ASCII.GetBytes($"P6\n{Wide} {High}\n255\n"));
            var row = new byte[Wide * High * 3];
            for (int k = 0; k < shade.Length; k++)
            {
                int c = other != null && other[k] != shade[k] ? 0xff0000 : shade[k] == 0 ? 0xb8ccdc : shade[k];
                (row[k * 3], row[k * 3 + 1], row[k * 3 + 2]) = ((byte)(c >> 16), (byte)(c >> 8), (byte)c);
            }
            o.Write(row);
        }
    }

    static IEnumerable<CastlePieces.Skin> Again(CastlePacked p)
    {
        foreach (var part in p.parts)
        {
            var skin = new CastlePieces.Skin { look = part.look, tone = part.tone };
            for (int k = 0; k < part.count; k++)
            {
                var c = p.corners[p.At(part.from + k)];
                skin.at.Add(c.at);
                skin.ways.Add(c.way);
                skin.uvs.Add(c.uv);
                skin.tris.Add(k);
            }
            yield return skin;
        }
    }

    public static int Said(string folder, IEnumerable<(string name, Vector3 eye, Vector3 at)> views)
    {
        Directory.CreateDirectory(folder);
        var plan = new CastlePlan(CastleRecipe.Kept("castle"));
        var town = new CastleTown(plan);
        new CastlePaving(plan, town.mason).Lay();
        var pieces = new CastlePieces(town.Faces, plan);
        foreach (var (name, eye, at) in views)
        {
            Seen was = new(eye, at), now = new(eye, at);
            foreach (var s in pieces.squares)
                foreach (int level in CastlePieces.Shown(s.Away(eye)))
                    foreach (var skin in pieces.Cut(s, level)) was.Draw(skin, pieces.looks);
            var cover = new List<CastleGathered.Piece>();
            foreach (var block in pieces.squares.GroupBy(s => (CastleGathered.Block(s.x), CastleGathered.Block(s.z)))) CastleGathered.Cover(block.Select(s => (s, s.Away(eye))).ToList(), cover);
            foreach (var piece in cover)
                foreach (var skin in Again(CastlePacked.Of(pieces.Cut(pieces.squares.Where(s => piece.Holds(s.x, s.z)).ToList(), piece.level)))) now.Draw(skin, pieces.looks);
            int painted = was.shade.Count(c => c != 0), other = Enumerable.Range(0, was.shade.Length).Count(k => was.shade[k] != now.shade[k]), deeper = Enumerable.Range(0, was.depth.Length).Count(k => was.depth[k] != now.depth[k]);
            int most = Enumerable.Range(0, was.shade.Length).Max(k => Math.Max(Math.Abs((was.shade[k] >> 16 & 255) - (now.shade[k] >> 16 & 255)), Math.Max(Math.Abs((was.shade[k] >> 8 & 255) - (now.shade[k] >> 8 & 255)), Math.Abs((was.shade[k] & 255) - (now.shade[k] & 255)))));
            Console.WriteLine($"{name}: {painted} dots of the town, {deeper} at another depth, {other} of another look or slope, the most {most} of 255");
            string file = Path.Combine(folder, name.Replace("castle, the ", ""));
            now.Written(file + ".ppm", null);
            now.Written(file + "-other.ppm", was.shade);
        }
        return 0;
    }
}
