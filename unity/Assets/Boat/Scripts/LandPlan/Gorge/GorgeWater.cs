// The worn gorge's water as shapes (#203): the falls leaving the lip on a thrown thing's arc into the pool, the water in the pools and between them lying on the bed as the rock is, deeper where it is deep, white where it drops, and the spray at the foot; drawn by Boat/Gorge Falls, Boat/Gorge Water and the falls' own Boat/Falls Mist.
using System.Collections.Generic;
using UnityEngine;

public sealed class GorgeWater
{
    public const int SheetRows = 44, SheetAcross = 12, Layers = 2;
    public const float LipWide = 2.2f, FootWide = 7.4f, Across = 0.7f, Leaps = 7.2f, Fastest = 15f, Bank = 0.55f, Widest = 5f, Parts = 0.28f;

    public readonly FallsShape.Piece sheet = new(), stream = new(), mist = new();
    public readonly Vector3 lip, foot;
    public readonly float seconds;

    public GorgeWater(GorgeRock rock)
    {
        var line = rock.line;
        var start = line.steps[0];
        lip = new Vector3(start.at.x, line.lipHigh, start.at.y);
        float level = line.steps[8].water;
        float drop = line.lipHigh - level;
        while (Fallen(seconds) < drop) seconds += 0.01f;
        foot = lip + new Vector3(start.down.x, 0f, start.down.y) * Leaps;
        foot.y = level;
        Sheet(line);
        Running(rock);
        Mist(line);
    }

    static float Fallen(float time)
    {
        float t = FallsShape.Gravity * time / Fastest;
        return Fastest * Fastest / FallsShape.Gravity * Mathf.Log((Mathf.Exp(t) + Mathf.Exp(-t)) * 0.5f);
    }

    void Sheet(GorgeLine line)
    {
        var down = line.steps[0].down;
        var across = line.Across(0);
        for (int layer = 0; layer < Layers; layer++)
        {
            int first = sheet.at.Count;
            float along = 0f;
            Vector3 was = lip;
            for (int r = 0; r <= SheetRows; r++)
            {
                float t = (float)r / SheetRows, time = seconds * t, far = 1f - Mathf.Exp(-time / 1.6f);
                var p = lip + new Vector3(down.x, 0f, down.y) * ((Leaps - 0.7f * layer) * far / (1f - Mathf.Exp(-seconds / 1.6f)) - 0.1f * layer) + Vector3.down * Fallen(time);
                along += (p - was).magnitude;
                was = p;
                float fallen = (lip.y - p.y) / (lip.y - foot.y), wide = Mathf.Lerp(LipWide, FootWide - 0.7f * layer, Mathf.Sqrt(fallen));
                for (int c = 0; c <= SheetAcross; c++)
                {
                    float a = (float)c / SheetAcross - 0.5f, bow = (0.25f - a * a) * (layer == 0 ? 2.2f : 0.8f) * fallen;
                    sheet.at.Add(p + new Vector3(across.x, 0f, across.y) * (a * wide) + new Vector3(down.x, 0f, down.y) * bow);
                    sheet.uv.Add(new Vector2(a * wide, along));
                    sheet.more.Add(new Vector4(fallen, a * 2f, time, layer));
                    sheet.tint.Add(Color.white);
                }
            }
            for (int r = 0; r < SheetRows; r++)
                for (int c = 0; c < SheetAcross; c++)
                {
                    int a = first + r * (SheetAcross + 1) + c, b = a + 1, d = a + SheetAcross + 1, e = d + 1;
                    sheet.tris.AddRange(new[] { a, d, b, b, d, e });
                }
        }
    }

    void Running(GorgeRock rock)
    {
        var line = rock.line;
        int rows = Mathf.CeilToInt((line.Length - 2f + 11f) / Across), cols = Mathf.CeilToInt(26f / Across);
        var placed = new int[(rows + 1) * (cols + 1)];
        var deeps = new float[cols + 1];
        for (int r = 0; r <= rows; r++)
        {
            float s = -11f + r * Across;
            bool above = s < 0.4f;
            for (int c = 0; c <= cols; c++)
            {
                float n = -13f + c * Across;
                placed[r * (cols + 1) + c] = -1;
                deeps[c] = float.MinValue;
                if (above && Mathf.Abs(n) > 3.2f || s < 0.4f && s > -0.3f) continue;
                var at = Flat(line, s, n);
                float level = above ? line.lipHigh + Mathf.Max(0f, -s) * 0.12f : line.Water(s);
                deeps[c] = level - (above ? rock.solid.Ground(at.x, at.z) : Bed(rock, at, level));
            }
            var here = line.steps[Mathf.Clamp((int)s, 0, line.Length - 1)];
            bool pool = s < GorgeLine.PoolAt + GorgeLine.PoolRound + 2f;
            int first = Mathf.Clamp(Mathf.RoundToInt((13f + (pool ? 0f : here.channel)) / Across), 0, cols);
            for (int c = 0; c <= cols; c++)
            {
                float n = -13f + c * Across;
                if (deeps[c] < -Bank || !pool && Mathf.Abs(n - here.channel) > here.half + Widest || !Reached(deeps, first, c)) continue;
                float level = above ? line.lipHigh + Mathf.Max(0f, -s) * 0.12f : line.Water(s);
                var at = Flat(line, s, n);
                float drop = above ? 0.25f : Mathf.Clamp01((line.Water(s - 1f) - line.Water(s + 1f)) * 1.5f - 0.16f);
                float ds = s - GorgeLine.PoolAt, still = Mathf.Max(Mathf.Clamp01(1.4f - Mathf.Sqrt(ds * ds + n * n) / 11f), GorgeLine.Hump(s, line.LowerFrom - 3f, line.LowerTo + 3f));
                placed[r * (cols + 1) + c] = stream.at.Count;
                stream.at.Add(new Vector3(at.x, level - 0.015f, at.z));
                stream.uv.Add(new Vector2(n, s));
                stream.more.Add(new Vector4(drop, deeps[c], still, above ? 0f : Broken(rock.boulders, new Vector3(at.x, level, at.z), line.steps[Mathf.Clamp((int)s, 0, line.Length - 1)].down)));
                stream.tint.Add(new Color(1f, 1f, 1f, 1f));
            }
        }
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                int a = placed[r * (cols + 1) + c], b = placed[r * (cols + 1) + c + 1], d = placed[(r + 1) * (cols + 1) + c], e = placed[(r + 1) * (cols + 1) + c + 1];
                if (a < 0 || b < 0 || d < 0 || e < 0) continue;
                stream.tris.AddRange(new[] { a, d, b, b, d, e });
            }
    }

    static float Broken(GorgeStones stones, Vector3 at, Vector2 down)
    {
        float most = 0f;
        foreach (var stone in stones.all)
        {
            var off = new Vector2(at.x - stone.at.x, at.z - stone.at.z);
            float size = stone.size.x;
            if (stone.cairn || size < Parts || off.sqrMagnitude > 25f || stone.at.y + stone.size.y < at.y || stone.at.y - stone.size.y > at.y) continue;
            float along = Vector2.Dot(off, down), aside = Mathf.Abs(off.x * down.y - off.y * down.x), wake = along > 0f ? along / (size * 4.5f) : -along / (size * 1.5f);
            most = Mathf.Max(most, 1f - Mathf.Sqrt(wake * wake + aside * aside / (size * size * 1.9f)));
        }
        return Mathf.Clamp01(most);
    }

    static bool Reached(float[] deeps, int from, int c)
    {
        int way = c > from ? 1 : -1;
        bool left = false;
        for (int k = from; k != c; k += way)
        {
            left |= deeps[k] > 0f;
            if (left && deeps[k] < -Bank) return false;
        }
        return true;
    }

    static Vector3 Flat(GorgeLine line, float s, float n)
    {
        if (s >= 0f) return line.Place(s, n, 0f);
        var first = line.steps[0];
        var side = line.Across(0);
        var at = first.at + first.down * s + side * n;
        return new Vector3(at.x, 0f, at.y);
    }

    static float Bed(GorgeRock rock, Vector3 at, float level)
    {
        float y = level + 0.6f;
        for (; y > level - 5.5f; y -= 0.1f)
            if (rock.solid.Rock(new Vector3(at.x, y, at.z)) > 0f) return y;
        return y;
    }

    void Mist(GorgeLine line)
    {
        int seed = line.given.seed;
        float U(int k, int what) => GorgeNoise.Hash(k, what, 5, seed + 120);
        var down = new Vector3(line.steps[0].down.x, 0f, line.steps[0].down.y);
        var across = new Vector3(line.Across(0).x, 0f, line.Across(0).y);
        for (int k = 0; k < 16; k++)
        {
            var at = Vector3.Lerp(foot, lip, 0.55f + 0.3f * U(k, 21)) + down * (4f + 26f * U(k, 22)) + across * (8f * (U(k, 23) - 0.5f));
            Puff(at, U(k, 24), 7f + 5f * U(k, 25), 16f + 9f * U(k, 26), 22f + 12f * U(k, 27), 0.05f + 0.035f * U(k, 28));
        }
        for (int k = 0; k < 190; k++)
        {
            bool spray = k < 70, veil = !spray && k < 100;
            float r = (spray ? 3.6f : 9f) * Mathf.Sqrt(U(k, 1)), turn = U(k, 2) * 6.2831853f;
            var at = foot + across * (Mathf.Cos(turn) * r) + down * (Mathf.Sin(turn) * r + (spray ? 0f : veil ? 0f : 5f * U(k, 3)));
            float size = spray ? 1.1f + 1.7f * U(k, 4) : 3.2f + 3.5f * U(k, 4), life = spray ? 2f + 1.4f * U(k, 5) : 8f + 7f * U(k, 5), rise = spray ? 2.5f + 4.5f * U(k, 6) : 6f + 14f * U(k, 6), alpha = spray ? 0.16f + 0.16f * U(k, 7) : 0.035f + 0.05f * U(k, 7);
            if (veil) at = Vector3.Lerp(foot, lip, 0.15f + 0.7f * U(k, 8)) + across * ((U(k, 1) - 0.5f) * 6f);
            at.y += spray ? 0.3f : 0.6f;
            Puff(at, U(k, 9), size, life, rise, alpha);
        }
    }

    void Puff(Vector3 at, float phase, float size, float life, float rise, float alpha)
    {
        int first = mist.at.Count;
        for (int c = 0; c < 4; c++)
        {
            mist.at.Add(at);
            mist.uv.Add(new Vector2(c == 0 || c == 3 ? -1f : 1f, c < 2 ? -1f : 1f));
            mist.more.Add(new Vector4(phase, size, life, rise));
            mist.tint.Add(new Color(1f, 1f, 1f, alpha));
        }
        mist.tris.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
    }
}
