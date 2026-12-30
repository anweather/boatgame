// All that a river's land is drawn and stood on by, made from it alone on a worker (#1756): its water's sheet, what lies in it at three finenesses, and what grows at it.
using System.Collections.Generic;
using UnityEngine;

public sealed class RiverMade
{
    public const int Finenesses = 3;

    public readonly RiverLand land;
    public readonly RiverWater water;
    public readonly RiverThings things;
    public readonly List<RiverPieces.Piece>[] laid = new List<RiverPieces.Piece>[Finenesses];
    public readonly List<PlantedPiece> grown;

    public RiverMade(RiverLand land, Color rock)
    {
        this.land = land;
        things = new RiverThings(land, rock);
        var pouring = LowWork.Run(() => new RiverWater(land, things.stones));
        var growing = LowWork.Run(() => RiverGrowth.Grow(land, things));
        LowWork.For(0, Finenesses, k => laid[k] = RiverPieces.Made(things, k));
        (grown, water) = (growing.Result, pouring.Result);
    }
}
