using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A town's paintings laid on one taller picture, so all its painted looks, and the looks that are one plain colour, are one draw in each cell of it (docs/building-kit.md, "One sheet a town"): each painting a band as wide as the sheet, set side by side with itself where it is narrower, with Pad rows of itself again above and below, so it never blurs into the next; under them a row of swatches, one a plain look. A low one is laid several times over in its band (Stacked), so a rope's few turns need no cut. A sheet that would stand over Tallest takes the plain stuffs' grain (KitGrain) at half its size, those there is most of first, and what finds no room as a swatch. Along a band a painting repeats by itself; up it, a face that runs on past the painting's top is cut there (Cut), so every triangle lies on one band.
public sealed class KitSheet
{
    public const int Width = 2048, Pad = 16, Swatch = 8, Tallest = 8192;

    public readonly List<(KitPainting painting, int from)> bands = new();
    public readonly List<string> plain = new();
    public readonly int height;
    readonly Dictionary<string, int> bandOf = new(), swatchOf = new();

    public KitSheet(IEnumerable<string> looks, Func<string, float> much = null)
    {
        int up = 0;
        var all = looks.Select(KitMesh.Outdoors).Distinct().OrderBy(l => l, StringComparer.Ordinal).ToList();
        bool halved = all.Select(Of).Where(p => p != null).Sum(p => p.height * p.Stacked + 2 * Pad) + Swatch > Tallest;
        var grained = halved ? all.Where(l => KitPaintings.Of(l) == null && KitGrain.Of(l) != null).OrderByDescending(l => much?.Invoke(l) ?? 0f).ToList() : new List<string>();
        int room = Tallest - 2 * Swatch - all.Select(KitPaintings.Of).Where(p => p != null).Sum(p => p.height * p.Stacked + 2 * Pad);
        var left = new HashSet<string>();
        foreach (string l in grained)
        {
            var p = Halved(l, KitGrain.Of(l));
            int takes = p.height * p.Stacked + 2 * Pad;
            if (takes > room) left.Add(l);
            else room -= takes;
        }
        foreach (string look in all)
        {
            if (left.Contains(look) || Of(look) is not { } full)
            {
                swatchOf[look] = plain.Count;
                plain.Add(look);
                continue;
            }
            var p = halved ? Halved(look, full) : full;
            if (Width % p.width != 0) throw new ArgumentException($"{p.name} is {p.width} wide: a sheet of {Width} takes only what goes into it evenly");
            bandOf[look] = bands.Count;
            bands.Add((p, up + Pad));
            up += p.height * p.Stacked + 2 * Pad;
        }
        swatches = up;
        up += Swatch * Mathf.CeilToInt(plain.Count / (float)(Width / Swatch));
        height = Mathf.Max(Swatch, Mathf.CeilToInt(up / 64f) * 64);
    }

    readonly int swatches;

    static KitPainting Halved(string look, KitPainting p)
    {
        if (KitPaintings.Of(look) != null || p.height <= 256) return p;
        float u = 0.5f / p.width, v = 0.5f / p.height;
        Color Mean(float x, float y)
        {
            Color a = p.At(x - u, y - v).linear, b = p.At(x + u, y - v).linear, c = p.At(x - u, y + v).linear, d = p.At(x + u, y + v).linear;
            return new Color((a.r + b.r + c.r + d.r) * 0.25f, (a.g + b.g + c.g + d.g) * 0.25f, (a.b + b.b + c.b + d.b) * 0.25f, 1f).gamma;
        }
        return new KitPainting(p.name, p.width / 2, p.height / 2, Mean, p.until);
    }

    static KitPainting Of(string look) => KitPaintings.Of(look) ?? KitGrain.Of(look);

    public Vector2 At(string look, Vector2 uv, int strip)
    {
        look = KitMesh.Outdoors(look);
        if (bandOf.TryGetValue(look, out int b))
        {
            var (p, from) = bands[b];
            return new Vector2(uv.x * p.width / Width, (from + Mathf.Clamp(uv.y - strip, 0f, p.Stacked) * p.height) / height);
        }
        int s = swatchOf[look], across = Width / Swatch;
        return new Vector2((s % across + 0.5f) * Swatch / Width, (swatches + (s / across + 0.5f) * Swatch) / height);
    }

    public Color[] Pixels()
    {
        var all = new Color[Width * height];
        foreach (var (p, from) in bands)
        {
            var own = p.Pixels();
            for (int y = -Pad; y < p.height * p.Stacked + Pad; y++)
                for (int x = 0; x < Width; x++) all[(from + y) * Width + x] = own[(y + p.height) % p.height * p.width + x % p.width];
        }
        for (int s = 0; s < plain.Count; s++)
        {
            var c = KitGrain.ColourOf(plain[s]);
            int across = Width / Swatch, x0 = s % across * Swatch, y0 = swatches + s / across * Swatch;
            for (int y = 0; y < Swatch; y++)
                for (int x = 0; x < Swatch; x++) all[(y0 + y) * Width + x0 + x] = c;
        }
        return all;
    }

    const float Slight = 1e-3f;

    static int StripOf(KitMesh.Skin k, int first, int stacked)
    {
        float middle = 0f;
        for (int c = 0; c < 3; c++) middle += k.UvOf(k.triangles[first + c]).y / 3f;
        return Mathf.FloorToInt(middle / stacked) * stacked;
    }

    public static KitMesh.Skin Cut(KitMesh.Skin k)
    {
        if (!k.Painted || Of(k.look) is not { } painting) return k;
        int stacked = painting.Stacked;
        bool whole = true;
        for (int f = 0; f < k.triangles.Count && whole; f += 3)
        {
            int strip = StripOf(k, f, stacked);
            for (int c = 0; c < 3; c++) whole &= k.UvOf(k.triangles[f + c]).y is var v && v > strip - Slight && v < strip + stacked + Slight;
        }
        if (whole) return k;
        var made = new KitMesh.Skin(k.look, k.part, k.cell);
        made.vertices.AddRange(k.vertices);
        made.normals.AddRange(k.normals);
        for (int i = 0; i < k.vertices.Count; i++) made.uvs.Add(k.UvOf(i));
        var between = new Dictionary<(int, int, int), int>();
        int On(int a, int b, int line)
        {
            var key = a < b ? (a, b, line) : (b, a, line);
            if (between.TryGetValue(key, out int at)) return at;
            float va = made.uvs[key.Item1].y, vb = made.uvs[key.Item2].y, t = (line - va) / (vb - va);
            between[key] = at = made.vertices.Count;
            made.vertices.Add(Vector3.Lerp(made.vertices[key.Item1], made.vertices[key.Item2], t));
            made.normals.Add(Vector3.Lerp(made.normals[key.Item1], made.normals[key.Item2], t).normalized);
            made.uvs.Add(new Vector2(Mathf.Lerp(made.uvs[key.Item1].x, made.uvs[key.Item2].x, t), line));
            return at;
        }
        for (int f = 0; f < k.triangles.Count; f += 3)
        {
            var left = new List<int> { k.triangles[f], k.triangles[f + 1], k.triangles[f + 2] };
            float most = left.Max(v => made.uvs[v].y);
            for (int line = (Mathf.FloorToInt((left.Min(v => made.uvs[v].y) + Slight) / stacked) + 1) * stacked; line < most - Slight; line += stacked)
            {
                List<int> under = new(), over = new();
                for (int c = 0; c < left.Count; c++)
                {
                    int a = left[c], b = left[(c + 1) % left.Count];
                    float va = made.uvs[a].y - line, vb = made.uvs[b].y - line;
                    if (va <= Slight) under.Add(a);
                    if (va >= -Slight) over.Add(a);
                    if (va < -Slight && vb > Slight || va > Slight && vb < -Slight)
                    {
                        int at = On(a, b, line);
                        under.Add(at);
                        over.Add(at);
                    }
                }
                Fan(under);
                left = over;
            }
            Fan(left);
        }
        return made;

        void Fan(List<int> ring)
        {
            for (int i = 1; i + 1 < ring.Count; i++) made.triangles.AddRange(new[] { ring[0], ring[i], ring[i + 1] });
        }
    }

    public KitMesh.Skin Laid(IEnumerable<KitMesh.Skin> skins)
    {
        var all = new KitMesh.Skin("a sheet");
        foreach (var whole in skins)
        {
            var k = Cut(KitGrain.Laid(whole));
            var painting = Of(k.look);
            var placed = new Dictionary<(int, int), int>();
            for (int f = 0; f < k.triangles.Count; f += 3)
            {
                int strip = painting != null ? StripOf(k, f, painting.Stacked) : 0;
                for (int c = 0; c < 3; c++)
                {
                    int v = k.triangles[f + c];
                    if (!placed.TryGetValue((v, strip), out int at))
                    {
                        placed[(v, strip)] = at = all.vertices.Count;
                        all.vertices.Add(k.vertices[v]);
                        all.normals.Add(k.normals[v]);
                        all.uvs.Add(At(k.look, k.UvOf(v), strip));
                    }
                    all.triangles.Add(at);
                }
            }
        }
        return all;
    }
}
