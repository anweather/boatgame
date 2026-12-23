// Experiment #1235: what a boat's eye sees of a mouth, worked out on a 1280 by 720 picture at the game's 60 degree view: each column of pixels marched out over the ground, the nearer ground hiding the further, each step's ground taking its share of the pixels it covers, so a strip under a pixel tall is counted as the part of a pixel it is.
using System;
using UnityEngine;

public sealed class BoatEye
{
    public const int Wide = 1280, High = 720;
    public const float Fov = 60f, SeaTo = 40f;
    public static readonly float Focal = High * 0.5f / Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad);

    public readonly Vector2 at, look;
    public readonly float up, waves, away;
    public readonly int left, right;
    public readonly float[] r, g, b, sand, water;

    public BoatEye(Vector2 at, Vector2 target, float up, float waves, float halfAcross)
    {
        this.at = at;
        this.up = up;
        this.waves = waves;
        away = (target - at).magnitude;
        look = (target - at) / away;
        int half = Mathf.Min(Wide / 2, Mathf.CeilToInt(halfAcross / away * Focal));
        left = Wide / 2 - half;
        right = Wide / 2 + half;
        r = new float[Wide * High];
        g = new float[Wide * High];
        b = new float[Wide * High];
        sand = new float[Wide * High];
        water = new float[Wide * High];
    }

    public void See(BakedGround ground, float beyond)
    {
        var side = new Vector2(look.y, -look.x);
        for (int x = left; x < right; x++)
        {
            float slant = (x + 0.5f - Wide * 0.5f) / Focal, d = away - SeaTo, far = away + beyond;
            var way = look + side * slant;
            float highest = (waves - up) / d * Focal;
            Cover(x, -High, highest, BakedGround.Sea, 0);
            while (d < far)
            {
                d += d < away + 60f ? 0.25f : 1.5f;
                float h = Mathf.Max(0f, ground.At(at + way * d, out var colour, out int mark));
                float y = (h - up) / d * Focal;
                if (y <= highest) continue;
                Cover(x, highest, y, colour, mark);
                highest = y;
            }
            Cover(x, highest, High, new Color(0.72f, 0.82f, 0.92f), 0);
        }
    }

    void Cover(int x, float from, float to, Color c, int mark)
    {
        from = Mathf.Max(from, -High * 0.5f);
        to = Mathf.Min(to, High * 0.5f);
        for (int row = Mathf.FloorToInt(from); row < to; row++)
        {
            float part = Mathf.Min(to, row + 1f) - Mathf.Max(from, row);
            int y = High / 2 - 1 - row;
            if (part <= 0f || y < 0 || y >= High) continue;
            int k = y * Wide + x;
            r[k] += c.r * part;
            g[k] += c.g * part;
            b[k] += c.b * part;
            if (mark == 1) sand[k] += part;
            if (mark == 2) water[k] += part;
        }
    }

    public (float tall, int across, float all) Seen(float[] part, float least)
    {
        float all = 0f, tall = 0f;
        int across = 0;
        for (int x = left; x < right; x++)
        {
            float column = 0f;
            for (int y = 0; y < High; y++) column += part[y * Wide + x];
            all += column;
            tall = Mathf.Max(tall, column);
            if (column >= least) across++;
        }
        return (tall, across, all);
    }

    public int Changed(BoatEye other, float by)
    {
        int n = 0;
        for (int y = 0; y < High; y++)
            for (int x = left; x < right; x++)
            {
                int k = y * Wide + x;
                if (Math.Max(Math.Abs(r[k] - other.r[k]), Math.Max(Math.Abs(g[k] - other.g[k]), Math.Abs(b[k] - other.b[k]))) > by) n++;
            }
        return n;
    }
}

public sealed class BakedGround
{
    public delegate float Ground(Vector2 p, out Color colour, out int mark);

    public const float Coarse = 3f, CoarseHalf = 270f, Fine = 0.5f, FineHalf = 60f;
    public static readonly Color Sea = new(0.12f, 0.38f, 0.52f);

    sealed class Sheet
    {
        public Vector2 low;
        public float step;
        public int n;
        public float[] h;
        public Color[] c;
        public int[] m;

        public Sheet(Ground ground, Vector2 middle, float half, float step)
        {
            this.step = step;
            low = middle - new Vector2(half, half);
            n = Mathf.CeilToInt(2f * half / step) + 1;
            h = new float[n * n];
            c = new Color[n * n];
            m = new int[n * n];
            for (int k = 0; k < n * n; k++) h[k] = ground(low + new Vector2(k % n, k / n) * step, out c[k], out m[k]);
        }

        public bool At(Vector2 p, out float height, out Color colour, out int mark)
        {
            float x = (p.x - low.x) / step, y = (p.y - low.y) / step;
            int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
            height = -10f;
            colour = Sea;
            mark = 0;
            if (i < 0 || j < 0 || i >= n - 1 || j >= n - 1) return false;
            float u = x - i, v = y - j;
            int k = j * n + i, near = k + (u > 0.5f ? 1 : 0) + (v > 0.5f ? n : 0);
            height = Mathf.Lerp(Mathf.Lerp(h[k], h[k + 1], u), Mathf.Lerp(h[k + n], h[k + n + 1], u), v);
            colour = c[near];
            mark = m[near];
            return true;
        }
    }

    readonly Sheet coarse, fine;

    public BakedGround(Ground ground, Vector2 middle, float scale, BakedGround rest = null)
    {
        coarse = rest?.coarse ?? new Sheet(ground, middle, CoarseHalf, Coarse);
        fine = new Sheet(ground, middle, FineHalf * scale, Fine * scale);
    }

    public float At(Vector2 p, out Color colour, out int mark)
    {
        if (fine.At(p, out float h, out colour, out mark)) return h;
        coarse.At(p, out h, out colour, out mark);
        return h;
    }
}
