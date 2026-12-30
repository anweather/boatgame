// The island tool's marks-picture <folder> [seed]: home's old pair of leading marks as the raft sees it from beyond the reef on the line and to one side, close to, and on the crew's chart; the ground from the island's own heights, the palms as plain crowns, everything else left out (#1782, leading marks). How far each is made out by the game's own air is printed.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[PlaceTool("marks-picture")]
public static class MarksPictureTool
{
    static readonly Color Red = new(0.72f, 0.13f, 0.09f), White = new(0.93f, 0.92f, 0.87f), Wood = new(0.55f, 0.43f, 0.3f), Sand = new(0.86f, 0.78f, 0.6f), Green = new(0.36f, 0.47f, 0.24f), Sea = new(0.2f, 0.45f, 0.52f), Shoal = new(0.36f, 0.66f, 0.64f), Reef = new(0.5f, 0.47f, 0.35f), Leaf = new(0.25f, 0.4f, 0.18f);

    static void Lay(KitRaster k, List<BuiltParts.Part> parts, Vector3 at, Quaternion turn, Color colour)
    {
        foreach (var p in parts) k.Draw(new BuiltParts.Part(p.kind, p.look, p.shape, at + turn * p.at, p.size, turn * p.turn, p.owner), colour, 1);
    }

    static void Pole(KitRaster k, Vector3 at, Quaternion turn)
    {
        Lay(k, CarriedParts.MarkPole(LeadingMarks.PoleLong, LeadingMarks.PoleThick, LeadingMarks.HeadHigh), at, turn, Wood);
        Lay(k, CarriedParts.MarkHead(LeadingMarks.PoleLong, LeadingMarks.HeadWide, LeadingMarks.HeadHigh), at, turn, Red);
    }

    static void Stone(KitRaster k, Vector3 at, float yaw) => Lay(k, CarriedParts.MarkStone(LeadingMarks.StoneWide, LeadingMarks.StoneHigh), at, Quaternion.Euler(0f, yaw, 0f), White);

    static void Seen(string file, IslandPlan home, LeadingLine line, List<PalmGroves.Palm> palms, Vector3 eye, Vector3 at, float fov, int wide, int high, float cell, float near)
    {
        var k = new KitRaster(wide, high, 2);
        k.Look(eye, at, fov);
        var middle = near > 0f ? line.near : Vector2.Lerp(line.near, line.far, 0.5f);
        float half = near > 0f ? near : 210f;
        int n = Mathf.CeilToInt(half * 2f / cell);
        var h = new float[(n + 1) * (n + 1)];
        Vector2 P(int i, int j) => middle + new Vector2(i * cell - half, j * cell - half);
        for (int j = 0; j <= n; j++)
            for (int i = 0; i <= n; i++) h[j * (n + 1) + i] = home.Height(P(i, j));
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float a = h[j * (n + 1) + i], b = h[(j + 1) * (n + 1) + i], c = h[(j + 1) * (n + 1) + i + 1], d = h[j * (n + 1) + i + 1], m = (a + b + c + d) * 0.25f;
                Vector2 p = P(i, j), q = P(i + 1, j + 1);
                var colour = m > 2.2f ? Green : m > 0f ? Sand : m > -0.7f ? Reef : m > -3f ? Shoal : Sea;
                k.Quad(new Vector3(p.x, Mathf.Max(a, 0f), p.y), new Vector3(p.x, Mathf.Max(b, 0f), q.y), new Vector3(q.x, Mathf.Max(c, 0f), q.y), new Vector3(q.x, Mathf.Max(d, 0f), p.y), colour, 2);
            }
        foreach (var p in palms)
        {
            if ((p.Foot - middle).magnitude > half) continue;
            var top = Crown(p);
            k.Box(new Vector3(p.at.x - 0.13f, p.at.y, p.at.z - 0.13f), new Vector3(p.at.x + 0.13f, top.y, p.at.z + 0.13f), Wood, 3);
            for (int f = 0; f < 7; f++)
            {
                var way = Quaternion.Euler(0f, f * 51f + p.turn, 0f) * Vector3.forward;
                var side = new Vector3(way.z, 0f, -way.x) * 0.35f;
                var tip = top + way * p.crown + Vector3.down * p.crown * 0.45f;
                k.Quad(top - side, top + side, tip + side * 0.4f, tip - side * 0.4f, Leaf, 4);
                k.Quad(top + side, top - side, tip - side * 0.4f, tip + side * 0.4f, Leaf, 4);
            }
        }
        float yaw = Mathf.Atan2(line.Seaward.x, line.Seaward.y) * Mathf.Rad2Deg;
        Stone(k, On(home, line.near, LeadingMarks.StoneOver), yaw);
        Pole(k, On(home, line.far, LeadingMarks.PoleOver), LeadingMarks.Upright(yaw));
        var (stone, butt, head) = LeadingMarks.SparesBy(line, home.Height);
        Stone(k, On(home, stone, LeadingMarks.StoneOver), yaw + 40f);
        Vector3 from = On(home, butt, LeadingMarks.HeadWide * 0.2f), to = On(home, head, LeadingMarks.HeadWide * 0.5f);
        Pole(k, (from + to) * 0.5f, Quaternion.LookRotation(to - from, Vector3.up));
        k.Picture(false).Save(file);
    }

    static Vector3 On(IslandPlan home, Vector2 at, float over) => new(at.x, home.Height(at) + over, at.y);

    static List<PalmGroves.Palm> Palms(IslandPlan plan, int seed)
    {
        var palms = PalmGroves.Place(plan, seed);
        for (int i = 0; i < palms.Count; i++)
        {
            var p = palms[i];
            p.at += new Vector3(plan.centre.x, 0f, plan.centre.y);
            palms[i] = p;
        }
        return palms;
    }

    static List<ForestTrees.Tree> Woods(IslandPlan plan)
    {
        float step = plan.GridStep;
        int n = Mathf.RoundToInt(plan.half * 2f / step) + 1;
        var heights = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 4 }, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = plan.Height(plan.centre + new Vector2(i * step - plan.half, j * step - plan.half));
        });
        var trees = GrownForest.Place(plan, heights, n, step);
        for (int i = 0; i < trees.Count; i++)
        {
            var t = trees[i];
            var by = new Vector3(plan.centre.x, 0f, plan.centre.y);
            (t.foot, t.tip) = (t.foot + by, t.tip + by);
            trees[i] = t;
        }
        return trees;
    }

    static int HidesTrees(List<ForestTrees.Tree> trees, Vector3 eye, Vector3 top) => trees.Count(t =>
    {
        var flat = new Vector2(top.x - eye.x, top.z - eye.z);
        var to = new Vector2(t.foot.x - eye.x, t.foot.z - eye.z);
        float share = Vector2.Dot(to, flat) / flat.sqrMagnitude;
        if (share <= 0f || share >= 0.995f) return false;
        float high = Mathf.Lerp(eye.y, top.y, share);
        return (to - flat * share).magnitude < Mathf.Max(1.5f, t.height * 0.2f) && high > t.foot.y + t.height * 0.3f && high < t.foot.y + t.height;
    });

    static Vector3 Crown(PalmGroves.Palm p) => p.at + Vector3.up * p.height;

    static int Hides(List<PalmGroves.Palm> palms, Vector3 eye, Vector3 top) => palms.Count(p =>
    {
        var c = Crown(p);
        var way = top - eye;
        float t = Mathf.Clamp01(Vector3.Dot(c - eye, way) / way.sqrMagnitude);
        return t < 0.995f && (eye + way * t - c).magnitude < p.crown * 0.6f;
    });

    public static int Run(string[] args)
    {
        string folder = args[1];
        int seed = args.Length > 2 ? int.Parse(args[2]) : 4;
        Directory.CreateDirectory(folder);
        for (int s = 1; s <= 8; s++)
        {
            var plan = IslandPlan.Home(s);
            var village = HomeVillageLaid.PlanOf(plan);
            if (LeadingMarks.AtHome(plan, village.huts.Select(h => (h.at, Mathf.Max(h.wide, h.deep) * 0.6f)).ToList()) is not { } at)
            {
                Console.WriteLine($"world {s}: no place");
                continue;
            }
            var trees = Palms(plan, s);
            var top = On(plan, at.line.far, LeadingMarks.PoleOver + LeadingMarks.PoleLong * 0.5f - 0.4f);
            var from = new[] { 60f, 120f, 200f, 300f }.Select(d => at.line.At(d)).Select(p => $"{Hides(trees, new Vector3(p.x, 2f, p.y), top)}");
            var woods = Woods(plan);
            var wood = new[] { 60f, 120f, 200f, 300f }.Select(d => at.line.At(d)).Select(p => $"{HidesTrees(woods, new Vector3(p.x, 2f, p.y), top)}");
            var spare = LeadingMarks.SparesBy(at.line, plan.Height);
            float Near(Vector2 p) => village.huts.Min(h => (h.at - p).magnitude - Mathf.Max(h.wide, h.deep) * 0.6f);
            float Way(Vector2 p) => village.ways.Min(w => w.Distance(p) - w.wide * 0.5f);
            Console.WriteLine($"  from the made village's nearest wall: the stone {Near(at.line.near):0} m, the pole {Near(at.line.far):0} m, what lies by {Near(spare.stone):0} m; from its nearest way {Way(at.line.near):0}, {Way(at.line.far):0} and {Way(spare.stone):0} m (its fire at {village.hearth}, home's village at {plan.village})");
            Console.WriteLine($"  trees of the hill before it: {string.Join(", ", wood)} of {woods.Count}; what lies by, at {plan.Height(spare.stone):0.0}, {plan.Height(spare.butt):0.0} and {plan.Height(spare.head):0.0} m");
            Console.WriteLine($"world {s}: palm crowns before the red top from 60, 120, 200 and 300 m out: {string.Join(", ", from)}");
        }
        var home = IslandPlan.Home(seed);
        var line = LeadingMarks.AtHome(home).line;
        var palms = Palms(home, seed);
        var aim = On(home, Vector2.Lerp(line.near, line.far, 0.3f), 2f);
        var side = new Vector2(line.Seaward.y, -line.Seaward.x);
        Vector2 on = line.At(130f), off = on + side * 9f;
        Seen(Path.Combine(folder, "in-line.png"), home, line, palms, new Vector3(on.x, 2.1f, on.y), aim, 14f, 1200, 620, 2f, 0f);
        Seen(Path.Combine(folder, "nine-metres-off.png"), home, line, palms, new Vector3(off.x, 2.1f, off.y), aim, 14f, 1200, 620, 2f, 0f);
        var stand = line.At(6f) + side * 3.5f;
        Seen(Path.Combine(folder, "old-pair.png"), home, line, palms, On(home, stand, 0f) is var e ? new Vector3(e.x, Mathf.Max(e.y, 0f) + 1.7f, e.z) : default, On(home, line.At(-3f), 0.9f), 48f, 1200, 620, 0.5f, 90f);
        var chart = new Chart(seed);
        foreach (float t in Enumerable.Range(0, 40).Select(i => i * 25f)) chart.Sailed(line.At(1100f - t), "Raft", AskBoat.Raft);
        for (int t = 0; t < 10; t++) chart.Look(line.At(700f - t * 60f), 2f, 6000f);
        chart.Landed(line.near);
        chart.Leads(new[] { line }, new[] { line.near }, LeadingMarks.FoundWithin);
        chart.Advance(100f);
        var drawn = ChartDrawing.Draw(chart);
        var sheet = new Picture(drawn.width, drawn.height);
        Array.Copy(drawn.rgb, sheet.rgb, drawn.rgb.Length);
        sheet.Save(Path.Combine(folder, "chart.png"));
        foreach (float damp in new[] { 0.3f, 0.6f, 0.9f })
        {
            var air = new Air { reach = Air.ReachIn(damp) };
            Console.WriteLine($"damp {damp:0.0}: red top {LeadingMarks.MadeOut(LeadingMarks.HeadWide, air):0} m, white stone {LeadingMarks.MadeOut(LeadingMarks.StoneWide, air):0} m; a lamp on the hook, no moon {LampSeen.HowFar(LampSeen.Candles, air, LampSeen.Needs(0f, 0f, false)):0} m, full moon {LampSeen.HowFar(LampSeen.Candles, air, LampSeen.Needs(0f, 1f, false)):0} m, half dusk {LampSeen.HowFar(LampSeen.Candles, air, LampSeen.Needs(0.5f, 0f, false)):0} m");
        }
        return 0;
    }
}
