// A smooth noise in three directions and the blocks of a jointed rock, fixed by place and seed (#203): only + - x / and whole numbers, so that every machine cuts the same gorge.
using UnityEngine;

public static class GorgeNoise
{
    public static float Hash(int x, int y, int z, int salt)
    {
        unchecked
        {
            uint h = (uint)x * 374761393u + (uint)y * 668265263u + (uint)z * 2147483647u + (uint)salt * 2246822519u;
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            h = (h ^ (h >> 15)) * 2246822519u;
            h ^= h >> 13;
            return (h & 0xffffff) / 16777215f;
        }
    }

    static float Eased(float t) => t * t * (3f - 2f * t);

    public static float At(float x, float y, float z, int salt)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y), k = Mathf.FloorToInt(z);
        float u = Eased(x - i), v = Eased(y - j), w = Eased(z - k);
        float a = Mathf.Lerp(Mathf.Lerp(Hash(i, j, k, salt), Hash(i + 1, j, k, salt), u), Mathf.Lerp(Hash(i, j + 1, k, salt), Hash(i + 1, j + 1, k, salt), u), v);
        float b = Mathf.Lerp(Mathf.Lerp(Hash(i, j, k + 1, salt), Hash(i + 1, j, k + 1, salt), u), Mathf.Lerp(Hash(i, j + 1, k + 1, salt), Hash(i + 1, j + 1, k + 1, salt), u), v);
        return Mathf.Lerp(a, b, w) * 2f - 1f;
    }

    public static float Along(float s, int salt)
    {
        int i = Mathf.FloorToInt(s);
        return Mathf.Lerp(Hash(i, 7, 3, salt), Hash(i + 1, 7, 3, salt), Eased(s - i)) * 2f - 1f;
    }

    public static float Block(float along, float up, float wide, float tall, float soft, int salt)
    {
        int row = Mathf.FloorToInt(up / tall);
        float shifted = along / wide + 0.5f * (row & 1) + 0.35f * Hash(row, 1, 5, salt), v = up / tall - row;
        int col = Mathf.FloorToInt(shifted);
        float u = shifted - col, own = Out(row, col, salt);
        float edgeU = soft / wide, edgeV = soft / tall;
        float beside = u < edgeU ? Mathf.Lerp((own + Out(row, col - 1, salt)) * 0.5f, own, Eased(u / edgeU)) : u > 1f - edgeU ? Mathf.Lerp((own + Out(row, col + 1, salt)) * 0.5f, own, Eased((1f - u) / edgeU)) : own;
        float rim = Mathf.Min(Mathf.Min(u, 1f - u) * wide, Mathf.Min(v, 1f - v) * tall);
        float joint = Mathf.Clamp01(1f - rim / (soft * 0.8f));
        float fade = v < edgeV ? Eased(v / edgeV) : v > 1f - edgeV ? Eased((1f - v) / edgeV) : 1f;
        return beside * (0.55f + 0.45f * fade) + 0.28f * joint * joint;
    }

    static float Out(int row, int col, int salt)
    {
        float h = Hash(row, col, 11, salt);
        return h < 0.16f ? 1f : h > 0.8f ? -0.9f : (h - 0.48f) * 1.3f;
    }
}
