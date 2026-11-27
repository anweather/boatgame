// The bridge from the island maker into the islands' plan (K02): with the made islands installed, every island the plan finds is a made one (but home, the wreck cay and the forest island, its own), its height is the made island's height for height on the ground mesh's grid (and the mesh's own triangles between), it is found again a world's width east or west, and taking the source away gives the plan's own squares back.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class MadeIslandsTests
{
    [TearDown]
    public void Stop() => MadeIslands.Stop();

    [Test]
    public void ThePlanAnswersWithTheMadeIslandsHeights()
    {
        var source = MadeIslands.Use();
        var placed = IslandLayout.All(1, new List<Vector3> { Hand(IslandPlan.Home(1)), Hand(IslandPlan.Wreck(1)), Hand(IslandPlan.Forest(1)) });
        var some = placed.Where(p => p.sea == Seascape.Archipelago).Take(3).Concat(placed.Where(p => p.sea != Seascape.Archipelago).Take(3)).ToList();
        var found = new List<IslandPlan>();
        foreach (var p in some)
        {
            IslandPlan.Near(1, p.centre, 10f, found);
            var plan = found.FirstOrDefault(f => (f.centre - p.centre).magnitude < 1f);
            Assert.IsNotNull(plan, p.recipe.Line());
            var shape = IslandMaker.Fitted(p.recipe, out _);
            var settled = IslandMaker.Settle(shape, WorldSites.Make(1, placed).GrantOf(p));
            plan.GridPoints(out float step);
            var ground = (MadeGround)plan.made;
            for (int k = 0; k < 40; k++)
            {
                var local = new Vector2(-plan.half + (k * 37 % 200 + 10) * step, -plan.half + (k * 53 % 200 + 10) * step);
                if (Mathf.Abs(local.x) >= plan.half || Mathf.Abs(local.y) >= plan.half) continue;
                Assert.AreEqual(shape.Height(local), plan.Height(p.centre + local), 0.02f, "on the ground mesh's grid: " + p.recipe.Line());
                var between = local + new Vector2(step * 0.3f, step * 0.2f);
                Assert.AreEqual(ground.Shape(between, out _, out _, out _), plan.Height(p.centre + between), 0.02f);
            }
            Assert.IsNotNull(source.SitesOf(1, p.key));
            Assert.AreEqual(settled.sites.Count, source.SitesOf(1, p.key).sites.Count);
        }
    }

    static Vector3 Hand(IslandPlan p) => new Vector3(p.centre.x, p.centre.y, p.half);

    [Test]
    public void TheHandMadeIslandsStayTheirOwn()
    {
        MadeIslands.Use();
        var found = new List<IslandPlan>();
        var home = IslandPlan.Home(1);
        IslandPlan.Near(1, home.centre, 7000f, found);
        Assert.IsTrue(found.Any(f => f.made == null && (f.centre - home.centre).magnitude < 1f), "home");
        Assert.IsTrue(found.Any(f => f.made == null && (f.centre - IslandPlan.Forest(1).centre).magnitude < 1f), "the forest island");
        Assert.IsTrue(found.Any(f => f.made != null), "made islands round home");
        Assert.IsFalse(found.Any(f => f.made == null && f.kind != IslandKind.Tall && (f.centre - home.centre).magnitude > 1f && (f.centre - IslandPlan.Wreck(1).centre).magnitude > 1f), "no square's own island");
    }

    [Test]
    public void AMadeIslandIsFoundAWorldsWidthAway()
    {
        MadeIslands.Use();
        var placed = IslandLayout.All(1);
        var p = placed.First(x => x.sea == Seascape.Scattered && x.i > 3);
        var found = new List<IslandPlan>();
        IslandPlan.Near(1, p.centre + new Vector2(World.Around, 0f), 10f, found);
        var moved = found.First(f => f.made != null && Mathf.Abs(f.centre.x - (p.centre.x + World.Around)) < 1f);
        Assert.AreEqual(moved.Original.Height(p.centre + new Vector2(30f, 20f)), moved.Height(p.centre + new Vector2(World.Around + 30f, 20f)), 0.01f, "a centimetre: a float's step a world's width out");
    }

    [Test, Category("Smoke")]
    public void WithoutTheSourceThePlansOwnSquaresComeBack()
    {
        MadeIslands.Use();
        MadeIslands.Stop();
        var found = new List<IslandPlan>();
        IslandPlan.Near(1, Vector2.zero, 20000f, found);
        Assert.IsTrue(found.All(f => f.made == null));
        Assert.Greater(found.Count, 5);
    }
}
