using System;
using UnityEngine;

// A top view of an island's reef and lagoon at a low water: land, the water's depth, the crest awash and the crest dry, with the ring's openings marked.
public static class Map
{
    public static void Draw(Island i, float level, float awash, float cell, string path, string title)
    {
        var ring = i.ring;
        float reach = 0f;
        for (int k = 0; k < ring.rays; k++) reach = Mathf.Max(reach, ring.crestAt[k]);
        reach += 60f;
        int n = (int)(2f * reach / cell);
        var png = new Png(n, n + 30);
        for (int y = 0; y < n + 30; y++)
            for (int x = 0; x < n; x++) png.Set(x, y, 250, 250, 246);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var at = ring.middle + new Vector2(-reach + (x + 0.5f) * cell, reach - (y + 0.5f) * cell);
                float h = i.plan.Shape(at, out _, out _, out _, false);
                byte r, g, b;
                if (h >= 0f) (r, g, b) = (196, 186, 150);
                else if (h > level) (r, g, b) = (150, 80, 40);
                else if (h > level - awash) (r, g, b) = (235, 140, 40);
                else
                {
                    float d = Mathf.Clamp01((level - h) / 8f);
                    (r, g, b) = ((byte)Mathf.Lerp(170f, 20f, d), (byte)Mathf.Lerp(225f, 60f, d), (byte)Mathf.Lerp(230f, 120f, d));
                }
                png.Set(x, y + 30, r, g, b);
            }
        foreach (var o in ring.Openings(0.9f, 3f))
        {
            int k = ring.Nearest(o.bearing);
            float a = o.bearing * Mathf.Deg2Rad;
            var at = ring.middle + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (ring.crestAt[k] + 25f);
            int px = (int)((at.x - ring.middle.x + reach) / cell), py = (int)((reach - (at.y - ring.middle.y)) / cell) + 30;
            for (int d = -4; d <= 4; d++)
            {
                png.Set(px + d, py, 200, 20, 20);
                png.Set(px, py + d, 200, 20, 20);
            }
            Font.Write(png, px + 6, py - 4, $"{-o.deepest:0.0} M", 2, 200, 20, 20);
        }
        Font.Write(png, 6, 8, title, 2, 30, 30, 30);
        png.Save(path);
    }
}
