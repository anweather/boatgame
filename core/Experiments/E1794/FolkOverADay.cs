// The people of one great city looked at every half hour of a day as they are drawn (#1794, brief 589): their feet put on the very floor the scene puts them on (the ground, the paving, the boards, the quay), who of them is in the water, in a building or a city wall, who stands half over an edge and who, walking, is lifted or dropped from one floor to another between two seconds.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class FolkOverADay
{
    public const float Wet = 0.05f, InAWall = -0.1f, OverAnEdge = 0.45f, Feet = 0.2f, ASecond = 1f / 50f, TouchesAWall = 0.1f, AStep = 0.5f, TooSteep = 0.75f;
    const int Day = 3;

    public readonly string name;
    public readonly int people;
    public int seen;
    public readonly Dictionary<string, List<string>> bad = new();
    readonly HashSet<(string, int)> said = new();
    readonly CityPlan plan;
    readonly CityUnderfoot underfoot;
    readonly Func<Vector2, float> ground;
    readonly TownGround town;
    readonly HeightsKept bare;

    public FolkOverADay(CityPlan plan, IslandShape shape, int world, int key)
    {
        this.plan = plan;
        name = $"{plan.theme.id} {plan.name}, world {world}";
        ground = p => Mathf.Max(shape.Height(p), shape.banks.Masonry(p));
        underfoot = new CityUnderfoot(ground);
        bare = new HeightsKept(ground);
        var blocks = new CityBlocks();
        SquaresLaid squares = null;
        if (plan.ships != null) new ShipsLaid(LandFirst.By.Ships(plan), false).As(blocks, underfoot);
        else squares = Floors(blocks, shape);
        var town = TalkTowns.From(world, key, plan, Vector2.zero);
        TalkTowns.Land(town, shape);
        if (blocks.stallsDrawn.Count > 0)
        {
            town.ground.stalls.Clear();
            foreach (var (at, facing) in blocks.stallsDrawn) town.ground.stalls.Add(new TalkThing { at = at, facing = facing });
        }
        if (squares != null) SquaresTold.To(town, squares.known);
        this.town = town.ground;
        var folk = new Folk(town);
        LandingWorkTold.To(folk, plan, shape);
        var crowd = new CityCrowd(folk);
        crowd.Day(Day);
        people = folk.people.Count;
        for (int half = 0; half < 48; half++) Look(crowd, half * 0.5f);
    }

    SquaresLaid Floors(CityBlocks blocks, IslandShape shape)
    {
        const float sea = 0f;
        var paving = new CityPaving(plan);
        float line = (plan.reach > float.NegativeInfinity ? plan.reach : sea) + CityShore.Margin - 0.3f;
        foreach (var s in plan.streets) paving.Street(s, ground, line);
        foreach (var a in plan.areas)
            if (a.kind == "market") continue;
            else if (CityJoins.IsJoint(a)) paving.Joint(a, ground);
            else paving.Square(a, ground);
        foreach (var p in plan.plots) blocks.Add(p, ground, sea, plan.slip);
        blocks.Market(plan, ground);
        blocks.Walkways(plan, ground, sea, underfoot);
        CityDecks.Lay(plan, blocks, underfoot, ground, sea);
        foreach (var e in plan.waterfront.Where(e => e.kind == CityEdgeKind.Quay))
            for (int k = 1; k < e.line.Count; k++) underfoot.Add(e.line[k - 1], e.line[k], e.half + CityShore.FillPad, e.top);
        paving.DoorPaths(plan, blocks.Doors(undressed: true), ground);
        paving.DoorPaths(plan, blocks, ground);
        if (PavedStreets.PavingOf(plan) != null) underfoot.Paved(new PavedStreets(plan, ground, blocks.StopPaving(), paving.paths));
        StreetBridges.Lay(plan, blocks, underfoot, ground);
        var steps = StreetSteps.Lay(plan, blocks, underfoot.At);
        SquareFlights.Lay(plan, blocks, underfoot);
        CityBoardwalks.Lay(plan, blocks, underfoot, ground, sea);
        var squares = SquaresLaid.Lay(plan, blocks, p => CityDecks.Stands(plan, underfoot, p));
        steps.Underfoot(underfoot);
        return squares;
    }

    bool OnThePier(Vector2 p) => plan.ships == null && CityPaving.QuayLine(plan) is var (from, to) && FreshLines.Off(p, from, to) < CityPaving.QuayWide * 0.5f;

    public float FootAt(Vector2 p)
    {
        float foot = underfoot.Feet(p, bare.At(p), 0f);
        return OnThePier(p) ? Mathf.Max(foot, CityPaving.QuayDeck(0f)) : foot;
    }

    void Look(CityCrowd crowd, float hour)
    {
        var later = crowd.Everyone(Day, hour + ASecond).ToDictionary(f => f.who.index);
        foreach (var f in crowd.Everyone(Day, hour))
        {
            if (!f.Shown) continue;
            seen++;
            float foot = FootAt(f.at);
            string where = FormattableString.Invariant($"{f.who.name} {f.pose} at {hour:0.0} h, {f.at - plan.market}");
            if (foot < -Wet) Bad("in the water", f, FormattableString.Invariant($"{-foot:0.0} m deep, {where}"));
            if (town.buildings.Find(b => b.Holds(f.at, InAWall)) is { } b && !b.inside.Exists(i => i.Holds(f.at, 0f)) && underfoot.OnBoards(f.at) == null) Bad("in a building", f, $"{b.what}, {where}");
            if (town.walls.Exists(w => w.Distance(f.at) < Mathf.Min(w.inner, w.outer) - TouchesAWall) && !town.gates.Exists(g => (g.at - f.at).magnitude < g.width)) Bad("in the city's wall", f, where);
            bool walks = f.pose is CrowdPose.Walking or CrowdPose.Carrying;
            if (!walks && Enumerable.Range(0, 8).Select(k => FootAt(f.at + IslandShape.Compass(k * 45f) * Feet)).ToList() is var round && round.Max() - round.Min() > OverAnEdge) Bad("half over an edge", f, FormattableString.Invariant($"{round.Max() - round.Min():0.0} m, {where}"));
            if (walks && later.TryGetValue(f.who.index, out var next) && next.Shown && (next.at - f.at).magnitude is > 0.05f and < 4f) Steps(f, next.at, where);
        }
    }

    void Steps(CrowdFigure f, Vector2 to, string where)
    {
        float was = FootAt(f.at);
        int parts = Mathf.CeilToInt((to - f.at).magnitude / AStep);
        for (int k = 1; k <= parts; k++)
        {
            float foot = FootAt(Vector2.Lerp(f.at, to, k / (float)parts));
            if (Mathf.Abs(foot - was) > TooSteep) Bad("lifted or dropped as they walk", f, FormattableString.Invariant($"{foot - was:0.0} m, {where}"));
            was = foot;
        }
    }

    void Bad(string kind, CrowdFigure f, string what)
    {
        if (!said.Add((kind, f.who.index))) return;
        if (!bad.TryGetValue(kind, out var all)) bad[kind] = all = new List<string>();
        all.Add(what);
    }

    public string Said() => $"{name}: {people} people, seen {seen} times" + string.Concat(bad.OrderByDescending(k => k.Value.Count).Select(k => $"\n  {k.Key}: {k.Value.Count}\n    " + string.Join("\n    ", k.Value.Take(Some))));

    const int Some = 12;

    public static IEnumerable<FolkOverADay> Of(int world)
    {
        IslandWorld.Use(new IslandWorld());
        var all = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
        var sites = WorldSites.Make(world, all);
        foreach (var placed in all.Where(p => sites.cityKeys.Contains(p.key)))
        {
            var shape = IslandMaker.Fitted(placed.recipe, out _);
            if (IslandMaker.Settle(shape, sites.GrantOf(placed), sites.OrderOf(placed)).city is { } plan) yield return new FolkOverADay(plan, shape, world, placed.key);
        }
    }
}
