using UnityEngine;

// The drifts an ordinary island's plants and its ground's colours share (#202), so a patch of flowers stands on the ground coloured for it: smooth noise of 0 to 1 at a place, from the island's seed alone, at three widths: a wood or a slope wide (60 m), a glade wide (22 m) and a bed wide (7 m); and two fields of the strange kinds': the ash garden's warmth and the giant's breath.
public static class PlantFields
{
    public const float Wide = 60f, Glade = 22f, Bed = 7f, HeatWide = 44f, BreathWide = 30f;
    public const int HeatSalt = 9, BreathSalt = 9;
    public const string ConeBiome = "cone", SaltBiome = "salt", GiantBiome = "giant";

    static float Smooth(int seed, Vector2 q)
    {
        int i = Mathf.FloorToInt(q.x), j = Mathf.FloorToInt(q.y);
        float u = q.x - i, v = q.y - j;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        return Mathf.Lerp(Mathf.Lerp(Seeded.Grain(seed, i, j), Seeded.Grain(seed, i + 1, j), u), Mathf.Lerp(Seeded.Grain(seed, i, j + 1), Seeded.Grain(seed, i + 1, j + 1), u), v);
    }

    public static float At(int seed, int salt, Vector2 p, float wide)
    {
        int s = unchecked(seed * 31 + salt * 7919);
        var turned = new Vector2(p.x * 0.8f - p.y * 0.6f, p.x * 0.6f + p.y * 0.8f);
        return 0.72f * Smooth(s, p / wide) + 0.28f * Smooth(s + 1, turned / (wide * 0.41f));
    }

    public static float Step(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float Band(float from, float full, float fullTo, float to, float x) => Step(from, full, x) * (1f - Step(fullTo, to, x));
}
