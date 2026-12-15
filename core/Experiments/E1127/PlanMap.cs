// The plume seen from above (E1127): the forest island, its litter at one moment coloured by kind, rings at 2, 4, 6 and 8 km, the haze's ring where the island itself is lost, the cloud cap's streamer, the plume's middle, and at 2, 4 and 6 km a raft's deck with the ring inside which it can notice a frond.
using System.Collections.Generic;
using UnityEngine;

public static class PlanMap
{
    public const float PerKm = 64f, WideKm = 14f, TallKm = 10f;

    public static void Draw(string path, LitterPlume plume, List<Vector2> axis, double t, Dictionary<int, float> reach)
    {
        int w = (int)(WideKm * PerKm), h = (int)(TallKm * PerKm);
        var png = new E1127Png(w, h);
        var c = plume.island.centre;
        var end = LitterPlume.AxisPoint(axis, c, 8000f, out _);
        var mid = Vector2.Lerp(c, end, 0.5f);
        var low = mid - new Vector2(WideKm, TallKm) * 500f;
        Vector2 ToWorld(int x, int y) => low + new Vector2((x + 0.5f) / PerKm * 1000f, (h - 1 - y + 0.5f) / PerKm * 1000f);
        (int, int) ToPicture(Vector2 p) => ((int)((p.x - low.x) / 1000f * PerKm), h - 1 - (int)((p.y - low.y) / 1000f * PerKm));

        var haze = Sighting.Haze(Fog.HazeSee);
        float hazeRing = 0f;
        for (float d = 100f; d < 10000f; d += 10f) if (haze.Seen(d) >= 0.05f) hazeRing = d;
        var wind = plume.Wind(c);
        float speed = wind.magnitude;
        float capLength = Mathf.Clamp(ForestCap.StreamShortest + ForestCap.StreamPerWind * speed, ForestCap.StreamShortest, ForestCap.StreamLongest);
        var down = wind / speed;

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var p = ToWorld(x, y);
                float r = (p - c).magnitude;
                float cr = 0.05f, cg = 0.12f, cb = 0.22f;
                float along = Vector2.Dot(p - c, down), aside = Mathf.Abs(Vector2.Dot(p - c, new Vector2(-down.y, down.x)));
                if (along > -300f && along < capLength && aside < 350f + along * 0.15f) { cr += 0.05f; cg += 0.05f; cb += 0.06f; }
                if (r < 1600f && plume.island.Height(p) > 0f) { cr = 0.2f; cg = 0.42f; cb = 0.18f; }
                float px = 1000f / PerKm;
                foreach (var ring in new[] { 2000f, 4000f, 6000f, 8000f })
                    if (Mathf.Abs(r - ring) < px * 0.5f) { cr = 0.45f; cg = 0.5f; cb = 0.55f; }
                if (Mathf.Abs(r - hazeRing) < px * 0.6f && ((int)(Mathf.Atan2(p.y - c.y, p.x - c.x) * 40f) & 1) == 0) { cr = 0.95f; cg = 0.7f; cb = 0.2f; }
                png.Set(x, y, cr, cg, cb);
            }

        foreach (var a in axis)
        {
            var (x, y) = ToPicture(a);
            png.Blend(x, y, 1f, 1f, 1f, 0.35f);
        }

        foreach (var p in plume.pieces)
        {
            if (!plume.At(p, t, out var where)) continue;
            var (x, y) = ToPicture(where);
            var k = p.kind;
            float br = 1.6f;
            if (k.id == 0 || k.id == 2) png.Dot(x, y, 1, Mathf.Min(1f, k.r * br), Mathf.Min(1f, k.g * br), Mathf.Min(1f, k.b * br));
            else png.Set(x, y, Mathf.Min(1f, k.r * br * 1.6f), Mathf.Min(1f, k.g * br * 1.6f), Mathf.Min(1f, k.b * br * 1.6f));
        }

        foreach (var a in new[] { 2000f, 4000f, 6000f })
        {
            var at = LitterPlume.AxisPoint(axis, c, a, out _);
            var (x, y) = ToPicture(at);
            float rr = reach[0] / 1000f * PerKm;
            for (int k = 0; k < 90; k++)
            {
                float ang = k * 4f * Mathf.Deg2Rad;
                png.Set(x + Mathf.RoundToInt(Mathf.Cos(ang) * rr), y + Mathf.RoundToInt(Mathf.Sin(ang) * rr), 1f, 1f, 1f);
            }
            png.Dot(x, y, 1, 1f, 1f, 1f);
        }

        foreach (var ring in new[] { 2, 4, 6, 8 })
        {
            var (x, y) = ToPicture(c + IslandPlan.Compass(115f) * (ring * 1000f + 150f));
            png.Number(x - 2, y - 4, ring, 2);
        }

        var (wx, wy) = ToPicture(low + new Vector2(800f, TallKm * 1000f - 800f));
        for (int k = -18; k <= 18; k++) png.Dot(wx + Mathf.RoundToInt(down.x * k), wy - Mathf.RoundToInt(down.y * k), 1, 1f, 1f, 1f);
        var tip = new Vector2(wx + down.x * 18f, wy - down.y * 18f);
        var side = new Vector2(-down.y, -down.x);
        for (int k = 0; k < 8; k++)
        {
            png.Dot(Mathf.RoundToInt(tip.x - down.x * k + side.x * k * 0.6f), Mathf.RoundToInt(tip.y + down.y * k + side.y * k * 0.6f), 1, 1f, 1f, 1f);
            png.Dot(Mathf.RoundToInt(tip.x - down.x * k - side.x * k * 0.6f), Mathf.RoundToInt(tip.y + down.y * k - side.y * k * 0.6f), 1, 1f, 1f, 1f);
        }
        png.Save(path);
    }
}
