using System.Collections.Generic;
using UnityEngine;

// The numbers of the tilted island (brief 441, TiltIsle): the meadow's long climb with its fold and the low steps where a bed crops out, the swinging edge with its headlands, how the walls lean and where they are eaten in under the turf, the sea's bed and the skirts at the sides, the stack that parted and the blocks that fell.
public sealed partial class TiltIsle
{
    public static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static float Bump(float x) => Mathf.Exp(-x * x);

    static float Both(float a, float b, float over)
    {
        float t = Mathf.Max(over - Mathf.Abs(a - b), 0f) / over;
        return Mathf.Min(a, b) - t * t * over * 0.25f;
    }

    public float LevelAt(float x, float y) => y + Dip * x;

    public float ShoreAt(float z)
    {
        float t = Mathf.Abs(z) / wide;
        return shore + 50f - 0.24f * longWay * t * t * Mathf.Sqrt(t) + 105f * Lumps(3f, 2f, z / 260f, 1) + 34f * Lumps(5f, 2f, z / 85f, 2) + 8f * Lumps(7f, 2f, z / 23f, 26);
    }

    public float West(float z)
    {
        float x = -0.5f * longWay + skew * z + 95f * Lumps(1f, 1f, z / 430f, 3) + 42f * Lumps(2f, 1f, z / 135f, 4) + 15f * Lumps(3f, 1f, z / 47f, 5) + 5f * Lumps(4f, 1f, z / 17f, 6);
        foreach (var h in headlands)
        {
            float t = (z - h.at) / h.wide;
            x -= h.far / (1f + t * t * t * t);
        }
        return x;
    }

    float Side(float x, float hand)
    {
        float t = Mathf.Clamp01((shore - x) / longWay);
        return wide * (0.74f + 0.26f * Smooth(0f, 0.55f, t)) + 85f * Lumps(x / 280f, 3f, 7f * hand, 7) + 34f * Lumps(x / 90f, 3f, 7f * hand, 8) + 11f * Lumps(x / 31f, 3f, 7f * hand, 9);
    }

    public float Off(Vector2 p)
    {
        float west = (p.x - West(p.y)) * 0.8f, hand = p.y - 0f > 0f ? 1f : -1f, side = (Side(p.x, hand) - Mathf.Abs(p.y)) * 0.85f;
        return Both(west, side, 90f);
    }

    public float TopAt(Vector2 p) => Meadow(p) - CrackDeep * CrackAt(p);

    float Meadow(Vector2 p)
    {
        float past = ShoreAt(p.y) - p.x;
        if (past < 0f) return Mathf.Max(0.075f * past - 0.0004f * past * past, -Deep - 4f);
        float t = past / longWay, over = (p.y - crest) / wide;
        float h = high * (0.6f * t + 0.4f * t * t) * (1f - 0.17f * Mathf.Min(over * over, 2.2f)) + 1.5f * Mathf.Clamp01(past / 20f);
        float grown = Mathf.Clamp01(past / 260f);
        h += grown * (11f * t * Lumps(1f, 4f, p.y / 210f, 10) + 5.5f * Lumps(p.x / 190f, 0f, p.y / 190f, 11) + 1.2f * Lumps(p.x / 48f, 0f, p.y / 48f, 12));
        float bed = LevelAt(p.x, h) / 8f + 0.5f * Lumps(p.x / 150f, 0f, p.y / 150f, 13), whole = Mathf.Floor(bed), up = bed - whole;
        float crops = Mathf.Clamp01(1.7f * Lumps(p.x / 170f, 5f, p.y / 120f, 14) - 0.15f) * grown * (1f - Smooth(0.8f, 0.92f, t));
        h += 0.55f * crops * 8f * (whole + Smooth(0.5f, 0.82f, up) - bed);
        var (off, s) = stream.Near(p);
        float far = off / 58f;
        if (far < 3f) h = Mathf.Max(h - Folded(s) * (0.75f * Bump(far) + 0.25f * Bump(off / 15f)), Mathf.Min(h, 1.2f + 0.02f * past));
        return h;
    }

    float Folded(float s) => 17f * Smooth(0f, 380f, s) * (1f - 0.88f * Smooth(stream.Length - 330f, stream.Length - 20f, s));

    public float UnderminedAt(float z)
    {
        float most = 0f;
        if (undercuts == null) return 0f;
        foreach (var o in undercuts) most = Mathf.Max(most, 1f - Smooth(0.55f, 1f, Mathf.Abs(z - o.at) / o.half));
        return most;
    }

    public float CrackAt(Vector2 p)
    {
        if (p.x > -0.2f * longWay) return 0f;
        float under = UnderminedAt(p.y);
        if (under <= 0.02f) return 0f;
        float off = Off(p) / 0.8f, at = CrackBehind * under + 0.5f * Lumps(2f, 6f, p.y / 3.1f, 15) + 0.2f * Lumps(2f, 6f, p.y / 0.9f, 16);
        return under * Mathf.Clamp01(1.5f - 1.5f * Mathf.Abs(off - at) / CrackWide);
    }

    public bool BeforeTheCrack(Vector2 p) => p.x < -0.2f * longWay && UnderminedAt(p.y) > 0.5f && Off(p) / 0.8f < CrackBehind * UnderminedAt(p.y) + 0.5f * Lumps(2f, 6f, p.y / 3.1f, 15) && Off(p) > -1.5f;

    float SoftBand(float x, float y)
    {
        static float Lies(float level, float least, float most, int salt, int seed)
        {
            float whole = Mathf.Floor(level), part = level - whole, own = Mathf.Lerp(least, most, StoneLayers.Low(StoneLayers.Hash((int)whole, seed & 0xfff, salt)));
            return Smooth(0f, 0.05f, part) * (1f - Smooth(own, own + 0.05f, part)) * (own > 0.04f ? 1f : 0f);
        }
        float level = LevelAt(x, y) + 9f;
        return Mathf.Max(Lies(level / 47f, 0.1f, 0.46f, 611, seed), 0.6f * Lies(level / 15.5f, -0.1f, 0.3f, 612, seed));
    }

    float Wall(Vector2 p, float y, float top)
    {
        float off = Off(p), depth = Mathf.Max(top - y, 0f), main = Smooth(0.05f * longWay, -0.3f * longWay, p.x);
        float leans = Mathf.Lerp(0.42f, 0.085f + 0.08f * Lumps(p.x / 150f, 7f, p.y / 150f, 17), main);
        float spot = Bump((p.y - spotAt) / 42f) * main, under = main * UnderminedAt(p.y);
        leans *= 1f - 0.9f * Mathf.Max(spot, under);
        float back = 4.2f * SoftBand(p.x, y) * Smooth(2f, 14f, depth) + 9f * Mathf.Abs(Lumps(p.x / 46f, y / 210f, p.y / 46f, 18)) * Smooth(3f, 30f, depth) * (1f - 0.7f * spot);
        back += EatenIn * under * Smooth(TurfThick, TurfThick + 1.6f, depth) * (1f - 0.6f * Smooth(16f, 40f, depth));
        back += 2.4f * Bump((y - 1.2f) / 2.2f) * Mathf.Clamp01(top / 30f);
        back += Mathf.Abs(off) < 40f ? 0.45f + 0.9f * Lumps(p.x / 2.3f, y / 5f, p.y / 2.3f, 27) : 0.45f;
        return off + leans * depth - back;
    }

    float BedAt(Vector2 p, float off)
    {
        float main = Smooth(-0.15f * longWay, -0.36f * longWay, p.x), top = Mathf.Max(Meadow(p), 0f);
        float lumps = 2.1f * Lumps(p.x / 13f, 0f, p.y / 13f, 19) + Lumps(p.x / 6f, 0f, p.y / 6f, 20);
        float tall = (1f - main) * Mathf.Min(0.55f * top, 34f + 46f * Lumps(p.x / 120f, 2f, p.y / 120f, 21)) - 24f * main;
        float skirt = tall + 0.68f * Mathf.Min(off + 0.42f * (1f - main) * top * 0.4f, 0f);
        float shelf = Mathf.Lerp(-2.5f, Mathf.Lerp(-8f, -0.9f, HeapAt(p.y)), main) + 0.13f * Mathf.Min(off + Mathf.Lerp(14f, 0.1f * top + 36f, main), 0f) + 0.6f * lumps;
        return Mathf.Max(Mathf.Max(skirt + (skirt > -4f ? lumps : 0f), shelf), -Deep);
    }

    float HeapAt(float z)
    {
        float clear = Smooth(32f, 60f, Mathf.Abs(z - spotAt));
        if (undercuts == null) return 0f;
        foreach (var o in undercuts) clear = Mathf.Min(clear, Smooth(o.half + 6f, o.half + 26f, Mathf.Abs(z - o.at)));
        return clear * Smooth(-0.12f, 0.2f, Lumps(1f, 9f, z / 75f, 24));
    }

    Headland[] HeadlandsAt()
    {
        int many = 2 + (U(11) < 0.6f ? 1 : 0);
        var all = new Headland[many];
        float first = Mathf.Clamp(crest, -0.45f * wide, 0.45f * wide) + (U(12) - 0.5f) * 0.2f * wide;
        for (int k = 0; k < many; k++)
        {
            float at = k == 0 ? first : first + (k == 1 ? 1f : -1f) * Mathf.Lerp(0.42f, 0.6f, U(14 + k)) * wide * (U(13) < 0.5f ? 1f : -1f);
            all[k] = new Headland(Mathf.Clamp(at, -0.78f * wide, 0.78f * wide), Mathf.Lerp(48f, 82f, U(18 + k)), Mathf.Lerp(85f, 140f, U(22 + k)));
        }
        return all;
    }

    Undercut[] UndercutsAt()
    {
        var found = new List<Undercut>();
        for (int k = 0; k < 40 && found.Count < 4; k++)
        {
            float at = (U(30 + k) * 2f - 1f) * 0.72f * wide, half = Mathf.Lerp(15f, 27f, U(80 + k));
            if (Mathf.Abs(at - spotAt) < SpotClear + half || Mathf.Abs(at - headlands[1].at) < 1.2f * headlands[1].wide || found.Exists(o => Mathf.Abs(o.at - at) < 90f)) continue;
            found.Add(new Undercut(at, half));
        }
        return found.ToArray();
    }

    CutIsle.Stack[] StacksAt()
    {
        var h = headlands[1];
        float round = Mathf.Lerp(24f, 31f, U(130)), gap = Mathf.Lerp(30f, 40f, U(131));
        var at = new Vector2(West(h.at) - gap - round, h.at + (U(132) - 0.5f) * 20f);
        var low = new Vector2(at.x - round - Mathf.Lerp(34f, 50f, U(133)), at.y + (U(134) - 0.5f) * 40f);
        return new[] { new CutIsle.Stack(at, round, Mathf.Lerp(0.62f, 0.8f, U(135)) * Meadow(new Vector2(at.x + round, at.y))), new CutIsle.Stack(low, 0.5f * round, Mathf.Lerp(16f, 34f, U(136))) };
    }

    float Standing(Vector3 p)
    {
        float best = -40f;
        foreach (var o in stacks)
        {
            float x = p.x - o.at.x, z = p.z - o.at.y, away = Mathf.Sqrt(x * x + z * z);
            if (away > o.round * 1.6f + 40f) continue;
            float a = Mathf.Max(away, 0.1f), round = o.round * (1f + 0.42f * Lumps(o.at.x + 1.2f * x / a, 1f, o.at.y + 1.2f * z / a, 22)), top = o.top - 0.12f * x + 3f * Lumps(p.x / 11f, 0f, p.z / 11f, 23) - p.y;
            float wall = round - away + 0.055f * Mathf.Clamp(o.top - p.y, 0f, o.top) - Mathf.Min(1f, o.round / 26f) * (3.4f * SoftBand(p.x, p.y) + 3f * Bump((p.y - 2f) / 3f)) + (o.round < 18f ? 0.3f * Mathf.Max(o.top - p.y, 0f) - 5f : 0f);
            if (Mathf.Abs(wall) < 14f && top > -4f) wall -= 0.7f * Set(p, top);
            best = Mathf.Max(best, Mathf.Min(wall, top));
        }
        return best;
    }

    FallenBlock[] BlocksAt()
    {
        var found = new List<FallenBlock>();
        for (int k = 0; k < 420 && found.Count < 130; k++)
        {
            float V(int c) => Seeded.Unit(seed, k, c, 4413);
            float z = (2f * V(0) - 1f) * 0.95f * wide, big = Mathf.Lerp(2.4f, 9.5f, V(1) * V(1));
            if (HeapAt(z) < 0.15f + 0.6f * V(9)) continue;
            float foot = West(z) - Mathf.Lerp(0.05f, 0.11f, V(8)) * high, x = foot - V(2) * V(2) * 46f + 3f;
            var at = new Vector2(x, z);
            if (System.Array.Exists(stacks, o => (o.at - at).magnitude < o.round + 1.2f * big)) continue;
            found.Add(new FallenBlock(new Vector3(x, Mathf.Lerp(-0.5f, 0.3f, V(3)) * big, z), new Vector3(big * Mathf.Lerp(0.6f, 0.95f, V(4)), big * Mathf.Lerp(0.5f, 0.8f, V(5)), big * Mathf.Lerp(0.6f, 1f, V(6))), V(7) * Mathf.PI, 0.9f * (V(10) - 0.5f)));
        }
        return found.ToArray();
    }

    float Fallen(Vector3 p, float off)
    {
        if (p.y > 19f || p.y < -14f || p.x > -0.2f * longWay || off > 10f || blocks == null) return FallenBlock.Off;
        float best = FallenBlock.Off;
        foreach (var o in blocks)
            if (Mathf.Abs(o.at.z - p.z) < o.reach) best = Mathf.Max(best, o.Solid(p));
        return best <= FallenBlock.Off ? best : best + 0.22f * Lumps(p.x / 1.6f, p.y / 1.6f, p.z / 1.6f, 25);
    }

    public float Behind(Vector2 p)
    {
        float side = (Side(p.x, p.y > 0f ? 1f : -1f) - Mathf.Abs(p.y)) * 0.9f;
        if (p.x > 0.1f * longWay) return side;
        float off = lipLine.Near(p).off;
        return Mathf.Min(p.x > lipLine.AcrossAt(p.y) ? off : -off, side);
    }

    public Vector2 Outward(Vector2 p)
    {
        const float e = 5f;
        var way = -new Vector2(Behind(p + Vector2.right * e) - Behind(p - Vector2.right * e), Behind(p + Vector2.up * e) - Behind(p - Vector2.up * e));
        var whole = new Vector2(-1f, skew).normalized;
        return way.sqrMagnitude < 1e-8f ? whole : Vector2.Lerp(way.normalized, whole, Smooth(6f, 60f, Behind(p))).normalized;
    }

    public float LipOver(Vector2 p)
    {
        float behind = Behind(p);
        return Mathf.Max(0f, Meadow(behind > 0f ? p : p + Outward(p) * (behind - 2f)));
    }
}
