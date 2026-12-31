// The people of the towns kept in files in their own clothes (#566, TownDress): every place that has people has a wardrobe, everybody has an act that is baked for towns, whoever sits sits where the place put them, and nobody of the city in the cave loses the clothes they are known by.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TownDressTests
{
    static readonly string[] peopled = { "fjord-town", "peak-hanging", "peak-crown", "salt-quarter", "chalk-quarter", "bone-landing", "cone-landing", "giant-landing", "cap-landing" };

    static readonly HashSet<PersonAct> baked = CityActs.All.Concat(CityActs.InTowns).ToHashSet();

    static CityWardrobe Wardrobe(string city)
    {
        var d = new DirectoryInfo(System.AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets"))) d = d.Parent;
        return new CityWardrobe(File.ReadAllBytes(Path.Combine(d.FullName, "unity", "Assets", "Resources", CityWardrobe.Folder, city + ".bytes")));
    }

    [Test]
    public void EveryPlaceOnTheSeaHasAWardrobe()
    {
        foreach (var spot in TownSpots.All)
        {
            Assert.IsNotNull(TownDress.Of(spot.key), spot.key);
            Assert.Contains(TownDress.Of(spot.key), CityWardrobe.Cities);
        }
        foreach (string stop in PeakStops.Keys) Assert.AreEqual("peak", TownDress.Of(stop), stop);
        Assert.AreEqual("hollow", TownDress.Of("hollow"));
        Assert.IsFalse(TownDress.On(PlaceList.All[0]), "off by default");
    }

    static List<PlacePerson> Noon(string key) => PlaceList.All.First(p => p.key == key) is { folk: not null } place ? place.folk(PlaceHour.Noon).ToList() : new List<PlacePerson>();

    [TestCaseSource(nameof(peopled))]
    public void EverybodyIsDressedWhereTheTownPutThem(string key)
    {
        var place = PlaceList.All.First(p => p.key == key);
        var w = Wardrobe(TownDress.Of(key));
        var folk = Noon(key);
        if (folk.Count == 0) Assert.Ignore(key + " has nobody without its file");
        var asked = folk.Select((p, i) => TownDress.Asked(p, place, false, i)).ToList();
        var cuts = TownDress.Cuts(w, new[] { asked });
        for (int i = 0; i < asked.Count; i++)
        {
            var p = asked[i];
            p.cut = cuts[i];
            asked[i] = p;
        }
        var now = new List<FolkNow>();
        new CityFolk(w).Now(asked, 700.0, folk[0].at + Vector3.up * 1.6f, now);
        for (int i = 0; i < folk.Count; i++)
        {
            var f = now[i];
            Assert.IsTrue(baked.Contains(f.now.act), f.now.act.name + " is not baked");
            Assert.IsTrue(f.stand == WorkStand.None, "a town has its own things to work at");
            Assert.Less(Mathf.Abs(Mathf.DeltaAngle(f.now.turn, folk[i].turn)), 0.1f);
            Assert.Less(new Vector2(f.now.at.x - folk[i].at.x, f.now.at.z - folk[i].at.z).magnitude, 0.01f);
            Assert.AreEqual(folk[i].Young ? PersonAge.Child : folk[i].old ? PersonAge.Old : PersonAge.Grown, w.builds[f.build].age);
            if (PlacePerson.Seated(folk[i].pose)) Assert.AreEqual(folk[i].at.y, f.now.at.y + f.now.seat * f.size, 0.05f, "off the seat");
            else if (folk[i].pose is not PlacePose.Swim) Assert.AreEqual(folk[i].at.y, f.now.at.y, 0.06f);
        }
        int alike = 0, near = 0;
        for (int i = 0; i < folk.Count; i++)
            for (int j = i + 1; j < folk.Count; j++)
            {
                if ((folk[i].at - folk[j].at).magnitude >= FolkCut.Apart) continue;
                near++;
                if (cuts[i].build == cuts[j].build && cuts[i].bare == cuts[j].bare && w.builds[cuts[i].build].age == PersonAge.Grown) alike++;
            }
        TestContext.Out?.WriteLine($"{key}: {folk.Count} people, {near} pairs within 6 m, {alike} of one cut");
        Assert.LessOrEqual(alike, near * 0.02f);
    }

    [Test]
    public void SleepersLieWithTheirHeadWhereThePlaceHasIt()
    {
        var w = Wardrobe("fjord");
        var acting = new PersonActing(w.moves);
        var pose = new PersonPose(w.builds.First(b => b.age == PersonAge.Grown).frame);
        acting.Lay(pose, TownDress.Act(new PlacePerson(Vector3.zero, 0f, PlacePose.Sleep, 3), null, false), 0f);
        Assert.Less(pose.at[PersonBones.Head].z, -0.4f);
        Assert.Greater(pose.at[PersonBones.Foot(0)].z, 0.4f);
    }
}
