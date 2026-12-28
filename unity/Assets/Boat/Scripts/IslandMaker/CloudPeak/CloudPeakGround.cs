using UnityEngine;

// The mountain above the clouds (brief 312) as plain arithmetic: how high its ground is at a point, in metres from its middle, east and north. A cone that steepens as it rises, ridged by its own noise, inside the square every island keeps to; on the side of LiftBearing a bay is bitten out of it and a wall goes up from the harbour's shelf to the town's shoulder in three pitches, with two ledges between where the lift changes ropes. Any thread, no scene.
public static class CloudPeakGround
{
    public const float Summit = 2600f, Town = 2250f, Harbour = 5f, FirstLedge = 750f, SecondLedge = 1500f;
    public const float Shore = 2520f, ShoreBends = 0.055f, Foot = 0.5f, Sharp = 1.8f, Ribs = 430f, RibAcross = 760f, RibFine = 290f, RibsFrom = 0.06f, RibsWhole = 0.32f;
    public const float ShoulderBearing = 118f, ShoulderOut = 1010f, ShoulderHigh = 420f, ShoulderWide = 430f;
    public const float LiftBearing = 332f, WallFrom = 286f, WallTo = 339f, WallSoft = 13f;
    public const float BayShore = 1500f, ShelfInner = 1330f, WallTop = 590f, LedgeDeep = 26f, WallFolds = 74f, SeaFalls = 0.16f, Deepest = -60f;
    public const float Farthest = 2850f;
    public const int Seed = 312;

    public static readonly float[] LedgeHeights = { Harbour, FirstLedge, SecondLedge, Town };

    public static Vector2 Compass(float bearing) => new Vector2(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));

    public static float Bearing(Vector2 p) => Mathf.Repeat(Mathf.Atan2(p.x, p.y) * Mathf.Rad2Deg, 360f);

    public static float Eased(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float Noise(Vector2 p, int salt)
    {
        int i = Mathf.FloorToInt(p.x), j = Mathf.FloorToInt(p.y);
        float u = Eased(0f, 1f, p.x - i), v = Eased(0f, 1f, p.y - j);
        return 2f * Mathf.Lerp(Mathf.Lerp(Seeded.Grain(Seed + salt, i, j), Seeded.Grain(Seed + salt, i + 1, j), u), Mathf.Lerp(Seeded.Grain(Seed + salt, i, j + 1), Seeded.Grain(Seed + salt, i + 1, j + 1), u), v) - 1f;
    }

    public static float Rough(Vector2 p, float across, int turns, int salt)
    {
        float sum = 0f, share = 1f, whole = 0f;
        for (int k = 0; k < turns; k++)
        {
            sum += share * Noise(p / across + new Vector2(13.7f, 7.1f) * k, salt + k);
            whole += share;
            share *= 0.5f;
            across *= 0.47f;
        }
        return sum / whole;
    }

    public static float WallShare(float bearing) => Eased(WallFrom - WallSoft, WallFrom, bearing) * (1f - Eased(WallTo, WallTo + WallSoft, bearing));

    static float Cone(Vector2 p, float r)
    {
        var way = r > 1e-3f ? p / r : Vector2.up;
        float shore = Shore * (1f + ShoreBends * (Noise(way * 2.3f + new Vector2(5f, 9f), 1) + 0.5f * Noise(way * 6.1f, 2)));
        float inland = 1f - r / shore;
        if (inland <= 0f) return Mathf.Max(Deepest, inland * shore * SeaFalls);
        float rise = Foot * inland + (1f - Foot) * Mathf.Pow(inland, Sharp);
        float broad = 1f - Mathf.Abs(Noise(p / RibAcross + new Vector2(3f, 11f), 3)), fine = 1f - Mathf.Abs(Noise(p / RibFine, 4));
        float ribs = Ribs * ((broad - 0.64f) + 0.33f * (fine - 0.64f)) * Eased(RibsFrom, RibsWhole, inland) * (1f - 0.9f * Eased(0.72f, 0.96f, inland));
        float shoulder = ShoulderHigh * Mathf.Exp(-(p - Compass(ShoulderBearing) * ShoulderOut).sqrMagnitude / (ShoulderWide * ShoulderWide));
        return Summit * rise + ribs + shoulder + 16f * Rough(p, 130f, 3, 5) * Eased(0.02f, 0.2f, inland) * (1f - Eased(0.9f, 1f, inland));
    }

    public static float WallRadius(float height)
    {
        float up = Mathf.Clamp01((height - Harbour) / (Town - Harbour));
        return Mathf.Lerp(ShelfInner, WallTop, up);
    }

    static float Wall(float r)
    {
        if (r > ShelfInner)
        {
            if (r > BayShore) return Mathf.Max(Deepest, (BayShore - r) * SeaFalls * 1.6f);
            return Mathf.Lerp(0f, Harbour, Eased(BayShore, BayShore - 45f, r));
        }
        if (r < WallTop) return Mathf.Lerp(Summit, Town, Eased(0f, 1f, r / WallTop));
        for (int k = 1; k < LedgeHeights.Length; k++)
        {
            float foot = WallRadius(LedgeHeights[k - 1]) - (k > 1 ? LedgeDeep : 0f), head = WallRadius(LedgeHeights[k]);
            if (r > foot) return LedgeHeights[k - 1];
            if (r > head) return Mathf.Lerp(LedgeHeights[k - 1], LedgeHeights[k], (foot - r) / (foot - head));
        }
        return Town;
    }

    public static float Natural(Vector2 p)
    {
        float r = p.magnitude, share = WallShare(Bearing(p)) * Eased(60f, WallTop, r);
        float cone = Cone(p, r);
        if (share <= 0f) return cone;
        float along = Bearing(p) * Mathf.Deg2Rad * 1000f, open = 1f - OnALedge(p);
        float folds = WallFolds * (1f - Mathf.Abs(Noise(new Vector2(along / 170f, r / 700f), 9))) + 0.45f * WallFolds * Noise(new Vector2(along / 52f, r / 260f), 10) - 0.5f * WallFolds;
        float wall = Wall(r + folds * open * Eased(ShelfInner + 60f, ShelfInner - 120f, r) * Eased(WallTop - 40f, WallTop + 160f, r));
        return Mathf.Lerp(cone, wall, share);
    }

    static float OnALedge(Vector2 p)
    {
        float off = Mathf.Abs(Mathf.DeltaAngle(Bearing(p), LiftBearing)) * Mathf.Deg2Rad * p.magnitude;
        return 1f - Eased(22f, 150f, off);
    }

    public static float RadiusAt(float bearing, float height)
    {
        var way = Compass(bearing);
        float low = 40f, high = Farthest;
        for (float r = Farthest; r > 40f; r -= 20f)
            if (Natural(way * r) >= height)
            {
                low = r;
                high = r + 20f;
                break;
            }
        for (int k = 0; k < 18; k++)
        {
            float middle = (low + high) * 0.5f;
            if (Natural(way * middle) >= height) low = middle;
            else high = middle;
        }
        return low;
    }

    public static float RadiusNear(float bearing, float height, float from)
    {
        const float Look = 3f;
        var way = Compass(bearing);
        bool under = Natural(way * from) < height;
        float low = from, high = from;
        for (float r = from; r > 40f && r < Farthest; r += under ? -Look : Look)
        {
            if (Natural(way * r) < height == under) continue;
            low = under ? r : r - Look;
            high = under ? r + Look : r;
            break;
        }
        for (int k = 0; k < 12; k++)
        {
            float middle = (low + high) * 0.5f;
            if (Natural(way * middle) >= height) low = middle;
            else high = middle;
        }
        return low;
    }

    public static float Slope(Vector2 p, float across = 12f)
    {
        float x = Natural(p + new Vector2(across, 0f)) - Natural(p - new Vector2(across, 0f)), z = Natural(p + new Vector2(0f, across)) - Natural(p - new Vector2(0f, across));
        return Mathf.Sqrt(x * x + z * z) / (2f * across);
    }
}
