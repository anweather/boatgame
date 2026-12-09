// The forest's test ground (C143's overnight biomes): a brook under its water along its line, a glade of flat grass on its bank for a quarter, wooded hills rising from the valley floor, trees never in the water or the glade's middle, not evenly spaced, conifers higher up than broadleaves, the same every time.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class ForestGroundTests
{
    static readonly ForestGround ground = (ForestGround)TestGrounds.Of(ForestGround.Key);
    static readonly TestGroundScatter scatter = ground.Scatter();

    [Test]
    public void TheBrookRunsUnderItsWaterAndTheHillsRiseFromItsFloor()
    {
        foreach (var p in new[] { new Vector2(40f, 152f), new Vector2(165f, 172f), new Vector2(318f, 196f) })
            Assert.Less(ground.Height(p.x, p.y), ForestGround.WaterLevel - 0.3f, $"the brook at {p}");
        Assert.Greater(ground.Height(200f, 380f), ForestGround.FloorHigh + 12f, "hills to the north");
        Assert.Greater(ground.Height(150f, 30f), ForestGround.FloorHigh + 8f, "and to the south");
        Assert.AreEqual(ground.Height(123.4f, 56.7f), ground.Height(123.4f, 56.7f), "fixed, no seed");
    }

    [Test]
    public void AGladeOfFlatGrassLiesOnTheBrooksBankForAQuarter()
    {
        int flat = 0;
        for (float x = ForestGround.Glade.x - 12f; x <= ForestGround.Glade.x + 12f; x += 2f)
            for (float z = ForestGround.Glade.y - 12f; z <= ForestGround.Glade.y + 12f; z += 2f)
                if (TestGrounds.Slope(ground, x, z) < 0.08f && TestGrounds.LookAt(ground, x, z).Grass > 0.5f) flat++;
        Assert.Greater(flat, 13 * 13 * 0.9f, "24 m of near-flat grass");
        Assert.Less(ground.FromBrook(ForestGround.Glade.x, ForestGround.Glade.y), 40f, "by the water");
    }

    [Test]
    public void TreesStandOnDryGroundUnevenlyApartConifersHigher()
    {
        Assert.Greater(scatter.trees.Count, 2000);
        float coniferUp = 0f, broadUp = 0f;
        int conifers = 0, broads = 0;
        foreach (var t in scatter.trees)
        {
            Assert.Greater(t.foot.y, ForestGround.WaterLevel, "never in the water");
            Assert.Greater(Vector2.Distance(new Vector2(t.foot.x, t.foot.z), ForestGround.Glade), 12f, "none in the glade's middle");
            if (t.kind == TestTreeKind.Conifer) { coniferUp += t.foot.y; conifers++; } else { broadUp += t.foot.y; broads++; }
        }
        Assert.Greater(conifers, 200);
        Assert.Greater(broads, 200);
        Assert.Greater(coniferUp / conifers, broadUp / broads + 3f, "conifers take over up the slopes");
        var gaps = new List<float>();
        for (int k = 0; k < 400; k++)
        {
            var a = scatter.trees[k * scatter.trees.Count / 400].foot;
            float best = float.MaxValue;
            foreach (var t in scatter.trees)
            {
                float d = Vector2.Distance(new Vector2(a.x, a.z), new Vector2(t.foot.x, t.foot.z));
                if (d > 0.01f && d < best) best = d;
            }
            gaps.Add(best);
        }
        float mean = 0f, squares = 0f;
        foreach (var g in gaps) { mean += g; squares += g * g; }
        mean /= gaps.Count;
        float spread = Mathf.Sqrt(squares / gaps.Count - mean * mean) / mean;
        TestContext.Out?.WriteLine($"{scatter.trees.Count} trees, {conifers} conifers; nearest neighbour {mean:0.0} m, varying by {spread:0.00}");
        Assert.Greater(spread, 0.3f, "not planted in rows");
    }
}
