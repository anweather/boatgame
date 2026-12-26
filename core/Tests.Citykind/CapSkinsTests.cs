// The red-brown caps of the town in the caps (#483): every building that is roofed by a cap wears the cap's skin over walls of its flesh, near and in its far shape; the skin is the town's own and stays between its walls and the forest's ground; a roof's tone follows its age; past the near line it is still round; and a tile of its buildings is handed over in no more draws than when roofs and walls were one look.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CapSkinsTests
{
    const string Flesh = "cap.capflesh";
    static readonly string[] Skins = { "cap.capskin", "cap.youngskin", "cap.oldskin" };
    static readonly string[] Capped = { "cap house", "queen cap hall", "spore market", "dye house", "root slip", "inn", "cap tower", "workshop", "rot garden", "spore mill" };

    static KitRecipe Made(string type, int age = 1) => KitBuildings.Make(KitBuildings.City("cap"), KitBuildings.City("cap").types.First(t => t.name == type), 13, age);

    static string Bare(string look) => KitMesh.Outdoors(look);

    static float Bright(Color c) => (c.r + c.g + c.b) / 3f;

    [Test]
    public void ACapIsRedBrownNearAndFar([ValueSource(nameof(Capped))] string type)
    {
        var r = Made(type);
        Assert.IsTrue(r.near.Any(s => Skins.Contains(Bare(s.look))), "near");
        Assert.IsTrue(r.block.Any(s => Skins.Contains(Bare(s.look))), "its block");
        Assert.IsFalse(r.near.Concat(r.block).Any(s => s.shape == SolidShape.Dome && s.look == Flesh), "no pale dome is left out of doors");
    }

    [Test]
    public void TheSkinIsRedBrownAndDarkerThanTheFlesh()
    {
        foreach (var look in Skins)
        {
            var c = KitMesh.ColourOf(look);
            Assert.Greater(c.r, c.g * 1.3f, look);
            Assert.Greater(c.g, c.b, look);
            Assert.Less(Bright(c), Bright(KitMesh.ColourOf(Flesh)) * 0.65f, look);
        }
    }

    [Test]
    public void ARoofsToneFollowsItsAge()
    {
        var tones = Enumerable.Range(0, KitVariant.Ages).Select(a => KitMesh.ColourOf(Made("cap house", a).block.Last().look)).ToList();
        Assert.AreEqual(3, tones.Distinct().Count());
        Assert.Less(Bright(tones[0]), Bright(tones[1]));
        Assert.Less(Bright(tones[1]), Bright(tones[^1]));
        Assert.Less(Bright(tones[^1]) / Bright(tones[0]), 1.6f, "a little, not a patchwork");
    }

    [Test]
    public void OnlyThisTownWearsIt()
    {
        foreach (var city in KitBuildings.All.Where(c => c.id != "cap"))
            foreach (var t in city.types)
                Assert.IsFalse(KitBuildings.Make(city, t, 13).near.Any(s => Skins.Contains(Bare(s.look))), $"{city.id}: {t.name}");
    }

    static KitMesh Tile(System.Func<string, string> worn)
    {
        var mesh = new KitMesh { leavesApart = true };
        int n = 0;
        foreach (var t in KitBuildings.City("cap").types)
            for (int age = 0; age < KitVariant.Ages; age++)
                foreach (var s in KitBuildings.Make(KitBuildings.City("cap"), t, 13, age).near)
                    mesh.Add(new KitSolid(s.shape, worn(s.look), s.part, s.at, s.size, s.turn, s.tris, s.course, s.bone), new Vector3(30f * n++, 0f, 0f), Quaternion.identity);
        return mesh;
    }

    static string AsBefore(string look) => Skins.Contains(Bare(look)) ? Flesh + look.Substring(KitMesh.Outdoors(look).Length) : look;

    [Test]
    public void ATileIsHandedOverInNoMoreDrawsThanWithPaleRoofs()
    {
        var now = Tile(l => l);
        var before = Tile(AsBefore).skins.Count(k => k.vertices.Count > 0);
        var groups = KitTogether.Shared(now.skins);
        Assert.Greater(now.skins.Count(k => k.vertices.Count > 0), before, "looks");
        Assert.LessOrEqual(groups.Count, before, "draws");
        CollectionAssert.AreEquivalent(now.skins.Where(k => k.vertices.Count > 0), groups.SelectMany(g => g));
    }

    [Test]
    public void WhatIsDrawnTogetherDiffersByItsColourAlone()
    {
        foreach (var group in KitTogether.Shared(Tile(l => l).skins).Where(g => g.Count > 1))
            foreach (var k in group)
            {
                Assert.AreEqual(new KitTogether.Key(group[0].look, true), new KitTogether.Key(k.look, true), $"{group[0].look} and {k.look}");
                Assert.AreEqual(KitMesh.ShadeOf(group[0].look), KitMesh.ShadeOf(k.look), $"{group[0].look} and {k.look}");
            }
    }

    static int Afar(string look)
    {
        var mesh = new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true, slim = true };
        mesh.Add(new KitSolid(SolidShape.Dome, look, -1, Vector3.zero, Vector3.one * 5f, Quaternion.identity, 0), Vector3.zero, Quaternion.identity);
        return mesh.Triangles;
    }

    [Test]
    public void OnlyACapStaysRoundPastTheNearLine()
    {
        int pyramid = Afar(Flesh);
        Assert.AreEqual(pyramid, Afar(CityLooks.Stone));
        foreach (var look in Skins) Assert.That(Afar(look), Is.InRange(pyramid + 1, 30), look);
    }

    [Test]
    public void EveryOtherLookIsDrawnByItself()
    {
        foreach (var l in CityLooks.All.Where(l => l.DrawnWith != null)) CollectionAssert.Contains(Skins, l.id);
        foreach (var l in CityLooks.All.Where(l => l.KeptRound)) CollectionAssert.Contains(Skins, l.id);
        foreach (var l in CityLooks.All.Where(l => !Skins.Contains(l.id))) Assert.AreEqual(l.id, KitTogether.SharedAs(l.id));
    }
}
