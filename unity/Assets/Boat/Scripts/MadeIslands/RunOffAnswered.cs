using System.Collections.Generic;
using UnityEngine;

// What the rain's run-off asks of an island (#1748, LandPlan/IRunOffSource), answered for every island: the gullies of its ground as planned, the beds of a made island's own rivers, and where its ground is drawn as sand.
public static class RunOffAnswered
{
    public static RunOffGround For(IslandPlan plan)
    {
        var rivers = HomesLand.Under(plan.made) is { } ground ? ground.shape.rivers.ConvertAll(r => r.plan) : null;
        return Gullies.Of(plan.half, p => plan.Height(plan.centre + p), rivers, p => Sand(plan, p));
    }

    static float Sand(IslandPlan plan, Vector2 local)
    {
        if (plan.made == null) return LandLook.SandOn(plan, local, plan.Height(plan.centre + local), 1f);
        plan.made.UnderAt(local, out float sand);
        return Mathf.Clamp01(0.5f + sand);
    }
}
