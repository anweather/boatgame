// All that a river's land is drawn and stood on by, made from it alone on the workers (#1756): what lies in it, sorted into squares, its water's squares, and what grows at it. A square's own shapes are made only when somebody is near enough to see them (RiverNear); Whole makes them all, for the bench and the tests.
using System.Collections.Generic;
using UnityEngine;

public sealed class RiverMade
{
    public const int Finenesses = 3;

    public sealed class All
    {
        public List<RiverWater.Piece> water;
        public readonly List<RiverPieces.Piece>[] laid = new List<RiverPieces.Piece>[Finenesses];
        public List<PlantedPiece> grown;
    }

    public readonly RiverLand land;
    public readonly RiverWater water;
    public readonly RiverThings things;
    public readonly List<RiverPieces.Lot> lots;
    public readonly List<RiverFall> falls;

    public RiverMade(RiverLand land, Color rock)
    {
        this.land = land;
        things = new RiverThings(land, rock);
        water = new RiverWater(land, things.stones);
        lots = RiverPieces.Sorted(things);
        falls = new List<RiverFall>(land.EveryFall);
    }

    public List<PlantedPiece> Grown() => RiverGrowth.Grow(land, things);

    public All Whole()
    {
        var all = new All();
        var growing = LowWork.Run(Grown);
        for (int level = 0; level < Finenesses; level++)
        {
            var pieces = new RiverPieces.Piece[lots.Count];
            LowWork.For(0, pieces.Length, k => pieces[k] = RiverPieces.Made(things, lots[k], level));
            all.laid[level] = new List<RiverPieces.Piece>(pieces);
            all.laid[level].RemoveAll(p => p.tris.Count == 0);
        }
        all.water = RiverWater.Whole(land, things.stones);
        all.grown = growing.Result;
        return all;
    }
}
