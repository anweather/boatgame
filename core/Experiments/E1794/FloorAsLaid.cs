// The floor of a great city as its scene lays it (#1794): the ground with the paving, the boards, the bridges, the steps and the quay over it, and where a foot stands on it. Asked by whoever walks it: FolkOverADay for its people, WayRead for a player.
using System;
using System.Linq;
using UnityEngine;

public sealed class FloorAsLaid
{
    public readonly CityPlan plan;
    public readonly CityUnderfoot underfoot;
    public readonly CityBlocks blocks = new();
    public readonly SquaresLaid squares;
    readonly Func<Vector2, float> ground;
    readonly HeightsKept bare;

    public FloorAsLaid(CityPlan plan, IslandShape shape)
    {
        this.plan = plan;
        ground = p => Mathf.Max(shape.Height(p), shape.banks.Masonry(p));
        underfoot = new CityUnderfoot(ground);
        bare = new HeightsKept(ground);
        if (plan.ships != null) new ShipsLaid(LandFirst.By.Ships(plan), false).As(blocks, underfoot);
        else squares = Floors();
    }

    SquaresLaid Floors()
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
        var paved = PavedStreets.PavingOf(plan) == null ? null : new PavedStreets(plan, ground, blocks.StopPaving(), paving.paths);
        if (paved != null) underfoot.Paved(paved);
        StreetBridges.Lay(plan, blocks, underfoot, ground, paved);
        var steps = StreetSteps.Lay(plan, blocks, underfoot.At);
        SquareFlights.Lay(plan, blocks, underfoot);
        CityBoardwalks.Lay(plan, blocks, underfoot, ground, sea);
        var laid = SquaresLaid.Lay(plan, blocks, p => CityDecks.Stands(plan, underfoot, p));
        steps.Underfoot(underfoot);
        return laid;
    }

    bool OnThePier(Vector2 p)
    {
        if (plan.ships != null) return false;
        var (from, to) = CityPaving.QuayLine(plan);
        Vector2 way = (to - from).normalized, off = p - from;
        return Vector2.Dot(off, way) is var along && along >= 0f && along <= (to - from).magnitude + 0.05f && Mathf.Abs(off.x * way.y - off.y * way.x) < CityPaving.QuayWide * 0.5f;
    }

    public float FootAt(Vector2 p)
    {
        float foot = underfoot.Feet(p, bare.At(p), 0f);
        return OnThePier(p) ? Mathf.Max(foot, CityPaving.QuayDeck(0f)) : foot;
    }

    public float WalkedAt(Vector2 p)
    {
        float foot = underfoot.Feet(p, ground(p), 0f);
        return OnThePier(p) ? Mathf.Max(foot, CityPaving.QuayDeck(0f)) : foot;
    }
}
