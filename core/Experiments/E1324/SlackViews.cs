// E1324's pictures: a chart from above of the belts' edge with its slack, the weed and drift laid there, the belts' wind and the places looked from, beside a cut across it of the belt's wind, the weed's thickness and how much longer a calm lasts; and drawn views from a deck or the crow's nest at the game's pixel size, the sea a plain gradient, each piece a flat shape on the core's waves, hidden where nearer crests stand over it, with a four times blow-up of the far middle under each.
using System.Collections.Generic;
using UnityEngine;

public static class SlackViews
{
    public const int Wide = 960, Tall = 160, Horizon = 30, Zoom = 4, CropWide = 240, CropTall = 36;

    static readonly Color Near = new(0.05f, 0.16f, 0.26f), FarSea = new(0.42f, 0.55f, 0.66f), SkyLow = new(0.8f, 0.86f, 0.92f), SkyHigh = new(0.47f, 0.64f, 0.86f);

    public static void Put(Png png, int x, int y, Color c) => png.Set(x, y, B(c.r), B(c.g), B(c.b));

    static byte B(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255);

    static Color Get(Png png, int x, int y)
    {
        var v = png.Get(x, y);
        return new Color(v.x / 255f, v.y / 255f, v.z / 255f);
    }

    public static Png Strip(int seed, List<Piece> pieces, Vector2 eyeAt, float heading, float eye, float level, double t, Air air, out int shown)
    {
        var png = new Png(Wide, Tall);
        var waves = Sightline.Sea(seed, level);
        waves.Advance(t);
        float eyeZ = Sightline.Height(waves, eyeAt) + eye;
        for (int r = 0; r < Tall; r++)
        {
            float el = (Horizon - r + 0.5f) * Sightline.Pixel;
            Color c;
            if (el > 0f) c = Color.Lerp(SkyLow, SkyHigh, Mathf.Clamp01(el / (Horizon * Sightline.Pixel)));
            else
            {
                float d = eye / Mathf.Tan(-el);
                c = Color.Lerp(Near, FarSea, 1f - Mathf.Exp(-d / 900f));
                c = Color.Lerp(SkyLow, c, air.Seen(d));
            }
            for (int x = 0; x < Wide; x++) Put(png, x, r, c);
        }
        shown = 0;
        if (pieces == null) return png;
        var need = new float[Wide][];
        for (int col = 0; col < Wide; col++)
        {
            var way = SlackWeed.Compass(heading + (col - Wide * 0.5f) * Sightline.Pixel * Mathf.Rad2Deg);
            var line = need[col] = new float[Sightline.Far + 1];
            float slope = float.NegativeInfinity;
            for (int x = 2; x <= Sightline.Far; x++)
            {
                line[x] = slope;
                float z = Sightline.Height(waves, eyeAt + way * x) - Sightline.Drop(x);
                slope = Mathf.Max(slope, (z - eyeZ) / x);
            }
        }
        var cover = new float[Wide * Tall];
        var paint = new Vector3[Wide * Tall];
        foreach (var p in pieces)
        {
            var to = p.at - eyeAt;
            float d = to.magnitude;
            if (d < 5f || d > Sightline.Far - 10f) continue;
            float off = Mathf.DeltaAngle(heading, SlackWeed.Bearing(to)) * Mathf.Deg2Rad / Sightline.Pixel;
            if (Mathf.Abs(off) > Wide * 0.5f + 200f) continue;
            SlackWeed.Extents(p, SlackWeed.Bearing(to), out float along, out float across);
            int na = Mathf.Clamp(Mathf.CeilToInt(2f * Sightline.TallPixels(d, along, 0f, eye)) + 1, 1, 200);
            int nc = Mathf.Clamp(Mathf.CeilToInt(2f * Sightline.WidePixels(d, across)) + 1, 1, 900);
            var lengthWay = SlackWeed.Compass(p.turn);
            var widthWay = new Vector2(lengthWay.y, -lengthWay.x);
            float each = SlackWeed.Area(p) / (na * nc * Mathf.PI / 4f);
            bool any = false;
            for (int a = 0; a < na; a++)
                for (int c = 0; c < nc; c++)
                {
                    float u = (a + 0.5f) / na - 0.5f, v = (c + 0.5f) / nc - 0.5f;
                    if (u * u + v * v > 0.25f) continue;
                    var q = p.at + lengthWay * (u * p.length) + widthWay * (v * p.width);
                    var tq = q - eyeAt;
                    float dq = tq.magnitude;
                    int col = Mathf.RoundToInt(Wide * 0.5f + Mathf.DeltaAngle(heading, SlackWeed.Bearing(tq)) * Mathf.Deg2Rad / Sightline.Pixel);
                    if (col < 0 || col >= Wide || dq > Sightline.Far) continue;
                    float z = Sightline.Height(waves, q) + p.kind.top - Sightline.Drop(dq);
                    float slope = (z - eyeZ) / dq;
                    if (slope <= need[col][Mathf.Clamp(Mathf.RoundToInt(dq), 2, Sightline.Far)]) continue;
                    int row = Mathf.FloorToInt(Horizon - Mathf.Atan(slope) / Sightline.Pixel);
                    if (row < 0 || row >= Tall) continue;
                    float solid = each * Mathf.Max((eyeZ - z) / dq, 0f) / (dq * dq) / (Sightline.Pixel * Sightline.Pixel) + each * p.kind.top / p.length / (dq * dq) / (Sightline.Pixel * Sightline.Pixel);
                    int k = row * Wide + col;
                    cover[k] += solid;
                    var hue = Color.Lerp(SkyLow, p.kind.colour, air.Seen(dq));
                    paint[k] += new Vector3(hue.r, hue.g, hue.b) * solid;
                    any = true;
                }
            if (any) shown++;
        }
        for (int k = 0; k < cover.Length; k++)
        {
            if (cover[k] <= 0f) continue;
            int x = k % Wide, y = k / Wide;
            var mean = paint[k] / cover[k];
            Put(png, x, y, Color.Lerp(Get(png, x, y), new Color(mean.x, mean.y, mean.z), Mathf.Min(1f, cover[k])));
        }
        return png;
    }

    public static void Paste(Png into, Png from, int fx, int fy, int w, int h, int tx, int ty, int scale)
    {
        for (int y = 0; y < h * scale; y++)
            for (int x = 0; x < w * scale; x++)
            {
                var v = from.Get(fx + x / scale, fy + y / scale);
                into.Set(tx + x, ty + y, (byte)v.x, (byte)v.y, (byte)v.z);
            }
    }

    public static void Box(Png png, int x0, int y0, int w, int h, Color c)
    {
        for (int x = x0 - 1; x <= x0 + w; x++) { Put(png, x, y0 - 1, c); Put(png, x, y0 + h, c); }
        for (int y = y0 - 1; y <= y0 + h; y++) { Put(png, x0 - 1, y, c); Put(png, x0 + w, y, c); }
    }

    public static void Sheet(string path, int seed, List<Piece> pieces, (Vector2 at, float heading, float level, string label)[] places, float eye, double t, Air air)
    {
        int band = 14 + Tall + 4 + Tall + 4 + CropTall * Zoom + 10;
        var sheet = new Png(Wide, band * places.Length);
        for (int y = 0; y < sheet.height; y++)
            for (int x = 0; x < Wide; x++) sheet.Set(x, y, 26, 26, 26);
        int cx = (Wide - CropWide) / 2, cy = Horizon - 6;
        for (int i = 0; i < places.Length; i++)
        {
            var pl = places[i];
            int top = i * band;
            var bare = Strip(seed, null, pl.at, pl.heading, eye, pl.level, t, air, out _);
            var weed = Strip(seed, pieces, pl.at, pl.heading, eye, pl.level, t, air, out int shown);
            Font.Write(sheet, 4, top + 3, pl.label + "   TOP: NO WEED   MIDDLE: WEED (" + shown + " PIECES IN VIEW)   BOTTOM: MIDDLE X4", 2, 230, 230, 230);
            Paste(sheet, bare, 0, 0, Wide, Tall, 0, top + 14, 1);
            Paste(sheet, weed, 0, 0, Wide, Tall, 0, top + 14 + Tall + 4, 1);
            Box(sheet, cx, top + 14 + Tall + 4 + cy, CropWide, CropTall, new Color(1f, 0.85f, 0f));
            Paste(sheet, weed, cx, cy, CropWide, CropTall, 0, top + 14 + 2 * Tall + 8, Zoom);
            System.Console.WriteLine($"  {path}: {pl.label}: {shown} pieces draw in the view");
        }
        sheet.Save(path);
    }
}
