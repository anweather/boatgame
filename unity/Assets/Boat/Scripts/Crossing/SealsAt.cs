using System.Collections.Generic;
using UnityEngine;

// The seals on their rock (HalfWay.Seals), a plain sum of the place, the clock and how near the nearest boat is: they lie, now and then one lifts its head; from LooksFrom metres they look up at the boat, and as it comes on they go down one by one, the wary first, into the water, where a head watches from a little way off until the boat has gone.
public static class SealsAt
{
    public const int Count = 5;
    public const float LooksFrom = 160f, GoesFrom = 34f, StaysTo = 11f, Slides = 3.4f, WatchesFrom = 15f;

    static readonly (float x, float z, float turn)[] places = { (0.35f, 1.35f, 25f), (-0.75f, 0.15f, 200f), (0.8f, -0.55f, 95f), (-0.35f, -1.75f, 310f), (-0.15f, 2.5f, 160f) };

    public static float Leaves(int seed, int k) => Mathf.Lerp(GoesFrom, StaysTo, (k + 0.6f * Seeded.Unit(seed, k, 61)) / Count);

    public static float Gone(int seed, int k, float metres) => Mathf.Clamp01((Leaves(seed, k) - metres) / Slides);

    public static float Lifts(int seed, int k, float metres, double world)
    {
        float own = Seeded.Unit(seed, k, 62), t = (float)((world / (17.0 + 9.0 * own) + own) % 1.0), idle = Mathf.SmoothStep(0f, 1f, (t - 0.72f) / 0.05f) * Mathf.SmoothStep(0f, 1f, (0.98f - t) / 0.05f);
        return Mathf.Max(0.12f + 0.75f * idle, Mathf.SmoothStep(0f, 1f, (LooksFrom * (0.6f + 0.4f * own) - metres) / 30f));
    }

    public static List<(Vector3 at, Quaternion turn, float lifts, int kind)> OnTheRock(int seed, float metres, double world) => OnTheRock(seed, metres, world, null, (x, z) => HalfWayShapes.RockAt(seed, x, z));

    public static List<(Vector3 at, Quaternion turn, float lifts, int kind)> OnTheRock(int seed, float metres, double world, List<Vector3> perches, System.Func<float, float, float> ground)
    {
        var all = new List<(Vector3, Quaternion, float, int)>();
        for (int k = 0; k < Count; k++)
        {
            var (x, z, turn) = places[k];
            if (perches != null) (x, z) = (perches[k % perches.Count].x, perches[k % perches.Count].z);
            float gone = Gone(seed, k, metres), down = Mathf.SmoothStep(0f, 1f, gone);
            var out_ = new Vector2(x, z).normalized;
            var at = Vector2.Lerp(new Vector2(x, z), new Vector2(x, z) + out_ * 3.4f, down);
            float lies = (perches != null && gone <= 0f ? perches[k % perches.Count].y : ground(at.x, at.y)) - 0.04f, watching = -0.62f + 0.06f * Mathf.Sin((float)(world * 0.9 % 6.2831853) + k);
            if (gone >= 1f)
            {
                var far = out_ * (WatchesFrom * (0.6f + 0.5f * Seeded.Unit(seed, k, 63)));
                bool up = (world / 11.0 + Seeded.Unit(seed, k, 64)) % 1.0 < 0.62;
                if (up) all.Add((new Vector3(far.x, watching, far.y), Quaternion.Euler(-62f, Mathf.Atan2(-far.x, -far.y) * Mathf.Rad2Deg, 0f), 0.4f, seed + k));
                continue;
            }
            all.Add((new Vector3(at.x, Mathf.Max(lies, -0.75f), at.y), Quaternion.Euler(gone * 24f, Mathf.LerpAngle(turn, Mathf.Atan2(out_.x, out_.y) * Mathf.Rad2Deg, Mathf.Clamp01(gone * 4f)), 0f), Lifts(seed, k, metres, world) * (1f - gone), seed + k));
        }
        return all;
    }
}
