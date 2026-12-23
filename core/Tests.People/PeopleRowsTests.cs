// The people made from numbers: every row's model is there with its picture, a person's picture is their own colours with the shading kept, and who gets whom by the seed.
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

public class PeopleRowsTests
{
    static readonly PeopleRows Rows = new(File.ReadAllText(PeopleFiles.Shipped("people.txt")), File.ReadAllText(PeopleFiles.Shipped("parts.txt")));

    [Test]
    public void FortyPeopleOnSixteenModelsEachWithItsFiles()
    {
        Assert.AreEqual(40, Rows.All.Count);
        int models = 0;
        foreach (var m in Rows.Models)
        {
            models++;
            foreach (var end in new[] { ".fbx", ".fbx.meta", ".png", ".png.meta" }) Assert.IsTrue(File.Exists(PeopleFiles.Shipped(m.name + end)), m.name + end);
            Assert.Less(new FileInfo(PeopleFiles.Shipped(m.name + ".fbx")).Length, 1000000, m.name);
            Assert.IsTrue(PeopleFiles.Frames.ContainsKey(m.name), m.name);
        }
        Assert.AreEqual(16, models);
        foreach (var p in Rows.All)
        {
            var m = Rows.Model(p.model);
            Assert.AreEqual(p.Age, m.Age, p.name);
            if (p.Age != PersonAge.Child) Assert.AreEqual(p.woman, m.woman, p.name);
        }
    }

    [Test]
    public void APersonsPictureIsInTheirOwnColoursAndTheModelsOwnIsTheModels()
    {
        foreach (var p in Rows.All)
        {
            var m = Rows.Model(p.model);
            Color32[] own = Rows.Painted(p), model = Rows.Painted(m);
            Assert.AreEqual(1024, own.Length);
            float light = 0f, of = 0f;
            for (int i = 0; i < own.Length; i++)
            {
                light += own[i].g;
                of += model[i].g;
            }
            if (p.tone > m.tone + 1f && p.hair.Equals(m.hair) && p.upper.Equals(m.upper)) Assert.Less(light, of, p.name + " is darker than " + m.name);
        }
        var man = Rows.Model("man");
        Assert.IsTrue(new List<Color32>(Rows.Painted(man)).Exists(c => Mathf.Abs(c.r - man.skin.r) < 12 && Mathf.Abs(c.g - man.skin.g) < 12 && Mathf.Abs(c.b - man.skin.b) < 12));
    }

    [Test]
    public void ACrewIsDifferentPeopleTheSameOnEveryMachineWhoeverJoinsWhen()
    {
        int alike = 0;
        for (int seed = 0; seed < 50; seed++)
        {
            var crew = new HashSet<string>();
            for (int who = 0; who < 8; who++)
            {
                var p = PeoplePicked.Player(Rows, seed, who);
                Assert.AreEqual(PersonAge.Grown, p.Age);
                Assert.IsTrue(crew.Add(p.kind + p.name), "two of the crew are the same person");
                Assert.AreSame(p, PeoplePicked.Player(Rows, seed, who));
            }
            if (PeoplePicked.Player(Rows, seed, 0) == PeoplePicked.Player(Rows, seed + 1, 0)) alike++;
        }
        Assert.Less(alike, 12);
        Assert.AreEqual("Healer", PeoplePicked.Player(Rows, 3, 0, "Healer").name, "a player's own choice comes first");
    }

    [Test]
    public void AVillageIsItsAgesNoneTwiceAndLeansToItsOwnLatitude()
    {
        var ages = new List<PersonAge>();
        for (int i = 0; i < 24; i++) ages.Add(i < 11 ? PersonAge.Grown : i < 16 ? PersonAge.Old : PersonAge.Child);
        float north = 0f, south = 0f;
        for (int seed = 0; seed < 30; seed++)
        {
            var village = PeoplePicked.Village(Rows, seed, ages, 0.45f, 0.85f);
            var seen = new HashSet<PersonRow>();
            for (int i = 0; i < 24; i++) Assert.AreEqual(ages[i], village[i].Age);
            for (int i = 0; i < 11; i++) Assert.IsTrue(seen.Add(village[i]));
            foreach (var p in PeoplePicked.Village(Rows, seed, ages.GetRange(0, 6), 0.95f, 0.05f)) north += p.lat / 180f;
            foreach (var p in PeoplePicked.Village(Rows, seed, ages.GetRange(0, 6), 0.1f, 0.05f)) south += p.lat / 180f;
        }
        Assert.Greater(north, south + 0.3f);
        Assert.AreEqual(PersonAge.Grown, PeoplePicked.Hired(Rows, 4, 2).Age);
    }
}
