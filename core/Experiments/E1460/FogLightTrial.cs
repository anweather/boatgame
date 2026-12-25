using System.Threading.Tasks;
using UnityEngine;

// Light in a real fog (#1460): a flat layer of droplets on a dark sea, the sun over it, the light an eye at its foot sees on a bearing and a height, by following paths back from the eye through the layer and asking the sun at every scattering; every path is fixed by the seeded hash.
public static class FogLightTrial
{
    public const float DropletsForward = 0.85f, SeaBack = 0.06f;

    public static float Phase(float cos, float g) => (1f - g * g) / (4f * Mathf.PI * Mathf.Pow(Mathf.Max(1f + g * g - 2f * g * cos, 1e-6f), 1.5f));

    public static Vector3 Way(float bearing, float up)
    {
        float b = bearing * Mathf.Deg2Rad, u = up * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(b) * Mathf.Cos(u), Mathf.Sin(u), Mathf.Cos(b) * Mathf.Cos(u));
    }

    public static float Seen(Vector3 way, Vector3 sun, float depth, int paths, int key)
    {
        double sum = 0.0;
        for (int p = 0; p < paths; p++)
        {
            float height = 0f;
            var d = way;
            float weight = 1f;
            for (int k = 0; k < 400; k++)
            {
                float step = -Mathf.Log(1f - Mathf.Min(Seeded.Unit(key, p, k, 0), 0.9999999f));
                height += step * d.y;
                if (height >= depth) break;
                if (height <= 0f)
                {
                    height = 0f;
                    weight *= SeaBack;
                    sum += weight * Mathf.Exp(-depth / sun.y) * sun.y / Mathf.PI;
                    if (weight < 1e-3f) break;
                    float r = Seeded.Unit(key, p, k, 1), turn = 2f * Mathf.PI * Seeded.Unit(key, p, k, 2);
                    float flat = Mathf.Sqrt(r);
                    d = new Vector3(flat * Mathf.Cos(turn), Mathf.Sqrt(1f - r), flat * Mathf.Sin(turn));
                    continue;
                }
                sum += weight * Phase(Vector3.Dot(d, sun), DropletsForward) * Mathf.Exp(-(depth - height) / sun.y);
                d = Turned(d, Seeded.Unit(key, p, k, 1), Seeded.Unit(key, p, k, 2));
            }
        }
        return (float)(sum / paths);
    }

    static Vector3 Turned(Vector3 d, float r, float s)
    {
        const float g = DropletsForward;
        float q = (1f - g * g) / (1f - g + 2f * g * r), cos = Mathf.Clamp((1f + g * g - q * q) / (2f * g), -1f, 1f), sin = Mathf.Sqrt(1f - cos * cos), turn = 2f * Mathf.PI * s;
        var a = Mathf.Abs(d.y) < 0.9f ? Vector3.up : Vector3.right;
        var side = Vector3.Cross(a, d).normalized;
        var over = Vector3.Cross(d, side);
        return (d * cos + (side * Mathf.Cos(turn) + over * Mathf.Sin(turn)) * sin).normalized;
    }

    public static float[] Round(float up, float sunHigh, float depth, int ways, int paths, int key)
    {
        var sun = Way(0f, sunHigh);
        var half = new float[ways / 2 + 1];
        Parallel.For(0, half.Length, k => half[k] = 0.5f * (Seen(Way(360f * k / ways, up), sun, depth, paths, key + 2 * k) + Seen(Way(-360f * k / ways, up), sun, depth, paths, key + 2 * k + 1)));
        var all = new float[ways];
        for (int k = 0; k < ways; k++) all[k] = half[Mathf.Min(k, ways - k)];
        return all;
    }
}
