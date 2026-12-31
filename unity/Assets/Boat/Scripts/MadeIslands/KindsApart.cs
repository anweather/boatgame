using System;
using System.Collections.Generic;
using UnityEngine;

// Where the new kinds of island stand when more than one kind is asked for in one world: the sleeping hills, the spires, the stems, the cuts, the pools and the one island with the Japanese castle, placed in one order by one rule, for each kind alone knows nothing of the others. No two of them within Apart of each other, whatever their kinds, and none within sight of home: the great spires, seen farthest, past their own sight. First one of each kind, the one that can move least before the others, then the rest while there is room; one that finds no place does not stand, for the world is 240 km by 120. A kind alone keeps its own rule and its own places (Shared is null). A pure function of the world's seed, the kinds asked for and what already stands there, so every machine of a crew has the same.
[Flags]
public enum NewKinds { None = 0, Hills = 1, Spires = 2, Stems = 4, Cuts = 8, Pools = 16, Castle = 32, All = 63, Dam = 64 }

public sealed class KindsApart
{
    public const float Apart = 60000f, SightOfHome = 45000f;

    public readonly List<(HillLine line, Vector2 at)> hills = new();
    public readonly List<SpirePlace> spires = new();
    public readonly List<StemPlace> stems = new();
    public readonly List<CutPlace> cuts = new();
    public readonly List<PoolPlace> pools = new();
    public CastleIslePlace? castle { get; private set; }
    public Vector2? dam { get; private set; }

    readonly int world;
    readonly List<PlacedIsland> placed;
    readonly WorldSites sites;
    readonly List<Vector3> kept;
    readonly List<Vector2> stood = new();
    readonly List<HillNeighbour> neighbours;

    static readonly Dictionary<(int, NewKinds, float), KindsApart> made = new();

    public static NewKinds Asked { get; } = (HillSwitch.On ? NewKinds.Hills : 0) | (SpireSwitch.On ? NewKinds.Spires : 0) | (StemSwitch.On ? NewKinds.Stems : 0) | (CutSwitch.On ? NewKinds.Cuts : 0) | (PoolSwitch.On ? NewKinds.Pools : 0) | (CastleIsleSwitch.On ? NewKinds.Castle : 0);

    public static HillLine[] HillLines => HillSwitch.IsNear
        ? Array.ConvertAll(SleepingHillPlace.All, l => l.key == SleepingHillPlace.TheCitys ? SleepingHillPlace.NearHome : l)
        : SleepingHillPlace.All;

    public static KindsApart Shared(int world) => ((int)Asked & ((int)Asked - 1)) == 0 ? null : Of(world, Asked, HillLines);

    public static KindsApart Of(int world, NewKinds kinds, HillLine[] lines)
    {
        lock (made)
        {
            var key = (world, kinds, lines[0].bearing);
            return made.TryGetValue(key, out var known) ? known : made[key] = new KindsApart(world, kinds, lines);
        }
    }

    public IReadOnlyList<Vector2> Stood => stood;

    KindsApart(int world, NewKinds kinds, HillLine[] lines)
    {
        this.world = world;
        kept = new IslandWorld().HandMade(world);
        placed = IslandLayout.All(world, kept);
        sites = WorldSites.Make(world, placed);
        neighbours = HillsHanded.Neighbours(world, true);
        neighbours.Add(new HillNeighbour(World.HomeCentre, 0f, SightOfHome));
        var asks = new List<Action>[] { Hills(kinds, lines), Spires(kinds), Cuts(kinds), Pools(kinds), Stems(kinds), Castle(kinds) };
        for (int turn = 0; Array.Exists(asks, a => turn < a.Count); turn++)
            foreach (var kind in asks)
                if (turn < kind.Count) kind[turn]();
        if (kinds.HasFlag(NewKinds.Dam)) Dam();
    }

    void Stands(Vector2 at)
    {
        stood.Add(at);
        neighbours.Add(new HillNeighbour(at, 0f, Apart));
    }

    Vector2? Free(SpireAsked asked)
    {
        float least = asked.size == SpireSize.Great ? SpireIslesHanded.GreatSeenTo : SightOfHome;
        return SpirePlaces.Free(asked, placed, sites, kept, at => Clear(at, least));
    }

    bool Clear(Vector2 at, float fromHome) => World.Distance(at, World.HomeCentre) >= fromHome && stood.TrueForAll(s => World.Distance(at, s) >= Apart);

    List<Action> Hills(NewKinds kinds, HillLine[] lines) => !kinds.HasFlag(NewKinds.Hills) ? new() : new List<HillLine>(lines).ConvertAll<Action>(line => () =>
    {
        float reach = HillsHanded.HillOf(line).reach;
        if (SleepingHillPlace.Choose(line, reach, neighbours) is not { } at) return;
        hills.Add((line, at));
        Stands(at);
    });

    List<Action> Spires(NewKinds kinds) => !kinds.HasFlag(NewKinds.Spires) ? new() : Numbered(SpirePlaces.Asked(world), (asked, k) =>
    {
        if (Free(asked) is not { } at) return;
        spires.Add(new SpirePlace(asked.size, SpirePlaces.SeedOf(world, k), at));
        Stands(at);
    });

    List<Action> Stems(NewKinds kinds) => !kinds.HasFlag(NewKinds.Stems) ? new() : Numbered(StemPlaces.Asked(world), (asked, k) =>
    {
        if (Free(asked) is not { } at) return;
        stems.Add(new StemPlace(StemPlaces.SeedOf(world, k), at));
        Stands(at);
    });

    List<Action> Cuts(NewKinds kinds) => !kinds.HasFlag(NewKinds.Cuts) ? new() : Numbered(CutPlaces.Asked(world), (asked, k) =>
    {
        if (Free(asked) is not { } at) return;
        cuts.Add(CutPlaces.At(world, k, at));
        Stands(at);
    });

    List<Action> Pools(NewKinds kinds) => !kinds.HasFlag(NewKinds.Pools) ? new() : Numbered(new List<Vector2>(PoolPlaces.Asked(world)), (asked, k) =>
    {
        if (PoolPlaces.Nearest(asked, placed, kept, at => Clear(at, SightOfHome)) is not { } at) return;
        pools.Add(new PoolPlace(PoolPlaces.SeedOf(world, k), at));
        Stands(at);
    });

    List<Action> Castle(NewKinds kinds) => !kinds.HasFlag(NewKinds.Castle) ? new() : new List<Action>
    {
        () =>
        {
            if (Free(CastlePlaces.Asked(world)) is not { } at) return;
            castle = new CastleIslePlace(at);
            Stands(at);
        },
    };

    void Dam()
    {
        if (SpirePlaces.Free(DamPlaces.Asked(world), placed, sites, kept, at => World.Distance(at, World.HomeCentre) >= SightOfHome && stood.TrueForAll(s => World.Distance(at, s) >= DamPlaces.Apart)) is not { } at) return;
        dam = at;
        Stands(at);
    }

    static List<Action> Numbered<T>(List<T> asked, Action<T, int> stand)
    {
        var all = new List<Action>();
        for (int k = 0; k < asked.Count; k++)
        {
            int n = k;
            all.Add(() => stand(asked[n], n));
        }
        return all;
    }
}
