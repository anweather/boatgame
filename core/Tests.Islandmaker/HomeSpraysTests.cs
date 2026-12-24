// The home village's leaves as sprays (#1709): the flame tree, a bush and a taro plant in a small part of their old triangles, every corner with a place on the sheet and a true normal, the crown no wider or higher than it was, and without the switch not one spray laid.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomeSpraysTests
{
    static GrownSkin Sprays(KitRecipe r, GrownShown shown) => r.grown.Single(g => g.look == CityLooks.CutSpray && g.shown == shown);

    static void Whole(GrownSkin g)
    {
        Assert.AreEqual(g.vertices.Count, g.uvs.Count);
        Assert.AreEqual(g.vertices.Count, g.normals.Count);
        foreach (var n in g.normals) Assert.AreEqual(1f, n.magnitude, 1e-3f);
        foreach (int t in g.triangles) Assert.Less(t, g.vertices.Count);
    }

    static (Vector3 lo, Vector3 hi) Box(params GrownSkin[] skins)
    {
        var all = skins.SelectMany(g => g.vertices).ToList();
        return (all.Aggregate(Vector3.Min), all.Aggregate(Vector3.Max));
    }

    [Test]
    public void TheCrownKeepsItsShapeInATenthOfItsTriangles()
    {
        var (old, _) = HomeFlameTree.Make(_ => 0f);
        Assert.IsFalse(old.grown.Any(g => g.look == CityLooks.CutSpray));
        var leaves = old.grown.Where(g => g.shown == GrownShown.Whole && g.look is CityLooks.Flame or CityLooks.FlameDeep or CityLooks.FlameGold or CityLooks.Leaf or CityLooks.LeafLight or CityLooks.LeafDeep).Where(g => g.vertices.Count > 0).ToArray();
        var made = new KitRecipe("plain", "sprays", BuildingRole.Street, true, 1f, 1f, 1);
        var crown = HomeFlameTree.Crown();
        for (int c = 0; c < crown.Count; c++) HomeSprays.Clump(made, crown[c], c, HomeStorm.Calm);
        GrownSkin near = Sprays(made, GrownShown.Whole), far = Sprays(made, GrownShown.Plain);
        Whole(near);
        Whole(far);
        int was = leaves.Sum(g => g.triangles.Count / 3), now = near.triangles.Count / 3;
        TestContext.Out?.WriteLine($"{was} triangles of leaf before, {now} now, {far.triangles.Count / 3} from afar");
        Assert.Less(now * 10, was);
        int lumps = old.grown.Where(g => g.shown == GrownShown.Plain && g.look is CityLooks.CrownTop or CityLooks.CrownUnder).Sum(g => g.triangles.Count / 3);
        Assert.Greater(lumps, 0);
        Assert.Less(far.triangles.Count / 3 * 2, lumps, "from afar, against the old crown's lumps");
        var (lo, hi) = Box(leaves.Select(g => { var up = new GrownSkin(g.look, g.shown, false); up.vertices.AddRange(g.vertices.Where(v => v.y > HomeFlameTree.Under)); return up; }).ToArray());
        foreach (var g in new[] { near, far })
        {
            var (nlo, nhi) = Box(g);
            foreach (var (a, b) in new[] { (lo.x, nlo.x), (hi.x, nhi.x), (lo.z, nlo.z), (hi.z, nhi.z), (hi.y, nhi.y) }) Assert.AreEqual(a, b, 1.6f);
        }
    }

    [Test]
    public void ABushStandsOnTheGroundInItsOwnSize()
    {
        var r = new KitRecipe("plain", "bush", BuildingRole.Street, true, 1f, 1f, 1);
        var size = new Vector3(1.4f, 1f, 1.4f);
        Assert.IsTrue(HomeSprays.Bush(r, Vector3.zero, size, CityLooks.FlameGold, 5));
        var g = Sprays(r, GrownShown.Whole);
        Whole(g);
        Assert.AreEqual(HomeSprays.PerBush * 4, g.triangles.Count / 3);
        var (lo, hi) = Box(g);
        Assert.Greater(lo.y, -0.35f);
        Assert.That(hi.y, Is.InRange(0.7f, 1.45f));
        Assert.That(hi.x - lo.x, Is.InRange(1.1f, 2.4f));
        Assert.IsFalse(HomeSprays.Bush(new KitRecipe("plain", "bush", BuildingRole.Street, true, 1f, 1f, 1), Vector3.zero, size, CityLooks.FlaxBlue, 5), "a flower the sheet has no twig of is laid as before over the bare twigs");
    }

    [Test]
    public void ATaroLeafHangsFromItsStalk()
    {
        var r = new KitRecipe("plain", "taro", BuildingRole.Street, true, 1f, 1f, 1);
        var g = new Grown(r).Of(CityLooks.CutSpray);
        var top = new Vector3(0f, 1f, 0f);
        HomeSprays.Taro(g, top, new Vector3(1f, -0.6f, 0f), 0.6f, 0f, 1);
        Whole(g);
        Assert.AreEqual(CutLeaves.TaroFaces.Length, g.triangles.Count);
        Assert.Less(g.vertices.Min(v => (v - top).magnitude), 0.03f);
        Assert.Less(g.vertices.Max(v => (v - top).magnitude), 0.6f);
    }

    [Test]
    public void AFernABananaAndTiAreAFewBentLeavesOfTheSecondSheet()
    {
        KitRecipe New() => new("plain", "green", BuildingRole.Street, true, 1f, 1f, 1);
        var fern = New();
        HomeSprays.Fern(fern, Vector3.zero, 0.8f, 3);
        var ti = New();
        HomeSprays.Ti(ti, Vector3.up, 1f, 3);
        foreach (var r in new[] { fern, ti })
        {
            foreach (var shown in new[] { GrownShown.Whole, GrownShown.Plain })
            {
                var g = r.grown.Single(s => s.look == CityLooks.CutGreen && s.shown == shown);
                Whole(g);
                Assert.Less(g.triangles.Count / 3, shown == GrownShown.Whole ? 200 : 60);
            }
        }
        var banana = New();
        HomeSprays.Banana(banana, Vector3.up * 2f, new Vector3(1f, 1f, 0f), 1.8f, 0.5f, 0.5f, 4);
        Whole(banana.grown.Single(s => s.look == CityLooks.CutGreen));
        var petals = New();
        HomeSprays.Petals(petals, 160, 17f, p => 0.05f * p.x);
        var fallen = petals.grown.Single(s => s.look == CityLooks.CutGreen);
        Assert.AreEqual(320, fallen.triangles.Count / 3);
        foreach (var v in fallen.vertices) Assert.AreEqual(0.05f * v.x + 0.022f, v.y, 1e-4f);
    }
}
