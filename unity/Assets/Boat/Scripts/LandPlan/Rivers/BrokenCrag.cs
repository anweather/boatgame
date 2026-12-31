// The crag over the valley isle's spring as rock breaks (#1770, -worn-valley with -river-to-follow): one leaning mass, steep to the west and going down to the east in steps of unlike height, a slanting gap, a low shoulder overgrown beside it, and its foot going up into the hillside at both ends, where the older crag (ValleyRiver.Worked) left a square hollow and a pit.
using UnityEngine;

public static class BrokenCrag
{
    public const float Foot = ValleyRiver.RockFoot, FootRises = 1.15f, FootFrom = 246f, SkewFrom = 246f, Skew = 0.42f, SkewMost = 24f, FallsBehind = 0.95f, RunLeast = 6f, RunMore = 11f, Hollow = 14f, WestLeans = 0.3f, EastLeans = -0.24f, Reaches = 74f, Highest = 60f, Climbs = 3f, BareFrom = 92f, BareTo = 154f;
    const int Seed = ValleyRiver.Seed;

    public static readonly (float e, float n)[] Before =
    {
        (-1.08f, 0.55f), (-0.92f, 0.05f), (-0.78f, -0.28f), (-0.6f, -0.36f), (-0.5f, -0.86f), (-0.34f, -1.1f), (-0.17f, -1.04f), (-0.06f, -0.66f), (0.14f, -0.6f), (0.3f, -0.98f), (0.42f, -0.94f), (0.5f, -0.5f), (0.68f, -0.34f), (0.84f, 0.06f), (0.97f, 0.24f), (1.08f, 0.6f),
    };

    static readonly (float x, float high)[] Rim =
    {
        (66f, 4f), (73f, 9f), (79f, 15f), (86f, 17.5f), (92f, 15f), (96f, 13f), (99f, 26f), (103f, 46f), (109f, 56f), (116f, 57f), (122f, 50f), (127f, 45f), (133f, 38f), (139f, 35f), (143f, 25f), (150f, 23f), (154f, 14f), (160f, 18f), (166f, 16f), (170f, 9f), (177f, 6f), (185f, 1f), (190f, 0f),
    };

    static float Along((float x, float y)[] line, float at)
    {
        int k = 1;
        while (k < line.Length - 1 && line[k].x < at) k++;
        var (a, b) = (line[k - 1], line[k]);
        return Mathf.Lerp(a.y, b.y, Mathf.Clamp01((at - a.x) / (b.x - a.x)));
    }

    public static float Top(Vector2 p) => Foot + Along(Rim, p.x - Skew * Mathf.Clamp(p.y - SkewFrom, -20f, SkewMost) + 2.4f * RiverNoise.At(Seed + 48, p.x / 9f, p.y / 7f));

    static float Box(Vector2 p, float west, float east, float south, float north, float fades) => RiverNoise.Ease(west - fades, west, p.x) * RiverNoise.Ease(east + fades, east, p.x) * RiverNoise.Ease(south - fades, south, p.y) * RiverNoise.Ease(north + fades, north, p.y);

    static float Cleared(Vector2 p, float was)
    {
        float right = Mathf.Min(was, 41.5f + (p.y - 212f) * 0.1f + Mathf.Max(p.x - 158f, 0f) * 0.5f), left = 40f + (p.y - 208f) * 0.26f + Mathf.Max(74f - p.x, 0f) * 0.6f;
        was = Mathf.Lerp(was, right, Box(p, 147f, 172f, 213f, 242f, 9f));
        return Mathf.Lerp(was, left, Box(p, 72f, 90f, 212f, 238f, 9f));
    }

    static float Leans(float x) => Mathf.Lerp(WestLeans, EastLeans, RiverNoise.Ease(132f, 156f, x));

    static float Rock(Vector2 p, float was)
    {
        Vector2 at = ValleyRiver.RockAt, half = ValleyRiver.RockHalf, d = p - at;
        float e = d.x / half.x, outside = Along(Before, e) * half.y - d.y;
        if (Mathf.Abs(e) > 1.12f || outside > 12f || d.y > 90f) return was;
        float foot = Mathf.Min(was, Foot + 0.8f + FootRises * Mathf.Max(p.y - FootFrom, 0f)), rolls = 1.2f * RiverNoise.At(Seed + 41, p.x / 9f, p.y / 9f), top = Top(p) - 1.5f + rolls, spring = (p - ValleyRiver.Spring - new Vector2(0f, Hollow)).magnitude;
        if (Mathf.Abs(e) > 0.75f || d.y > 21f) top = Mathf.Max(was, top - Mathf.Max(-outside - 14f, 0f) * FallsBehind);
        float run = RunLeast + RunMore * Mathf.Clamp01(0.5f + 0.75f * RiverNoise.At(Seed + 43, p.x / 13f, 3.3f)) * RiverNoise.Ease(4f, 11f, spring);
        float rock = Mathf.Lerp(foot, top, RiverNoise.Ease(2.5f, 2.5f + run, -outside - 6.5f * RiverNoise.Ease(9f, 4f, spring)));
        return Mathf.Lerp(was, rock, RiverNoise.Ease(1.1f, 0.84f, Mathf.Abs(e)) * RiverNoise.Ease(11f, 5f, outside));
    }

    public static float Worked(Vector2 p, float was)
    {
        was = Cleared(p, was);
        if (Mathf.Abs(p.x - ValleyRiver.RockAt.x) > Reaches || p.y < 228f || p.y > 350f) return was;
        float leans = Leans(p.x), least = Rock(p, was), rock = 0f, air = 0f;
        for (float up = Highest; up > 0f; up -= Climbs)
        {
            if (Rock(p + Vector2.right * (leans * up), was) - Foot < up)
            {
                air = up;
                continue;
            }
            rock = up;
            break;
        }
        if (rock <= 0f || rock >= Highest) return least;
        for (int k = 0; k < 5; k++)
        {
            float half = 0.5f * (rock + air);
            if (Rock(p + Vector2.right * (leans * half), was) - Foot < half) air = half;
            else rock = half;
        }
        return Foot + rock;
    }
}
