using System;
using UnityEngine;

// The ground the stilt quarter's people step aside on (#149, TownWayGround): its boards and nothing else, for past their edge is the water.
public static class StiltWayGround
{
    public static WayGround Made(Func<float, float, float, float> stands = null)
    {
        var ground = TestGrounds.Use(StiltQuarter.Key);
        var plan = TestGroundVillages.Plan(StiltQuarter.Key);
        return TownWayGround.Of(plan, ground.Height, plan.ways, TownWayGround.Over((x, z) => plan.DeckAt(new Vector2(x, z)), stands), ground.Water);
    }
}
