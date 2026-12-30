using UnityEngine;

// Fixed unevenness for the castle town (#1824): a smooth rolling number from 0 to 1 for a place, a size and a seed.
public static class CastleNoise
{
    static float Fade(float t) => t * t * (3f - 2f * t);

    static float One(float x, float y, int seed)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float u = Fade(x - i), v = Fade(y - j);
        return Mathf.Lerp(Mathf.Lerp(Seeded.Unit(seed, i, j, 1), Seeded.Unit(seed, i + 1, j, 1), u), Mathf.Lerp(Seeded.Unit(seed, i, j + 1, 1), Seeded.Unit(seed, i + 1, j + 1, 1), u), v);
    }

    public static float Rolling(Vector2 at, float size, int seed) => One(at.x / size, at.y / size, seed) * 0.62f + One(at.x / size * 2.03f + 31f, at.y / size * 2.03f + 7f, seed) * 0.38f;
}
