// The islands' world (R30): the context that owns what the islands' plan once kept in statics. It holds the source of islands and whether it stands alone, the focus (where the eye is and on which seed), the counters of changes and of islands being made, the generation options (rocks and plants hidden), the inland plants' stands raised in play, and the kept home, wreck and forest islands of each seed, at most SeedsKept seeds, the oldest let go first and all of them by Forget. IslandPlan's statics read and write the current world (IslandWorld.Current); a test or a tool may make its own world and ask it alone, or Use one in place of the current. A world's kept islands are its own: MakeHome, MakeWreck and MakeForest hand a caller fresh ones to change.
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public readonly struct IslandOptions
{
    public readonly bool rocksHidden, beachPlantsHidden, inlandPlantsHidden;

    public IslandOptions(bool rocksHidden = false, bool beachPlantsHidden = false, bool inlandPlantsHidden = false)
    {
        this.rocksHidden = rocksHidden;
        this.beachPlantsHidden = beachPlantsHidden;
        this.inlandPlantsHidden = inlandPlantsHidden;
    }

    public IslandOptions WithRocksHidden(bool hidden) => new IslandOptions(hidden, beachPlantsHidden, inlandPlantsHidden);

    public IslandOptions WithBeachPlantsHidden(bool hidden) => new IslandOptions(rocksHidden, hidden, inlandPlantsHidden);

    public IslandOptions WithInlandPlantsHidden(bool hidden) => new IslandOptions(rocksHidden, beachPlantsHidden, hidden);
}

public sealed class IslandWorld
{
    public const int SeedsKept = 16;
    public const int AnySeed = int.MinValue;

    static IslandWorld current = new IslandWorld();

    public static IslandWorld Current => Volatile.Read(ref current);

    public static IslandWorld Use(IslandWorld world) => Interlocked.Exchange(ref current, world ?? new IslandWorld());

    sealed class KeptSeed
    {
        public IslandPlan home, wreck, forest;
    }

    readonly object keptLock = new();
    readonly Dictionary<int, KeptSeed> kept = new();
    readonly Queue<int> keptOrder = new();
    readonly List<InlandPlants.Stand> stands = new();
    int focusSeed = AnySeed, changes, making;
    IIslandSource source;

    public IslandWorld(IslandOptions options = default) => Options = options;

    public IslandOptions Options { get; set; }

    public IIslandSource Source
    {
        get => Volatile.Read(ref source);
        set => Volatile.Write(ref source, value);
    }

    public bool SourceAlone { get; set; }

    public Vector2 Focus { get; set; }

    public int FocusSeed
    {
        get => Volatile.Read(ref focusSeed);
        set => Volatile.Write(ref focusSeed, value);
    }

    public bool InFocus(int worldSeed)
    {
        int seed = FocusSeed;
        return seed == AnySeed || seed == worldSeed;
    }

    public int Changes => Volatile.Read(ref changes);

    public void Changed() => Interlocked.Increment(ref changes);

    public int Making => Volatile.Read(ref making);

    public void MakingBegins() => Interlocked.Increment(ref making);

    public void MakingEnds() => Interlocked.Decrement(ref making);

    public int SeedsHeld
    {
        get
        {
            lock (keptLock) return kept.Count;
        }
    }

    public void Forget()
    {
        lock (keptLock)
        {
            kept.Clear();
            keptOrder.Clear();
        }
    }

    KeptSeed KeptFor(int worldSeed)
    {
        if (kept.TryGetValue(worldSeed, out var k)) return k;
        kept[worldSeed] = k = new KeptSeed();
        keptOrder.Enqueue(worldSeed);
        while (keptOrder.Count > SeedsKept) kept.Remove(keptOrder.Dequeue());
        return k;
    }

    public IslandPlan Home(int worldSeed)
    {
        lock (keptLock)
        {
            var k = KeptFor(worldSeed);
            return k.home ??= IslandPlan.MakeHome(worldSeed);
        }
    }

    public IslandPlan Wreck(int worldSeed)
    {
        lock (keptLock)
        {
            var k = KeptFor(worldSeed);
            return k.wreck ??= IslandPlan.MakeWreck(worldSeed, Home(worldSeed));
        }
    }

    public IslandPlan Forest(int worldSeed)
    {
        lock (keptLock)
        {
            var k = KeptFor(worldSeed);
            return k.forest ??= IslandPlan.MakeForest(worldSeed, Home(worldSeed));
        }
    }

    public Vector2 ForestCentre(int worldSeed) => IslandPlan.ForestCentreFrom(Home(worldSeed));

    public IslandPlan For(int worldSeed, int i, int j)
    {
        long round = World.Rounds(i, 0.0, IslandPlan.Square, World.SquaresAround);
        if (round != 0) return For(worldSeed, (int)(i - round * World.SquaresAround), j)?.Moved(round * World.Around);
        if (i == 0 && j == 0) return Home(worldSeed);
        var p = IslandPlan.OfSquare(worldSeed, i, j);
        if (p == null || IslandPlan.Crowds(ForestCentre(worldSeed), p)) return null;
        return p;
    }

    public void Near(int worldSeed, Vector2 xz, float range, List<IslandPlan> into)
    {
        into.Clear();
        var from = Source;
        float reach = range + IslandPlan.Wander + 700f;
        int i0 = Mathf.FloorToInt((xz.x - reach) / IslandPlan.Square + 0.5f), i1 = Mathf.FloorToInt((xz.x + reach) / IslandPlan.Square + 0.5f);
        int j0 = Mathf.FloorToInt((xz.y - reach) / IslandPlan.Square + 0.5f), j1 = Mathf.FloorToInt((xz.y + reach) / IslandPlan.Square + 0.5f);
        var made = from != null ? new List<IslandPlan>() : null;
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                if (made != null)
                {
                    made.Clear();
                    from.In(worldSeed, i, j, made);
                    foreach (var m in made)
                        if ((m.centre - xz).magnitude - m.half <= range) into.Add(m);
                    continue;
                }
                var p = For(worldSeed, i, j);
                if (p != null && (p.centre - xz).magnitude - p.half <= range) into.Add(p);
            }
        if (SourceAlone) return;
        if (made != null) AddNear(Home(worldSeed), xz, range, into);
        AddNear(Wreck(worldSeed), xz, range, into);
        AddNear(Forest(worldSeed), xz, range, into);
    }

    static void AddNear(IslandPlan p, Vector2 xz, float range, List<IslandPlan> into)
    {
        p = p.Moved(World.Near(p.centre.x, xz.x) - p.centre.x);
        if ((p.centre - xz).magnitude - p.half <= range) into.Add(p);
    }

    public void Keep(InlandPlants.Stand stand)
    {
        lock (stands)
        {
            stands.RemoveAll(s => s.plan == stand.plan);
            stands.Add(stand);
        }
    }

    public void Drop(IslandPlan plan)
    {
        lock (stands) stands.RemoveAll(s => s.plan == plan);
    }

    public float DenseAt(Vector2 world)
    {
        lock (stands)
            foreach (var s in stands)
            {
                var local = world - s.plan.centre;
                if (Mathf.Abs(local.x) <= s.plan.half && Mathf.Abs(local.y) <= s.plan.half) return s.DenseAt(local);
            }
        return 0f;
    }
}
