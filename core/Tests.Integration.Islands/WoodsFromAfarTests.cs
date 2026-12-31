// An island seen from afar wears its woods from its own first shape on: the shape made before anybody has settled it, and the coarse one after, have the crowns, the colours and the ragged edge the whole island's far shape has, so none is a bare hill whose trees come at once when the island itself is there.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class WoodsFromAfarTests
{
    const int Seed = 1, Kinds = 5;
    const float FarmedLater = 1.45f, ColourWithin = 0.005f, ColourMost = 0.05f;

    bool cut, planted;
    MadeIslands source;
    List<PlacedIsland> islands;

    [OneTimeSetUp]
    public void WithTheirPlants()
    {
        (cut, planted) = (CutLeaves.On, IslandPlantsSwitch.On);
        CutLeaves.On = IslandPlantsSwitch.On = true;
        source = MadeIslands.Use();
        var placed = IslandLayout.All(Seed, IslandWorld.Current.HandMade(Seed));
        islands = placed.Where(p => source.GrantOf(Seed, p) != SiteGrant.City && IslandLeaves.Of(p.recipe.biome.id) != null && p.recipe.radius < 600f)
            .GroupBy(p => p.recipe.biome.id).Select(g => g.OrderBy(p => p.centre.sqrMagnitude).First()).ToList();
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        MadeIslands.Stop();
        (CutLeaves.On, IslandPlantsSwitch.On) = (cut, planted);
    }

    static IslandPlan Wooded(IslandPlan plan)
    {
        var ground = (MadeGround)plan.made;
        IslandPlantsHanded.FillFromAfar(plan, ground.shape, Seed, ground);
        return plan;
    }

    static float Apart(Color a, Color b) => new Vector3(a.r - b.r, a.g - b.g, a.b - b.b).magnitude;

    static Color Mean(ForestFar.Shape s)
    {
        Vector4 sum = Vector4.zero;
        int many = 0;
        for (int k = 0; k < s.n * s.n; k++)
            if (s.verts[k].y > 3f)
            {
                sum += (Vector4)s.colors[k];
                many++;
            }
        return sum / Mathf.Max(many, 1);
    }

    [Test]
    public void ItsOwnShapeAndTheCoarseOneStandInTheWoodsTheWholeOneHas()
    {
        Assert.That(islands.Count, Is.GreaterThanOrEqualTo(Kinds));
        var wrong = new List<string>();
        foreach (var p in islands)
        {
            var whole = source.WholeOf(Seed, p);
            var shape = IslandMaker.Fitted(p.recipe, out _);
            var bare = IslandFar.For(new IslandSeen(MadeIslands.CoarseOf(p, shape)), Seed);
            int trees = PlantedCrowns.Of(whole).Count;
            var last = IslandFar.For(new IslandSeen(whole), Seed);
            foreach (var (name, plan) in new[] { ("own", Wooded(MadeIslands.OwnFarOf(p, shape))), ("coarse", Wooded(MadeIslands.CoarseOf(p, shape))) })
            {
                var crowns = PlantedCrowns.Of(plan);
                var seen = IslandFar.For(new IslandSeen(plan), Seed);
                float off = Apart(Mean(seen), Mean(last)), was = Apart(Mean(bare), Mean(last));
                TestContext.Out?.WriteLine($"{p.recipe.biome.id} {p.key} radius {p.recipe.radius:0}, {name}: {crowns.Count} crowns of {trees}; ground's colour off by {off:0.000}, bare {was:0.000}; top {seen.highest:0} of {last.highest:0}, bare {bare.highest:0}");
                if (crowns.Count < 0.9f * trees - 5f || crowns.Count > FarmedLater * trees + 5f) wrong.Add($"{p.recipe.biome.id} {p.key} {name}: {crowns.Count} crowns of {trees}");
                if (off > was + ColourWithin || off > ColourMost) wrong.Add($"{p.recipe.biome.id} {p.key} {name}: its ground's colour off by {off:0.000}");
            }
        }
        Assert.IsEmpty(wrong);
    }

    [Test]
    public void OneWoodedShapeTakesAnothersPlaceWithItsCrownsStanding()
    {
        var p = islands[0];
        var shape = IslandMaker.Fitted(p.recipe, out _);
        var bare = IslandFar.For(new IslandSeen(MadeIslands.OwnFarOf(p, shape)), Seed);
        var own = IslandFar.For(new IslandSeen(Wooded(MadeIslands.OwnFarOf(p, shape))), Seed);
        var plan = Wooded(MadeIslands.CoarseOf(p, shape));
        var coarse = IslandFar.For(new IslandSeen(plan), Seed);
        Assert.That(own.things, Is.Not.Null.And.Not.Empty);
        ForestFar.Shape Begins(ForestFar.Shape from) => FarGrown.At(FarGrown.From(from, coarse, plan.half, IslandFar.DryFrom), 0f);
        int crown = coarse.n * coarse.n;
        Assert.That(Begins(own).verts.Skip(crown), Is.EqualTo(coarse.verts.Skip(crown)), "they stand from the first moment");
        Assert.That(Begins(bare).verts.Skip(crown).Max(v => v.y), Is.LessThan(coarse.verts.Skip(crown).Max(v => v.y) - 2f), "out of a bare hill they grow");
    }

    [Test]
    public void TheFarShapeGoesOutOverTheIslandThatTakesItsPlace()
    {
        const float Step = 0.02f;
        float left = FarGrown.Lingers(0f, false, true, true, Step);
        Assert.That(left, Is.EqualTo(1f), "it stands alone");
        int frames = 0;
        while (left > 0f)
        {
            float was = left;
            left = FarGrown.Lingers(left, true, true, true, Step);
            Assert.That(was - left, Is.LessThan(0.02f), "no jump");
            frames++;
        }
        Assert.That(frames * Step, Is.EqualTo(FarGrown.LingersFor).Within(0.05f));
        Assert.That(FarGrown.Lingers(1f, true, true, false, Step), Is.EqualTo(0f), "at once where nobody looks");
        Assert.That(FarGrown.Lingers(0f, false, false, true, Step), Is.EqualTo(0f), "a shape that was never drawn has nothing to go out from");
    }
}
