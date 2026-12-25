// The beds the whole field of spires is cut from (#1760, the second round), by the seed: all tilted a little the same way, thick ones and thin ones, each worn back by its own softness, and the three ways its cracks run. A level is a height measured along the tilt, so one bed is found again in the next spire.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class Strata
{
    const float Dip = 0.15f, Lowest = -160f, Highest = 260f;

    readonly int seed;
    readonly Vector2 down, middle;
    readonly List<float> joints = new();
    readonly List<float> back = new();

    public Strata(int seed, Vector2 middle)
    {
        this.seed = seed;
        this.middle = middle;
        float a = 360f * U(0, 0);
        down = new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)) * Dip;
        var thin = new List<bool>();
        float at = Lowest;
        for (int k = 0; at < Highest; k++)
        {
            bool isThin = k > 0 && (thin[k - 1] ? U(1, k) < 0.3f : U(1, k) < 0.7f);
            joints.Add(at);
            thin.Add(isThin);
            back.Add(isThin ? Mathf.Lerp(0.3f, 1.15f, U(2, k)) : 0.55f * U(2, k) * U(5, k));
            at += isThin ? Mathf.Lerp(0.5f, 1.8f, U(3, k)) : Mathf.Lerp(3.5f, 19f, U(3, k) * (0.4f + 0.6f * U(4, k)));
        }
    }

    public float Tilt => Mathf.Atan(Dip) * Mathf.Rad2Deg;
    public float Thickest => Enumerable.Range(1, joints.Count - 1).Max(k => joints[k] - joints[k - 1]);
    public float Thinnest => Enumerable.Range(1, joints.Count - 1).Min(k => joints[k] - joints[k - 1]);

    float U(int what, int k) => Seeded.Unit(seed, 17600 + what, k);

    public float Strike(int set) => new[] { 10f, 78f, 129f }[set];

    public float Level(Vector2 spire, Vector3 p) => p.y + down.x * p.x + down.y * p.z + Offset(spire);

    public float Offset(Vector2 spire) => Vector2.Dot(down, spire - middle) + 1.2f * RockNoise.At(spire.x / 90f, spire.y / 90f, seed + 41);

    int Bed(float level)
    {
        int k = joints.BinarySearch(level);
        return Mathf.Clamp(k >= 0 ? k : ~k - 1, 0, joints.Count - 1);
    }

    public float Joint(Vector2 spire, float high)
    {
        float level = high + Offset(spire);
        int k = Bed(level);
        return k + 1 < joints.Count && joints[k + 1] - level < level - joints[k] ? joints[k + 1] : joints[k];
    }

    public float Tone(float level) => U(6, Bed(level));

    public float Worn(float level, float share)
    {
        int k = Bed(level);
        float under = k > 0 ? back[k - 1] : back[k], over = k + 1 < back.Count ? back[k + 1] : back[k], high = k + 1 < joints.Count ? joints[k + 1] - level : 9f, low = level - joints[k];
        float worn = back[k] + 0.5f * (under - back[k]) * Mathf.Clamp01(1f - low / 0.45f) + 0.5f * (over - back[k]) * Mathf.Clamp01(1f - high / 0.45f);
        float open = 0.45f * Mathf.Exp(-Mathf.Min(low, high) * 2.2f);
        return share * (worn + open);
    }
}
