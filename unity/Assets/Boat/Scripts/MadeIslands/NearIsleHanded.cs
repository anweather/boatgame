using UnityEngine;

// The near isle handed to the islands' plan (#1571, D59), as the valley isle's file is (ValleyIsleDress.HandIn): its shape with the near village's ground kept exact in it, as an IMadeGround on the plan's own grid, the same for every seed. Nothing calls HandIn as the game loads until its village can be drawn; its place is kept clear without it.
public static class NearIsleHanded
{
    public static MadeGround Ground()
    {
        var plan = new IslandPlan { half = IslandPlan.NearIsleHalf };
        plan.GridPoints(out float step);
        return new MadeGround(NearIsle.Isle.shape, IslandPlan.NearIsleHalf, step);
    }

    public static MadeGround HandIn(IslandWorld world)
    {
        var ground = Ground();
        world.NearIsleGround = ground;
        return ground;
    }
}
