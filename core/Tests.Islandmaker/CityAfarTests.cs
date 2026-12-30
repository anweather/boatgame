using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A great city's buildings past their near line (#1766, #477): every kind of the bone city plain at no more triangles than its large parts have, and from far off some sixty that stand in the building's own room, whichever way it is laid; the common houses keep their outline; houses alike share what they wear and each stands on its own foot; and a city read back from its file is the city that was worked out.
public class CityAfarTests
{
    static KitMesh Parts(KitRecipe r)
    {
        var m = new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true };
        m.Add(r, Vector3.zero, Quaternion.identity);
        return m;
    }

    static readonly KitCity bone = KitBuildings.City("bone");

    static KitRecipe House(string kind, int form, int seed = 13)
    {
        var t = Array.Find(bone.types, k => k.name == kind);
        var plot = KitBlueprints.PlotFor(kind, form, t.frontage, t.depth);
        return KitBlueprints.Make(bone.id, kind, plot.x, plot.y, seed, form);
    }

    static KitMesh Laid(CityAfar city, int which, bool mirrored = false)
    {
        var m = new KitMesh();
        city.Lay(which, m, Vector3.zero, Quaternion.identity, mirrored);
        return m;
    }

    static readonly string[] Open = { "rib hall", "spine slip" };

    [Test]
    public void EveryKindKeepsItsPriceAndItsRoom()
    {
        var recipes = bone.types.Select(t => KitBuildings.Make(bone, t, 13, 0)).ToList();
        var city = new CityAfar(recipes.ConvertAll(r => new CityAfar.Asked(r, false))).Worked();
        for (int i = 0; i < recipes.Count; i++)
        {
            string name = recipes[i].type;
            var plain = new KitMesh();
            city.Plain(i, plain, Vector3.zero, Quaternion.identity, false);
            Assert.That(plain.Triangles, Is.LessThanOrEqualTo(Parts(recipes[i]).Triangles), name);
            var far = Laid(city, i);
            Assert.That(far.Triangles, Open.Contains(name) ? Is.InRange(AfarFitted.Most + 1, AfarFitted.OpenMost) : Is.InRange(5, AfarFitted.Most), name);
            var whole = CityAfar.Whole(recipes[i]);
            foreach (var p in far.skins[0].vertices)
                for (int c = 0; c < 3; c++) Assert.That(p[c], Is.InRange(whole.lo[c] - 0.6f, whole.hi[c] + 0.6f), name);
            foreach (var uv in far.skins[0].uvs) Assert.That(uv.x is > 0f and < 1f && uv.y is > 0f and < 1f, name);
        }
    }

    [TestCase(1f)]
    [TestCase(1.45f)]
    public void TheRibHallKeepsEveryRibHoweverLongItIs(float longer)
    {
        var t = Array.Find(bone.types, k => k.name == "rib hall");
        var r = KitBuildings.Make(bone.id, t.name, t.frontage, t.depth * longer, 13, 0);
        var far = AfarFitted.Of(r, CityAfar.Whole(r));
        for (float z = 4f; z < r.depth - 4f; z += 5f)
            Assert.That(far.faces.Exists(f => f.at.All(p => p.y is > 3f and < 14f && Mathf.Abs(p.z - z) < 3.5f)), $"a rib within reach of {z:0} m in");
    }

    [TestCase("rib house", 0, 0.95f)]
    [TestCase("rib house", 2, 0.85f)]
    [TestCase("rib house", 3, 0.85f)]
    [TestCase("kelp hut", 0, 0.86f)]
    public void ACommonHouseKeepsItsOutline(string kind, int form, float least)
    {
        var r = House(kind, form);
        var whole = CityAfar.Whole(r);
        var far = new AfarSolid(AfarFitted.Of(r, whole));
        foreach (float round in new[] { 0f, 90f })
        {
            var toward = AfarLight.Way(round, 1f);
            int[] a = new AfarView(toward, whole.lo, whole.hi, 100).Draw(whole.solid).hit, b = new AfarView(toward, whole.lo, whole.hi, 100).Draw(far).hit;
            float both = a.Where((t, i) => t >= 0 && b[i] >= 0).Count(), either = a.Where((t, i) => t >= 0 || b[i] >= 0).Count();
            Assert.That(both / either, Is.GreaterThan(least), $"from {round}");
        }
    }

    [Test, NonParallelizable]
    public void ACitysShapesAreFoundWithLittleLeftForTheCollector()
    {
        const int Houses = 48;
        const long MostAHouse = 7 << 20;
        var asked = Enumerable.Range(0, Houses).Select(k => new CityAfar.Asked(House(k % 2 == 0 ? "rib house" : "kelp hut", 0, 100 + k), false)).ToList();
        var city = new CityAfar(asked).Toned();
        long from = GC.GetTotalAllocatedBytes(true);
        city.Shaped();
        Assert.That(city.made.Count, Is.EqualTo(Houses));
        Assert.That((GC.GetTotalAllocatedBytes(true) - from) / Houses, Is.LessThan(MostAHouse), "bytes a house: the workers and the game's own thread wait on one lock for them");
    }

    [Test]
    public void HousesAlikeShareWhatTheyWearAndStandOnTheirOwnFeet()
    {
        KitRecipe one = House("rib house", 0), low = House("rib house", 0);
        low.near.Add(new KitSolid(SolidShape.Box, CityLooks.Opening, 0, new Vector3(2f, -1f, 2f), new Vector3(0.3f, 2f, 0.3f), Quaternion.identity, 12));
        var city = new CityAfar(new[] { new CityAfar.Asked(one, true), new CityAfar.Asked(low, true), new CityAfar.Asked(House("rib house", 1), true) }).Worked();
        Assert.That(city.made.Count, Is.EqualTo(2));
        KitMesh.Skin a = Laid(city, 0).skins[0], b = Laid(city, 1).skins[0];
        Assert.That(b.uvs, Is.EqualTo(a.uvs));
        Assert.That(b.vertices.Min(v => v.y), Is.EqualTo(-2f).Within(0.01f));
        Assert.That(a.vertices.Min(v => v.y), Is.GreaterThan(-1f));
    }

    [Test]
    public void FieldWallsAsLongAsEachOtherShareOnePictureAndEachStandsInItsOwnRoom()
    {
        var walls = Enumerable.Range(0, 24).Select(k => BoneFieldWall.Make(Enumerable.Range(0, 2 + k % 3).Select(i => i * 0.1f * (k % 5)).ToList(), 40 + k)).ToList();
        var city = new CityAfar(walls.ConvertAll(r => new CityAfar.Asked(r, true))).Worked();
        Assert.That(city.made.Count, Is.EqualTo(3));
        for (int i = 0; i < walls.Count; i++)
        {
            var whole = CityAfar.Whole(walls[i]);
            var far = Laid(city, i).skins[0].vertices;
            foreach (int c in new[] { 0, 1, 2 })
            {
                Assert.That(far.Min(v => v[c]), Is.EqualTo(whole.lo[c]).Within(0.02f), $"wall {i}");
                Assert.That(far.Max(v => v[c]), Is.EqualTo(whole.hi[c]).Within(0.02f), $"wall {i}");
            }
            var plain = new KitMesh();
            city.Plain(i, plain, Vector3.zero, Quaternion.identity, false);
            Assert.That(plain.Triangles, Is.GreaterThan(0), $"wall {i}");
        }
    }

    [TestCase(true)]
    [TestCase(false)]
    public void AThingWithNoBodyHasNoShapeFromAfar(bool shared)
    {
        var city = new CityAfar(new List<CityAfar.Asked> { new(new KitRecipe("chalk", "nothing", BuildingRole.House, false, 4f, 4f, 1), shared), new(House("rib house", 0), false) }).Worked();
        Assert.That(Laid(city, 0).skins.Sum(s => s.vertices.Count), Is.Zero);
        Assert.That(Laid(city, 1).Triangles, Is.GreaterThan(0));
        Assert.That(city.made.All(m => m.skin.vertices.All(v => float.IsFinite(v.x + v.y + v.z))));
    }

    [Test]
    public void AMirroredHouseFacesOutwardStill()
    {
        var city = new CityAfar(new[] { new CityAfar.Asked(House("rib house", 0), true) }).Worked();
        foreach (bool mirrored in new[] { false, true })
        {
            var k = Laid(city, 0, mirrored).skins[0];
            var middle = Vector3.zero;
            foreach (var v in k.vertices) middle += v / k.vertices.Count;
            int outward = 0;
            for (int i = 0; i < k.triangles.Count; i += 3)
            {
                Vector3 a = k.vertices[k.triangles[i]], b = k.vertices[k.triangles[i + 1]], c = k.vertices[k.triangles[i + 2]];
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f - middle) > 0f) outward++;
            }
            Assert.That(outward, Is.GreaterThan(k.triangles.Count / 3 * 0.85f), mirrored ? "mirrored" : "as it is");
        }
    }

    [Test]
    public void EveryHouseHasItsOwnDoorwayDark()
    {
        var recipes = Enumerable.Range(0, 12).Select(seed => House("rib house", 0, 100 + seed)).ToList();
        Assert.That(recipes.Select(r => r.variant.door).Distinct().Count(), Is.GreaterThan(1));
        var city = new CityAfar(recipes.ConvertAll(r => new CityAfar.Asked(r, true))).Worked();
        for (int i = 0; i < recipes.Count; i++)
        {
            var k = Laid(city, i).skins[0];
            var dark = Enumerable.Range(0, k.vertices.Count - 3).Where(v => Enumerable.Range(v, 4).All(c => k.normals[c] == Vector3.down)).Select(v => Enumerable.Range(v, 4).Select(c => k.vertices[c].x)).ToList();
            var door = KitDoorDark.Of(recipes[i]).First();
            Assert.IsTrue(dark.Any(x => Mathf.Abs(x.Min() - door.lo.x) < 0.35f && Mathf.Abs(x.Max() - door.hi.x) < 0.35f), $"no dark face as wide as the door of {i}");
        }
    }

    [Test]
    public void ACityReadBackIsTheCityWorkedOut()
    {
        string folder = Path.Combine(Path.GetTempPath(), "city-afar-" + Guid.NewGuid().ToString("N"));
        var asked = new List<CityAfar.Asked> { new(House("kelp hut", 0), true), new(KitBuildings.Make(bone, Array.Find(bone.types, t => t.name == "workshop"), 13, 0), false) };
        try
        {
            CityAfar made = CityAfarKept.Laid(asked, folder), read = new(asked);
            Assert.That(CityAfarKept.Read(folder, read), Is.True);
            Assert.That(read.sheet.Pixels, Is.EqualTo(made.sheet.Pixels));
            for (int i = 0; i < asked.Count; i++)
            {
                Assert.That(Laid(read, i).skins[0].vertices, Is.EqualTo(Laid(made, i).skins[0].vertices));
                Assert.That(read.tones[i], Is.EqualTo(made.tones[i]));
            }
            string path = Directory.GetFiles(folder).Single();
            File.WriteAllBytes(path, File.ReadAllBytes(path).Take(5000).ToArray());
            Assert.That(CityAfarKept.Read(folder, new CityAfar(asked)), Is.False);
            asked.RemoveAt(1);
            Assert.That(CityAfarKept.Read(folder, new CityAfar(asked)), Is.False);
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    [Test]
    public void ADoorwaysDarkStandsInTheDoorway()
    {
        var r = House("rib house", 0);
        var dark = KitDoorDark.Of(r).ToList();
        Assert.That(dark.Count, Is.EqualTo(r.Doorways));
        foreach (var (_, lo, hi) in dark)
        {
            Assert.That(hi.x - lo.x, Is.InRange(0.5f, 2.5f));
            Assert.That(hi.y - lo.y, Is.InRange(1f, 3f));
        }
        var m = new KitMesh();
        KitDoorDark.Lay(m, r, Vector3.zero);
        var k = m.skins[0];
        Assert.That(Vector3.Cross(k.vertices[k.triangles[1]] - k.vertices[k.triangles[0]], k.vertices[k.triangles[2]] - k.vertices[k.triangles[0]]).z, Is.LessThan(0f));
    }

    [Test]
    public void ACityNobodyKeptHasItsTonesAtOnceAndTheSameShapesLater()
    {
        string folder = Path.Combine(Path.GetTempPath(), "afar-later-" + System.Guid.NewGuid().ToString("N"));
        try
        {
            var asked = new List<CityAfar.Asked> { new(House("rib house", 0), true), new(House("rib house", 1), false) };
            var whole = new CityAfar(asked).Worked();
            var city = CityAfarKept.Toned(asked, folder, null, out var later);
            Assert.That(later, Is.Not.Null);
            for (int i = 0; i < asked.Count; i++) Assert.That(city.tones[i], Is.EqualTo(whole.tones[i]));
            Assert.That(city.made.TrueForAll(m => m.skin == null));
            later();
            Assert.That(city.sheet.Pixels, Is.EqualTo(whole.sheet.Pixels));
            for (int i = 0; i < whole.made.Count; i++) Assert.That(city.made[i].skin.vertices, Is.EqualTo(whole.made[i].skin.vertices));
            CityAfarKept.Toned(asked, null, folder, out var again);
            Assert.That(again, Is.Null, "what the build carries is read, and nothing is left to do");
        }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }
}
