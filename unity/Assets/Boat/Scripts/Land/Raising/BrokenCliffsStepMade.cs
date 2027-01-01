using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

// An island's cliffs in broken rock (#1660, -broken-cliffs), the half the core holds: the rock laid as the ground is worked out, so the grid leaves out its hole; the 4 m skin and its dark core, the 2 m skin and what is solid far off made on a worker with the island; what grows and lies on broken ground set on its new top or left out; which chunks come and go as the eye moves is CliffStream; raising, drawing and the solids in Unity are BrokenCliffsStep.cs. The Evening Door's ring (-evening-door-rock, only where the Door is handed in with its rock) goes the same way as another IBrokenRock: its cubes as chunks, its own skin for the feet, its loose stones laid many at a draw.
public sealed partial class BrokenCliffsStep : RaisingStep
{
    public sealed partial class Made
    {
        public IBrokenRock rock;
        public CliffStream stream;
        public CliffLook look, gorgeLook;
        public Handed[] kept;
        public CliffPacked[] cores;
        public CliffsLater later;
        public bool read;
        internal bool[] noGrass;
        public (CliffKey key, CliffSolid solid)[] feet;
        internal System.Func<List<ForestTrees.Tree>> grow;
        internal Task<IBrokenRock> reading;
        internal CliffsAsked asked;
        List<ForestTrees.Tree> standing;
        public List<ForestTrees.Tree> trees => grow == null || rock == null ? null : standing ??= TreesNow(((IslandCliffs)rock).cliffs, grow());
        public System.Func<int, int, bool> bare;
        public readonly Dictionary<CliffKey, Making> making = new();
    }

    public sealed class Making
    {
        public Task<Handed> work;
        public Handed handed;
        public CliffSolid solid;
        public Task baking;
    }

    public sealed class Handed
    {
        public CliffKey key;
        public CliffPacked rock, core;
        public GroundStep.Packed[] turf;
        public GroundStep.PackedLooks[] madeTurf;
        public ushort[] turfTris;
        public CliffSolid solid;
        public Vector3 lo, hi;

        public bool Turfed => turfTris != null && turfTris.Length > 0;

        public int Bytes => rock.Bytes + (Turfed ? turfTris.Length * 2 + (turf?.Length ?? 0) * TurfBytes + (madeTurf?.Length ?? 0) * MadeTurfBytes : 0);
    }

    public const float JoinedSquare = 1024f;
    public const int TurfBytes = 40, MadeTurfBytes = 72;

    public static bool On = BrokenCliffsSwitch.On(CommandLine.Given);
    public static string Folder;

    public override int MakeOrder => 1;
    public override bool MadeBeside => true;
    public override int RaiseOrder => 4;

    public static void Under(RaisedIsland island)
    {
        if (DoorRockHanded.Of(island.plan) is not { } door) return;
        var g = island.Of<Made>();
        g.look = CliffLook.Door;
        var cliffs = new DoorCliffs(door.Whole(), island.heights, island.n, island.step, island.plan.half);
        g.rock = cliffs;
        for (int k = 0; k < island.heights.Length; k++) island.verts[k].y = island.heights[k];
        if (island.looks == null) return;
        for (int k = 0; k < island.looks.Length; k++)
        {
            if (!cliffs.AmongRock(k)) continue;
            island.looks[k] = g.look.old;
            island.overs[k] = default;
        }
    }

    public static float[] Shoals(RaisedIsland island) => island.Of<Made>().rock is DoorCliffs door ? RockShoals.Laid(island.heights, island.n, island.step, island.plan.half, door.rock) : island.heights;

    public static System.Func<int, int, bool> Hole(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.rock == null && RockHanded.Of(island.plan) is { } brought) (g.rock, g.look, g.gorgeLook) = (brought.rock(island.heights, island.n, island.step, island.plan.half), brought.look, brought.look);
        if (g.rock == null && GorgeSwitch.On && GorgeHanded.Of(island.plan, island.worldSeed) is { } gorge)
        {
            g.rock = new GorgeRock(gorge, island.heights, island.n, island.step, island.plan.half);
            var worn = (GorgeRock)g.rock;
            if (On && Folder != null && Cliffs(island, g, worn.solid.Filled(island.heights, island.n, island.step, island.plan.half), worn) is { } beside) g.rock = new JoinedRock(worn, beside);
            g.gorgeLook = new CliffLook(gorge.cliff, gorge.turf);
            if (JoinedRock.LayersIn(g.rock) == null) g.look = g.gorgeLook;
        }
        if (g.rock == null && On && Folder != null) g.rock = Cliffs(island, g, StreetsOverRock.Heights(island));
        if (g.rock is not { } rock) return null;
        island.plan.Break((Vector2 at) => rock.StandsAt(at.x, at.y));
        return rock.Hole;
    }

    public static void Ahead(RaisedIsland island)
    {
        var plan = island.plan;
        if (plan.planted?.home != null) LowWork.Run(() =>
        {
            plan.planted?.home?.Ready();
            plan.WornPaths();
        });
    }

    public static void Begin(RaisedIsland island)
    {
        if (!On || Folder == null || !WorkKept.On || DoorRockHanded.Of(island.plan) != null || RockHanded.Of(island.plan) != null || Worn(island)) return;
        var g = island.Of<Made>();
        g.reading = LowWork.Run(() => KeptCliffs(island, g));
    }

    static bool Worn(RaisedIsland island) => GorgeSwitch.On && GorgeHanded.Of(island.plan, island.worldSeed) != null;

    static IBrokenRock KeptCliffs(RaisedIsland island, Made g)
    {
        var plan = island.plan;
        g.read = RockRead(island.Kept, out var asked, out var worked, out var chunks, out var kept, out var noGrass);
        if (!g.read) return null;
        (g.kept, g.noGrass) = (kept, noGrass);
        if (plan.Grown != null) g.grow = () => GrownForest.Place(plan, island.heights, island.n, island.step);
        return Broken(island, g, StreetsOverRock.Heights(island), asked, worked, chunks);
    }

    static IBrokenRock Cliffs(RaisedIsland island, Made g, float[] heights, GorgeRock beside = null)
    {
        if (g.reading?.Result is { } kept) return kept;
        var plan = island.plan;
        List<Vector2> standing = new(), palms = new();
        var trees = plan.Grown != null ? GrownForest.Place(plan, heights, island.n, island.step) : null;
        if (trees != null)
        {
            foreach (var t in trees) standing.Add(t.Local);
            g.grow = () => trees;
        }
        foreach (var p in island.Of<PalmsStep.Made>().Placed(island)) palms.Add(p.Foot);
        g.asked = CliffsHanded.Of(plan, island.worldSeed, heights, island.n, island.step, standing, palms);
        if (g.asked != null && beside != null) g.asked.leaves = beside.CloseBy;
        if (g.asked != null && RiverGround.In(plan.made)?.land.great is { } great) g.asked.leaves = great.CloseBy;
        return g.asked == null ? null : Broken(island, g, heights, g.asked, null, null, beside != null);
    }

    static IBrokenRock Broken(RaisedIsland island, Made g, float[] heights, CliffsAsked asked, RockWorked worked, int[] chunks, bool byAGorge = false)
    {
        var (page, aslant) = CliffLayersSwitch.On ? (asked.page, asked.aslant) : (null, null);
        bool held = page is { heldEdges: true };
        bool feet = IslandWorld.Current.CliffFeet && !HeapsSwitch.On && !byAGorge && page?.flows == null && page?.masses == null && aslant == null;
        if (!feet && (page != null || aslant != null)) worked ??= WornRockKept.Read(asked.workedFile, heights, asked.kept?.Count ?? 0);
        var cliffs = new BrokenCliffs(held ? island.heights : heights, island.n, island.step, island.plan.half, asked.seed, WallSets.Of(Folder, asked.rock), asked.kept, default, page, asked.wet, worked, asked.leaves, IslandWorld.Current.OldLand && asked.closes == null, asked.closes, asked.choked, aslant, feet, covered: held ? StreetsOverRock.Covered(island) : null, hewn: byAGorge ? null : PlankWalkStep.Hewn(island));
        island.plan.rockAfar?.Found?.LetGo();
        if (!cliffs.Any) return null;
        g.look = CliffLook.Of(page, asked.cliff, asked.turf).InTheLee(asked.lee);
        if (cliffs.feet && CliffLook.LawnBy(cliffs, island.plan.made) is { } lawn) g.look = g.look.OnLawn(lawn);
        return new IslandCliffs(cliffs, chunks) { Stands = island.plan.town == null ? null : () => TownOn(island, cliffs) };
    }

    static StandsOnRock TownOn(RaisedIsland island, BrokenCliffs cliffs)
    {
        var plan = island.plan;
        var (fine, heights) = (island.fine, island.heights);
        int n = island.n;
        float step = island.step;
        float Ground(float x, float z)
        {
            int i = Mathf.Clamp(Mathf.FloorToInt((x + plan.half) / step), 0, n - 2), j = Mathf.Clamp(Mathf.FloorToInt((z + plan.half) / step), 0, n - 2);
            return fine != null && fine.Holds(i, j) || cliffs.InHole(x, z) ? float.NaN : BeachPlants.GroundAt(heights, n, step, plan.half, new Vector2(x, z));
        }
        return plan.town((at, round) => cliffs.HoleWithin(at.x - round, at.y - round, at.x + round, at.y + round)) is { } town ? new StandsOnRock(fine, Ground, town) : null;
    }

    public static IRockAfar FromAfar(IslandPlan plan, int worldSeed)
    {
        if (!On || Folder == null || CliffsHanded.Of(plan, worldSeed, null, 0, 0f, null, null) is not { } asked) return null;
        var page = CliffLayersSwitch.On ? asked.page : null;
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = asked.fine.Shape(new Vector2(i * step - plan.half, j * step - plan.half), out _, out _, out _);
        });
        var cliffs = new BrokenCliffs(heights, n, step, plan.half, asked.seed, WallSets.Of(Folder, asked.rock), page: page, wet: asked.wet, shut: IslandWorld.Current.OldLand, fromAfar: true);
        return cliffs.Any ? new RockAfar(cliffs, plan.half, CliffLook.Of(page, asked.cliff, asked.turf), asked.rock) : null;
    }

    public static List<ForestTrees.Tree> TreesNow(BrokenCliffs cliffs, List<ForestTrees.Tree> trees)
    {
        const int Some = 64;
        var now = trees.ToArray();
        LowWork.For(0, (now.Length + Some - 1) / Some, part =>
        {
            var seen = new BrokenCliffs.Seen();
            for (int k = part * Some; k < Mathf.Min(now.Length, (part + 1) * Some); k++) now[k] = TreeNowAs(cliffs, now[k], seen);
        });
        var left = new List<ForestTrees.Tree>(now);
        left.RemoveAll(t => t.tip == t.foot);
        return left;
    }

    static ForestTrees.Tree TreeNowAs(BrokenCliffs cliffs, ForestTrees.Tree t, BrokenCliffs.Seen seen)
    {
        var now = CliffTrees.Now(cliffs, t.foot, seen, out var at, out var up);
        if (now == TreeNow.Stands) return t;
        float tall = now == TreeNow.Gone ? 0f : (t.tip - t.foot).magnitude;
        t.foot = now == TreeNow.Fell ? new Vector3(at.x, Mathf.Max(at.y, FellNoLowerThan), at.z) : at;
        t.tip = t.foot + up * tall;
        return t;
    }

    public const float FellNoLowerThan = 0.2f;

    public static List<ForestTrees.Tree> TreesOf(RaisedIsland island) => island.Of<Made>().trees;

    public static System.Func<Vector2, bool> Changed(RaisedIsland island)
    {
        if (island.Of<Made>().rock is not { } rock) return null;
        if (JoinedRock.GorgeIn(rock) is { } gorge) return at => rock.Changed(at.x, at.y) || gorge.KeptClear(at);
        return at => rock.Changed(at.x, at.y);
    }

    public static System.Func<int, int, bool> NoGrass(RaisedIsland island)
    {
        if (island.Of<Made>().rock is not { } rock) return null;
        int q = island.n - 1;
        var bare = island.Of<Made>().noGrass ??= new bool[q * q];
        if (!island.Of<Made>().read) FindBare(rock, bare, q, island.step, island.plan.half);
        return BareAt(bare, q);
    }

    static System.Func<int, int, bool> BareAt(bool[] bare, int q) => (i, j) => bare[j * q + i];

    static void FindBare(IBrokenRock rock, bool[] bare, int q, float step, float half)
    {
        int wide = 2 * q + 1;
        var known = new byte[wide * wide];
        bool Changed(int a, int b)
        {
            ref byte here = ref known[b * wide + a];
            if (here == 0) here = rock.Changed(a * 0.5f * step - half, b * 0.5f * step - half) ? (byte)2 : (byte)1;
            return here == 2;
        }
        LowWork.For(0, q, j =>
        {
            for (int i = 0; i < q; i++)
            {
                if (!rock.Hole(i, j)) continue;
                bool any = false;
                for (int c = 0; c < 9 && !any; c++) any = Changed(2 * i + c % 3, 2 * j + c / 3);
                bare[j * q + i] = any;
            }
        });
    }

    public static void Seat(RaisedIsland island, PlantsStep.Made plants)
    {
        if (island.Of<Made>().rock is not { } rock) return;
        Seat(plants.beach, rock, p => p.at, (p, at) => { p.at = at; return p; });
        Seat(plants.inland, rock, p => p.at, (p, at) => { p.at = at; return p; });
        Seat(plants.flora, rock, p => p.at, (p, at) => { p.at = at; return p; });
        if (rock is IslandCliffs broken) (plants.inland ??= new List<InlandPlants.Piece>()).AddRange(LedgePlants.On(broken.cliffs));
        if (rock is DoorCliffs door) (plants.inland ??= new List<InlandPlants.Piece>()).AddRange(LedgePlants.On(door.rock));
        plants.fallen?.RemoveAll(f =>
        {
            for (int k = -2; k <= 2; k++)
            {
                var at = f.Middle + f.Way * (f.length * 0.25f * k);
                if (rock.Changed(at.x, at.y)) return true;
            }
            return false;
        });
    }

    public static void PalmsOff(RaisedIsland island)
    {
        if (island.Of<Made>().rock is { } rock) island.Of<PalmsStep.Made>().palms?.RemoveAll(p => rock.Changed(p.at.x, p.at.z));
    }

    public static void Seat(RaisedIsland island, IslandPlanting planting)
    {
        if (planting == null || island.Of<Made>().rock is not { } rock) return;
        planting.pieces.RemoveAll(p => p.stem > 0f && rock.Changed(p.at.x, p.at.z));
        planting.shade.RemoveAll(s => rock.Changed(s.foot.x, s.foot.y));
        Seat(planting.pieces, rock);
    }

    public static void Seat(RaisedIsland island, List<PlantedPiece> low)
    {
        if (island.Of<Made>().rock is { } rock) Seat(low, rock);
    }

    const float BankWide = 0.9f;

    static void Seat(List<PlantedPiece> pieces, IBrokenRock rock)
    {
        pieces.RemoveAll(p => PlantBanks.Is(p.kind) && (p.kind == IslandPlant.BankMoss && rock is IslandCliffs { cliffs: { Faced: true } } || BankGone(rock, p.at)));
        Seat(pieces, rock, p => p.at, (p, at) => { p.at = at; return p; });
    }

    static bool BankGone(IBrokenRock rock, Vector3 at) => rock.Changed(at.x - BankWide, at.z) || rock.Changed(at.x + BankWide, at.z) || rock.Changed(at.x, at.z - BankWide) || rock.Changed(at.x, at.z + BankWide);

    static void Seat<T>(List<T> things, IBrokenRock rock, System.Func<T, Vector3> of, System.Func<T, Vector3, T> to)
    {
        if (things == null) return;
        int kept = 0;
        for (int k = 0; k < things.Count; k++)
        {
            var at = of(things[k]);
            if (rock.Seated(ref at)) things[kept++] = to(things[k], at);
        }
        things.RemoveRange(kept, things.Count - kept);
    }

    public override void Make(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.rock is not { } rock) return;
        g.stream = new CliffStream(rock.Chunks);
        var keys = new List<CliffKey>();
        for (int level = rock.Chunks.KeptTo; level >= 0; level--)
            if (rock.Chunks.Solids && level == CliffKey.Feet) g.later = new CliffsLater(island.plan, rock, rock.Chunks.At(level));
            else keys.AddRange(rock.Chunks.At(level));
        if (!g.read)
        {
            g.kept = new Handed[keys.Count];
            LowWork.For(0, keys.Count, k => g.kept[k] = Work(island.plan, rock, keys[k]));
        }
        g.cores = System.Array.ConvertAll(g.kept, k => k.core);
        g.feet = new List<(CliffKey, CliffSolid)>(rock.Standing()).ToArray();
        g.bare = NoGrass(island);
        (rock as IslandCliffs)?.cliffs.ForgetColumns();
        foreach (var p in g.kept) g.stream.Standing(p.key);
        g.reading = null;
        var asked = g.asked;
        g.asked = null;
        if (g.later == null || !WorkKept.On) return;
        g.later.Afterwards = WorkKept.Written;
        if (g.read || asked == null || rock is not IslandCliffs broken) return;
        var land = island.Kept;
        RockKeep(land, asked, broken, g.noGrass, g.kept);
        g.later.Afterwards = () =>
        {
            RockParts.KeepWedged(land, broken.cliffs.Worked());
            WorkKept.Written();
        };
    }

    public static Handed Work(IslandPlan plan, IBrokenRock rock, CliffKey key) => Work(plan, rock, key, out _);

    public static Handed Work(IslandPlan plan, IBrokenRock rock, CliffKey key, out CliffPiece piece)
    {
        piece = rock.Piece(key, out var solid);
        var handed = new Handed { key = key, rock = new CliffPacked(piece.rock), solid = solid, lo = piece.lo, hi = piece.hi };
        if (piece.core != null) handed.core = new CliffPacked(piece.core);
        if (!piece.ground.Empty) Turf(plan, piece.ground, handed);
        return handed;
    }

    static void Turf(IslandPlan plan, CliffPiece.Part ground, Handed into)
    {
        int count = ground.corners.Length;
        into.turfTris = CliffPacked.Short(ground.tris);
        if (plan.made == null) into.turf = new GroundStep.Packed[count];
        else into.madeTurf = new GroundStep.PackedLooks[count];
        for (int k = 0; k < count; k++)
        {
            var at = ground.corners[k].at;
            var local = new Vector2(at.x, at.z);
            plan.Shape(plan.centre + local, out float coral, out float rock, out _);
            var colour = new Color(coral, rock, 0f, 1f);
            var way = ground.Way(k);
            if (plan.made == null)
            {
                into.turf[k] = new GroundStep.Packed { position = at, normal = way, color = colour };
                continue;
            }
            Vector4 look = MadeLooks.Drawn(plan.made, local, out bool water, out var over);
            if (water) colour.a = 0f;
            into.madeTurf[k] = new GroundStep.PackedLooks { position = at, normal = way, color = colour, look = look, over = over };
        }
    }

    public override bool Busy(RaisedIsland island) => island.Of<Made>() is { stream: { } stream } g && (g.later != null || stream.Busy);
}
