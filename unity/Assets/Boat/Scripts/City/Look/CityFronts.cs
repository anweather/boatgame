using System.Collections.Generic;
using UnityEngine;

// A city's streets fronted (C51, the curator from the bone city's pictures: "a camp on a lawn"): along each side of every street, wherever no building or made thing stands at its edge, the city's own front pieces (KitBuildings.Fronts: the bone city's rib fence, yard wall, drying line, midden and kelp rack) are laid end to end just off the edge, their backs to it, when the stretch lies between two buildings on that side no more than RowGap apart (a house row), along a street with HouseLaneHouses houses or more on it (both sides: the row's yards and the backs of the next row's, the plan's houses standing on one side of each rib) or along a major road (the guide: "kelp racks hang everywhere"); never on another street or within Clear of it, before a door (DoorWay out from it, DoorBeside either side; C66: nor any fence, wall or line laid between two points, an open plot's or a green's too, AcrossADoor), on a plot that has no building (an open plot's), in the market and MarketOff round it, on a plan's street thing, or where the ground is under the sea's line and OnLand; each piece on the ground at its middle and carried down (CityBlocks.CarryDown), drawn with the buildings from their recipes and counted in CityBlocks.made, so the fronted share counts it. On the quay's deck (Quay): a kerb of the city's quay kerb along both its edges from QuayKerbFrom, KerbGap between pieces where boats tie, a drying line and the quay's goods (three baleen chests, one on another, a stool, a harpoon rack) at its landward end; and along a major road whose edge falls to the water (its fill's top by the sea), the quay kerb just inside its edge (KerbIn). Not on a door's path (the paving's DoorPaths). Plants at the houses (Plants, C51, the user: "not every house has plants ... some variety who has what"): the city's own (the bone city's beach rye, in tufts or growing from a vertebra pot) at under PlantsShare of the houses by the seed, by its door on one side or both, a pot by it, or a row along its front (C66: each clear of its doorway's threshold by PlantClear, DoorHalf), never on a street or within PlantStreetClear of one. The open space (C53, from C50's plan): each play green's play things (BonePlay.Make, at the plan's places facing its street) and each open plot's by its use (Open: a yard a drying line at its back, a chest and a stool, rib fences down its sides; a garden patch rows of beach rye; a bone midden two or three heaps; a kelp drying ground rows of kelp racks; a boat hauled up, the bone city's guide giving it no boat, a drying line, a chest and a harpoon rack); no front piece or plant stands on a green or an open plot, nor between a green, a midden or a kelp ground and its street (ToStreet), a yard and a garden keeping their street's fence. On the market's worn earth (Square, C53): kelp racks, jawbone benches facing the market, a drying line, a harpoon rack and a midden on SquareBearings bearings SquareFromFloor out from its shingle floor, where no street, building or piece is. Plain; the scene lays it. The city's landward wall (Wall, C54): for the bone city each run of the plan's wall laid as BoneWall's rib wall in stretches of up to Stretch between its gates, its front (the recipe's street side) to the city's inside, each stretch sheared to the ground's fall along it and carried down, so it follows the ground with no gap under it; a great jaw gate at each gate at its road's width, square to the street through it (Through, C57: a lane crossing the wall 27 degrees off square ran into a pier); each turret of the plan's (CityWall.turrets, C58: an inner end of a wall at the water) as BoneWall's turret at its foot, the run stopping at its face as at a tower's; a coastal tower on a cliff top (CityWallTower.cliffTop, C60) stands alone on the cliff, its run ending at its own pier, the cliff standing for the wall between; solid (an open recipe's collider), kept in the far shape (CityHouses). A play green (Green, C54) is fenced in rib fence round its sides and back and either side of a GateWide way in from its street, a jawbone bench at its sand's back edge facing the play things, and beach rye in clumps over the rest, off its path and sand. Since C54 no front piece stands along a street other than a major road where no plot, open plot or green lies within PlotWithin (Plotted): a lane through empty ground is left bare.
public sealed class CityFronts
{
    public const float Step = 1f, Off = 0.4f, Apart = 0.25f, RowGap = 30f, Clear = 1.5f, OnLand = 0.3f, MarketOff = 4f, Taken = 0.6f, DoorWay = 4f, DoorBeside = 0.6f, KerbIn = 0.35f, KerbLong = 5f, KerbGap = 1.2f, QuayKerbFrom = 4f, Cell = 8f, Shortest = 1.2f;
    public const int SeedFrom = 141, RowLook = 3;

    public readonly SortedDictionary<string, float> metres = new();
    public int pieces;

    readonly Dictionary<long, List<(Vector2 mid, Vector2 front, float wide, float deep)>> grid = new();

    static long Key(int x, int y) => ((long)x << 32) ^ (uint)y;

    void Put((Vector2 mid, Vector2 front, float wide, float deep) k)
    {
        float r = (k.wide + k.deep) * 0.5f;
        for (int x = Mathf.FloorToInt((k.mid.x - r) / Cell); x <= Mathf.FloorToInt((k.mid.x + r) / Cell); x++)
            for (int y = Mathf.FloorToInt((k.mid.y - r) / Cell); y <= Mathf.FloorToInt((k.mid.y + r) / Cell); y++)
            {
                if (!grid.TryGetValue(Key(x, y), out var list)) grid[Key(x, y)] = list = new();
                list.Add(k);
            }
    }

    bool Near(Vector2 at, float within)
    {
        for (int x = Mathf.FloorToInt((at.x - within) / Cell); x <= Mathf.FloorToInt((at.x + within) / Cell); x++)
            for (int y = Mathf.FloorToInt((at.y - within) / Cell); y <= Mathf.FloorToInt((at.y + within) / Cell); y++)
                if (grid.TryGetValue(Key(x, y), out var list))
                    foreach (var k in list)
                        if (CityBlocks.Distance(k, at) <= within) return true;
        return false;
    }

    public void Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, float sea, List<(Vector2 from, Vector2 to)> paths = null)
    {
        string city = CityThemes.KitOf(plan.theme).id;
        var kinds = KitBuildings.Fronts(city);
        if (kinds.Length == 0) return;
        var built = new List<(Vector2 mid, Vector2 front, float wide, float deep)>(blocks.made);
        foreach (var k in blocks.made) Put(k);
        foreach (var pl in plan.plots) if (!CityBlocks.Drawn(pl)) Put((pl.at, pl.front.sqrMagnitude > 1e-6f ? pl.front.normalized : Vector2.up, pl.width, pl.depth));
        foreach (var k in blocks.kits)
        {
            var fwd = k.turn * Vector3.forward;
            var front = new Vector2(-fwd.x, -fwd.z);
            foreach (var d in k.recipe.doors)
            {
                var door = CityBlocks.Placed(k.recipe, k.corner, front, k.mirrored, d.at.x, d.at.z);
                Put((door + front * (DoorWay * 0.5f), front, d.wide + DoorBeside * 2f, DoorWay));
                doorWays.Add((door + front * (DoorWay * 0.5f), front, DoorHalf(k.recipe, d) * 2f + DoorBeside * 2f, DoorWay));
                doorKeeps.Add((door + front * (DoorWay * 0.5f), front, DoorHalf(k.recipe, d) * 2f, DoorWay));
            }
        }
        foreach (var t in plan.furniture) Put((t.at, Vector2.up, 0.1f, 0.1f));
        if (paths != null)
            foreach (var (from, to) in paths)
            {
                var along = to - from;
                if (along.sqrMagnitude < 1e-4f) continue;
                Put(((from + to) * 0.5f, along.normalized, CityPaving.PathWide + DoorBeside * 2f, along.magnitude + 1f));
            }
        using (Cost.Of("CityFronts.Spaces")) Spaces(plan);
        using (Cost.Of("CityFronts.Plots")) Plots(plan);
        using (Cost.Of("CityFronts.Wall")) Wall(plan, blocks, ground, city);
        using (Cost.Of("CityFronts.Quay")) Quay(plan, blocks, city, kinds, sea);
        using (Cost.Of("CityFronts.Plants")) Plants(plan, blocks, ground, city, kinds);
        StreetCells(plan);
        using (Cost.Of("CityFronts.Side"))
            foreach (var s in plan.streets)
                for (int sd = -1; sd <= 1; sd += 2)
                    Side(plan, blocks, ground, sea, s, sd, built, kinds, city);
        using (Cost.Of("CityFronts.Open")) Open(plan, blocks, ground, city, kinds);
        using (Cost.Of("CityFronts.Square")) Square(plan, blocks, ground, city, kinds, sea);
    }

    public const float WallStep = 0.5f, WallShortest = 1.5f, WallSink = 0.04f, GateBeside = 0.15f, GateDeep = 3f, WallSteepest = 0.45f, StepLong = 2f;
    public float wallMetres, wallGap;
    public int wallPieces, wallGates, wallTowers, wallSteps, wallEnds, wallTurrets, wallWatchtowers;
    public const int WallSamples = 6;

    bool AtAGate(CityWall w, Vector2 p)
    {
        foreach (var g in w.gates)
        {
            var d = p - g.at;
            if (Mathf.Abs(Vector2.Dot(d, g.along)) <= BoneWall.GateFrontage(g.width) * 0.5f + GateBeside && Mathf.Abs(Vector2.Dot(d, g.outward)) <= GateDeep) return true;
        }
        return false;
    }

    public const float GateOnStreet = 2f;

    static Vector2 Through(CityPlan plan, Vector2 at)
    {
        CityStreet near = null;
        float nd = GateOnStreet;
        foreach (var st in plan.streets)
        {
            float d = st.way.Nearest(at, out _);
            if (d < nd) { nd = d; near = st; }
        }
        if (near == null || near.way.points.Count < 2) return Vector2.zero;
        var pts = near.way.points;
        int best = 0;
        float bd = float.MaxValue;
        for (int i = 0; i < pts.Count; i++)
        {
            float d = (new Vector2(pts[i].x, pts[i].z) - at).sqrMagnitude;
            if (d < bd) { bd = d; best = i; }
        }
        var a = pts[Mathf.Max(0, best - 1)];
        var b = pts[Mathf.Min(pts.Count - 1, best + 1)];
        var dir = new Vector2(b.x - a.x, b.z - a.z);
        return dir.sqrMagnitude > 1e-6f ? dir.normalized : Vector2.zero;
    }

    static Vector2 Inward(CityPlan plan, CityWall w, Vector2 mid, Vector2 n)
    {
        if (w.bounds.Count > 0)
        {
            bool a = w.Inside(mid + n * 3f), b = w.Inside(mid - n * 3f);
            if (a && !b) return n;
            if (b && !a) return -n;
        }
        return Vector2.Dot(n, plan.market - mid) >= 0f ? n : -n;
    }

    void WallPiece(CityBlocks blocks, System.Func<Vector2, float> ground, KitRecipe recipe, Vector2 mid, Vector2 front, float y, bool follow)
    {
        var side = new Vector2(front.y, -front.x);
        var corner = mid + side * (recipe.frontage * 0.5f) + front * (recipe.depth * 0.5f);
        var at = new Vector3(corner.x, y, corner.y);
        if (follow)
        {
            float l = recipe.frontage, z = recipe.depth * 0.5f;
            float g0 = ground(CityBlocks.Placed(recipe, at, front, false, 0.2f, z)), g1 = ground(CityBlocks.Placed(recipe, at, front, false, l - 0.2f, z));
            float fall = (g0 - g1) / Mathf.Max(0.5f, l - 0.4f), over = float.MinValue;
            for (int i = 0; i <= WallSamples; i++)
            {
                float x = l * i / WallSamples;
                over = Mathf.Max(over, ground(CityBlocks.Placed(recipe, at, front, false, x, z)) - (g0 - (x - 0.2f) * fall));
            }
            at.y = g0 + over - WallSink;
            for (int i = 0; i < recipe.near.Count; i++)
            {
                var sd = recipe.near[i];
                recipe.near[i] = new KitSolid(sd.shape, sd.look, sd.part, sd.at - Vector3.up * (sd.at.x * fall), sd.size, sd.turn, sd.tris, sd.course, sd.bone);
            }
        }
        blocks.kits.Add(new CityBlocks.Laid(recipe, at, Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), false));
        blocks.carried += CityBlocks.CarryDown(recipe, at, front, false, ground);
        wallGap = Mathf.Max(wallGap, CityBlocks.Gap(recipe, at, front, false, ground));
        Put((mid, front, recipe.frontage, recipe.depth));
    }

    void Wall(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, string city)
    {
        var w = plan.wall;
        if (w == null || !w.Stands || w.style.kind != WallKind.Wall || !KitBuildings.Face(city).WallOfPieces) return;
        foreach (var g in w.gates)
        {
            var recipe = BoneWall.Make("great jaw gate", BoneWall.GateFrontage(g.width), Mathf.FloorToInt(Seeded.Unit(SeedFrom + 31, Mathf.RoundToInt(g.at.x * 4f), Mathf.RoundToInt(g.at.y * 4f)) * 1e6f));
            var along = g.along.normalized;
            var inward = Inward(plan, w, g.at, new Vector2(along.y, -along.x));
            var through = Through(plan, g.at);
            if (through.sqrMagnitude > 0.5f) inward = Vector2.Dot(through, inward) >= 0f ? through : -through;
            WallPiece(blocks, ground, recipe, g.at, inward, ground(g.at) - WallSink, false);
            wallGates++;
        }
        foreach (var tower in w.towers)
        {
            var recipe = BoneWall.Make(BoneWall.TowerName, 0f, Mathf.FloorToInt(Seeded.Unit(SeedFrom + 32, Mathf.RoundToInt(tower.at.x * 4f), Mathf.RoundToInt(tower.at.y * 4f)) * 1e6f));
            float foot = ground(tower.at);
            for (int k = 0; k < 16; k++)
            {
                float a = k * Mathf.PI / 8f;
                foot = Mathf.Min(foot, ground(tower.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (tower.wide * 0.5f)));
            }
            var toLand = tower.facing.sqrMagnitude > 1e-6f ? -tower.facing.normalized : Vector2.up;
            WallPiece(blocks, ground, recipe, tower.at, toLand, foot - WallSink, false);
            towers.Add((tower.at, tower.wide * 0.5f));
            wallTowers++;
        }
        foreach (var turret in w.turrets)
        {
            var recipe = BoneWall.Make(BoneWall.TurretName, 0f, Mathf.FloorToInt(Seeded.Unit(SeedFrom + 34, Mathf.RoundToInt(turret.at.x * 4f), Mathf.RoundToInt(turret.at.y * 4f)) * 1e6f));
            var toLand = turret.facing.sqrMagnitude > 1e-6f ? -turret.facing.normalized : Vector2.up;
            WallPiece(blocks, ground, recipe, turret.at, toLand, turret.foot - WallSink, false);
            towers.Add((turret.at, turret.wide * 0.5f));
            wallTurrets++;
        }
        foreach (var watch in w.watchtowers)
        {
            var recipe = BoneWall.Make(BoneWall.WatchtowerName, 0f, Mathf.FloorToInt(Seeded.Unit(SeedFrom + 35, Mathf.RoundToInt(watch.at.x * 4f), Mathf.RoundToInt(watch.at.y * 4f)) * 1e6f));
            var inward = watch.facing.sqrMagnitude > 1e-6f ? -watch.facing.normalized : Vector2.up;
            WallPiece(blocks, ground, recipe, watch.at, inward, watch.foot - WallSink, false);
            towers.Add((watch.at, watch.wide * 0.5f));
            wallWatchtowers++;
        }
        foreach (var run in w.runs)
        {
            var line = new List<Vector2>(run.line);
            if (run.closed && line.Count > 2) line.Add(line[0]);
            if (line.Count < 2) continue;
            var along = new List<float> { 0f };
            for (int i = 1; i < line.Count; i++) along.Add(along[i - 1] + (line[i] - line[i - 1]).magnitude);
            float length = along[along.Count - 1], from = 0f, to = length;
            foreach (var tower in w.towers)
            {
                if (tower.run != run || tower.cliffTop) continue;
                if (tower.atStart) from = tower.wide * 0.5f;
                else to = length - tower.wide * 0.5f;
            }
            if (!run.closed)
            {
                if (from == 0f) from = CityWallTowers.AtATurret(w, line[0]) ? TurretOf(w, line[0]) : EndPier(plan, w, blocks, ground, line[0], line[1] - line[0]);
                if (to == length) to = length - (CityWallTowers.AtATurret(w, line[line.Count - 1]) ? TurretOf(w, line[line.Count - 1]) : EndPier(plan, w, blocks, ground, line[line.Count - 1], line[line.Count - 2] - line[line.Count - 1]));
            }
            int n = Mathf.FloorToInt(length / WallStep);
            var free = new bool[n];
            for (int i = 0; i < n; i++)
            {
                float t = (i + 0.5f) * WallStep;
                At(line, along, t, out var m, out _);
                free[i] = t > from && t < to && !AtAGate(w, m) && !AtAWatchtower(w, m);
            }
            for (int a = 0; a < n;)
            {
                if (!free[a]) { a++; continue; }
                int b = a;
                while (b < n && free[b]) b++;
                float t0 = Mathf.Max(from, a * WallStep), t1 = Mathf.Min(to, b == n ? length : b * WallStep);
                int pieces = Mathf.Max(1, Mathf.CeilToInt((t1 - t0) / BoneWall.Stretch - 0.01f));
                float each = (t1 - t0) / pieces;
                for (int k = 0; k < pieces; k++)
                {
                    At(line, along, t0 + each * k, out var pa, out _);
                    At(line, along, t0 + each * (k + 1), out var pb, out _);
                    var chord = pb - pa;
                    float run2 = chord.magnitude;
                    if (run2 < WallShortest) continue;
                    var dir = chord / run2;
                    var mid = (pa + pb) * 0.5f;
                    var front = Inward(plan, w, mid, new Vector2(dir.y, -dir.x));
                    if (Mathf.Abs(ground(pa) - ground(pb)) / run2 > WallSteepest) Stepped(blocks, ground, pa, dir, run2, front);
                    else Stretch(blocks, ground, mid, front, run2, true);
                }
                a = b;
            }
        }
    }

    static bool AtAWatchtower(CityWall w, Vector2 p)
    {
        foreach (var t in w.watchtowers)
            if ((t.at - p).magnitude < BoneWall.WatchBase * 0.5f) return true;
        return false;
    }

    static float TurretOf(CityWall w, Vector2 end)
    {
        foreach (var t in w.turrets)
            if ((t.at - end).magnitude < t.wide * CityWallTowers.TurretShare) return t.wide * 0.5f;
        return 0f;
    }

    float EndPier(CityPlan plan, CityWall w, CityBlocks blocks, System.Func<Vector2, float> ground, Vector2 end, Vector2 toRun)
    {
        var dir = toRun.normalized;
        var at = end + dir * (BoneWall.PierWide * 0.5f);
        var recipe = BoneWall.Make(BoneWall.EndPierName, 0f, Mathf.FloorToInt(Seeded.Unit(SeedFrom + 33, Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f)) * 1e6f));
        var front = Inward(plan, w, at, new Vector2(dir.y, -dir.x));
        float foot = Mathf.Min(ground(at), Mathf.Min(ground(end), ground(end + dir * BoneWall.PierWide)));
        WallPiece(blocks, ground, recipe, at, front, foot - WallSink, false);
        wallEnds++;
        return BoneWall.PierWide;
    }

    readonly List<(Vector2 at, float radius)> towers = new();
    public IReadOnlyList<(Vector2 at, float radius)> Towers => towers;

    void Stretch(CityBlocks blocks, System.Func<Vector2, float> ground, Vector2 mid, Vector2 front, float run, bool follow, float y = float.NaN)
    {
        int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom + 30, Mathf.RoundToInt(mid.x * 4f), Mathf.RoundToInt(mid.y * 4f)) * 1e6f);
        var recipe = BoneWall.Make("rib wall", run, seed);
        WallPiece(blocks, ground, recipe, mid, front, float.IsNaN(y) ? ground(mid) : y, follow);
        wallMetres += run;
        wallPieces++;
    }

    void Stepped(CityBlocks blocks, System.Func<Vector2, float> ground, Vector2 from, Vector2 dir, float run, Vector2 front)
    {
        int steps = Mathf.Max(1, Mathf.RoundToInt(run / StepLong));
        float each = run / steps;
        for (int k = 0; k < steps; k++)
        {
            var a = from + dir * (each * k);
            var b = a + dir * each;
            float high = Mathf.Max(ground(a), ground(b), ground((a + b) * 0.5f));
            Stretch(blocks, ground, (a + b) * 0.5f, front, each, false, high - WallSink);
            wallSteps++;
        }
    }

    public const int SquareBearings = 24;
    public const float SquareFromFloor = 3f, SquareStreetClear = 1f;
    public int onSquare;

    void Square(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, string city, KitType[] kinds, float sea)
    {
        if (plan.marketRadius <= 0f || blocks.marketWide <= 0f) return;
        var front = blocks.marketFront;
        var side = new Vector2(front.y, -front.x);
        float hw = blocks.marketWide * 0.5f + CityPaving.FloorBeyond, hd = blocks.marketDeep * 0.5f + CityPaving.FloorBeyond;
        string[] round = { "kelp rack", "jawbone bench", "drying line", "jawbone bench", "kelp rack", "harpoon rack", "jawbone bench", "midden" };
        for (int i = 0; i < SquareBearings; i++)
        {
            float a = (i + 0.5f) * Mathf.PI * 2f / SquareBearings;
            var dir = side * Mathf.Cos(a) + front * Mathf.Sin(a);
            float toEdge = Mathf.Min(Mathf.Abs(Mathf.Cos(a)) > 1e-3f ? hw / Mathf.Abs(Mathf.Cos(a)) : float.MaxValue, Mathf.Abs(Mathf.Sin(a)) > 1e-3f ? hd / Mathf.Abs(Mathf.Sin(a)) : float.MaxValue);
            string name = round[i % round.Length];
            var kind = Kind(kinds, name);
            var recipe = kind != null ? KitBuildings.Front(city, kind, kind.frontage, SeedFrom + 300 + i) : KitBuildings.Furniture(city, name);
            if (recipe == null) continue;
            var faces = -dir;
            var at = Vector2.zero;
            bool found = false;
            for (float r = toEdge + SquareFromFloor + recipe.depth; r < plan.marketRadius + CityPaving.ReachBeyond - 2f && !found; r += 2f)
            {
                at = blocks.marketAt + dir * r;
                found = OnSquare(plan, ground, sea, at, recipe.frontage + recipe.depth);
            }
            if (!found) continue;
            Stand(blocks, ground, recipe, at, name == "jawbone bench" ? faces : new Vector2(-faces.y, faces.x) * (Vector2.Dot(new Vector2(-faces.y, faces.x), front) >= 0f ? 1f : -1f));
            Put((at, faces, recipe.frontage, recipe.depth));
            onSquare++;
        }
    }

    bool OnSquare(CityPlan plan, System.Func<Vector2, float> ground, float sea, Vector2 at, float size)
    {
        if (ground(at) < sea + OnLand || Near(at, size * 0.5f + Taken)) return false;
        foreach (var st in plan.streets)
            if (st.way.Nearest(at, out _) < st.way.halfWidth + SquareStreetClear + size * 0.5f) return false;
        return true;
    }

    public const float ToStreet = 3.5f, OpenIn = 0.7f, RyeRows = 1.3f, RyeApart = 1.1f;
    public const string Yard = "a yard", Garden = "a garden patch", MiddenUse = "a bone midden", KelpGround = "a kelp drying ground", Hauled = "a boat hauled up";
    public readonly SortedDictionary<string, int> uses = new();
    public int greens, playThings, openThings;
    readonly List<(Vector2 mid, Vector2 front, float wide, float deep)> spaces = new();

    static bool FencedFront(string use) => use == Yard || use == Garden;

    void Spaces(CityPlan plan)
    {
        foreach (var a in plan.areas)
            if (a.kind == CityOpen.Green) Space(a.at, a.front, a.width, a.depth, true);
        foreach (var p in plan.open) Space(p.at, p.front, p.width, p.depth, !FencedFront(p.use));
    }

    void Space(Vector2 at, Vector2 front, float w, float d, bool toStreet)
    {
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var k = toStreet ? (at + front * (ToStreet * 0.5f), front, w, d + ToStreet) : (at, front, w, d);
        spaces.Add(k);
        Put(k);
    }

    bool InSpace(Vector2 at)
    {
        foreach (var k in spaces)
            if (CityBlocks.Distance(k, at) <= 0.2f) return true;
        return false;
    }

    void Stand(CityBlocks blocks, System.Func<Vector2, float> ground, KitRecipe recipe, Vector2 at, Vector2 front, bool carry = true)
    {
        if (recipe == null) return;
        var side = new Vector2(front.y, -front.x);
        var corner = at + side * (recipe.frontage * 0.5f) + front * (recipe.depth * 0.5f);
        var c = new Vector3(corner.x, ground(at), corner.y);
        blocks.kits.Add(new CityBlocks.Laid(recipe, c, Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), false));
        if (carry) blocks.carried += CityBlocks.CarryDown(recipe, c, front, false, ground);
    }

    void Open(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, string city, KitType[] kinds)
    {
        foreach (var a in plan.areas)
        {
            if (a.kind != CityOpen.Green) continue;
            greens++;
            foreach (var t in a.things)
            {
                var front = t.facing.sqrMagnitude > 1e-6f ? t.facing.normalized : a.front.normalized;
                Stand(blocks, ground, KitBuildings.PlayThing(city, t.kind), t.at, front, false);
                playThings++;
            }
            if (KitBuildings.Face(city).Play.Count > 0) Green(plan, blocks, ground, city, kinds, a);
        }
        foreach (var p in plan.open)
        {
            string use = p.use ?? Yard;
            uses.TryGetValue(use, out int n);
            uses[use] = n + 1;
            var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
            var side = new Vector2(front.y, -front.x);
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom + 21, Mathf.RoundToInt(p.at.x * 4f), Mathf.RoundToInt(p.at.y * 4f)) * 1e6f);
            float u = Seeded.Unit(seed, 1), hand = u < 0.5f ? 1f : -1f, w = p.width, d = p.depth;
            var back = p.at - front * (d * 0.5f);
            Vector2 At(float x, float z) => p.at + side * (x * w * 0.5f) - front * (z * d * 0.5f);
            if (use == Garden)
            {
                for (float z = -d * 0.5f + OpenIn + 0.5f; z <= d * 0.5f - OpenIn; z += RyeRows)
                    for (float x = -w * 0.5f + OpenIn + 0.3f; x <= w * 0.5f - OpenIn; x += RyeApart)
                    {
                        int k = Mathf.RoundToInt(z * 10f) * 31 + Mathf.RoundToInt(x * 10f);
                        if (Seeded.Unit(seed, 100 + k) < 0.15f) continue;
                        Stand(blocks, ground, KitBuildings.Front(city, Kind(kinds, "rye tuft"), 0.6f, seed + k), p.at + side * x - front * z, front, false);
                        openThings++;
                    }
            }
            else if (use == MiddenUse)
            {
                int heaps = 2 + (u < 0.4f ? 1 : 0);
                var kind = Kind(kinds, "midden");
                for (int i = 0; i < heaps; i++)
                {
                    float x = Mathf.Lerp(-0.5f, 0.5f, (i + 0.5f) / heaps) * hand, z = Mathf.Lerp(-0.2f, 0.5f, Seeded.Unit(seed, 10 + i));
                    var turn = Quaternion.Euler(0f, Seeded.Unit(seed, 20 + i) * 60f - 30f, 0f) * new Vector3(front.x, 0f, front.y);
                    Stand(blocks, ground, KitBuildings.Front(city, kind, kind.frontage * Mathf.Lerp(0.8f, 1.3f, Seeded.Unit(seed, 30 + i)), seed + i), At(x, z), new Vector2(turn.x, turn.z).normalized);
                    openThings++;
                }
            }
            else if (use == KelpGround)
            {
                var kind = Kind(kinds, "kelp rack");
                for (float z = -d * 0.5f + 1.5f; z <= d * 0.5f - 1f; z += kind.depth + 1.4f)
                {
                    Stand(blocks, ground, KitBuildings.Front(city, kind, Mathf.Min(kind.frontage, w - 1f), seed + Mathf.RoundToInt(z * 10f)), p.at - front * z, front);
                    openThings++;
                }
            }
            else
            {
                var line = Kind(kinds, "drying line");
                Stand(blocks, ground, KitBuildings.Front(city, line, Mathf.Min(line.frontage, w - 1.2f), seed + 3), back + front * 1.2f, front);
                Stand(blocks, ground, KitBuildings.Furniture(city, "baleen chest"), At(0.55f * hand, 0.35f), side * hand);
                Stand(blocks, ground, KitBuildings.Furniture(city, use == Hauled ? "harpoon rack" : "vertebra stool"), At(0.5f * hand, -0.1f), side * hand);
                openThings += 3;
                if (use == Yard)
                {
                    var fence = Kind(kinds, "rib fence");
                    foreach (float sd in new[] { -1f, 1f })
                    {
                        var pa = p.at + side * (sd * (w * 0.5f - 0.3f)) + front * (d * 0.5f - 0.6f);
                        var pb = p.at + side * (sd * (w * 0.5f - 0.3f)) - front * (d * 0.5f - 0.4f);
                        if (Place(blocks, ground, city, fence, pa, pb, -side * sd, float.NaN, seed + 40 + (int)sd)) openThings++;
                    }
                }
            }
        }
    }

    public const float GreenIn = 0.35f, GateWide = 2.4f, RyeAway = 0.9f, RyeEvery = 1.3f, RyeShare = 0.45f;
    public int greenRye, greenEdges, greenBenches;

    void Green(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, string city, KitType[] kinds, CityArea a)
    {
        var front = a.front.normalized;
        var side = new Vector2(front.y, -front.x);
        float hw = a.width * 0.5f - GreenIn, hd = a.depth * 0.5f - GreenIn;
        int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom + 61, Mathf.RoundToInt(a.at.x * 4f), Mathf.RoundToInt(a.at.y * 4f)) * 1e6f);
        Vector2 At(float x, float z) => a.at + side * x + front * z;
        var fence = Kind(kinds, "rib fence");
        if (fence != null)
        {
            if (Place(blocks, ground, city, fence, At(-hw, -hd), At(hw, -hd), front, float.NaN, seed + 1)) greenEdges++;
            foreach (float sd in new[] { -1f, 1f })
            {
                if (Place(blocks, ground, city, fence, At(sd * hw, -hd + 0.3f), At(sd * hw, hd - 0.3f), -side * sd, float.NaN, seed + 2 + (int)sd)) greenEdges++;
                if (Place(blocks, ground, city, fence, At(sd * hw, hd), At(sd * GateWide * 0.5f, hd), -front, float.NaN, seed + 5 + (int)sd)) greenEdges++;
            }
        }
        bool sand = CityOpen.PlayGround(plan, a, out var sat, out var sw, out var sdp);
        var (pf, pt) = CityOpen.PlayPath(plan, a);
        var bench = KitBuildings.Furniture(city, "jawbone bench");
        if (bench != null && sand)
        {
            float bx = Vector2.Dot(sat - a.at, side), bz = Vector2.Dot(sat - a.at, front) - sdp * 0.5f + 0.2f;
            float hand = Seeded.Unit(seed, 9) < 0.5f ? -1f : 1f;
            var spot = At(Mathf.Clamp(bx + hand * (sw * 0.3f), -hw + 1.6f, hw - 1.6f), bz - 0.6f);
            if (Vector2.Distance(spot, ClosestOn(pf, pt, spot)) > 1.6f)
            {
                Stand(blocks, ground, bench, spot, front);
                Put((spot, front, bench.frontage, bench.depth));
                greenBenches++;
            }
        }
        var tuft = Kind(kinds, "rye tuft");
        if (tuft == null) return;
        for (float z = -hd + RyeAway; z < hd - RyeAway; z += RyeEvery)
            for (float x = -hw + RyeAway; x < hw - RyeAway; x += RyeEvery)
            {
                int k = Mathf.RoundToInt(z * 10f) * 131 + Mathf.RoundToInt(x * 10f);
                var p = At(x + (Seeded.Unit(seed, 200 + k) - 0.5f) * RyeEvery * 0.7f, z + (Seeded.Unit(seed, 400 + k) - 0.5f) * RyeEvery * 0.7f);
                if (CityPaving.Noise(p) * 0.5f + 0.5f < 1f - RyeShare * 1.6f || Seeded.Unit(seed, 600 + k) > 0.8f) continue;
                if (sand && CityBlocks.Distance((sat, front, sw + RyeAway * 2f, sdp + RyeAway * 2f), p) <= 0f) continue;
                if (Vector2.Distance(p, ClosestOn(pf, pt, p)) < CityOpen.PlayPathWide * 0.5f + RyeAway) continue;
                var r = KitBuildings.Front(city, tuft, tuft.frontage, seed + k);
                if (r == null) continue;
                var c = p + side * (tuft.frontage * 0.5f) + front * (tuft.depth * 0.5f);
                blocks.kits.Add(new CityBlocks.Laid(r, new Vector3(c.x, ground(p), c.y), Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), false));
                greenRye++;
            }
    }

    static Vector2 ClosestOn(Vector2 a, Vector2 b, Vector2 p)
    {
        var ab = b - a;
        float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
        return a + ab * t;
    }

    public const float PlotWithin = 15f, PlotCell = 16f;
    public int unplotted;
    readonly Dictionary<long, List<(Vector2 mid, Vector2 front, float wide, float deep)>> plots = new();

    void Plots(CityPlan plan)
    {
        void Add(Vector2 at, Vector2 front, float w, float d)
        {
            var k = (at, front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up, w, d);
            float r = (w + d) * 0.5f + PlotWithin;
            for (int x = Mathf.FloorToInt((at.x - r) / PlotCell); x <= Mathf.FloorToInt((at.x + r) / PlotCell); x++)
                for (int y = Mathf.FloorToInt((at.y - r) / PlotCell); y <= Mathf.FloorToInt((at.y + r) / PlotCell); y++)
                {
                    if (!plots.TryGetValue(Key(x, y), out var list)) plots[Key(x, y)] = list = new();
                    list.Add(k);
                }
        }
        foreach (var pl in plan.plots) Add(pl.at, pl.front, pl.width, pl.depth);
        foreach (var o in plan.open) Add(o.at, o.front, o.width, o.depth);
        foreach (var a in plan.areas) if (a.kind == CityOpen.Green) Add(a.at, a.front, a.width, a.depth);
    }

    bool Plotted(Vector2 at)
    {
        if (plots.TryGetValue(Key(Mathf.FloorToInt(at.x / PlotCell), Mathf.FloorToInt(at.y / PlotCell)), out var list))
            foreach (var k in list)
                if (CityBlocks.Distance(k, at) <= PlotWithin) return true;
        unplotted++;
        return false;
    }

    bool Housed(List<(Vector2 mid, Vector2 front, float wide, float deep)> built, Vector2 edge, Vector2 m, Vector2 outward)
    {
        foreach (var k in built)
        {
            float reach = (k.wide + k.deep) * 0.5f + CityBlocks.FrontedWithin;
            if ((k.mid - edge).sqrMagnitude > reach * reach) continue;
            if (Vector2.Dot(k.mid - m, outward) <= 0f) continue;
            if (CityBlocks.Distance(k, edge) <= CityBlocks.FrontedWithin) return true;
        }
        return false;
    }

    bool Free(CityPlan plan, CityStreet own, System.Func<Vector2, float> ground, float sea, Vector2 near, Vector2 spot)
    {
        if (ground(near) < sea + OnLand || ground(spot) < sea + OnLand) return false;
        if (plan.marketRadius > 0f && (spot - plan.market).magnitude < plan.marketRadius + MarketOff) return false;
        if (Near(spot, Taken)) return false;
        if (Crosses(own, spot) || Crosses(own, near)) return false;
        return true;
    }

    public const float StreetCell = 32f;

    readonly Dictionary<long, List<(CityStreet street, Vector2 a, Vector2 ab, float within)>> streetCells = new();

    void StreetCells(CityPlan plan)
    {
        streetCells.Clear();
        foreach (var s in plan.streets)
        {
            var pts = s.way.points;
            float r = s.way.halfWidth + Clear;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var b = new Vector2(pts[k].x, pts[k].z);
                for (int x = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - r) / StreetCell); x <= Mathf.FloorToInt((Mathf.Max(a.x, b.x) + r) / StreetCell); x++)
                    for (int y = Mathf.FloorToInt((Mathf.Min(a.y, b.y) - r) / StreetCell); y <= Mathf.FloorToInt((Mathf.Max(a.y, b.y) + r) / StreetCell); y++)
                    {
                        if (!streetCells.TryGetValue(Key(x, y), out var list)) streetCells[Key(x, y)] = list = new();
                        list.Add((s, a, b - a, r));
                    }
            }
        }
    }

    bool Crosses(CityStreet own, Vector2 p)
    {
        if (!streetCells.TryGetValue(Key(Mathf.FloorToInt(p.x / StreetCell), Mathf.FloorToInt(p.y / StreetCell)), out var list)) return false;
        foreach (var (street, a, ab, within) in list)
        {
            if (street == own) continue;
            float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            if (Mathf.Sqrt((a + ab * t - p).sqrMagnitude) < within) return true;
        }
        return false;
    }

    void Side(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, float sea, CityStreet s, int sd, List<(Vector2 mid, Vector2 front, float wide, float deep)> built, KitType[] kinds, string city)
    {
        var line = new List<Vector2>();
        foreach (var q in s.way.points) line.Add(new Vector2(q.x, q.z));
        var along = new List<float> { 0f };
        for (int i = 1; i < line.Count; i++) along.Add(along[i - 1] + (line[i] - line[i - 1]).magnitude);
        float length = along[along.Count - 1];
        int n = Mathf.FloorToInt(length / Step);
        if (n < 2) return;
        bool houses = CityBlocks.HousesOn(plan, s) >= CityBlocks.HouseLaneHouses;
        var free = new bool[n];
        var housed = new bool[n];
        var water = new bool[n];
        for (int i = 0; i < n; i++)
        {
            At(line, along, (i + 0.5f) * Step, out var m, out var dir);
            var outward = new Vector2(-dir.y, dir.x) * sd;
            var edge = m + outward * s.way.halfWidth;
            housed[i] = Housed(built, edge, m, outward);
            free[i] = Free(plan, s, ground, sea, edge + outward * Off, edge + outward * (Off + 0.8f)) && (s.rank == RoadRank.Major || Plotted(edge + outward * Off));
            var inside = edge - outward * KerbIn;
            water[i] = s.rank == RoadRank.Major && !housed[i] && ground(edge + outward * (Off + 0.8f)) < sea + OnLand && ground(inside) >= sea + OnLand && !Near(inside, Taken) && (plan.marketRadius <= 0f || (inside - plan.market).magnitude > plan.marketRadius + MarketOff);
        }
        for (int a0 = 0; a0 < n;)
        {
            if (!water[a0]) { a0++; continue; }
            int b0 = a0;
            while (b0 < n && water[b0]) b0++;
            for (float t = a0 * Step + Apart; t + Shortest < b0 * Step; t += KerbLong + KerbGap)
            {
                float len = Mathf.Min(KerbLong, b0 * Step - t);
                At(line, along, t, out var ka, out var da);
                At(line, along, t + len, out var kb, out var db);
                var pa = ka + new Vector2(-da.y, da.x) * (sd * (s.way.halfWidth - KerbIn));
                var pb = kb + new Vector2(-db.y, db.x) * (sd * (s.way.halfWidth - KerbIn));
                var kerb = Kind(kinds, "quay kerb");
                if (kerb != null) Place(blocks, ground, city, kerb, pa, pb, (new Vector2(da.y, -da.x) + new Vector2(db.y, -db.x)) * sd, float.NaN, Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(pa.x * 4f), Mathf.RoundToInt(pa.y * 4f)) * 1e6f));
            }
            a0 = b0;
        }
        int a = 0;
        while (a < n)
        {
            if (!free[a]) { a++; continue; }
            int b = a;
            while (b < n && free[b]) b++;
            bool before = false, after = false;
            for (int k = 1; k <= RowLook; k++)
            {
                before |= a - k >= 0 && housed[a - k];
                after |= b + k - 1 < n && housed[b + k - 1];
            }
            bool row = before && after && (b - a) * Step <= RowGap || houses;
            if (row || s.rank == RoadRank.Major) Fill(blocks, ground, s, sd, line, along, a * Step, b * Step, row, kinds, city);
            a = b;
        }
    }

    static void At(List<Vector2> line, List<float> along, float t, out Vector2 at, out Vector2 dir)
    {
        int i = 0;
        while (i + 2 < line.Count && along[i + 1] < t) i++;
        float seg = Mathf.Max(1e-4f, along[i + 1] - along[i]);
        dir = (line[i + 1] - line[i]) / seg;
        at = line[i] + dir * (t - along[i]);
    }

    KitType Pick(KitType[] kinds, bool row, float u)
    {
        string want = row ? (u < 0.55f ? "rib fence" : u < 0.75f ? "yard wall" : u < 0.9f ? "drying line" : "midden") : (u < 0.5f ? "kelp rack" : u < 0.8f ? "rib fence" : "yard wall");
        foreach (var k in kinds) if (k.name == want) return k;
        return kinds[0];
    }

    void Fill(CityBlocks blocks, System.Func<Vector2, float> ground, CityStreet s, int sd, List<Vector2> line, List<float> along, float t0, float t1, bool row, KitType[] kinds, string city)
    {
        float t = t0 + Apart;
        int k = 0;
        while (t1 - t >= Shortest)
        {
            At(line, along, t, out var p0, out _);
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(p0.x * 4f), Mathf.RoundToInt(p0.y * 4f) + sd) * 1e6f);
            var kind = Pick(kinds, row, Seeded.Unit(seed, SeedFrom + k++));
            bool stretches = kind.name == "rib fence" || kind.name == "yard wall";
            float want = stretches ? Mathf.Lerp(3f, 6f, Seeded.Unit(seed, SeedFrom + 50)) : kind.frontage;
            float len = Mathf.Min(want, t1 - Apart - t);
            if (len < kind.frontage * 0.8f && !stretches)
            {
                kind = Pick(kinds, true, 0f);
                len = Mathf.Min(t1 - Apart - t, 6f);
            }
            if (len < Shortest) break;
            At(line, along, t, out var a, out var da);
            At(line, along, t + len, out var b, out var db);
            var outA = new Vector2(-da.y, da.x) * sd;
            var outB = new Vector2(-db.y, db.x) * sd;
            var pa = a + outA * (s.way.halfWidth + Off);
            var pb = b + outB * (s.way.halfWidth + Off);
            var chord = pb - pa;
            float run = chord.magnitude;
            if (run < Shortest) { t += len + Apart; continue; }
            var dir = chord / run;
            var front = new Vector2(dir.y, -dir.x);
            if (Vector2.Dot(front, (outA + outB) * 0.5f) > 0f) front = -front;
            var side = new Vector2(front.y, -front.x);
            var corner = Vector2.Dot(-side, dir) > 0f ? pa : pb;
            var recipe = KitBuildings.Front(city, kind, run, seed);
            if (recipe == null) break;
            var mid = corner - side * (run * 0.5f) - front * (kind.depth * 0.5f);
            var at = new Vector3(corner.x, ground(mid), corner.y);
            blocks.kits.Add(new CityBlocks.Laid(recipe, at, Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), false));
            blocks.Made(recipe, at, front, false);
            Put(blocks.made[blocks.made.Count - 1]);
            blocks.carried += CityBlocks.CarryDown(recipe, at, front, false, ground);
            metres.TryGetValue(kind.name, out float m);
            metres[kind.name] = m + run;
            pieces++;
            t += len + Apart;
        }
    }

    static KitType Kind(KitType[] kinds, string name)
    {
        foreach (var k in kinds) if (k.name == name) return k;
        return null;
    }

    readonly List<(Vector2 mid, Vector2 front, float wide, float deep)> doorWays = new(), doorKeeps = new();
    public int acrossDoors;

    bool AcrossADoor(Vector2 pa, Vector2 pb)
    {
        float run = (pb - pa).magnitude;
        int n = Mathf.Max(1, Mathf.CeilToInt(run / AcrossEvery));
        foreach (var w in doorWays)
        {
            if (CityBlocks.Distance(w, (pa + pb) * 0.5f) > run * 0.5f + 1f) continue;
            for (int i = 0; i <= n; i++)
                if (CityBlocks.Distance(w, Vector2.Lerp(pa, pb, i / (float)n)) <= 0f)
                {
                    acrossDoors++;
                    return true;
                }
        }
        return false;
    }

    public const float AcrossEvery = 0.25f;

    bool InADoorWay(Vector2 at, float within)
    {
        foreach (var w in doorKeeps)
            if (CityBlocks.Distance(w, at) <= within) return true;
        return false;
    }

    bool Place(CityBlocks blocks, System.Func<Vector2, float> ground, string city, KitType kind, Vector2 pa, Vector2 pb, Vector2 toward, float y, int seed)
    {
        var chord = pb - pa;
        float run = chord.magnitude;
        if (run < Shortest || AcrossADoor(pa, pb)) return false;
        var dir = chord / run;
        var front = new Vector2(dir.y, -dir.x);
        if (Vector2.Dot(front, toward) < 0f) front = -front;
        var side = new Vector2(front.y, -front.x);
        var corner = Vector2.Dot(-side, dir) > 0f ? pa : pb;
        var recipe = KitBuildings.Front(city, kind, run, seed);
        if (recipe == null) return false;
        var mid = corner - side * (run * 0.5f) - front * (kind.depth * 0.5f);
        var at = new Vector3(corner.x, float.IsNaN(y) ? ground(mid) : y, corner.y);
        blocks.kits.Add(new CityBlocks.Laid(recipe, at, Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), false));
        blocks.Made(recipe, at, front, false);
        Put(blocks.made[blocks.made.Count - 1]);
        if (float.IsNaN(y)) blocks.carried += CityBlocks.CarryDown(recipe, at, front, false, ground);
        metres.TryGetValue(kind.name, out float m);
        metres[kind.name] = m + run;
        pieces++;
        return true;
    }

    public int onQuay;

    void Quay(CityPlan plan, CityBlocks blocks, string city, KitType[] kinds, float sea)
    {
        var (from, to) = CityPaving.QuayLine(plan);
        float len = (to - from).magnitude;
        if (len < 4f) return;
        var dir = (to - from) / len;
        var across = new Vector2(dir.y, -dir.x);
        float half = CityPaving.QuayWide * 0.5f, deck = CityPaving.QuayDeck(sea);
        var kerb = Kind(kinds, "quay kerb");
        int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom, Mathf.RoundToInt(from.x * 4f), Mathf.RoundToInt(from.y * 4f)) * 1e6f);
        if (kerb != null)
            for (int sd = -1; sd <= 1; sd += 2)
                for (float t = QuayKerbFrom; t + Shortest < len; t += KerbLong + KerbGap)
                {
                    float l = Mathf.Min(KerbLong, len - t);
                    var off = across * (sd * (half - KerbIn));
                    if (Place(blocks, null, city, kerb, from + dir * t + off, from + dir * (t + l) + off, -across * sd, deck, seed + Mathf.RoundToInt(t) * 2 + sd)) onQuay++;
                }
        var line = Kind(kinds, "drying line");
        if (line != null)
        {
            var off = across * (half - KerbIn - 1f);
            if (Place(blocks, null, city, line, from + dir * (QuayKerbFrom + 1f) + off, from + dir * (QuayKerbFrom + 1f + line.frontage) + off, -across, deck, seed + 7)) onQuay++;
        }
        var goods = new[] { "baleen chest", "baleen chest", "baleen chest", "vertebra stool", "harpoon rack" };
        for (int i = 0; i < goods.Length; i++)
        {
            var piece = KitBuildings.Furniture(city, goods[i]);
            if (piece == null) continue;
            float t = QuayKerbFrom + 1.2f + i * 1.3f;
            var at2 = from + dir * t - across * (half - KerbIn - 1.2f);
            var front = across;
            var side = new Vector2(front.y, -front.x);
            var corner = at2 + side * (piece.frontage * 0.5f) + front * (piece.depth * 0.5f);
            blocks.kits.Add(new CityBlocks.Laid(piece, new Vector3(corner.x, deck + (i == 2 ? 0.62f : 0f), corner.y), Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), false));
            blocks.Made(piece, new Vector3(corner.x, deck, corner.y), front, false);
            onQuay++;
        }
    }

    public const float PlantsShare = 0.5f, PlantOut = 0.55f, PlantApart = 0.7f, PlantStreetClear = 0.4f, PlantClear = 0.25f;

    public static float DoorHalf(KitRecipe r, KitDoor d)
    {
        float half = d.wide * 0.5f;
        foreach (var t in r.thresholds)
            if (d.at.x > t.lo.x - 0.1f && d.at.x < t.hi.x + 0.1f) half = Mathf.Max(half, Mathf.Max(d.at.x - t.lo.x, t.hi.x - d.at.x));
        return half;
    }
    public int plants, planted;

    bool PlantFree(CityPlan plan, Vector2 at)
    {
        if (InSpace(at)) return false;
        foreach (var st in plan.streets)
            if (st.way.Nearest(at, out _) < st.way.halfWidth + PlantStreetClear) return false;
        return true;
    }

    void Plants(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, string city, KitType[] kinds)
    {
        var tuft = Kind(kinds, "rye tuft");
        var pot = Kind(kinds, "rye pot");
        if (tuft == null) return;
        var houses = new List<CityBlocks.Laid>();
        foreach (var k in blocks.kits) if (k.recipe.role == BuildingRole.House || k.recipe.role == BuildingRole.PoorHouse) houses.Add(k);
        foreach (var k in houses)
        {
            int seed = Mathf.FloorToInt(Seeded.Unit(SeedFrom + 9, Mathf.RoundToInt(k.corner.x * 4f), Mathf.RoundToInt(k.corner.z * 4f)) * 1e6f);
            float u = Seeded.Unit(seed, 1);
            if (u >= PlantsShare || k.recipe.doors.Count == 0) continue;
            var fwd = k.turn * Vector3.forward;
            var front = new Vector2(-fwd.x, -fwd.z);
            var side = new Vector2(front.y, -front.x);
            var d = k.recipe.doors[0];
            var door = CityBlocks.Placed(k.recipe, k.corner, front, k.mirrored, d.at.x, d.at.z);
            var spots = new List<(Vector2 at, KitType kind)>();
            float beside = DoorHalf(k.recipe, d) + tuft.frontage * 0.5f + PlantClear;
            int scheme = Mathf.FloorToInt(u / PlantsShare * 4f);
            if (scheme == 0) spots.Add((door + front * PlantOut + side * (Seeded.Unit(seed, 2) < 0.5f ? beside : -beside), tuft));
            else if (scheme == 1) { spots.Add((door + front * PlantOut + side * beside, tuft)); spots.Add((door + front * PlantOut - side * beside, tuft)); }
            else if (scheme == 2 && pot != null) spots.Add((door + front * PlantOut + side * (Seeded.Unit(seed, 3) < 0.5f ? beside : -beside), pot));
            else
            {
                int n = 3 + Mathf.FloorToInt(Seeded.Unit(seed, 4) * 4f);
                float dir = Seeded.Unit(seed, 5) < 0.5f ? 1f : -1f;
                for (int i = 0; i < n; i++) spots.Add((door + front * PlantOut + side * (dir * (beside + 0.2f + i * PlantApart)), tuft));
            }
            int laid = 0;
            foreach (var (at, kind) in spots)
            {
                if (!PlantFree(plan, at) || InADoorWay(at, kind.frontage * 0.5f)) continue;
                var recipe = KitBuildings.Front(city, kind, kind.frontage, seed + laid * 7 + 11);
                if (recipe == null) continue;
                var corner = at + side * (kind.frontage * 0.5f) + front * (kind.depth * 0.5f);
                blocks.kits.Add(new CityBlocks.Laid(recipe, new Vector3(corner.x, ground(at), corner.y), Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), false));
                Put((at, front, kind.frontage, kind.depth));
                laid++;
            }
            plants += laid;
            if (laid > 0) planted++;
        }
    }

    public string Said()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var kv in metres) sb.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1:0} m, ", kv.Key, kv.Value));
        sb.Append(pieces).Append(" pieces (").Append(unplotted).Append(" m of street side with no plot within ").Append(PlotWithin).Append(" m left bare), ").Append(onQuay).Append(" on the quay's deck; ").Append(plants).Append(" plants at ").Append(planted).Append(" houses; ").Append(acrossDoors).Append(" pieces left out across a doorway; ");
        sb.Append(greens).Append(" play greens, ").Append(playThings).Append(" play things, ").Append(greenEdges).Append(" fence and kerb pieces round them, ").Append(greenBenches).Append(" benches, ").Append(greenRye).Append(" rye tufts; open plots ");
        foreach (var kv in uses) sb.Append(kv.Key).Append(' ').Append(kv.Value).Append(", ");
        sb.Append(openThings).Append(" things on them; ").Append(onSquare).Append(" on the market's square; ");
        return sb.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "the wall {0:0} m in {1} pieces ({4} stepped down a slope), {2} gates, {5} coastal towers, {7} turrets, {8} watchtowers, {6} end piers, the largest gap under it {3:0} cm", wallMetres, wallPieces, wallGates, wallGap * 100f, wallSteps, wallTowers, wallEnds, wallTurrets, wallWatchtowers)).ToString();
    }
}
