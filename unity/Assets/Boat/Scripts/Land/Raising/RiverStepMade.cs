using System.Collections.Generic;

// A river made to be followed (#1756, -river-to-follow), the half the core holds: its water's sheet and what lies in it, made on a worker from the river's land alone (RiverGround); raising, drawing and standing in them is RiverRaisingStep.cs.
public sealed partial class RiverRaisingStep : RaisingStep
{
    public sealed partial class Made
    {
        public RiverLand land;
        public RiverWater water;
        public RiverThings things;
        public List<RiverThings.Piece>[] laid;
        public List<PlantedPiece> grown;
        public IslandPlantStand.Laid[] stood;
    }

    public override int MakeOrder => 28;
    public override int RaiseOrder => 58;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        if (island.plan.made is not RiverGround ground) return;
        var g = island.Of<Made>();
        g.land = ground.land;
        var water = LowWork.Run(() => new RiverWater(ground.land));
        g.things = new RiverThings(ground.land, ground.Look(MadeLook.Cliff));
        var growing = LowWork.Run(() => RiverGrowth.Grow(ground.land, g.things));
        g.laid = new List<RiverThings.Piece>[3];
        LowWork.For(0, g.laid.Length, k => g.laid[k] = g.things.Made(k));
        g.grown = growing.Result;
        g.stood = new[] { Stood(g.grown.FindAll(p => p.kind != IslandPlant.Birch), "downs"), Stood(g.grown.FindAll(p => p.kind == IslandPlant.Birch), "pines") };

        IslandPlantStand.Laid Stood(List<PlantedPiece> pieces, string biome)
        {
            var sheet = CutLeaves.On ? IslandLeaves.Of(biome) : null;
            IslandPlantStand.Prepare(pieces, sheet);
            return IslandPlantStand.Lay(pieces, island.Centre, sheet);
        }

        g.water = water.Result;
        foreach (var course in ground.land.courses)
            foreach (var fall in course.falls)
                GorgeHeard.Tell(GorgeRaisingStep.KeyOf(island) + 1 + fall.lip, new UnityEngine.Vector3(fall.at.x + island.plan.centre.x, fall.foot, fall.at.y + island.plan.centre.y));
    }
}
