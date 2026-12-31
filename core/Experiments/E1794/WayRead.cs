// Every road, quay and bridge of a great city walked at a player's feet (#1794, brief 606), on the floor the scene lays (FloorAsLaid), in three lines side by side: a step too high, a slope too steep, a gap, a hump, a bridge that ends in the air, a bank with a bare face beside it, and a stream under a house. Told by E1794 (`walk <world> ...`), a row a fault.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class WayRead
{
    public const float Every = 0.1f, StepMost = 0.25f, SlopeOver = 0.5f, ClimbsMost = 55f, GapHalf = 1f, HumpHalf = 2f, OnePlace = 3f, PastABridge = 0.6f, BankLeast = 1f, UnderAHouse = 0.15f, Inside = 0.5f, ClimbsAt = 0.36f, ToAStreet = 9f, StreetsFloor = 3f;
    public const int BankCells = 4;
    const string QuaysEdge = "the quay's edge";
    static readonly float[] Lines = { 0f, -0.6f, 0.6f }, Middle = { 0f };

    public readonly struct Fault
    {
        public readonly string kind, where;
        public readonly Vector2 at;
        public readonly float by;

        public Fault(string kind, string where, Vector2 at, float by) => (this.kind, this.where, this.at, this.by) = (kind, where, at, by);
    }

    public readonly string name;
    public readonly List<Fault> faults = new();
    public float metres;
    public int doors;
    readonly CityPlan plan;
    readonly FloorAsLaid floor;

    public WayRead(CityPlan plan, IslandShape shape, int world)
    {
        this.plan = plan;
        name = $"{plan.theme.id}:{world}";
        floor = new FloorAsLaid(plan, shape);
        foreach (var s in plan.streets.Where(s => s.way.points.Count > 1)) Walked(s.name, s.way.points.ConvertAll(p => new Vector2(p.x, p.z)), s.way.halfWidth);
        if (plan.ships == null && CityPaving.QuayLine(plan) is var (from, to)) Walked("the pier", new List<Vector2> { from, to }, CityPaving.QuayWide * 0.5f);
        foreach (var e in plan.waterfront.Where(e => e.kind == CityEdgeKind.Quay && e.line.Count > 1)) Walked(QuaysEdge, e.line, e.half);
        foreach (var s in plan.streets.Where(s => s.kind == CityStreetKind.Bridge && s.way.points.Count > 1)) Ends(s);
        if (plan.ships == null && !plan.uncut) Doors();
        if (shape.worn == null) return;
        if (!plan.rock)
            foreach (var (at, high, cells) in new GroundRead(plan, shape).bareSteps.Where(b => b.cells >= BankCells && b.high > BankLeast)) faults.Add(new Fault("bare bank", $"{cells} spots", at, high));
        if (plan.ships == null && !plan.boarded) Houses(shape);
    }

    void Walked(string where, List<Vector2> line, float half)
    {
        for (int k = 1; k < line.Count; k++) metres += (line[k] - line[k - 1]).magnitude;
        foreach (float side in where == QuaysEdge ? Middle : Lines) Line(where, Beside(line, side * half));
    }

    static List<Vector2> Beside(List<Vector2> line, float off)
    {
        var beside = new List<Vector2>();
        for (int k = 0; k < line.Count; k++)
        {
            var way = (line[Mathf.Min(k + 1, line.Count - 1)] - line[Mathf.Max(0, k - 1)]).normalized;
            beside.Add(line[k] + new Vector2(way.y, -way.x) * off);
        }
        return beside;
    }

    void Line(string where, List<Vector2> line)
    {
        var at = new List<Vector2>();
        for (int k = 1; k < line.Count; k++)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt((line[k] - line[k - 1]).magnitude / Every));
            for (int j = 0; j < n; j++) at.Add(Vector2.Lerp(line[k - 1], line[k], j / (float)n));
        }
        at.Add(line[line.Count - 1]);
        var foot = at.ConvertAll(floor.WalkedAt);
        int slope = Mathf.RoundToInt(SlopeOver / Every), gap = Mathf.RoundToInt(GapHalf / Every), hump = Mathf.RoundToInt(HumpHalf / Every);
        float climbs = Mathf.Tan(ClimbsMost * Mathf.Deg2Rad) * SlopeOver;
        for (int k = 0; k < foot.Count; k++)
        {
            if (k > 0 && Mathf.Abs(foot[k] - foot[k - 1]) is var step && step > StepMost) Found("step", where, at[k], step);
            else if (k >= slope && !Steps(foot, k - slope, k) && Mathf.Abs(foot[k] - foot[k - slope]) is var rise && rise > climbs) Found("too steep", where, at[k], rise);
            if (k >= gap && k + gap < foot.Count && Mathf.Min(foot[k - gap], foot[k + gap]) - foot[k] is var falls && falls > StepMost) Found("gap", where, at[k], falls);
            if (k >= hump && k + hump < foot.Count && foot[k] - Mathf.Max(foot[k - hump], foot[k + hump]) is var over && over > StepMost) Found("hump", where, at[k], over);
        }
    }

    static bool Steps(List<float> foot, int from, int to)
    {
        for (int k = from + 1; k <= to; k++)
            if (Mathf.Abs(foot[k] - foot[k - 1]) > StepMost) return true;
        return false;
    }

    void Found(string kind, string where, Vector2 at, float by)
    {
        int near = faults.FindIndex(f => f.kind == kind && (f.at - at).sqrMagnitude < OnePlace * OnePlace);
        if (near < 0) faults.Add(new Fault(kind, where, at, by));
        else if (faults[near].by < by) faults[near] = new Fault(kind, where, faults[near].at, by);
    }

    void Ends(CityStreet s)
    {
        var points = s.way.points;
        foreach (var (end, inward) in new[] { (points[0], points[1]), (points[points.Count - 1], points[points.Count - 2]) })
        {
            Vector2 at = new(end.x, end.z), ahead = (at - new Vector2(inward.x, inward.z)).normalized;
            float falls = floor.WalkedAt(at - ahead * 0.2f) - floor.WalkedAt(at + ahead * PastABridge);
            if (falls > StepMost) Found("bridge ends in the air", s.name, at, falls);
        }
    }

    void Doors()
    {
        foreach (var p in plan.plots.Where(p => !p.type.floating && !p.Open))
        {
            var door = p.Door;
            float least = ToAStreet, worst = 0f;
            var to = door;
            foreach (var s in plan.streets)
                for (int k = 1; k < s.way.points.Count; k++)
                {
                    Vector3 a = s.way.points[k - 1], b = s.way.points[k];
                    Vector2 from = new(a.x, a.z), along = new(b.x - a.x, b.z - a.z);
                    float t = Mathf.Clamp01(Vector2.Dot(door - from, along) / Mathf.Max(1e-6f, along.sqrMagnitude)), off = (from + along * t - door).magnitude;
                    if (off >= least || Mathf.Abs(Mathf.Lerp(a.y, b.y, t) - p.floor) > StreetsFloor) continue;
                    (least, to) = (off, from + along * t);
                }
            var at = door;
            float was = p.floor;
            float far = Mathf.Max(0.01f, (to - door).magnitude);
            for (float gone = 0f; gone <= far; gone += Every)
            {
                var q = Vector2.Lerp(door, to, gone / far);
                float foot = floor.WalkedAt(q);
                if (Mathf.Abs(foot - was) > worst) (worst, at) = (Mathf.Abs(foot - was), q);
                was = foot;
            }
            doors++;
            if (worst > ClimbsAt) faults.Add(new Fault("door over a drop", p.type.name, at, worst));
        }
    }

    void Houses(IslandShape shape)
    {
        foreach (var p in plan.plots.Where(p => !p.type.floating && p.type.role != BuildingRole.Shipyard))
        {
            int wet = 0, asked = 0;
            for (float y = -p.depth * 0.5f + Inside; y <= p.depth * 0.5f - Inside; y += Inside)
                for (float x = -p.width * 0.5f + Inside; x <= p.width * 0.5f - Inside; x += Inside)
                {
                    var q = p.at + p.front * y + p.Side * x;
                    asked++;
                    if (shape.worn.Wet(q)) wet++;
                }
            if (asked > 0 && wet > asked * UnderAHouse) faults.Add(new Fault("stream under a house", p.type.name, p.at, wet / (float)asked));
        }
    }

    public string Rows() => string.Join("\n", new[] { $"city\t{name}\t{plan.name}\t{metres.ToString("0", CultureInfo.InvariantCulture)}\t{plan.streets.Count(s => s.kind == CityStreetKind.Bridge)}\t{doors}" }.Concat(faults.OrderBy(f => f.kind).ThenByDescending(f => f.by).Select(f => FormattableString.Invariant($"{f.kind}\t{name}\t{f.where}\t{f.by:0.00}\t{f.at.x:0.0}:{f.at.y:0.0}"))));

    public static IEnumerable<(CityPlan plan, IslandShape shape)> Cities(int world, string kind = null)
    {
        IslandWorld.Use(new IslandWorld());
        var all = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
        var sites = WorldSites.Make(world, all);
        foreach (var placed in all.Where(p => sites.cityKeys.Contains(p.key) && (kind == null || sites.ThemeOf(p)?.id == kind)))
        {
            var shape = IslandMaker.Fitted(placed.recipe, out _);
            if (IslandMaker.Settle(shape, sites.GrantOf(placed), sites.OrderOf(placed)).city is { } plan) yield return (plan, shape);
        }
    }

    public static IEnumerable<WayRead> Of(int world, string kind = null) => Cities(world, kind).Select(c => new WayRead(c.plan, c.shape, world));
}
