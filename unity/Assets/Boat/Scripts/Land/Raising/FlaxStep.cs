using System.Collections.Generic;
using UnityEngine;

public sealed class FlaxStep : RaisingStep
{
    public sealed class Made
    {
        public List<Vector3> flax;
    }

    public override int MakeOrder => 30;
    public override int RaiseOrder => 80;

    public override void Make(RaisedIsland island)
    {
        var flax = Flax.Stands(island.plan);
        island.Of<Made>().flax = flax;
        foreach (var f in flax) island.standing.Add(new Vector2(f.x, f.z) - island.plan.centre);
    }

    public override void Raise(RaisedIsland island)
    {
        var flax = island.Of<Made>().flax;
        var leaf = island.owner.palmLeaf;
        if (leaf == null || flax == null) return;
        long key = Flax.Island(island.plan);
        for (int i = 0; i < flax.Count; i++) FlaxStand.Make(island.root.transform, key, i, flax[i], leaf);
    }
}
