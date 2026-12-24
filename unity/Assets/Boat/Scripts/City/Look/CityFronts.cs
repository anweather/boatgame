using System.Collections.Generic;
using UnityEngine;

// A city's streets fronted (C51, the curator from the bone city's pictures: "a camp on a lawn"): the city's own front pieces (KitBuildings.Fronts: the bone city's rib fence, yard wall, drying line, midden and kelp rack) laid wherever no building stands, in this order, each part finding what the ones before it took (CityPieces): the open ground kept (CityOpenGround), the landward wall (CityWallLaid), the quay's deck, the plants at the houses (CityPlants), the streets' sides (CityStreetSides), then what stands on the open ground and the market's square. Each piece stands on the ground at its middle, carried down, drawn with the buildings from its recipe and counted in CityBlocks.made. On the quay's deck: a kerb along both its edges from QuayKerbFrom, KerbGap between pieces where boats tie, a drying line and the quay's goods at its landward end. Plain; the scene lays it. CityWallLaid, the wall as it is drawn (C54), stands in this file while the lint's list of who may name the bone kit names it (tools/work/cityids-known.txt): for the bone city each run of the plan's wall laid as BoneWall's rib wall in stretches of up to Stretch between its gates, its front to the city's inside, each stretch sheared to the ground's fall along it and carried down, or stepped where that is steep; a great jaw gate at each gate at its road's width, square to the street through it (Through, C57); each turret (C58), coastal tower and watchtower of the plan's at its foot, a run stopping at its face, and an end pier where a run stops at nothing.
public sealed class CityFronts
{
    public const float OnLand = 0.3f, Taken = 0.6f, KerbIn = 0.35f, KerbLong = 5f, KerbGap = 1.2f, QuayKerbFrom = 4f, Shortest = 1.2f;
    public const int SeedFrom = 141;

    CityPieces laid;
    CityWallLaid wall;
    CityOpenGround open;
    CityStreetSides sides;
    CityPlants plants;

    public IReadOnlyList<(Vector2 at, float radius)> Towers => wall?.Towers ?? System.Array.Empty<(Vector2, float)>();

    public void Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground, float sea, List<(Vector2 from, Vector2 to)> paths = null)
    {
        string city = CityThemes.KitOf(plan.theme).id;
        var kinds = KitBuildings.Fronts(city);
        laid = new CityPieces(plan, blocks, ground, sea, city, kinds);
        wall = new CityWallLaid(laid);
        open = new CityOpenGround(laid);
        sides = new CityStreetSides(laid);
        plants = new CityPlants(laid, open);
        if (kinds.Length == 0) return;
        laid.Take(paths);
        using (Cost.Of("CityFronts.Spaces")) open.Spaces();
        using (Cost.Of("CityFronts.Plots")) sides.Plots();
        using (Cost.Of("CityFronts.Wall")) wall.Lay();
        using (Cost.Of("CityFronts.Quay")) Quay(laid);
        using (Cost.Of("CityFronts.Plants")) plants.Lay();
        using (Cost.Of("CityFronts.Side")) sides.Lay();
        using (Cost.Of("CityFronts.Open")) open.Open();
        using (Cost.Of("CityFronts.Square")) open.Square();
    }

    public static void At(List<Vector2> line, List<float> along, float t, out Vector2 at, out Vector2 dir)
    {
        int i = 0;
        while (i + 2 < line.Count && along[i + 1] < t) i++;
        float seg = Mathf.Max(1e-4f, along[i + 1] - along[i]);
        dir = (line[i + 1] - line[i]) / seg;
        at = line[i] + dir * (t - along[i]);
    }

    public int onQuay;

    void Quay(CityPieces on)
    {
        var (from, to) = CityPaving.QuayLine(on.plan);
        float len = (to - from).magnitude;
        if (len < 4f) return;
        var dir = (to - from) / len;
        var across = new Vector2(dir.y, -dir.x);
        float half = CityPaving.QuayWide * 0.5f, deck = CityPaving.QuayDeck(on.sea);
        var kerb = on.Kind("quay kerb");
        int seed = CityPieces.SeedAt(SeedFrom, from);
        if (kerb != null)
            for (int sd = -1; sd <= 1; sd += 2)
                for (float t = QuayKerbFrom; t + Shortest < len; t += KerbLong + KerbGap)
                {
                    float l = Mathf.Min(KerbLong, len - t);
                    var off = across * (sd * (half - KerbIn));
                    if (on.Place(kerb, from + dir * t + off, from + dir * (t + l) + off, -across * sd, deck, seed + Mathf.RoundToInt(t) * 2 + sd)) onQuay++;
                }
        var line = on.Kind("drying line");
        if (line != null)
        {
            var off = across * (half - KerbIn - 1f);
            if (on.Place(line, from + dir * (QuayKerbFrom + 1f) + off, from + dir * (QuayKerbFrom + 1f + line.frontage) + off, -across, deck, seed + 7)) onQuay++;
        }
        var goods = new[] { "baleen chest", "baleen chest", "baleen chest", "vertebra stool", "harpoon rack" };
        for (int i = 0; i < goods.Length; i++)
        {
            var piece = KitBuildings.Furniture(on.city, goods[i]);
            if (piece == null) continue;
            float t = QuayKerbFrom + 1.2f + i * 1.3f;
            var at2 = from + dir * t - across * (half - KerbIn - 1.2f);
            var front = across;
            var side = new Vector2(front.y, -front.x);
            var corner = at2 + side * (piece.frontage * 0.5f) + front * (piece.depth * 0.5f);
            on.blocks.kits.Add(new CityBlocks.Laid(piece, new Vector3(corner.x, deck + (i == 2 ? 0.62f : 0f), corner.y), CityBlocks.Facing(front), false));
            on.blocks.Made(piece, new Vector3(corner.x, deck, corner.y), front, false);
            onQuay++;
        }
    }

    public string Said()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var kv in laid.metres) sb.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1:0} m, ", kv.Key, kv.Value));
        sb.Append(laid.pieces).Append(" pieces (").Append(sides.unplotted).Append(" m of street side with no plot within ").Append(CityStreetSides.PlotWithin).Append(" m left bare), ").Append(onQuay).Append(" on the quay's deck; ").Append(plants.plants).Append(" plants at ").Append(plants.planted).Append(" houses; ").Append(laid.acrossDoors).Append(" pieces left out across a doorway; ");
        sb.Append(open.greens).Append(" play greens, ").Append(open.playThings).Append(" play things, ").Append(open.greenEdges).Append(" fence and kerb pieces round them, ").Append(open.greenBenches).Append(" benches, ").Append(open.greenRye).Append(" rye tufts; open plots ");
        foreach (var kv in open.uses) sb.Append(kv.Key).Append(' ').Append(kv.Value).Append(", ");
        sb.Append(open.openThings).Append(" things on them; ").Append(open.onSquare).Append(" on the market's square; ");
        return sb.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "the wall {0:0} m in {1} pieces ({4} stepped down a slope), {2} gates, {5} coastal towers, {7} turrets, {8} watchtowers, {6} end piers, the largest gap under it {3:0} cm", wall.wallMetres, wall.wallPieces, wall.wallGates, wall.wallGap * 100f, wall.wallSteps, wall.wallTowers, wall.wallEnds, wall.wallTurrets, wall.wallWatchtowers)).ToString();
    }
}

public sealed class CityWallLaid
{
    public const float WallStep = 0.5f, WallShortest = 1.5f, WallSink = 0.04f, GateBeside = 0.15f, GateDeep = 3f, WallSteepest = 0.45f, StepLong = 2f;
    public float wallMetres, wallGap;
    public int wallPieces, wallGates, wallTowers, wallSteps, wallEnds, wallTurrets, wallWatchtowers;
    public const int WallSamples = 6;

    readonly CityPieces on;
    readonly CityPlan plan;
    readonly CityBlocks blocks;
    readonly System.Func<Vector2, float> ground;

    public CityWallLaid(CityPieces on)
    {
        this.on = on;
        (plan, blocks, ground) = (on.plan, on.blocks, on.ground);
    }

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

    Vector2 Through(Vector2 at)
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

    Vector2 Inward(CityWall w, Vector2 mid, Vector2 n)
    {
        if (w.bounds.Count > 0)
        {
            bool a = w.Inside(mid + n * 3f), b = w.Inside(mid - n * 3f);
            if (a && !b) return n;
            if (b && !a) return -n;
        }
        return Vector2.Dot(n, plan.market - mid) >= 0f ? n : -n;
    }

    void WallPiece(KitRecipe recipe, Vector2 mid, Vector2 front, float y, bool follow)
    {
        var side = new Vector2(front.y, -front.x);
        var corner = mid + side * (recipe.frontage * 0.5f) + front * (recipe.depth * 0.5f);
        var at = new Vector3(corner.x, y, corner.y);
        if (follow)
        {
            float l = recipe.frontage, z = recipe.depth * 0.5f;
            float g0 = ground(KitOnGround.Placed(recipe, at, front, false, 0.2f, z)), g1 = ground(KitOnGround.Placed(recipe, at, front, false, l - 0.2f, z));
            float fall = (g0 - g1) / Mathf.Max(0.5f, l - 0.4f), over = float.MinValue;
            for (int i = 0; i <= WallSamples; i++)
            {
                float x = l * i / WallSamples;
                over = Mathf.Max(over, ground(KitOnGround.Placed(recipe, at, front, false, x, z)) - (g0 - (x - 0.2f) * fall));
            }
            at.y = g0 + over - WallSink;
            for (int i = 0; i < recipe.near.Count; i++)
            {
                var sd = recipe.near[i];
                recipe.near[i] = new KitSolid(sd.shape, sd.look, sd.part, sd.at - Vector3.up * (sd.at.x * fall), sd.size, sd.turn, sd.tris, sd.course, sd.bone);
            }
        }
        blocks.kits.Add(new CityBlocks.Laid(recipe, at, CityBlocks.Facing(front), false));
        blocks.carried += KitOnGround.CarryDown(recipe, at, front, false, ground);
        wallGap = Mathf.Max(wallGap, KitOnGround.Gap(recipe, at, front, false, ground));
        on.taken.Put((mid, front, recipe.frontage, recipe.depth));
    }

    public void Lay()
    {
        var w = plan.wall;
        if (w == null || !w.Stands || w.style.kind != WallKind.Wall || !KitBuildings.Face(on.city).WallOfPieces) return;
        Gates(w);
        CoastalTowers(w);
        Turrets(w);
        Watchtowers(w);
        foreach (var run in w.runs) Run(w, run);
    }

    void Gates(CityWall w)
    {
        foreach (var g in w.gates)
        {
            var recipe = BoneWall.Make("great jaw gate", BoneWall.GateFrontage(g.width), CityPieces.SeedAt(CityFronts.SeedFrom + 31, g.at));
            var along = g.along.normalized;
            var inward = Inward(w, g.at, new Vector2(along.y, -along.x));
            var through = Through(g.at);
            if (through.sqrMagnitude > 0.5f) inward = Vector2.Dot(through, inward) >= 0f ? through : -through;
            WallPiece(recipe, g.at, inward, ground(g.at) - WallSink, false);
            wallGates++;
        }
    }

    void CoastalTowers(CityWall w)
    {
        foreach (var tower in w.towers)
        {
            var recipe = BoneWall.Make(BoneWall.TowerName, 0f, CityPieces.SeedAt(CityFronts.SeedFrom + 32, tower.at));
            float foot = ground(tower.at);
            for (int k = 0; k < 16; k++)
            {
                float a = k * Mathf.PI / 8f;
                foot = Mathf.Min(foot, ground(tower.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (tower.wide * 0.5f)));
            }
            var toLand = tower.facing.sqrMagnitude > 1e-6f ? -tower.facing.normalized : Vector2.up;
            WallPiece(recipe, tower.at, toLand, foot - WallSink, false);
            towers.Add((tower.at, tower.wide * 0.5f));
            wallTowers++;
        }
    }

    void Turrets(CityWall w)
    {
        foreach (var turret in w.turrets)
        {
            var recipe = BoneWall.Make(BoneWall.TurretName, 0f, CityPieces.SeedAt(CityFronts.SeedFrom + 34, turret.at));
            var toLand = turret.facing.sqrMagnitude > 1e-6f ? -turret.facing.normalized : Vector2.up;
            WallPiece(recipe, turret.at, toLand, turret.foot - WallSink, false);
            towers.Add((turret.at, turret.wide * 0.5f));
            wallTurrets++;
        }
    }

    void Watchtowers(CityWall w)
    {
        foreach (var watch in w.watchtowers)
        {
            var recipe = BoneWall.Make(BoneWall.WatchtowerName, 0f, CityPieces.SeedAt(CityFronts.SeedFrom + 35, watch.at));
            var inward = watch.facing.sqrMagnitude > 1e-6f ? -watch.facing.normalized : Vector2.up;
            WallPiece(recipe, watch.at, inward, watch.foot - WallSink, false);
            towers.Add((watch.at, watch.wide * 0.5f));
            wallWatchtowers++;
        }
    }

    void Run(CityWall w, CityWallRun run)
    {
        var line = new List<Vector2>(run.line);
        if (run.closed && line.Count > 2) line.Add(line[0]);
        if (line.Count < 2) return;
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
            if (from == 0f) from = CityWalls.AtATurret(w, line[0]) ? TurretOf(w, line[0]) : EndPier(w, line[0], line[1] - line[0]);
            if (to == length) to = length - (CityWalls.AtATurret(w, line[line.Count - 1]) ? TurretOf(w, line[line.Count - 1]) : EndPier(w, line[line.Count - 1], line[line.Count - 2] - line[line.Count - 1]));
        }
        int n = Mathf.FloorToInt(length / WallStep);
        var free = new bool[n];
        for (int i = 0; i < n; i++)
        {
            float t = (i + 0.5f) * WallStep;
            CityFronts.At(line, along, t, out var m, out _);
            free[i] = t > from && t < to && !AtAGate(w, m) && !AtAWatchtower(w, m);
        }
        for (int a = 0; a < n;)
        {
            if (!free[a]) { a++; continue; }
            int b = a;
            while (b < n && free[b]) b++;
            float t0 = Mathf.Max(from, a * WallStep), t1 = Mathf.Min(to, b == n ? length : b * WallStep);
            Stretches(w, line, along, t0, t1);
            a = b;
        }
    }

    void Stretches(CityWall w, List<Vector2> line, List<float> along, float t0, float t1)
    {
        int pieces = Mathf.Max(1, Mathf.CeilToInt((t1 - t0) / BoneWall.Stretch - 0.01f));
        float each = (t1 - t0) / pieces;
        for (int k = 0; k < pieces; k++)
        {
            CityFronts.At(line, along, t0 + each * k, out var pa, out _);
            CityFronts.At(line, along, t0 + each * (k + 1), out var pb, out _);
            var chord = pb - pa;
            float run2 = chord.magnitude;
            if (run2 < WallShortest) continue;
            var dir = chord / run2;
            var mid = (pa + pb) * 0.5f;
            var front = Inward(w, mid, new Vector2(dir.y, -dir.x));
            if (Mathf.Abs(ground(pa) - ground(pb)) / run2 > WallSteepest) Stepped(pa, dir, run2, front);
            else Stretch(mid, front, run2, true);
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
            if ((t.at - end).magnitude < t.wide * CityWalls.TurretShare) return t.wide * 0.5f;
        return 0f;
    }

    float EndPier(CityWall w, Vector2 end, Vector2 toRun)
    {
        var dir = toRun.normalized;
        var at = end + dir * (BoneWall.PierWide * 0.5f);
        var recipe = BoneWall.Make(BoneWall.EndPierName, 0f, CityPieces.SeedAt(CityFronts.SeedFrom + 33, at));
        var front = Inward(w, at, new Vector2(dir.y, -dir.x));
        float foot = Mathf.Min(ground(at), Mathf.Min(ground(end), ground(end + dir * BoneWall.PierWide)));
        WallPiece(recipe, at, front, foot - WallSink, false);
        wallEnds++;
        return BoneWall.PierWide;
    }

    readonly List<(Vector2 at, float radius)> towers = new();
    public IReadOnlyList<(Vector2 at, float radius)> Towers => towers;

    void Stretch(Vector2 mid, Vector2 front, float run, bool follow, float y = float.NaN)
    {
        int seed = CityPieces.SeedAt(CityFronts.SeedFrom + 30, mid);
        var recipe = BoneWall.Make("rib wall", run, seed);
        WallPiece(recipe, mid, front, float.IsNaN(y) ? ground(mid) : y, follow);
        wallMetres += run;
        wallPieces++;
    }

    void Stepped(Vector2 from, Vector2 dir, float run, Vector2 front)
    {
        int steps = Mathf.Max(1, Mathf.RoundToInt(run / StepLong));
        float each = run / steps;
        for (int k = 0; k < steps; k++)
        {
            var a = from + dir * (each * k);
            var b = a + dir * each;
            float high = Mathf.Max(ground(a), ground(b), ground((a + b) * 0.5f));
            Stretch((a + b) * 0.5f, front, each, false, high - WallSink);
            wallSteps++;
        }
    }
}
