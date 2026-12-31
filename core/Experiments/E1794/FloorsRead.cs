// A city's floor read as the game lays it (#1794): at every spot of its streets and squares the piece of paving that owns the spot must lie there and nothing over it. Told by E1794 (`floors <kind>:<world>`), held by OneFloorTests.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class FloorsRead
{
    const float Every = 0.35f, Cell = 2f, Over = 0.06f, Under = 0.1f;

    public readonly CityPlan plan;
    public readonly PavedStreets paved;
    public readonly Func<Vector2, float> ground;
    public readonly List<(Vector2 at, float apart, string where)> endsAt = new(), humpsAt = new();
    public readonly CityBlocks blocks;
    public int asked, bare, twice, corners, bridges;
    public readonly List<(Vector2 at, float apart, string where)> fallen = new();
    public readonly List<(Vector2 at, float apart, string where)> through = new(), sills = new(), sags = new(), drowned = new(), raised = new();
    public readonly List<(Vector2 at, float apart, string where)> cornerAt = new();
    public readonly List<(Vector2 at, float apart, string where)> bareAt = new(), twiceAt = new();
    readonly Dictionary<(int, int), List<(Vector3 a, Vector3 b, Vector3 c)>> faces = new();

    public FloorsRead(CityPlan plan, IslandShape shape, bool asDrawn = false)
    {
        this.plan = plan;
        var drawn = asDrawn ? new MadeGround(shape, shape.recipe.radius * 2f, Grid) : null;
        ground = p => Mathf.Max(drawn?.Shape(p, out _, out _, out _) ?? shape.Height(p), shape.banks.Masonry(p));
        blocks = new CityBlocks();
        foreach (var p in plan.plots) blocks.Add(p, ground, 0f, plan.slip);
        blocks.Market(plan, ground);
        var underfoot = new CityUnderfoot(ground);
        blocks.Walkways(plan, ground, 0f, underfoot);
        CityDecks.Lay(plan, blocks, underfoot, ground, 0f);
        if (PavedStreets.PavingOf(plan) == null)
        {
            Bridges(underfoot);
            return;
        }
        var paths = new CityPaving(plan);
        paths.DoorPaths(plan, blocks.Doors(undressed: true), ground);
        paths.DoorPaths(plan, blocks, ground);
        paved = new PavedStreets(plan, ground, blocks.StopPaving(), paths.paths);
        underfoot.Paved(paved);
        Bridges(underfoot);
        foreach (var cut in paved.cuts)
            for (int t = 0; t < cut.triangles.Count; t += 3) Put(cut.corners[cut.triangles[t]].at, cut.corners[cut.triangles[t + 1]].at, cut.corners[cut.triangles[t + 2]].at);
        Corners();
        EndsAndHumps();
        foreach (var a in plan.areas.Where(a => a.radius > 0f && (a.kind == CityYard.Square || CityJoins.IsJoint(a))))
            for (float x = -a.radius; x <= a.radius; x += Every)
                for (float z = -a.radius; z <= a.radius; z += Every)
                    if (x * x + z * z < a.radius * a.radius) Ask(a.at + new Vector2(x, z), a.kind);
        foreach (var s in plan.streets)
            for (int k = 1; k < s.way.points.Count; k++)
            {
                Vector2 a = new(s.way.points[k - 1].x, s.way.points[k - 1].z), b = new(s.way.points[k].x, s.way.points[k].z), side = new((b - a).normalized.y, -(b - a).normalized.x);
                for (float t = 0f; t < 1f; t += Every / Mathf.Max(Every, (b - a).magnitude))
                    for (float x = -s.way.halfWidth; x <= s.way.halfWidth; x += Every) Ask(Vector2.Lerp(a, b, t) + side * x, s.name);
            }
    }

    void Bridges(CityUnderfoot underfoot)
    {
        StreetBridges.Lay(plan, blocks, underfoot, ground, paved);
        foreach (var s in plan.streets.Where(s => s.kind == CityStreetKind.Bridge && s.way.points.Count > 1))
        {
            bridges++;
            for (int k = 1; k < s.way.points.Count; k++)
                for (float t = 0f; t < 1f; t += Every / Mathf.Max(Every, (s.way.points[k] - s.way.points[k - 1]).magnitude))
                {
                    var on = Vector3.Lerp(s.way.points[k - 1], s.way.points[k], t);
                    var p = new Vector2(on.x, on.z);
                    float falls = on.y - (paved != null && paved.Top(p, out float flags) ? flags : underfoot.At(p));
                    if (falls > Falls) fallen.Add((p, falls, s.name));
                    var side = new Vector2(s.way.points[k].z - s.way.points[k - 1].z, s.way.points[k - 1].x - s.way.points[k].x).normalized;
                    for (float x = -0.8f; x <= 0.81f; x += 0.4f) Through(p + side * (x * s.way.halfWidth), underfoot, s.name);
                }
            Sags(s, underfoot);
            Sill(s, 0, 1, underfoot);
            Sill(s, s.way.points.Count - 1, s.way.points.Count - 2, underfoot);
        }
        Raised();
    }

    void Sags(CityStreet s, CityUnderfoot underfoot)
    {
        Vector3 a = s.way.points[0], b = s.way.points[^1];
        foreach (var p in s.way.points)
        {
            float line = Mathf.Lerp(a.y, b.y, new Vector2(p.x - a.x, p.z - a.z).magnitude / new Vector2(b.x - a.x, b.z - a.z).magnitude), floor = underfoot.At(new Vector2(p.x, p.z));
            if (line - floor > Sagging) sags.Add((new Vector2(p.x, p.z), line - floor, s.name));
        }
    }

    void Raised()
    {
        for (int k = 0; k < blocks.kits.Count; k++)
        {
            var kit = blocks.kits[k];
            if (kit.recipe.type != StreetBridges.Name) continue;
            foreach (var (centre, _, _) in blocks.held[k])
                if (!kit.recipe.near.Exists(s => (s.at - centre).magnitude < 0.005f)) raised.Add((new Vector2(kit.corner.x, kit.corner.z), kit.recipe.near.Min(s => (s.at - centre).magnitude), kit.recipe.type));
        }
    }

    void Through(Vector2 p, CityUnderfoot underfoot, string where)
    {
        if (paved != null && paved.Top(p, out float laid) && ground(p) - laid > Pokes) drowned.Add((p, ground(p) - laid, where));
        if (paved != null && paved.Top(p, out float flags) && underfoot.OnBoards(p) is { } slab && slab - flags > Fights) through.Add((p, slab - flags, where));
    }

    void Sill(CityStreet s, int end, int inward, CityUnderfoot underfoot)
    {
        Vector2 at = new(s.way.points[end].x, s.way.points[end].z), ahead = (at - new Vector2(s.way.points[inward].x, s.way.points[inward].z)).normalized;
        float was = underfoot.At(at - ahead * PastTheEnd);
        for (float t = -PastTheEnd; t <= PastTheEnd; t += 0.1f)
        {
            float here = underfoot.At(at + ahead * t);
            if (Mathf.Abs(here - was) > Steps) sills.Add((at + ahead * t, here - was, s.name));
            was = here;
        }
    }

    void Corners()
    {
        var ends = new List<(CityStreet s, Vector2 at, Vector2 on)>();
        foreach (var s in plan.streets.Where(s => s.way.points.Count > 1 && s.kind != CityStreetKind.Bridge))
            foreach (bool first in new[] { true, false })
            {
                var w = s.way.points;
                Vector3 a = first ? w[0] : w[^1], b = first ? w[1] : w[^2];
                ends.Add((s, new Vector2(a.x, a.z), new Vector2(a.x - b.x, a.z - b.z).normalized));
            }
        foreach (var (s, at, on) in ends)
        {
            if (!paved.Top(at - on * 0.6f, out _)) continue;
            foreach (var o in ends.Where(o => o.s != s && (o.at - at).magnitude < Meet && paved.Top(o.at - o.on * 0.6f, out _)))
                for (float x = -s.way.halfWidth; x <= s.way.halfWidth; x += Every)
                    for (float z = -s.way.halfWidth; z <= s.way.halfWidth; z += Every)
                    {
                        var p = at + new Vector2(x, z);
                        if ((p - at).magnitude > s.way.halfWidth - 0.4f || (p - o.at).magnitude > o.s.way.halfWidth - 0.4f || Vector2.Dot(p - at, on) < 0.2f || Vector2.Dot(p - o.at, o.on) < 0.2f || paved.At(p).edge > 0f) continue;
                        corners++;
                        cornerAt.Add((p, 0f, s.name));
                    }
        }
    }

    const float Falls = 0.12f, PastTheEnd = 5f, Steps = 0.3f, Sagging = 0.35f, Pokes = 0.04f, Fights = 0.01f, Grid = 4f, Meet = 1f, Drops = 0.2f, Bumps = 0.35f, Round = 2f;

    bool Covered(Vector2 p) => faces.TryGetValue((Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell)), out var list) && list.Exists(f => Holds(f.a, f.b, f.c, p));

    static bool Holds(Vector3 a, Vector3 b, Vector3 c, Vector2 p)
    {
        float One(Vector3 u, Vector3 v) => (v.x - u.x) * (p.y - u.z) - (v.z - u.z) * (p.x - u.x);
        float x = One(a, b), y = One(b, c), z = One(c, a);
        return x >= 0f && y >= 0f && z >= 0f || x <= 0f && y <= 0f && z <= 0f;
    }

    void EndsAndHumps()
    {
        foreach (var s in plan.streets.Where(s => s.way.points.Count > 1))
        {
            var line = new List<Vector2>();
            for (int k = 1; k < s.way.points.Count; k++)
            {
                Vector2 a = new(s.way.points[k - 1].x, s.way.points[k - 1].z), b = new(s.way.points[k].x, s.way.points[k].z);
                int n = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / 0.5f));
                for (int j = 0; j < n; j++) line.Add(Vector2.Lerp(a, b, j / (float)n));
            }
            if (line.Count < 12) continue;
            int by = Mathf.RoundToInt(Round / 0.5f);
            var worst = (at: Vector2.zero, high: 0f);
            for (int k = by; k + by < line.Count; k++)
                if (paved.Top(line[k], out float mid) && paved.Top(line[k - by], out float before) && paved.Top(line[k + by], out float after) && mid - 0.5f * (before + after) is var high && high > worst.high) worst = (line[k], high);
            if (worst.high > Bumps) humpsAt.Add((worst.at, worst.high, s.name));
            foreach (bool first in new[] { true, false })
            {
                Vector2 end = first ? line[0] : line[^1], on = (end - (first ? line[2] : line[^3])).normalized, side = new(on.y, -on.x);
                float most = 0f;
                for (float x = -0.7f; x <= 0.7f; x += 0.35f)
                {
                    Vector2 inside = end - on * 0.7f + side * (x * s.way.halfWidth), outside = end + on * 1.2f + side * (x * s.way.halfWidth);
                    if (paved.Top(inside, out float top) && !paved.Top(outside, out _)) most = Mathf.Max(most, top - ground(outside));
                }
                if (most > Drops && most < PavedStreets.RunsOutMost && !Covered(end + on * 0.35f)) endsAt.Add((end, most, s.name));
            }
        }
    }

    void Put(Vector3 a, Vector3 b, Vector3 c)
    {
        for (int x = Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) / Cell); x <= Mathf.FloorToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)) / Cell); x++)
            for (int z = Mathf.FloorToInt(Mathf.Min(a.z, Mathf.Min(b.z, c.z)) / Cell); z <= Mathf.FloorToInt(Mathf.Max(a.z, Mathf.Max(b.z, c.z)) / Cell); z++)
            {
                if (!faces.TryGetValue((x, z), out var list)) faces[(x, z)] = list = new();
                list.Add((a, b, c));
            }
    }

    void Ask(Vector2 p, string where)
    {
        if (!paved.Top(p, out float top)) return;
        asked++;
        float over = 0f, least = 9f;
        if (faces.TryGetValue((Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell)), out var list))
            foreach (var (a, b, c) in list)
            {
                float d = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z);
                if (Mathf.Abs(d) < 1e-7f) continue;
                float u = ((b.z - c.z) * (p.x - c.x) + (c.x - b.x) * (p.y - c.z)) / d, v = ((c.z - a.z) * (p.x - c.x) + (a.x - c.x) * (p.y - c.z)) / d;
                if (u < -1e-4f || v < -1e-4f || u + v > 1.0001f) continue;
                float apart = u * a.y + v * b.y + (1f - u - v) * c.y - top;
                over = Mathf.Max(over, apart);
                least = Mathf.Min(least, Mathf.Abs(apart));
            }
        if (over > Over)
        {
            twice++;
            twiceAt.Add((p, over, where));
        }
        if (least > Under)
        {
            bare++;
            bareAt.Add((p, least, where));
        }
    }

    public string Said() => $"{asked} spots asked, {twice} with a second floor over the first ({Worst(twiceAt)}), {bare} with none ({Worst(bareAt)}), {corners} left open between two streets' ends ({Worst(cornerAt)}); {endsAt.Count} ends that stand in the air ({Worst(endsAt)}); {humpsAt.Count} streets over a hump ({Worst(humpsAt)}); {bridges} bridges, {fallen.Count} spots of them down in the water ({Worst(fallen)}), {through.Count} with the slab through the flags ({Worst(through)}), {sills.Count} steps at their ends ({Worst(sills)}), {raised.Count} stones drawn where their solids are not ({Worst(raised)}), {sags.Count} places where a bridge goes down into its stream ({Worst(sags)}), {drowned.Count} with the ground through the flags ({Worst(drowned)})";

    static string Worst(List<(Vector2 at, float apart, string where)> of) => string.Join("; ", of.GroupBy(o => o.where).OrderByDescending(g => g.Count()).Take(5).Select(g => $"{g.Key} {g.Count()}, up to {g.Max(o => o.apart):0.00} m at {g.OrderByDescending(o => o.apart).First().at}"));
}
