// A save made before the home island was grown (C160): a place the save holds of a body in the world, under the ground it loads on where that ground rose above the ground it was made on, lifted to Clear above it; a place on the kept ground, or where the ground did not rise, is left where it was.
using UnityEngine;

public sealed class HomeLift
{
    public const float Rose = 0.05f, Clear = 0.5f, Under = 0.6f, Buried = 0.1f;

    readonly IslandPlan made, now;
    readonly GrownHome grown;

    public HomeLift(IslandPlan made, IslandPlan now)
    {
        this.made = made;
        this.now = now;
        grown = now.Grown;
    }

    public static HomeLift For(int worldSeed, bool madeGrown, IslandWorld world)
    {
        if (madeGrown) return null;
        return new HomeLift(IslandPlan.MakeKeptHome(worldSeed), world.Home(worldSeed));
    }

    public static Vector3? OutOf(Vector3 at, float ground, float under = Under) => at.y < ground - under ? new Vector3(at.x, ground + Clear, at.z) : null;

    public const float CaveHigh = 60f;

    public static bool InACave(bool withinOnesPlan, bool roofUnderTheGround, bool floorAtAll) => withinOnesPlan || roofUnderTheGround && floorAtAll;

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
