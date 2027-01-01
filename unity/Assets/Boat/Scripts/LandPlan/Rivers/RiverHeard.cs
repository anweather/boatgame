// How a river sounds from where one stands (#1756): its riffles, its falls, its slack water and its spring each a sound of their own, each as loud as all of its water together at that distance, coming from where most of it is; dull while a bank or a hill lies between, bright once one sees it, so that a riffle is heard round a bend before it is seen. Told by the step that raises a river, asked by RiverSound, and by the river's page through the same points. Plain sums.
using System.Collections.Generic;
using UnityEngine;

public struct RiverSounding
{
    public Vector3 at;
    public float strength;
}

public struct RiverEar
{
    public Vector3 at;
    public float loud, open;
}

public sealed class RiverHeard
{
    public const int Riffle = 0, Fall = 1, Slack = 2, Spring = 3, Roar = 4, Kinds = 5;
    public const float Every = 3f, Hidden = 1.2f, Dull = 0.5f, Grown = 1f, Blows = 0.11f, BlowsFrom = 50f, BlowsWhole = 500f, BlownLeast = 0.35f, BlownMost = 2.2f;

    static readonly Dictionary<long, (RiverHeard river, Vector3 centre)> told = new();
    static readonly float[] near = { 3.2f, 8f, 2.2f, 2.6f, 30f }, far = { 75f, 300f, 18f, 24f, 2200f }, level = { 0.5f, 0.85f, 0.24f, 0.7f, 1.05f };

    public readonly List<RiverSounding>[] points = { new(), new(), new(), new(), new() };
    public RiverLife life;
    readonly System.Func<Vector2, float> ground;

    public RiverHeard(System.Func<Vector2, float> ground) => this.ground = ground;

    public RiverHeard(RiverLand land, RiverLife life) : this(p => Screened(land, p))
    {
        this.life = life;
        foreach (var course in land.courses)
            for (float along = Every * 0.5f; along < course.Length; along += Every)
            {
                var s = course.At(along);
                float broad = Mathf.Clamp(s.half / 2.6f, 0.25f, 1.3f), quick = Mathf.Clamp01(s.quick * 1.25f - 0.08f), slack = s.pool * (1f - s.quick) * (1f - s.fall);
                Add(Riffle, s, quick * broad);
                if (slack > 0.4f) Add(Slack, s, 0.8f * slack * broad);
            }
        foreach (var fall in land.EveryFall) points[fall.bent ? Roar : Fall].Add(new RiverSounding { at = new Vector3(fall.at.x + fall.way.x, fall.foot + 0.4f, fall.at.y + fall.way.y), strength = Mathf.Clamp(fall.High * fall.half / 9f, 0.12f, 1.4f) });
        foreach (var still in land.stills)
        {
            if (still.kind == RiverStill.Kind.Spring) points[Spring].Add(new RiverSounding { at = new Vector3(still.at.x, still.level, still.at.y), strength = 1.5f });
            if (still.kind != RiverStill.Kind.Lake) continue;
            for (int k = 0; k < 24; k++) points[Slack].Add(new RiverSounding { at = new Vector3(still.at.x + RiverNoise.Wave(k / 24f + 0.25f) * still.half.x, still.level, still.at.y + RiverNoise.Wave(k / 24f) * still.half.y), strength = 0.8f });
        }
    }

    static float Screened(RiverLand land, Vector2 p)
    {
        var here = land.At(p);
        return (land.great != null ? land.great.Cut(p, here.ground) : here.ground) + (here.bare > 0.3f || here.Deep > 0f ? 0f : Grown);
    }

    public static float Blown(Vector3 from, Vector3 ear, Vector2 wind)
    {
        var way = new Vector2(ear.x - from.x, ear.z - from.z);
        float off = way.magnitude;
        return off < 1f ? 1f : Mathf.Lerp(1f, Mathf.Clamp(1f + Blows * Vector2.Dot(way, wind) / off, BlownLeast, BlownMost), RiverNoise.Ease(BlowsFrom, BlowsWhole, off));
    }

    void Add(int kind, in RiverStep s, float strength)
    {
        if (strength > 0.06f) points[kind].Add(new RiverSounding { at = new Vector3(s.at.x, s.level + 0.1f, s.at.y), strength = strength });
    }

    public RiverEar From(Vector3 ear, int kind, Vector2 wind = default)
    {
        float all = 0f, most = 0f, reach = far[kind], close = near[kind];
        Vector3 middle = Vector3.zero, best = Vector3.zero;
        foreach (var p in points[kind])
        {
            float away = (p.at - ear).sqrMagnitude;
            if (away > reach * reach) continue;
            float fades = 1f - away / (reach * reach), own = p.strength * p.strength * close * close / (away + close * close) * fades * fades;
            all += own;
            middle += p.at * own;
            if (own <= most) continue;
            (most, best) = (own, p.at);
        }
        if (all <= 0f) return default;
        float open = Seen(ear, best);
        return new RiverEar { at = middle * (1f / all), open = open, loud = level[kind] * Mathf.Min(Mathf.Sqrt(all), 1.25f) * Mathf.Lerp(Dull, 1f, open) * (kind == Roar ? Blown(best, ear, wind) : 1f) };
    }

    public float Seen(Vector3 ear, Vector3 at)
    {
        const int Looks = 14;
        float over = 0f;
        for (int k = 1; k < Looks; k++)
        {
            var p = Vector3.Lerp(ear, at, k / (float)Looks);
            over = Mathf.Max(over, ground(new Vector2(p.x, p.z)) - p.y);
        }
        return 1f - RiverNoise.Ease(0.1f, Hidden, over);
    }

    public static void Tell(long island, RiverHeard river, Vector3 centre)
    {
        lock (told) told[island] = (river, centre);
    }

    public static void Forget(long island, RiverHeard river)
    {
        lock (told)
            if (told.TryGetValue(island, out var now) && now.river == river) told.Remove(island);
    }

    public static RiverLife LifeAwake(out Vector3 centre)
    {
        lock (told)
            foreach (var (river, at) in told.Values)
                if (river.life is { Stirred: true } life)
                {
                    centre = at;
                    return life;
                }
        centre = default;
        return null;
    }

    public static bool Any
    {
        get { lock (told) return told.Count > 0; }
    }

    public static RiverEar Hear(Vector3 ear, int kind, Vector2 wind = default)
    {
        var best = new RiverEar();
        lock (told)
            foreach (var (river, centre) in told.Values)
            {
                var here = river.From(ear - centre, kind, wind);
                if (here.loud <= best.loud) continue;
                best = here;
                best.at += centre;
            }
        return best;
    }
}
