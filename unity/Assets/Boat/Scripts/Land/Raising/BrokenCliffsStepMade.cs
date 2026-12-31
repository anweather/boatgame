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
        public string print;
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
        if (g.rock == null && RockHanded.Of(island.plan) is { } brought) (g.rock, g.look) = (brought.rock(island.heights, island.n, island.step, island.plan.half), brought.look);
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
        var print = WorkKept.Print("broken rock", plan);
        print.Add(island.worldSeed);
        print.Add(island.n);
        print.Add(plan.streetsByTheMetre ? 1 : 0);
        g.print = print.Said();
        RockWorked worked = null;
        CliffsAsked asked = null;
        g.read = WorkKept.Read(g.print, r => (asked, worked) = (AskedOf(r), Taken(r, g)));
        if (!g.read)
        {
            (g.kept, g.noGrass) = (null, null);
            return null;
        }
        if (plan.Grown != null) g.grow = () => GrownForest.Place(plan, island.heights, island.n, island.step);
        return Broken(island, g, StreetsOverRock.Heights(island), asked, worked);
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
        return g.asked == null ? null : Broken(island, g, heights, g.asked, null);
    }

    static IBrokenRock Broken(RaisedIsland island, Made g, float[] heights, CliffsAsked asked, RockWorked worked)
    {
        var (page, aslant) = CliffLayersSwitch.On ? (asked.page, asked.aslant) : (null, null);
        if (page != null || aslant != null) worked ??= WornRockKept.Read(asked.workedFile, heights, asked.kept?.Count ?? 0);
        var cliffs = new BrokenCliffs(page is { heldEdges: true } ? island.heights : heights, island.n, island.step, island.plan.half, asked.seed, WallSets.Of(Folder, asked.rock), asked.kept, default, page, asked.wet, worked, asked.leaves, IslandWorld.Current.OldLand && asked.closes == null, asked.closes, asked.choked, aslant, page is { heldEdges: true } ? StreetsOverRock.Covered(island) : null);
        if (cliffs.Any) g.look = CliffLook.Of(page, asked.cliff, asked.turf).InTheLee(asked.lee);
        return cliffs.Any ? new IslandCliffs(cliffs) : null;
    }

    static CliffsAsked AskedOf(BinaryReader r)
    {
        var asked = new CliffsAsked { rock = r.ReadString(), page = LayerPage.Of(r.ReadString()), wet = r.ReadBoolean(), seed = r.ReadInt32(), lee = r.ReadSingle() };
        if (r.Take<Color>() is { } colours) (asked.cliff, asked.turf) = (colours[0], colours[1]);
        if (r.Take<Vector4>() is { } rounds) asked.aslant = new RockAslant(rounds);
        if (r.Take<KeptRound>() is { } kept) asked.kept = new List<KeptRound>(kept);
        return asked;
    }

    static RockWorked Taken(BinaryReader r, Made g)
    {
        var worked = r.TakeWorked();
        g.noGrass = r.Take<bool>();
        g.kept = new Handed[r.ReadInt32()];
        for (int k = 0; k < g.kept.Length; k++)
        {
            var one = g.kept[k] = new Handed { key = new CliffKey(r.ReadInt32(), r.ReadInt32(), r.ReadInt32(), r.ReadInt32()) };
            one.rock = new CliffPacked(r.Take<CliffPiece.Corner>(), r.Take<ushort>());
            one.core = new CliffPacked(r.Take<CliffPiece.Corner>(), r.Take<ushort>());
            one.turf = r.Take<GroundStep.Packed>();
            one.madeTurf = r.Take<GroundStep.PackedLooks>();
            one.turfTris = r.Take<ushort>();
            var ends = r.Take<Vector3>();
            (one.lo, one.hi) = (ends[0], ends[1]);
        }
        return worked;
    }

    static void Keep(string print, CliffsAsked asked, BrokenCliffs cliffs, bool[] noGrass, Handed[] kept) => WorkKept.Write(print, w =>
    {
        w.Write(asked.rock);
        w.Write(asked.page?.name ?? "");
        w.Write(asked.wet);
        w.Write(asked.seed);
        w.Write(asked.lee);
        w.Put(new[] { asked.cliff, asked.turf });
        w.Put(asked.aslant?.rounds);
        w.Put(asked.kept?.ToArray());
        w.Put(cliffs.Worked());
        w.Put(noGrass);
        w.Write(kept.Length);
        foreach (var one in kept)
        {
            foreach (int v in new[] { one.key.level, one.key.x, one.key.y, one.key.z }) w.Write(v);
            w.Put(one.rock.corners);
            w.Put(one.rock.tris);
            w.Put(one.core.corners);
            w.Put(one.core.tris);
            w.Put(one.turf);
            w.Put(one.madeTurf);
            w.Put(one.turfTris);
            w.Put(new[] { one.lo, one.hi });
        }
    });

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
        float step = island.step, half = island.plan.half;
        var bare = island.Of<Made>().noGrass ??= new bool[q * q];
        int wide = 2 * q + 1;
        var known = island.Of<Made>().read ? null : new byte[wide * wide];
        bool Changed(int a, int b)
        {
            ref byte here = ref known[b * wide + a];
            if (here == 0) here = rock.Changed(a * 0.5f * step - half, b * 0.5f * step - half) ? (byte)2 : (byte)1;
            return here == 2;
        }
        if (known != null) LowWork.For(0, q, j =>
        {
            for (int i = 0; i < q; i++)
            {
                if (!rock.Hole(i, j)) continue;
                bool any = false;
                for (int c = 0; c < 9 && !any; c++) any = Changed(2 * i + c % 3, 2 * j + c / 3);
                bare[j * q + i] = any;
            }
        });
        return (i, j) => bare[j * q + i];
    }

    public static void Seat(RaisedIsland island, PlantsStep.Made plants)
    {
        if (island.Of<Made>().rock is not { } rock) return;
        Seat(plants.beach, rock, p => p.at, (p, at) => { p.at = at; return p; });
        Seat(plants.inland, rock, p => p.at, (p, at) => { p.at = at; return p; });
        Seat(plants.flora, rock, p => p.at, (p, at) => { p.at = at; return p; });
        if (rock is IslandCliffs broken) (plants.inland ??= new List<InlandPlants.Piece>()).AddRange(LedgePlants.On(broken.cliffs));
        if (rock is DoorCliffs door) (plants.inland ??= new List<InlandPlants.Piece>()).AddRange(LedgePlants.On(door.rock));
        island.Of<PalmsStep.Made>().palms?.RemoveAll(p => rock.Changed(p.at.x, p.at.z));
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
        if (!g.read && asked != null && g.print != null) Keep(g.print, asked, ((IslandCliffs)rock).cliffs, g.noGrass, g.kept);
        g.later.Afterwards = WorkKept.Written;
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
