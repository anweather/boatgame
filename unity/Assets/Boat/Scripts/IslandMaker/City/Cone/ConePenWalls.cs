using System.Collections.Generic;
using UnityEngine;

// The cone's walls as the pen draws them (ConePen): courses of battered stone round the holes, the frames, the lining within.
public sealed partial class ConePen
{
    public void Wall(ConeWallForm w)
    {
        var was = shown;
        if (was != GrownShown.Plain)
        {
            shown = GrownShown.Whole;
            Outer(w, w.course, w.stone);
            foreach (var h in w.holes) Framed(w, h, 9);
        }
        if (was != GrownShown.Whole)
        {
            shown = GrownShown.Plain;
            Outer(w, w.above != null ? w.high * 0.5f : 99f, 99f);
            foreach (var h in w.holes) Framed(w, h, 4);
        }
        shown = was;
        if (!w.lined) return;
        In(() => Lined(w));
        foreach (var h in w.holes)
            if (h.glass != null) r.Glow(SolidShape.Round, h.glass, at + turn * (Back(w, h.at, (h.sill + h.Top) * 0.5f) - w.face * 0.5f), Vector3.one * 0.42f, Quaternion.identity);
            else if (h.sill < 0.05f) r.Glow(SolidShape.Round, CityLooks.Linen, at + turn * (Back(w, h.at, 1.5f) - w.face * 0.9f), Vector3.one * Mathf.Min(1.5f, 0.75f + 0.25f * h.wide), Quaternion.identity);
    }

    static Vector3 On(ConeWallForm w, float x, float y, float proud) => w.from + w.along * x + Vector3.up * y + w.face * (w.batter * (1f - Mathf.Clamp01(y / Mathf.Max(0.1f, w.high))) + proud);

    static Vector3 Back(ConeWallForm w, float x, float y) => w.from + w.along * x + Vector3.up * y - w.face * w.thick;

    static List<ConeCell> Without(ConeCell cell, List<ConeHole> holes)
    {
        var left = new List<ConeCell> { cell };
        foreach (var h in holes)
        {
            float x0 = h.From - h.border, x1 = h.To + h.border, y0 = h.sill < 0.05f ? -9f : h.sill - h.border, y1 = h.Top + h.border;
            var next = new List<ConeCell>();
            foreach (var c in left)
            {
                if (c.xMax <= x0 || c.xMin >= x1 || c.yMax <= y0 || c.yMin >= y1)
                {
                    next.Add(c);
                    continue;
                }
                void Keep(float a, float b, float d, float e)
                {
                    if (b - a > 0.004f && e - d > 0.004f) next.Add(new ConeCell(a, d, b - a, e - d));
                }
                Keep(c.xMin, x0, c.yMin, c.yMax);
                Keep(x1, c.xMax, c.yMin, c.yMax);
                Keep(Mathf.Max(c.xMin, x0), Mathf.Min(c.xMax, x1), c.yMin, y0);
                Keep(Mathf.Max(c.xMin, x0), Mathf.Min(c.xMax, x1), y1, c.yMax);
            }
            left = next;
        }
        return left;
    }

    void Outer(ConeWallForm w, float course, float stone)
    {
        int rows = Mathf.Max(1, Mathf.RoundToInt(w.high / course)), n = 0;
        for (int j = 0; j < rows; j++)
        {
            float y0 = w.high * j / rows, y1 = w.high * (j + 1f) / rows, x = 0f;
            for (int k = 0; x < w.length - 0.01f; k++)
            {
                float wide = stone > 50f ? w.length : stone * (0.55f + 0.9f * U(w.seed, j * 61 + k, 8411)), to = w.length - x - wide < stone * 0.4f ? w.length : Mathf.Min(w.length, x + wide);
                bool band = w.bandLook != null && w.band >= y0 && w.band < y1;
                var tones = w.above != null && y0 >= w.aboveFrom - 0.05f ? w.above : w.tones;
                string look = band ? w.bandLook : stone > 50f ? tones[0] : Pick(tones, w.seed, j * 61 + k, 8413);
                float proud = stone > 50f ? 0f : 0.035f * U(w.seed, j * 61 + k, 8415);
                foreach (var c in Without(new ConeCell(x, y0, to - x, y1 - y0), w.holes))
                    Poly(look, w.face, On(w, c.xMin, c.yMin, proud), On(w, c.xMax, c.yMin, proud), On(w, c.xMax, c.yMax, proud), On(w, c.xMin, c.yMax, proud));
                x = to;
                n++;
            }
        }
        Poly(w.tones[0], Vector3.up, On(w, 0f, w.high, 0f), On(w, w.length, w.high, 0f), Back(w, w.length, w.high), Back(w, 0f, w.high));
        Poly(w.tones[0], -w.along, On(w, 0f, 0f, 0f), On(w, 0f, w.high, 0f), Back(w, 0f, w.high), Back(w, 0f, 0f));
        Poly(w.tones[0], w.along, On(w, w.length, 0f, 0f), On(w, w.length, w.high, 0f), Back(w, w.length, w.high), Back(w, w.length, 0f));
    }

    static List<Vector2> Outline(ConeHole h, int parts)
    {
        var line = new List<Vector2> { new(h.From, h.sill), new(h.From, h.Spring) };
        if (h.round)
            for (int k = 1; k < parts; k++)
            {
                float a = Mathf.PI * (1f - (float)k / parts), x = h.at + Mathf.Cos(a) * h.wide * 0.5f;
                line.Add(new Vector2(x, h.Head(x)));
            }
        line.Add(new Vector2(h.To, h.Spring));
        line.Add(new Vector2(h.To, h.sill));
        return line;
    }

    void Framed(ConeWallForm w, ConeHole h, int parts)
    {
        var line = Outline(h, parts);
        float x0 = h.From - h.border, x1 = h.To + h.border, y1 = h.Top + h.border, y0 = h.sill < 0.05f ? 0f : h.sill - h.border;
        const float proud = 0.055f;
        for (int k = 1; k < line.Count; k++)
        {
            Vector2 a = line[k - 1], b = line[k];
            Vector2 Rim(Vector2 p, int i) => i == 0 ? new Vector2(x0, h.sill) : i == line.Count - 1 ? new Vector2(x1, h.sill) : i == 1 ? new Vector2(x0, h.Spring) : i == line.Count - 2 ? new Vector2(x1, h.Spring) : Out(p);
            Vector2 Out(Vector2 p)
            {
                var way = p - new Vector2(h.at, h.Spring);
                float tx = Mathf.Abs(way.x) < 1e-4f ? 99f : (way.x > 0f ? x1 - h.at : h.at - x0) / Mathf.Abs(way.x), ty = way.y < 1e-4f ? 99f : (y1 - h.Spring) / way.y;
                return new Vector2(h.at, h.Spring) + way * Mathf.Min(tx, ty);
            }
            Vector2 c = Rim(b, k), d = Rim(a, k - 1);
            string look = h.trim;
            Vector3 F(Vector2 p) => On(w, p.x, p.y, proud);
            if (Mathf.Abs(c.x - d.x) > 0.01f && Mathf.Abs(c.y - d.y) > 0.01f)
            {
                var corner = new Vector2(Mathf.Abs(d.x - h.at) > Mathf.Abs(c.x - h.at) ? d.x : c.x, Mathf.Max(c.y, d.y));
                Poly(look, w.face, F(a), F(b), F(c), F(corner), F(d));
            }
            else Poly(look, w.face, F(a), F(b), F(c), F(d));
            var middle = new Vector3(0f, 0f, 0f);
            var inward = w.from + w.along * h.at + Vector3.up * ((h.sill + h.Top) * 0.5f) - (F(a) + F(b)) * 0.5f + middle;
            Poly(look, inward, F(a), F(b), Back(w, b.x, b.y), Back(w, a.x, a.y));
        }
        if (h.sill >= 0.05f) Poly(h.trim, Vector3.up, On(w, h.From - 0.04f, h.sill, proud + 0.05f), On(w, h.To + 0.04f, h.sill, proud + 0.05f), Back(w, h.To, h.sill), Back(w, h.From, h.sill));
        if (h.sill >= 0.05f) Poly(h.trim, w.face, On(w, x0, y0, proud), On(w, x1, y0, proud), On(w, x1, h.sill, proud), On(w, x0, h.sill, proud));
        if (h.glass == null) return;
        Vector3 G(Vector2 p) => Vector3.Lerp(On(w, p.x, p.y, 0f), Back(w, p.x, p.y), 0.42f);
        var pane = new Vector3[line.Count];
        for (int k = 0; k < line.Count; k++) pane[k] = G(line[k]);
        if (parts < 6)
        {
            Both(h.glass, pane);
            return;
        }
        var heart = new Vector2(h.at, h.round ? h.Spring : (h.sill + h.Top) * 0.5f);
        var all = new List<Vector2>(line) { line[0] };
        for (int k = 1; k < all.Count; k++) Both(k % 3 == 0 ? Pick(Glasses, w.seed + Mathf.RoundToInt(h.at * 7f), k, 8417) : h.glass, G(heart), G(all[k - 1]), G(all[k]));
        Solid(SolidShape.Box, h.bars, G(new Vector2(h.at, (h.sill + h.Top) * 0.5f)), new Vector3(0.05f, h.high, 0.05f), Facing(w));
        Solid(SolidShape.Box, h.bars, G(new Vector2(h.at, h.Spring)), new Vector3(h.wide, 0.05f, 0.05f), Facing(w));
    }

    static float Facing(ConeWallForm w) => Mathf.Atan2(-w.along.z, w.along.x) * Mathf.Rad2Deg;

    void Lined(ConeWallForm w)
    {
        float top = w.lineHigh > 0f ? w.lineHigh : w.high;
        const float low = 0.55f;
        var bare = new List<ConeHole>();
        foreach (var h in w.holes) bare.Add(new ConeHole { at = h.at, sill = h.sill, wide = h.wide, high = h.high, round = false, border = 0f });
        foreach (var (y0, y1, look) in new[] { (0f, low, w.innerLow ?? Sheen), (low, top, w.inner) })
            foreach (var c in Without(new ConeCell(0.1f, y0, w.length - 0.2f, y1 - y0), bare))
                Poly(look, -w.face, Back(w, c.xMin, c.yMin), Back(w, c.xMax, c.yMin), Back(w, c.xMax, c.yMax), Back(w, c.xMin, c.yMax));
        foreach (var h in w.holes)
        {
            if (!h.round) continue;
            var line = Outline(h, 9);
            for (int k = 2; k < line.Count - 1; k++)
            {
                Vector2 a = line[k - 1], b = line[k];
                Poly(w.inner, -w.face, Back(w, a.x, a.y), Back(w, b.x, b.y), Back(w, b.x, h.Top), Back(w, a.x, h.Top));
            }
        }
    }
}
