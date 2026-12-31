// A river's stones, wood, banks and water laid as somebody comes near (#1756): the island stands without them, then the workers make one square after another, the nearest first, what one stands on before what one only looks at, and a square far behind is let go. The one who draws asks (Look) with the eye's place, takes what is ready (Take) and drops what is let go (LetGo); the same squares come out whoever asks and in whatever order.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public readonly struct RiverKey : IEquatable<RiverKey>
{
    public const int Solid = 1, Water = RiverMade.Finenesses, Fall = Water + 1, Kinds = Fall + 1;

    public readonly int kind, at;

    public RiverKey(int kind, int at) => (this.kind, this.at) = (kind, at);

    public bool Equals(RiverKey other) => kind == other.kind && at == other.at;

    public override bool Equals(object other) => other is RiverKey key && Equals(key);

    public override int GetHashCode() => at * Kinds + kind;
}

public sealed class RiverNear
{
    public const float WaterWithin = 2600f, Ahead = 24f, Behind = 60f;
    public const int AtOnce = 4;

    public struct Laid
    {
        public RiverKey key;
        public RiverPieces.Piece things;
        public RiverWater.Piece water;
    }

    enum Stands { Not, Asked, Here }

    readonly RiverLand land;
    readonly Color rock;
    readonly Queue<Laid> ready = new();
    readonly Queue<RiverKey> gone = new();
    readonly object gate = new();
    Stands[][] stands;
    Task<RiverMade> making;
    RiverMade made;
    int working;
    volatile bool stopped;
    volatile Exception failed;
    readonly Queue<RiverKey> dropped = new();
    readonly TriedAgain again = new();

    public RiverNear(RiverLand land, Color rock) => (this.land, this.rock) = (land, rock);

    public RiverMade Made => made;

    public Exception Failed => failed ?? making?.Exception;

    public int Working => working;

    public Task<RiverMade> Begin() => making ??= LowWork.First(() => new RiverMade(land, rock));

    public void Stop() => stopped = true;

    public bool Stopped => stopped;

    bool Known()
    {
        if (made != null) return true;
        if (making is not { IsCompletedSuccessfully: true }) return false;
        made = making.Result;
        stands = new Stands[RiverKey.Kinds][];
        for (int kind = 0; kind < RiverKey.Kinds; kind++) stands[kind] = new Stands[kind < RiverKey.Water ? made.lots.Count : kind == RiverKey.Water ? made.water.squares.Count : made.falls.Count];
        return true;
    }

    float Away(RiverKey key, Vector3 eye) => RiverThings.Away(key.kind < RiverKey.Water ? made.lots[key.at].corner : key.kind == RiverKey.Water ? made.water.squares[key.at] : made.falls[key.at].at - Vector2.one * (RiverThings.Square * 0.5f), eye);

    public static float Within(int kind) => kind switch { 0 => RiverThings.NearTo, 1 => RiverThings.MiddleTo, 2 => RiverThings.FarTo, _ => WaterWithin };

    static float From(int kind) => kind == 2 ? RiverThings.MiddleTo - Ahead : 0f;

    static float Rank(int kind, float away) => away + kind switch { RiverKey.Solid => 0f, RiverKey.Water or RiverKey.Fall => 6f, 0 => 12f, _ => 40f };

    public Exception ToSay(double seconds)
    {
        lock (gate)
        {
            if (dropped.Count == 0) return null;
            if (again.Due(seconds, out bool says))
                while (dropped.Count > 0 && dropped.Dequeue() is var key) stands[key.kind][key.at] = Stands.Not;
            return says ? failed : null;
        }
    }

    public void Look(Vector3 eye)
    {
        if (stopped || !Known()) return;
        for (int kind = 0; kind < RiverKey.Kinds; kind++)
            for (int at = 0; at < stands[kind].Length; at++)
                if (stands[kind][at] == Stands.Here && Past(new RiverKey(kind, at), eye))
                {
                    stands[kind][at] = Stands.Not;
                    gone.Enqueue(new RiverKey(kind, at));
                }
        while (working < AtOnce && Nearest(eye, out var next))
        {
            stands[next.kind][next.at] = Stands.Asked;
            System.Threading.Interlocked.Increment(ref working);
            LowWork.First(() => Make(next));
        }
    }

    bool Past(RiverKey key, Vector3 eye)
    {
        float away = Away(key, eye);
        return away > Within(key.kind) + Ahead + Behind || away < From(key.kind) - Behind;
    }

    bool Nearest(Vector3 eye, out RiverKey next)
    {
        next = default;
        float least = float.MaxValue;
        for (int kind = 0; kind < RiverKey.Kinds; kind++)
            for (int at = 0; at < stands[kind].Length; at++)
            {
                if (stands[kind][at] != Stands.Not) continue;
                var key = new RiverKey(kind, at);
                float away = Away(key, eye);
                if (away > Within(kind) + Ahead || away < From(kind) || Rank(kind, away) >= least) continue;
                (least, next) = (Rank(kind, away), key);
            }
        return least < float.MaxValue;
    }

    public Laid Work(RiverKey key) => new()
    {
        key = key,
        things = key.kind < RiverKey.Water ? RiverPieces.Made(made.things, made.lots[key.at], key.kind) : null,
        water = key.kind == RiverKey.Water ? made.water.Laid(made.water.squares[key.at]) : key.kind == RiverKey.Fall ? made.water.Falling(made.falls[key.at]) : null,
    };

    void Make(RiverKey key)
    {
        try
        {
            var laid = stopped ? default : Work(key);
            lock (gate)
                if (!stopped) ready.Enqueue(laid);
        }
        catch (Exception e)
        {
            lock (gate) dropped.Enqueue(key);
            failed = e;
        }
        finally { System.Threading.Interlocked.Decrement(ref working); }
    }

    public bool Ready
    {
        get
        {
            lock (gate) return ready.Count > 0;
        }
    }

    public bool Take(out Laid laid)
    {
        lock (gate)
        {
            laid = default;
            if (ready.Count == 0) return false;
            laid = ready.Dequeue();
        }
        stands[laid.key.kind][laid.key.at] = Stands.Here;
        return true;
    }

    public bool LetGo(out RiverKey key)
    {
        key = default;
        if (gone.Count == 0) return false;
        key = gone.Dequeue();
        return true;
    }

    public bool Here(RiverKey key) => stands != null && stands[key.kind][key.at] == Stands.Here;

    public int Shown(int lot, Vector3 eye)
    {
        int asked = RiverThings.LevelAt(made.lots[lot].corner, eye);
        if (asked < 0) return -1;
        for (int level = asked; level < RiverMade.Finenesses; level++)
            if (Here(new RiverKey(level, lot))) return level;
        for (int level = asked - 1; level >= 0; level--)
            if (Here(new RiverKey(level, lot))) return level;
        return -1;
    }
}
