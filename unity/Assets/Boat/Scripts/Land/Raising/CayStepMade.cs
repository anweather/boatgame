using System.Collections.Generic;
using UnityEngine;

// The made starting cay's things as a raised island's step (CayPlan, -cay-made), the half the core holds: the wreck, her rag, the camp somebody left, the shores and what the sea strewed, each made off the main thread on the ground as drawn, with the boxes a body meets and the terns by their nests; drawing them, the rag's swing, the crab and the birds is CayStep.cs.
public sealed partial class CayStep : RaisingStep
{
    public sealed partial class Made
    {
        public KitMesh wreck, rag, camp, shore, strewn, crab, tern, lampsStick;
        public Vector3 crabAt, ragAt, ragAlong;
        public CayTerns.Bird[] terns;
        public readonly List<CaySolid> solids = new();
        public List<LaidSeat> seats;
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
        var grownUp = island.Of<PalmsStep.Made>().palms[CayPlan.Trees.Length - 1];
        g.camp = Meshed(CayCamp.Lay(plan.cay, grownUp, High, seed));
        if (FirstLamp.On) g.lampsStick = Meshed(CayCamp.TheLampsStick(plan.cay, FirstLamp.PlaceOn(plan) - new Vector3(plan.centre.x, 0f, plan.centre.y), High, seed));
        var bare = new CayLaid(plan.cay, High, seed) { world = seed };
        g.seats = CaySeats.Of(CayCamp.LyingTrunk(bare, grownUp), bare.On(CayPlan.FireRing.side, CayPlan.FireRing.ahead), CayCamp.TrunkFrom, CayCamp.TrunkTo);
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
