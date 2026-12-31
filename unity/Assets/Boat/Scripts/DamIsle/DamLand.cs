using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The ground of the dam's island (701), a height a metre: a ring of hills round a basin, one narrow gap in it to the south, the rock in tilted beds; then the ways, the pool, the stream and the drowned street laid into it. `Bare` is the rock before anybody came.
public sealed class DamLand
{
    public const int Half = 448, Wide = 2 * Half + 1;
    public readonly float[] high = new float[Wide * Wide];
    public readonly List<DamWay> ways = new();
    public readonly DamWay stream;

    public DamLand()
    {
        stream = new DamWay("stream", 3.4f, 0.55f, new Vector3(3f, 4.3f, -143f), new Vector3(2f, 4.1f, -160f), new Vector3(2f, 3.1f, -182f), new Vector3(7f, 1.6f, -210f), new Vector3(6f, -0.2f, -232f), new Vector3(4f, -2.2f, -268f));
        Vector3 West(float s, float y) => new(DamSite.At(s, 0f).x, y, DamSite.At(s, 0f).y);
        ways.Add(new DamWay("beach", 0.85f, 0.9f, new Vector3(-13f, 1.1f, -236f), new Vector3(-14f, 2.6f, -216f), new Vector3(-13f, 4.3f, -190f), new Vector3(-12f, 5.8f, -166f), new Vector3(-9f, 6.5f, -146f), new Vector3(-6f, 6.8f, -134f)));
        ways.Add(new DamWay("lookout", 0.9f, 2.3f, West(-32f, 32f), West(-36f, 32f), West(-39f, 32.4f), new Vector3(-54f, 37f, -109f), new Vector3(-64f, 42f, -88f), new Vector3(-70f, 47f, -62f), new Vector3(-73f, 51f, -36f), new Vector3(-70f, 53.5f, -10f)));
        ways.Add(new DamWay("shore", 1.1f, 1.8f, West(31.5f, 32f), West(35.5f, 32f), West(39f, 32.3f), new Vector3(53f, 33.2f, -106f), new Vector3(62f, 33.4f, -84f), new Vector3(69f, 33.2f, -58f), new Vector3(72f, 33f, -34f), new Vector3(70f, 32.2f, -17f)));
        ways.Add(new DamWay("old road", 1.7f, 0.9f, new Vector3(70f, 32.2f, -17f), new Vector3(58f, 29f, -12f), new Vector3(42f, 25.8f, -3f), new Vector3(20f, 24.6f, 4f), new Vector3(-6f, 24.7f, 7f), new Vector3(-24f, 25.0f, 5f), new Vector3(-50f, 25.8f, 1f)));
        ways.Add(new DamWay("low road", 1.7f, 0.9f, new Vector3(-24f, 25.0f, 5f), new Vector3(-21f, 23.6f, -12f), new Vector3(-13f, 20.6f, -34f), new Vector3(-6f, 16.5f, -62f), new Vector3(-3f, 12.5f, -92f)));
        var bare = new float[Wide * Wide];
        Parallel.For(0, Wide, j =>
        {
            for (int i = 0; i < Wide; i++) bare[j * Wide + i] = Bare(new Vector2(i - Half, j - Half));
        });
        Parallel.For(0, Wide, j =>
        {
            for (int i = 0; i < Wide; i++) high[j * Wide + i] = Laid(new Vector2(i - Half, j - Half), Broken(bare, i, j));
        });
        for (int k = 0; k < 4; k++) Filled();
    }

    public float Height(Vector2 p) => Read(high, p);

    public static float Read(float[] g, Vector2 p)
    {
        float a = Mathf.Clamp(p.x + Half, 0f, Wide - 1.001f), b = Mathf.Clamp(p.y + Half, 0f, Wide - 1.001f);
        int i = (int)a, j = (int)b, c = j * Wide + i;
        a -= i;
        b -= j;
        return (g[c] * (1f - a) + g[c + 1] * a) * (1f - b) + (g[c + Wide] * (1f - a) + g[c + Wide + 1] * a) * b;
    }

    public Vector3 Up(Vector2 p) => new Vector3(Height(p - new Vector2(1f, 0f)) - Height(p + new Vector2(1f, 0f)), 2f, Height(p - new Vector2(0f, 1f)) - Height(p + new Vector2(0f, 1f))).normalized;

    static float Soft(float a, float b, float k)
    {
        float h = Mathf.Clamp01(0.5f + 0.5f * (b - a) / k);
        return Mathf.Lerp(b, a, h) - k * h * (1f - h);
    }

    static float Step(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public static float Lake(Vector2 p)
    {
        var d = p - DamSite.Basin;
        float wobble = 0.30f * (DamNoise.Heaped(p, 70f, 3) - 0.5f) + 0.08f * (DamNoise.Of(p.x / 11f, p.y / 9f, 4) - 0.5f);
        return Mathf.Sqrt(d.x * d.x / (64f * 64f) + d.y * d.y / (76f * 76f)) + wobble;
    }

    static float Middle(float z) => 7f * Mathf.Sin((z + 118f) / 40f) * Step(-125f, -160f, z);

    static float Gap(float z) => z > -112f ? 14f + (z + 112f) * 0.95f : 14f + 30f * Step(-160f, -240f, z) + 1.5f * Mathf.Sin(z / 7f);

    static float Bed(float z) => z > -118f ? 8f + 15f * Step(-112f, -52f, z) : Mathf.Lerp(6.4f, 1.6f, Step(-140f, -236f, z)) - 0.09f * Mathf.Max(0f, -236f - z);

    static float Beds(Vector2 p, float h, float much)
    {
        if (much <= 0f) return h;
        const float Thick = 6.4f;
        float lean = 0.21f * p.x + 0.13f * p.y + 7f * DamNoise.Heaped(p, 60f, 8), s = (h + lean) / Thick, f = s - Mathf.Floor(s), own = 0.30f + 0.35f * Seeded.Grain(DamSite.Seed, Mathf.FloorToInt(s), 5);
        float to = f < own ? 0.42f * f / own : 0.42f + 0.58f * Step(own, 1f, f);
        float broken = DamNoise.Heaped(p, 13f, 9);
        return h + Thick * (to - f) * much * Mathf.Clamp01(broken * 2.4f - 0.35f);
    }

    public static float Inland(Vector2 p)
    {
        var from = p - new Vector2(0f, -5f);
        float round = Mathf.Atan2(from.x, from.y), turn = DamNoise.Of(3f + 2.2f * Mathf.Cos(round), 3f + 2.2f * Mathf.Sin(round), 1), turn2 = DamNoise.Of(9f + 5f * Mathf.Cos(round), 9f + 5f * Mathf.Sin(round), 2);
        return 236f + 46f * turn + 16f * turn2 + 10f * (DamNoise.Heaped(p, 34f, 5) - 0.5f) - from.magnitude;
    }

    public static float Bare(Vector2 p)
    {
        var from = p - new Vector2(0f, -5f);
        float round = Mathf.Atan2(from.x, from.y), turn2 = DamNoise.Of(9f + 5f * Mathf.Cos(round), 9f + 5f * Mathf.Sin(round), 2), inland = Inland(p), b = Lake(p), off = (b - 1f) * 80f;
        float cliff = 5f + 25f * DamNoise.Of(20f + 3f * Mathf.Cos(round), 20f + 3f * Mathf.Sin(round), 6), outer = inland < 0f ? Mathf.Max(-22f, inland * 0.24f) : cliff * Step(0f, 9f, inland) + inland * 0.92f;
        float west = Step(-10f, -60f, p.x), slope = Mathf.Lerp(0.72f, 1.9f, west), inner = off < 0f ? 30f - 5.2f * Step(0f, -16f, off) - 13f * Step(-14f, -70f, off) : 30f + 3.4f * Step(0f, 7f, off) + Mathf.Max(0f, off - 5f) * slope;
        float cap = 70f + 58f * turn2 + 22f * (DamNoise.Heaped(p, 90f, 7) - 0.5f), h = Soft(Soft(inner, outer, 14f), cap, 20f);
        float aside = p.x - Middle(p.y), across = Mathf.Abs(aside > 0f ? Mathf.Max(0f, aside - 11f * Step(-130f, -166f, p.y)) : aside), rough = 5.5f * (DamNoise.Heaped(p, 26f, 10) - 0.5f), wall = across - Gap(p.y) + rough * Step(0f, 14f, across - 8f), v = Bed(p.y) + (wall < 0f ? 0f : wall * 1.75f - 0.0062f * wall * wall);
        v += 90f * Step(-78f, -34f, p.y);
        if (wall > 100f) v = 999f;
        h = Soft(h, v, 3f);
        float hills = Step(6f, 22f, h) * Step(1.00f, 1.10f, b);
        h += hills * 9f * (DamNoise.Heaped(p, 30f, 12) - 0.5f);
        if (inland > -30f) h = Beds(p, h, hills * (p.y < -90f && across < 90f ? 1f : 0.75f));
        return h + 0.5f * (DamNoise.Of(p.x / 3.7f, p.y / 3.7f, 13) - 0.5f) * Step(1f, 4f, h);
    }

    void Filled()
    {
        var was = (float[])high.Clone();
        Parallel.For(4, Wide - 4, j =>
        {
            for (int i = 4; i < Wide - 4; i++)
                for (int r = 1; r <= 3 && was[j * Wide + i] > 3f; r++) high[j * Wide + i] = Mathf.Max(high[j * Wide + i], Lowest(was, i, j, r) - 0.55f * r);
        });
    }

    static float Lowest(float[] h, int i, int j, int r)
    {
        int c = j * Wide + i;
        float low = Mathf.Min(Mathf.Min(h[c - r], h[c + r]), Mathf.Min(h[c - r * Wide], h[c + r * Wide]));
        for (int k = -r; k <= r && r > 1; k++) low = Mathf.Min(low, Mathf.Min(Mathf.Min(h[(j - r) * Wide + i + k], h[(j + r) * Wide + i + k]), Mathf.Min(h[(j + k) * Wide + i - r], h[(j + k) * Wide + i + r])));
        return low;
    }

    static float Broken(float[] bare, int i, int j)
    {
        float h = bare[j * Wide + i];
        if (i < 2 || j < 2 || i > Wide - 3 || j > Wide - 3 || h < -3f) return h;
        float dx = (bare[j * Wide + i + 2] - bare[j * Wide + i - 2]) * 0.25f, dy = (bare[(j + 2) * Wide + i] - bare[(j - 2) * Wide + i]) * 0.25f, steep = Mathf.Sqrt(dx * dx + dy * dy), much = Step(0.62f, 1.25f, steep) * Step(1f, 5f, h);
        if (much <= 0f) return h;
        var p = new Vector2(i - Half, j - Half);
        float along = (p.x * dy - p.y * dx) / Mathf.Max(steep, 0.1f) * 0.12f + p.x * 0.62f + p.y * 0.70f, up = h + 0.20f * p.x + 0.11f * p.y;
        float big = Mass(along / 13f + 0.45f * up / 13f, up / 9f, 41), small = Mass(along / 5.2f - 0.38f * up / 5.2f, up / 3.9f, 43);
        return h + much * Mathf.Min(steep, 1.9f) * (3.1f * (big - 0.5f) + 1.15f * (small - 0.5f));
    }

    static float Mass(float u, float v, int salt)
    {
        u += 0.7f * (DamNoise.Of(u * 0.7f, v * 0.7f, salt) - 0.5f);
        v += 0.6f * (DamNoise.Of(u * 0.9f + 5f, v * 0.9f, salt + 1) - 0.5f);
        int i = Mathf.FloorToInt(u), j = Mathf.FloorToInt(v);
        float one = 9f, two = 9f, own = 0f, other = 0f;
        for (int y = -1; y <= 1; y++)
            for (int x = -1; x <= 1; x++)
            {
                int a = i + x, b = j + y, seed = DamSite.Seed + salt;
                float du = a + 0.5f + 0.85f * (Seeded.Grain(seed, a, b) - 0.5f) - u, dv = b + 0.5f + 0.85f * (Seeded.Grain(seed + 7, a, b) - 0.5f) - v, far = du * du + dv * dv, height = Seeded.Grain(seed + 13, a, b) + 0.5f * (du * (Seeded.Grain(seed + 17, a, b) - 0.5f) + dv * (Seeded.Grain(seed + 19, a, b) - 0.5f));
                if (far < one) (two, other, one, own) = (one, own, far, height);
                else if (far < two) (two, other) = (far, height);
            }
        return Mathf.Lerp((own + other) * 0.5f, own, Mathf.Clamp01((Mathf.Sqrt(two) - Mathf.Sqrt(one)) * 5f));
    }

    float Laid(Vector2 p, float h)
    {
        var v = p - DamSite.Street;
        float there = Step(1.25f, 0.75f, Mathf.Sqrt(v.x * v.x / (27f * 27f) + v.y * v.y / (22f * 22f)));
        h = Mathf.Lerp(h, 25.3f - 0.03f * v.x + 0.02f * v.y, there);
        var (s, off) = DamSite.On(p);
        if (Mathf.Abs(s) < 60f && off > DamSite.Face(6f) - 5f && off < 7f && Mathf.Abs(s) > 27f) h = Mathf.Clamp(h, DamSite.CrestHigh - 0.25f - 2.2f * Mathf.Max(0f, Mathf.Max(off - 2.6f, -off - 2.6f)), 999f);
        foreach (var w in ways)
        {
            if (p.x < -110f || p.x > 110f || p.y < -262f || p.y > 40f) break;
            float far = w.From(p, out float y);
            if (far > 60f) continue;
            float beside = Mathf.Max(0f, far - w.half);
            h = Mathf.Clamp(h, y - w.bank * beside - 0.12f * beside * beside, y + Mathf.Max(w.bank, 1.3f) * beside + 0.1f * beside * beside);
        }
        if (p.y < -110f && p.y > -290f && Mathf.Abs(p.x) < 60f)
        {
            h = Mathf.Max(Mathf.Min(h, Spill(p)), Bank(p));
            var o = p - DamSite.Pool;
            float pool = Mathf.Sqrt(o.x * o.x / 144f + o.y * o.y / 100f);
            h = Mathf.Min(h, 2.6f + 3.9f * pool * pool);
            float far = stream.From(p, out float bed), bank = Mathf.Max(0f, far - stream.half);
            h = Mathf.Min(h, bed + bank * stream.bank + 0.08f * bank * bank + 0.25f * (DamNoise.Of(p.x / 1.7f, p.y / 1.7f, 21) - 0.5f));
        }
        return h;
    }

    static float Bank(Vector2 p)
    {
        Vector2 way = DamSpill.Goes, d = p - DamSpill.From;
        float along = Vector2.Dot(d, way), beside = d.y * way.x - d.x * way.y - DamSite.SpillHalf;
        if (along < 3f || along > DamSpill.Long - 1f || beside < 0.4f || beside > 9f) return -99f;
        return DamSpill.High(along + 1.6f) + 1.5f - Mathf.Max(0f, beside - 1.6f) * 2.1f;
    }

    static float Spill(Vector2 p)
    {
        Vector2 a = DamSpill.From, way = DamSpill.Goes, d = p - a;
        float along = Vector2.Dot(d, way), beside = Mathf.Abs(d.x * way.y - d.y * way.x) - DamSite.SpillHalf - 1.1f;
        if (along < -9f || along > DamSpill.Long + 6f || beside > 40f) return 999f;
        return DamSpill.High(along) - 1.3f + Mathf.Max(0f, beside) * 2.6f + Mathf.Max(0f, beside) * Mathf.Max(0f, beside) * 0.1f;
    }
}
