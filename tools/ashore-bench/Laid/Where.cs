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
    SunStretches stretches;
    public Vector3 toSun = Vector3.up;

    bool night;

    int Stretch()
    {
        if (stretches == null) return -1;
        if (night && stretches.Of(toSun) < 0) stretches.Make(stretches.Ahead(toSun));
        for (int k = stretches.Of(toSun); k < 0; k = stretches.Of(toSun))
        {
            int next = stretches.Next(toSun);
            if (next < 0) return -1;
            stretches.Make(next);
        }
        return stretches.Of(toSun);
    }

    static int[] Taken(int[] tris, (uint[] only, int triangles) kept)
    {
        if (kept.only == null) return tris;
        var left = new List<int>(kept.triangles * 3);
        for (int t = 0; t < tris.Length; t += 3)
            if (SunStretches.Has(kept.only, t / 3)) left.AddRange(new[] { tris[t], tris[t + 1], tris[t + 2] });
        return left.ToArray();
    }

    public Vector3 FireLight
    {
        get
        {
            var village = plan.village - plan.centre;
            return new Vector3(village.x, BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, village) + 0.35f + 1.4f, village.y);
        }
    }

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

    Where(IslandPlan plan, RaisedIsland island, List<Stand> stands)
    {
        (this.plan, this.island, this.stands) = (plan, island, stands);
        Ground();
    }

    readonly List<(LandLevels of, Batch[] shapes, int own, float square, bool castsFar)> levelled = new();
    readonly Dictionary<(string, int, int), List<Batch>> joined = new();

    void Join(string part, float square, Batch b)
    {
        var middle = (b.lo + b.hi) * 0.5f;
        var key = (part, Mathf.FloorToInt(middle.x / square), Mathf.FloorToInt(middle.z / square));
        if (!joined.TryGetValue(key, out var some)) joined[key] = some = new List<Batch>();
        some.Add(b);
    }

    void Joined(List<Batch> into, bool shade = false, bool only = true)
    {
        foreach (var ((part, _, _), some) in joined)
        {
            var corners = new List<Vector3>();
            var tris = new List<int>();
            foreach (var b in some)
            {
                int first = corners.Count;
                corners.AddRange(b.corners);
                foreach (int t in b.tris) tris.Add(first + t);
            }
            var one = Batch.Of(part, corners.ToArray(), tris.ToArray(), shade, some[0].hides);
            one.shadowOnly = shade && only;
            into.Add(one);
        }
        joined.Clear();
    }

    static Batch ShadeOnly(Batch b) => new() { part = b.part, corners = b.corners, tris = b.tris, lo = b.lo, hi = b.hi, casts = b.casts, shadowOnly = true };

    void Ground()
    {
        var g = island.Of<GroundStep.Made>();
        void Levels(LandLevels of, Func<int, string> part, IEnumerable<(Vector3[] at, int[] tris)> shapes, bool hides, int own, float square, bool casts = true)
        {
            levelled.Add((of, shapes.Select((x, l) =>
            {
                if (x.tris.Length == 0) return null;
                var b = Batch.Of(part(l), x.at, x.tris, casts, hides);
                (b.lo, b.hi) = (of.lo, of.hi);
                return hides ? Cast(b) : b;
            }).ToArray(), own, square, hides));
        }
        if (g.points != null)
            for (int k = 0; k < g.points.Squares; k++)
            {
                if (g.points.SquareOf(k) is not { } square) continue;
                var at = Array.ConvertAll(square.points, p => p.position);
                Levels(square.of, l => l == 0 ? "the ground, whole" : "the ground, thin " + l, square.of.levels.Select(l => (Array.ConvertAll(l.corners, c => at[c]), l.tris)), true, 2, 768f);
            }
        else if (g.squares == null) ground.Add(Batch.Of("the ground", island.verts, g.tris, true, true));
        else foreach (var of in g.squares) Levels(of, l => l == 0 ? "the ground, whole" : "the ground, thin " + l, of.levels.Select(l => (CornerPiece.Taken(island.verts, l.corners), l.tris)), true, 2, 768f);
        if (g.squares != null) Console.WriteLine($"the ground in {g.squares.Count} squares, at each level {string.Join(", ", Enumerable.Range(0, 4).Select(l => g.squares.Sum(q => q.Triangles(l))))}");
        foreach (var square in g.skinSquares ?? Array.Empty<FineSquare>()) ground.Add(Batch.Of("the ground, fine skin", CornerPiece.Taken(g.skin.verts, square.corners), square.tris, true, true));
        if (g.farVerts != null) farGround.Add(Batch.Of("the ground, far", g.farVerts, g.farTris, true, true));
        foreach (var c in island.Of<RocksStep.Made>().cut ?? new()) Levels(c.square, l => l == 0 ? "loose rocks" : "loose rocks, joined", c.levels.Select(l => (l.verts, l.tris)), false, 1, 1024f);
        if (island.Of<RocksStep.Made>().rocks is { } rocks && rocks.farVerts is { Length: > 0 }) farGround.Add(Batch.Of("loose rocks, far", rocks.farVerts, rocks.farTris, false));
        foreach (var c in island.Of<PathStonesStep.Made>().pieces ?? new()) Levels(c.square, _ => "path stones", c.levels.Select(l => (l.verts, l.tris)), false, 9, 1024f, false);
        foreach (var c in island.Of<PathStonesStep.Made>().pieces ?? new())
            foreach (var one in c.shade) ground.Add(new Batch { part = "path stones", corners = one.verts, tris = one.tris, lo = Batch.Of("", one.verts, one.tris, true).lo, hi = Batch.Of("", one.verts, one.tris, true).hi, casts = true, shadowOnly = true });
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
            foreach (var (b, part) in new[] { (stone, "broken rock, joined"), (turf, "the turf on the rock, joined") })
            {
                if (b == null) continue;
                if (Before || key.level > chunks.KeptTo)
                {
                    into.Add(b);
                    continue;
                }
                if (!Hid(b.lo, b.hi)) Join(part, 1024f, b);
                into.Add(ShadeOnly(b));
            }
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
            foreach (var k in near.skins.OrderByDescending(k => k.Triangles).Take(200)) Console.WriteLine($"  look {k.look} | {KitMesh.PaintOf(k.look)} | {(KitPaintings.Of(k.look) != null ? "painted" : k.Painted ? "uvs" : "plain")} | {(k.look.EndsWith(KitMesh.Indoors) ? "indoors " + KitMesh.ShadeOf(k.look) : "")} | {KitLeaves.Lets(k.look)} | {k.Triangles / 1000f:0.0}k");
        }
        void Lay(KitMesh mesh, string part, List<Batch> into)
        {
            var looks = Before || into == villagePlain ? mesh.skins.Where(k => k.triangles.Count > 0).Select(k => new List<KitMesh.Skin> { k }) : KitTogether.Of(mesh.skins, true).GroupBy(g => KitTogether.Plain(g.skins[0]) ? (object)g.key : KitTogether.DrawnIn(g.Look)).Select(g => g.SelectMany(x => x.skins).ToList());
            foreach (var some in looks)
            {
                var corners = new List<Vector3>();
                var tris = new List<int>();
                foreach (var k in some)
                {
                    int first = corners.Count;
                    corners.AddRange(k.vertices.Select(v => v - c));
                    tris.AddRange(k.triangles.Select(t => first + t));
                }
                into.Add(Batch.Of(part, corners.ToArray(), tris.ToArray(), Before && into == village));
            }
        }
        Lay(near, "the made village", village);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        shade = new ShadeCells(near.skins.Where(k => k.triangles.Count > 0).Select(k => new ShadeCells.Skin(k.vertices.Select(v => v - c).ToArray(), k.triangles.ToArray(), k.look.EndsWith(KitMesh.Indoors))).ToList());
        Console.WriteLine($"what throws the village's shade made in {clock.Elapsed.TotalSeconds:0.0} s: {shade.cells.Count} squares, at each level {string.Join(", ", Enumerable.Range(0, 3).Select(l => shade.cells.Sum(q => q.shapes[l].Triangles)))}");
        if (!CommandLine.Has("-shade-all-day")) stretches = new SunStretches(shade.cells, hour => Sky.SunDirection(hour, Warmth.Latitude(plan.centre.y)));
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "--sun-meets") is var m and > 0) SunMeetsSaid.Said(shade, Environment.GetCommandLineArgs()[m + 1], Warmth.Latitude(plan.centre.y));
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
        foreach (var shell in into.FindAll(x => x.part == "grass")) shell.passes = 1;
    }

    public static bool Before;
    BehindHills behind;

    bool Hid(Vector3 lo, Vector3 hi) => !Before && behind.Hides(lo, hi);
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
            foreach (var (of, shapes, own, square, castsFar) in levelled)
            {
                if (shapes.Length == 0) continue;
                int level = Mathf.Min(of.At(of.Away(eye), 0), shapes.Length - 1);
                if (Before)
                {
                    if (shapes[0] is { } whole) Join(castsFar ? "the ground, whole" : whole.part, castsFar ? 384f : whole.part == "path stones" ? 1e6f : 256f, whole);
                    continue;
                }
                if (shapes[level] is not { } shape) continue;
                if (level < own)
                {
                    all.Add(shape);
                    continue;
                }
                if (!Hid(shape.lo, shape.hi)) Join(castsFar ? "the ground, thin, joined" : shape.part, square, shape);
                if (castsFar) all.Add(ShadeOnly(shapes[Mathf.Min(own, shapes.Length) - 1]));
            }
        if (Before) Joined(all, true, false);
        Cliffs(all, eye);
        Joined(all);
        Trodden(all, eye);
        float fromFire = (new Vector3(plan.village.x - plan.centre.x, 0f, plan.village.y - plan.centre.y) - eye).magnitude;
        all.AddRange(fromFire < VillageLevels.WholeTo ? village : villagePlain);
        if (!Before && shade != null && fromFire < VillageLevels.WholeTo)
        {
            int stretch = Stretch();
            for (int c = 0; c < shade.cells.Count; c++)
            {
                var cell = shade.cells[c];
                int l = ShadeCells.LevelAt(cell.Away(eye), 0);
                foreach (bool sheet in new[] { false, true })
                {
                    var tris = Taken(sheet ? cell.shapes[l].sheets : cell.shapes[l].tris, stretches == null ? default : stretches.Kept(stretch, shade.cells.Count, l, c, sheet));
                    if (tris.Length == 0) continue;
                    var one = new Batch { part = "the made village's shade " + l, corners = cell.shapes[l].at, tris = tris, lo = cell.lo, hi = cell.hi, casts = true, shadowOnly = true };
                    if (l < ShadeCells.OwnShapes) all.Add(one);
                    else Join("the made village's shade, joined" + (sheet ? ", sheets" : ""), ShadeCells.JoinedSquare, one);
                }
            }
        }
        Joined(all, true);
        Grass(all, eye);
        foreach (var b in all) b.hidden = b.part != "grass" && !b.part.EndsWith("joined") && Hid(b.lo, b.hi);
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
        var cay = new IslandWorld(new IslandOptions(cayMade: true)).Wreck(IslandPlan.FocusSeed);
        (string, Vector3, Vector3, float) FromTheCay(int which)
        {
            var (name, at, way) = OnTheCay(cay)[which];
            var local = at - new Vector3(plan.centre.x, 0f, plan.centre.y);
            return (name, local, local + way * 100f, 10f);
        }
        return new[]
        {
            FromTheCay(0),
            FromTheCay(1),
            ("sea", new Vector3(sea.x, 2.2f, sea.y), new Vector3(sea.x + sun.x * 100f, 2.2f, sea.y + sun.z * 100f), 17.8f),
            ("off", far, new Vector3(village.x, 40f, village.y), 12f),
            ("beach", eye, inland, 12f),
            ("down", eye, eye + (inland - eye).normalized + Vector3.down * 1.2f, 12f),
            OfTheBench(plan, height, "sunset", new Vector3(0f, 4f, 0f), 265f, 6f, 18.1f),
            OfTheBench(plan, height, "home-noon", new Vector3(851f, 3f, 435f), 261f, 2f, 12f),
            OfTheBench(plan, height, "beach-walk", new Vector3(155.8f, 3f, 290.3f), 358f, -10f, 12f),
            OfTheBench(plan, height, "beach-down", new Vector3(156.6f, 2.6f, 300.2f), 60f, -45f, 12f),
            Night("village-night", village - out2 * 9f, height(village - out2 * 9f), 1.6f, out2, 4f),
            Turned("village-day", village - out2 * 9f, height(village - out2 * 9f), out2, 0f),
            Turned("village-day-left", village, height(village), out2, -90f),
            Turned("village-day-right", village, height(village), out2, 90f),
            Turned("village-day-back", village, height(village), out2, 180f),
            Night("dock-night", dock + out2 * 10f, 0f, 2.5f, -out2, 2f),
        };
    }

    static (string name, Vector3 eye, Vector3 at, float hour) Night(string name, Vector2 stood, float ground, float up, Vector2 way, float pitch)
    {
        var eye = new Vector3(stood.x, Mathf.Max(0f, ground) + up, stood.y);
        return (name, eye, eye + Quaternion.Euler(-pitch, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 0f) * Vector3.forward * 100f, 21f);
    }

    static (string name, Vector3 eye, Vector3 at, float hour) Turned(string name, Vector2 stood, float ground, Vector2 way, float turn)
    {
        var (_, eye, at, _) = Night(name, stood, ground, 1.65f, way, 0f);
        return (name, eye, eye + Quaternion.Euler(0f, turn, 0f) * (at - eye), 10.5f);
    }

    static (string name, Vector3 eye, Vector3 at, float hour) OfTheBench(IslandPlan plan, Func<Vector2, float> height, string name, Vector3 at, float yaw, float pitch, float hour)
    {
        var local = new Vector2(at.x, at.z) - plan.centre;
        bool ashore = Mathf.Abs(local.x) < plan.half && Mathf.Abs(local.y) < plan.half;
        var eye = new Vector3(local.x, Mathf.Max(0f, ashore ? height(local) : 0f) + at.y, local.y);
        return (name, eye, eye + Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward * 100f, hour);
    }

    public static void Said(int seed, string[] args)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        if (args.Contains("--raft"))
        {
            var dressed = RaftDressed.After(0, 14f);
            foreach (var step in RaftSteps.All) dressed.steps.Add((RaftStep)Array.IndexOf(RaftSteps.All, step));
            foreach (var g in RaftSteps.Gifts) dressed.gifts.Add(g.gift);
            var skins = RaftMade.Logs(dressed);
            skins.Take(RaftMade.Over(dressed));
            foreach (var (id, p) in skins.skins.OrderByDescending(p => p.Value.Triangles)) Console.WriteLine($"{id} | {KitMesh.PaintOf(id)} | {(KitPaintings.Of(id) != null ? "painted" : "")} | {(RaftSkins.SeenFromBothSides.Contains(id) ? "both" : "")} | {p.uvs.Count(u => u != Vector2.zero)} of {p.uvs.Count} | {p.Triangles}");
            return;
        }
        Before = args.Contains("--before");
        var where = new Where(seed);
        Console.WriteLine($"made in {clock.Elapsed.TotalSeconds:0} s; ground {where.island.n} points a side, {where.island.step:0.00} m apart; the village {plan2(where)}");
        int w = Array.IndexOf(args, "--at");
        var asked = w > 0 ? args[w + 1].Split(',') : null;
        int h = Array.IndexOf(args, "--hour");
        foreach (var (name, eye, at, own) in Places(where.plan, p => BeachPlants.GroundAt(where.island.heights, where.island.n, where.island.step, where.plan.half, p)))
        {
            if (asked != null && !asked.Contains(name)) continue;
            float hour = h > 0 ? float.Parse(args[h + 1], System.Globalization.CultureInfo.InvariantCulture) : own;
            clock.Restart();
            float latitude = Warmth.Latitude(where.plan.centre.y);
            where.night = hour > 18.5f;
            where.toSun = where.night ? Sky.SunDirection(hour - 12f, latitude + 9f) : Sky.SunDirection(hour, latitude);
            var view = new Counted(eye, at, 60f, where.toSun);
            var parts = view.Of(where.At(eye, view));
            Console.WriteLine($"\n## {name}: eye {eye.x:0.0}, {eye.y:0.0}, {eye.z:0.0} toward {at.x:0.0}, {at.y:0.0}, {at.z:0.0}, hour {hour} ({clock.Elapsed.TotalSeconds:0.0} s; the hills looked along in {where.looked:0.0} ms)");
            if (args.Contains("--foam"))
            {
                var land = new bool[256, 256];
                var high = new bool[256, 256];
                for (int i = 0; i < 256; i++)
                    for (int j = 0; j < 256; j++)
                    {
                        float ground = BeachPlants.GroundAt(where.island.heights, where.island.n, where.island.step, where.plan.half, new Vector2(eye.x + (i - 127.5f) * 2f, eye.z + (j - 127.5f) * 2f));
                        (land[i, j], high[i, j]) = (ground > 0f, ground > 6f);
                    }
                int tall = 0, dry = 0;
                for (int i = 0; i < 256; i++)
                    for (int j = 0; j < 256; j++)
                    {
                        if (high[i, j]) tall++;
                        bool all = true;
                        for (int a = -10; a <= 10 && all; a++)
                            for (int b = -10; b <= 10 && all; b++)
                                if (a * a + b * b <= 100 && i + a is >= 0 and < 256 && j + b is >= 0 and < 256) all = land[i + a, j + b];
                        if (all || high[i, j]) dry++;
                    }
                Console.WriteLine($"of the foam's square round the eye {100f * tall / 65536f:0}% lies over ground more than 6 m high, {100f * dry / 65536f:0}% over that or more than 20 m inland");
            }
            if (args.Contains("--fire-meets")) FireMeetsSaid.Said(where.shade, where.FireLight, where.At(eye, view), eye, at - eye);
            if (args.Contains("--in-runs")) RunsSaid.Said(where.village, new Vector3(where.plan.village.x - where.plan.centre.x, 0f, where.plan.village.y - where.plan.centre.y), eye, at - eye);
            if (args.Contains("--painted")) Painted.Said(where.village, eye, at, 60f);
            else Table(parts);
            where.Sunk(eye, at - eye);
        }
    }

    static string plan2(Where w) => $"at {w.plan.village - w.plan.centre}, dock head {w.plan.DockHead - w.plan.centre}";

    static void Table(Dictionary<string, Tally> parts)
    {
        string K(long v) => v == 0 ? "" : v < 100000 ? (v / 1000f).ToString("0.0") : (v / 1000f).ToString("0");
        Console.WriteLine("| part | camera k | things | all draws | out of view k | behind a hill k | under 2 px k | seen k | pixels paid k | pixels shown k | shadow k | shadow draws | by cascade k |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        void Row(string name, Tally t) => Console.WriteLine($"| {name} | {K(t.camera)} | {t.draws} | {t.handed} | {K(t.outside)} | {K(t.behind)} | {K(t.small)} | {K(t.seen)} | {K(t.paid)} | {K(t.shown)} | {K(t.shadow)} | {t.shadowDraws} | {string.Join(" ", t.cascades.Select(K))} |");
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
