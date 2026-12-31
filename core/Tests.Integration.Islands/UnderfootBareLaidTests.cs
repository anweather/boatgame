// The first island and home made with what lies near the eye on (#1709): from the places the frame rates are taken at, the sea's bed and the low sand by the water stand outside the near cells (UnderfootBare), so most of the ground near the eye on a beach is drawn by the lighter material.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "turns the ground underfoot on, which every island's making reads")]
public class UnderfootBareLaidTests
{
    static (float all, float near) Within(Vector3 eye, Vector3[] at, int[] tris, UnderfootCells cells)
    {
        cells.Look(eye, true);
        var nears = cells.Runs.Where(r => r.near).ToArray();
        float all = 0f, near = 0f;
        for (int t = 0; t < tris.Length; t += 3)
        {
            Vector3 a = at[tris[t]], b = at[tris[t + 1]], c = at[tris[t + 2]];
            float away = ((a + b + c) / 3f - eye).magnitude;
            if (away > UnderfootNear.FloorTo) continue;
            float wide = Vector3.Cross(b - a, c - a).magnitude * 0.5f / (away * away * away);
            all += wide;
            if (nears.Any(r => t >= r.first && t < r.first + r.count)) near += wide;
        }
        return (all, near);
    }

    static float NearShare(IslandPlan plan, Vector3 eye)
    {
        bool was = UnderfootLook.On;
        UnderfootLook.On = true;
        try
        {
            var island = new RaisedIsland(plan, 1);
            foreach (var step in RaisingStep.ByMake)
                if (step is GroundStep or GroundLookStep) step.Make(island);
            var g = island.Of<GroundStep.Made>();
            var tris = (int[])g.tris.Clone();
            var at = eye - new Vector3(plan.centre.x, 0f, plan.centre.y);
            var cells = UnderfootCells.Sort(island.verts, tris, UnderfootBare.Of(plan, GroundLookStep.Worked(plan, island.Of<GroundLookStep.Made>()).Any).Among(island.verts, island.normals, island.colors));
            var (all, near) = Within(at, island.verts, tris, cells);
            foreach (var square in g.skinSquares ?? System.Array.Empty<FineSquare>())
            {
                var (more, moreNear) = Within(at, CornerPiece.Taken(g.skin.verts, square.corners), square.tris, square.cells);
                (all, near) = (all + more, near + moreNear);
            }
            TestContext.Out.WriteLine($"{plan.kind} from {eye}: {near / all:P1} of the ground within {UnderfootNear.FloorTo} m by the near material");
            return near / all;
        }
        finally
        {
            UnderfootLook.On = was;
        }
    }

    [Test]
    public void TheBedAndTheLowSandByTheFirstIslandAreDrawnLight()
    {
        PlanFacesFilled.Fill();
        var cay = new IslandWorld(new IslandOptions(cayMade: true)).Wreck(1);
        var from = cay.dockFrom - new Vector2(cay.villageWay.y, -cay.villageWay.x) * 6f;
        Assert.Less(NearShare(cay, new Vector3(from.x, 1.2f, from.y)), 0.2f);
    }

    [Test]
    public void TheLowSandAtHomeIsDrawnLight([Values] bool withItsVillage)
    {
        PlanFacesFilled.Fill();
        var (works, ground, areas, fine, reach, stands, roofs, made) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn, IslandPlan.VillageRoofsOf, HomeVillageLaid.Made);
        try
        {
            HomeVillageLaid.Made = withItsVillage;
            HomeVillageLaid.Fill();
            if (!withItsVillage) (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf) = (null, null, null);
            var home = new IslandWorld(new IslandOptions(homePlanted: true)).Home(1);
            float most = withItsVillage ? 0.45f : 0.2f;
            Assert.Less(NearShare(home, new Vector3(156.6f, 2.6f, 300.2f)), most, "looking down on the beach");
            Assert.Less(NearShare(home, new Vector3(155.8f, 3f, 290.3f)), most, "walking along it");
        }
        finally
        {
            (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn, IslandPlan.VillageRoofsOf, HomeVillageLaid.Made) = (works, ground, areas, fine, reach, stands, roofs, made);
        }
    }
}
