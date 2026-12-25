// Home from far off (#1709, FarWoods, GroundFar): planted, every tree stands by itself on its far shape at its own height for fewer triangles than one blanket had, over a ground of the near ground's own colours and not one khaki; its village has roofs and a smoke; before its woods are known it is green already and the same hill, and it grows from the one into the other; home as it was before it was planted keeps its far shape.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "fills the islands' plan's hooks for the roosts and the roofs, which every island fixture reads")]
public class HomeFromAfarTests
{
    const int Seed = 1, BlanketTriangles = 170272;
    Func<IslandPlan, List<Vector2>> roostsWere;
    Func<IslandPlan, List<VillageRoof>> roofsWere;
    static IslandPlan plan;
    static List<IslandSeen.Palm> palms;
    static ForestFar.Shape shape;

    [SetUp]
    public void Mine()
    {
        (roostsWere, roofsWere) = (HomePlanted.RoostsOf, IslandPlan.VillageRoofsOf);
        HomePlanted.RoostsOf = Colony.RoostsOf;
        IslandPlan.VillageRoofsOf = null;
        if (shape != null) return;
        plan = IslandPlan.MakeHome(Seed, false, true);
        palms = new IslandSeen(plan).Palms(Seed);
        shape = IslandFar.Make(new IslandSeen(plan), palms, Seed);
    }

    [TearDown]
    public void PutBack() => (HomePlanted.RoostsOf, IslandPlan.VillageRoofsOf) = (roostsWere, roofsWere);

    static ForestFar.Shape Bare() => IslandFar.Make(new IslandSeen(plan), new List<IslandSeen.Palm>(), Seed);

    [Test]
    public void EveryTreeStandsByItselfForNoMoreThanOneBlanketCost()
    {
        TestContext.Out?.WriteLine($"{palms.Count} trees and palms, {shape.tris.Length / 3} triangles, {shape.things.Length / 3} of them what stands");
        Assert.Greater(palms.Count, 10000);
        Assert.Less(shape.tris.Length / 3, BlanketTriangles);
        var tips = new HashSet<Vector3>(shape.verts.Skip(shape.n * shape.n));
        foreach (var p in palms) Assert.IsTrue(tips.Contains(new Vector3(p.Crown.x, p.at.y + p.height, p.Crown.y)), $"a crown at {p.Crown}");
    }

    [Test]
    public void ItsGroundIsGreenAndBrownAndNotKhaki()
    {
        int inland = 0, pale = 0, green = 0;
        for (int k = 0; k < shape.n * shape.n; k++)
        {
            if (shape.verts[k].y < 8f) continue;
            var c = shape.colors[k];
            inland++;
            if (c.r > 0.16f) pale++;
            if (c.g > c.r) green++;
        }
        TestContext.Out?.WriteLine($"{inland} points inland, {pale} pale, {green} green");
        Assert.Less(pale, inland * 0.15f, "dry grass is on the ridges and the lee");
        Assert.Greater(green, inland * 0.5f);
        Assert.Less(green, inland * 0.95f, "the bare slopes are earth");
    }

    [Test]
    public void BeforeItsWoodsAreKnownItIsTheSameHillAndGreen()
    {
        var bare = Bare();
        Assert.AreEqual(shape.n, bare.n);
        Assert.IsNull(bare.things);
        for (int k = 0; k < bare.verts.Length; k++) Assert.AreEqual(shape.verts[k], bare.verts[k]);
        Assert.Greater(Enumerable.Range(0, bare.verts.Length).Count(k => bare.verts[k].y > 8f && bare.colors[k].g > bare.colors[k].r), Enumerable.Range(0, bare.verts.Length).Count(k => bare.verts[k].y > 8f) * 0.7f);
    }

    [Test]
    public void ItsWoodsAreAskedForWhenNoIslandWillBeRaisedToTellThem()
    {
        var unknown = new IslandSeen(IslandPlan.MakeHome(Seed, false, true));
        Assert.IsFalse(unknown.WoodsKnown);
        Vector3 Off(float metres) => new(unknown.centre.x + metres, 2f, unknown.centre.y);
        Assert.IsFalse(Reach.WoodsAsked(unknown, Off(Reach.BuildWithin - 200f)), "the island itself is being raised and will tell");
        Assert.IsTrue(Reach.WoodsAsked(unknown, Off(Reach.BuildWithin + 200f)));
        Assert.IsTrue(Reach.WoodsAsked(new IslandSeen(plan), Off(500f)));
    }

    [Test]
    public void ItsWoodsGrowOutOfTheBareHill()
    {
        var bare = Bare();
        var changing = FarGrown.From(bare, shape, plan.half, IslandFar.DryFrom);
        Assert.AreEqual(shape.verts.Length, changing.was.Length);
        Assert.GreaterOrEqual(changing.tris.Length, shape.tris.Length);
        float highest = 0f;
        for (int k = shape.n * shape.n; k < changing.was.Length; k++) highest = Mathf.Max(highest, changing.was[k].x);
        Assert.LessOrEqual(highest, bare.highest + 0.01f, "a crown begins on the ground");
        var packed = changing.Packed();
        Assert.AreEqual(packed.verts.Length, packed.was.Length);
        Assert.Less(packed.tris.Max(), packed.verts.Length);
    }

    [Test]
    public void ItsVillageHasRoofsAndASmoke()
    {
        var village = plan.village - plan.centre;
        IslandPlan.VillageRoofsOf = _ => new List<VillageRoof> { new() { at = plan.village, wide = 6f, deep = 9f, foot = 3f, eaves = 5f, top = 9f, colour = new Color(1f, 0f, 0f) } };
        var with = IslandFar.For(new IslandSeen(plan), Seed);
        Assert.AreEqual(shape.tris.Length + 3 * 14, with.tris.Length);
        Assert.IsTrue(with.verts.Skip(with.n * with.n).Any(v => Mathf.Abs(v.y - 9f) < 1e-3f && new Vector2(v.x - village.x, v.z - village.y).magnitude < 5f));
        Assert.Less(new Vector2(with.smoke.at.x - village.x, with.smoke.at.z - village.y).magnitude, IslandFar.PlantedStep);
        Assert.Less(with.smoke.at.y, 8f, "it rises from the ground, not from a tree");
    }

    [Test]
    public void ItIsWorkedOutOnceAndReadToTheBitAtTheNextStart()
    {
        string folder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "far-kept-" + Guid.NewGuid().ToString("N")), before = RockKept.Folder;
        int asked = 0;
        IslandPlan.VillageRoofsOf = _ =>
        {
            asked++;
            return new List<VillageRoof> { new() { at = plan.village, wide = 6f, deep = 9f, foot = 3f, eaves = 5f, top = 9f, colour = new Color(1f, 0f, 0f) } };
        };
        try
        {
            RockKept.Folder = folder;
            WorkKept.CodeFrom(() => "the tests");
            LowWork.InTheDark = true;
            var first = IslandFar.For(new IslandSeen(plan), Seed);
            Assert.AreEqual(1, asked);
            WorkKept.Written();
            var second = IslandFar.For(new IslandSeen(plan), Seed);
            Assert.AreEqual(1, asked, "worked out again at the next start, which holds its player until it is done");
            Assert.AreEqual((first.n, first.step, first.highest, first.standing), (second.n, second.step, second.highest, second.standing));
            Assert.AreEqual((first.smoke, first.birds), (second.smoke, second.birds));
            CollectionAssert.AreEqual(first.verts, second.verts);
            CollectionAssert.AreEqual(first.normals, second.normals);
            CollectionAssert.AreEqual(first.colors, second.colors);
            CollectionAssert.AreEqual(first.tris, second.tris);
            CollectionAssert.AreEqual(first.things, second.things);
            IslandFar.For(new IslandSeen(plan), Seed + 1);
            Assert.AreEqual(2, asked, "another world's home");
            LowWork.InTheDark = false;
            int had = Directory.GetFiles(folder).Length;
            IslandFar.For(new IslandSeen(plan), Seed + 2);
            Assert.IsTrue(System.Threading.SpinWait.SpinUntil(() => Directory.GetFiles(folder, "*" + RockKept.Extension).Length > had, 20000), "known once the player is let go, and kept for the next start without another island to wait for");
        }
        finally
        {
            LowWork.InTheDark = false;
            WorkKept.CodeFrom(null);
            RockKept.Folder = before;
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }

    [Test]
    public void HomeNotPlantedIsAsItWas()
    {
        var before = new IslandSeen(IslandPlan.MakeHome(Seed));
        Assert.IsFalse(before.OwnGround);
        var kept = IslandFar.Make(before, before.Palms(Seed), Seed);
        Assert.AreEqual(IslandFar.Step, kept.step, 0.05f);
        Assert.IsNull(kept.things);
    }
}
