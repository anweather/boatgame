// What lives at a river and minds who comes (#1756): trout that hold against the water in its pools and are gone to the deep side at a shadow; a kingfisher that sits over a pool, dives, and flies on ahead up or down the river to its next perch when one is near; a heron that stands in the slack water and lifts off, seen first, to stand somewhere else; frogs that sit at the still water's edge and jump in. Made once from the river (RiverLifeLaid), then stepped by the time gone and where the walker is; plain sums, the river's page walks the same file.
using System.Collections.Generic;
using UnityEngine;

public struct RiverBeast
{
    public Vector3 at, ahead;
    public float beat, bow, size;
    public bool wings, gone;
}

public enum RiverBody { Trout, Newt, Beetle, Shrimp }

public sealed class RiverTrout
{
    public RiverBody body;
    public Vector3 home, up;
    public Vector3 hides;
    public float own, fright, size;
}

public sealed class RiverFrog
{
    public Vector3 sits, dives;
    public float own, gone;
}

public sealed class RiverBird
{
    public int on, to;
    public float gone, flies, sits, dives;
    public bool aloft;
    public Vector3 turned;
}

public sealed class RiverLife
{
    public const float TroutMinds = 3.6f, SmallMinds = 1.9f, Wanders = 0.34f, TroutBack = 0.07f, FisherMinds = 13f, FisherFast = 11f, FisherDives = 1.7f, FisherWaits = 17f, HeronMinds = 21f, HeronFast = 6.5f, HeronOver = 7f, FrogMinds = 2.6f, FrogJumps = 0.55f, FrogBack = 26f, CroakHush = 7f, CroakEvery = 26f, SeenTo = 90f, Unseen = 170f, HomesFrom = 50f;

    public readonly List<RiverTrout> trout = new();
    public readonly List<RiverFrog> frogs = new();
    public readonly List<Vector3> perches = new(), pools = new(), stands = new();
    public readonly RiverBird fisher = new(), heron = new();
    public float clock;
    public int calls, splashes, croaker = -1;
    public Vector3 heardAt;

    public bool Stirred => clock > 0f;

    void Splashed(Vector3 at) => (splashes, heardAt) = (splashes + 1, at);

    static float Eased(float t) => t * t * (3f - 2f * t);

    static Vector3 Flat(Vector3 v) => new(v.x, 0f, v.z);

    static float Away(Vector3 a, Vector3 b) => Flat(a - b).magnitude;

    public void Step(float seconds, Vector3 walker)
    {
        clock += seconds;
        foreach (var t in trout)
        {
            float minds = t.body == RiverBody.Trout ? TroutMinds : SmallMinds;
            bool near = Away(t.home, walker) < minds || Away(t.hides, walker) < minds * 0.6f;
            t.fright = near ? Mathf.Min(t.fright + seconds * 5f, 1f) : Mathf.Max(t.fright - seconds * TroutBack, 0f);
        }
        croaker = -1;
        for (int k = 0; k < frogs.Count; k++)
        {
            var f = frogs[k];
            float every = CroakEvery * (1f + f.own), since = clock / every + 9f * f.own;
            if (f.gone <= 0f && (int)since != (int)(since - seconds / every) && Away(f.sits, walker) is > CroakHush and < 50f) croaker = k;
            if (f.gone <= 0f && Away(f.sits, walker) < FrogMinds + 1.6f * f.own)
            {
                f.gone = seconds;
                Splashed(f.dives);
            }
            else if (f.gone > 0f) f.gone = f.gone > FrogBack + 20f * f.own && Away(f.sits, walker) > 6f ? 0f : f.gone + seconds;
        }
        if (perches.Count > 1) Bird(fisher, perches, seconds, walker, FisherMinds, FisherFast, true);
        if (stands.Count > 1) Bird(heron, stands, seconds, walker, HeronMinds, HeronFast, false);
    }

    void Bird(RiverBird b, List<Vector3> places, float seconds, Vector3 walker, float minds, float fast, bool diving)
    {
        if (b.aloft)
        {
            b.gone += seconds;
            if (b.gone < b.flies) return;
            (b.on, b.aloft, b.sits, b.dives) = (b.to, false, 0f, 0f);
            return;
        }
        b.sits += seconds;
        if (Away(places[b.on], walker) > Unseen) b.on = AtHome(places, walker, b.on);
        if (Away(places[b.on], walker) < minds)
        {
            int next = Next(places, b.on, walker);
            (b.to, b.aloft, b.gone, b.dives) = (next, true, 0f, 0f);
            b.flies = Mathf.Max((places[next] - places[b.on]).magnitude / fast, 1.2f);
            calls++;
            heardAt = places[b.on];
            return;
        }
        if (!diving) return;
        if (b.dives > 0f) b.dives = b.dives + seconds > FisherDives ? 0f : b.dives + seconds;
        else if (b.sits > FisherWaits)
        {
            (b.sits, b.dives) = (0f, seconds);
            Splashed(pools[b.on]);
        }
    }

    static int AtHome(List<Vector3> places, Vector3 walker, int on)
    {
        float least = Unseen;
        for (int k = 0; k < places.Count; k++)
        {
            float off = Mathf.Abs(Away(places[k], walker) - HomesFrom);
            if (off < least) (least, on) = (off, k);
        }
        return on;
    }

    static int Next(List<Vector3> places, int on, Vector3 walker)
    {
        int best = on;
        float most = float.MinValue;
        var from = Flat(places[on] - walker).normalized;
        for (int k = 0; k < places.Count; k++)
        {
            if (k == on) continue;
            var way = Flat(places[k] - places[on]);
            float far = way.magnitude, good = Vector3.Dot(way.normalized, from) * 30f - Mathf.Abs(far - 45f) * 0.5f - (Away(places[k], walker) < 25f ? 60f : 0f);
            if (good <= most) continue;
            (most, best) = (good, k);
        }
        return best;
    }

    public RiverBeast Trout(int k)
    {
        var t = trout[k];
        if (t.body is RiverBody.Beetle or RiverBody.Newt) return Creeps(t);
        float s = clock * 1.1f + t.own * 40f, darts = Eased(t.fright);
        var side = new Vector3(-t.up.z, 0f, t.up.x);
        var holds = t.home + side * (0.16f * Mathf.Sin(s * 0.37f)) + t.up * (0.12f * Mathf.Sin(s * 0.23f + 1f));
        var way = (t.hides - t.home).normalized;
        return new RiverBeast { at = Vector3.Lerp(holds, t.hides, darts), ahead = t.fright > 0.02f && t.fright < 0.98f ? way : t.up, beat = Mathf.Sin(s * (6f + 14f * (t.fright > 0f && t.fright < 1f ? 1f : 0f))), size = t.size };
    }

    RiverBeast Creeps(RiverTrout t)
    {
        float s = clock * (t.body == RiverBody.Beetle ? 0.16f : 0.07f) + t.own * 9f, legs = Mathf.Sin(clock * (t.fright > 0f && t.fright < 1f ? 34f : 9f));
        int leg = (int)s;
        Vector3 Stop(int k) => t.home + new Vector3(RiverNoise.Hash((int)(t.own * 9999f), k, 1) - 0.5f, 0f, RiverNoise.Hash((int)(t.own * 9999f), k, 2) - 0.5f) * Wanders;
        Vector3 from = Stop(leg), to = Stop(leg + 1), way = to - from;
        float on = Mathf.Clamp01((s - leg) * 2.2f);
        var at = Vector3.Lerp(Vector3.Lerp(from, to, on), t.hides, Eased(t.fright));
        bool goes = t.fright > 0.02f || on < 1f;
        var ahead = t.fright > 0.02f ? Flat(t.hides - at) : Flat(way);
        return new RiverBeast { at = at, ahead = ahead.sqrMagnitude > 1e-6f ? ahead.normalized : t.up, beat = goes ? legs : 0f, size = t.size, gone = t.fright > 0.97f };
    }

    public RiverBeast Fisher()
    {
        if (perches.Count < 2) return new RiverBeast { gone = true };
        var b = fisher;
        if (b.aloft) return Aloft(b, perches, 0.6f, 15f, 1f);
        var at = perches[b.on];
        var pool = pools[b.on];
        var facing = Flat(pool - at).normalized;
        if (b.dives <= 0f) return new RiverBeast { at = at, ahead = facing, bow = Mathf.Max(Mathf.Sin(clock * 0.9f) * 6f - 5f, 0f), size = 1f };
        float t = b.dives / FisherDives, down = t < 0.35f ? t / 0.35f : t < 0.42f ? 1f : 1f - (t - 0.42f) / 0.58f;
        return new RiverBeast { at = Vector3.Lerp(at, pool, t < 0.35f ? down * down : Eased(down)), ahead = ((t < 0.4f ? pool - at : at - pool).normalized + Vector3.up * 0.01f).normalized, wings = true, beat = Mathf.Sin(clock * 90f), size = 1f };
    }

    public RiverBeast Heron()
    {
        if (stands.Count < 2) return new RiverBeast { gone = true };
        var b = heron;
        if (b.aloft) return Aloft(b, stands, HeronOver, 4.2f, 1f);
        float turn = 0.6f * Mathf.Sin(b.sits * 0.05f) + b.on * 2.1f;
        return new RiverBeast { at = stands[b.on], ahead = new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn)), bow = Eased(Mathf.Clamp01(Mathf.Sin(b.sits * 0.31f) * 3f - 1.9f)), size = 1f };
    }

    static RiverBeast Aloft(RiverBird b, List<Vector3> places, float over, float beats, float size)
    {
        Vector3 from = places[b.on], to = places[b.to];
        float t = Mathf.Clamp01(b.gone / b.flies), up = 4f * t * (1f - t);
        var at = Vector3.Lerp(from, to, t) + Vector3.up * (over * up);
        var ahead = (to - from).normalized + Vector3.up * (over * 4f * (1f - 2f * t) / Mathf.Max((to - from).magnitude, 1f));
        return new RiverBeast { at = at, ahead = ahead.normalized, wings = true, beat = Mathf.Sin(b.gone * beats), size = size };
    }

    public RiverBeast Frog(int k)
    {
        var f = frogs[k];
        var ahead = Flat(f.dives - f.sits).normalized;
        if (f.gone <= 0f) return new RiverBeast { at = f.sits, ahead = ahead, bow = 0.5f + 0.5f * Mathf.Sin(clock * 5f + f.own * 30f), size = 0.8f + 0.5f * f.own };
        if (f.gone > FrogJumps) return new RiverBeast { gone = true };
        float t = f.gone / FrogJumps;
        return new RiverBeast { at = Vector3.Lerp(f.sits, f.dives, t) + Vector3.up * (1.4f * t * (1f - t)), ahead = (ahead + Vector3.up * (0.9f * (1f - 2f * t))).normalized, wings = true, beat = 1f, size = 0.8f + 0.5f * f.own };
    }
}
