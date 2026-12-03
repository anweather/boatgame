using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A palm's weight on the ground (B92, PalmPlan): its trunk darker toward its foot, its fronds' undersides
// darker than their tops, a dark patch round its foot and shade under its crown, laid in the island's
// shade map where each palm stands and nowhere else.
public class PalmPlanTests
{
    [Test]
    public void TheTrunkDarkensTowardItsFoot()
    {
        Assert.AreEqual(PalmPlan.FootDark, PalmPlan.TrunkShade(0f), 1e-5f);
        Assert.AreEqual(1f, PalmPlan.TrunkShade(PalmPlan.FootRise), 1e-5f);
        Assert.AreEqual(1f, PalmPlan.TrunkShade(5f), 1e-5f);
        float last = 0f;
        for (float up = 0f; up <= PalmPlan.FootRise; up += 0.1f)
        {
            float shade = PalmPlan.TrunkShade(up);
            Assert.GreaterOrEqual(shade, last, $"lighter going up, at {up:F1} m");
            last = shade;
            TestContext.Out?.WriteLine($"trunk at {up:F1} m: {shade:F2}");
        }
        Assert.Less(PalmPlan.Underside, 0.8f, "a frond's underside darker than its top");
        Assert.Less(PalmPlan.TopU, 0.5f);
        Assert.Greater(PalmPlan.UndersideU, 0.5f);
    }

    [Test]
    public void TheCrownStandsWhereTheTrunkLeans()
    {
        for (int shape = 0; shape < PalmPlan.Shapes; shape++)
        {
            var palm = PalmPlan.Stands(1, shape, new Vector2(10f, -4f), 90f, 1.1f);
            int seed = PalmPlan.Seed(1, shape);
            float lean = PalmPlan.Lean(seed, PalmPlan.Height(shape)) * 1.1f;
            Assert.AreEqual(lean, (palm.crown - palm.foot).magnitude, 1e-3f, $"shape {shape}: the crown is as far from the foot as the trunk leans");
            var way = PalmPlan.LeanWay(seed);
            var turned = new Vector2(way.z, -way.x);
            Assert.AreEqual(1f, Vector2.Dot(turned, (palm.crown - palm.foot).normalized), 1e-3f, $"shape {shape}: turned a quarter with the palm");
        }
    }

    [Test]
    public void TheShadeIsDeepestAtTheFootAndUnderTheCrown()
    {
        var palm = PalmPlan.Stands(1, 2, Vector2.zero, 0f, 1f);
        var atFoot = PalmPlan.GroundShade(palm, palm.foot);
        var atCrown = PalmPlan.GroundShade(palm, palm.crown);
        Assert.AreEqual(PalmPlan.FootDeep, atFoot.x, 1e-5f);
        Assert.AreEqual(PalmPlan.CrownDeep, atCrown.y, 1e-5f);
        Assert.AreEqual(0f, PalmPlan.GroundShade(palm, palm.foot + Vector2.right * (palm.footReach + palm.crownReach + 10f)).magnitude, 1e-6f);
        float last = 1f;
        for (float r = 0f; r <= palm.footReach; r += 0.25f)
        {
            float shade = PalmPlan.GroundShade(palm, palm.foot + (palm.foot - palm.crown).normalized * r).x;
            Assert.LessOrEqual(shade, last, $"fading from the foot, at {r:F2} m");
            last = shade;
            TestContext.Out?.WriteLine($"ground {r:F2} m from the foot: {shade:F2}");
        }
        Assert.AreEqual(0f, PalmPlan.GroundShade(palm, palm.foot + (palm.foot - palm.crown).normalized * palm.footReach).x, 1e-5f, "gone by its reach");
    }

    [Test]
    public void TheMapHoldsEachPalmWhereItStands()
    {
        var palms = new List<PalmPlan.Standing>
        {
            PalmPlan.Stands(1, 0, new Vector2(-30f, 12f), 40f, 1f),
            PalmPlan.Stands(1, 3, new Vector2(25f, -8f), 200f, 1.2f),
            PalmPlan.Stands(1, 4, new Vector2(26.5f, -7f), 10f, 0.9f),
        };
        var map = PalmPlan.Map(palms);
        var again = PalmPlan.Map(palms);
        CollectionAssert.AreEqual(map.rg, again.rg, "the same palms, the same map (D2)");
        Assert.AreEqual(map.width * map.height * 2, map.rg.Length);
        Assert.LessOrEqual(map.width, PalmPlan.MostTexels);
        foreach (var p in palms)
        {
            Assert.Greater(map.At(p.foot).x, PalmPlan.FootDeep * 0.85f, "dark at a foot");
            Assert.Greater(map.At(p.crown).y, PalmPlan.CrownDeep * 0.85f, "shade under a crown");
        }
        Assert.Greater(map.At(new Vector2(25.75f, -7.5f)).x, PalmPlan.FootDeep, "two palms together darker than one");
        Assert.AreEqual(Vector2.zero, map.At(new Vector2(0f, 0f)), "nothing between the groves");
        float across = (palms[0].foot.x - map.corner.x) * map.Per.x;
        Assert.IsTrue(across > 0f && across < 1f, "a foot inside the map");
        TestContext.Out?.WriteLine($"map {map.width} x {map.height} texels of {map.texel:F2} m");
        Assert.IsNull(PalmPlan.Map(new List<PalmPlan.Standing>()), "no palms, no map");
    }
}
