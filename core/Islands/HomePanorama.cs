// The grown home island seen from the village's dock head at eye height (C151): its heights marched column by column over the island tool's 2 m grid, tinted by the flora's zones, lit by the sun, hazed with distance, with the cloud cap lying on the ridge's top.
using System;
using System.Threading.Tasks;
using UnityEngine;

public static class Panorama
{
    public const int Wide = 1800, High = 640, Fine = 2;
    public const float Field = 66f, Deck = 1.1f, Eye = 1.6f, Far = 4500f, HazeReach = 2400f, HorizonRow = 0.8f;
    public const float CapLow = 228f, CapHigh = 296f, CapNear = 500f, CapFar = 1900f, CapStep = 12f;

    public static void Draw(string path, IslandPlan plan, float[] heights, GrownZone[] zones, int size, float pixel, Vector2 from, Vector2 toward, Func<GrownZone, (float r, float g, float b)> tint)
    {
        var corner = plan.centre - new Vector2(plan.half, plan.half);

        float HeightAt(Vector2 at)
        {
            var g = (at - corner) / pixel;
            int i = Mathf.FloorToInt(g.x), j = Mathf.FloorToInt(g.y);
            if (i < 0 || j < 0 || i >= size - 1 || j >= size - 1) return -28f;
            float fx = g.x - i, fy = g.y - j;
            float a = Mathf.Lerp(heights[j * size + i], heights[j * size + i + 1], fx);
            float b = Mathf.Lerp(heights[(j + 1) * size + i], heights[(j + 1) * size + i + 1], fx);
            return Mathf.Lerp(a, b, fy);
        }

        GrownZone ZoneAt(Vector2 at)
        {
            var g = (at - corner) / pixel;
            int i = Mathf.Clamp(Mathf.RoundToInt(g.x), 0, size - 1), j = Mathf.Clamp(Mathf.RoundToInt(g.y), 0, size - 1);
            return zones[j * size + i];
        }

        (float r, float g, float b) TintAt(Vector2 at)
        {
            var g = (at - corner) / pixel;
            int i = Mathf.Clamp(Mathf.FloorToInt(g.x), 0, size - 2), j = Mathf.Clamp(Mathf.FloorToInt(g.y), 0, size - 2);
            float fx = Mathf.Clamp01(g.x - i), fy = Mathf.Clamp01(g.y - j);
            var a = Mix(tint(zones[j * size + i]), tint(zones[j * size + i + 1]), fx);
            var b = Mix(tint(zones[(j + 1) * size + i]), tint(zones[(j + 1) * size + i + 1]), fx);
            return Mix(a, b, fy);
        }

        var forward = (toward - from).normalized;
        var right = new Vector2(forward.y, -forward.x);
        int wide = Wide * Fine, high = High * Fine;
        float focal = wide * 0.5f / Mathf.Tan(Field * 0.5f * Mathf.Deg2Rad);
        float horizon = high * HorizonRow;
        float eye = Mathf.Max(Deck, HeightAt(from)) + Eye;
        Console.WriteLine($"panorama: from {from}, ground {HeightAt(from):0.0} m, eye {eye:0.0} m, looking {forward}");
        var sun = new Vector3(0.25f, 0.5f, 0.85f).normalized;
        var haze = (r: 0.74f, g: 0.81f, b: 0.88f);
        var colour = new (float r, float g, float b)[wide * high];
        var depthOf = new float[wide * high];

        Parallel.For(0, wide, i =>
        {
            float sx = (i + 0.5f - wide * 0.5f) / focal;
            var dir = (forward + right * sx).normalized;
            float cosine = Vector2.Dot(dir, forward);
            int next = high;
            float z = 0.5f;
            while (z < Far && next > 0)
            {
                var p = from + dir * z;
                float h = HeightAt(p);
                float depth = z * cosine;
                float top = Mathf.Max(h, 0f);
                int row = Mathf.CeilToInt(horizon - focal * (top - eye) / depth);
                if (row < next)
                {
                    var c = h > 0f ? Land(p, h, depth) : Water(h, depth, ZoneAt(p));
                    float f = 1f - Mathf.Exp(-depth / HazeReach);
                    c = Mix(c, haze, f * 0.85f);
                    for (int r = Mathf.Max(0, row); r < next; r++)
                    {
                        colour[r * wide + i] = c;
                        depthOf[r * wide + i] = depth;
                    }
                    next = Mathf.Max(0, row);
                }
                z += Mathf.Max(0.25f, z * 0.004f);
            }
            for (int r = 0; r < next; r++)
            {
                float up = Mathf.Clamp01((horizon - r) / horizon);
                colour[r * wide + i] = (Mathf.Lerp(0.8f, 0.42f, up), Mathf.Lerp(0.87f, 0.6f, up), Mathf.Lerp(0.94f, 0.86f, up));
                depthOf[r * wide + i] = float.MaxValue;
            }
        });

        Parallel.For(0, high, r =>
        {
            float rise = (horizon - r) / focal;
            if (eye + rise * CapFar < CapLow - 20f || eye + rise * CapNear > CapHigh + 20f) return;
            for (int i = 0; i < wide; i++)
            {
                float sx = (i + 0.5f - wide * 0.5f) / focal;
                var dir = (forward + right * sx).normalized;
                float cosine = Vector2.Dot(dir, forward);
                float stop = depthOf[r * wide + i], thick = 0f;
                for (float d = CapNear; d < CapFar && d < stop; d += CapStep)
                {
                    float alt = eye + rise * d;
                    if (alt < CapLow - 20f || alt > CapHigh + 20f) continue;
                    var p = from + dir * (d / cosine);
                    float ground = HeightAt(p);
                    float over = Mathf.Clamp01((ground - (GrownHome.CapBase - 90f)) / 90f);
                    if (over <= 0f) continue;
                    float band = Mathf.Clamp01((alt - CapLow + 20f) / 40f) * Mathf.Clamp01((CapHigh + 20f - alt) / 50f);
                    var q = p * 0.011f + new Vector2(alt * 0.017f, alt * 0.009f);
                    float puff = IslandPlan.Noise(q) + 0.5f * IslandPlan.Noise(q * 2.3f + new Vector2(5f, 3f)) + 0.25f * IslandPlan.Noise(q * 5.1f + new Vector2(17f, 1f));
                    thick += Mathf.Clamp01(puff * 1.6f + 0.3f) * band * over * CapStep * 0.05f;
                }
                if (thick <= 0f) continue;
                float alpha = 1f - Mathf.Exp(-thick);
                float shade = Mathf.Lerp(0.98f, 0.86f, Mathf.Clamp01(thick / 3f));
                colour[r * wide + i] = Mix(colour[r * wide + i], (shade, shade, Mathf.Min(1f, shade + 0.02f)), alpha * 0.9f);
            }
        });

        var picture = new Picture(Wide, High);
        for (int r = 0; r < High; r++)
            for (int i = 0; i < Wide; i++)
            {
                float cr = 0f, cg = 0f, cb = 0f;
                for (int dy = 0; dy < Fine; dy++)
                    for (int dx = 0; dx < Fine; dx++)
                    {
                        var c = colour[(r * Fine + dy) * wide + i * Fine + dx];
                        cr += c.r;
                        cg += c.g;
                        cb += c.b;
                    }
                float k = 1f / (Fine * Fine);
                picture.Set(i, r, cr * k, cg * k, cb * k);
            }
        picture.Save(path);

        (float r, float g, float b) Land(Vector2 p, float h, float depth)
        {
            var zone = ZoneAt(p);
            var t = TintAt(p);
            float gx = (HeightAt(p + new Vector2(pixel, 0f)) - HeightAt(p - new Vector2(pixel, 0f))) / (2f * pixel);
            float gz = (HeightAt(p + new Vector2(0f, pixel)) - HeightAt(p - new Vector2(0f, pixel))) / (2f * pixel);
            var normal = new Vector3(-gx, 1f, -gz).normalized;
            float lit = 0.32f + 0.8f * Mathf.Max(0f, Vector3.Dot(normal, sun));
            bool canopy = zone != GrownZone.Strand && zone != GrownZone.Top && zone != GrownZone.Gardens;
            float grain = canopy ? Mathf.Clamp01(500f / depth) * (0.22f * IslandPlan.Noise(p * 0.3f) + 0.14f * IslandPlan.Noise(p * 0.9f + new Vector2(9f, 4f))) : 0f;
            var c = (r: t.r * lit * (1f + grain), g: t.g * lit * (1f + grain), b: t.b * lit * (1f + grain));
            float mist = Mathf.Clamp01((h - (GrownHome.CapBase - 15f)) / 100f) * 0.45f;
            return Mix(c, (0.86f, 0.89f, 0.91f), mist);
        }

        (float r, float g, float b) Water(float h, float depth, GrownZone zone)
        {
            (float r, float g, float b) body = zone == GrownZone.Reef ? (0.42f, 0.66f, 0.62f) : h > -9f ? (0.16f, 0.5f, 0.56f) : (0.07f, 0.2f, 0.34f);
            float sheen = Mathf.Clamp(1f - eye / Mathf.Max(1f, depth) * 6f, 0.2f, 0.8f);
            return Mix(body, (0.72f, 0.82f, 0.92f), sheen);
        }
    }

    static (float r, float g, float b) Mix((float r, float g, float b) a, (float r, float g, float b) b, float k)
        => (Mathf.Lerp(a.r, b.r, k), Mathf.Lerp(a.g, b.g, k), Mathf.Lerp(a.b, b.b, k));
}
