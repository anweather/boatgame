using UnityEngine;

// A river made to be followed (#1756, -river-to-follow), the half the core holds: all it is drawn by (RiverMade) made on a worker, its plants put with the leaves of their kinds, its water told to the ear; raising, drawing and standing in it is RiverStep.cs.
public sealed partial class RiverRaisingStep : RaisingStep
{
    public sealed partial class Made
    {
        public RiverLand land;
        public RiverMade river;
        public RiverLife life;
        public IslandPlantStand.Laid[] stood;
    }

    public override int MakeOrder => 28;
    public override int RaiseOrder => 58;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        if (((island.plan.made as BrookGround)?.before ?? island.plan.made) is not RiverGround ground) return;
        var g = island.Of<Made>();
        g.land = ground.land;
        g.river = new RiverMade(ground.land, ground.Look(MadeLook.Cliff));
        g.life = g.river.things.life;
        g.stood = new[] { Stood(false, "downs"), Stood(true, "pines") };
        RiverHeard.Tell(GorgeRaisingStep.KeyOf(island), new RiverHeard(ground.land, g.river.things.life), new Vector3(island.plan.centre.x, 0f, island.plan.centre.y));

        IslandPlantStand.Laid Stood(bool birches, string biome)
        {
            var pieces = g.river.grown.FindAll(p => p.kind == IslandPlant.Birch == birches);
            var sheet = CutLeaves.On ? IslandLeaves.Of(biome) : null;
            IslandPlantStand.Prepare(pieces, sheet);
            return IslandPlantStand.Lay(pieces, island.Centre, sheet);
        }
    }
}
