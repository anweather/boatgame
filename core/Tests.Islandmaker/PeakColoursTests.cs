using System.IO;
using System.Linq;
using System.Text.Json;
using NUnit.Framework;
using UnityEngine;

// The city above the clouds looks in the game as on its page: the colours of its stuffs (PeakColours) are the page's own numbers, every stuff its houses are made of has one, and its lamps lay the page's yard of light.
public class PeakColoursTests
{
    static JsonElement Page()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!File.Exists(Path.Combine(d.FullName, "tools/walk-page/places.json"))) d = d.Parent;
        using var all = JsonDocument.Parse(File.ReadAllText(Path.Combine(d.FullName, "tools/walk-page/places.json")));
        return all.RootElement.GetProperty("places").EnumerateArray().First(p => p.GetProperty("key").GetString() == PeakHanging.Key).Clone();
    }

    [Test]
    public void TheColoursAreThePagesOwn()
    {
        var looks = Page().GetProperty("looks");
        foreach (var (look, colour) in PeakColours.All)
        {
            var said = looks.GetProperty(look).EnumerateArray().Take(3).Select(v => v.GetSingle()).ToArray();
            var light = colour.linear;
            Assert.AreEqual(said[0], light.r, 0.002f, look);
            Assert.AreEqual(said[1], light.g, 0.002f, look);
            Assert.AreEqual(said[2], light.b, 0.002f, look);
        }
        foreach (var l in looks.EnumerateObject().Where(l => l.Name != CityLooks.OiledLamp)) Assert.IsTrue(PeakColours.All.ContainsKey(l.Name), l.Name);
    }

    [Test]
    public void ALampLaysAsWideAYardAsOnThePage()
    {
        var cast = Page().GetProperty("lampsCast");
        var lamp = PlaceList.All.First(p => p.key == PeakHanging.Key).glows.First(g => g.look == CityLooks.OiledLamp);
        Assert.AreEqual(cast.GetProperty("wide").GetSingle(), lamp.reach);
        Assert.AreEqual(cast.GetProperty("cast").GetSingle(), lamp.lights);
    }
}
