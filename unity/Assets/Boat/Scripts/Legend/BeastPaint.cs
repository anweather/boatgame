using UnityEngine;

// The paint of the dinosaurs' hides (K44), from numbers, in linear light: a ground that is dark above and pale below, as an animal of the wood's floor wears it, and two drawings on it the shader cuts sharp (Beast.shader): dark broken bars that follow the body's own lines, and pale flecks like the sun through leaves. A mark's four numbers are the bars, the flecks, how deep the skin folds there, and what it is made of.
public static class BeastPaint
{
    public const float Skin = 0f, Eye = 1f, Horn = 2f, Coat = 3f, Vane = 4f;

    static float Grain(int seed, int x, int y, int z) => Seeded.Grain(unchecked(seed * 31 + z * 7919), x, y);

    public static float Noise(int seed, Vector3 p)
    {
        int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y), z = Mathf.FloorToInt(p.z);
        float u = p.x - x, v = p.y - y, w = p.z - z;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        w = w * w * (3f - 2f * w);
        float Layer(int k) => Mathf.Lerp(Mathf.Lerp(Grain(seed, x, y, k), Grain(seed, x + 1, y, k), u), Mathf.Lerp(Grain(seed, x, y + 1, k), Grain(seed, x + 1, y + 1, k), u), v);
        return Mathf.Lerp(Layer(z), Layer(z + 1), w);
    }

    public static float S(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float Bars(float along, float every, float share, int seed, Vector3 p, float broken)
    {
        float warp = Noise(seed, p / (every * 1.6f)) - 0.5f, wave = Mathf.Sin((along / every + warp * 0.9f) * Mathf.PI * 2f);
        return wave - (1f - 2f * share) - broken * 1.4f * Mathf.Max(0f, Noise(seed + 5, p / (every * 0.8f)) - 0.45f);
    }

    public static float Flecks(int seed, Vector3 p, float every, float share) => Noise(seed, p / every) * 0.7f + Noise(seed + 3, p / (every * 0.47f)) * 0.3f - (1f - share);
}
