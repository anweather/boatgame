using UnityEngine;

// Smooth noise from the island's own seed (701): Of is one swell, Heaped four of them, each half as long.
public static class DamNoise
{
    public static float Of(float x, float y, int salt = 0)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float u = x - i, v = y - j;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        int seed = DamSite.Seed + salt * 131;
        return Mathf.Lerp(Mathf.Lerp(Seeded.Grain(seed, i, j), Seeded.Grain(seed, i + 1, j), u), Mathf.Lerp(Seeded.Grain(seed, i, j + 1), Seeded.Grain(seed, i + 1, j + 1), u), v);
    }

    public static float Heaped(Vector2 p, float wide, int salt = 0)
    {
        float sum = 0f, much = 0.5f;
        for (int k = 0; k < 4; k++, wide *= 0.47f, much *= 0.5f) sum += much * Of(p.x / wide + 11.3f * k, p.y / wide - 7.1f * k, salt + k);
        return sum / 0.9375f;
    }
}
