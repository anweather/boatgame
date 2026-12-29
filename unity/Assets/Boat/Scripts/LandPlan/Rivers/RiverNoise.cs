// The smooth noise and the easings a river is made from (#1756), fixed by seed and place: only + - x / and whole numbers, so that every machine makes the same river.
using UnityEngine;

public static class RiverNoise
{
    public static float Hash(int seed, int i, int j) => Seeded.Grain(seed, i, j);

    static float Round(float t) => t * t * (3f - 2f * t);

    static int Down(float v) => v >= 0f ? (int)v : -(int)(-v) - (v == (int)v ? 0 : 1);

    public static float Along(int seed, float s)
    {
        int i = Down(s);
        return Mathf.Lerp(Hash(seed, i, 7), Hash(seed, i + 1, 7), Round(s - i)) * 2f - 1f;
    }

    public static float At(int seed, float x, float y)
    {
        int i = Down(x), j = Down(y);
        float u = Round(x - i), v = Round(y - j);
        return Mathf.Lerp(Mathf.Lerp(Hash(seed, i, j), Hash(seed, i + 1, j), u), Mathf.Lerp(Hash(seed, i, j + 1), Hash(seed, i + 1, j + 1), u), v) * 2f - 1f;
    }

    public static float Ease(float from, float to, float v)
    {
        float t = Mathf.Clamp01((v - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float Wave(float turns)
    {
        float t = turns - Down(turns), half = t < 0.5f ? t * 2f : t * 2f - 1f, bow = 4f * half * (1f - half);
        bow *= 1f + 0.225f * (bow - 1f);
        return t < 0.5f ? bow : -bow;
    }

    public static float Least(float a, float b, float soft)
    {
        float h = Mathf.Max(soft - Mathf.Abs(a - b), 0f) / soft;
        return Mathf.Min(a, b) - h * h * soft * 0.25f;
    }

    public static float Most(float a, float b, float soft) => -Least(-a, -b, soft);
}
