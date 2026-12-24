using System.Collections.Generic;

// The water of an island of pools (brief 419, -pool-isles), the half the core holds: its faces made on a worker once the island's rock stands (BrokenCliffsStep), from the rock alone; raising, drawing and standing in it is PoolWaterStep.cs.
public sealed partial class PoolWaterStep : RaisingStep
{
    public sealed partial class Made
    {
        public IPooledRock rock;
        public List<PoolWaterPiece> waters;
    }

    public override int MakeOrder => 27;
    public override int RaiseOrder => 57;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        if (island.Of<BrokenCliffsStep.Made>().rock is not IPooledRock rock) return;
        var g = island.Of<Made>();
        g.rock = rock;
        g.waters = rock.Waters();
    }
}
