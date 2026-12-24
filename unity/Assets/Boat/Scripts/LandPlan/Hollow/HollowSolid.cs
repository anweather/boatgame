// The hollow as a solid: how far inside rock any place lies (over nought is rock), worn out of HollowPlan by the same sums as the gorge (GorgeNoise): a hall whose walls lean and are undercut along their beds, a roof hung with bosses, white terraces with raised rims, pillars that flare where they meet roof and floor, side halls, the cleft that rises to the one hole, and the water gate with its cove open to the sky.
using UnityEngine;

public sealed class HollowSolid
{
    public readonly struct Column
    {
        public readonly float floor, roof, wall, pillar, cleft;
        public readonly bool built;

        public Column(float floor, float roof, float wall, float pillar, float cleft, bool built)
        {
            this.floor = floor;
            this.roof = roof;
            this.wall = wall;
            this.pillar = pillar;
            this.cleft = cleft;
            this.built = built;
        }
    }

    const int Salt = 41;

    public static float Eased(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    static float Noise(float x, float y, float z, float wide, int salt) => GorgeNoise.At(x / wide, y / wide, z / wide, Salt + salt);

    public static float Round(float x, float z)
    {
        float deep = z > 0f ? Mathf.Lerp(HollowPlan.North, HollowPlan.Deep, Eased((x - 62f) / 34f)) : HollowPlan.Deep;
        return Mathf.Sqrt(x * x / (HollowPlan.East * HollowPlan.East) + z * z / (deep * deep));
    }

    public static float Within(float x, float z)
    {
        float round = Round(x, z), reach = round > 1e-4f ? Mathf.Sqrt(x * x + z * z) / round : HollowPlan.Deep;
        return (1f - round) * reach + 9f * Noise(x, 0f, z, 38f, 1) + 3.5f * Noise(x, 0f, z, 13f, 2);
    }

    public static float White(float x, float z)
    {
        if (x < 60f) return 0f;
        float a = x - HollowPlan.Ledge.x, b = z - HollowPlan.Ledge.z, aside = Mathf.Abs(a * HollowPlan.WhiteToward.z - b * HollowPlan.WhiteToward.x);
        return Eased((HollowPlan.WhiteWide + 9f - aside) / 14f);
    }

    static float ToWhite(float x, float y, float z)
    {
        float a = x - HollowPlan.Ledge.x, b = y - HollowPlan.Ledge.y - 1.6f, c = z - HollowPlan.Ledge.z;
        return HollowPlan.WhiteAway - Mathf.Sqrt(a * a + b * b + c * c);
    }

    public static float Floor(float x, float z, out bool built)
    {
        built = false;
        var p = new Vector2(x, z);
        float shore = HollowPlan.Nearest(p, HollowPlan.Shore, out float side) * side;
        float bed = -0.6f - 8.4f * Eased((-shore - 1f) / 26f) + 0.7f * Noise(x, 3f, z, 9f, 3);
        float up = Mathf.Lerp(bed, HollowPlan.Quay, Eased((shore + 0.6f) / 1.1f)), was = HollowPlan.Quay;
        foreach (var (high, rim) in HollowPlan.Rims)
        {
            float t = HollowPlan.Nearest(p, rim, out side) * side;
            float bows = Mathf.Abs(Noise(x, high, z, 6.5f, 4)) * 2.6f - 0.8f + 0.7f * Noise(x, high, z, 2.4f, 5);
            t += bows;
            float share = Eased((t + 1.1f) / 1.5f);
            up = Mathf.Lerp(up, high, share) + 0.24f * Mathf.Max(0f, 1f - Mathf.Abs(t - 0.75f) / 0.6f);
            was = high;
        }
        up += (shore > 0f ? 0.11f : 0f) * Noise(x, 5f, z, 3.1f, 6);
        float mound = Mathf.Sqrt((x - 34f) * (x - 34f) / 1.7f + (z + 60f) * (z + 60f)), piled = 13f * Eased(1f - mound / 36f) * Eased((shore + 2f) / 12f);
        up = Mathf.Max(up, 1.6f * Eased((shore + 1f) / 3f) + piled + piled * 0.22f * Noise(x, 2f, z, 6f, 7) - (shore < 0f ? 20f : 0f));
        foreach (var (at, reach) in HollowPlan.Pads)
        {
            float d = Mathf.Sqrt((x - at.x) * (x - at.x) + (z - at.z) * (z - at.z)) + 0.5f * Noise(x, 8f, z, 2.7f, 8);
            if (d > reach + 1.6f) continue;
            if (d < reach) built = true;
            up = Mathf.Lerp(at.y, up, Eased((d - reach) / 1.5f));
        }
        foreach (var s in HollowSites.All)
        {
            float d = s.OnRock ? s.Off(x, z) : 9f;
            if (d > 2f) continue;
            if (d < 0.3f) built = true;
            up = Mathf.Lerp(s.at.y, up, Eased((d - 0.45f) / 1.2f));
        }
        foreach (var w in HollowPlan.Ways)
        {
            float d = HollowPlan.Off(w.at, x, z, out float high), half = w.wide * 0.5f;
            if (d > half + 2.2f) continue;
            if (d < half) built = true;
            up = Mathf.Lerp(high - 0.03f, up, Eased((d - half - 0.15f) / 1.3f));
        }
        return up;
    }

    public static float Roof(float x, float z)
    {
        float round = Round(x, z), dome = Mathf.Min(HollowPlan.RoofHigh, 27f + (HollowPlan.RoofHigh - 27f) * Mathf.Sqrt(Mathf.Clamp01(1f - round * round * round)) + (z > 60f && x < 70f ? 26f * Eased((z - 60f) / 40f) * Eased((70f - x) / 20f) * Eased((x + 110f) / 25f) : 0f));
        float low = Mathf.Exp(-((x - 74f) * (x - 74f) + (z - 82f) * (z - 82f)) / 1100f);
        float bosses = Noise(x, 60f, z, 24f, 9);
        dome = Mathf.Lerp(dome, Mathf.Max(dome, HollowPlan.WhiteHigh + 9f), White(x, z));
        return Mathf.Lerp(dome, 41f, low * 0.95f) - 9f * Mathf.Max(0f, bosses) - 4f * Mathf.Abs(Noise(x, 70f, z, 11f, 10)) + 3f;
    }

    public Column At(float x, float z)
    {
        float floor = Floor(x, z, out bool built), roof = Roof(x, z), wall = Within(x, z);
        foreach (var w in HollowPlan.Ways)
        {
            float d = HollowPlan.Off(w.at, x, z, out float high);
            if (w.name == "the gate quay" && x > 104f || w.name == "the way to the shout" && x < -100f || w.name == "the school lane" && x > 116f) continue;
            wall = Mathf.Max(wall, w.wide * 0.5f + 1.3f - d);
            roof = Mathf.Max(roof, high + 6f - d * 0.5f);
        }
        float to = Mathf.Sqrt((x + 108f) * (x + 108f) + (z + 58f) * (z + 58f));
        wall = Mathf.Max(wall, 6.5f - to);
        float pillar = -99f;
        foreach (var (px, pz, wide) in HollowPlan.Pillars)
        {
            float dx = x - px, dz = z - pz, d = Mathf.Sqrt(dx * dx + dz * dz);
            if (d > wide + 18f) continue;
            float turn = d > 1e-3f ? GorgeNoise.At(dx / d * 3.4f + px, pz, dz / d * 3.4f, Salt + 11) : 0f, fine = d > 1e-3f ? GorgeNoise.At(dx / d * 8f, pz, dz / d * 8f, Salt + 12) : 0f;
            pillar = Mathf.Max(pillar, wide * (1f + 0.16f * turn + 0.07f * fine) - d);
        }
        return new Column(floor, roof, wall, pillar, 0f, built);
    }

    static float Cleft(float x, float y, float z)
    {
        float u = (y - 84f) / (HollowSun.MouthHigh - 84f);
        if (u < -0.35f) return -99f;
        float t = Mathf.Clamp01(u), round = 1f + 0.35f * Mathf.Max(0f, -u);
        float half = Mathf.Lerp(16f, HollowSun.MouthRadius + 1.4f, Mathf.Sqrt(t)) * round, south = Mathf.Lerp(-99f, -108.7f, t), north = Mathf.Lerp(-22f, -93.9f, t);
        float middle = (south + north) * 0.5f, deep = (north - south) * 0.5f * round, a = (x - HollowSun.Mouth.x) / half, b = (z - middle) / deep;
        return (1f - Mathf.Sqrt(a * a + b * b * Mathf.Abs(b))) * Mathf.Min(half, deep);
    }

    public float Rock(in Column c, float x, float y, float z)
    {
        float open = y - c.floor;
        if ((c.wall < 60f || x > 100f) && !(open < -6f))
        {
            float beds = 1.6f * GorgeNoise.At(x / 40f, y / 2.6f, z / 40f, Salt + 13) + 0.7f * GorgeNoise.At(x / 22f, y / 0.95f, z / 22f, Salt + 14);
            float lean = 0.0011f * (y - 22f) * (y - 22f) - 4f * Eased((9f - y + c.floor) / 9f) * (c.built ? 0f : 0.6f);
            float wall = c.wall - Mathf.Max(0f, lean) + beds * Mathf.Clamp01((open - 0.3f) / 2f) * 0.9f, white = White(x, z);
            open = Mathf.Min(open, white > 0f ? Mathf.Lerp(wall, ToWhite(x, y, z), white) : wall);
        }
        float roof = c.roof - y;
        if (roof < 40f) roof += 2.2f * GorgeNoise.At(x / 7f, y / 9f, z / 7f, Salt + 15) + 0.9f * GorgeNoise.At(x / 2.9f, y / 5f, z / 2.9f, Salt + 16);
        open = Mathf.Min(open, roof);
        if (c.pillar > -14f)
        {
            float foot = Mathf.Max(0f, y - c.floor), head = Mathf.Max(0f, c.roof - y);
            float slip = GorgeNoise.At(x / 3.4f, y / 9f, z / 3.4f, Salt + 17), tier = (y + 2.6f * slip) / 3.7f, skirt = 1f - (tier - Mathf.Floor(tier));
            float bows = GorgeNoise.At(x / 40f, y / 11f, z / 40f, Salt + 23);
            float flares = 2.4f * Mathf.Exp(-foot / 1.7f) + 9f * Mathf.Exp(-head / 7f) + Mathf.Clamp01(foot / 3f) * (0.75f * skirt * skirt + 1.3f * bows) + 0.4f * slip;
            open = Mathf.Min(open, -(c.pillar + flares));
        }
        if (y > 58f) open = Mathf.Max(open, Cleft(x, y, z) + 1.3f * GorgeNoise.At(x / 6f, y / 6f, z / 6f, Salt + 18));
        foreach (var t in HollowPlan.Tubes)
        {
            float d = HollowPlan.Off(t.at, x, z, out float low);
            if (d > t.half + 3f) continue;
            float b = Mathf.Max(0f, y - low - t.high * 0.3f) / (t.high * 0.7f), a = d / t.half, rough = 0.32f * Mathf.Min(t.half, 2.5f) * GorgeNoise.At(x / 2.2f, y / 1.5f, z / 2.2f, Salt + 19);
            float tube = (1f - Mathf.Sqrt(a * a + b * b)) * Mathf.Min(t.half, t.high) + rough * Mathf.Clamp01((y - low) * 0.8f);
            open = Mathf.Max(open, Mathf.Min(tube, y - Mathf.Max(low, low > 0f ? low : c.floor)));
        }
        foreach (var (at, half) in HollowPlan.Halls)
        {
            float a = (x - at.x) / half.x, b = (y - at.y) / half.y, d = (z - at.z) / half.z, r = Mathf.Sqrt(a * a + b * b + d * d);
            if (r > 1.4f) continue;
            open = Mathf.Max(open, Mathf.Min((1f - r) * 11f + 1.2f * GorgeNoise.At(x / 5f, y / 3f, z / 5f, Salt + 20), y - at.y - 0.05f * GorgeNoise.At(x / 3f, 0f, z / 3f, Salt + 21)));
        }
        if (z < -138f)
        {
            float dx = x - HollowPlan.Cove.x, dz = z - HollowPlan.Cove.z, d = Mathf.Sqrt(dx * dx + dz * dz);
            float cove = 17f + 0.12f * Mathf.Max(0f, y) - d + 3.2f * GorgeNoise.At(x / 8f, y / 5f, z / 8f, Salt + 22);
            float low = Mathf.Lerp(-3.5f, 1.2f + 0.09f * Mathf.Max(0f, d - 9f), Eased((x - 146f + (z + 160f) * 0.35f) / 3f));
            open = Mathf.Max(open, Mathf.Min(cove, y - low));
        }
        if (x > 100f && z < -72f)
        {
            float d = HollowPlan.Off(HollowPlan.Kerb.at, x, z, out float high);
            open = Mathf.Min(open, Mathf.Max(d - HollowPlan.Kerb.wide * 0.5f - 0.35f, y - high));
        }
        return -open;
    }

    public float Rock(Vector3 p) => Rock(At(p.x, p.z), p.x, p.y, p.z);

    public Vector3 Out(Vector3 p, float e = 0.35f)
    {
        var n = new Vector3(Rock(p - new Vector3(e, 0f, 0f)) - Rock(p + new Vector3(e, 0f, 0f)), Rock(p - new Vector3(0f, e, 0f)) - Rock(p + new Vector3(0f, e, 0f)), Rock(p - new Vector3(0f, 0f, e)) - Rock(p + new Vector3(0f, 0f, e)));
        return n.normalized;
    }

    public float Ground(float x, float z, float from)
    {
        var c = At(x, z);
        float y = from;
        for (int k = 0; k < 600 && y > -14f; k++)
        {
            if (Rock(c, x, y, z) > 0f)
            {
                float a = y + 0.12f, b = y;
                for (int i = 0; i < 7; i++)
                {
                    float m = (a + b) * 0.5f;
                    if (Rock(c, x, m, z) > 0f) b = m;
                    else a = m;
                }
                return b;
            }
            y -= 0.12f;
        }
        return y;
    }
}
