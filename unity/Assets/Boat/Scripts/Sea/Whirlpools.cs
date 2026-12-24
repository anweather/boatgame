using System.Collections.Generic;
using UnityEngine;

// Whirlpools (B162, docs/sea-and-waves.md "Whirlpools"): where they are, fixed by the world's seed (D2), how strong each is on the world's clock, and the water they move round their middles, for the boats to drift in and a drawing to show; escaped, never fought (D5).
public sealed class Whirlpool
{
    public enum Where { Narrows, Reef }

    public const float Reach = 260f, Core = 28f, Swirl = 6.5f, Inflow = 0.8f, Sink = 0.12f, DipMost = 0.5f;
    public const float Period = 1800f, Least = 0.12f, FoamLead = 240f, FoamLeast = 0.25f;
    public const float HeardBeyond = 500f, DrawnArmsAt = 2f * Core;

    public Where where;
    public Vector2 centre;
    public float turning = 1f;
    public float phase;
    public int seed;

    public float Strength(double world)
    {
        double cycle = world / Period + phase;
        float u = (float)(cycle - System.Math.Floor(cycle));
        float swell = 0.5f - 0.5f * Mathf.Cos(u * 2f * Mathf.PI);
        return Least + (1f - Least) * swell * swell * swell;
    }

    public double NextPeak(double world)
    {
        double cycle = world / Period + phase;
        double peak = System.Math.Floor(cycle) + 0.5;
        if (peak < cycle) peak += 1.0;
        return (peak - phase) * Period;
    }

    public float FoamReach(double world) => Reach * Mathf.Lerp(FoamLeast, 1f, (Strength(world + FoamLead) - Least) / (1f - Least));

    public double Turned(double world)
    {
        double cycle = world / Period + phase;
        double whole = System.Math.Floor(cycle);
        double u = 2.0 * System.Math.PI * (cycle - whole);
        double sin = System.Math.Sin(u);
        double part = (2.5 * u - 4.0 * sin + 0.75 * System.Math.Sin(2.0 * u) + sin * sin * sin / 3.0) / 8.0 / (2.0 * System.Math.PI);
        return Period * (Least * cycle + (1.0 - Least) * (whole * 5.0 / 16.0 + part));
    }

    public static float DrawnTurnRate => Swirl * Pull(DrawnArmsAt) / DrawnArmsAt;

    public float Spin(double world)
    {
        double turns = DrawnTurnRate * Turned(world);
        double twoPi = 2.0 * System.Math.PI;
        return turning * (float)(turns - System.Math.Floor(turns / twoPi) * twoPi);
    }

    public float Heard(float distance, double world)
    {
        float edge = FoamReach(world);
        return edge / Reach * (1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((distance - edge) / HeardBeyond)));
    }

    public static float Pull(float r)
    {
        if (r >= Reach) return 0f;
        float inner = r < Core ? r / Core : Mathf.Sqrt(Core / r);
        float edge = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((r - 0.55f * Reach) / (0.45f * Reach)));
        return inner * edge;
    }

    public Vector3 Flow(Vector2 xz, double world)
    {
        var off = World.Offset(centre, xz);
        float r = off.magnitude;
        if (r >= Reach || r < 1e-3f) return Vector3.zero;
        var outward = off / r;
        var round = new Vector2(-outward.y, outward.x) * turning;
        float s = Strength(world), pull = Pull(r) * Swirl * s;
        var flat = round * pull - outward * (pull * Inflow);
        float down = Sink * s * Mathf.Exp(-(r * r) / (Core * Core));
        return new Vector3(flat.x, -down, flat.y);
    }

    public float Dip(Vector2 xz, double world)
    {
        var off = World.Offset(centre, xz);
        float q = off.sqrMagnitude / (Core * Core);
        if (q > 25f) return 0f;
        return -DipMost * Strength(world) * Mathf.Exp(-q);
    }
}

public static class Whirlpools
{
    public const float NarrowsWidest = 4500f, NarrowsShare = 0.6f, ReefShare = 0.3f;
    public const float VillageClear = 1800f, CrossingClear = 700f, LandClear = 120f, DeepEnough = -8f;

    public static float Edge(IslandSeen p) => Edge(p.Extent);

    public static float Edge(IslandBounds e) => (e.reefAt > 0f ? e.reefAt * 1.25f + 68f : e.radius * (1f + e.rough * 1.45f) + 75f) * Mathf.Max(1f, e.stretch);

    public static float CrossingOffset(int worldSeed, Vector2 at)
    {
        var from = IslandsSeen.Home(worldSeed).DockHead;
        var to = IslandsSeen.ForestCentre(worldSeed);
        var near = World.Near(at, from);
        var line = to - from;
        float t = Mathf.Clamp01(Vector2.Dot(near - from, line) / line.sqrMagnitude);
        return (near - (from + line * t)).magnitude;
    }

    public static float DockOffset(int worldSeed, Vector2 at) => World.Distance(IslandsSeen.Home(worldSeed).DockHead, at);

    public static bool Allowed(int worldSeed, Vector2 at)
    {
        if (DockOffset(worldSeed, at) < VillageClear + Whirlpool.Reach) return false;
        if (CrossingOffset(worldSeed, at) < CrossingClear + Whirlpool.Reach) return false;
        var near = new List<IslandSeen>();
        IslandsSeen.NearInWorld(worldSeed, at, Whirlpool.Reach + LandClear, near);
        foreach (var p in near)
            for (int k = 0; k < 8; k++)
            {
                var probe = at + IslandsSeen.Compass(k * 45f) * (k == 0 ? 0f : Whirlpool.Core * 2f);
                if (p.Height(World.Near(probe, p.centre)) > DeepEnough) return false;
            }
        return true;
    }

    public static void For(int worldSeed, int i, int j, List<Whirlpool> into)
    {
        long round = World.Rounds(i, 0.0, World.Square, World.SquaresAround);
        if (round != 0)
        {
            int start = into.Count;
            For(worldSeed, (int)(i - round * World.SquaresAround), j, into);
            for (int k = start; k < into.Count; k++) into[k].centre.x += round * World.Around;
            return;
        }
        var here = IslandsSeen.For(worldSeed, i, j);
        if (!here.Any) return;
        Narrows(worldSeed, i, j, here, IslandsSeen.For(worldSeed, i + 1, j), 1, into);
        Narrows(worldSeed, i, j, here, IslandsSeen.For(worldSeed, i, j + 1), 2, into);
        Narrows(worldSeed, i, j, here, IslandsSeen.For(worldSeed, i + 1, j + 1), 5, into);
        Narrows(worldSeed, i, j, here, IslandsSeen.For(worldSeed, i - 1, j + 1), 6, into);
        if (here.reefAt > 0f && Unit(worldSeed, i, j, 3) < ReefShare)
        {
            float bearing = Unit(worldSeed, i, j, 4) * 360f;
            var way = IslandsSeen.Compass(bearing);
            for (float out_ = Edge(here) + Whirlpool.Core * 3f; out_ < Edge(here) + Whirlpool.Reach; out_ += 20f)
            {
                var at = here.centre + way * out_;
                if (!Allowed(worldSeed, at)) continue;
                into.Add(Made(worldSeed, i, j, 3, Whirlpool.Where.Reef, at));
                break;
            }
        }
    }

    static void Narrows(int worldSeed, int i, int j, IslandSeen a, IslandSeen b, int k, List<Whirlpool> into)
    {
        if (!b.Any || Unit(worldSeed, i, j, k) >= NarrowsShare) return;
        var line = World.Offset(a.centre, b.centre);
        float apart = line.magnitude, ea = Edge(a), eb = Edge(b), gap = apart - ea - eb;
        if (gap > NarrowsWidest || gap < 2f * Whirlpool.Reach) return;
        var way = line / apart;
        float along = ea + gap * Mathf.Lerp(0.35f, 0.65f, Unit(worldSeed, i, j, 10 + k));
        var at = a.centre + way * along;
        if (!Allowed(worldSeed, at)) return;
        into.Add(Made(worldSeed, i, j, k, Whirlpool.Where.Narrows, at));
    }

    static Whirlpool Made(int worldSeed, int i, int j, int k, Whirlpool.Where where, Vector2 at) => new Whirlpool
    {
        where = where,
        centre = at,
        seed = (int)(Unit(worldSeed, i, j, 20 + k) * 1e9f),
        turning = Unit(worldSeed, i, j, 30 + k) < 0.5f ? 1f : -1f,
        phase = Unit(worldSeed, i, j, 40 + k),
    };

    public static void Near(int worldSeed, Vector2 xz, float range, List<Whirlpool> into)
    {
        into.Clear();
        var found = new List<Whirlpool>();
        float reach = range + World.Square * 1.5f;
        int i0 = Mathf.FloorToInt((xz.x - reach) / World.Square + 0.5f), i1 = Mathf.FloorToInt((xz.x + reach) / World.Square + 0.5f);
        int j0 = Mathf.FloorToInt((xz.y - reach) / World.Square + 0.5f), j1 = Mathf.FloorToInt((xz.y + reach) / World.Square + 0.5f);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                found.Clear();
                For(worldSeed, i, j, found);
                foreach (var w in found)
                    if (World.Distance(w.centre, xz) - Whirlpool.Reach <= range) into.Add(w);
            }
    }

    static float Unit(int seed, int i, int j, int k)
    {
        unchecked
        {
            uint h = (uint)seed * 0x2545F491u ^ (uint)i * 0x9E3779B1u ^ (uint)j * 0x85EBCA77u ^ (uint)(k + 1) * 0xC2B2AE3Du ^ 0x51ED270Bu;
            h ^= h >> 16;
            h *= 0x7FEB352Du;
            h ^= h >> 15;
            h *= 0x846CA68Bu;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }
}

public sealed class WhirlpoolWaters
{
    public const float Gather = 4000f, MoveBy = 1000f;

    public const int Places = 4;

    public List<Whirlpool> pools = new List<Whirlpool>();
    readonly List<Whirlpool>[] sets = new List<Whirlpool>[Places];
    readonly int[] seeds = { int.MinValue, int.MinValue, int.MinValue, int.MinValue };
    readonly Vector2[] gathered = new Vector2[Places];
    int next;
    readonly bool fixedSet;

    public WhirlpoolWaters() { }

    public WhirlpoolWaters(params Whirlpool[] set)
    {
        pools.AddRange(set);
        fixedSet = true;
    }

    public void Around(int worldSeed, Vector2 xz)
    {
        if (fixedSet) return;
        for (int k = 0; k < Places; k++)
            if (seeds[k] == worldSeed && World.Distance(gathered[k], xz) < MoveBy)
            {
                pools = sets[k];
                return;
            }
        int n = next;
        next = (next + 1) % Places;
        sets[n] ??= new List<Whirlpool>();
        Whirlpools.Near(worldSeed, World.Of(xz), Gather, sets[n]);
        foreach (var w in sets[n]) w.centre = World.InScene(w.centre);
        seeds[n] = worldSeed;
        gathered[n] = xz;
        pools = sets[n];
    }

    public Vector3 Flow(Vector3 at, double world)
    {
        var sum = Vector3.zero;
        var xz = new Vector2(at.x, at.z);
        for (int i = 0; i < pools.Count; i++) sum += pools[i].Flow(xz, world);
        return sum;
    }

    public float Heard(Vector2 ear, double world) => Heard(ear, world, out _);

    public float Heard(Vector2 ear, double world, out Vector2 from)
    {
        float most = 0f, nearest = float.MaxValue;
        from = ear;
        for (int i = 0; i < pools.Count; i++)
        {
            float distance = World.Distance(pools[i].centre, ear), heard = pools[i].Heard(distance, world);
            if (heard < most || heard <= 0f || heard == most && distance >= nearest) continue;
            most = heard;
            nearest = distance;
            from = pools[i].centre;
        }
        return most;
    }

    public int Drawn(Vector2 eye, double world, Vector4[] places, Vector4[] more)
    {
        int n = 0;
        float lastNear = -1f;
        while (n < places.Length)
        {
            int pick = -1;
            float best = float.MaxValue;
            for (int i = 0; i < pools.Count; i++)
            {
                float d = World.Distance(eye, pools[i].centre);
                if (d > lastNear && d < best && d < Gather) { best = d; pick = i; }
            }
            if (pick < 0) break;
            lastNear = best;
            var pool = pools[pick];
            var at = eye + World.Offset(eye, pool.centre);
            float s = pool.Strength(world);
            places[n] = new Vector4(at.x, at.y, pool.turning, pool.FoamReach(world));
            more[n] = new Vector4(s, pool.Spin(world), Whirlpool.DipMost * s, 0f);
            n++;
        }
        for (int i = n; i < places.Length; i++) places[i] = more[i] = Vector4.zero;
        return n;
    }

    public float Dip(Vector3 at, double world)
    {
        float sum = 0f;
        var xz = new Vector2(at.x, at.z);
        for (int i = 0; i < pools.Count; i++) sum += pools[i].Dip(xz, world);
        return sum;
    }
}
