using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// An island's cliffs in broken rock (#1660, -broken-cliffs), the half the core holds: the rock laid as the ground is worked out, so the grid leaves out its hole; the 4 m skin and its dark core, the 2 m skin and what is solid far off made on a worker with the island; what grows and lies on broken ground set on its new top or left out; which chunks come and go as the eye moves is CliffStream; raising, drawing and the solids in Unity are BrokenCliffsStep.cs.
public sealed partial class BrokenCliffsStep : RaisingStep
{
    public sealed partial class Made
    {
        public BrokenCliffs cliffs;
        public CliffOpen open;
        public CliffStream stream;
        public CliffLook look;
        public Handed[] coarse, middle;
        public CliffPacked[] cores;
        public CliffSolid[] feet;
        public List<ForestTrees.Tree> trees;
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
        public CliffPacked rock;
        public GroundStep.Packed[] turf;
        public GroundStep.PackedLooks[] madeTurf;
        public ushort[] turfTris;
        public CliffSolid solid;
        public Vector3 lo, hi;

        public bool Turfed => turfTris != null && turfTris.Length > 0;

        public int Bytes => rock.Bytes + (Turfed ? turfTris.Length * 2 + (turf?.Length ?? 0) * TurfBytes + (madeTurf?.Length ?? 0) * MadeTurfBytes : 0);
    }

    public const int TurfBytes = 40, MadeTurfBytes = 72;

    public static bool On = BrokenCliffsSwitch.On(CommandLine.Given);
    public static string Folder;

    public const float FlatEnough = 0.45f, Rough = 0.4f;

    public override int MakeOrder => 1;
    public override int RaiseOrder => 4;

    public static System.Func<int, int, bool> Hole(RaisedIsland island)
    {
        if (!On || Folder == null) return null;
        var plan = island.plan;
        List<Vector2> standing = new(), palms = new();
        var trees = plan.Grown != null ? GrownForest.Place(plan, island.heights, island.n, island.step) : null;
        if (trees != null)
            foreach (var t in trees) standing.Add(t.Local);
        foreach (var p in PalmGroves.Place(plan, island.worldSeed)) palms.Add(p.Foot);
        var asked = CliffsHanded.Of(plan, island.worldSeed, island.heights, island.n, island.step, standing, palms);
        if (asked == null) return null;
        var cliffs = new BrokenCliffs(island.heights, island.n, island.step, plan.half, asked.seed, WallSets.Of(Folder, asked.rock), asked.kept);
        if (!cliffs.Any) return null;
        var g = island.Of<Made>();
        g.cliffs = cliffs;
        g.look = new CliffLook(asked.cliff, asked.turf);
        if (trees != null) TreesNow(cliffs, trees);
        g.trees = trees;
        plan.Break((Vector2 at) => cliffs.TopAt(at.x, at.y));
        int q = island.n - 1;
        return (i, j) => cliffs.hole[j * q + i];
    }

    public static void TreesNow(BrokenCliffs cliffs, List<ForestTrees.Tree> trees)
    {
        var seen = new BrokenCliffs.Seen();
        for (int k = 0; k < trees.Count; k++)
        {
            var t = trees[k];
            var now = CliffTrees.Now(cliffs, t.foot, seen, out var at, out var up);
            if (now == TreeNow.Stands) continue;
            float tall = (t.tip - t.foot).magnitude;
            t.foot = now == TreeNow.Fell ? new Vector3(at.x, Mathf.Max(at.y, FellNoLowerThan), at.z) : at;
            t.tip = t.foot + up * tall;
            trees[k] = t;
        }
    }

    public const float FellNoLowerThan = 0.2f;

    public static List<ForestTrees.Tree> TreesOf(RaisedIsland island) => On ? island.Of<Made>().trees : null;

    public static System.Func<Vector2, bool> Changed(RaisedIsland island)
    {
        if (!On || island.Of<Made>().cliffs is not { } cliffs) return null;
        return at => cliffs.Changed(at.x, at.y);
    }

    public static System.Func<int, int, bool> NoGrass(RaisedIsland island)
    {
        if (!On || island.Of<Made>().cliffs is not { } cliffs) return null;
        int q = island.n - 1;
        var bare = new bool[q * q];
        LowWork.For(0, q, j =>
        {
            for (int i = 0; i < q; i++)
            {
                if (!cliffs.hole[j * q + i]) continue;
                bool any = false;
                for (int c = 0; c < 9 && !any; c++) any = cliffs.Changed((i + 0.5f * (c % 3)) * cliffs.step - cliffs.half, (j + 0.5f * (c / 3)) * cliffs.step - cliffs.half);
                bare[j * q + i] = any;
            }
        });
        return (i, j) => bare[j * q + i];
    }

    public static bool Seated(BrokenCliffs cliffs, ref Vector3 at)
    {
        if (!cliffs.InHole(at.x, at.z)) return true;
        float up = cliffs.TopAt(at.x, at.z), by = up - cliffs.Drawn(at.x, at.z);
        if (Mathf.Abs(by) < BrokenCliffs.ChangedBy) return true;
        for (int k = 0; k < 4; k++)
            if (Mathf.Abs(cliffs.TopAt(at.x + (k == 0 ? FlatEnough : k == 1 ? -FlatEnough : 0f), at.z + (k == 2 ? FlatEnough : k == 3 ? -FlatEnough : 0f)) - up) > Rough) return false;
        at.y += by;
        return true;
    }

    public static void Seat(RaisedIsland island, PlantsStep.Made plants)
    {
        if (!On || island.Of<Made>().cliffs is not { } cliffs) return;
        Seat(plants.beach, cliffs, p => p.at, (p, at) => { p.at = at; return p; });
        Seat(plants.inland, cliffs, p => p.at, (p, at) => { p.at = at; return p; });
        Seat(plants.flora, cliffs, p => p.at, (p, at) => { p.at = at; return p; });
        plants.fallen?.RemoveAll(f =>
        {
            for (int k = -2; k <= 2; k++)
            {
                var at = f.Middle + f.Way * (f.length * 0.25f * k);
                if (cliffs.Changed(at.x, at.y)) return true;
            }
            return false;
        });
    }

    static void Seat<T>(List<T> things, BrokenCliffs cliffs, System.Func<T, Vector3> of, System.Func<T, Vector3, T> to)
    {
        if (things == null) return;
        int kept = 0;
        for (int k = 0; k < things.Count; k++)
        {
            var at = of(things[k]);
            if (Seated(cliffs, ref at)) things[kept++] = to(things[k], at);
        }
        things.RemoveRange(kept, things.Count - kept);
    }

    public override void Make(RaisedIsland island)
    {
        if (!On) return;
        var g = island.Of<Made>();
        if (g.cliffs == null) return;
        g.open = new CliffOpen(g.cliffs);
        g.stream = new CliffStream(g.cliffs);
        var coarse = g.stream.Coarsest;
        var feet = g.stream.Feet;
        g.coarse = new Handed[coarse.Count];
        g.cores = new CliffPacked[coarse.Count];
        g.middle = new Handed[feet.Count];
        g.feet = new CliffSolid[feet.Count];
        LowWork.For(0, coarse.Count + feet.Count, k =>
        {
            if (k < feet.Count)
            {
                g.middle[k] = Work(island.plan, g.cliffs, g.open, feet[k]);
                g.feet[k] = g.middle[k].solid;
            }
            else
            {
                g.coarse[k - feet.Count] = Work(island.plan, g.cliffs, g.open, coarse[k - feet.Count]);
                g.cores[k - feet.Count] = new CliffPacked(CliffPiece.Core(g.cliffs, coarse[k - feet.Count]));
            }
        });
        g.bare = NoGrass(island);
        foreach (var p in g.coarse) g.stream.Standing(p.key);
        foreach (var p in g.middle) g.stream.Standing(p.key);
    }

    public static Handed Work(IslandPlan plan, BrokenCliffs cliffs, CliffOpen open, CliffKey key)
    {
        var skin = CliffPiece.Skin(cliffs, key, out int raw);
        var piece = CliffPiece.Made(cliffs, open, key, skin, raw);
        var handed = new Handed { key = key, rock = new CliffPacked(piece.rock), lo = piece.lo, hi = piece.hi };
        if (key.level is CliffKey.Feet or CliffKey.Near) handed.solid = CliffSolid.Of(cliffs, key, skin.at, skin.tris);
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

    public override bool Busy(RaisedIsland island) => On && island.Of<Made>().stream is { Busy: true };
}
