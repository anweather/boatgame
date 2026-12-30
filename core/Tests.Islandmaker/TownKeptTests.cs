using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Every place of the list kept in a file for play (TownKept, the core's town-keep): made, walked on its own solid parts, written and read again it is the same to the millimetre, its file is under 60 MB, the raft can come to its quay from the open sea, a player stands there, most of its doors can be come to and its people stand on something; and the packing by itself on shapes made for it.
public class TownKeptTests
{
    const long Most = 60_000_000;

    static readonly Dictionary<string, float> Doors = new() { ["tundra-village"] = 0.7f, ["mountain-village"] = 0.7f, ["coastal-village"] = 0.7f, ["hulk-landing"] = 0.6f };
    static readonly string[] Quick = { "stilt-quarter", "rookery-landing", "mountain-village" };

    static IEnumerable<string> Places(bool quick) => PlaceList.All.Where(p => !p.aloft && p.key != PeakHanging.Key).Select(p => p.key).Where(k => k != HomeVillageMade.Key && k != HomeVillageAfter.Key && k != HomeVillageAfter.EyeKey && k != StiltQuarter.LowKey && k != HulkLanding.Crest && k != HulkLanding.Trough && Quick.Contains(k) == quick);

    static IEnumerable<string> QuickPlaces() => Places(true);

    static IEnumerable<string> LongPlaces() => Places(false);

    [OneTimeSetUp]
    public void EveryPlaceHasItsGround()
    {
        IslandHomesHanded.Fill();
        HomeIslandGround.Fill();
        NearIsleGround.Fill();
    }

    [TestCaseSource(nameof(QuickPlaces))]
    public void APlaceIsReadAgainTheSameAndCanBeWalkedFromItsQuay(string key) => Kept(key);

    [TestCaseSource(nameof(LongPlaces)), Category("Long")]
    public void EveryOtherPlaceIsReadAgainTheSameAndCanBeWalkedFromItsQuay(string key) => Kept(key);

    static void Kept(string key)
    {
        string file = Path.Combine(Path.GetTempPath(), $"town-{key}-{Guid.NewGuid():N}.town");
        try
        {
            var place = PlaceList.Find(key);
            var town = TownKeepTool.Make(place, () => 0.0, out var walked);
            town.Write(file);
            Assert.Less(new FileInfo(file).Length, Most, key);
            var again = TownKept.Read(file, () => 0.0);
            TestContext.Out?.WriteLine($"{key}: {new FileInfo(file).Length / 1e6:0.0} MB");
            Assert.IsNull(TownKeepTool.Differs(town, again), key);
            Assert.IsTrue(walked.landed, $"the raft can come to no stand in {key}");
            var (tried, wrong) = walked.counted["door"];
            Assert.GreaterOrEqual(tried - wrong, (Doors.TryGetValue(key, out float share) ? share : 0.8f) * tried, $"{key}'s doors: {string.Join("; ", walked.faults.Where(f => f.kind == "door").Select(f => f.what))}");
            Assert.AreEqual(PlaceList.Find(key).eyes?.Length ?? TownStart.Eyes, again.start.eyes.Length);
            Assert.IsTrue(again.folk.All(f => f.Count > 0), "somebody is about at every hour");
            Assert.Less(again.cells.Max(c => c.near.Length), 24, "looks of one sheen are laid together");
            float stood = again.land.Height(again.start.stand.x, again.start.stand.z);
            again.WithoutItsShapes();
            Assert.IsTrue(again.cells.Count == 0 && again.ground.Count == 0, "at home a town keeps no shapes");
            Assert.AreEqual(stood, again.land.Height(again.start.stand.x, again.start.stand.z), "but the sea still knows its ground");
        }
        finally { if (File.Exists(file)) File.Delete(file); }
    }

    [Test]
    public void ACottageAskedForByManyAtOnceHasItsMatsLaidOnceAndBeforeAnybodyDrawsIt()
    {
        var plan = PlaceList.Find("chalk-hamlet").Plan;
        var homes = plan.buildings.Where(b => b.kit != null && b.household.lived).ToList();
        int laid = 0;
        for (int round = 1; round <= 40; round++)
            foreach (var b in homes)
            {
                var elsewhere = new SettlementBuilding(b.at + new Vector2(1000f * round, 0f), b.front, b.wide, b.deep, b.floor, b.eaves, b.rise, b.wall, b.roof, b.lean, b.chimney, b.seed, b.household, b.walling, b.kit);
                var drawn = new int[8];
                System.Threading.Tasks.Parallel.For(0, drawn.Length, k => drawn[k] = plan.Make(elsewhere).within.Count(s => s.look != null));
                var kept = plan.Make(elsewhere);
                laid += kept.rests.Count(r => r.piece == HouseMats.Mat);
                CollectionAssert.AreEqual(Enumerable.Repeat(kept.within.Count, drawn.Length), drawn, b.household.name);
            }
        Assert.Greater(laid, 0, "somebody of the hamlet sleeps on a mat");
    }

    [Test]
    public void AShapeIsPackedAndReadAgainToTheMillimetre()
    {
        var r = new KitRecipe("plain", "a post and a roof", BuildingRole.Street, true, 3f, 3f, 1);
        r.Begin(KitPart.Post, CityLooks.Pole);
        for (int k = 0; k < 9; k++) r.Add(SolidShape.Round, CityLooks.Pole, new Vector3(k * 0.7f, 1f, 0.2f * k), new Vector3(0.2f, 2f, 0.2f), Quaternion.Euler(3f * k, 17f * k, 0f));
        r.Add(SolidShape.Cone, CityLooks.Pole, new Vector3(1f, 3f, 1f), Vector3.one * 2f, Quaternion.identity);
        var skin = KitMesh.Of(r).skins[0];
        var w = new TownPacked();
        w.Say(-70000);
        w.Shape(skin.vertices, skin.normals, null, skin.triangles);
        w.Grid(new[] { 5, 6, 900, -3, 0, 7 }, 3);
        var packed = w.Packed();
        Assert.Less(packed.Length, skin.vertices.Count * 9);
        var read = new TownPacked.Read(packed, 0);
        Assert.AreEqual(-70000, read.Int());
        read.Shape(out var corners, out var normals, out var uvs, out var triangles);
        Assert.IsNull(uvs);
        for (int t = 0; t < triangles.Length; t++)
        {
            Assert.Less((corners[triangles[t]] - skin.vertices[skin.triangles[t]]).magnitude, 0.001f);
            Assert.Less((normals[triangles[t]] - skin.normals[skin.triangles[t]].normalized).magnitude, 0.012f);
        }
        CollectionAssert.AreEqual(new[] { 5, 6, 900, -3, 0, 7 }, read.Grid(3, 2));
    }

    [Test]
    public void ARoundPaintedShapeIsReadAgainTheSame()
    {
        const int across = 24, along = 16;
        var corners = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();
        for (int j = 0; j <= along; j++)
            for (int i = 0; i <= across; i++)
            {
                float a = i * Mathf.PI * 2f / across;
                corners.Add(new Vector3(Mathf.Cos(a) * 1.7f, j * 0.21f, Mathf.Sin(a) * 1.7f));
                normals.Add(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)));
                uvs.Add(new Vector2(i * 0.37f - 3f, j * 0.21f));
                if (i == across || j == along) continue;
                int k = j * (across + 1) + i;
                triangles.AddRange(new[] { k, k + across + 1, k + 1, k + 1, k + across + 1, k + across + 2 });
            }
        var w = new TownPacked();
        w.Shape(corners, normals, uvs, triangles);
        var packed = w.Packed();
        TestContext.Out?.WriteLine($"a round wall of {corners.Count} corners in {packed.Length} bytes");
        new TownPacked.Read(packed, 0).Shape(out var c, out var n, out var u, out var t);
        Assert.AreEqual(triangles.Count, t.Length);
        for (int k = 0; k < t.Length; k++)
        {
            Assert.Less((c[t[k]] - corners[triangles[k]]).magnitude, 0.001f);
            Assert.Less((n[t[k]] - normals[triangles[k]]).magnitude, 0.012f);
            Assert.Less((u[t[k]] - uvs[triangles[k]]).magnitude, 0.0003f);
        }
        Assert.Less(packed.Length, corners.Count * 2, "under two bytes a corner, its place, its normal and its paint");
    }

    [Test]
    public void AWalkerKeepsToTheirWayThereAndBack()
    {
        var path = Enumerable.Range(0, 40).Select(i => new Vector3(i * 0.4f, 2f + 0.05f * i, 3f)).ToArray();
        var stroll = new TownStroll(new TownPerson(new PlacePerson(path[0], 90f, PlacePose.Walk, 3), path, 2f));
        Assert.That(stroll.pace, Is.InRange(0.9f, 1.5f));
        bool came = false, went = false;
        var was = stroll.At(0f).at;
        for (float s = 0f; s < 60f; s += 0.1f)
        {
            var (at, _, _) = stroll.At(s);
            Assert.Less((at - was).magnitude, 0.35f, $"a leap at {s}");
            Assert.That(at.y, Is.EqualTo(2f + 0.125f * at.x).Within(0.06f));
            Assert.Less(Mathf.Abs(at.z - 3f), 0.25f);
            went |= at.x > 15f;
            came |= went && at.x < 1f;
            was = at;
        }
        Assert.IsTrue(went && came);
    }
}
