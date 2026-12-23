using System.Collections.Generic;
using UnityEngine;

// How open each place on an island is to the sky (experiment #1536): from the ground's heights, a map of cells about Cell apart, each the share of the sky's light a level place there takes, worked out from the horizon's height in eight bearings out to Farthest (the sea's level the lowest ground), each bearing open by the square of its horizon's cosine as a level place takes the sky; 1 on open ground, about 0.6 at the foot of a wall on one side. Made with the ground on the island's worker, the far ground read from coarser maps of the highest ground so a march out to Farthest takes about twenty steps.
public static class SkyOpenness
{
    public const float Cell = 2f, Farthest = 200f, EyeAbove = 0.5f, Grows = 0.2f;
    public const int Bearings = 8;

    static readonly Vector2[] Ways =
    {
        new(1f, 0f), new(0.70710677f, 0.70710677f), new(0f, 1f), new(-0.70710677f, 0.70710677f),
        new(-1f, 0f), new(-0.70710677f, -0.70710677f), new(0f, -1f), new(0.70710677f, -0.70710677f),
    };

    public sealed class Map
    {
        public Vector2 corner;
        public float texel;
        public int width, height;
        public byte[] open;

        public Vector4 Rect => new(corner.x, corner.y, 1f / (texel * width), 1f / (texel * height));

        public float At(Vector2 local)
        {
            int i = Mathf.Clamp(Mathf.FloorToInt((local.x - corner.x) / texel), 0, width - 1);
            int j = Mathf.Clamp(Mathf.FloorToInt((local.y - corner.y) / texel), 0, height - 1);
            return open[j * width + i] / 255f;
        }
    }

    readonly struct Level
    {
        public readonly float[] highest;
        public readonly int size, shift;

        public Level(float[] highest, int size, int shift)
        {
            this.highest = highest;
            this.size = size;
            this.shift = shift;
        }

        public float At(int i, int j)
        {
            i >>= shift;
            j >>= shift;
            return i < 0 || j < 0 || i >= size || j >= size ? 0f : highest[j * size + i];
        }
    }

    readonly struct Step
    {
        public readonly float away, inCells;
        public readonly int level;

        public Step(float away, float inCells, int level)
        {
            this.away = away;
            this.inCells = inCells;
            this.level = level;
        }
    }

    public static Map Make(float[] heights, int n, float step, float half) => Make(heights, n, step, half, Cell);

    public static Map Make(float[] heights, int n, float step, float half, float cell)
    {
        int m = Mathf.Max(2, Mathf.CeilToInt(half * 2f / cell) + 1);
        float texel = half * 2f / (m - 1);
        var ground = new float[m * m];
        GridRows.Each(m, j =>
        {
            for (int i = 0; i < m; i++) ground[j * m + i] = Mathf.Max(HeightAt(heights, n, step, i * texel, j * texel), 0f);
        });
        var levels = Levels(ground, m, texel);
        var steps = Steps(texel, levels.Count - 1);
        var around = AroundLevel(levels, texel);
        var open = new byte[m * m];
        GridRows.Each(m, j =>
        {
            for (int i = 0; i < m; i++) open[j * m + i] = (byte)Mathf.RoundToInt(Mathf.Clamp01(OpenAt(levels, steps, around, i, j)) * 255f);
        });
        return new Map { corner = new Vector2(-half - texel * 0.5f, -half - texel * 0.5f), texel = texel, width = m, height = m, open = open };
    }

    static float HeightAt(float[] heights, int n, float step, float x, float z)
    {
        float fx = Mathf.Clamp(x / step, 0f, n - 1), fz = Mathf.Clamp(z / step, 0f, n - 1);
        int i = Mathf.Min((int)fx, n - 2), j = Mathf.Min((int)fz, n - 2);
        float u = fx - i, v = fz - j;
        float a = heights[j * n + i], b = heights[j * n + i + 1], c = heights[(j + 1) * n + i], d = heights[(j + 1) * n + i + 1];
        return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
    }

    static List<Level> Levels(float[] ground, int m, float texel)
    {
        var levels = new List<Level> { new(ground, m, 0) };
        while (levels[^1].size > 1 && texel * (1 << levels.Count - 1) < Farthest)
        {
            var below = levels[^1];
            int size = (below.size + 1) / 2;
            var highest = new float[size * size];
            for (int j = 0; j < size; j++)
                for (int i = 0; i < size; i++)
                {
                    float h = 0f;
                    for (int dj = 0; dj < 2; dj++)
                        for (int di = 0; di < 2; di++)
                        {
                            int bi = i * 2 + di, bj = j * 2 + dj;
                            if (bi < below.size && bj < below.size) h = Mathf.Max(h, below.highest[bj * below.size + bi]);
                        }
                    highest[j * size + i] = h;
                }
            levels.Add(new Level(highest, size, levels.Count));
        }
        return levels;
    }

    static int AroundLevel(List<Level> levels, float texel)
    {
        for (int k = 0; k < levels.Count; k++)
            if (texel * (1 << k) >= Farthest) return k;
        return levels.Count - 1;
    }

    static Step[] Steps(float texel, int coarsest)
    {
        var steps = new List<Step>();
        float away = texel;
        while (away <= Farthest)
        {
            float apart = Mathf.Max(texel, away * Grows);
            int level = Mathf.Clamp(Mathf.FloorToInt(Mathf.Log(apart / texel, 2f) + 1e-4f), 0, coarsest);
            steps.Add(new Step(away, away / texel, level));
            away += apart;
        }
        return steps.ToArray();
    }

    static float OpenAt(List<Level> levels, Step[] steps, int around, int i, int j)
    {
        var fine = levels[0];
        float eye = fine.highest[j * fine.size + i] + EyeAbove;
        var coarse = levels[around];
        float top = 0f;
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
                top = Mathf.Max(top, coarse.At(i + (di << coarse.shift), j + (dj << coarse.shift)));
        if (top <= eye) return 1f;
        float sum = 0f;
        foreach (var way in Ways)
        {
            float slope = 0f;
            foreach (var s in steps)
            {
                if ((top - eye) / s.away <= slope) break;
                int at = Mathf.FloorToInt(i + way.x * s.inCells + 0.5f), bt = Mathf.FloorToInt(j + way.y * s.inCells + 0.5f);
                float rise = (levels[s.level].At(at, bt) - eye) / s.away;
                if (rise > slope) slope = rise;
            }
            sum += 1f / (1f + slope * slope);
        }
        return sum / Bearings;
    }
}
