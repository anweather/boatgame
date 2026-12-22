using UnityEngine;

public sealed partial class FlaxStep : RaisingStep
{
    public override void Raise(RaisedIsland island)
    {
        var flax = island.Of<Made>().flax;
        var leaf = island.owner.palmLeaf;
        if (leaf == null || flax == null) return;
        long key = Flax.Island(island.plan);
        for (int i = 0; i < flax.Count; i++) FlaxStand.Make(island.root.transform, key, i, flax[i], leaf);
    }
}
