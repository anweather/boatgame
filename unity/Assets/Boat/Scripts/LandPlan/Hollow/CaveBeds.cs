// The beds of the limestone round the caves: layers of uneven thickness that lie level through every passage, some hard ones standing out as ledges and thin blades, soft ones eaten back, each broken along upright joints; fixed by height and seed, so that one bed can be followed from the canyon to the great hall.
using UnityEngine;

public static class CaveBeds
{
    public const float Step = 0.44f, Lowest = -14f, Highest = 82f, Soft = 0.045f;

    public static float Under(int bed, int seed) => (bed + 0.34f * (GorgeNoise.Hash(bed, 3, 7, seed) * 2f - 1f)) * Step;

    public static int At(float y, int seed)
    {
        int bed = Mathf.FloorToInt(y / Step);
        if (y < Under(bed, seed)) return bed - 1;
        return y >= Under(bed + 1, seed) ? bed + 1 : bed;
    }

    public static float Own(int bed, int seed)
    {
        float luck = GorgeNoise.Hash(bed, 5, 1, seed);
        if (luck > 0.78f) return 1f;
        return luck < 0.36f ? -0.85f + luck : (luck - 0.55f) * 0.9f;
    }

    public static float Tone(int bed, int seed) => GorgeNoise.Hash(bed, 9, 4, seed);

    public static bool Parts(int bed, int seed) => GorgeNoise.Hash(bed, 8, 2, seed) > 0.42f;

    static float Joined(int bed, float x, float z, int seed)
    {
        float u = (x * 0.83f + z * 0.557f) / 1.45f + 3f * GorgeNoise.Hash(bed, 1, 1, seed), v = (z * 0.83f - x * 0.557f) / 1.9f + 3f * GorgeNoise.Hash(bed, 1, 2, seed);
        int i = Mathf.FloorToInt(u), j = Mathf.FloorToInt(v);
        float du = u - i, dv = v - j, a = Mathf.Clamp01((du - 0.96f) / 0.04f), b = Mathf.Clamp01((dv - 0.97f) / 0.03f);
        float near = Mathf.Lerp(GorgeNoise.Hash(bed, i, j, seed + 1), GorgeNoise.Hash(bed, i + 1, j, seed + 1), a);
        float next = b > 0f ? Mathf.Lerp(GorgeNoise.Hash(bed, i, j + 1, seed + 1), GorgeNoise.Hash(bed, i + 1, j + 1, seed + 1), a) : near;
        return Mathf.Lerp(near, next, b);
    }

    static float Whole(int bed, float x, float z, int seed)
    {
        float own = Own(bed, seed), broken = Joined(bed, x, z, seed);
        return own > 0.9f && broken < 0.3f ? -0.35f : own + (broken - 0.5f) * 0.6f;
    }

    public static float Out(float x, float y, float z, int seed)
    {
        int bed = At(y, seed);
        float under = Under(bed, seed), up = y - under, mine = Whole(bed, x, z, seed);
        return up >= Soft ? mine : Mathf.Lerp(Whole(bed - 1, x, z, seed), mine, up / Soft);
    }
}
