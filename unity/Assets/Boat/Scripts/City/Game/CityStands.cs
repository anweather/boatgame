// What of a great city a body meets on its island's rock (brief 719), for the rock's second look (StandsOnRock): its walls, steps, bridges, paving and houses laid in the order the city itself lays them (City/Scene/CitySums), without what is only seen. Only what stands by a place asked for is made.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class CityStands
{
    public static List<WalkedColumns.Solid> Of(IslandPlan island, CityPlan plan, IslandShape shape, Func<Vector2, float, bool> wanted)
    {
        var all = new List<WalkedColumns.Solid>();
        if (plan.ships != null) return all;
        const float sea = 0f;
        float Ground(Vector2 p) => Mathf.Max(island.Height(island.centre + p), shape.banks.Masonry(p));
        var blocks = new CityBlocks();
        var underfoot = new CityUnderfoot(Ground);
        var paving = new CityPaving(plan);
        foreach (var p in plan.plots) blocks.Add(p, Ground, sea, plan.slip);
        blocks.Market(plan, Ground);
        blocks.Walkways(plan, Ground, sea, underfoot);
        CityDecks.Lay(plan, blocks, underfoot, Ground, sea);
        CityGround.QuaysUnderfoot(plan, underfoot, Ground);
        paving.DoorPaths(plan, blocks.Doors(undressed: true), Ground);
        paving.DoorPaths(plan, blocks, Ground);
        PavedStreets paved = null;
        if (PavedStreets.PavingOf(plan) != null)
        {
            paved = new PavedStreets(plan, Ground, blocks.StopPaving(), paving.paths);
            underfoot.Paved(paved);
            foreach (var cut in paved.cuts) all.Add(Meshed("paving", cut.corners.Select(c => c.at).ToList(), cut.triangles));
        }
        StreetBridges.Lay(plan, blocks, underfoot, Ground, paved);
        EarthworksLaid.Lay(plan, blocks, shape.beds.runs, Ground);
        var steps = StreetSteps.Lay(plan, blocks, underfoot.At);
        SquareFlights.Lay(plan, blocks, underfoot);
        SquareEdges.Lay(plan, blocks, shape.beds.runs, Ground);
        steps.Ramps(plan, Ground);
        CityStairs.Lay(plan, blocks, Ground);
        blocks.DressPieces();
        foreach (var (middle, size, turn) in steps.ramps) Box(all, "street steps", middle, size, turn);
        foreach (var (k, boxes) in blocks.held)
        {
            var laid = blocks.kits[k];
            if (!wanted(new Vector2(laid.corner.x, laid.corner.z), Reach)) continue;
            var s = new WalkedColumns.Solid(laid.recipe.type);
            foreach (var (centre, size, turn) in boxes) s.Box(laid.corner + laid.turn * centre, size, laid.turn * turn);
            all.Add(s);
        }
        foreach (var b in blocks.blocks)
            if (!b.open && wanted(new Vector2(b.centre.x, b.centre.z), 0.5f * new Vector2(b.size.x, b.size.z).magnitude)) Box(all, "house", b.centre, b.size, Quaternion.Euler(0f, b.yaw, 0f));
        foreach (var k in blocks.kits)
        {
            if (!k.WalkedInto || !wanted(new Vector2(k.corner.x, k.corner.z), Reach)) continue;
            KitMesh open = KitMesh.Made(), closed = CityBlocks.Closed();
            k.Solid(open, closed);
            foreach (var skin in open.skins.Concat(closed.skins)) all.Add(Meshed(k.recipe.type, skin.vertices, skin.triangles));
        }
        return all;
    }

    const float Reach = 24f;

    static void Box(List<WalkedColumns.Solid> all, string name, Vector3 middle, Vector3 size, Quaternion turn)
    {
        var s = new WalkedColumns.Solid(name);
        s.Box(middle, size, turn);
        all.Add(s);
    }

    static WalkedColumns.Solid Meshed(string name, IReadOnlyList<Vector3> at, IReadOnlyList<int> tris)
    {
        var s = new WalkedColumns.Solid(name, tris.Count);
        s.Mesh(at, tris);
        return s;
    }
}
