using System;
using System.Collections.Generic;
using UnityEngine;

// What is said to grow on an island that had its life before its city (#1807), with its streams' beds left bare (#1819): where the water runs inland, and on the gravel close beside it that every flood turns over, nothing takes root. The banks keep what the land gives them.
public sealed class LivingByStreams : ILivingGround
{
    readonly ILivingGround land;
    readonly Func<Vector2, bool> bed;

    public LivingByStreams(ILivingGround land, Func<Vector2, bool> bed) => (this.land, this.bed) = (land, bed);

    public List<LivingStood> Stood => land.Stood;

    public bool Washed => land.Washed;

    public LivingHere At(Vector2 p)
    {
        var here = land.At(p);
        if (bed(p)) (here.any, here.grows, here.left) = (true, Grows.Bed, 1f);
        return here;
    }
}
