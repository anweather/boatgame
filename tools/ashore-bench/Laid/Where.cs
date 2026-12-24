// Where the land's triangles are (#1647): the home village's world made with the switches typed after the words (`where <seed> [--at sea,off,beach,down] [-all-new ...]`), stood in at the places the Mac timed, and everything the game would hand the graphics card there laid as batches as its own steps lay them (the ground's tiles, the broken cliffs' chunks at the fineness CliffStream asks for, the village, each kind of plant at the levels its squares show) and counted (Counted).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed partial class Where
{
    readonly IslandPlan plan;
    readonly RaisedIsland island;
    readonly List<Stand> stands;
    readonly List<Batch> ground = new(), farGround = new(), village = new(), villagePlain = new();
    ShadeCells shade;
    readonly Dictionary<CliffKey, (Batch rock, Batch turf)> cliffs = new();

    static string Folder
    {
        get
        {
            var at = new DirectoryInfo(AppContext.BaseDirectory);
            while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity/Assets/StreamingAssets"))) at = at.Parent;
            return Path.Combine(at.FullName, "unity/Assets/StreamingAssets", WallSets.FolderName);
        }
    }

    public Where(int seed)
    {
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Folder;
        HomeVillageLaid.Made = CommandLine.Has("-home-village-made");
        HomeVillageLaid.Fill();
        stands = HomeScene.Raised(seed, HomePlantedSwitch.On, HomeVillageLaid.Made, out plan, out island);
        Ground();
        if (HomeVillageLaid.Made) Village();
    }

    readonly List<(LandLevels of, Batch[] shapes)> levelled = new();

    void Ground()
    {
        var g = island.Of<GroundStep.Made>();
        void Levels(LandLevels of, Func<int, string> part, IEnumerable<(Vector3[] at, int[] tris)> shapes, bool hides)
        {
            levelled.Add((of, shapes.Select((x, l) =>
            {
                if (x.tris.Length == 0) return null;
                var b = Batch.Of(part(l), x.at, x.tris, true, hides);
                (b.lo, b.hi) = (of.lo, of.hi);
                return hides ? Cast(b) : b;
            }).ToArray()));
        }
        foreach (var of in g.squares) Levels(of, l => l == 0 ? "the ground, whole" : "the ground, thin " + l, of.levels.Select(l => (CornerPiece.Taken(island.verts, l.corners), l.tris)), true);
        Console.WriteLine($"the ground in {g.squares.Count} squares, at each level {string.Join(", ", Enumerable.Range(0, 4).Select(l => g.squares.Sum(q => q.Triangles(l))))}");
        if (g.skin != null) ground.Add(Batch.Of("the ground, fine skin", g.skin.verts, g.skin.tris, true, true));
        farGround.Add(Batch.Of("the ground, far", g.farVerts, g.farTris, true, true));
        foreach (var c in island.Of<RocksStep.Made>().cut ?? new()) Levels(c.square, _ => "loose rocks", c.levels.Select(l => (l.verts, l.tris)), false);
        if (island.Of<RocksStep.Made>().rocks is { } rocks && rocks.farVerts is { Length: > 0 }) farGround.Add(Batch.Of("loose rocks, far", rocks.farVerts, rocks.farTris, false));
        foreach (var c in island.Of<PathStonesStep.Made>().pieces ?? new()) Levels(c.square, _ => "path stones", c.levels.Select(l => (l.verts, l.tris)), false);
    }

    static Batch Cast(Batch b)
    {
        b.casts = !DrawnGround.Flat(b.hi.y - b.lo.y);
        b.hides = true;
        return b;
    }

    (Batch rock, Batch turf) Cliff(CliffKey key)
    {
        if (cliffs.TryGetValue(key, out var known)) return known;
        var h = BrokenCliffsStep.Work(plan, island.Of<BrokenCliffsStep.Made>().rock, key);
        string size = $"{key.Cell} m";
        var rock = h.rock.Empty ? null : Batch.Of("broken rock at " + size, h.rock.corners.Select(c => c.at).ToArray(), Array.ConvertAll(h.rock.tris, t => (int)t), true, true);
        var top = h.turf?.Select(c => c.position) ?? h.madeTurf?.Select(c => c.position);
        var turf = h.Turfed ? Batch.Of("the turf on the rock", top.ToArray(), Array.ConvertAll(h.turfTris, t => (int)t), true, true) : null;
        return cliffs[key] = (rock, turf);
    }

    void Cliffs(List<Batch> into, Vector3 eye)
    {
        if (island.Of<BrokenCliffsStep.Made>().rock is not { } rock) return;
        var chunks = rock.Chunks;
        var keys = new List<CliffKey>();
        void Drawn(CliffKey key)
        {
            var under = chunks.Under(key);
            if (under.Length > 0 && chunks.Away(key, eye) < chunks.Within(under[0]))
                foreach (var finer in under) Drawn(finer);
            else keys.Add(key);
        }
        foreach (var key in chunks.At(CliffKey.Coarsest)) Drawn(key);
        var missing = keys.FindAll(k => !cliffs.ContainsKey(k));
        var made = new BrokenCliffsStep.Handed[missing.Count];
        foreach (var key in keys)
        {
            var (stone, turf) = Cliff(key);
            if (stone != null) into.Add(stone);
            if (turf != null) into.Add(turf);
        }
    }

    void Trodden(List<Batch> into, Vector3 eye)
    {
        foreach (var t in island.Of<TroddenBitsStep.Made>().tiles ?? new())
            if ((t.middle - new Vector2(eye.x, eye.z)).magnitude < TroddenShapes.SeenTo) into.Add(Batch.Of("bits on trodden ground", t.verts, t.tris, false));
    }

    void Village()
    {
        var laid = HomeVillageLaid.PlanOf(plan);
        HomeVillageMade.Hand(() => laid, null);
        var made = HomeVillageMade.Settlement(laid);
        KitMesh near = KitMesh.Made(), far = new(), tree = new() { plain = true };
        foreach (var b in made.buildings)
        {
            var recipe = SettlementKinds.Make(b, CottageDress.Below(b, (x, z) => laid.Ground(new Vector2(x, z))));
            var at = CottageDress.Corner(b);
            near.Add(recipe, new Vector3(at.x, b.floor, at.y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored);
            far.AddBlock(recipe, new Vector3(at.x, b.floor, at.y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored);
        }
        foreach (var (recipe, corner, turn) in made.pieces)
        {
            if (HomeVillageParts.KeptByTheVillage.Contains(recipe.type)) continue;
            var way = Quaternion.Euler(0f, turn, 0f);
            near.Add(recipe, corner, way);
            if (recipe.type == "flame tree") tree.Add(recipe, corner, way);
            else if (recipe.block.Count > 0) far.AddBlock(recipe, corner, way);
        }
        var c = new Vector3(plan.centre.x, 0f, plan.centre.y);
        if (Environment.GetCommandLineArgs().Contains("--dear"))
        {
            foreach (var g in made.pieces.Select(p => (p.recipe.type, p.recipe)).Concat(made.buildings.Select(b => ("house " + b.seed, SettlementKinds.Make(b, CottageDress.Below(b, (x, z) => laid.Ground(new Vector2(x, z))))))).GroupBy(x => x.Item1).Select(g => (g.Key, g.Count(), g.Sum(x => { var m = KitMesh.Made(); m.Add(x.Item2, Vector3.zero, Quaternion.identity); return m.skins.Sum(k => k.Triangles); }))).OrderByDescending(g => g.Item3).Take(28)) Console.WriteLine($"  {g.Key} x{g.Item2}: {g.Item3 / 1000f:0.0}k");
            foreach (var k in near.skins.OrderByDescending(k => k.Triangles).Take(34)) Console.WriteLine($"  look {k.look}: {k.Triangles / 1000f:0.0}k");
        }
        void Lay(KitMesh mesh, string part, List<Batch> into)
        {
            foreach (var k in mesh.skins)
                if (k.triangles.Count > 0) into.Add(Batch.Of(part, k.vertices.Select(v => v - c).ToArray(), k.triangles.ToArray(), false));
        }
        Lay(near, "the made village", village);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        shade = new ShadeCells(near.skins.Where(k => k.triangles.Count > 0).Select(k => new ShadeCells.Skin(k.vertices.Select(v => v - c).ToArray(), k.triangles.ToArray(), k.look.EndsWith(KitMesh.Indoors))).ToList());
        Console.WriteLine($"what throws the village's shade made in {clock.Elapsed.TotalSeconds:0.0} s: {shade.cells.Count} squares, at each level {string.Join(", ", Enumerable.Range(0, 3).Select(l => shade.cells.Sum(q => q.shapes[l].Triangles)))}");
        Lay(far, "the made village, far", villagePlain);
        Lay(tree, "the made village, far", villagePlain);
    }

    void Grass(List<Batch> into, Vector3 eye)
    {
        if (eye.y > GrassPlan.HighestEye) return;
        var b = new GrassPlan.Builder();
        b.Build(plan, island.heights, island.colorBytes, island.n, island.step, plan.centre + new Vector2(eye.x, eye.z), GrassPlan.Reach + GrassPlan.MovedBy, island.fine, island.Of<BrokenCliffsStep.Made>().bare);
        if (b.tris.Count == 0) return;
        for (int k = 1; k <= GrassPlan.Shells; k++) into.Add(Batch.Of("grass", b.verts.Select(v => v + Vector3.up * (k * GrassPlan.Tall / GrassPlan.Shells)).ToArray(), b.tris.ToArray(), false));
    }

    BehindHills behind;
    double looked;

    public List<Batch> At(Vector3 eye, Counted view)
    {
        var all = new List<Batch>();
        float away = eye.magnitude;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var hills = island.Of<LandShownStep.Made>().hills;
        behind = new BehindHills(away < Reach.GroundNear ? hills.near : hills.far, eye);
        looked = clock.Elapsed.TotalMilliseconds;
        all.AddRange(away < Reach.GroundNear ? ground : farGround);
        if (away < Reach.GroundNear)
            foreach (var (of, shapes) in levelled)
                if (shapes[of.At(of.Away(eye), 0)] is { } shape) all.Add(shape);
        Cliffs(all, eye);
        Trodden(all, eye);
        float fromFire = (new Vector3(plan.village.x - plan.centre.x, 0f, plan.village.y - plan.centre.y) - eye).magnitude;
        all.AddRange(fromFire < VillageLevels.WholeTo ? village : villagePlain);
        if (shade != null && fromFire < VillageLevels.WholeTo)
            foreach (var cell in shade.cells)
            {
                int l = ShadeCells.LevelAt(cell.Away(eye), 0);
                if (cell.shapes[l].Triangles > 0) all.Add(new Batch { part = "the made village's shade " + l, corners = cell.shapes[l].at, tris = cell.shapes[l].tris.Concat(cell.shapes[l].sheets).ToArray(), draws = cell.shapes[l].sheets.Length > 0 ? 2 : 1, lo = cell.lo, hi = cell.hi, casts = true, shadowOnly = true });
            }
        Grass(all, eye);
        foreach (var b in all) b.hidden = b.part != "grass" && behind.Hides(b.lo, b.hi);
        foreach (var stand in stands) Plants(all, stand, eye, view);
        return all;
    }

    public static (string name, Vector3 eye, Vector3 at, float hour)[] Places(IslandPlan plan, Func<Vector2, float> height)
    {
        Vector2 village = plan.village - plan.centre, dock = plan.DockHead - plan.centre, out2 = plan.villageWay;
        var off = dock + out2 * 700f;
        var beach = dock - out2 * ((dock - village).magnitude * 0.55f);
        Vector2 Shore()
        {
            var side = new Vector2(-out2.y, out2.x);
            for (float d = 60f; d > -20f; d -= 0.5f)
            {
                var p = village + side * 14f + out2 * d;
                if (height(p) > 0.9f) return p;
            }
            return beach;
        }
        var stood = Shore();
        var eye = new Vector3(stood.x, height(stood) + 1.65f, stood.y);
        var inland = new Vector3(village.x, height(village) + 1.65f, village.y);
        var far = new Vector3(off.x, 2.2f, off.y);
        var sun = Sky.SunDirection(18f, Warmth.Latitude(plan.centre.y));
        var sea = dock + out2 * 1500f;
        return new[]
        {
            ("sea", new Vector3(sea.x, 2.2f, sea.y), new Vector3(sea.x + sun.x * 100f, 2.2f, sea.y + sun.z * 100f), 17.8f),
            ("off", far, new Vector3(village.x, 40f, village.y), 12f),
            ("beach", eye, inland, 12f),
            ("down", eye, eye + (inland - eye).normalized + Vector3.down * 1.2f, 12f),
        };
    }

    public static void Said(int seed, string[] args)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var where = new Where(seed);
        Console.WriteLine($"made in {clock.Elapsed.TotalSeconds:0} s; ground {where.island.n} points a side, {where.island.step:0.00} m apart; the village {plan2(where)}");
        int w = Array.IndexOf(args, "--at");
        var asked = w > 0 ? args[w + 1].Split(',') : null;
        foreach (var (name, eye, at, hour) in Places(where.plan, p => BeachPlants.GroundAt(where.island.heights, where.island.n, where.island.step, where.plan.half, p)))
        {
            if (asked != null && !asked.Contains(name)) continue;
            clock.Restart();
            var view = new Counted(eye, at, 60f, Sky.SunDirection(hour, Warmth.Latitude(where.plan.centre.y)));
            var parts = view.Of(where.At(eye, view));
            Console.WriteLine($"\n## {name}: eye {eye.x:0.0}, {eye.y:0.0}, {eye.z:0.0} toward {at.x:0.0}, {at.y:0.0}, {at.z:0.0}, hour {hour} ({clock.Elapsed.TotalSeconds:0.0} s; the hills looked along in {where.looked:0.0} ms)");
            Table(parts);
        }
    }

    static string plan2(Where w) => $"at {w.plan.village - w.plan.centre}, dock head {w.plan.DockHead - w.plan.centre}";

    static void Table(Dictionary<string, Tally> parts)
    {
        string K(long v) => v == 0 ? "" : v < 100000 ? (v / 1000f).ToString("0.0") : (v / 1000f).ToString("0");
        Console.WriteLine("| part | camera k | draws | out of view k | behind a hill k | under 2 px k | seen k | pixels paid k | pixels shown k | shadow k | shadow draws | by cascade k |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|");
        void Row(string name, Tally t) => Console.WriteLine($"| {name} | {K(t.camera)} | {t.draws} | {K(t.outside)} | {K(t.behind)} | {K(t.small)} | {K(t.seen)} | {K(t.paid)} | {K(t.shown)} | {K(t.shadow)} | {t.shadowDraws} | {string.Join(" ", t.cascades.Select(K))} |");
        foreach (var (name, t) in parts.OrderByDescending(p => p.Value.camera + p.Value.shadow)) Row(name, t);
        foreach (var group in parts.GroupBy(p => IsLand(p.Key) ? "land" : p.Key.StartsWith("the made village") ? "village" : "plants"))
        {
            var sum = new Tally();
            foreach (var p in group) sum.Add(p.Value);
            Row("**" + group.Key + "**", sum);
        }
    }

    static bool IsLand(string part) => part.StartsWith("the ground") || part.StartsWith("loose") || part.StartsWith("path") || part.StartsWith("broken") || part.StartsWith("the turf") || part.StartsWith("bits");
}
