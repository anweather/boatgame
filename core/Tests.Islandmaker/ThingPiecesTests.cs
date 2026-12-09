// The household things drawn in the kit (furniture-brief.md part 4): every part of every thing in a look the kit has, a lived-in cottage's openings open to see in through, its inside floored and its hearth lit within its walls, its floor bare earth, its ground cleared with a trodden margin round it, and the yards' things standing on their ground.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ThingPiecesTests
{
    const float ClearFar = WorkedGround.ClearReach + WorkedGround.ClearRagged;

    [Test]
    public void EveryThingIsDrawnInALookTheKitHas()
    {
        foreach (var recipe in ThingKit.Every())
            foreach (var p in recipe.parts)
                Assert.Contains(ThingPieces.Look(p), CityLooks.Shared, $"{recipe.kind} {recipe.variation} {p.name}");
    }

    [Test]
    public void AnOpenedWallLeavesItsDoorAndWindowOpenToSeeThrough()
    {
        var shut = new KitRecipe("plain", "cottage", BuildingRole.PoorHouse, false, 6f, 4f, 1);
        KitParts.Wall(shut, CityLooks.Rubble, null, CityLooks.Damp, Vector3.zero, true, 6f, 2.2f, 0.5f, 0f, new KitOpening(1f, 0.9f, 1.85f), new KitOpening(3.5f, 0.7f, 0.6f, 1f));
        var open = new KitRecipe("plain", "cottage", BuildingRole.PoorHouse, false, 6f, 4f, 1);
        KitParts.Wall(open, CityLooks.Rubble, null, CityLooks.Damp, Vector3.zero, true, 6f, 2.2f, 0.5f, 0f, new KitOpening(1f, 0.9f, 1.85f).Opened(), new KitOpening(3.5f, 0.7f, 0.6f, 1f).Opened());
        Assert.Greater(shut.near.Concat(shut.block).Count(s => s.look == CityLooks.Opening) + shut.windows.Count, 0);
        Assert.IsFalse(open.near.Concat(open.block).Concat(open.inside).Concat(open.within).Any(s => s.look == CityLooks.Opening));
        Assert.AreEqual(0, open.windows.Count);
    }

    [Test]
    public void ALivedInCottageHasItsHearthLitInsideItsWalls()
    {
        foreach (var lay in CottageInteriors.Of(FishingQuarter.Key).Take(6))
        {
            var mesh = new KitMesh();
            ThingPieces.Inside(mesh, lay);
            var c = lay.cottage;
            Assert.AreEqual(lay.things.Count(t => t.kind == ThingKind.Hearth), mesh.hearths.Count, c.name);
            foreach (var h in mesh.hearths)
            {
                var local = Quaternion.Euler(0f, -c.turn, 0f) * (h - new Vector3(c.corner.x, c.floor, c.corner.y));
                Assert.That(local.x, Is.InRange(c.thick, c.wide - c.thick), c.name);
                Assert.That(local.z, Is.InRange(c.thick, c.deep - c.thick), c.name);
                Assert.That(local.y, Is.InRange(0.3f, 1.5f), c.name);
            }
            Assert.Greater(mesh.skins.Sum(s => s.triangles.Count), 0, c.name);
        }
    }

    [Test]
    public void EveryVariationChosenIsOneTheKitHas()
    {
        foreach (ThingKind k in ThingKinds.All)
            for (int seed = 0; seed < 40; seed++)
                Assert.That(ThingPieces.Variation(k, seed, seed * 3), Is.InRange(0, ThingKit.Variations(k) - 1));
    }

    [Test]
    public void TheFloorInsideALivedInCottageIsBareEarth()
    {
        var ground = FishingQuarter.Make();
        foreach (var lay in CottageInteriors.Of(FishingQuarter.Key).Take(6))
        {
            var c = lay.cottage;
            var middle = c.World(new Vector2(c.wide * 0.5f, c.deep * 0.5f));
            var before = c.World(new Vector2(c.wide * 0.5f, -1f));
            Assert.IsTrue(ground.Indoors(middle), c.name);
            Assert.IsFalse(ground.Indoors(before), c.name);
            var look = ground.Look(middle.x, middle.y, ground.Height(middle.x, middle.y), 0f, 0f);
            Assert.AreEqual(0f, look.lush, 1e-4f, c.name);
            Assert.AreEqual(0f, look.seeding, 1e-4f, c.name);
        }
    }

    [Test]
    public void EveryHouseClearsItsGroundAndATroddenMarginThatFadesIntoTheGrass()
    {
        var ground = FishingQuarter.Make();
        foreach (var lay in CottageInteriors.Of(FishingQuarter.Key).Take(6))
        {
            var c = lay.cottage;
            var side = c.World(new Vector2(-0.4f, c.deep * 0.5f));
            var far = c.World(new Vector2(-3.5f, c.deep * 0.5f));
            Assert.Greater(ground.Clearing(side.x, side.y, 0.4f), 0.5f, c.name);
            if (ground.Depth(far) > ClearFar) Assert.AreEqual(0f, ground.Clearing(far.x, far.y, 3.5f), 1e-4f, c.name);
        }
        var s = ground.Scatter();
        foreach (var lay in CottageInteriors.Of(FishingQuarter.Key).Take(6))
        {
            var c = lay.cottage;
            Assert.IsFalse(s.tufts.Any(t => ground.Depth(new Vector2(t.at.x, t.at.z)) < 0f), c.name);
        }
        Assert.IsFalse(s.trees.Any(t => ground.Depth(new Vector2(t.foot.x, t.foot.z)) < WorkedGround.ClearReach));
    }
}
