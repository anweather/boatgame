// What lies in a brook (#1819): stones across the lip of each small fall with a gap the water takes, stones it goes round, cobbles along its edge, a heap where it goes under and where it comes out again; and where a path crosses, flat stones to step on, or a plank where one would do. Laid by place and seed.
using System.Collections.Generic;
using UnityEngine;

public sealed class BrookThings
{
    public const float PlankFrom = 0.45f, CrossedShortest = 0.75f, TallestOnRock = 0.45f;

    public struct Plank
    {
        public Vector3 at;
        public Vector2 along;
        public float length, wide, level;
        public int salt;
    }

    public readonly List<RiverLies> stones = new();
    public readonly List<Plank> planks = new();
    readonly BrookLand land;

    public BrookThings(BrookLand land)
    {
        this.land = land;
        for (int b = 0; b < land.brooks.Count; b++)
        {
            Lips(b);
            Edges(b);
            Crossings(b);
            if (land.brooks[b].fromUnder) Heap(b, 0, -1f);
            if (land.brooks[b].goesUnder) Heap(b, land.brooks[b].steps.Length - 1, 1f);
        }
    }

    float U(int a, int b, int what) => RiverNoise.Hash(land.seed + 60 + what, a, b);

    static Vector2 Left(in BrookStep s) => new(-s.way.y, s.way.x);

    void Put(Vector2 p, float size, int salt, float sunk, float flat = 0.62f)
    {
        var here = land.At(p);
        if (land.DownTheFace(p, here)) return;
        float a = U(salt, 1, 1), b = U(salt, 2, 1);
        var wide = new Vector3(size * (1f + 0.4f * a), size * flat * (0.8f + 0.4f * b), size * (0.8f + 0.3f * b));
        float level = here.near ? here.level : here.ground - 0.3f;
        stones.Add(new RiverLies { at = new Vector3(p.x, here.ground + (here.beyond < 0.4f ? BrookLand.Under : 0f) + wide.y * (0.5f - sunk), p.y), size = wide, turn = U(salt, 4, 1), tip = (U(salt, 5, 1) - 0.5f) * 0.5f, level = level, salt = salt });
    }

    void Lips(int b)
    {
        var steps = land.brooks[b].steps;
        for (int k = 1; k < steps.Length - 1; k++)
        {
            var s = steps[k];
            if (s.drop < 0.08f || s.crossed) continue;
            int own = b * 1000003 + k * 17;
            float size = Mathf.Clamp(0.24f + 0.6f * s.drop, 0.26f, 0.55f), reach = s.half + 0.3f + 0.25f * U(own, 1, 6);
            for (float aside = -reach; aside < reach;)
            {
                int salt = own + Mathf.RoundToInt(aside * 40f) + 60;
                float one = size * Mathf.Lerp(0.6f, 1.3f, U(salt, 0, 7)), middle = aside + one * 0.45f;
                if (Mathf.Abs(middle - s.tongueAt) > s.tongueHalf * 0.85f + one * 0.35f || one < 0.3f && U(salt, 1, 8) < 0.35f) Dam(s, middle, 0.1f + (U(salt, 0, 8) - 0.5f) * 0.16f, one, salt);
                aside += one * 0.72f;
            }
        }
    }

    void Dam(in BrookStep s, float aside, float ahead, float size, int salt)
    {
        var p = s.at + Left(s) * aside + s.way * ahead;
        float a = U(salt, 1, 1), b = U(salt, 2, 1), high = (land.OnRock(s.at) ? Mathf.Min(s.drop, TallestOnRock) : s.drop) + 0.2f + 0.12f * a;
        stones.Add(new RiverLies { at = new Vector3(p.x, s.level + 0.05f + 0.09f * b - high * 0.42f, p.y), size = new Vector3(size * (1.05f + 0.4f * a), high, size * (0.95f + 0.4f * b)), turn = U(salt, 4, 1), tip = (U(salt, 5, 1) - 0.5f) * 0.4f, level = s.level - s.drop, salt = salt });
    }

    void Edges(int b)
    {
        var steps = land.brooks[b].steps;
        for (int k = 2; k < steps.Length - 2; k += 2)
        {
            var s = steps[k];
            if (s.crossed || s.sand > 0.5f) continue;
            float along = k * Brook.Every, clump = 0.5f + 0.5f * RiverNoise.Along(land.seed + 31 + b, along / 2.7f);
            for (int side = -1; side <= 1; side += 2)
            {
                int salt = b * 1000003 + 400000 + k * 5 + side;
                if (U(salt, 0, 10) > 0.18f + 0.5f * clump) continue;
                float u = U(salt, 1, 10), size = Mathf.Lerp(0.1f, 0.5f, u * u * u) + 0.05f;
                Put(s.at + Left(s) * (side * (s.half + (U(salt, 2, 10) - 0.35f) * 0.35f)), size, salt, 0.34f);
            }
            int middleSalt = b * 1000003 + 700000 + k;
            if (s.half > 0.36f && U(middleSalt, 0, 11) < 0.09f + 0.12f * clump) Put(s.at + Left(s) * ((U(middleSalt, 1, 11) - 0.5f) * s.half), Mathf.Lerp(0.2f, 0.52f, U(middleSalt, 2, 11)) * Mathf.Clamp(s.half * 1.7f, 0.7f, 1.2f), middleSalt, 0.2f, 0.75f);
            if (U(middleSalt, 3, 11) < 0.022f) Put(s.at + Left(s) * ((U(middleSalt, 4, 11) < 0.5f ? -1f : 1f) * (s.half + 0.35f)), Mathf.Lerp(0.6f, 1.15f, U(middleSalt, 5, 11)), middleSalt + 1, 0.38f);
        }
    }

    void Heap(int b, int k, float ahead)
    {
        var s = land.brooks[b].steps[k];
        for (int n = 0; n < 11; n++)
        {
            int salt = b * 1000003 + 900000 + k * 13 + n;
            float u = U(salt, 0, 12), out_ = -0.25f + 1.1f * U(salt, 1, 12);
            Put(s.at + s.way * (ahead * out_) + Left(s) * ((U(salt, 2, 12) - 0.5f) * 1.7f), Mathf.Lerp(0.28f, 0.85f, u * u), salt, 0.3f);
        }
    }

    void Crossings(int b)
    {
        var steps = land.brooks[b].steps;
        for (int from = 0; from < steps.Length; from++)
        {
            if (!steps[from].crossed) continue;
            int to = from;
            while (to + 1 < steps.Length && steps[to + 1].crossed) to++;
            if ((to - from) * Brook.Every >= CrossedShortest) Cross(b, (from + to) / 2);
            from = to;
        }
    }

    void Cross(int b, int k)
    {
        var s = land.brooks[b].steps[k];
        int salt = b * 1000003 + 800000 + k * 11;
        if (s.half < PlankFrom)
        {
            float length = 2f * s.half + 1.3f;
            Vector2 a = s.at - Left(s) * (length * 0.45f), c = s.at + Left(s) * (length * 0.45f);
            float high = Mathf.Max(Mathf.Max(land.At(a).ground, land.At(c).ground) + 0.03f, s.level + 0.16f);
            for (int n = 0; n < 2; n++) planks.Add(new Plank { at = new Vector3(s.at.x, high, s.at.y) + new Vector3(s.way.x, 0f, s.way.y) * ((n - 0.5f) * 0.31f), along = (Left(s) + s.way * ((U(salt, n, 14) - 0.5f) * 0.08f)).normalized, length = length * Mathf.Lerp(0.92f, 1.08f, U(salt, n, 13)), wide = 0.27f, level = s.level, salt = salt + n });
            return;
        }
        int many = Mathf.CeilToInt((2f * s.half + 0.3f) / 0.55f);
        for (int n = 0; n < many; n++)
        {
            var p = s.at + Left(s) * Mathf.Lerp(-s.half, s.half, many < 2 ? 0.5f : n / (many - 1f)) + s.way * ((U(salt, n, 15) - 0.5f) * 0.3f);
            float size = Mathf.Lerp(0.38f, 0.5f, U(salt, n, 16));
            stones.Add(new RiverLies { at = new Vector3(p.x, s.level + 0.09f - size * 0.24f, p.y), size = new Vector3(size * 1.15f, size * 0.6f, size), turn = U(salt, n, 17), level = s.level, salt = salt + n, stepping = true });
        }
    }
}
