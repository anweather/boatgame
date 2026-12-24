using UnityEngine;

// The patterns of the stone in the ways through the dark (CaveStone.hlsl), made once from numbers on a worker: the hollows a current leaves with their steep wall upstream, broken faces with hard edges, the grain with its pits, cracks and white veins, each a sheet that repeats, its slope in red and green, its height in blue and its paint in the last; and the table of the beds, a row every few centimetres of height saying where the bed there begins and ends and how it and the next one look.
public static class CavePatterns
{
    public const int Size = 1024, BedRows = 2048;
    public const float BedsFrom = -14f, BedsHigh = 96f;

    public enum Sheet { Hollows, Broken, Grit }

    static uint Mixed(int x, int y, int salt)
    {
        uint h = (uint)x * 1597334677u + (uint)salt * 2798796415u ^ (uint)y * 3812015801u + (uint)salt * 1979697957u;
        h *= 1597334677u;
        h ^= h >> 15;
        h *= 2246822519u;
        return h ^ h >> 13;
    }

    static (float a, float b) Lucky(int x, int y, int many, int salt)
    {
        uint h = Mixed((x % many + many) % many, (y % many + many) % many, salt);
        return ((h & 0xffffu) / 65535f, ((h * 3266489917u ^ h >> 16) & 0xffffu) / 65535f);
    }

    static float Smooth(float x, float y, int many, int salt)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float fx = x - i, fy = y - j, ex = fx * fx * fx * (fx * (fx * 6f - 15f) + 10f), ey = fy * fy * fy * (fy * (fy * 6f - 15f) + 10f);
        return Mathf.Lerp(Mathf.Lerp(Lucky(i, j, many, salt).a, Lucky(i + 1, j, many, salt).a, ex), Mathf.Lerp(Lucky(i, j + 1, many, salt).a, Lucky(i + 1, j + 1, many, salt).a, ex), ey);
    }

    static float Layered(float u, float v, int many, int layers, int salt)
    {
        float sum = 0f, much = 0.5f;
        for (int k = 0; k < layers; k++, many *= 2, much *= 0.5f) sum += much * Smooth(u * many, v * many, many, salt + k);
        return sum;
    }

    static float Hollow(float u, float v)
    {
        const int many = 12;
        float x = u * many + (Smooth(u * 6f, v * 6f, 6, 40) - 0.5f) * 0.7f, y = v * many + (Smooth(u * 6f, v * 6f, 6, 41) - 0.5f) * 0.7f, least = 9f;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        for (int k = 0; k < 25; k++)
        {
            int ci = i + k % 5 - 2, cj = j + k / 5 - 2;
            var (la, lb) = Lucky(ci, cj, many, 3);
            var (sa, sb) = Lucky(ci, cj, many, 9);
            float dx = x - ci - 0.15f - 0.7f * la, dy = y - cj - 0.15f - 0.7f * lb;
            dx *= dx < 0f ? 1.45f : 0.8f;
            least = Mathf.Min(least, (dx * dx + dy * dy) * Mathf.Lerp(0.4f, 1.9f, sa * sa) + 0.2f * sb);
        }
        return Mathf.Clamp01(least);
    }

    static float Faces(float u, float v, int many, int salt)
    {
        float x = u * many + (Smooth(u * 27f, v * 27f, 27, salt + 5) - 0.5f) * 0.22f, y = v * many + (Smooth(u * 27f, v * 27f, 27, salt + 6) - 0.5f) * 0.22f, most = -9f;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        for (int k = 0; k < 25; k++)
        {
            int ci = i + k % 5 - 2, cj = j + k / 5 - 2;
            var (la, lb) = Lucky(ci, cj, many, salt);
            var (na, nb) = Lucky(ci, cj, many, salt + 1);
            float dx = x - ci - la, dy = y - cj - lb, a = na - 0.5f, b = nb - 0.5f;
            most = Mathf.Max(most, 0.62f + a * 0.35f + (dx * a + dy * b) * 0.95f - (dx * dx + dy * dy) * 0.34f);
        }
        return most;
    }

    static float Crack(float u, float v)
    {
        float d = 1f;
        for (int k = 0; k < 2; k++) d = Mathf.Min(d, Mathf.Abs(Layered(u, v, 2 + k, 7, 80 + k * 9) - 0.48f) + (Smooth(u * 5f, v * 5f, 5, 99 + k) >= 0.45f ? 0.05f : 0f));
        return d;
    }

    static float Grain(float u, float v, float crack)
    {
        float x = u * 34f, y = v * 34f, pit = 1f;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        for (int k = 0; k < 9; k++)
        {
            int ci = i + k % 3 - 1, cj = j + k / 3 - 1;
            var (la, lb) = Lucky(ci, cj, 34, 13);
            var (sa, sb) = Lucky(ci, cj, 34, 14);
            if (sa <= 0.62f) continue;
            float dx = x - ci - la, dy = y - cj - lb;
            pit = Mathf.Min(pit, Mathf.SmoothStep(0f, 1f, (Mathf.Sqrt(dx * dx + dy * dy) / Mathf.Lerp(0.12f, 0.42f, sb) - 0.2f) / 0.8f));
        }
        return Mathf.Clamp01(0.28f + 0.55f * Layered(u, v, 48, 4, 5) - 0.2f * (1f - pit) - 0.12f * crack);
    }

    static (float high, float paint) At(Sheet sheet, float u, float v)
    {
        if (sheet == Sheet.Hollows) return (Hollow(u, v), Layered(u, v, 16, 4, 60));
        if (sheet == Sheet.Broken) return (Mathf.Clamp01(0.68f * Faces(u, v, 9, 20) + 0.24f * Faces(u, v, 27, 31) + 0.08f * Layered(u, v, 40, 3, 50)), Layered(u, v, 12, 5, 70));
        float crack = Mathf.SmoothStep(0f, 1f, 1f - Crack(u, v) / 0.012f), vein = Mathf.SmoothStep(0f, 1f, (0.009f - Mathf.Abs(Layered(u + 0.31f, v + 0.17f, 1, 7, 120) - 0.5f)) / 0.005f);
        return (Grain(u, v, crack), Mathf.Clamp01(0.18f + 0.5f * Layered(u, v, 90, 3, 25) + 0.5f * vein - 0.2f * crack));
    }

    static readonly (float across, float steep)[] Steps = { (12f, 0.55f), (9f, 0.8f), (40f, 0.5f) };

    public static Color32[] Made(Sheet sheet, int size = Size)
    {
        var high = new float[size * size];
        var paint = new float[size * size];
        LowWork.For(0, size, j =>
        {
            for (int i = 0; i < size; i++) (high[j * size + i], paint[j * size + i]) = At(sheet, (i + 0.5f) / size, (j + 0.5f) / size);
        });
        var all = new Color32[size * size];
        var (across, steep) = Steps[(int)sheet];
        float by = size * 0.5f / across * steep * 0.5f;
        static byte Byte(float v) => (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(v));
        LowWork.For(0, size, j =>
        {
            int up = (j + 1) % size * size, down = (j + size - 1) % size * size, row = j * size;
            for (int i = 0; i < size; i++) all[row + i] = new Color32(Byte((high[row + (i + 1) % size] - high[row + (i + size - 1) % size]) * by + 0.5f), Byte((high[up + i] - high[down + i]) * by + 0.5f), Byte(high[row + i]), Byte(paint[row + i]));
        });
        return all;
    }

    public static Color32[][] Halved(Color32[] whole)
    {
        var all = new System.Collections.Generic.List<Color32[]> { whole };
        for (int size = (int)Mathf.Sqrt(whole.Length) / 2; size >= 1; size /= 2)
        {
            var from = all[all.Count - 1];
            var to = new Color32[size * size];
            for (int j = 0; j < size; j++)
                for (int i = 0; i < size; i++)
                {
                    int o = (j * 2 * size + i) * 2;
                    Color32 a = from[o], b = from[o + 1], c = from[o + size * 2], d = from[o + size * 2 + 1];
                    to[j * size + i] = new Color32((byte)((a.r + b.r + c.r + d.r + 2) / 4), (byte)((a.g + b.g + c.g + d.g + 2) / 4), (byte)((a.b + b.b + c.b + d.b + 2) / 4), (byte)((a.a + b.a + c.a + d.a + 2) / 4));
                }
            all.Add(to);
        }
        return all.ToArray();
    }

    public static Vector4[] Beds(int seed)
    {
        var all = new Vector4[BedRows];
        float Look(int bed) => 0.98f * CaveBeds.Tone(bed, seed) + (CaveBeds.Parts(bed, seed) ? 2f : 0f);
        for (int i = 0; i < all.Length; i++)
        {
            int bed = CaveBeds.At(BedsFrom + (i + 0.5f) * BedsHigh / BedRows, seed);
            all[i] = new Vector4(CaveBeds.Under(bed, seed), CaveBeds.Under(bed + 1, seed), Look(bed), Look(bed + 1));
        }
        return all;
    }
}
