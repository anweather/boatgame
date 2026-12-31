using System.IO;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEngine;

// With -life-first off every city made land first is the one it was before that switch came (#1807), to the bit: the caps' sum was taken at 38a62aa38, the commit it was cut from; the others again when the ground's banks and walls were mended (#1794), which moved no way and no plot, and the chalk's two and the cone's once more when the last walls were kept to where people live, which moved nothing but those walls and the ground they hold; the cone's again when the ground round its market was sloped beside the broad steps (brief 630).
public class LifeFirstOffTests
{
    [TestCase("chalk", 18, "78D8C8ADCFB47FB0")]
    [TestCase("chalk", 21, "262592E40413ADE0")]
    [TestCase("cone", 0, "31BE4708DEF1D8C5")]
    [TestCase("bone", 0, "31587EC1C76491A6")]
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
