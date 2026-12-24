// The plan of the hollow, in metres from its middle (x east, z north, y up from the lake): the shore, the rims of its white terraces, the ways and level places cut into it, its pillars, passages and side halls; the rock is worn out of these by HollowSolid, and the town stands on them.
using System.Collections.Generic;
using UnityEngine;

public readonly struct HollowWay
{
    public readonly string name;
    public readonly float wide;
    public readonly Vector3[] at;

    public HollowWay(string name, float wide, params Vector3[] at)
    {
        this.name = name;
        this.wide = wide;
        this.at = at;
    }
}

public readonly struct HollowTube
{
    public readonly float half, high;
    public readonly Vector3[] at;

    public HollowTube(float half, float high, params Vector3[] at)
    {
        this.half = half;
        this.high = high;
        this.at = at;
    }
}

public static class HollowPlan
{
    public const float East = 150f, Deep = 115f, North = 152f, Quay = 1.6f, MarketHigh = 3f, Second = 7f, Third = 12f, Top = 18f, Fourth = 25f, Fifth = 32f, Sixth = 40f, Lake = 0f, RoofHigh = 90f;

    static Vector2 P(float x, float z) => new(x, z);
    static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static readonly Vector3 Ledge = V(-108f, 30f, -58f), LedgeLooks = V(0.86f, -0.16f, 0.48f), Gate = V(112f, 0f, -90f), Cove = V(142f, 0f, -168f);

    public static readonly Vector2[] Shore = { P(-190f, 40f), P(-150f, 40f), P(-112f, 43f), P(-70f, 33f), P(-35f, 26f), P(-13f, 21f), P(-9f, 4f), P(-3f, -14f), P(10f, -30f), P(35f, -42f), P(62f, -56f), P(84f, -70f), P(112f, -84f), P(190f, -95f) };

    public static readonly (float high, Vector2[] rim)[] Rims =
    {
        (MarketHigh, new[] { P(-190f, 62f), P(-100f, 60f), P(-62f, 50f), P(-32f, 41f), P(-15f, 35f), P(-8f, 21f), P(-4f, 5f), P(6f, -9f), P(30f, -20f), P(60f, -32f), P(90f, -44f), P(190f, -52f) }),
        (Second, new[] { P(-190f, 82f), P(-95f, 77f), P(-55f, 67f), P(-25f, 56f), P(5f, 47f), P(26f, 44f), P(37f, 34f), P(41f, 14f), P(52f, -2f), P(80f, -12f), P(190f, -22f) }),
        (Third, new[] { P(-190f, 100f), P(-90f, 95f), P(-50f, 86f), P(-20f, 77f), P(8f, 69f), P(36f, 63f), P(56f, 52f), P(67f, 32f), P(76f, 14f), P(95f, 6f), P(190f, -2f) }),
        (Top, new[] { P(-190f, 140f), P(-70f, 115f), P(-30f, 100f), P(0f, 92f), P(30f, 85f), P(60f, 73f), P(82f, 52f), P(94f, 32f), P(120f, 20f), P(190f, 14f) }),
        (Fourth, Up(0f)),
        (Fifth, Up(8.6f)),
        (Sixth, Up(17.2f)),
    };

    static Vector2[] Up(float by) => new[] { P(-190f, 190f), P(-96f, 124f + by), P(-70f, 124f + by), P(-46f, 117f + by), P(-22f, 111f + by), P(4f, 106.5f + by), P(28f, 101.5f + by), P(44f, 98f + by), P(58f, 104f + by), P(64f, 130f + by), P(190f, 200f) };

    static Vector3[] Row(float up, float by) => new[] { V(-54f, up, 120.9f + by), V(-46f, up, 118.7f + by), V(-22f, up, 112.7f + by), V(4f, up, 108.2f + by), V(28f, up, 103.2f + by), V(44f, up, 99.8f + by) };

    public const float WhiteAway = 257f, WhiteWide = 40f, WhiteHigh = 66f;

    public static readonly Vector3 WhiteToward = V(0.915f, 0f, 0.403f);

    public static readonly HollowWay[] Ways =
    {
        new("the long stair", 2.4f, V(-108f, 30f, -58f), V(-115f, 27.5f, -48f), V(-122f, 23f, -33f), V(-126f, 18f, -16f), V(-127f, 13f, 1f), V(-125f, 7.5f, 19f), V(-119f, 2.6f, 36f), V(-112f, 1.6f, 47f)),
        new("the first street", 4.2f, V(-112f, 1.6f, 47f), V(-90f, 1.6f, 42.5f), V(-70f, 1.6f, 37.5f), V(-50f, 1.6f, 33f), V(-35f, 1.6f, 30f), V(-19f, 1.6f, 26.5f), V(-11f, 2.2f, 24f), V(-4f, 3f, 23f)),
        new("the year stair", 4f, V(8f, 3f, 39f), V(8f, 3f, 42.5f), V(8f, 7f, 50.5f), V(8f, 7f, 64f), V(8f, 12f, 74f), V(8f, 12f, 85.5f), V(8f, 18f, 97f), V(8f, 18f, 101.6f)),
        new("the school steps", 11f, V(29f, 3f, 24f), V(33f, 3f, 24f), V(42f, 7f, 24f), V(46f, 7f, 24f)),
        new("white lane", 3f, V(8f, 7f, 56f), V(-8f, 7f, 59f), V(-26f, 7f, 64f), V(-44f, 7f, 69f), V(-60f, 7f, 75f), V(-80f, 7f, 81f), V(-96f, 7f, 85f)),
        new("the school lane", 3f, V(8f, 7f, 56f), V(22f, 7f, 55.6f), V(32f, 7f, 54.4f), V(41f, 7f, 50.5f), V(46.6f, 7f, 41f), V(47f, 7f, 24f), V(54f, 7f, 10f), V(68f, 7f, 1f), V(90f, 7f, -4f), V(118f, 7f, 1f), V(140f, 7f, 8f)),
        new("the lane nobody lights", 1.9f, V(8f, 12f, 80f), V(-8f, 12f, 83.5f), V(-24f, 12f, 88f), V(-40f, 12f, 94f), V(-54f, 12f, 97f)),
        new("the back lane", 2.4f, V(8f, 12f, 80f), V(24f, 12f, 76f), V(42f, 12f, 71f), V(58f, 12f, 62f), V(70f, 12f, 48f), V(78f, 12f, 30f), V(86f, 12f, 18f)),
        new("the quiet walk", 2f, V(8f, 18f, 99f), V(24f, 18f, 95f), V(42f, 18f, 88f), V(60f, 18f, 82f), V(76f, 18f, 72f), V(90f, 18f, 58f)),
        new("the keepers' row", 2.4f, Row(Fourth, 0f)),
        new("the weavers' row", 2.4f, Row(Fifth, 8.6f)),
        new("the highest row", 2.4f, Row(Sixth, 17.2f)),
        new("the rope walk", 2.6f, V(-104f, 3f, 68f), V(-84f, 3f, 64.4f), V(-68f, 3f, 60.6f)),
        new("the rope stair", 1.8f, V(-96.5f, 1.6f, 44.2f), V(-95.4f, 1.6f, 53f), V(-93.6f, 3f, 58.4f), V(-92.4f, 3f, 65.8f)),
        new("the crooked stair", 1.6f, V(-38f, 1.6f, 31f), V(-38.5f, 1.6f, 37f), V(-39f, 3f, 44f), V(-37f, 3f, 51f), V(-31f, 7f, 61f), V(-29f, 7f, 65f)),
        new("the upper crooked stair", 1.6f, V(-34f, 7f, 68f), V(-34f, 7f, 74f), V(-31f, 12f, 86f), V(-30f, 12f, 90f)),
        new("the smith's way", 2.6f, V(6f, 3f, 6f), V(10f, 3f, -4f), V(15f, 2.4f, -16f), V(20f, 1.6f, -27.9f), V(21.4f, 1.6f, -31.4f), V(24.4f, 5f, -37.6f), V(27.4f, 9f, -43.6f)),
        new("the gate quay", 3f, V(-1f, 3f, 14f), V(-1f, 2.4f, 4f), V(3f, 1.6f, -9f), V(16f, 1.6f, -26f), V(38f, 1.6f, -36f), V(62f, 1.6f, -48f), V(82f, 1.6f, -62f), V(97f, 1.4f, -73f), V(112f, 1.1f, -81.5f), V(121f, 0.9f, -87f), V(134f, 0.9f, -103f), V(134f, 0.9f, -122f), V(145f, 0.9f, -148f), V(152f, 1.2f, -156f)),
        new("the way to the shout", 2.4f, V(-96f, 7f, 85f), V(-104f, 7f, 88f), V(-116f, 7f, 95f)),
        new("the high stair", 2.2f, V(8f, 18f, 101.6f), V(-1f, 25f, 109.4f), V(8.5f, 32f, 116.2f), V(-1f, 40f, 126.4f)),
        new("the west stair", 1.8f, V(-34.6f, 12f, 91.6f), V(-34.4f, 12f, 97.6f), V(-35.6f, 18f, 106.4f), V(-38f, 18f, 109f), V(-50f, 25f, 119.9f), V(-40f, 32f, 125.8f), V(-51f, 40f, 137.2f)),
    };

    public static readonly (Vector3 at, float reach)[] Pads =
    {
        (V(-108f, 30f, -58f), 3.6f), (V(-111.5f, 30f, -62.5f), 4.4f), (V(-116.5f, 30f, -69f), 3.6f), (V(-120f, 30f, -76f), 3.2f), (V(-120.5f, 30f, -86f), 3.2f), (V(12f, 3f, 24f), 15f), (V(2f, 3f, 30f), 11f), (V(22f, 3f, 16f), 11f), (V(30f, 9f, -50f), 10f), (V(54f, 7f, 30f), 9f), (V(-116f, 7f, 95f), 10f), (V(-112f, 1.6f, 47f), 4f),
        (V(8f, 7f, 57f), 6f), (V(8f, 12f, 80f), 5f), (V(74f, 18f, 72f), 7f), (V(166f, 7f, 12f), 16f), (V(84f, 1.6f, -58f), 7f), (V(152f, 1.2f, -158f), 5f), (V(-60f, 3f, 57f), 4.5f), (V(33f, 7f, 45f), 11.4f), (V(60f, 3f, -22f), 9f), (V(34f, 12f, 77f), 6f),
    };

    public static readonly HollowWay Kerb = new("the kerb", 2.6f, V(104f, 1.2f, -77f), V(112f, 1.1f, -81.5f), V(121f, 0.9f, -87f), V(134f, 0.9f, -103f), V(134f, 0.9f, -122f), V(145f, 0.9f, -148f), V(152f, 1.2f, -156f));

    public static readonly HollowTube[] Tubes =
    {
        new(1.25f, 2.6f, V(-107f, 30f, -57f), V(-114f, 30f, -66f), V(-120f, 30f, -74f), V(-121f, 30f, -86f), V(-113f, 30f, -95f)),
        new(5.4f, 7.5f, V(88f, -3f, -76f), V(112f, -3f, -87.5f), V(128f, -3f, -103f), V(128f, -3f, -123f), V(142f, -3f, -152f), V(144f, -3f, -166f)),
        new(1.7f, 3.1f, V(97f, 1.4f, -73f), V(112f, 1.1f, -81.5f), V(121f, 0.9f, -87f), V(134f, 0.9f, -103f), V(134f, 0.9f, -122f), V(145f, 0.9f, -148f), V(152f, 1.2f, -156f)),
        new(2.6f, 4.2f, V(-94f, 7f, 84f), V(-104f, 7f, 88f), V(-116f, 7f, 95f)),
        new(4f, 6f, V(112f, 7f, 0f), V(132f, 7f, 5f), V(150f, 7f, 10f)),
    };

    public static readonly (Vector3 at, Vector3 half)[] Halls = { (V(-122f, 7f, 100f), V(22f, 15f, 17f)), (V(166f, 7f, 12f), V(26f, 11f, 18f)) };

    public static readonly (float x, float z, float wide)[] Pillars =
    {
        (33f, 45f, 5.6f), (-47f, 58f, 3.4f), (-82f, 73f, 3f), (66f, 66f, 3.4f), (98f, -22f, 6f), (-101f, 10f, 2.6f), (-38f, -44f, 4.4f), (58f, -92f, 5f), (-22f, -72f, 7.5f), (-12f, 97f, 3.2f), (78f, -30f, 2.6f),
    };

    public static HollowWay Way(string name)
    {
        foreach (var w in Ways)
            if (w.name == name) return w;
        throw new KeyNotFoundException(name);
    }

    public static float Nearest(Vector2 p, Vector2[] line, out float side)
    {
        float least = float.MaxValue;
        side = 1f;
        for (int k = 0; k + 1 < line.Length; k++)
        {
            var ab = line[k + 1] - line[k];
            var ap = p - line[k];
            float t = Mathf.Clamp01(Vector2.Dot(ap, ab) / ab.sqrMagnitude), d = (ap - ab * t).sqrMagnitude;
            if (d >= least - 1e-6f) continue;
            least = d;
            float turn = ab.x * ap.y - ab.y * ap.x;
            if (k + 2 < line.Length && t >= 1f)
            {
                var next = line[k + 2] - line[k + 1];
                float other = next.x * (p.y - line[k + 1].y) - next.y * (p.x - line[k + 1].x);
                turn = ab.x * next.y - ab.y * next.x > 0f ? Mathf.Min(turn, other) : Mathf.Max(turn, other);
            }
            side = turn >= 0f ? 1f : -1f;
        }
        return Mathf.Sqrt(least);
    }

    public static float Off(Vector3[] line, float x, float z, out float up)
    {
        float least = float.MaxValue;
        up = 0f;
        for (int k = 0; k + 1 < line.Length; k++)
        {
            float ax = line[k + 1].x - line[k].x, az = line[k + 1].z - line[k].z, px = x - line[k].x, pz = z - line[k].z;
            float t = Mathf.Clamp01((px * ax + pz * az) / (ax * ax + az * az)), dx = px - ax * t, dz = pz - az * t, d = dx * dx + dz * dz;
            if (d >= least) continue;
            least = d;
            up = Mathf.Lerp(line[k].y, line[k + 1].y, t);
        }
        return Mathf.Sqrt(least);
    }
}
