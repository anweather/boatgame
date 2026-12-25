// Where a hand-shaped island's palms, trees, bushes and boulders stand (#1625), roughly and always the same: a place tried every few metres, kept by what the island says grows there, off the ways, the water and the ground the village is to have; and near an eye the low growth between them.
using System.Collections.Generic;
using UnityEngine;

public static class Woods
{
    const float Apart = 5.6f, Near = 1.5f, NearReach = 95f;

    public static List<Grown> Of(SongIsland land)
    {
        var all = new List<Grown>();
        int n = Mathf.FloorToInt((SongIsland.HalfSide - 20f) / Apart);
        for (int j = -n; j <= n; j++)
            for (int i = -n; i <= n; i++)
            {
                float U(int k) => Shaping.Unit(i, j, 1000 + k);
                var p = new Vector2(i + 0.85f * U(0), j + 0.85f * U(1)) * Apart;
                float h = land.Height(p);
                if (h < -2f || land.Vaulted(p, out _, out _)) continue;
                float slope = land.Slope(p);
                if (Boulder(land, p, h, slope, U(2)))
                {
                    float size = 0.7f + 3.2f * U(3) * U(3) * U(3);
                    all.Add(new Grown { plant = Plant.Stone, shape = (int)(U(4) * 2.99f), foot = new Vector3(p.x, h - 0.15f * size, p.y), high = size, turn = U(5) * 6.283f, tone = 0.6f + 0.4f * U(6) });
                    continue;
                }
                if (h < 1.5f || land.WayOff(p) < 2.6f || land.WaterOff(p) < 1.6f) continue;
                float kept = Kept(land, p), palms = land.Palms(p, h, slope) * kept, wood = land.Wood(p, h, slope) * kept, roll = U(7);
                Plant plant;
                float high;
                if (roll < palms * 0.55f)
                {
                    plant = Plant.Palm;
                    high = Mathf.Lerp(8f, 15f, U(8)) * (h < 4f ? 0.9f : 1f);
                }
                else if (U(9) < wood * 0.88f)
                {
                    float kind = U(10) + 0.35f * Shaping.Between(20f, 120f, h) - 0.3f * Shaping.Between(16f, 6f, h);
                    plant = kind > 0.62f ? Plant.Broadleaf : kind > 0.36f ? Plant.Dome : kind > 0.18f ? Plant.Tiers : Plant.Spreading;
                    high = (plant == Plant.Broadleaf ? Mathf.Lerp(12f, 21f, U(11)) : plant == Plant.Dome ? Mathf.Lerp(8f, 14f, U(11)) : plant == Plant.Tiers ? Mathf.Lerp(8f, 13f, U(11)) : Mathf.Lerp(4.5f, 8f, U(11))) * Mathf.Lerp(1f, 0.6f, Shaping.Between(160f, 300f, h)) * Mathf.Lerp(1f, 0.6f, Shaping.Between(0.6f, 1.5f, slope));
                }
                else if (h < 5f ? U(12) < 0.24f * kept : U(12) < 0.2f * kept && slope < 1.4f)
                {
                    plant = U(13) < 0.12f ? Plant.Flowering : Plant.Bush;
                    high = plant == Plant.Flowering ? Mathf.Lerp(2f, 4.2f, U(14)) : Mathf.Lerp(0.8f, 2f, U(14));
                }
                else continue;
                all.Add(new Grown { plant = plant, shape = Shaped(plant, U(15)), foot = new Vector3(p.x, h - 0.15f - 0.4f * slope * (high > 5f ? 1f : 0.3f), p.y), high = high, turn = U(16) * 6.283f, tone = 0.8f + 0.45f * U(17) });
            }
        return all;
    }

    static int Shaped(Plant plant, float u) => plant switch
    {
        Plant.Palm => (int)(u * 4.99f),
        Plant.Tiers or Plant.Spreading or Plant.Bush or Plant.Flowering => u < 0.6f ? 0 : 1,
        _ => 0,
    };

    static bool Boulder(SongIsland land, Vector2 p, float h, float slope, float roll)
    {
        if (h < 2.5f && slope > 0.35f) return roll < 0.5f;
        if (h < 2.5f) return false;
        if (land.WaterOff(p) is > 0.3f and < 5f) return roll < 0.16f;
        return slope < 0.8f && roll < 0.016f;
    }

    static float Kept(SongIsland land, Vector2 p)
    {
        float village = Mathf.Min((p - land.Village).magnitude, (p - land.Growing).magnitude);
        float camp = (p - land.Camp).magnitude, high = (p - land.High).magnitude;
        return Mathf.Lerp(0.1f, 1f, Shaping.Between(48f, 66f, village)) * Shaping.Between(13f, 26f, camp) * Shaping.Between(17f, 30f, high) * Shaping.Between(4f, 16f, Seaward(land, p));
    }

    static float Seaward(SongIsland land, Vector2 p)
    {
        var off = p - land.High;
        var way = (land.Anchorage - land.High).normalized;
        float along = Vector2.Dot(off, way);
        return along < 0f || along > 90f ? 99f : Mathf.Abs(off.x * way.y - off.y * way.x) - 0.35f * along;
    }

    public static List<Grown> Under(SongIsland land, Vector2 eye, Vector2 toward)
    {
        var all = new List<Grown>();
        int n = Mathf.CeilToInt(NearReach / Near), ei = Mathf.RoundToInt(eye.x / Near), ej = Mathf.RoundToInt(eye.y / Near);
        for (int j = ej - n; j <= ej + n; j++)
            for (int i = ei - n; i <= ei + n; i++)
            {
                float U(int k) => Shaping.Unit(i, j, 1100 + k);
                var p = new Vector2(i + 0.9f * U(0), j + 0.9f * U(1)) * Near;
                float off = (p - eye).magnitude, h = land.Height(p);
                if (off < 2.4f || off > NearReach || h < 2.1f || (off > 20f && Vector2.Dot(p - eye, toward) < 0.4f * off)) continue;
                if (land.WayOff(p) < 1.5f || land.WaterOff(p) < 0.6f) continue;
                float slope = land.Slope(p), wood = land.Wood(p, h, slope), clumped = Shaping.Between(0.05f, 0.45f, Shaping.Rough(p, 13f, 2, 1190) + 0.3f * wood);
                float share = (0.03f + 0.3f * clumped) * Mathf.Lerp(0.25f, 1f, Kept(land, p)) * (slope < 1.2f ? 1f : 0.4f);
                if (U(2) > share) continue;
                float kind = U(3);
                var plant = h < 3.4f ? (kind < 0.55f ? Plant.Tuft : Plant.Bush) : kind < 0.5f ? Plant.Fern : kind < 0.72f ? Plant.Tuft : kind < 0.95f ? Plant.Bush : Plant.Flowering;
                float high = plant switch { Plant.Fern => 0.5f + 0.6f * U(4), Plant.Tuft => 0.35f + 0.4f * U(4), Plant.Bush => 0.5f + 0.9f * U(4), _ => 1.2f + 1.4f * U(4) };
                all.Add(new Grown { plant = plant, shape = Shaped(plant, U(5)), foot = new Vector3(p.x, h - 0.05f, p.y), high = high, turn = U(6) * 6.283f, tone = 0.85f + 0.4f * U(7) });
            }
        return all;
    }
}
