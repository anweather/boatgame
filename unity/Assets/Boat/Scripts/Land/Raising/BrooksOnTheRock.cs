// An island's brooks laid anew where its rock is cut (brief 694), as its ground is made and once its rock is known: which squares beside them are the rock's (BrookSquares), their water led down onto it (BrookOverRock), and the ground's fine skin asked of the brooks as they lie now. The island's plan keeps the brooks it had, so that an island raised again is the same.
using System.Collections.Generic;
using UnityEngine;

public static class BrooksOnTheRock
{
    public static (FineGround.Truth truth, HashSet<int> rocks, System.Func<Vector2, float, float> sill) Laid(RaisedIsland island)
    {
        var plan = island.plan;
        if (plan.made is not BrookGround { land: { brooks: { Count: > 0 } } } ground || island.Of<BrokenCliffsStep.Made>().rock is not { } rock) return (plan.DrawnFine, null, null);
        var squares = new BrookSquares(ground, rock, island.n, island.step, plan.half);
        if (squares.rocks.Count == 0) return (plan.DrawnFine, null, null);
        var laid = BrookOverRock.Settled(ground.land, squares.Rocks, p => rock.TopAt(p.x, p.y));
        island.Of<BrookRaisingStep.Made>().land = laid;
        var now = ground.With(laid);
        float Truth(Vector2 xz, out float coral, out float rocky) => laid.Beside(xz - plan.centre, out _) ? now.Shape(xz - plan.centre, out coral, out rocky, out _) : plan.DrawnFine(xz, out coral, out rocky);
        (rock as IGivesBack)?.CutBed(laid.Notched);
        return (Truth, squares.rocks, (local, drawn) => Mathf.Min(laid.Notched(local, drawn), squares.Rocks(local) ? rock.TopAt(local.x, local.y) : drawn));
    }
}
