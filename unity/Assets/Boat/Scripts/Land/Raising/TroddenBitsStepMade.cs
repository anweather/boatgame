using System.Collections.Generic;
using UnityEngine;

// What lies loose on a village's trodden ground (-trodden-ground), made off the main thread, the half the core holds: the bits by what is done there (TroddenBits), stood on the ground's fine skin where it holds and laid in square tiles (TroddenShapes); raising them and showing the near ones is TroddenBitsStep.cs.
public sealed partial class TroddenBitsStep : RaisingStep
{
    public sealed partial class Made
    {
        public List<TroddenTile> tiles;
    }

    public override int MakeOrder => 75;
    public override int RaiseOrder => 35;

    public override void Make(RaisedIsland island)
    {
        if (!TroddenLook.Shown) return;
        var plan = island.plan;
        var fine = island.fine;
        float GroundAt(Vector2 local) => fine != null && fine.HeightAt(local, out float h) ? h : IslandRocks.GroundAt(island.heights, island.n, island.step, plan.half, local);
        var bits = plan.VillageGround?.loose?.Invoke(GroundAt);
        island.Of<Made>().tiles = bits == null ? null : TroddenShapes.Tiles(bits, GroundAt);
    }
}
