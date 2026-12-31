using System.Collections.Generic;
using UnityEngine;
using static CastleShape;

// The broken rock of the gap and of the lake's cliffs (701): ledges that stand out of the walls along the beds they broke from, in clusters, each a leaning mass of its own with some of its corners gone, and what fell from them lying at the foot. They lean with the beds and never stand upright.
public sealed class DamCrags
{
    public readonly CastleShape shape = new();
    static readonly (int x, int y, int z)[] WouldHold = { (-34, 61, 96), (-52, 18, -221), (-26, 11, -171), (-26, 11, -170), (-55, 47, -184), (-55, 47, -183), (-55, 47, -185), (-56, 47, -186), (-56, 47, -187), (-21, 15, -147), (-81, 70, -202), (50, 43, -188), (-48, 51, -128), (-45, 51, -130), (-46, 51, -130), (-60, 65, -165), (45, 47, -137), (-52, 59, -125), (-52, 59, -126), (-53, 59, -125), (28, 30, -122), (48, 47, -127), (48, 47, -126), (48, 47, -127), (46, 47, -129), (45, 47, -130), (78, 72, -197), (78, 72, -196), (79, 72, -197), (-71, 59, -89), (-71, 59, -88), (-72, 59, -87), (69, 54, -93), (-74, 69, -91), (-72, 77, -101), (48, 58, -131), (-65, 48, -68), (-66, 48, -68), (-67, 48, -67), (-64, 48, -66), (-56, 48, -62), (-78, 70, -64), (-77, 59, -34), (-77, 59, -32), (-97, 81, -64), (-76, 58, -26), (-75, 62, -13), (-76, 64, -18), (-80, 72, -21), (-78, 71, -15), (-78, 71, -16), (-78, 71, -14), (97, 52, -17), (97, 52, -16), (98, 52, -16), (-69, 51, 6), (-70, 51, 6), (-69, 51, 8), (-69, 51, 12), (-70, 51, 13), (-76, 72, -5), (-82, 84, 1), (-82, 84, 3), (-79, 72, 33), (-80, 72, 33), (-80, 72, 35), (-66, 68, 57), (-66, 67, 58), (-47, 56, 73), (-46, 61, 80), (-48, 74, 85), (-46, 74, 87), (-40, 82, 109), (-55, 56, -163), (-55, 55, -163), (77, 69, -197), (78, 68, -198), (-72, 55, -81), (-38, 56, 85), (-52, 56, -158), (-51, 56, -156), (-51, 56, -157), (62, 16, -236), (-42, 41, -161), (-41, 44, -132), (-44, 44, -155), (-44, 44, -155), (39, 36, -159), (65, 37, -213), (45, 39, -111), (-68, 65, -102), (-65, 51, -64), (-65, 35, -5), (98, 52, 10), (-35, 18, -178), (-23, 10, -161), (-84, 84, -50), (-48, 46, 63), (-39, 10, -196), (-70, 59, -198), (43, 43, -103), (44, 42, -101), (45, 42, -100), (50, 58, -145), (72, 46, -214), (46, 42, -98), (47, 42, -97), (46, 42, -99), (47, 42, -98), (52, 42, -96), (-74, 65, 1), (-65, 36, 13), (-69, 57, 44), (24, 42, 93), (23, 42, 94), (23, 42, 93), (-55, 89, 86), (-45, 81, 97), (-38, 71, 100), (-37, 71, 101) };
    readonly DamLand land;
    readonly List<(Vector2 at, float round)> stood = new();
    int turn;

    float U(float a, float b) => Mathf.Lerp(a, b, Seeded.Unit(DamSite.Seed, 113, turn++));

    public DamCrags(DamLand land)
    {
        this.land = land;
        for (int k = 0; k < 5200; k++)
        {
            bool lake = k % 3 == 0;
            Try(lake ? new Vector2(U(-108f, 108f), U(-112f, 108f)) : new Vector2(U(-82f, 82f), U(-262f, -124f)), lake);
        }
        for (int k = 0; k < 700; k++) Fallen(new Vector2(U(-36f, 36f), U(-250f, -138f)));
    }

    bool Clear(Vector2 p, float round)
    {
        var (s, off) = DamSite.On(p);
        var d = p - DamSpill.From;
        float along = Vector2.Dot(d, DamSpill.Goes), beside = Mathf.Abs(d.x * DamSpill.Goes.y - d.y * DamSpill.Goes.x);
        if (Mathf.Abs(s) < 44f && off > -17f && off < 8f || along > -6f && along < DamSpill.Long + 6f && beside < 8f + round) return false;
        foreach (var w in land.ways) if (w.From(p, out _) < w.half + 1.2f + round) return false;
        return true;
    }

    void Try(Vector2 p, bool lake)
    {
        var up = land.Up(p);
        float h = land.Height(p), much = DamNoise.Heaped(p, 24f, 120);
        if (up.y > 0.66f || h < (lake ? 32.8f : 2.5f) || h > 92f || much < 0.50f && U(0f, 1f) > 0.12f) return;
        float size = U(0.55f, 1f) * U(0.7f, 1.35f) * (h > 45f ? 1.35f : 1f), round = 1.5f * size;
        if (!Clear(p, round)) return;
        foreach (var o in stood) if ((o.at - p).sqrMagnitude < (o.round + round) * (o.round + round) * 0.36f) return;
        stood.Add((p, round));
        var outward = new Vector3(up.x, 0f, up.z).normalized;
        var along = Vector3.Cross(Vector3.up, outward);
        float dip = Mathf.Atan(-(0.21f * along.x + 0.13f * along.z)) + U(-0.09f, 0.09f), yaw = U(-0.22f, 0.22f);
        along = (along * Mathf.Cos(yaw) + outward * Mathf.Sin(yaw)) * Mathf.Cos(dip) + Vector3.up * Mathf.Sin(dip);
        var over = Vector3.Cross(outward, along).normalized;
        if (over.y < 0f) over = -over;
        Mass(new Vector3(p.x, h, p.y) - outward * (0.5f * size), along.normalized, over, outward, U(2.2f, 5.4f) * size, U(0.7f, 1.7f) * size, U(1.1f, 2.1f) * size, 0f);
    }

    void Fallen(Vector2 p)
    {
        float h = land.Height(p), far = land.stream.From(p, out _), size = U(0.35f, 0.8f) + 0.9f * U(0f, 1f) * U(0f, 1f) * U(0f, 1f);
        if (h > 13f || h < 1.0f || far < 6.5f || !Clear(p, size) || land.Up(p).y > 0.93f && U(0f, 1f) < 0.72f) return;
        float a = U(0f, 6.283f), t = U(-0.4f, 0.4f);
        Vector3 along = new Vector3(Mathf.Sin(a), t, Mathf.Cos(a)).normalized, outward = Vector3.Cross(Vector3.up, along).normalized, over = Vector3.Cross(outward, along).normalized;
        if (over.y < 0f) over = -over;
        Mass(new Vector3(p.x, h + 0.25f * size, p.y), along, over, outward, U(0.8f, 1.7f) * size, U(0.45f, 0.9f) * size, U(0.6f, 1.2f) * size, 1f);
    }

    void Mass(Vector3 mid, Vector3 along, Vector3 over, Vector3 outward, float half, float tall, float deep, float loose)
    {
        shape.Frame(Vector3.zero);
        const int Long = 4;
        var ring = new Vector3[Long + 1, 6];
        float lean = U(-0.35f, 0.35f);
        for (int i = 0; i <= Long; i++)
        {
            float t = i / (float)Long * 2f - 1f, end = Mathf.Sqrt(Mathf.Max(0.05f, 1f - Mathf.Pow(Mathf.Abs(t), 4f) * U(0.75f, 0.97f))), step = U(0.72f, 1.12f);
            Vector3 P(float o, float v) => mid + along * (half * (t + lean * v * 0.4f)) + outward * (deep * o * end * step) + over * (tall * v * (0.55f + 0.45f * end));
            ring[i, 0] = P(-1f, 1.05f + U(0f, 0.25f));
            ring[i, 1] = P(U(0.45f, 0.75f), 1f + U(-0.12f, 0.12f));
            ring[i, 2] = P(U(0.85f, 1.05f), U(0.35f, 0.7f));
            ring[i, 3] = P(U(0.8f, 1f), U(-0.6f, -0.2f));
            ring[i, 4] = P(U(0.3f, 0.6f), -1f + U(-0.1f, 0.15f));
            ring[i, 5] = P(-1f, -1.15f);
        }
        var c = new Color(0.5f, 0.48f, 0.44f) * U(0.86f, 1.1f);
        foreach (var (x, y, z) in WouldHold) if ((new Vector3(x, y, z) - mid).sqrMagnitude < (half + 1.9f) * (half + 1.9f)) return;
        for (int i = 0; i < Long; i++)
            for (int k = 0; k < (loose > 0f ? 6 : 5); k++) Side(ring[i, k], ring[i + 1, k], ring[i + 1, (k + 1) % 6], ring[i, (k + 1) % 6], mid, c);
        foreach (int i in new[] { 0, Long })
            for (int k = 1; k < 5; k++) shape.Triangle(ring[i, 0], ring[i, k], ring[i, k + 1], CastleIsleStuff.Rock, c, along * (i == 0 ? -1f : 1f));
        float level = new Vector2(along.x, along.z).magnitude;
        shape.solids.Add(new CastleSolid { x = mid.x + outward.x * deep * 0.05f, z = mid.z + outward.z * deep * 0.05f, halfX = half * level * 0.86f, halfZ = deep * 0.80f, cos = along.x / level, sin = along.z / level, low = mid.y - tall * 0.95f, high = mid.y + tall * 0.98f });
    }

    void Side(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 mid, Color own)
    {
        var look = (a + b + c + d) * 0.25f - mid;
        shape.Triangle(a, b, c, CastleIsleStuff.Rock, own, look);
        shape.Triangle(a, c, d, CastleIsleStuff.Rock, own, look);
    }
}
