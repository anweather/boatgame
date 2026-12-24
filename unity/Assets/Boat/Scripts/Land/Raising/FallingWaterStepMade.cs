using UnityEngine;

// Falling water in strands (#1707), the half the core holds: an island handed in with a fall (FallingHanded, the Evening Door's) has its strands, mist and pool followed over its broken rock as it stands, off the main thread; raising and drawing them is FallingWaterStep.cs.
public sealed partial class FallingWaterStep : RaisingStep
{
    public sealed partial class Made
    {
        public FallingWater water;
        public FallPlace place;
    }

    public const float DrawnWithin = 4000f, MistWithin = 1500f;

    public static bool Hidden = CommandLine.Has("-no-falls");

    public override int MakeOrder => 26;
    public override int RaiseOrder => 56;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        var place = FallingHanded.Of(island.plan);
        if (place == null) return;
        var g = island.Of<Made>();
        g.place = place;
        g.water = FallingWater.Of(place, Top(island));
    }

    public static FallingWater.RockTop Top(RaisedIsland island)
    {
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        return rock != null ? rock.TopAt : (x, z, _) => WaterfallStep.Drawn(island, new Vector2(x, z) + island.plan.centre);
    }
}
