// A rope bridge's rule (#203, D35) as plain sums: it hangs between its two ends, gives under whoever is on it, swings by their steps, their leaning and the wind, and tips when more than two are on it. It is stepped by whole ticks of the world's shared clock from where everybody stands, so machines that see the same people have the same bridge, and one that saw them late comes to it again as the swing dies. One stands on a plank and falls where one is missing, or when it tips too far.
using System.Collections.Generic;
using UnityEngine;

public struct BridgeLoad
{
    public float along, side, sideways;
    public bool lands;
}

public struct BridgePose
{
    public float give1, give2, give3, swing1, swing2, twist;
}

public sealed class RopeBridge
{
    public const float Tick = 1f / 60f, Sag = 1.7f, HalfWide = 0.42f, RailWide = 0.62f, RailHigh = 1.02f, PlankEvery = 0.34f, PlankDeep = 0.27f, PersonGives = 0.2f, Stride = 0.72f, StepPush = 0.25f, LeanPush = 1.5f, SidewaysPush = 2.6f, WindPush = 0.05f, LandingGives = 1.9f, TipsAt = 0.62f, CrowdTwists = 1.1f;
    public const int Most = 2, CatchUp = 240;

    static readonly float[] Beat = { 5.2f, 8.4f, 11.8f, 2.35f, 4.3f, 3.7f }, Dies = { 0.09f, 0.1f, 0.12f, 0.055f, 0.08f, 0.11f };

    public readonly Vector3 a, b;
    public readonly float length;
    public readonly int planks, gone;
    public readonly Vector2 way, across;
    readonly float[] at = new float[6], going = new float[6];
    long tick = long.MinValue;

    public RopeBridge(Vector3 a, Vector3 b, int seed)
    {
        this.a = a;
        this.b = b;
        var flat = new Vector2(b.x - a.x, b.z - a.z);
        length = flat.magnitude;
        way = flat / length;
        across = new Vector2(-way.y, way.x);
        planks = Mathf.FloorToInt(length / PlankEvery);
        gone = Mathf.RoundToInt(planks * (0.56f + 0.08f * GorgeNoise.Hash(1, 2, 3, seed + 141)));
    }

    public BridgePose Pose => new() { give1 = at[0], give2 = at[1], give3 = at[2], swing1 = at[3], swing2 = at[4], twist = at[5] };

    public void Set(in BridgePose pose, long now)
    {
        (at[0], at[1], at[2], at[3], at[4], at[5]) = (pose.give1, pose.give2, pose.give3, pose.swing1, pose.swing2, pose.twist);
        for (int k = 0; k < going.Length; k++) going[k] = 0f;
        tick = now;
    }

    public static long TickAt(double clock) => (long)System.Math.Floor(clock / Tick);

    public void Until(double clock, IReadOnlyList<BridgeLoad> on, float wind)
    {
        long now = TickAt(clock);
        if (tick == long.MinValue || now - tick > CatchUp || now < tick - CatchUp) tick = now - CatchUp;
        for (; tick < now; tick++) Step(tick, on, wind);
    }

    void Step(long now, IReadOnlyList<BridgeLoad> on, float wind)
    {
        System.Span<float> push = stackalloc float[6];
        float seconds = (now % 216000) * Tick, gust = 0.6f + 0.4f * Mathf.Sin(seconds * 0.41f) * Mathf.Sin(seconds * 0.173f + 1f);
        push[3] = WindPush * wind * gust * (0.6f + 0.4f * Mathf.Sin(seconds * 1.9f));
        push[4] = 0.3f * WindPush * wind * Mathf.Sin(seconds * 1.13f + 2f);
        for (int k = 0; k < on.Count; k++)
        {
            var one = on[k];
            float u = Mathf.Clamp01(one.along / length), s1 = Mathf.Sin(Mathf.PI * u), s2 = Mathf.Sin(2f * Mathf.PI * u), s3 = Mathf.Sin(3f * Mathf.PI * u);
            float weight = PersonGives * (one.lands ? LandingGives * 6f : 1f);
            push[0] -= Beat[0] * Beat[0] * weight * s1;
            push[1] -= Beat[1] * Beat[1] * weight * 0.4f * s2;
            push[2] -= Beat[2] * Beat[2] * weight * 0.2f * s3;
            float step = Mathf.Sin(Mathf.PI * one.along / Stride), lean = Mathf.Clamp(one.side / HalfWide, -1f, 1f), shove = LeanPush * lean * 0.35f + SidewaysPush * one.sideways + StepPush * step;
            push[3] += shove * s1;
            push[4] += shove * 0.7f * s2;
            push[5] += (0.9f * lean + 0.25f * step) * s1;
        }
        if (on.Count > Most) push[5] += CrowdTwists * Beat[5] * Beat[5] * (at[5] >= 0f ? 1f : -1f) * (on.Count - Most) * 0.7f;
        for (int k = 0; k < 6; k++)
        {
            going[k] += (push[k] - Beat[k] * Beat[k] * at[k] - 2f * Dies[k] * Beat[k] * going[k]) * Tick;
            at[k] = Mathf.Clamp(at[k] + going[k] * Tick, -1.6f, 1.6f);
        }
    }

    public Vector3 Place(float along, float side, float up) => Place(Pose, along, side, up);

    public Vector3 Place(in BridgePose pose, float along, float side, float up)
    {
        float u = Mathf.Clamp01(along / length), s1 = Mathf.Sin(Mathf.PI * u), s2 = Mathf.Sin(2f * Mathf.PI * u), s3 = Mathf.Sin(3f * Mathf.PI * u);
        float swing = pose.swing1 * s1 + pose.swing2 * s2, turn = pose.twist * s1 - 0.22f * swing;
        float c = Mathf.Cos(turn), s = Mathf.Sin(turn), sideways = side * c - up * s + swing;
        float high = Mathf.Lerp(a.y, b.y, u) - Sag * 4f * u * (1f - u) + pose.give1 * s1 + pose.give2 * s2 + pose.give3 * s3 + 0.18f * swing * swing + side * s + up * c;
        return new Vector3(a.x + way.x * along + across.x * sideways, high, a.z + way.y * along + across.y * sideways);
    }

    public bool Over(Vector3 p, out float along, out float side)
    {
        float x = p.x - a.x, z = p.z - a.z;
        along = x * way.x + z * way.y;
        side = x * across.x + z * across.y;
        if (along < 0f || along > length) return false;
        var middle = Place(along, 0f, 0f);
        side -= (middle.x - a.x) * across.x + (middle.z - a.z) * across.y;
        return Mathf.Abs(side) < RailWide + 0.25f && Mathf.Abs(p.y - middle.y) < 2.2f;
    }

    public int PlankAt(float along) => Mathf.FloorToInt(along / PlankEvery);

    public bool Tipped(float along) => Mathf.Abs(at[5] * Mathf.Sin(Mathf.PI * Mathf.Clamp01(along / length))) > TipsAt;

    public bool Holds(float along, float side) => Mathf.Abs(side) <= RailWide && !Tipped(along) && PlankAt(along) != gone && PlankAt(along) != gone + 1;

    public float KeptBetweenTheRopes(float side) => Mathf.Clamp(side, -HalfWide, HalfWide);
}
