// The household things drawn in the kit (furniture-brief.md part 4): every part of every thing in a look the kit has, a lived-in cottage's openings open to see in through, its inside floored and its hearth lit within its walls, its floor bare earth, its ground cleared with a trodden margin round it and made its floor, worn along its ways, its things drawn sheltered and sooted by the fire, its floor worn along its ways, its partition drawn with its gap, its roof on smoke-blackened rafters, and the yards' things standing on their ground, chocked on a slope, the washing hung.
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
            ThingPieces.Inside(mesh, lay, 2.4f);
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
        var ground = FishingQuarterDrawn.Make();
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
        var ground = FishingQuarterDrawn.Make();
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

    [Test]
    public void ThingsIndoorsAreDrawnShelteredAndSootedNearTheHearth()
    {
        foreach (var lay in CottageInteriors.Of(FishingQuarter.Key).Take(6))
        {
            var mesh = new KitMesh();
            ThingPieces.Inside(mesh, lay, 2.4f);
            var looks = mesh.skins.Where(k => k.vertices.Count > 0).Select(k => k.look).ToList();
            Assert.IsTrue(looks.All(l => l == CityLooks.Ember || KitMesh.IsSheltered(l)), lay.cottage.name + ": " + string.Join(", ", looks.Where(l => !KitMesh.IsSheltered(l))));
            Assert.IsTrue(looks.Any(l => l.EndsWith(KitMesh.Sooted)), lay.cottage.name);
            Assert.IsTrue(looks.Contains(CityLooks.Smoked + KitMesh.Sheltered), lay.cottage.name);
        }
    }

    [Test]
    public void AShelteredLookIsDarkerThanItsOwnAndPaintedTheSame()
    {
        foreach (var look in new[] { CityLooks.OldPlank, CityLooks.Cloth, CityLooks.EarthFloor })
        {
            var open = KitMesh.ColourOf(look);
            foreach (var kept in new[] { KitMesh.Sheltered, KitMesh.Sooted })
            {
                var c = KitMesh.ColourOf(look + kept);
                Assert.Less(c.r + c.g + c.b, open.r + open.g + open.b, look + kept);
                Assert.AreEqual(KitMesh.PaintOf(look), KitMesh.PaintOf(look + kept), look + kept);
            }
        }
    }

    [Test]
    public void ATwoRoomCottageHasItsPartitionDrawnWithItsGapOpen()
    {
        var lay = CottageInteriors.All().First(l => l.twoRooms);
        var r = new KitRecipe("plain", "inside", BuildingRole.PoorHouse, false, lay.cottage.wide, lay.cottage.deep, lay.cottage.seed);
        ThingPieces.Partition(r, lay, 2.4f);
        var mesh = new KitMesh();
        mesh.Add(r, new Vector3(lay.cottage.corner.x, lay.cottage.floor, lay.cottage.corner.y), Quaternion.Euler(0f, lay.cottage.turn, 0f));
        var boards = mesh.skins.SelectMany(k => k.vertices).ToList();
        var c = lay.cottage;
        var (lo, hi) = InteriorPlan.Partition(lay);
        var (glo, ghi) = InteriorPlan.Gap(lay);
        var local = boards.Select(v => Quaternion.Euler(0f, -c.turn, 0f) * (v - new Vector3(c.corner.x, c.floor, c.corner.y))).ToList();
        var onIt = local.Where(v => Mathf.Abs(v.x - (lo.x + hi.x) * 0.5f) < 0.1f).ToList();
        Assert.Greater(onIt.Count, 8, c.name);
        float gapMiddle = (glo.y + ghi.y) * 0.5f;
        Assert.IsFalse(onIt.Any(v => v.y < 1.5f && Mathf.Abs(v.z - gapMiddle) < (ghi.y - glo.y) * 0.3f), c.name);
    }

    [Test]
    public void TheGroundInsideEveryHouseIsItsFloorWornAlongItsWays()
    {
        foreach (var place in CottageInteriors.Places)
        {
            var ground = (WorkedGround)TestGrounds.Of(place);
            foreach (var lay in CottageInteriors.Of(place))
            {
                var c = lay.cottage;
                for (float x = 0.6f; x < c.wide - 0.5f; x += 0.5f)
                    for (float z = 0.6f; z < c.deep - 0.5f; z += 0.5f)
                    {
                        var p = c.World(new Vector2(x, z));
                        Assert.AreEqual(c.floor + WorkedGround.FloorProud, ground.Height(p.x, p.y), 1e-3f, $"{place} {c.name} at {x:0.0},{z:0.0}");
                    }
                var ways = ThingPieces.Ways(lay).ToList();
                Assert.Greater(ways.Count, 1, c.name);
                var on = ways[1][ways[1].Length - 1];
                var look = ground.Look(on.x, on.y, ground.Height(on.x, on.y), 0f, 0f);
                Assert.Greater(look.mud, WorkedGround.FloorDamp + 0.1f, $"{place} {c.name} worn before the hearth");
                Assert.AreEqual(0f, look.lush, 1e-4f);
            }
        }
    }

    [Test]
    public void AYardThingOnASlopeIsChockedAndTheWashingHangs()
    {
        var site = YardSites.Of(YardSites.Mountain);
        var things = YardPlan.Lay(site);
        var mesh = new KitMesh();
        ThingPieces.Yard(mesh, things, site.height, 7);
        Assert.IsTrue(things.Any(t => t.chocked));
        var looks = mesh.skins.Where(k => k.vertices.Count > 0).Select(k => k.look).ToList();
        if (things.Any(t => t.kind == ThingKind.Washline)) Assert.IsTrue(looks.Contains(CityLooks.Linen) || looks.Contains(CityLooks.Madder) || looks.Contains(CityLooks.Woad));
    }

    [Test]
    public void ALivedInCottagesThatchSitsOnSootedRafters()
    {
        var r = new KitRecipe("plain", "cottage", BuildingRole.PoorHouse, false, 6f, 5f, 3);
        CottageRoof.Thatched(r, CityLooks.OldThatch, CityLooks.Rubble, CityLooks.Lining, 6f, 5f, 2.2f, 2.4f, 0.5f, 3, true);
        var shut = new KitRecipe("plain", "cottage", BuildingRole.PoorHouse, false, 6f, 5f, 3);
        CottageRoof.Thatched(shut, CityLooks.OldThatch, CityLooks.Rubble, CityLooks.Lining, 6f, 5f, 2.2f, 2.4f, 0.5f, 3, false);
        Assert.IsTrue(r.near.Any(s => s.look == CityLooks.OldLog + KitMesh.Sooted));
        Assert.IsTrue(r.near.Any(s => s.look == CityLooks.OldThatch + KitMesh.Sooted), "the thatch's underside seen between the rafters");
        Assert.GreaterOrEqual(r.near.Count(s => s.look == CityLooks.OldLog + KitMesh.Sooted && s.size.y > 4f), 5, "a ridge pole and two purlins a slope");
        Assert.IsFalse(shut.near.Any(s => KitMesh.IsSheltered(s.look)));
        Assert.AreEqual(1, shut.thatches.Count, "its straw laid as the huts' is");
        var straw = GabledThatch.Of(shut.thatches[0]);
        Assert.Greater(straw.triangles.Count / 3, 2000, "courses with frayed edges and hanging strands");
        foreach (var p in straw.vertices)
        {
            Assert.LessOrEqual(p.y, 2.2f + 2.4f + 0.8f, "nothing over the ridge");
            Assert.GreaterOrEqual(p.y, 2.2f - 0.4f - 0.8f, "no strand hanging to the ground");
        }
        foreach (var s in shut.near.Where(s => s.look == CityLooks.OldThatch)) Assert.LessOrEqual(s.at.y, 2.2f + 2.4f + 0.6f);
    }
}
