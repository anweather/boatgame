using System.IO;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEngine;

// With -life-first off every city made land first is the one it was before that switch came (#1807), to the bit: the sums below were taken at 38a62aa38, the commit it was cut from.
public class LifeFirstOffTests
{
    [TestCase("chalk", 18, "6606B20EDB69B527")]
    [TestCase("chalk", 21, "DDA6A6F93425DD0A")]
    [TestCase("cone", 0, "E109C34F8258AAC4")]
    [TestCase("bone", 0, "EE6543DFE5D8B16F")]
    [TestCase("caps", 0, "FCCEF9073EA0FAB5")]
    public void TheCityIsTheOneItWas(string kind, int seed, string was)
    {
        var recipe = CityRecipes.Kept(kind);
        if (seed == 0) seed = recipe.seed;
        Assert.That(PrintOf(new FreshCity(FreshIsland.Shape(recipe.land, seed), new Vector2(0.6f, 0.8f), seed, recipe)), Is.EqualTo(was));
    }

    [Test]
    public void NobodyHasItWithoutAsking() => Assert.That(LifeFirst.On || LifeFirst.Of(CityRecipes.Kept("chalk")), Is.False);

    static string PrintOf(FreshCity city)
    {
        using var bytes = new MemoryStream();
        using var to = new BinaryWriter(bytes);
        foreach (float v in city.level.ground.v) to.Write(v);
        foreach (var w in city.level.ways)
            foreach (var p in w.line.Points) Put(to, p.x, p.y, p.z);
        foreach (var p in city.plots.all)
        {
            to.Write(p.type);
            Put(to, p.at.x, p.at.y, p.y);
            Put(to, p.front.x, p.front.y, p.wide);
        }
        foreach (var f in city.Plan.furniture)
        {
            to.Write(f.kind);
            Put(to, f.at.x, f.at.y, f.facing.x);
        }
        foreach (var r in city.level.runs)
            foreach (var p in r.line) Put(to, p.x, p.y, p.z);
        to.Flush();
        return System.Convert.ToHexString(SHA256.HashData(bytes.ToArray())).Substring(0, 16);
    }

    static void Put(BinaryWriter to, float x, float y, float z)
    {
        to.Write(x);
        to.Write(y);
        to.Write(z);
    }
}
