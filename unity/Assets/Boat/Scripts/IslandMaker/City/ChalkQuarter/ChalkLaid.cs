using System;
using System.Collections.Generic;
using UnityEngine;
using static ChalkOutdoors;

// How a thing is laid between the chalk quarter's buildings: a recipe at its corner on the quarter's ground, in the state the ship on her slip is in.
public sealed class ChalkLaid
{
    public readonly List<(KitRecipe recipe, Vector3 corner, float turn)> all = new();
    public readonly ChalkQuarterPlan plan;
    public readonly Func<float, float, float> ground;
    public readonly int state;

    public ChalkLaid(ChalkQuarterPlan plan, Func<float, float, float> ground, int state)
    {
        this.plan = plan;
        this.ground = ground;
        this.state = state;
    }

    public Vector3 On(Vector2 p, float up = 0f) => new(p.x, ground(p.x, p.y) + up, p.y);

    public void Piece(string name, Vector3 corner, float turn, Action<KitRecipe> draw)
    {
        var r = new KitRecipe("chalk", name, BuildingRole.Street, true, 1f, 1f, 77);
        r.Begin(KitPart.Plank, Oak);
        draw(r);
        all.Add((r, corner, turn));
    }

    public void Stand(KitRecipe piece, Vector2 at, float turn, float? level = null)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        float y = level ?? ground(at.x, at.y);
        all.Add((piece, new Vector3(at.x, y, at.y) - by * new Vector3(piece.frontage * 0.5f, 0f, piece.depth * 0.5f), turn));
    }

    public bool Free(Vector2 p, float by, ChalkWay but = null, bool buildings = true)
    {
        foreach (var w in plan.ways) if (w != but && w.Nearest(p, out _) < w.half + by) return false;
        foreach (var s in plan.squares) if (s.Off(p) < by) return false;
        if (buildings) foreach (var b in plan.buildings) if (ChalkQuarterPlan.Outside(b.building, p) < by) return false;
        return true;
    }
}
