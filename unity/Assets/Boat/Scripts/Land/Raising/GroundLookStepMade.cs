// An island's ground's look, the half the core holds: the village's ground map and the near map of the worn paths made from the plan off the main thread; the textures and shading are GroundLookStep.cs.
public sealed partial class GroundLookStep : RaisingStep
{
    public sealed partial class Made
    {
        public VillageGroundMap villageMap;
        public PathNear pathNear;
        public bool worked;
    }

    public override int MakeOrder => 70;
    public override int RaiseOrder => 30;

    public override void Make(RaisedIsland island) => Worked(island);

    public static WornGround Worked(RaisedIsland island)
    {
        var (plan, g) = (island.plan, island.Of<Made>());
        if (!g.worked) (g.villageMap, g.pathNear, g.worked) = (plan.VillageGround, PathNear.Of(PathStepsStep.Worn(island, plan.WornPaths()), plan.centre), true);
        return new WornGround(g.pathNear, g.villageMap);
    }
}
