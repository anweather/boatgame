using System;
using UnityEngine;

// Where the sky can hold no cloud whatever its noise does (#1647): for each square of the clouds' own drifting map, how damp the air must at least be before a heap or a thin sheet can stand there (SkyCommon.hlsl HighestTop), over the square and two margins round it, so the march strides over clear air by one read instead of asking for the whole density at every step. Made once from the clouds' noise, for the plain sky (Plain, a map of 24 km) or for the gathered heaps of -cloud-fluff (Gathered, 120 km; its second number is how high a heap there may stand). The sums are the shader's own, held together by core/Tests.Sky/CloudNeedsTests.cs.
public sealed class CloudNeeds
{
    public const float PlainSpan = 24000f, GatheredSpan = 120000f;
    public const int PlainCells = 512, PlainNear = 1, PlainWide = 9, GatheredCells = 512, GatheredNear = 1, GatheredWide = 4;
    const int PlainSamples = 2048, GatheredSamples = 2048, FieldTexels = 1024;
    const int Shape = CloudNoise.ShapeSize, Foot = CloudNoise.FootprintSize;
    const float GatherScale = 0.2f, GatherShift = 7000f, GatherFat = 1.8f, GatherTall = 0.5f, SplitScale = 0.6f, SplitShift = 15000f, SplitShare = 0.5f, Tower = 0.5f, Wobble = 1600f;
    const int WobbleMip = 3;

    public readonly float span;
    public readonly int cells;
    public readonly float near, wide, highest;
    public readonly float[] needs;
    public readonly bool gathered;

    public float Ceiling => highest + 0.01f;

    public Vector4 Look => new(1f / span, cells, near, wide);

    public static CloudNeeds Of(bool gathered)
    {
        var shape = CloudNoise.Volume(CloudNoise.ShapeSize, CloudNoise.Shape);
        CloudNoise.Footprints(CloudNoise.FootprintSize, out var r, out var g);
        return gathered ? Gathered(shape, r, g) : Plain(shape, r, g);
    }

    CloudNeeds(float span, int cells, int near, int wide, float[] least, float[] second, bool secondMost)
    {
        this.span = span;
        this.cells = cells;
        gathered = secondMost;
        this.near = near * span / cells;
        this.wide = wide * span / cells;
        needs = new float[cells * cells * 4];
        int k = 0;
        foreach (int reach in new[] { near, wide })
        {
            var a = Spread(least, cells, reach, false);
            var b = Spread(second, cells, reach, secondMost);
            for (int i = 0; i < a.Length; i++) (needs[i * 4 + k], needs[i * 4 + k + 1]) = (a[i], b[i]);
            k += 2;
        }
        if (secondMost)
            foreach (float s in second) highest = Mathf.Max(highest, s);
    }

    public static CloudNeeds Plain(byte[] shape, byte[] footR, byte[] footG)
    {
        float[] heap = Filled(PlainCells, float.MaxValue), sheet = Filled(PlainCells, float.MaxValue);
        const int a = PlainSamples / PlainCells;
        System.Threading.Tasks.Parallel.For(0, PlainCells, cj =>
        {
            for (int j = cj * a; j < cj * a + a; j++)
                for (int i = 0; i < PlainSamples; i++)
                {
                    float x = (i + 0.5f) * PlainSpan / PlainSamples, z = (j + 0.5f) * PlainSpan / PlainSamples;
                    var (needHeap, needSheet) = PlainAt(shape, footR, footG, x, z);
                    int c = cj * PlainCells + i / a;
                    heap[c] = Mathf.Min(heap[c], needHeap);
                    sheet[c] = Mathf.Min(sheet[c], needSheet);
                }
        });
        return new CloudNeeds(PlainSpan, PlainCells, PlainNear, PlainWide, heap, sheet, false);
    }

    public static CloudNeeds Gathered(byte[] shape, byte[] footR, byte[] footG)
    {
        const int n = FieldTexels;
        float[] need = new float[n * n], tall = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float x = (i + 0.5f) * GatheredSpan / n, z = (j + 0.5f) * GatheredSpan / n;
                (need[j * n + i], tall[j * n + i]) = FieldAt(footR, footG, x, z);
            }
        });
        int reach = Mathf.CeilToInt(WobbleMost(shape) * n / GatheredSpan) + 1;
        need = Spread(need, n, reach, false);
        tall = Spread(tall, n, reach, true);
        float[] least = Filled(GatheredCells, float.MaxValue), most = Filled(GatheredCells, 0f);
        const int a = GatheredSamples / GatheredCells;
        System.Threading.Tasks.Parallel.For(0, GatheredCells, cj =>
        {
            for (int j = cj * a; j < cj * a + a; j++)
                for (int i = 0; i < GatheredSamples; i++)
                {
                    float x = (i + 0.5f) * GatheredSpan / GatheredSamples, z = (j + 0.5f) * GatheredSpan / GatheredSamples;
                    var wander = WanderAt(footG, x, z);
                    int u = Wrapped(Mathf.FloorToInt((x + wander.x * 3000f) * n / GatheredSpan), n), v = Wrapped(Mathf.FloorToInt((z + wander.y * 3000f) * n / GatheredSpan), n);
                    int c = cj * GatheredCells + i / a;
                    least[c] = Mathf.Min(least[c], need[v * n + u]);
                    most[c] = Mathf.Max(most[c], tall[v * n + u]);
                }
        });
        return new CloudNeeds(GatheredSpan, GatheredCells, GatheredNear, GatheredWide, least, most, true);
    }

    public static (float heap, float sheet) PlainAt(byte[] shape, byte[] footR, byte[] footG, float x, float z)
    {
        float warpX = Noise(shape, x, z, 24000f, 0.21f) - 0.5f, warpZ = Noise(shape, x, z, 24000f, 0.71f) - 0.5f;
        float pushX = Noise(shape, x, z, 3000f, 0.29f) - 0.5f, pushZ = Noise(shape, x, z, 3000f, 0.83f) - 0.5f;
        float r = Footprint(footR, x + warpX * 3000f, z + warpZ * 3000f), g = Footprint(footG, x + warpX * 3000f, z + warpZ * 3000f);
        float small = Footprint(footR, x * 4f + warpX * 1500f + pushX * 2400f, z * 4f + warpZ * 1500f + pushZ * 2400f);
        return ((1f - r) / (0.8f + 0.4f * g), (1f - small * 0.85f - r * 0.15f) / (1.2f + 0.3f * g));
    }

    static (float need, float tall) FieldAt(byte[] footR, byte[] footG, float x, float z)
    {
        float r = Rounded(footR, x * GatherScale + GatherShift, z * GatherScale + GatherShift), g = Rounded(footG, x * GatherScale + GatherShift, z * GatherScale + GatherShift);
        float split = Rounded(footR, x * SplitScale + SplitShift, z * SplitScale + SplitShift), most = Mathf.Max(r, Mathf.Lerp(r, split, SplitShare));
        return ((1f - most) / ((0.8f + 0.4f * g) * GatherFat), GatherTall * (0.6f + 0.4f * g) * (1f + Mathf.Max(Swells(footG, x, z), -0.3f) * Tower));
    }

    public static (float need, float tall) GatheredAt(byte[] footR, byte[] footG, float x, float z, Vector2 wobble)
    {
        var wander = WanderAt(footG, x, z);
        return FieldAt(footR, footG, x + wander.x * 3000f + wobble.x, z + wander.y * 3000f + wobble.y);
    }

    static Vector2 WanderAt(byte[] footG, float x, float z) => new(Footprint(footG, x + 2000f, z + 2000f) - 0.5f, Footprint(footG, z + 9000f, x + 9000f) - 0.5f);

    static float[] Filled(int side, float v)
    {
        var all = new float[side * side];
        Array.Fill(all, v);
        return all;
    }

    static float[] Spread(float[] from, int n, int reach, bool most)
    {
        float[] across = new float[n * n], into = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float s = from[j * n + i];
                for (int k = -reach; k <= reach; k++) s = most ? Mathf.Max(s, from[j * n + Wrapped(i + k, n)]) : Mathf.Min(s, from[j * n + Wrapped(i + k, n)]);
                across[j * n + i] = s;
            }
        });
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float s = across[j * n + i];
                for (int k = -reach; k <= reach; k++) s = most ? Mathf.Max(s, across[Wrapped(j + k, n) * n + i]) : Mathf.Min(s, across[Wrapped(j + k, n) * n + i]);
                into[j * n + i] = s;
            }
        });
        return into;
    }

    static int Wrapped(int i, int n) => ((i % n) + n) % n;

    public static float Noise(byte[] shape, float x, float z, float size, float slice)
    {
        Eased(x / size * Shape, out int i, out float u);
        Eased(z / size * Shape, out int k, out float w);
        float y = slice * Shape - 0.5f;
        int j = Mathf.FloorToInt(y);
        float v = y - j;
        float At(int a, int b, int c) => shape[(Wrapped(k + c, Shape) * Shape + Wrapped(j + b, Shape)) * Shape + Wrapped(i + a, Shape)] / 255f;
        float Row(int b, int c) => Mathf.Lerp(At(0, b, c), At(1, b, c), u);
        return Mathf.Lerp(Mathf.Lerp(Row(0, 0), Row(1, 0), v), Mathf.Lerp(Row(0, 1), Row(1, 1), v), w);
    }

    static float Footprint(byte[] foot, float x, float z, float size = 24000f)
    {
        Eased(x / size * Foot, out int i, out float u);
        Eased(z / size * Foot, out int j, out float v);
        float At(int a, int b) => foot[Wrapped(j + b, Foot) * Foot + Wrapped(i + a, Foot)] / 255f;
        return Mathf.Lerp(Mathf.Lerp(At(0, 0), At(1, 0), u), Mathf.Lerp(At(0, 1), At(1, 1), u), v);
    }

    static float Rounded(byte[] foot, float x, float z, float size = 24000f)
    {
        float tx = x / size * Foot - 0.5f, tz = z / size * Foot - 0.5f;
        int i = Mathf.FloorToInt(tx), j = Mathf.FloorToInt(tz);
        float sum = 0f;
        for (int b = -1; b <= 2; b++)
            for (int a = -1; a <= 2; a++) sum += Spline(tx - i - a) * Spline(tz - j - b) * foot[Wrapped(j + b, Foot) * Foot + Wrapped(i + a, Foot)] / 255f;
        return sum;
    }

    static float Spline(float x)
    {
        x = Mathf.Abs(x);
        return x < 1f ? (4f - 6f * x * x + 3f * x * x * x) / 6f : x < 2f ? (2f - x) * (2f - x) * (2f - x) / 6f : 0f;
    }

    static float Swells(byte[] footG, float x, float z)
    {
        float s = Mathf.Clamp01((Footprint(footG, x + 8000f, z + 8000f, 40000f) - 0.5f) / 0.45f);
        return s * s * (3f - 2f * s) * 2f + (Footprint(footG, x + 9000f, z + 9000f) - 0.5f) * 0.5f;
    }

    public static float WobbleMost(byte[] shape)
    {
        const int block = 1 << WobbleMip, n = Shape / block;
        float most = 0f;
        for (int z = 0; z < n; z++)
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float sum = 0f;
                    for (int k = 0; k < block * block * block; k++)
                        sum += shape[((z * block + k / (block * block)) * Shape + y * block + k / block % block) * Shape + x * block + k % block];
                    most = Mathf.Max(most, Mathf.Abs(sum / (block * block * block * 255f) - 0.5f));
                }
        return most * Wobble;
    }

    static void Eased(float at, out int i, out float f)
    {
        float t = at - 0.5f;
        i = Mathf.FloorToInt(t);
        f = t - i;
        f = f * f * (3f - 2f * f);
    }
}
