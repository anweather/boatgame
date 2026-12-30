// A worn gorge's water and bridge (#203, -worn-gorges), the half the core holds: made on a worker once the island's rock stands (BrokenCliffsStep), from the rock alone; raising, drawing, hanging and standing on them is GorgeRaisingStep.cs.
public sealed partial class GorgeRaisingStep : RaisingStep
{
    public sealed partial class Made
    {
        public GorgeRock rock;
        public GorgeWater water;
        public GorgeThings things;
    }

    public override int MakeOrder => 26;
    public override int RaiseOrder => 56;
    public override int DrawRound => 1;

    public static long KeyOf(RaisedIsland island) => ((long)UnityEngine.Mathf.RoundToInt(island.plan.centre.x) << 32) ^ (uint)UnityEngine.Mathf.RoundToInt(island.plan.centre.y);

    public override void Make(RaisedIsland island)
    {
        if (JoinedRock.GorgeIn(island.Of<BrokenCliffsStep.Made>().rock) is not { } rock) return;
        var g = island.Of<Made>();
        g.rock = rock;
        g.water = new GorgeWater(rock);
        g.things = new GorgeThings(rock);
        GorgeHeard.Tell(KeyOf(island), g.water.foot + new UnityEngine.Vector3(island.plan.centre.x, 0f, island.plan.centre.y));
    }

    public override void TakeBack(RaisedIsland island)
    {
        if (island.Of<Made>().water != null) GorgeHeard.Forget(KeyOf(island));
    }
}
