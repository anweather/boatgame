// A worn gorge's plan (#203, D35), made from the made island's river, falls and bridge: where the water runs a metre at a time from the lip to the sea, its level, how wide the floor is on either hand, where the pools are deep, the bends below the bridge, the cave behind the falls, and the way a walker takes: up beside the stream, by the pool, and up the wall in two turns to the bridge's end. Plain sums; the island's own river, rim and bridge stay where the island maker put them.
using System.Collections.Generic;
using UnityEngine;

public sealed class GorgeGiven
{
    public int seed;
    public List<Vector2> at;
    public List<float> bed;
    public int lip, bridge;
    public Vector2 bridgeA, bridgeB;
    public float deckA, deckB;
    public System.Func<Vector2, float> uncut;
    public List<(Vector2 toward, float wide)> neighbours = new();
    public Color cliff, turf;
}

public struct GorgeStep
{
    public Vector2 at, down;
    public float water, bed, channel, half, wideA, wideB, high;
}

public sealed class GorgeLine
{
    public const float PoolAt = 10f, PoolRound = 11.5f, PoolDeep = 4.4f, Bend = 13f, SwayBack = 8f, BendPast = 11f, BendLong = 64f, SwayLong = 52f;
    public const float LowerHalf = 21f, LowerDeep = 4.6f, WayWide = 1.9f, HeadRoom = 3.5f, TurnAt = 26f, Low = 0.95f, WaterOver = 0.3f;
    public const float CaveDeep = 11f, CaveWide = 7.5f, CaveTall = 6f, CaveFloor = 0.7f;

    public readonly GorgeGiven given;
    public readonly GorgeStep[] steps;
    public readonly float LowerFrom, LowerTo, WayFrom, BendFrom, BendTo, SwayTo;
    public readonly float bridgeAt, sideA, turnHigh, topAt, topHigh, wallTo;
    public readonly Vector2 Lip;
    public readonly float lipHigh;

    public int Length => steps.Length;

    public GorgeLine(GorgeGiven given)
    {
        this.given = given;
        var way = Even(given.at, given.lip, out var from);
        int bridge = 0;
        float least = float.MaxValue;
        var middle = (given.bridgeA + given.bridgeB) * 0.5f;
        for (int k = 0; k < way.Count; k++)
            if ((way[k] - middle).sqrMagnitude < least) (least, bridge) = ((way[k] - middle).sqrMagnitude, k);
        bridgeAt = bridge;
        (LowerFrom, LowerTo, WayFrom) = (bridge - LowerHalf, bridge + LowerHalf, bridge - LowerHalf - 4f);
        (BendFrom, BendTo, SwayTo) = (bridge + BendPast, bridge + BendPast + BendLong, bridge + BendPast + BendLong + SwayLong);
        var along = (way[Mathf.Min(bridge + 3, way.Count - 1)] - way[bridge - 3]).normalized;
        sideA = Vector2.Dot(given.bridgeA - middle, Left(along)) >= 0f ? 1f : -1f;
        var bent = new List<Vector2>(way);
        for (int k = 1; k < way.Count - 1; k++)
        {
            var side = Left((way[Mathf.Min(k + 6, way.Count - 1)] - way[Mathf.Max(k - 6, 0)]).normalized) * sideA;
            bent[k] = way[k] - side * (Bend * Hump(k, BendFrom, BendTo) - SwayBack * Hump(k, BendTo - 12f, SwayTo));
        }
        for (int pass = 0; pass < 6; pass++)
            for (int k = 1; k < bent.Count - 1; k++) bent[k] = (bent[k - 1] + bent[k] * 2f + bent[k + 1]) * 0.25f;
        steps = new GorgeStep[bent.Count];
        lipHigh = given.bed[given.lip] + WaterOver;
        Lip = bent[0];
        float level = float.MaxValue;
        for (int k = 0; k < steps.Length; k++)
        {
            var ahead = (bent[Mathf.Min(k + 2, bent.Count - 1)] - bent[Mathf.Max(k - 2, 0)]).normalized;
            float s = k, ground = given.uncut(bent[k]), bed = Mathf.Lerp(given.bed[from[k].at], given.bed[Mathf.Min(from[k].at + 1, given.bed.Count - 1)], from[k].on);
            if (k < 24) bed = given.bed[given.lip + 1];
            level = Mathf.Min(level, bed + WaterOver);
            steps[k] = new GorgeStep { at = bent[k], down = ahead, water = level, high = ground };
        }
        Levels();
        float walls = 0f;
        for (int k = 0; k < steps.Length; k++)
        {
            float s = k, high = Mathf.Max(0f, steps[k].high - steps[k].water);
            if (high > 5f && k > 60) walls = k;
            float bend = Hump(s, BendFrom, BendTo), back = Hump(s, BendTo - 12f, SwayTo);
            float wander = GorgeNoise.Along(s / 17f, given.seed + 5), lower = Hump(s, LowerFrom - 6f, LowerTo + 6f);
            steps[k].half = Mathf.Lerp(2.3f + 0.4f * GorgeNoise.Along(s / 9f, given.seed + 6), 4.3f, Mathf.Clamp01(lower * 3f));
            steps[k].wideA = Mathf.Lerp(5.6f + 0.9f * wander + 1.6f * bend - 1.2f * back, 6f, Mathf.Clamp01(lower * 3f));
            steps[k].wideB = Mathf.Lerp(4.2f + 0.8f * GorgeNoise.Along(s / 14f, given.seed + 7) - 0.4f * bend + 1.2f * back, 4.6f, Mathf.Clamp01(lower * 3f));
            steps[k].channel = Mathf.Lerp(-1.5f - 0.8f * bend + 2.2f * back + 0.5f * wander, -0.4f, Mathf.Clamp01(lower * 3f));
        }
        wallTo = walls;
        topAt = bridgeAt - 1.5f;
        topHigh = given.deckA;
        turnHigh = Mathf.Lerp(steps[(int)TurnAt].water + Low, topHigh, 0.4f);
    }

    static Vector2 Left(Vector2 way) => new(-way.y, way.x);

    public Vector2 Across(int k) => Left(steps[k].down) * sideA;

    public static float Hump(float s, float from, float to)
    {
        if (s <= from || s >= to) return 0f;
        float t = (s - from) / (to - from), u = 4f * t * (1f - t);
        return u * u * (3f - 2f * u);
    }

    static List<Vector2> Even(List<Vector2> at, int first, out List<(int at, float on)> from)
    {
        var way = new List<Vector2>();
        from = new List<(int, float)>();
        float left = 0f;
        for (int k = first; k + 1 < at.Count; k++)
        {
            float long_ = (at[k + 1] - at[k]).magnitude;
            for (; left < long_; left += 1f)
            {
                way.Add(Vector2.Lerp(at[k], at[k + 1], left / long_));
                from.Add((k, left / long_));
            }
            left -= long_;
        }
        return way;
    }

    void Levels()
    {
        float pool = steps[8].water, under = steps[Mathf.Min((int)LowerTo, steps.Length - 1)].water;
        for (int k = 0; k < steps.Length; k++)
        {
            float s = k;
            if (s <= 23f) steps[k].water = pool;
            else if (s < 31f) steps[k].water = pool - 1.1f * Step((s - 23f) / 8f);
            else if (s < LowerFrom - 6f) steps[k].water = Mathf.Lerp(pool - 1.1f, under + 0.7f, (s - 31f) / (LowerFrom - 37f));
            else if (s < LowerFrom) steps[k].water = under + 0.7f * (1f - Step((s - LowerFrom + 6f) / 6f));
            else if (s <= LowerTo) steps[k].water = under;
            steps[k].water = k > 0 ? Mathf.Min(steps[k].water, steps[k - 1].water) : steps[k].water;
        }
    }

    static float Step(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    public bool WayHigh(float s, int turn, out float y)
    {
        y = 0f;
        if (turn == 0)
        {
            if (s < TurnAt - 3.5f || s > WayFrom) return false;
            float low = steps[(int)WayFrom].water + Low;
            y = Mathf.Lerp(low, turnHigh, Mathf.Clamp01((WayFrom - s) / (WayFrom - TurnAt)));
            return true;
        }
        if (s < TurnAt - 3.5f || s > topAt + 3f) return false;
        y = Mathf.Lerp(turnHigh, topHigh, Mathf.Clamp01((s - TurnAt) / (topAt - TurnAt)));
        return true;
    }

    public Vector3 Place(float s, float n, float y)
    {
        float k = Mathf.Clamp(s, 0f, steps.Length - 1.001f);
        int i = (int)k;
        var at = Vector2.Lerp(steps[i].at, steps[i + 1].at, k - i);
        var side = Vector2.Lerp(Across(i), Across(i + 1), k - i);
        return new Vector3(at.x + side.x * n, y, at.y + side.y * n);
    }

    public float Water(float s)
    {
        float k = Mathf.Clamp(s, 0f, steps.Length - 1.001f);
        int i = (int)k;
        return Mathf.Lerp(steps[i].water, steps[i + 1].water, k - i);
    }
}
