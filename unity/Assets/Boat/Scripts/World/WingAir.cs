using System;
using UnityEngine;

// The air a wing of sailcloth flies in (brief 334): the wind the game hands in, stronger with height as it is over a true sea, and quieter over the cloud by as much as one says (quiet); what a sunlit wall draws up to itself of an evening (breath, near wall); pushed up before a slope or a cliff and falling behind one; rising under a thick cloud and within it, sinking beside it; and shaking a wing's one side more than the other only near and in the cloud. All of it lies fixed in the world by its seed: hidden, never rolled. The ground, the cloud's thickness (0 to 1) and its top are asked of whoever draws them.
public sealed class WingAir
{
    public const float ByHeightPower = 0.143f, Told = 10f, Lowest = 2f, Gradient = 600f, QuietBy = 400f;
    public const float SlopeShare = 0.62f, SlopeReach = 190f, LeeShare = 0.45f, BlockDeep = 50f;
    public const float UnderCloud = 1.9f, BesideCloud = 0.9f, FeltUnder = 420f, InCloud = 1.5f, SinksWithin = 2.1f, OverCloud = 0.25f;
    public const float BreathFrom = 90f, BreathTo = 420f;
    public const float ShakesWithin = 0.085f, ShakesUnder = 0.022f;
    static readonly float[] Looks = { 25f, 60f, 110f, 170f };

    public Func<float, float, float> ground, thick, top;
    public Vector2 wind, breath, wall;
    public float sea, floor, rough = 1f, quiet = 1f;
    public int seed;

    public static float ByHeight(float over) => Mathf.Pow(Mathf.Clamp(over, Lowest, Gradient) / Told, ByHeightPower);

    public Vector2 Blows(Vector3 p)
    {
        float more = ByHeight(p.y - sea) * Mathf.Lerp(1f, quiet, ClothWing.Smooth(floor - 100f, floor + QuietBy, p.y)), dx = p.x - wall.x, dz = p.z - wall.y, near = 1f - ClothWing.Smooth(BreathFrom, BreathTo, Mathf.Sqrt(dx * dx + dz * dz));
        return new Vector2(wind.x * more + breath.x * near, wind.y * more + breath.y * near);
    }

    public float Within(Vector3 p)
    {
        float high = top(p.x, p.z);
        return ClothWing.Smooth(floor - 25f, floor + 30f, p.y) * (1f - ClothWing.Smooth(high - 20f, high + 25f, p.y));
    }

    public float SlopeAt(Vector3 p, Vector2 air)
    {
        float blows = air.magnitude;
        if (blows < 0.01f) return 0f;
        float wx = air.x / blows, wz = air.y / blows, up = 0f, down = 0f;
        foreach (float d in Looks)
        {
            float near = 1f - d / SlopeReach;
            up = Mathf.Max(up, near * Mathf.Clamp01((ground(p.x + wx * d, p.z + wz * d) - p.y + BlockDeep) / (2f * BlockDeep)));
            down = Mathf.Max(down, near * Mathf.Clamp01((ground(p.x - wx * d, p.z - wz * d) - p.y + BlockDeep) / (2f * BlockDeep)));
        }
        return blows * (SlopeShare * up - LeeShare * down);
    }

    public float CloudAt(Vector3 p)
    {
        float deep = thick(p.x, p.z), high = top(p.x, p.z), under = ClothWing.Smooth(floor - FeltUnder, floor, p.y), over = ClothWing.Smooth(high - 60f, high + 60f, p.y);
        float below = UnderCloud * ClothWing.Smooth(0.5f, 0.9f, deep) - BesideCloud * (1f - ClothWing.Smooth(0.15f, 0.5f, deep)), within = InCloud * (deep - 0.35f) - SinksWithin;
        return Mathf.Lerp(Mathf.Lerp(below * under, within, ClothWing.Smooth(floor, floor + 80f, p.y)), -OverCloud, over);
    }

    public Vector3 At(Vector3 p)
    {
        var air = Blows(p);
        return new Vector3(air.x, SlopeAt(p, air) + CloudAt(p), air.y);
    }

    public float Tilts(Vector3 p)
    {
        float within = Within(p), under = ClothWing.Smooth(floor - FeltUnder, floor, p.y) * (1f - within) * (p.y < floor ? 1f : 0f), a = seed * 0.37f;
        float shakes = 0.5f * Mathf.Sin(p.x / 61f + p.z / 83f + a) + 0.3f * Mathf.Sin(p.z / 29f - p.y / 23f + a * 2.1f) + 0.2f * Mathf.Sin(p.x / 13f + p.y / 17f + a * 3.7f);
        return rough * shakes * (ShakesWithin * within + ShakesUnder * under);
    }
}
