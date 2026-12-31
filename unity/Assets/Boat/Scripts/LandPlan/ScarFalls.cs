// What still comes down from a fresh scar (#1661, D2): a few pebbles now and then, more in rain and wind and for a while after a gong, and once in a long while a block, which a crack and a rattle tell of some seconds before. The map says which face, the world's clock says when, so every machine has the same stone in the same place and the same warning before it. Where a stone is at any moment is a plain sum: it drops from the scar, strikes the heap, and rolls out over it to where it lies.
using System.Collections.Generic;
using UnityEngine;

public readonly struct ScarFall
{
    public const float Gravity = 9.81f, MostHops = 3f, KnocksFrom = 2.5f, BodyRound = 0.4f, BodyHigh = 1.7f;

    public readonly FreshScar scar;
    public readonly double at;
    public readonly bool block;
    public readonly float size, drops, rolls;
    public readonly int shape;
    readonly Vector3 from, meets, way;

    public ScarFall(FreshScar scar, double at, bool block, float size, int shape, Vector3 from, Vector3 meets, Vector3 way, float rolls)
    {
        this.scar = scar;
        this.at = at;
        this.block = block;
        this.size = size;
        this.shape = shape;
        this.from = from;
        this.meets = meets;
        this.way = way;
        this.rolls = rolls;
        drops = Mathf.Sqrt(2f * Mathf.Max(0.1f, from.y - meets.y) / Gravity);
    }

    public Vector3 From => from;

    public Vector3 Meets => meets;

    public Vector3 Lies => meets + way * rolls;

    public float RollsFor => 0.7f + 0.22f * rolls;

    public float Lasts => drops + RollsFor;

    public const int Levels = 9;

    public float[] Under(System.Func<float, float, float, float> top)
    {
        var levels = new float[Levels];
        for (int k = 0; k < Levels; k++)
        {
            var p = meets + way * (rolls * k / (Levels - 1f));
            levels[k] = top(p.x, p.z, meets.y + 3f);
        }
        return levels;
    }

    public Vector3 Place(float since, float[] levels)
    {
        if (since <= 0f) return from;
        if (since < drops)
        {
            float t = since / drops;
            return new Vector3(Mathf.Lerp(from.x, meets.x, t), from.y - 0.5f * Gravity * since * since, Mathf.Lerp(from.z, meets.z, t));
        }
        float u = Mathf.Clamp01((since - drops) / RollsFor), gone = 1f - (1f - u) * (1f - u);
        var p = meets + way * (rolls * gone);
        float hop = Mathf.Abs(Mathf.Sin(u * MostHops * Mathf.PI)) * (1f - u) * (1f - u) * Mathf.Min(1.6f, 0.08f * (from.y - meets.y));
        float v = gone * (Levels - 1), low = Mathf.Min(Levels - 2, Mathf.Floor(v));
        p.y = Mathf.Lerp(levels[(int)low], levels[(int)low + 1], v - low) + 0.4f * size + hop;
        return p;
    }

    public float Speed(float since)
    {
        if (since <= 0f || since >= Lasts) return 0f;
        return since < drops ? Gravity * since : 2f * rolls * (1f - (since - drops) / RollsFor) / RollsFor;
    }

    public bool Strikes(Vector3 feet, float since, Vector3 stone)
    {
        if (!block || Speed(since) < KnocksFrom) return false;
        float x = stone.x - feet.x, z = stone.z - feet.z, wide = size + BodyRound;
        return x * x + z * z < wide * wide && stone.y - size < feet.y + BodyHigh && stone.y + size > feet.y;
    }
}

public static class ScarFalls
{
    public const float WarnsBefore = 6f, SecondCrack = 1.4f, RattleEvery = 0.8f, PebblesEvery = 16f, CalmShare = 0.12f, WildShare = 0.8f, BlockEvery = 2700f, HeardFrom = 350f, ShakenFor = 9f, LongestFall = 9f;
    const int Salt = 16640, Most = 5;

    static float Own(FreshScar s, long slot, int what) => Seeded.Unit(s.key, (int)(slot & 0x3fffffff), what, Salt);

    static ScarFall Let(FreshScar s, long slot, int what, double at, bool block, float size)
    {
        float U(int k) => Own(s, slot, what * 16 + k);
        var side = new Vector3(-s.outward.z, 0f, s.outward.x);
        float along = (U(0) - 0.5f) * 0.7f * s.wide, up = s.middle.y + (block ? 0.2f + 0.2f * U(1) : U(1) - 0.5f) * s.tall;
        var from = s.middle + side * along + s.outward * 0.4f;
        from.y = Mathf.Max(up, s.foot.y + 3f);
        float lands = 1.5f + 2.5f * U(2);
        var meets = s.foot + side * (along + 1.5f * (U(3) - 0.5f)) + s.outward * lands;
        meets.y = s.foot.y + s.HeapTall * Mathf.Clamp01(1f - lands / s.HeapOut);
        var way = (s.outward + side * (0.7f * (U(4) - 0.5f))).normalized;
        return new ScarFall(s, at, block, size, (int)(U(5) * 13.99f), from, meets, way, block ? 5f + 13f * U(6) : 1f + 6f * U(6));
    }

    public static ScarFall Block(FreshScar s, long slot) => Let(s, slot, 0, (slot + 0.2 + 0.6 * Own(s, slot, 900)) * BlockEvery, true, 0.6f + 0.6f * Own(s, slot, 901));

    public static ScarFall LastBlock(FreshScar s, double now)
    {
        long slot = Slot(now, BlockEvery);
        var block = Block(s, slot);
        return block.at <= now ? block : Block(s, slot - 1);
    }

    public static ScarFall NextBlock(FreshScar s, double now)
    {
        long slot = Slot(now, BlockEvery);
        var block = Block(s, slot);
        return block.at > now ? block : Block(s, slot + 1);
    }

    static long Slot(double t, double every) => (long)System.Math.Floor(t / every);

    public static void Pebbles(FreshScar s, double after, double until, float stirred, List<ScarFall> into)
    {
        for (long slot = Slot(after - PebblesEvery, PebblesEvery); slot <= Slot(until, PebblesEvery); slot++)
        {
            if (Own(s, slot, 910) >= Mathf.Lerp(CalmShare, WildShare, Mathf.Clamp01(stirred))) continue;
            Some(s, slot, (slot + 0.7 * Own(s, slot, 911)) * PebblesEvery, 2 + (int)(Own(s, slot, 912) * (Most - 1)), after, until, into);
        }
    }

    static void Some(FreshScar s, long slot, double first, int count, double after, double until, List<ScarFall> into)
    {
        for (int k = 0; k < count; k++)
        {
            double at = first + 0.45 * k * (0.4 + Own(s, slot, 920 + k));
            if (at > after && at <= until) into.Add(Let(s, slot, k + 1, at, false, 0.05f + 0.12f * Own(s, slot, 930 + k)));
        }
    }

    public static void Rattle(FreshScar s, double after, double until, List<ScarFall> into)
    {
        var block = NextBlock(s, after);
        for (int k = 0; block.at - WarnsBefore + 0.6 + k * RattleEvery < block.at; k++)
        {
            double at = block.at - WarnsBefore + 0.6 + k * RattleEvery;
            if (at > after && at <= until) into.Add(Let(s, (long)block.at, 40 + k, at, false, 0.05f + 0.1f * Own(s, k, 940)));
        }
    }

    public static void Shaken(FreshScar s, double struck, Vector3 by, double after, double until, List<ScarFall> into)
    {
        float off = (s.middle - by).magnitude;
        if (off > HeardFrom || until < struck || after > struck + ShakenFor + LongestFall) return;
        for (int k = 0; k < 2; k++)
        {
            long slot = (long)struck * 2 + k;
            Some(s, slot, struck + off / 340.0 + 1.0 + (ShakenFor - 3.0) * Own(s, slot, 950), 3 + k, after, until, into);
        }
    }

    public static float Stirred(float rain, float wind) => Mathf.Clamp01(Mathf.Max(rain, (wind - 8f) / 12f));
}

public sealed class LainBlock
{
    double fell = double.NaN;

    public bool Lies { get; private set; }

    public bool Moves(in ScarFall fall, bool lies)
    {
        if (lies == Lies && (!lies || fell == fall.at)) return false;
        (Lies, fell) = (lies, fall.at);
        return true;
    }
}
