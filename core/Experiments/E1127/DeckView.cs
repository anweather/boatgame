// A drawn view from a raft's deck in the plume (E1127): a 60 degree strip at the game's pixel size looking toward land, the core's own waves marched column by column so nearer crests hide what lies behind them, the sea falling away with the drawn world's radius, the air fading all toward the far haze, the island where it shows, and each piece of litter as the mark its size, its showing height and the haze leave; under each strip a four times blow-up round the nearest piece that shows.
using System.Collections.Generic;
using UnityEngine;

public static class DeckView
{
    public const int Wide = 1080, Tall = 130, Horizon = 56, Zoom = 4, CropWide = 240, CropTall = 27;
    public const float Far = 12000f;

    static readonly Color Deep = new Color(0.03f, 0.1f, 0.16f), SkyLow = new Color(0.78f, 0.84f, 0.9f), SkyHigh = new Color(0.45f, 0.62f, 0.86f), Ground = new Color(0.16f, 0.26f, 0.13f);

    public static void Sheet(string path, LitterPlume plume, List<Vector2> axis, double t, Air air, float level, float eye, float[] aways)
    {
        int band = Tall + 4 + Tall + 14;
        var sheet = new E1127Png(Wide, band * aways.Length);
        for (int y = 0; y < sheet.height; y++)
            for (int x = 0; x < Wide; x++) sheet.Set(x, y, 0.1f, 0.1f, 0.1f);
        var waves = Sighting.Sea(plume.seed, level);
        waves.Advance(t);
        for (int i = 0; i < aways.Length; i++)
        {
            var at = LitterPlume.AxisPoint(axis, plume.island.centre, aways[i], out _);
            var panel = Draw(plume, waves, at, t, air, eye, out int fx, out int fy, out int shown, out string near);
            int top = i * band;
            sheet.Paste(panel, 0, 0, Wide, Tall, 0, top, 1);
            int cx = Mathf.Clamp(fx - CropWide / 2, 0, Wide - CropWide), cy = Mathf.Clamp(fy - CropTall / 2, 0, Tall - CropTall);
            for (int x = cx - 2; x < cx + CropWide + 2; x++)
                for (int e = 1; e <= 2; e++) { sheet.Set(x, top + cy - e, 1f, 0.85f, 0f); sheet.Set(x, top + cy + CropTall - 1 + e, 1f, 0.85f, 0f); }
            for (int y = cy - 2; y < cy + CropTall + 2; y++)
                for (int e = 1; e <= 2; e++) { sheet.Set(cx - e, top + y, 1f, 0.85f, 0f); sheet.Set(cx + CropWide - 1 + e, top + y, 1f, 0.85f, 0f); }
            sheet.Paste(panel, cx, cy, CropWide, CropTall, (Wide - CropWide * Zoom) / 2, top + Tall + 4, Zoom);
            sheet.Number(4, top + 4, (int)(aways[i] / 1000f), 2);
            sheet.Number(Wide - 30, top + Tall + 8, shown, 2);
            System.Console.WriteLine($"  view at {aways[i] / 1000f:0} km: {shown} pieces show on the strip; the blow-up: {near}");
        }
        sheet.Save(path);
    }

    static E1127Png Draw(LitterPlume plume, SeaWaves waves, Vector2 at, double t, Air air, float eye, out int focusX, out int focusY, out int shown, out string near)
    {
        var png = new E1127Png(Wide, Tall);
        var island = plume.island;
        float heading = IslandPlan.BearingOf(island.centre - at);
        float eyeZ = Sighting.Height(waves, at) + eye;
        var marchD = new List<float>[Wide];
        var marchRow = new List<float>[Wide];
        for (int c = 0; c < Wide; c++)
        {
            marchD[c] = new List<float>();
            marchRow[c] = new List<float>();
            float az = heading + (c - Wide * 0.5f) * Sighting.Pixel * Mathf.Rad2Deg;
            var way = IslandPlan.Compass(az);
            float least = Tall;
            float d = 3f, prevZ = Sighting.Height(waves, at + way * 2f), prevD = 2f;
            while (d < Far)
            {
                var p = at + way * d;
                float z = Sighting.Height(waves, p) - Sighting.Drop(d);
                bool land = false;
                if ((p - island.centre).sqrMagnitude < 1600f * 1600f)
                {
                    float g = island.Height(p);
                    if (g > 0f) { z = Mathf.Max(z, g - Sighting.Drop(d)); land = true; }
                }
                float row = Horizon - Mathf.Atan2(z - eyeZ, d) / Sighting.Pixel;
                if (row < least)
                {
                    Color col;
                    if (land) col = Ground;
                    else
                    {
                        float slope = (z - prevZ) / Mathf.Max(d - prevD, 0.01f);
                        float graze = Mathf.Atan2(eyeZ - z, d) + Mathf.Atan(slope);
                        float r = 0.02f + 0.98f * Mathf.Pow(1f - Mathf.Clamp01(Mathf.Sin(Mathf.Max(graze, 0f))), 5f);
                        col = Color.Lerp(Deep, SkyLow, r);
                    }
                    col = Color.Lerp(SkyAt(row), col, air.Seen(d));
                    for (int y = Mathf.Max(0, Mathf.FloorToInt(row)); y < Mathf.Min(Tall, Mathf.CeilToInt(least)); y++) png.Set(c, y, col.r, col.g, col.b);
                    least = row;
                }
                marchD[c].Add(d);
                marchRow[c].Add(least);
                prevZ = z;
                prevD = d;
                d += Mathf.Max(0.4f, d * 0.005f);
            }
            for (int y = 0; y < Mathf.Min(Tall, Mathf.FloorToInt(least)); y++)
            {
                var sky = SkyAt(y);
                png.Set(c, y, sky.r, sky.g, sky.b);
            }
        }

        focusX = Wide / 2;
        focusY = Horizon + 4;
        shown = 0;
        near = "none shows";
        float nearest = float.MaxValue;
        foreach (var piece in plume.pieces)
        {
            if (!plume.At(piece, t, out var where)) continue;
            var off = where - at;
            float d = off.magnitude;
            if (d < 5f || d > 2000f) continue;
            float rel = Mathf.DeltaAngle(heading, IslandPlan.BearingOf(off)) * Mathf.Deg2Rad;
            float cc = Wide * 0.5f + rel / Sighting.Pixel;
            if (cc < 0f || cc >= Wide) continue;
            var k = piece.kind;
            float psi = (piece.turn - IslandPlan.BearingOf(off)) * Mathf.Deg2Rad;
            float half = (piece.length * Mathf.Abs(Mathf.Sin(psi)) + k.width * Mathf.Abs(Mathf.Cos(psi))) * 0.5f / d / Sighting.Pixel;
            float baseZ = Sighting.Height(waves, where) - Sighting.Drop(d);
            float rowTop = Horizon - Mathf.Atan2(baseZ + k.top - eyeZ, d) / Sighting.Pixel;
            float rowBase = Horizon - Mathf.Atan2(baseZ - eyeZ, d) / Sighting.Pixel;
            var col = Color.Lerp(SkyAt(Horizon), new Color(k.r, k.g, k.b), air.Seen(d));
            float drawn = 0f;
            for (int x = Mathf.FloorToInt(cc - half); x <= Mathf.FloorToInt(cc + half); x++)
            {
                if (x < 0 || x >= Wide) continue;
                float cover = Mathf.Clamp01(Mathf.Min(x + 1f, cc + half) - Mathf.Max(x, cc - half));
                float hide = Before(marchD[x], marchRow[x], d);
                float bottom = Mathf.Min(rowBase, hide);
                if (bottom <= rowTop) continue;
                for (int y = Mathf.FloorToInt(rowTop); y < Mathf.CeilToInt(bottom); y++)
                {
                    float rows = Mathf.Clamp01(Mathf.Min(y + 1f, bottom) - Mathf.Max(y, rowTop));
                    png.Blend(x, y, col.r, col.g, col.b, cover * rows);
                    drawn += cover * rows;
                }
            }
            if (drawn * k.contrast * air.Seen(d) >= Sighting.Noticed * Sighting.WidthPixels)
            {
                shown++;
                if (d < nearest)
                {
                    nearest = d;
                    focusX = Mathf.RoundToInt(cc);
                    focusY = Mathf.RoundToInt(rowTop);
                    near = $"a {k.name} {piece.length:0.0} m long at {d:0} m, {drawn:0.0} pixels of it showing";
                }
            }
        }
        return png;
    }

    static Color SkyAt(float row) => Color.Lerp(SkyLow, SkyHigh, Mathf.Clamp01((Horizon - row) * Sighting.Pixel / (3f * Mathf.Deg2Rad)) * 0.35f);

    static float Before(List<float> ds, List<float> rows, float d)
    {
        int lo = 0, hi = ds.Count - 1;
        if (ds.Count == 0 || d <= ds[0]) return Tall;
        while (lo < hi)
        {
            int m = (lo + hi + 1) / 2;
            if (ds[m] < d) lo = m; else hi = m - 1;
        }
        return rows[lo];
    }
}
