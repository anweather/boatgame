// A smooth noise fixed by its place, for rock (#1661): the same sums as the island maker's by-hand islands use (core/Experiments/E1625/Shaping.cs), here because the game's own land may not read an experiment.
using UnityEngine;

public static class RockNoise
{
    static float Hashed(int x, int y, int salt)
    {
        unchecked
        {
            uint h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)salt * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            h = (h ^ (h >> 15)) * 2246822519u;
            h ^= h >> 13;
            return (h & 0xffffff) / 16777215f;
        }
    }

    static float Slope(int i, int j, float u, float v, int salt)
    {
        float turn = Hashed(i, j, salt) * 6.2831853f;
        return Mathf.Cos(turn) * u + Mathf.Sin(turn) * v;
    }

    public static float At(float x, float y, int salt)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float u = x - i, v = y - j;
        float su = u * u * u * (u * (u * 6f - 15f) + 10f), sv = v * v * v * (v * (v * 6f - 15f) + 10f);
        float low = Mathf.Lerp(Slope(i, j, u, v, salt), Slope(i + 1, j, u - 1f, v, salt), su), high = Mathf.Lerp(Slope(i, j + 1, u, v - 1f, salt), Slope(i + 1, j + 1, u - 1f, v - 1f, salt), su);
        return Mathf.Lerp(low, high, sv) * 1.45f;
    }

    public static float Rough(float x, float y, float across, int turns, int salt)
    {
        float sum = 0f, share = 1f, whole = 0f;
        for (int k = 0; k < turns; k++)
        {
            sum += share * At(x / across + 13.7f * k, y / across - 7.1f * k, salt + k);
            whole += share;
            share *= 0.5f;
            across *= 0.5f;
        }
        return sum / whole;
    }
}
