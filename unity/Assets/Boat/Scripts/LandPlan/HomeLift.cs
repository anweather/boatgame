// A save made on the other home shape (C160): a place the save holds of a body in the world, under the ground it loads on where that ground rose above the ground it was made on, lifted to Clear above it; a place on the kept ground, or where the ground did not rise, is left where it was.
using UnityEngine;

public sealed class HomeLift
{
    public const float Rose = 0.05f, Clear = 0.5f;

    readonly IslandPlan made, now;
    readonly GrownHome grown;

    public HomeLift(IslandPlan made, IslandPlan now)
    {
        this.made = made;
        this.now = now;
        grown = now.Grown ?? made.Grown;
    }

    public static HomeLift For(int worldSeed, bool madeGrown, IslandWorld world)
    {
        if (madeGrown == world.Options.homeGrown) return null;
        var made = madeGrown ? IslandPlan.MakeGrownHome(worldSeed) : IslandPlan.MakeHome(worldSeed);
        return new HomeLift(made, world.Home(worldSeed));
    }

    public bool OnKeptGround(Vector2 xz) => grown != null && grown.KeptBy(xz) != null;

    public static float GroundOf(IslandPlan plan, Vector2 xz) => plan.Covers(xz) ? plan.Height(xz) : float.NegativeInfinity;

    public Vector3 Onto(Vector3 at)
    {
        var xz = new Vector2(at.x, at.z);
        if (OnKeptGround(xz)) return at;
        float ground = GroundOf(now, xz);
        if (at.y >= ground || ground <= GroundOf(made, xz) + Rose) return at;
        return new Vector3(at.x, ground + Clear, at.z);
    }
}
