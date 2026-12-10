// The furniture kit's pictures (C146, `things-kit <folder>`): each kind of household thing and its variations drawn as hand-inked line pictures over a wash of their looks, a ruler of the body's seat, table and door beside each, with the whole catalog on one sheet, a sheet a group and the kit's words in kit.md.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class ThingsKitTool
{
    const int Sample = 2;
    static readonly Vector3 Paper = new(0.965f, 0.945f, 0.9f), Ink = new(0.17f, 0.14f, 0.12f), MendInk = new(0.62f, 0.12f, 0.08f), Pencil = new(0.62f, 0.58f, 0.52f);
    static readonly Vector3 Look = new Vector3(-0.55f, -0.45f, 1f).normalized;
    static readonly Vector3 Right = Vector3.Cross(Vector3.up, Look).normalized;
    static readonly Vector3 Up = Vector3.Cross(Look, Right).normalized;
    const int Wall = -2;
    static readonly Vector3 WallWash = new(0.9f, 0.89f, 0.86f);
    static readonly Vector3 Light = new Vector3(-0.35f, 0.85f, -0.4f).normalized;

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "things-kit";
        Directory.CreateDirectory(folder);
        Catalog(Path.Combine(folder, "catalog.png"));
        foreach (ThingGroup group in Enum.GetValues(typeof(ThingGroup)))
            GroupSheet(group, Path.Combine(folder, group.ToString().ToLowerInvariant() + ".png"));
        File.WriteAllText(Path.Combine(folder, "kit.md"), Words());
        Console.WriteLine($"things-kit: {ThingKinds.All.Length} kinds, {ThingKit.Every().Count()} variations drawn into {folder}");
        return 0;
    }

    const float Lean = 14f;

    static bool Walled(ThingRecipe r) => r.rest == ThingRest.Backed || r.rest == ThingRest.Hangs || r.rest == ThingRest.Leans && r.Group == ThingGroup.Tools;

    static ThingRecipe Shown(ThingRecipe r)
    {
        if (r.rest != ThingRest.Leans || r.Group != ThingGroup.Tools) return r;
        var leaned = new ThingRecipe(r.kind, r.variation, r.wall, r.tells, r.wear) { rest = r.rest, sink = r.sink, trodden = r.trodden, ring = r.ring, seat = r.seat, top = r.top, grip = r.grip };
        var turn = Quaternion.Euler(Lean, 0f, 0f);
        foreach (var p in r.parts) leaned.parts.Add(new ThingPart(p.name, p.shape, p.stuff, turn * p.at, p.size, turn * p.turn, p.mend, p.dye));
        return leaned;
    }

    static float Px(Vector3 p) => Vector3.Dot(p, Right);
    static float Py(Vector3 p) => Vector3.Dot(p, Up);
    static float Depth(Vector3 p) => Vector3.Dot(p, Look);

    static void Extent(IEnumerable<ThingRecipe> recipes, out float x0, out float x1, out float y0, out float y1)
    {
        x0 = y0 = float.MaxValue;
        x1 = y1 = float.MinValue;
        foreach (var r in recipes)
        {
            r.Bounds(out var lo, out var hi);
            float reach = Mathf.Min(Mathf.Max(r.trodden, r.ring), 0.6f);
            if (Walled(r)) hi.y = Mathf.Max(hi.y + 0.2f, 1.1f);
            for (int i = 0; i < 8; i++)
            {
                var p = new Vector3((i & 1) == 0 ? Mathf.Min(lo.x, -reach) : Mathf.Max(hi.x, reach), (i & 2) == 0 ? 0f : hi.y, (i & 4) == 0 ? Mathf.Min(lo.z, -reach) : Mathf.Max(hi.z, reach));
                x0 = Mathf.Min(x0, Px(p));
                x1 = Mathf.Max(x1, Px(p));
                y0 = Mathf.Min(y0, Py(p));
                y1 = Mathf.Max(y1, Py(p));
            }
            x0 = Mathf.Min(x0, Px(new Vector3(lo.x - 0.2f, 0f, hi.z)));
        }
    }

    sealed class Cell
    {
        public readonly int w, h;
        public readonly float[] depth;
        public readonly int[] part, face;
        public readonly Vector3[] colour;
        public readonly bool[] mend;

        public Cell(int w, int h)
        {
            this.w = w;
            this.h = h;
            depth = new float[w * h];
            part = new int[w * h];
            face = new int[w * h];
            colour = new Vector3[w * h];
            mend = new bool[w * h];
            Array.Fill(depth, float.MaxValue);
            Array.Fill(part, -1);
            Array.Fill(colour, Paper);
        }
    }

    static Vector3 C(Color c) => new(c.r, c.g, c.b);

    static Vector3 Wash(ThingPart part, Vector3 normal)
    {
        var c = C(part.Colour);
        float paleness = part.Painted ? 0.15f : 0.4f;
        var pale = Vector3.Lerp(c, Paper, paleness);
        float lit = 0.62f + 0.38f * Mathf.Max(0f, Vector3.Dot(normal, Light));
        return pale * lit;
    }

    static float Hash(int i, int j, int salt) => Seeded.Unit(9137 + salt, i, j);

    static float Noise(float x, float y, int salt)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float fx = x - i, fy = y - j;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        float a = Mathf.Lerp(Hash(i, j, salt), Hash(i + 1, j, salt), fx), b = Mathf.Lerp(Hash(i, j + 1, salt), Hash(i + 1, j + 1, salt), fx);
        return Mathf.Lerp(a, b, fy) * 2f - 1f;
    }

    static void Disc(Cell cell, Func<Vector3, Vector2> at, float radius, Vector3 tint, float strength, bool ringOnly)
    {
        if (radius <= 0f) return;
        var points = new List<Vector2>();
        for (int k = 0; k <= 48; k++)
        {
            float a = k * Mathf.PI * 2f / 48f;
            points.Add(at(new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius)));
        }
        var middle = at(Vector3.zero);
        for (int y = 0; y < cell.h; y++)
            for (int x = 0; x < cell.w; x++)
            {
                var q = new Vector2(x, y);
                if (!Inside(points, q)) continue;
                float edge = Mathf.Abs(Noise(x * 0.08f, y * 0.08f, 3));
                float s = strength * (0.6f + 0.4f * edge);
                if (ringOnly)
                {
                    var rel = q - middle;
                    var rim = Vector2.zero;
                    float best = float.MaxValue;
                    foreach (var p in points) if ((p - q).sqrMagnitude < best) { best = (p - q).sqrMagnitude; rim = p; }
                    if (Mathf.Sqrt(best) > 6f * Sample) continue;
                }
                int i = y * cell.w + x;
                cell.colour[i] = Vector3.Lerp(cell.colour[i], tint, s);
            }
    }

    static bool Inside(List<Vector2> poly, Vector2 p)
    {
        bool inside = false;
        for (int i = 0, j = poly.Count - 1; i < poly.Count; j = i++)
            if ((poly[i].y > p.y) != (poly[j].y > p.y) && p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x) inside = !inside;
        return inside;
    }

    static void Draw(Picture picture, int ox, int oy, int w, int h, ThingRecipe recipe, float scale, float x0, float y1)
    {
        int W = w * Sample, H = h * Sample;
        var cell = new Cell(W, H);
        float s = scale * Sample;
        Vector2 At(Vector3 p) => new((Px(p) - x0) * s + 10 * Sample, (y1 - Py(p)) * s + 8 * Sample);
        Disc(cell, At, recipe.trodden, new Vector3(0.72f, 0.64f, 0.52f), 0.45f, false);
        Disc(cell, At, recipe.ring, new Vector3(0.45f, 0.4f, 0.33f), 0.6f, true);
        recipe.Bounds(out var lo, out var hi);
        var shadow = new List<Vector2> { At(new Vector3(lo.x, 0f, lo.z)), At(new Vector3(hi.x, 0f, lo.z)), At(new Vector3(hi.x, 0f, hi.z)), At(new Vector3(lo.x, 0f, hi.z)) };
        if (recipe.rest != ThingRest.Hangs)
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                    if (Inside(shadow, new Vector2(x, y))) cell.colour[y * W + x] = Vector3.Lerp(cell.colour[y * W + x], Pencil, 0.18f);
        if (Walled(recipe))
        {
            float wallTop = Mathf.Max(hi.y + 0.2f, 1.1f), wz = hi.z + 0.004f;
            Vector2 w0 = At(new Vector3(lo.x - 0.25f, 0f, wz)), w1 = At(new Vector3(hi.x + 0.25f, 0f, wz)), w2 = At(new Vector3(hi.x + 0.25f, wallTop, wz)), w3 = At(new Vector3(lo.x - 0.25f, wallTop, wz));
            float d0 = Depth(new Vector3(lo.x - 0.25f, 0f, wz)), d1 = Depth(new Vector3(hi.x + 0.25f, 0f, wz)), d2 = Depth(new Vector3(hi.x + 0.25f, wallTop, wz)), d3 = Depth(new Vector3(lo.x - 0.25f, wallTop, wz));
            Fill(cell, w0, w1, w2, d0, d1, d2, Wall, Wall, WallWash, false);
            Fill(cell, w0, w2, w3, d0, d2, d3, Wall, Wall, WallWash, false);
        }
        var mesh = ThingMesh.Of(recipe);
        for (int t = 0; t < mesh.Triangles; t++)
        {
            var a = mesh.points[mesh.triangles[t * 3]];
            var b = mesh.points[mesh.triangles[t * 3 + 1]];
            var c = mesh.points[mesh.triangles[t * 3 + 2]];
            var n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-12f) continue;
            n = n.normalized;
            if (Vector3.Dot(n, Look) > 0f) n = -n;
            var part = recipe.parts[mesh.partOf[t]];
            var wash = Wash(part, n);
            Fill(cell, At(a), At(b), At(c), Depth(a), Depth(b), Depth(c), mesh.partOf[t], mesh.partOf[t] * 8 + mesh.faceOf[t] + (part.shape == ThingShape.Box ? 0 : 0), wash, part.mend);
        }
        var ink = new float[W * H];
        var inkMend = new bool[W * H];
        for (int y = 1; y < H - 1; y++)
            for (int x = 1; x < W - 1; x++)
            {
                float wx = Noise(x * 0.045f, y * 0.045f, 1) * 1.3f * Sample, wy = Noise(x * 0.045f, y * 0.045f, 2) * 1.3f * Sample;
                int sx = Mathf.Clamp(Mathf.RoundToInt(x + wx), 1, W - 2), sy = Mathf.Clamp(Mathf.RoundToInt(y + wy), 1, H - 2);
                int i = sy * W + sx;
                bool edge = false, mended = false, soft = false;
                foreach (int j in new[] { i + 1, i + W })
                {
                    if (cell.part[i] == cell.part[j])
                    {
                        if (cell.part[i] < 0 || cell.face[i] == cell.face[j]) continue;
                        if (Mathf.Abs(cell.depth[i] - cell.depth[j]) < 0.02f && cell.part[i] >= 0 && recipe.parts[cell.part[i]].shape != ThingShape.Box) continue;
                    }
                    edge = true;
                    mended |= cell.mend[i] || cell.mend[j];
                    soft |= cell.part[i] < 0 && cell.part[j] < 0;
                }
                if (!edge) continue;
                float press = 0.75f + 0.25f * Noise(x * 0.12f, y * 0.12f, 4);
                ink[y * W + x] = soft ? press * 0.35f : press;
                inkMend[y * W + x] = mended;
            }
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var sum = Vector3.zero;
                for (int dy = 0; dy < Sample; dy++)
                    for (int dx = 0; dx < Sample; dx++)
                    {
                        int i = (y * Sample + dy) * W + x * Sample + dx;
                        var c = cell.colour[i];
                        if (ink[i] > 0f) c = Vector3.Lerp(c, inkMend[i] ? MendInk : Ink, ink[i]);
                        sum += c;
                    }
                sum /= Sample * Sample;
                picture.Set(ox + x, oy + y, sum.x, sum.y, sum.z);
            }
        Ruler(picture, ox, oy, w, h, p => At(p) / Sample, lo, hi);
    }

    static void Ruler(Picture picture, int ox, int oy, int w, int h, Func<Vector3, Vector2> at, Vector3 lo, Vector3 hi)
    {
        var foot = new Vector3(lo.x - 0.12f, 0f, hi.z);
        float top = Mathf.Max(hi.y, ThingBody.Table + 0.05f);
        Line(picture, ox, oy, w, h, at(foot), at(foot + new Vector3(0f, top, 0f)), Pencil);
        foreach (float mark in new[] { ThingBody.Seat, ThingBody.Table, ThingBody.Door })
        {
            if (mark > top + 0.01f) continue;
            var p = at(foot + new Vector3(0f, mark, 0f));
            Line(picture, ox, oy, w, h, p - new Vector2(5f, 0f), p + new Vector2(5f, 0f), Pencil);
        }
    }

    static void Line(Picture picture, int ox, int oy, int w, int h, Vector2 a, Vector2 b, Vector3 c)
    {
        int n = Mathf.CeilToInt((b - a).magnitude) + 1;
        for (int k = 0; k <= n; k++)
        {
            var p = Vector2.Lerp(a, b, k / (float)n);
            int x = Mathf.RoundToInt(p.x), y = Mathf.RoundToInt(p.y);
            if (x < 0 || y < 0 || x >= w || y >= h) continue;
            picture.Set(ox + x, oy + y, c.x, c.y, c.z);
        }
    }

    static void Fill(Cell cell, Vector2 a, Vector2 b, Vector2 c, float da, float db, float dc, int part, int face, Vector3 colour, bool mend)
    {
        int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)))), x1 = Mathf.Min(cell.w - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))));
        int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)))), y1 = Mathf.Min(cell.h - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))));
        float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
        if (Mathf.Abs(area) < 1e-6f) return;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float wa = ((b.x - px) * (c.y - py) - (b.y - py) * (c.x - px)) / area;
                float wb = ((c.x - px) * (a.y - py) - (c.y - py) * (a.x - px)) / area;
                float wc = 1f - wa - wb;
                if (wa < 0f || wb < 0f || wc < 0f) continue;
                float d = wa * da + wb * db + wc * dc;
                int i = y * cell.w + x;
                if (d >= cell.depth[i]) continue;
                cell.depth[i] = d;
                cell.part[i] = part;
                cell.face[i] = face;
                cell.colour[i] = colour;
                cell.mend[i] = mend;
            }
    }

    static readonly Dictionary<char, int[]> Glyphs = new()
    {
        ['A'] = new[] { 14, 17, 17, 31, 17, 17, 17 },
        ['B'] = new[] { 30, 17, 17, 30, 17, 17, 30 },
        ['C'] = new[] { 14, 17, 16, 16, 16, 17, 14 },
        ['D'] = new[] { 30, 17, 17, 17, 17, 17, 30 },
        ['E'] = new[] { 31, 16, 16, 30, 16, 16, 31 },
        ['F'] = new[] { 31, 16, 16, 30, 16, 16, 16 },
        ['G'] = new[] { 14, 17, 16, 23, 17, 17, 15 },
        ['H'] = new[] { 17, 17, 17, 31, 17, 17, 17 },
        ['I'] = new[] { 14, 4, 4, 4, 4, 4, 14 },
        ['J'] = new[] { 7, 2, 2, 2, 2, 18, 12 },
        ['K'] = new[] { 17, 18, 20, 24, 20, 18, 17 },
        ['L'] = new[] { 16, 16, 16, 16, 16, 16, 31 },
        ['M'] = new[] { 17, 27, 21, 21, 17, 17, 17 },
        ['N'] = new[] { 17, 17, 25, 21, 19, 17, 17 },
        ['O'] = new[] { 14, 17, 17, 17, 17, 17, 14 },
        ['P'] = new[] { 30, 17, 17, 30, 16, 16, 16 },
        ['Q'] = new[] { 14, 17, 17, 17, 21, 18, 13 },
        ['R'] = new[] { 30, 17, 17, 30, 20, 18, 17 },
        ['S'] = new[] { 15, 16, 16, 14, 1, 1, 30 },
        ['T'] = new[] { 31, 4, 4, 4, 4, 4, 4 },
        ['U'] = new[] { 17, 17, 17, 17, 17, 17, 14 },
        ['V'] = new[] { 17, 17, 17, 17, 17, 10, 4 },
        ['W'] = new[] { 17, 17, 17, 21, 21, 21, 10 },
        ['X'] = new[] { 17, 17, 10, 4, 10, 17, 17 },
        ['Y'] = new[] { 17, 17, 17, 10, 4, 4, 4 },
        ['Z'] = new[] { 31, 1, 2, 4, 8, 16, 31 },
        ['0'] = new[] { 14, 17, 19, 21, 25, 17, 14 },
        ['1'] = new[] { 4, 12, 4, 4, 4, 4, 14 },
        ['2'] = new[] { 14, 17, 1, 2, 4, 8, 31 },
        ['3'] = new[] { 31, 2, 4, 2, 1, 17, 14 },
        ['4'] = new[] { 2, 6, 10, 18, 31, 2, 2 },
        ['5'] = new[] { 31, 16, 30, 1, 1, 17, 14 },
        ['6'] = new[] { 6, 8, 16, 30, 17, 17, 14 },
        ['7'] = new[] { 31, 1, 2, 4, 8, 8, 8 },
        ['8'] = new[] { 14, 17, 17, 14, 17, 17, 14 },
        ['9'] = new[] { 14, 17, 17, 15, 1, 2, 12 },
        [','] = new[] { 0, 0, 0, 0, 12, 4, 8 },
        ['.'] = new[] { 0, 0, 0, 0, 0, 12, 12 },
        ['-'] = new[] { 0, 0, 0, 31, 0, 0, 0 },
        [':'] = new[] { 0, 12, 12, 0, 12, 12, 0 },
        ['('] = new[] { 2, 4, 8, 8, 8, 4, 2 },
        [')'] = new[] { 8, 4, 2, 2, 2, 4, 8 },
        ['/'] = new[] { 0, 1, 2, 4, 8, 16, 0 },
        ['+'] = new[] { 0, 4, 4, 31, 4, 4, 0 },
    };

    internal static void Text(Picture picture, int x, int y, string text, int size, Vector3 c)
    {
        foreach (char ch in text.ToUpperInvariant())
        {
            if (Glyphs.TryGetValue(ch, out var rows))
                for (int r = 0; r < 7; r++)
                    for (int k = 0; k < 5; k++)
                        if ((rows[r] & (16 >> k)) != 0)
                            for (int sy = 0; sy < size; sy++)
                                for (int sx = 0; sx < size; sx++) picture.Set(x + k * size + sx, y + r * size + sy, c.x, c.y, c.z);
            x += 6 * size;
        }
    }

    static void Clear(Picture picture)
    {
        for (int y = 0; y < picture.height; y++)
            for (int x = 0; x < picture.width; x++) picture.Set(x, y, Paper.x, Paper.y, Paper.z);
    }

    static string WearWords(ThingRecipe r)
    {
        if (r.wear == ThingWear.Sound) return "sound";
        var words = new List<string>();
        foreach (ThingWear w in new[] { ThingWear.Worn, ThingWear.Mended, ThingWear.Joint, ThingWear.Missing })
            if (r.Is(w)) words.Add(w == ThingWear.Joint ? "another make" : w.ToString().ToLowerInvariant());
        return string.Join(" + ", words);
    }

    const int CellW = 250, CellH = 250, Label = 30, Head = 70;

    static void Centre(ref float x0, ref float y1, float x1, float y0, float scale)
    {
        x0 -= Mathf.Max(0f, (CellW - 20) / scale - (x1 - x0)) * 0.5f;
        y1 += Mathf.Max(0f, (CellH - 16) / scale - (y1 - y0)) * 0.5f;
    }

    static void Header(Picture picture, string title, string line)
    {
        Text(picture, 16, 12, title, 3, Ink);
        Text(picture, 16, 44, line, 1, Pencil * 0.8f);
    }

    static void Catalog(string path)
    {
        var all = new List<ThingRecipe>();
        foreach (var kind in ThingKinds.All)
        {
            all.Add(ThingKit.Make(kind, 0));
            if (ThingKit.CanBackOntoWall(kind)) all.Add(ThingKit.Make(kind, 0, true));
        }
        const int cols = 8;
        int rows = (all.Count + cols - 1) / cols;
        var picture = new Picture(cols * CellW, Head + rows * (CellH + Label));
        Clear(picture);
        Header(picture, "The furniture kit (C146): the whole catalog", $"{ThingKinds.All.Length} kinds, each in its first way. Ruler ticks: seat 0.45, table 0.75, door 1.8 m. Brown wash: ground trodden by use; dark ring: a worn ring. Red ink: a mend.");
        for (int k = 0; k < all.Count; k++)
        {
            var r = Shown(all[k]);
            int ox = (k % cols) * CellW, oy = Head + (k / cols) * (CellH + Label);
            Extent(new[] { r }, out float x0, out float x1, out float y0, out float y1);
            float scale = Mathf.Min((CellW - 20) / (x1 - x0), (CellH - 16) / (y1 - y0));
            scale = Mathf.Min(scale, 400f);
            Centre(ref x0, ref y1, x1, y0, scale);
            Draw(picture, ox, oy, CellW, CellH, r, scale, x0, y1);
            Text(picture, ox + 8, oy + CellH + 4, r.wall ? "bench on wall" : ThingKinds.Words(r.kind), 2, Ink);
            Text(picture, ox + 8, oy + CellH + 20, $"{scale / 100f:0.0} px a cm".Replace("px a cm", "px/cm"), 1, Pencil * 0.8f);
        }
        picture.Save(path);
    }

    static void GroupSheet(ThingGroup group, string path)
    {
        var rows = new List<List<ThingRecipe>>();
        foreach (var kind in ThingKinds.All.Where(k => ThingKinds.GroupOf(k) == group))
        {
            rows.Add(Enumerable.Range(0, ThingKit.Variations(kind)).Select(v => Shown(ThingKit.Make(kind, v))).ToList());
            if (ThingKit.CanBackOntoWall(kind)) rows.Add(Enumerable.Range(0, ThingKit.Variations(kind)).Select(v => Shown(ThingKit.Make(kind, v, true))).ToList());
        }
        const int name = 170;
        var picture = new Picture(name + 4 * CellW, Head + rows.Count * (CellH + Label));
        Clear(picture);
        Header(picture, $"The furniture kit (C146): {group.ToString().ToLowerInvariant()}", "Each kind in its variations, one scale a row. Ruler ticks: seat 0.45, table 0.75, door 1.8 m. Red ink: a mend. Words for each in kit.md.");
        for (int row = 0; row < rows.Count; row++)
        {
            var list = rows[row];
            int oy = Head + row * (CellH + Label);
            Extent(list, out float x0, out float x1, out float y0, out float y1);
            float scale = Mathf.Min(Mathf.Min((CellW - 20) / (x1 - x0), (CellH - 16) / (y1 - y0)), 400f);
            var first = list[0];
            Text(picture, 10, oy + CellH / 2 - 20, first.wall ? "bench" : ThingKinds.Words(first.kind), 2, Ink);
            if (first.wall) Text(picture, 10, oy + CellH / 2, "on a wall", 2, Ink);
            Text(picture, 10, oy + CellH / 2 + 24, $"{scale / 100f:0.0} px/cm", 1, Pencil * 0.8f);
            for (int k = 0; k < list.Count; k++)
            {
                var r = list[k];
                int ox = name + k * CellW;
                Extent(new[] { r }, out float rx0, out float rx1, out _, out _);
                float top = y1;
                Centre(ref rx0, ref top, rx1, y0, scale);
                Draw(picture, ox, oy, CellW, CellH, r, scale, rx0, top);
                Text(picture, ox + 8, oy + CellH + 6, $"{k}: {WearWords(r)}", 2, r.Is(ThingWear.Mended) ? MendInk : Ink);
            }
        }
        picture.Save(path);
    }

    static string Words()
    {
        var text = new StringBuilder();
        text.Append("# The furniture kit's catalog (C146)\n\n");
        text.Append("Made by `dotnet run --project core/Islands -c Release -- things-kit <folder>` from `ThingKit` ");
        text.Append("(`unity/Assets/Boat/Scripts/IslandMaker/City/Things/`). Each kind's variations, in the words of its recipe, ");
        text.Append("with its size (width x height x depth, metres), how it rests, the heights a body uses it at, how far it sinks ");
        text.Append("into earth, and the ground it wears round it.\n");
        foreach (ThingGroup group in Enum.GetValues(typeof(ThingGroup)))
        {
            text.Append($"\n## {group}\n\n| kind | way | wear | size | rests | body | ground | parts |\n|---|---|---|---|---|---|---|---|\n");
            foreach (var r in ThingKit.Every().Where(r => r.Group == group))
            {
                r.Bounds(out var lo, out var hi);
                var body = new List<string>();
                if (r.HasSeat) body.Add($"seat {r.seat:0.00}");
                if (r.HasTop) body.Add($"top {r.top:0.00}");
                if (!float.IsNaN(r.grip)) body.Add($"grip {r.grip:0.00}");
                var ground = new List<string>();
                if (r.sink > 0f) ground.Add($"sinks {r.sink * 100f:0} cm");
                if (r.trodden > 0f) ground.Add($"treads {r.trodden:0.0} m round");
                if (r.ring > 0f) ground.Add($"ring {r.ring:0.00} m");
                string kind = r.wall ? "bench against a wall" : ThingKinds.Words(r.kind);
                text.Append($"| {kind} | {r.variation}: {r.tells} | {WearWords(r)} | {hi.x - lo.x:0.00} x {hi.y - lo.y:0.00} x {hi.z - lo.z:0.00} | {r.rest.ToString().ToLowerInvariant()} | {string.Join(", ", body)} | {string.Join(", ", ground)} | {r.parts.Count} |\n");
            }
        }
        return text.ToString();
    }
}
