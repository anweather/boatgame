// The old folk's platform on the home island drawn in the ground's fine skin (C149, the review's point 3): with the village's hooks filled as play fills them, the skin round the pad is its floor to the centimetre where the 3 m grid stood 0.8 m over it, it meets the grid's own surface at its outline, and its bare earth is the cut face by the pad's edge, not the slope beyond.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HomeFineGroundTests
{
    [Test]
    public void TheOldFolksPadIsDrawnFlatWithItsCutFaceBare()
    {
        var works = IslandPlan.VillageWorks;
        var ground = IslandPlan.VillageGroundOf;
        var fine = IslandPlan.FineAreasOf;
        var drawnFine = IslandPlan.VillageWorksDrawnFine;
        var reach = IslandPlan.VillageReachOf;
        try
        {
            HomeVillageLaid.Fill();
            var island = IslandPlan.MakeKeptHome(1);
            var plan = HomeVillageLaid.PlanOf(island);
            var areas = IslandPlan.FineAreasOf(island);
            Assert.That(areas, Is.Not.Null.And.Count.EqualTo(plan.pads.Count));
            int n = island.GridPoints(out float step);
            var heights = new float[n * n];
            var colors = new Color[n * n];
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                {
                    var at = island.centre + new Vector2(-island.half + i * step, -island.half + j * step);
                    if ((at - island.village).sqrMagnitude > 90f * 90f) continue;
                    heights[j * n + i] = island.Shape(at, out float coral, out float rock, out _);
                    colors[j * n + i] = new Color(coral, rock, 0f, 1f);
                }
            var skin = FineGround.Of(areas, heights, colors, n, step, island.half, island.centre, island.DrawnFine);
            var pad = plan.pads[0].pad;
            float off = 0f, earthFar = 0f, faceEarth = 0f, overWall = -9f;
            int behind = 0;
            for (int k = 0; k < skin.verts.Length; k++)
            {
                var v = skin.verts[k];
                var world = island.centre + new Vector2(v.x, v.z);
                float d = pad.Outside(world);
                if (d <= -0.25f) off = Mathf.Max(off, Mathf.Abs(v.y - pad.floor));
                if (d > 0.1f && d < GroundWorks.WallThick && plan.works.At(world.x, world.y, island.Height(world)).wall)
                {
                    behind++;
                    overWall = Mathf.Max(overWall, v.y - pad.floor);
                }
                if (d > 2f) earthFar = Mathf.Max(earthFar, skin.earth[k]);
                if (d > 0.1f && d < 0.6f && v.y > pad.floor + 0.4f) faceEarth = Mathf.Max(faceEarth, skin.earth[k]);
            }
            TestContext.Out?.WriteLine($"HOME FINE pad floor {pad.floor:F2}: the skin off it by {off:F3} m; bare earth on the cut face {faceEarth:F2}, beyond 2 m {earthFar:F2}; behind the wall {behind} points, at most {overWall:F2} m over the floor; {skin.cells.Count} cells, {skin.verts.Length} points");
            Assert.That(off, Is.LessThan(0.02f));
            Assert.That(faceEarth, Is.GreaterThan(0.5f));
            Assert.That(earthFar, Is.LessThan(0.3f));
            Assert.That(overWall, Is.LessThan(-0.05f), "behind the wall the skin is under the wall's top, no step in front of its stones");
        }
        finally
        {
            IslandPlan.VillageWorks = works;
            IslandPlan.VillageGroundOf = ground;
            IslandPlan.FineAreasOf = fine;
            IslandPlan.VillageWorksDrawnFine = drawnFine;
            IslandPlan.VillageReachOf = reach;
        }
    }
}
