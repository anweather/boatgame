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

    [Test]
    public void EveryTrueShapeIsBegunBeforeAnyWoodsNearestFirst()
    {
        const int Islands = 90, Wooded = 8;
        var stands = new int[Islands];
        var woods = new bool[Islands];
        var order = new List<(int island, bool woods)>();
        int Next(Reach.Turn turn) => Enumerable.Range(0, Islands).FirstOrDefault(k => Reach.TurnOf(stands[k], 1, woods[k], stands[k] > 0 && k < Wooded) == turn, -1);
        while (true)
        {
            int k = Next(Reach.Turn.TrueShape) is >= 0 and var first ? first : Next(Reach.Turn.Woods);
            if (k < 0) break;
            order.Add((k, stands[k] > 0));
            (stands[k], woods[k]) = (1, stands[k] > 0);
        }
        Assert.That(order, Is.EqualTo(Enumerable.Range(0, Islands).Select(k => (k, false)).Concat(Enumerable.Range(0, Wooded).Select(k => (k, true)))));
    }

    [Test]
    public void ATreeIsAboutTwoDotsHighWhereTheWoodsComeInAndTheyGoFartherOut()
    {
        float tall = PlantedCrowns.Tall(IslandPlant.ButtressTree, 0);
        Assert.That(Reach.Dots(tall, Reach.TreesTo, 60f, 1440), Is.EqualTo(2f).Within(0.1f));
        Assert.That(Reach.Dots(tall, Reach.TreesTo, 60f, 1080), Is.EqualTo(1.5f).Within(0.1f));
        bool stood = false;
        int turns = 0;
        for (int k = 0; k < 400; k++)
        {
            bool now = Reach.WoodsStand(Reach.TreesTo * (1f + 0.1f * Mathf.Sin(k)), stood);
            if (now != stood) turns++;
            stood = now;
        }
        Assert.That(turns, Is.EqualTo(1), "a boat that lies about the line sees them come in once");
        Assert.That(Reach.WoodsStand(Reach.TreesTo * Reach.TreesSlack + 1f, true), Is.False);
    }

    [Test]
    public void FarOffAnIslandHasNoTreesAndItsGroundTheirColour()
    {
        var wrong = new List<string>();
        foreach (var p in islands)
        {
            var plan = Wooded(MadeIslands.OwnFarOf(p, IslandMaker.Fitted(p.recipe, out _)));
            ForestFar.Shape trees = IslandFar.For(new IslandSeen(plan), Seed), far = IslandFar.For(new IslandSeen(plan), Seed, false), plain = IslandFar.For(new IslandSeen(MadeIslands.OwnFarOf(p, IslandMaker.Fitted(p.recipe, out _))), Seed);
            int crowns = PlantedCrowns.Of(plan).Count;
            Color seen = SeenFromTheSea(trees, plan.half);
            float off = Apart(SeenFromTheSea(far, plan.half), seen), was = Apart(SeenFromTheSea(plain, plan.half), seen);
            TestContext.Out?.WriteLine($"{p.recipe.biome.id} {p.key}: {trees.tris.Length / 3} triangles with {crowns} trees, {far.tris.Length / 3} without; colour off by {off:0.000}, plain {was:0.000}");
            if (far.tris.Length > plain.tris.Length) wrong.Add($"{p.recipe.biome.id}: {far.tris.Length / 3} triangles");
            if (off > ColourOff || was > PlainOff && off > 0.6f * was) wrong.Add($"{p.recipe.biome.id}: its colour off by {off:0.000}");
        }
        Assert.IsEmpty(wrong);
    }

    const float ColourOff = 0.035f, PlainOff = 0.03f, Tilt = 0.035f;

    static Color SeenFromTheSea(ForestFar.Shape s, float half)
    {
        const int Wide = 900, High = 500;
        float dot = half * 2f / Wide;
        var near = new float[Wide * High];
        var at = new Vector4[Wide * High];
        System.Array.Fill(near, float.MaxValue);
        Vector3 P(int k) => s.verts[k] is var v ? new Vector3((v.x + half) / dot, (v.y + (v.z + half) * Tilt) / dot, v.z) : default;
        for (int t = 0; t < s.tris.Length; t += 3)
        {
            Vector3 a = P(s.tris[t]), b = P(s.tris[t + 1]), c = P(s.tris[t + 2]), low = Vector3.Min(a, Vector3.Min(b, c)), top = Vector3.Max(a, Vector3.Max(b, c));
            float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            for (int y = Mathf.Max(0, Mathf.CeilToInt(low.y)); y <= Mathf.Min(High - 1, Mathf.FloorToInt(top.y)); y++)
                for (int x = Mathf.Max(0, Mathf.CeilToInt(low.x)); x <= Mathf.Min(Wide - 1, Mathf.FloorToInt(top.x)); x++)
                {
                    float u = ((b.x - x) * (c.y - y) - (b.y - y) * (c.x - x)) / area, v = ((c.x - x) * (a.y - y) - (c.y - y) * (a.x - x)) / area, z = u * a.z + v * b.z + (1f - u - v) * c.z;
                    if (!(u >= 0f && v >= 0f && u + v <= 1f) || z >= near[y * Wide + x]) continue;
                    (near[y * Wide + x], at[y * Wide + x]) = (z, (Vector4)s.colors[s.tris[t]]);
                }
        }
        return at.Aggregate(Vector4.zero, (sum, one) => sum + one) / Mathf.Max(near.Count(z => z < float.MaxValue), 1);
    }
}
