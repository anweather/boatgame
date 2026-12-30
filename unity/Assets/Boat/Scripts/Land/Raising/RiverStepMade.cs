using System.Collections.Generic;
using UnityEngine;

// A river made to be followed (#1756, -river-to-follow), the half the core holds: the land it lies in, known with the island; all it is drawn by only once the island stands, on the workers (RiverNear), its plants (Grown) put with the leaves of their kinds, so that nobody waits for it; raising, drawing and standing in it is RiverStep.cs.
public sealed partial class RiverRaisingStep : RaisingStep
{
    public sealed partial class Made
    {
        public RiverLand land;
        public RiverNear river;
        public RiverLife life;
    }

    public sealed class Grown
    {
        public List<PlantedPiece> pieces;
        public IslandPlantStand.Laid[] stood;
    }

    public override int MakeOrder => 28;
    public override int RaiseOrder => 58;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        if (RiverGround.In(island.plan.made) is not { } ground) return;
        var g = island.Of<Made>();
        g.land = ground.land;
        bool carved = island.Of<BrokenCliffsStep.Made>()?.rock != null;
        foreach (var wall in ground.land.walls) wall.inTheCliffs = wall.crag && carved;
        g.river = new RiverNear(ground.land, ground.Look(MadeLook.Cliff));
    }

    public static Grown GrownAt(RiverMade river, Vector3 centre)
    {
        var grown = new Grown { pieces = river.Grown() };
        grown.stood = RiverStrange.Is(river.land.clad) ? new[] { Stood(grown.pieces, river.land.biome) } : new[] { Stood(grown.pieces.FindAll(p => p.kind != IslandPlant.Birch), "downs"), Stood(grown.pieces.FindAll(p => p.kind == IslandPlant.Birch), "pines") };
        return grown;

        IslandPlantStand.Laid Stood(List<PlantedPiece> pieces, string biome)
        {
            var sheet = CutLeaves.On ? IslandLeaves.Of(biome) : null;
            IslandPlantStand.Prepare(pieces, sheet);
            return IslandPlantStand.Lay(pieces, centre, sheet);
        }
    }
}
