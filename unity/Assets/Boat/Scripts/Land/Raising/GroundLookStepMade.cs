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

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        var g = island.Of<Made>();
        g.villageMap = plan.VillageGround;
        g.pathNear = PathNear.Of(plan.WornPaths(), plan.centre);
        g.worked = true;
    }
}
