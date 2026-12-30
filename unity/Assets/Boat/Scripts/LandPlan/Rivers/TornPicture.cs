// The picture falling water is torn by (620, -torn-falls): one small square that repeats without a seam, made once by plain sums and read by TornFall.hlsl. Red is lumps and strings round holes, from a hand's breadth down to a grain, spread evenly from 0 to 1, so that whoever keeps what lies over 1 - m keeps the share m of it; green is single drops, each with a height of its own, few near 1; blue and alpha are which way the red leans, across and down, for the light.
using UnityEngine;

public static class TornPicture
{
    public const int Side = 256;
    public const float DropsAcross = 40f;

    static int Round(int k, int n) => (k % n + n) % n;

    static float Soft(int seed, float x, float y, int cells)
    {
        int i = Mathf.FloorToInt(x * cells), j = Mathf.FloorToInt(y * cells);
        float u = x * cells - i, v = y * cells - j;
        (u, v) = (u * u * (3f - 2f * u), v * v * (3f - 2f * v));
        float At(int a, int b) => RiverNoise.Hash(seed, Round(i + a, cells), Round(j + b, cells));
        return Mathf.Lerp(Mathf.Lerp(At(0, 0), At(1, 0), u), Mathf.Lerp(At(0, 1), At(1, 1), u), v);
    }

    static float Strings(int seed, float x, float y, int cells)
    {
        int i = Mathf.FloorToInt(x * cells), j = Mathf.FloorToInt(y * cells);
        float near = 9f, second = 9f;
        for (int k = 0; k < 9; k++)
        {
            int a = i + k % 3 - 1, b = j + k / 3 - 1, wa = Round(a, cells), wb = Round(b, cells);
            float dx = x * cells - a - RiverNoise.Hash(seed, wa, wb), dy = y * cells - b - RiverNoise.Hash(seed + 1, wa, wb), far = Mathf.Sqrt(dx * dx + dy * dy);
            if (far < near) (near, second) = (far, near);
            else if (far < second) second = far;
        }
        return Mathf.Exp(-(second - near) * 5.5f) * (0.55f + 0.45f * Mathf.Clamp01(1.3f - near));
    }

    static float Drop(int seed, float x, float y)
    {
        float most = 0f;
        for (int size = 0; size < 3; size++)
        {
            int cells = (int)(DropsAcross * (1 << size) * 0.5f), i = Mathf.FloorToInt(x * cells), j = Mathf.FloorToInt(y * cells);
            for (int k = 0; k < 9; k++)
            {
                int a = i + k % 3 - 1, b = j + k / 3 - 1, wa = Round(a, cells), wb = Round(b, cells);
                float dx = x * cells - a - RiverNoise.Hash(seed + size, wa, wb), dy = (y * cells - b - RiverNoise.Hash(seed + size + 5, wa, wb)) * 0.8f, own = RiverNoise.Hash(seed + size + 10, wa, wb), wide = 0.2f + 0.2f * RiverNoise.Hash(seed + size + 15, wa, wb);
                most = Mathf.Max(most, own * Mathf.Clamp01(1.6f - 1.6f * Mathf.Sqrt(dx * dx + dy * dy) / wide));
            }
        }
        return most;
    }

    static float Lumps(float x, float y)
    {
        float wx = x + 0.03f * (Soft(3, x, y, 9) - 0.5f) + 0.012f * (Soft(4, x, y, 26) - 0.5f), wy = y + 0.03f * (Soft(5, x, y, 9) - 0.5f) + 0.012f * (Soft(6, x, y, 26) - 0.5f);
        float broad = Soft(11, x, y, 8) * 0.45f + Soft(12, x, y, 17) * 0.55f;
        float strings = 0.42f * Strings(21, wx, wy, 13) + 0.4f * Strings(23, wx, wy, 25) + 0.3f * Strings(25, wx, wy, 49);
        float grain = 0.6f * Soft(31, x, y, 41) + 0.4f * Soft(32, x, y, 83);
        return 0.26f * broad + strings * (0.8f + 0.55f * broad) + 0.32f * grain;
    }

    static float[] Even(float[] of)
    {
        var order = new int[of.Length];
        for (int k = 0; k < order.Length; k++) order[k] = k;
        System.Array.Sort((float[])of.Clone(), order);
        var even = new float[of.Length];
        for (int k = 0; k < order.Length; k++) even[order[k]] = (k + 0.5f) / order.Length;
        return even;
    }

    public static byte[] Made()
    {
        var lumps = new float[Side * Side];
        var bytes = new byte[Side * Side * 4];
        for (int k = 0; k < lumps.Length; k++) lumps[k] = Lumps((k % Side + 0.5f) / Side, (k / Side + 0.5f) / Side);
        lumps = Even(lumps);
        for (int k = 0; k < lumps.Length; k++)
        {
            int x = k % Side, y = k / Side;
            float At(int a, int b) => lumps[Round(y + b, Side) * Side + Round(x + a, Side)];
            float across = At(1, 0) - At(-1, 0) + 0.5f * (At(3, 0) - At(-3, 0)), down = At(0, 1) - At(0, -1) + 0.5f * (At(0, 3) - At(0, -3));
            bytes[4 * k] = Byte(lumps[k]);
            bytes[4 * k + 1] = Byte(Drop(41, (x + 0.5f) / Side, (y + 0.5f) / Side));
            bytes[4 * k + 2] = Byte(0.5f + across * 0.5f);
            bytes[4 * k + 3] = Byte(0.5f + down * 0.5f);
        }
        return bytes;
    }

    static byte Byte(float v) => (byte)(Mathf.Clamp01(v) * 255f + 0.5f);
}
