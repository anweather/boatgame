// The nine cities' peoples, home's, the peak's and the hollow's as the game would be given them (People/Cities, written by docs/design/studies/149-figures/people/making/city_game.py): every outfit is a build the crowd can bake, everybody on the sheet wears one of their own city's, and what a town of a hundred and fifty of each city costs is counted and held.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityPeoplesTests
{
    static readonly string[] cities = { "salt", "bone", "rookery", "hulks", "chalk", "cone", "giant", "stilt", "cap", "home", "peak", "hollow" };

    static readonly PeopleRows rows = new(File.ReadAllText(PeopleFiles.Shipped("Cities", "people.txt")), "");
    static readonly Dictionary<string, PersonFrame> frames = PersonFrame.Read(File.ReadAllText(PeopleFiles.Shipped("Cities", "bodies.txt")));

    static PersonShape Shape(string build) => new(build, File.ReadAllBytes(PeopleFiles.Shipped("Cities", build + ".bytes")));

    static List<PersonRow> Of(string city) => rows.All.Where(p => p.name.StartsWith(city + " ")).ToList();

    [Test]
    public void EveryCityHasTwelvePeopleInItsOwnClothes()
    {
        foreach (var city in cities)
        {
            var people = Of(city);
            Assert.AreEqual(12, people.Count, city);
            Assert.IsTrue(people.All(p => p.model.StartsWith(city + "-")), city);
            Assert.That(people.Select(p => p.model).Distinct().Count(), Is.InRange(6, 8), city);
            Assert.IsTrue(people.Any(p => p.Age == PersonAge.Child) && people.Any(p => p.Age == PersonAge.Old), city);
            Assert.IsTrue(people.Any(p => p.woman) && people.Any(p => !p.woman), city);
        }
    }

    [Test]
    public void EveryOutfitIsABuildTheCrowdCanBake()
    {
        foreach (var p in rows.Models)
        {
            var shape = Shape(p.name);
            var mesh = new CrowdMesh(shape);
            Assert.IsTrue(frames.ContainsKey(p.name), p.name);
            Assert.LessOrEqual(shape.Triangles, 2300, p.name);
            Assert.LessOrEqual(mesh.Vertices, 5400, p.name);
            Assert.IsTrue(shape.parts.Contains(PersonPiece.Upper) && shape.parts.Contains(PersonPiece.Skin), p.name);
            Assert.AreEqual(shape.painted.Count, rows.Squares(p, shape).Length, p.name);
        }
    }

    [Test]
    public void ASkirtOrACloakLiftsWhenItsWearerSits()
    {
        foreach (var name in new[] { "salt-weigher", "bone-listener", "chalk-elder", "cone-fire-keeper", "stilt-crab-seller", "cap-ring-keeper", "peak-cloud-watcher", "hollow-elder" })
        {
            var shape = Shape(name);
            Assert.IsTrue(shape.shapes.ContainsKey(PersonShape.Seated), name);
            Assert.Greater(shape.shapes[PersonShape.Seated].by.Max(v => v.magnitude), 0.03f, name);
        }
    }

    [TestCaseSource(nameof(cities))]
    public void ATownOfAHundredAndFiftyIsFewDraws(string city)
    {
        var people = Of(city);
        var builds = people.Select(p => p.model).Distinct().ToList();
        var meshes = builds.ToDictionary(b => b, b => new CrowdMesh(Shape(b)));
        int bytes = new CrowdBake(frames[builds[0]], new PersonActing(PeopleFiles.Moves)).Bytes;
        var metres = Enumerable.Range(0, 150).Select(i => 3f + 57f * Mathf.Sqrt(i / 149f)).ToList();
        var worn = Enumerable.Range(0, 150).Select(i => people[i * 7 % 12].model).ToList();
        var bill = CrowdCost.Bill(metres, worn, meshes, 18900, 8100, bytes, 12);
        TestContext.Out.WriteLine($"{city}: {bill.builds} builds, {bill.whole} whole, {bill.baked} baked, {bill.plain} plain; {bill.draws} draws and {bill.shadowDraws} for shadows, {bill.vertices} points, {bill.triangles} triangles, {bill.bytes / 1048576f:0.0} MB");
        Assert.LessOrEqual(bill.draws, 70);
        Assert.LessOrEqual(bill.shadowDraws, 12);
        Assert.LessOrEqual(bill.vertices, 500000);
        Assert.LessOrEqual(bill.bytes, 132L * 1048576 / 10);
    }
}
