using UnityEngine;

// The brooks of an island (#1819, -gravel-streams), the half the core holds: their land known with the island and their water told to the ear; all they are drawn by (BrookMade) and their plants made on a worker once the island stands, so that nobody waits for it; raising and drawing them is BrookStep.cs.
public sealed partial class BrookRaisingStep : RaisingStep
{
    public const long HeardApart = 1L << 61;
    public const float GlintLess = 0.7f;

    public sealed partial class Made
    {
        public BrookLand land;
        public RiverHeard heard;
        public System.Func<Laid> make;
    }

    public sealed class Laid
    {
        public BrookMade brooks;
        public IslandPlantStand.Laid[] stood;
    }

    public override int MakeOrder => 29;
    public override int RaiseOrder => 59;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        if (island.plan.made is not BrookGround ground || ground.land.brooks.Count == 0) return;
        var g = island.Of<Made>();
        g.land = ground.land;
        var (rock, turf, centre) = (ground.Look(MadeLook.Cliff), ground.Look(MadeLook.Low), island.Centre);
        g.make = () => LaidAt(ground.land, rock, turf, centre);
        g.heard = BrookHeard.Of(ground.land);
        RiverHeard.Tell(GorgeRaisingStep.KeyOf(island) ^ HeardApart, g.heard, new Vector3(island.plan.centre.x, 0f, island.plan.centre.y));
    }

    public override void TakeBack(RaisedIsland island) => RiverHeard.Forget(GorgeRaisingStep.KeyOf(island) ^ HeardApart, island.Of<Made>().heard);

    static Laid LaidAt(BrookLand land, Color rock, Color turf, Vector3 centre)
    {
        var brooks = new BrookMade(land, rock, turf);
        var sheet = CutLeaves.On ? IslandLeaves.Of(land.biome) ?? IslandLeaves.Of("downs") : null;
        IslandPlantStand.Prepare(brooks.grown, sheet);
        return new Laid { brooks = brooks, stood = new[] { IslandPlantStand.Lay(brooks.grown, centre, sheet) } };
    }
}
