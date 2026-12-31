// Home's waterfall made again (#1709, -home-fall): off unless asked for; its water leaves the lip, comes down over two ledges and lands in a pool that lies on the slope behind its boulders; every corner of a sheet knows a later moment the lower it is; the rock stands behind the water and before the hill all the way down; the stream runs down to the sea and never up; the same for the same plan, and thinner in the dry hours.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomeFallShapeTests
{
    static readonly IslandPlan plan = IslandPlan.Home(1);
    static readonly HomeFallShape fall = new(plan, plan.Height);

    [Test]
    public void ItIsOffUnlessAskedForAndAtLowDetail()
    {
        Assert.IsFalse(HomeFall.On);
        Assert.IsFalse(HomeFall.Chosen(true, 0));
        Assert.IsTrue(HomeFall.Chosen(true, 1));
        Assert.IsFalse(HomeFall.Chosen(false, 2));
    }

    [Test]
    public void TheWaterFallsOverTwoLedgesIntoItsPool()
    {
        TestContext.Out?.WriteLine($"{fall.lip.y - fall.foot.y:0.0} m in {fall.seconds:0.0} s; {fall.sheet.tris.Count / 3} triangles of falling water, {fall.stream.tris.Count / 3} of streams, {fall.wall.tris.Count / 3} of rock and {fall.wallFar.tris.Count / 3} far off, {fall.mist.at.Count / 4} puffs");
        Assert.Greater(fall.lip.y - fall.foot.y, 50f);
        Assert.That(fall.seconds, Is.InRange(4f, 9f));
        for (int k = 1; k < fall.stops.Length; k++)
        {
            Assert.Less(fall.stops[k].high, fall.stops[k - 1].high - 10f);
            Assert.Greater(fall.stops[k].along, fall.stops[k - 1].along);
        }
        foreach (float salt in new[] { 0f, 1f, 2f, 3f })
        {
            var own = Enumerable.Range(0, fall.sheet.at.Count).Where(i => fall.sheet.more[i].w == salt).OrderByDescending(i => fall.sheet.at[i].y).ToList();
            Assert.IsNotEmpty(own);
            for (int i = 1; i < own.Count; i++) Assert.GreaterOrEqual(fall.sheet.more[own[i]].z, fall.sheet.more[own[i - 1]].z - 0.12f);
        }
    }

    [Test]
    public void EveryCornerHasAllItsNumbersAndItIsTheSameTwice()
    {
        var again = new HomeFallShape(plan, plan.Height);
        foreach (var (a, b) in new[] { (fall.sheet, again.sheet), (fall.stream, again.stream), (fall.wall, again.wall), (fall.wallFar, again.wallFar), (fall.mist, again.mist), (fall.bed, again.bed), (fall.steps, again.steps) })
        {
            CollectionAssert.AreEqual(a.at, b.at);
            foreach (int count in new[] { a.normal.Count, a.uv.Count, a.more.Count, a.tint.Count }) Assert.AreEqual(a.at.Count, count);
            Assert.Less(a.tris.Max(), a.at.Count);
            Assert.IsTrue(a.at.All(v => !float.IsNaN(v.x + v.y + v.z)));
        }
        Assert.IsEmpty(fall.green.at, "its ferns are cut leaves, and come with them");
        Assert.Less(fall.wallFar.tris.Count, fall.wall.tris.Count / 8);
    }

    [Test]
    public void ThePoolLiesOverItsGroundAndTheStreamNeverRunsUp()
    {
        var foot = new Vector2(fall.foot.x + plan.centre.x, fall.foot.z + plan.centre.y);
        Assert.Greater(fall.foot.y, plan.Height(foot), "the water lies over the ground where it is struck");
        var s = plan.Grown.falls;
        float was = float.MaxValue;
        for (int i = HomeFallShape.StreamAcross / 2; i < fall.stream.at.Count; i++)
        {
            var p = fall.stream.at[i] + new Vector3(plan.centre.x, 0f, plan.centre.y);
            if (fall.stream.at[i].y > fall.foot.y - 4f || GrownHome.Nearest(s, new Vector2(p.x, p.z), out _) > 0.05f) continue;
            Assert.LessOrEqual(p.y, was + 0.3f);
            was = Mathf.Min(was, p.y);
        }
        Assert.Less(was, 0.6f, "it reaches the sea");
    }

    [Test]
    public void ThinnerInTheDryHoursAndFullInTheRain()
    {
        Assert.Less(HomeFallShape.Flow(0.2f, 0f), 0.3f);
        Assert.AreEqual(1f, HomeFallShape.Flow(0.9f, 1f));
        for (float h = 0f; h < 1f; h += 0.1f) Assert.LessOrEqual(HomeFallShape.Flow(h, 0f), HomeFallShape.Flow(h + 0.1f, 0f));
    }

    [Test]
    public void WhereAStreamComesDownHeadlongItNarrowsAndWidensAndLiesOnItsGround()
    {
        const int Across = HomeFallShape.StreamAcross + 1;
        var wide = new System.Collections.Generic.List<float>();
        for (int k = HomeFallShape.PoolCells * HomeFallShape.PoolCells; k + Across <= fall.stream.at.Count; k++)
        {
            if (fall.stream.more[k].x < 1f || fall.stream.more[k].y >= 0f || fall.stream.more[k + Across - 1].y >= 0f || fall.stream.uv[k].x >= 0f) continue;
            Vector3 left = fall.stream.at[k], right = fall.stream.at[k + Across - 1], middle = fall.stream.at[k + Across / 2];
            wide.Add(new Vector2(right.x - left.x, right.z - left.z).magnitude);
            Assert.Less(middle.y - plan.Height(plan.centre + new Vector2(middle.x, middle.z)), 0.75f, "it hangs over its ground");
        }
        TestContext.Out?.WriteLine($"{wide.Count} places, {wide.Min():0.0} to {wide.Max():0.0} m wide");
        Assert.Greater(wide.Count, 20);
        Assert.Less(wide.Min() * 2.5f, wide.Max());
    }
}
