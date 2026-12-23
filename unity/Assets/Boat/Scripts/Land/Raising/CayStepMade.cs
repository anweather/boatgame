using System.Collections.Generic;
using UnityEngine;

// The made starting cay's things as a raised island's step (CayPlan, -cay-made), the half the core holds: the wreck, her rag, the camp somebody left, the shores and what the sea strewed, each made off the main thread on the ground as drawn, with the boxes a body meets and the terns by their nests; drawing them, the rag's swing, the crab and the birds is CayStep.cs.
public sealed partial class CayStep : RaisingStep
{
    public sealed partial class Made
    {
        public KitMesh wreck, rag, camp, shore, strewn, crab, tern;
        public Vector3 crabAt, ragAt, ragAlong;
        public CayTerns.Bird[] terns;
        public readonly List<CaySolid> solids = new();
        public int triangles;
    }

    public override int MakeOrder => 60;
    public override int RaiseOrder => 57;

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        if (plan.cay == null) return;
        var g = island.Of<Made>();
        float High(Vector2 local) => BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, local);
        int seed = island.worldSeed;
        KitMesh Meshed(CayLaid c)
        {
            g.solids.AddRange(c.solids);
            var m = KitMesh.Of(c.recipe);
            g.triangles += m.Triangles;
            return m;
        }
        var hull = CayWreck.Hull(plan.cay, High, seed);
        g.wreck = Meshed(hull);
        g.rag = Meshed(CayWreck.Rag(plan.cay, High, seed));
        g.camp = Meshed(CayCamp.Lay(plan.cay, island.Of<PalmsStep.Made>().palms[CayPlan.Trees.Length - 1], High, seed));
        g.shore = Meshed(CayShore.Lay(plan.cay, High, seed));
        g.strewn = Meshed(CayShore.Strewn(plan.cay, High, seed));
        var stands = CayWreck.Where(hull);
        var (a, b) = CayWreck.YardEnds();
        g.ragAt = stands.In((a + b) * 0.5f);
        g.ragAlong = (stands.In(b) - stands.In(a)).normalized;
        g.crabAt = CayShore.CrabAt(hull);
        g.crab = Meshed(CayShore.Crab(plan.cay, High, seed, Vector3.zero, Quaternion.identity));
        g.tern = KitMesh.Of(CayTerns.Sitting().recipe);
        g.terns = CayTerns.Of(plan.cay, High, seed).ToArray();
        g.triangles += g.tern.Triangles * g.terns.Length;
    }
}
