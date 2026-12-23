using System.Collections.Generic;
using UnityEngine;

// The starting cay made as a place (-cay-made, #1555's way): its shape, its palms and where everything on it lies, as plain sums, in the cay's own frame: ahead is the way the wind goes, which is the way to the smoke, and side is to the right of it. The weather side behind is a bank of broken coral with the cay's top on it, the lee ahead a shallow bay of sand where the raft's frame lies, a sand spit runs out to the left and a bar of rubble to the right, on which the ship struck. The shape is the same in every world but for its small noise. IslandPlan asks it for the ground, PalmGroves for the palms; CayWreck, CayCamp and CayShore (Land) lay their things by its places.
public sealed class CayPlan
{
    public const float HalfLong = 43f, HalfDeep = 35f, Lagoon = 2.4f, Deep = 28f, TopHigh = 1.75f, Berm = 1.5f;

    public readonly struct Spot
    {
        public readonly float side, ahead, turn;

        public Spot(float side, float ahead, float turn = 0f)
        {
            this.side = side;
            this.ahead = ahead;
            this.turn = turn;
        }

        public Vector2 At => new(side, ahead);
    }

    public readonly struct Tree
    {
        public readonly float side, ahead, height, swing;

        public Tree(float side, float ahead, float height, float swing)
        {
            this.side = side;
            this.ahead = ahead;
            this.height = height;
            this.swing = swing;
        }
    }

    public static readonly Spot Wakes = new(0f, 22f), Top = new(5f, -13f), Wreck = new(47.5f, 5f, 38f), Hollow = new(-16.2f, -5.2f, 12f), FireRing = new(-13f, -2.7f), Stumps = new(-24f, 0.5f), LyingFrom = new(-20.6f, -6.6f), LyingTo = new(-12.8f, -7.9f), Terns = new(-33f, 9f), Slabs = new(-26f, -27f), Crab = new(0.72f, 22.62f);

    public static readonly Spot[] LogsLie = { new(8.5f, 26.4f, 74f), new(-17f, 24.2f, 118f), new(24.5f, 21.4f, 52f), new(35.5f, 12.5f, 20f) };
    public static readonly Spot MastLies = new(29.5f, 19.4f, 62f), Mould = new(-6.6f, 22.6f);

    public static readonly Tree[] Trees =
    {
        new(-2.6f, 17.4f, 9.6f, 8f), new(-5.8f, 14.6f, 7.8f, -16f), new(-1.2f, 12.6f, 6.2f, 24f), new(-4.4f, 23.4f, 7.2f, 30f),
        new(-10.4f, 9.2f, 10.8f, -8f), new(-14.6f, 7.4f, 8.6f, 14f), new(-8.2f, 4.6f, 12.2f, 4f), new(-18.8f, 5.2f, 6.4f, -22f),
        new(-21.6f, -2f, 9.4f, 6f), new(-9f, -4.2f, 11.2f, -12f), new(-6.4f, -9.6f, 8.2f, 18f), new(-16.8f, -12.4f, 7.2f, -6f), new(-25.4f, -7.2f, 5.6f, 12f),
        new(-2.8f, -3.2f, 9.8f, 10f), new(-4.8f, 0.8f, 7.4f, -20f), new(-1.4f, -14.8f, 5.2f, 5f),
        new(13.4f, 9.4f, 8.8f, 16f), new(16.2f, 5.6f, 10.4f, -4f), new(13f, 2.8f, 6.6f, -14f), new(19.4f, 9f, 4.2f, 22f),
        new(29.4f, 1.6f, 7.6f, 10f), new(-30.6f, 1.4f, 3.4f, -10f), new(8.8f, -8.6f, 3.6f, 14f), new(22.6f, -6.4f, 4.6f, -12f),
        new(LyingTo.side, LyingTo.ahead, 7f, -34f),
    };

    public readonly Vector2 centre, ahead, side;
    readonly Vector2 noiseAt;

    public CayPlan(Vector2 centre, Vector2 toTheSmoke, int seed)
    {
        this.centre = centre;
        ahead = toTheSmoke.normalized;
        side = new Vector2(ahead.y, -ahead.x);
        noiseAt = new Vector2(Seeded.Plan(seed, 900) * 4000f, Seeded.Plan(seed, 901) * 4000f);
    }

    public Vector2 Local(Vector2 at) => side * at.x + ahead * at.y;

    public Vector2 Own(Vector2 local) => new(Vector2.Dot(local, side), Vector2.Dot(local, ahead));

    public Vector2 World(Spot s) => centre + Local(s.At);

    public Vector2 Dry(Spot s, System.Func<Vector2, float> high, float least = 0.78f)
    {
        var own = s.At;
        for (int k = 0; k < 24 && high(Local(own)) < least; k++) own -= own.normalized * 0.4f;
        return own;
    }

    public float Bearing(float turn) => Mathf.Repeat(Mathf.Atan2(ahead.x, ahead.y) * Mathf.Rad2Deg + turn, 360f);

    public const float SeenPast = 3f;

    public bool Kept(Vector2 local, float reach)
    {
        var own = Own(local);
        bool Near(Spot s, float r) => (own - s.At).magnitude < r + reach;
        if (Near(Wakes, 4.2f) || Near(Hollow, 3f) || Near(FireRing, 1.8f) || Near(Terns, 9f) || Near(Stumps, 3.4f) || Near(Top, 2.6f) || Near(MastLies, 2.4f)) return true;
        foreach (var log in LogsLie)
            if (Near(log, 2.2f)) return true;
        if (Along(own, new Vector2(-14f, 2f), Hollow.At, out _) < 4.5f + reach || Along(own, new Vector2(0f, 22f), new Vector2(42f, 8f), out _) < 2.6f + reach) return true;
        if (Along(own, LyingFrom.At, LyingTo.At, out _) < 1.2f + reach || Along(own, new Vector2(0f, 22f), new Vector2(0f, HalfDeep), out _) < 3f + reach) return true;
        return Along(own, Top.At, new Vector2(1f, HalfDeep), out _) < SeenPast + reach;
    }

    public void OffThePlaces<T>(List<T> laid, System.Func<T, Vector2> at, System.Func<T, float> reach) => laid?.RemoveAll(x => Kept(at(x), reach(x)));

    static float Smooth01(float x) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(x));

    static float Bump(float s, float a, float s0, float a0, float wideS, float wideA) => Mathf.Exp(-((s - s0) * (s - s0) / (wideS * wideS) + (a - a0) * (a - a0) / (wideA * wideA)));

    static float Along(Vector2 p, Vector2 a, Vector2 b, out float t)
    {
        var ab = b - a;
        t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return (p - a - ab * t).magnitude;
    }

    public float Ashore(Vector2 own, out float bar)
    {
        float s = own.x, a = own.y;
        var np = own + noiseAt;
        float wander = IslandPlan.Noise(np * 0.055f) * 4.6f + IslandPlan.Noise(np * 0.17f) * 1.2f;
        float r = Mathf.Sqrt(s * s + a * a), round = Mathf.Sqrt(s * s / (HalfLong * HalfLong) + a * a / (HalfDeep * HalfDeep));
        float ashore = r < 0.01f ? HalfDeep : (1f - round) * r / Mathf.Max(round, 0.01f);
        ashore -= 6.5f * Bump(s, a, 2f, 35f, 15f, 12f) + 4f * Bump(s, a, 27f, 30f, 11f, 11f);
        ashore += 3.5f * Bump(s, a, -19f, 31f, 10f, 9f);
        float d = Along(own, new Vector2(-34f, 10f), new Vector2(-55f, 24f), out float t);
        float spit = Mathf.Lerp(9f, 3.4f, t) - d;
        float e = Along(own, new Vector2(33f, -3f), new Vector2(59f, 4f), out float u);
        bar = Mathf.Lerp(8f, 4.5f, u) - e;
        return Mathf.Max(ashore, spit) + wander * Mathf.Clamp01(r / 20f);
    }

    public float Shape(Vector2 xz, out float coral, out float rock, out float ashore)
    {
        var own = Own(xz - centre);
        float s = own.x, a = own.y;
        var np = own + noiseAt;
        ashore = Ashore(own, out float bar);
        coral = 0f;
        rock = 0f;
        float n = IslandPlan.Noise(np * 0.03f) * 0.6f + IslandPlan.Noise(np * 0.11f) * 0.25f, weather = Smooth01((-a + 4f) / 22f);
        float shelf = -Lagoon * (0.8f + 0.5f * (IslandPlan.Noise(np * 0.025f) + 0.5f)) - n * 0.5f;
        float reach = Mathf.Lerp(30f, 17f, weather), fall = 40f;
        float floor = Mathf.Lerp(shelf, -Deep, Smooth01((-ashore - reach) / fall));
        float under = Mathf.Lerp(16f, 9f, weather), beach = Mathf.Lerp(10.5f, 6.5f, weather);
        float h = floor;
        if (ashore > -under)
        {
            float up = Mathf.Lerp(shelf, 0f, Smooth01((ashore + under) / under));
            if (ashore > 0f)
            {
                up = (Berm + 0.25f * weather) * Smooth01(ashore / beach * 0.5f + 0.5f) * 2f - (Berm + 0.25f * weather);
                float inland = Smooth01((ashore - beach * 0.7f) / 9f);
                up += inland * (TopHigh * Bump(s, a, 5f, -13f, 15f, 8.5f) + 1.1f * Bump(s, a, -15f, -13f, 13f, 6f) + 0.9f * Bump(s, a, 22f, -5f, 9f, 9f) + 0.35f * IslandPlan.Noise(np * 0.14f) + 0.25f);
                up -= 0.42f * Bump(s, a, Hollow.side, Hollow.ahead, 2.6f, 2.1f);
            }
            h = Mathf.Max(floor, up);
        }
        if (bar > -10f) h = Mathf.Max(h, Mathf.Lerp(floor, -0.55f + 0.5f * IslandPlan.Noise(np * 0.23f) + 0.45f * Smooth01((46f - s) / 12f), Smooth01((bar + 10f) / 13f)));
        return h;
    }
}
