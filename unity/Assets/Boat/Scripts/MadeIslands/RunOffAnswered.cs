using System.Collections.Generic;
using UnityEngine;

// What the rain's run-off asks of an island (#1748, LandPlan/IRunOffSource), answered for every island: the gullies of its ground as planned, and the beds of a made island's own rivers.
public static class RunOffAnswered
{
    public static RunOffGround For(IslandPlan plan)
    {
        var rivers = HomesLand.Under(plan.made) is { } ground ? ground.shape.rivers.ConvertAll(r => r.plan) : null;
        return Gullies.Of(plan.half, p => plan.Height(plan.centre + p), rivers);
    }
}
