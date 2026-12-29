using System;
using System.Threading.Tasks;

// What the high thin cloud is made of when it is drawn as a sheet (-high-clouds, #1814): one square tile that meets itself, of four parts. The smoke: soft patches of every size run into one another, their edges torn and curled, for each dot is carried back along a slow turning flow before it is read; it is evened out so that any share of the sky can be asked for. The ripples: fine waves in a few places, two ways. The folds: long soft swells of the sheet's thickness. The torn streaks: few and short. From fixed seeds, so every player sees the same; HighCloudsShown makes the texture and HighClouds.hlsl lays it across the sky, twice, turned and sized so that no repeat is seen.
public static class CirrusSmoke
{
    public const int Side = 1024, Channels = 4;
    public const string Kept = "Sky/Cirrus smoke";

    const int Flows = 5, Octaves = 6, SmokeCells = 4, Ranks = 4096;
    const int FibreSteps = 18;
    const float FlowStep = 0.0021f, FibreStep = 0.0026f;

    struct Slope
    {
        public float value, x, y;
    }

    static uint Mixed(uint h)
    {
        h ^= h >> 16;
        h *= 0x7feb352d;
        h ^= h >> 15;
        h *= 0x846ca68b;
        return h ^ (h >> 16);
    }

    static (float x, float y) Lean(int i, int j, int cellsX, int cellsY, int salt)
    {
        i = (i % cellsX + cellsX) % cellsX;
        j = (j % cellsY + cellsY) % cellsY;
        float way = Mixed((uint)(i * 73856093) ^ (uint)(j * 19349663) ^ (uint)(salt * 83492791)) * (2f * MathF.PI / 4294967296f);
        return (MathF.Cos(way), MathF.Sin(way));
    }

    static Slope Rolls(float u, float v, int cellsX, int cellsY, int salt)
    {
        float x = u * cellsX, y = v * cellsY, left = MathF.Floor(x), low = MathF.Floor(y), f = x - left, g = y - low;
        int i = (int)left, j = (int)low;
        var a = Lean(i, j, cellsX, cellsY, salt);
        var b = Lean(i + 1, j, cellsX, cellsY, salt);
        var c = Lean(i, j + 1, cellsX, cellsY, salt);
        var d = Lean(i + 1, j + 1, cellsX, cellsY, salt);
        float pa = a.x * f + a.y * g, pb = b.x * (f - 1f) + b.y * g, pc = c.x * f + c.y * (g - 1f), pd = d.x * (f - 1f) + d.y * (g - 1f);
        float s = f * f * f * (f * (f * 6f - 15f) + 10f), t = g * g * g * (g * (g * 6f - 15f) + 10f);
        float ds = 30f * f * f * (f * (f - 2f) + 1f), dt = 30f * g * g * (g * (g - 2f) + 1f), k = pa - pb - pc + pd;
        return new Slope
        {
            value = pa + s * (pb - pa) + t * (pc - pa) + s * t * k,
            x = a.x + s * (b.x - a.x) + t * (c.x - a.x) + s * t * (a.x - b.x - c.x + d.x) + ds * (pb - pa + t * k),
            y = a.y + s * (b.y - a.y) + t * (c.y - a.y) + s * t * (a.y - b.y - c.y + d.y) + dt * (pc - pa + s * k),
        };
    }

    static float Eased(float from, float to, float x)
    {
        float t = Math.Clamp((x - from) / (to - from), 0f, 1f);
        return t * t * (3f - 2f * t);
    }

    static (float u, float v) Carried(float u, float v)
    {
        for (int n = 0; n < Flows; n++)
        {
            Slope broad = Rolls(u, v, 4, 4, 11), middle = Rolls(u, v, 11, 11, 12), fine = Rolls(u, v, 29, 29, 13);
            float x = broad.y * 1.4f + middle.y * 0.8f + fine.y * 0.34f, y = -(broad.x * 1.4f + middle.x * 0.8f + fine.x * 0.34f);
            u -= x * FlowStep;
            v -= y * FlowStep;
        }
        return (u, v);
    }

    static float Smoke(float u, float v)
    {
        float sum = 0f, share = 1f;
        for (int k = 0, cells = SmokeCells; k < Octaves; k++, cells *= 2, share *= 0.56f) sum += share * Rolls(u, v, cells, cells, 21 + k).value;
        return sum;
    }

    static float Ripples(float u, float v, float bent)
    {
        float su = u + 0.014f * bent + 0.009f * Rolls(u, v, 17, 17, 35).value, sv = v + 0.018f * bent + 0.012f * Rolls(u, v, 15, 15, 36).value;
        float rows = 0.6f * Rolls(su, sv, 13, 27, 31).value + 0.62f * Rolls(su, sv, 21, 49, 32).value + 0.42f * Rolls(su, sv, 37, 89, 40).value;
        float tufts = 0.6f * Rolls(su, sv, 25, 27, 37).value + 0.62f * Rolls(su, sv, 47, 49, 38).value + 0.36f * Rolls(su, sv, 93, 97, 43).value;
        float kind = Eased(-0.2f, 0.25f, Rolls(u, v, 6, 6, 34).value), few = Eased(-0.35f, 0.3f, Rolls(u, v, 5, 5, 33).value + 0.5f * Rolls(u, v, 13, 13, 39).value);
        return Eased(-0.4f, 0.5f, rows + (tufts - rows) * kind) * few;
    }

    static float Folds(float u, float v, float bent)
    {
        float along = Rolls(u + 0.05f * bent, v + 0.03f * bent, 3, 7, 41).value + 0.45f * Rolls(u, v + 0.04f * bent, 5, 15, 42).value;
        return Math.Clamp(0.5f + 0.85f * along, 0f, 1f);
    }

    static float Fibres(float u, float v)
    {
        float fine = Grain(u, v), all = 1f;
        for (int way = -1; way <= 1; way += 2)
        {
            float x = u, y = v;
            for (int n = 1; n <= FibreSteps; n++)
            {
                float turned = 1.5f * Rolls(x, y, 3, 3, 51).value + 1.1f * Rolls(x, y, 8, 8, 52).value + 0.5f * Rolls(x, y, 21, 21, 53).value, share = 1f - n / (FibreSteps + 1f);
                x += way * FibreStep * MathF.Cos(turned);
                y += way * FibreStep * MathF.Sin(turned);
                fine += share * Grain(x, y);
                all += share;
            }
        }
        return Math.Clamp(0.5f + 2.6f * fine / all, 0f, 1f);
    }

    static float Grain(float u, float v) => Rolls(u, v, 64, 64, 54).value + 0.8f * Rolls(u, v, 170, 170, 55).value;

    public static byte[] Texture()
    {
        var parts = new float[Side * Side * Channels];
        Parallel.For(0, Side, j =>
        {
            for (int i = 0; i < Side; i++)
            {
                float u = (i + 0.5f) / Side, v = (j + 0.5f) / Side;
                var from = Carried(u, v);
                float bent = Rolls(u, v, 6, 6, 61).value;
                int at = (j * Side + i) * Channels;
                parts[at] = Smoke(from.u, from.v);
                parts[at + 1] = Ripples(u, v, bent);
                parts[at + 2] = Folds(u, v, bent);
                parts[at + 3] = Fibres(u, v);
            }
        });
        EvenedOut(parts);
        var texture = new byte[parts.Length];
        for (int i = 0; i < parts.Length; i++) texture[i] = (byte)(Math.Clamp(parts[i], 0f, 1f) * 255f + 0.5f);
        return texture;
    }

    static void EvenedOut(float[] parts)
    {
        float least = float.MaxValue, most = float.MinValue;
        for (int i = 0; i < parts.Length; i += Channels) (least, most) = (Math.Min(least, parts[i]), Math.Max(most, parts[i]));
        var below = new int[Ranks + 1];
        float scale = (Ranks - 1) / (most - least);
        for (int i = 0; i < parts.Length; i += Channels) below[(int)((parts[i] - least) * scale) + 1]++;
        for (int k = 0; k < Ranks; k++) below[k + 1] += below[k];
        for (int i = 0; i < parts.Length; i += Channels)
        {
            float at = (parts[i] - least) * scale;
            int k = (int)at;
            parts[i] = (below[k] + (below[k + 1] - below[k]) * (at - k)) / (Side * Side);
        }
    }
}
