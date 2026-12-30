using UnityEngine;

// The brooks of an island (#1819, -gravel-streams), the half the core holds: all they are drawn by (BrookMade) made on a worker, their plants put with the leaves of their kinds, their water told to the ear; raising and drawing them is BrookStep.cs.
public sealed partial class BrookRaisingStep : RaisingStep
{
    public const long HeardApart = 1L << 61;
    public const float GlintLess = 0.7f;

    public sealed partial class Made
    {
        public BrookLand land;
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
        string biome = island.plan.planted?.biome ?? "";
        g.brooks = new BrookMade(ground.land, ground.Look(MadeLook.Cliff), ground.Look(MadeLook.Low), BrookGrowth.CladOf(biome));
        var sheet = CutLeaves.On ? IslandLeaves.Of(biome) ?? IslandLeaves.Of("downs") : null;
        IslandPlantStand.Prepare(g.brooks.grown, sheet);
        g.stood = new[] { IslandPlantStand.Lay(g.brooks.grown, island.Centre, sheet) };
        RiverHeard.Tell(GorgeRaisingStep.KeyOf(island) ^ HeardApart, BrookHeard.Of(ground.land), new Vector3(island.plan.centre.x, 0f, island.plan.centre.y));
    }
}
