using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The forest island's old shrine (B154): on the ledge's flat beside the waterfall, clear of the pool and the stream; facing out toward the home island; its five panels read left to right as a reader facing them sees them, each a different picture carved into the stone; half fallen, mossed and rooted; fixed by the plan alone.
public class OldShrineTests
{
    static readonly int[] Seeds = { 1, 2, 3, 4, 5 };

    static OldShrine Of(int seed, out IslandPlan plan)
    {
        var p = IslandPlan.Forest(seed);
        plan = p;
        return OldShrine.Of(p, xz => p.Height(xz));
    }

    static Vector2 World(IslandPlan plan, Vector3 local) => new(local.x + plan.centre.x, local.z + plan.centre.y);

    [Test]
    public void ItStandsOnTheLedgesFlatClearOfTheWater()
    {
        foreach (int seed in Seeds)
        {
            var s = Of(seed, out var plan);
            var t = plan.tall;
            float farthest = 0f, lowest = float.MaxValue;
            var all = new List<OldShrine.Stone>(s.stones);
            foreach (var p in s.panels) all.Add(p.stone);
            foreach (var stone in all)
            {
                farthest = Mathf.Max(farthest, (World(plan, stone.at) - t.shrineLedge).magnitude + stone.size.x * 0.5f);
                lowest = Mathf.Min(lowest, stone.at.y);
            }
            float fromPool = (t.shrineLedge - t.Pool).magnitude;
            TestContext.Out?.WriteLine($"seed {seed}: farthest stone {farthest:0.0} m from the ledge's middle, the ledge's flat {TallLand.LedgeFlat} m; the pool {fromPool:0.0} m off; the lowest stone's middle {lowest - t.shrineLevel:0.00} m over the ledge");
            Assert.Less(farthest, TallLand.LedgeFlat);
            Assert.Greater(fromPool, TallLand.PoolRound + TallLand.LedgeFlat);
            Assert.Greater(lowest, t.shrineLevel - 0.2f);
            foreach (var at in t.stream) Assert.Greater((at - t.shrineLedge).magnitude, TallLand.LedgeFlat, "the stream runs clear of the ledge");
        }
    }

    [Test]
    public void ItFacesOutOverTheCrossingTowardTheHomeIsland()
    {
        foreach (int seed in Seeds)
        {
            var s = Of(seed, out var plan);
            var toHome = (IslandPlan.Home(seed).centre - plan.tall.shrineLedge).normalized;
            float off = Vector2.Angle(s.outward, toHome), offDown = Vector2.Angle(s.outward, -plan.tall.FallsWay);
            float blocked = OldShrine.Rises(plan, s.outward);
            TestContext.Out?.WriteLine($"seed {seed}: faces {off:0} deg off the home island, {offDown:0} deg off down the valley; the ground ahead rises at most {blocked:0.0} deg over the eye");
            Assert.LessOrEqual(offDown, OldShrine.MostOffHome + 0.5f);
            Assert.AreEqual(OldShrine.OutwardFrom(plan, IslandPlan.Home(seed).centre), s.outward);
            int standing = 0;
            foreach (var tree in ForestTrees.Place(plan))
            {
                var d = tree.Local + plan.centre - plan.tall.shrineLedge;
                float along = Vector2.Dot(d, s.outward);
                if (tree.kind != ForestTrees.Kind.Windfall && along > 0f && along < ForestTrees.ViewLong && Mathf.Abs(d.x * s.outward.y - d.y * s.outward.x) < ForestTrees.ViewWide(along)) standing++;
            }
            Assert.AreEqual(0, standing, "no standing tree in the view out from the ledge (a fallen one lies below it)");
            Assert.Less(blocked, 2f, "the sea is seen over the land ahead");
        }
    }

    [Test]
    public void ItsPanelsReadLeftToRightAsTheirReaderSeesThem()
    {
        var s = Of(1, out _);
        Assert.AreEqual(OldShrine.Pictures, s.panels.Count);
        var right = new Vector3(s.readerRight.x, 0f, s.readerRight.y);
        var face = new Vector3(s.outward.x, 0f, s.outward.y);
        for (int i = 0; i < s.panels.Count; i++)
        {
            var x = s.panels[i].stone.turn * Vector3.right;
            Assert.Less(Vector3.Dot(x, right), -0.9f, "the panel's own x runs right to left as seen from before it, so its picture is laid mirrored");
            Assert.AreEqual(i, s.panels[i].picture);
            Assert.Greater(Vector3.Dot(s.panels[i].stone.turn * Vector3.forward, face), 0.9f, "the carved face looks out");
            if (i > 0) Assert.Greater(Vector3.Dot(s.panels[i].stone.at - s.panels[i - 1].stone.at, right), 0.9f);
        }
        var readerForward = -face;
        Assert.Greater(Vector3.Dot(Vector3.Cross(Vector3.up, readerForward), right), 0.99f, "right is the right hand of one standing before the panels");
    }

    [Test]
    public void EachPanelIsADifferentPictureCarvedIntoTheStone()
    {
        const int across = 90, up = 120;
        var carved = new bool[OldShrine.Pictures][];
        for (int p = 0; p < OldShrine.Pictures; p++)
        {
            carved[p] = new bool[across * up];
            int n = 0;
            for (int j = 0; j < up; j++)
                for (int i = 0; i < across; i++)
                {
                    float r = OldShrine.Relief(p, (i + 0.5f) / across, (j + 0.5f) / up);
                    Assert.That(r, Is.InRange(0f, 1f));
                    carved[p][j * across + i] = r > 0.3f;
                    if (r > 0.3f) n++;
                }
            float share = (float)n / (across * up);
            TestContext.Out?.WriteLine($"picture {p}: {share:P0} carved");
            Assert.That(share, Is.InRange(0.06f, 0.4f));
        }
        for (int a = 0; a < OldShrine.Pictures; a++)
            for (int b = a + 1; b < OldShrine.Pictures; b++)
            {
                int differ = 0;
                for (int k = 0; k < across * up; k++) if (carved[a][k] != carved[b][k]) differ++;
                Assert.Greater((float)differ / (across * up), 0.08f, $"pictures {a} and {b} differ");
            }
    }

    [Test]
    public void ItIsHalfFallenMossedAndRooted()
    {
        var s = Of(2, out _);
        int leaning = 0, down = 0;
        foreach (var p in s.panels) if (Vector3.Angle(p.stone.turn * Vector3.up, Vector3.up) > 12f) leaning++;
        foreach (var st in s.stones) if (st.fallen) down++;
        Assert.GreaterOrEqual(leaning, 1);
        Assert.GreaterOrEqual(down, 4);
        Assert.GreaterOrEqual(s.roots.Count, 4);
        Assert.Greater(s.moss.tris.Count, 0);
        Assert.AreEqual(OldShrine.Pictures * OldShrine.Across * OldShrine.Up * 6, s.carving.tris.Count);
        foreach (var n in s.carving.normal) Assert.AreEqual(1f, n.magnitude, 1e-3f);
    }

    [Test]
    public void NoRockStandsOnTheLedge()
    {
        var plan = IslandPlan.Forest(1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var made = IslandRocks.Build(plan, heights, n, step, null);
        float nearest = float.MaxValue;
        foreach (var r in made.rocks) nearest = Mathf.Min(nearest, (plan.centre + new Vector2(r.at.x, r.at.z) - plan.tall.shrineLedge).magnitude - r.size.x * 0.5f);
        TestContext.Out?.WriteLine($"the nearest rock's edge {nearest:0.0} m from the ledge's middle");
        Assert.Greater(nearest, TallLand.LedgeFlat);
    }

    [Test]
    public void ItIsFixedByThePlanAlone()
    {
        var a = Of(3, out _);
        var b = Of(3, out _);
        Assert.AreEqual(a.stone.at, b.stone.at);
        Assert.AreEqual(a.root.at, b.root.at);
        Assert.AreNotEqual(a.stone.at, Of(4, out _).stone.at);
    }
}
