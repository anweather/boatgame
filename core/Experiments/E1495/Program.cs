// The grown village experiment's entry (#1495): e1495 <folder> cuts the hand-made fjord village into its pieces, grows new plans from them by seed, counts the pieces of each grown plan not found in the example and the samples thrown away, fits the grown plans to the second inlet of fjord island 2 by a cost, and draws grown.png (the example beside four grown plans) and fitted.png into the folder.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class E1495Program
{
    public const float Snap = 5f, PanelMetres = 300f, PanelStep = 0.5f, PaperMetres = 480f, PaperStep = 0.8f;
    public const int Seeds = 4, SamplesEach = 40;

    public static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1495";
        Directory.CreateDirectory(folder);
        var hand = TestGroundVillages.Fjord;
        var ground = SettlementGrounds.Fjord;
        var example = Example(hand, ground);
        var grower = new Grower(example);
        Console.WriteLine($"the hand-made fjord village as a graph: {example.nodes.Count} nodes, {example.edges.Count} edges, {example.houses.Count} buildings, {example.Loops()} closed loops");
        Console.WriteLine($"  its pieces: {grower.pieces.Count} nodes ({grower.pieces.Count(p => p.halves.Length == 1)} ends, {grower.pieces.Count(p => p.halves.Length == 2)} bends or straights, {grower.pieces.Count(p => p.halves.Length >= 3)} meetings), its landing a {grower.pieces.First(p => p.node == example.landing)}");
        foreach (var kind in example.edges.Select(e => e.kind).Distinct()) Console.WriteLine($"  {kind}: {example.edges.Count(e => e.kind == kind)} edges, {example.edges.Where(e => e.kind == kind).Sum(example.Length):0} m, ends at {string.Join(", ", example.nodes.Where((n, i) => grower.pieces.Any(p => p.node == i && p.halves.Length == 1 && p.halves[0].kind == kind)).GroupBy(n => n.tag == "" ? "nothing" : n.tag).Select(g => $"{g.Key} {g.Count()}"))}");
        var self = grower.Check(example, Grower.Tolerance);
        Console.WriteLine($"  read again, the example's own pieces not found in it: {self.missed} of {self.pieces}, buildings {self.housesMissed} of {self.houses}");
        var grown = new List<(int seed, VPlan plan)>();
        int thrown = 0;
        var reasons = new List<string>();
        for (int s = 1; grown.Count < Seeds && s <= Seeds * SamplesEach; s++)
        {
            var g = grower.Grow(s, out string why);
            if (g == null)
            {
                thrown++;
                reasons.Add(why);
                continue;
            }
            grown.Add((s, g));
        }
        Console.WriteLine();
        Console.WriteLine($"grown: {grown.Count} plans kept, {thrown} samples thrown away before them");
        foreach (var r in reasons.Take(6)) Console.WriteLine($"  thrown: {r}");
        foreach (var (seed, g) in grown)
        {
            var c = grower.Check(g, Grower.Tolerance);
            Console.WriteLine($"  seed {seed}: {g.nodes.Count} nodes, {g.edges.Count} edges, {g.edges.Sum(g.Length):0} m of way, {g.houses.Count} buildings ({g.houses.Count(h => h.use == FjordUse.Cottage)} cottages, {g.houses.Count(h => h.use == FjordUse.House)} better houses, {g.houses.Count(h => h.use == FjordUse.BoatShed)} boat sheds), {g.Loops()} loops; pieces not in the example: {c.missed} of {c.pieces} nodes, {c.housesMissed} of {c.houses} buildings");
            foreach (var w in c.what.Take(5)) Console.WriteLine($"    {w}");
        }
        Console.WriteLine("  buildings laid again at their pieces' nodes in the kept plans (in the example / tried / hung on another way / overlapping / on a way):");
        foreach (var use in example.houses.Select(h => h.use).Distinct())
        {
            int Of(Grower.Tries w) => grower.tries.GetValueOrDefault((use, w));
            Console.WriteLine($"    {use,-10} {example.houses.Count(h => h.use == use),3} / {Of(Grower.Tries.Tried),3} / {Of(Grower.Tries.HangsElsewhere),3} / {Of(Grower.Tries.Overlaps),3} / {Of(Grower.Tries.OnAWay),3}; laid {grown.Sum(x => x.plan.houses.Count(h => h.use == use))}");
        }
        Console.WriteLine();
        Console.WriteLine("alike: the share of one plan's buildings with a building of the same use within 4 m in the other (all grown from the landing at the same place and bearing)");
        var all = new List<(string name, VPlan plan)> { ("hand", example) };
        all.AddRange(grown.Select(x => ($"seed {x.seed}", x.plan)));
        Console.WriteLine("            " + string.Join("", all.Select(a => $"{a.name,9}")));
        foreach (var a in all) Console.WriteLine($"  {a.name,-9} " + string.Join("", all.Select(b => $"{Alike(a.plan, b.plan),9:0%}")));
        var panels = all.Select(a => Paper(a.plan, example.nodes[example.landing].at)).ToArray();
        E1495Sheet.Beside(panels).Save(Path.Combine(folder, "grown.png"));
        var inlet = new InletGround(2);
        var fit = new GroundFit(inlet, grower);
        Console.WriteLine();
        Console.WriteLine("fitted to fjord island 2's second inlet (the ground #1120's maker laid its island 2 village on):");
        var fits = new List<(int seed, VPlan plan, float cost)>();
        foreach (var (seed, g) in grown)
        {
            var f = fit.Fit(g);
            var after = Report(inlet, fit, grower, f.nudged);
            Console.WriteLine($"  seed {seed}: cost {f.rigidCost:0} turned and moved, {f.nudgedCost:0} after {f.moves} nudges; {after}");
            fits.Add((seed, f.nudged, f.nudgedCost / Mathf.Max(1, g.houses.Count)));
            if (seed == grown[0].seed) Console.WriteLine($"    the same seed turned and moved only: {Report(inlet, fit, grower, f.rigid)}");
        }
        var bestFit = fits.OrderBy(f => f.cost).First();
        Console.WriteLine($"  best by cost a building: seed {bestFit.seed}");
        var handOnIsland = fit.Fit(example);
        Console.WriteLine($"  the hand-made village itself, fitted the same way: cost {handOnIsland.rigidCost:0} turned and moved, {handOnIsland.nudgedCost:0} after {handOnIsland.moves} nudges; {Report(inlet, fit, grower, handOnIsland.nudged)}");
        E1495Sheet.Beside(Hillshade(inlet, bestFit.plan), Hillshade(inlet, handOnIsland.nudged)).Save(Path.Combine(folder, "fitted.png"));
        return 0;
    }

    static VPlan Example(FjordVillagePlan hand, ISettlementGround ground)
    {
        var ways = hand.lanes.Where(l => !l.name.EndsWith("worn path")).Select(l => (l.way, l.width, l.line));
        var builds = hand.buildings.Select(b => (b.name, b.use, b.pad.centre, b.pad.size, b.pad.turn, b.door)).ToList();
        string Tag(Vector2 p)
        {
            for (float r = 0f; r <= 10f; r += 2f)
                for (int k = 0; k < 16; k++)
                {
                    var q = p + VPlan.Heading(k * 22.5f) * r;
                    if (ground.Height(q.x, q.y) < ground.Water) return "shore";
                }
            return hand.buildings.Any(b => Vector2.Distance(b.door, p) < 4f) ? "door" : "";
        }
        var plan = VPlan.Read(ways, builds, Tag, Snap);
        float best = float.MaxValue;
        for (int i = 0; i < plan.nodes.Count; i++)
        {
            float d = Vector2.Distance(plan.nodes[i].at, FjordIsland.VillageSlipHead);
            if (d < best)
            {
                best = d;
                plan.landing = i;
            }
        }
        for (int i = 0; i < plan.nodes.Count; i++)
        {
            plan.nodes[i].piece = i;
            plan.nodes[i].turn = 0f;
        }
        return plan;
    }

    static float Alike(VPlan a, VPlan b)
    {
        if (a.houses.Count == 0) return 0f;
        int n = 0;
        foreach (var h in a.houses)
        {
            var c = a.Pose(h).centre;
            if (b.houses.Any(o => o.use == h.use && Vector2.Distance(b.Pose(o).centre, c) < 4f)) n++;
        }
        return n / (float)a.houses.Count;
    }

    static string Report(InletGround inlet, GroundFit fit, Grower grower, VPlan g)
    {
        int deep = 0, wet = 0;
        float cut = 0f, fill = 0f;
        foreach (var h in g.houses)
        {
            var (c, turn) = g.Pose(h);
            var pad = FjordVillage.PadOn(inlet, c, h.size, turn, h.use == FjordUse.House ? FjordVillage.Rule.Level : FjordVillage.Rule.OnGround);
            cut = Mathf.Max(cut, pad.cut);
            fill = Mathf.Max(fill, pad.fill);
            if (pad.cut > FjordVillage.EarthworkFrom || pad.fill > FjordVillage.EarthworkFrom) deep++;
            if (g.Corners(h).Any(p => inlet.Water(p.x, p.y))) wet++;
        }
        float over = 0f;
        int steep = 0;
        foreach (var e in g.edges)
        {
            var a = g.nodes[e.a].at;
            var b = g.nodes[e.b].at;
            float len = Vector2.Distance(a, b);
            float grade = Mathf.Abs(inlet.Height(b.x, b.y) - inlet.Height(a.x, a.y)) / Mathf.Max(0.1f, len);
            if (grade > GroundFit.Steepest(e.kind) * 1.15f) steep++;
            over = Mathf.Max(over, grade / GroundFit.Steepest(e.kind));
        }
        var l = g.nodes[g.landing].at;
        var check = grower.Check(g, GroundFit.NudgeTolerance);
        return $"{g.houses.Count} buildings, {deep} cut or filled past 0.5 m (deepest cut {cut:0.00} / fill {fill:0.00} m), {wet} touching water; {steep} of {g.edges.Count} way stretches steeper than their kind allows (worst {over:0.0} times); landing {inlet.Height(l.x, l.y):0.0} m up, {inlet.ToWater(l.x, l.y):0} m from water; pieces not in the example (10 degrees): {check.missed}, buildings {check.housesMissed}";
    }

    static Color WayColour(FjordWay w) => w switch
    {
        FjordWay.Lane => new Color(0.55f, 0.42f, 0.28f),
        FjordWay.Track => new Color(0.6f, 0.55f, 0.35f),
        FjordWay.Alley => new Color(0.75f, 0.55f, 0.35f),
        _ => new Color(0.85f, 0.7f, 0.45f),
    };

    static Color UseColour(FjordUse use) => use switch
    {
        FjordUse.Cottage => new Color(0.85f, 0.35f, 0.25f),
        FjordUse.House => new Color(0.95f, 0.8f, 0.2f),
        FjordUse.BoatShed => new Color(0.35f, 0.55f, 0.95f),
        FjordUse.FishStore => new Color(0.2f, 0.75f, 0.8f),
        FjordUse.Smokehouse => new Color(0.45f, 0.28f, 0.2f),
        FjordUse.Byre or FjordUse.HayBarn => new Color(0.6f, 0.45f, 0.75f),
        FjordUse.Privy => new Color(0.3f, 0.3f, 0.3f),
        _ => new Color(0.9f, 0.6f, 0.2f),
    };

    static void Draw(E1495Sheet pic, VPlan g, Func<Vector2, Vector2> to, float step)
    {
        foreach (var e in g.edges)
        {
            var a = to(g.nodes[e.a].at);
            var b = to(g.nodes[e.b].at);
            pic.Line(a.x, a.y, b.x, b.y, Mathf.Max(0.6f, e.width * 0.5f / step), WayColour(e.kind));
        }
        foreach (var h in g.houses)
        {
            pic.Polygon(g.Corners(h).Select(to).ToArray(), UseColour(h.use));
            var d = to(g.Door(h));
            pic.Dot(d.x, d.y, 1.5f, Color.white);
        }
        foreach (var n in g.nodes)
        {
            var p = to(n.at);
            if (n.tag == "shore") pic.Dot(p.x, p.y, 3f, new Color(0.1f, 0.3f, 0.9f));
        }
        var l = to(g.nodes[g.landing].at);
        for (int k = 0; k < 64; k++)
        {
            var q = l + VPlan.Heading(k * 5.625f) * 9f;
            pic.Dot(q.x, q.y, 1f, new Color(0.9f, 0.1f, 0.1f));
        }
    }

    static E1495Sheet Paper(VPlan g, Vector2 landing)
    {
        int size = Mathf.RoundToInt(PaperMetres / PaperStep);
        var pic = new E1495Sheet(size, size);
        pic.Fill(new Color(0.95f, 0.93f, 0.88f));
        var min = landing - new Vector2(PaperMetres * 0.5f, PaperMetres * 0.5f);
        Vector2 To(Vector2 p) => new((p.x - min.x) / PaperStep, size - (p.y - min.y) / PaperStep);
        for (int k = 0; k <= PaperMetres; k += 50)
        {
            pic.Line(0, k / PaperStep, size, k / PaperStep, 0.5f, new Color(0.85f, 0.83f, 0.78f));
            pic.Line(k / PaperStep, 0, k / PaperStep, size, 0.5f, new Color(0.85f, 0.83f, 0.78f));
        }
        Draw(pic, g, To, PaperStep);
        return pic;
    }

    static E1495Sheet Hillshade(InletGround inlet, VPlan g)
    {
        var mid = g.nodes.Aggregate(Vector2.zero, (s, n) => s + n.at) / g.nodes.Count;
        int size = Mathf.RoundToInt(PanelMetres / PanelStep);
        var min = mid - new Vector2(PanelMetres, PanelMetres) * 0.5f;
        var pic = new E1495Sheet(size, size);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Vector2 To(Vector2 p) => new((p.x - min.x) / PanelStep, size - (p.y - min.y) / PanelStep);
        System.Threading.Tasks.Parallel.For(0, size, j =>
        {
            for (int i = 0; i < size; i++)
            {
                float x = min.x + (i + 0.5f) * PanelStep, z = min.y + PanelMetres - (j + 0.5f) * PanelStep;
                float y = inlet.Height(x, z);
                var n = new Vector3(-(inlet.Height(x + 0.5f, z) - inlet.Height(x - 0.5f, z)), 1f, -(inlet.Height(x, z + 0.5f) - inlet.Height(x, z - 0.5f))).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(n, light)) * 0.6f + 0.4f;
                var c = inlet.Water(x, z) ? new Color(0.25f, 0.38f, 0.48f) : new Color(0.5f, 0.58f, 0.4f);
                bool contour = Mathf.Floor(y) != Mathf.Floor(inlet.Height(x + 1f, z)) || Mathf.Floor(y) != Mathf.Floor(inlet.Height(x, z + 1f));
                bool five = Mathf.Floor(y / 5f) != Mathf.Floor(inlet.Height(x + 1f, z) / 5f) || Mathf.Floor(y / 5f) != Mathf.Floor(inlet.Height(x, z + 1f) / 5f);
                float k = five ? 0.6f : contour ? 0.88f : 1f;
                pic.Set(i, j, new Color(c.r * lit * k, c.g * lit * k, c.b * lit * k));
            }
        });
        Draw(pic, g, To, PanelStep);
        return pic;
    }
}
