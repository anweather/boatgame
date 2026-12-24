using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// An island's cliffs in broken rock (#1660, -broken-cliffs), the half the core holds: the rock laid as the ground is worked out, so the grid leaves out its hole; the 4 m skin and its dark core, the 2 m skin and what is solid far off made on a worker with the island; what grows and lies on broken ground set on its new top or left out; which chunks come and go as the eye moves is CliffStream; raising, drawing and the solids in Unity are BrokenCliffsStep.cs. The Evening Door's ring (-evening-door-rock, only where the Door is handed in with its rock) goes the same way as another IBrokenRock: its cubes as chunks, its own skin for the feet, its loose stones laid many at a draw.
public sealed partial class BrokenCliffsStep : RaisingStep
{
    public sealed partial class Made
    {
        public IBrokenRock rock;
        public CliffStream stream;
        public CliffLook look;
        public Handed[] kept;
        public CliffPacked[] cores;
        public CliffsLater later;
        public (CliffKey key, CliffSolid solid)[] feet;
        internal List<ForestTrees.Tree> grown;
        List<ForestTrees.Tree> standing;
        public List<ForestTrees.Tree> trees => grown == null ? null : standing ??= TreesNow(((IslandCliffs)rock).cliffs, grown);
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
    public override int RaiseOrder => 4;

    public static void Under(RaisedIsland island)
    {
        if (DoorRockHanded.Of(island.plan) is not { } door) return;
        var g = island.Of<Made>();
        g.look = CliffLook.Door;
        var cliffs = new DoorCliffs(door, island.heights, island.n, island.step, island.plan.half);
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

    public static System.Func<int, int, bool> Hole(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.rock == null && GorgeSwitch.On && GorgeHanded.Of(island.plan, island.worldSeed) is { } gorge)
        {
            g.rock = new GorgeRock(gorge, island.heights, island.n, island.step, island.plan.half);
            var worn = (GorgeRock)g.rock;
            if (On && Folder != null && Cliffs(island, g, worn.solid.Filled(island.heights, island.n, island.step, island.plan.half)) is { } beside) g.rock = new JoinedRock(worn, beside);
            g.look = new CliffLook(gorge.cliff, gorge.turf);
        }
        if (g.rock == null && On && Folder != null) g.rock = Cliffs(island, g, island.heights);
        if (g.rock is not { } rock) return null;
        island.plan.Break((Vector2 at) => rock.StandsAt(at.x, at.y));
        return rock.Hole;
    }

    public static void Ahead(RaisedIsland island)
    {
        if (On && Folder != null) LowWork.Run(() => island.plan.VillageGround);
    }

    static IBrokenRock Cliffs(RaisedIsland island, Made g, float[] heights)
    {
        var plan = island.plan;
        List<Vector2> standing = new(), palms = new();
        var trees = plan.Grown != null ? GrownForest.Place(plan, heights, island.n, island.step) : null;
        if (trees != null)
            foreach (var t in trees) standing.Add(t.Local);
        foreach (var p in island.Of<PalmsStep.Made>().Placed(island)) palms.Add(p.Foot);
        var asked = CliffsHanded.Of(plan, island.worldSeed, heights, island.n, island.step, standing, palms);
        if (asked == null) return null;
        var cliffs = new BrokenCliffs(heights, island.n, island.step, plan.half, asked.seed, WallSets.Of(Folder, asked.rock), asked.kept);
        if (!cliffs.Any) return null;
        g.look = new CliffLook(asked.cliff, asked.turf);
        g.grown = trees;
        return new IslandCliffs(cliffs);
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
        float step = island.step, half = island.plan.half;
        var bare = new bool[q * q];
        LowWork.For(0, q, j =>
        {
            for (int i = 0; i < q; i++)
            {
                if (!rock.Hole(i, j)) continue;
                bool any = false;
                for (int c = 0; c < 9 && !any; c++) any = rock.Changed((i + 0.5f * (c % 3)) * step - half, (j + 0.5f * (c / 3)) * step - half);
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
        Seat(planting.pieces, rock, p => p.at, (p, at) => { p.at = at; return p; });
    }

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
        g.kept = new Handed[keys.Count];
        g.cores = new CliffPacked[keys.Count];
        LowWork.For(0, keys.Count, k =>
        {
            g.kept[k] = Work(island.plan, rock, keys[k]);
            g.cores[k] = g.kept[k].core;
        });
        g.feet = new List<(CliffKey, CliffSolid)>(rock.Standing()).ToArray();
        g.bare = NoGrass(island);
        foreach (var p in g.kept) g.stream.Standing(p.key);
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
