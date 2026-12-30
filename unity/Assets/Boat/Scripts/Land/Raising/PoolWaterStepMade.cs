using System.Collections.Generic;

// The water of an island of pools (brief 419, -pool-isles), the half the core holds: its faces and its steam made on a worker once the island's rock stands (BrokenCliffsStep), from the rock alone; raising, drawing and standing in it is PoolWaterStep.cs.
public sealed partial class PoolWaterStep : RaisingStep
{
    public sealed partial class Made
    {
        public IPooledRock rock;
        public List<PoolWaterPiece> waters;
        public FallsShape.Piece steam;
        public int roars;
    }

    public override int MakeOrder => 27;
    public override int RaiseOrder => 57;
    public override int DrawRound => 1;

    static long KeyOf(RaisedIsland island, int which) => GorgeRaisingStep.KeyOf(island) + (which + 1L << 20);

    public override void Make(RaisedIsland island)
    {
        if (island.Of<BrokenCliffsStep.Made>().rock is not IPooledRock rock) return;
        var g = island.Of<Made>();
        g.rock = rock;
        g.waters = rock.Waters();
        g.steam = rock.Steam();
        foreach (var at in rock.Roars()) GorgeHeard.Tell(KeyOf(island, g.roars++), at + new UnityEngine.Vector3(island.plan.centre.x, 0f, island.plan.centre.y));
    }

    public override void TakeBack(RaisedIsland island)
    {
        for (int k = 0; k < island.Of<Made>().roars; k++) GorgeHeard.Forget(KeyOf(island, k));
    }
}
