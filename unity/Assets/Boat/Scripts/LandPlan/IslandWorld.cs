// The islands' world (R30): the context that owns what the islands' plan once kept in statics. It holds the source of islands and whether it stands alone, the focus (where the eye is and on which seed), the counters of changes and of islands being made, the generation options (rocks and plants hidden), the inland plants' stands raised in play, the valley isle's ground when it is handed in (I22), the near isle's (#1571), the Evening Door's (#1625), the caps' isle's (-cap-town) and the isle of whichever town is asked for (StandTown, -town), and the kept home, wreck, forest, valley, near, Evening Door, caps' and town's islands of each seed, at most SeedsKept seeds, the oldest let go first and all of them by Forget. IslandPlan's statics read and write the current world (IslandWorld.Current); a test or a tool may make its own world and ask it alone, or Use one in place of the current. A world's kept islands are its own: MakeKeptHome, MakeWreck, MakeForest, MakeValley, MakeNearIsle, MakeEveningDoor and MakeCapsIsle hand a caller fresh ones to change. The places of the valley isle, the near isle and the Evening Door are kept clear whether or not their ground is handed in, so the other islands are the same either way.
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public readonly struct IslandOptions
{
    public readonly bool rocksHidden, beachPlantsHidden, inlandPlantsHidden, homePlaces, cayMade, homePlanted;

    public IslandOptions(bool rocksHidden = false, bool beachPlantsHidden = false, bool inlandPlantsHidden = false, bool homePlaces = false, bool cayMade = false, bool homePlanted = false)
    {
        this.rocksHidden = rocksHidden;
        this.beachPlantsHidden = beachPlantsHidden;
        this.inlandPlantsHidden = inlandPlantsHidden;
        this.homePlaces = homePlaces;
        this.cayMade = cayMade;
        this.homePlanted = homePlanted;
    }

    public IslandOptions WithRocksHidden(bool hidden) => new IslandOptions(hidden, beachPlantsHidden, inlandPlantsHidden, homePlaces, cayMade, homePlanted);

    public IslandOptions WithBeachPlantsHidden(bool hidden) => new IslandOptions(rocksHidden, hidden, inlandPlantsHidden, homePlaces, cayMade, homePlanted);

    public IslandOptions WithInlandPlantsHidden(bool hidden) => new IslandOptions(rocksHidden, beachPlantsHidden, hidden, homePlaces, cayMade, homePlanted);

    public IslandOptions WithHomePlaces(bool places) => new IslandOptions(rocksHidden, beachPlantsHidden, inlandPlantsHidden, places, cayMade, homePlanted);

    public IslandOptions WithCayMade(bool made) => new IslandOptions(rocksHidden, beachPlantsHidden, inlandPlantsHidden, homePlaces, made, homePlanted);

    public IslandOptions WithHomePlanted(bool planted) => new IslandOptions(rocksHidden, beachPlantsHidden, inlandPlantsHidden, homePlaces, cayMade, planted);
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
        public IslandPlan home, wreck, forest, valley, nearIsle, door, capsIsle, townIsle;
        public List<IslandPlan> spires;
        public IStandingIsles stoodBy;
        public List<(StandingIsle isle, IslandPlan plan)> standing;
    }

    readonly object keptLock = new();
    readonly Dictionary<int, KeptSeed> kept = new();
    readonly Queue<int> keptOrder = new();
    readonly List<InlandPlants.Stand> stands = new();
    int focusSeed = AnySeed, changes, making, sources;
    IIslandSource source;
    IMadeGround valleyGround, nearIsleGround, doorGround, capsIsleGround;
    Task valleyRead, doorRead;

    public const string OldLandAsked = "-old-land";

    public bool OldLand { get; set; } = CommandLine.Has(OldLandAsked);

    public bool CliffFeet { get; set; } = CliffFeetSwitch.OnIn(CommandLine.Given);

    public bool GreatFalls { get; set; } = GreatFallSwitch.OnIn(CommandLine.Given);
    public bool PathSteps { get; set; } = PathStepsSwitch.OnIn(CommandLine.Given);
    public bool LedgesPasses { get; set; } = LedgesSwitch.OnIn(CommandLine.Given);
    LedgesKept ledges;
    public string Assets { get; set; }

    public LedgesKept Ledges
    {
        get
        {
            if (!LedgesPasses) return null;
            lock (keptLock) return ledges ??= LedgesKept.Read(Assets);
        }
    }

    public bool TornFalls { get; set; } = TornFallsSwitch.OnIn(CommandLine.Given);

    public PlankPlace PlankTried { get; set; }

    public bool PlankWalks { get; set; } = CommandLine.Has(PlankPlaces.Asked);

    public bool RiversToFollow { get; set; } = RiverSwitch.OnIn(CommandLine.Given);

    public IslandWorld(IslandOptions options = default) => Options = options;

    public IslandOptions Options { get; set; }

    public bool MakeTheCay(bool made)
    {
        lock (keptLock)
        {
            if (Options.cayMade == made) return false;
            Options = Options.WithCayMade(made);
            kept.Clear();
            keptOrder.Clear();
            return true;
        }
    }

    public bool PlantHome(bool planted)
    {
        lock (keptLock)
        {
            if (Options.homePlanted == planted) return false;
            Options = Options.WithHomePlanted(planted);
            kept.Clear();
            keptOrder.Clear();
            return true;
        }
    }

    public IIslandSource Source
    {
        get => Volatile.Read(ref source);
        set
        {
            if (Interlocked.Exchange(ref source, value) != value) Interlocked.Increment(ref sources);
        }
    }

    public int Sources => Volatile.Read(ref sources);

    public bool SourceAlone { get; set; }

    public IMadeGround ValleyGround
    {
        get
        {
            valleyRead?.Wait();
            return Volatile.Read(ref valleyGround);
        }
        set => Volatile.Write(ref valleyGround, value);
    }

    public System.Func<IslandPlan, PlantedIsland> ValleyPlanted { get; set; }

    public void ReadsTheValley(Task reading) => valleyRead = reading;

    public IMadeGround NearIsleGround
    {
        get => Volatile.Read(ref nearIsleGround);
        set => Volatile.Write(ref nearIsleGround, value);
    }

    public IMadeGround EveningDoorGround
    {
        get
        {
            doorRead?.Wait();
            return Volatile.Read(ref doorGround);
        }
        set => Volatile.Write(ref doorGround, value);
    }

    public void ReadsTheEveningDoor(Task reading) => doorRead = reading;

    public IMadeGround CapsIsleGround
    {
        get => Volatile.Read(ref capsIsleGround);
        set => Volatile.Write(ref capsIsleGround, value);
    }

    public Vector2 Focus { get; set; }

    public Vector2 Going { get; set; }

    public float Unmade { get; set; } = float.MaxValue;

    public const int ThreadsForTwo = 6;

    public static bool ForTwo => LowWork.Threads.Count >= ThreadsForTwo;

    public float FocusHeight { get; set; }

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

    public void MakingEnds()
    {
        if (Interlocked.Decrement(ref making) == 0) CliffHold.LetRestingGo();
    }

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
            return k.home ??= IslandPlan.MakeHome(worldSeed, Options.homePlaces, Options.homePlanted);
        }
    }

    public IslandPlan Wreck(int worldSeed)
    {
        lock (keptLock)
        {
            var k = KeptFor(worldSeed);
            return k.wreck ??= IslandPlan.MakeWreck(worldSeed, Home(worldSeed), Options.cayMade);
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

    public IslandPlan Valley(int worldSeed)
    {
        var ground = ValleyGround;
        if (ground == null) return null;
        lock (keptLock)
        {
            var k = KeptFor(worldSeed);
            if (k.valley?.made == ground) return k.valley;
            k.valley = IslandPlan.MakeValley(worldSeed, ground);
            k.valley.planted = ValleyPlanted?.Invoke(k.valley);
            return k.valley;
        }
    }

    public IslandPlan NearIsle(int worldSeed)
    {
        var ground = NearIsleGround;
        if (ground == null) return null;
        lock (keptLock)
        {
            var k = KeptFor(worldSeed);
            if (k.nearIsle?.made != ground) k.nearIsle = IslandPlan.MakeNearIsle(worldSeed, ground);
            return k.nearIsle;
        }
    }

    public IslandPlan EveningDoor(int worldSeed)
    {
        var ground = EveningDoorGround;
        if (ground == null) return null;
        lock (keptLock)
        {
            var k = KeptFor(worldSeed);
            if (k.door?.made != ground) k.door = IslandPlan.MakeEveningDoor(worldSeed, ground);
            return k.door;
        }
    }

    sealed class TownStood
    {
        public TownSpot spot;
        public IMadeGround ground;
    }

    TownStood town;

    public void StandTown(TownSpot spot, IMadeGround ground) => Volatile.Write(ref town, ground == null ? null : new TownStood { spot = spot, ground = ground });

    public IslandPlan TownIsle(int worldSeed)
    {
        var stood = Volatile.Read(ref town);
        if (stood == null) return null;
        lock (keptLock)
        {
            var k = KeptFor(worldSeed);
            if (k.townIsle?.made != stood.ground) k.townIsle = IslandPlan.MakeTownIsle(stood.spot, worldSeed, stood.ground);
            return k.townIsle;
        }
    }

    static readonly List<IslandPlan> NoSpires = new();
    ISpiresStood spires, pools;

    public ISpiresStood SpiresFrom => Volatile.Read(ref spires);
    public ISpiresStood PoolsFrom => Volatile.Read(ref pools);

    public void StandSpires(ISpiresStood of)
    {
        Volatile.Write(ref spires, of);
        Forget();
    }

    ISpiresStood[] besides = System.Array.Empty<ISpiresStood>();

    public void StandBeside(ISpiresStood of)
    {
        var had = Volatile.Read(ref besides);
        var all = new ISpiresStood[had.Length + 1];
        had.CopyTo(all, 0);
        all[^1] = of;
        Volatile.Write(ref besides, all);
        Forget();
    }

    public T Beside<T>() where T : class, ISpiresStood
    {
        foreach (var of in Volatile.Read(ref besides))
            if (of is T asked) return asked;
        return null;
    }

    public void StandPools(ISpiresStood of)
    {
        Volatile.Write(ref pools, of);
        StandBeside(of);
    }

    public List<IslandPlan> Spires(int worldSeed)
    {
        var others = Volatile.Read(ref besides);
        if (SpiresFrom is not { } && others.Length == 0) return NoSpires;
        lock (keptLock)
            if (KeptFor(worldSeed).spires is { } known) return known;
        var stood = SpiresFrom is { } of ? of.Stood(worldSeed) : new List<SpireStood>();
        foreach (var other in others) stood.AddRange(other.Stood(worldSeed));
        var made = stood.ConvertAll(s => IslandPlan.MakeSpireIsle(s, worldSeed));
        lock (keptLock) return KeptFor(worldSeed).spires ??= made;
    }

    IStandingIsles standing;

    public IStandingIsles Standing
    {
        get => Volatile.Read(ref standing);
        set => Volatile.Write(ref standing, value);
    }

    public IReadOnlyList<(StandingIsle isle, IslandPlan plan)> StandingIn(int worldSeed)
    {
        var by = Standing;
        if (by == null) return System.Array.Empty<(StandingIsle, IslandPlan)>();
        lock (keptLock)
        {
            var k = KeptFor(worldSeed);
            if (k.stoodBy == by) return k.standing;
        }
        var isles = by.In(worldSeed);
        lock (keptLock)
        {
            var k = KeptFor(worldSeed);
            if (k.stoodBy == by) return k.standing;
            k.standing = new List<(StandingIsle, IslandPlan)>();
            foreach (var isle in isles) k.standing.Add((isle, IslandPlan.MakeStanding(isle)));
            k.stoodBy = by;
            return k.standing;
        }
    }

    public IslandPlan CapsIsle(int worldSeed)
    {
        var ground = CapsIsleGround;
        if (ground == null) return null;
        lock (keptLock)
        {
            var k = KeptFor(worldSeed);
            if (k.capsIsle?.made != ground) k.capsIsle = IslandPlan.MakeCapsIsle(worldSeed, ground);
            return k.capsIsle;
        }
    }

    public List<Vector3> HandMade(int worldSeed)
    {
        var avoid = new List<Vector3>();
        foreach (var p in new[] { Home(worldSeed), Wreck(worldSeed), Forest(worldSeed) }) avoid.Add(new Vector3(p.centre.x, p.centre.y, p.half));
        avoid.Add(new Vector3(IslandPlan.ValleyCentre.x, IslandPlan.ValleyCentre.y, IslandPlan.ValleyReach));
        avoid.Add(new Vector3(IslandPlan.NearIsleCentre.x, IslandPlan.NearIsleCentre.y, IslandPlan.NearIsleReach));
        avoid.AddRange(EveningDoorPlace.Kept);
        if (CapsIsleGround != null) avoid.Add(new Vector3(IslandPlan.CapsIsleCentre.x, IslandPlan.CapsIsleCentre.y, IslandPlan.CapsIsleHalf));
        if (Volatile.Read(ref town) is { } stood) avoid.Add(new Vector3(stood.spot.centre.x, stood.spot.centre.y, stood.spot.Half));
        return avoid;
    }

    public List<Vector3> KeptAtSea(int worldSeed)
    {
        var all = HandMade(worldSeed);
        if (SpiresFrom is { } of) all.AddRange(of.Circles(worldSeed));
        foreach (var other in Volatile.Read(ref besides)) all.AddRange(other.Circles(worldSeed));
        return all;
    }

    public List<Vector3> Stood(int worldSeed)
    {
        var all = HandMade(worldSeed);
        foreach (var p in Spires(worldSeed)) all.Add(new Vector3(p.centre.x, p.centre.y, p.half));
        return all;
    }

    public IslandPlan For(int worldSeed, int i, int j)
    {
        long round = World.Rounds(i, 0.0, IslandPlan.Square, World.SquaresAround);
        if (round != 0) return For(worldSeed, (int)(i - round * World.SquaresAround), j)?.Moved(round * World.Around);
        if (i == 0 && j == 0) return Home(worldSeed);
        var p = IslandPlan.OfSquare(worldSeed, i, j);
        if (p == null || IslandPlan.Crowds(ForestCentre(worldSeed), p) || IslandPlan.CrowdsValley(p) || IslandPlan.CrowdsNearIsle(p) || IslandPlan.CrowdsEveningDoor(p)) return null;
        return p;
    }

    public void Near(int worldSeed, Vector2 xz, float range, List<IslandPlan> into)
    {
        NearInWorld(worldSeed, World.Of(xz), range, into);
        if (World.By == Vector2.zero) return;
        for (int i = 0; i < into.Count; i++) into[i] = InScene(into[i]);
    }

    public const int InSceneKept = 256;
    readonly Dictionary<IslandPlan, IslandPlan> inScene = new(ReferenceComparer.Instance);
    Vector2 inSceneBy;

    IslandPlan InScene(IslandPlan p)
    {
        lock (inScene)
        {
            if (inSceneBy != World.By || inScene.Count > InSceneKept)
            {
                inScene.Clear();
                inSceneBy = World.By;
            }
            if (!inScene.TryGetValue(p, out var moved)) inScene[p] = moved = p.Moved(-World.By);
            return moved;
        }
    }

    sealed class ReferenceComparer : IEqualityComparer<IslandPlan>
    {
        public static readonly ReferenceComparer Instance = new();

        public bool Equals(IslandPlan a, IslandPlan b) => ReferenceEquals(a, b);

        public int GetHashCode(IslandPlan p) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(p);
    }

    public void NearInWorld(int worldSeed, Vector2 xz, float range, List<IslandPlan> into)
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
        var valley = Valley(worldSeed);
        if (valley != null) AddNear(valley, xz, range, into);
        var nearIsle = NearIsle(worldSeed);
        if (nearIsle != null) AddNear(nearIsle, xz, range, into);
        var door = EveningDoor(worldSeed);
        if (door != null) AddNear(door, xz, range, into);
        foreach (var isle in Spires(worldSeed)) AddNear(isle, xz, range, into);
        foreach (var (isle, plan) in StandingIn(worldSeed))
        {
            into.RemoveAll(isle.Crowded);
            AddNear(plan, xz, range, into);
        }
        var townIsle = TownIsle(worldSeed);
        if (townIsle != null)
        {
            var spot = Volatile.Read(ref town).spot;
            into.RemoveAll(spot.Crowded);
            AddNear(townIsle, xz, range, into);
        }
        var capsIsle = CapsIsle(worldSeed);
        if (capsIsle == null) return;
        into.RemoveAll(IslandPlan.CrowdsCapsIsle);
        AddNear(capsIsle, xz, range, into);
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
