using System.Collections.Generic;
using UnityEngine;

// The flax's stands on an island (GLOSSARY: flax), the half the core holds: where they stand, found from the island's plan as it is made, and what stands there; raising the stands is FlaxStep.cs.
public sealed partial class FlaxStep : RaisingStep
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
}
